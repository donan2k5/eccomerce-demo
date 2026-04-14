# Run Local

Tài liệu này hướng dẫn chạy dự án theo 2 cách:
- Cách khuyến nghị: chạy toàn bộ bằng Docker
- Cách thủ công: tự chạy database, backend và frontend trên máy local

Tổng thể dự án có 3 phần:
- Microsoft SQL Server
- ASP.NET Core backend
- React frontend

## 0. Chạy nhanh bằng Docker

Nếu máy chưa có `.NET SDK`, đây là cách nên dùng.

### Yêu cầu

Cần có:
- Docker Desktop

### Bước 1: Tạo file cấu hình Docker

Copy file:
- [\.env.docker.example](./.env.docker.example)

thành:

```text
.env.docker
```

Ví dụ:

```env
MSSQL_DATABASE=OnlineShopdb
MSSQL_SA_PASSWORD=Your_strong_Password123
JWT_SECRET=replace_with_a_long_random_secret
CORS_ALLOWED_ORIGINS=http://localhost:3000
REACT_APP_API_BASE_URL=http://localhost:5214/api
```

### Bước 2: Chạy toàn bộ stack

Ở thư mục root:

```powershell
docker compose --env-file .env.docker up --build
```

Docker Compose sẽ chạy:
- `db`: SQL Server
- `db-init`: tự tạo database, tạo bảng và seed dữ liệu từ `table-init.sql` và `data-init.sql`
- `backend`: ASP.NET Core API
- `frontend`: React app build sẵn và serve bằng Nginx

### Địa chỉ sau khi chạy

- Frontend: `http://localhost:3000`
- Backend API: `http://localhost:5214`
- Swagger: `http://localhost:5214/swagger`
- SQL Server: `localhost,1433`

### Dừng hệ thống

```powershell
docker compose --env-file .env.docker down
```

Nếu muốn xóa luôn dữ liệu database trong Docker volume:

```powershell
docker compose --env-file .env.docker down -v
```

## 1. Yêu cầu cài đặt

Cần có sẵn:
- SQL Server hoặc SQL Server Express
- SQL Server Management Studio hoặc Azure Data Studio
- .NET 6 SDK
- Node.js 18 LTS
- npm

Khuyến nghị kiểm tra nhanh:

```powershell
dotnet --version
node --version
npm --version
```

## 2. Tạo database

### Bước 1: Tạo database mới

Tạo một database trong SQL Server, ví dụ:

```sql
CREATE DATABASE OnlineShopdb;
```

### Bước 2: Tạo bảng

Chạy file:
- [table-init.sql](./table-init.sql)

File này tạo các bảng:
- `USER`
- `PRODUCT`
- `PRODUCT_SIZE`
- `ORDER`
- `ORDER_ITEM`

### Bước 3: Seed dữ liệu mẫu

Chạy file:
- [data-init.sql](./data-init.sql)

File này thêm:
- 1 user mẫu
- danh sách sản phẩm mẫu
- size, giá và số lượng cho sản phẩm

## 3. Cấu hình backend

Backend nằm ở thư mục:
- [backend](./backend)

### Bước 1: Kiểm tra file `.env`

Backend đang đọc cấu hình từ:
- [backend/.env](./backend/.env)

Nếu chưa có hoặc muốn tạo lại, tham khảo:
- [backend/.env.example](./backend/.env.example)

Ví dụ cấu hình:

```env
ASPNETCORE_ENVIRONMENT=Development
ASPNETCORE_URLS=http://0.0.0.0:5214
AllowedHosts=*
Jwt__Secret=replace_with_a_long_random_secret
ConnectionStrings__UserAppCon=Server=localhost,1433;Database=OnlineShopdb;User Id=sa;Password=YOUR_PASSWORD;TrustServerCertificate=true
Cors__AllowedOrigins=http://localhost:3000
```

### Giải thích nhanh

- `ASPNETCORE_URLS`: địa chỉ backend sẽ lắng nghe
- `Jwt__Secret`: secret để ký JWT
- `ConnectionStrings__UserAppCon`: connection string tới SQL Server
- `Cors__AllowedOrigins`: domain frontend được phép gọi API

### Nếu dùng Windows Authentication

Bạn có thể cần connection string dạng khác, ví dụ:

```env
ConnectionStrings__UserAppCon=Server=localhost;Database=OnlineShopdb;Trusted_Connection=True;TrustServerCertificate=True
```

## 4. Chạy backend

Mở terminal:

```powershell
cd backend
dotnet restore
dotnet run
```

Sau khi chạy thành công:
- API: `http://localhost:5214`
- Swagger: `http://localhost:5214/swagger`

## 5. Cấu hình frontend

Frontend nằm ở:
- [frontend](./frontend)

### Bước 1: Kiểm tra file `.env`

File:
- [frontend/.env](./frontend/.env)

Giá trị cần đúng:

```env
REACT_APP_API_BASE_URL=http://localhost:5214/api
```

Nếu cần, có thể tham khảo:
- [frontend/.env.example](./frontend/.env.example)

## 6. Chạy frontend

Mở terminal khác:

```powershell
cd frontend
npm install
npm start
```

Sau khi chạy thành công:
- Frontend: `http://localhost:3000`

## 7. Thứ tự chạy khuyến nghị

1. Khởi động SQL Server
2. Tạo database và import `table-init.sql`
3. Import `data-init.sql`
4. Cập nhật `backend/.env`
5. Chạy backend
6. Cập nhật `frontend/.env`
7. Chạy frontend

## 8. Kiểm tra nhanh

### Backend không lên

Kiểm tra:
- đã cài `.NET 6 SDK`
- `backend/.env` có `Jwt__Secret`
- `backend/.env` có connection string đúng
- SQL Server đang chạy

### Backend lỗi kết nối database

Kiểm tra:
- tên server đúng
- đúng port SQL Server, thường là `1433`
- đúng username/password
- database `OnlineShopdb` đã được tạo
- đã chạy `table-init.sql` và `data-init.sql`
- SQL Server đã bật TCP/IP nếu dùng kết nối qua port

### Frontend không gọi được API

Kiểm tra:
- backend đang chạy ở `http://localhost:5214`
- `frontend/.env` trỏ đúng `REACT_APP_API_BASE_URL`
- `backend/.env` có `Cors__AllowedOrigins=http://localhost:3000`

## 9. Lệnh chạy nhanh

Terminal 1:

```powershell
cd F:\Download\ecommerce-fullstack-netcore-react\ecommerce-fullstack-netcore-react\backend
dotnet run
```

Terminal 2:

```powershell
cd F:\Download\ecommerce-fullstack-netcore-react\ecommerce-fullstack-netcore-react\frontend
npm install
npm start
```

## 10. Ghi chú

- Repo này không có migration đầy đủ cho database, nên cần dùng 2 file SQL ở root để khởi tạo dữ liệu.
- Backend hiện chạy theo `Program.cs`; `Startup.cs` là code cũ và không phải entrypoint chính.
- File `.env` trong backend đã được thêm vào `.gitignore`, nên có thể chứa config local mà không bị commit.
- Nếu chạy bằng Docker thì không cần cài `.NET SDK` hay `Node.js` trên máy host.
