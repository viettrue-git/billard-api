namespace BilliardManagement.Domain.Entities;

/// <summary>
/// Cấu hình hệ thống dạng key/value, lưu trong DB để đổi được lúc chạy mà không cần deploy lại.
/// Hiện dùng cho mã PIN quản lý (lưu dưới dạng hash).
/// </summary>
public class AppSetting : BaseEntity
{
    public const string ManagerPinHashKey = "ManagerPinHash";

    public string Key { get; set; } = string.Empty;
    public string Value { get; set; } = string.Empty;
}
