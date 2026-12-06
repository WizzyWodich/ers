
namespace ERS.Admin.Components.Shared;

public partial class LanguageSwitcher
{
    [Parameter] public bool Compact { get; set; }

    protected override void OnInitialized()
    {
        L.OnChange += OnLanguageChanged;
    }

    protected override async Task OnAfterRenderAsync(bool firstRender)
    {
        if (!firstRender) return;

        var stored = await JS.InvokeAsync<string?>("localStorage.getItem", "ers-lang");

        if (!string.IsNullOrEmpty(stored))
        {
            L.SetLanguage(Localizer.ParseLanguage(stored));
        }
        else
        {
            var browserLang = await JS.InvokeAsync<string>("ersAdminTheme.getBrowserLanguage");

            if (browserLang.StartsWith("uk", StringComparison.OrdinalIgnoreCase))
                L.SetLanguage(Language.Uk);
            else
                L.SetLanguage(Language.En);
        }

        StateHasChanged();
    }

    private async Task ToggleLanguage()
    {
        var next = L.Current == Language.En ? Language.Uk : Language.En;
        await SetLang(next);
    }

    private async Task SetLang(Language lang)
    {
        if (L.Current == lang) return;

        await JS.InvokeVoidAsync("ersLoader.show");
        await Task.Delay(250);

        L.SetLanguage(lang);
        await JS.InvokeVoidAsync("localStorage.setItem", "ers-lang", Localizer.GetLanguageCode(lang));

        await Task.Delay(150);
        await JS.InvokeVoidAsync("ersLoader.hide");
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
