using LibraryManagement.Api.Data;
using LibraryManagement.Api.DTOs;
using LibraryManagement.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace LibraryManagement.Api.Services;

public interface IReaderService
{
    Task<List<ReaderDto>> GetReadersAsync(string? search, string? type, string? status);
    Task<ReaderDto?> GetReaderByIdAsync(int id);
    Task<ReaderDto?> GetReaderByCardNumberAsync(string cardNumber);
    Task<ReaderDto> CreateReaderAsync(ReaderCreateUpdateDto dto);
    Task<ReaderDto?> UpdateReaderAsync(int id, ReaderCreateUpdateDto dto);
    Task<bool> ToggleCardStatusAsync(int id);
    Task<bool> PayDebtAsync(int id, decimal amount);
    Task<bool> ExtendCardAsync(int id, int months);
}

public class ReaderService : IReaderService
{
    private readonly AppDbContext _context;

    public ReaderService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<ReaderDto>> GetReadersAsync(string? search, string? type, string? status)
    {
        var query = _context.Readers
            .Include(r => r.User)
            .Include(r => r.BorrowSlips)
                .ThenInclude(s => s.Details)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
        {
            var s = search.Trim().ToLower();
            query = query.Where(r => r.CardNumber.ToLower().Contains(s) ||
                                     r.User!.FullName.ToLower().Contains(s) ||
                                     r.User.Email.ToLower().Contains(s) ||
                                     (r.User.Phone != null && r.User.Phone.Contains(s)));
        }

        if (!string.IsNullOrWhiteSpace(type))
        {
            query = query.Where(r => r.ReaderType == type);
        }

        if (!string.IsNullOrWhiteSpace(status))
        {
            query = query.Where(r => r.CardStatus == status);
        }

        var readers = await query.ToListAsync();
        return readers.Select(MapToDto).ToList();
    }

    public async Task<ReaderDto?> GetReaderByIdAsync(int id)
    {
        var reader = await _context.Readers
            .Include(r => r.User)
            .Include(r => r.BorrowSlips)
                .ThenInclude(s => s.Details)
            .FirstOrDefaultAsync(r => r.ReaderId == id);

        return reader == null ? null : MapToDto(reader);
    }

    public async Task<ReaderDto?> GetReaderByCardNumberAsync(string cardNumber)
    {
        var reader = await _context.Readers
            .Include(r => r.User)
            .Include(r => r.BorrowSlips)
                .ThenInclude(s => s.Details)
            .FirstOrDefaultAsync(r => r.CardNumber.ToLower() == cardNumber.Trim().ToLower());

        return reader == null ? null : MapToDto(reader);
    }

    public async Task<ReaderDto> CreateReaderAsync(ReaderCreateUpdateDto dto)
    {
        var baseUsername = dto.Email.Split('@')[0].ToLower();
        var username = baseUsername;
        var suffix = 1;
        while (await _context.Users.AnyAsync(u => u.Username == username))
        {
            username = $"{baseUsername}{suffix++}";
        }

        var user = new User
        {
            FullName = dto.FullName,
            Email = dto.Email,
            Phone = dto.Phone,
            Username = username,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword("123456"),
            Role = "Reader",
            CreatedAt = DateTime.UtcNow
        };

        _context.Users.Add(user);
        await _context.SaveChangesAsync();

        var readerCount = await _context.Readers.CountAsync();
        var isTeacher = dto.ReaderType.Equals("Giáo viên", StringComparison.OrdinalIgnoreCase);

        var reader = new Reader
        {
            UserId = user.UserId,
            CardNumber = $"DG{DateTime.UtcNow:yy}{(readerCount + 1):D4}",
            ReaderType = isTeacher ? "Giáo viên" : "Học sinh",
            MaxBorrowLimit = isTeacher ? 5 : 3,
            IssueDate = DateTime.UtcNow,
            ExpiryDate = DateTime.UtcNow.AddYears(1),
            CardStatus = dto.CardStatus ?? "Hoạt động",
            DebtAmount = 0
        };

        _context.Readers.Add(reader);
        await _context.SaveChangesAsync();

        return (await GetReaderByIdAsync(reader.ReaderId))!;
    }

    public async Task<ReaderDto?> UpdateReaderAsync(int id, ReaderCreateUpdateDto dto)
    {
        var reader = await _context.Readers.Include(r => r.User).FirstOrDefaultAsync(r => r.ReaderId == id);
        if (reader == null) return null;

        if (reader.User != null)
        {
            reader.User.FullName = dto.FullName;
            reader.User.Email = dto.Email;
            reader.User.Phone = dto.Phone;
        }

        var isTeacher = dto.ReaderType.Equals("Giáo viên", StringComparison.OrdinalIgnoreCase);
        reader.ReaderType = isTeacher ? "Giáo viên" : "Học sinh";
        reader.MaxBorrowLimit = isTeacher ? 5 : 3;

        if (!string.IsNullOrEmpty(dto.CardStatus))
            reader.CardStatus = dto.CardStatus;

        if (dto.ExtendMonths.HasValue && dto.ExtendMonths.Value > 0)
        {
            var currentExpiry = reader.ExpiryDate < DateTime.UtcNow ? DateTime.UtcNow : reader.ExpiryDate;
            reader.ExpiryDate = currentExpiry.AddMonths(dto.ExtendMonths.Value);
        }

        await _context.SaveChangesAsync();
        return await GetReaderByIdAsync(id);
    }

    public async Task<bool> ToggleCardStatusAsync(int id)
    {
        var reader = await _context.Readers.FindAsync(id);
        if (reader == null) return false;

        reader.CardStatus = reader.CardStatus == "Hoạt động" ? "Khóa" : "Hoạt động";
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> PayDebtAsync(int id, decimal amount)
    {
        var reader = await _context.Readers.FindAsync(id);
        if (reader == null) return false;

        reader.DebtAmount = Math.Max(0, reader.DebtAmount - amount);
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> ExtendCardAsync(int id, int months)
    {
        var reader = await _context.Readers.FindAsync(id);
        if (reader == null) return false;

        var baseDate = reader.ExpiryDate < DateTime.UtcNow ? DateTime.UtcNow : reader.ExpiryDate;
        reader.ExpiryDate = baseDate.AddMonths(months > 0 ? months : 12);
        reader.CardStatus = "Hoạt động";
        await _context.SaveChangesAsync();
        return true;
    }

    private static ReaderDto MapToDto(Reader r)
    {
        var currentlyBorrowing = r.BorrowSlips
            .Where(s => s.Status != "Đã trả")
            .SelectMany(s => s.Details)
            .Count(d => !d.IsReturned);

        return new ReaderDto
        {
            ReaderId = r.ReaderId,
            UserId = r.UserId,
            CardNumber = r.CardNumber,
            FullName = r.User?.FullName ?? "N/A",
            Email = r.User?.Email ?? "N/A",
            Phone = r.User?.Phone,
            ReaderType = r.ReaderType,
            MaxBorrowLimit = r.MaxBorrowLimit,
            IssueDate = r.IssueDate,
            ExpiryDate = r.ExpiryDate,
            CardStatus = r.CardStatus,
            DebtAmount = r.DebtAmount,
            CurrentlyBorrowingCount = currentlyBorrowing
        };
    }
}
