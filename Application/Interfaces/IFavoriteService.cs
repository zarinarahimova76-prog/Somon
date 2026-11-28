using Application.DTOs.Favorites;
using Application.Responses;

namespace Application.Interfaces;

public interface IFavoriteService
{
    Task<List<FavoriteAdResponseDto>?> GetByUserIdAsync(int userId);
    Task<FavoriteAddResult> AddAsync(int userId, int adId);
    Task<bool> RemoveAsync(int userId, int adId);
}
