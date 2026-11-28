using Domain.Entities;

namespace Domain.Interfaces;

public interface IFavoriteRepository
{
    Task<List<Favorite>> GetByUserIdAsync(int userId);
    Task<bool> AddAsync(int userId, int adId);
    Task<bool> RemoveAsync(int userId, int adId);
}