
namespace ERS.Admin.Components.Pages;

public partial class Home
{
    private string search = "";

    private IReadOnlyList<GroupItem> Groups { get; set; } = [];

    private sealed record GroupItem(Guid Id, string DisplayName, int Course);

    private IReadOnlyList<GroupItem> FilteredGroups =>
        string.IsNullOrWhiteSpace(search)
            ? Groups
            : Groups.Where(g =>
                g.DisplayName.Contains(search, StringComparison.OrdinalIgnoreCase))
              .ToList();

}
