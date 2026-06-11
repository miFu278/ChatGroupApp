using ChatApp.Application.Interfaces;
using ChatApp.Domain.Entities;
using ChatApp.Web.Hubs;
using Microsoft.AspNetCore.SignalR;

namespace ChatApp.Web.Services;

public class SignalRChatNotificationService : IChatNotificationService
{
    private readonly IHubContext<ChatHub> _hubContext;

    public SignalRChatNotificationService(IHubContext<ChatHub> hubContext)
    {
        _hubContext = hubContext;
    }

    public async Task NotifyNewMessageAsync(string roomId, Message message)
    {
        await _hubContext.Clients.Group(roomId).SendAsync("ReceiveMessage", message);
    }

    public async Task NotifyUserJoinedAsync(string roomId, User user)
    {
        await _hubContext.Clients.Group(roomId).SendAsync("UserJoined", user.DisplayName ?? user.Username);
    }

    public async Task NotifyUserLeftAsync(string roomId, string userId)
    {
        await _hubContext.Clients.Group(roomId).SendAsync("UserLeft", userId);
    }
}
