using BilliardManagement.Application.DTOs.Reservations;
namespace BilliardManagement.Application.Interfaces;

public interface IReservationService
{
    Task<List<ReservationDto>> GetAllAsync(string? status = null);
    Task<ReservationDto> CreateAsync(CreateReservationRequest request);
    Task<ReservationDto> UpdateStatusAsync(Guid id, string status);
}
