import os
from docx.enum.text import WD_ALIGN_PARAGRAPH
from .doc_helpers import add_p, add_bullet, add_styled_table, add_figure

IMG_DIR = r"D:\QuanLiPhanCongGD\QuanLyPhanCongGiangDay\BaoCao_HoanThien\06_HinhAnh"

TABLE_ORDER = [
    ("KHOA", "Danh mục các Khoa trực thuộc Học viện"),
    ("BOMON", "Danh mục các Bộ môn trực thuộc Khoa"),
    ("GIAOVIEN", "Hồ sơ giảng viên, học vị và định mức tiết"),
    ("NGUOIDUNG", "Tài khoản người dùng và phân quyền 4 vai trò"),
    ("MONHOC", "Danh mục môn học theo bộ môn chuyên môn"),
    ("HOCKY", "Thông tin học kỳ và năm học"),
    ("PHONGHOC", "Danh mục phòng học, giảng đường và sức chứa"),
    ("LOPCHUYENNGANH", "Danh sách lớp chuyên ngành theo khóa học"),
    ("LOPHOCPHAN", "Các lớp học phần mở theo môn học và học kỳ"),
    ("LHP_LCN", "Bảng liên kết ghép nhiều lớp chuyên ngành vào lớp học phần"),
    ("PHANCONGGIANGDAY", "Phân công giảng dạy (Giảng chính / Trợ giảng) và truy vết duyệt"),
    ("LICHGIANGDAY", "Lịch giảng dạy và lịch thi chi tiết theo từng buổi học"),
    ("NHATKY_HETHONG", "Nhật ký ghi vết thao tác người dùng trong hệ thống"),
    ("PHIEUPHANCONG", "Phiếu giao nhiệm vụ phân công giảng dạy theo Học kỳ và Bộ môn"),
    ("CHITIET_PHIEUPHANCONG", "Chi tiết phân công môn học và giáo viên trên từng phiếu phân công")
]

COL_MEANINGS = {
    ("KHOA", "MaKhoa"): "Mã định danh duy nhất của Khoa",
    ("KHOA", "TenKhoa"): "Tên đầy đủ của Khoa",
    ("KHOA", "DienThoai"): "Số điện thoại liên hệ của Khoa",
    ("KHOA", "Email"): "Địa chỉ thư điện tử của Khoa",
    ("BOMON", "MaBM"): "Mã định danh duy nhất của Bộ môn",
    ("BOMON", "TenBM"): "Tên Bộ môn chuyên môn",
    ("BOMON", "DienThoai"): "Số điện thoại liên hệ Bộ môn",
    ("BOMON", "Email"): "Email liên hệ Bộ môn",
    ("BOMON", "MaKhoa"): "Mã Khoa chủ quản của Bộ môn",
    ("GIAOVIEN", "MaGV"): "Mã định danh duy nhất của Giáo viên",
    ("GIAOVIEN", "HoTen"): "Họ và tên đầy đủ của Giáo viên",
    ("GIAOVIEN", "NgaySinh"): "Ngày tháng năm sinh",
    ("GIAOVIEN", "GioiTinh"): "Giới tính (Nam / Nữ)",
    ("GIAOVIEN", "HocVi"): "Học vị chuyên môn (Cử nhân, Thạc sĩ, Tiến sĩ...)",
    ("GIAOVIEN", "Email"): "Email công vụ duy nhất của Giáo viên",
    ("GIAOVIEN", "SDT"): "Số điện thoại di động",
    ("GIAOVIEN", "TrangThai"): "Trạng thái công tác (Đang giảng dạy / Tạm nghỉ / Đã nghỉ việc)",
    ("GIAOVIEN", "DinhMucTiet"): "Định mức giờ chuẩn giảng dạy",
    ("GIAOVIEN", "MaBM"): "Mã Bộ môn công tác",
    ("NGUOIDUNG", "MaND"): "Mã tài khoản người dùng",
    ("NGUOIDUNG", "TenDangNhap"): "Tên đăng nhập duy nhất",
    ("NGUOIDUNG", "MatKhau"): "Chuỗi băm mật khẩu (BCrypt)",
    ("NGUOIDUNG", "VaiTro"): "Vai trò (Admin / Trưởng khoa / Chủ nhiệm bộ môn / Giảng viên)",
    ("NGUOIDUNG", "TrangThai"): "Trạng thái tài khoản (Hoạt động / Bị khóa)",
    ("NGUOIDUNG", "NgayTao"): "Thời điểm khởi tạo tài khoản",
    ("NGUOIDUNG", "MaGV"): "Mã giáo viên liên kết (NULL đối với tài khoản Admin)",
    ("MONHOC", "MaMH"): "Mã môn học",
    ("MONHOC", "TenMH"): "Tên môn học",
    ("MONHOC", "SoTinChi"): "Số tín chỉ của môn học",
    ("MONHOC", "SoTietLT"): "Số tiết lý thuyết",
    ("MONHOC", "SoTietTH"): "Số tiết thực hành",
    ("MONHOC", "TongSoTiet"): "Cột tính toán PERSISTED = SoTietLT + SoTietTH",
    ("MONHOC", "MaBM"): "Mã Bộ môn phụ trách chuyên môn",
    ("HOCKY", "MaHK"): "Mã học kỳ (ví dụ HK1_2627)",
    ("HOCKY", "TenHK"): "Tên học kỳ (Học kỳ 1, Học kỳ 2...)",
    ("HOCKY", "NamHoc"): "Năm học dạng yyyy-yyyy",
    ("HOCKY", "NgayBatDau"): "Ngày bắt đầu học kỳ",
    ("HOCKY", "NgayKetThuc"): "Ngày kết thúc học kỳ",
    ("PHONGHOC", "MaPhong"): "Mã phòng học / giảng đường",
    ("PHONGHOC", "TenPhong"): "Tên hiển thị phòng học",
    ("PHONGHOC", "SucChua"): "Sức chứa tối đa (số chỗ ngồi)",
    ("PHONGHOC", "Toa"): "Tòa nhà / khu vực",
    ("PHONGHOC", "LoaiPhong"): "Loại phòng (Lý thuyết, Thực hành, Hội trường...)",
    ("LOPCHUYENNGANH", "MaLCN"): "Mã lớp chuyên ngành",
    ("LOPCHUYENNGANH", "TenLCN"): "Tên lớp chuyên ngành",
    ("LOPCHUYENNGANH", "KhoaHoc"): "Khóa học (ví dụ K60)",
    ("LOPCHUYENNGANH", "SiSo"): "Sĩ số học viên của lớp",
    ("LOPCHUYENNGANH", "MaBM"): "Mã Bộ môn quản lý lớp chuyên ngành",
    ("LOPHOCPHAN", "MaLHP"): "Mã lớp học phần",
    ("LOPHOCPHAN", "TenLop"): "Tên lớp học phần kèm nhóm",
    ("LOPHOCPHAN", "SiSoToiDa"): "Sĩ số tối đa của lớp học phần",
    ("LOPHOCPHAN", "TrangThai"): "Trạng thái mở lớp (Đang mở / Đã đóng / Đã hủy)",
    ("LOPHOCPHAN", "MaMH"): "Mã môn học được mở lớp",
    ("LOPHOCPHAN", "MaHK"): "Mã học kỳ mở lớp học phần",
    ("LHP_LCN", "MaLHP"): "Mã lớp học phần (khóa chính ghép)",
    ("LHP_LCN", "MaLCN"): "Mã lớp chuyên ngành ghép (khóa chính ghép)",
    ("PHANCONGGIANGDAY", "MaPC"): "Mã phân công tự tăng (IDENTITY)",
    ("PHANCONGGIANGDAY", "VaiTro"): "Vai trò giảng dạy (Giảng chính / Trợ giảng)",
    ("PHANCONGGIANGDAY", "SoTietPhanCong"): "Số tiết được phân công",
    ("PHANCONGGIANGDAY", "NgayPhanCong"): "Ngày lập phân công",
    ("PHANCONGGIANGDAY", "TrangThai"): "Trạng thái duyệt (Chờ duyệt / Đã duyệt / Từ chối / Đã hủy)",
    ("PHANCONGGIANGDAY", "MaGV"): "Mã giáo viên được phân công",
    ("PHANCONGGIANGDAY", "MaLHP"): "Mã lớp học phần được phân công",
    ("PHANCONGGIANGDAY", "NguoiDeXuat"): "Mã người dùng đề xuất phân công",
    ("PHANCONGGIANGDAY", "NguoiDuyet"): "Mã người dùng phê duyệt/từ chối",
    ("PHANCONGGIANGDAY", "NgayDuyet"): "Thời điểm phê duyệt/từ chối",
    ("PHANCONGGIANGDAY", "LyDoTuChoi"): "Lý do từ chối phân công (nếu có)",
    ("LICHGIANGDAY", "MaLich"): "Mã buổi học tự tăng (IDENTITY)",
    ("LICHGIANGDAY", "NgayHoc"): "Ngày diễn ra buổi học",
    ("LICHGIANGDAY", "TietBatDau"): "Tiết bắt đầu (1..12)",
    ("LICHGIANGDAY", "TietKetThuc"): "Tiết kết thúc (1..12, >= TietBatDau)",
    ("LICHGIANGDAY", "SoTiet"): "Cột tính toán PERSISTED = TietKetThuc - TietBatDau + 1",
    ("LICHGIANGDAY", "TrangThai"): "Trạng thái buổi học (Bình thường / Đã học / Nghỉ / Thi)",
    ("LICHGIANGDAY", "MaPhong"): "Mã phòng học sử dụng",
    ("LICHGIANGDAY", "MaPC"): "Mã phân công giảng dạy gắn với buổi học",
    ("LICHGIANGDAY", "Thu"): "Cột tính toán thứ trong tuần (2..8)",
    ("LICHGIANGDAY", "Ngay"): "Cột tính toán ngày trong tháng",
    ("LICHGIANGDAY", "Thang"): "Cột tính toán tháng trong năm",
    ("LICHGIANGDAY", "Nam"): "Cột tính toán năm",
    ("NHATKY_HETHONG", "MaNK"): "Mã nhật ký tự tăng (IDENTITY, BIGINT)",
    ("NHATKY_HETHONG", "ThoiGian"): "Thời điểm phát sinh thao tác",
    ("NHATKY_HETHONG", "MaND"): "Mã tài khoản thực hiện",
    ("NHATKY_HETHONG", "TenDangNhap"): "Tên đăng nhập thực hiện",
    ("NHATKY_HETHONG", "HanhDong"): "Loại hành động (Thêm, Sửa, Xóa, Duyệt...)",
    ("NHATKY_HETHONG", "DoiTuong"): "Tên bảng hoặc phân hệ bị tác động",
    ("NHATKY_HETHONG", "MaDoiTuong"): "Mã định danh bản ghi bị tác động",
    ("NHATKY_HETHONG", "ChiTiet"): "Mô tả chi tiết nội dung thay đổi",
    ("PHIEUPHANCONG", "MaPhieu"): "Mã phiếu phân công tự tăng (IDENTITY)",
    ("PHIEUPHANCONG", "MaHK"): "Mã học kỳ của phiếu",
    ("PHIEUPHANCONG", "MaBM"): "Mã bộ môn nhận phiếu",
    ("PHIEUPHANCONG", "TrangThai"): "Trạng thái phiếu (Chờ duyệt / Cần chỉnh sửa / Đã duyệt)",
    ("PHIEUPHANCONG", "HanNop"): "Hạn bộ môn nộp lại phiếu phân công",
    ("PHIEUPHANCONG", "GhiChu"): "Ghi chú chỉ đạo của Khoa hoặc phản hồi",
    ("PHIEUPHANCONG", "NgayTao"): "Thời điểm khởi tạo phiếu",
    ("CHITIET_PHIEUPHANCONG", "MaCT"): "Mã chi tiết phiếu tự tăng (IDENTITY)",
    ("CHITIET_PHIEUPHANCONG", "MaPhieu"): "Mã phiếu phân công cha",
    ("CHITIET_PHIEUPHANCONG", "MaMH"): "Mã môn học cần phân công",
    ("CHITIET_PHIEUPHANCONG", "SoTietMon"): "Tổng số tiết của môn học trên phiếu",
    ("CHITIET_PHIEUPHANCONG", "MaGV"): "Mã giáo viên được bộ môn đề xuất",
    ("CHITIET_PHIEUPHANCONG", "VaiTro"): "Vai trò giảng dạy (Giảng chính / Trợ giảng)",
    ("CHITIET_PHIEUPHANCONG", "SoTietPhanCong"): "Số tiết giao cho giáo viên",
    ("CHITIET_PHIEUPHANCONG", "GhiChu"): "Ghi chú chi tiết dòng phân công"
}

def build_chapter1(doc, master):
    doc.add_heading("CHƯƠNG 1. XÂY DỰNG CƠ SỞ DỮ LIỆU", level=1)

    # 1.1
    doc.add_heading("1.1. Mục đích và yêu cầu", level=2)
    add_p(doc, "Đề tài \"Quản lý phân công giảng dạy cho giáo viên\" hướng tới việc xây dựng một cơ sở dữ liệu quan hệ chuẩn hóa trên Microsoft SQL Server kết hợp với ứng dụng Windows Forms C# (.NET 10) phục vụ công tác tổ chức đào tạo tại Học viện Kỹ thuật Quân sự. Hệ thống giải quyết bài toán điều phối giảng viên cho các lớp học phần theo từng học kỳ, kiểm soát định mức giờ chuẩn, lập lịch giảng dạy và lịch thi không trùng lặp, đồng thời lưu vết toàn bộ thao tác thay đổi dữ liệu.")
    add_p(doc, "Phạm vi dữ liệu và yêu cầu nghiệp vụ cốt lõi của hệ thống gồm:")
    add_bullet(doc, "Quản lý cơ cấu tổ chức đào tạo: ", "Quản lý danh mục Khoa, Bộ môn trực thuộc Khoa, Lớp chuyên ngành theo khóa học và danh mục Phòng học, Học kỳ.")
    add_bullet(doc, "Quản lý hồ sơ giảng viên và tài khoản: ", "Quản lý thông tin cá nhân, học vị, trạng thái công tác, định mức tiết chuẩn của giảng viên; quản lý tài khoản đăng nhập phân theo 4 vai trò thực tế (Admin, Trưởng khoa, Chủ nhiệm bộ môn, Giảng viên) với mật khẩu băm BCrypt.")
    add_bullet(doc, "Quản lý lớp học phần và ghép lớp: ", "Mở lớp học phần theo Môn học và Học kỳ, cho phép ghép một hoặc nhiều Lớp chuyên ngành vào cùng một Lớp học phần qua bảng liên kết LHP_LCN.")
    add_bullet(doc, "Quy trình phiếu phân công và phân công 3 cấp: ", "Hỗ trợ Trưởng khoa tạo phiếu phân công giao về Bộ môn (PHIEUPHANCONG, CHITIET_PHIEUPHANCONG), Chủ nhiệm bộ môn đề xuất giáo viên giảng chính/trợ giảng, Trưởng khoa và Admin xét duyệt hoặc từ chối kèm lý do (PHANCONGGIANGDAY).")
    add_bullet(doc, "Lập lịch giảng dạy và kiểm soát xung đột: ", "Xếp lịch chi tiết theo ngày học, tiết bắt đầu (1–12), tiết kết thúc, phòng học và trạng thái buổi học (Bình thường, Đã học, Nghỉ, Thi), ngăn chặn trùng phòng, trùng lịch trong học kỳ.")
    add_bullet(doc, "Thống kê, đối chiếu định mức và ghi nhật ký: ", "Tổng hợp khối lượng giảng dạy, đối chiếu định mức tiết chuẩn, xuất thời khóa biểu theo mẫu Học viện (Excel/PDF) và ghi nhận lịch sử thao tác vào bảng NHATKY_HETHONG.")

    # 1.2
    doc.add_heading("1.2. Khảo sát và mô tả hệ thống", level=2)
    add_p(doc, "Dựa trên kết quả khảo sát mã nguồn và cơ sở dữ liệu PhanCongGiangDay thực tế, hệ thống phục vụ 4 nhóm vai trò người dùng được kiểm soát chặt chẽ bởi ràng buộc CHECK trên bảng NGUOIDUNG và tầng BLL/Stored Procedure:")
    add_bullet(doc, "Admin (Quản trị đào tạo): ", "Có toàn quyền quản trị danh mục nền tảng, quản lý tài khoản và nhật ký hệ thống, lập lịch giảng dạy toàn Học viện, phân công và phê duyệt phân công giảng dạy.")
    add_bullet(doc, "Trưởng khoa: ", "Quản lý phạm vi các Bộ môn và Lớp học phần thuộc Khoa mình; tạo và gửi Phiếu phân công cho các Bộ môn; duyệt hoặc yêu cầu chỉnh sửa phiếu; duyệt hoặc từ chối đề xuất phân công của Chủ nhiệm bộ môn; theo dõi thống kê cấp Khoa.")
    add_bullet(doc, "Chủ nhiệm bộ môn: ", "Quản lý giảng viên, môn học trong phạm vi Bộ môn; nhận Phiếu phân công từ Khoa, phân công giáo viên và nộp lại Khoa; đề xuất phân công giảng dạy cho lớp học phần; xem thời khóa biểu và thống kê cấp Bộ môn.")
    add_bullet(doc, "Giảng viên: ", "Tra cứu thời khóa biểu cá nhân, danh sách buổi học, đổi mật khẩu cá nhân và sử dụng màn hình Trợ lý AI ở chế độ chỉ đọc (hiện dùng lớp giả lập AiMockFrontendAdapter).")

    add_p(doc, "Về quy trình nghiệp vụ, các luồng xử lý đã được triển khai thực tế trong CSDL và phần mềm gồm:")
    add_bullet(doc, "Quy trình phân công qua Phiếu phân công và Phân công lớp học phần: ", "Đầu học kỳ, Trưởng khoa/Admin tạo Phiếu phân công theo Học kỳ và Bộ môn (trạng thái Chờ duyệt), chọn danh sách môn học cần giảng dạy. Chủ nhiệm bộ môn thực hiện phân công giáo viên, vai trò (Giảng chính/Trợ giảng), số tiết trên từng chi tiết phiếu rồi nộp về Khoa. Trưởng khoa/Admin kiểm tra, có thể chỉnh sửa nội dung hoặc duyệt/trả lại phiếu (Cần chỉnh sửa / Đã duyệt). Ở cấp lớp học phần, đề xuất phân công ghi nhận vào PHANCONGGIANGDAY với NguoiDeXuat, trạng thái Chờ duyệt và được Trưởng khoa/Admin duyệt (ghi nhận NguoiDuyet, NgayDuyet) hoặc từ chối (LyDoTuChoi).")
    add_bullet(doc, "Quy trình lập lịch giảng dạy: ", "Sau khi phân công được duyệt, Admin (hoặc Trưởng khoa trong phạm vi được cấp quyền) xếp các buổi học vào LICHGIANGDAY. Hệ thống có Stored Procedure gợi ý phân công (sp_GoiY_PhanCong) và gợi ý khung lịch/phòng trống (sp_GoiY_LichGiangDay) dựa trên dữ liệu bộ môn, định mức và lịch rảnh. Trigger và ràng buộc duy nhất đảm bảo không trùng phòng, ngày học nằm trong khoảng thời gian học kỳ.")
    add_bullet(doc, "Quy trình quản lý danh mục, thống kê và nhật ký: ", "Hỗ trợ phân trang dữ liệu lớn trực tiếp tại SQL Server (OFFSET/FETCH), nhập dữ liệu hàng loạt từ tệp CSV (ImportDanhMucBLL), xuất báo cáo Excel/in ấn và tự động ghi vết các thao tác quan trọng vào bảng NHATKY_HETHONG qua sp_NhatKy_Ghi.")

    # 1.3
    doc.add_heading("1.3. Phân tích các thực thể và mối quan hệ", level=2)
    add_p(doc, "Hệ thống cơ sở dữ liệu PhanCongGiangDay gồm 15 thực thể nghiệp vụ và quản trị (ngoài bảng hệ thống sysdiagrams do SQL Server Management Studio tạo ra để lưu Diagram). Bảng 1.1 tổng hợp danh sách 15 thực thể, thuộc tính định danh và các thuộc tính mô tả chính.")

    ent_rows = []
    for idx, (tname, desc) in enumerate(TABLE_ORDER, 1):
        cols = master["columns"][tname]
        pks = [c["name"] for c in cols if c["is_pk"]]
        other_cols = [c["name"] for c in cols if not c["is_pk"]]
        ent_rows.append([str(idx), tname, ", ".join(pks), ", ".join(other_cols), desc])
    add_styled_table(doc, ["STT", "Thực thể", "Thuộc tính định danh", "Các thuộc tính khác", "Ý nghĩa nghiệp vụ"], ent_rows, [1.1, 3.5, 2.6, 5.3, 4.0], "1.1", "Danh sách 15 thực thể và thuộc tính định danh trong hệ thống", col_aligns=[WD_ALIGN_PARAGRAPH.CENTER, WD_ALIGN_PARAGRAPH.LEFT, WD_ALIGN_PARAGRAPH.LEFT, WD_ALIGN_PARAGRAPH.LEFT, WD_ALIGN_PARAGRAPH.LEFT])

    add_p(doc, "Các mối quan hệ chính và lực lượng quan hệ giữa các thực thể:")
    rels = [
        "KHOA – BOMON (1–N, bắt buộc phía N): Một Khoa quản lý nhiều Bộ môn; mỗi Bộ môn thuộc đúng một Khoa.",
        "BOMON – GIAOVIEN (1–N, bắt buộc phía N): Một Bộ môn có nhiều Giáo viên; mỗi Giáo viên công tác tại một Bộ môn.",
        "BOMON – MONHOC (1–N, bắt buộc phía N): Một Bộ môn phụ trách chuyên môn nhiều Môn học.",
        "BOMON – LOPCHUYENNGANH (1–N, bắt buộc phía N): Một Bộ môn quản lý nhiều Lớp chuyên ngành.",
        "GIAOVIEN – NGUOIDUNG (1–0..1, tùy chọn phía Giáo viên): Mỗi Giáo viên có tối đa một tài khoản đăng nhập (được bảo đảm bằng filtered unique index UX_NGUOIDUNG_MaGV); tài khoản Admin không gắn giáo viên (MaGV = NULL).",
        "MONHOC – LOPHOCPHAN (1–N, bắt buộc phía N) và HOCKY – LOPHOCPHAN (1–N, bắt buộc phía N): Mỗi Lớp học phần mở cho một Môn học cụ thể trong một Học kỳ xác định.",
        "LOPHOCPHAN – LOPCHUYENNGANH (N–N): Một Lớp học phần có thể ghép nhiều Lớp chuyên ngành và một Lớp chuyên ngành học nhiều Lớp học phần; hiện thực hóa qua bảng kết nối LHP_LCN.",
        "GIAOVIEN – LOPHOCPHAN (N–N): Hiện thực hóa qua thực thể PHANCONGGIANGDAY (MaPC); một Giáo viên dạy nhiều Lớp học phần và một Lớp học phần có thể có Giảng chính, Trợ giảng hoặc thay thế.",
        "NGUOIDUNG – PHANCONGGIANGDAY (1–N, tùy chọn): Liên kết qua hai khóa ngoại NguoiDeXuat và NguoiDuyet để truy vết người đề xuất và người phê duyệt.",
        "PHANCONGGIANGDAY – LICHGIANGDAY (1–N, bắt buộc phía N) và PHONGHOC – LICHGIANGDAY (1–N, bắt buộc phía N): Mỗi buổi học gắn với một phân công và diễn ra tại một phòng học xác định.",
        "HOCKY – PHIEUPHANCONG (1–N) và BOMON – PHIEUPHANCONG (1–N): Mỗi cặp (Học kỳ, Bộ môn) có tối đa một Phiếu phân công (UQ_PHIEUPC_HK_BM).",
        "PHIEUPHANCONG – CHITIET_PHIEUPHANCONG (1–N, xóa tầng CASCADE): Một phiếu gồm nhiều dòng chi tiết môn học, tham chiếu tới MONHOC và GIAOVIEN (tùy chọn trước khi bộ môn điền).",
        "NHATKY_HETHONG: Thực thể ghi vết độc lập, lưu MaND và TenDangNhap theo ngữ cảnh thực thi mà không áp đặt khóa ngoại cưỡng bức nhằm giữ toàn vẹn lịch sử ngay cả khi thay đổi tài khoản."
    ]
    for r in rels:
        add_bullet(doc, "", r)

    # 1.4
    doc.add_heading("1.4. Mô hình liên kết thực thể ERD", level=2)
    add_p(doc, "Cần phân biệt rõ giữa sơ đồ thực thể liên kết ERD ở mức khái niệm (biểu diễn các thực thể nghiệp vụ, thuộc tính định danh, bản số quan hệ 1–1, 1–N, N–N và tính bắt buộc/tùy chọn) với Database Diagram ở mức vật lý (biểu diễn bảng trung gian LHP_LCN, kiểu dữ liệu cụ thể, cột tính toán PERSISTED và 20 ràng buộc khóa ngoại trong SQL Server). Hình 1.1 trình bày sơ đồ ERD mức khái niệm của 15 thực thể trong hệ thống.")
    add_figure(doc, os.path.join(IMG_DIR, "Hinh_1_1_ERD_15Bang.png"), "1.1", "Sơ đồ thực thể liên kết (ERD) mức khái niệm của hệ thống (15 thực thể)")

    # 1.5
    doc.add_heading("1.5. Xây dựng mô hình quan hệ", level=2)
    add_p(doc, "Chuyển đổi từ mô hình ERD sang mô hình quan hệ theo chuẩn thực tế đang triển khai trong CSDL PhanCongGiangDay (ký hiệu khóa chính là thuộc tính đầu tiên hoặc cặp khóa ghép được nêu rõ, khóa ngoại ký hiệu #):")
    schemas = [
        "1. KHOA(MaKhoa, TenKhoa, DienThoai, Email) — Khóa chính: MaKhoa; Khóa ứng viên: TenKhoa.",
        "2. BOMON(MaBM, TenBM, DienThoai, Email, #MaKhoa) — Khóa chính: MaBM.",
        "3. GIAOVIEN(MaGV, HoTen, NgaySinh, GioiTinh, HocVi, Email, SDT, TrangThai, DinhMucTiet, #MaBM) — Khóa chính: MaGV; Khóa ứng viên: Email.",
        "4. NGUOIDUNG(MaND, TenDangNhap, MatKhau, VaiTro, TrangThai, NgayTao, #MaGV) — Khóa chính: MaND; Khóa ứng viên: TenDangNhap; MaGV duy nhất khi khác NULL.",
        "5. MONHOC(MaMH, TenMH, SoTinChi, SoTietLT, SoTietTH, TongSoTiet, #MaBM) — Khóa chính: MaMH.",
        "6. HOCKY(MaHK, TenHK, NamHoc, NgayBatDau, NgayKetThuc) — Khóa chính: MaHK; Khóa ứng viên ghép: (TenHK, NamHoc).",
        "7. PHONGHOC(MaPhong, TenPhong, SucChua, Toa, LoaiPhong) — Khóa chính: MaPhong.",
        "8. LOPCHUYENNGANH(MaLCN, TenLCN, KhoaHoc, SiSo, #MaBM) — Khóa chính: MaLCN; Khóa ứng viên: TenLCN.",
        "9. LOPHOCPHAN(MaLHP, TenLop, SiSoToiDa, TrangThai, #MaMH, #MaHK) — Khóa chính: MaLHP.",
        "10. LHP_LCN(#MaLHP, #MaLCN) — Khóa chính ghép: (MaLHP, MaLCN).",
        "11. PHANCONGGIANGDAY(MaPC, VaiTro, SoTietPhanCong, NgayPhanCong, TrangThai, #MaGV, #MaLHP, #NguoiDeXuat, #NguoiDuyet, NgayDuyet, LyDoTuChoi) — Khóa chính: MaPC; Duy nhất có điều kiện (MaGV, MaLHP) khi TrangThai = N'Đã duyệt'.",
        "12. LICHGIANGDAY(MaLich, NgayHoc, TietBatDau, TietKetThuc, SoTiet, TrangThai, #MaPhong, #MaPC, Thu, Ngay, Thang, Nam) — Khóa chính: MaLich; Khóa ứng viên ghép: (MaPhong, NgayHoc, TietBatDau).",
        "13. NHATKY_HETHONG(MaNK, ThoiGian, MaND, TenDangNhap, HanhDong, DoiTuong, MaDoiTuong, ChiTiet) — Khóa chính: MaNK.",
        "14. PHIEUPHANCONG(MaPhieu, #MaHK, #MaBM, TrangThai, HanNop, GhiChu, NgayTao) — Khóa chính: MaPhieu; Khóa ứng viên ghép: (MaHK, MaBM).",
        "15. CHITIET_PHIEUPHANCONG(MaCT, #MaPhieu, #MaMH, SoTietMon, #MaGV, VaiTro, SoTietPhanCong, GhiChu) — Khóa chính: MaCT."
    ]
    for s in schemas:
        add_bullet(doc, "", s)

    fk_rows = []
    for idx, fk in enumerate(master["fks"], 1):
        fk_rows.append([str(idx), fk["name"], fk["parent_tbl"], fk["parent_col"], f"{fk['ref_tbl']}({fk['ref_col']})", fk["on_del"], fk["on_upd"]])
    add_styled_table(doc, ["STT", "Tên khóa ngoại", "Bảng con", "Cột FK", "Tham chiếu", "ON DELETE", "ON UPDATE"], fk_rows, [1.0, 3.7, 2.9, 2.0, 3.3, 1.8, 1.8], "1.2", "Danh sách 20 ràng buộc khóa ngoại thực tế trong CSDL PhanCongGiangDay", col_aligns=[WD_ALIGN_PARAGRAPH.CENTER, WD_ALIGN_PARAGRAPH.LEFT, WD_ALIGN_PARAGRAPH.LEFT, WD_ALIGN_PARAGRAPH.LEFT, WD_ALIGN_PARAGRAPH.LEFT, WD_ALIGN_PARAGRAPH.CENTER, WD_ALIGN_PARAGRAPH.CENTER])

    # 1.6
    doc.add_heading("1.6. Phân tích phụ thuộc hàm và chuẩn hóa", level=2)
    add_p(doc, "Để kiểm chứng dạng chuẩn của 15 lược đồ quan hệ, nhóm xác định tập phụ thuộc hàm (PTH) dựa trên ngữ nghĩa nghiệp vụ và các ràng buộc duy nhất (PRIMARY KEY, UNIQUE) trong CSDL, không suy diễn chủ quan từ dữ liệu mẫu. Các cột tính toán PERSISTED (TongSoTiet trong MONHOC; SoTiet, Thu, Ngay, Thang, Nam trong LICHGIANGDAY) do SQL Server tự động sinh từ biểu thức trên các thuộc tính cơ sở nên được xem là thuộc tính suy diễn cài đặt ở tầng vật lý nhằm tăng tốc truy vấn, không gây dị thường cập nhật.")
    
    norm_rows = [
        ["1. KHOA", "MaKhoa → TenKhoa, DienThoai, Email; TenKhoa → MaKhoa", "MaKhoa; TenKhoa", "Đạt BCNF", "Mọi thuộc tính nguyên tử (1NF), khóa đơn (2NF), mọi vế trái PTH không tầm thường đều là siêu khóa (3NF, BCNF)."],
        ["2. BOMON", "MaBM → TenBM, DienThoai, Email, MaKhoa", "MaBM", "Đạt BCNF", "Khóa chính đơn MaBM xác định toàn bộ thuộc tính còn lại; MaKhoa là khóa ngoại trỏ tới KHOA."],
        ["3. GIAOVIEN", "MaGV → HoTen..MaBM; Email → MaGV", "MaGV; Email", "Đạt BCNF", "Hai khóa đơn MaGV và Email đều là siêu khóa; HocVi không xác định duy nhất DinhMucTiet (phụ thuộc nhiệm vụ)."],
        ["4. NGUOIDUNG", "MaND → TenDangNhap..MaGV; TenDangNhap → MaND", "MaND; TenDangNhap", "Đạt BCNF", "Các vế trái đều là siêu khóa. (MaGV có filtered unique index khi khác NULL)."],
        ["5. MONHOC", "MaMH → TenMH, SoTinChi, SoTietLT, SoTietTH, MaBM", "MaMH", "Đạt BCNF", "TongSoTiet là cột tính toán PERSISTED = SoTietLT + SoTietTH; không tính là PTH gây dư thừa cập nhật."],
        ["6. HOCKY", "MaHK → TenHK, NamHoc, NgayBatDau, NgayKetThuc; (TenHK, NamHoc) → MaHK", "MaHK; (TenHK, NamHoc)", "Đạt BCNF", "NgayBatDau, NgayKetThuc phụ thuộc đầy đủ vào cả cặp (TenHK, NamHoc), không phụ thuộc bộ phận."],
        ["7. PHONGHOC", "MaPhong → TenPhong, SucChua, Toa, LoaiPhong", "MaPhong", "Đạt BCNF", "Khóa đơn MaPhong là định danh duy nhất; Toa và LoaiPhong không xác định SucChua."],
        ["8. LOPCHUYENNGANH", "MaLCN → TenLCN, KhoaHoc, SiSo, MaBM; TenLCN → MaLCN", "MaLCN; TenLCN", "Đạt BCNF", "Hai khóa đơn đều là siêu khóa; không có PTH bắc cầu giữa KhoaHoc, SiSo, MaBM."],
        ["9. LOPHOCPHAN", "MaLHP → TenLop, SiSoToiDa, TrangThai, MaMH, MaHK", "MaLHP", "Đạt BCNF", "MaMH và MaHK là khóa ngoại, không xác định SiSoToiDa hay TrangThai riêng của từng lớp."],
        ["10. LHP_LCN", "Chỉ có PTH tầm thường (MaLHP, MaLCN) → (MaLHP, MaLCN)", "(MaLHP, MaLCN)", "Đạt BCNF", "Toàn bộ thuộc tính đều nằm trong khóa chính ghép, không có thuộc tính không khóa."],
        ["11. PHANCONGGIANGDAY", "MaPC → VaiTro..LyDoTuChoi", "MaPC", "Đạt 3NF/BCNF (lưu ý nghiệp vụ)", "MaPC là siêu khóa duy nhất. Tuy nhiên có hai điểm cần lưu ý: (1) cặp (MaGV, MaLHP) chỉ duy nhất có điều kiện khi TrangThai = N'Đã duyệt'; (2) nếu có cột NguoiDuyet thì NgayDuyet đi kèm khi đã xử lý, nhưng đều phụ thuộc MaPC nên không vi phạm BCNF."],
        ["12. LICHGIANGDAY", "MaLich → NgayHoc..MaPC; (MaPhong, NgayHoc, TietBatDau) → MaLich", "MaLich; (MaPhong, NgayHoc, TietBatDau)", "Đạt BCNF", "Hai khóa ứng viên đều là siêu khóa; các cột SoTiet, Thu, Ngay, Thang, Nam là cột tính toán PERSISTED."],
        ["13. NHATKY_HETHONG", "MaNK → ThoiGian..ChiTiet", "MaNK", "Đạt 3NF (cân nhắc BCNF/PTH)", "Về mặt ràng buộc bảng, MaNK là khóa chính duy nhất. Tuy nhiên nếu xét ngữ nghĩa ứng dụng thì MaND → TenDangNhap (cùng một tài khoản luôn ứng với một TenDangNhap tại thời điểm ghi). Vì bảng lưu cả MaND và TenDangNhap để giữ nguyên vết lịch sử ngay cả khi đổi tên đăng nhập, đây là thiết kế phi chuẩn có chủ đích (denormalized audit log) nhằm bảo toàn chứng cứ lịch sử."],
        ["14. PHIEUPHANCONG", "MaPhieu → MaHK, MaBM, TrangThai, HanNop, GhiChu, NgayTao; (MaHK, MaBM) → MaPhieu", "MaPhieu; (MaHK, MaBM)", "Đạt BCNF", "Cả hai khóa ứng viên đều là siêu khóa; TrangThai, HanNop phụ thuộc đầy đủ vào (MaHK, MaBM)."],
        ["15. CHITIET_PHIEUPHANCONG", "MaCT → MaPhieu, MaMH, SoTietMon, MaGV, VaiTro, SoTietPhanCong, GhiChu", "MaCT", "Chưa đạt BCNF hoàn toàn (cần lưu ý)", "Trong phạm vi phiếu có thể tồn tại PTH nghiệp vụ (MaPhieu, MaMH) → SoTietMon (một môn trên cùng một phiếu có cùng SoTietMon) và trong phạm vi hệ thống MaMH → TongSoTiet. Việc lưu SoTietMon tại bảng chi tiết nhằm chốt số tiết môn học tại thời điểm giao phiếu (snapshot), tránh bị ảnh hưởng nếu danh mục MONHOC thay đổi về sau. Nếu tách theo lý thuyết thuần túy có thể đưa SoTietMon về MONHOC hoặc bảng PHIEU_MONHOC."]
    ]
    add_styled_table(doc, ["Lược đồ", "Tập phụ thuộc hàm có căn cứ", "Khóa ứng viên", "Kết luận", "Lập luận chứng minh & lưu ý thực tế"], norm_rows, [2.8, 4.1, 2.5, 2.3, 4.8], "1.3", "Tổng hợp phân tích phụ thuộc hàm và kiểm tra dạng chuẩn của 15 lược đồ")

    add_p(doc, "Kết luận chuẩn hóa: 13/15 bảng đạt chuẩn BCNF chặt chẽ; 02 bảng có thiết kế phi chuẩn có chủ đích để phục vụ nghiệp vụ thực tế là NHATKY_HETHONG (lưu kèm MaND và TenDangNhap để bảo toàn vết lịch sử) và CHITIET_PHIEUPHANCONG (lưu snapshot SoTietMon tại thời điểm lập phiếu). Hình 1.2 minh họa mô hình dữ liệu quan hệ hoàn chỉnh của hệ thống gồm 15 bảng.")
    add_figure(doc, os.path.join(IMG_DIR, "Hinh_1_2_MoHinhQuanHe_15Bang.png"), "1.2", "Mô hình dữ liệu quan hệ thực tế của hệ thống PhanCongGiangDay (15 bảng)")

    # 1.7
    doc.add_heading("1.7. Đặc tả chi tiết các bảng dữ liệu", level=2)
    add_p(doc, "Thông số các trường dữ liệu dưới đây được trích xuất trực tiếp từ các bảng hệ thống sys.tables, sys.columns, sys.types, sys.key_constraints, sys.foreign_keys, sys.check_constraints và sys.default_constraints của CSDL PhanCongGiangDay.")

    for idx, (tname, desc) in enumerate(TABLE_ORDER, 1):
        doc.add_heading(f"1.7.{idx}. Bảng {tname}", level=3)
        add_p(doc, f"Vai trò: {desc}. Số bản ghi thực tế tại thời điểm kiểm tra: {master['tables'][tname].get('rows_actual', 0)} dòng.")
        cols = master["columns"][tname]
        fks_by_col = {f["parent_col"]: f for f in master["fks"] if f["parent_tbl"] == tname}
        chks_t = [c for c in master["checks"] if c["tbl"] == tname]
        spec_rows = []
        for c_idx, c in enumerate(cols, 1):
            cname = c["name"]
            dtype_str = c["dtype"].upper()
            if c["dtype"] in ("varchar", "nvarchar", "char", "nchar"):
                len_v = "MAX" if str(c["len"]) == "-1" else str(c["len"])
                dtype_str = f"{dtype_str}({len_v})"
            null_str = "Có" if c["nullable"] else "Không"
            key_parts = []
            if c["is_pk"]: key_parts.append("PK")
            if cname in fks_by_col: key_parts.append("FK")
            key_str = ", ".join(key_parts) if key_parts else "—"
            
            rb_parts = []
            if c["identity"]: rb_parts.append("IDENTITY(1,1)")
            if c["computed"]: rb_parts.append(f"COMPUTED PERSISTED {c['comp_def']}")
            if c["def_val"]: rb_parts.append(f"DEFAULT {c['def_val']}")
            if cname in fks_by_col:
                fk = fks_by_col[cname]
                rb_parts.append(f"FK → {fk['ref_tbl']}({fk['ref_col']})")
            for chk in chks_t:
                if cname.lower() in chk["def"].lower():
                    rb_parts.append(f"CHECK {chk['def']}")
            rb_str = "; ".join(rb_parts) if rb_parts else "—"
            meaning = COL_MEANINGS.get((tname, cname), "Thuộc tính nghiệp vụ")
            spec_rows.append([str(c_idx), cname, dtype_str, null_str, key_str, rb_str, meaning])
        add_styled_table(
            doc,
            ["STT", "Tên trường", "Kiểu dữ liệu", "NULL", "Khóa", "Ràng buộc", "Ý nghĩa"],
            spec_rows,
            [1.0, 2.8, 2.6, 1.3, 1.3, 4.0, 3.5],
            f"1.{3 + idx}",
            f"Đặc tả cấu trúc bảng dbo.{tname}",
            col_aligns=[WD_ALIGN_PARAGRAPH.CENTER, WD_ALIGN_PARAGRAPH.LEFT, WD_ALIGN_PARAGRAPH.LEFT, WD_ALIGN_PARAGRAPH.CENTER, WD_ALIGN_PARAGRAPH.CENTER, WD_ALIGN_PARAGRAPH.LEFT, WD_ALIGN_PARAGRAPH.LEFT]
        )

    # 1.8
    doc.add_heading("1.8. Ràng buộc toàn vẹn", level=2)
    add_p(doc, "Hệ thống áp dụng cơ chế kiểm soát toàn vẹn đa tầng, phân tách rõ ràng giữa kiểm tra sơ bộ trên giao diện/BLL và chốt chặn bắt buộc tại tầng CSDL SQL Server:")
    rb_rows = [
        ["Toàn vẹn thực thể", "Mỗi bản ghi ở 15 bảng đều có khóa chính duy nhất và NOT NULL; 4 bảng dùng IDENTITY(1,1).", "PRIMARY KEY (15 bảng), IDENTITY(1,1)"],
        ["Toàn vẹn tham chiếu", "Đảm bảo mọi mã ngoại tồn tại ở bảng cha; hỗ trợ CASCADE hợp lý trên LHP_LCN, CHITIET_PHIEUPHANCONG, LICHGIANGDAY.", "FOREIGN KEY (20 ràng buộc)"],
        ["Toàn vẹn miền giá trị", "Kiểm soát số tiết > 0, tiết 1..12, ngày kết thúc > ngày bắt đầu, định dạng năm học yyyy-yyyy, email chứa @, giá trị trạng thái/vai trò hợp lệ.", "CHECK (31 ràng buộc), DEFAULT (11 ràng buộc)"],
        ["Toàn vẹn tính duy nhất", "Không trùng tên khoa, tên lớp chuyên ngành, email giáo viên, tên đăng nhập, cặp (MaHK, MaBM) trên phiếu, phòng-ngày-tiết.", "UNIQUE (8 constraint), Filtered UNIQUE INDEX (2 index)"],
        ["Ràng buộc liên bảng & nghiệp vụ", "Chống trùng phòng/lịch học, ngày học phải nằm trong học kỳ, lớp ghép cùng khoa, chống trùng phân công đã duyệt, giữ tối thiểu 1 Admin hoạt động, không thu hẹp ngày học kỳ khi đã có lịch.", "8 TRIGGER AFTER trên CSDL + kiểm tra nghiệp vụ trong 83 Stored Procedure"],
        ["Phân quyền & kiểm tra đầu vào", "Ẩn/hiện nút chức năng theo Phien.VaiTro trên GUI; kiểm tra quyền và độ dài chuỗi ở BLL; kiểm tra @MaND thực sự ở tầng Stored Procedure (mã lỗi 51001).", "GUI (ẩn/hiện), BLL (ArgumentException / UnauthorizedAccessException), Stored Procedure (THROW 51001..51999)"]
    ]
    add_styled_table(doc, ["Nhóm ràng buộc", "Nội dung kiểm soát thực tế", "Nơi cài đặt cụ thể"], rb_rows, [3.3, 8.0, 5.2], "1.19", "Phân loại và vị trí cài đặt các ràng buộc toàn vẹn")
