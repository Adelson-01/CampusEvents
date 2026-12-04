using System.Collections.Concurrent;
using System.Net;
using CampusEvents.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace CampusEvents.Tests;

public sealed class HardeningLogProvider : ILoggerProvider
{
    public ConcurrentQueue<(string Category, string Message)> Entries { get; } = new();
    public ILogger CreateLogger(string categoryName) => new CaptureLogger(categoryName, Entries);
    public void Dispose() { }
    private sealed class CaptureLogger(string category, ConcurrentQueue<(string Category, string Message)> entries) : ILogger
    {
        public IDisposable? BeginScope<TState>(TState state) where TState : notnull => null;
        public bool IsEnabled(LogLevel logLevel) => logLevel != LogLevel.None;
        public void Log<TState>(LogLevel logLevel, EventId eventId, TState state, Exception? exception,
            Func<TState, Exception?, string> formatter) => entries.Enqueue((category, formatter(state, exception)));
    }
}

// The isolated test host alone accepts this synthetic address. Production never reads this header.
public sealed class TestClientIpStartupFilter : IStartupFilter
{
    public Action<IApplicationBuilder> Configure(Action<IApplicationBuilder> next) => app =>
    {
        app.Use(async (context, proceed) =>
        {
            if (IPAddress.TryParse(context.Request.Headers["X-Cems-Test-Client-IP"].ToString(), out var address))
                context.Connection.RemoteIpAddress = address;
            await proceed();
        });
        next(app);
    };
}

// Only the test host registers this assembly as an MVC application part.
[Route("__test/hardening-fault")]
public class HardeningFaultController : Controller
{
    [HttpGet]
    public IActionResult Index() => throw new InvalidOperationException("FICTIONAL_PRIVATE_FAULT_MARKER");
}

public partial class AuthenticationHttpTests
{
    [Fact]
    public async Task AccountBudget_RejectsExcessPosts_Recovers_AndDoesNotInsertRejectedAccount()
    {
        await using var database = await IsolatedSqlServerDatabase.CreateAsync();
        using var logs = new HardeningLogProvider();
        using var host = CreateHost(database, FixedClock(), hardening: true, logs: logs);
        using var browser = CreateBrowserClient(host);
        browser.DefaultRequestHeaders.Add("X-Cems-Test-Client-IP", "192.0.2.10");
        var token = await AntiforgeryTokenAsync(browser, "/Account/Login");
        const string fakePassword = "PrivateTestPassword123!";
        async Task<HttpResponseMessage> LoginPost() => await browser.PostAsync("/Account/Login?probe=PRIVATE_QUERY_MARKER",
            new FormUrlEncodedContent(new Dictionary<string, string>
            {
                ["Email"] = "missing@example.test", ["Password"] = fakePassword,
                ["__RequestVerificationToken"] = token
            }));
        using var first = await LoginPost();
        using var second = await LoginPost();
        using var third = await LoginPost();
        Assert.Equal(HttpStatusCode.OK, first.StatusCode);
        Assert.Equal(HttpStatusCode.OK, second.StatusCode);
        Assert.Equal(HttpStatusCode.TooManyRequests, third.StatusCode);
        Assert.Contains("Too many attempts", await third.Content.ReadAsStringAsync());
        Assert.True(third.Headers.RetryAfter?.Delta > TimeSpan.Zero);
        // A distinct synthetic remote IP still has its own budget. Use a separate cookie jar.
        using var other = CreateBrowserClient(host);
        other.DefaultRequestHeaders.Add("X-Cems-Test-Client-IP", "192.0.2.11");
        using var independent = await LoginAttemptAsync(other, "missing@example.test", fakePassword);
        Assert.Equal(HttpStatusCode.OK, independent.StatusCode);
        using var cookieProbe = CreateBrowserClient(host);
        cookieProbe.DefaultRequestHeaders.TryAddWithoutValidation("Cookie", "Probe=PRIVATE_COOKIE_MARKER");
        using var cookieResponse = await cookieProbe.GetAsync("/Account/Login");
        Assert.Equal(HttpStatusCode.OK, cookieResponse.StatusCode);
        // Registration has a separate budget; invalid fields do not insert users.
        var registerToken = await AntiforgeryTokenAsync(browser, "/Account/Register");
        async Task<HttpResponseMessage> RegisterPost(bool valid) => await browser.PostAsync("/Account/Register",
            new FormUrlEncodedContent(new Dictionary<string, string>
            {
                ["Email"] = "blocked@example.test", ["DisplayName"] = valid ? "Blocked User" : "",
                ["Password"] = fakePassword, ["ConfirmPassword"] = fakePassword,
                ["__RequestVerificationToken"] = registerToken
            }));
        using var r1 = await RegisterPost(false);
        using var r2 = await RegisterPost(false);
        using var rejected = await RegisterPost(true);
        Assert.Equal(HttpStatusCode.OK, r1.StatusCode);
        Assert.Equal(HttpStatusCode.OK, r2.StatusCode);
        Assert.Equal(HttpStatusCode.TooManyRequests, rejected.StatusCode);
        await using (var check = database.CreateContext())
            Assert.False(await check.Users.AnyAsync(u => u.Email == "blocked@example.test"));
        await Task.Delay((third.Headers.RetryAfter?.Delta ?? TimeSpan.FromSeconds(10)) + TimeSpan.FromSeconds(1));
        using var recovered = await LoginPost();
        Assert.Equal(HttpStatusCode.OK, recovered.StatusCode);
        using var fault = await browser.GetAsync("/__test/hardening-fault");
        Assert.Equal(HttpStatusCode.InternalServerError, fault.StatusCode);
        var html = await fault.Content.ReadAsStringAsync();
        Assert.Contains("Something went wrong", html);
        Assert.DoesNotContain("FICTIONAL_PRIVATE_FAULT_MARKER", html);
        var entries = logs.Entries.Where(e => e.Category == "Microsoft.AspNetCore.HttpLogging.HttpLoggingMiddleware")
            .Select(e => e.Message).ToArray();
        Assert.NotEmpty(entries);
        Assert.Contains(entries, e => e.Contains("/Account/Login") && e.Contains("429") && e.Contains("POST") && e.Contains("Duration"));
        Assert.Contains(entries, e => e.Contains("/__test/hardening-fault") && e.Contains("500") && e.Contains("GET") && e.Contains("Duration"));
        Assert.Contains(entries, e => e.Contains("/Account/Login") && e.Contains("200") && e.Contains("GET"));
        var joined = string.Join("\n", entries);
        foreach (var secret in new[] { fakePassword, token, registerToken, "PRIVATE_QUERY_MARKER", "PRIVATE_COOKIE_MARKER", "FICTIONAL_PRIVATE_FAULT_MARKER", "blocked@example.test" })
            Assert.DoesNotContain(secret, joined);
    }

    [Fact]
    public void ConfiguredTimeProvider_UsesExplicitZoneRatherThanMachineZone()
    {
        var zone = TimeZoneInfo.CreateCustomTimeZone("CemsTestZone", TimeSpan.FromHours(9), "Test Zone", "Test Zone");
        var clock = new CampusEvents.Services.ApplicationTimeProvider(zone);
        Assert.Equal(zone, clock.LocalTimeZone);
        Assert.Equal(TimeSpan.FromHours(9), clock.GetLocalNow().Offset);
    }
}
