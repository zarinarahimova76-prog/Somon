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
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly SignInManager<ApplicationUser> _signInManager;
    private readonly IJwtTokenGenerator _jwtTokenGenerator;

    public AuthService(
        UserManager<ApplicationUser> userManager,
        SignInManager<ApplicationUser> signInManager,
        IJwtTokenGenerator jwtTokenGenerator)
    {
        _userManager = userManager;
        _signInManager = signInManager;
        _jwtTokenGenerator = jwtTokenGenerator;
    }

    public async Task<RegisterUserResult> RegisterAsync(RegisterDto dto)
    {
        var fullName = dto.FullName.Trim();
        var phone = dto.Phone.Trim();

        if (await _userManager.FindByNameAsync(phone) != null)
            return new RegisterUserResult { PhoneAlreadyInUse = true };

        var user = new ApplicationUser
        {
            FullName = fullName,
            PhoneNumber = phone,
            UserName = phone,
            LockoutEnabled = true
        };
        var createResult = await _userManager.CreateAsync(user, dto.Password);
        if (!createResult.Succeeded)
        {
            if (createResult.Errors.Any(error => error.Code == "DuplicateUserName"))
                return new RegisterUserResult { PhoneAlreadyInUse = true };
            throw new InvalidOperationException(string.Join("; ", createResult.Errors.Select(error => error.Description)));
        }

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
        var user = await _userManager.FindByNameAsync(dto.Phone.Trim());
        if (user == null || !user.IsActive)
            return null;

        var signInResult = await _signInManager.CheckPasswordSignInAsync(user, dto.Password, lockoutOnFailure: true);
        if (!signInResult.Succeeded)
            return null;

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
