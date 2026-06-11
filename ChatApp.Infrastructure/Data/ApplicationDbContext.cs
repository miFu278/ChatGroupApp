using ChatApp.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace ChatApp.Infrastructure.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
    {
    }

    public DbSet<User> Users { get; set; } = null!;
    public DbSet<ChatRoom> ChatRooms { get; set; } = null!;
    public DbSet<Message> Messages { get; set; } = null!;
    public DbSet<ChatRoomParticipant> ChatRoomParticipants { get; set; } = null!;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<ChatRoomParticipant>()
            .HasKey(cp => new { cp.UserId, cp.ChatRoomId });

        modelBuilder.Entity<ChatRoomParticipant>()
            .HasOne(cp => cp.User)
            .WithMany(u => u.Participations)
            .HasForeignKey(cp => cp.UserId);

        modelBuilder.Entity<ChatRoomParticipant>()
            .HasOne(cp => cp.ChatRoom)
            .WithMany(r => r.Participants)
            .HasForeignKey(cp => cp.ChatRoomId);

        modelBuilder.Entity<Message>()
            .HasOne(m => m.Sender)
            .WithMany()
            .HasForeignKey(m => m.SenderId);

        modelBuilder.Entity<Message>()
            .HasOne(m => m.ChatRoom)
            .WithMany(r => r.Messages)
            .HasForeignKey(m => m.ChatRoomId);
    }
}
