using BilliardManagement.API.Common;
using BilliardManagement.Application.Common;
using BilliardManagement.Application.DTOs.Auth;
using BilliardManagement.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BilliardManagement.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;
    private readonly IManagerPinService _managerPinService;

    public AuthController(IAuthService authService, IManagerPinService managerPinService)
    {
        _authService = authService;
        _managerPinService = managerPinService;
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginRequest request)
    {
        var result = await _authService.LoginAsync(request);
        if (result == null)
            return Unauthorized(ApiResponse<string>.Fail("Tên đăng nhập hoặc mật khẩu không đúng"));
        return Ok(ApiResponse<LoginResponse>.Ok(result, "Đăng nhập thành công"));
    }

    /// <summary>Kiểm tra hệ thống đã thiết lập mã PIN quản lý hay chưa.</summary>
    [HttpGet("pin/status")]
    [Authorize]
    public async Task<IActionResult> GetPinStatus()
    {
        var isConfigured = await _managerPinService.IsConfiguredAsync();
        return Ok(ApiResponse<ManagerPinStatusDto>.Ok(new ManagerPinStatusDto { IsConfigured = isConfigured }));
    }

    /// <summary>Xác thực mã PIN quản lý trước khi mở màn hình nhạy cảm.</summary>
    [HttpPost("pin/verify")]
    [Authorize]
    public async Task<IActionResult> VerifyPin([FromBody] VerifyManagerPinRequest request)
    {
        var result = await _managerPinService.VerifyAsync(request.Pin, HttpContext.GetClientKey());

        return result switch
        {
            ManagerPinResult.Success => Ok(ApiResponse<string>.Ok("ok", "Xác thực thành công")),

            ManagerPinResult.NotConfigured => StatusCode(StatusCodes.Status403Forbidden, new ApiResponse<string>
            {
                Success = false,
                Message = ManagerPinMessages.NotConfigured,
                Data = ManagerPinMessages.NotConfiguredCode
            }),

            ManagerPinResult.LockedOut => StatusCode(StatusCodes.Status429TooManyRequests,
                ApiResponse<string>.Fail(ManagerPinMessages.LockedOut)),

            _ => StatusCode(StatusCodes.Status403Forbidden, ApiResponse<string>.Fail(ManagerPinMessages.Invalid))
        };
    }

    /// <summary>Đặt mới hoặc đổi mã PIN quản lý. Chỉ Admin được phép.</summary>
    [HttpPut("pin")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> SetPin([FromBody] SetManagerPinRequest request)
    {
        try
        {
            await _managerPinService.SetPinAsync(request.CurrentPin, request.NewPin);
            return Ok(ApiResponse<string>.Ok("ok", "Đã cập nhật mã PIN quản lý"));
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(ApiResponse<string>.Fail(ex.Message));
        }
    }
}
