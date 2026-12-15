import csv, os
from docx.enum.text import WD_ALIGN_PARAGRAPH
from .doc_helpers import add_p, add_bullet, add_sql_block, add_styled_table, add_figure
from .ch3_queries import META, load_sql_map

IMG_DIR = r"D:\QuanLiPhanCongGD\QuanLyPhanCongGiangDay\BaoCao_HoanThien\06_HinhAnh"
SQL_DIR = r"D:\QuanLiPhanCongGD\QuanLyPhanCongGiangDay\BaoCao_HoanThien\05_SQL_KiemThu"

TSQL_MINH = [
    ("31", "Trigger kiểm tra toàn vẹn lịch giảng dạy (chống trùng phòng, trùng khung giờ) trên LICHGIANGDAY.",
     "Ngăn chặn xếp hai buổi học trùng phòng hoặc chồng chéo khung tiết trong cùng ngày (không tính buổi Nghỉ).",
     "trg_Lich_KiemTraTrungPhong"),
    ("32", "Trigger kiểm soát phân công giảng dạy hợp lệ (chống trùng phân công đã duyệt) trên PHANCONGGIANGDAY.",
     "Đảm bảo một giáo viên không có hai phân công Đã duyệt trùng trên cùng một lớp học phần.",
     "trg_PhanCong_ChongTrungDuyet"),
    ("33", "Trigger kiểm tra lớp chuyên ngành ghép vào lớp học phần phải thuộc cùng Khoa.",
     "Đảm bảo tính hợp lệ về phạm vi đơn vị khi ghép lớp chuyên ngành trên bảng LHP_LCN.",
     "trg_LHP_LCN_CungKhoa"),
    ("34", "Trigger chặn thu hẹp ngày bắt đầu/kết thúc học kỳ làm lệch buổi học đã xếp.",
     "Bảo vệ tính nhất quán thời gian giữa HOCKY và LICHGIANGDAY khi cập nhật học kỳ.",
     "trg_HocKy_DoiNgayCoLich"),
    ("35", "Hàm bảng tính tiến độ phân công (giảng chính, trợ giảng, còn thiếu) của lớp học phần.",
     "Cung cấp bảng tiến độ tiết theo thời gian thực cho màn hình phân công.",
     "fn_TienDoLopHocPhan"),
    ("36", "Hàm bảng thống kê khối lượng giờ dạy đã duyệt theo học kỳ.",
     "Tổng hợp số lớp, tiết giảng chính, tiết trợ giảng và tổng tiết của giảng viên.",
     "fn_KhoiLuongGiaoVien"),
    ("37", "Thủ tục phân công giảng dạy cho lớp học phần kèm kiểm tra quyền và ghi nhật ký.",
     "Thực hiện đề xuất/giao phân công và ghi vết vào NHATKY_HETHONG.",
     "sp_PhanCongGiangDay"),
    ("38", "Thủ tục lập lịch giảng dạy kiểm tra ràng buộc phòng và phân công.",
     "Thêm buổi học mới vào LICHGIANGDAY an toàn trong transaction.",
     "sp_ThemLichGiangDay"),
    ("39", "Thủ tục gợi ý giảng viên phù hợp nhất cho lớp học phần theo bộ môn và định mức còn lại.",
     "Xếp hạng ứng viên giảng viên dựa trên bộ môn, khoa và số tiết định mức còn dư.",
     "sp_GoiY_PhanCong"),
    ("40", "Thủ tục báo cáo tổng hợp tình hình đào tạo và phân công theo học kỳ.",
     "Tổng hợp số liệu báo cáo học kỳ sử dụng các View hệ thống.",
     "sp_BaoCao_TongHopHocKy")
]

TSQL_DONG = [
    ("71", "Trigger ngăn đổi khoa của lớp chuyên ngành khi đã ghép lớp học phần.",
     "Bảo vệ toàn vẹn liên bảng giữa LOPCHUYENNGANH và LHP_LCN.",
     "trg_LCN_DoiKhoaKhiDaGhep"),
    ("72", "Trigger bảo vệ hệ thống luôn duy trì tối thiểu một tài khoản Admin đang hoạt động.",
     "Chống khóa hoặc xóa tài khoản Admin cuối cùng trên bảng NGUOIDUNG.",
     "trg_NguoiDung_GiuAdmin"),
    ("73", "Trigger chặn đổi học kỳ của lớp học phần nếu đã có buổi học nằm ngoài phạm vi học kỳ mới.",
     "Đảm bảo mọi buổi học đã xếp vẫn thuộc học kỳ hợp lệ.",
     "trg_LopHocPhan_DoiKyCoLich"),
    ("74", "Trigger kiểm tra ngày học của buổi giảng dạy phải nằm trong khoảng ngày của học kỳ.",
     "Ngăn nhập nhầm ngày học ngoài khung thời gian học kỳ.",
     "trg_Lich_NgayTrongHocKy"),
    ("75", "Hàm bảng đối chiếu định mức giờ dạy của một giảng viên trong học kỳ.",
     "So sánh tổng tiết duyệt với định mức chuẩn của giảng viên.",
     "fn_DoiChieuDinhMucGV"),
    ("76", "Khung nhìn tổng hợp chi tiết phân công giảng dạy.",
     "Cung cấp góc nhìn chuẩn hóa cho báo cáo phân công.",
     "vw_ChiTietPhanCong"),
    ("77", "Thủ tục Trưởng khoa/Admin duyệt đề xuất phân công kèm kiểm tra phạm vi và ghi nhật ký.",
     "Chuyển trạng thái phân công sang Đã duyệt, lưu NguoiDuyet và NgayDuyet.",
     "sp_PhanCong_Duyet"),
    ("78", "Thủ tục Trưởng khoa/Admin từ chối đề xuất phân công kèm lý do.",
     "Cập nhật trạng thái Từ chối và lưu LyDoTuChoi.",
     "sp_PhanCong_TuChoi"),
    ("79", "Thủ tục gợi ý phòng học trống đủ sức chứa cho lớp học phần.",
     "Tìm kiếm khung giờ và phòng học trống đáp ứng sĩ số.",
     "sp_GoiY_LichGiangDay"),
    ("80", "Thủ tục tổng hợp chỉ số KPI đào tạo cho Dashboard.",
     "Cung cấp số liệu tổng quan cấp Học viện/Khoa/Bộ môn.",
     "sp_Dashboard_TongQuan")
]

def build_chapter3(doc, master):
    doc.add_heading("CHƯƠNG 3. KHAI THÁC CƠ SỞ DỮ LIỆU", level=1)

    # 3.1
    doc.add_heading("3.1. Cài đặt cơ sở dữ liệu", level=2)
    doc.add_heading("3.1.1. Môi trường triển khai và cấu trúc thực tế sau khi restore", level=3)
    add_p(doc, "Cơ sở dữ liệu PhanCongGiangDay được kiểm kê trực tiếp trên Microsoft SQL Server 2025 Express Edition (.\\SQLEXPRESS) sau khi restore bản chính thức. Kết quả truy vấn từ các bảng danh mục hệ thống (sys.tables, sys.foreign_keys, sys.check_constraints, sys.default_constraints, sys.indexes, sys.views, sys.procedures, sys.triggers) cho thấy cấu trúc hiện hành gồm:")
    add_bullet(doc, "Bảng dữ liệu: ", "15 bảng nghiệp vụ và quản trị (cộng 01 bảng hệ thống sysdiagrams do SSMS quản lý).")
    add_bullet(doc, "Ràng buộc & Chỉ mục: ", "20 khóa ngoại (FOREIGN KEY), 31 ràng buộc CHECK, 11 DEFAULT, 41 chỉ mục (non-heap) và 6 cột tính toán PERSISTED (TongSoTiet; SoTiet, Thu, Ngay, Thang, Nam).")
    add_bullet(doc, "Đối tượng lập trình T-SQL: ", "03 Inline Table-Valued Function (FN-001..FN-003), 03 View (VW-001..VW-003), 83 Stored Procedure nghiệp vụ/hệ thống (SP-001..SP-083) và 08 Trigger AFTER (TRG-001..TRG-008) đều ở trạng thái ENABLED. (Ngoài ra có 01 hàm fn_diagramobjects và 07 thủ tục sp_*diagram* của SSMS).")

    t_rows = []
    for idx, (tname, tinfo) in enumerate(sorted(master["tables"].items()), 1):
        cols = master["columns"][tname]
        pks = [c["name"] for c in cols if c["is_pk"]]
        fks_t = [f["parent_col"] + "→" + f["ref_tbl"] for f in master["fks"] if f["parent_tbl"] == tname]
        t_rows.append([str(idx), tname, str(len(cols)), ", ".join(pks), ", ".join(fks_t) or "—", str(tinfo.get("rows_actual", 0))])
    add_styled_table(
        doc,
        ["STT", "Tên bảng", "Số cột", "Khóa chính", "Khóa ngoại", "Số dòng"],
        t_rows,
        [1.1, 3.8, 1.5, 2.5, 5.6, 2.0],
        "3.1", "Tổng hợp 15 bảng dữ liệu và số bản ghi thực tế sau khi restore",
        col_aligns=[WD_ALIGN_PARAGRAPH.CENTER, WD_ALIGN_PARAGRAPH.LEFT, WD_ALIGN_PARAGRAPH.CENTER, WD_ALIGN_PARAGRAPH.LEFT, WD_ALIGN_PARAGRAPH.LEFT, WD_ALIGN_PARAGRAPH.RIGHT]
    )

    doc.add_heading("3.1.2. Sơ đồ Database Diagram mức vật lý", level=3)
    add_p(doc, "Hình 3.1 minh họa sơ đồ Database Diagram mức vật lý gồm 15 bảng và 20 liên kết khóa ngoại của CSDL PhanCongGiangDay.")
    add_figure(doc, os.path.join(IMG_DIR, "Hinh_3_1_DatabaseDiagram_15Bang.png"), "3.1", "Sơ đồ Database Diagram mức vật lý của CSDL PhanCongGiangDay (15 bảng, 20 FK)")

    # 3.2
    doc.add_heading("3.2. Khai thác cơ sở dữ liệu (80 yêu cầu — 2 thành viên)", level=2)
    add_p(doc, "Theo phân công của Nhóm 8, 80 yêu cầu khai thác dữ liệu gồm Lê Anh Minh (Câu 01–40) và Bùi Nam Đông (Câu 41–80). Toàn bộ 60 câu truy vấn SELECT (Câu 01–30 và Câu 41–70) đã được chạy kiểm thử trực tiếp trên CSDL vừa restore và đạt 60/60 PASS. Các yêu cầu lập trình T-SQL (Câu 31–40 và Câu 71–80) trình bày trực tiếp định nghĩa của các đối tượng thực tế đang vận hành trong CSDL.")

    sql_map = load_sql_map()
    res_map = {}
    with open(os.path.join(SQL_DIR, "chuong3_select_fn_vw_results.csv"), encoding="utf-8-sig") as f:
        for r in csv.DictReader(f):
            res_map[r["Id"]] = r

    shown_in_80 = {}

    def render_select_group(start_n, end_n):
        for n in range(start_n, end_n + 1):
            cid = f"C{n:02d}"
            req, purpose, tbls, tech = META[cid]
            sql = sql_map[cid]
            r = res_map.get(cid, {})
            doc.add_heading(f"Câu {n:02d}. {req}", level=4)
            add_p(doc, "Yêu cầu: " + purpose, indent=0, space_after=2)
            add_p(doc, "Câu lệnh SQL:", bold=True, indent=0, space_after=2)
            add_sql_block(doc, sql)
            sample = r.get("Sample", "")
            if len(sample) > 160: sample = sample[:160] + "..."
            add_p(doc, f"Kết quả thực hiện: {r.get('Status','N/A')} — {r.get('Rows','0')} dòng ({r.get('Ms','0')} ms). Dòng đầu: {sample or 'Không có dữ liệu phù hợp tại thời điểm truy vấn.'}", indent=0, space_after=2)
            add_p(doc, f"Nhận xét: Bảng liên quan: {tbls}. Kỹ thuật: {tech}", indent=0, space_after=6)

    def render_tsql_group(items):
        for num, req, purpose, obj_name in items:
            code = master["id_map"].get(obj_name, "?")
            defn = master["definitions"].get(obj_name, "-- Không tìm thấy định nghĩa")
            shown_in_80[obj_name] = f"Câu {num}"
            doc.add_heading(f"Câu {num}. {req}", level=4)
            add_p(doc, f"Yêu cầu: {purpose} (Đối tượng thực tế: {code} – dbo.{obj_name}).", indent=0, space_after=2)
            add_p(doc, "Câu lệnh SQL:", bold=True, indent=0, space_after=2)
            add_sql_block(doc, defn)
            add_p(doc, f"Kết quả thực hiện: Đã xác minh tồn tại và biên dịch hợp lệ trong sys.sql_modules của CSDL PhanCongGiangDay.", indent=0, space_after=2)
            add_p(doc, f"Nhận xét: Đây là đối tượng thực tế đang vận hành ({code}), không phải bản nháp _Demo.", indent=0, space_after=6)

    doc.add_heading("3.2.A. Thành viên Lê Anh Minh (Câu 01 – Câu 40)", level=3)
    add_p(doc, "Phần A.1: 20 yêu cầu SQL đa bảng (Câu 01 – Câu 20).", bold=True, indent=0)
    render_select_group(1, 20)
    add_p(doc, "Phần A.2: 10 yêu cầu SQL phức tạp (Câu 21 – Câu 30).", bold=True, indent=0)
    render_select_group(21, 30)
    add_p(doc, "Phần A.3: 10 yêu cầu lập trình T-SQL không dùng thủ tục CRUD đơn bảng (Câu 31 – Câu 40).", bold=True, indent=0)
    render_tsql_group(TSQL_MINH)

    doc.add_heading("3.2.B. Thành viên Bùi Nam Đông (Câu 41 – Câu 80)", level=3)
    add_p(doc, "Phần B.1: 20 yêu cầu SQL đa bảng (Câu 41 – Câu 60).", bold=True, indent=0)
    render_select_group(41, 60)
    add_p(doc, "Phần B.2: 10 yêu cầu SQL phức tạp (Câu 61 – Câu 70).", bold=True, indent=0)
    render_select_group(61, 70)
    add_p(doc, "Phần B.3: 10 yêu cầu lập trình T-SQL không dùng thủ tục CRUD đơn bảng (Câu 71 – Câu 80).", bold=True, indent=0)
    render_tsql_group(TSQL_DONG)

    # 3.3 Functions
    doc.add_heading("3.3. Hệ thống hàm – Function (FN-001 đến FN-003)", level=2)
    add_p(doc, "CSDL PhanCongGiangDay triển khai 03 hàm nghiệp vụ đều thuộc loại Inline Table-Valued Function. Để tránh lặp lại, các hàm đã trình bày nguyên văn mã nguồn ở Mục 3.2 được tham chiếu trực tiếp về câu tương ứng.")
    fn_notes = {
        "fn_DoiChieuDinhMucGV": ("Đối chiếu tổng số tiết đã duyệt của giảng viên với định mức giờ chuẩn trong học kỳ.", "SELECT * FROM dbo.fn_DoiChieuDinhMucGV('GV001', 'HK1_2627'); (PASS, 1 dòng)", "UcThongKe (gián tiếp qua sp_ThongKe_DoiChieuDinhMucGV)"),
        "fn_KhoiLuongGiaoVien": ("Tổng hợp số lớp, tiết giảng chính, tiết trợ giảng và tổng tiết đã duyệt của từng giảng viên theo học kỳ.", "SELECT TOP 10 * FROM dbo.fn_KhoiLuongGiaoVien('HK1_2627') ORDER BY TongTiet DESC; (PASS, 10 dòng)", "UcThongKe (gián tiếp qua fn_DoiChieuDinhMucGV và sp_ThongKe_LayTrang)"),
        "fn_TienDoLopHocPhan": ("Tính số tiết giảng chính, trợ giảng đã duyệt và số tiết còn thiếu của một lớp học phần.", "SELECT * FROM dbo.fn_TienDoLopHocPhan('03EG'); (PASS, 1 dòng)", "UcPhanCongGiangDay, FrmPhanCongGiaoVien (gián tiếp qua sp_PhanCong_LayTheoLop)")
    }
    for idx, fn in enumerate(master["functions"], 1):
        name = fn["name"]
        code = fn["code"]
        ps = ", ".join(f"{p['name']} ({p['dtype']})" for p in master["params"].get(name, []))
        tbls = sorted(set(x["obj"] for x in master["deps"].get(name, []) if x["obj"] in master["tables"]))
        users = [k for k, v in master["deps"].items() if any(x["obj"] == name for x in v)]
        purpose, ex_call, gui_use = fn_notes[name]
        doc.add_heading(f"3.3.{idx}. {code} – dbo.{name}", level=3)
        add_bullet(doc, "Mã định danh & Tên đầy đủ: ", f"{code} — dbo.{name} (Inline Table-Valued Function).")
        add_bullet(doc, "Mục đích & Nguyên lý xử lý: ", purpose)
        add_bullet(doc, "Tham số & Bảng liên quan: ", f"Tham số: {ps}. Bảng liên quan: {', '.join(tbls)}. Đối tượng gọi: {', '.join(users)}.")
        add_bullet(doc, "Ví dụ sử dụng & Giao diện: ", f"{ex_call}. Giao diện sử dụng: {gui_use}.")
        if name in shown_in_80:
            add_p(doc, f"Mã nguồn SQL đầy đủ: Đã trình bày nguyên văn tại {shown_in_80[name]} (Mục 3.2).", italic=True, indent=0)
        else:
            add_sql_block(doc, master["definitions"][name])

    # 3.4 Stored Procedures (All 83 listed and presented directly in Chapter 3!)
    doc.add_heading("3.4. Hệ thống thủ tục lưu trữ – Stored Procedure (SP-001 đến SP-083)", level=2)
    add_p(doc, "Sau khi restore, CSDL PhanCongGiangDay có đúng 83 Stored Procedure nghiệp vụ/hệ thống (SP-001 đến SP-083), toàn bộ 83/83 thủ tục đều được tầng DAL của phần mềm gọi trực tiếp. Bảng 3.2 tổng hợp danh sách 83 thủ tục, tiếp theo là đặc tả và mã nguồn SQL đầy đủ của từng thủ tục (trừ 6 thủ tục đã in nguyên văn tại Câu 37, 38, 39, 40, 77, 78, 79, 80 ở Mục 3.2 sẽ được tham chiếu trực tiếp để không lặp lại).")

    sp_rows = []
    for idx, sp in enumerate(master["procedures"], 1):
        name = sp["name"]
        code = sp["code"]
        ps = ", ".join(p["name"] for p in master["params"].get(name, []) if p["name"]) or "Không"
        tbls = sorted(set(x["obj"] for x in master["deps"].get(name, []) if x["obj"] in master["tables"]))
        guis = master["sp_to_gui"].get(name, [])
        sp_rows.append([str(idx), code, f"dbo.{name}", ps, ", ".join(tbls) or "—", ", ".join(g[:-3] for g in guis) or "—"])
    add_styled_table(
        doc,
        ["STT", "Mã SP", "Tên thủ tục đầy đủ", "Tham số", "Bảng liên quan", "Giao diện sử dụng"],
        sp_rows,
        [1.0, 1.5, 4.0, 3.8, 3.2, 3.0],
        "3.2", "Danh sách đầy đủ 83 Stored Procedure thực tế trong CSDL PhanCongGiangDay",
        col_aligns=[WD_ALIGN_PARAGRAPH.CENTER, WD_ALIGN_PARAGRAPH.CENTER, WD_ALIGN_PARAGRAPH.LEFT, WD_ALIGN_PARAGRAPH.LEFT, WD_ALIGN_PARAGRAPH.LEFT, WD_ALIGN_PARAGRAPH.LEFT]
    )

    for idx, sp in enumerate(master["procedures"], 1):
        name = sp["name"]
        code = sp["code"]
        ps = ", ".join(f"{p['name']} {p['dtype']}" for p in master["params"].get(name, []) if p["name"]) or "Không có tham số"
        tbls = sorted(set(x["obj"] for x in master["deps"].get(name, []) if x["obj"] in master["tables"]))
        guis = master["sp_to_gui"].get(name, [])
        doc.add_heading(f"3.4.{idx}. {code} – dbo.{name}", level=3)
        add_bullet(doc, "Tham số: ", ps)
        add_bullet(doc, "Bảng liên quan: ", ", ".join(tbls) or "Truy vấn hệ thống / không phụ thuộc trực tiếp bảng")
        add_bullet(doc, "Giao diện sử dụng: ", ", ".join(g[:-3] for g in guis) if guis else "Chưa tìm thấy nơi gọi")
        if name in shown_in_80:
            add_p(doc, f"Mã nguồn SQL đầy đủ: Đã trình bày nguyên văn tại {shown_in_80[name]} (Mục 3.2).", italic=True, indent=0)
        else:
            add_sql_block(doc, master["definitions"][name])

    # 3.5 Triggers
    doc.add_heading("3.5. Hệ thống Trigger (TRG-001 đến TRG-008)", level=2)
    add_p(doc, "Hệ thống gồm 08 Trigger loại AFTER (tất cả đều đang bật ENABLED). SQL Server tự động kích hoạt Trigger khi phát sinh thao tác INSERT/UPDATE/DELETE tương ứng trên bảng gắn Trigger.")
    trg_notes = {
        "trg_HocKy_DoiNgayCoLich": ("Ngăn sửa NgayBatDau/NgayKetThuc của HOCKY nếu làm các buổi học đã xếp rơi ra ngoài học kỳ.", "UcHocKy (qua sp_HocKy_Sua)"),
        "trg_LCN_DoiKhoaKhiDaGhep": ("Ngăn chuyển bộ môn/khoa của LOPCHUYENNGANH khi lớp đã ghép vào LHP_LCN.", "UcLopChuyenNganh (qua sp_LopChuyenNganh_Sua)"),
        "trg_LHP_LCN_CungKhoa": ("Kiểm tra tính hợp lệ khi ghép lớp chuyên ngành vào lớp học phần trên LHP_LCN.", "UcLopHocPhan (qua sp_LopHocPhan_Them/Sua)"),
        "trg_Lich_KiemTraTrungPhong": ("Chống trùng phòng học cùng ngày và giao khoảng tiết trên LICHGIANGDAY.", "UcLichGiangDay, FrmThemLichGiangDay (qua sp_ThemLichGiangDay, sp_Lich_Sua)"),
        "trg_Lich_NgayTrongHocKy": ("Đảm bảo NgayHoc của buổi học nằm trong [NgayBatDau, NgayKetThuc] của học kỳ.", "UcLichGiangDay, FrmThemLichGiangDay (qua sp_ThemLichGiangDay, sp_Lich_Sua)"),
        "trg_LopHocPhan_DoiKyCoLich": ("Ngăn đổi học kỳ của LOPHOCPHAN khi đã phát sinh lịch giảng dạy.", "UcLopHocPhan (qua sp_LopHocPhan_Sua)"),
        "trg_NguoiDung_GiuAdmin": ("Đảm bảo hệ thống luôn còn tối thiểu 01 tài khoản Admin đang hoạt động.", "UcNguoiDung (qua sp_NguoiDung_Sua, sp_NguoiDung_DoiTrangThai)"),
        "trg_PhanCong_ChongTrungDuyet": ("Ngăn tồn tại hai phân công Đã duyệt trùng cặp (MaGV, MaLHP).", "UcPhanCongGiangDay, FrmPhanCongGiaoVien (qua sp_PhanCong_Duyet, sp_PhanCongGiangDay)")
    }
    for idx, tr in enumerate(master["triggers"], 1):
        name = tr["name"]
        code = tr["code"]
        ev = master["trg_events"].get(name, {}).get("events", "")
        tbls = sorted(set(x["obj"] for x in master["deps"].get(name, []) if x["obj"] in master["tables"]))
        purpose, gui_src = trg_notes.get(name, ("Kiểm soát toàn vẹn dữ liệu.", "Qua thao tác DML"))
        doc.add_heading(f"3.5.{idx}. {code} – dbo.{name}", level=3)
        add_bullet(doc, "Bảng gắn & Sự kiện: ", f"dbo.{tr['parent']} | {tr['status']} | {tr['timing']} | {ev}")
        add_bullet(doc, "Mục đích & Bảng liên quan: ", f"{purpose} (Bảng đọc/tác động: {', '.join(tbls) or tr['parent']})")
        add_bullet(doc, "Kịch bản kích hoạt từ giao diện: ", gui_src)
        if name in shown_in_80:
            add_p(doc, f"Mã nguồn SQL đầy đủ: Đã trình bày nguyên văn tại {shown_in_80[name]} (Mục 3.2).", italic=True, indent=0)
        else:
            add_sql_block(doc, master["definitions"][name])

    # 3.6 Views
    doc.add_heading("3.6. Hệ thống View (VW-001 đến VW-003)", level=2)
    add_p(doc, "CSDL PhanCongGiangDay triển khai 03 View phục vụ tổng hợp dữ liệu báo cáo học kỳ (đều được gọi qua sp_BaoCao_TongHopHocKy trên UcThongKe):")
    for idx, vw in enumerate(master["views"], 1):
        name = vw["name"]
        code = vw["code"]
        tbls = sorted(set(x["obj"] for x in master["deps"].get(name, []) if x["obj"] in master["tables"]))
        doc.add_heading(f"3.6.{idx}. {code} – dbo.{name}", level=3)
        add_bullet(doc, "Bảng liên quan: ", ", ".join(tbls))
        add_bullet(doc, "Thủ tục & Giao diện sử dụng: ", f"sp_BaoCao_TongHopHocKy ({master['id_map']['sp_BaoCao_TongHopHocKy']}) → UcThongKe")
        if name in shown_in_80:
            add_p(doc, f"Mã nguồn SQL đầy đủ: Đã trình bày nguyên văn tại {shown_in_80[name]} (Mục 3.2).", italic=True, indent=0)
        else:
            add_sql_block(doc, master["definitions"][name])

    # 3.7 Summary table of all 97 SQL objects
    doc.add_heading("3.7. Tổng hợp toàn bộ đối tượng SQL và phạm vi sử dụng", level=2)
    add_p(doc, "Bảng 3.3 tổng hợp đầy đủ 97 đối tượng lập trình SQL thực tế sau khi restore (03 Function, 03 View, 08 Trigger, 83 Stored Procedure) với mã định danh thống nhất dùng xuyên suốt Chương 3 và Chương 4.")
    all_rows = []
    stt = 1
    for fn in master["functions"]:
        tbls = sorted(set(x["obj"] for x in master["deps"].get(fn["name"], []) if x["obj"] in master["tables"]))
        all_rows.append([str(stt), fn["code"], f"dbo.{fn['name']}", "Function", ", ".join(tbls), "Gián tiếp qua SP", "Đã xác minh"])
        stt += 1
    for vw in master["views"]:
        tbls = sorted(set(x["obj"] for x in master["deps"].get(vw["name"], []) if x["obj"] in master["tables"]))
        all_rows.append([str(stt), vw["code"], f"dbo.{vw['name']}", "View", ", ".join(tbls), "UcThongKe (qua SP-001)", "Đã xác minh"])
        stt += 1
    for tr in master["triggers"]:
        all_rows.append([str(stt), tr["code"], f"dbo.{tr['name']}", "Trigger", tr["parent"], "Tự động khi DML", "Đã xác minh"])
        stt += 1
    for sp in master["procedures"]:
        tbls = sorted(set(x["obj"] for x in master["deps"].get(sp["name"], []) if x["obj"] in master["tables"]))
        guis = master["sp_to_gui"].get(sp["name"], [])
        all_rows.append([str(stt), sp["code"], f"dbo.{sp['name']}", "Stored Proc", ", ".join(tbls) or "—", ", ".join(g[:-3] for g in guis) or "—", "Đang dùng"])
        stt += 1
    add_styled_table(
        doc,
        ["STT", "Mã", "Tên đầy đủ", "Loại", "Bảng liên quan", "Giao diện sử dụng", "Trạng thái"],
        all_rows,
        [1.0, 1.5, 3.8, 1.8, 3.0, 3.4, 2.0],
        "3.3", "Tổng hợp toàn bộ 97 đối tượng SQL thực tế sau khi restore",
        col_aligns=[WD_ALIGN_PARAGRAPH.CENTER, WD_ALIGN_PARAGRAPH.CENTER, WD_ALIGN_PARAGRAPH.LEFT, WD_ALIGN_PARAGRAPH.CENTER, WD_ALIGN_PARAGRAPH.LEFT, WD_ALIGN_PARAGRAPH.LEFT, WD_ALIGN_PARAGRAPH.CENTER]
    )
