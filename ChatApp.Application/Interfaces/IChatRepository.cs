using ChatApp.Domain.Entities;

namespace ChatApp.Application.Interfaces;

public interface IChatRepository
{
    Task<ChatRoom?> GetRoomAsync(string roomId);
    Task<IEnumerable<ChatRoom>> GetUserRoomsAsync(string userId);
    Task<IEnumerable<Message>> GetRoomMessagesAsync(string roomId, int take = 50);
    Task AddMessageAsync(Message message);
    Task AddRoomAsync(ChatRoom room);
    Task AddParticipantAsync(ChatRoomParticipant participant);
    Task SaveChangesAsync();
}
