using ChatApp.Application.Interfaces;
using Microsoft.AspNetCore.SignalR;

namespace ChatApp.Web.Hubs;

public class ChatHub : Hub
{
    private readonly ICurrentUserService _currentUserService;

    public ChatHub(ICurrentUserService currentUserService)
    {
        _currentUserService = currentUserService;
    }

    public async Task JoinRoom(string roomId)
    {
        await Groups.AddToGroupAsync(Context.ConnectionId, roomId);
        
        var userId = _currentUserService.UserId ?? "Unknown";
        await Clients.Group(roomId).SendAsync("UserJoined", userId);
    }

    public async Task LeaveRoom(string roomId)
    {
        var userId = _currentUserService.UserId ?? "Unknown";
        await Clients.Group(roomId).SendAsync("UserLeft", userId);
        await Groups.RemoveFromGroupAsync(Context.ConnectionId, roomId);
    }

    public async Task SendMessage(string roomId, string content)
    {
        var userId = _currentUserService.UserId ?? "Unknown";
        var message = new ChatApp.Domain.Entities.Message
        {
            Id = Guid.NewGuid().ToString(),
            Content = content,
            SenderId = userId,
            ChatRoomId = roomId,
            SentAt = DateTime.UtcNow
        };
        await Clients.Group(roomId).SendAsync("ReceiveMessage", message);
    }
}
