using BilliardManagement.Application.DTOs.Sessions;
using BilliardManagement.Application.DTOs.Tables;
using BilliardManagement.Application.Interfaces;
using BilliardManagement.Domain.Entities;
using BilliardManagement.Domain.Enums;
using BilliardManagement.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace BilliardManagement.Infrastructure.Services;

public class TableService : ITableService
{
    private readonly AppDbContext _context;

    public TableService(AppDbContext context) => _context = context;

    public async Task<List<TableDto>> GetAllTablesAsync()
    {
        var tables = await _context.BilliardTables
            .Include(t => t.Sessions.Where(s => s.Status == SessionStatus.Active))
                .ThenInclude(s => s.OpenedByUser)
            .OrderBy(t => t.TableNumber)
            .ToListAsync();

        return tables.Select(t =>
        {
            var activeSession = t.Sessions.FirstOrDefault();
            ActiveSessionDto? sessionDto = null;
            if (activeSession != null)
            {
                var minutes = (DateTime.UtcNow - activeSession.OpenedAt).TotalMinutes;
                sessionDto = new ActiveSessionDto
                {
                    SessionId = activeSession.Id,
                    OpenedAt = activeSession.OpenedAt,
                    OpenedByName = activeSession.OpenedByUser.Username,
                    CurrentAmount = (decimal)(minutes / 60.0) * t.HourlyRate
                };
            }
            return new TableDto
            {
                Id = t.Id,
                TableNumber = t.TableNumber,
                TableType = t.TableType.ToString(),
                HourlyRate = t.HourlyRate,
                Status = t.Status.ToString(),
                Description = t.Description,
                CurrentSession = sessionDto
            };
        }).ToList();
    }

    public async Task<SessionDto?> GetCurrentSessionAsync(Guid tableId)
    {
        var session = await _context.TableSessions
            .Include(s => s.Table)
            .Include(s => s.OrderItems).ThenInclude(o => o.Product)
            .FirstOrDefaultAsync(s => s.TableId == tableId && s.Status == SessionStatus.Active);

        return session == null ? null : MapToSessionDto(session);
    }

    public async Task<SessionDto> OpenTableAsync(Guid tableId, Guid userId, string? notes)
    {
        var table = await _context.BilliardTables.FindAsync(tableId)
            ?? throw new InvalidOperationException("Không tìm thấy bàn");

        if (table.Status != TableStatus.Available)
            throw new InvalidOperationException("Bàn đang được sử dụng hoặc bảo trì");

        var session = new TableSession
        {
            TableId = tableId,
            OpenedBy = userId,
            OpenedAt = DateTime.UtcNow,
            Status = SessionStatus.Active,
            Notes = notes
        };

        table.Status = TableStatus.Occupied;
        _context.TableSessions.Add(session);
        await _context.SaveChangesAsync();

        await _context.Entry(session).Reference(s => s.Table).LoadAsync();
        return MapToSessionDto(session);
    }

    public async Task<SessionDto> CloseTableAsync(Guid tableId, Guid userId, decimal discount, string paymentMethod)
    {
        var session = await _context.TableSessions
            .Include(s => s.Table)
            .Include(s => s.OrderItems).ThenInclude(o => o.Product)
            .FirstOrDefaultAsync(s => s.TableId == tableId && s.Status == SessionStatus.Active)
            ?? throw new InvalidOperationException("Không có session đang hoạt động");

        var closedAt = DateTime.UtcNow;
        var totalMinutes = (int)(closedAt - session.OpenedAt).TotalMinutes;
        var tableAmount = (decimal)(totalMinutes / 60.0) * session.Table.HourlyRate;
        var foodAmount = session.OrderItems.Sum(o => o.Quantity * o.UnitPrice);
        var totalAmount = tableAmount + foodAmount;
        var finalAmount = totalAmount - discount;

        session.ClosedAt = closedAt;
        session.TotalMinutes = totalMinutes;
        session.TableAmount = tableAmount;
        session.FoodAmount = foodAmount;
        session.TotalAmount = totalAmount;
        session.Status = SessionStatus.Closed;
        session.Table.Status = TableStatus.Available;

        var method = Enum.TryParse<PaymentMethod>(paymentMethod, out var pm) ? pm : PaymentMethod.Cash;
        var invoice = new Invoice
        {
            SessionId = session.Id,
            SessionAmount = tableAmount,
            FoodAmount = foodAmount,
            TotalAmount = totalAmount,
            DiscountAmount = discount,
            FinalAmount = finalAmount,
            PaymentMethod = method,
            PaidAt = closedAt,
            CashierId = userId
        };
        _context.Invoices.Add(invoice);
        await _context.SaveChangesAsync();

        return MapToSessionDto(session);
    }

    private static SessionDto MapToSessionDto(TableSession s) => new()
    {
        Id = s.Id,
        TableId = s.TableId,
        TableNumber = s.Table?.TableNumber ?? string.Empty,
        OpenedAt = s.OpenedAt,
        ClosedAt = s.ClosedAt,
        TotalMinutes = s.TotalMinutes,
        TableAmount = s.TableAmount,
        FoodAmount = s.FoodAmount,
        TotalAmount = s.TotalAmount,
        Status = s.Status.ToString(),
        Notes = s.Notes,
        OrderItems = s.OrderItems.Select(o => new OrderItemDto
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
