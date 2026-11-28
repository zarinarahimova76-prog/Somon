namespace Domain.Entities;

public class CarDetails
{
    public int Id { get; set; }
    public int AdId { get; set; }

    public string Brand { get; set; } = string.Empty;
    public string Model { get; set; } = string.Empty;
    public int Year { get; set; }
    public int Mileage { get; set; }

    public string FuelType { get; set; } = string.Empty;
    public string Transmission { get; set; } = string.Empty;
    public string Condition { get; set; } = string.Empty;

    public Ad Ad { get; set; } = null!;
}