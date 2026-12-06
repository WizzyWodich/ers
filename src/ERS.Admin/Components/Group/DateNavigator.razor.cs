
namespace ERS.Admin.Components.Group;

public partial class DateNavigator
{
    [Parameter, EditorRequired] public string DayOfWeek { get; set; } = "";
    [Parameter, EditorRequired] public string DateLabel { get; set; } = "";

    [Parameter] public EventCallback OnPrev { get; set; }
    [Parameter] public EventCallback OnToday { get; set; }
    [Parameter] public EventCallback OnNext { get; set; }
}
