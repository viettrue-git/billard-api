namespace BilliardManagement.Application.DTOs.Tables;
public class CloseTableRequest
{
    public decimal DiscountAmount { get; set; }
    public string PaymentMethod { get; set; } = "Cash";
    public string? Notes { get; set; }
}
