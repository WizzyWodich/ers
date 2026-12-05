using Microsoft.JSInterop;

namespace ERS.Admin.Services;

public enum AdminStartPage
{
    Schedule,
    WeekDesk,
    Overrides
}

public enum AdminTimeFormat
{
    TwentyFourHour,
    TwelveHour
}

public sealed record AdminSettings
{
    public AdminStartPage StartPage { get; init; } = AdminStartPage.Schedule;
    public AdminTimeFormat TimeFormat { get; init; } = AdminTimeFormat.TwentyFourHour;
    public bool ScheduleNotifications { get; init; } = true;
    public bool OverrideNotifications { get; init; } = true;
    public bool ShowCancelledPairs { get; init; } = true;
}

public sealed class AdminSettingsService(IJSRuntime js)
{
    private const string StartPageKey = "ers-start-page";
    private const string TimeFormatKey = "ers-time-format";
    private const string ScheduleNotificationsKey = "ers-schedule-notifications";
    private const string OverrideNotificationsKey = "ers-override-notifications";
    private const string ShowCancelledPairsKey = "ers-show-cancelled";

    public async Task<AdminSettings> LoadAsync()
    {
        return new AdminSettings
        {
            StartPage = await ReadEnumAsync(StartPageKey, AdminStartPage.Schedule),
            TimeFormat = await ReadEnumAsync(TimeFormatKey, AdminTimeFormat.TwentyFourHour),
            ScheduleNotifications = await ReadBoolAsync(ScheduleNotificationsKey, true),
            OverrideNotifications = await ReadBoolAsync(OverrideNotificationsKey, true),
            ShowCancelledPairs = await ReadBoolAsync(ShowCancelledPairsKey, true)
        };
    }

    public string GetRoute(AdminStartPage startPage) => startPage switch
    {
        AdminStartPage.WeekDesk => "/week-desk",
        AdminStartPage.Overrides => "/overrides",
        _ => "/"
    };

    public async Task SaveAsync(AdminSettings settings)
    {
        await js.InvokeVoidAsync("localStorage.setItem", StartPageKey, settings.StartPage.ToString());
        await js.InvokeVoidAsync("localStorage.setItem", TimeFormatKey, settings.TimeFormat.ToString());
        await js.InvokeVoidAsync("localStorage.setItem", ScheduleNotificationsKey, settings.ScheduleNotifications ? "true" : "false");
        await js.InvokeVoidAsync("localStorage.setItem", OverrideNotificationsKey, settings.OverrideNotifications ? "true" : "false");
        await js.InvokeVoidAsync("localStorage.setItem", ShowCancelledPairsKey, settings.ShowCancelledPairs ? "true" : "false");
    }

    private async Task<TEnum> ReadEnumAsync<TEnum>(string key, TEnum defaultValue)
        where TEnum : struct, Enum
    {
        var value = await js.InvokeAsync<string>("localStorage.getItem", key);
        return Enum.TryParse<TEnum>(value, out var parsed) ? parsed : defaultValue;
    }

    private async Task<bool> ReadBoolAsync(string key, bool defaultValue)
    {
        var value = await js.InvokeAsync<string>("localStorage.getItem", key);
        return value is null ? defaultValue : bool.TryParse(value, out var parsed) && parsed;
    }
}
