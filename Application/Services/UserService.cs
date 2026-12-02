using Application.DTOs.Users;
using Application.Interfaces;
using Application.Responses;
using Domain.Entities;
using Domain.Interfaces;

namespace Application.Services;

public class UserService : IUserService
{
    private readonly IUserRepository _repository;

    public UserService(IUserRepository repository)
    {
        _repository = repository;
    }

    public async Task<List<UserResponseDto>> GetAllAsync()
    {
        var users = await _repository.GetAllAsync();
        return users.Select(MapToDto).ToList();
    }

    public async Task<UserResponseDto?> GetByIdAsync(int id)
    {
        var user = await _repository.GetByIdAsync(id);
        return user == null ? null : MapToDto(user);
    }

    public async Task<UserUpdateResult> UpdateAsync(int id, UpdateUserDto dto)
    {
        if (await _repository.GetByIdAsync(id) == null)
            return UserUpdateResult.NotFound;

        var fullName = dto.FullName?.Trim();
        var phone = dto.Phone?.Trim();
        if (string.IsNullOrWhiteSpace(fullName) || string.IsNullOrWhiteSpace(phone))
            return UserUpdateResult.InvalidData;

        var userWithPhone = await _repository.GetByPhoneAsync(phone);
        if (userWithPhone != null && userWithPhone.Id != id)
            return UserUpdateResult.PhoneAlreadyInUse;

        var updated = await _repository.UpdateAsync(new ApplicationUser
        {
            Id = id,
            FullName = fullName,
            PhoneNumber = phone,
            UserName = phone
        });

        return updated ? UserUpdateResult.Updated : UserUpdateResult.NotFound;
    }

    private static UserResponseDto MapToDto(ApplicationUser user)
    {
        return new UserResponseDto
        {
            Id = user.Id,
            FullName = user.FullName,
            Phone = user.Phone,
            CreatedAt = user.CreatedAt,
            IsActive = user.IsActive
        };
    }
}
