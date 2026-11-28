namespace Application.DTOs.Ads;

public class AdResponseDto
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public string City { get; set; } = string.Empty;
    public string CategoryName { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }

    public CarDetailsDto? CarDetails { get; set; }
    public PropertyDetailsDto? PropertyDetails { get; set; }
    public JobDetailsDto? JobDetails { get; set; }
}