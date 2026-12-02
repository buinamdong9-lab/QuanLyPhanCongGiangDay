# MTA-TMS · Hệ thống Quản lý Phân công Giảng dạy

Đồ án Cơ sở dữ liệu trong bối cảnh **Học viện Kỹ thuật Quân sự (MTA)**, xây dựng bằng **C# Windows Forms (.NET 10)**, **ADO.NET** và **SQL Server** với quy trình phân công giảng dạy 3 cấp (`Chủ nhiệm bộ môn` → `Trưởng khoa` → `Admin`), lập lịch giảng dạy chống xung đột và xuất/in thời khóa biểu.

## Yêu cầu môi trường

- Windows 10/11 với **.NET 10 Desktop Runtime / .NET SDK 10+** (`net10.0-windows`).
- **SQL Server Express** cục bộ (`.\SQLEXPRESS`) cùng công cụ `sqlcmd`.

## Hướng dẫn dựng cơ sở dữ liệu từ đầu

### Cách nhanh (khuyến nghị) — 1 lệnh PowerShell

Chạy tại thư mục gốc repository:

```powershell
.\QuanLyPhanCongGiangDay\Database\SetupDatabase.ps1 -Server ".\SQLEXPRESS" -Database "PhanCongGiangDay" -CreateIfMissing -WithSeed
```

*(Bỏ tham số `-WithSeed` nếu chỉ cần dựng schema và toàn bộ stored procedure trên DB trắng.)*

### Cách thủ công bằng `sqlcmd`

Luôn truyền `-E -C -f 65001 -b` để giữ mã hóa UTF-8 tiếng Việt và dừng ngay khi có lỗi:

1. **Migrations (7 tệp, chạy theo đúng thứ tự):**
   `000_CreateSchema.sql` → `001_PerformanceIndexes.sql` → `002_LichGiangDayMaPC.sql` → `003_NhatKyHeThong.sql` → `004_TrangThaiLichThi.sql` → `005_QuyTrinhPhanCongBoMonKhoa.sql` → `006_ChuanHoaRangBuocVaTruyVetDuyet.sql`
2. **Stored Procedures (26 tệp trong `QuanLyPhanCongGiangDay/Database/Procedures/`, đúng thứ tự phụ thuộc hàm/view):**
   - Danh mục: `Khoa.sql` → `BoMon.sql` → `MonHoc.sql` → `GiaoVien.sql` → `HocKy.sql` → `PhongHoc.sql` → `LopChuyenNganh.sql` → `LopHocPhan.sql`
   - Hàm khối lượng & phân công 3 cấp: `ThongKe.sql` → `ThongKeBaoCao.sql` → `TraCuuPhanCong.sql` → `PhanCongTruyVan.sql` → `PhanCong.sql` → `PhanCongDuyet.sql`
   - Lịch giảng dạy & TKB: `LichTruyVan.sql` → `Lich.sql` → `LichTraCuuTuan.sql` → `ThoiKhoaBieu.sql` → `MauTkbHocVien.sql`
   - Báo cáo, gợi ý & hệ thống: `BaoCaoTongHop.sql` → `GoiYDaoTao.sql` → `NguoiDungTruyVan.sql` → `NguoiDung.sql` → `NhatKyHeThong.sql` → `ToanVen.sql` → `ToanVenDaoTao.sql`
3. **Dữ liệu mẫu tùy chọn (11 tệp trong `QuanLyPhanCongGiangDay/Database/Seeds/`):**
   `000_SeedNenTang.sql` → `001_SeedHocVien500.sql` → … → `010_SeedMonHocVaLopChoBoMonMoi.sql`

## Cấu hình kết nối, Build & Kiểm thử

- Mặc định ứng dụng dùng Windows Authentication tới `.\SQLEXPRESS` / `PhanCongGiangDay`. Có thể ghi đè qua biến môi trường `MTA_TMS_CONNECTION_STRING`.
- **Chạy ứng dụng:**
  ```powershell
  dotnet run --project QuanLyPhanCongGiangDay\QuanLyPhanCongGiangDay.csproj -c Release
  ```
- **Chạy toàn bộ bộ kiểm thử tự động (103 test):**
  ```powershell
  dotnet build QuanLyPhanCongGiangDay.Tests\QuanLyPhanCongGiangDay.Tests.csproj -c Release
  dotnet vstest QuanLyPhanCongGiangDay.Tests\bin\Release\net10.0-windows\QuanLyPhanCongGiangDay.Tests.dll
  ```

## Tài khoản đăng nhập thử nghiệm

- **Admin:** `admin` / `admin`
- **Các tài khoản mẫu khác** (`an.nv`, `cnbm.bmmh`, `tk.ck`, `gv016.mta`, …): mật khẩu mặc định **`123456`** (toàn bộ đã băm BCrypt).
