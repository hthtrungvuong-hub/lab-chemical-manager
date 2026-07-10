namespace LabChemicalManager.Models;

/// <summary>
/// Model giao dịch tồn kho
/// </summary>
public class StockTransaction
{
    public int Id { get; set; }

    /// <summary>ID Hóa chất</summary>
    public int ChemicalId { get; set; }
    public Chemical? Chemical { get; set; }

    /// <summary>Loại giao dịch: IN, USAGE, ADJUSTMENT</summary>
    public string TransactionType { get; set; } = string.Empty; // "IN", "USAGE", "ADJUSTMENT"

    /// <summary>Số lượng</summary>
    public decimal Quantity { get; set; }

    /// <summary>Đơn vị</summary>
    public string Unit { get; set; } = string.Empty;

    /// <summary>Ngày giao dịch</summary>
    public DateTime TransactionDate { get; set; } = DateTime.Now;

    /// <summary>ID người dùng thực hiện</summary>
    public string? UserId { get; set; }

    // Các trường tùy chọn tùy theo loại giao dịch

    /// <summary>Nhà cung cấp (cho loại IN)</summary>
    public string? Supplier { get; set; }

    /// <summary>Số hóa đơn (cho loại IN)</summary>
    public string? InvoiceNumber { get; set; }

    /// <summary>Người nhận (cho loại IN)</summary>
    public string? ReceivedBy { get; set; }

    /// <summary>Mục đích sử dụng (cho loại USAGE)</summary>
    public string? Purpose { get; set; }

    /// <summary>ID Mẫu (cho loại USAGE)</summary>
    public string? SampleId { get; set; }

    /// <summary>Tên thiết bị (cho loại USAGE)</summary>
    public string? Instrument { get; set; }

    /// <summary>Phòng thí nghiệm (cho loại USAGE)</summary>
    public string? Laboratory { get; set; }

    /// <summary>Lý do điều chỉnh (cho loại ADJUSTMENT)</summary>
    public string? Reason { get; set; } // "Broken Bottle", "Expired", "Inventory Count", "Lost", "Wrong Entry"

    /// <summary>Được phê duyệt bởi (cho loại ADJUSTMENT)</summary>
    public string? ApprovedBy { get; set; }

    /// <summary>Ghi chú</summary>
    public string? Remark { get; set; }

    /// <summary>Số lô</summary>
    public string? LotNumber { get; set; }

    /// <summary>Ngày tạo</summary>
    public DateTime CreatedAt { get; set; } = DateTime.Now;
}