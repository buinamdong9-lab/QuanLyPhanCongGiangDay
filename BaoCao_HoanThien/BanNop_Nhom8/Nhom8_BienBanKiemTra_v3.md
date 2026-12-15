# Biên bản kiểm tra báo cáo CSDL Nhóm 8, phiên bản V3

## Nguồn tài liệu

Bản gốc duy nhất là Nhom8_BaoCaoCSDL_A4_Doc_v2.docx, lưu ngày 15/12/2026. Mã SHA-256 của bản gốc là `A3BBAA39FFFB0278BD29C1FC8551A07130A2352F0C63A820AEEA34CC19574A0B`. Nhóm giữ nguyên bìa, lời cảm ơn trong lời nói đầu, thứ tự thành viên, phân công 40 bài và 80 câu, bảy tài liệu tham khảo và các liên kết. Bản V2 không bị ghi đè.

## Đối chiếu nội dung

| Phạm vi | Kết quả |
|---|---|
| Mô hình ban đầu | 12 tập thực thể, 16 liên kết. Sau khi chuyển đổi có 13 quan hệ và 17 khóa ngoại. |
| SQL Server | Đối chiếu tên cột, kiểu, độ dài, NULL và khóa ngoại trong 15 bảng nghiệp vụ, 102 cột và 20 khóa ngoại. Loại sysdiagrams của SSMS. Kiểm tra riêng ba cột datetime2 có độ chính xác phần giây bằng 0. |
| Ràng buộc | Tra cứu khóa, chỉ mục có điều kiện, CHECK, DEFAULT, cột tính toán và các liên kết xóa dây chuyền. Bảng đặc tả diễn giải giá trị mặc định theo nghiệp vụ. |
| Chuẩn hóa | Phân biệt phụ thuộc do khóa xác lập với giả thiết về số tiết của một môn trên phiếu. Phân rã minh họa chỉ áp dụng nếu giả thiết này đúng. |
| Đại số quan hệ | Bảo toàn 97 biểu thức Word Equation. Dịch 40 bài sang SQL dựa trên phép toán trong V2, chạy trực tiếp và so khớp 40 số dòng tại Bảng 2.41. Cả 120 dòng mẫu đều có trong tập kết quả sau khi quy đổi cách ghi ngày và NULL. |
| Bài 40 | 2.312 buổi bình thường và 138 buổi thi, tổng cộng 2.450 buổi thuộc 15 nhóm tòa nhà và loại phòng. |
| Chương 3 | 60 truy vấn đọc chạy thành công và khớp số dòng. So với sys.sql_modules, cả 20 định nghĩa khớp sau chuẩn hóa khoảng trắng. Chuỗi trong dấu nháy và thứ tự ký tự SQL có màu được so sánh riêng với V2. |
| Chương 4 | Tên lớp và loại của 10 Form và 17 UserControl khớp mã nguồn GUI. Giữ 25 ảnh, thay 22 đoạn liệt kê thủ tục bằng thuyết minh, thêm Bảng 4.3. |
| Ứng dụng | Chủ nhiệm bộ môn xử lý phiếu trong mục Phân công. Admin gán giáo viên theo lớp. Trưởng khoa lập và duyệt phiếu. Nút tổng quan riêng đang ẩn, người có quyền thống kê vẫn có thể chọn Tổng quan đào tạo. |
| AI | Hỏi đáp theo từ khóa. Phần phân tích nhận số liệu thống kê và phản hồi mẫu. Truy vấn từ ngôn ngữ tự nhiên là hướng phát triển. |

## Hình thức và in ấn

Word xuất 98 trang A4 dọc. Mục lục ba cấp nằm ở trang 3 và 4. Chương 1 bắt đầu ở trang 5, Chương 2 ở trang 20, Chương 3 ở trang 38 và Chương 4 ở trang 79. Kết luận và tài liệu tham khảo nằm ở hai trang cuối. Đã duyệt ảnh thu nhỏ toàn bộ trang, xem phóng to các vị trí trọng yếu, kiểm tra kích thước giấy, hàng tiêu đề lặp, thuộc tính không tách hàng và giới hạn chiều rộng 65 bảng. Bảng 2.41 chia hai phần, mỗi phần 20 bài.

Hình 1.1 dùng bản vẽ vector theo lược đồ ban đầu, có ảnh V2 dự phòng cho ứng dụng không hỗ trợ SVG. Hình 1.2 giữ bố cục và đường nối từ V2, tăng kích thước hiển thị trong giới hạn lề. Chương 3 dẫn chiếu đến Hình 1.2 thay cho sơ đồ trùng. Nên dùng bản PDF để in vì cách dàn trang có thể thay đổi theo máy và phiên bản Word.

## Nguồn tham khảo

Giữ nguyên bảy mục và thứ tự trong bản người dùng cung cấp. Chưa xác minh được ấn bản cụ thể của giáo trình [1]. Tác giả Nguyễn Kim Anh, tên sách, năm 2004 và nhà xuất bản Đại học Quốc gia Hà Nội của [2] khớp [biểu ghi thư viện Trường Đại học Sư phạm Hà Nội](https://opac.hnue.edu.vn/Detail.aspx?f=tacgia&id=42663&pIdx=1&v=Nguy%25u1ec5n%2C+Kim+Anh+&vt=list). Đã kiểm tra [trang sách của tác giả cho mục 3](https://www.db-book.com/) và các trang Microsoft Learn về [Transact-SQL](https://learn.microsoft.com/en-us/sql/t-sql/language-reference?view=sql-server-ver16), [SSMS](https://learn.microsoft.com/en-us/ssms/), [ADO.NET](https://learn.microsoft.com/en-us/dotnet/framework/data/adonet/) và [Windows Forms](https://learn.microsoft.com/en-us/dotnet/desktop/winforms/overview/).

## Giới hạn và cách sử dụng tệp SQL

Tệp SQL gồm 40 truy vấn đối chiếu đại số quan hệ và 60 truy vấn đọc trích từ Word. Các lệnh tạo bảng và 20 định nghĩa đối tượng được đặt trong chú thích để tránh ghi dữ liệu. Chọn CSDL PhanCongGiangDay và chạy từng khối phân cách bằng GO. Số dòng có thể thay đổi khi dữ liệu thay đổi. Việc đối chiếu mẫu và số lượng không chứng minh tương đương cho mọi trạng thái dữ liệu.

Không chạy thử thao tác cập nhật, hoàn tác, truy cập đồng thời hoặc đăng nhập dưới từng vai trò. Phân quyền được đối chiếu tĩnh qua GUI, BLL, DAL và thủ tục. Cần kiểm thử trên bản sao trước khi thay đổi quyền sửa lịch hoặc quy tắc đặt lại phòng khi có buổi nghỉ.

Cấu hình CurrentSettings.vssettings của SSMS 22 trên máy ghi phông mặc định, không nêu rõ tên và cỡ phông trình soạn thảo. Giữ Cascadia Mono 9,5 pt cùng màu ký tự SQL của V2. Chưa xác nhận độc lập bằng một mẫu sao chép mới từ SSMS. Không chỉnh sửa dự án hoặc cơ sở dữ liệu.
