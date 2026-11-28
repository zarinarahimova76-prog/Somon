using Application.DTOs.Messages;

namespace Application.Interfaces;

public interface IMessageService
{
    Task<MessageResponseDto> SendAsync(SendMessageDto dto);
    Task<List<MessageConversationDto>> GetConversationsAsync(int userId);
    Task<List<MessageResponseDto>> GetHistoryAsync(int userId, int otherUserId, int adId);
    Task<int> MarkAsReadAsync(int userId, int otherUserId, int adId);
}
