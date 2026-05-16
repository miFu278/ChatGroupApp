using ChatGroupApp.Server.Data;

namespace ChatGroupApp.Server.Repositories;

/// <summary>Thread-safe repository — creates a new DbContext per call.</summary>
public class MessageRepository(string connectionString)
{
    public void Save(string groupName, string username, string content, DateTime sentAt)
    {
        using var ctx = new ChatDbContext(connectionString);
        ctx.Messages.Add(new MessageEntity
        {
            GroupName = groupName,
            Username  = username,
            Content   = content,
            SentAt    = sentAt
        });
        ctx.SaveChanges();
    }

    /// <summary>Returns last <paramref name="limit"/> messages, oldest first.</summary>
    public List<MessageEntity> GetHistory(string groupName, int limit = 50)
    {
        using var ctx = new ChatDbContext(connectionString);
        return ctx.Messages
                  .Where(m => m.GroupName == groupName)
                  .OrderByDescending(m => m.SentAt)
                  .Take(limit)
                  .OrderBy(m => m.SentAt)
                  .ToList();
    }
}
