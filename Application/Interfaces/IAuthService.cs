using Application.DTOs;
using Application.Responses;

namespace Application.Interfaces;

public interface IAuthService
{
    Task<RegisterUserResult> RegisterAsync(RegisterDto dto);
    Task<bool> ConfirmEmailAsync(int userId, string email, string token);
    Task ResendConfirmationEmailAsync(string email);
    Task<AuthTokenDto?> LoginAsync(LoginDto dto);
}
