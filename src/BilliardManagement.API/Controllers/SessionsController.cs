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

    [HttpPut("{id}/orders/{orderItemId}")]
    public async Task<IActionResult> UpdateOrder(Guid id, Guid orderItemId, [FromBody] UpdateOrderRequest request)
    {
        try
        {
            var session = await _orderService.UpdateOrderItemAsync(id, orderItemId, request.Quantity);
            return Ok(ApiResponse<SessionDto>.Ok(session, "Đã cập nhật sản phẩm"));
        }
        catch (Exception ex)
        {
            return BadRequest(ApiResponse<string>.Fail(ex.Message));
        }
    }

    [HttpDelete("{id}/orders/{orderItemId}")]
    public async Task<IActionResult> RemoveOrder(Guid id, Guid orderItemId)
    {
        try
        {
            var session = await _orderService.RemoveOrderItemAsync(id, orderItemId);
            return Ok(ApiResponse<SessionDto>.Ok(session, "Đã xóa sản phẩm"));
        }
        catch (Exception ex)
        {
            return BadRequest(ApiResponse<string>.Fail(ex.Message));
        }
    }
}
