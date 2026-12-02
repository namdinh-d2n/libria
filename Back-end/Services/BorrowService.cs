using LibraryManagement.Api.Data;
using LibraryManagement.Api.DTOs;
using LibraryManagement.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace LibraryManagement.Api.Services;

public interface IBorrowService
{
    Task<BorrowSlip> CreateBorrowSlipAsync(CreateBorrowSlipRequest request, int? librarianId);
    Task<ReturnBookResponse> ReturnBookAsync(ReturnBookRequest request);
    Task<List<BorrowSlip>> GetBorrowSlipsAsync(string? status, string? search);
    Task<List<BorrowSlip>> GetReaderHistoryAsync(int readerId);
    Task<object> ValidateBorrowEligibilityAsync(string cardNumber, List<string> barcodes);
}

public class BorrowService : IBorrowService
{
    private readonly AppDbContext _context;

    public BorrowService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<object> ValidateBorrowEligibilityAsync(string cardNumber, List<string> barcodes)
    {
        var reader = await _context.Readers
            .Include(r => r.User)
            .Include(r => r.BorrowSlips)
                .ThenInclude(s => s.Details)
            .FirstOrDefaultAsync(r => r.CardNumber.ToLower() == cardNumber.Trim().ToLower());

        if (reader == null)
        {
            return new { Valid = false, Message = "Không tìm thấy thẻ độc giả này." };
        }

        if (reader.CardStatus != "Hoạt động")
        {
            return new { Valid = false, Message = "Thẻ độc giả đang bị KHÓA. Vui lòng mở khóa thẻ trước khi mượn sách." };
        }

        if (reader.ExpiryDate < DateTime.UtcNow)
        {
            return new { Valid = false, Message = "Thẻ độc giả đã HẾT HẠN sử dụng. Vui lòng gia hạn thẻ." };
        }

        if (reader.DebtAmount > 0)
        {
            return new { Valid = false, Message = $"Độc giả đang nợ tiền phạt {reader.DebtAmount:N0} VNĐ chưa thanh toán. Vui lòng nộp phạt trước khi mượn." };
        }

        var currentlyBorrowing = reader.BorrowSlips
            .Where(s => s.Status != "Đã trả")
            .SelectMany(s => s.Details)
            .Count(d => !d.IsReturned);

        var requestedCount = barcodes?.Count ?? 0;
        if (currentlyBorrowing + requestedCount > reader.MaxBorrowLimit)
        {
            return new
            {
                Valid = false,
                Message = $"Vượt quá hạn mức mượn! Nhóm [{reader.ReaderType}] được mượn tối đa {reader.MaxBorrowLimit} cuốn. Hiện đang mượn {currentlyBorrowing} cuốn, yêu cầu thêm {requestedCount} cuốn."
            };
        }

        if (barcodes != null && barcodes.Count > 0)
        {
            var copies = await _context.BookCopies
                .Include(c => c.Book)
                .Where(c => barcodes.Contains(c.Barcode))
                .ToListAsync();

            if (copies.Count < barcodes.Count)
            {
                var missing = barcodes.Except(copies.Select(c => c.Barcode)).ToList();
                return new { Valid = false, Message = $"Không tìm thấy sách với mã vạch: {string.Join(", ", missing)}" };
            }

            var unavailable = copies.Where(c => c.Status != "Sẵn sàng").ToList();
            if (unavailable.Count > 0)
            {
                var details = string.Join("; ", unavailable.Select(u => $"{u.Barcode} ({u.Book?.Title ?? ""}): trạng thái '{u.Status}'"));
                return new { Valid = false, Message = $"Một số sách không ở trạng thái Sẵn sàng để mượn: {details}" };
            }
        }

        return new
        {
            Valid = true,
            Message = "Độc giả đủ điều kiện mượn sách.",
            Reader = new
            {
                reader.ReaderId,
                reader.CardNumber,
                FullName = reader.User?.FullName,
                reader.ReaderType,
                reader.MaxBorrowLimit,
                CurrentlyBorrowing = currentlyBorrowing,
                RemainingLimit = reader.MaxBorrowLimit - currentlyBorrowing
            }
        };
    }

    public async Task<BorrowSlip> CreateBorrowSlipAsync(CreateBorrowSlipRequest request, int? librarianId)
    {
        var validation = await ValidateBorrowEligibilityAsync(request.CardNumber, request.Barcodes);
        var isValid = (bool?)validation.GetType().GetProperty("Valid")?.GetValue(validation, null) ?? false;
        var message = (string?)validation.GetType().GetProperty("Message")?.GetValue(validation, null) ?? "Lỗi kiểm tra điều kiện mượn.";

        if (!isValid)
        {
            throw new Exception(message);
        }

        var reader = await _context.Readers.FirstAsync(r => r.CardNumber.ToLower() == request.CardNumber.Trim().ToLower());
        var copies = await _context.BookCopies
            .Include(c => c.Book)
            .Where(c => request.Barcodes.Contains(c.Barcode))
            .ToListAsync();

        var borrowDays = reader.ReaderType.Equals("Giáo viên", StringComparison.OrdinalIgnoreCase) ? 30 : 14;
        var slipCount = await _context.BorrowSlips.CountAsync();
        var slipCode = $"PM{DateTime.UtcNow:yyMMdd}{(slipCount + 1):D3}";

        var slip = new BorrowSlip
        {
            SlipCode = slipCode,
            ReaderId = reader.ReaderId,
            LibrarianId = librarianId,
            BorrowDate = DateTime.UtcNow,
            DueDate = DateTime.UtcNow.AddDays(borrowDays),
            Status = "Đang mượn",
            Notes = request.Notes
        };

        _context.BorrowSlips.Add(slip);
        await _context.SaveChangesAsync();

        foreach (var copy in copies)
        {
            copy.Status = "Đang mượn";
            var detail = new BorrowSlipDetail
            {
                SlipId = slip.SlipId,
                CopyId = copy.CopyId,
                IsReturned = false,
                OverdueDays = 0,
                FineAmount = 0
            };
            _context.BorrowSlipDetails.Add(detail);
        }

        await _context.SaveChangesAsync();

        return (await _context.BorrowSlips
            .Include(s => s.Reader).ThenInclude(r => r!.User)
            .Include(s => s.Details).ThenInclude(d => d.Copy).ThenInclude(c => c!.Book)
            .FirstOrDefaultAsync(s => s.SlipId == slip.SlipId))!;
    }

    public async Task<ReturnBookResponse> ReturnBookAsync(ReturnBookRequest request)
    {
        var copy = await _context.BookCopies
            .Include(c => c.Book)
            .FirstOrDefaultAsync(c => c.Barcode.ToLower() == request.Barcode.Trim().ToLower());

        if (copy == null)
            return new ReturnBookResponse { Success = false, Message = $"Không tìm thấy sách với mã vạch {request.Barcode}." };

        var detail = await _context.BorrowSlipDetails
            .Include(d => d.Slip)
                .ThenInclude(s => s!.Reader)
                    .ThenInclude(r => r!.User)
            .Where(d => d.CopyId == copy.CopyId && !d.IsReturned)
            .OrderByDescending(d => d.DetailId)
            .FirstOrDefaultAsync();

        if (detail == null || detail.Slip == null || detail.Slip.Reader == null)
        {
            return new ReturnBookResponse { Success = false, Message = $"Cuốn sách [{copy.Barcode}] hiện không có phiếu mượn đang hoạt động." };
        }

        var reader = detail.Slip.Reader;
        var today = DateTime.UtcNow;
        var dueDate = detail.Slip.DueDate;

        // Tính quá hạn (5.000 VNĐ / ngày trễ)
        var overdueDays = (today.Date > dueDate.Date) ? (int)(today.Date - dueDate.Date).TotalDays : 0;
        var overdueFine = overdueDays * 5000m;

        // Phạt hỏng hoặc mất
        var damageFine = request.CompensationAmount;
        if (damageFine <= 0)
        {
            if (request.BookCondition == "Hỏng") damageFine = 50000m;
            else if (request.BookCondition == "Mất") damageFine = 100000m;
        }

        var totalFine = overdueFine + damageFine;

        detail.ReturnDate = today;
        detail.OverdueDays = overdueDays;
        detail.FineAmount = totalFine;
        detail.BookConditionReturn = request.BookCondition;
        detail.IsReturned = true;

        // Cập nhật trạng thái bản sao sách
        if (request.BookCondition == "Mất")
        {
            copy.Status = "Mất";
        }
        else if (request.BookCondition == "Hỏng")
        {
            copy.Status = "Bảo trì";
        }
        else
        {
            copy.Status = "Sẵn sàng";
        }

        // Cập nhật tài chính thẻ độc giả
        if (!request.PayFineImmediately && totalFine > 0)
        {
            reader.DebtAmount += totalFine;
        }

        // Kiểm tra xem tất cả sách trong phiếu đã được trả chưa
        var remainingDetails = await _context.BorrowSlipDetails
            .Where(d => d.SlipId == detail.SlipId && d.DetailId != detail.DetailId && !d.IsReturned)
            .AnyAsync();

        if (!remainingDetails)
        {
            detail.Slip.Status = "Đã trả";
        }

        await _context.SaveChangesAsync();

        return new ReturnBookResponse
        {
            Success = true,
            Message = "Xử lý trả sách thành công!",
            BookTitle = copy.Book?.Title ?? "N/A",
            Barcode = copy.Barcode,
            OverdueDays = overdueDays,
            OverdueFine = overdueFine,
            DamageFine = damageFine,
            TotalFine = totalFine,
            ReaderCurrentDebt = reader.DebtAmount
        };
    }

    public async Task<List<BorrowSlip>> GetBorrowSlipsAsync(string? status, string? search)
    {
        var query = _context.BorrowSlips
            .Include(s => s.Reader).ThenInclude(r => r!.User)
            .Include(s => s.Librarian)
            .Include(s => s.Details).ThenInclude(d => d.Copy).ThenInclude(c => c!.Book)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(status))
        {
            query = query.Where(s => s.Status == status);
        }

        if (!string.IsNullOrWhiteSpace(search))
        {
            var s = search.Trim().ToLower();
            query = query.Where(x => x.SlipCode.ToLower().Contains(s) ||
                                     x.Reader!.CardNumber.ToLower().Contains(s) ||
                                     x.Reader.User!.FullName.ToLower().Contains(s));
        }

        return await query.OrderByDescending(s => s.BorrowDate).ToListAsync();
    }

    public async Task<List<BorrowSlip>> GetReaderHistoryAsync(int readerId)
    {
        return await _context.BorrowSlips
            .Include(s => s.Details).ThenInclude(d => d.Copy).ThenInclude(c => c!.Book)
            .Where(s => s.ReaderId == readerId)
            .OrderByDescending(s => s.BorrowDate)
            .ToListAsync();
    }
}
