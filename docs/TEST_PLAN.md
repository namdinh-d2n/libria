# TEST PLAN — NGHIỆP VỤ MƯỢN – TRẢ LIBRIA

## 1. Mục tiêu

Xác nhận các yêu cầu mượn/trả, tính hạn mức, kiểm tra thẻ độc giả, kiểm tra trạng thái sách, ghi nhận trả và tính tiền phạt hoạt động đúng giữa giao diện, API và cơ sở dữ liệu.

## 2. Phạm vi

### Trong phạm vi

- Kiểm tra thẻ độc giả.
- Kiểm tra điều kiện mượn.
- Lập phiếu mượn.
- Trả sách bình thường/hỏng/mất.
- Tính phạt trễ và bồi thường.
- Lọc phiếu mượn theo trạng thái.
- Responsive màn hình mượn – trả.
- Build backend/frontend và regression sau fix.

### Ngoài phạm vi

- Tất cả luồng thanh toán cổng ngoài.
- Hạ tầng triển khai production.
- Cấu hình Gemini/AI thực tế.

## 3. Test levels

| Level | Đối tượng | Mục đích |
| --- | --- | --- |
| Unit testing | Hàm kiểm tra thẻ, hạn mức, phạt | Kiểm tra logic đơn vị |
| Integration testing | Angular + API + CSDL | Kiểm tra dữ liệu giữa các lớp |
| System testing | Màn hình `/borrow-return` | Kiểm tra luồng black-box |
| Regression testing | Các case cũ sau khi sửa responsive | Xác nhận không phát sinh lỗi mới |

## 4. Test approach

- **Black-box:** đưa dữ liệu đầu vào qua giao diện/API, chỉ đối chiếu output.
- **Equivalence partitioning:** thẻ hợp lệ/không tồn tại/bị khóa/hết hạn/nợ phạt.
- **Boundary:** bằng đúng hạn mức, vượt một cuốn, đúng hạn, quá hạn một ngày/nhiều ngày.
- **Negative test:** barcode rỗng, không tồn tại, sách đang mượn/bảo trì/mất.

## 5. Test environment

| Thành phần | Thông tin |
| --- | --- |
| Frontend | Angular 21 tại `http://localhost:4200` |
| Backend | .NET 10 tại `http://localhost:5000` |
| Cơ sở dữ liệu | MySQL `library_db`, fallback SQLite |
| Trình duyệt | Chromium/Electron Playwright |

## 6. Test data

| Loại | Giá trị |
| --- | --- |
| Thẻ hợp lệ | DG2026001 |
| Thẻ giáo viên | DG2026002 |
| Thẻ nợ demo | DG2026003 |
| Barcode sẵn sàng | BC-MB001, BC-CC001, BC-DNT001 |
| Barcode đang mượn | BC-CC002, BC-DNT002 |
| Barcode bảo trì | BC-NET002 |
| Barcode không tồn tại | BC-UNKNOWN |
| Tình trạng trả | Bình thường, Hỏng, Mất |

## 7. Entry / exit criteria

### Entry

- Frontend và API khởi động được.
- CSDL có dữ liệu mẫu.
- Build backend/frontend không có lỗi.

### Exit

- Không còn Defect mức Critical/High chưa xử lý.
- Test case chính Pass.
- Build đóng gói Pass.
- Responsive không tràn ở màn hình mobile.

## 8. Rủi ro

- Dữ liệu mẫu có thể thay đổi sau mỗi lần chạy.
- CSDL thật có thể khác dữ liệu demo.
- Thời gian máy chủ khác timezone có thể ảnh hưởng phạt quá hạn.
- Package warning có thể cần cập nhật dependencies.

