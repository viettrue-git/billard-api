using BilliardManagement.Application.DTOs.Auth;

namespace BilliardManagement.Application.Interfaces;

/// <summary>
/// Quản lý mã PIN dùng chung cho các chức năng nhạy cảm (hủy phiếu nhập, báo cáo, lịch sử hóa đơn).
/// </summary>
public interface IManagerPinService
{
    /// <summary>Hệ thống đã thiết lập mã PIN hay chưa.</summary>
    Task<bool> IsConfiguredAsync();

    /// <summary>
    /// Kiểm tra mã PIN. <paramref name="clientKey"/> dùng để đếm số lần sai và tạm khóa (thường là IP).
    /// </summary>
    Task<ManagerPinResult> VerifyAsync(string? pin, string clientKey);

    /// <summary>
    /// Đặt hoặc đổi mã PIN. Nếu hệ thống đã có PIN thì bắt buộc gửi đúng <paramref name="currentPin"/>.
    /// Ném <see cref="InvalidOperationException"/> kèm thông báo tiếng Việt khi dữ liệu không hợp lệ.
    /// </summary>
    Task SetPinAsync(string? currentPin, string newPin);
}
