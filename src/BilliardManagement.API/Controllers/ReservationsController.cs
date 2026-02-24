using BilliardManagement.Application.Common;
using BilliardManagement.Application.DTOs.Reservations;
using BilliardManagement.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BilliardManagement.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class ReservationsController : ControllerBase
{
    private readonly IReservationService _reservationService;
    public ReservationsController(IReservationService reservationService) => _reservationService = reservationService;

    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] string? status = null)
    {
        var list = await _reservationService.GetAllAsync(status);
        return Ok(ApiResponse<List<ReservationDto>>.Ok(list));
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateReservationRequest request)
    {
        try
        {
            var result = await _reservationService.CreateAsync(request);
            return Ok(ApiResponse<ReservationDto>.Ok(result, "Tạo đặt bàn thành công"));
        }
        catch (Exception ex)
        {
            return BadRequest(ApiResponse<string>.Fail(ex.Message));
        }
    }

    [HttpPut("{id}/status")]
    public async Task<IActionResult> UpdateStatus(Guid id, [FromBody] UpdateStatusRequest request)
    {
        try
        {
            var result = await _reservationService.UpdateStatusAsync(id, request.Status);
            return Ok(ApiResponse<ReservationDto>.Ok(result));
        }
        catch (Exception ex)
        {
            return BadRequest(ApiResponse<string>.Fail(ex.Message));
        }
    }
}

public class UpdateStatusRequest
{
    public string Status { get; set; } = string.Empty;
}
