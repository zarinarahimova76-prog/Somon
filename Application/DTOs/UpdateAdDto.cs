using System.ComponentModel.DataAnnotations;

namespace Application.DTOs.Ads;

public class UpdateAdDto
{
    [Required]
    [MaxLength(150)]
    public string Title { get; set; } = string.Empty;

    [MaxLength(2000)]
    public string Description { get; set; } = string.Empty;

    [Range(0, 100000000)]
    public decimal Price { get; set; }

    [Required]
    public string City { get; set; } = string.Empty;

    [Range(1, int.MaxValue)]
    public int CategoryId { get; set; }

    public CarDetailsDto? CarDetails { get; set; }
    public PropertyDetailsDto? PropertyDetails { get; set; }
    public JobDetailsDto? JobDetails { get; set; }
}
