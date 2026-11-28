using Domain.Entities;
using Domain.Interfaces;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories;

public class FavoriteRepository : IFavoriteRepository
{
    private readonly AppDbContext _context;

    public FavoriteRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<Favorite>> GetByUserIdAsync(int userId)
    {
        return await _context.Favorites
            .AsNoTracking()
            .Include(f => f.Ad)
            .ThenInclude(a => a.Category)
            .Where(f => f.UserId == userId)
            .OrderByDescending(f => f.CreatedAt)
            .ToListAsync();
    }

    public async Task<bool> AddAsync(int userId, int adId)
    {
        var exists = await _context.Favorites
            .AnyAsync(f => f.UserId == userId && f.AdId == adId);

        if (exists)
            return false;

        var favorite = new Favorite
        {
            UserId = userId,
            AdId = adId
        };

        _context.Favorites.Add(favorite);
        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateException)
        {
            _context.Entry(favorite).State = EntityState.Detached;

            // The unique index also protects against two simultaneous requests.
            if (await _context.Favorites.AnyAsync(f => f.UserId == userId && f.AdId == adId))
                return false;

            throw;
        }

        return true;
    }

    public async Task<bool> RemoveAsync(int userId, int adId)
    {
        var favorite = await _context.Favorites
            .FirstOrDefaultAsync(f => f.UserId == userId && f.AdId == adId);

        if (favorite == null)
            return false;

        _context.Favorites.Remove(favorite);
        await _context.SaveChangesAsync();

        return true;
    }
}
