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
    /// <summary>Bật/tắt giảm giá theo giờ chơi. Đang TẮT tạm thời - đổi thành true để bật lại.</summary>
    private const bool DiscountEnabled = false;
    private const decimal DiscountPerHourAfterThreshold = 5000m;
    private const int DiscountThresholdMinutes = 180;

    private readonly AppDbContext _context;

    public TableService(AppDbContext context) => _context = context;

    private static decimal CalculateTableFee(double minutes, decimal hourlyRate)
    {
        if (minutes <= 0)
            return 0m;

        if (!DiscountEnabled || minutes <= DiscountThresholdMinutes)
            return (decimal)(minutes / 60.0) * hourlyRate;

        var discountedRate = Math.Max(hourlyRate - DiscountPerHourAfterThreshold, 0m);
        var extraMinutes = minutes - DiscountThresholdMinutes;
        var thresholdHours = DiscountThresholdMinutes / 60.0m;
        return thresholdHours * hourlyRate + (decimal)(extraMinutes / 60.0) * discountedRate;
    }

    public async Task<List<TableDto>> GetAllTablesAsync()
    {
        var tables = await _context.BilliardTables
            .Include(t => t.Sessions.Where(s => s.Status == SessionStatus.Active))
                .ThenInclude(s => s.OpenedByUser)
            .Include(t => t.Sessions.Where(s => s.Status == SessionStatus.Active))
                .ThenInclude(s => s.OrderItems)
            .OrderBy(t => t.TableNumber)
            .ToListAsync();

        return tables.Select(t => MapToTableDto(t, t.Sessions.FirstOrDefault())).ToList();
    }

    public async Task<TableDto> UpdateHourlyRateAsync(Guid tableId, decimal hourlyRate)
    {
        if (hourlyRate <= 0)
            throw new InvalidOperationException("Giá thuê bàn phải lớn hơn 0");

        var table = await _context.BilliardTables
            .Include(t => t.Sessions.Where(s => s.Status == SessionStatus.Active))
                .ThenInclude(s => s.OpenedByUser)
            .Include(t => t.Sessions.Where(s => s.Status == SessionStatus.Active))
                .ThenInclude(s => s.OrderItems)
            .FirstOrDefaultAsync(t => t.Id == tableId)
            ?? throw new InvalidOperationException("Không tìm thấy bàn");

        table.HourlyRate = hourlyRate;
        table.UpdatedAt = DateTime.UtcNow;
        await _context.SaveChangesAsync();

        return MapToTableDto(table, table.Sessions.FirstOrDefault());
    }

    private static TableDto MapToTableDto(BilliardTable t, TableSession? activeSession)
    {
        ActiveSessionDto? sessionDto = null;
        if (activeSession != null)
        {
            var minutes = (DateTime.UtcNow - activeSession.OpenedAt).TotalMinutes;
            sessionDto = new ActiveSessionDto
            {
                SessionId = activeSession.Id,
                OpenedAt = activeSession.OpenedAt,
                OpenedByName = activeSession.OpenedByUser.Username,
                CurrentAmount = CalculateTableFee(minutes, t.HourlyRate),
                FoodAmount = activeSession.OrderItems.Sum(o => o.Quantity * o.UnitPrice)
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
    }

    public async Task<SessionDto?> GetCurrentSessionAsync(Guid tableId)
    {
        var session = await _context.TableSessions
            .Include(s => s.Table)
            .Include(s => s.OrderItems).ThenInclude(o => o.Product)
            .FirstOrDefaultAsync(s => s.TableId == tableId && s.Status == SessionStatus.Active);

        return session == null ? null : MapToSessionDto(session);
    }

    public async Task<SessionDto> OpenTableAsync(Guid tableId, Guid userId, string? notes, DateTime? openedAt = null)
    {
        var table = await _context.BilliardTables.FindAsync(tableId)
            ?? throw new InvalidOperationException("Không tìm thấy bàn");

        if (table.Status != TableStatus.Available)
            throw new InvalidOperationException("Bàn đang được sử dụng hoặc bảo trì");

        var resolvedOpenedAt = DateTime.UtcNow;
        if (openedAt.HasValue)
        {
            resolvedOpenedAt = openedAt.Value.Kind == DateTimeKind.Unspecified
                ? DateTime.SpecifyKind(openedAt.Value, DateTimeKind.Utc)
                : openedAt.Value.ToUniversalTime();

            if (resolvedOpenedAt > DateTime.UtcNow.AddMinutes(1))
                throw new InvalidOperationException("Giờ mở bàn không được ở tương lai");

            if (resolvedOpenedAt < DateTime.UtcNow.AddHours(-24))
                throw new InvalidOperationException("Giờ mở bàn không được quá 24 giờ trước hiện tại");
        }

        var session = new TableSession
        {
            TableId = tableId,
            OpenedBy = userId,
            OpenedAt = resolvedOpenedAt,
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
        var tableAmount = CalculateTableFee(totalMinutes, session.Table.HourlyRate);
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
