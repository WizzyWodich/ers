
namespace ERS.Admin.Components.Group;

public partial class BreakRow
{
    [Parameter, EditorRequired] public string Time { get; set; } = "";
    [Parameter, EditorRequired] public int Duration { get; set; }

    [Parameter] public string Type { get; set; } = "Small";
}
