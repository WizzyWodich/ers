
namespace ERS.Admin.Components.Shared;

public partial class WeekStrip
{
    [Parameter] public EventCallback<DateOnly> OnDayClick { get; set; }
    [Parameter] public DateOnly SelectedDate { get; set; }

    private DateOnly Today { get; } = DateOnly.FromDateTime(DateTime.Today);

    private List<DateOnly> Days { get; } = BuildWeek();

    private static List<DateOnly> BuildWeek()
    {
        var today = DateOnly.FromDateTime(DateTime.Today);
        var monday = today.AddDays(-(((int)today.DayOfWeek + 6) % 7));
        return Enumerable.Range(0, 7).Select(i => monday.AddDays(i)).ToList();
    }
}
