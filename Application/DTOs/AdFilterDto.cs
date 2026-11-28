namespace Application.DTOs.Ads;

public class AdFilterDto
{
    public string? Search { get; set; }
    public int? CategoryId { get; set; }
    public string? City { get; set; }
    public decimal? MinPrice { get; set; }
    public decimal? MaxPrice { get; set; }
    public string? Brand { get; set; }
    public string? Model { get; set; }
    public int? Year { get; set; }
    public int? Mileage { get; set; }
    public string? FuelType { get; set; }
    public string? Transmission { get; set; }
    public string? PropertyType { get; set; }
    public string? DealType { get; set; }
    public int? Rooms { get; set; }
    public decimal? MinArea { get; set; }
    public decimal? MaxArea { get; set; }
    public int? Floor { get; set; }
    public string? Position { get; set; }
    public string? Company { get; set; }
    public decimal? MinSalary { get; set; }
    public decimal? MaxSalary { get; set; }
    public string? EmploymentType { get; set; }
    public string? WorkSchedule { get; set; }
    public int? ExperienceYears { get; set; }

    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 10;
}
