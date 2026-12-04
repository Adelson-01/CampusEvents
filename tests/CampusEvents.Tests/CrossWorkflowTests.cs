using System.Data.Common;
using System.Net;
using CampusEvents.Models;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;

namespace CampusEvents.Tests;

public partial class OrganizerEventHttpTests
{
    // Gate the first real Event SELECT while its transaction holds the row lock. A separate
    // connection verifies that SQL Server reports the second command blocked by that session.
    private sealed class EventLockGate : DbCommandInterceptor
    {
        private int _order;
        private readonly TaskCompletionSource<bool> _release = new(TaskCreationOptions.RunContinuationsAsynchronously);
        public TaskCompletionSource<int> First { get; } = new(TaskCreationOptions.RunContinuationsAsynchronously);
        public TaskCompletionSource<int> Second { get; } = new(TaskCreationOptions.RunContinuationsAsynchronously);
        private int _firstSession;
        private static bool IsLock(DbCommand command) => command.CommandText.Contains("UPDLOCK, HOLDLOCK", StringComparison.OrdinalIgnoreCase);
        public override ValueTask<InterceptionResult<DbDataReader>> ReaderExecutingAsync(DbCommand command,
            CommandEventData eventData, InterceptionResult<DbDataReader> result, CancellationToken cancellationToken = default)
        {
            if (IsLock(command) && command.Connection is SqlConnection connection)
            {
                var order = Interlocked.Increment(ref _order);
                if (order == 1) _firstSession = connection.ServerProcessId;
                if (order == 2) Second.TrySetResult(connection.ServerProcessId);
            }
            return base.ReaderExecutingAsync(command, eventData, result, cancellationToken);
        }
        public override async ValueTask<DbDataReader> ReaderExecutedAsync(DbCommand command,
            CommandExecutedEventData eventData, DbDataReader result, CancellationToken cancellationToken = default)
        {
            if (IsLock(command) && command.Connection is SqlConnection connection && connection.ServerProcessId == _firstSession)
            {
                First.TrySetResult(_firstSession);
                await _release.Task.WaitAsync(TimeSpan.FromSeconds(20), cancellationToken);
            }
            return result;
        }
        public void Release() => _release.TrySetResult(true);
    }

    private static async Task ConfirmSqlBlockingAsync(string connectionString, int holder, int waiter)
    {
        using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(10));
        await using var connection = new SqlConnection(connectionString);
        await connection.OpenAsync(timeout.Token);
        await using var command = connection.CreateCommand();
        command.CommandText = "SELECT COUNT(*) FROM sys.dm_exec_requests WHERE session_id = @waiter AND blocking_session_id = @holder";
        command.Parameters.AddWithValue("@waiter", waiter);
        command.Parameters.AddWithValue("@holder", holder);
        while (!timeout.IsCancellationRequested)
        {
            if (Convert.ToInt32(await command.ExecuteScalarAsync(timeout.Token)) > 0) return;
            await Task.Delay(50, timeout.Token);
        }
        throw new TimeoutException("SQL Server did not report the expected Event lock wait.");
    }

    [Theory]
    [InlineData("publish", true)]
    [InlineData("publish", false)]
    [InlineData("cancel", true)]
    [InlineData("cancel", false)]
    [InlineData("admin", true)]
    [InlineData("admin", false)]
    [InlineData("registration-cancel", true)]
    [InlineData("registration-cancel", false)]
    [InlineData("register", true)]
    [InlineData("register", false)]
    public async Task CrossWorkflowWriters_ObserveAuthoritativeLockedState(string pair, bool firstOperationFirst)
    {
        await using var database = await IsolatedSqlServerDatabase.CreateAsync();
        var gate = new EventLockGate();
        using var host = CreateHost(database, FixedClock(), interceptor: gate);
        var (ownerId, _) = await AccountsAsync(host);
        if (pair == "admin") await GrantAdministratorAsync(host, OwnerEmail);
        var categoryId = await CategoryAsync(database);
        var eventId = await EventAsync(database, categoryId, ownerId, "Lock Test Event",
            pair == "publish" ? EventStatus.Draft : EventStatus.Published);
        int registrationId = 0;
        if (pair == "registration-cancel")
        {
            await using var db = database.CreateContext();
            var participant = await db.Users.SingleAsync(u => u.Email == ParticipantEmail);
            var registration = new Registration { UserId = participant.Id, EventId = eventId, CreatedAt = FixedClock().GetLocalNow().DateTime };
            db.Registrations.Add(registration);
            await db.SaveChangesAsync();
            registrationId = registration.Id;
        }
        using var firstBrowser = Browser(host);
        using var secondBrowser = Browser(host);
        await SignInAsync(firstBrowser, pair == "register" ? ParticipantEmail : OwnerEmail);
        await SignInAsync(secondBrowser, pair == "registration-cancel" ? ParticipantEmail : OwnerEmail);
        string firstPath;
        Dictionary<string,string> firstFields;
        if (pair == "register")
        {
            firstPath = $"/Registrations/Register/{eventId}";
            firstFields = new() { ["__RequestVerificationToken"] = await FormTokenAsync(firstBrowser, "/Participant") };
        }
        else
        {
            firstPath = $"/Events/Edit/{eventId}";
            firstFields = ValidFields(categoryId, await FormTokenAsync(firstBrowser, firstPath));
            firstFields["StartDateTime"] = "2026-04-15T11:00";
            firstFields["EndDateTime"] = "2026-04-15T11:30";
        }
        string secondPath = pair switch
        {
            "publish" => $"/Events/Publish/{eventId}",
            "admin" => $"/Admin/CancelEvent/{eventId}?page=2&pageSize=25",
            "registration-cancel" => $"/Registrations/Cancel/{registrationId}",
            _ => $"/Events/Cancel/{eventId}"
        };
        var secondFields = new Dictionary<string,string> { ["__RequestVerificationToken"] = await FormTokenAsync(secondBrowser, "/Participant") };
        Task<HttpResponseMessage> FirstPost() => SendFormAsync(firstBrowser, firstPath, firstFields);
        Task<HttpResponseMessage> SecondPost() => SendFormAsync(secondBrowser, secondPath, secondFields);
        Task<HttpResponseMessage>? earlier = null, later = null;
        try
        {
            earlier = firstOperationFirst ? FirstPost() : SecondPost();
            var holder = await gate.First.Task.WaitAsync(TimeSpan.FromSeconds(10));
            later = firstOperationFirst ? SecondPost() : FirstPost();
            var waiter = await gate.Second.Task.WaitAsync(TimeSpan.FromSeconds(10));
            Assert.NotEqual(holder, waiter);
            await ConfirmSqlBlockingAsync(database.ConnectionString, holder, waiter);
            Assert.False(later.IsCompleted);
        }
        finally
        {
            gate.Release();
            // Wait for both requests before fixture cleanup, even if the blocking check failed.
            if (earlier is not null) await earlier.WaitAsync(TimeSpan.FromSeconds(40));
            if (later is not null) await later.WaitAsync(TimeSpan.FromSeconds(40));
        }
        using var firstResponse = await (firstOperationFirst ? earlier! : later!);
        using var secondResponse = await (firstOperationFirst ? later! : earlier!);
        Assert.Equal(HttpStatusCode.Redirect, firstResponse.StatusCode);
        Assert.Equal(HttpStatusCode.Redirect, secondResponse.StatusCode);
        if (pair == "admin")
        {
            var route = Location(secondResponse);
            Assert.Equal("/Admin/Events", route.AbsolutePath);
            Assert.Contains("page=2", route.Query);
            Assert.Contains("pageSize=25", route.Query);
        }
        await using var check = database.CreateContext();
        var persisted = await check.Events.AsNoTracking().SingleAsync(e => e.Id == eventId);
        var count = await check.Registrations.CountAsync(r => r.EventId == eventId);
        Assert.Equal(ownerId, persisted.OrganizerId);
        Assert.True(count <= persisted.Capacity);
        if (pair == "register")
        {
            Assert.Equal(EventStatus.Cancelled, persisted.Status);
            Assert.Equal(firstOperationFirst ? 1 : 0, count);
            Assert.Equal(firstOperationFirst ? $"/Events/Details/{eventId}" : "/Events", Location(firstResponse).AbsolutePath);
        }
        else if (pair == "publish")
        {
            Assert.Equal(firstOperationFirst ? EventStatus.Draft : EventStatus.Published, persisted.Status);
            Assert.Equal(new DateTime(2026,4,15,11,0,0), persisted.StartDateTime);
        }
        else if (pair == "registration-cancel")
        {
            Assert.Equal(EventStatus.Published, persisted.Status);
            Assert.Equal(firstOperationFirst ? 1 : 0, count);
            Assert.Equal(new DateTime(2026,4,15,11,0,0), persisted.StartDateTime);
        }
        else
        {
            Assert.Equal(firstOperationFirst ? EventStatus.Published : EventStatus.Cancelled, persisted.Status);
            Assert.Equal(firstOperationFirst ? new DateTime(2026,4,15,11,0,0) : new DateTime(2026,5,1,10,0,0), persisted.StartDateTime);
        }
    }

    [Fact]
    public async Task SecurityEvents_IdentifyRealActor_WithoutRosterOrCredentialDisclosure()
    {
        await using var database = await IsolatedSqlServerDatabase.CreateAsync();
        using var logs = new HardeningLogProvider();
        using var host = CreateHost(database, FixedClock(), logs: logs);
        var (ownerId, otherId) = await AccountsAsync(host);
        var category = await CategoryAsync(database);
        var foreign = await EventAsync(database, category, otherId, "Foreign Roster", EventStatus.Published);
        string participantId;
        await using (var db = database.CreateContext())
        {
            participantId = await db.Users.Where(u => u.Email == ParticipantEmail).Select(u => u.Id).SingleAsync();
            db.Registrations.Add(new Registration { UserId = participantId, EventId = foreign, CreatedAt = FixedClock().GetLocalNow().DateTime });
            await db.SaveChangesAsync();
        }
        using var owner = Browser(host);
        await SignInAsync(owner, OwnerEmail);
        using var denied = await owner.GetAsync($"/Events/Registrations/{foreign}");
        Assert.Equal(HttpStatusCode.NotFound, denied.StatusCode);
        Assert.DoesNotContain(ParticipantEmail, await denied.Content.ReadAsStringAsync());
        await GrantAdministratorAsync(host, OwnerEmail);
        using var admin = Browser(host);
        await SignInAsync(admin, OwnerEmail);
        var token = await FormTokenAsync(admin, "/AdminUsers");
        var fields = new Dictionary<string,string> { ["__RequestVerificationToken"] = token, ["ActorId"] = "FORGED_ACTOR" };
        using var grant = await SendFormAsync(admin, $"/AdminUsers/GrantOrganizer/{participantId}", fields);
        Assert.Equal(HttpStatusCode.Redirect, grant.StatusCode);
        using var repeated = await SendFormAsync(admin, $"/AdminUsers/GrantOrganizer/{participantId}", fields);
        Assert.Equal(HttpStatusCode.Redirect, repeated.StatusCode);
        var messages = logs.Entries.Select(e => e.Message).Where(m => m.StartsWith("Security action ")).ToArray();
        Assert.Contains(messages, m => m.Contains("RosterAccess") && m.Contains(ownerId) && m.Contains("DeniedOrMissing"));
        Assert.Single(messages, m => m.Contains("OrganizerGrant") && m.Contains(ownerId) && m.Contains(participantId) && m.Contains("Succeeded"));
        foreach (var privateValue in new[] { ParticipantEmail, OwnerEmail, Password, token, "FORGED_ACTOR" })
            Assert.DoesNotContain(privateValue, string.Join("\n", messages));
        await using var check = database.CreateContext();
        Assert.Equal(1, await check.Registrations.CountAsync(r => r.EventId == foreign));
    }
}
