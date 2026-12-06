
namespace ERS.Admin.Components.Shared;

public partial class SettingToggle
{
    [Parameter, EditorRequired] public string LabelKey { get; set; } = "";
    [Parameter] public string? HintKey { get; set; }
    [Parameter] public bool IsOn { get; set; }
    [Parameter] public bool Disabled { get; set; }
    [Parameter] public EventCallback OnToggle { get; set; }

    private Task Toggle() => OnToggle.InvokeAsync();
}
