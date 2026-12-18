using System.ComponentModel.DataAnnotations;

namespace TimeZone.Web.ViewModels.Pages;

public class ContactViewModel
{
    [Required(ErrorMessage = "Please enter your name.")]
    [StringLength(100)]
    [Display(Name = "Full name")]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "Please enter your email.")]
    [EmailAddress(ErrorMessage = "Please enter a valid email address.")]
    [StringLength(150)]
    [Display(Name = "Email address")]
    public string Email { get; set; } = string.Empty;

    [Phone(ErrorMessage = "Please enter a valid phone number.")]
    [StringLength(30)]
    [Display(Name = "Phone (optional)")]
    public string? Phone { get; set; }

    [Required(ErrorMessage = "Please choose a subject.")]
    [StringLength(100)]
    public string Subject { get; set; } = string.Empty;

    [Display(Name = "Order number (optional)")]
    [StringLength(30)]
    public string? OrderNumber { get; set; }

    [Required(ErrorMessage = "Please write your message.")]
    [StringLength(2000, MinimumLength = 10, ErrorMessage = "Your message should be between 10 and 2000 characters.")]
    public string Message { get; set; } = string.Empty;
}
