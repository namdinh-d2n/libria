using LibraryManagement.Api.Models;

namespace LibraryManagement.Api.Data;

public static class DbInitializer
{
    public static void Initialize(AppDbContext context)
    {
        context.Database.EnsureCreated();

        if (context.Users.Any())
        {
            // Repair placeholder BCrypt hashes if DB was imported from library_db.sql
            const string placeholderHash = "$2a$11$wE1/g.G7mGz5X5ePquz1fO9h7y5eH5K5J5J5J5J5J5J5J5J5J5J5J";
            var demoPasswords = new Dictionary<string, string>
            {
                ["admin"] = "admin123",
                ["thuthu01"] = "123456",
                ["hocsinh01"] = "123456",
                ["giaovien01"] = "123456",
                ["hocsinh02"] = "123456"
            };

            var usersToRepair = context.Users
                .Where(u => demoPasswords.Keys.Contains(u.Username) && u.PasswordHash == placeholderHash)
                .ToList();

            if (usersToRepair.Count > 0)
            {
                foreach (var u in usersToRepair)
                {
                    u.PasswordHash = BCrypt.Net.BCrypt.HashPassword(demoPasswords[u.Username]);
                }
                context.SaveChanges();
            }

            return; // DB already seeded
        }

        // 1. Users
        var admin = new User
        {
            Username = "admin",
            PasswordHash = BCrypt.Net.BCrypt.HashPassword("admin123"),
            FullName = "Quản trị viên Hệ thống",
            Email = "admin@thuvien.edu.vn",
            Phone = "0901234567",
            Role = "Admin",
            CreatedAt = DateTime.UtcNow
        };

        var librarian = new User
        {
            Username = "thuthu01",
            PasswordHash = BCrypt.Net.BCrypt.HashPassword("123456"),
            FullName = "Vũ Thị Mai (Thủ thư)",
            Email = "thuthu01@thuvien.edu.vn",
            Phone = "0912345678",
            Role = "Librarian",
            CreatedAt = DateTime.UtcNow
        };

        var studentUser1 = new User
        {
            Username = "hocsinh01",
            PasswordHash = BCrypt.Net.BCrypt.HashPassword("123456"),
            FullName = "Nguyễn Văn An",
            Email = "an.nguyen@student.edu.vn",
            Phone = "0987654321",
            Role = "Reader",
            CreatedAt = DateTime.UtcNow
        };

        var teacherUser1 = new User
        {
            Username = "giaovien01",
            PasswordHash = BCrypt.Net.BCrypt.HashPassword("123456"),
            FullName = "ThS. Trần Thị Bình",
            Email = "binh.tran@teacher.edu.vn",
            Phone = "0976543210",
            Role = "Reader",
            CreatedAt = DateTime.UtcNow
        };

        var studentUser2 = new User
        {
            Username = "hocsinh02",
            PasswordHash = BCrypt.Net.BCrypt.HashPassword("123456"),
            FullName = "Lê Hoàng Cường",
            Email = "cuong.le@student.edu.vn",
            Phone = "0965432109",
            Role = "Reader",
            CreatedAt = DateTime.UtcNow
        };

        context.Users.AddRange(admin, librarian, studentUser1, teacherUser1, studentUser2);
        context.SaveChanges();

        // 2. Readers & Library Cards
        var reader1 = new Reader
        {
            UserId = studentUser1.UserId,
            CardNumber = "DG2026001",
            ReaderType = "Học sinh",
            MaxBorrowLimit = 3,
            IssueDate = DateTime.UtcNow.AddMonths(-2),
            ExpiryDate = DateTime.UtcNow.AddMonths(10),
            CardStatus = "Hoạt động",
            DebtAmount = 0
        };

        var reader2 = new Reader
        {
            UserId = teacherUser1.UserId,
            CardNumber = "DG2026002",
            ReaderType = "Giáo viên",
            MaxBorrowLimit = 5,
            IssueDate = DateTime.UtcNow.AddMonths(-3),
            ExpiryDate = DateTime.UtcNow.AddMonths(9),
            CardStatus = "Hoạt động",
            DebtAmount = 0
        };

        var reader3 = new Reader
        {
            UserId = studentUser2.UserId,
            CardNumber = "DG2026003",
            ReaderType = "Học sinh",
            MaxBorrowLimit = 3,
            IssueDate = DateTime.UtcNow.AddMonths(-4),
            ExpiryDate = DateTime.UtcNow.AddMonths(8),
            CardStatus = "Hoạt động",
            DebtAmount = 15000 // Nợ phạt ví dụ
        };

        context.Readers.AddRange(reader1, reader2, reader3);
        context.SaveChanges();

        // 3. Master Data: Categories, Publishers, Authors
        var catIt = new Category { CategoryName = "Công nghệ thông tin", Description = "Sách lập trình, cơ sở dữ liệu, mạng máy tính" };
        var catLit = new Category { CategoryName = "Văn học & Tiểu thuyết", Description = "Tác phẩm văn học trong nước và quốc tế" };
        var catSci = new Category { CategoryName = "Khoa học & Kỹ thuật", Description = "Tài liệu khoa học tự nhiên, vật lý, toán học" };
        var catBus = new Category { CategoryName = "Kinh tế & Kỹ năng", Description = "Kinh tế học, phát triển bản thân, quản trị" };

        context.Categories.AddRange(catIt, catLit, catSci, catBus);

        var pubTre = new Publisher { PublisherName = "NXB Trẻ", Address = "161B Lý Chính Thắng, Q.3, TP.HCM" };
        var pubEdu = new Publisher { PublisherName = "NXB Giáo Dục Việt Nam", Address = "81 Trần Hưng Đạo, Hoàn Kiếm, Hà Nội" };
        var pubKd = new Publisher { PublisherName = "NXB Kim Đồng", Address = "55 Quang Trung, Hai Bà Trưng, Hà Nội" };
        var pubTh = new Publisher { PublisherName = "NXB Tổng Hợp TP.HCM", Address = "62 Nguyễn Thị Minh Khai, Q.1, TP.HCM" };

        context.Publishers.AddRange(pubTre, pubEdu, pubKd, pubTh);

        var authorUncleBob = new Author { AuthorName = "Robert C. Martin (Uncle Bob)", Bio = "Kỹ sư phần mềm kỳ cựu, tác giả Clean Code và diễn giả Agile" };
        var authorNNA = new Author { AuthorName = "Nguyễn Nhật Ánh", Bio = "Nhà văn Việt Nam nổi tiếng với nhiều tác phẩm tuổi học trò" };
        var authorDale = new Author { AuthorName = "Dale Carnegie", Bio = "Tác giả cuốn Đắc Nhân Tâm kinh điển mọi thời đại" };
        var authorTanenbaum = new Author { AuthorName = "Andrew S. Tanenbaum", Bio = "Giáo sư khoa học máy tính, tác giả sách Mạng máy tính" };

        context.Authors.AddRange(authorUncleBob, authorNNA, authorDale, authorTanenbaum);
        context.SaveChanges();

        // 4. Books
        var book1 = new Book
        {
            Isbn = "978-0132350884",
            Title = "Clean Code - Nghệ Thuật Viết Code Sạch",
            Description = "Cẩm nang hướng dẫn lập trình viên viết code chuyên nghiệp, dễ đọc và dễ bảo trì.",
            CategoryId = catIt.CategoryId,
            PublisherId = pubEdu.PublisherId,
            AuthorId = authorUncleBob.AuthorId,
            PublishYear = 2021,
            PageCount = 464,
            ImageUrl = "https://images.unsplash.com/photo-1532012164546-f432f2e3edd4?w=500&auto=format&fit=crop&q=60"
        };

        var book2 = new Book
        {
            Isbn = "978-6041088435",
            Title = "Cho Tôi Xin Một Vé Đi Tuổi Thơ",
            Description = "Truyện dài đoạt giải thưởng Văn học ASEAN của nhà văn Nguyễn Nhật Ánh.",
            CategoryId = catLit.CategoryId,
            PublisherId = pubTre.PublisherId,
            AuthorId = authorNNA.AuthorId,
            PublishYear = 2022,
            PageCount = 212,
            ImageUrl = "https://images.unsplash.com/photo-1544716278-ca5e3f4abd8c?w=500&auto=format&fit=crop&q=60"
        };

        var book3 = new Book
        {
            Isbn = "978-6045624739",
            Title = "Đắc Nhân Tâm (How to Win Friends and Influence People)",
            Description = "Cuốn sách nghệ thuật thu phục lòng người và dẫn lối đến thành công.",
            CategoryId = catBus.CategoryId,
            PublisherId = pubTh.PublisherId,
            AuthorId = authorDale.AuthorId,
            PublishYear = 2023,
            PageCount = 320,
            ImageUrl = "https://images.unsplash.com/photo-1512820790803-83ca734da794?w=500&auto=format&fit=crop&q=60"
        };

        var book4 = new Book
        {
            Isbn = "978-0132126953",
            Title = "Computer Networks (Mạng Máy Tính)",
            Description = "Giáo trình kinh điển về cấu trúc tầng mạng, giao thức TCP/IP và kiến trúc phân tán.",
            CategoryId = catIt.CategoryId,
            PublisherId = pubEdu.PublisherId,
            AuthorId = authorTanenbaum.AuthorId,
            PublishYear = 2020,
            PageCount = 960,
            ImageUrl = "https://images.unsplash.com/photo-1526374965328-7f61d4dc18c5?w=500&auto=format&fit=crop&q=60"
        };

        var book5 = new Book
        {
            Isbn = "978-6041123456",
            Title = "Mắt Biếc",
            Description = "Câu chuyện tình buồn man mác của Ngạn và Hà Lan nơi làng Đo Đo mộc mạc.",
            CategoryId = catLit.CategoryId,
            PublisherId = pubTre.PublisherId,
            AuthorId = authorNNA.AuthorId,
            PublishYear = 2021,
            PageCount = 296,
            ImageUrl = "https://images.unsplash.com/photo-1497633762265-9d179a990aa6?w=500&auto=format&fit=crop&q=60"
        };

        context.Books.AddRange(book1, book2, book3, book4, book5);
        context.SaveChanges();

        // 5. BookCopies (với mã barcode và trạng thái)
        var copies = new List<BookCopy>
        {
            new BookCopy { BookId = book1.BookId, Barcode = "BC-CC001", Status = "Sẵn sàng", Location = "Kệ IT-01" },
            new BookCopy { BookId = book1.BookId, Barcode = "BC-CC002", Status = "Đang mượn", Location = "Kệ IT-01" },
            new BookCopy { BookId = book1.BookId, Barcode = "BC-CC003", Status = "Sẵn sàng", Location = "Kệ IT-01" },

            new BookCopy { BookId = book2.BookId, Barcode = "BC-VT001", Status = "Đang mượn", Location = "Kệ VH-03" },
            new BookCopy { BookId = book2.BookId, Barcode = "BC-VT002", Status = "Sẵn sàng", Location = "Kệ VH-03" },

            new BookCopy { BookId = book3.BookId, Barcode = "BC-DNT001", Status = "Sẵn sàng", Location = "Kệ KN-02" },
            new BookCopy { BookId = book3.BookId, Barcode = "BC-DNT002", Status = "Đang mượn", Location = "Kệ KN-02" },

            new BookCopy { BookId = book4.BookId, Barcode = "BC-NET001", Status = "Sẵn sàng", Location = "Kệ IT-02" },
            new BookCopy { BookId = book4.BookId, Barcode = "BC-NET002", Status = "Bảo trì", Location = "Kệ IT-02" },

            new BookCopy { BookId = book5.BookId, Barcode = "BC-MB001", Status = "Sẵn sàng", Location = "Kệ VH-04" },
            new BookCopy { BookId = book5.BookId, Barcode = "BC-MB002", Status = "Sẵn sàng", Location = "Kệ VH-04" }
        };

        context.BookCopies.AddRange(copies);
        context.SaveChanges();

        // 6. BorrowSlips
        var slip1 = new BorrowSlip
        {
            SlipCode = "PM20261101",
            ReaderId = reader1.ReaderId,
            LibrarianId = librarian.UserId,
            BorrowDate = DateTime.UtcNow.AddDays(-5),
            DueDate = DateTime.UtcNow.AddDays(9), // Học sinh 14 ngày
            Status = "Đang mượn",
            Notes = "Mượn phục vụ môn thực hành Công nghệ phần mềm"
        };

        var slip2 = new BorrowSlip
        {
            SlipCode = "PM20261102",
            ReaderId = reader3.ReaderId,
            LibrarianId = librarian.UserId,
            BorrowDate = DateTime.UtcNow.AddDays(-17),
            DueDate = DateTime.UtcNow.AddDays(-3), // Quá hạn 3 ngày!
            Status = "Quá hạn",
            Notes = "Mượn ôn tập kiểm tra"
        };

        context.BorrowSlips.AddRange(slip1, slip2);
        context.SaveChanges();

        // 7. BorrowSlipDetails
        var detail1 = new BorrowSlipDetail
        {
            SlipId = slip1.SlipId,
            CopyId = copies[1].CopyId, // BC-CC002
            IsReturned = false,
            OverdueDays = 0,
            FineAmount = 0
        };

        var detail2 = new BorrowSlipDetail
        {
            SlipId = slip2.SlipId,
            CopyId = copies[3].CopyId, // BC-VT001
            IsReturned = false,
            OverdueDays = 3,
            FineAmount = 15000 // 3 ngày * 5000
        };

        var detail3 = new BorrowSlipDetail
        {
            SlipId = slip2.SlipId,
            CopyId = copies[6].CopyId, // BC-DNT002
            IsReturned = false,
            OverdueDays = 3,
            FineAmount = 15000
        };

        context.BorrowSlipDetails.AddRange(detail1, detail2, detail3);
        context.SaveChanges();
    }
}
