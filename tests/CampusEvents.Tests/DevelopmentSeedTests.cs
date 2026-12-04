using CampusEvents.Data;
using CampusEvents.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Time.Testing;
using Xunit;

namespace CampusEvents.Tests;

public class DevelopmentSeedTests
{
    [Theory]
    [InlineData(0)]
    [InlineData(1)]
    [InlineData(2)]
    public async Task SeedAsync_IsIdempotentWithEmptyAndPartialDevelopmentData(
        int scenario)
    {
        var clock = new FakeTimeProvider(
            new DateTimeOffset(2026, 4, 15, 16, 0, 0, TimeSpan.Zero));

        var now = clock.GetLocalNow().DateTime;

        await using var database =
            await IsolatedSqlServerDatabase.CreateAsync();

        if (scenario != 0)
        {
            await using var arrange = database.CreateContext();

            var category = new Category
            {
                Name = "Academic"
            };

            var organizer = new ApplicationUser
            {
                Id = scenario == 1
                    ? "other-organizer"
                    : "seed-organizer-001",

                DisplayName = "Existing Organizer"
            };

            arrange.Categories.Add(category);
            arrange.Users.Add(organizer);

            await arrange.SaveChangesAsync();

            arrange.Events.Add(new Event
            {
                Title = scenario == 1
                    ? "Unrelated Event"
                    : "Library Research Night",

                Description = "Existing event",
                Location = "Existing location",
                StartDateTime = now.AddDays(10),
                EndDateTime = now.AddDays(10).AddHours(2),
                Capacity = 75,
                Status = EventStatus.Published,
                CreatedAt = now,
                CategoryId = category.Id,
                OrganizerId = organizer.Id
            });

            await arrange.SaveChangesAsync();
        }

        await using (var first = database.CreateContext())
        {
            await DbInitializer.SeedAsync(first, clock);
        }

        await using (var second = database.CreateContext())
        {
            await DbInitializer.SeedAsync(second, clock);
        }

        await using var verify = database.CreateContext();

        Assert.Equal(3, await verify.Categories.CountAsync());

        Assert.Equal(1, await verify.Users.CountAsync(
            user => user.Id == "seed-organizer-001"));

        var seededEvents = await verify.Events
            .Where(item => item.OrganizerId == "seed-organizer-001")
            .ToListAsync();

        Assert.Equal(5, seededEvents.Count);

        Assert.Equal(5, seededEvents
            .Select(item => item.Title)
            .Distinct()
            .Count());

        Assert.Equal(scenario == 1 ? 6 : 5,
            await verify.Events.CountAsync());

        if (scenario == 1)
        {
            var unrelated = Assert.Single(await verify.Events
                .Where(item => item.OrganizerId == "other-organizer")
                .ToListAsync());

            Assert.Equal("Unrelated Event", unrelated.Title);
            Assert.Equal(75, unrelated.Capacity);
        }

        if (scenario == 2)
        {
            var existing = Assert.Single(seededEvents,
    item => item.Title == "Library Research Night");

            Assert.Equal(75, existing.Capacity);
            Assert.Equal("Existing location", existing.Location);
            Assert.Equal(now.AddDays(10), existing.StartDateTime);
        }
    }
}