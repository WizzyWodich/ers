
namespace ERS.Admin.Components.Group;

public partial class GroupSwitcher
{
    [Parameter, EditorRequired] public GroupItem Current { get; set; } = default!;
    [Parameter, EditorRequired] public List<GroupItem> Groups { get; set; } = new();

    private string search = "";

    private List<GroupItem> Filtered =>
        string.IsNullOrWhiteSpace(search)
            ? Groups
            : Groups.Where(g =>
                g.DisplayName.Contains(search, StringComparison.OrdinalIgnoreCase)
                || g.Specialty.Contains(search, StringComparison.OrdinalIgnoreCase))
              .ToList();

    private void Switch(string id)
    {
        search = "";
        Nav.NavigateTo($"/group/{id}");
    }

    public sealed record GroupItem(string Id, string DisplayName, string Specialty);
}
