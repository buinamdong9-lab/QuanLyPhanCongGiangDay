import os
from PIL import Image, ImageDraw, ImageFont

OUT_DIR = r"D:\QuanLiPhanCongGD\QuanLyPhanCongGiangDay\BaoCao_HoanThien\06_HinhAnh"
os.makedirs(OUT_DIR, exist_ok=True)

def get_font(size, bold=False, italic=False):
    candidates = []
    if bold:
        candidates += ["C:/Windows/Fonts/segoeui_b.ttf", "C:/Windows/Fonts/segoeuib.ttf", "C:/Windows/Fonts/timesbd.ttf", "C:/Windows/Fonts/arialbd.ttf"]
    elif italic:
        candidates += ["C:/Windows/Fonts/segoeuii.ttf", "C:/Windows/Fonts/timesi.ttf", "C:/Windows/Fonts/ariali.ttf"]
    else:
        candidates += ["C:/Windows/Fonts/segoeui.ttf", "C:/Windows/Fonts/times.ttf", "C:/Windows/Fonts/arial.ttf"]
    for c in candidates:
        if os.path.exists(c):
            return ImageFont.truetype(c, size)
    return ImageFont.load_default()

F_TITLE = get_font(22, bold=True)
F_HEAD  = get_font(15, bold=True)
F_BODY  = get_font(13, bold=False)
F_SMALL = get_font(12, bold=False)
F_BOLD  = get_font(13, bold=True)

def draw_table_box(draw, x, y, w, title, cols, header_bg=(27, 77, 46), border=(60, 80, 65), bg=(255, 255, 255), dashed=False):
    row_h = 22
    hdr_h = 30
    h = hdr_h + len(cols) * row_h + 8
    # Shadow
    draw.rectangle([x+3, y+3, x+w+3, y+h+3], fill=(225, 230, 226))
    # Main box
    draw.rectangle([x, y, x+w, y+h], fill=bg, outline=border, width=2)
    # Header
    draw.rectangle([x, y, x+w, y+hdr_h], fill=header_bg, outline=border, width=2)
    tw = draw.textlength(title, font=F_HEAD)
    draw.text((x + (w - tw)/2, y + 6), title, fill=(255, 255, 255), font=F_HEAD)
    cy = y + hdr_h + 4
    for col_name, badge, is_computed in cols:
        if is_computed:
            draw.rectangle([x+2, cy, x+w-2, cy+row_h], fill=(255, 248, 220))
        if badge:
            b_col = (180, 110, 0) if "PK" in badge else (40, 100, 160)
            draw.text((x+8, cy+3), badge, fill=b_col, font=F_BOLD)
        draw.text((x+52, cy+3), col_name, fill=(20, 25, 20), font=F_BOLD if "PK" in badge else F_BODY)
        cy += row_h
    return (x, y, w, h)

def connect_ortho(draw, p1, p2, label="", color=(70, 90, 75), width=2):
    x1, y1 = p1
    x2, y2 = p2
    mid_y = (y1 + y2) // 2
    draw.line([(x1, y1), (x1, mid_y), (x2, mid_y), (x2, y2)], fill=color, width=width)
    # Arrowhead at p2
    if y2 > mid_y:
        draw.polygon([(x2, y2), (x2-5, y2-8), (x2+5, y2-8)], fill=color)
    elif y2 < mid_y:
        draw.polygon([(x2, y2), (x2-5, y2+8), (x2+5, y2+8)], fill=color)
    if label:
        draw.text(((x1+x2)//2 + 4, mid_y - 16), label, fill=color, font=F_SMALL)

def connect_horiz(draw, p1, p2, label="", color=(70, 90, 75), width=2):
    x1, y1 = p1
    x2, y2 = p2
    mid_x = (x1 + x2) // 2
    draw.line([(x1, y1), (mid_x, y1), (mid_x, y2), (x2, y2)], fill=color, width=width)
    if x2 > mid_x:
        draw.polygon([(x2, y2), (x2-8, y2-5), (x2-8, y2+5)], fill=color)
    else:
        draw.polygon([(x2, y2), (x2+8, y2-5), (x2+8, y2+5)], fill=color)
    if label:
        draw.text((mid_x + 4, (y1+y2)//2 - 14), label, fill=color, font=F_SMALL)

def build_relational_and_diagram(filename, title_text, mode="RM"):
    W, H = 1800, 1280
    img = Image.new("RGB", (W, H), (250, 252, 250))
    draw = ImageDraw.Draw(img)
    
    # Title
    tw = draw.textlength(title_text, font=F_TITLE)
    draw.text(((W - tw)/2, 18), title_text, fill=(27, 77, 46), font=F_TITLE)
    
    # Row 1: KHOA, BOMON, LOPCHUYENNGANH, HOCKY, PHIEUPHANCONG
    b_khoa = draw_table_box(draw, 40, 70, 240, "KHOA", [
        ("MaKhoa", "PK", False), ("TenKhoa", "UQ", False), ("DienThoai", "", False), ("Email", "", False)
    ])
    b_bm = draw_table_box(draw, 350, 70, 250, "BOMON", [
        ("MaBM", "PK", False), ("TenBM", "", False), ("DienThoai", "", False), ("Email", "", False), ("MaKhoa", "FK", False)
    ])
    b_lcn = draw_table_box(draw, 680, 70, 260, "LOPCHUYENNGANH", [
        ("MaLCN", "PK", False), ("TenLCN", "UQ", False), ("KhoaHoc", "", False), ("SiSo", "", False), ("MaBM", "FK", False)
    ])
    b_hk = draw_table_box(draw, 1020, 70, 250, "HOCKY", [
        ("MaHK", "PK", False), ("TenHK", "UQ", False), ("NamHoc", "UQ", False), ("NgayBatDau", "", False), ("NgayKetThuc", "", False)
    ])
    b_phieu = draw_table_box(draw, 1360, 70, 340, "PHIEUPHANCONG (Mới)", [
        ("MaPhieu", "PK", False), ("MaHK", "FK", False), ("MaBM", "FK", False), ("TrangThai", "", False), ("HanNop", "", False), ("GhiChu", "", False), ("NgayTao", "", False)
    ], header_bg=(40, 95, 135))

    # Row 2: GIAOVIEN, MONHOC, LHP_LCN, LOPHOCPHAN, CHITIET_PHIEUPHANCONG
    b_gv = draw_table_box(draw, 40, 340, 260, "GIAOVIEN", [
        ("MaGV", "PK", False), ("HoTen", "", False), ("NgaySinh", "", False), ("GioiTinh", "", False),
        ("HocVi", "", False), ("Email", "UQ", False), ("SDT", "", False), ("TrangThai", "", False),
        ("DinhMucTiet", "", True), ("MaBM", "FK", False)
    ])
    b_mh = draw_table_box(draw, 370, 340, 250, "MONHOC", [
        ("MaMH", "PK", False), ("TenMH", "", False), ("SoTinChi", "", False),
        ("SoTietLT", "", False), ("SoTietTH", "", False), ("TongSoTiet", "f", True), ("MaBM", "FK", False)
    ])
    b_lhplcn = draw_table_box(draw, 690, 340, 240, "LHP_LCN", [
        ("MaLHP", "PK,FK", False), ("MaLCN", "PK,FK", False)
    ])
    b_lhp = draw_table_box(draw, 1000, 340, 270, "LOPHOCPHAN", [
        ("MaLHP", "PK", False), ("TenLop", "", False), ("SiSoToiDa", "", False),
        ("TrangThai", "", False), ("MaMH", "FK", False), ("MaHK", "FK", False)
    ])
    b_ctphieu = draw_table_box(draw, 1360, 340, 340, "CHITIET_PHIEUPHANCONG (Mới)", [
        ("MaCT", "PK", False), ("MaPhieu", "FK", False), ("MaMH", "FK", False),
        ("SoTietMon", "", False), ("MaGV", "FK", False), ("VaiTro", "", False),
        ("SoTietPhanCong", "", False), ("GhiChu", "", False)
    ], header_bg=(40, 95, 135))

    # Row 3: NGUOIDUNG, PHANCONGGIANGDAY, LICHGIANGDAY, PHONGHOC, NHATKY_HETHONG
    b_nd = draw_table_box(draw, 40, 740, 260, "NGUOIDUNG", [
        ("MaND", "PK", False), ("TenDangNhap", "UQ", False), ("MatKhau (BCrypt)", "", False),
        ("VaiTro", "", False), ("TrangThai", "", False), ("NgayTao", "", False), ("MaGV", "FK", False)
    ], header_bg=(85, 95, 85))
    b_pc = draw_table_box(draw, 420, 720, 310, "PHANCONGGIANGDAY", [
        ("MaPC", "PK", False), ("VaiTro", "", False), ("SoTietPhanCong", "", False),
        ("NgayPhanCong", "", False), ("TrangThai", "", False), ("MaGV", "FK", False),
        ("MaLHP", "FK", False), ("NguoiDeXuat", "FK", False), ("NguoiDuyet", "FK", False),
        ("NgayDuyet", "", False), ("LyDoTuChoi", "", False)
    ])
    b_lich = draw_table_box(draw, 840, 720, 290, "LICHGIANGDAY", [
        ("MaLich", "PK", False), ("NgayHoc", "", False), ("TietBatDau", "", False),
        ("TietKetThuc", "", False), ("SoTiet", "f", True), ("TrangThai", "", False),
        ("MaPhong", "FK", False), ("MaPC", "FK", False), ("Thu, Ngay, Thang, Nam", "f", True)
    ])
    b_phong = draw_table_box(draw, 1220, 740, 240, "PHONGHOC", [
        ("MaPhong", "PK", False), ("TenPhong", "", False), ("SucChua", "", False),
        ("Toa", "", False), ("LoaiPhong", "", False)
    ])
    b_nk = draw_table_box(draw, 1500, 740, 250, "NHATKY_HETHONG", [
        ("MaNK", "PK", False), ("ThoiGian", "", False), ("MaND", "", False),
        ("TenDangNhap", "", False), ("HanhDong", "", False), ("DoiTuong", "", False),
        ("MaDoiTuong", "", False), ("ChiTiet", "", False)
    ], header_bg=(85, 95, 85))

    # Draw connections (20 FKs)
    connect_horiz(draw, (b_khoa[0]+b_khoa[2], b_khoa[1]+60), (b_bm[0], b_bm[1]+60), "1-n")
    connect_horiz(draw, (b_bm[0]+b_bm[2], b_bm[1]+60), (b_lcn[0], b_lcn[1]+60), "1-n")
    connect_ortho(draw, (b_bm[0]+60, b_bm[1]+b_bm[3]), (b_gv[0]+130, b_gv[1]), "1-n")
    connect_ortho(draw, (b_bm[0]+140, b_bm[1]+b_bm[3]), (b_mh[0]+125, b_mh[1]), "1-n")
    connect_ortho(draw, (b_lcn[0]+130, b_lcn[1]+b_lcn[3]), (b_lhplcn[0]+120, b_lhplcn[1]), "1-n")
    connect_horiz(draw, (b_lhp[0], b_lhp[1]+60), (b_lhplcn[0]+b_lhplcn[2], b_lhplcn[1]+60), "1-n")
    connect_horiz(draw, (b_mh[0]+b_mh[2], b_mh[1]+100), (b_lhp[0], b_lhp[1]+100), "1-n")
    connect_ortho(draw, (b_hk[0]+125, b_hk[1]+b_hk[3]), (b_lhp[0]+135, b_lhp[1]), "1-n")
    connect_horiz(draw, (b_hk[0]+b_hk[2], b_hk[1]+60), (b_phieu[0], b_phieu[1]+60), "1-n")
    connect_ortho(draw, (b_phieu[0]+170, b_phieu[1]+b_phieu[3]), (b_ctphieu[0]+170, b_ctphieu[1]), "1-n")
    connect_ortho(draw, (b_gv[0]+130, b_gv[1]+b_gv[3]), (b_nd[0]+130, b_nd[1]), "1-0..1")
    connect_ortho(draw, (b_gv[0]+200, b_gv[1]+b_gv[3]), (b_pc[0]+80, b_pc[1]), "1-n")
    connect_ortho(draw, (b_lhp[0]+100, b_lhp[1]+b_lhp[3]), (b_pc[0]+220, b_pc[1]), "1-n")
    connect_horiz(draw, (b_nd[0]+b_nd[2], b_nd[1]+120), (b_pc[0], b_pc[1]+140), "DeXuat/Duyet")
    connect_horiz(draw, (b_pc[0]+b_pc[2], b_pc[1]+100), (b_lich[0], b_lich[1]+100), "1-n")
    connect_horiz(draw, (b_phong[0], b_phong[1]+80), (b_lich[0]+b_lich[2], b_lich[1]+120), "1-n")

    # Legend
    ly = 1120
    draw.rectangle([40, ly, W-40, H-30], fill=(242, 246, 243), outline=(180, 190, 182), width=1)
    draw.text((60, ly+12), "CHÚ THÍCH MÔ HÌNH DỮ LIỆU THỰC TẾ (15 BẢNG NGHIỆP VỤ/HỆ THỐNG + 20 KHÓA NGOẠI):", fill=(27, 77, 46), font=F_BOLD)
    draw.text((60, ly+38), "• Màu xanh lá đậm: 11 bảng nghiệp vụ cốt lõi (KHOA, BOMON, GIAOVIEN, MONHOC, HOCKY, PHONGHOC, LOPCHUYENNGANH, LOPHOCPHAN, LHP_LCN, PHANCONGGIANGDAY, LICHGIANGDAY).", fill=(30, 30, 30), font=F_BODY)
    draw.text((60, ly+62), "• Màu xanh dương: 02 bảng mới phục vụ quy trình phiếu phân công 3 cấp (PHIEUPHANCONG, CHITIET_PHIEUPHANCONG).  • Màu xám: 02 bảng quản trị & nhật ký (NGUOIDUNG, NHATKY_HETHONG).", fill=(30, 30, 30), font=F_BODY)
    draw.text((60, ly+86), "• Nền vàng nhạt (f): Cột tính toán PERSISTED (TongSoTiet; SoTiet, Thu, Ngay, Thang, Nam) và thuộc tính định mức (DinhMucTiet).  • Lưu ý: Bảng sysdiagrams là bảng hệ thống do SSMS tạo để lưu Diagram.", fill=(30, 30, 30), font=F_BODY)

    img.save(os.path.join(OUT_DIR, filename))

def build_erd():
    W, H = 1750, 1180
    img = Image.new("RGB", (W, H), (255, 255, 255))
    draw = ImageDraw.Draw(img)
    title = "SƠ ĐỒ THỰC THỂ LIÊN KẾT (ERD) MỨC KHÁI NIỆM — HỆ THỐNG PHÂN CÔNG GIẢNG DẠY (15 THỰC THỂ)"
    tw = draw.textlength(title, font=F_TITLE)
    draw.text(((W - tw)/2, 18), title, fill=(27, 77, 46), font=F_TITLE)

    # Entities as clean conceptual boxes
    def ent(x, y, w, h, name, key_attr, desc, col=(27, 77, 46)):
        draw.rectangle([x, y, x+w, y+h], fill=(248, 252, 249), outline=col, width=2)
        draw.rectangle([x, y, x+w, y+28], fill=col)
        tw2 = draw.textlength(name, font=F_HEAD)
        draw.text((x+(w-tw2)/2, y+5), name, fill=(255,255,255), font=F_HEAD)
        draw.text((x+10, y+34), f"Định danh: {key_attr}", fill=(160, 80, 0), font=F_BOLD)
        draw.text((x+10, y+56), desc, fill=(40, 40, 40), font=F_SMALL)
        return (x, y, w, h)

    e_khoa = ent(50, 80, 230, 90, "KHOA", "MaKhoa", "TenKhoa, DienThoai, Email")
    e_bm   = ent(380, 80, 250, 90, "BỘ MÔN", "MaBM", "TenBM, DienThoai, Email")
    e_lcn  = ent(740, 80, 250, 90, "LỚP CHUYÊN NGÀNH", "MaLCN", "TenLCN, KhoaHoc, SiSo")
    e_hk   = ent(1100, 80, 240, 90, "HỌC KỲ", "MaHK", "TenHK, NamHoc, TuNgay..DenNgay")
    e_phieu= ent(1420, 80, 280, 90, "PHIẾU PHÂN CÔNG", "MaPhieu", "TrangThai, HanNop, GhiChu", (40, 95, 135))

    e_gv   = ent(50, 310, 250, 100, "GIÁO VIÊN", "MaGV", "HoTen, NgaySinh, HocVi,\nDinhMucTiet, TrangThai")
    e_mh   = ent(380, 310, 250, 100, "MÔN HỌC", "MaMH", "TenMH, SoTinChi, SoTietLT,\nSoTietTH, TongSoTiet")
    e_lhp  = ent(860, 310, 280, 100, "LỚP HỌC PHẦN", "MaLHP", "TenLop, SiSoToiDa, TrangThai\n(Ghép nhiều LCN qua LHP_LCN)")
    e_ctp  = ent(1420, 310, 280, 100, "CHI TIẾT PHIẾU PC", "MaCT", "SoTietMon, VaiTro,\nSoTietPhanCong, GhiChu", (40, 95, 135))

    e_nd   = ent(50, 620, 250, 100, "NGƯỜI DÙNG", "MaND", "TenDangNhap, MatKhau,\nVaiTro (4 vai trò), TrangThai", (85, 95, 85))
    e_pc   = ent(460, 620, 320, 110, "PHÂN CÔNG GIẢNG DẠY", "MaPC", "VaiTro, SoTietPhanCong, TrangThai,\nNguoiDeXuat, NguoiDuyet, NgayDuyet")
    e_lich = ent(920, 620, 300, 110, "LỊCH GIẢNG DẠY", "MaLich", "NgayHoc, TietBatDau, TietKetThuc,\nSoTiet, TrangThai (Thường/Thi/Nghỉ)")
    e_ph   = ent(1360, 620, 260, 100, "PHÒNG HỌC", "MaPhong", "TenPhong, SucChua,\nToa, LoaiPhong")
    e_nk   = ent(1360, 850, 280, 95, "NHẬT KÝ HỆ THỐNG", "MaNK", "ThoiGian, MaND, TenDangNhap,\nHanhDong, DoiTuong, ChiTiet", (85, 95, 85))

    # Relations
    connect_horiz(draw, (e_khoa[0]+230, e_khoa[1]+45), (e_bm[0], e_bm[1]+45), "(1,1) - (1,n)")
    connect_horiz(draw, (e_bm[0]+250, e_bm[1]+45), (e_lcn[0], e_lcn[1]+45), "(1,1) - (0,n)")
    connect_ortho(draw, (e_bm[0]+70, e_bm[1]+90), (e_gv[0]+125, e_gv[1]), "Quản lý (1,n)")
    connect_ortho(draw, (e_bm[0]+160, e_bm[1]+90), (e_mh[0]+125, e_mh[1]), "Phụ trách (1,n)")
    connect_ortho(draw, (e_lcn[0]+125, e_lcn[1]+90), (e_lhp[0]+70, e_lhp[1]), "Ghép lớp (n,n)")
    connect_horiz(draw, (e_mh[0]+250, e_mh[1]+50), (e_lhp[0], e_lhp[1]+50), "Mở lớp (1,n)")
    connect_ortho(draw, (e_hk[0]+120, e_hk[1]+90), (e_lhp[0]+200, e_lhp[1]), "Thuộc kỳ (1,n)")
    connect_horiz(draw, (e_hk[0]+240, e_hk[1]+45), (e_phieu[0], e_phieu[1]+45), "(1,n)")
    connect_ortho(draw, (e_phieu[0]+140, e_phieu[1]+90), (e_ctp[0]+140, e_ctp[1]), "Gồm (1,n)")
    connect_ortho(draw, (e_gv[0]+125, e_gv[1]+100), (e_nd[0]+125, e_nd[1]), "Tài khoản (0,1)")
    connect_ortho(draw, (e_gv[0]+200, e_gv[1]+100), (e_pc[0]+90, e_pc[1]), "Được PC (1,n)")
    connect_ortho(draw, (e_lhp[0]+140, e_lhp[1]+100), (e_pc[0]+230, e_pc[1]), "Có PC (1,n)")
    connect_horiz(draw, (e_nd[0]+250, e_nd[1]+50), (e_pc[0], e_pc[1]+55), "Đề xuất/Duyệt")
    connect_horiz(draw, (e_pc[0]+320, e_pc[1]+55), (e_lich[0], e_lich[1]+55), "Có buổi học (1,n)")
    connect_horiz(draw, (e_ph[0], e_ph[1]+50), (e_lich[0]+300, e_lich[1]+55), "Diễn ra tại (1,n)")

    # Legend
    draw.rectangle([50, 990, W-50, H-30], fill=(244, 247, 245), outline=(180,190,180), width=1)
    draw.text((70, 1008), "GHI CHÚ ERD MỨC KHÁI NIỆM:", fill=(27, 77, 46), font=F_BOLD)
    draw.text((70, 1034), "• Quan hệ n–n giữa LOPHOCPHAN và LOPCHUYENNGANH được hiện thực hóa vật lý bằng bảng kết nối LHP_LCN.", fill=(30,30,30), font=F_BODY)
    draw.text((70, 1058), "• Quan hệ 0..1 giữa GIAOVIEN và NGUOIDUNG: mỗi giáo viên có tối đa 1 tài khoản; riêng tài khoản Admin có MaGV = NULL.", fill=(30,30,30), font=F_BODY)
    draw.text((70, 1082), "• NHATKY_HETHONG là thực thể ghi vết độc lập (lưu MaND, TenDangNhap để truy vết, không khai báo khóa ngoại cưỡng bức).", fill=(30,30,30), font=F_BODY)

    img.save(os.path.join(OUT_DIR, "Hinh_1_1_ERD_15Bang.png"))

def build_arch():
    W, H = 1600, 980
    img = Image.new("RGB", (W, H), (255, 255, 255))
    draw = ImageDraw.Draw(img)
    title = "KIẾN TRÚC PHẦN MỀM 4 TẦNG THỰC TẾ — C# .NET 10 WINFORMS & SQL SERVER"
    tw = draw.textlength(title, font=F_TITLE)
    draw.text(((W - tw)/2, 20), title, fill=(27, 77, 46), font=F_TITLE)

    def layer(x, y, w, h, title_l, sub, items, bg, border):
        draw.rectangle([x+4, y+4, x+w+4, y+h+4], fill=(230,234,230))
        draw.rectangle([x, y, x+w, y+h], fill=bg, outline=border, width=2)
        draw.rectangle([x, y, x+w, y+38], fill=border)
        draw.text((x+18, y+9), title_l, fill=(255,255,255), font=F_HEAD)
        draw.text((x+18, y+48), sub, fill=border, font=F_BOLD)
        cy = y + 76
        for it in items:
            draw.text((x+24, cy), "• " + it, fill=(30,30,30), font=F_BODY)
            cy += 24

    layer(60, 80, 1050, 185, "1. TẦNG GIAO DIỆN (GUI) — 25 Form & UserControl (.NET 10 Windows Forms + AntdUI 2.4.22)",
          "Hiển thị dữ liệu, kiểm tra nhập liệu sơ bộ, phân quyền ẩn/hiện menu, xuất Excel/CSV/In",
          [
              "Form chính & xác thực: Form1 (Đăng nhập), FrmMain (Điều hướng), FrmDoiMatKhau",
              "Nghiệp vụ đào tạo: UcThoiKhoaBieu, FrmChiTietBuoiHoc, UcPhanCongGiangDay, FrmPhanCongGiaoVien, UcPhieuPhanCong, FrmTaoPhieuKhoa, UcLichGiangDay, FrmThemLichGiangDay",
              "Danh mục & Quản trị: UcKhoa, UcBoMon, UcMonHoc, UcGiaoVien, UcHocKy, UcPhongHoc, UcLopChuyenNganh, UcLopHocPhan, UcThongKe, UcNguoiDung, UcNhatKyHeThong",
              "Trợ lý AI (Mock UI): UcTroLyAi, FrmPhanTichAi (IAiFrontendAdapter / AiMockFrontendAdapter) | UcDashboard (đã ẩn btnDashboard.Visible = false)"
          ], (244, 250, 245), (27, 77, 46))

    layer(60, 305, 1050, 165, "2. TẦNG XỬ LÝ NGHIỆP VỤ (BLL) — 17 lớp nghiệp vụ (QuanLyPhanCongGiangDay.BLL)",
          "Kiểm tra quyền theo vai trò (Phien.VaiTro), kiểm tra hợp lệ tham số, băm/xác thực mật khẩu BCrypt, đọc CSV",
          [
              "Quản trị & Xác thực: NguoiDungBLL (BCrypt.Net-Next), NhatKyBLL",
              "Đào tạo & Lập lịch: PhanCongBLL, PhieuPhanCongBLL, LichBLL, MauTkbBLL, GoiYDaoTaoBLL, ThongKeBLL, DaoTao",
              "Danh mục & Nhập liệu: KhoaBLL, BoMonBLL, MonHocBLL, GiaoVienBLL, HocKyBLL, PhongHocBLL, LopChuyenNganhBLL, LopHocPhanBLL, ImportDanhMucBLL"
          ], (240, 247, 252), (35, 90, 140))

    layer(60, 510, 1050, 165, "3. TẦNG TRUY CẬP DỮ LIỆU (DAL) — 16 lớp truy cập + DuLieu + LoiSql (ADO.NET / Microsoft.Data.SqlClient 8.0)",
          "Mở kết nối Pool (appsettings.json / MTA_TMS_CONNECTION_STRING), gọi 83 Stored Procedure tham số hóa, ánh xạ SqlException",
          [
              "Hạ tầng dùng chung: DuLieu (TaoKetNoi, TaoLenh gắn @MaND, LamAmKetNoiNgam), LoiSql (chuyển mã lỗi 51001..51999, 2601/2627, 547)",
              "16 lớp DAL chuyên biệt: KhoaDAL, BoMonDAL, MonHocDAL, GiaoVienDAL, HocKyDAL, PhongHocDAL, LopChuyenNganhDAL, LopHocPhanDAL,",
              "  PhanCongDAL, PhieuPhanCongDAL, LichDAL, MauTkbDAL, GoiYDAL, ThongKeDAL, NguoiDungDAL, NhatKyDAL"
          ], (252, 248, 240), (160, 100, 20))

    layer(60, 715, 1050, 205, "4. CƠ SỞ DỮ LIỆU SQL SERVER 2025 EXPRESS — PhanCongGiangDay",
          "Lưu trữ dữ liệu, kiểm tra toàn vẹn & phân quyền tầng CSDL (@MaND), phân trang OFFSET/FETCH, tính toán khối lượng",
          [
              "15 Bảng nghiệp vụ/hệ thống (+ 1 bảng hệ thống SSMS sysdiagrams), 20 Khóa ngoại, 31 CHECK, 11 DEFAULT, 41 Index",
              "93 Stored Procedure nghiệp vụ/hệ thống (trong đó 83 SP được DAL gọi trực tiếp, 10 SP chưa gọi từ app chính)",
              "03 Inline Table-Valued Functions: fn_KhoiLuongGiaoVien, fn_DoiChieuDinhMucGV, fn_TienDoLopHocPhan",
              "03 Views: vw_ChiTietPhanCong, vw_LopChuaPhanCong, vw_ThoiKhoaBieu  |  08 Triggers AFTER kiểm soát toàn vẹn liên bảng"
          ], (248, 244, 248), (110, 45, 110))

    # DTO vertical bar on the right
    draw.rectangle([1164, 84, 1544, 924], fill=(230,234,230))
    draw.rectangle([1160, 80, 1540, 920], fill=(248, 250, 252), outline=(70, 90, 105), width=2)
    draw.rectangle([1160, 80, 1540, 118], fill=(70, 90, 105))
    draw.text((1178, 89), "ĐỐI TƯỢNG TRUYỀN DỮ LIỆU (DTO)", fill=(255,255,255), font=F_HEAD)
    draw.text((1178, 130), "14 tệp mô hình dữ liệu dùng chung", fill=(70, 90, 105), font=F_BOLD)
    draw.text((1178, 154), "(Không phải tầng xử lý tuần tự)", fill=(160, 60, 40), font=F_SMALL)
    dto_items = [
        "Phien (MaND, TenDangNhap, VaiTro)",
        "Khoa, BoMon, MonHoc",
        "GiaoVien, HocKy, PhongHoc",
        "LopChuyenNganh, LopHocPhan",
        "PhanCong, PhieuPhanCong",
        "LichGiangDay, MauTkbHocVien",
        "NguoiDung, QuanTriNangCao",
        "ThongKe (KPI, Báo cáo, Gợi ý)"
    ]
    cy = 190
    for it in dto_items:
        draw.text((1180, cy), "• " + it, fill=(30,30,30), font=F_BODY)
        cy += 28

    # Arrows between layers
    for y_top in [265, 470, 675]:
        draw.line([(580, y_top), (580, y_top+40)], fill=(50,50,50), width=3)
        draw.polygon([(580, y_top+40), (573, y_top+30), (587, y_top+30)], fill=(50,50,50))
        draw.line([(620, y_top+40), (620, y_top)], fill=(120,120,120), width=2)
        draw.polygon([(620, y_top), (614, y_top+10), (626, y_top+10)], fill=(120,120,120))

    # DTO arrows
    for y_mid in [170, 385, 590]:
        draw.line([(1110, y_mid), (1160, y_mid)], fill=(70,90,105), width=2)

    img.save(os.path.join(OUT_DIR, "Hinh_4_1_KienTruc_4Tang.png"))

build_erd()
build_relational_and_diagram("Hinh_1_2_MoHinhQuanHe_15Bang.png", "MÔ HÌNH DỮ LIỆU QUAN HỆ THỰC TẾ — HỆ THỐNG PHÂN CÔNG GIẢNG DẠY (15 BẢNG)", "RM")
build_relational_and_diagram("Hinh_3_1_DatabaseDiagram_15Bang.png", "SƠ ĐỒ DATABASE DIAGRAM MỨC VẬT LÝ — SQL SERVER PHANCONGGIANGDAY (15 BẢNG, 20 FK)", "DD")
build_arch()
print("4 diagrams generated successfully.")
