
namespace ERS.Admin.Components.Shared;

public partial class ProfileMenu
{
    [Parameter] public bool IsCollapsed { get; set; }

    private void OpenSettings()
    {
        Navigation.NavigateTo("/settings");
    }
}
