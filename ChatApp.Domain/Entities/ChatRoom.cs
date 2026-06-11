namespace ChatApp.Domain.Entities;

public class ChatRoom
{
    public string Id { get; set; } = Guid.NewGuid().ToString();
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public bool IsPrivate { get; set; } // true cho chat 1-1, false cho group
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // Navigation
    public ICollection<ChatRoomParticipant> Participants { get; set; } = new List<ChatRoomParticipant>();
    public ICollection<Message> Messages { get; set; } = new List<Message>();
}
