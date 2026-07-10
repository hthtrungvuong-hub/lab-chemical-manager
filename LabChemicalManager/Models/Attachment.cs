namespace LabChemicalManager.Models;

/// <summary>
/// Model tệp đính kèm (SDS, COA, etc)
/// </summary>
public class Attachment
{
    public int Id { get; set; }

    /// <summary>ID Hóa chất</summary>
    public int ChemicalId { get; set; }
    public Chemical? Chemical { get; set; }

    /// <summary>Tên tệp</summary>
    public string FileName { get; set; } = string.Empty;

    /// <summary>Loại tệp (SDS, COA)</summary>
    public string FileType { get; set; } = string.Empty; // "SDS", "COA"

    /// <summary>Đường dẫn lưu giữ</summary>
    public string FilePath { get; set; } = string.Empty;

    /// <summary>Kích thước tệp (bytes)</summary>
    public long FileSize { get; set; }

    /// <summary>Ngày tải lên</summary>
    public DateTime UploadedDate { get; set; } = DateTime.Now;

    /// <summary>Người tải lên</summary>
    public string? UploadedBy { get; set; }
}