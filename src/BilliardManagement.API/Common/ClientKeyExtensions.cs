namespace BilliardManagement.API.Common;

public static class ClientKeyExtensions
{
    /// <summary>
    /// Khóa định danh client dùng để đếm số lần nhập sai mã PIN.
    /// Sau reverse proxy thì mọi request có cùng IP nguồn, nên ưu tiên X-Forwarded-For
    /// để không khóa nhầm toàn bộ người dùng khi chỉ một máy dò PIN.
    /// </summary>
    public static string GetClientKey(this HttpContext http)
    {
        var forwarded = http.Request.Headers["X-Forwarded-For"].FirstOrDefault();
        if (!string.IsNullOrWhiteSpace(forwarded))
            return forwarded.Split(',')[0].Trim();

        return http.Connection.RemoteIpAddress?.ToString() ?? "unknown";
    }
}
