
namespace ERS.Admin.Components.Layout;

public partial class NotFoundRedirect
{
    protected override void OnInitialized()
    {
        Nav.NavigateTo("/not-found", replace: true);
    }
}
