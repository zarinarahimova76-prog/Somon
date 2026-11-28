using Domain.Entities;

namespace Domain.Interfaces;

public interface IAdRepository
{
    Task<List<Ad>> GetAllAsync();
    Task<List<Ad>> GetByUserIdAsync(int userId);
    Task<Ad?> GetByIdAsync(int id);

    Task<(List<Ad> Items, int TotalCount)> GetFilteredAsync(
        string? search,
        int? categoryId,
        string? city,
        decimal? minPrice,
        decimal? maxPrice,
        string? brand,
        string? model,
        int? year,
        int? mileage,
        string? fuelType,
        string? transmission,
        string? propertyType,
        string? dealType,
        int? rooms,
        decimal? minArea,
        decimal? maxArea,
        int? floor,
        string? position,
        string? company,
        decimal? minSalary,
        decimal? maxSalary,
        string? employmentType,
        string? workSchedule,
        int? experienceYears,
        int page,
        int pageSize);

    Task<int> CreateAsync(Ad ad);
    Task<bool> UpdateAsync(Ad ad);
    Task<bool> UpdateStatusAsync(int id, string status);
    Task<bool> DeleteAsync(int id);
}
