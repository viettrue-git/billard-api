using BilliardManagement.Application.Common;
using BilliardManagement.Application.DTOs.Orders;
using BilliardManagement.Application.DTOs.Sessions;
using BilliardManagement.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BilliardManagement.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class SessionsController : ControllerBase
{
    private readonly IOrderService _orderService;
    public SessionsController(IOrderService orderService) => _orderService = orderService;

    [HttpPost("{id}/orders")]
    public async Task<IActionResult> AddOrder(Guid id, [FromBody] AddOrderRequest request)
    {
        try
        {
            var session = await _orderService.AddOrderToSessionAsync(id, request);
            return Ok(ApiResponse<SessionDto>.Ok(session, "Đã thêm sản phẩm"));
        }
        catch (Exception ex)
        {
            return BadRequest(ApiResponse<string>.Fail(ex.Message));
        }
    }
}
