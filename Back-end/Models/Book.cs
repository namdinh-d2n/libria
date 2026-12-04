using System.Text.Json.Serialization;

namespace LibraryManagement.Api.Models;

public class Book
{
    public int BookId { get; set; }
    public string Isbn { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public int CategoryId { get; set; }
    public int PublisherId { get; set; }
    public int AuthorId { get; set; }
    public int PublishYear { get; set; }
    public int PageCount { get; set; }
    public string? ImageUrl { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public Category? Category { get; set; }
    public Publisher? Publisher { get; set; }
    public Author? Author { get; set; }

    [JsonIgnore]
    public ICollection<BookCopy> Copies { get; set; } = new List<BookCopy>();
}

public class BookCopy
{
    public int CopyId { get; set; }
    public int BookId { get; set; }
    public string Barcode { get; set; } = string.Empty; // Mã Barcode/QR duy nhất
    public string Status { get; set; } = "Sẵn sàng"; // Sẵn sàng, Đang mượn, Mất, Bảo trì
    public string? Location { get; set; } = "Kệ A1"; // Vị trí giá sách

    public Book? Book { get; set; }

    [JsonIgnore]
    public ICollection<BorrowSlipDetail> SlipDetails { get; set; } = new List<BorrowSlipDetail>();
}
