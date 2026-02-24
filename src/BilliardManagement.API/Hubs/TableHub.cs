using Microsoft.AspNetCore.SignalR;

namespace BilliardManagement.API.Hubs;

public class TableHub : Hub
{
    public async Task JoinTableGroup(string tableId)
    {
        await Groups.AddToGroupAsync(Context.ConnectionId, $"table-{tableId}");
    }

    public async Task LeaveTableGroup(string tableId)
    {
        await Groups.RemoveFromGroupAsync(Context.ConnectionId, $"table-{tableId}");
    }
}
