using Application.DTOs;
using Application.DTOs.Users;
using Application.Interfaces;
using Application.Responses;
using Domain.Entities;
using Domain.Interfaces;
using Microsoft.AspNetCore.Identity;

namespace Application.Services;

public class AuthService : IAuthService
{
    private readonly IUserRepository _userRepository;
    private readonly IPasswordHasher<User> _passwordHasher;
    private readonly IJwtTokenGenerator _jwtTokenGenerator;

    public AuthService(
        IUserRepository userRepository,
        IPasswordHasher<User> passwordHasher,
        IJwtTokenGenerator jwtTokenGenerator)
    {
        _userRepository = userRepository;
        _passwordHasher = passwordHasher;
        _jwtTokenGenerator = jwtTokenGenerator;
    }

    public async Task<RegisterUserResult> RegisterAsync(RegisterDto dto)
    {
        var fullName = dto.FullName.Trim();
        var phone = dto.Phone.Trim();

        if (await _userRepository.GetByPhoneAsync(phone) != null)
            return new RegisterUserResult { PhoneAlreadyInUse = true };

        var user = new User
        {
            FullName = fullName,
            Phone = phone
        };
        user.PasswordHash = _passwordHasher.HashPassword(user, dto.Password);

        await _userRepository.CreateAsync(user);

        return new RegisterUserResult
        {
            User = new UserResponseDto
            {
                Id = user.Id,
                FullName = user.FullName,
                Phone = user.Phone,
                CreatedAt = user.CreatedAt,
                IsActive = user.IsActive
            }
        };
    }

    public async Task<AuthTokenDto?> LoginAsync(LoginDto dto)
    {
        var user = await _userRepository.GetByPhoneAsync(dto.Phone.Trim());
        if (user == null || !user.IsActive)
            return null;

        var verificationResult = _passwordHasher.VerifyHashedPassword(
            user,
            user.PasswordHash,
            dto.Password);

        if (verificationResult == PasswordVerificationResult.Failed)
            return null;

        if (verificationResult == PasswordVerificationResult.SuccessRehashNeeded)
        {
            user.PasswordHash = _passwordHasher.HashPassword(user, dto.Password);
            await _userRepository.UpdatePasswordHashAsync(user.Id, user.PasswordHash);
        }

        var token = _jwtTokenGenerator.Generate(user);

        return new AuthTokenDto
        {
            Token = token.Token,
            ExpiresAtUtc = token.ExpiresAtUtc,
            User = new UserResponseDto
            {
                Id = user.Id,
                FullName = user.FullName,
                Phone = user.Phone,
                CreatedAt = user.CreatedAt,
                IsActive = user.IsActive
            }
        };
    }
}
