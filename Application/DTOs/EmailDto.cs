using System.ComponentModel.DataAnnotations;

namespace Application.DTOs;

public class EmailDto
{
    [Required]
    [EmailAddress]
    [MaxLength(256)]
    public string Email { get; set; } = string.Empty;
}
