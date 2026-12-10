using Asp.Versioning;
using Application.DTOs.Messages;
using Application.Exceptions;
using Application.Interfaces;
using Application.Responses;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

namespace Api.Controllers;

[ApiController]
[Authorize]
[Route("api/[controller]")]
public class MessagesController : ControllerBase
{
    private readonly IMessageService _service;

    public MessagesController(IMessageService service)
    {
        _service = service;
    }

    [HttpPost]
    public async Task<ActionResult<ApiResponse<MessageResponseDto>>> Send(SendMessageDto dto)
    {
        try
        {
            var message = await _service.SendAsync(dto);
            return StatusCode(StatusCodes.Status201Created, new ApiResponse<MessageResponseDto>
            {
                StatusCode = 201,
                Message = "Сообщение отправлено",
                Data = message
            });
        }
        catch (MessageRequestException exception)
        {
            return CreateErrorResponse<MessageResponseDto>(exception);
        }
    }

    [HttpGet("{userId:int}")]
    public async Task<ActionResult<ApiResponse<List<MessageConversationDto>>>> GetConversations(int userId)
    {
        try
        {
            var conversations = await _service.GetConversationsAsync(userId);
            return Ok(new ApiResponse<List<MessageConversationDto>>
            {
                StatusCode = 200,
                Message = "Диалоги получены",
                Data = conversations
            });
        }
        catch (MessageRequestException exception)
        {
            return CreateErrorResponse<List<MessageConversationDto>>(exception);
        }
    }

    [HttpGet("{userId:int}/{otherUserId:int}/{adId:int}")]
    public async Task<ActionResult<ApiResponse<List<MessageResponseDto>>>> GetHistory(
        int userId,
        int otherUserId,
        int adId)
    {
        try
        {
            var messages = await _service.GetHistoryAsync(userId, otherUserId, adId);
            return Ok(new ApiResponse<List<MessageResponseDto>>
            {
                StatusCode = 200,
                Message = "История переписки получена",
                Data = messages
            });
        }
        catch (MessageRequestException exception)
        {
            return CreateErrorResponse<List<MessageResponseDto>>(exception);
        }
    }

    [HttpPut("read/{userId:int}/{otherUserId:int}/{adId:int}")]
    public async Task<ActionResult<ApiResponse<int>>> MarkAsRead(
        int userId,
        int otherUserId,
        int adId)
    {
        try
        {
            var updatedCount = await _service.MarkAsReadAsync(userId, otherUserId, adId);
            return Ok(new ApiResponse<int>
            {
                StatusCode = 200,
                Message = "Сообщения отмечены как прочитанные",
                Data = updatedCount
            });
        }
        catch (MessageRequestException exception)
        {
            return CreateErrorResponse<int>(exception);
        }
    }

    private ActionResult<ApiResponse<T>> CreateErrorResponse<T>(MessageRequestException exception)
    {
        var response = new ApiResponse<T>
        {
            StatusCode = exception.IsNotFound ? 404 : 400,
            Message = exception.Message
        };

        return exception.IsNotFound ? NotFound(response) : BadRequest(response);
    }
}
