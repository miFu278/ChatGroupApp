namespace ChatApp.Domain.Entities;

public class ChatRoomParticipant
{
    public string UserId { get; set; } = string.Empty;
    public User User { get; set; } = null!;

    public string ChatRoomId { get; set; } = string.Empty;
    public ChatRoom ChatRoom { get; set; } = null!;

    public DateTime JoinedAt { get; set; } = DateTime.UtcNow;
}
