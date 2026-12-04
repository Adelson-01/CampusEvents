using CampusEvents.Models;
using CampusEvents.Security;
using Microsoft.AspNetCore.Identity;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace CampusEvents.Data;

// One-time, offline, authorized provisioning of a new administrator. No web route.
public static class ProductionAdministratorBootstrap
{
    public static async Task RunAsync(IServiceProvider services)
    {
        var email = Environment.GetEnvironmentVariable("CEMS_BOOTSTRAP_EMAIL")?.Trim();
        var password = Environment.GetEnvironmentVariable("CEMS_BOOTSTRAP_PASSWORD");
        if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password) || password.Length < 16)
            throw new InvalidOperationException("Supply a private bootstrap email and strong password of at least 16 characters.");

        var db = services.GetRequiredService<ApplicationDbContext>();
        var target = new SqlConnectionStringBuilder(db.Database.GetConnectionString());
        var server = target.DataSource.Replace("tcp:", "", StringComparison.OrdinalIgnoreCase).Split(',')[0];
        if (!server.EndsWith(".database.windows.net", StringComparison.OrdinalIgnoreCase)
            || !string.Equals(target.InitialCatalog, "cemsdb", StringComparison.OrdinalIgnoreCase)
            || target.TrustServerCertificate)
            throw new InvalidOperationException("Bootstrap requires the reviewed Azure SQL cemsdb target with certificate validation.");

        var roles = services.GetRequiredService<RoleManager<IdentityRole>>();
        var users = services.GetRequiredService<UserManager<ApplicationUser>>();
        await using var transaction = await db.Database.BeginTransactionAsync(System.Data.IsolationLevel.Serializable);
        if (await roles.RoleExistsAsync(RoleNames.Administrator) &&
            (await users.GetUsersInRoleAsync(RoleNames.Administrator)).Count != 0)
            throw new InvalidOperationException("An Administrator already exists. Bootstrap will not add or reset accounts.");
        if (await users.FindByEmailAsync(email) is not null || await users.FindByNameAsync(email) is not null)
            throw new InvalidOperationException("Bootstrap requires a new account. Existing accounts will not be promoted.");
        foreach (var role in new[] { RoleNames.Administrator, RoleNames.Organizer })
        {
            if (!await roles.RoleExistsAsync(role))
                Check(await roles.CreateAsync(new IdentityRole(role)), "create role");
        }
        var user = new ApplicationUser { UserName = email, Email = email, DisplayName = "CEMS Administrator" };
        Check(await users.CreateAsync(user, password), "create account");
        Check(await users.AddToRoleAsync(user, RoleNames.Administrator), "assign Administrator role");
        await transaction.CommitAsync();
    }

    private static void Check(IdentityResult result, string operation)
    {
        if (!result.Succeeded)
            throw new InvalidOperationException($"Bootstrap could not {operation}. Review password policy and database authorization privately.");
    }
}
