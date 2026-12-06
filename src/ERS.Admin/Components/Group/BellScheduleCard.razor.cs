
namespace ERS.Admin.Components.Group;

public partial class BellScheduleCard
{
    private sealed record Sector(
        string Type,
        int Number,
        string Start,
        string End,
        int Duration);

    private List<Sector> Sectors { get; } = new();
}
