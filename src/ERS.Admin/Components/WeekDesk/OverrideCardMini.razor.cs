
namespace ERS.Admin.Components.WeekDesk;

public partial class OverrideCardMini
{
    [Parameter, EditorRequired] public WeekDeskPage.OverrideItem Item { get; set; } = default!;

    [Parameter] public EventCallback OnRemove { get; set; }
    [Parameter] public EventCallback OnDuplicate { get; set; }
}
