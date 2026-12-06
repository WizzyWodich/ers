
namespace ERS.Admin.Components.Shared;

public partial class ProfileMenu : IDisposable
{
    [Parameter] public bool IsCollapsed { get; set; }
    [Inject] private AdminSessionService Session { get; set; } = default!;

    protected override void OnInitialized()
    {
        Session.Changed += OnSessionChanged;
    }

    private void OpenSettings()
    {
        Navigation.NavigateTo("/settings");
    }

    private async Task SignOut()
    {
        await Session.SignOutAsync();
        Navigation.NavigateTo("/login", forceLoad: true);
    }

    private void OnSessionChanged()
    {
        InvokeAsync(StateHasChanged);
    }

    public void Dispose()
    {
        Session.Changed -= OnSessionChanged;
    }
}
