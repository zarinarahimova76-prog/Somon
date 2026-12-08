using Application.DTOs.Ads;
using Application.Exceptions;
using Application.Interfaces;
using Application.Responses;
using Domain.Entities;
using Domain.Interfaces;

namespace Application.Services;

public class AdService : IAdService
{
    private readonly IAdRepository _repository;
    private readonly IUserRepository _userRepository;

    public AdService(IAdRepository repository, IUserRepository userRepository)
    {
        _repository = repository;
        _userRepository = userRepository;
    }

    public async Task<PagedResult<AdResponseDto>> GetFilteredAsync(
        AdFilterDto filter)
    {
        var page = Math.Max(1, filter.Page);
        var pageSize = Math.Clamp(filter.PageSize, 1, 100);

        var result = await _repository.GetFilteredAsync(
            filter.Search,
            filter.CategoryId,
            filter.City,
            filter.MinPrice,
            filter.MaxPrice,
            filter.Brand,
            filter.Model,
            filter.Year,
            filter.Mileage,
            filter.FuelType,
            filter.Transmission,
            filter.PropertyType,
            filter.DealType,
            filter.Rooms,
            filter.MinArea,
            filter.MaxArea,
            filter.Floor,
            filter.Position,
            filter.Company,
            filter.MinSalary,
            filter.MaxSalary,
            filter.EmploymentType,
            filter.WorkSchedule,
            filter.ExperienceYears,
            page,
            pageSize
        );

        return new PagedResult<AdResponseDto>
        {
            Items = result.Items.Select(MapToDto).ToList(),
            TotalCount = result.TotalCount,
            Page = page,
            PageSize = pageSize
        };
    }

    public async Task<AdResponseDto?> GetByIdAsync(int id)
    {
        var ad = await _repository.GetByIdAsync(id);

        return ad == null ? null : MapToDto(ad);
    }

    public async Task<List<UserAdResponseDto>?> GetByUserIdAsync(int userId)
    {
        if (await _userRepository.GetByIdAsync(userId) == null)
            return null;

        var ads = await _repository.GetByUserIdAsync(userId);
        return ads.Select(ad => new UserAdResponseDto
        {
            Id = ad.Id,
            Title = ad.Title,
            Description = ad.Description,
            Price = ad.Price,
            City = ad.City,
            Status = ad.Status,
            CreatedAt = ad.CreatedAt,
            CategoryName = ad.Category?.Name ?? string.Empty
        }).ToList();
    }

    public async Task<int> CreateAsync(CreateAdDto dto)
    {
        ValidateCategoryDetails(
            dto.CategoryId,
            dto.CarDetails,
            dto.PropertyDetails,
            dto.JobDetails);

        var ad = new Ad
        {
            Title = dto.Title,
            Description = dto.Description,
            Price = dto.Price,
            City = dto.City,
            CategoryId = dto.CategoryId,
            UserId = dto.UserId,
            ExpiresAt = DateTime.UtcNow.AddDays(30),
            CarDetails = dto.CarDetails == null ? null : new CarDetails
            {
                Brand = dto.CarDetails.Brand,
                Model = dto.CarDetails.Model,
                Year = dto.CarDetails.Year,
                Mileage = dto.CarDetails.Mileage,
                FuelType = dto.CarDetails.FuelType,
                Transmission = dto.CarDetails.Transmission,
                Condition = dto.CarDetails.Condition
            },
            PropertyDetails = dto.PropertyDetails == null ? null : new PropertyDetails
            {
                PropertyType = dto.PropertyDetails.PropertyType,
                DealType = dto.PropertyDetails.DealType,
                Rooms = dto.PropertyDetails.Rooms,
                Area = dto.PropertyDetails.Area,
                Floor = dto.PropertyDetails.Floor,
                TotalFloors = dto.PropertyDetails.TotalFloors
            },
            JobDetails = dto.JobDetails == null ? null : new JobDetails
            {
                Position = dto.JobDetails.Position,
                Company = dto.JobDetails.Company,
                MinSalary = dto.JobDetails.MinSalary,
                MaxSalary = dto.JobDetails.MaxSalary,
                EmploymentType = dto.JobDetails.EmploymentType,
                WorkSchedule = dto.JobDetails.WorkSchedule,
                ExperienceYears = dto.JobDetails.ExperienceYears
            }
        };

        return await _repository.CreateAsync(ad);
    }

    public async Task<bool> UpdateAsync(int id, UpdateAdDto dto)
    {
        ValidateCategoryDetails(
            dto.CategoryId,
            dto.CarDetails,
            dto.PropertyDetails,
            dto.JobDetails);

        var ad = new Ad
        {
            Id = id,
            Title = dto.Title,
            Description = dto.Description,
            Price = dto.Price,
            City = dto.City,
            CategoryId = dto.CategoryId,
            CarDetails = dto.CarDetails == null ? null : new CarDetails
            {
                Brand = dto.CarDetails.Brand,
                Model = dto.CarDetails.Model,
                Year = dto.CarDetails.Year,
                Mileage = dto.CarDetails.Mileage,
                FuelType = dto.CarDetails.FuelType,
                Transmission = dto.CarDetails.Transmission,
                Condition = dto.CarDetails.Condition
            },
            PropertyDetails = dto.PropertyDetails == null ? null : new PropertyDetails
            {
                PropertyType = dto.PropertyDetails.PropertyType,
                DealType = dto.PropertyDetails.DealType,
                Rooms = dto.PropertyDetails.Rooms,
                Area = dto.PropertyDetails.Area,
                Floor = dto.PropertyDetails.Floor,
                TotalFloors = dto.PropertyDetails.TotalFloors
            },
            JobDetails = dto.JobDetails == null ? null : new JobDetails
            {
                Position = dto.JobDetails.Position,
                Company = dto.JobDetails.Company,
                MinSalary = dto.JobDetails.MinSalary,
                MaxSalary = dto.JobDetails.MaxSalary,
                EmploymentType = dto.JobDetails.EmploymentType,
                WorkSchedule = dto.JobDetails.WorkSchedule,
                ExperienceYears = dto.JobDetails.ExperienceYears
            }
        };

        return await _repository.UpdateAsync(ad);
    }

    private static void ValidateCategoryDetails(
        int categoryId,
        CarDetailsDto? carDetails,
        PropertyDetailsDto? propertyDetails,
        JobDetailsDto? jobDetails)
    {
        var detailsCount = (carDetails != null ? 1 : 0)
            + (propertyDetails != null ? 1 : 0)
            + (jobDetails != null ? 1 : 0);

        if (detailsCount > 1)
            throw new AdValidationException("Можно передать данные только одной категории.");

        if (carDetails != null && categoryId != 1)
            throw new AdValidationException("CarDetails разрешены только для категории Cars (CategoryId = 1).");

        if (propertyDetails != null && categoryId != 2)
            throw new AdValidationException("PropertyDetails разрешены только для категории Property (CategoryId = 2).");

        if (jobDetails != null && categoryId != 3)
            throw new AdValidationException("JobDetails разрешены только для категории Jobs (CategoryId = 3).");

        if (categoryId == 1 && carDetails != null)
        {
            var latestYear = DateTime.UtcNow.Year + 1;
            if (carDetails.Year < 1900 || carDetails.Year > latestYear)
                throw new AdValidationException($"Год выпуска автомобиля должен быть от 1900 до {latestYear}.");

            if (carDetails.Mileage < 0)
                throw new AdValidationException("Пробег автомобиля не может быть отрицательным.");

            if (string.IsNullOrWhiteSpace(carDetails.Brand))
                throw new AdValidationException("Укажите марку автомобиля.");

            if (string.IsNullOrWhiteSpace(carDetails.Model))
                throw new AdValidationException("Укажите модель автомобиля.");
        }

        if (categoryId == 2 && propertyDetails != null)
        {
            if (propertyDetails.Rooms <= 0)
                throw new AdValidationException("Количество комнат должно быть больше нуля.");

            if (propertyDetails.Area <= 0)
                throw new AdValidationException("Площадь объекта должна быть больше нуля.");

            if (propertyDetails.Floor < 0)
                throw new AdValidationException("Этаж не может быть отрицательным.");

            if (propertyDetails.TotalFloors < propertyDetails.Floor)
                throw new AdValidationException("Общее количество этажей не может быть меньше этажа объекта.");
        }

        if (categoryId == 3 && jobDetails != null)
        {
            if (jobDetails.MinSalary < 0 || jobDetails.MaxSalary < 0)
                throw new AdValidationException("Зарплата не может быть отрицательной.");

            if (jobDetails.MinSalary > jobDetails.MaxSalary)
                throw new AdValidationException("Минимальная зарплата не может превышать максимальную.");

            if (string.IsNullOrWhiteSpace(jobDetails.Position))
                throw new AdValidationException("Укажите должность.");
        }
    }

    public async Task<bool> DeleteAsync(int id)
    {
        return await _repository.DeleteAsync(id);
    }

    public async Task<bool> UpdateStatusAsync(int id, UpdateAdStatusDto dto)
    {
        var requestedStatus = dto.Status?.Trim();
        var status = requestedStatus?.ToLowerInvariant() switch
        {
            "active" => "Active",
            "inactive" => "Inactive",
            _ => null
        };

        if (status == null)
            throw new AdValidationException("Допустимые статусы: Active и Inactive.");

        return await _repository.UpdateStatusAsync(id, status);
    }

    private static AdResponseDto MapToDto(Ad ad)
    {
        return new AdResponseDto
        {
            Id = ad.Id,
            Title = ad.Title,
            Description = ad.Description,
            Price = ad.Price,
            City = ad.City,
            CategoryName = ad.Category?.Name ?? string.Empty,
            CreatedAt = ad.CreatedAt,

            CarDetails = ad.CarDetails == null ? null : new CarDetailsDto
            {
                Brand = ad.CarDetails.Brand,
                Model = ad.CarDetails.Model,
                Year = ad.CarDetails.Year,
                Mileage = ad.CarDetails.Mileage,
                FuelType = ad.CarDetails.FuelType,
                Transmission = ad.CarDetails.Transmission,
                Condition = ad.CarDetails.Condition
            },

            PropertyDetails = ad.PropertyDetails == null ? null : new PropertyDetailsDto
            {
                PropertyType = ad.PropertyDetails.PropertyType,
                DealType = ad.PropertyDetails.DealType,
                Rooms = ad.PropertyDetails.Rooms,
                Area = ad.PropertyDetails.Area,
                Floor = ad.PropertyDetails.Floor,
                TotalFloors = ad.PropertyDetails.TotalFloors
            },

            JobDetails = ad.JobDetails == null ? null : new JobDetailsDto
            {
                Position = ad.JobDetails.Position,
                Company = ad.JobDetails.Company,
                MinSalary = ad.JobDetails.MinSalary,
                MaxSalary = ad.JobDetails.MaxSalary,
                EmploymentType = ad.JobDetails.EmploymentType,
                WorkSchedule = ad.JobDetails.WorkSchedule,
                ExperienceYears = ad.JobDetails.ExperienceYears
            }
        };
    }
}
