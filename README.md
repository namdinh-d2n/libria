# LIBRIA — HỆ THỐNG QUẢN LÝ THƯ VIỆN TRƯỜNG HỌC (SMART LIBRARY MANAGEMENT)

> **Dự án Thực Hành Công Nghệ Phần Mềm (Software Engineering Practice)**  
> **Kiến trúc:** Client - Server & Phân tầng (Layered Architecture)  
> **Front-end:** Angular 21 (Standalone Components, Zoneless, SCSS, Bootstrap Icons)  
> **Back-end:** .NET 10 (ASP.NET Core Web API, EF Core, RESTful, JWT)  
> **Database:** MySQL 8.0 (Đạt chuẩn 3NF, Khóa ngoại toàn vẹn dữ liệu, có SQLite fallback)

---

## 📊 Tổng Hợp Tiến Độ Đã Hoàn Thành

| Hạng Mục | Trạng Thái | Chi Tiết Đã Thực Hiện |
| :--- | :---: | :--- |
| **1. Phân tích & Thiết kế CSDL** | ✅ Hoàn thành | Thiết kế CSDL chuẩn 3NF gồm 9 bảng (`Users`, `Readers`, `Categories`, `Publishers`, `Authors`, `Books`, `BookCopies`, `BorrowSlips`, `BorrowSlipDetails`) kèm script `Back-end/database/library_db.sql`. |
| **2. Back-end (.NET 10 Web API)** | ✅ Hoàn thành | Xây dựng đầy đủ RESTful API: `AuthController`, `BooksController`, `ReadersController`, `BorrowController`, `DashboardController`; tích hợp BCrypt, JWT, CORS (`localhost:4200`), EF Core MySQL + SQLite fallback. |
| **3. Front-end (Angular 21)** | ✅ Hoàn thành | Xây dựng 7 trang giao diện chuẩn Figma: Dashboard, Mượn - Trả 2 cột (Barcode), Kho & Bản sao sách, Quản lý Độc giả, Tra cứu Online, Lịch sử cá nhân, Đăng nhập/Đăng ký + nút chuyển vai trò 1-click. |
| **4. Kết nối End-to-End** | ✅ Đã kiểm tra | Đã fix lỗi Angular Zoneless (`app.config.ts`), cấu hình `appsettings.json` & `appsettings.Development.json`, kiểm tra thông suốt API `http://localhost:5000` ↔ UI `http://localhost:4200` (HTTP 200 OK). |
| **5. Git & Quản lý mã nguồn** | ✅ Hoàn thành | Đã tạo `.gitignore` (loại trừ `bin/`, `obj/`, `node_modules/`, `dist/`, `library.db*`) và push toàn bộ code lên nhánh `develop`. |

---

## 📁 Cấu Trúc Dự Án (Tách Biệt 2 Thư Mục)

```text
d:\libria-1\
├── Front-end\                     # Ứng dụng Web Angular
│   ├── src\
│   │   ├── app\
│   │   │   ├── models\            # Định nghĩa TypeScript Interfaces (Book, Reader, Slip...)
│   │   │   ├── services\          # ApiService (REST API HTTP Client), AuthService (JWT & RBAC)
│   │   │   ├── pages\
│   │   │   │   ├── dashboard\     # FR5: Tổng quan thống kê, biểu đồ mượn trả, cảnh báo quá hạn
│   │   │   │   ├── borrow-return\ # FR3: Nghiệp vụ Mượn - Trả 2 cột qua mã Barcode (chuẩn Figma)
│   │   │   │   ├── books\         # FR1: Quản lý kho, đầu sách và bản sao Barcode/QR
│   │   │   │   ├── readers\       # FR2: Quản lý độc giả (Học sinh/Giáo viên), hạn mức & nợ phạt
│   │   │   │   ├── catalog\       # FR4: Tra cứu sách trực tuyến cho Độc giả (Card view)
│   │   │   │   ├── my-loans\      # FR4: Lịch sử mượn trả cá nhân của độc giả
│   │   │   │   └── login\         # Đăng nhập, đăng ký và nút chuyển vai trò Demo 1-click
│   │   │   ├── app.html           # Layout: Sidebar điều hướng + Topbar profile
│   │   │   └── app.routes.ts      # Cấu hình Router Angular
│   │   └── styles.scss            # Hệ thống màu sắc học thuật (Academic Navy & Emerald Green)
│   └── package.json
│
├── Back-end\                      # Web API ASP.NET Core
│   ├── Controllers\               # REST Controllers (Auth, Books, Readers, Borrow, Dashboard)
│   ├── Models\                    # Domain Entities: User, Reader, Book, BookCopy, BorrowSlip...
│   ├── DTOs\                      # Data Transfer Objects
│   ├── Services\                  # Business Logic Layer (AuthService, BorrowService, BookService...)
│   ├── Data\                      # AppDbContext (EF Core) & DbInitializer (Tạo dữ liệu mẫu)
│   ├── database\
│   │   └── library_db.sql         # Script tạo bảng CSDL MySQL & Dữ liệu mẫu hoàn chỉnh (3NF)
│   ├── appsettings.json           # Cấu hình kết nối MySQL và JWT Secret
│   └── Program.cs                 # Cấu hình CORS, Dependency Injection, Fallback Database
│
└── README.md                      # Tài liệu hướng dẫn cài đặt và tổng hợp tiến độ
```

---

## 🚀 Hướng Dẫn Chạy Hệ Thống

### 1. Khởi chạy Back-end (.NET API)

Vào thư mục `Back-end` và chạy lệnh:

```powershell
cd d:\libria-1\Back-end
dotnet run --urls "http://localhost:5000"
```

* API Server chạy tại: **`http://localhost:5000`**
* Đã cấu hình CORS cho phép Front-end Angular (`http://localhost:4200`) kết nối.

### 2. Khởi chạy Front-end (Angular)

Mở terminal mới, vào thư mục `Front-end` và chạy:

```powershell
cd d:\libria-1\Front-end
npm start
```
*(Hoặc `ng serve --port 4200`)*

* Mở trình duyệt truy cập: **`http://localhost:4200`**

---

## 🗄️ Cấu Hình Cơ Sở Dữ Liệu MySQL

1. Toàn bộ kịch bản tạo CSDL và seed dữ liệu chuẩn 3NF được lưu tại:  
   👉 `Back-end\database\library_db.sql`
2. Mở **MySQL Workbench**, import hoặc chạy file `library_db.sql` vào schema `library_db`.
3. Kiểm tra thông tin kết nối trong `Back-end\appsettings.json` và `Back-end\appsettings.Development.json`:
   ```json
   "ConnectionStrings": {
     "DefaultConnection": "Server=localhost;Port=3306;Database=library_db;User=root;Password=your_password;"
   }
   ```
4. **Cơ chế Fallback thông minh:** Khi chưa cấu hình mật khẩu MySQL, hệ thống tự động khởi tạo cơ sở dữ liệu SQLite cục bộ đầy đủ dữ liệu mẫu để bạn có thể demo ngay mà không gặp lỗi.

---

## 👥 Tài Khoản Trải Nghiệm Demo

| Vai Trò | Tên Đăng Nhập | Mật Khẩu | Quyền Hạn |
| :--- | :--- | :--- | :--- |
| **Thủ Thư (Librarian)** | `thuthu01` | `123456` | Toàn quyền nghiệp vụ Mượn - Trả, Quản lý kho, Quản lý thẻ độc giả, Báo cáo |
| **Độc Giả (Học Sinh)** | `hocsinh01` | `123456` | Tra cứu sách online, xem lịch sử cá nhân (Định mức: 3 cuốn / 14 ngày) |
| **Độc Giả (Giáo Viên)** | `giaovien01` | `123456` | Tra cứu sách online, xem lịch sử cá nhân (Định mức: 5 cuốn / 30 ngày) |
| **Quản Trị Viên (Admin)**| `admin` | `admin123` | Quản trị người dùng, hệ thống và xem Dashboard thống kê |

> 💡 **Mẹo:** Trên thanh điều hướng Sidebar bên trái, có sẵn **nút chọn vai trò 1-click** (Thủ Thư / Độc Giả / Admin) giúp bạn kiểm thử nhanh mọi luồng giao diện mà không cần đăng xuất/đăng nhập lại.
