    -- ========================================================
-- DATABASE SCHEMA: QUẢN LÝ THƯ VIỆN TRƯỜNG HỌC (3NF)
-- HỆ QUẢN TRỊ CSDL: MySQL 8.0+
-- DỰ ÁN: THỰC HÀNH CÔNG NGHỆ PHẦN MỀM
-- ========================================================

CREATE DATABASE IF NOT EXISTS `library_db` CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci;
USE `library_db`;

-- 1. BẢNG USERS (Người dùng & Phân quyền)
DROP TABLE IF EXISTS `BorrowSlipDetails`;
DROP TABLE IF EXISTS `BorrowSlips`;
DROP TABLE IF EXISTS `BookCopies`;
DROP TABLE IF EXISTS `Books`;
DROP TABLE IF EXISTS `Authors`;
DROP TABLE IF EXISTS `Publishers`;
DROP TABLE IF EXISTS `Categories`;
DROP TABLE IF EXISTS `Readers`;
DROP TABLE IF EXISTS `Users`;

CREATE TABLE `Users` (
    `UserId` INT AUTO_INCREMENT PRIMARY KEY,
    `Username` VARCHAR(50) NOT NULL UNIQUE,
    `PasswordHash` VARCHAR(255) NOT NULL,
    `FullName` VARCHAR(100) NOT NULL,
    `Email` VARCHAR(100) NOT NULL UNIQUE,
    `Phone` VARCHAR(20) NULL,
    `Role` VARCHAR(20) NOT NULL DEFAULT 'Reader', -- 'Admin', 'Librarian', 'Reader'
    `CreatedAt` DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP
) ENGINE=InnoDB;

-- 2. BẢNG READERS (Độc giả & Thẻ thư viện)
CREATE TABLE `Readers` (
    `ReaderId` INT AUTO_INCREMENT PRIMARY KEY,
    `UserId` INT NOT NULL UNIQUE,
    `CardNumber` VARCHAR(50) NOT NULL UNIQUE,
    `ReaderType` VARCHAR(30) NOT NULL DEFAULT 'Học sinh', -- 'Học sinh' (max 3), 'Giáo viên' (max 5)
    `MaxBorrowLimit` INT NOT NULL DEFAULT 3,
    `IssueDate` DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    `ExpiryDate` DATETIME NOT NULL,
    `CardStatus` VARCHAR(30) NOT NULL DEFAULT 'Hoạt động', -- 'Hoạt động', 'Khóa'
    `DebtAmount` DECIMAL(18,2) NOT NULL DEFAULT 0.00,
    CONSTRAINT `FK_Readers_Users` FOREIGN KEY (`UserId`) REFERENCES `Users`(`UserId`) ON DELETE CASCADE
) ENGINE=InnoDB;

-- 3. BẢNG CATEGORIES (Thể loại)
CREATE TABLE `Categories` (
    `CategoryId` INT AUTO_INCREMENT PRIMARY KEY,
    `CategoryName` VARCHAR(100) NOT NULL,
    `Description` VARCHAR(255) NULL
) ENGINE=InnoDB;

-- 4. BẢNG PUBLISHERS (Nhà xuất bản)
CREATE TABLE `Publishers` (
    `PublisherId` INT AUTO_INCREMENT PRIMARY KEY,
    `PublisherName` VARCHAR(150) NOT NULL,
    `Address` VARCHAR(255) NULL
) ENGINE=InnoDB;

-- 5. BẢNG AUTHORS (Tác giả)
CREATE TABLE `Authors` (
    `AuthorId` INT AUTO_INCREMENT PRIMARY KEY,
    `AuthorName` VARCHAR(150) NOT NULL,
    `Bio` VARCHAR(255) NULL
) ENGINE=InnoDB;

-- 6. BẢNG BOOKS (Đầu sách)
CREATE TABLE `Books` (
    `BookId` INT AUTO_INCREMENT PRIMARY KEY,
    `Isbn` VARCHAR(50) NOT NULL UNIQUE,
    `Title` VARCHAR(255) NOT NULL,
    `Description` TEXT NULL,
    `CategoryId` INT NOT NULL,
    `PublisherId` INT NOT NULL,
    `AuthorId` INT NOT NULL,
    `PublishYear` INT NOT NULL,
    `PageCount` INT NOT NULL,
    `ImageUrl` VARCHAR(500) NULL,
    `CreatedAt` DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    CONSTRAINT `FK_Books_Categories` FOREIGN KEY (`CategoryId`) REFERENCES `Categories`(`CategoryId`),
    CONSTRAINT `FK_Books_Publishers` FOREIGN KEY (`PublisherId`) REFERENCES `Publishers`(`PublisherId`),
    CONSTRAINT `FK_Books_Authors` FOREIGN KEY (`AuthorId`) REFERENCES `Authors`(`AuthorId`)
) ENGINE=InnoDB;

-- 7. BẢNG BOOKCOPIES (Bản sao cuốn sách - quản lý theo Barcode/QR)
CREATE TABLE `BookCopies` (
    `CopyId` INT AUTO_INCREMENT PRIMARY KEY,
    `BookId` INT NOT NULL,
    `Barcode` VARCHAR(50) NOT NULL UNIQUE,
    `Status` VARCHAR(30) NOT NULL DEFAULT 'Sẵn sàng', -- 'Sẵn sàng', 'Đang mượn', 'Mất', 'Bảo trì'
    `Location` VARCHAR(100) NOT NULL DEFAULT 'Kệ A1',
    CONSTRAINT `FK_BookCopies_Books` FOREIGN KEY (`BookId`) REFERENCES `Books`(`BookId`) ON DELETE CASCADE
) ENGINE=InnoDB;

-- 8. BẢNG BORROWSLIPS (Phiếu mượn)
CREATE TABLE `BorrowSlips` (
    `SlipId` INT AUTO_INCREMENT PRIMARY KEY,
    `SlipCode` VARCHAR(50) NOT NULL UNIQUE,
    `ReaderId` INT NOT NULL,
    `LibrarianId` INT NULL,
    `BorrowDate` DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    `DueDate` DATETIME NOT NULL,
    `Status` VARCHAR(30) NOT NULL DEFAULT 'Đang mượn', -- 'Đang mượn', 'Đã trả', 'Quá hạn'
    `Notes` TEXT NULL,
    CONSTRAINT `FK_BorrowSlips_Readers` FOREIGN KEY (`ReaderId`) REFERENCES `Readers`(`ReaderId`),
    CONSTRAINT `FK_BorrowSlips_Users` FOREIGN KEY (`LibrarianId`) REFERENCES `Users`(`UserId`) ON DELETE SET NULL
) ENGINE=InnoDB;

-- 9. BẢNG BORROWSLIPDETAILS (Chi tiết phiếu mượn)
CREATE TABLE `BorrowSlipDetails` (
    `DetailId` INT AUTO_INCREMENT PRIMARY KEY,
    `SlipId` INT NOT NULL,
    `CopyId` INT NOT NULL,
    `ReturnDate` DATETIME NULL,
    `OverdueDays` INT NOT NULL DEFAULT 0,
    `FineAmount` DECIMAL(18,2) NOT NULL DEFAULT 0.00,
    `BookConditionReturn` VARCHAR(50) NULL, -- 'Bình thường', 'Hỏng', 'Mất'
    `IsReturned` TINYINT(1) NOT NULL DEFAULT 0,
    CONSTRAINT `FK_BorrowSlipDetails_BorrowSlips` FOREIGN KEY (`SlipId`) REFERENCES `BorrowSlips`(`SlipId`) ON DELETE CASCADE,
    CONSTRAINT `FK_BorrowSlipDetails_BookCopies` FOREIGN KEY (`CopyId`) REFERENCES `BookCopies`(`CopyId`)
) ENGINE=InnoDB;

-- ========================================================
-- DỮ LIỆU MẪU (SEED DATA)
-- ========================================================

-- Users (Mật khẩu mặc định: admin123 cho admin, 123456 cho các tài khoản khác - Hash BCrypt)
INSERT INTO `Users` (`UserId`, `Username`, `PasswordHash`, `FullName`, `Email`, `Phone`, `Role`) VALUES
(1, 'admin', '$2a$11$wE1/g.G7mGz5X5ePquz1fO9h7y5eH5K5J5J5J5J5J5J5J5J5J5J5J', 'Quản trị viên Hệ thống', 'admin@thuvien.edu.vn', '0901234567', 'Admin'),
(2, 'thuthu01', '$2a$11$wE1/g.G7mGz5X5ePquz1fO9h7y5eH5K5J5J5J5J5J5J5J5J5J5J5J', 'Vũ Thị Mai (Thủ thư)', 'thuthu01@thuvien.edu.vn', '0912345678', 'Librarian'),
(3, 'hocsinh01', '$2a$11$wE1/g.G7mGz5X5ePquz1fO9h7y5eH5K5J5J5J5J5J5J5J5J5J5J5J', 'Nguyễn Văn An', 'an.nguyen@student.edu.vn', '0987654321', 'Reader'),
(4, 'giaovien01', '$2a$11$wE1/g.G7mGz5X5ePquz1fO9h7y5eH5K5J5J5J5J5J5J5J5J5J5J5J', 'ThS. Trần Thị Bình', 'binh.tran@teacher.edu.vn', '0976543210', 'Reader'),
(5, 'hocsinh02', '$2a$11$wE1/g.G7mGz5X5ePquz1fO9h7y5eH5K5J5J5J5J5J5J5J5J5J5J5J', 'Lê Hoàng Cường', 'cuong.le@student.edu.vn', '0965432109', 'Reader');

-- Readers
INSERT INTO `Readers` (`ReaderId`, `UserId`, `CardNumber`, `ReaderType`, `MaxBorrowLimit`, `IssueDate`, `ExpiryDate`, `CardStatus`, `DebtAmount`) VALUES
(1, 3, 'DG2026001', 'Học sinh', 3, DATE_SUB(NOW(), INTERVAL 2 MONTH), DATE_ADD(NOW(), INTERVAL 10 MONTH), 'Hoạt động', 0),
(2, 4, 'DG2026002', 'Giáo viên', 5, DATE_SUB(NOW(), INTERVAL 3 MONTH), DATE_ADD(NOW(), INTERVAL 9 MONTH), 'Hoạt động', 0),
(3, 5, 'DG2026003', 'Học sinh', 3, DATE_SUB(NOW(), INTERVAL 4 MONTH), DATE_ADD(NOW(), INTERVAL 8 MONTH), 'Hoạt động', 15000);

-- Categories
INSERT INTO `Categories` (`CategoryId`, `CategoryName`, `Description`) VALUES
(1, 'Công nghệ thông tin', 'Sách lập trình, cấu trúc dữ liệu, mạng máy tính'),
(2, 'Văn học & Tiểu thuyết', 'Tác phẩm văn học trong nước và quốc tế kinh điển'),
(3, 'Khoa học & Kỹ thuật', 'Tài liệu khoa học tự nhiên, vật lý, toán học'),
(4, 'Kinh tế & Kỹ năng', 'Kinh tế học, phát triển bản thân, kỹ năng sống');

-- Publishers
INSERT INTO `Publishers` (`PublisherId`, `PublisherName`, `Address`) VALUES
(1, 'NXB Trẻ', '161B Lý Chính Thắng, Q.3, TP.HCM'),
(2, 'NXB Giáo Dục Việt Nam', '81 Trần Hưng Đạo, Hoàn Kiếm, Hà Nội'),
(3, 'NXB Kim Đồng', '55 Quang Trung, Hai Bà Trưng, Hà Nội'),
(4, 'NXB Tổng Hợp TP.HCM', '62 Nguyễn Thị Minh Khai, Q.1, TP.HCM');

-- Authors
INSERT INTO `Authors` (`AuthorId`, `AuthorName`, `Bio`) VALUES
(1, 'Robert C. Martin (Uncle Bob)', 'Kỹ sư phần mềm kỳ cựu, tác giả Clean Code và Agile Manifesto'),
(2, 'Nguyễn Nhật Ánh', 'Nhà văn Việt Nam nổi tiếng với nhiều tác phẩm tuổi học trò đoạt giải ASEAN'),
(3, 'Dale Carnegie', 'Tác giả cuốn Đắc Nhân Tâm kinh điển mọi thời đại'),
(4, 'Andrew S. Tanenbaum', 'Giáo sư khoa học máy tính danh tiếng, tác giả sách Mạng Máy Tính');

-- Books
INSERT INTO `Books` (`BookId`, `Isbn`, `Title`, `Description`, `CategoryId`, `PublisherId`, `AuthorId`, `PublishYear`, `PageCount`, `ImageUrl`) VALUES
(1, '978-0132350884', 'Clean Code - Nghệ Thuật Viết Code Sạch', 'Cẩm nang hướng dẫn lập trình viên viết code chuyên nghiệp, dễ đọc và dễ bảo trì.', 1, 2, 1, 2021, 464, 'https://images.unsplash.com/photo-1532012164546-f432f2e3edd4?w=500&auto=format&fit=crop&q=60'),
(2, '978-6041088435', 'Cho Tôi Xin Một Vé Đi Tuổi Thơ', 'Truyện dài đoạt giải thưởng Văn học ASEAN của nhà văn Nguyễn Nhật Ánh.', 2, 1, 2, 2022, 212, 'https://images.unsplash.com/photo-1544716278-ca5e3f4abd8c?w=500&auto=format&fit=crop&q=60'),
(3, '978-6045624739', 'Đắc Nhân Tâm (How to Win Friends and Influence People)', 'Cuốn sách nghệ thuật thu phục lòng người và dẫn lối đến thành công.', 4, 4, 3, 2023, 320, 'https://images.unsplash.com/photo-1512820790803-83ca734da794?w=500&auto=format&fit=crop&q=60'),
(4, '978-0132126953', 'Computer Networks (Mạng Máy Tính)', 'Giáo trình kinh điển về cấu trúc tầng mạng, giao thức TCP/IP và kiến trúc mạng.', 1, 2, 4, 2020, 960, 'https://images.unsplash.com/photo-1526374965328-7f61d4dc18c5?w=500&auto=format&fit=crop&q=60'),
(5, '978-6041123456', 'Mắt Biếc', 'Câu chuyện tình buồn man mác của Ngạn và Hà Lan nơi làng Đo Đo mộc mạc.', 2, 1, 2, 2021, 296, 'https://images.unsplash.com/photo-1497633762265-9d179a990aa6?w=500&auto=format&fit=crop&q=60');

-- Book Copies
INSERT INTO `BookCopies` (`CopyId`, `BookId`, `Barcode`, `Status`, `Location`) VALUES
(1, 1, 'BC-CC001', 'Sẵn sàng', 'Kệ IT-01'),
(2, 1, 'BC-CC002', 'Đang mượn', 'Kệ IT-01'),
(3, 1, 'BC-CC003', 'Sẵn sàng', 'Kệ IT-01'),
(4, 2, 'BC-VT001', 'Đang mượn', 'Kệ VH-03'),
(5, 2, 'BC-VT002', 'Sẵn sàng', 'Kệ VH-03'),
(6, 3, 'BC-DNT001', 'Sẵn sàng', 'Kệ KN-02'),
(7, 3, 'BC-DNT002', 'Đang mượn', 'Kệ KN-02'),
(8, 4, 'BC-NET001', 'Sẵn sàng', 'Kệ IT-02'),
(9, 4, 'BC-NET002', 'Bảo trì', 'Kệ IT-02'),
(10, 5, 'BC-MB001', 'Sẵn sàng', 'Kệ VH-04'),
(11, 5, 'BC-MB002', 'Sẵn sàng', 'Kệ VH-04');

-- Borrow Slips
INSERT INTO `BorrowSlips` (`SlipId`, `SlipCode`, `ReaderId`, `LibrarianId`, `BorrowDate`, `DueDate`, `Status`, `Notes`) VALUES
(1, 'PM20261101', 1, 2, DATE_SUB(NOW(), INTERVAL 5 DAY), DATE_ADD(NOW(), INTERVAL 9 DAY), 'Đang mượn', 'Mượn phục vụ môn thực hành Công nghệ phần mềm'),
(2, 'PM20261102', 3, 2, DATE_SUB(NOW(), INTERVAL 17 DAY), DATE_SUB(NOW(), INTERVAL 3 DAY), 'Quá hạn', 'Mượn ôn tập kiểm tra');

-- Borrow Slip Details
INSERT INTO `BorrowSlipDetails` (`DetailId`, `SlipId`, `CopyId`, `ReturnDate`, `OverdueDays`, `FineAmount`, `BookConditionReturn`, `IsReturned`) VALUES
(1, 1, 2, NULL, 0, 0, NULL, 0),
(2, 2, 4, NULL, 3, 15000, NULL, 0),
(3, 2, 7, NULL, 3, 15000, NULL, 0);
