using Domain.Entities;
using Domain.Interfaces;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories;

public class MessageRepository : IMessageRepository
{
    private readonly AppDbContext _context;

    public MessageRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<Message> CreateAsync(Message message)
    {
        _context.Messages.Add(message);
        await _context.SaveChangesAsync();
        return message;
    }

    public async Task<List<Message>> GetLatestMessagesByUserIdAsync(int userId)
    {
        var latestMessageIds = _context.Messages
            .AsNoTracking()
            .Where(m => m.SenderId == userId || m.ReceiverId == userId)
            .GroupBy(m => new
            {
                m.AdId,
                OtherUserId = m.SenderId == userId ? m.ReceiverId : m.SenderId
            })
            .Select(group => group
                .OrderByDescending(m => m.CreatedAt)
                .ThenByDescending(m => m.Id)
                .Select(m => m.Id)
                .First());

        return await _context.Messages
            .AsNoTracking()
            .Where(m => latestMessageIds.Contains(m.Id))
            .Include(m => m.Sender)
            .Include(m => m.Receiver)
            .Include(m => m.Ad)
            .OrderByDescending(m => m.CreatedAt)
            .ThenByDescending(m => m.Id)
            .ToListAsync();
    }

    public async Task<List<Message>> GetHistoryAsync(int userId, int otherUserId, int adId)
    {
        return await _context.Messages
            .AsNoTracking()
            .Where(m => m.AdId == adId &&
                ((m.SenderId == userId && m.ReceiverId == otherUserId) ||
                 (m.SenderId == otherUserId && m.ReceiverId == userId)))
            .OrderBy(m => m.CreatedAt)
            .ThenBy(m => m.Id)
            .ToListAsync();
    }

    public async Task<int> MarkAsReadAsync(int userId, int otherUserId, int adId)
    {
        return await _context.Messages
            .Where(m => m.AdId == adId &&
                m.SenderId == otherUserId &&
                m.ReceiverId == userId &&
                !m.IsRead)
            .ExecuteUpdateAsync(update => update
                .SetProperty(m => m.IsRead, true));
    }
}
