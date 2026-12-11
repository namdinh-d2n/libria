# Báo cáo chức năng và kiểm thử cơ bản — Libria

## 1. Chức năng đã triển khai

- **Tổng quan thư viện:** thống kê đầu sách, bản sao, độc giả, sách đang mượn/quá hạn và cảnh báo quá hạn.
- **Quản lý kho sách:** tìm/lọc sách, thêm/sửa/xóa đầu sách và quản lý bản sao theo barcode.
- **Quản lý độc giả:** tìm kiếm, thêm/sửa thông tin, khóa/mở khóa và gia hạn thẻ, thu nợ phạt.
- **Mượn – trả:** kiểm tra điều kiện mượn theo thẻ và barcode, lập phiếu, ghi nhận trả sách và phí phát sinh.
- **Tra cứu và lịch sử:** tra cứu sách, xem thông tin sách và lịch sử mượn của độc giả.
- **Đăng nhập và phân vai trò:** có API xác thực; giao diện hỗ trợ vai trò Thủ thư, Độc giả và Admin để demo.
- **Trợ lý AI:** giao diện hỏi đáp/tìm sách theo nội dung; cần cấu hình dịch vụ Gemini để dùng AI thực tế.
- **Lưu trữ:** API .NET kết nối MySQL hoặc tự chuyển sang SQLite khi MySQL chưa sẵn sàng; có dữ liệu mẫu demo.

Nội dung trên được đối chiếu từ mã nguồn giao diện và API. Chưa xác nhận toàn bộ luồng hoạt động trên môi trường đang chạy.

## 2. Kiểm thử

| Hạng mục | Kết quả |
| --- | --- |
| Test giao diện Angular | Đã sửa test mẫu lỗi thời; bổ sung kiểm tra tạo ứng dụng, hiển thị thanh điều hướng và ẩn thanh điều hướng tại trang đăng nhập. **Chưa chạy được trong phiên này.** |
| Build Angular / .NET | Chưa chạy |
| API, kết nối cơ sở dữ liệu và luồng mượn–trả thực tế | Chưa chạy |

Lệnh kiểm thử khi môi trường cho phép:

```powershell
cd Front-end
npm test -- --watch=false
npm run build

cd ..\Back-end
dotnet build
```

## 3. Ảnh minh họa

Chưa có ảnh chụp giao diện thực tế đính kèm: công cụ mở trình duyệt/chạy ứng dụng trong phiên này đã từ chối thao tác, nên không thể chụp ảnh hoặc xác nhận màn hình. Không dùng ảnh sơ đồ thiết kế thay cho ảnh chạy thật.

## 4. Cách cài đặt và chạy

Hướng dẫn cài đặt, cấu hình CSDL và chạy hai phần đã có trong [README.md](../README.md). Cần cài .NET 10 SDK, Node.js/npm; MySQL là tùy chọn nếu dùng chế độ SQLite dự phòng.
