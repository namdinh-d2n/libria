# LIBRIA — HỆ THỐNG QUẢN LÝ THƯ VIỆN TRƯỜNG HỌC (SMART LIBRARY MANAGEMENT)

> **Dự án Thực Hành Công Nghệ Phần Mềm (Software Engineering Practice)**  
> **Kiến trúc:** Client - Server & Phân tầng (Layered Architecture)  
> **Front-end:** Angular 21 (Standalone Components, SCSS, Bootstrap Icons)  
> **Back-end:** .NET (ASP.NET Core Web API, EF Core, RESTful, JWT)  
> **Database:** MySQL 8.0 (Đạt chuẩn 3NF, Khóa ngoại toàn vẹn dữ liệu)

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
└── README.md                      # Tài liệu hướng dẫn cài đặt và sử dụng
```

---

## 🚀 Hướng Dẫn Chạy Hệ Thống

### 1. Khởi chạy Back-end (.NET API)

Vào thư mục `Back-end` và chạy lệnh:

```powershell
cd d:\libria-1\Back-end
dotnet run --urls "http://localhost:5000"
```

* API Server sẽ chạy tại: **`http://localhost:5000`**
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
2. Mở **MySQL Workbench** hoặc **phpMyAdmin**, import hoặc chạy file `library_db.sql`.
3. Kiểm tra thông tin kết nối trong `Back-end\appsettings.json`:
   ```json
   "ConnectionStrings": {
     "DefaultConnection": "Server=localhost;Port=3306;Database=library_db;User=root;Password=your_password;"
   }
   ```
4. **Cơ chế Fallback thông minh:** Khi chưa cấu hình mật khẩu MySQL, hệ thống tự động khởi tạo cơ sở dữ liệu SQLite cục bộ đầy đủ dữ liệu mẫu để bạn có thể bấm demo ngay mà không gặp lỗi.

---

## 👥 Tài Khoản Trải Nghiệm Demo

Hệ thống có sẵn các tài khoản demo tương ứng với các vai trò phân quyền:

| Vai Trò | Tên Đăng Nhập | Mật Khẩu | Quyền Hạn |
| :--- | :--- | :--- | :--- |
| **Thủ Thư (Librarian)** | `thuthu01` | `123456` | Toàn quyền nghiệp vụ Mượn - Trả, Quản lý kho, Quản lý thẻ độc giả, Báo cáo |
| **Độc Giả (Học Sinh)** | `hocsinh01` | `123456` | Tra cứu sách online, xem lịch sử cá nhân (Định mức: 3 cuốn / 14 ngày) |
| **Độc Giả (Giáo Viên)** | `giaovien01` | `123456` | Tra cứu sách online, xem lịch sử cá nhân (Định mức: 5 cuốn / 30 ngày) |
| **Quản Trị Viên (Admin)**| `admin` | `admin123` | Quản trị người dùng, hệ thống và xem Dashboard thống kê |

> 💡 **Mẹo:** Trên thanh điều hướng Sidebar bên trái, có sẵn **nút chọn vai trò 1-click** (Thủ Thư / Độc Giả / Admin) giúp bạn kiểm thử nhanh mọi luồng giao diện mà không cần đăng xuất/đăng nhập lại.

---

## 🎯 Hiện Thực Hóa Yêu Cầu Chức Năng (SRS)

1. **FR1: Quản lý Kho & Danh mục Sách:**
   * Quản lý thông tin Đầu sách: Tên sách, ISBN, Thể loại, Tác giả, Nhà xuất bản, Năm XB, Số trang, Ảnh bìa.
   * Quản lý Cuốn sách (Book Copies): Quản lý theo từng mã Barcode/QR riêng biệt (`BC-CC001`, `BC-CC002`...), tình trạng (*Sẵn sàng, Đang mượn, Bảo trì, Mất*), và vị trí kệ sách.
2. **FR2: Quản lý Độc giả:**
   * Tự động áp dụng định mức: Học sinh tối đa **3 cuốn / 14 ngày**; Giáo viên tối đa **5 cuốn / 30 ngày**.
   * Quản lý trạng thái thẻ (*Hoạt động, Khóa*), chức năng thu nợ phạt và gia hạn thẻ (+12 tháng).
3. **FR3: Nghiệp vụ Mượn - Trả & Tính Phạt (Thiết kế 2 cột chuẩn Figma):**
   * **Cột trái:** Nhập/Quét thẻ độc giả -> Tự động kiểm tra điều kiện mượn (Thẻ còn hạn? Active? Có nợ phạt không? Đã chạm định mức chưa?).
   * **Cột phải - Lập phiếu mượn:** Quét mã vạch sách -> Tự động kiểm tra sách có "Sẵn sàng" không -> Tính ngày hẹn trả tự động theo nhóm độc giả.
   * **Cột phải - Xử lý trả sách:** Quét mã vạch sách trả -> Tự động tính số ngày quá hạn và tiền phạt (5.000 VNĐ / ngày) -> Ghi nhận tình trạng sách (*Bình thường, Hỏng +50.000đ, Mất +100.000đ*) -> Tự động cập nhật trạng thái sách và thẻ độc giả.
4. **FR4: Tra Cứu & Lịch Sử Cá Nhân:**
   * Giao diện Card danh mục sách trực quan, tra cứu theo tên/tác giả/thể loại, xem số cuốn bản sao sẵn sàng còn trong kho.
   * Độc giả theo dõi phiếu mượn, ngày hẹn trả và cảnh báo nếu có sách trễ hạn.
5. **FR5: Dashboard Thống Kê & Báo Cáo:**
   * 4 thẻ chỉ số nhanh (Tổng đầu sách, tổng bản sao, số độc giả, sách đang mượn, sách quá hạn).
   * Biểu đồ tỷ lệ mượn - trả qua các tháng và cơ cấu thể loại.
   * Bảng cảnh báo quá hạn tự động tính tiền phạt tạm tính và nút In/Xuất báo cáo.
