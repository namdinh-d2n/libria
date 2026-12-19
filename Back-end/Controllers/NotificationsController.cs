using LibraryManagement.Api.Data;
using LibraryManagement.Api.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LibraryManagement.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class NotificationsController : ControllerBase
{
    private readonly AppDbContext _context;

    public NotificationsController(AppDbContext context)
    {
        _context = context;
    }

    private async Task EnsureSeededAsync()
    {
        if (_context.Database.IsMySql())
        {
            await _context.Database.ExecuteSqlRawAsync(@"
                CREATE TABLE IF NOT EXISTS Notifications (
                    Id INT PRIMARY KEY AUTO_INCREMENT,
                    Title VARCHAR(255) NOT NULL,
                    Message TEXT NOT NULL,
                    Type VARCHAR(50) NOT NULL DEFAULT 'info',
                    Roles VARCHAR(100) NOT NULL DEFAULT 'Admin,Librarian',
                    IsRead TINYINT(1) NOT NULL DEFAULT 0,
                    CreatedAt DATETIME NOT NULL
                );");
        }
        else
        {
            await _context.Database.ExecuteSqlRawAsync(@"
                CREATE TABLE IF NOT EXISTS Notifications (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    Title TEXT NOT NULL,
                    Message TEXT NOT NULL,
                    Type TEXT NOT NULL DEFAULT 'info',
                    Roles TEXT NOT NULL DEFAULT 'Admin,Librarian',
                    IsRead INTEGER NOT NULL DEFAULT 0,
                    CreatedAt TEXT NOT NULL
                );");
        }

        if (!await _context.Notifications.AnyAsync())
        {
            _context.Notifications.AddRange(
                new NotificationItem
                {
                    Title = "Sách sắp đến hạn trả",
                    Message = "Có phiếu mượn sẽ đến hạn trả trong 24 giờ tới.",
                    Type = "warning",
                    Roles = "Admin,Librarian",
                    IsRead = false,
                    CreatedAt = DateTime.UtcNow.AddMinutes(-5)
                },
                new NotificationItem
                {
                    Title = "Phiếu mượn mới",
                    Message = "Độc giả vừa thực hiện mượn sách tại quầy.",
                    Type = "info",
                    Roles = "Admin,Librarian",
                    IsRead = false,
                    CreatedAt = DateTime.UtcNow.AddHours(-1)
                },
                new NotificationItem
                {
                    Title = "Giám sát hệ thống (/health)",
                    Message = "API và cơ sở dữ liệu đang hoạt động ổn định.",
                    Type = "success",
                    Roles = "Admin",
                    IsRead = false,
                    CreatedAt = DateTime.UtcNow.AddHours(-2)
                },
                new NotificationItem
                {
                    Title = "Nhắc nhở hạn trả sách",
                    Message = "Bạn có sách đang mượn sắp đến hạn trả, vui lòng kiểm tra mục Lịch sử mượn.",
                    Type = "warning",
                    Roles = "Reader",
                    IsRead = false,
                    CreatedAt = DateTime.UtcNow.AddMinutes(-10)
                },
                new NotificationItem
                {
                    Title = "Sách mới cập nhật",
                    Message = "Thư viện vừa bổ sung thêm đầu sách mới trong mục Tra cứu sách.",
                    Type = "info",
                    Roles = "Reader",
                    IsRead = false,
                    CreatedAt = DateTime.UtcNow.AddHours(-3)
                }
            );
            await _context.SaveChangesAsync();
        }
    }

    [HttpGet]
    public async Task<IActionResult> GetNotifications([FromQuery] string role = "Reader")
    {
        await EnsureSeededAsync();

        var all = await _context.Notifications
            .OrderByDescending(n => n.CreatedAt)
            .ToListAsync();

        var filtered = all
            .Where(n => n.Roles.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                .Contains(role, StringComparer.OrdinalIgnoreCase))
            .Select(n => new
            {
                n.Id,
                n.Title,
                n.Message,
                n.Type,
                n.IsRead,
                n.CreatedAt
            });

        return Ok(filtered);
    }

    [HttpPut("{id:int}/read")]
    public async Task<IActionResult> MarkAsRead(int id)
    {
        await EnsureSeededAsync();
        var item = await _context.Notifications.FindAsync(id);
        if (item == null) return NotFound();

        item.IsRead = true;
        await _context.SaveChangesAsync();
        return Ok(new { item.Id, item.IsRead });
    }

    [HttpPut("read-all")]
    public async Task<IActionResult> MarkAllAsRead([FromQuery] string role = "Reader")
    {
        await EnsureSeededAsync();
        var items = await _context.Notifications.Where(n => !n.IsRead).ToListAsync();
        foreach (var item in items)
        {
            var roles = item.Roles.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
            if (roles.Contains(role, StringComparer.OrdinalIgnoreCase))
            {
                item.IsRead = true;
            }
        }
        await _context.SaveChangesAsync();
        return Ok(new { message = "Đã đánh dấu tất cả là đã đọc." });
    }
}
