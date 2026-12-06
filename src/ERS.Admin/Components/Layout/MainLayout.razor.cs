
namespace ERS.Admin.Components.Layout;

public partial class MainLayout
{
    [Inject] private AdminSessionService Session { get; set; } = default!;
    [Inject] private NavigationManager Navigation { get; set; } = default!;
    private bool _isCollapsed = false;

    private void ToggleSidebar()
    {
        _isCollapsed = !_isCollapsed;
    }

    protected override void OnInitialized()
    {
        L.OnChange += OnLanguageChanged;
    }

    protected override async Task OnAfterRenderAsync(bool firstRender)
    {
        if (!firstRender) return;

        await Session.InitializeAsync();
        if (!Session.IsAuthenticated)
        {
            Navigation.NavigateTo("/login", replace: true);
            return;
        }

        var stored = await JS.InvokeAsync<string?>("ersAdminTheme.getStored");

        if (stored == "dark")
        {
            await JS.InvokeVoidAsync("ersAdminTheme.apply", true);
        }
        else if (string.IsNullOrEmpty(stored))
        {
            var isDark = await JS.InvokeAsync<bool>("ersAdminTheme.isSystemDark");
            if (isDark)
            {
                await JS.InvokeVoidAsync("ersAdminTheme.apply", true);
            }
        }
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
