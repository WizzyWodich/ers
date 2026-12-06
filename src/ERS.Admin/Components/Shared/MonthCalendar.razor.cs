
namespace ERS.Admin.Components.Shared;

public partial class MonthCalendar
{
    [Parameter] public EventCallback<DateOnly> OnDayClick { get; set; }
    [Parameter] public DateOnly SelectedDate { get; set; }

    private DateOnly Today { get; } = DateOnly.FromDateTime(DateTime.Today);

    private sealed record Cell(DateOnly Date, int DayNumber);

    private static readonly DayOfWeek[] WeekOrder =
    {
        DayOfWeek.Monday, DayOfWeek.Tuesday, DayOfWeek.Wednesday,
        DayOfWeek.Thursday, DayOfWeek.Friday, DayOfWeek.Saturday, DayOfWeek.Sunday
    };

    private DateOnly CurrentMonth { get; } = new(DateTime.Today.Year, DateTime.Today.Month, 1);

    private List<Cell> Cells { get; } = BuildCurrentMonth();

    private static List<Cell> BuildCurrentMonth()
    {
        var result = new List<Cell>();
        var empty = new Cell(default, 0);
        var month = new DateOnly(DateTime.Today.Year, DateTime.Today.Month, 1);
        var leadingDays = ((int)month.DayOfWeek + 6) % 7;

        for (int i = 0; i < leadingDays; i++)
            result.Add(empty);

        for (int day = 1; day <= DateTime.DaysInMonth(month.Year, month.Month); day++)
        {
            result.Add(new Cell(new DateOnly(month.Year, month.Month, day), day));
        }

        while (result.Count < 35)
        {
            result.Add(empty);
        }

        return result;
    }
}
