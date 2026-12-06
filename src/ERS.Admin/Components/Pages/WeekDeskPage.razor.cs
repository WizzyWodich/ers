
namespace ERS.Admin.Components.Pages;

public partial class WeekDeskPage
{
    public sealed record OverrideItem(string Id, string Group, string Pairs, string Action, string Target, string? Reason);

    public sealed record DayColumnItem(DateOnly Day, string DayOfWeek, List<OverrideItem> Items);

    private bool showModal;
    private DateOnly modalDate = DateOnly.FromDateTime(DateTime.Today);

    private List<DayColumnItem> Columns { get; } = new()
    {
    };

    private int TotalCount => Columns.Sum(c => c.Items.Count);
    private int GroupCount => Columns.SelectMany(c => c.Items).Select(i => i.Group).Distinct().Count();

    private void AddOverride(DateOnly date)
    {
        modalDate = date;
        showModal = true;
    }

    private void CloseModal() => showModal = false;

    private void RemoveOverride(string id)
    {
        foreach (var col in Columns)
        {
            col.Items.RemoveAll(i => i.Id == id);
        }
    }

    private void DuplicateOverride(OverrideItem item, DateOnly fromDay)
    {
        var nextId = Guid.NewGuid().ToString("N")[..8];
        foreach (var col in Columns.Where(c => c.Day != fromDay))
        {
            col.Items.Add(item with { Id = nextId + col.Day.Day });
        }
    }

    private void CopyDay(DateOnly fromDay)
    {
        var source = Columns.FirstOrDefault(c => c.Day == fromDay);
        if (source is null) return;

        foreach (var col in Columns.Where(c => c.Day != fromDay))
        {
            col.Items.Clear();
            foreach (var item in source.Items)
            {
                col.Items.Add(item with { Id = Guid.NewGuid().ToString("N")[..8] });
            }
        }
    }

    private void PublishAll() { }
}
