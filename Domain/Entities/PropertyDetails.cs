namespace Domain.Entities;

public class PropertyDetails
{
    public int Id { get; set; }
    public int AdId { get; set; }

    public string PropertyType { get; set; } = string.Empty;
    public string DealType { get; set; } = string.Empty;

    public int Rooms { get; set; }
    public decimal Area { get; set; }
    public int Floor { get; set; }
    public int TotalFloors { get; set; }

    public Ad Ad { get; set; } = null!;
}