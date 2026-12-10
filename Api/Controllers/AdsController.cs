using Asp.Versioning;
using Application.DTOs.Ads;
using Application.Exceptions;
using Application.Interfaces;
using Application.Responses;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

namespace Api.Controllers;

[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/[controller]")]
public class AdsController : ControllerBase
{
    private readonly IAdService _service;

    public AdsController(IAdService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<ActionResult<ApiResponse<object>>> GetAll(
        [FromQuery] AdFilterDto filter)
    {
        var result = await _service.GetFilteredAsync(filter);

        return Ok(new ApiResponse<object>
        {
            StatusCode = 200,
            Message = "Объявления получены",
            Data = result
        });
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<ApiResponse<AdResponseDto>>> GetById(int id)
    {
        var ad = await _service.GetByIdAsync(id);

        if (ad == null)
        {
            return NotFound(new ApiResponse<AdResponseDto>
            {
                StatusCode = 404,
                Message = "Объявление не найдено"
            });
        }

        return Ok(new ApiResponse<AdResponseDto>
        {
            StatusCode = 200,
            Message = "Объявление найдено",
            Data = ad
        });
    }

    [HttpGet("user/{userId:int}")]
    public async Task<ActionResult<ApiResponse<List<UserAdResponseDto>>>> GetByUserId(int userId)
    {
        var ads = await _service.GetByUserIdAsync(userId);
        if (ads == null)
        {
            return NotFound(new ApiResponse<List<UserAdResponseDto>>
            {
                StatusCode = 404,
                Message = "Пользователь не найден"
            });
        }

        return Ok(new ApiResponse<List<UserAdResponseDto>>
        {
            StatusCode = 200,
            Message = "Объявления пользователя получены",
            Data = ads
        });
    }

    [HttpPost]
    [Authorize]
    public async Task<ActionResult<ApiResponse<int>>> Create(CreateAdDto dto)
    {
        int id;
        try
        {
            id = await _service.CreateAsync(dto);
        }
        catch (AdValidationException exception)
        {
            return BadRequest(new ApiResponse<int>
            {
                StatusCode = 400,
                Message = exception.Message
            });
        }

        return Ok(new ApiResponse<int>
        {
            StatusCode = 200,
            Message = "Объявление создано",
            Data = id
        });
    }

    [HttpPut("{id:int}")]
    [Authorize]
    public async Task<ActionResult<ApiResponse<bool>>> Update(int id, UpdateAdDto dto)
    {
        bool updated;
        try
        {
            updated = await _service.UpdateAsync(id, dto);
        }
        catch (AdValidationException exception)
        {
            return BadRequest(new ApiResponse<bool>
            {
                StatusCode = 400,
                Message = exception.Message,
                Data = false
            });
        }

        if (!updated)
        {
            return NotFound(new ApiResponse<bool>
            {
                StatusCode = 404,
                Message = "Объявление не найдено",
                Data = false
            });
        }

        return Ok(new ApiResponse<bool>
        {
            StatusCode = 200,
            Message = "Объявление обновлено",
            Data = true
        });
    }

    [HttpDelete("{id:int}")]
    [Authorize]
    public async Task<ActionResult<ApiResponse<bool>>> Delete(int id)
    {
        var deleted = await _service.DeleteAsync(id);

        if (!deleted)
        {
            return NotFound(new ApiResponse<bool>
            {
                StatusCode = 404,
                Message = "Объявление не найдено",
                Data = false
            });
        }

        return Ok(new ApiResponse<bool>
        {
            StatusCode = 200,
            Message = "Объявление деактивировано",
            Data = true
        });
    }

    [HttpPatch("{id:int}/status")]
    [Authorize]
    public async Task<ActionResult<ApiResponse<bool>>> UpdateStatus(int id, UpdateAdStatusDto dto)
    {
        bool updated;
        try
        {
            updated = await _service.UpdateStatusAsync(id, dto);
        }
        catch (AdValidationException exception)
        {
            return BadRequest(new ApiResponse<bool>
            {
                StatusCode = 400,
                Message = exception.Message,
                Data = false
            });
        }

        if (!updated)
        {
            return NotFound(new ApiResponse<bool>
            {
                StatusCode = 404,
                Message = "Объявление не найдено",
                Data = false
            });
        }

        return Ok(new ApiResponse<bool>
        {
            StatusCode = 200,
            Message = "Статус объявления обновлён",
            Data = true
        });
    }
}
