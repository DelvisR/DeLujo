using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Authorization;

namespace CajaMenu.States;

public class AuthenticationSettings
{
    public int CookieExpirationMinutes { get; set; }
}

public class AuthenticationMonitorService : IAsyncDisposable
{
    private readonly AuthenticationStateProvider _authProvider;
    private readonly NavigationManager _navigation;
    private readonly PeriodicTimer _timer;
    private readonly CancellationTokenSource _cts = new();
    private readonly TimeSpan _checkInterval = TimeSpan.FromMinutes(1);

    public AuthenticationMonitorService(AuthenticationStateProvider authProvider, NavigationManager navigation)
    {
        _authProvider = authProvider;
        _navigation = navigation;
        _timer = new PeriodicTimer(_checkInterval);
        _ = MonitorAuthAsync();
    }

    private async Task MonitorAuthAsync()
    {
        while (await _timer.WaitForNextTickAsync(_cts.Token))
        {
            var authState = await _authProvider.GetAuthenticationStateAsync();
            var user = authState.User;

            if (!user.Identity.IsAuthenticated)
            {
                _navigation.NavigateTo("/login", forceLoad: true);
                break;
            }
        }
    }

    public async ValueTask DisposeAsync()
    {
        await _cts.CancelAsync();
        _timer.Dispose();
        await Task.CompletedTask;
    }
}