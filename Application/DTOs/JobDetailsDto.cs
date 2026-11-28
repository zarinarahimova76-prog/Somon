namespace Application.DTOs.Ads;

public class JobDetailsDto
{
    public string Position { get; set; } = string.Empty;
    public string Company { get; set; } = string.Empty;
    public decimal MinSalary { get; set; }
    public decimal MaxSalary { get; set; }
    public string EmploymentType { get; set; } = string.Empty;
    public string WorkSchedule { get; set; } = string.Empty;
    public int ExperienceYears { get; set; }
}