namespace BilliardManagement.Application.DTOs.Auth;

/// <summary>Kết quả xác thực mã PIN quản lý.</summary>
public enum ManagerPinResult
{
    /// <summary>PIN đúng.</summary>
    Success,
    /// <summary>PIN sai hoặc không được gửi lên.</summary>
    Invalid,
    /// <summary>Hệ thống chưa thiết lập mã PIN lần nào.</summary>
    NotConfigured,
    /// <summary>Nhập sai quá nhiều lần, đang bị tạm khóa.</summary>
    LockedOut
}

/// <summary>
/// Thông báo dùng chung cho action filter và controller, để hai nơi không trả về hai câu chữ khác nhau
/// cho cùng một tình huống.
/// </summary>
public static class ManagerPinMessages
{
    /// <summary>Mã lỗi trả trong Data để FE biết cần mở luồng thiết lập PIN lần đầu.</summary>
    public const string NotConfiguredCode = "PIN_NOT_CONFIGURED";

    public const string NotConfigured = "Hệ thống chưa thiết lập mã PIN quản lý";
    public const string Invalid = "Mã PIN không đúng";
    public const string LockedOut = "Nhập sai mã PIN quá nhiều lần. Vui lòng thử lại sau 5 phút";
}

public class VerifyManagerPinRequest
{
    public string Pin { get; set; } = string.Empty;
}

public class SetManagerPinRequest
{
    /// <summary>PIN hiện tại. Bỏ trống khi hệ thống chưa từng thiết lập PIN.</summary>
    public string? CurrentPin { get; set; }
    public string NewPin { get; set; } = string.Empty;
}

public class ManagerPinStatusDto
{
    public bool IsConfigured { get; set; }
}
