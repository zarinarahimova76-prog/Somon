using Application.DTOs.Categories;
using Application.Interfaces;
using Domain.Interfaces;

namespace Application.Services;

public class CategoryService : ICategoryService
{
    private readonly ICategoryRepository _repository;

    public CategoryService(ICategoryRepository repository)
    {
        _repository = repository;
    }

    public async Task<List<CategoryResponseDto>> GetAllAsync()
    {
        var categories = await _repository.GetAllAsync();
        return categories.Select(MapToDto).ToList();
    }

    public async Task<CategoryResponseDto?> GetByIdAsync(int id)
    {
        var category = await _repository.GetByIdAsync(id);
        return category == null ? null : MapToDto(category);
    }

    public async Task<List<CategoryResponseDto>?> GetSubcategoriesAsync(int id)
    {
        var parent = await _repository.GetByIdAsync(id);
        if (parent == null)
            return null;

        var categories = await _repository.GetSubcategoriesAsync(id);
        return categories.Select(MapToDto).ToList();
    }

    private static CategoryResponseDto MapToDto(Domain.Entities.Category category)
    {
        return new CategoryResponseDto
        {
            Id = category.Id,
            Name = category.Name,
            Slug = category.Slug,
            ParentId = category.ParentId
        };
    }
}
