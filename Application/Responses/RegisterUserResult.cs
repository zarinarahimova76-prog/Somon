using Application.DTOs.Users;

namespace Application.Responses;

public class RegisterUserResult
{
    public UserResponseDto? User { get; init; }
    public bool PhoneAlreadyInUse { get; init; }
}
