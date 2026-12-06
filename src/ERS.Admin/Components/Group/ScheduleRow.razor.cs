
namespace ERS.Admin.Components.Group;

public partial class ScheduleRow
{
    [Parameter] public int Number { get; set; }
    [Parameter] public string Start { get; set; } = "";
    [Parameter] public string End { get; set; } = "";
    [Parameter] public string Subject { get; set; } = "";
    [Parameter] public string Teacher { get; set; } = "";
    [Parameter] public string? OldTeacher { get; set; }
    [Parameter] public string Room { get; set; } = "";

    [Parameter] public string Status { get; set; } = "Normal";

    [Parameter] public bool IsDraft { get; set; }
    [Parameter] public EventCallback OnEdit { get; set; }

    private bool IsCancelled => Status == "Cancelled";
    private bool IsSubstituted => Status == "Substituted";
}
