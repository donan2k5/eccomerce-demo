# Sneaker Ecommerce

React + .NET Web API + SQL Server

## Stack

- Frontend: React, Redux, SCSS
- Backend: .NET 8 Web API
- Database: Microsoft SQL Server (AWS RDS)

## Cấu trúc repo

```
frontend/   React app
backend/    .NET API
```

## Deploy lên AWS

### 1. Database (RDS)

Tạo RDS SQL Server trên AWS, sau đó chạy 2 file SQL theo thứ tự:

```
table-init.sql   -- tạo bảng
data-init.sql    -- seed dữ liệu
```

Dùng SQL Server Management Studio hoặc Azure Data Studio để kết nối và chạy.

### 2. Backend

```bash
cd backend
cp .env.example .env
# Điền thông tin vào .env
dotnet publish -c Release -o ./publish
```

Các biến cần điền trong `backend/.env`:

```
ASPNETCORE_ENVIRONMENT=Production
ASPNETCORE_URLS=http://0.0.0.0:5214
Jwt__Secret=           # sinh bằng: openssl rand -base64 48
ConnectionStrings__UserAppCon=Server=YOUR_RDS_ENDPOINT,1433;Database=OnlineShopdb;User Id=sa;Password=YOUR_PASSWORD;TrustServerCertificate=true;Encrypt=true
Cors__AllowedOrigins=  # domain frontend, ví dụ: https://your-frontend.com
```

### 3. Frontend

```bash
cd frontend
cp .env.example .env
# Điền thông tin vào .env
npm install
npm run build
```

Biến cần điền trong `frontend/.env`:

```
REACT_APP_API_BASE_URL=  # URL backend, ví dụ: https://your-backend.com/api
```

Sau khi build xong, deploy thư mục `frontend/build` lên S3 + CloudFront hoặc Amplify.
