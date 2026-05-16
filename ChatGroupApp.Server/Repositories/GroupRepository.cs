using ChatGroupApp.Server.Data;

namespace ChatGroupApp.Server.Repositories;

/// <summary>Thread-safe repository — creates a new DbContext per call.</summary>
public class GroupRepository(string connectionString)
{
    /// <summary>Persists a group if it doesn't already exist.</summary>
    public void EnsureGroup(string name)
    {
        using var ctx = new ChatDbContext(connectionString);
        if (!ctx.Groups.Any(g => g.Name == name))
        {
            ctx.Groups.Add(new GroupEntity { Name = name, CreatedAt = DateTime.UtcNow });
            ctx.SaveChanges();
        }
    }

    /// <summary>Returns all persisted group names (even empty ones).</summary>
    public List<string> GetAll()
    {
        using var ctx = new ChatDbContext(connectionString);
        return ctx.Groups.OrderBy(g => g.CreatedAt).Select(g => g.Name).ToList();
    }
}
