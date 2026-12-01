using Domain.Entities;

namespace Application.Interfaces;

public interface IJwtTokenGenerator
{
    JwtTokenResult Generate(User user);
}

public record JwtTokenResult(string Token, DateTime ExpiresAtUtc);
