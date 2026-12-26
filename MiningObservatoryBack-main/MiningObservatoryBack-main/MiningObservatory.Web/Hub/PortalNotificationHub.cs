using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;
using MiningObservatory.Web.Infrastructure;

namespace MiningObservatory.Web.Hub;

[Authorize(Policy = AuthPolicies.PortalAccess)]
public sealed class PortalNotificationHub : Microsoft.AspNetCore.SignalR.Hub
{
    public override async Task OnConnectedAsync()
    {
        if (Context.User?.IsInRole(AuthRoles.Admin) == true
            || Context.User?.IsInRole(AuthRoles.DataEntry) == true
            || Context.User?.IsInRole(AuthRoles.University) == true
            || Context.User?.IsInRole(AuthRoles.CRU) == true)
            await Groups.AddToGroupAsync(Context.ConnectionId, PortalNotificationGroups.Admins);
        await base.OnConnectedAsync();
    }

    public override async Task OnDisconnectedAsync(Exception? exception)
    {
        await Groups.RemoveFromGroupAsync(Context.ConnectionId, PortalNotificationGroups.Admins);
        await base.OnDisconnectedAsync(exception);
    }
}

public static class PortalNotificationGroups
{
    public const string Admins = "PortalAdmins";
}
