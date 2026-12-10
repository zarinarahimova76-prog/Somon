using Application.DTOs.Categories;
using Application.Interfaces;
using Domain.Interfaces;
using Microsoft.Extensions.Caching.Memory;

namespace Application.Services;

public class CategoryService : ICategoryService
{
    private readonly ICategoryRepository _repository;
    private readonly IMemoryCache _memoryCache;

    public CategoryService(ICategoryRepository repository, IMemoryCache memoryCache)
    {
        _repository = repository;
        _memoryCache = memoryCache;
    }

    public async Task<List<CategoryResponseDto>> GetAllAsync()
    {
        const string cacheKey = "categories_all";

        if (_memoryCache.TryGetValue(cacheKey, out List<CategoryResponseDto>? cachedCategories)
            && cachedCategories != null)
        {
            return cachedCategories;
        }

        var categories = await _repository.GetAllAsync();
        var result = categories.Select(MapToDto).ToList();

        _memoryCache.Set(cacheKey, result, new MemoryCacheEntryOptions
        {
            AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(10)
        });

        return result;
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
