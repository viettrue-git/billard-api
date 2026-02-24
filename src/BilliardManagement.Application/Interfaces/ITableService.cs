using BilliardManagement.Application.DTOs.Tables;
using BilliardManagement.Application.DTOs.Sessions;
namespace BilliardManagement.Application.Interfaces;

public interface ITableService
{
    Task<List<TableDto>> GetAllTablesAsync();
    Task<SessionDto?> GetCurrentSessionAsync(Guid tableId);
    Task<SessionDto> OpenTableAsync(Guid tableId, Guid userId, string? notes);
    Task<SessionDto> CloseTableAsync(Guid tableId, Guid userId, decimal discount, string paymentMethod);
}
