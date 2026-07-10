namespace LabChemicalManager.Models;

/// <summary>
/// Model nhật ký kiểm toán
/// </summary>
public class AuditLog
{
    public int Id { get; set; }

    /// <summary>Loại hành động</summary>
    public string ActionType { get; set; } = string.Empty; // "LOGIN", "LOGOUT", "CREATE", "EDIT", "DELETE", "IMPORT", "EXPORT", "ADJUSTMENT"

    /// <summary>Tên bảng/Entity</summary>
    public string EntityName { get; set; } = string.Empty;

    /// <summary>ID Entity</summary>
    public int? EntityId { get; set; }

    /// <summary>Tên người dùng</summary>
    public string? Username { get; set; }

    /// <summary>Địa chỉ IP</summary>
    public string? IpAddress { get; set; }

    /// <summary>Giá trị cũ</summary>
    public string? OldValue { get; set; }

    /// <summary>Giá trị mới</summary>
    public string? NewValue { get; set; }

    /// <summary>Ghi chú</summary>
    public string? Description { get; set; }

    /// <summary>Thời gian thực hiện</summary>
    public DateTime Timestamp { get; set; } = DateTime.Now;
}