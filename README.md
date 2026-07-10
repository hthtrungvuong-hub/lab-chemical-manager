# Hệ Thống Quản Lý Hóa Chất Phòng Lab

**Lab Chemical Manager** - Ứng dụng quản lý hóa chất nhẹ cho phòng thí nghiệm

## 🚀 Công Nghệ

- **ASP.NET Core 8** MVC
- **Entity Framework Core** (Code First)
- **SQL Server Express**
- **Bootstrap 5** (Responsive UI)
- **ASP.NET Identity** (Authentication)
- **ClosedXML** (Excel Export/Import)
- **QuestPDF** (PDF Export)
- **QRCoder** (QR Code Generation)

## 📋 Các Module

1. **Dashboard** - Thống kê chung
2. **Quản Lý Hóa Chất** - CRUD, tìm kiếm, lọc
3. **Nhập Kho** - Ghi nhận hóa chất mới
4. **Sử Dụng Hóa Chất** - Ghi log sử dụng
5. **Điều Chỉnh Kho** - Chỉnh sửa tồn kho (Admin)
6. **Báo Cáo** - Excel/PDF Export
7. **Quản Lý Người Dùng** - User Management (Admin)
8. **Audit Log** - Ghi chép tất cả hoạt động

## 🛠️ Yêu Cầu

- Visual Studio 2022 hoặc cao hơn
- .NET 8 SDK
- SQL Server Express
- Node.js (nếu cần quản lý npm packages)

## 📦 Cài Đặt

### 1. Clone Repository
```bash
git clone https://github.com/hthtrungvuong-hub/lab-chemical-manager.git
cd lab-chemical-manager
```

### 2. Khôi Phục Packages
```bash
dotnet restore
```

### 3. Cập Nhật Database
```bash
# Tạo migration
dotnet ef migrations add InitialCreate --project LabChemicalManager.Data

# Cập nhật database
dotnet ef database update --project LabChemicalManager.Data
```

### 4. Chạy Ứng Dụng
```bash
cd LabChemicalManager
dotnet run
```

Truy cập: `http://localhost:5000`

## 👤 Tài Khoản Mặc Định

- **Admin**
  - Email: `admin@lab.com`
  - Password: `Admin@123`

- **User**
  - Email: `user@lab.com`
  - Password: `User@123`

## 📄 Giấy Phép

MIT License