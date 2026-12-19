# TEST CASES — NGHIỆP VỤ MƯỢN – TRẢ LIBRIA

| TC ID | Level | Loại | Chức năng | Input / Điều kiện | Expected Result | Kết quả |
| --- | --- | --- | --- | --- | --- | --- |
| TC-01 | System | Black-box | Truy cập mượn-trả | Mở `http://localhost:4200/borrow-return` | Trang hiển thị hai cột, tab mượn/trả | Pass |
| TC-02 | Integration | Positive | Kiểm tra thẻ | DG2026001 | Hiển thị Nguyễn Văn An, thẻ hoạt động | Pass |
| TC-03 | Integration | Negative | Kiểm tra thẻ | NO-SUCH-CARD | Thông báo không tìm thấy thẻ | Pass |
| TC-04 | Integration | Negative | Thẻ nợ | DG2026003 với DebtAmount > 0 | Từ chối mượn đến khi thanh toán nợ | Planned |
| TC-05 | Integration | Negative | Thẻ hết hạn | ExpiryDate < thời gian hiện tại | Từ chối mượn, yêu cầu gia hạn | Planned |
| TC-06 | Integration | Negative | Thẻ khóa | CardStatus != Hoạt động | Từ chối mượn | Planned |
| TC-07 | System | Boundary | Hạn mức học sinh | Đang mượn 2 + yêu cầu 1 | Cho mượn | Planned |
| TC-08 | System | Boundary | Hạn mức học sinh | Đang mượn 2 + yêu cầu 2 | Từ chối vượt hạn mức | Planned |
| TC-09 | Integration | Positive | Tìm barcode | BC-MB001, thẻ DG2026001 | Hợp lệ để mượn | Pass |
| TC-10 | Integration | Negative | Barcode không tồn tại | BC-UNKNOWN | Thông báo không tìm thấy sách | Planned |
| TC-11 | Integration | Negative | Sách bảo trì | BC-NET002 | Từ chối vì không ở trạng thái Sẵn sàng | Pass |
| TC-12 | Integration | Positive | Lập phiếu | DG2026001 + BC-MB001 | Tạo phiếu thành công, hạn trả 14 ngày | Pass |
| TC-13 | System | Positive | Lập phiếu giáo viên | DG2026002 + 1 barcode | Hạn trả dự kiến 30 ngày | Planned |
| TC-14 | Integration | Positive | Thêm barcode trùng | Thêm cùng BC-MB001 hai lần | Không thêm trùng; hiện cảnh báo | Planned |
| TC-15 | Integration | Positive | Trả bình thường | BC-MB001, Bình thường, phạt 0 | Success=true, không phát sinh phạt | Pass |
| TC-16 | Integration | Negative | Trả sách không hoạt động | BC-NET001 | HTTP 400, thông báo không có phiếu hoạt động | Pass |
| TC-17 | Integration | Positive | Trả hỏng | Barcode đang mượn, Hỏng | damageFine=50000 nếu không nhập phí riêng | Planned |
| TC-18 | Integration | Positive | Trả mất | Barcode đang mượn, Mất | damageFine=100000, bản sao trạng thái Mất | Planned |
| TC-19 | Unit | Boundary | Quá hạn đúng 1 ngày | DueDate hôm nay - 1 ngày | overdueFine=5000 | Planned |
| TC-20 | Unit | Boundary | Trả đúng hạn | today <= dueDate | overdueDays=0, overdueFine=0 | Planned |
| TC-21 | System | Regression | Responsive | Viewport 267–292px | Không tràn document; bảng có cuộn riêng | Pass |
| TC-22 | System | Regression | Desktop | Viewport 1440px | Layout ba card hiển thị ổn; không lỗi build | Pass |
| TC-23 | System | Negative | Không chọn thẻ/sách | Xác nhận phiếu khi thiếu dữ liệu | Nút xác nhận bị disabled hoặc hiện cảnh báo | Planned |
| TC-24 | System | Positive | Lọc phiếu | Chọn Đang mượn / Quá hạn / Đã trả | Danh sách hiển thị đúng trạng thái | Planned |
| TC-25 | Regression | Build | Backend build | `dotnet build` | Exit code 0, không build error | Pass |
| TC-26 | Regression | Build | Frontend build | `npm run build` | Exit code 0, không build error | Pass |

## Test data thực tế đã sử dụng

- Health: `http://localhost:5000/health`
- Thẻ: `DG2026001`, `DG2026003`, `NO-SUCH-CARD`
- Barcode: `BC-MB001`, `BC-NET001`, `BC-NET002`
- Phiếu tạo mới: `PM261213004`
- Bản ghi: Mắt Biếc — `BC-MB001`
