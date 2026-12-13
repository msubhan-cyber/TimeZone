using System.ComponentModel.DataAnnotations;
using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using TimeZone.Application.DTOs.Carts;
using TimeZone.Application.DTOs.Orders;
using TimeZone.Domain.Enums;

namespace TimeZone.Web.ViewModels.Checkout;

public class CheckoutViewModel : IValidatableObject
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

    [Display(Name = "Card holder name")]
    public string? CardHolderName { get; set; }

    [Display(Name = "Card number")]
    public string? CardNumber { get; set; }

    [Display(Name = "Month")]
    public int? ExpiryMonth { get; set; }

    [Display(Name = "Year")]
    public int? ExpiryYear { get; set; }

    [Display(Name = "CVV")]
    public string? Cvv { get; set; }

    [BindNever]
    [ValidateNever]
    public CartDto Cart { get; set; } = CartDto.Empty;

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (PaymentMethod != PaymentMethod.Online)
            return Enumerable.Empty<ValidationResult>();

        return ValidateCard(CardHolderName, CardNumber, ExpiryMonth, ExpiryYear, Cvv);
    }

    public CheckoutDto ToDto() => new()
    {
        ShipName = ShipName,
        ShipPhone = ShipPhone,
        ShipAddress = ShipAddress,
        ShipCity = ShipCity,
        ShipPostalCode = ShipPostalCode,
        PaymentMethod = PaymentMethod,
        CardHolderName = PaymentMethod == PaymentMethod.Online ? CardHolderName?.Trim() : null,
        CardNumber = PaymentMethod == PaymentMethod.Online ? Digits(CardNumber) : null,
        ExpiryMonth = PaymentMethod == PaymentMethod.Online ? ExpiryMonth : null,
        ExpiryYear = PaymentMethod == PaymentMethod.Online ? ExpiryYear : null,
        Cvv = PaymentMethod == PaymentMethod.Online ? Cvv?.Trim() : null
    };

    public static string Digits(string? value) => Regex.Replace(value ?? string.Empty, @"[\s\-]", string.Empty);

    public static IEnumerable<ValidationResult> ValidateCard(string? holder, string? number, int? month, int? year, string? cvv)
    {
        if (string.IsNullOrWhiteSpace(holder))
            yield return new ValidationResult("Please enter the card holder name.", new[] { nameof(CardHolderName) });

        if (!Regex.IsMatch(Digits(number), @"^\d{13,19}$"))
            yield return new ValidationResult("Please enter a valid card number.", new[] { nameof(CardNumber) });

        if (month is null || month < 1 || month > 12)
            yield return new ValidationResult("Please enter a valid month (1-12).", new[] { nameof(ExpiryMonth) });

        if (year is null || year < 2000 || year > 2100)
            yield return new ValidationResult("Please enter a valid year.", new[] { nameof(ExpiryYear) });
        else if (month is >= 1 and <= 12 && new DateTime(year.Value, month.Value, 1).AddMonths(1) <= DateTime.Today)
            yield return new ValidationResult("This card has expired.", new[] { nameof(ExpiryYear) });

        if (!Regex.IsMatch(cvv?.Trim() ?? string.Empty, @"^\d{3,4}$"))
            yield return new ValidationResult("Please enter a valid CVV.", new[] { nameof(Cvv) });
    }
}