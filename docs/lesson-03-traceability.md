# Lesson 03 — Verification and traceability evidence

The consolidated requirement table is maintained in [RTM.md](../RTM.md). The checks below are planned, not observed. Record real results before changing verification status.

## Environment and execution record

- Date: pending
- OS and SDK: pending
- SQL endpoint type (no credentials): pending
- Build: NOT EXECUTED
- Tests: NOT EXECUTED (20 expected: 14 controller, 3 HTTP, 3 retained seed cases)
- Cleanup result: pending
- Commit: pending

## Browser verification

Use the actual port displayed by `dotnet run --project src/CampusEvents`. Record each URL, HTTP status and actual visible output.

| Check | Expected with fresh Lesson 02 seed | Actual |
| --- | --- | --- |
| `/Events` | 2 eligible Events; Showing 1–2 of 2 events; size 10 | NOT EXECUTED |
| Search Library | Library Research Night only | NOT EXECUTED |
| Search Student Center | Career Networking Lunch only | NOT EXECUTED |
| Category Academic | Library Research Night only | NOT EXECUTED |
| Category Social or search Movie | No results, no range or paging, HTTP 200 | NOT EXECUTED |
| Library + Career | No results | NOT EXECUTED |
| Library + Academic | One result; filters preserved | NOT EXECUTED |
| Click a public title | Details and back link work | NOT EXECUTED |
| `/Events/Details/999999` and known Draft ID | HTML 404 without disclosure | NOT EXECUTED |
| `/Events?pageSize=abc` or 0, -10, 37, 1000000 | HTML 400; Return to Events link | NOT EXECUTED |
| `/Events?page=abc&pageSize=25` or page=0/-3 | First page, HTTP 200 | NOT EXECUTED |
| Keyboard / narrow viewport / CSS request | Focus visible, no horizontal overflow, working labels and links | NOT EXECUTED |

## Private pagination practice (temporary, not part of application release)

Use a **new disposable local Development database** that you own; do not use shared/production data. In a PowerShell terminal at solution root, set a process-local override (the original User Secrets stay intact):

```powershell
$env:ConnectionStrings__DefaultConnection = "Server=(localdb)\MSSQLLocalDB;Database=CampusEvents_L03Practice;Trusted_Connection=True"
dotnet ef database update --project src/CampusEvents --startup-project src/CampusEvents -- --environment Development
```

Verify the database name is unused before starting. Temporarily add `using CampusEvents.Models;` to Program.cs and the following code directly after `await DbInitializer.SeedAsync(context, timeProvider);` inside the Development block. Do not commit this temporary change. Confirm the practice database is the target and the sentinel title is absent before running.

```csharp
var academicId = await context.Categories
	.Where(category => category.Name == "Academic")
	.Select(category => category.Id)
	.SingleAsync();

if (!await context.Events.AnyAsync(eventItem => eventItem.Title == "Pagination Practice Workshop 01"))
{
	var createdAt = timeProvider.GetLocalNow().DateTime;
	var practiceEvents = new List<Event>();

	for (var number = 1; number <= 52; number++)
	{
		var start = createdAt.Date.AddDays(20 + (number - 1) / 2).AddHours(14);

		practiceEvents.Add(new Event
		{
			Title = $"Pagination Practice Workshop {number:00}",
			Description = "A Development Event for testing paginated results.",
			Location = "Learning Commons", StartDateTime = start, EndDateTime = start.AddHours(2), Capacity = 30,
			Status = EventStatus.Published, CreatedAt = createdAt, CategoryId = academicId, OrganizerId = "seed-organizer-001"
		});
	}

	context.Events.AddRange(practiceEvents);
	await context.SaveChangesAsync();
}
```

Run the application. With 54 eligible rows, verify sizes 10 (6 pages), 25 (3 pages), and 50 (2 pages), with 4 rows on each last page; range on the last page is 51–54. Verify First/Previous/Next/Last, filter and size preservation, Clear retaining the selected size, new filters returning to page 1, and page=999 clamping to the filtered last page. Search `Pagination Practice Workshop` with Academic and size 25. Record the observed results here.

Stop the app. Remove the temporary insertion code. In the same private practice database only, use this temporary restricted cleanup after the normal initializer, then remove the cleanup code and extra using. Do not weaken the exact-count guard or run on any other database.

```csharp
var practiceEventsToRemove = await context.Events
	.Where(eventItem => eventItem.Title.StartsWith("Pagination Practice Workshop ") &&
		eventItem.Description == "A Development Event for testing paginated results." &&
		eventItem.Location == "Learning Commons" && eventItem.OrganizerId == "seed-organizer-001")
	.ToListAsync();

if (practiceEventsToRemove.Count != 52)
{
	throw new InvalidOperationException("Expected exactly 52 practice Events; inspect Development data before cleanup.");
}

context.Events.RemoveRange(practiceEventsToRemove);
await context.SaveChangesAsync();
```

After running cleanup once, stop the app and restore Program.cs to the released file from the ZIP. Remove the process-local override:

```powershell
Remove-Item Env:ConnectionStrings__DefaultConnection
```

Run again on your original Development database. Never commit temporary practice code, database files, credentials or test data. Record manual paging and cleanup results in this file.
