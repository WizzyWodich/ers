namespace ERS.Admin.Components.Pages;

public partial class Login : IDisposable
{
    private string Email { get; set; } = "";
    private string Password { get; set; } = "";
    private AdminRole Role { get; set; } = AdminRole.Dispatcher;

    private bool CanSignIn =>
        !string.IsNullOrWhiteSpace(Email)
        && !string.IsNullOrWhiteSpace(Password);

    protected override void OnInitialized()
    {
        L.OnChange += OnLanguageChanged;
    }

    private void SetRole(AdminRole role)
    {
        Role = role;
    }

    private async Task SignIn()
    {
        await Session.SignInAsync(Role);
        Navigation.NavigateTo("/");
    }

    private void OnLanguageChanged()
    {
        InvokeAsync(StateHasChanged);
    }

    public void Dispose()
    {
        L.OnChange -= OnLanguageChanged;
    }
}
