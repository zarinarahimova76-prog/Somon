using Domain.Entities;
using Domain.Interfaces;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories;

public class UserRepository : IUserRepository
{
    private readonly AppDbContext _context;

    public UserRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<ApplicationUser>> GetAllAsync()
    {
        return await _context.Users
            .AsNoTracking()
            .OrderBy(u => u.Id)
            .ToListAsync();
    }

    public async Task<ApplicationUser?> GetByIdAsync(int id)
    {
        return await _context.Users
            .AsNoTracking()
            .FirstOrDefaultAsync(u => u.Id == id);
    }

    public async Task<ApplicationUser?> GetByPhoneAsync(string phone)
    {
        return await _context.Users
            .AsNoTracking()
            .FirstOrDefaultAsync(u => u.PhoneNumber == phone);
    }

    public async Task<bool> UpdateAsync(ApplicationUser user)
    {
        var existingUser = await _context.Users
            .FirstOrDefaultAsync(u => u.Id == user.Id);

        if (existingUser == null)
            return false;

        existingUser.FullName = user.FullName;
        existingUser.Phone = user.Phone;
        existingUser.UserName = user.UserName;
        existingUser.NormalizedUserName = user.Phone.ToUpperInvariant();
        existingUser.PhoneNumber = user.PhoneNumber;

        await _context.SaveChangesAsync();
        return true;
    }

}
