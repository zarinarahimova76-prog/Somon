using Application.DTOs.Messages;
using Application.Exceptions;
using Application.Interfaces;
using Domain.Entities;
using Domain.Interfaces;

namespace Application.Services;

public class MessageService : IMessageService
{
    private readonly IMessageRepository _messageRepository;
    private readonly IUserRepository _userRepository;
    private readonly IAdRepository _adRepository;

    public MessageService(
        IMessageRepository messageRepository,
        IUserRepository userRepository,
        IAdRepository adRepository)
    {
        _messageRepository = messageRepository;
        _userRepository = userRepository;
        _adRepository = adRepository;
    }

    public async Task<MessageResponseDto> SendAsync(SendMessageDto dto)
    {
        if (dto.SenderId <= 0 || dto.ReceiverId <= 0 || dto.AdId <= 0)
            throw new MessageRequestException("SenderId, ReceiverId и AdId должны быть положительными числами.");

        if (string.IsNullOrWhiteSpace(dto.Text))
            throw new MessageRequestException("Текст сообщения не может быть пустым.");

        if (dto.SenderId == dto.ReceiverId)
            throw new MessageRequestException("Нельзя отправить сообщение самому себе.");

        var sender = await _userRepository.GetByIdAsync(dto.SenderId);
        if (sender == null)
            throw new MessageRequestException("Отправитель не найден.", isNotFound: true);

        if (await _userRepository.GetByIdAsync(dto.ReceiverId) == null)
            throw new MessageRequestException("Получатель не найден.", isNotFound: true);

        if (await _adRepository.GetByIdAsync(dto.AdId) == null)
            throw new MessageRequestException("Активное объявление не найдено.", isNotFound: true);

        var message = await _messageRepository.CreateAsync(new Message
        {
            SenderId = dto.SenderId,
            ReceiverId = dto.ReceiverId,
            AdId = dto.AdId,
            Text = dto.Text.Trim(),
            CreatedAt = DateTime.UtcNow,
            IsRead = false
        });

        return MapToDto(message);
    }

    public async Task<List<MessageConversationDto>> GetConversationsAsync(int userId)
    {
        ValidatePositiveIds(userId);
        if (await _userRepository.GetByIdAsync(userId) == null)
            throw new MessageRequestException("Пользователь не найден.", isNotFound: true);

        var latestMessages = await _messageRepository.GetLatestMessagesByUserIdAsync(userId);
        return latestMessages.Select(message =>
        {
            var otherUser = message.SenderId == userId ? message.Receiver : message.Sender;
            return new MessageConversationDto
            {
                OtherUserId = otherUser.Id,
                OtherUserName = otherUser.FullName,
                AdId = message.AdId,
                AdTitle = message.Ad.Title,
                LastMessage = message.Text,
                LastMessageAt = message.CreatedAt
            };
        }).ToList();
    }

    public async Task<List<MessageResponseDto>> GetHistoryAsync(
        int userId,
        int otherUserId,
        int adId)
    {
        ValidatePositiveIds(userId, otherUserId, adId);
        if (await _userRepository.GetByIdAsync(userId) == null ||
            await _userRepository.GetByIdAsync(otherUserId) == null)
            throw new MessageRequestException("Один из пользователей не найден.", isNotFound: true);

        var messages = await _messageRepository.GetHistoryAsync(userId, otherUserId, adId);
        return messages.Select(MapToDto).ToList();
    }

    public async Task<int> MarkAsReadAsync(int userId, int otherUserId, int adId)
    {
        ValidatePositiveIds(userId, otherUserId, adId);
        if (await _userRepository.GetByIdAsync(userId) == null ||
            await _userRepository.GetByIdAsync(otherUserId) == null)
            throw new MessageRequestException("Один из пользователей не найден.", isNotFound: true);

        return await _messageRepository.MarkAsReadAsync(userId, otherUserId, adId);
    }

    private static void ValidatePositiveIds(params int[] ids)
    {
        if (ids.Any(id => id <= 0))
            throw new MessageRequestException("Идентификаторы должны быть положительными числами.");
    }

    private static MessageResponseDto MapToDto(Message message)
    {
        return new MessageResponseDto
        {
            Id = message.Id,
            SenderId = message.SenderId,
            ReceiverId = message.ReceiverId,
            AdId = message.AdId,
            Text = message.Text,
            CreatedAt = message.CreatedAt,
            IsRead = message.IsRead
        };
    }
}
