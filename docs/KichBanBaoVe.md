# Kịch bản bảo vệ trong 8–10 phút

## 1. Giới thiệu dữ liệu

Mở Hình 1.2 và chỉ đường liên kết từ phiếu đến lớp học phần, phân công và buổi học. CSDL có 22 bảng nghiệp vụ. Hai bảng archive chỉ dùng đối chiếu phiếu cũ theo môn. Học kỳ II và các mã lớp bắt đầu bằng B_ là dữ liệu mô phỏng.

## 2. Chủ nhiệm bộ môn lập phương án

Đăng nhập tbm_attt và mở phiếu 25. Bấm Tự động phân công rồi Tạo phương án. Mở Cân đối tiết để giải thích định mức. Lớp B_73DJ chưa có giáo viên cùng bộ môn đủ điều kiện theo lịch sử. Giữ nguyên cảnh báo để chứng minh hệ thống không tự gán người thiếu căn cứ. Thử khóa một dòng đã chọn, chạy lại và so sánh.

Nếu muốn diễn trọn quy trình, cần xác nhận ứng viên cho môn 73DJ trong Dữ liệu đầu vào bằng tài khoản Admin. Không tự nhận dữ liệu mô phỏng là hồ sơ năng lực thật. Khi đủ tiết, bộ môn nộp phiếu và tk_cntt mở Phiếu phân công để duyệt.

## 3. Trưởng khoa và Admin

Có thể dùng tk_vkck xem phiếu 23 chờ duyệt của BMDAN sau khi đối chiếu khoa phụ trách trong ứng dụng. Với Admin, mở Phân công giảng dạy → Chờ triển khai. Phiếu 21 đã được duyệt sẵn. Khi bấm triển khai, các dòng được ghi trong cùng giao dịch. Thao tác này thay đổi số liệu báo cáo, nên chỉ thực hiện sau bước đối chiếu.

## 4. Lập lịch

Trước khi triển khai thêm phiếu, chọn HK2_2627 và toàn học kỳ với cấu hình mặc định. Mốc ban đầu là 169 buổi, 504 tiết và một cảnh báo. Mở cảnh báo và lưới tuần. Giải thích vì sao hai lớp khác giáo viên, khác phòng vẫn có thể trùng lịch nếu chung một lớp chuyên ngành. Chỉ bấm Lưu lịch khi cần ghi thật.

## 5. Điều chỉnh và đối chiếu

Vào Phân công hiện tại với tbm_tthcm để xem lớp B_50AC_N05. Đề nghị thay đổi được xét riêng. Tài khoản tk_mln có thể xem đề nghị chờ duyệt cho B_50AC_N04. Khi khoa chấp thuận, phân công hiện hành thay đổi, phiếu giữ nguyên. Không tự chuyển lịch cũ.

## 6. Câu hỏi kỹ thuật

**Vì sao không dùng mô hình ngôn ngữ để lập lịch?** Điều kiện phòng, lớp và giáo viên kiểm tra được bằng dữ liệu xác định. CP-SAT chọn trong tập phương án hợp lệ. Trợ lý hỏi đáp vẫn là mô phỏng.

**Có tối ưu tuyệt đối không?** Không. Chương trình lọc ứng viên, xét từng phân công, giới hạn số khung giờ thử và thời gian tìm kiếm. Mục tiêu là có phương án khả thi để người quản lý rà soát.

**Một buổi có hai giáo viên được tính thế nào?** Một dòng buổi học, một quan hệ bổ sung cho trợ giảng. Khung nhìn vTienDo tính theo từng phân công. Tổng số tiết sử dụng phòng tính trên buổi học.

**Minh chứng nào không làm thay đổi dữ liệu?** Chạy kiểm thử tích hợp trên Final_Test. Giao dịch thử tạo 18 phân công và 160 buổi, sau đó hoàn tác. Mở Integration.txt để đối chiếu.
