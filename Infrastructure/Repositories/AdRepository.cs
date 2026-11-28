using Domain.Entities;
using Domain.Interfaces;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories;

public class AdRepository : IAdRepository
{
    private readonly AppDbContext _context;

    public AdRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<(List<Ad> Items, int TotalCount)> GetFilteredAsync(
    string? search,
    int? categoryId,
    string? city,
    decimal? minPrice,
    decimal? maxPrice,
    string? brand,
    string? model,
    int? year,
    int? mileage,
    string? fuelType,
    string? transmission,
    string? propertyType,
    string? dealType,
    int? rooms,
    decimal? minArea,
    decimal? maxArea,
    int? floor,
    string? position,
    string? company,
    decimal? minSalary,
    decimal? maxSalary,
    string? employmentType,
    string? workSchedule,
    int? experienceYears,
    int page,
    int pageSize)
{
    var query = _context.Ads
        .AsNoTracking()
        .Include(a => a.Category)
        .Include(a => a.CarDetails)
        .Include(a => a.PropertyDetails)
        .Include(a => a.JobDetails)
        .Where(a => a.Status == "Active")
        .AsQueryable();

    if (!string.IsNullOrWhiteSpace(search))
        query = query.Where(a => a.Title.Contains(search));

    if (categoryId.HasValue)
        query = query.Where(a => a.CategoryId == categoryId.Value);

    if (!string.IsNullOrWhiteSpace(city))
        query = query.Where(a => a.City == city);

    if (minPrice.HasValue)
        query = query.Where(a => a.Price >= minPrice.Value);

    if (maxPrice.HasValue)
        query = query.Where(a => a.Price <= maxPrice.Value);

    if (!string.IsNullOrWhiteSpace(brand))
    {
        var pattern = $"%{EscapeLikePattern(brand.Trim())}%";
        query = query.Where(a => a.CarDetails != null &&
            EF.Functions.ILike(a.CarDetails.Brand, pattern, "\\"));
    }

    if (!string.IsNullOrWhiteSpace(model))
    {
        var pattern = $"%{EscapeLikePattern(model.Trim())}%";
        query = query.Where(a => a.CarDetails != null &&
            EF.Functions.ILike(a.CarDetails.Model, pattern, "\\"));
    }

    if (year.HasValue)
        query = query.Where(a => a.CarDetails != null && a.CarDetails.Year == year.Value);

    if (mileage.HasValue)
        query = query.Where(a => a.CarDetails != null && a.CarDetails.Mileage == mileage.Value);

    if (!string.IsNullOrWhiteSpace(fuelType))
    {
        var pattern = $"%{EscapeLikePattern(fuelType.Trim())}%";
        query = query.Where(a => a.CarDetails != null &&
            EF.Functions.ILike(a.CarDetails.FuelType, pattern, "\\"));
    }

    if (!string.IsNullOrWhiteSpace(transmission))
    {
        var pattern = $"%{EscapeLikePattern(transmission.Trim())}%";
        query = query.Where(a => a.CarDetails != null &&
            EF.Functions.ILike(a.CarDetails.Transmission, pattern, "\\"));
    }

    if (!string.IsNullOrWhiteSpace(propertyType))
    {
        var pattern = $"%{EscapeLikePattern(propertyType.Trim())}%";
        query = query.Where(a => a.PropertyDetails != null &&
            EF.Functions.ILike(a.PropertyDetails.PropertyType, pattern, "\\"));
    }

    if (!string.IsNullOrWhiteSpace(dealType))
    {
        var pattern = $"%{EscapeLikePattern(dealType.Trim())}%";
        query = query.Where(a => a.PropertyDetails != null &&
            EF.Functions.ILike(a.PropertyDetails.DealType, pattern, "\\"));
    }

    if (rooms.HasValue)
        query = query.Where(a => a.PropertyDetails != null && a.PropertyDetails.Rooms == rooms.Value);

    if (minArea.HasValue)
        query = query.Where(a => a.PropertyDetails != null && a.PropertyDetails.Area >= minArea.Value);

    if (maxArea.HasValue)
        query = query.Where(a => a.PropertyDetails != null && a.PropertyDetails.Area <= maxArea.Value);

    if (floor.HasValue)
        query = query.Where(a => a.PropertyDetails != null && a.PropertyDetails.Floor == floor.Value);

    if (!string.IsNullOrWhiteSpace(position))
    {
        var pattern = $"%{EscapeLikePattern(position.Trim())}%";
        query = query.Where(a => a.JobDetails != null &&
            EF.Functions.ILike(a.JobDetails.Position, pattern, "\\"));
    }

    if (!string.IsNullOrWhiteSpace(company))
    {
        var pattern = $"%{EscapeLikePattern(company.Trim())}%";
        query = query.Where(a => a.JobDetails != null &&
            EF.Functions.ILike(a.JobDetails.Company, pattern, "\\"));
    }

    if (minSalary.HasValue)
        query = query.Where(a => a.JobDetails != null && a.JobDetails.MinSalary >= minSalary.Value);

    if (maxSalary.HasValue)
        query = query.Where(a => a.JobDetails != null && a.JobDetails.MaxSalary <= maxSalary.Value);

    if (!string.IsNullOrWhiteSpace(employmentType))
    {
        var pattern = $"%{EscapeLikePattern(employmentType.Trim())}%";
        query = query.Where(a => a.JobDetails != null &&
            EF.Functions.ILike(a.JobDetails.EmploymentType, pattern, "\\"));
    }

    if (!string.IsNullOrWhiteSpace(workSchedule))
    {
        var pattern = $"%{EscapeLikePattern(workSchedule.Trim())}%";
        query = query.Where(a => a.JobDetails != null &&
            EF.Functions.ILike(a.JobDetails.WorkSchedule, pattern, "\\"));
    }

    if (experienceYears.HasValue)
        query = query.Where(a => a.JobDetails != null && a.JobDetails.ExperienceYears == experienceYears.Value);

    var totalCount = await query.CountAsync();

    var items = await query
        .OrderByDescending(a => a.CreatedAt)
        .Skip((page - 1) * pageSize)
        .Take(pageSize)
        .ToListAsync();

    return (items, totalCount);
}

    private static string EscapeLikePattern(string value)
    {
        return value
            .Replace("\\", "\\\\")
            .Replace("%", "\\%")
            .Replace("_", "\\_");
    }

    public async Task<List<Ad>> GetAllAsync()
    {
        return await _context.Ads
            .AsNoTracking()
            .Include(a => a.Category)
            .ToListAsync();
    }

    public async Task<List<Ad>> GetByUserIdAsync(int userId)
    {
        return await _context.Ads
            .AsNoTracking()
            .Include(a => a.Category)
            .Where(a => a.UserId == userId)
            .OrderByDescending(a => a.CreatedAt)
            .ThenByDescending(a => a.Id)
            .ToListAsync();
    }

    public async Task<Ad?> GetByIdAsync(int id)
    {
        return await _context.Ads
            .AsNoTracking()
            .Include(a => a.Category)
            .Include(a => a.CarDetails)
            .Include(a => a.PropertyDetails)
            .Include(a => a.JobDetails)
            .FirstOrDefaultAsync(a => a.Id == id && a.Status == "Active");
    }

    public async Task<int> CreateAsync(Ad ad)
    {
        _context.Ads.Add(ad);
        await _context.SaveChangesAsync();

        return ad.Id;
    }

    public async Task<bool> UpdateAsync(Ad ad)
    {
        var existingAd = await _context.Ads
            .Include(a => a.CarDetails)
            .Include(a => a.PropertyDetails)
            .Include(a => a.JobDetails)
            .FirstOrDefaultAsync(a => a.Id == ad.Id && a.Status == "Active");

        if (existingAd == null)
            return false;

        existingAd.Title = ad.Title;
        existingAd.Description = ad.Description;
        existingAd.Price = ad.Price;
        existingAd.City = ad.City;
        existingAd.CategoryId = ad.CategoryId;
        existingAd.UpdatedAt = DateTime.UtcNow;

        if (ad.CarDetails != null)
        {
            existingAd.CarDetails ??= new CarDetails();
            existingAd.CarDetails.Brand = ad.CarDetails.Brand;
            existingAd.CarDetails.Model = ad.CarDetails.Model;
            existingAd.CarDetails.Year = ad.CarDetails.Year;
            existingAd.CarDetails.Mileage = ad.CarDetails.Mileage;
            existingAd.CarDetails.FuelType = ad.CarDetails.FuelType;
            existingAd.CarDetails.Transmission = ad.CarDetails.Transmission;
            existingAd.CarDetails.Condition = ad.CarDetails.Condition;
        }

        if (ad.PropertyDetails != null)
        {
            existingAd.PropertyDetails ??= new PropertyDetails();
            existingAd.PropertyDetails.PropertyType = ad.PropertyDetails.PropertyType;
            existingAd.PropertyDetails.DealType = ad.PropertyDetails.DealType;
            existingAd.PropertyDetails.Rooms = ad.PropertyDetails.Rooms;
            existingAd.PropertyDetails.Area = ad.PropertyDetails.Area;
            existingAd.PropertyDetails.Floor = ad.PropertyDetails.Floor;
            existingAd.PropertyDetails.TotalFloors = ad.PropertyDetails.TotalFloors;
        }

        if (ad.JobDetails != null)
        {
            existingAd.JobDetails ??= new JobDetails();
            existingAd.JobDetails.Position = ad.JobDetails.Position;
            existingAd.JobDetails.Company = ad.JobDetails.Company;
            existingAd.JobDetails.MinSalary = ad.JobDetails.MinSalary;
            existingAd.JobDetails.MaxSalary = ad.JobDetails.MaxSalary;
            existingAd.JobDetails.EmploymentType = ad.JobDetails.EmploymentType;
            existingAd.JobDetails.WorkSchedule = ad.JobDetails.WorkSchedule;
            existingAd.JobDetails.ExperienceYears = ad.JobDetails.ExperienceYears;
        }

        await _context.SaveChangesAsync();

        return true;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var ad = await _context.Ads.FindAsync(id);

        if (ad == null)
            return false;

        // Favorites and Messages use Restrict foreign keys, so deactivate instead
        // of physically deleting an ad and breaking those relationships.
        ad.Status = "Inactive";
        ad.UpdatedAt = DateTime.UtcNow;
        await _context.SaveChangesAsync();

        return true;
    }

    public async Task<bool> UpdateStatusAsync(int id, string status)
    {
        var ad = await _context.Ads.FirstOrDefaultAsync(a => a.Id == id);
        if (ad == null)
            return false;

        ad.Status = status;
        ad.UpdatedAt = DateTime.UtcNow;
        await _context.SaveChangesAsync();

        return true;
    }
}
