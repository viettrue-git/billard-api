using BilliardManagement.Domain.Enums;
namespace BilliardManagement.Domain.Entities;

public class Reservation : BaseEntity
{
    public string CustomerName { get; set; } = string.Empty;
    public string CustomerPhone { get; set; } = string.Empty;
    public Guid TableId { get; set; }
    public DateOnly ReservedDate { get; set; }
    public TimeOnly StartTime { get; set; }
    public TimeOnly EndTime { get; set; }
    public decimal DepositAmount { get; set; }
    public ReservationStatus Status { get; set; } = ReservationStatus.Pending;
    public string? Notes { get; set; }
    
    public BilliardTable Table { get; set; } = null!;
}
