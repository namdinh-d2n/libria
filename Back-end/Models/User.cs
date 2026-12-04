using System.Text.Json.Serialization;

namespace LibraryManagement.Api.Models;

public class User
{
    public int UserId { get; set; }
    public string Username { get; set; } = string.Empty;

    [JsonIgnore]
    public string PasswordHash { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string? Phone { get; set; }
    public string Role { get; set; } = "Reader"; // Admin, Librarian, Reader
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public Reader? Reader { get; set; }
}
