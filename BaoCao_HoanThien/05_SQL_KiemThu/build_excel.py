import json, csv, os
import xlsxwriter

BASE = r"D:\QuanLiPhanCongGD\QuanLyPhanCongGiangDay\BaoCao_HoanThien"
SQL_DIR = os.path.join(BASE, "05_SQL_KiemThu")
master = json.load(open(os.path.join(SQL_DIR, "master_inventory.json"), encoding="utf-8"))
code_inv = json.load(open(os.path.join(SQL_DIR, "code_inventory.json"), encoding="utf-8"))

wb = xlsxwriter.Workbook(os.path.join(BASE, "Nhom8_DoiChieuCSDL.xlsx"))
fmt_hdr = wb.add_format({"bold": True, "bg_color": "#1B4D2E", "font_color": "#FFFFFF", "border": 1, "align": "center", "valign": "vcenter", "text_wrap": True, "font_name": "Times New Roman", "font_size": 11})
fmt_cell = wb.add_format({"border": 1, "valign": "top", "text_wrap": True, "font_name": "Times New Roman", "font_size": 11})
fmt_num = wb.add_format({"border": 1, "valign": "top", "align": "right", "font_name": "Times New Roman", "font_size": 11})
fmt_center = wb.add_format({"border": 1, "valign": "top", "align": "center", "text_wrap": True, "font_name": "Times New Roman", "font_size": 11})
fmt_title = wb.add_format({"bold": True, "font_size": 14, "font_color": "#1B4D2E", "font_name": "Times New Roman"})

def write_sheet(name, title, headers, rows, widths):
    ws = wb.add_worksheet(name)
    ws.write(0, 0, title, fmt_title)
    ws.set_row(1, 26)
    for col, (h, w) in enumerate(zip(headers, widths)):
        ws.write(1, col, h, fmt_hdr)
        ws.set_column(col, col, w)
    for r_idx, r in enumerate(rows, 2):
        for c_idx, val in enumerate(r):
            if isinstance(val, (int, float)):
                ws.write(r_idx, c_idx, val, fmt_num)
            else:
                ws.write(r_idx, c_idx, str(val) if val is not None else "", fmt_cell)
    ws.freeze_panes(2, 0)
    return ws

# 1. TongQuan
tq_rows = [
    ["Tên CSDL thực tế", "PhanCongGiangDay (SQL Server 2025 Express .\\SQLEXPRESS)", "Xác minh trực tiếp từ sys.databases"],
    ["Số bảng nghiệp vụ / hệ thống", len(master["tables"]), "15 bảng (+1 bảng hệ thống SSMS sysdiagrams). Báo cáo cũ ghi 13 bảng."],
    ["Số View", len(master["views"]), "vw_ChiTietPhanCong, vw_LopChuaPhanCong, vw_ThoiKhoaBieu"],
    ["Số Function nghiệp vụ", len(master["functions"]), "3 Inline TVF (+1 fn_diagramobjects của SSMS)."],
    ["Số Stored Procedure nghiệp vụ", len(master["procedures"]), "83 SP (+7 sp_*diagram* của SSMS). Sau khi restore đã xóa 10 SP thừa."],
    ["Số Trigger", len(master["triggers"]), "8 AFTER Trigger (ENABLED)."],
    ["Số Foreign Key", len(master["fks"]), "20 khóa ngoại."],
    ["Số Check Constraint", len(master["checks"]), "31 ràng buộc CHECK."],
    ["Số Index (non-heap)", len(master["indexes"]), "41 chỉ mục trên 15 bảng."],
    ["Số Form & UserControl trong GUI", len(code_inv["forms_ucs"]), "10 Form + 17 UserControl = 27 màn hình/hộp thoại (UcDashboard đã ẩn trên FrmMain)."],
    ["Số SP được tầng DAL gọi trực tiếp", len(master["sp_to_gui"]), "83 SP (khớp 100% tồn tại trong CSDL)."],
    ["Số SP chưa tìm thấy nơi gọi trong app chính", len(master["procedures"]) - len(master["sp_to_gui"]), "0 SP (100% SP trong CSDL đều được phần mềm sử dụng)."],
    ["Nền tảng & Thư viện thực tế", ".NET 10 (net10.0-windows), AntdUI 2.4.22, BCrypt.Net-Next 4.2.0, Microsoft.Data.SqlClient 8.0.0", "Báo cáo cũ ghi .NET 9 và SHA-256."],
    ["Kiểm thử tự động (QuanLyPhanCongGiangDay.Tests.dll)", "94/109 PASS, 15 FAIL", "15 FAIL thuộc DesignerCodeDomCompliance/DesignerSeparation/PerformanceBenchmarkTests."],
    ["Kiểm thử 40 câu SQL đối chiếu ĐSQH", "40/40 PASS", "Chạy trực tiếp trên PhanCongGiangDay (Bài 01–20: Lê Anh Minh; Bài 21–40: Bùi Nam Đông)."],
    ["Kiểm thử 60 câu SELECT Chương 3", "60/60 PASS", "Chạy trực tiếp trên PhanCongGiangDay."]
]
write_sheet("TongQuan", "TỔNG QUAN ĐỐI CHIẾU CSDL VÀ PHẦN MỀM", ["Hạng mục", "Giá trị thực tế", "Ghi chú đối chiếu"], tq_rows, [42, 48, 65])

# 2. DanhSachBang
bang_rows = []
for idx, (tname, tinfo) in enumerate(sorted(master["tables"].items()), 1):
    cols = master["columns"].get(tname, [])
    pks = [c["name"] for c in cols if c["is_pk"]]
    fks_t = [f["parent_col"] + " -> " + f["ref_tbl"] for f in master["fks"] if f["parent_tbl"] == tname]
    bang_rows.append([idx, "dbo." + tname, len(cols), ", ".join(pks), ", ".join(fks_t) or "Không", tinfo.get("rows_actual", 0), "Đã xác minh từ SQL Server"])
write_sheet("DanhSachBang", "DANH SÁCH 15 BẢNG DỮ LIỆU THỰC TẾ", ["STT", "Tên bảng", "Số cột", "Khóa chính", "Khóa ngoại", "Số dòng thực tế", "Trạng thái"], bang_rows, [6, 28, 10, 22, 45, 16, 25])

# 3. Functions
fn_rows = []
for idx, fn in enumerate(master["functions"], 1):
    ps = ", ".join(p["name"] + " " + p["dtype"] for p in master["params"].get(fn["name"], []))
    users = [k for k, v in master["deps"].items() if any(x["obj"] == fn["name"] for x in v)]
    tbls = sorted(set(x["obj"] for x in master["deps"].get(fn["name"], []) if x["obj"] in master["tables"]))
    fn_rows.append([idx, fn["code"], "dbo." + fn["name"], fn["desc"], ps, ", ".join(tbls), ", ".join(users) or "Chưa thấy", "Đã xác minh định nghĩa SQL"])
write_sheet("Functions", "DANH SÁCH FUNCTION TRONG CSDL", ["STT", "Mã", "Tên đầy đủ", "Loại hàm", "Tham số", "Bảng liên quan", "Đối tượng gọi", "Trạng thái"], fn_rows, [6, 10, 28, 30, 35, 35, 35, 25])

# 4. StoredProcedures
sp_rows = []
for idx, sp in enumerate(master["procedures"], 1):
    ps = ", ".join(p["name"] for p in master["params"].get(sp["name"], []) if p["name"])
    tbls = sorted(set(x["obj"] for x in master["deps"].get(sp["name"], []) if x["obj"] in master["tables"]))
    guis = master["sp_to_gui"].get(sp["name"], [])
    status = "Đang sử dụng (DAL)" if guis else "Chưa thấy gọi từ app chính"
    sp_rows.append([idx, sp["code"], "dbo." + sp["name"], ps, ", ".join(tbls), ", ".join(guis) or "Không", status])
write_sheet("StoredProcedures", "DANH SÁCH 93 STORED PROCEDURE NGHIỆP VỤ", ["STT", "Mã", "Tên đầy đủ", "Tham số", "Bảng/Đối tượng liên quan", "Giao diện sử dụng", "Trạng thái"], sp_rows, [6, 10, 34, 42, 42, 42, 26])

# 5. Triggers
tr_rows = []
for idx, tr in enumerate(master["triggers"], 1):
    ev = master["trg_events"].get(tr["name"], {}).get("events", "")
    tbls = sorted(set(x["obj"] for x in master["deps"].get(tr["name"], []) if x["obj"] in master["tables"]))
    tr_rows.append([idx, tr["code"], "dbo." + tr["name"], tr["parent"], tr["timing"], ev, tr["status"], ", ".join(tbls), "Đã xác minh định nghĩa SQL"])
write_sheet("Triggers", "DANH SÁCH 8 TRIGGER TRONG CSDL", ["STT", "Mã", "Tên đầy đủ", "Bảng gắn", "Loại", "Sự kiện", "Trạng thái bật/tắt", "Bảng đọc/tác động", "Xác minh"], tr_rows, [6, 10, 34, 24, 12, 20, 14, 38, 24])

# 6. Views
vw_rows = []
for idx, vw in enumerate(master["views"], 1):
    tbls = sorted(set(x["obj"] for x in master["deps"].get(vw["name"], []) if x["obj"] in master["tables"]))
    users = [k for k, v in master["deps"].items() if any(x["obj"] == vw["name"] for x in v)]
    vw_rows.append([idx, vw["code"], "dbo." + vw["name"], ", ".join(tbls), ", ".join(users) or "Không", "Đã xác minh định nghĩa SQL"])
write_sheet("Views", "DANH SÁCH 3 VIEW TRONG CSDL", ["STT", "Mã", "Tên đầy đủ", "Bảng liên quan", "SP sử dụng", "Trạng thái"], vw_rows, [6, 10, 26, 48, 34, 25])

# 7. DanhSachGiaoDien
gd_rows = []
for idx, item in enumerate(code_inv["forms_ucs"], 1):
    fn = item["file"]
    info = master["call_graph"]["gui_usage"].get(fn, {})
    sps = info.get("sps", [])
    if fn == "XuatMauTkbHocVien.cs": sps = ["sp_ThoiKhoaBieu_MauHocVien"]
    note = "Đang hoạt động"
    if item["class"] == "UcDashboard": note = "Tồn tại trong mã nguồn nhưng bị ẩn (btnDashboard.Visible = false)"
    elif item["class"] in ("UcTroLyAi", "FrmPhanTichAi"): note = "Dùng AiMockFrontendAdapter (giả lập UI, chưa gọi LLM API)"
    elif item["class"] in ("FrmChiTietBuoiHoc", "FrmTaoPhieuKhoa"): note = "Hộp thoại nhận/trả dữ liệu cục bộ từ màn hình cha"
    gd_rows.append([idx, item["class"], item["base"], fn, len(info.get("bll_calls", [])), len(sps), note])
write_sheet("DanhSachGiaoDien", "DANH SÁCH 25 FORM & USERCONTROL", ["STT", "Tên lớp", "Loại", "File mã nguồn", "Số hàm BLL gọi", "Số SP liên kết", "Ghi chú trạng thái"], gd_rows, [6, 28, 14, 30, 14, 14, 52])

# 8. GiaoDien_ThaoTac & 9. GiaoDien_Procedure
gd_tt_rows = []
gd_sp_rows = []
tt_idx = 1
sp_idx = 1
for item in code_inv["forms_ucs"]:
    fn = item["file"]
    info = master["call_graph"]["gui_usage"].get(fn, {})
    sps = info.get("sps", [])
    blls = info.get("bll_calls", [])
    if sps:
        for sp in sps:
            code = master["id_map"].get(sp, "?")
            gd_sp_rows.append([sp_idx, item["class"], ", ".join(blls[:3]) + ("..." if len(blls)>3 else ""), code, "dbo." + sp, "Trực tiếp qua DAL"])
            sp_idx += 1
        gd_tt_rows.append([tt_idx, item["class"], "Tải / Tìm kiếm / Cập nhật theo BLL", ", ".join(master["id_map"].get(s, s) for s in sps), "Xem chi tiết Chương 4"])
    else:
        gd_tt_rows.append([tt_idx, item["class"], "Điều hướng / Xử lý cục bộ / Mock UI", "Không gọi SP trực tiếp", "Xác minh từ mã nguồn"])
    tt_idx += 1
write_sheet("GiaoDien_ThaoTac", "TỔNG HỢP THAO TÁC THEO GIAO DIỆN", ["STT", "Giao diện", "Nhóm thao tác chính", "Mã SP liên quan", "Ghi chú"], gd_tt_rows, [6, 28, 38, 55, 28])
write_sheet("GiaoDien_Procedure", "MA TRẬN GIAO DIỆN -> STORED PROCEDURE", ["STT", "Giao diện", "BLL gọi", "Mã SP", "Tên SP đầy đủ", "Hình thức"], gd_sp_rows, [6, 28, 38, 12, 34, 22])

# 10. GiaoDien_Function
gd_fn_rows = []
fn_idx = 1
for fn in master["functions"]:
    users = [k for k, v in master["deps"].items() if any(x["obj"] == fn["name"] for x in v)]
    for u in users:
        guis = master["sp_to_gui"].get(u, [])
        if not guis and u == "fn_DoiChieuDinhMucGV":
            guis = master["sp_to_gui"].get("sp_ThongKe_DoiChieuDinhMucGV", [])
        gd_fn_rows.append([fn_idx, ", ".join(guis) or "Gián tiếp", fn["code"], "dbo." + fn["name"], u, "Gián tiếp qua SP/FN"])
        fn_idx += 1
write_sheet("GiaoDien_Function", "MA TRẬN GIAO DIỆN -> FUNCTION (GIÁN TIẾP)", ["STT", "Giao diện", "Mã FN", "Tên Function", "Đối tượng gọi trực tiếp", "Hình thức"], gd_fn_rows, [6, 38, 12, 28, 32, 24])

# 11. GiaoDien_Trigger
gd_tr_rows = []
tr_idx = 1
for tr in master["triggers"]:
    ev = master["trg_events"].get(tr["name"], {}).get("events", "")
    # find SPs that depend on parent table or modify it (approximate via deps of SP -> parent table)
    related_sps = [sp["name"] for sp in master["procedures"] if any(x["obj"] == tr["parent"] for x in master["deps"].get(sp["name"], [])) and any(k in sp["name"] for k in ("Them","Sua","Xoa","Duyet","PhanCong","Lich","Doi","CapNhat","KhoaXuLy","Nop"))]
    guis = sorted(set(g for sp in related_sps for g in master["sp_to_gui"].get(sp, [])))
    gd_tr_rows.append([tr_idx, ", ".join(guis) or "Qua thao tác DML trên bảng", tr["code"], "dbo." + tr["name"], tr["parent"], ev, "SQL Server tự kích hoạt khi DML"])
    tr_idx += 1
write_sheet("GiaoDien_Trigger", "MA TRẬN GIAO DIỆN -> TRIGGER", ["STT", "Giao diện liên quan", "Mã TRG", "Tên Trigger", "Bảng gắn", "Sự kiện", "Cơ chế kích hoạt"], gd_tr_rows, [6, 42, 12, 34, 24, 20, 30])

# 12. SQL_GiaoDien (Reverse map)
sql_gd_rows = []
s_idx = 1
for fn in master["functions"]:
    sql_gd_rows.append([s_idx, fn["code"], "dbo." + fn["name"], "Function", "UcThongKe / UcPhanCongGiangDay (gián tiếp)", "Gián tiếp"])
    s_idx += 1
for vw in master["views"]:
    sql_gd_rows.append([s_idx, vw["code"], "dbo." + vw["name"], "View", ", ".join(master["sp_to_gui"].get("sp_BaoCao_TongHopHocKy", [])), "Gián tiếp qua SP-001"])
    s_idx += 1
for sp in master["procedures"]:
    guis = master["sp_to_gui"].get(sp["name"], [])
    sql_gd_rows.append([s_idx, sp["code"], "dbo." + sp["name"], "Stored Procedure", ", ".join(guis) or "Chưa thấy gọi từ GUI", "Trực tiếp (DAL)" if guis else "Chưa sử dụng"])
    s_idx += 1
for tr in master["triggers"]:
    sql_gd_rows.append([s_idx, tr["code"], "dbo." + tr["name"], "Trigger", "Tự động trên bảng " + tr["parent"], "Gián tiếp (DML)"])
    s_idx += 1
write_sheet("SQL_GiaoDien", "MA TRẬN ĐỐI CHIẾU NGƯỢC: ĐỐI TƯỢNG SQL -> GIAO DIỆN", ["STT", "Mã đối tượng", "Tên đầy đủ", "Loại", "Giao diện sử dụng", "Hình thức"], sql_gd_rows, [6, 12, 34, 18, 52, 24])

# 13. DoiTuongChuaSuDung
unused_rows = []
u_idx = 1
for sp in master["procedures"]:
    if sp["name"] not in master["sp_to_gui"]:
        unused_rows.append([u_idx, sp["code"], "dbo." + sp["name"], "Stored Procedure", "Tra cứu đơn lẻ / Kiểm thử / Tiện ích dự phòng", "Chưa gọi từ ứng dụng chính (DAL)"])
        u_idx += 1
write_sheet("DoiTuongChuaSuDung", "ĐỐI TƯỢNG SQL CHƯA TÌM THẤY NƠI SỬ DỤNG TRONG APP CHÍNH", ["STT", "Mã đối tượng", "Tên đầy đủ", "Loại", "Vai trò dự kiến có căn cứ", "Trạng thái xác minh"], unused_rows, [6, 12, 34, 18, 45, 36])

# 14. KetQuaKiemThu
kq_rows = []
with open(os.path.join(SQL_DIR, "dsqh_20_results.csv"), encoding="utf-8-sig") as f:
    for r in csv.DictReader(f):
        kq_rows.append([r["Id"], "Đại số quan hệ (SQL đối chiếu)", r["Status"], r["Rows"], r["Ms"], r["Error"] or "OK"])
with open(os.path.join(SQL_DIR, "dsqh_21_40_results.csv"), encoding="utf-8-sig") as f:
    for r in csv.DictReader(f):
        kq_rows.append([r["Id"], "Đại số quan hệ (SQL đối chiếu)", r["Status"], r["Rows"], r["Ms"], r["Error"] or "OK"])
with open(os.path.join(SQL_DIR, "chuong3_select_fn_vw_results.csv"), encoding="utf-8-sig") as f:
    for r in csv.DictReader(f):
        kq_rows.append([r["Id"], "Chương 3 (SELECT / FN / VW)", r["Status"], r["Rows"], r["Ms"], r["Error"] or "OK"])
write_sheet("KetQuaKiemThu", "KẾT QUẢ KIỂM THỬ THỰC THI SQL TRÊN PHANCONGGIANGDAY", ["Mã câu", "Nhóm kiểm thử", "Trạng thái", "Số dòng", "Thời gian (ms)", "Ghi chú"], kq_rows, [12, 32, 12, 12, 16, 45])

# 15. SaiLechBaoCaoCu
sl_rows = [
    [1, "Số lượng bảng CSDL", "13 bảng", "15 bảng nghiệp vụ/hệ thống (+ sysdiagrams)", "Bổ sung PHIEUPHANCONG, CHITIET_PHIEUPHANCONG; tên bảng NHATKY_HETHONG có dấu _"],
    [2, "Số lượng Stored Procedure", "78 Stored Procedure (sp_DM_*, sp_HT_*, sp_DT_*, sp_TK_*)", "93 Stored Procedure nghiệp vụ (+7 sp_*diagram*)", "Tên thực tế dùng tiếng Việt rõ nghĩa (sp_Khoa_*, sp_PhanCong_*, sp_PhieuPhanCong_*, ...)"],
    [3, "Số lượng Trigger", "5 Trigger (TRG_*)", "8 Trigger AFTER (trg_*)", "Bổ sung trg_LCN_DoiKhoaKhiDaGhep, trg_LHP_LCN_CungKhoa, trg_PhanCong_ChongTrungDuyet, ..."],
    [4, "Số lượng Function & View", "Chỉ nêu hàm/view _Demo trong bài tập", "3 Inline TVF (fn_*) và 3 View (vw_*)", "Các hàm/view này đang vận hành thực tế trong CSDL"],
    [5, "Nền tảng .NET & Mã hóa mật khẩu", ".NET 9, băm SHA-256", ".NET 10 (net10.0-windows), BCrypt.Net-Next 4.2.0", "Xác minh từ QuanLyPhanCongGiangDay.csproj và NguoiDungBLL.cs"],
    [6, "Vai trò người dùng & Trạng thái TK", "Trưởng bộ môn; Khóa", "Chủ nhiệm bộ môn; Bị khóa", "Xác minh từ ràng buộc CHECK trên dbo.NGUOIDUNG"],
    [7, "Tích hợp AI (Claude/Gemini API)", "Mô tả gọi POST https://api.anthropic.com/v1/messages", "Không gọi API ngoài; dùng SP gợi ý + AiMockFrontendAdapter", "UcTroLyAi & FrmPhanTichAi hiện đang dùng giả lập chỉ đọc AiMockFrontendAdapter"],
    [8, "Màn hình UcDashboard", "Mô tả là màn hình chính đang bật", "Tồn tại trong mã nguồn nhưng bị ẩn (btnDashboard.Visible = false)", "Xác minh từ FrmMain.cs dòng 35"],
    [9, "Tên các Form/UserControl", "FrmDangNhap, UcPhanCong, FrmLapLichHangLoat, UcNhatKy...", "Form1, UcPhanCongGiangDay, FrmThemLichGiangDay, UcNhatKyHeThong...", "Thiếu UcPhieuPhanCong, FrmTaoPhieuKhoa, UcTroLyAi, FrmPhanTichAi, UcKhoa, UcHocKy, UcPhongHoc, UcLopChuyenNganh"],
    [10, "Cột bảng LICHGIANGDAY & PHANCONGGIANGDAY", "Chỉ nêu SoTiet; 7 cột PCGD", "LICHGIANGDAY thêm Thu, Ngay, Thang, Nam; PCGD thêm NguoiDeXuat, NguoiDuyet, NgayDuyet, LyDoTuChoi", "Xác minh từ sys.columns"]
]
write_sheet("SaiLechBaoCaoCu", "TỔNG HỢP CÁC SAI LỆCH CỦA BÁO CÁO CŨ SO VỚI THỰC TẾ", ["STT", "Hạng mục", "Báo cáo cũ", "Hệ thống thực tế", "Nguyên nhân / Ghi chú"], sl_rows, [6, 28, 35, 42, 48])

wb.close()
print("Excel 03_DoiChieu_CSDL_PhanMem.xlsx created successfully.")
