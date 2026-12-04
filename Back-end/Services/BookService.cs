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
        var isbn = dto.Isbn.Trim();
        var title = dto.Title.Trim();

        if (await _context.Books.AnyAsync(b => b.Isbn == isbn))
            throw new Exception("Mã ISBN đã tồn tại trong thư viện.");

        var categoryId = await ResolveCategoryIdAsync(dto.CategoryId, dto.CategoryName);
        var publisherId = await ResolvePublisherIdAsync(dto.PublisherId, dto.PublisherName);
        var authorId = await ResolveAuthorIdAsync(dto.AuthorId, dto.AuthorName);

        var book = new Book
        {
            Isbn = isbn,
            Title = title,
            Description = dto.Description,
            CategoryId = categoryId,
            PublisherId = publisherId,
            AuthorId = authorId,
            PublishYear = dto.PublishYear,
            PageCount = dto.PageCount,
            ImageUrl = string.IsNullOrWhiteSpace(dto.ImageUrl)
                ? "https://images.unsplash.com/photo-1544716278-ca5e3f4abd8c?w=500&auto=format&fit=crop&q=60"
                : dto.ImageUrl.Trim(),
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

        var isbn = dto.Isbn.Trim();
        var title = dto.Title.Trim();

        if (await _context.Books.AnyAsync(b => b.Isbn == isbn && b.BookId != id))
            throw new Exception("Mã ISBN này đã được sử dụng bởi đầu sách khác.");

        var categoryId = await ResolveCategoryIdAsync(dto.CategoryId, dto.CategoryName);
        var publisherId = await ResolvePublisherIdAsync(dto.PublisherId, dto.PublisherName);
        var authorId = await ResolveAuthorIdAsync(dto.AuthorId, dto.AuthorName);

        book.Isbn = isbn;
        book.Title = title;
        book.Description = dto.Description;
        book.CategoryId = categoryId;
        book.PublisherId = publisherId;
        book.AuthorId = authorId;
        book.PublishYear = dto.PublishYear;
        book.PageCount = dto.PageCount;
        if (!string.IsNullOrWhiteSpace(dto.ImageUrl))
            book.ImageUrl = dto.ImageUrl.Trim();

        await _context.SaveChangesAsync();
        return await GetBookByIdAsync(id);
    }

    private async Task<int> ResolveCategoryIdAsync(int categoryId, string? categoryName)
    {
        if (!string.IsNullOrWhiteSpace(categoryName))
        {
            var normalized = categoryName.Trim();
            var existing = await _context.Categories
                .FirstOrDefaultAsync(c => c.CategoryName.ToLower() == normalized.ToLower());

            if (existing != null)
                return existing.CategoryId;

            var created = new Category
            {
                CategoryName = normalized,
                Description = string.Empty
            };
            _context.Categories.Add(created);
            await _context.SaveChangesAsync();
            return created.CategoryId;
        }

        if (categoryId > 0 && await _context.Categories.AnyAsync(c => c.CategoryId == categoryId))
            return categoryId;

        throw new Exception("Vui lòng nhập Thể loại hợp lệ.");
    }

    private async Task<int> ResolvePublisherIdAsync(int publisherId, string? publisherName)
    {
        if (!string.IsNullOrWhiteSpace(publisherName))
        {
            var normalized = publisherName.Trim();
            var existing = await _context.Publishers
                .FirstOrDefaultAsync(p => p.PublisherName.ToLower() == normalized.ToLower());

            if (existing != null)
                return existing.PublisherId;

            var created = new Publisher
            {
                PublisherName = normalized,
                Address = string.Empty
            };
            _context.Publishers.Add(created);
            await _context.SaveChangesAsync();
            return created.PublisherId;
        }

        if (publisherId > 0 && await _context.Publishers.AnyAsync(p => p.PublisherId == publisherId))
            return publisherId;

        throw new Exception("Vui lòng nhập Nhà xuất bản hợp lệ.");
    }

    private async Task<int> ResolveAuthorIdAsync(int authorId, string? authorName)
    {
        if (!string.IsNullOrWhiteSpace(authorName))
        {
            var normalized = authorName.Trim();
            var existing = await _context.Authors
                .FirstOrDefaultAsync(a => a.AuthorName.ToLower() == normalized.ToLower());

            if (existing != null)
                return existing.AuthorId;

            var created = new Author
            {
                AuthorName = normalized,
                Bio = string.Empty
            };
            _context.Authors.Add(created);
            await _context.SaveChangesAsync();
            return created.AuthorId;
        }

        if (authorId > 0 && await _context.Authors.AnyAsync(a => a.AuthorId == authorId))
            return authorId;

        throw new Exception("Vui lòng nhập Tác giả hợp lệ.");
    }

    public async Task<bool> DeleteBookAsync(int id)
    {
        var book = await _context.Books.Include(b => b.Copies).FirstOrDefaultAsync(b => b.BookId == id);
        if (book == null) return false;

        if (book.Copies.Any(c => c.Status == "Đang mượn"))
            throw new Exception("Không thể xóa đầu sách vì có bản sao đang được độc giả mượn.");

        _context.Books.Remove(book);
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<BookCopyDto> AddCopyAsync(int bookId, string barcode, string? location)
    {
        var normalizedBarcode = barcode.Trim();
        if (await _context.BookCopies.AnyAsync(c => c.Barcode == normalizedBarcode))
            throw new Exception("Mã Barcode này đã tồn tại trong hệ thống.");

        var copy = new BookCopy
        {
            BookId = bookId,
            Barcode = normalizedBarcode,
            Status = "Sẵn sàng",
            Location = string.IsNullOrWhiteSpace(location) ? "Kệ A1" : location.Trim()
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