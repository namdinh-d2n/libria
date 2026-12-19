# Báo Cáo Vắn Tắt Sprint 2 — Hệ Thống Quản Lý Thư Viện Libria

## 1. Những gì ĐÃ làm
- **Hoàn thiện hệ thống cốt lõi (Back-end & Front-end)**:
  - **Back-end (.NET 10 Web API)**: Xây dựng đầy đủ các API quản lý Sách, Độc giả, Mượn/Trả, Thống kê Dashboard, Xác thực JWT theo vai trò (`Admin`, `Librarian`, `Reader`), và Trợ lý AI RAG (Gemini). Hỗ trợ MySQL 8.0 và tự động fallback sang SQLite (`library.db`) khi demo nhanh.
  - **Front-end (Angular 21 + Bootstrap 5)**: Hoàn thiện giao diện phân quyền theo vai trò, khắc phục lỗi change detection ở chế độ zoneless (dữ liệu hiển thị ngay lập tức khi chuyển trang), và bổ sung hộp thông báo phân theo vai trò trên thanh tiêu đề.
- **Đóng gói, Triển khai & Giám sát (Build, Docker, Deployment, Monitoring)**:
  - Cấu hình `Dockerfile` multi-stage cho Back-end và Front-end (Nginx + reverse proxy `/api/`, `/health`), `docker-compose.yml` điều phối 3 service (`db`, `backend`, `frontend`), và `.env.example`.
  - Bổ sung giám sát cơ bản: endpoint `GET /health` (kiểm tra kết nối DB, uptime, RAM) và middleware ghi log thời gian phản hồi từng request (`[MONITOR]`).
  - Kiểm tra build thành công cả Back-end (`dotnet build -c Release`) và Front-end (`npm run build -- --configuration production`).
- **Tài liệu & Kiểm thử**:
  - Hoàn thiện `docs/USER_GUIDE.md`, `docs/FINAL_REPORT.md`, cùng bộ tài liệu kiểm thử (`docs/TEST_PLAN.md`, `docs/TEST_CASES.md`, `docs/BAO_CAO_KIEM_THU.md`).

---

## 2. Những gì CHƯA làm (so với kế hoạch đưa ra ở Sprint 1)
- **Nghiệp vụ thư viện nâng cao**: Chưa triển khai chức năng đặt trước sách khi hết bản sao, gia hạn mượn trực tuyến cho độc giả, và tính phạt quá hạn tự động kèm in biên lai.
- **Tiện ích phần cứng & xuất dữ liệu**: Chưa tích hợp quét mã vạch/QR code bằng camera tại quầy Mượn - Trả và chưa có chức năng xuất báo cáo ra file Excel/PDF.
- **Thông báo thời gian thực từ CSDL**: Hộp thông báo trên giao diện hiện đang lọc theo vai trò từ dữ liệu mẫu phía Front-end, chưa đồng bộ từ bảng `Notifications` ở Back-end và chưa gửi email/SMS nhắc hạn trả.
- **Vận hành thực tế**: Đã hoàn thiện cấu hình Docker & Docker Compose nhưng chưa chạy thử nghiệm trực tiếp `docker compose up` trên máy phát triển hiện tại (do chưa cài Docker Desktop); chưa có bộ kiểm thử tự động (Unit/E2E test) bao phủ toàn bộ hệ thống.

---

## 3. Những gì SẼ làm
- **Mở rộng nghiệp vụ & UX**:
  - Xây dựng chức năng đặt trước sách (Reservation), gia hạn sách trực tuyến, và tự động tính phí phạt quá hạn.
  - Tích hợp quét mã vạch/QR code qua camera trình duyệt để tăng tốc thao tác mượn/trả.
- **Nâng cấp Báo cáo, Thông báo & AI**:
  - Bổ sung xuất báo cáo Excel/PDF và biểu đồ phân tích xu hướng mượn sách trên Dashboard.
  - Kết nối hệ thống thông báo với CSDL và thêm Background Service gửi email nhắc hạn trả tự động.
  - Nâng cấp Trợ lý AI RAG để gợi ý sách cá nhân hóa theo lịch sử mượn của độc giả.
- **Bảo mật & Vận hành (DevOps)**:
  - Bổ sung chức năng đổi/quên mật khẩu và nhật ký hoạt động (Audit Log).
  - Chạy kiểm thử toàn bộ hệ thống bằng `docker compose up --build -d` trên môi trường có Docker, thiết lập lịch sao lưu MySQL tự động và pipeline CI/CD.
