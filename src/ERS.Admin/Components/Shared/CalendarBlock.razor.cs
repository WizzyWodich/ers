
namespace ERS.Admin.Components.Shared;

public partial class CalendarBlock
{
    private const string MonthKey = "month";
    private const string WeekKey = "week";

    [Parameter] public bool ShowMonth { get; set; }
    [Parameter] public EventCallback<bool> OnToggle { get; set; }
    [Parameter] public EventCallback<DateOnly> OnDayClick { get; set; }
    [Parameter] public DateOnly SelectedDate { get; set; }
}
