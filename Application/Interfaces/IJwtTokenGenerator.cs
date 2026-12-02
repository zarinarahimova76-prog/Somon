using Domain.Entities;

namespace Application.Interfaces;

public interface IJwtTokenGenerator
{
    JwtTokenResult Generate(ApplicationUser user);
}

public record JwtTokenResult(string Token, DateTime ExpiresAtUtc);
