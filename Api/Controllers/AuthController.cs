using Asp.Versioning;
using Application.DTOs;
using Application.Interfaces;
using Application.Responses;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.RateLimiting;

namespace Api.Controllers;

[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/[controller]")]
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

        if (result.EmailAlreadyInUse)
        {
            return Conflict(new ApiResponse<object>
            {
                StatusCode = 409,
                Message = "Этот адрес электронной почты уже зарегистрирован"
            });
        }

        return StatusCode(StatusCodes.Status201Created, new ApiResponse<object>
        {
            StatusCode = 201,
            Message = "Пользователь зарегистрирован. Проверьте почту и подтвердите адрес электронной почты для входа.",
            Data = result.User
        });
    }

    [HttpGet("confirm-email")]
    [AllowAnonymous]
    public async Task<ActionResult<ApiResponse<bool>>> ConfirmEmail(
        [FromQuery] int userId,
        [FromQuery] string email,
        [FromQuery] string token)
    {
        var confirmed = await _authService.ConfirmEmailAsync(userId, email, token);
        if (!confirmed)
        {
            return BadRequest(new ApiResponse<bool>
            {
                StatusCode = 400,
                Message = "Ссылка подтверждения недействительна или истекла",
                Data = false
            });
        }

        return Ok(new ApiResponse<bool>
        {
            StatusCode = 200,
            Message = "Адрес электронной почты подтверждён",
            Data = true
        });
    }

    [HttpPost("resend-confirmation-email")]
    [AllowAnonymous]
    [EnableRateLimiting("resend-confirmation-email")]
    public async Task<ActionResult<ApiResponse<object>>> ResendConfirmationEmail(EmailDto dto)
    {
        await _authService.ResendConfirmationEmailAsync(dto.Email);

        return Ok(new ApiResponse<object>
        {
            StatusCode = 200,
            Message = "Если аккаунт с таким адресом существует и email не подтверждён, запрос на отправку письма обработан."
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
