
namespace ERS.Admin.Components.Pages;

public partial class GroupPage
{
    [Parameter] public string Id { get; set; } = "";

    private bool showMonth;
    private bool showOverrideModal;

    private GroupSwitcher.GroupItem? currentGroup;

    private DateOnly currentDate = DateOnly.FromDateTime(DateTime.Today);

    private List<GroupSwitcher.GroupItem> Groups { get; } = new();

    private string DayOfWeekLabel => L.DayOfWeekFull(currentDate.DayOfWeek);
    private string DateLabel => $"{currentDate.Day} {L.MonthName(currentDate.Month)} {currentDate.Year}";

    protected override void OnParametersSet()
    {
        currentGroup = Groups.FirstOrDefault(g => g.Id == Id);
    }

    private void ToggleCalendar(bool month) => showMonth = month;

    private int DraftCountForGroup => 0;

    private void PublishGroupDrafts() { }
    private void SelectDate(DateOnly date) { currentDate = date; }
    private void PrevDay() { currentDate = currentDate.AddDays(-1); }
    private void GoToday() { currentDate = DateOnly.FromDateTime(DateTime.Today); }
    private void NextDay() { currentDate = currentDate.AddDays(1); }
}
