namespace BilliardManagement.Application.DTOs.Reservations;
public class CreateReservationRequest
{
    public string CustomerName { get; set; } = string.Empty;
    public string CustomerPhone { get; set; } = string.Empty;
    public Guid TableId { get; set; }
    public string ReservedDate { get; set; } = string.Empty;
    public string StartTime { get; set; } = string.Empty;
    public string EndTime { get; set; } = string.Empty;
    public decimal DepositAmount { get; set; }
    public string? Notes { get; set; }
}
