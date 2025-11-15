# PRN222_Group3

ASP.NET Core MVC application với SQL Server database, hỗ trợ chạy bằng Docker.

## Yêu cầu hệ thống

- Docker Desktop
- Git

## Hướng dẫn chạy với Docker

### 1. Clone repository
```bash
git clone https://github.com/minh240804/PRN222_Group3.git
cd PRN222_Group3
```

### 2. Chạy ứng dụng
```bash
cd PRN222_Group3
docker compose up --build -d
```

### 3. Kiểm tra services
```bash
docker compose ps
```

### 4. Truy cập ứng dụng
- **Web Application**: http://localhost:8080
- **SQL Server**: localhost:1433
  - Username: `sa`
  - Password: `YourStrong@Passw0rd`
  - Database: `PRN222_Group3`

### 5. Dừng services
```bash
docker compose down
```

### 6. Xem logs
```bash
# Xem tất cả logs
docker compose logs

# Xem logs của service cụ thể
docker compose logs app
docker compose logs sqlserver
```

## Cấu trúc Docker

- `docker-compose.yml`: Định nghĩa services (app + SQL Server)
- `Dockerfile`: Build instructions cho ASP.NET Core app
- **Volumes**: Database data được lưu trong `sqlserver_data` volume

## Development

### Chạy trong Development mode
Thay đổi trong `docker-compose.yml`:
```yaml
environment:
  - ASPNETCORE_ENVIRONMENT=Development
```

### Kết nối database từ bên ngoài
Sử dụng SQL Server Management Studio hoặc Azure Data Studio:
- Server: `localhost,1433`
- Authentication: SQL Server Authentication
- Username: `sa` 
- Password: `YourStrong@Passw0rd`

## Troubleshooting

### Lỗi port đã được sử dụng
```bash
# Kiểm tra process đang sử dụng port
netstat -ano | findstr :8080
netstat -ano | findstr :1433

# Dừng các containers cũ
docker compose down
```

### Reset database
```bash
# Xóa volume và tạo lại
docker compose down -v
docker compose up --build -d
```

### Rebuild containers
```bash
docker compose down
docker compose build --no-cache
docker compose up -d
```
