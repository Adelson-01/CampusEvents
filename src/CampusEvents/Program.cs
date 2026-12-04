using Microsoft.AspNetCore.RateLimiting;
using System.Threading.RateLimiting;
using Microsoft.AspNetCore.HttpLogging;
using CampusEvents.Services;
using CampusEvents.Data;
using CampusEvents.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

var bootstrapAdministrator = args.Contains("--bootstrap-admin", StringComparer.Ordinal);
var builder = WebApplication.CreateBuilder(args.Where(arg => arg != "--bootstrap-admin").ToArray());

builder.Services.AddControllersWithViews();
// The approved deployment zone must be configured explicitly; local classroom fallback only.
var zoneId = builder.Configuration["ApplicationTime:TimeZoneId"];
var zone = string.IsNullOrWhiteSpace(zoneId) ? TimeZoneInfo.Local : TimeZoneInfo.FindSystemTimeZoneById(zoneId);
if (builder.Environment.IsProduction() && string.IsNullOrWhiteSpace(zoneId))
    throw new InvalidOperationException("ApplicationTime:TimeZoneId must be configured for Production.");
builder.Services.AddSingleton<TimeProvider>(new ApplicationTimeProvider(zone));

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
	?? throw new InvalidOperationException("Connection string 'DefaultConnection' was not found.");

builder.Services.AddDbContext<ApplicationDbContext>(options => options.UseSqlServer(connectionString));

builder.Services.AddIdentity<ApplicationUser, IdentityRole>(options =>
{
	options.User.RequireUniqueEmail = true;
	options.Password.RequiredLength = 8;
	options.Password.RequireDigit = true;
	options.Password.RequireLowercase = true;
	options.Password.RequireUppercase = true;
	options.Password.RequireNonAlphanumeric = false;
	options.SignIn.RequireConfirmedAccount = false;
})
.AddEntityFrameworkStores<ApplicationDbContext>();

builder.Services.ConfigureApplicationCookie(options =>
{
	options.LoginPath = "/Account/Login";
	options.AccessDeniedPath = "/Account/AccessDenied";
    options.Cookie.HttpOnly = true;
    options.Cookie.SameSite = SameSiteMode.Lax;
    options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
    options.ExpireTimeSpan = TimeSpan.FromHours(8);
    options.SlidingExpiration = true;
});

builder.Services.AddScoped<RegistrationService>();

builder.Services.AddRateLimiter(options =>
{
	options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;

	options.AddPolicy("account-post", context =>
		RateLimitPartition.GetFixedWindowLimiter(
			partitionKey: $"{context.Request.Path.Value?.ToLowerInvariant()}:{context.Connection.RemoteIpAddress?.ToString() ?? "unknown"}",
			factory: _ => new FixedWindowRateLimiterOptions
			{
				PermitLimit = builder.Environment.IsEnvironment("Testing") ? Math.Clamp(builder.Configuration.GetValue("AccountRateLimit:TestPermitLimit", 5), 1, 100) : 5,
				Window = TimeSpan.FromSeconds(builder.Environment.IsEnvironment("Testing") ? Math.Clamp(builder.Configuration.GetValue("AccountRateLimit:TestWindowSeconds", 60), 1, 60) : 60),
				QueueLimit = 0,
				AutoReplenishment = true
			}));

	options.OnRejected = async (context, cancellationToken) =>
	{
		context.HttpContext.Response.StatusCode = StatusCodes.Status429TooManyRequests;
		if (context.Lease.TryGetMetadata(MetadataName.RetryAfter, out var retryAfter))
		{
			context.HttpContext.Response.Headers["Retry-After"] =
				Math.Max(1, (int)Math.Ceiling(retryAfter.TotalSeconds)).ToString();
		}
		await context.HttpContext.Response.WriteAsync(
			"Too many attempts. Please try again later.", cancellationToken);
	};
});

builder.Services.AddHttpLogging(options =>
{
	options.LoggingFields =
		HttpLoggingFields.RequestMethod |
		HttpLoggingFields.RequestPath |
		HttpLoggingFields.ResponseStatusCode |
		HttpLoggingFields.Duration;
	options.CombineLogs = true;
});

var app = builder.Build();

// Explicit local operator command; never an HTTP endpoint or automatic host seeder.
if (bootstrapAdministrator)
{
    if (!app.Environment.IsProduction() || !string.IsNullOrEmpty(Environment.GetEnvironmentVariable("WEBSITE_INSTANCE_ID")))
        throw new InvalidOperationException("Bootstrap must be executed locally by an authorized operator in Production mode.");
    using var bootstrapScope = app.Services.CreateScope();
    await ProductionAdministratorBootstrap.RunAsync(bootstrapScope.ServiceProvider);
    Console.WriteLine("Production Administrator initialized. No HTTP server was started.");
    return;
}

app.UseHttpLogging();

if (!app.Environment.IsDevelopment())
{
	app.UseExceptionHandler("/Home/Error");
	app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseRateLimiter();
app.UseAuthentication();
app.UseAuthorization();

app.MapStaticAssets();
app.MapControllerRoute(name: "default", pattern: "{controller=Home}/{action=Index}/{id?}").WithStaticAssets();

if (app.Environment.IsDevelopment())
{
	using var scope = app.Services.CreateScope();
	var services = scope.ServiceProvider;
	var context = services.GetRequiredService<ApplicationDbContext>();
	await DbInitializer.SeedAsync(context, services.GetRequiredService<TimeProvider>());
	await IdentitySeedData.SeedAsync(services, builder.Configuration);
}

app.Run();

// Allows the existing integration-test project to host the real application.
public partial class Program { }
