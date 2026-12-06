
namespace ERS.Admin.Components.Shared;

public partial class ThemeToggle
{
    [Parameter] public bool Compact { get; set; }

    private bool isDarkMode;

    protected override void OnInitialized()
    {
        ThemePreference.Changed += OnThemeChanged;
    }

    protected override async Task OnAfterRenderAsync(bool firstRender)
    {
        if (!firstRender) return;

        await ThemePreference.InitializeAsync();
        isDarkMode = ThemePreference.IsDark;
        StateHasChanged();
    }

    private async Task ToggleTheme()
    {
        await ThemePreference.SetDarkAsync(!ThemePreference.IsDark);
    }

    private void OnThemeChanged()
    {
        isDarkMode = ThemePreference.IsDark;
        InvokeAsync(StateHasChanged);
    }

    public void Dispose()
    {
        ThemePreference.Changed -= OnThemeChanged;
    }
}
