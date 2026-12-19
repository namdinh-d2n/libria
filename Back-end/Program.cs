using System.Text;
using System.Text.Json.Serialization;
using LibraryManagement.Api.Data;
using LibraryManagement.Api.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using MySqlConnector;

var builder = WebApplication.CreateBuilder(args);

// Add Controllers & JSON Options
builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles;
        options.JsonSerializerOptions.DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull;
    });

// Configure CORS for Angular Frontend
var allowedOrigins = builder.Configuration.GetSection("Cors:AllowedOrigins").Get<string[]>()
    ?? new[] { "http://localhost:4200", "http://127.0.0.1:4200", "http://localhost", "http://localhost:80" };

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAngularApp", policy =>
    {
        policy.WithOrigins(allowedOrigins)
              .AllowAnyHeader()
              .AllowAnyMethod()
              .AllowCredentials();
    });
});

// Configure Database: MySQL primary, SQLite fallback for zero-setup demo
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection") 
    ?? "Server=localhost;Port=3306;Database=library_db;User=root;Password=root;";

bool isMySqlAvailable = false;
try
{
    using var testConn = new MySqlConnection(connectionString);
    testConn.Open();
    isMySqlAvailable = true;
    Console.WriteLine("[DB INFO] Kết nối MySQL thành công!");
}
catch (Exception ex)
{
    Console.WriteLine($"[DB WARN] Không thể kết nối MySQL với cấu hình hiện tại: {ex.Message}");
    Console.WriteLine("[DB INFO] Tự động kích hoạt cơ sở dữ liệu SQLite dự phòng để ứng dụng demo hoạt động ngay lập tức.");
    Console.WriteLine("[DB TIP] Bạn có thể cập nhật password MySQL trong 'Back-end/appsettings.json' để chuyển sang MySQL.");
}

if (isMySqlAvailable)
{
    var serverVersion = new MySqlServerVersion(new Version(8, 0, 36));
    builder.Services.AddDbContext<AppDbContext>(options =>
    {
        options.UseMySql(connectionString, serverVersion, mySqlOptions =>
        {
            mySqlOptions.EnableRetryOnFailure(
                maxRetryCount: 3,
                maxRetryDelay: TimeSpan.FromSeconds(3),
                errorNumbersToAdd: null);
        });
    });
}
else
{
    builder.Services.AddDbContext<AppDbContext>(options =>
    {
        options.UseSqlite("Data Source=library.db");
    });
}

// Register Services
builder.Services.AddHttpClient("Gemini", client =>
{
    client.Timeout = TimeSpan.FromSeconds(90);
});
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<IBookService, BookService>();
builder.Services.AddScoped<IReaderService, ReaderService>();
builder.Services.AddScoped<IBorrowService, BorrowService>();
builder.Services.AddScoped<IDashboardService, DashboardService>();
builder.Services.AddScoped<IRagService, RagService>();

// Configure JWT Authentication
var jwtKey = builder.Configuration["Jwt:Key"] ?? "LibraryManagementSecretKey2026SuperSecure_123456789_LibriaApp";
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = builder.Configuration["Jwt:Issuer"] ?? "LibraryApi",
            ValidAudience = builder.Configuration["Jwt:Audience"] ?? "LibraryApp",
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey))
        };
    });

builder.Services.AddAuthorization();
builder.Services.AddOpenApi();

var app = builder.Build();

// Seed initial database
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    try
    {
        var context = services.GetRequiredService<AppDbContext>();
        DbInitializer.Initialize(context);
        Console.WriteLine("[DB INFO] Cơ sở dữ liệu và dữ liệu mẫu đã được khởi tạo thành công!");
    }
    catch (Exception ex)
    {
        Console.WriteLine($"[DB ERROR] Lỗi khởi tạo dữ liệu: {ex.Message}");
    }
}

app.UseCors("AllowAngularApp");

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseAuthentication();
app.UseAuthorization();

var startTime = DateTime.UtcNow;

// Basic HTTP request monitoring middleware
app.Use(async (context, next) =>
{
    var sw = System.Diagnostics.Stopwatch.StartNew();
    await next();
    sw.Stop();
    app.Logger.LogInformation(
        "[MONITOR] {Method} {Path} -> {StatusCode} ({ElapsedMs} ms)",
        context.Request.Method,
        context.Request.Path,
        context.Response.StatusCode,
        sw.ElapsedMilliseconds);
});

app.MapGet("/", () => Results.Ok(new
{
    service = "Libria Library Management API",
    status = "running",
    environment = app.Environment.EnvironmentName,
    openApi = "/openapi/v1.json",
    endpoints = new[] { "/api/auth", "/api/books", "/api/readers", "/api/borrow", "/api/dashboard", "/api/rag", "/health" }
}));

app.MapGet("/health", async (AppDbContext db) =>
{
    bool dbConnected = false;
    try
    {
        dbConnected = await db.Database.CanConnectAsync();
    }
    catch
    {
        dbConnected = false;
    }

    return Results.Ok(new
    {
        status = dbConnected ? "healthy" : "degraded",
        environment = app.Environment.EnvironmentName,
        uptimeSeconds = Math.Round((DateTime.UtcNow - startTime).TotalSeconds, 1),
        database = new
        {
            provider = isMySqlAvailable ? "MySQL" : "SQLite",
            connected = dbConnected
        },
        memoryUsageMb = Math.Round(GC.GetTotalMemory(false) / 1024.0 / 1024.0, 2),
        timestamp = DateTime.UtcNow
    });
});

app.MapControllers();

app.Run();
