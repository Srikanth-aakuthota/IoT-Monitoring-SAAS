using DeviceFleet.Application.Interfaces;
using Microsoft.AspNetCore.SignalR;

namespace DeviceFleet.API.Hubs;

public class DeviceStatusHub : Hub
{
    private readonly IDeviceService _deviceService;

    public DeviceStatusHub(IDeviceService deviceService)
    {
        _deviceService = deviceService;
    }

    public override async Task OnConnectedAsync()
    {
        var organizationId = Context.User?.FindFirst("OrganizationId")?.Value;
        if (!string.IsNullOrEmpty(organizationId))
        {
            await Groups.AddToGroupAsync(Context.ConnectionId, $"org_{organizationId}");
        }
        await base.OnConnectedAsync();
    }

    public override async Task OnDisconnectedAsync(Exception? exception)
    {
        var organizationId = Context.User?.FindFirst("OrganizationId")?.Value;
        if (!string.IsNullOrEmpty(organizationId))
        {
            await Groups.RemoveFromGroupAsync(Context.ConnectionId, $"org_{organizationId}");
        }
        await base.OnDisconnectedAsync(exception);
    }

    public async Task SendHeartbeat(string deviceId)
    {
        await _deviceService.UpdateHeartbeatAsync(deviceId);
        
        var organizationId = Context.User?.FindFirst("OrganizationId")?.Value;
        if (!string.IsNullOrEmpty(organizationId))
        {
            await Clients.Group($"org_{organizationId}").SendAsync("DeviceHeartbeat", new
            {
                DeviceId = deviceId,
                Timestamp = DateTime.UtcNow
            });
        }
    }

    public async Task SubscribeToDevice(string deviceId)
    {
        await Groups.AddToGroupAsync(Context.ConnectionId, $"device_{deviceId}");
    }

    public async Task UnsubscribeFromDevice(string deviceId)
    {
        await Groups.RemoveFromGroupAsync(Context.ConnectionId, $"device_{deviceId}");
    }
}
