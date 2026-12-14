using System.ComponentModel.DataAnnotations;
using TimeZone.Application.DTOs.Warranties;

namespace TimeZone.Web.ViewModels.Admin;

public class WarrantyPolicyFormViewModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Please enter the policy name.")]
    [StringLength(100)]
    [Display(Name = "Policy name")]
    public string Name { get; set; } = string.Empty;

    [Range(1, 120, ErrorMessage = "Duration must be between 1 and 120 months.")]
    [Display(Name = "Duration (months)")]
    public int DurationMonths { get; set; } = 12;

    [Required(ErrorMessage = "Please describe what the warranty covers.")]
    [StringLength(500)]
    [Display(Name = "Coverage")]
    public string Coverage { get; set; } = string.Empty;

    [StringLength(2000)]
    [Display(Name = "Terms & conditions")]
    public string? Terms { get; set; }

    [Display(Name = "Active")]
    public bool IsActive { get; set; } = true;

    public bool IsNew => Id == 0;

    public static WarrantyPolicyFormViewModel From(WarrantyPolicyDto dto) => new()
    {
        Id = dto.Id,
        Name = dto.Name,
        DurationMonths = dto.DurationMonths,
        Coverage = dto.Coverage,
        Terms = dto.Terms,
        IsActive = dto.IsActive
    };

    public WarrantyPolicyDto ToDto() => new()
    {
        Id = Id,
        Name = Name,
        DurationMonths = DurationMonths,
        Coverage = Coverage,
        Terms = Terms,
        IsActive = IsActive
    };
}