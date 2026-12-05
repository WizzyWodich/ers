using Microsoft.JSInterop;

namespace ERS.Admin.Services;

public sealed class ThemePreferenceService(IJSRuntime js)
{
    public bool IsDark { get; private set; }

    public event Action? Changed;

    public async Task InitializeAsync()
    {
        var stored = await js.InvokeAsync<string?>("ersAdminTheme.getStored");

        if (stored == "dark")
            IsDark = true;
        else if (stored == "light")
            IsDark = false;
        else
            IsDark = await js.InvokeAsync<bool>("ersAdminTheme.isSystemDark");

        await js.InvokeVoidAsync("ersAdminTheme.apply", IsDark);
    }

    public async Task SetDarkAsync(bool isDark)
    {
        if (IsDark == isDark)
            return;

        IsDark = isDark;
        await js.InvokeVoidAsync("ersAdminTheme.applySmooth", isDark);
        await js.InvokeVoidAsync("ersAdminTheme.setStored", isDark ? "dark" : "light");
        Changed?.Invoke();
    }
}
