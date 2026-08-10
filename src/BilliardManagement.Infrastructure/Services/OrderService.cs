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
        var session = await LoadActiveSessionAsync(sessionId);

        var product = await _context.Products.FindAsync(request.ProductId)
            ?? throw new InvalidOperationException("Sản phẩm không tồn tại");

        var existingItem = session.OrderItems.FirstOrDefault(o => o.ProductId == request.ProductId);
        if (existingItem != null)
        {
            existingItem.Quantity += request.Quantity;
        }
        else
        {
            var orderItem = new OrderItem
            {
                SessionId = sessionId,
                ProductId = request.ProductId,
                Quantity = request.Quantity,
                UnitPrice = product.Price,
                Note = request.Note
            };
            _context.OrderItems.Add(orderItem);
        }
        product.Stock -= request.Quantity;
        await _context.SaveChangesAsync();

        return await MapToSessionDtoAsync(session);
    }

    public async Task<SessionDto> UpdateOrderItemAsync(Guid sessionId, Guid orderItemId, int quantity)
    {
        if (quantity < 1) throw new InvalidOperationException("Số lượng phải lớn hơn 0");

        var session = await LoadActiveSessionAsync(sessionId);
        var orderItem = session.OrderItems.FirstOrDefault(o => o.Id == orderItemId)
            ?? throw new InvalidOperationException("Sản phẩm không tồn tại trong hóa đơn");

        var product = await _context.Products.FindAsync(orderItem.ProductId)
            ?? throw new InvalidOperationException("Sản phẩm không tồn tại");

        product.Stock -= quantity - orderItem.Quantity;
        orderItem.Quantity = quantity;
        await _context.SaveChangesAsync();

        return await MapToSessionDtoAsync(session);
    }

    public async Task<SessionDto> RemoveOrderItemAsync(Guid sessionId, Guid orderItemId)
    {
        var session = await LoadActiveSessionAsync(sessionId);
        var orderItem = session.OrderItems.FirstOrDefault(o => o.Id == orderItemId)
            ?? throw new InvalidOperationException("Sản phẩm không tồn tại trong hóa đơn");

        var product = await _context.Products.FindAsync(orderItem.ProductId);
        if (product != null) product.Stock += orderItem.Quantity;

        session.OrderItems.Remove(orderItem);
        _context.OrderItems.Remove(orderItem);
        await _context.SaveChangesAsync();

        return await MapToSessionDtoAsync(session);
    }

    private async Task<TableSession> LoadActiveSessionAsync(Guid sessionId)
    {
        return await _context.TableSessions
            .Include(s => s.Table)
            .Include(s => s.OrderItems).ThenInclude(o => o.Product)
            .FirstOrDefaultAsync(s => s.Id == sessionId && s.Status == SessionStatus.Active)
            ?? throw new InvalidOperationException("Session không tồn tại hoặc đã đóng");
    }

    private async Task<SessionDto> MapToSessionDtoAsync(TableSession session)
    {
        foreach (var item in session.OrderItems.Where(o => o.Product == null))
        {
            await _context.Entry(item).Reference(o => o.Product).LoadAsync();
        }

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
