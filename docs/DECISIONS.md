# Quyết định thiết kế

1. Bản Final độc lập sử dụng hai CSDL mới. Dữ liệu đến từ dự án gốc theo yêu cầu. Bản B hiện tại không bị cập nhật.
2. Giữ hồ sơ nhập lịch sử ngoài quy trình nộp mới. Phiếu gốc theo môn chỉ được lưu để đối chiếu. Khi thiếu thông tin người lập, không tự điền Admin.
3. Chủ nhiệm bộ môn lập phương án. Khoa duyệt. Admin chỉ triển khai. Mọi thay đổi nhân sự sau đó đi theo đề nghị riêng.
4. Dùng Google.OrTools 9.15.6755 trên Windows x64. Thuật toán tham lam cung cấp gợi ý ban đầu cho bài toán phân công. Điểm phạt nguyên ưu tiên đủ tiết chính rồi đến trợ giảng, chuyên môn và định mức. Không dùng các tỷ trọng phần trăm minh họa trong kế hoạch như kết quả đã kiểm định.
5. Lịch chỉ xếp bổ sung. Mỗi phân công xét tối đa tám lựa chọn cho từng buổi. Phòng được lọc theo sức chứa và loại phòng. Ưu tiên lớp đông, khung gần ngày dự kiến, không cam kết tối ưu toàn cục.
6. Dùng cùng màn hình FrmToiUu với hai chế độ và một khu vực cấu hình. Tái sử dụng sp_B_Ghi, bổ sung sp_AutoDoc, sp_AutoCauHinh, sp_LuuLichHangLoat, vBuoiGV, vTienDo, trg_B_BaoVeLich và chỉ mục IX_Auto_GV.
7. Giữ lớp ghép liên khoa cùng khóa, có biên bản ghi rõ chính sách cũ. Giữ khóa dòng phân công theo phiên và toàn bộ lịch đã tồn tại khi chạy bộ giải.
8. Bổ sung quan hệ giáo viên phối hợp, giữ MaPC của giáo viên phụ trách trong lịch. Thủ tục đọc tuần cũng xét trợ giảng. Các báo cáo kế thừa chỉ đọc MaPC chính cần phân biệt với khung nhìn vTienDo tính cả người phối hợp.


## Quản lý phiếu ngày 16/12/2026

Phân trang tại WinForms trên tập dữ liệu đã giới hạn quyền bằng sp_B_Doc. Việc này giữ đủ chi tiết cho chức năng tự động, in và Excel. Không giảm số dòng tải từ SQL Server. sp_B_Ghi kiểm tra quyền, phạm vi, phiên bản, trạng thái và ghi nhật ký trong giao dịch.
