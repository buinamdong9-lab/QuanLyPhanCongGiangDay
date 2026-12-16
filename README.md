# Quản lý phân công giảng dạy • B Final

## Cài đặt từ GitHub

Nhánh này chứa mã nguồn B Final, bộ kiểm thử, báo cáo và các script SQL. Trước khi chạy lần đầu, cần có CSDL nguồn \`PhanCongGiangDay\` trên cùng máy chủ SQL Server. Script \`db/Setup.ps1\` đọc dữ liệu từ CSDL này để tạo hai CSDL riêng. Nhánh không chứa bản sao lưu tài khoản hoặc tệp chạy sẵn.

Mở \`QuanLyPhanCongGiangDay_Final.slnx\` bằng Visual Studio hoặc làm theo các lệnh cài đặt và xuất bản bên dưới. Nếu đã có CSDL Final trên máy, bỏ qua lệnh tạo CSDL tương ứng.

## Mở ứng dụng

Sau khi xuất bản, mở **ChayThu\QuanLyPhanCongGiangDay.exe**. Mật khẩu giữ theo tài khoản gốc tại lúc chuyển dữ liệu. Không cần chạy Setup lại.

| Thành phần | Đích |
|---|---|
| Solution | QuanLyPhanCongGiangDay_Final.slnx |
| Máy chủ | .\SQLEXPRESS |
| Dữ liệu báo cáo | PhanCongGiangDay_Final |
| Dữ liệu kiểm thử | PhanCongGiangDay_Final_Test |
| Môi trường | Windows x64, .NET 10 Desktop Runtime và SQL Server |
| Phát triển | .NET 10 SDK hoặc SDK tương thích, Visual Studio hỗ trợ WinForms |
| Báo cáo | [Word](BaoCao/Nhom8_BaoCaoCSDL_B_Final_Phieu.docx) và [PDF](BaoCao/Nhom8_BaoCaoCSDL_B_Final_Phieu.pdf) |
| Sơ đồ | [Quan hệ](docs/QuanHe_B.pdf) và [ER](docs/ERD_B.pdf) |
| Minh chứng | [Biên bản kiểm tra](docs/BienBanKiemTra.md) và [kịch bản bảo vệ](docs/KichBanBaoVe.md) |

Ba dự án ở ba thư mục ngang cấp. B Final kế thừa mã giao diện B, lấy 10 danh mục và dữ liệu nghiệp vụ từ CSDL gốc. Dữ liệu riêng từng thao tác thử ở B cũ vẫn ở bản B cũ. Không kết nối đồng bộ giữa ba bản.

## Quản lý phiếu

Đăng nhập bằng tài khoản Trưởng khoa `tk_cntt`, mở Phiếu phân công và chọn phiếu 25 của BMATTT. Chọn **Sửa phiếu** để cập nhật hạn nộp, ghi chú hoặc danh sách lớp. Đóng cửa sổ để xem thử mà không lưu. Giữ phiếu 25 nếu cần trình diễn chức năng tự động ở phần sau.

Khoa được sửa khi phiếu chờ phân công, đang phân công hoặc cần chỉnh sửa. Mã phiếu, học kỳ, bộ môn và lớp đã giao giáo viên được khóa. Chỉ phiếu chờ phân công chưa có giáo viên mới có nút **Xóa phiếu**. Chủ nhiệm bộ môn có thể **Thu hồi phiếu** trong thời gian chờ duyệt. Phiếu đã triển khai dùng quy trình đề nghị điều chỉnh riêng.

Lọc theo học kỳ, bộ môn hoặc trạng thái. Nháy đúp một dòng để mở rộng chi tiết, chọn **Quay lại** để trở về. Mỗi bảng có thể hiển thị 10, 20, 50 hoặc 100 dòng mỗi trang. In và xuất Excel lấy đủ các dòng của phiếu đang chọn.

## Thử hai chức năng mới

**Chủ nhiệm bộ môn** đăng nhập tbm_attt, vào Phân công giảng dạy, chọn phiếu 25 của HK2_2627 và chọn Phân công giáo viên. Bấm Tự động phân công rồi Tạo phương án. Xem Cân đối tiết và Cảnh báo. Bấm Áp dụng để đưa kết quả về biểu mẫu. Chỉ Lưu nháp hoặc Nộp lên khoa mới ghi nội dung phiếu. Khóa dòng có hiệu lực trong phiên làm việc.

**Admin** mở Lập lịch giảng dạy → Tự động lập lịch. Chọn HK2_2627, phạm vi toàn kỳ hoặc một khoa, bộ môn, phiếu hay lớp. Bấm Tạo phương án, xem Tiến độ, Cảnh báo, Lưới tuần. Có thể đóng mà không lưu. Trong Dữ liệu đầu vào, chọn nhóm để cập nhật ngày nghỉ, khung tiết bận, yêu cầu phòng hoặc năng lực. Ghi cấu hình làm mất hiệu lực phương án dự kiến. Cấu hình không sửa lịch đã lưu.

Với dữ liệu ban đầu, B_73DJ chưa có ứng viên cùng bộ môn đáp ứng điều kiện giảng chính. Chỉ ghi bổ sung năng lực nếu đã xác nhận. Khi trình diễn có thể dùng phiếu 21 đã duyệt để thử triển khai độc lập. Đừng ghi thay đổi trước khi đối chiếu số liệu báo cáo.

## Cài mới và phát triển

Khi sao chép ứng dụng đã xuất bản, giữ các DLL của OR-Tools cạnh chương trình. Kết nối mặc định dùng xác thực Windows. Biến môi trường MTA_TMS_FINAL_CONNECTION_STRING nếu được đặt sẽ ghi đè appsettings.json. Ứng dụng từ chối tên CSDL ngoài hai tên Final nêu trên.

Khi cài mới trên máy đã có CSDL PhanCongGiangDay cùng cấu trúc và dữ liệu nguồn, chạy PowerShell 7 tại thư mục dự án. Setup chỉ tạo CSDL mới, không ghi đè CSDL có sẵn.

~~~powershell
.\db\Setup.ps1
.\db\Setup.ps1 -Database PhanCongGiangDay_Final_Test
dotnet build -m:1 -c Release
dotnet publish .\QuanLyPhanCongGiangDay\QuanLyPhanCongGiangDay.csproj -c Release -r win-x64 --self-contained false -o ChayThu
~~~

Ngoài máy phát triển có thể dùng db\Transfer.ps1 để sao lưu và khôi phục riêng CSDL Final với tham số -Action Backup hoặc -Action Restore và -File là đường dẫn tuyệt đối đến tệp .bak do dịch vụ SQL Server truy cập được. Chưa thử phục hồi trên máy khác. Bảo vệ tệp sao lưu như dữ liệu nội bộ.

**Giới hạn bảo mật.** Cơ chế đăng nhập kế thừa việc so sánh trực tiếp mật khẩu. Bản này dành cho học tập trên máy nội bộ. Trước khi đưa vào vận hành, cần chuyển sang băm mật khẩu, giới hạn quyền SQL và ràng buộc danh tính người gọi với phiên máy chủ. Không phát hành CSDL tài khoản hoặc tệp cấu hình chứa bí mật.

## Tái lập kiểm thử

Cần sqlcmd, Python có pyodbc và ODBC Driver 18. Chạy tuần tự từ thư mục solution với CSDL Final_Test có sẵn dữ liệu mẫu.

~~~powershell
.\tools\Test.ps1
~~~

Bộ lệnh đối chiếu ở [Chương 2](BaoCao/DaiSo40.sql) và [Chương 3](BaoCao/Nhom8_SQL_DoiChieu.sql) chỉ đọc. Hai mươi đối tượng lập trình được lấy bằng sp_helptext để tránh tạo lại hoặc ghi đè định nghĩa.

Công cụ tạo tài liệu dùng Python, python-docx, Pillow, PyMuPDF, pyodbc, Graphviz và Microsoft Word. Tạo ảnh bằng dotnet run --project tools/Preview -c Release, chạy tools/sodo.py rồi tools/diagram.py, tools/report.py và tools/Export.ps1. Các lệnh này tái tạo tài liệu Final từ V6 và dữ liệu hiện hành. Sao lưu các chỉnh sửa trực tiếp của Final trước khi chạy.
