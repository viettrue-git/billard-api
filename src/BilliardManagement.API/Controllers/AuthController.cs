using BilliardManagement.Application.Common;
using BilliardManagement.Application.DTOs.Auth;
using BilliardManagement.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace BilliardManagement.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;
    public AuthController(IAuthService authService) => _authService = authService;

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginRequest request)
    {
        var result = await _authService.LoginAsync(request);
        if (result == null)
            return Unauthorized(ApiResponse<string>.Fail("Tên đăng nhập hoặc mật khẩu không đúng"));
        return Ok(ApiResponse<LoginResponse>.Ok(result, "Đăng nhập thành công"));
    }
}
