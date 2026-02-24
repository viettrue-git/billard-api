# Billiard Management API

Backend .NET 8 cho hệ thống quản lý quán bi-a.

## Yêu cầu
- .NET 8 SDK
- PostgreSQL (running trên port 5432)

## Cài đặt & Chạy

### 1. Cấu hình Database
Mở `src/BilliardManagement.API/appsettings.json` và cập nhật connection string:
```json
"DefaultConnection": "Host=localhost;Database=billiard_db;Username=postgres;Password=YOUR_PASSWORD"
```

### 2. Chạy (tự động migrate & seed data)
```bash
dotnet run --project src/BilliardManagement.API
```

API sẽ chạy tại: http://localhost:5001
Swagger UI: http://localhost:5001/swagger

## Tài khoản mặc định
- Username: `admin`
- Password: `Admin@123`

## Cấu trúc dự án
```
src/
├── BilliardManagement.API/          # Controllers, Hubs, Program.cs
├── BilliardManagement.Application/  # DTOs, Interfaces, Services contracts
├── BilliardManagement.Domain/       # Entities, Enums
├── BilliardManagement.Infrastructure/ # EF Core, Services implementation
└── BilliardManagement.Shared/       # Shared utilities
```

## API Endpoints chính
| Method | Endpoint | Mô tả |
|--------|----------|-------|
| POST | /api/auth/login | Đăng nhập |
| GET | /api/tables | Danh sách bàn |
| POST | /api/tables/{id}/open | Mở bàn |
| POST | /api/tables/{id}/close | Đóng bàn & thanh toán |
| POST | /api/sessions/{id}/orders | Thêm đồ uống |
| GET | /api/reservations | Danh sách đặt bàn |
| GET | /api/products | Danh sách sản phẩm |
| GET | /api/employees | Danh sách nhân viên |
| GET | /api/reports/daily | Báo cáo ngày |
| GET | /api/reports/monthly | Báo cáo tháng |
