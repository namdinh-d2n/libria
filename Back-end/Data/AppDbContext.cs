using LibraryManagement.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace LibraryManagement.Api.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<User> Users => Set<User>();
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<Publisher> Publishers => Set<Publisher>();
    public DbSet<Author> Authors => Set<Author>();
    public DbSet<Book> Books => Set<Book>();
    public DbSet<BookCopy> BookCopies => Set<BookCopy>();
    public DbSet<Reader> Readers => Set<Reader>();
    public DbSet<BorrowSlip> BorrowSlips => Set<BorrowSlip>();
    public DbSet<BorrowSlipDetail> BorrowSlipDetails => Set<BorrowSlipDetail>();
    public DbSet<NotificationItem> Notifications => Set<NotificationItem>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Users
        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.UserId);
            entity.HasIndex(e => e.Username).IsUnique();
            entity.HasIndex(e => e.Email).IsUnique();
            entity.Property(e => e.Username).HasMaxLength(50).IsRequired();
            entity.Property(e => e.Email).HasMaxLength(100).IsRequired();
            entity.Property(e => e.FullName).HasMaxLength(100).IsRequired();
            entity.Property(e => e.Role).HasMaxLength(20).IsRequired();
        });

        // Reader (1-1 with User)
        modelBuilder.Entity<Reader>(entity =>
        {
            entity.HasKey(e => e.ReaderId);
            entity.HasIndex(e => e.CardNumber).IsUnique();
            entity.Property(e => e.CardNumber).HasMaxLength(50).IsRequired();
            entity.Property(e => e.ReaderType).HasMaxLength(30).IsRequired();
            entity.Property(e => e.CardStatus).HasMaxLength(30).IsRequired();
            entity.Property(e => e.DebtAmount).HasPrecision(18, 2);

            entity.HasOne(e => e.User)
                  .WithOne(u => u.Reader)
                  .HasForeignKey<Reader>(e => e.UserId)
                  .OnDelete(DeleteBehavior.Cascade);
        });

        // Master data
        modelBuilder.Entity<Category>(entity =>
        {
            entity.HasKey(e => e.CategoryId);
            entity.Property(e => e.CategoryName).HasMaxLength(100).IsRequired();
        });

        modelBuilder.Entity<Publisher>(entity =>
        {
            entity.HasKey(e => e.PublisherId);
            entity.Property(e => e.PublisherName).HasMaxLength(150).IsRequired();
        });

        modelBuilder.Entity<Author>(entity =>
        {
            entity.HasKey(e => e.AuthorId);
            entity.Property(e => e.AuthorName).HasMaxLength(150).IsRequired();
        });

        // Books
        modelBuilder.Entity<Book>(entity =>
        {
            entity.HasKey(e => e.BookId);
            entity.HasIndex(e => e.Isbn).IsUnique();
            entity.Property(e => e.Isbn).HasMaxLength(50).IsRequired();
            entity.Property(e => e.Title).HasMaxLength(255).IsRequired();

            entity.HasOne(e => e.Category)
                  .WithMany(c => c.Books)
                  .HasForeignKey(e => e.CategoryId)
                  .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(e => e.Publisher)
                  .WithMany(p => p.Books)
                  .HasForeignKey(e => e.PublisherId)
                  .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(e => e.Author)
                  .WithMany(a => a.Books)
                  .HasForeignKey(e => e.AuthorId)
                  .OnDelete(DeleteBehavior.Restrict);
        });

        // BookCopies
        modelBuilder.Entity<BookCopy>(entity =>
        {
            entity.HasKey(e => e.CopyId);
            entity.HasIndex(e => e.Barcode).IsUnique();
            entity.Property(e => e.Barcode).HasMaxLength(50).IsRequired();
            entity.Property(e => e.Status).HasMaxLength(30).IsRequired();

            entity.HasOne(e => e.Book)
                  .WithMany(b => b.Copies)
                  .HasForeignKey(e => e.BookId)
                  .OnDelete(DeleteBehavior.Cascade);
        });

        // BorrowSlips
        modelBuilder.Entity<BorrowSlip>(entity =>
        {
            entity.HasKey(e => e.SlipId);
            entity.HasIndex(e => e.SlipCode).IsUnique();
            entity.Property(e => e.SlipCode).HasMaxLength(50).IsRequired();
            entity.Property(e => e.Status).HasMaxLength(30).IsRequired();

            entity.HasOne(e => e.Reader)
                  .WithMany(r => r.BorrowSlips)
                  .HasForeignKey(e => e.ReaderId)
                  .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(e => e.Librarian)
                  .WithMany()
                  .HasForeignKey(e => e.LibrarianId)
                  .OnDelete(DeleteBehavior.SetNull);
        });

        // BorrowSlipDetails
        modelBuilder.Entity<BorrowSlipDetail>(entity =>
        {
            entity.HasKey(e => e.DetailId);
            entity.Property(e => e.FineAmount).HasPrecision(18, 2);

            entity.HasOne(e => e.Slip)
                  .WithMany(s => s.Details)
                  .HasForeignKey(e => e.SlipId)
                  .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(e => e.Copy)
                  .WithMany(c => c.SlipDetails)
                  .HasForeignKey(e => e.CopyId)
                  .OnDelete(DeleteBehavior.Restrict);
        });
    }
}
