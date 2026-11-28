using Application.DTOs.Ads;
using Application.Responses;

namespace Application.Interfaces;

public interface IAdService
{
    Task<PagedResult<AdResponseDto>> GetFilteredAsync(AdFilterDto filter);
    Task<AdResponseDto?> GetByIdAsync(int id);
    Task<List<UserAdResponseDto>?> GetByUserIdAsync(int userId);
    Task<int> CreateAsync(CreateAdDto dto);
    Task<bool> UpdateAsync(int id, UpdateAdDto dto);
    Task<bool> UpdateStatusAsync(int id, UpdateAdStatusDto dto);
    Task<bool> DeleteAsync(int id);
}
