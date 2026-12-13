using System.ComponentModel.DataAnnotations;
using TimeZone.Application.DTOs.Orders;
using TimeZone.Application.DTOs.Payments;
using TimeZone.Web.ViewModels.Checkout;

namespace TimeZone.Web.ViewModels.Orders;

public class OrderDetailsViewModel
{
    public OrderDetailsDto Order { get; set; } = null!;
    public RetryPaymentViewModel Payment { get; set; } = new();
}

public class RetryPaymentViewModel : IValidatableObject
{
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

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        => CheckoutViewModel.ValidateCard(CardHolderName, CardNumber, ExpiryMonth, ExpiryYear, Cvv);

    public PaymentRequestDto ToDto() => new()
    {
        CardHolderName = CardHolderName?.Trim() ?? string.Empty,
        CardNumber = CheckoutViewModel.Digits(CardNumber),
        ExpiryMonth = ExpiryMonth ?? 0,
        ExpiryYear = ExpiryYear ?? 0,
        Cvv = Cvv?.Trim() ?? string.Empty
    };
}