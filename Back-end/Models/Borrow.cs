using System.Text.Json.Serialization;

namespace LibraryManagement.Api.Models;

public class Reader
{
    public int ReaderId { get; set; }
    public int UserId { get; set; }
    public string CardNumber { get; set; } = string.Empty; // Mã thẻ độc giả (VD: DG2026001)
    public string ReaderType { get; set; } = "Học sinh"; // Học sinh (max 3 cuốn/14 ngày) hoặc Giáo viên (max 5 cuốn/30 ngày)
    public int MaxBorrowLimit { get; set; } = 3;
    public DateTime IssueDate { get; set; } = DateTime.UtcNow;
    public DateTime ExpiryDate { get; set; } = DateTime.UtcNow.AddYears(1);
    public string CardStatus { get; set; } = "Hoạt động"; // Hoạt động, Khóa
    public decimal DebtAmount { get; set; } = 0; // Tiền nợ phạt

    public User? User { get; set; }

    [JsonIgnore]
    public ICollection<BorrowSlip> BorrowSlips { get; set; } = new List<BorrowSlip>();
}

public class BorrowSlip
{
    public int SlipId { get; set; }
    public string SlipCode { get; set; } = string.Empty; // Mã phiếu (VD: PM20261101)
    public int ReaderId { get; set; }
    public int? LibrarianId { get; set; }
    public DateTime BorrowDate { get; set; } = DateTime.UtcNow;
    public DateTime DueDate { get; set; } // Ngày hẹn trả
    public string Status { get; set; } = "Đang mượn"; // Đang mượn, Đã trả, Quá hạn
    public string? Notes { get; set; }

    public Reader? Reader { get; set; }
    public User? Librarian { get; set; }

    public ICollection<BorrowSlipDetail> Details { get; set; } = new List<BorrowSlipDetail>();
}

public class BorrowSlipDetail
{
    public int DetailId { get; set; }
    public int SlipId { get; set; }
    public int CopyId { get; set; }
    public DateTime? ReturnDate { get; set; }
    public int OverdueDays { get; set; } = 0;
    public decimal FineAmount { get; set; } = 0; // Tiền phạt (quá hạn + hư hỏng/mất)
    public string? BookConditionReturn { get; set; } // Bình thường, Hỏng, Mất
    public bool IsReturned { get; set; } = false;

    [JsonIgnore]
    public BorrowSlip? Slip { get; set; }
    public BookCopy? Copy { get; set; }
}
