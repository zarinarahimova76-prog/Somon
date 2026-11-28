namespace Application.DTOs.Ads;

public class PropertyDetailsDto
{
    public string PropertyType { get; set; } = string.Empty;
    public string DealType { get; set; } = string.Empty;
    public int Rooms { get; set; }
    public decimal Area { get; set; }
    public int Floor { get; set; }
    public int TotalFloors { get; set; }
}