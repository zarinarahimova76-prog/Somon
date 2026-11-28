namespace Domain.Entities;

public class JobDetails
{
    public int Id { get; set; }
    public int AdId { get; set; }

    public string Position { get; set; } = string.Empty;
    public string Company { get; set; } = string.Empty;

    public decimal MinSalary { get; set; }
    public decimal MaxSalary { get; set; }

    public string EmploymentType { get; set; } = string.Empty;
    public string WorkSchedule { get; set; } = string.Empty;
    public int ExperienceYears { get; set; }

    public Ad Ad { get; set; } = null!;
}