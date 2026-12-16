# Biên bản kiểm tra B Final ngày 16/12/2026

## Phạm vi

Dự án, bản B ban đầu và báo cáo V6 được giữ tại vị trí cũ. Final sử dụng hai CSDL riêng. Dữ liệu vận hành được tạo mới và đối chiếu bằng truy vấn đọc. Các thử nghiệm thay đổi dữ liệu dùng Final_Test. Không xuất bản sao chứa mật khẩu.

## Kết quả thực chạy

| Phép kiểm tra | Kết quả | Minh chứng |
|---|---|---|
| Debug, Release | Cả hai 0 cảnh báo, 0 lỗi | [Debug](Debug.txt), [Release](Release.txt) |
| xUnit Release | 182 đạt, 0 lỗi, 0 bỏ qua | [tóm tắt](Final.txt) |
| Quản lý phiếu | Đạt 15/15 ca SQL trên Final_Test, hoàn tác sau từng ca. Đã thử chuyển trang và lọc trong xUnit. Chưa in ra giấy hoặc mở tệp Excel để đối chiếu thủ công. | [Nhật ký](TestPhieu.txt) |
| Kịch bản B01–B19 | Đạt 19/19 | [Nhật ký](KiemTraB.txt) |
| Giao dịch từ lập phiếu đến thời khóa biểu | 8 kiểm tra đạt, đã hoàn tác | [Nhật ký](Integration.txt) |
| Kiểm tra SQL bản Final | 3/3 đạt theo quy tắc cùng khóa tuyển sinh | [Lịch](KiemTraB.sql.txt), [ghép lớp](KiemTraNhomTheoKhoa.sql.txt), [tách lớp](TachLopTheoKhoa.sql.txt) |
| Kiểm tra nghiêm ngặt kế thừa | Không đạt 51141 do 22 lớp ghép liên khoa trong dữ liệu nguồn | [Kịch bản cũ](KiemTraNhomTheoKhoa_Cu.sql), [kết quả](LegacySQL.txt) |
| Đại số quan hệ | 40 truy vấn đối chiếu chạy được, Bài 27 trả về 0 dòng | [Số dòng](DaiSo40.txt) |
| SQL chương 3 | 60 truy vấn đọc đã chạy, 20 định nghĩa lấy từ máy chủ | [Đối chiếu](SQL80.txt) |
| Giao diện | Mở màn hình theo vai trò, chạy hai bộ giải và đóng cửa sổ trên WinForms | [Nhật ký](Preview.txt) |
| Tài liệu | Word cập nhật mục lục và xuất PDF 105 trang, giữ bìa, 7 tài liệu tham khảo và 97 đối tượng công thức. Kiểm tra trang thu nhỏ, biên ngang và các trang chuyển chương | [Bản xem thu nhỏ](FinalReview.png) |

Bộ xUnit gồm 114 ca kế thừa từ B, 2 ca mở cửa sổ sửa phiếu, 25 trường hợp tham số phân công, 35 trường hợp tham số xếp lịch, 2 ca lưu và xem trước cùng 4 phép đo mô phỏng. Các trường hợp tham số có dùng chung logic với nhiều giá trị khác nhau. Không tương đương với 182 quy trình nghiệp vụ độc lập. Cập nhật số lượng màn hình thiết kế từ 23 lên 24, thêm kiểm tra cột và ảnh chụp cấu trúc cho màn hình mới. Tệp tham chiếu cũ còn nguyên.

Quy tắc đang áp dụng cho phép lớp chuyên ngành cùng khóa học chung giữa các khoa và vẫn kiểm tra từng lớp thành viên khi xếp lịch. Đây là lựa chọn thiết kế để giữ 373 quan hệ gốc. Chính sách cũ yêu cầu cùng khoa vẫn thất bại. Cần xác nhận quy chế học ghép trước khi triển khai ngoài bài tập.

## Dữ liệu và ý nghĩa phép đo

[SoLieu.txt](SoLieu.txt) ghi tên bảng, số dòng nguồn, số dòng nguồn bị thiếu và số dòng bổ sung. So sánh toàn bộ giá trị theo tập hợp trên 15 bảng. Cả 15 đều không thiếu dòng. Dữ liệu nguồn gồm 313 phân công, 2.450 buổi, 178 nhật ký. Lưu 19 phiếu và 320 dòng chi tiết gốc trong archive vì không có mã lớp để nối chắc chắn. Từ phân công thực tế, nhóm tái lập 18 hồ sơ lịch sử theo học kỳ và bộ môn, gắn cờ DuLieuCu. Không tự gán người duyệt cho hồ sơ tái lập.

Học kỳ II bổ sung 170 lớp với 371 liên kết ghép lớp, 7 phiếu, 17 dòng phân công kể cả lịch sử thay thế, 2 buổi và 3 đề nghị điều chỉnh. Bản Final có 342 lớp, 330 dòng phân công và 2.452 buổi khi bàn giao. Khối lượng lịch sử không được tự sửa theo quy tắc mới. Ưu tiên trình diễn trên HK2_2627.

| Số lớp mô phỏng | Số buổi | Số tiết thiếu | Thời gian |
|---:|---:|---:|---:|
| 10 | 150 | 0 | [40 ms](Perf10.txt) |
| 50 | 750 | 0 | [248 ms](Perf50.txt) |
| 170 | 2.550 | 0 | [493 ms](Perf170.txt) |
| 300 | 4.500 | 0 | [1.271 ms](Perf300.txt) |

Mỗi lớp mô phỏng có 45 tiết, một giáo viên chính, một nhóm học viên và lịch đầu vào trống. Số liệu thời gian không tính thao tác lưu hoặc tải giao diện. Đỉnh bộ nhớ của tiến trình thử là 297 MB. Không suy rộng cho toàn bộ dữ liệu vận hành.

Thử tích hợp trên CSDL kiểm thử dùng phiếu 7. Thêm điều kiện chuyên môn giả lập trong giao dịch, chạy bộ giải, nộp, duyệt, triển khai và xếp lịch. Kết quả gồm 18 phân công, 160 buổi và không còn cảnh báo trong kịch bản này. Sau hoàn tác còn 17 dòng phân công và 2 buổi mẫu. Phiếu 25 trên Final dùng dữ liệu chưa bổ sung chuyên môn, do đó có cảnh báo khác. Ở lần xem trước toàn học kỳ II trên Final, hệ thống đề xuất 169 buổi với 504 tiết và một cảnh báo.

## Phần chưa nghiệm thu

Chưa chạy thủ công trọn 23 kịch bản TC-01 đến TC-23 ở mọi vai trò, độ phân giải và DPI 100%, 125%, 150%. Ba chương trình TestTaiKhoan, TestThongKe, TestNghiemThuT7C không có trong mã nguồn đang dùng. Chưa kiểm tra khôi phục trên máy SQL Server khác. Việc chạy 40 truy vấn SQL chưa phải là chứng minh hình thức tương đương cho từng biểu thức đại số.

Bộ giải xếp lịch xét từng phân công theo thứ tự, có thể bỏ lỡ phương án khả thi khác. Khi còn cảnh báo, không kết luận đã xếp đủ. Lịch thi chỉ giữ chỗ. Không tự chuyển buổi cũ sau thay đổi nhân sự. Chưa có tối ưu riêng cho quãng đường giữa tòa nhà hoặc chỉnh trực tiếp từng ô trên lịch dự kiến. Cần lưu và dùng màn hình sửa lịch cho điều chỉnh chi tiết. Hệ thống kế thừa cách so sánh mật khẩu trực tiếp, chỉ nên dùng nội bộ cho bài tập.
