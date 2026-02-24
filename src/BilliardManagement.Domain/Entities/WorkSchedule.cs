using BilliardManagement.Domain.Enums;
namespace BilliardManagement.Domain.Entities;

public class WorkSchedule : BaseEntity
{
    public Guid EmployeeId { get; set; }
    public Guid ShiftId { get; set; }
    public DateOnly Date { get; set; }
    public WorkScheduleStatus Status { get; set; } = WorkScheduleStatus.Scheduled;
    
    public Employee Employee { get; set; } = null!;
    public Shift Shift { get; set; } = null!;
}
