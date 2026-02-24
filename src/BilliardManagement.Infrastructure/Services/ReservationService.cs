using BilliardManagement.Application.DTOs.Reservations;
using BilliardManagement.Application.Interfaces;
using BilliardManagement.Domain.Entities;
using BilliardManagement.Domain.Enums;
using BilliardManagement.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace BilliardManagement.Infrastructure.Services;

public class ReservationService : IReservationService
{
    private readonly AppDbContext _context;
    public ReservationService(AppDbContext context) => _context = context;

    public async Task<List<ReservationDto>> GetAllAsync(string? status = null)
    {
        var query = _context.Reservations.Include(r => r.Table).AsQueryable();
        if (!string.IsNullOrEmpty(status) && Enum.TryParse<ReservationStatus>(status, out var s))
            query = query.Where(r => r.Status == s);

        var list = await query.OrderByDescending(r => r.ReservedDate).ThenBy(r => r.StartTime).ToListAsync();
        return list.Select(r => new ReservationDto
        {
            Id = r.Id,
            CustomerName = r.CustomerName,
            CustomerPhone = r.CustomerPhone,
            TableId = r.TableId,
            TableNumber = r.Table.TableNumber,
            ReservedDate = r.ReservedDate.ToString("yyyy-MM-dd"),
            StartTime = r.StartTime.ToString("HH:mm"),
            EndTime = r.EndTime.ToString("HH:mm"),
            DepositAmount = r.DepositAmount,
            Status = r.Status.ToString(),
            Notes = r.Notes
        }).ToList();
    }

    public async Task<ReservationDto> CreateAsync(CreateReservationRequest request)
    {
        var table = await _context.BilliardTables.FindAsync(request.TableId)
            ?? throw new InvalidOperationException("Bàn không tồn tại");

        var reservation = new Reservation
        {
            CustomerName = request.CustomerName,
            CustomerPhone = request.CustomerPhone,
            TableId = request.TableId,
            ReservedDate = DateOnly.Parse(request.ReservedDate),
            StartTime = TimeOnly.Parse(request.StartTime),
            EndTime = TimeOnly.Parse(request.EndTime),
            DepositAmount = request.DepositAmount,
            Status = ReservationStatus.Pending,
            Notes = request.Notes
        };
        _context.Reservations.Add(reservation);
        await _context.SaveChangesAsync();

        return new ReservationDto
        {
            Id = reservation.Id,
            CustomerName = reservation.CustomerName,
            CustomerPhone = reservation.CustomerPhone,
            TableId = reservation.TableId,
            TableNumber = table.TableNumber,
            ReservedDate = reservation.ReservedDate.ToString("yyyy-MM-dd"),
            StartTime = reservation.StartTime.ToString("HH:mm"),
            EndTime = reservation.EndTime.ToString("HH:mm"),
            DepositAmount = reservation.DepositAmount,
            Status = reservation.Status.ToString(),
            Notes = reservation.Notes
        };
    }

    public async Task<ReservationDto> UpdateStatusAsync(Guid id, string status)
    {
        var reservation = await _context.Reservations.Include(r => r.Table).FirstOrDefaultAsync(r => r.Id == id)
            ?? throw new InvalidOperationException("Reservation không tồn tại");

        if (Enum.TryParse<ReservationStatus>(status, out var s))
            reservation.Status = s;

        await _context.SaveChangesAsync();
        return new ReservationDto
        {
            Id = reservation.Id,
            CustomerName = reservation.CustomerName,
            CustomerPhone = reservation.CustomerPhone,
            TableId = reservation.TableId,
            TableNumber = reservation.Table.TableNumber,
            ReservedDate = reservation.ReservedDate.ToString("yyyy-MM-dd"),
            StartTime = reservation.StartTime.ToString("HH:mm"),
            EndTime = reservation.EndTime.ToString("HH:mm"),
            DepositAmount = reservation.DepositAmount,
            Status = reservation.Status.ToString(),
            Notes = reservation.Notes
        };
    }
}
