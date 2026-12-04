namespace LibraryManagement.Api.DTOs;

public class LoginRequest
{
    public string UsernameOrEmail { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
}

public class RegisterRequest
{
    public string FullName { get; set; } = string.Empty;
    public string Username { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string? Phone { get; set; }
    public string Password { get; set; } = string.Empty;
    public string ReaderType { get; set; } = "Học sinh"; // Học sinh or Giáo viên
}

public class AuthResponse
{
    public string Token { get; set; } = string.Empty;
    public int UserId { get; set; }
    public string Username { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty;
    public int? ReaderId { get; set; }
    public string? CardNumber { get; set; }
    public string? ReaderType { get; set; }
}

public class BookDto
{
    public int BookId { get; set; }
    public string Isbn { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public int CategoryId { get; set; }
    public string? CategoryName { get; set; }
    public int PublisherId { get; set; }
    public string? PublisherName { get; set; }
    public int AuthorId { get; set; }
    public string? AuthorName { get; set; }
    public int PublishYear { get; set; }
    public int PageCount { get; set; }
    public string? ImageUrl { get; set; }
    public int TotalCopies { get; set; }
    public int AvailableCopies { get; set; }
    public List<BookCopyDto> Copies { get; set; } = new();
}

public class BookCreateUpdateDto
{
    public string Isbn { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }

    public int CategoryId { get; set; }
    public string? CategoryName { get; set; }

    public int PublisherId { get; set; }
    public string? PublisherName { get; set; }

    public int AuthorId { get; set; }
    public string? AuthorName { get; set; }

    public int PublishYear { get; set; }
    public int PageCount { get; set; }
    public string? ImageUrl { get; set; }
}

public class BookCopyDto
{
    public int CopyId { get; set; }
    public int BookId { get; set; }
    public string Barcode { get; set; } = string.Empty;
    public string Status { get; set; } = "Sẵn sàng";
    public string? Location { get; set; }
}

public class ReaderDto
{
    public int ReaderId { get; set; }
    public int UserId { get; set; }
    public string CardNumber { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string? Phone { get; set; }
    public string ReaderType { get; set; } = "Học sinh";
    public int MaxBorrowLimit { get; set; }
    public DateTime IssueDate { get; set; }
    public DateTime ExpiryDate { get; set; }
    public string CardStatus { get; set; } = "Hoạt động";
    public decimal DebtAmount { get; set; }
    public int CurrentlyBorrowingCount { get; set; }
}

public class ReaderCreateUpdateDto
{
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string? Phone { get; set; }
    public string ReaderType { get; set; } = "Học sinh";
    public string? CardStatus { get; set; } = "Hoạt động";
    public int? ExtendMonths { get; set; }
}

public class CreateBorrowSlipRequest
{
    public string CardNumber { get; set; } = string.Empty; // Mã thẻ độc giả
    public List<string> Barcodes { get; set; } = new(); // Danh sách mã barcode sách mượn
    public string? Notes { get; set; }
}

public class ReturnBookRequest
{
    public string Barcode { get; set; } = string.Empty;
    public string BookCondition { get; set; } = "Bình thường"; // Bình thường, Hỏng, Mất
    public decimal CompensationAmount { get; set; } = 0; // Phí bồi thường nếu hỏng/mất
    public bool PayFineImmediately { get; set; } = true; // Thanh toán phạt ngay hay ghi nợ
}

public class ReturnBookResponse
{
    public bool Success { get; set; }
    public string Message { get; set; } = string.Empty;
    public string BookTitle { get; set; } = string.Empty;
    public string Barcode { get; set; } = string.Empty;
    public int OverdueDays { get; set; }
    public decimal OverdueFine { get; set; }
    public decimal DamageFine { get; set; }
    public decimal TotalFine { get; set; }
    public decimal ReaderCurrentDebt { get; set; }
}

public class DashboardSummaryDto
{
    public int TotalBooks { get; set; }
    public int TotalBookCopies { get; set; }
    public int AvailableCopies { get; set; }
    public int TotalReaders { get; set; }
    public int ActiveBorrowings { get; set; }
    public int OverdueBorrowings { get; set; }
    public decimal TotalFineCollected { get; set; }
    public List<CategoryStatDto> BooksByCategory { get; set; } = new();
    public List<MonthlyBorrowStatDto> MonthlyBorrowStats { get; set; } = new();
    public List<OverdueAlertDto> OverdueAlerts { get; set; } = new();
}

public class CategoryStatDto
{
    public string CategoryName { get; set; } = string.Empty;
    public int BookCount { get; set; }
}

public class MonthlyBorrowStatDto
{
    public string MonthName { get; set; } = string.Empty;
    public int BorrowCount { get; set; }
    public int ReturnCount { get; set; }
}

public class OverdueAlertDto
{
    public int SlipId { get; set; }
    public string SlipCode { get; set; } = string.Empty;
    public string ReaderName { get; set; } = string.Empty;
    public string CardNumber { get; set; } = string.Empty;
    public string BookTitle { get; set; } = string.Empty;
    public string Barcode { get; set; } = string.Empty;
    public DateTime DueDate { get; set; }
    public int OverdueDays { get; set; }
    public decimal EstimatedFine { get; set; }
}