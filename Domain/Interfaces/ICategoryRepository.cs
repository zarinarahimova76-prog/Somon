using Domain.Entities;

namespace Domain.Interfaces;

public interface ICategoryRepository
{
    Task<List<Category>> GetAllAsync();
    Task<Category?> GetByIdAsync(int id);
    Task<List<Category>> GetSubcategoriesAsync(int parentId);
}
