# Hướng Dẫn Sử Dụng & Triển Khai (User Guide) — Libria Library Management

## 1. Giới thiệu
**Libria** là hệ thống quản lý thư viện gồm:
- **Back-end**: ASP.NET Core Web API (.NET 10), hỗ trợ MySQL 8.0 (chính) và SQLite (dự phòng tự động cho demo), xác thực JWT, và trợ lý AI RAG (Gemini).
- **Front-end**: Angular 21, Bootstrap 5, phục vụ qua Nginx trong môi trường production.

---

## 2. Cấu hình môi trường (Configuration & Environment)

### 2.1. Biến môi trường (`.env`)
Sao chép tệp mẫu `.env.example` thành `.env` ở thư mục gốc:
```bash
cp .env.example .env
```
Các biến chính trong `.env`:
| Biến | Mô tả | Mặc định |
| :--- | :--- | :--- |
| `ASPNETCORE_ENVIRONMENT` | Môi trường chạy (`Development` / `Production`) | `Production` |
| `MYSQL_ROOT_PASSWORD` | Mật khẩu root MySQL | `root_password_123` |
| `MYSQL_DATABASE` | Tên cơ sở dữ liệu MySQL | `library_db` |
| `JWT_KEY` | Khóa bí mật ký token JWT | *(chuỗi mẫu trong `.env.example`)* |
| `GEMINI_API_KEY` | API Key cho tính năng RAG AI (tùy chọn) | *(trống)* |

---

## 3. Hướng dẫn Build & Chạy ứng dụng (Local Demo)

### 3.1. Chạy Back-end (.NET 10)
```bash
cd Back-end
dotnet restore
dotnet build -c Release
dotnet run
```
- API mặc định lắng nghe tại `http://localhost:5000` (hoặc theo `Properties/launchSettings.json`).
- Nếu không có MySQL đang chạy ở `localhost:3306`, hệ thống tự động chuyển sang SQLite (`library.db`) và khởi tạo dữ liệu mẫu.

### 3.2. Chạy Front-end (Angular 21)
```bash
cd Front-end
npm ci
npm run build -- --configuration production
npm start
```
- Truy cập giao diện tại `http://localhost:4200`.

---

## 4. Hướng dẫn Triển khai với Docker (Deployment)

### 4.1. Yêu cầu
- Đã cài đặt **Docker Desktop** (bao gồm `docker` và `docker compose`).

### 4.2. Khởi chạy toàn bộ hệ thống
Tại thư mục gốc `d:\libria-1`:
```bash
docker compose up --build -d
```
Hệ thống sẽ khởi tạo 3 container:
1. `libria-mysql` (MySQL 8.0, cổng `3306`, lưu dữ liệu vào volume `mysql_data`)
2. `libria-backend` (.NET 10 API, cổng `5000:8080`, tự động chờ `db` healthy)
3. `libria-frontend` (Angular + Nginx, cổng `4200:80`, reverse proxy `/api/` và `/health` sang `backend`)

### 4.3. Dừng hệ thống
```bash
docker compose down
```
*(Thêm `-v` nếu muốn xóa luôn dữ liệu MySQL trong volume).*

---

## 5. Giám sát cơ bản (Monitoring)

### 5.1. Health Check Endpoint
Kiểm tra trạng thái hoạt động của API và kết nối cơ sở dữ liệu:
- **URL**: `GET http://localhost:5000/health` (hoặc `http://localhost:4200/health` qua Nginx)
- **Kết quả mẫu**:
```json
{
  "status": "healthy",
  "environment": "Production",
  "uptimeSeconds": 124.5,
  "database": {
    "provider": "MySQL",
    "connected": true
  },
  "memoryUsageMb": 42.15,
  "timestamp": "2026-12-18T16:50:00Z"
}
```

### 5.2. Request Logging
Mỗi HTTP request đi qua Back-end đều được ghi log theo định dạng:
```
[MONITOR] GET /api/books -> 200 (18 ms)
```
Xem log container bằng lệnh:
```bash
docker compose logs -f backend
```
