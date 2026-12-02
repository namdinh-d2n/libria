using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using LibraryManagement.Api.Data;
using LibraryManagement.Api.DTOs;
using LibraryManagement.Api.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;

namespace LibraryManagement.Api.Services;

public interface IAuthService
{
    Task<AuthResponse?> LoginAsync(LoginRequest request);
    Task<AuthResponse> RegisterAsync(RegisterRequest request);
}

public class AuthService : IAuthService
{
    private readonly AppDbContext _context;
    private readonly IConfiguration _config;

    public AuthService(AppDbContext context, IConfiguration config)
    {
        _context = context;
        _config = config;
    }

    public async Task<AuthResponse?> LoginAsync(LoginRequest request)
    {
        var user = await _context.Users
            .Include(u => u.Reader)
            .FirstOrDefaultAsync(u => u.Username == request.UsernameOrEmail || u.Email == request.UsernameOrEmail);

        if (user == null) return null;

        if (!BCrypt.Net.BCrypt.Verify(request.Password, user.PasswordHash))
        {
            return null;
        }

        var token = GenerateJwtToken(user);

        return new AuthResponse
        {
            Token = token,
            UserId = user.UserId,
            Username = user.Username,
            FullName = user.FullName,
            Email = user.Email,
            Role = user.Role,
            ReaderId = user.Reader?.ReaderId,
            CardNumber = user.Reader?.CardNumber,
            ReaderType = user.Reader?.ReaderType
        };
    }

    public async Task<AuthResponse> RegisterAsync(RegisterRequest request)
    {
        if (await _context.Users.AnyAsync(u => u.Username == request.Username))
            throw new Exception("Tên đăng nhập đã tồn tại trong hệ thống.");

        if (await _context.Users.AnyAsync(u => u.Email == request.Email))
            throw new Exception("Email đã được đăng ký.");

        var user = new User
        {
            Username = request.Username,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(request.Password),
            FullName = request.FullName,
            Email = request.Email,
            Phone = request.Phone,
            Role = "Reader",
            CreatedAt = DateTime.UtcNow
        };

        _context.Users.Add(user);
        await _context.SaveChangesAsync();

        // Tạo thẻ độc giả tự động
        var readerCount = await _context.Readers.CountAsync();
        var isTeacher = request.ReaderType.Equals("Giáo viên", StringComparison.OrdinalIgnoreCase);

        var reader = new Reader
        {
            UserId = user.UserId,
            CardNumber = $"DG{DateTime.UtcNow:yy}{(readerCount + 1):D4}",
            ReaderType = isTeacher ? "Giáo viên" : "Học sinh",
            MaxBorrowLimit = isTeacher ? 5 : 3,
            IssueDate = DateTime.UtcNow,
            ExpiryDate = DateTime.UtcNow.AddYears(1),
            CardStatus = "Hoạt động",
            DebtAmount = 0
        };

        _context.Readers.Add(reader);
        await _context.SaveChangesAsync();

        var token = GenerateJwtToken(user);

        return new AuthResponse
        {
            Token = token,
            UserId = user.UserId,
            Username = user.Username,
            FullName = user.FullName,
            Email = user.Email,
            Role = user.Role,
            ReaderId = reader.ReaderId,
            CardNumber = reader.CardNumber,
            ReaderType = reader.ReaderType
        };
    }

    private string GenerateJwtToken(User user)
    {
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_config["Jwt:Key"] ?? "LibraryManagementSecretKey2026SuperSecure_123456789"));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var claims = new List<Claim>
        {
            new Claim(ClaimTypes.NameIdentifier, user.UserId.ToString()),
            new Claim(ClaimTypes.Name, user.Username),
            new Claim(ClaimTypes.Email, user.Email),
            new Claim(ClaimTypes.Role, user.Role),
            new Claim("FullName", user.FullName)
        };

        if (user.Reader != null)
        {
            claims.Add(new Claim("ReaderId", user.Reader.ReaderId.ToString()));
            claims.Add(new Claim("CardNumber", user.Reader.CardNumber));
        }

        var token = new JwtSecurityToken(
            issuer: _config["Jwt:Issuer"] ?? "LibraryApi",
            audience: _config["Jwt:Audience"] ?? "LibraryApp",
            claims: claims,
            expires: DateTime.UtcNow.AddDays(7),
            signingCredentials: creds
        );

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}
