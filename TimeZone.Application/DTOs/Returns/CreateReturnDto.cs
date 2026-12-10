namespace TimeZone.Application.DTOs.Returns;

public class CreateReturnDto
{
    public int OrderId { get; set; }
    public string Reason { get; set; } = string.Empty;
    public List<CreateReturnItemDto> Items { get; set; } = new();
}

public class CreateReturnItemDto
{
    public int OrderItemId { get; set; }
    public int Quantity { get; set; }
}