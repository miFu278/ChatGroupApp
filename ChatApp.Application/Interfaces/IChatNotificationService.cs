using ChatApp.Domain.Entities;

namespace ChatApp.Application.Interfaces;

public interface IChatNotificationService
{
    Task NotifyNewMessageAsync(string roomId, Message message);
    Task NotifyUserJoinedAsync(string roomId, User user);
    Task NotifyUserLeftAsync(string roomId, string userId);
}
