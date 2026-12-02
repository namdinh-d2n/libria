using LibraryManagement.Api.Data;
using LibraryManagement.Api.DTOs;
using LibraryManagement.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace LibraryManagement.Api.Services;

public interface IBookService
{
    Task<List<BookDto>> GetBooksAsync(string? search, int? categoryId, int? authorId, bool? onlyAvailable);
    Task<BookDto?> GetBookByIdAsync(int id);
    Task<BookDto> CreateBookAsync(BookCreateUpdateDto dto);
    Task<BookDto?> UpdateBookAsync(int id, BookCreateUpdateDto dto);
    Task<bool> DeleteBookAsync(int id);
    Task<BookCopyDto> AddCopyAsync(int bookId, string barcode, string? location);
    Task<bool> UpdateCopyStatusAsync(int copyId, string status, string? location);
    Task<bool> DeleteCopyAsync(int copyId);
    Task<List<Category>> GetCategoriesAsync();
    Task<List<Publisher>> GetPublishersAsync();
    Task<List<Author>> GetAuthorsAsync();
}

public class BookService : IBookService
{
    private readonly AppDbContext _context;

    public BookService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<BookDto>> GetBooksAsync(string? search, int? categoryId, int? authorId, bool? onlyAvailable)
    {
        var query = _context.Books
            .Include(b => b.Category)
            .Include(b => b.Publisher)
            .Include(b => b.Author)
            .Include(b => b.Copies)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
        {
            var s = search.Trim().ToLower();
            query = query.Where(b => b.Title.ToLower().Contains(s) ||
                                     b.Isbn.ToLower().Contains(s) ||
                                     b.Author!.AuthorName.ToLower().Contains(s));
        }

        if (categoryId.HasValue && categoryId.Value > 0)
        {
            query = query.Where(b => b.CategoryId == categoryId.Value);
        }

        if (authorId.HasValue && authorId.Value > 0)
        {
            query = query.Where(b => b.AuthorId == authorId.Value);
        }

        var books = await query.ToListAsync();

        if (onlyAvailable == true)
        {
            books = books.Where(b => b.Copies.Any(c => c.Status == "Sẵn sàng")).ToList();
        }

        return books.Select(MapToDto).ToList();
    }

    public async Task<BookDto?> GetBookByIdAsync(int id)
    {
        var book = await _context.Books
            .Include(b => b.Category)
            .Include(b => b.Publisher)
            .Include(b => b.Author)
            .Include(b => b.Copies)
            .FirstOrDefaultAsync(b => b.BookId == id);

        return book == null ? null : MapToDto(book);
    }

    public async Task<BookDto> CreateBookAsync(BookCreateUpdateDto dto)
    {
        if (await _context.Books.AnyAsync(b => b.Isbn == dto.Isbn))
            throw new Exception("Mã ISBN đã tồn tại trong thư viện.");

        var book = new Book
        {
            Isbn = dto.Isbn,
            Title = dto.Title,
            Description = dto.Description,
            CategoryId = dto.CategoryId,
            PublisherId = dto.PublisherId,
            AuthorId = dto.AuthorId,
            PublishYear = dto.PublishYear,
            PageCount = dto.PageCount,
            ImageUrl = string.IsNullOrWhiteSpace(dto.ImageUrl)
                ? "https://images.unsplash.com/photo-1544716278-ca5e3f4abd8c?w=500&auto=format&fit=crop&q=60"
                : dto.ImageUrl,
            CreatedAt = DateTime.UtcNow
        };

        _context.Books.Add(book);
        await _context.SaveChangesAsync();

        // Tự động tạo 1 bản sao ban đầu
        var initialCopy = new BookCopy
        {
            BookId = book.BookId,
            Barcode = $"BC-{book.BookId:D4}-01",
            Status = "Sẵn sàng",
            Location = "Kệ A1"
        };
        _context.BookCopies.Add(initialCopy);
        await _context.SaveChangesAsync();

        return (await GetBookByIdAsync(book.BookId))!;
    }

    public async Task<BookDto?> UpdateBookAsync(int id, BookCreateUpdateDto dto)
    {
        var book = await _context.Books.FindAsync(id);
        if (book == null) return null;

        if (await _context.Books.AnyAsync(b => b.Isbn == dto.Isbn && b.BookId != id))
            throw new Exception("Mã ISBN này đã được sử dụng bởi đầu sách khác.");

        book.Isbn = dto.Isbn;
        book.Title = dto.Title;
        book.Description = dto.Description;
        book.CategoryId = dto.CategoryId;
        book.PublisherId = dto.PublisherId;
        book.AuthorId = dto.AuthorId;
        book.PublishYear = dto.PublishYear;
        book.PageCount = dto.PageCount;
        if (!string.IsNullOrWhiteSpace(dto.ImageUrl))
            book.ImageUrl = dto.ImageUrl;

        await _context.SaveChangesAsync();
        return await GetBookByIdAsync(id);
    }

    public async Task<bool> DeleteBookAsync(int id)
    {
        var book = await _context.Books.Include(b => b.Copies).FirstOrDefaultAsync(b => b.BookId == id);
        if (book == null) return false;

        // Kiểm tra xem có bản sao nào đang được mượn không
        if (book.Copies.Any(c => c.Status == "Đang mượn"))
            throw new Exception("Không thể xóa đầu sách vì có bản sao đang được độc giả mượn.");

        _context.Books.Remove(book);
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<BookCopyDto> AddCopyAsync(int bookId, string barcode, string? location)
    {
        if (await _context.BookCopies.AnyAsync(c => c.Barcode == barcode))
            throw new Exception("Mã Barcode này đã tồn tại trong hệ thống.");

        var copy = new BookCopy
        {
            BookId = bookId,
            Barcode = barcode,
            Status = "Sẵn sàng",
            Location = location ?? "Kệ A1"
        };

        _context.BookCopies.Add(copy);
        await _context.SaveChangesAsync();

        return new BookCopyDto
        {
            CopyId = copy.CopyId,
            BookId = copy.BookId,
            Barcode = copy.Barcode,
            Status = copy.Status,
            Location = copy.Location
        };
    }

    public async Task<bool> UpdateCopyStatusAsync(int copyId, string status, string? location)
    {
        var copy = await _context.BookCopies.FindAsync(copyId);
        if (copy == null) return false;

        copy.Status = status;
        if (location != null) copy.Location = location;
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> DeleteCopyAsync(int copyId)
    {
        var copy = await _context.BookCopies.FindAsync(copyId);
        if (copy == null) return false;

        if (copy.Status == "Đang mượn")
            throw new Exception("Không thể xóa bản sao đang trong trạng thái Đang mượn.");

        _context.BookCopies.Remove(copy);
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<List<Category>> GetCategoriesAsync() => await _context.Categories.ToListAsync();
    public async Task<List<Publisher>> GetPublishersAsync() => await _context.Publishers.ToListAsync();
    public async Task<List<Author>> GetAuthorsAsync() => await _context.Authors.ToListAsync();

    private static BookDto MapToDto(Book b)
    {
        return new BookDto
        {
            BookId = b.BookId,
            Isbn = b.Isbn,
            Title = b.Title,
            Description = b.Description,
            CategoryId = b.CategoryId,
            CategoryName = b.Category?.CategoryName,
            PublisherId = b.PublisherId,
            PublisherName = b.Publisher?.PublisherName,
            AuthorId = b.AuthorId,
            AuthorName = b.Author?.AuthorName,
            PublishYear = b.PublishYear,
            PageCount = b.PageCount,
            ImageUrl = b.ImageUrl,
            TotalCopies = b.Copies.Count,
            AvailableCopies = b.Copies.Count(c => c.Status == "Sẵn sàng"),
            Copies = b.Copies.Select(c => new BookCopyDto
            {
                CopyId = c.CopyId,
                BookId = c.BookId,
                Barcode = c.Barcode,
                Status = c.Status,
                Location = c.Location
            }).ToList()
        };
    }
}
