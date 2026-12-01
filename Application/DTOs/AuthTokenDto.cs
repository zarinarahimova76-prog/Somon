using Application.DTOs.Users;

namespace Application.DTOs;

public class AuthTokenDto
{
    public string Token { get; set; } = string.Empty;
    public string TokenType { get; set; } = "Bearer";
    public DateTime ExpiresAtUtc { get; set; }
    public UserResponseDto User { get; set; } = new();
}
