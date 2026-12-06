
namespace ERS.Admin.Components.Override;

public partial class OverrideModal
{
    [Parameter] public bool IsOpen { get; set; }
    [Parameter] public EventCallback OnClose { get; set; }
    [Parameter] public string? PreGroupId { get; set; }
    [Parameter] public DateOnly? PreDate { get; set; }

    public sealed record GroupItem(string Id, string DisplayName);
    public sealed record OverrideTypeItem(string Key, string LabelKey, string IconKey);

    private List<GroupItem> Groups { get; } = new();

    private List<string> Teachers { get; } = new();

    private List<string> Subjects { get; } = new();

    private List<string> Rooms { get; } = new();

    private List<OverrideTypeItem> OverrideTypes { get; } = new()
    {
        new("Cancel",            "override.cancel",            "x"),
        new("SubstituteTeacher", "override.substituteTeacher", "user"),
        new("SubstituteSubject", "override.substituteSubject", "book"),
        new("SubstituteRoom",    "override.substituteRoom",    "map"),
        new("Move",              "override.move",              "arrow"),
        new("Add",               "override.add",               "plus"),
        new("FreeDay",           "override.freeDay",           "sun"),
    };

    private HashSet<string> SelectedGroupIds { get; } = new();
    private DateOnly Date { get; set; } = DateOnly.FromDateTime(DateTime.Today);
    private bool isPairRange;
    private int PairFrom { get; set; } = 1;
    private int PairTo { get; set; } = 1;
    private string OverrideType { get; set; } = "Cancel";

    private string OldTeacher { get; set; } = "";
    private string NewTeacher { get; set; } = "";
    private string OldSubject { get; set; } = "";
    private string NewSubject { get; set; } = "";
    private string NewRoom { get; set; } = "";
    private int MoveToPair { get; set; } = 1;
    private string Reason { get; set; } = "";

    private bool _wasOpen;

    protected override void OnParametersSet()
    {
        if (IsOpen && !_wasOpen)
        {
            _wasOpen = true;
            if (!string.IsNullOrEmpty(PreGroupId)) SelectedGroupIds.Add(PreGroupId);
            if (PreDate.HasValue) Date = PreDate.Value;
        }
        if (!IsOpen && _wasOpen) _wasOpen = false;
    }

    private void ToggleGroup(string id)
    {
        if (!SelectedGroupIds.Add(id)) SelectedGroupIds.Remove(id);
    }

    private void SelectAllGroups()
    {
        foreach (var g in Groups) SelectedGroupIds.Add(g.Id);
    }

    private void ClearGroups() => SelectedGroupIds.Clear();

    private void OnDateChanged(ChangeEventArgs e)
    {
        if (DateOnly.TryParse(e.Value?.ToString(), out var d)) Date = d;
    }

    private int PairsCount => isPairRange ? Math.Max(1, PairTo - PairFrom + 1) : 1;
    private int WillCreateCount => SelectedGroupIds.Count * PairsCount;

    private string PreviewText
    {
        get
        {
            var ow = WillCreateCount == 1 ? L["modal.overrideOne"] : L["modal.overrideMany"];
            var gw = SelectedGroupIds.Count == 1 ? L["modal.groupOne"] : L["modal.groupMany"];
            var text = $"{L["modal.willCreate"]}: {WillCreateCount} {ow} · {SelectedGroupIds.Count} {gw}";
            if (isPairRange && PairTo > PairFrom)
            {
                text += $" · {PairTo - PairFrom + 1} {L["modal.pairsWord"]}";
            }
            return text;
        }
    }

    private bool CanCreate =>
        SelectedGroupIds.Count > 0
        && PairFrom >= 1 && PairFrom <= 7
        && (!isPairRange || (PairTo >= PairFrom && PairTo <= 7));

    private void Close() => OnClose.InvokeAsync();
    private void Create() => Close();
}
