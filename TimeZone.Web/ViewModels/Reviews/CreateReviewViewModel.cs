using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using TimeZone.Application.DTOs.Reviews;

namespace TimeZone.Web.ViewModels.Reviews;

public class CreateReviewViewModel
{
    public int OrderId { get; set; }
    public int OrderItemId { get; set; }

    [Range(1, 5, ErrorMessage = "Please select a rating from 1 to 5.")]
    [Display(Name = "Rating")]
    public byte Rating { get; set; }

    [StringLength(1000, ErrorMessage = "Comment can be at most 1000 characters.")]
    [Display(Name = "Your review")]
    public string? Comment { get; set; }

    [BindNever]
    [ValidateNever]
    public string ProductName { get; set; } = string.Empty;

    [BindNever]
    [ValidateNever]
    public string? ImageUrl { get; set; }

    [BindNever]
    [ValidateNever]
    public string OrderNumber { get; set; } = string.Empty;

    public CreateReviewDto ToDto() => new()
    {
        OrderItemId = OrderItemId,
        Rating = Rating,
        Comment = Comment
    };
}