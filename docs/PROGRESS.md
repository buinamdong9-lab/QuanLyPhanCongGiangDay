# Tiến độ B Final

Đã dựng solution song song, nhập dữ liệu và chạy ứng dụng, biên dịch, kiểm thử, xuất báo cáo và đóng gói Windows x64. [Biên bản](BienBanKiemTra.md) ghi giới hạn và kết quả. [Quyết định](DECISIONS.md) ghi thay đổi về nghiệp vụ.

| Tệp chính | Số dòng |
|---|---:|
| Optimization/ChiaTiet.cs | 77 |
| Optimization/XepLich.cs | 138 |
| GUI/FrmToiUu.cs | 215 |
| DAL/ToiUuDAL.cs | 28 |
| db/08_Auto.sql | 222 |
| AutoTests.cs | 105 |
| BenchTests.cs | 39 |

Các vị trí tích hợp gồm FrmPhuongAnB, UcLichGiangDay, DuLieu, cấu hình kết nối, metadata Designer, dự án kiểm thử, db/Setup.ps1 và db/02_ZImport.sql, db/07_Optimization.sql, db/09_Demo.sql. Công cụ tái lập tài liệu nằm trong tools. Nhật ký trung gian trong LichSu không dùng làm kết quả nghiệm thu.

Các trường hợp thủ công TC-01 đến TC-23 chưa được đánh dấu toàn bộ đạt. Ưu tiên kiểm tra DPI trên máy trình chiếu, nhận diện nguồn học ghép, xử lý lưu mật khẩu và khôi phục dữ liệu khi chuyển sang máy khác.


## Quản lý phiếu ngày 16/12/2026

Đã cập nhật chức năng sửa, xóa, thu hồi, lọc, phân trang và mở rộng chi tiết. Bổ sung metadata cho 8 cột của FrmChiTietBuoiHoc. Debug và Release thành công. Đạt 182/182 xUnit, B01–B19, 15 ca SQL về phiếu, tích hợp và ba tệp SQL. Bản trước lưu tại LichSu/TruocSuaPhieu.zip.

Tăng chiều rộng hai nút Cuối từ 58 lên 78 px, giữ chiều cao 31 px để không phát sinh thanh cuộn. Kết quả kiểm thử tại PhieuUI.txt.
