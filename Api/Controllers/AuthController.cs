using Application.DTOs;
using Application.Interfaces;
using Application.Responses;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;

    public AuthController(IAuthService authService)
    {
        _authService = authService;
    }

    [HttpPost("register")]
    public async Task<ActionResult<ApiResponse<object>>> Register(RegisterDto dto)
    {
        var result = await _authService.RegisterAsync(dto);
        if (result.PhoneAlreadyInUse)
        {
            return Conflict(new ApiResponse<object>
            {
                StatusCode = 409,
                Message = "Этот номер телефона уже зарегистрирован"
            });
        }

        return StatusCode(StatusCodes.Status201Created, new ApiResponse<object>
        {
            StatusCode = 201,
            Message = "Пользователь зарегистрирован",
            Data = result.User
        });
    }

    [HttpPost("login")]
    public async Task<ActionResult<ApiResponse<AuthTokenDto>>> Login(LoginDto dto)
    {
        var result = await _authService.LoginAsync(dto);
        if (result == null)
        {
            return Unauthorized(new ApiResponse<AuthTokenDto>
            {
                StatusCode = 401,
                Message = "Неверный номер телефона или пароль"
            });
        }

        return Ok(new ApiResponse<AuthTokenDto>
        {
            StatusCode = 200,
            Message = "Вход выполнен",
            Data = result
        });
    }
}
