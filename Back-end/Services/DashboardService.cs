using LibraryManagement.Api.Data;
using LibraryManagement.Api.DTOs;
using Microsoft.EntityFrameworkCore;

namespace LibraryManagement.Api.Services;

public interface IDashboardService
{
    Task<DashboardSummaryDto> GetSummaryAsync();
}

public class DashboardService : IDashboardService
{
    private readonly AppDbContext _context;

    public DashboardService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<DashboardSummaryDto> GetSummaryAsync()
    {
        var totalBooks = await _context.Books.CountAsync();
        var totalCopies = await _context.BookCopies.CountAsync();
        var availableCopies = await _context.BookCopies.CountAsync(c => c.Status == "Sẵn sàng");
        var totalReaders = await _context.Readers.CountAsync();

        var activeBorrowings = await _context.BorrowSlipDetails
            .CountAsync(d => !d.IsReturned);

        var now = DateTime.UtcNow;
        var overdueBorrowings = await _context.BorrowSlipDetails
            .Include(d => d.Slip)
            .CountAsync(d => !d.IsReturned && d.Slip != null && d.Slip.DueDate < now);

        var totalFine = await _context.BorrowSlipDetails.SumAsync(d => d.FineAmount);

        // Books by category
        var booksByCategory = await _context.Categories
            .Select(c => new CategoryStatDto
            {
                CategoryName = c.CategoryName,
                BookCount = c.Books.Count
            })
            .ToListAsync();

        // Monthly stats (last 6 months)
        var monthlyStats = new List<MonthlyBorrowStatDto>();
        for (int i = 5; i >= 0; i--)
        {
            var targetMonth = DateTime.UtcNow.AddMonths(-i);
            var year = targetMonth.Year;
            var month = targetMonth.Month;

            var borrows = await _context.BorrowSlips
                .CountAsync(s => s.BorrowDate.Year == year && s.BorrowDate.Month == month);

            var returns = await _context.BorrowSlipDetails
                .CountAsync(d => d.ReturnDate.HasValue && d.ReturnDate.Value.Year == year && d.ReturnDate.Value.Month == month);

            monthlyStats.Add(new MonthlyBorrowStatDto
            {
                MonthName = $"T{month:D2}/{year}",
                BorrowCount = borrows,
                ReturnCount = returns
            });
        }

        // Overdue details (query to memory first, then evaluate date difference)
        var rawOverdue = await _context.BorrowSlipDetails
            .Include(d => d.Slip).ThenInclude(s => s!.Reader).ThenInclude(r => r!.User)
            .Include(d => d.Copy).ThenInclude(c => c!.Book)
            .Where(d => !d.IsReturned && d.Slip != null && d.Slip.DueDate < now)
            .ToListAsync();

        var overdueList = rawOverdue
            .Select(d =>
            {
                var days = Math.Max(1, (int)(now.Date - d.Slip!.DueDate.Date).TotalDays);
                return new OverdueAlertDto
                {
                    SlipId = d.SlipId,
                    SlipCode = d.Slip!.SlipCode,
                    ReaderName = d.Slip.Reader?.User?.FullName ?? "N/A",
                    CardNumber = d.Slip.Reader?.CardNumber ?? "N/A",
                    BookTitle = d.Copy?.Book?.Title ?? "N/A",
                    Barcode = d.Copy?.Barcode ?? "N/A",
                    DueDate = d.Slip.DueDate,
                    OverdueDays = days,
                    EstimatedFine = days * 5000m
                };
            })
            .OrderByDescending(x => x.OverdueDays)
            .Take(10)
            .ToList();

        return new DashboardSummaryDto
        {
            TotalBooks = totalBooks,
            TotalBookCopies = totalCopies,
            AvailableCopies = availableCopies,
            TotalReaders = totalReaders,
            ActiveBorrowings = activeBorrowings,
            OverdueBorrowings = overdueBorrowings,
            TotalFineCollected = totalFine,
            BooksByCategory = booksByCategory,
            MonthlyBorrowStats = monthlyStats,
            OverdueAlerts = overdueList
        };
    }
}
