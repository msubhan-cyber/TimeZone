using System.ComponentModel.DataAnnotations;
using TimeZone.Application.DTOs.Returns;

namespace TimeZone.Web.ViewModels.Returns;

public class CreateReturnViewModel : IValidatableObject
{
    public int OrderId { get; set; }

    public string OrderNumber { get; set; } = string.Empty;

    [Required(ErrorMessage = "Please tell us why you want to return the items.")]
    [StringLength(500, ErrorMessage = "Reason can be at most 500 characters.")]
    [Display(Name = "Reason for return")]
    public string Reason { get; set; } = string.Empty;

    public List<ReturnLineViewModel> Items { get; set; } = new();

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (!Items.Any(i => i.Quantity > 0))
            yield return new ValidationResult("Please select at least one item to return.");

        foreach (var item in Items.Where(i => i.Quantity < 0))
            yield return new ValidationResult($"Quantity for {item.ProductName} cannot be negative.");
    }

    public CreateReturnDto ToDto() => new()
    {
        OrderId = OrderId,
        Reason = Reason,
        Items = Items
            .Where(i => i.Quantity > 0)
            .Select(i => new CreateReturnItemDto { OrderItemId = i.OrderItemId, Quantity = i.Quantity })
            .ToList()
    };
}

public class ReturnLineViewModel
{
    public int OrderItemId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public string? ImageUrl { get; set; }
    public decimal UnitPrice { get; set; }
    public int MaxQuantity { get; set; }
    public int Quantity { get; set; }
}