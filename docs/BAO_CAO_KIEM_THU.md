# BÁO CÁO CHUYÊN ĐỀ KIỂM THỬ PHẦN MỀM

# HỆ THỐNG QUẢN LÝ THƯ VIỆN LIBRIA

**Nội dung:** Test Plan, Test Scenario, Test Case, Test Data, Test Execution và Test Report  
**Phạm vi chuyên sâu:** Unit Testing, Integration Testing, System Testing và Regression Testing  
**Công nghệ:** Angular 21, ASP.NET Core .NET 10, EF Core, MySQL/SQLite  
**Ngày lập báo cáo:** 14/12/2026  

---

## MỤC LỤC

1. Giới thiệu  
2. Cơ sở lý thuyết kiểm thử  
3. Đối tượng và phạm vi kiểm thử  
4. Kiến trúc hệ thống và luồng nghiệp vụ  
5. Test Plan  
6. Test Scenario  
7. Test Case  
8. Test Data  
9. Phương pháp thực thi  
10. Kết quả thực thi  
11. Phân tích lỗi và phần fix  
12. Regression Testing  
13. Đánh giá chất lượng và rủi ro  
14. Kết luận và khuyến nghị  

---

# 1. GIỚI THIỆU

## 1.1. Mô tả đồ án

Libria là hệ thống quản lý thư viện hỗ trợ nghiệp vụ tổng quan, quản lý kho sách, quản lý độc giả và giao dịch mượn – trả. Trong chuyên đề này, trọng tâm kiểm thử là màn hình “Nghiệp Vụ Mượn – Trả Nhanh” tại địa chỉ:

```text
http://localhost:4200/borrow-return
```

Các kiểm tra tập trung vào khả năng:

- Hiển thị thông tin thẻ độc giả.
- Kiểm tra điều kiện mượn.
- Kiểm tra tình trạng và tồn kho sách.
- Lập phiếu mượn.
- Cập nhật trạng thái bản sao sách.
- Trả sách và tính phạt.
- Lọc danh sách phiếu theo trạng thái.
- Duy trì giao diện ổn định ở desktop và mobile.

## 1.2. Mục tiêu kiểm thử

Mục tiêu của báo cáo là chứng minh:

1. Hệ thống không nhận độc giả không hợp lệ.
2. Mỗi barcode sách chỉ được mượn khi bản sao ở trạng thái hợp lệ.
3. Phiếu mượn được tạo và lưu chính xác.
4. Trả sách cập nhật đúng bản sao, phiếu và tài chính.
5. Các trường hợp âm không làm thay đổi dữ liệu.
6. Giao diện responsive không bị tràn ngoài viewport sau khi đã sửa lỗi.

## 1.3. Tài liệu tham chiếu trong repository

- Test Plan chi tiết: [TEST_PLAN.md](TEST_PLAN.md)
- Danh mục Test Case: [TEST_CASES.md](TEST_CASES.md)
- Mã giao diện mượn – trả: [borrow-return.component.ts](../Front-end/src/app/pages/borrow-return/borrow-return.component.ts)
- Giao diện mượn – trả: [borrow-return.component.html](../Front-end/src/app/pages/borrow-return/borrow-return.component.html)
- Controller API: [BorrowController.cs](../Back-end/Controllers/BorrowController.cs)
- Business service: [BorrowService.cs](../Back-end/Services/BorrowService.cs)
- DTO nghiệp vụ: [AllDtos.cs](../Back-end/DTOs/AllDtos.cs)

---

# 2. CƠ SỞ LÝ THUYẾT KIỂM THỬ

## 2.1. Test Level

### Unit testing

Unit testing kiểm thử các đơn vị logic nhỏ nhất, thường là một hàm hoặc một service không phụ thuộc UI.

Trong Libria, unit testing áp dụng cho:

- Tính số ngày quá hạn.
- Tính tiền phạt trễ bằng 5.000 VNĐ/ngày.
- Tính phạt hỏng bằng 50.000 VNĐ.
- Tính phạt mất bằng 100.000 VNĐ.
- Kiểm tra thẻ hết hạn.
- Kiểm tra nợ phạt.
- Kiểm tra vượt hạn mức mượn.
- Kiểm tra trạng thái bản sao sách.

### Integration testing

Integration testing kiểm tra sự tương tác giữa Angular, API controller, borrow service và Entity Framework/CSDL.

Các mặt cắt integration được kiểm thử:

```text
Angular Component
    -> ApiService
    -> BorrowController
    -> BorrowService
    -> AppDbContext
    -> MySQL hoặc SQLite
```

Ví dụ: người dùng nhập barcode BC-MB001; frontend gọi API validate; backend truy vấn độc giả và bản sao; kết quả được trả về và hiển thị trong giao diện.

### System testing

System testing kiểm thử hệ thống như một tổng thể bằng dữ liệu đầu vào của người dùng. Mức này không quan tâm nội bộ hàm và lớp, mà xác nhận luồng từ đầu đến cuối:

```text
Nhập thẻ -> Kiểm tra thẻ -> Chọn sách -> Lập phiếu
-> Cập nhật trạng thái sách -> Trả sách -> Tính phạt
```

### Regression testing

Regression testing được thực hiện sau khi sửa lỗi responsive. Mục tiêu là xác nhận fix không làm hỏng build và các luồng cũ.

Kiểm tra regression bao gồm:

- Build Angular vẫn thành công.
- Build backend vẫn thành công.
- Trang mượn – trả vẫn hiển thị.
- Thẻ hợp lệ vẫn hiển thị.
- API validate/borrow/return vẫn hoạt động.

## 2.2. Test Case

Một Test Case đầy đủ gồm:

- Mã test.
- Tên chức năng.
- Test level.
- Điều kiện tiên quyết.
- Test data.
- Các bước thực hiện.
- Kết quả mong đợi.
- Kết quả thực tế.
- Trạng thái Pass/Fail/Blocked/Planned.

## 2.3. Test Scenario

Test Scenario mô tả bối cảnh kiểm thử ở cấp cao. Ví dụ:

```text
Scenario: Lập phiếu mượn cho độc giả hợp lệ
User: Thủ thư
Precondition: Thẻ hoạt động, không nợ, còn hạn mức
Action: Chọn thẻ và sách sẵn sàng
Expected: Tạo phiếu, cập nhật trạng thái và hiển thị thông báo thành công
```

## 2.4. Test Data

Test Data là dữ liệu đầu vào được chuẩn hóa để kiểm thử có thể tái lập. Ví dụ mã thẻ, barcode, tình trạng sách và giá trị phạt.

## 2.5. Black-box testing

Black-box testing không dựa vào chi tiết code để xác định test case. Tester chỉ quan sát:

- Input.
- Màn hình/API response.
- Trạng thái dữ liệu sau xử lý.

Báo cáo sử dụng kỹ thuật Black-box kết hợp:

- Equivalence partition.
- Boundary value analysis.
- Error guessing.
- Negative testing.

---

# 3. ĐỐI TƯỢNG VÀ PHẠM VI

## 3.1. Trong phạm vi

- Kiểm tra thẻ độc giả.
- Kiểm tra hạn mức mượn.
- Kiểm tra trạng thái bản sao.
- Lập phiếu mượn.
- Trả sách.
- Tính phạt trễ.
- Tính phạt hỏng/mất.
- Ghi nợ hoặc thu phạt trực tiếp.
- Lọc danh sách phiếu.
- Kiểm tra build.
- Kiểm tra responsive.

## 3.2. Ngoài phạm vi

- Thanh toán qua cổng ngoài.
- Quét mã bằng camera thật.
- Tích hợp thiết bị barcode phần cứng.
- Tối ưu hiệu năng dưới tải lớn.
- Cấu hình Gemini production.
- Phân quyền JWT đầy đủ cho mọi endpoint.
- Kiểm tra bảo mật chuyên sâu.
- Đánh giá source dependency vulnerability toàn diện.

---

# 4. KIẾN TRÚC VÀ LUỒNG NGHIỆP VỤ

## 4.1. Kiến trúc

```text
Browser
  |
  v
Angular Component
  |
  v
ApiService
  |
  v
REST Controller .NET
  |
  v
Business Service
  |
  v
Entity Framework
  |
  v
MySQL / SQLite
```

## 4.2. Luồng mượn sách

1. Người dùng nhập hoặc chọn mã thẻ.
2. Frontend gọi `GET /api/readers/card/{cardNumber}`.
3. Backend trả dữ liệu độc giả.
4. Người dùng chọn barcode sách.
5. Frontend gọi `POST /api/borrow/validate`.
6. Backend kiểm tra:
   - Thẻ tồn tại.
   - Thẻ hoạt động.
   - Thẻ chưa hết hạn.
   - Thẻ không nợ.
   - Tổng số sách đang mượn và yêu cầu không vượt hạn mức.
   - Mã barcode tồn tại.
   - Bản sao đang ở trạng thái “Sẵn sàng”.
7. Frontend cho phép xác nhận phiếu.
8. Frontend gọi `POST /api/borrow/create`.
9. Backend tạo phiếu, chi tiết phiếu, cập nhật trạng thái bản sao.

## 4.3. Luồng trả sách

1. Người dùng chuyển sang tab trả.
2. Nhập hoặc quét barcode.
3. Chọn tình trạng Bình thường/Hỏng/Mất.
4. Nhập phí bồi thường tùy chọn.
5. Chọn thu trực tiếp hoặc cộng dồn nợ.
6. Frontend gọi `POST /api/borrow/return`.
7. Backend xác định bản ghi phiếu đang mượn chưa trả.
8. Backend tính:
   - Số ngày quá hạn.
   - Phạt trễ.
   - Phạt hỏng/mất.
   - Tổng phạt.
9. Cập nhật chi tiết phiếu và trạng thái bản sao.
10. Cập nhật nợ hoặc không cộng nợ nếu thu trực tiếp.
11. Trả kết quả và hiển thị tại giao diện.

---

# 5. TEST PLAN

## 5.1. Mục tiêu

Xác nhận các yêu cầu nghiệp vụ mượn – trả hoạt động nhất quán trên ba lớp: giao diện Angular, API .NET và cơ sở dữ liệu.

## 5.2. Môi trường

| Thành phần | Phiên bản/cấu hình |
| --- | --- |
| Hệ điều hành | Windows |
| Frontend | Angular 21 |
| Backend | ASP.NET Core .NET 10 |
| CSDL chính | MySQL |
| CSDL dự phòng | SQLite |
| API base URL | `http://localhost:5000` |
| Frontend URL | `http://localhost:4200/borrow-return` |
| Công cụ kiểm tra HTTP | PowerShell, curl |
| Công cụ giao diện | Playwright/Crawler browser |

## 5.3. Tiêu chí Entry

- Backend khởi động không lỗi.
- Frontend tải được trang.
- CSDL có dữ liệu mẫu.
- Không có lỗi compile Angular/.NET.
- API health trả trạng thái healthy.

## 5.4. Tiêu chí Exit

- 100% test case Critical/High đã thực thi.
- Không có bug Critical/High chưa xử lý.
- Luồng mượn/trả chính Pass.
- Build backend/frontend Pass.
- Fix responsive đã được regression.

## 5.5. Phân loại mức ưu tiên

| Mức | Ý nghĩa |
| --- | --- |
| P1 | Cản trở luồng mượn/trả hoặc làm sai dữ liệu |
| P2 | Lỗi nghiệp vụ không cản toàn bộ luồng |
| P3 | Lỗi giao diện/phân chia màn hình |
| P4 | Cải tiến hoặc cảnh báo không chặn |

## 5.6. Rủi ro

| Rủi ro | Hậu quả | Giảm thiểu |
| --- | --- | --- |
| Dữ liệu demo thay đổi | Test không tái lập | Ghi chuẩn mã thẻ/barcode |
| MySQL không sẵn sàng | API không chạy dữ liệu thật | Tự chuyển sang SQLite |
| Thời gian máy chủ | Số ngày quá hạn sai timezone | Kiểm tra DateTime UTC |
| Bundle frontend lớn | Load chậm | Theo dõi Angular budget |
| Package vulnerability | Rủi ro bảo mật dependency | Cập nhật theo kế hoạch |

---

# 6. TEST SCENARIO

| SC ID | Scenario | Test Level | Mục tiêu |
| --- | --- | --- | --- |
| SC-01 | Truy cập màn hình mượn – trả | System/Black-box | Xác nhận giao diện tải đúng |
| SC-02 | Kiểm tra thẻ hợp lệ | Integration | Hiển thị thông tin độc giả |
| SC-03 | Kiểm tra thẻ không tồn tại | Integration/Negative | Từ chối thẻ sai |
| SC-04 | Kiểm tra thẻ bị khóa/hết hạn/nợ | Integration/Negative | Không cho mượn |
| SC-05 | Kiểm tra hạn mức | Unit/Boundary | Không vượt hạn mức |
| SC-06 | Lập phiếu mượn | System/Integration | Tạo phiếu và cập nhật tồn kho |
| SC-07 | Mượn sách không sẵn sàng | Negative | Từ chối sách |
| SC-08 | Trả sách đúng hạn | Integration | Phạt bằng 0 |
| SC-09 | Trả sách quá hạn | Unit/Integration | Tính 5.000 VNĐ/ngày |
| SC-10 | Trả sách hỏng/mất | Integration | Tính phạt bồi thường |
| SC-11 | Trả barcode không có phiếu | Negative | Không thay đổi dữ liệu |
| SC-12 | Lọc phiếu | System | Hiển thị đúng trạng thái |
| SC-13 | Responsive | System/Regression | Không tràn màn hình |
| SC-14 | Build và regression | Regression | Không phát sinh lỗi build |

---

# 7. TEST CASE

## 7.1. Test case chức năng

| TC ID | Mức | Loại | Chức năng | Điều kiện đầu vào | Kết quả mong đợi | Kết quả thực tế |
| --- | --- | --- | --- | --- | --- | --- |
| TC-01 | System | Smoke | Tải trang | Mở `/borrow-return` | Trang hiển thị đầy đủ hai tab và bảng phiếu | Pass |
| TC-02 | Integration | Positive | Kiểm tra thẻ | DG2026001 | Hiển thị Nguyễn Văn An, thẻ hoạt động | Pass |
| TC-03 | Integration | Negative | Thẻ không tồn tại | NO-SUCH-CARD | Trả về thẻ không hợp lệ | Pass |
| TC-04 | Integration | Negative | Thẻ nợ phạt | DG2026003 nếu dữ liệu nợ > 0 | Từ chối mượn đến khi thanh toán nợ | Planned |
| TC-05 | Integration | Negative | Thẻ hết hạn | Ngày hết hạn trước ngày hiện tại | Từ chối mượn, yêu cầu gia hạn | Planned |
| TC-06 | Integration | Negative | Thẻ bị khóa | CardStatus khác “Hoạt động” | Từ chối mượn | Planned |
| TC-07 | Boundary | Positive | Hạn mức | Đang mượn 2, yêu cầu 1 | Cho phép mượn | Planned |
| TC-08 | Boundary | Negative | Hạn mức | Đang mượn 2, yêu cầu 2 | Từ chối vượt hạn mức | Planned |
| TC-09 | Integration | Positive | Barcode hợp lệ | DG2026001 + BC-MB001 | Không tìm thấy điều kiện cản | Pass |
| TC-10 | Integration | Negative | Barcode không tồn tại | BC-UNKNOWN | Thông báo không tìm thấy sách | Planned |
| TC-11 | Integration | Negative | Sách bảo trì | BC-NET002 | Từ chối vì trạng thái Bảo trì | Pass |
| TC-12 | System | Positive | Lập phiếu | DG2026001 + BC-MB001 | Tạo phiếu, cập nhật trạng thái, hạn 14 ngày | Pass |
| TC-13 | System | Positive | Giáo viên | DG2026002 + một barcode | Hạn mượn dự kiến 30 ngày | Planned |
| TC-14 | UI | Negative | Barcode trùng trong giỏ | Thêm hai lần BC-MB001 | Cảnh báo mã đã có trong danh sách | Planned |
| TC-15 | Integration | Positive | Trả đúng hạn | BC-MB001, Bình thường | success=true, tổng phạt 0 | Pass |
| TC-16 | Integration | Negative | Trả không có phiếu | BC-NET001 | HTTP 400 và thông báo không có phiếu | Pass |
| TC-17 | Integration | Positive | Trả hỏng | Barcode đang mượn + Hỏng | DamageFine 50.000 nếu không nhập phí riêng | Planned |
| TC-18 | Integration | Positive | Trả mất | Barcode đang mượn + Mất | DamageFine 100.000, copy trạng thái Mất | Planned |
| TC-19 | Unit | Boundary | Quá hạn 1 ngày | DueDate sớm hơn ngày hiện tại 1 ngày | OverdueFine 5.000 | Planned |
| TC-20 | Unit | Boundary | Trả đúng hạn | Today <= DueDate | OverdueDays 0 và OverdueFine 0 | Planned |
| TC-21 | Unit | Positive | Phí riêng | Hỏng + CompensationAmount 20.000 | Không dùng 50.000 mặc định | Planned |
| TC-22 | Integration | Positive | Thu trực tiếp | PayFineImmediately=true | Không cộng DebtAmount | Planned |
| TC-23 | Integration | Positive | Ghi nợ | PayFineImmediately=false | Cộng DebtAmount | Planned |
| TC-24 | System | Negative | Thiếu dữ liệu | Không thẻ hoặc không barcode | Chặn hoặc cảnh báo | Planned |
| TC-25 | System | Positive | Lọc phiếu | Đang mượn/Quá hạn/Đã trả | Chỉ hiển thị phiếu đúng trạng thái | Planned |

## 7.2. Test case build và regression

| TC ID | Loại | Bước kiểm tra | Kết quả mong đợi | Kết quả thực tế |
| --- | --- | --- | --- | --- |
| TC-R01 | Build | `dotnet build` | Exit code 0 | Pass |
| TC-R02 | Build | `npm run build` | Exit code 0 | Pass |
| TC-R03 | UI | Viewport 267–292px | Không tràn document | Pass |
| TC-R04 | UI | Viewport 1440x900 | Layout hiển thị ổn | Pass |
| TC-R05 | API | `/health` | HTTP 200, status healthy | Pass |
| TC-R06 | Functional | Reload trang sau fix | Luồng mượn-trả không mất | Pass |

---

# 8. TEST DATA

## 8.1. Danh sách thẻ

| Mã thẻ | Loại | Trạng thái | Nợ | Hạn mức |
| --- | --- | --- | --- | --- |
| DG2026001 | Học sinh | Hoạt động | 0 VNĐ | 3 cuốn |
| DG2026002 | Giáo viên | Hoạt động | 0 VNĐ | 5 cuốn |
| DG2026003 | Học sinh | Hoạt động | Dữ liệu demo có thể khác theo DB | 3 cuốn |

## 8.2. Danh sách barcode

| Barcode | Tên sách | Trạng thái |
| --- | --- | --- |
| BC-MB001 | Mắt Biếc | Sẵn sàng khi kiểm thử |
| BC-CC001 | Clean Code | Sẵn sàng |
| BC-DNT001 | Đắc Nhân Tâm | Sẵn sàng |
| BC-CC002 | Clean Code | Đang mượn |
| BC-DNT002 | Đắc Nhân Tâm | Đang mượn |
| BC-NET002 | Computer Networks | Bảo trì |
| BC-NET001 | Computer Networks | Không có phiếu hoạt động trong test |
| BC-UNKNOWN | Không tồn tại | Không tồn tại |

## 8.3. Dữ liệu tạo phiếu thực tế

```json
{
  "cardNumber": "DG2026001",
  "barcodes": ["BC-MB001"],
  "notes": "Test case integration"
}
```

Kết quả thực tế:

```json
{
  "slipCode": "PM261213004",
  "status": "Đang mượn",
  "dueDate": "2026-12-27"
}
```

## 8.4. Dữ liệu trả bình thường

```json
{
  "barcode": "BC-MB001",
  "bookCondition": "Bình thường",
  "compensationAmount": 0,
  "payFineImmediately": true
}
```

---

# 9. PHƯƠNG PHÁP THỰC THI

## 9.1. Black-box

- Kiểm tra API bằng HTTP POST/GET.
- Kiểm tra giao diện bằng Playwright/Crawler.
- Xác nhận kết quả ở response và giao diện.
- Không chỉnh dữ liệu trong lúc kiểm tra ngoại trừ test tạo phiếu hợp lệ.

## 9.2. Boundary analysis

Các boundary được xác định:

- Hạn mức 3 cuốn cho học sinh.
- Hạn mức 5 cuốn cho giáo viên.
- Quá hạn 0 ngày.
- Quá hạn 1 ngày.
- Phạt hỏng 50.000 VNĐ.
- Phạt mất 100.000 VNĐ.
- Phạt trễ 5.000 VNĐ/ngày.

## 9.3. Negative testing

Các negative test bao gồm:

- Thẻ không tồn tại.
- Barcode không tồn tại.
- Sách đang mượn.
- Sách bảo trì.
- Sách không có phiếu hoạt động.
- Không chọn thẻ/sách.
- Barcode trùng.

---

# 10. KẾT QUẢ THỰC THI

## 10.1. Kết quả build

### Backend

Lệnh:

```powershell
dotnet build .\Back-end\LibraryManagement.Api.csproj
```

Kết quả: **0 Error**, build thành công. Có 6 cảnh báo từ package vulnerability.

### Frontend

Lệnh:

```powershell
cd .\Front-end
npm run build
```

Kết quả: **0 Error**, build thành công. Angular cảnh báo initial bundle 771,27 kB vượt budget 500 kB.

## 10.2. API health

`GET /health` trả về:

```text
status = healthy
```

## 10.3. Kiểm tra thẻ

### DG2026001

Kết quả:

- ReaderId = 1
- FullName = Nguyễn Văn An
- CardStatus = Hoạt động
- MaxBorrowLimit = 3
- CurrentlyBorrowingCount = 1
- DebtAmount = 0

Kết luận: thẻ hợp lệ.

### NO-SUCH-CARD

Kết quả:

```text
Valid = false
Message = Không tìm thấy thẻ độc giả này.
```

Kết luận: negative test Pass.

## 10.4. Kiểm tra barcode

### BC-MB001

Kết quả:

```text
Valid = true
RemainingLimit = 2
```

Kết luận: sách sẵn sàng và độc giả còn hạn mức.

### BC-NET002

Kết quả:

```text
Status = Bảo trì
Message = Một số sách không ở trạng thái Sẵn sàng để mượn
```

Kết luận: negative test Pass.

## 10.5. Lập phiếu mượn

Đầu vào:

- Thẻ DG2026001.
- Barcode BC-MB001.
- Ghi chú “Test case integration”.

Đầu ra:

- HTTP success.
- Tạo `PM261213004`.
- Trạng thái `Đang mượn`.
- Hạn trả `27/12/2026`.
- Bản sao BC-MB001 chuyển trạng thái `Đang mượn`.

## 10.6. Trả sách bình thường

Đầu vào:

- Barcode BC-MB001.
- Tình trạng Bình thường.
- Thu trực tiếp.

Đầu ra:

```json
{
  "success": true,
  "overdueDays": 0,
  "overdueFine": 0,
  "damageFine": 0,
  "totalFine": 0
}
```

Kết luận: Pass.

## 10.7. Trả sách không hợp lệ

Đầu vào: BC-NET001.

Kết quả:

- HTTP 400.
- Thông báo: “Cuốn sách [BC-NET001] hiện không có phiếu mượn đang hoạt động.”
- Dữ liệu không thay đổi.

Kết luận: negative test Pass.

## 10.8. Responsive

Trước fix:

- Viewport 292px có `bodyScrollWidth = 496px`.
- Nội dung tràn khoảng 204px.
- `main-wrapper` và header không thu gọn.

Sau fix:

- Viewport 267px có `documentElement.scrollWidth = 261px`.
- Không còn tràn ngoài viewport tại viewport kiểm tra.
- Header thu gọn.
- Bảng nằm trong vùng table-responsive.

## 10.9. Tổng hợp

| Nhóm | Pass | Fail | Planned/Chưa chạy |
| --- | ---: | ---: | ---: |
| Build | 2 | 0 | 0 |
| API smoke | 1 | 0 | 0 |
| Mượn/trả chính | 5 | 0 | 0 |
| Negative test | 3 | 0 | 0 |
| Responsive | 2 | 0 | 0 |
| Unit/Boundary nâng cao | 0 | 0 | 12 |

---

# 11. PHÂN TÍCH LỖI VÀ PHẦN FIX

## BUG-01 — Layout tràn chiều ngang ở màn hình mobile

### 11.1. Mô tả

Khi viewport được đặt tại 292px và 267px, `body.scrollWidth` vượt chiều rộng viewport. Các thành phần topbar, main-wrapper và table kéo layout ra rộng.

### 11.2. Mức độ

- Priority: P3
- Severity: Medium
- Ảnh hưởng: User không thể xem đầy đủ màn hình ở thiết bị hẹp.

### 11.3. Nguyên nhân

Các thành phần flex không đặt `min-width: 0`. Header và user area vẫn giữ kích thước desktop. Bảng HTML có chiều rộng nội tại nhưng không nằm trong giới hạn cuộn của `.table-responsive`.

### 11.4. Fix

Thay đổi trong [app.scss](../Front-end/src/app/app.scss):

- Thêm `min-width: 0` cho wrapper và content.
- Thêm `overflow-x: hidden`.
- Thu gọn header ở mobile.
- Ẩn nút đăng xuất ở viewport nhỏ.

Thay đổi trong [borrow-return.component.scss](../Front-end/src/app/pages/borrow-return/borrow-return.component.scss):

- Giới hạn `:host`, card, row và input width.
- Cho flex item được xuống dòng ở mobile.
- Cho input group hoạt động theo chiều dọc.

### 11.5. Verification

Sau build và reload:

- Viewport không còn tràn ngoài document.
- Header không vượt độ rộng.
- Trang vẫn hiển thị dữ liệu khi API hoạt động.

## 11.6. Các tìm thấy chưa sửa

1. Angular initial bundle vượt ngân sách 500 kB.
2. Có cảnh báo vulnerability từ ba package dependency.
3. Dữ liệu thẻ DG2026003 có thể không còn nợ tùy database đã seed.
4. Chưa có bộ unit test tự động hoàn chỉnh.
5. Chưa test đầy đủ tình trạng thẻ khóa/hết hạn.

Các mục 1–2 không thuộc bug chức năng; mục 3–5 nằm trong backlog test.

---

# 12. REGRESSION TESTING

## 12.1. Tình huống

Sau fix layout responsive, nhóm đã chạy lại build và kiểm tra màn hình chạy thực tế.

## 12.2. Thiết bị/viewport

| Viewport | Trạng thái |
| --- | --- |
| 267x844 | Pass |
| 292x648 | Trước fix: Fail; sau fix: đo lại không tràn document |
| 390x844 | Không tràn layout |
| 1440x900 | Hiển thị desktop ổn |

## 12.3. Giữ nguyên hành vi

- Trang vẫn tải đúng route.
- API vẫn trả dữ liệu thẻ.
- Lập phiếu vẫn hoạt động.
- Tab mượn/trả vẫn có thể chuyển.
- Bảng phiếu vẫn hiển thị.

---

# 13. ẢNH MINH HỌA

## 13.1. Giao diện trước fix

![Giao diện mượn-trả trước fix](borrow-return-before.png)

## 13.2. Giao diện desktop sau fix

![Giao diện mượn-trả desktop](borrow-return-desktop-after.png)

## 13.3. Giao diện mobile sau fix

![Giao diện mượn-trả mobile](borrow-return-mobile-after.png)

## 13.4. Giao diện mobile trước fix

![Giao diện mượn-trả mobile trước fix](borrow-return-mobile-before.png)

---

# 14. ĐÁNH GIÁ CHẤT LƯỢNG

## 14.1. Kết quả chức năng

Luồng quan trọng đã được xác nhận:

- Kiểm tra thẻ.
- Kiểm tra barcode.
- Từ chối dữ liệu không hợp lệ.
- Lập phiếu mượn.
- Cập nhật trạng thái sách.
- Trả sách và tính phạt cơ bản.

## 14.2. Kết quả phi chức năng

- Build: Pass.
- Responsive: cải thiện rõ rệt.
- Hiệu năng: chưa đo với tải lớn.
- Bảo mật: chưa kiểm thử chuyên sâu.
- Khả dụng: giao diện loading, alert và validation cơ bản hoạt động.

## 14.3. Điểm cần bổ sung

| Hạng mục | Mức ưu tiên | Lý do |
| --- | --- | --- |
| Viết unit test tự động | Cao | Bao phủ công thức phạt/hạn mức |
| Test thẻ nợ/khóa/hết hạn | Cao | Các negative case quan trọng |
| Test hỏng/mất | Cao | Chưa thực thi đầy đủ |
| Test MySQL production-like | Cao | Có sự khác biệt SQLite/MySQL |
| Tối ưu bundle | Trung bình | Initial bundle vượt budget |
| Cập nhật dependencies | Cao | Có warning vulnerability |

---

# 15. HƯỚNG DẪN THỰC HIỆN LẠI

## 15.1. Khởi động backend

```powershell
cd d:\libria-1\Back-end
dotnet run --project .\LibraryManagement.Api.csproj --urls http://0.0.0.0:5000
```

## 15.2. Kiểm tra API

```powershell
curl.exe http://localhost:5000/health
curl.exe http://localhost:5000/api/readers/card/DG2026001
```

## 15.3. Khởi động frontend

```powershell
cd d:\libria-1\Front-end
npm start
```

Sau đó mở:

```text
http://localhost:4200/borrow-return
```

## 15.4. Build

```powershell
cd d:\libria-1\Back-end
dotnet build

cd d:\libria-1\Front-end
npm run build
```

---

# 16. KẾT LUẬN

Chuyên đề đã xây dựng đầy đủ bốn đầu ra trọng tâm của kiểm thử phần mềm:

- **Test Plan:** xác định phạm vi, mức kiểm thử, môi trường và tiêu chí.
- **Test Scenario:** mô tả các luồng nghiệp vụ.
- **Test Case:** liệt kê chức năng, input, expected result và actual result.
- **Test Report:** tổng hợp kết quả, bug, fix, regression và khuyến nghị.

Các luồng mượn – trả nền tảng hoạt động đúng trên môi trường thực nghiệm. Hệ thống API phản hồi hợp lệ cho thẻ, barcode, tạo phiếu và trả sách. Các trường hợp âm như thẻ không tồn tại, barcode bảo trì và trả sách không có phiếu hoạt động được từ chối đúng.

Lỗi responsive nghiêm trọng đối với màn hình hẹp đã được phát hiện và sửa. Sau fix, backend/frontend build pass và layout không còn tràn viewport tại các kích thước kiểm tra.

Các test chưa chạy, đặc biệt unit test, thẻ khóa/hết hạn/nợ, phạt hỏng/mất và test tải, được ghi nhận minh bạch trong Test Report và là công việc cần tiếp tục trong giai đoạn nâng cao.
