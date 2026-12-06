
namespace ERS.Admin.Components.WeekDesk;

public partial class DayColumn
{
    [Parameter, EditorRequired] public DateOnly Day { get; set; }
    [Parameter, EditorRequired] public string DayOfWeek { get; set; } = "";
    [Parameter, EditorRequired] public List<WeekDeskPage.OverrideItem> Items { get; set; } = new();

    [Parameter] public EventCallback OnAdd { get; set; }
    [Parameter] public EventCallback<string> OnRemove { get; set; }
    [Parameter] public EventCallback<WeekDeskPage.OverrideItem> OnDuplicate { get; set; }
    [Parameter] public EventCallback OnCopyDay { get; set; }
}
