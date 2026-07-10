namespace LabChemicalManager.Models;

/// <summary>
/// Model cấu hình ứng dụng
/// </summary>
public class Setting
{
    public int Id { get; set; }

    /// <summary>Khóa cấu hình</summary>
    public string Key { get; set; } = string.Empty;

    /// <summary>Giá trị cấu hình</summary>
    public string Value { get; set; } = string.Empty;

    /// <summary>Mô tả</summary>
    public string? Description { get; set; }

    /// <summary>Ngày cập nhật</summary>
    public DateTime UpdatedAt { get; set; } = DateTime.Now;
}