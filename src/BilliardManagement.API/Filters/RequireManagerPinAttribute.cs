using BilliardManagement.API.Common;
using BilliardManagement.Application.Common;
using BilliardManagement.Application.DTOs.Auth;
using BilliardManagement.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace BilliardManagement.API.Filters;

/// <summary>
/// Bắt buộc gửi kèm mã PIN quản lý ở header <c>X-Manager-Pin</c> thì mới chạy được action.
/// Dùng cho các chức năng nhạy cảm trong bối cảnh nhiều người dùng chung một tài khoản đăng nhập.
/// Chặn ở server nên không lách được bằng cách gọi thẳng API.
/// </summary>
[AttributeUsage(AttributeTargets.Class | AttributeTargets.Method)]
public class RequireManagerPinAttribute : Attribute, IAsyncActionFilter
{
    public const string HeaderName = "X-Manager-Pin";

    public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
    {
        var service = context.HttpContext.RequestServices.GetRequiredService<IManagerPinService>();
        var pin = context.HttpContext.Request.Headers[HeaderName].FirstOrDefault();

        var result = await service.VerifyAsync(pin, context.HttpContext.GetClientKey());

        switch (result)
        {
            case ManagerPinResult.Success:
                await next();
                return;

            case ManagerPinResult.NotConfigured:
                context.Result = new ObjectResult(new ApiResponse<string>
                {
                    Success = false,
                    Message = ManagerPinMessages.NotConfigured,
                    Data = ManagerPinMessages.NotConfiguredCode
                })
                { StatusCode = StatusCodes.Status403Forbidden };
                return;

            case ManagerPinResult.LockedOut:
                context.Result = new ObjectResult(ApiResponse<string>.Fail(ManagerPinMessages.LockedOut))
                { StatusCode = StatusCodes.Status429TooManyRequests };
                return;

            default:
                context.Result = new ObjectResult(ApiResponse<string>.Fail(ManagerPinMessages.Invalid))
                { StatusCode = StatusCodes.Status403Forbidden };
                return;
        }
    }
}
