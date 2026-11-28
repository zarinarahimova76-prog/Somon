using Application.DTOs.Users;
using Application.Responses;

namespace Application.Interfaces;

public interface IUserService
{
    Task<List<UserResponseDto>> GetAllAsync();
    Task<UserResponseDto?> GetByIdAsync(int id);
    Task<UserUpdateResult> UpdateAsync(int id, UpdateUserDto dto);
}
