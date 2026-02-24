using BilliardManagement.Application.DTOs.Orders;
using BilliardManagement.Application.DTOs.Sessions;
using BilliardManagement.Application.Interfaces;
using BilliardManagement.Domain.Entities;
using BilliardManagement.Domain.Enums;
using BilliardManagement.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace BilliardManagement.Infrastructure.Services;

public class OrderService : IOrderService
{
    private readonly AppDbContext _context;
    public OrderService(AppDbContext context) => _context = context;

    public async Task<SessionDto> AddOrderToSessionAsync(Guid sessionId, AddOrderRequest request)
    {
        var session = await _context.TableSessions
            .Include(s => s.Table)
            .Include(s => s.OrderItems).ThenInclude(o => o.Product)
            .FirstOrDefaultAsync(s => s.Id == sessionId && s.Status == SessionStatus.Active)
            ?? throw new InvalidOperationException("Session không tồn tại hoặc đã đóng");

        var product = await _context.Products.FindAsync(request.ProductId)
            ?? throw new InvalidOperationException("Sản phẩm không tồn tại");

        var orderItem = new OrderItem
        {
            SessionId = sessionId,
            ProductId = request.ProductId,
            Quantity = request.Quantity,
            UnitPrice = product.Price,
            Note = request.Note
        };
        _context.OrderItems.Add(orderItem);
        product.Stock -= request.Quantity;
        await _context.SaveChangesAsync();

        await _context.Entry(orderItem).Reference(o => o.Product).LoadAsync();
        session.OrderItems.Add(orderItem);

        return new SessionDto
        {
            Id = session.Id,
            TableId = session.TableId,
            TableNumber = session.Table.TableNumber,
            OpenedAt = session.OpenedAt,
            Status = session.Status.ToString(),
            Notes = session.Notes,
            OrderItems = session.OrderItems.Select(o => new OrderItemDto
            {
                Id = o.Id,
                ProductId = o.ProductId,
                ProductName = o.Product?.Name ?? string.Empty,
                Quantity = o.Quantity,
                UnitPrice = o.UnitPrice,
                Note = o.Note
            }).ToList()
        };
    }
}
