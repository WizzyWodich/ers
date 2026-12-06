
namespace ERS.Admin.Components.Shared;

public partial class CalendarSwitcher
{
    [Parameter] public bool ShowMonth { get; set; }
    [Parameter] public EventCallback<bool> OnToggle { get; set; }
}
