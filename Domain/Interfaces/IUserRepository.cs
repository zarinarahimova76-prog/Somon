using Domain.Entities;

namespace Domain.Interfaces;

public interface IUserRepository
{
    Task<List<ApplicationUser>> GetAllAsync();
    Task<ApplicationUser?> GetByIdAsync(int id);
    Task<ApplicationUser?> GetByPhoneAsync(string phone);
    Task<bool> UpdateAsync(ApplicationUser user);
}
