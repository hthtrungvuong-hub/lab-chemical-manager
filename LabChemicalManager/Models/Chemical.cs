namespace LabChemicalManager.Models;

/// <summary>
/// Model hóa chất - Thông tin chi tiết hóa chất
/// </summary>
public class Chemical
{
    public int Id { get; set; }

    /// <summary>Mã hóa chất</summary>
    public string ChemicalCode { get; set; } = string.Empty;

    /// <summary>Tên hóa chất</summary>
    public string ChemicalName { get; set; } = string.Empty;

    /// <summary>Số CAS</summary>
    public string? CasNumber { get; set; }

    /// <summary>Nhà sản xuất</summary>
    public string? Manufacturer { get; set; }

    /// <summary>Số catalog</summary>
    public string? CatalogNumber { get; set; }

    /// <summary>Số lô</summary>
    public string? LotNumber { get; set; }

    /// <summary>Đơn vị (mL, g, kg, v.v.)</summary>
    public string Unit { get; set; } = "mL";

    /// <summary>Vị trí lưu giữ</summary>
    public string? StorageLocation { get; set; }

    /// <summary>Kệ</summary>
    public string? Shelf { get; set; }

    /// <summary>Tủ</summary>
    public string? Cabinet { get; set; }

    /// <summary>Ngày nhận</summary>
    public DateTime? ReceiveDate { get; set; }

    /// <summary>Ngày mở</summary>
    public DateTime? OpenDate { get; set; }

    /// <summary>Ngày hết hạn</summary>
    public DateTime? ExpiryDate { get; set; }

    /// <summary>Tồn kho tối thiểu</summary>
    public decimal MinimumStock { get; set; }

    /// <summary>Ghi chú</summary>
    public string? Remark { get; set; }

    /// <summary>Tồn kho hiện tại (tính toán từ transaction)</summary>
    public decimal CurrentStock { get; set; }

    /// <summary>Trạng thái hoạt động</summary>
    public bool IsActive { get; set; } = true;

    /// <summary>Ngày tạo</summary>
    public DateTime CreatedAt { get; set; } = DateTime.Now;

    /// <summary>Ngày cập nhật</summary>
    public DateTime? UpdatedAt { get; set; }

    // Navigation properties
    public ICollection<StockTransaction> StockTransactions { get; set; } = new List<StockTransaction>();
    public ICollection<Attachment> Attachments { get; set; } = new List<Attachment>();
}