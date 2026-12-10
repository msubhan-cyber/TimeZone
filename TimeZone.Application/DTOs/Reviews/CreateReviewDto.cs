namespace TimeZone.Application.DTOs.Reviews;

public class CreateReviewDto
{
    public int OrderItemId { get; set; }
    public byte Rating { get; set; }
    public string? Comment { get; set; }
}