using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ChatGroupApp.Server.Data;

[Table("Messages")]
public class MessageEntity
{
    [Key]
    public int Id { get; set; }

    [Required]
    public string GroupName { get; set; } = "";

    [Required]
    public string Username { get; set; } = "";

    [Required]
    public string Content { get; set; } = "";

    public DateTime SentAt { get; set; } = DateTime.UtcNow;
}

[Table("Groups")]
public class GroupEntity
{
    [Key]
    public int Id { get; set; }

    [Required]
    public string Name { get; set; } = "";

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}

[Table("Users")]
public class UserEntity
{
    [Key]
    public int Id { get; set; }

    [Required]
    public string Username { get; set; } = "";

    [Required]
    public string PasswordHash { get; set; } = "";

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
