using Microsoft.JSInterop;

namespace ERS.Admin.Services;

public enum AdminRole
{
    Dispatcher,
    Administrator
}

[Flags]
public enum AdminPermission
{
    None = 0,
    ManageSchedule = 1,
    ManageDispatchers = 2,
    ManageSystemSettings = 4
}

public sealed class AdminSessionService(IJSRuntime js)
{
    private const string RoleKey = "ers-admin-role";
    private const string AuthKey = "ers-admin-authenticated";

    public AdminRole Role { get; private set; } = AdminRole.Dispatcher;
    public bool IsAuthenticated { get; private set; }
    public AdminPermission Permissions => Role switch
    {
        AdminRole.Dispatcher => AdminPermission.ManageSchedule,
        AdminRole.Administrator => AdminPermission.ManageSchedule
                                  | AdminPermission.ManageDispatchers
                                  | AdminPermission.ManageSystemSettings,
        _ => AdminPermission.None
    };

    public bool Can(AdminPermission permission) =>
        IsAuthenticated && (Permissions & permission) == permission;

    public event Action? Changed;

    public async Task InitializeAsync()
    {
        var authenticated = await js.InvokeAsync<string>("localStorage.getItem", AuthKey);
        var role = await js.InvokeAsync<string>("localStorage.getItem", RoleKey);

        IsAuthenticated = authenticated == "true";
        Role = Enum.TryParse<AdminRole>(role, out var parsed) ? parsed : AdminRole.Dispatcher;
        Changed?.Invoke();
    }

    public async Task SignInAsync(AdminRole role)
    {
        Role = role;
        IsAuthenticated = true;
        await js.InvokeVoidAsync("localStorage.setItem", RoleKey, role.ToString());
        await js.InvokeVoidAsync("localStorage.setItem", AuthKey, "true");
        Changed?.Invoke();
    }

    public async Task SignOutAsync()
    {
        Role = AdminRole.Dispatcher;
        IsAuthenticated = false;
        await js.InvokeVoidAsync("localStorage.removeItem", RoleKey);
        await js.InvokeVoidAsync("localStorage.removeItem", AuthKey);
        Changed?.Invoke();
    }
}
