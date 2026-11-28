using System.ComponentModel.DataAnnotations;

namespace Application.DTOs.Favorites;

public class AddFavoriteDto
{
    [Range(1, int.MaxValue)]
    public int UserId { get; set; }

    [Range(1, int.MaxValue)]
    public int AdId { get; set; }
}
