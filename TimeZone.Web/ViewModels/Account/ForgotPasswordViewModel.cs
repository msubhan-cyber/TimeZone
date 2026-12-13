using System.ComponentModel.DataAnnotations;

namespace TimeZone.Web.ViewModels.Account
{
    public class ForgotPasswordViewModel
    {
        [Required, EmailAddress]
        public string Email { get; set; } = string.Empty;
    }
}