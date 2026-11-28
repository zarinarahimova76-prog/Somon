using Application.DTOs.Favorites;
using Application.Interfaces;
using Application.Responses;
using Domain.Interfaces;

namespace Application.Services;

public class FavoriteService : IFavoriteService
{
    private readonly IFavoriteRepository _favoriteRepository;
    private readonly IUserRepository _userRepository;
    private readonly IAdRepository _adRepository;

    public FavoriteService(
        IFavoriteRepository favoriteRepository,
        IUserRepository userRepository,
        IAdRepository adRepository)
    {
        _favoriteRepository = favoriteRepository;
        _userRepository = userRepository;
        _adRepository = adRepository;
    }

    public async Task<List<FavoriteAdResponseDto>?> GetByUserIdAsync(int userId)
    {
        var user = await _userRepository.GetByIdAsync(userId);
        if (user == null)
            return null;

        var favorites = await _favoriteRepository.GetByUserIdAsync(userId);
        return favorites.Select(f => new FavoriteAdResponseDto
        {
            Id = f.Ad.Id,
            Title = f.Ad.Title,
            Price = f.Ad.Price,
            City = f.Ad.City,
            CategoryName = f.Ad.Category?.Name ?? string.Empty,
            CreatedAt = f.Ad.CreatedAt
        }).ToList();
    }

    public async Task<FavoriteAddResult> AddAsync(int userId, int adId)
    {
        if (await _userRepository.GetByIdAsync(userId) == null)
            return FavoriteAddResult.UserNotFound;

        if (await _adRepository.GetByIdAsync(adId) == null)
            return FavoriteAddResult.AdNotFound;

        var added = await _favoriteRepository.AddAsync(userId, adId);
        return added ? FavoriteAddResult.Added : FavoriteAddResult.AlreadyExists;
    }

    public async Task<bool> RemoveAsync(int userId, int adId)
    {
        return await _favoriteRepository.RemoveAsync(userId, adId);
    }
}
