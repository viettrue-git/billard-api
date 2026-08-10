namespace BilliardManagement.Application.DTOs.Tables;
public class OpenTableRequest
{
    public Guid TableId { get; set; }
    public string? Notes { get; set; }
    public DateTime? OpenedAt { get; set; }
}
