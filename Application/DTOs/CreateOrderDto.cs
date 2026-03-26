namespace BlazorOrderApp.Application.DTOs;

public class CreateOrderDto
{
    public string CustomerName { get; set; } = string.Empty;
    public string CustomerEmail { get; set; } = string.Empty;
    public string? Notes { get; set; }
    public List<CreateOrderItemDto> Items { get; set; } = [];
}
