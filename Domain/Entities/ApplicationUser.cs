using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Identity;

namespace Domain.Entities;

public class ApplicationUser : IdentityUser<int>
{
    public string FullName { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public bool IsActive { get; set; } = true;

    // Сохраняет привычное имя свойства в DTO и существующем коде Somon.
    [NotMapped]
    public string Phone
    {
        get => PhoneNumber ?? string.Empty;
        set => PhoneNumber = value;
    }
}
