using Application.DTOs;
using Application.DTOs.Users;
using Application.Interfaces;
using Application.Options;
using Application.Responses;
using Domain.Entities;
using Domain.Interfaces;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.WebUtilities;
using Microsoft.Extensions.Options;
using System.Text.Encodings.Web;
using System.Net.Mail;
using Microsoft.Extensions.Logging;

namespace Application.Services;

public class AuthService : IAuthService
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly SignInManager<ApplicationUser> _signInManager;
    private readonly IJwtTokenGenerator _jwtTokenGenerator;
    private readonly IEmailSender _emailSender;
    private readonly EmailConfirmationOptions _emailConfirmationOptions;
    private readonly ILogger<AuthService> _logger;

    public AuthService(
        UserManager<ApplicationUser> userManager,
        SignInManager<ApplicationUser> signInManager,
        IJwtTokenGenerator jwtTokenGenerator,
        IEmailSender emailSender,
        IOptions<EmailConfirmationOptions> emailConfirmationOptions,
        ILogger<AuthService> logger)
    {
        _userManager = userManager;
        _signInManager = signInManager;
        _jwtTokenGenerator = jwtTokenGenerator;
        _emailSender = emailSender;
        _emailConfirmationOptions = emailConfirmationOptions.Value;
        _logger = logger;
    }

    public async Task<RegisterUserResult> RegisterAsync(RegisterDto dto)
    {
        var fullName = dto.FullName.Trim();
        var phone = dto.Phone.Trim();

        if (await _userManager.FindByNameAsync(phone) != null)
            return new RegisterUserResult { PhoneAlreadyInUse = true };

        var email = dto.Email.Trim();
        if (await _userManager.FindByEmailAsync(email) != null)
            return new RegisterUserResult { EmailAlreadyInUse = true };

        var user = new ApplicationUser
        {
            FullName = fullName,
            PhoneNumber = phone,
            UserName = phone,
            Email = email,
            LockoutEnabled = true
        };
        var createResult = await _userManager.CreateAsync(user, dto.Password);
        if (!createResult.Succeeded)
        {
            if (createResult.Errors.Any(error => error.Code == "DuplicateUserName"))
                return new RegisterUserResult { PhoneAlreadyInUse = true };
            if (createResult.Errors.Any(error => error.Code == "DuplicateEmail"))
                return new RegisterUserResult { EmailAlreadyInUse = true };
            throw new InvalidOperationException(string.Join("; ", createResult.Errors.Select(error => error.Description)));
        }

        await SendConfirmationEmailAsync(user);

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

    public async Task<bool> ConfirmEmailAsync(int userId, string email, string token)
    {
        var user = await _userManager.FindByIdAsync(userId.ToString());
        if (user == null || !string.Equals(user.Email, email, StringComparison.OrdinalIgnoreCase))
            return false;

        var result = await _userManager.ConfirmEmailAsync(user, token);
        return result.Succeeded;
    }

    public async Task ResendConfirmationEmailAsync(string email)
    {
        var user = await _userManager.FindByEmailAsync(email.Trim());
        if (user == null || user.EmailConfirmed)
            return;

        try
        {
            await SendConfirmationEmailAsync(user);
        }
        catch (SmtpException exception)
        {
            _logger.LogError(exception, "SMTP failed while resending an email confirmation message.");
        }
    }

    private async Task SendConfirmationEmailAsync(ApplicationUser user)
    {
        var email = user.Email!;
        var token = await _userManager.GenerateEmailConfirmationTokenAsync(user);
        var confirmationUrl = $"{_emailConfirmationOptions.PublicBaseUrl.TrimEnd('/')}/api/Auth/confirm-email";
        var confirmationLink = QueryHelpers.AddQueryString(confirmationUrl, new Dictionary<string, string?>
        {
            ["userId"] = user.Id.ToString(),
            ["email"] = email,
            ["token"] = token
        });
        var safeLink = HtmlEncoder.Default.Encode(confirmationLink);
        var htmlBody = $"<p>Здравствуйте, {HtmlEncoder.Default.Encode(user.FullName)}!</p>" +
                       $"<p>Чтобы подтвердить адрес электронной почты, перейдите по <a href=\"{safeLink}\">этой ссылке</a>.</p>" +
                       "<p>Если вы не создавали аккаунт Somon, просто проигнорируйте это письмо.</p>";

        await _emailSender.SendEmailAsync(email, "Подтверждение адреса электронной почты", htmlBody);
    }

    public async Task<AuthTokenDto?> LoginAsync(LoginDto dto)
    {
        var user = await _userManager.FindByNameAsync(dto.Phone.Trim());
        if (user == null || !user.IsActive)
            return null;

        var signInResult = await _signInManager.CheckPasswordSignInAsync(user, dto.Password, lockoutOnFailure: true);
        if (!signInResult.Succeeded)
            return null;

        // Preserve access for legacy phone-only users; newly registered accounts must confirm email.
        if (!string.IsNullOrWhiteSpace(user.Email) && !user.EmailConfirmed)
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
