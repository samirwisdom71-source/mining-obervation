using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;

namespace MiningObservatory.API.notifications
{
    [Authorize]
    public class AppHub: Hub
    {
        public override async Task OnConnectedAsync()
        {
            var user = Context.User;
            if (user.IsInRole("Admin") || user.IsInRole("AccountManager"))
            {
                await Groups.AddToGroupAsync(Context.ConnectionId, "AdminsOnly");
            }

            await base.OnConnectedAsync();
        }
        public override async Task OnDisconnectedAsync(Exception? exception)
        {
            var user = Context.User;

            if (user?.Identity?.IsAuthenticated == true)
            {
                if (user.IsInRole("admin") || user.IsInRole("accountManager"))
                {
                    await Groups.RemoveFromGroupAsync(Context.ConnectionId, "AdminsOnly");
                }
            }
            await base.OnDisconnectedAsync(exception);
        }

    }
}
