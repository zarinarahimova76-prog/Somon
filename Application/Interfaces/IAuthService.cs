using Application.DTOs;
using Application.Responses;

namespace Application.Interfaces;

public interface IAuthService
{
    Task<RegisterUserResult> RegisterAsync(RegisterDto dto);
    Task<AuthTokenDto?> LoginAsync(LoginDto dto);
}
