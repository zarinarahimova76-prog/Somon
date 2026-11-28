using Application.DTOs.Categories;

namespace Application.Interfaces;

public interface ICategoryService
{
    Task<List<CategoryResponseDto>> GetAllAsync();
    Task<CategoryResponseDto?> GetByIdAsync(int id);
    Task<List<CategoryResponseDto>?> GetSubcategoriesAsync(int id);
}
