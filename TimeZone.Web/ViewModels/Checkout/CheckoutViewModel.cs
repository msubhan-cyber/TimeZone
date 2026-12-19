using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using TimeZone.Application.DTOs.Carts;
using TimeZone.Application.DTOs.Orders;
using TimeZone.Domain.Enums;

namespace TimeZone.Web.ViewModels.Checkout;

public class CheckoutViewModel
{
    [Required(ErrorMessage = "Please enter the receiver's name.")]
    [StringLength(100)]
    [Display(Name = "Full name")]
    public string ShipName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Please enter a phone number.")]
    [RegularExpression(@"^[0-9+\-\s]{10,20}$", ErrorMessage = "Please enter a valid phone number.")]
    [Display(Name = "Phone")]
    public string ShipPhone { get; set; } = string.Empty;

    [Required(ErrorMessage = "Please enter the address.")]
    [StringLength(250)]
    [Display(Name = "Address")]
    public string ShipAddress { get; set; } = string.Empty;

    [Required(ErrorMessage = "Please enter the city.")]
    [StringLength(100)]
    [Display(Name = "City")]
    public string ShipCity { get; set; } = string.Empty;

    [StringLength(20)]
    [Display(Name = "Postal code")]
    public string? ShipPostalCode { get; set; }

    [Display(Name = "Payment method")]
    public PaymentMethod PaymentMethod { get; set; } = PaymentMethod.COD;

    [EmailAddress(ErrorMessage = "Please enter a valid email address.")]
    [StringLength(150)]
    [Display(Name = "Email address")]
    public string? GuestEmail { get; set; }

    [BindNever]
    [ValidateNever]
    public bool IsGuest { get; set; }

    [BindNever]
    [ValidateNever]
    public CartDto Cart { get; set; } = CartDto.Empty;

    public CheckoutDto ToDto() => new()
    {
        ShipName = ShipName,
        ShipPhone = ShipPhone,
        ShipAddress = ShipAddress,
        ShipCity = ShipCity,
        ShipPostalCode = ShipPostalCode,
        PaymentMethod = PaymentMethod
    };
}