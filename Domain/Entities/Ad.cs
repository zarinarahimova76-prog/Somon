namespace Domain.Entities;

public class Ad
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public int CategoryId { get; set; }

    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;

    public decimal Price { get; set; }
    public string City { get; set; } = string.Empty;

    public string Status { get; set; } = "Active";
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime ExpiresAt { get; set; }
    public DateTime? UpdatedAt { get; set; }

    public ApplicationUser User { get; set; } = null!;
    public Category Category { get; set; } = null!;

    public CarDetails? CarDetails { get; set; }
    public PropertyDetails? PropertyDetails { get; set; }
    public JobDetails? JobDetails { get; set; }
}
