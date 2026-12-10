namespace TimeZone.Application.DTOs.Warranties;

public class WarrantyPolicyDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public int DurationMonths { get; set; }
    public string Coverage { get; set; } = string.Empty;
    public string? Terms { get; set; }
    public bool IsActive { get; set; } = true;
}