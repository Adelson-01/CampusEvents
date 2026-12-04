namespace CampusEvents.Services;

// A shared wall-clock zone for datetime2 and datetime-local schedules.
public sealed class ApplicationTimeProvider(TimeZoneInfo zone) : TimeProvider
{
    public override TimeZoneInfo LocalTimeZone => zone;
    public override DateTimeOffset GetUtcNow() => TimeProvider.System.GetUtcNow();
}
