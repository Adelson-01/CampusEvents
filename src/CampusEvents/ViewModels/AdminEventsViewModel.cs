using CampusEvents.Models;

namespace CampusEvents.ViewModels;

// Page-level retrieval state; no role or ownership claims are taken from the browser.
public class AdminEventsViewModel
{
	public IReadOnlyList<AdminEventRowViewModel> Events { get; set; } = Array.Empty<AdminEventRowViewModel>();
	public int TotalCount { get; set; }
	public int CurrentPage { get; set; } = 1;
	public int PageSize { get; set; } = 10;
	public int TotalPages { get; set; }
	public IReadOnlyList<int> PageSizeOptions { get; set; } = new[] { 10, 25, 50 };
}

public class AdminEventRowViewModel
{
    public int Id { get; init; }
    public string Title { get; init; } = string.Empty;
    public string OrganizerName { get; init; } = string.Empty;
    public string CategoryName { get; init; } = string.Empty;
    public EventStatus Status { get; init; }
    public string Location { get; init; } = string.Empty;
    public DateTime StartDateTime { get; init; }
    public int CurrentRegistrationCount { get; init; }
}
