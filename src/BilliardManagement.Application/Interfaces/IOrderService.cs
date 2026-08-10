using BilliardManagement.Application.DTOs.Orders;
using BilliardManagement.Application.DTOs.Sessions;
namespace BilliardManagement.Application.Interfaces;

public interface IOrderService
{
    Task<SessionDto> AddOrderToSessionAsync(Guid sessionId, AddOrderRequest request);
    Task<SessionDto> UpdateOrderItemAsync(Guid sessionId, Guid orderItemId, int quantity);
    Task<SessionDto> RemoveOrderItemAsync(Guid sessionId, Guid orderItemId);
}
