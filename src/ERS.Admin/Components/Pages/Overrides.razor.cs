
namespace ERS.Admin.Components.Pages;

public partial class Overrides
{
    private sealed record FilterItem(string Key, string LabelKey, int Count);

    private string currentFilter = "all";

    private List<FilterItem> Filters { get; } = new()
    {
        new("all",       "overrides.filter.all",       0),
        new("draft",     "overrides.filter.drafts",    0),
        new("published", "overrides.filter.published", 0),
    };
}
