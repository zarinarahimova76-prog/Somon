using Domain.Entities;

namespace Domain.Interfaces;

public interface IMessageRepository
{
    Task<Message> CreateAsync(Message message);
    Task<List<Message>> GetLatestMessagesByUserIdAsync(int userId);
    Task<List<Message>> GetHistoryAsync(int userId, int otherUserId, int adId);
    Task<int> MarkAsReadAsync(int userId, int otherUserId, int adId);
}
