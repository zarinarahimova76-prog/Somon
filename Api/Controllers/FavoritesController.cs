using Asp.Versioning;
using Application.DTOs.Favorites;
using Application.Interfaces;
using Application.Responses;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

namespace Api.Controllers;

[ApiController]
[Authorize]
[Route("api/[controller]")]
public class FavoritesController : ControllerBase
{
    private readonly IFavoriteService _service;

    public FavoritesController(IFavoriteService service)
    {
        _service = service;
    }

    [HttpGet("{userId:int}")]
    public async Task<ActionResult<ApiResponse<List<FavoriteAdResponseDto>>>> GetByUserId(int userId)
    {
        var favorites = await _service.GetByUserIdAsync(userId);
        if (favorites == null)
        {
            return NotFound(new ApiResponse<List<FavoriteAdResponseDto>>
            {
                StatusCode = 404,
                Message = "Пользователь не найден"
            });
        }

        return Ok(new ApiResponse<List<FavoriteAdResponseDto>>
        {
            StatusCode = 200,
            Message = "Избранное получено",
            Data = favorites
        });
    }

    [HttpPost]
    public async Task<ActionResult<ApiResponse<bool>>> Add(AddFavoriteDto dto)
    {
        var result = await _service.AddAsync(dto.UserId, dto.AdId);

        if (result == FavoriteAddResult.UserNotFound)
        {
            return NotFound(new ApiResponse<bool>
            {
                StatusCode = 404,
                Message = "Пользователь не найден",
                Data = false
            });
        }

        if (result == FavoriteAddResult.AdNotFound)
        {
            return NotFound(new ApiResponse<bool>
            {
                StatusCode = 404,
                Message = "Активное объявление не найдено",
                Data = false
            });
        }

        if (result == FavoriteAddResult.AlreadyExists)
        {
            return Conflict(new ApiResponse<bool>
            {
                StatusCode = 409,
                Message = "Это объявление уже добавлено в избранное",
                Data = false
            });
        }

        return StatusCode(StatusCodes.Status201Created, new ApiResponse<bool>
        {
            StatusCode = 201,
            Message = "Объявление добавлено в избранное",
            Data = true
        });
    }

    [HttpDelete("{userId:int}/{adId:int}")]
    public async Task<ActionResult<ApiResponse<bool>>> Remove(int userId, int adId)
    {
        var removed = await _service.RemoveAsync(userId, adId);
        if (!removed)
        {
            return NotFound(new ApiResponse<bool>
            {
                StatusCode = 404,
                Message = "Запись избранного не найдена",
                Data = false
            });
        }

        return Ok(new ApiResponse<bool>
        {
            StatusCode = 200,
            Message = "Объявление удалено из избранного",
            Data = true
        });
    }
}
