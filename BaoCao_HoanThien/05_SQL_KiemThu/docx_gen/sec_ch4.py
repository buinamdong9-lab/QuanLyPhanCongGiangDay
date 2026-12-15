import os
from docx.enum.text import WD_ALIGN_PARAGRAPH
from .doc_helpers import add_p, add_bullet, add_styled_table, add_figure

IMG_DIR = r"D:\QuanLiPhanCongGD\QuanLyPhanCongGiangDay\BaoCao_HoanThien\06_HinhAnh"

def _sp_label(master, sp_name):
    code = master["id_map"].get(sp_name, "?")
    return f"{code}\ndbo.{sp_name}"

SCREENS = [
    ("Form1", "Form", "Đăng nhập hệ thống", "UI_01_Form1_DangNhap.png",
     "Xác thực tài khoản người dùng bằng BCrypt, khởi tạo Phien(MaND, TenDangNhap, VaiTro) và mở FrmMain.",
     "Tất cả 4 vai trò.",
     "Nhập tên đăng nhập/mật khẩu → Form1 gọi NguoiDungBLL.DangNhapAsync → NguoiDungDAL.LayTaiKhoanDangNhapAsync → sp_DangNhap_LayTaiKhoan.",
     "NGUOIDUNG (SELECT)",
     [("Đăng nhập", "sp_DangNhap_LayTaiKhoan", "Lấy thông tin tài khoản và hash mật khẩu BCrypt theo tên đăng nhập.")],
     "Không", "Không"),

    ("FrmMain", "Form", "Cửa sổ điều hướng chính", None,
     "Khung giao diện chính chứa thanh điều hướng Sidebar theo vai trò và vùng hiển thị UserControl.",
     "Tất cả 4 vai trò (ẩn/hiện nút theo Phien.VaiTro; btnDashboard.Visible = false).",
     "Nhận Phien, gọi các hàm CoQuyen(...) ở BLL để bật/tắt menu. Không gọi trực tiếp DAL/SP.",
     "Không trực tiếp", [], "Không", "Không"),

    ("FrmDoiMatKhau", "Form", "Đổi mật khẩu cá nhân", "UI_02_FrmDoiMatKhau.png",
     "Cho phép người dùng đang đăng nhập tự đổi mật khẩu cá nhân.",
     "Tất cả 4 vai trò.",
     "Kiểm tra độ dài (6–100 ký tự) → xác thực mật khẩu cũ qua BCrypt.Verify → cập nhật hash mới và ghi nhật ký.",
     "NGUOIDUNG (SELECT, UPDATE), NHATKY_HETHONG (INSERT)",
     [("Kiểm tra MK cũ", "sp_NguoiDung_LayHashCaNhan", "Lấy hash BCrypt hiện tại của tài khoản."),
      ("Lưu mật khẩu mới", "sp_NguoiDung_DoiMatKhau", "Cập nhật MatKhau mới và ghi NHATKY_HETHONG.")],
     "Không", "Không"),

    ("UcThoiKhoaBieu", "UserControl", "Thời khóa biểu tuần & Danh sách buổi học", "UI_03_UcThoiKhoaBieu_LuoiTuan.png",
     "Hiển thị TKB dạng lưới tuần 12 tiết × 7 ngày hoặc danh sách buổi học; lọc đa chiều, xuất Excel/In và mẫu Học viện.",
     "Tất cả 4 vai trò (lọc phạm vi theo @MaND).",
     "Tải bộ lọc qua LichBLL → sp_ThoiKhoaBieu_ChonDuLieu; tải lưới tuần qua sp_ThoiKhoaBieu_LayTuan; xuất mẫu HV qua MauTkbBLL → sp_ThoiKhoaBieu_MauHocVien.",
     "LICHGIANGDAY, PHANCONGGIANGDAY, LOPHOCPHAN, MONHOC, GIAOVIEN, PHONGHOC, LHP_LCN, LOPCHUYENNGANH",
     [("Tải bộ lọc", "sp_ThoiKhoaBieu_ChonDuLieu", "Nạp danh sách học kỳ, khoa, GV, phòng, lớp HP, lớp CN."),
      ("Xem TKB tuần", "sp_ThoiKhoaBieu_LayTuan", "Lấy danh sách buổi học theo tuần và bộ lọc."),
      ("Xuất mẫu Học viện", "sp_ThoiKhoaBieu_MauHocVien", "Xuất dữ liệu TKB theo mẫu Học viện (XuatMauTkbHocVien).")],
     "Không", "Không"),

    ("FrmChiTietBuoiHoc", "Form", "Chi tiết buổi học trong khung tiết", None,
     "Hộp thoại con hiển thị chi tiết các buổi học trong một ô (ngày, tiết) chọn từ lưới Thời khóa biểu.",
     "Tất cả 4 vai trò (mở từ UcThoiKhoaBieu).",
     "Nhận List<BuoiThoiKhoaBieu> từ UcThoiKhoaBieu và lọc cục bộ trên bộ nhớ (LINQ), không gọi SQL.",
     "Không phát sinh truy vấn mới", [], "Không", "Không"),

    ("UcKhoa", "UserControl", "Quản lý danh mục Khoa", "UI_05_UcKhoa.png",
     "Quản lý thông tin các Khoa trực thuộc Học viện (tìm kiếm, phân trang, thêm, sửa, xóa).",
     "Admin.",
     "KhoaBLL → KhoaDAL gọi các thủ tục phân trang và CRUD kèm ghi nhật ký.",
     "KHOA, NHATKY_HETHONG",
     [("Tải / Tìm kiếm / Phân trang", "sp_Khoa_LayTrang", "Trả về tổng số dòng và danh sách Khoa theo trang."),
      ("Thêm mới", "sp_Khoa_Them", "Thêm Khoa mới và ghi nhật ký."),
      ("Cập nhật", "sp_Khoa_Sua", "Cập nhật thông tin Khoa (kiểm tra tranh chấp đồng thời)."),
      ("Xóa", "sp_Khoa_Xoa", "Xóa Khoa nếu không bị BOMON tham chiếu.")],
     "Không", "Không"),

    ("UcBoMon", "UserControl", "Quản lý danh mục Bộ môn", "UI_06_UcBoMon.png",
     "Quản lý các Bộ môn trực thuộc Khoa.",
     "Admin, Trưởng khoa (trong Khoa mình).",
     "BoMonBLL → BoMonDAL gọi sp_BoMon_ChonKhoa, LayTrang, Them, Sua, Xoa.",
     "BOMON, KHOA, NHATKY_HETHONG",
     [("Nạp danh sách Khoa", "sp_BoMon_ChonKhoa", "Nạp ComboBox Khoa theo phạm vi quyền."),
      ("Tải / Tìm kiếm", "sp_BoMon_LayTrang", "Lấy danh sách Bộ môn phân trang."),
      ("Thêm / Sửa / Xóa", "sp_BoMon_Them", "Thêm Bộ môn mới (tương tự sp_BoMon_Sua, sp_BoMon_Xoa)."),
      ("Sửa Bộ môn", "sp_BoMon_Sua", "Cập nhật Bộ môn và ghi nhật ký."),
      ("Xóa Bộ môn", "sp_BoMon_Xoa", "Xóa Bộ môn nếu chưa có dữ liệu tham chiếu.")],
     "Không", "Không"),

    ("UcMonHoc", "UserControl", "Quản lý danh mục Môn học", "UI_07_UcMonHoc.png",
     "Quản lý danh mục môn học (tín chỉ, tiết LT, tiết TH, TongSoTiet) theo Bộ môn.",
     "Admin, Trưởng khoa, Chủ nhiệm bộ môn.",
     "MonHocBLL → MonHocDAL gọi sp_MonHoc_ChonBoMon, LayTrang, Them, Sua, Xoa.",
     "MONHOC, BOMON, NHATKY_HETHONG",
     [("Nạp Bộ môn", "sp_MonHoc_ChonBoMon", "Nạp ComboBox Bộ môn theo quyền."),
      ("Tải / Tìm kiếm", "sp_MonHoc_LayTrang", "Lấy danh sách Môn học phân trang."),
      ("Thêm Môn học", "sp_MonHoc_Them", "Thêm Môn học mới."),
      ("Sửa Môn học", "sp_MonHoc_Sua", "Cập nhật Môn học."),
      ("Xóa Môn học", "sp_MonHoc_Xoa", "Xóa Môn học.")],
     "Không", "Không"),

    ("UcGiaoVien", "UserControl", "Quản lý hồ sơ Giáo viên", "UI_08_UcGiaoVien.png",
     "Quản lý hồ sơ giảng viên, học vị, định mức tiết chuẩn và trạng thái công tác.",
     "Admin, Trưởng khoa, Chủ nhiệm bộ môn.",
     "GiaoVienBLL → GiaoVienDAL gọi sp_GiaoVien_LayTrang, Them, Sua, Xoa.",
     "GIAOVIEN, BOMON, NHATKY_HETHONG",
     [("Tải / Tìm kiếm / Lọc", "sp_GiaoVien_LayTrang", "Lọc giảng viên theo bộ môn, trạng thái và phân trang."),
      ("Thêm Giáo viên", "sp_GiaoVien_Them", "Thêm hồ sơ giảng viên mới."),
      ("Sửa Giáo viên", "sp_GiaoVien_Sua", "Cập nhật hồ sơ và định mức tiết."),
      ("Xóa Giáo viên", "sp_GiaoVien_Xoa", "Xóa hồ sơ giảng viên.")],
     "Không", "Không"),

    ("UcHocKy", "UserControl", "Quản lý danh mục Học kỳ", "UI_09_UcHocKy.png",
     "Quản lý học kỳ, năm học và khoảng thời gian bắt đầu/kết thúc.",
     "Admin.",
     "HocKyBLL → HocKyDAL gọi sp_HocKy_LayTrang, Them, Sua, Xoa. Thao tác sửa ngày kích hoạt TRG-001.",
     "HOCKY, NHATKY_HETHONG",
     [("Tải / Tìm kiếm", "sp_HocKy_LayTrang", "Lấy danh sách Học kỳ phân trang."),
      ("Thêm Học kỳ", "sp_HocKy_Them", "Thêm Học kỳ mới."),
      ("Sửa Học kỳ", "sp_HocKy_Sua", "Cập nhật Học kỳ (SQL Server tự kích hoạt TRG-001 trg_HocKy_DoiNgayCoLich)."),
      ("Xóa Học kỳ", "sp_HocKy_Xoa", "Xóa Học kỳ.")],
     "Không", "TRG-001 (trg_HocKy_DoiNgayCoLich)"),

    ("UcPhongHoc", "UserControl", "Quản lý danh mục Phòng học", "UI_10_UcPhongHoc.png",
     "Quản lý phòng học, giảng đường, sức chứa, tòa nhà và loại phòng.",
     "Admin.",
     "PhongHocBLL → PhongHocDAL gọi sp_PhongHoc_ChonLoai, LayTrang, Them, Sua, Xoa.",
     "PHONGHOC, NHATKY_HETHONG",
     [("Nạp loại phòng", "sp_PhongHoc_ChonLoai", "Nạp danh sách loại phòng."),
      ("Tải / Tìm kiếm", "sp_PhongHoc_LayTrang", "Lấy danh sách Phòng học phân trang."),
      ("Thêm Phòng học", "sp_PhongHoc_Them", "Thêm Phòng học mới."),
      ("Sửa Phòng học", "sp_PhongHoc_Sua", "Cập nhật Phòng học."),
      ("Xóa Phòng học", "sp_PhongHoc_Xoa", "Xóa Phòng học.")],
     "Không", "Không"),

    ("UcLopChuyenNganh", "UserControl", "Quản lý Lớp chuyên ngành", "UI_11_UcLopChuyenNganh.png",
     "Quản lý lớp chuyên ngành theo khóa học, sĩ số và bộ môn chủ quản.",
     "Admin.",
     "LopChuyenNganhBLL → LopChuyenNganhDAL gọi sp_LopChuyenNganh_LayTrang, Them, Sua, Xoa. Sửa MaBM kích hoạt TRG-002.",
     "LOPCHUYENNGANH, BOMON, NHATKY_HETHONG",
     [("Tải / Tìm kiếm", "sp_LopChuyenNganh_LayTrang", "Lấy danh sách Lớp chuyên ngành phân trang."),
      ("Thêm Lớp CN", "sp_LopChuyenNganh_Them", "Thêm Lớp chuyên ngành mới."),
      ("Sửa Lớp CN", "sp_LopChuyenNganh_Sua", "Cập nhật Lớp CN (kích hoạt TRG-002 trg_LCN_DoiKhoaKhiDaGhep)."),
      ("Xóa Lớp CN", "sp_LopChuyenNganh_Xoa", "Xóa Lớp chuyên ngành.")],
     "Không", "TRG-002 (trg_LCN_DoiKhoaKhiDaGhep)"),

    ("UcLopHocPhan", "UserControl", "Quản lý Lớp học phần & Ghép lớp", "UI_12_UcLopHocPhan.png",
     "Mở lớp học phần theo môn học, học kỳ và ghép nhiều lớp chuyên ngành qua LHP_LCN.",
     "Admin.",
     "LopHocPhanBLL → LopHocPhanDAL gọi sp_LopHocPhan_ChonDuLieu, LayTrang, LayTheoMa, Them, Sua, Xoa. Kích hoạt TRG-003 và TRG-006.",
     "LOPHOCPHAN, LHP_LCN, LOPCHUYENNGANH, MONHOC, HOCKY, NHATKY_HETHONG",
     [("Nạp dữ liệu chọn", "sp_LopHocPhan_ChonDuLieu", "Nạp học kỳ, bộ môn, môn học, lớp chuyên ngành."),
      ("Tải / Tìm kiếm", "sp_LopHocPhan_LayTrang", "Lấy danh sách Lớp học phần phân trang."),
      ("Xem chi tiết ghép", "sp_LopHocPhan_LayTheoMa", "Lấy danh sách lớp chuyên ngành đang ghép."),
      ("Thêm Lớp HP", "sp_LopHocPhan_Them", "Tạo Lớp HP và ghép lớp (kích hoạt TRG-003 trg_LHP_LCN_CungKhoa)."),
      ("Sửa Lớp HP", "sp_LopHocPhan_Sua", "Cập nhật Lớp HP (kích hoạt TRG-003, TRG-006)."),
      ("Xóa Lớp HP", "sp_LopHocPhan_Xoa", "Xóa Lớp học phần.")],
     "Không", "TRG-003, TRG-006"),

    ("UcPhanCongGiangDay", "UserControl", "Phân công giảng dạy (2 tầng & Chế độ Bộ môn)", "UI_13_UcPhanCongGiangDay.png",
     "Quản lý phân công lớp học phần (đề xuất, điều chỉnh, duyệt, từ chối, hủy) và chế độ phân công trên phiếu Bộ môn.",
     "Admin và Chủ nhiệm bộ môn.",
     "PhanCongBLL → PhanCongDAL và PhieuPhanCongBLL → PhieuPhanCongDAL; gọi gián tiếp FN-003 (fn_TienDoLopHocPhan) và kích hoạt TRG-008.",
     "PHANCONGGIANGDAY, PHIEUPHANCONG, CHITIET_PHIEUPHANCONG, LOPHOCPHAN, GIAOVIEN, MONHOC, NHATKY_HETHONG",
     [("Nạp bộ lọc", "sp_PhanCong_ChonDuLieu", "Nạp danh sách học kỳ, khoa, bộ môn."),
      ("Tải danh sách lớp", "sp_PhanCong_LayTrang", "Lấy danh sách Lớp HP kèm tiến độ phân công."),
      ("Xem chi tiết phân công", "sp_PhanCong_LayTheoLop", "Lấy phân công của lớp (gọi gián tiếp FN-003 fn_TienDoLopHocPhan)."),
      ("Duyệt phân công", "sp_PhanCong_Duyet", "Duyệt phân công (kích hoạt TRG-008 trg_PhanCong_ChongTrungDuyet)."),
      ("Từ chối / Hủy PC", "sp_PhanCong_TuChoi", "Từ chối kèm lý do (hoặc sp_PhanCong_Huy).")],
     "FN-003 (fn_TienDoLopHocPhan) gián tiếp", "TRG-008 (trg_PhanCong_ChongTrungDuyet)"),

    ("FrmPhanCongGiaoVien", "Form", "Hộp thoại chọn/đề xuất giáo viên phân công", None,
     "Tìm kiếm, lọc giáo viên, gợi ý giáo viên phù hợp và lưu phân công cho lớp học phần.",
     "Admin, Chủ nhiệm bộ môn (mở từ UcPhanCongGiangDay).",
     "Gọi sp_PhanCong_LayGiaoVien, sp_GoiY_PhanCong (GoiYDaoTaoBLL), sp_PhanCongGiangDay hoặc sp_CapNhatPhanCong.",
     "GIAOVIEN, PHANCONGGIANGDAY, LOPHOCPHAN, MONHOC, BOMON, NHATKY_HETHONG",
     [("Tải danh sách GV", "sp_PhanCong_LayGiaoVien", "Lấy danh sách GV kèm định mức và số tiết hiện tại."),
      ("Gợi ý GV phù hợp", "sp_GoiY_PhanCong", "Xếp hạng GV cùng bộ môn/khoa còn định mức."),
      ("Giao phân công mới", "sp_PhanCongGiangDay", "Thêm phân công (kích hoạt TRG-008 nếu duyệt ngay)."),
      ("Điều chỉnh phân công", "sp_CapNhatPhanCong", "Cập nhật GV, vai trò hoặc số tiết phân công.")],
     "Không", "TRG-008"),

    ("FrmBoMonPhanCongPhieu", "Form", "Hộp thoại Bộ môn phân công GV trên Phiếu", None,
     "Hộp thoại tách chuẩn Designer để Chủ nhiệm bộ môn chọn giảng viên, vai trò, số tiết cho môn học trên phiếu.",
     "Chủ nhiệm bộ môn (mở từ UcPhanCongGiangDay).",
     "Nhận ChiTietPhieuPc và danh sách GiaoVienPhieuItem, trả kết quả về UcPhanCongGiangDay gọi sp_PhieuPhanCong_BoMonPhanCong.",
     "CHITIET_PHIEUPHANCONG (gián tiếp qua UcPhanCongGiangDay)", [], "Không", "Không"),

    ("UcPhieuPhanCong", "UserControl", "Quản lý Phiếu phân công 3 cấp", "UI_14_UcPhieuPhanCong.png",
     "Thực hiện giao phiếu phân công từ Khoa về Bộ môn, Bộ môn phân công và nộp lại Khoa duyệt/yêu cầu chỉnh sửa.",
     "Admin, Trưởng khoa (quản lý trên FrmMain); Chủ nhiệm bộ môn (qua chế độ Bộ môn).",
     "PhieuPhanCongBLL → PhieuPhanCongDAL gọi trọn bộ 8 thủ tục sp_PhieuPhanCong_*.",
     "PHIEUPHANCONG, CHITIET_PHIEUPHANCONG, HOCKY, BOMON, MONHOC, GIAOVIEN, NHATKY_HETHONG",
     [("Nạp dữ liệu chọn", "sp_PhieuPhanCong_ChonDuLieu", "Nạp học kỳ, khoa, bộ môn, môn học, giáo viên."),
      ("Tải danh sách phiếu", "sp_PhieuPhanCong_LayDanhSach", "Lấy danh sách phiếu theo bộ lọc."),
      ("Xem chi tiết phiếu", "sp_PhieuPhanCong_LayChiTiet", "Lấy danh sách môn và GV trên phiếu."),
      ("Tạo & gửi phiếu", "sp_PhieuPhanCong_TaoVaGuiBoMon", "Khoa khởi tạo phiếu gửi về Bộ môn."),
      ("Bộ môn phân công / Nộp", "sp_PhieuPhanCong_BoMonPhanCong", "Cập nhật GV trên phiếu (và sp_PhieuPhanCong_BoMonNopKhoa)."),
      ("Khoa duyệt / Sửa phiếu", "sp_PhieuPhanCong_KhoaXuLy", "Khoa duyệt/trả lại phiếu (và sp_PhieuPhanCong_SuaNoiDungKhoa).")],
     "Không", "Không"),

    ("FrmTaoPhieuKhoa", "Form", "Hộp thoại tạo / sửa Phiếu phân công Khoa", None,
     "Cho phép Trưởng khoa/Admin chọn học kỳ, bộ môn, hạn nộp và danh sách môn học đưa vào phiếu.",
     "Admin, Trưởng khoa (mở từ UcPhieuPhanCong).",
     "Nhận DuLieuPhieuPhanCong từ UcPhieuPhanCong và trả danh sách môn đã chọn về màn hình cha.",
     "Không gọi trực tiếp (trả về UcPhieuPhanCong)", [], "Không", "Không"),

    ("FrmNhapNoiDung", "Form", "Hộp thoại nhập ghi chú / lý do", None,
     "Hộp thoại dùng chung nhập ghi chú nộp phiếu hoặc lý do trả lại/từ chối.",
     "Admin, Trưởng khoa, Chủ nhiệm bộ môn.",
     "Nhập chuỗi văn bản và trả về DialogResult.OK cho UcPhieuPhanCong / UcPhanCongGiangDay.",
     "Không gọi trực tiếp", [], "Không", "Không"),

    ("UcLichGiangDay", "UserControl", "Lập lịch giảng dạy chi tiết", "UI_15_UcLichGiangDay.png",
     "Quản lý buổi học và lịch thi theo phân công đã duyệt; lọc theo tuần, phòng, trạng thái; thêm/sửa/hủy buổi.",
     "Admin, Trưởng khoa.",
     "LichBLL → LichDAL gọi sp_Lich_ChonDuLieu, LayTrang, LayTheoMa, ThemLichGiangDay, Sua, Huy. Kích hoạt TRG-004 và TRG-005.",
     "LICHGIANGDAY, PHANCONGGIANGDAY, PHONGHOC, LOPHOCPHAN, MONHOC, GIAOVIEN, NHATKY_HETHONG",
     [("Nạp dữ liệu lọc", "sp_Lich_ChonDuLieu", "Nạp học kỳ, phòng học, lớp HP, phân công."),
      ("Tải danh sách lịch", "sp_Lich_LayTrang", "Lấy danh sách buổi học phân trang."),
      ("Lấy chi tiết buổi học", "sp_Lich_LayTheoMa", "Đọc thông tin buổi học khi sửa."),
      ("Hủy / Đổi trạng thái", "sp_Lich_Huy", "Chuyển trạng thái buổi học sang Nghỉ và ghi nhật ký.")],
     "Không", "TRG-004 (trg_Lich_KiemTraTrungPhong), TRG-005 (trg_Lich_NgayTrongHocKy)"),

    ("FrmThemLichGiangDay", "Form", "Hộp thoại Thêm / Sửa buổi học & Gợi ý phòng", None,
     "Nhập thông tin buổi học kèm gợi ý phòng học/tiết trống.",
     "Admin, Trưởng khoa (mở từ UcLichGiangDay).",
     "Gọi sp_GoiY_LichGiangDay khi bấm Gợi ý; gọi sp_ThemLichGiangDay hoặc sp_Lich_Sua khi Lưu.",
     "LICHGIANGDAY, PHONGHOC, PHANCONGGIANGDAY, HOCKY, NHATKY_HETHONG",
     [("Gợi ý phòng/tiết trống", "sp_GoiY_LichGiangDay", "Tìm phòng đủ sức chứa và khung tiết trống."),
      ("Thêm buổi học", "sp_ThemLichGiangDay", "Thêm buổi học (kích hoạt TRG-004, TRG-005)."),
      ("Cập nhật buổi học", "sp_Lich_Sua", "Cập nhật buổi học (kích hoạt TRG-004, TRG-005).")],
     "Không", "TRG-004, TRG-005"),

    ("UcThongKe", "UserControl", "Thống kê & Báo cáo tổng hợp", "UI_16_UcThongKe.png",
     "Cung cấp 6 báo cáo thống kê phân trang, biểu đồ trực quan, xuất Excel/In và phân tích AI.",
     "Admin, Trưởng khoa, Chủ nhiệm bộ môn.",
     "ThongKeBLL → ThongKeDAL gọi 6 SP thống kê/báo cáo; sử dụng gián tiếp FN-001, FN-002 và 3 View VW-001..003.",
     "GIAOVIEN, PHANCONGGIANGDAY, LOPHOCPHAN, LICHGIANGDAY, PHONGHOC, MONHOC, BOMON, KHOA",
     [("Nạp bộ lọc thống kê", "sp_ThongKe_ChonDuLieu", "Nạp học kỳ, khoa, bộ môn, giáo viên."),
      ("Báo cáo phân trang", "sp_ThongKe_LayTrang", "Tải 6 loại báo cáo (gọi gián tiếp FN-002 fn_KhoiLuongGiaoVien)."),
      ("Đối chiếu định mức GV", "sp_ThongKe_DoiChieuDinhMucGV", "Gọi gián tiếp FN-001 → FN-002."),
      ("Báo cáo tổng hợp HK", "sp_BaoCao_TongHopHocKy", "Đọc từ 3 View VW-001, VW-002, VW-003."),
      ("Thống kê giờ dạy / KPI", "sp_ThongKeGioDay", "Thống kê giờ dạy (cùng sp_Dashboard_TongQuan).")],
     "FN-001, FN-002 (gián tiếp)", "Không"),

    ("UcNguoiDung", "UserControl", "Quản lý Tài khoản & Phân quyền", "UI_17_UcNguoiDung.png",
     "Quản lý tài khoản 4 vai trò, gán liên kết giảng viên, đặt lại mật khẩu BCrypt, khóa/mở khóa tài khoản.",
     "Admin.",
     "NguoiDungBLL → NguoiDungDAL gọi sp_NguoiDung_*. Kích hoạt TRG-007 (trg_NguoiDung_GiuAdmin).",
     "NGUOIDUNG, GIAOVIEN, NHATKY_HETHONG",
     [("Nạp GV chưa có TK", "sp_NguoiDung_ChonGiaoVien", "Liệt kê GV khả dụng để gán tài khoản."),
      ("Tải / Tìm kiếm TK", "sp_NguoiDung_LayTrang", "Lấy danh sách tài khoản phân trang."),
      ("Lấy chi tiết TK", "sp_NguoiDung_LayTheoMa", "Đọc thông tin chi tiết 1 tài khoản."),
      ("Thêm / Sửa tài khoản", "sp_NguoiDung_Them", "Thêm mới (và sp_NguoiDung_Sua; kích hoạt TRG-007)."),
      ("Đổi trạng thái / Đặt lại MK", "sp_NguoiDung_DoiTrangThai", "Khóa/mở khóa (và sp_NguoiDung_DatLaiMatKhau; kích hoạt TRG-007).")],
     "Không", "TRG-007 (trg_NguoiDung_GiuAdmin)"),

    ("UcNhatKyHeThong", "UserControl", "Nhật ký hệ thống & Nhập liệu CSV", "UI_18_UcNhatKyHeThong.png",
     "Tra cứu lịch sử thao tác người dùng có phân trang, xuất Excel và nhập danh mục hàng loạt từ CSV.",
     "Admin.",
     "NhatKyBLL → NhatKyDAL gọi sp_NhatKy_LayTrang; ImportDanhMucBLL gọi các SP *_Them tương ứng.",
     "NHATKY_HETHONG (và các bảng danh mục khi Import CSV)",
     [("Tải / Tìm kiếm nhật ký", "sp_NhatKy_LayTrang", "Lấy nhật ký hệ thống phân trang theo đối tượng và từ khóa."),
      ("Ghi nhật ký hệ thống", "sp_NhatKy_Ghi", "Ghi vết thao tác khi xuất/nhập dữ liệu.")],
     "Không", "Không"),

    ("UcTroLyAi", "UserControl", "Trợ lý AI hỗ trợ giảng viên (Mock UI)", "UI_19_UcTroLyAi.png",
     "Giao diện hỏi đáp nhanh theo phạm vi thời gian với 3 nút gợi ý sẵn.",
     "Tất cả 4 vai trò.",
     "Sử dụng AiMockFrontendAdapter.MacDinh (giả lập chỉ đọc phía UI, chưa kết nối LLM API hay truy vấn SQL).",
     "Không truy vấn CSDL", [], "Không", "Không"),

    ("FrmPhanTichAi", "Form", "Hộp thoại Phân tích AI (Mock UI)", None,
     "Hiển thị nhận xét tổng quan và đề xuất xử lý từ số liệu thống kê đang lọc.",
     "Người dùng mở từ UcThongKe.",
     "Mặc định sử dụng AiMockFrontendAdapter.MacDinh.PhanTichDuLieuAsync (giả lập chỉ đọc, không gọi SQL).",
     "Không truy vấn CSDL", [], "Không", "Không"),

    ("UcDashboard", "UserControl", "Tổng quan đào tạo (Đã ẩn trên FrmMain)", None,
     "Màn hình KPI tổng quan đào tạo; hiện tồn tại trong mã nguồn nhưng bị ẩn nút trên thanh điều hướng (btnDashboard.Visible = false).",
     "Không hiển thị trên menu chính.",
     "Trong mã nguồn gọi ThongKeBLL → sp_Dashboard_TongQuan, sp_ThongKe_ChonDuLieu, sp_ThongKe_LayTrang.",
     "GIAOVIEN, LOPHOCPHAN, PHANCONGGIANGDAY (khi được gọi trực tiếp)",
     [("Tải KPI tổng quan", "sp_Dashboard_TongQuan", "Tổng hợp chỉ số KPI toàn Học viện/Khoa/Bộ môn.")],
     "FN-002 (gián tiếp)", "Không")
]

def build_chapter4(doc, master):
    doc.add_heading("CHƯƠNG 4. THIẾT KẾ GIAO DIỆN VÀ CÁC CHỨC NĂNG CƠ BẢN CỦA HỆ THỐNG", level=1)

    # 4.1
    doc.add_heading("4.1. Tổng quan kiến trúc phần mềm", level=2)
    add_p(doc, "Ứng dụng Quản lý phân công giảng dạy (MTA-TMS) được phát triển bằng ngôn ngữ C# trên nền tảng .NET 10 (net10.0-windows), sử dụng Windows Forms kết hợp AntdUI 2.4.22, Microsoft.Data.SqlClient 8.0.0 và BCrypt.Net-Next 4.2.0. Hệ thống tổ chức theo 4 tầng chức năng (GUI – BLL – DAL – SQL Server) cùng thư mục DTO đóng vai trò các lớp/bản ghi truyền dữ liệu dùng chung.")
    add_bullet(doc, "Cơ chế kết nối (DAL/DuLieu.cs): ", "Đọc chuỗi kết nối từ biến môi trường MTA_TMS_CONNECTION_STRING hoặc tệp appsettings.json (.\\SQLEXPRESS / PhanCongGiangDay, Connection Pooling Min=2, Max=64) và làm ấm kết nối ngầm khi khởi động.")
    add_bullet(doc, "Truy cập dữ liệu (DAL): ", "100% truy vấn nghiệp vụ trong 16 lớp DAL đều gọi qua 83 Stored Procedure tham số hóa thông qua DuLieu.TaoLenh(...) tự động gắn tham số @MaND của phiên đăng nhập.")
    add_bullet(doc, "Phân quyền 3 lớp: ", "Ẩn/hiện menu theo Phien.VaiTro trên FrmMain; kiểm tra quyền ở BLL; và chốt chặn quyền @MaND tại tầng Stored Procedure (mã lỗi 51001).")
    add_bullet(doc, "Phân trang, ngoại lệ & nhật ký: ", "Phân trang OFFSET/FETCH tại SQL Server; ánh xạ mã lỗi qua LoiSql.cs; ghi vết vào NHATKY_HETHONG qua sp_NhatKy_Ghi. Màn hình UcTroLyAi và FrmPhanTichAi hiện sử dụng AiMockFrontendAdapter (giả lập chỉ đọc).")
    add_figure(doc, os.path.join(IMG_DIR, "Hinh_4_1_KienTruc_4Tang.png"), "4.1", "Kiến trúc phần mềm 4 tầng thực tế (GUI – BLL – DAL – SQL Server)")

    # 4.2
    doc.add_heading("4.2. Phân quyền người dùng", level=2)
    add_p(doc, "Bảng 4.1 tổng hợp ma trận phân quyền thực tế của 4 vai trò (Admin, Trưởng khoa, Chủ nhiệm bộ môn, Giảng viên) kiểm chứng từ FrmMain.cs, BLL và Stored Procedure.")
    pq_rows = [
        ["Thời khóa biểu & Xuất mẫu HV", "Toàn Học viện", "Trong Khoa", "Trong Bộ môn", "Lịch cá nhân"],
        ["Phiếu phân công (UcPhieuPhanCong)", "Tạo, Sửa, Duyệt (Học viện)", "Tạo, Sửa, Duyệt (Khoa)", "Phân công & Nộp (Bộ môn)", "Không truy cập"],
        ["Phân công LHP (UcPhanCongGiangDay)", "Giao, Sửa, Duyệt, Từ chối, Hủy", "Duyệt ở SP (Menu ẩn)", "Đề xuất & Điều chỉnh", "Không truy cập"],
        ["Lập lịch giảng dạy (UcLichGiangDay)", "Toàn quyền", "Phạm vi Khoa (LichBLL)", "Không truy cập", "Không truy cập"],
        ["Danh mục Khoa, Học kỳ, Phòng, LCN, LHP", "Toàn quyền CRUD", "Không truy cập", "Không truy cập", "Không truy cập"],
        ["Danh mục Bộ môn, Môn học, Giáo viên", "Toàn quyền CRUD", "Quản lý trong Khoa", "Quản lý trong Bộ môn", "Không truy cập"],
        ["Thống kê & Báo cáo (UcThongKe)", "Toàn Học viện", "Phạm vi Khoa", "Phạm vi Bộ môn", "Không truy cập"],
        ["Quản lý Tài khoản, Nhật ký & Import CSV", "Toàn quyền", "Không truy cập", "Không truy cập", "Không truy cập"],
        ["Đổi mật khẩu & Trợ lý AI (Mock UI)", "Có", "Có", "Có", "Có"]
    ]
    add_styled_table(
        doc,
        ["Phân hệ / Chức năng", "Admin", "Trưởng khoa", "Chủ nhiệm bộ môn", "Giảng viên"],
        pq_rows,
        [4.1, 3.1, 3.1, 3.1, 3.1],
        "4.1", "Ma trận phân quyền chi tiết theo 4 vai trò thực tế",
        col_aligns=[WD_ALIGN_PARAGRAPH.LEFT, WD_ALIGN_PARAGRAPH.CENTER, WD_ALIGN_PARAGRAPH.CENTER, WD_ALIGN_PARAGRAPH.CENTER, WD_ALIGN_PARAGRAPH.CENTER]
    )

    # 4.3
    doc.add_heading("4.3. Mô tả chi tiết 27 giao diện (Form và UserControl)", level=2)
    add_p(doc, "Mỗi giao diện trong 27 Form và UserControl hiện có của mã nguồn được trình bày độc lập từ 4.3.1 đến 4.3.27, kèm bảng ánh xạ 4 cột chuẩn (STT | Thao tác | Đối tượng SQL | Vai trò xử lý) với mã định danh khớp tuyệt đối Chương 3.")

    tbl_counter = 2
    fig_counter = 2
    for idx, (cls, base_t, title, img_name, purpose, users, flow, tbls, sp_ops, fns, trgs) in enumerate(SCREENS, 1):
        doc.add_heading(f"4.3.{idx}. {cls} – {title} ({base_t})", level=3)
        add_bullet(doc, "a) Mục đích sử dụng: ", f"{purpose} Đối tượng: {users}")
        if img_name:
            add_figure(doc, os.path.join(IMG_DIR, img_name), f"4.{fig_counter}", f"Giao diện thực tế {cls} ({title})")
            fig_counter += 1
        else:
            add_bullet(doc, "b) Hình ảnh giao diện thực tế: ", "Hộp thoại modal mở từ màn hình cha (hoặc thành phần đã ẩn btnDashboard.Visible = false đối với UcDashboard).")
        add_bullet(doc, "c) Chức năng và quy trình thao tác: ", flow)
        add_bullet(doc, "d) Các bảng dữ liệu liên quan: ", tbls)
        add_bullet(doc, "e) Các Stored Procedure sử dụng: ", ", ".join(f"{master['id_map'].get(s,'?')} (dbo.{s})" for _, s, _ in sp_ops) if sp_ops else "Không sử dụng")
        add_bullet(doc, "f) Các Function sử dụng: ", fns)
        add_bullet(doc, "g) Các Trigger có thể được kích hoạt: ", trgs)
        add_bullet(doc, "h) Luồng xử lý & Bảng ánh xạ thao tác – CSDL: ", "Truy vết theo luồng GUI → BLL → DAL → SQL Server.")

        if sp_ops:
            map_rows = []
            for s_i, (op_name, sp_name, role_desc) in enumerate(sp_ops, 1):
                map_rows.append([str(s_i), op_name, _sp_label(master, sp_name), role_desc])
            add_styled_table(
                doc,
                ["STT", "Thao tác", "Đối tượng SQL", "Vai trò xử lý"],
                map_rows,
                [1.0, 3.5, 6.5, 5.5],
                f"4.{tbl_counter}", f"Ánh xạ thao tác và đối tượng SQL của {cls}",
                col_aligns=[WD_ALIGN_PARAGRAPH.CENTER, WD_ALIGN_PARAGRAPH.LEFT, WD_ALIGN_PARAGRAPH.LEFT, WD_ALIGN_PARAGRAPH.LEFT]
            )
            tbl_counter += 1

    # 4.4 Two-way matrices
    doc.add_heading("4.4. Tổng hợp quan hệ hai chiều giữa giao diện và cơ sở dữ liệu", level=2)
    add_p(doc, "Các bảng dưới đây tổng hợp quan hệ hai chiều giữa toàn bộ 27 giao diện và 97 đối tượng SQL thực tế trong CSDL PhanCongGiangDay sau khi restore (tỷ lệ sử dụng SP đạt 83/83 = 100%, không có đối tượng thừa).")

    # Table A: GUI -> SP
    rows_a = []
    stt_a = 1
    for gui_file, info in sorted(master["call_graph"]["gui_usage"].items()):
        sps = info.get("sps", [])
        if gui_file == "XuatMauTkbHocVien.cs": sps = ["sp_ThoiKhoaBieu_MauHocVien"]
        for sp in sps:
            rows_a.append([str(stt_a), gui_file[:-3], master["id_map"].get(sp, "?"), f"dbo.{sp}", "Gọi trực tiếp qua DAL"])
            stt_a += 1
    add_styled_table(
        doc,
        ["STT", "Giao diện / Helper", "Mã SP", "Tên Stored Procedure", "Hình thức"],
        rows_a,
        [1.0, 4.0, 1.8, 6.0, 3.7],
        f"4.{tbl_counter}", "Ma trận Giao diện → Stored Procedure (83 SP)",
        col_aligns=[WD_ALIGN_PARAGRAPH.CENTER, WD_ALIGN_PARAGRAPH.LEFT, WD_ALIGN_PARAGRAPH.CENTER, WD_ALIGN_PARAGRAPH.LEFT, WD_ALIGN_PARAGRAPH.CENTER]
    )
    tbl_counter += 1

    # Table B: GUI -> Function
    rows_b = [
        ["1", "UcThongKe", master["id_map"]["fn_DoiChieuDinhMucGV"], "dbo.fn_DoiChieuDinhMucGV", f"sp_ThongKe_DoiChieuDinhMucGV ({master['id_map']['sp_ThongKe_DoiChieuDinhMucGV']})", "Đối chiếu giờ dạy với định mức"],
        ["2", "UcThongKe", master["id_map"]["fn_KhoiLuongGiaoVien"], "dbo.fn_KhoiLuongGiaoVien", f"fn_DoiChieuDinhMucGV, sp_ThongKe_LayTrang ({master['id_map']['sp_ThongKe_LayTrang']})", "Tổng hợp khối lượng giờ dạy GV"],
        ["3", "UcPhanCongGiangDay", master["id_map"]["fn_TienDoLopHocPhan"], "dbo.fn_TienDoLopHocPhan", f"sp_PhanCong_LayTheoLop ({master['id_map']['sp_PhanCong_LayTheoLop']})", "Tính tiến độ tiết của lớp học phần"]
    ]
    add_styled_table(
        doc,
        ["STT", "Giao diện", "Mã FN", "Tên Function", "Đối tượng gọi trực tiếp", "Mục đích"],
        rows_b,
        [1.0, 2.8, 1.5, 3.8, 4.2, 3.2],
        f"4.{tbl_counter}", "Ma trận Giao diện → Function (3 Function)",
        col_aligns=[WD_ALIGN_PARAGRAPH.CENTER, WD_ALIGN_PARAGRAPH.LEFT, WD_ALIGN_PARAGRAPH.CENTER, WD_ALIGN_PARAGRAPH.LEFT, WD_ALIGN_PARAGRAPH.LEFT, WD_ALIGN_PARAGRAPH.LEFT]
    )
    tbl_counter += 1

    # Table C: GUI -> Trigger
    rows_c = [
        ["1", "UcHocKy", master["id_map"]["trg_HocKy_DoiNgayCoLich"], "dbo.trg_HocKy_DoiNgayCoLich", "HOCKY", "UPDATE", "Chặn sửa ngày học kỳ làm lệch lịch"],
        ["2", "UcLopChuyenNganh", master["id_map"]["trg_LCN_DoiKhoaKhiDaGhep"], "dbo.trg_LCN_DoiKhoaKhiDaGhep", "LOPCHUYENNGANH", "UPDATE", "Chặn đổi khoa lớp đã ghép"],
        ["3", "UcLopHocPhan", master["id_map"]["trg_LHP_LCN_CungKhoa"], "dbo.trg_LHP_LCN_CungKhoa", "LHP_LCN", "INSERT, UPDATE", "Kiểm tra hợp lệ lớp ghép"],
        ["4", "UcLichGiangDay, FrmThemLichGiangDay", master["id_map"]["trg_Lich_KiemTraTrungPhong"], "dbo.trg_Lich_KiemTraTrungPhong", "LICHGIANGDAY", "INSERT, UPDATE", "Chống trùng phòng cùng ngày/tiết"],
        ["5", "UcLichGiangDay, FrmThemLichGiangDay", master["id_map"]["trg_Lich_NgayTrongHocKy"], "dbo.trg_Lich_NgayTrongHocKy", "LICHGIANGDAY", "INSERT, UPDATE", "Kiểm tra ngày học thuộc học kỳ"],
        ["6", "UcLopHocPhan", master["id_map"]["trg_LopHocPhan_DoiKyCoLich"], "dbo.trg_LopHocPhan_DoiKyCoLich", "LOPHOCPHAN", "UPDATE", "Chặn đổi học kỳ khi đã có lịch"],
        ["7", "UcNguoiDung", master["id_map"]["trg_NguoiDung_GiuAdmin"], "dbo.trg_NguoiDung_GiuAdmin", "NGUOIDUNG", "UPDATE, DELETE", "Giữ tối thiểu 1 Admin hoạt động"],
        ["8", "UcPhanCongGiangDay, FrmPhanCongGiaoVien", master["id_map"]["trg_PhanCong_ChongTrungDuyet"], "dbo.trg_PhanCong_ChongTrungDuyet", "PHANCONGGIANGDAY", "INSERT, UPDATE", "Chống trùng phân công Đã duyệt"]
    ]
    add_styled_table(
        doc,
        ["STT", "Giao diện thao tác", "Mã TRG", "Tên Trigger", "Bảng", "Sự kiện", "Mục đích kiểm tra"],
        rows_c,
        [1.0, 3.2, 1.6, 3.8, 2.3, 1.8, 2.8],
        f"4.{tbl_counter}", "Ma trận Giao diện → Trigger (8 Trigger)",
        col_aligns=[WD_ALIGN_PARAGRAPH.CENTER, WD_ALIGN_PARAGRAPH.LEFT, WD_ALIGN_PARAGRAPH.CENTER, WD_ALIGN_PARAGRAPH.LEFT, WD_ALIGN_PARAGRAPH.LEFT, WD_ALIGN_PARAGRAPH.CENTER, WD_ALIGN_PARAGRAPH.LEFT]
    )
    tbl_counter += 1

    # Table D: GUI -> View & Inline SQL
    rows_d = [
        ["1", "UcThongKe / BaoCaoXuatInHelper", f"dbo.vw_ChiTietPhanCong ({master['id_map']['vw_ChiTietPhanCong']})", "PHANCONGGIANGDAY, LOPHOCPHAN, HOCKY, MONHOC, BOMON, KHOA, GIAOVIEN", f"Gián tiếp qua sp_BaoCao_TongHopHocKy ({master['id_map']['sp_BaoCao_TongHopHocKy']})"],
        ["2", "UcThongKe / BaoCaoXuatInHelper", f"dbo.vw_LopChuaPhanCong ({master['id_map']['vw_LopChuaPhanCong']})", "LOPHOCPHAN, MONHOC, BOMON, KHOA, HOCKY, PHANCONGGIANGDAY", f"Gián tiếp qua sp_BaoCao_TongHopHocKy ({master['id_map']['sp_BaoCao_TongHopHocKy']})"],
        ["3", "UcThongKe / BaoCaoXuatInHelper", f"dbo.vw_ThoiKhoaBieu ({master['id_map']['vw_ThoiKhoaBieu']})", "LICHGIANGDAY, PHONGHOC, PHANCONGGIANGDAY, LOPHOCPHAN, MONHOC, GIAOVIEN", f"Gián tiếp qua sp_BaoCao_TongHopHocKy ({master['id_map']['sp_BaoCao_TongHopHocKy']})"],
        ["4", "Khởi động (DAL/DuLieu.cs L81)", "Inline SQL: SELECT 1;", "Không chạm bảng dữ liệu", "Làm ấm Connection Pool khi khởi động"]
    ]
    add_styled_table(
        doc,
        ["STT", "Giao diện / Vị trí", "View / Truy vấn trực tiếp", "Bảng liên quan", "Mục đích"],
        rows_d,
        [1.0, 3.5, 4.2, 4.3, 3.5],
        f"4.{tbl_counter}", "Ma trận Giao diện → View và SQL trực tiếp",
        col_aligns=[WD_ALIGN_PARAGRAPH.CENTER, WD_ALIGN_PARAGRAPH.LEFT, WD_ALIGN_PARAGRAPH.LEFT, WD_ALIGN_PARAGRAPH.LEFT, WD_ALIGN_PARAGRAPH.LEFT]
    )
    tbl_counter += 1

    # Table E: SQL Object -> GUI (All 97 objects)
    rows_e = []
    stt_e = 1
    for fn in master["functions"]:
        rows_e.append([str(stt_e), fn["code"], f"dbo.{fn['name']}", "Function", "UcThongKe / UcPhanCongGiangDay", "Gián tiếp qua SP"])
        stt_e += 1
    for vw in master["views"]:
        rows_e.append([str(stt_e), vw["code"], f"dbo.{vw['name']}", "View", "UcThongKe, BaoCaoXuatInHelper", "Gián tiếp qua SP-001"])
        stt_e += 1
    for tr in master["triggers"]:
        rows_e.append([str(stt_e), tr["code"], f"dbo.{tr['name']}", "Trigger", "Các màn hình cập nhật " + tr["parent"], "Gián tiếp (DML)"])
        stt_e += 1
    for sp in master["procedures"]:
        guis = master["sp_to_gui"].get(sp["name"], [])
        rows_e.append([str(stt_e), sp["code"], f"dbo.{sp['name']}", "Stored Proc", ", ".join(g[:-3] for g in guis), "Trực tiếp (DAL)"])
        stt_e += 1
    add_styled_table(
        doc,
        ["STT", "Mã", "Tên đối tượng SQL", "Loại", "Danh sách giao diện sử dụng", "Hình thức"],
        rows_e,
        [1.0, 1.5, 4.4, 2.1, 4.9, 2.6],
        f"4.{tbl_counter}", "Ma trận đối chiếu ngược: Toàn bộ 97 đối tượng SQL → Giao diện",
        col_aligns=[WD_ALIGN_PARAGRAPH.CENTER, WD_ALIGN_PARAGRAPH.CENTER, WD_ALIGN_PARAGRAPH.LEFT, WD_ALIGN_PARAGRAPH.CENTER, WD_ALIGN_PARAGRAPH.LEFT, WD_ALIGN_PARAGRAPH.CENTER]
    )
