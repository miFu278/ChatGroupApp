using Microsoft.EntityFrameworkCore;
using ChatGroupApp.Server.Data;

namespace ChatGroupApp.Server.Data;

public class ChatDbContext : DbContext
{
    private readonly string _connectionString;

    public ChatDbContext(string connectionString)
    {
        _connectionString = connectionString;
    }

    public DbSet<MessageEntity> Messages { get; set; }
    public DbSet<GroupEntity>   Groups   { get; set; }
    public DbSet<UserEntity>    Users    { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder options)
    {
        options.UseSqlite(_connectionString);
        // Suppress EF Core logging noise in console
        options.LogTo(_ => { }, Microsoft.Extensions.Logging.LogLevel.None);
    }

    protected override void OnModelCreating(ModelBuilder model)
    {
        model.Entity<MessageEntity>()
             .HasIndex(m => m.GroupName);   // speed up per-group queries

        model.Entity<GroupEntity>()
             .HasIndex(g => g.Name)
             .IsUnique();

        model.Entity<UserEntity>()
             .HasIndex(u => u.Username)
             .IsUnique();
    }
}
