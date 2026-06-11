using ChatApp.Application.Interfaces;
using ChatApp.Domain.Entities;
using ChatApp.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace ChatApp.Infrastructure.Repositories;

public class ChatRepository : IChatRepository
{
    private readonly ApplicationDbContext _context;

    public ChatRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<ChatRoom?> GetRoomAsync(string roomId)
    {
        return await _context.ChatRooms
            .Include(r => r.Participants)
            .ThenInclude(p => p.User)
            .FirstOrDefaultAsync(r => r.Id == roomId);
    }

    public async Task<IEnumerable<ChatRoom>> GetUserRoomsAsync(string userId)
    {
        return await _context.ChatRooms
            .Where(r => r.Participants.Any(p => p.UserId == userId))
            .Include(r => r.Participants)
            .OrderByDescending(r => r.CreatedAt)
            .ToListAsync();
    }

    public async Task<IEnumerable<Message>> GetRoomMessagesAsync(string roomId, int take = 50)
    {
        return await _context.Messages
            .Include(m => m.Sender)
            .Where(m => m.ChatRoomId == roomId)
            .OrderByDescending(m => m.SentAt)
            .Take(take)
            .OrderBy(m => m.SentAt) // Re-order back to chronological
            .ToListAsync();
    }

    public async Task AddMessageAsync(Message message)
    {
        await _context.Messages.AddAsync(message);
    }

    public async Task AddRoomAsync(ChatRoom room)
    {
        await _context.ChatRooms.AddAsync(room);
    }

    public async Task AddParticipantAsync(ChatRoomParticipant participant)
    {
        await _context.ChatRoomParticipants.AddAsync(participant);
    }

    public async Task SaveChangesAsync()
    {
        await _context.SaveChangesAsync();
    }
}
