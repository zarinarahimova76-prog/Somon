using Asp.Versioning;
using Application.DTOs.Users;
using Application.Interfaces;
using Application.Responses;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

namespace Api.Controllers;

[ApiController]
[Authorize]
[Route("api/[controller]")]
public class UsersController : ControllerBase
{
    private readonly IUserService _service;

    public UsersController(IUserService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<ActionResult<ApiResponse<List<UserResponseDto>>>> GetAll()
    {
        var users = await _service.GetAllAsync();
        return Ok(new ApiResponse<List<UserResponseDto>>
        {
            StatusCode = 200,
            Message = "Пользователи получены",
            Data = users
        });
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<ApiResponse<UserResponseDto>>> GetById(int id)
    {
        var user = await _service.GetByIdAsync(id);
        if (user == null)
        {
            return NotFound(new ApiResponse<UserResponseDto>
            {
                StatusCode = 404,
                Message = "Пользователь не найден"
            });
        }

        return Ok(new ApiResponse<UserResponseDto>
        {
            StatusCode = 200,
            Message = "Пользователь получен",
            Data = user
        });
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<ApiResponse<bool>>> Update(int id, UpdateUserDto dto)
    {
        var result = await _service.UpdateAsync(id, dto);

        if (result == UserUpdateResult.NotFound)
        {
            return NotFound(new ApiResponse<bool>
            {
                StatusCode = 404,
                Message = "Пользователь не найден",
                Data = false
            });
        }

        if (result == UserUpdateResult.InvalidData)
        {
            return BadRequest(new ApiResponse<bool>
            {
                StatusCode = 400,
                Message = "FullName и Phone должны быть заполнены",
                Data = false
            });
        }

        if (result == UserUpdateResult.PhoneAlreadyInUse)
        {
            return Conflict(new ApiResponse<bool>
            {
                StatusCode = 409,
                Message = "Этот номер телефона уже используется",
                Data = false
            });
        }

        return Ok(new ApiResponse<bool>
        {
            StatusCode = 200,
            Message = "Пользователь обновлён",
            Data = true
        });
    }
}
