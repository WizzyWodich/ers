
namespace ERS.Admin.Components.Pages;

public partial class Settings : ComponentBase, IDisposable
{
    private AdminStartPage StartPage { get; set; } = AdminStartPage.Schedule;
    private AdminTimeFormat TimeFormat { get; set; } = AdminTimeFormat.TwentyFourHour;
    private bool ScheduleNotifications { get; set; } = true;
    private bool OverrideNotifications { get; set; } = true;
    private bool ShowCancelled { get; set; } = true;
    private bool _saved;

    protected override void OnInitialized()
    {
        L.OnChange += OnLanguageChanged;
    }

    protected override async Task OnAfterRenderAsync(bool firstRender)
    {
        if (!firstRender) return;

        var settings = await SettingsService.LoadAsync();
        StartPage = settings.StartPage;
        TimeFormat = settings.TimeFormat;
        ScheduleNotifications = settings.ScheduleNotifications;
        OverrideNotifications = settings.OverrideNotifications;
        ShowCancelled = settings.ShowCancelledPairs;
        StateHasChanged();
    }

    private async Task SetTimeFormat(AdminTimeFormat format)
    {
        TimeFormat = format;
        await SaveSettings();
    }

    private Task ToggleScheduleNotifications() =>
        ToggleSetting(() => ScheduleNotifications = !ScheduleNotifications);

    private Task ToggleOverrideNotifications() =>
        ToggleSetting(() => OverrideNotifications = !OverrideNotifications);

    private Task ToggleShowCancelled() =>
        ToggleSetting(() => ShowCancelled = !ShowCancelled);

    private async Task ToggleSetting(Action toggle)
    {
        toggle();
        await SaveSettings();
    }

    private async Task SaveSettings()
    {
        var settings = new AdminSettings
        {
            StartPage = StartPage,
            TimeFormat = TimeFormat,
            ScheduleNotifications = ScheduleNotifications,
            OverrideNotifications = OverrideNotifications,
            ShowCancelledPairs = ShowCancelled
        };

        await SettingsService.SaveAsync(settings);
        await ShowSaved();
    }

    private async Task ShowSaved()
    {
        _saved = true;
        StateHasChanged();
        await Task.Delay(1400);
        _saved = false;
        await InvokeAsync(StateHasChanged);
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
