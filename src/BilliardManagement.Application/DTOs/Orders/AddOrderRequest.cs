namespace BilliardManagement.Application.DTOs.Orders;
public class AddOrderRequest
{
    public Guid ProductId { get; set; }
    public int Quantity { get; set; }
    public string? Note { get; set; }
}
