using BilliardManagement.Application.DTOs.Sessions;

namespace BilliardManagement.Application.DTOs.Invoices;

public class InvoiceDto
{
    public Guid Id { get; set; }
    public Guid SessionId { get; set; }
    public string TableNumber { get; set; } = string.Empty;
    public decimal SessionAmount { get; set; }
    public decimal FoodAmount { get; set; }
    public decimal DiscountAmount { get; set; }
    public decimal FinalAmount { get; set; }
    public int? TotalMinutes { get; set; }
    public string PaymentMethod { get; set; } = string.Empty;
    public DateTime PaidAt { get; set; }
    public string CashierName { get; set; } = string.Empty;
    public List<OrderItemDto> OrderItems { get; set; } = new();
}
