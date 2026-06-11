namespace ChatApp.Domain.Entities;

public class Message
{
    public string Id { get; set; } = Guid.NewGuid().ToString();
    public string Content { get; set; } = string.Empty;
    public DateTime SentAt { get; set; } = DateTime.UtcNow;
    public string? FileUrl { get; set; } // Nếu tin nhắn có file đính kèm

    // Foreign Keys
    public string SenderId { get; set; } = string.Empty;
    public User Sender { get; set; } = null!;

    public string ChatRoomId { get; set; } = string.Empty;
    public ChatRoom ChatRoom { get; set; } = null!;
}
