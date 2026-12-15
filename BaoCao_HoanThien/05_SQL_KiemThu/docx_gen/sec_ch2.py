import csv, os
from docx.enum.text import WD_ALIGN_PARAGRAPH
from .doc_helpers import add_p, add_bullet, add_sql_block, add_plain_expr, add_styled_table

SQL_DIR = r"D:\QuanLiPhanCongGD\QuanLyPhanCongGiangDay\BaoCao_HoanThien\05_SQL_KiemThu"

PROBLEMS_1_20 = [
    (1, "Liệt kê mã giảng viên, họ tên, học vị và tên bộ môn của các giảng viên đang giảng dạy thuộc Khoa Công nghệ thông tin & Truyền thông (CNTT-TT).",
     "GIAOVIEN, BOMON, KHOA",
     "GIAOVIEN(MaGV, HoTen, HocVi, TrangThai, MaBM); BOMON(MaBM, TenBM, MaKhoa); KHOA(MaKhoa)",
     "KQ ← π_{MaGV, HoTen, HocVi, TenBM}(σ_{TrangThai='Đang giảng dạy' ∧ MaKhoa='CNTT-TT'}(GIAOVIEN ⋈ BOMON ⋈ KHOA))",
     "Bước 1: Kết tự nhiên GIAOVIEN ⋈ BOMON theo MaBM và tiếp tục kết với KHOA theo MaKhoa. Bước 2: Dùng phép chọn σ lọc các giảng viên đang giảng dạy thuộc Khoa CNTT-TT. Bước 3: Chiếu π lấy 4 thuộc tính kết quả (ngữ nghĩa tập hợp tự khử trùng, tương ứng SELECT DISTINCT trong SQL).",
     "SELECT DISTINCT gv.MaGV, gv.HoTen, gv.HocVi, bm.TenBM\nFROM dbo.GIAOVIEN gv\nJOIN dbo.BOMON bm ON gv.MaBM = bm.MaBM\nJOIN dbo.KHOA k ON bm.MaKhoa = k.MaKhoa\nWHERE gv.TrangThai = N'Đang giảng dạy' AND k.MaKhoa = 'CNTT-TT';"),

    (2, "Liệt kê các lớp học phần đang mở trong học kỳ HK1_2627 kèm tên môn học, số tín chỉ, tổng số tiết và tên học kỳ.",
     "LOPHOCPHAN, MONHOC, HOCKY",
     "LOPHOCPHAN(MaLHP, TrangThai, MaMH, MaHK); MONHOC(MaMH, TenMH, SoTinChi, TongSoTiet); HOCKY(MaHK, TenHK, NamHoc)",
     "KQ ← π_{MaLHP, TenMH, SoTinChi, TongSoTiet, TenHK, NamHoc}(σ_{MaHK='HK1_2627' ∧ TrangThai='Đang mở'}(LOPHOCPHAN ⋈ MONHOC ⋈ HOCKY))",
     "Bước 1: Kết tự nhiên LOPHOCPHAN với MONHOC theo MaMH và HOCKY theo MaHK. Bước 2: Chọn các dòng có MaHK='HK1_2627' và TrangThai='Đang mở'. Bước 3: Chiếu lấy thông tin lớp học phần, môn học và học kỳ.",
     "SELECT DISTINCT hp.MaLHP, mh.TenMH, mh.SoTinChi, mh.TongSoTiet, hk.TenHK, hk.NamHoc\nFROM dbo.LOPHOCPHAN hp\nJOIN dbo.MONHOC mh ON hp.MaMH = mh.MaMH\nJOIN dbo.HOCKY hk ON hp.MaHK = hk.MaHK\nWHERE hp.MaHK = 'HK1_2627' AND hp.TrangThai = N'Đang mở';"),

    (3, "Tìm các phòng học có sức chứa lớn hơn hoặc bằng sĩ số tối đa của lớp học phần 03EG (Cơ sở dữ liệu).",
     "PHONGHOC, LOPHOCPHAN",
     "PHONGHOC(MaPhong, TenPhong, SucChua, Toa); LOPHOCPHAN(MaLHP, SiSoToiDa)",
     "LHP03 ← σ_{MaLHP='03EG'}(LOPHOCPHAN)\nKQ ← π_{MaPhong, TenPhong, SucChua, Toa, SiSoToiDa}(PHONGHOC ⋈_{SucChua ≥ SiSoToiDa} LHP03)",
     "Bước 1: Chọn bộ của lớp học phần 03EG lưu vào LHP03. Bước 2: Kết điều kiện (theta-join) PHONGHOC với LHP03 theo điều kiện SucChua ≥ SiSoToiDa. Bước 3: Chiếu lấy danh sách phòng đạt chuẩn sức chứa.",
     "SELECT DISTINCT ph.MaPhong, ph.TenPhong, ph.SucChua, ph.Toa, hp.SiSoToiDa\nFROM dbo.PHONGHOC ph\nJOIN dbo.LOPHOCPHAN hp ON ph.SucChua >= hp.SiSoToiDa\nWHERE hp.MaLHP = '03EG';"),

    (4, "Tìm danh sách giảng viên thuộc đúng bộ môn phụ trách môn học Trí tuệ nhân tạo (02AB) bằng tích Đề-các kết hợp chọn và chiếu.",
     "GIAOVIEN, MONHOC",
     "GIAOVIEN(MaGV, HoTen, HocVi, MaBM); MONHOC(MaMH, TenMH, MaBM)",
     "T ← GIAOVIEN × σ_{MaMH='02AB'}(MONHOC)\nKQ ← π_{MaGV, HoTen, HocVi, TenMH}(σ_{GIAOVIEN.MaBM = MONHOC.MaBM}(T))",
     "Bước 1: Lọc môn 02AB từ MONHOC rồi lấy tích Đề-các với GIAOVIEN. Bước 2: Dùng phép chọn giữ lại các cặp có GIAOVIEN.MaBM = MONHOC.MaBM. Bước 3: Chiếu lấy thông tin giảng viên và tên môn học.",
     "SELECT DISTINCT gv.MaGV, gv.HoTen, gv.HocVi, mh.TenMH\nFROM dbo.GIAOVIEN gv\nCROSS JOIN dbo.MONHOC mh\nWHERE mh.MaMH = '02AB' AND gv.MaBM = mh.MaBM;"),

    (5, "Liệt kê mã, họ tên và tên bộ môn của các giảng viên thuộc Bộ môn Khoa học máy tính (BMKHMT) hoặc Bộ môn An toàn thông tin (BMATTT).",
     "GIAOVIEN, BOMON",
     "GIAOVIEN(MaGV, HoTen, MaBM); BOMON(MaBM, TenBM)",
     "GV1 ← π_{MaGV, HoTen, TenBM}(σ_{MaBM='BMKHMT'}(GIAOVIEN ⋈ BOMON))\nGV2 ← π_{MaGV, HoTen, TenBM}(σ_{MaBM='BMATTT'}(GIAOVIEN ⋈ BOMON))\nKQ ← GV1 ∪ GV2",
     "Hai quan hệ GV1 và GV2 có cùng bậc (3 thuộc tính) và cùng miền giá trị (khả hợp) nên thực hiện được phép hợp ∪. Trong SQL dùng UNION (không dùng UNION ALL) để giữ đúng ngữ nghĩa tập hợp.",
     "SELECT gv.MaGV, gv.HoTen, bm.TenBM FROM dbo.GIAOVIEN gv JOIN dbo.BOMON bm ON gv.MaBM = bm.MaBM WHERE bm.MaBM = 'BMKHMT'\nUNION\nSELECT gv.MaGV, gv.HoTen, bm.TenBM FROM dbo.GIAOVIEN gv JOIN dbo.BOMON bm ON gv.MaBM = bm.MaBM WHERE bm.MaBM = 'BMATTT';"),

    (6, "Tìm các giảng viên vừa đảm nhận vai trò Giảng chính vừa đảm nhận vai trò Trợ giảng (đã duyệt) trong học kỳ HK1_2627.",
     "PHANCONGGIANGDAY, LOPHOCPHAN, GIAOVIEN",
     "PHANCONGGIANGDAY(MaGV, MaLHP, VaiTro, TrangThai); LOPHOCPHAN(MaLHP, MaHK); GIAOVIEN(MaGV, HoTen, HocVi)",
     "GC ← π_{MaGV}(σ_{VaiTro='Giảng chính' ∧ TrangThai='Đã duyệt' ∧ MaHK='HK1_2627'}(PHANCONGGIANGDAY ⋈ LOPHOCPHAN))\nTG ← π_{MaGV}(σ_{VaiTro='Trợ giảng' ∧ TrangThai='Đã duyệt' ∧ MaHK='HK1_2627'}(PHANCONGGIANGDAY ⋈ LOPHOCPHAN))\nKQ ← π_{MaGV, HoTen, HocVi}((GC ∩ TG) ⋈ GIAOVIEN)",
     "Bước 1: Lấy tập mã giảng viên dạy Giảng chính (GC) và Trợ giảng (TG) trong HK1_2627 (khả hợp trên 1 thuộc tính MaGV). Bước 2: Lấy giao GC ∩ TG. Bước 3: Kết với GIAOVIEN để lấy họ tên và học vị.",
     "SELECT gv.MaGV, gv.HoTen, gv.HocVi\nFROM dbo.GIAOVIEN gv\nWHERE gv.MaGV IN (\n    SELECT pc.MaGV FROM dbo.PHANCONGGIANGDAY pc JOIN dbo.LOPHOCPHAN hp ON pc.MaLHP = hp.MaLHP\n    WHERE pc.VaiTro = N'Giảng chính' AND pc.TrangThai = N'Đã duyệt' AND hp.MaHK = 'HK1_2627'\n    INTERSECT\n    SELECT pc.MaGV FROM dbo.PHANCONGGIANGDAY pc JOIN dbo.LOPHOCPHAN hp ON pc.MaLHP = hp.MaLHP\n    WHERE pc.VaiTro = N'Trợ giảng' AND pc.TrangThai = N'Đã duyệt' AND hp.MaHK = 'HK1_2627'\n);"),

    (7, "Tìm danh sách giảng viên đang giảng dạy nhưng chưa được cấp tài khoản đăng nhập hệ thống.",
     "GIAOVIEN, NGUOIDUNG, BOMON",
     "GIAOVIEN(MaGV, HoTen, Email, TrangThai, MaBM); NGUOIDUNG(MaGV); BOMON(MaBM, TenBM)",
     "GV_DangDay ← π_{MaGV}(σ_{TrangThai='Đang giảng dạy'}(GIAOVIEN))\nGV_CoTK ← π_{MaGV}(σ_{MaGV ≠ NULL}(NGUOIDUNG))\nKQ ← π_{MaGV, HoTen, Email, TenBM}((GV_DangDay − GV_CoTK) ⋈ GIAOVIEN ⋈ BOMON)",
     "Cần loại bỏ giá trị NULL ở NGUOIDUNG.MaGV (tài khoản Admin) trước khi lấy phép hiệu − để đảm bảo đúng ngữ nghĩa tập hợp. Hai quan hệ khả hợp trên MaGV; kết quả nối lại với GIAOVIEN và BOMON.",
     "SELECT gv.MaGV, gv.HoTen, gv.Email, bm.TenBM\nFROM dbo.GIAOVIEN gv\nJOIN dbo.BOMON bm ON gv.MaBM = bm.MaBM\nWHERE gv.MaGV IN (\n    SELECT MaGV FROM dbo.GIAOVIEN WHERE TrangThai = N'Đang giảng dạy'\n    EXCEPT\n    SELECT MaGV FROM dbo.NGUOIDUNG WHERE MaGV IS NOT NULL\n);"),

    (8, "Tìm các lớp chuyên ngành học môn Tư tưởng Hồ Chí Minh (48AE) nhưng không học môn Tiếng Anh A22 (72BN) trong học kỳ HK1_2627.",
     "LHP_LCN, LOPHOCPHAN, LOPCHUYENNGANH",
     "LHP_LCN(MaLHP, MaLCN); LOPHOCPHAN(MaLHP, MaMH, MaHK); LOPCHUYENNGANH(MaLCN, TenLCN, MaBM)",
     "L48 ← π_{MaLCN}(σ_{MaMH='48AE' ∧ MaHK='HK1_2627'}(LHP_LCN ⋈ LOPHOCPHAN))\nL72 ← π_{MaLCN}(σ_{MaMH='72BN' ∧ MaHK='HK1_2627'}(LHP_LCN ⋈ LOPHOCPHAN))\nKQ ← π_{MaLCN, TenLCN, MaBM}((L48 − L72) ⋈ LOPCHUYENNGANH)",
     "Bước 1: Tìm tập MaLCN học môn 48AE (L48) và tập MaLCN học môn 72BN (L72) trong HK1_2627. Bước 2: Lấy phép hiệu L48 − L72. Bước 3: Kết với LOPCHUYENNGANH để lấy tên lớp và bộ môn.",
     "SELECT lcn.MaLCN, lcn.TenLCN, lcn.MaBM\nFROM dbo.LOPCHUYENNGANH lcn\nWHERE lcn.MaLCN IN (\n    SELECT g.MaLCN FROM dbo.LHP_LCN g JOIN dbo.LOPHOCPHAN hp ON g.MaLHP = hp.MaLHP WHERE hp.MaMH = '48AE' AND hp.MaHK = 'HK1_2627'\n    EXCEPT\n    SELECT g.MaLCN FROM dbo.LHP_LCN g JOIN dbo.LOPHOCPHAN hp ON g.MaLHP = hp.MaLHP WHERE hp.MaMH = '72BN' AND hp.MaHK = 'HK1_2627'\n);"),

    (9, "Tìm các cặp giảng viên (MaGV1 < MaGV2) cùng được duyệt giảng dạy chung một lớp học phần.",
     "PHANCONGGIANGDAY",
     "PHANCONGGIANGDAY(MaPC, MaGV, MaLHP, VaiTro, TrangThai)",
     "P1 ← ρ_{P1(MaPC1, VT1, ST1, Ng1, TT1, MaGV1, MaLHP1, NDX1, ND1, NgD1, LD1)}(σ_{TrangThai='Đã duyệt'}(PHANCONGGIANGDAY))\nP2 ← ρ_{P2(MaPC2, VT2, ST2, Ng2, TT2, MaGV2, MaLHP2, NDX2, ND2, NgD2, LD2)}(σ_{TrangThai='Đã duyệt'}(PHANCONGGIANGDAY))\nKQ ← π_{MaLHP1, MaGV1, VT1, MaGV2, VT2}(P1 ⋈_{MaLHP1=MaLHP2 ∧ MaGV1<MaGV2} P2)",
     "Dùng phép đổi tên ρ tạo hai bản sao P1, P2 của PHANCONGGIANGDAY (đã lọc trạng thái Đã duyệt). Sau đó tự kết theo cùng MaLHP và điều kiện MaGV1 < MaGV2 để tránh lặp cặp đối xứng (A,B) và (B,A).",
     "SELECT DISTINCT p1.MaLHP, p1.MaGV AS MaGV1, p1.VaiTro AS VT1, p2.MaGV AS MaGV2, p2.VaiTro AS VT2\nFROM dbo.PHANCONGGIANGDAY p1\nJOIN dbo.PHANCONGGIANGDAY p2 ON p1.MaLHP = p2.MaLHP AND p1.MaGV < p2.MaGV\nWHERE p1.TrangThai = N'Đã duyệt' AND p2.TrangThai = N'Đã duyệt';"),

    (10, "Tra cứu thời khóa biểu các buổi học của lớp chuyên ngành TTNT60 trong tháng 08/2026 kèm ngày học, khung tiết, phòng học và tên môn học.",
     "LHP_LCN, LOPHOCPHAN, MONHOC, PHANCONGGIANGDAY, LICHGIANGDAY",
     "LHP_LCN(MaLHP, MaLCN); LOPHOCPHAN(MaLHP, MaMH); MONHOC(MaMH, TenMH); PHANCONGGIANGDAY(MaPC, MaLHP, TrangThai); LICHGIANGDAY(MaPC, NgayHoc, TietBatDau, TietKetThuc, MaPhong, TrangThai)",
     "LHP_TTNT ← π_{MaLHP, TenMH}(σ_{MaLCN='TTNT60'}(LHP_LCN ⋈ LOPHOCPHAN ⋈ MONHOC))\nPC_TTNT ← π_{MaPC, MaLHP, TenMH}(σ_{TrangThai='Đã duyệt'}(PHANCONGGIANGDAY) ⋈ LHP_TTNT)\nKQ ← π_{NgayHoc, TietBatDau, TietKetThuc, MaPhong, MaLHP, TenMH}(σ_{NgayHoc≥'2026-08-01' ∧ NgayHoc≤'2026-08-31' ∧ TrangThai≠'Nghỉ'}(LICHGIANGDAY) ⋈ PC_TTNT)",
     "Dùng phép gán ← phân rã chuỗi kết 5 bảng: trước hết lọc các lớp học phần của TTNT60, nối với phân công đã duyệt, rồi nối với lịch giảng dạy trong tháng 08/2026 (khác trạng thái Nghỉ).",
     "SELECT DISTINCT l.NgayHoc, l.TietBatDau, l.TietKetThuc, l.MaPhong, hp.MaLHP, mh.TenMH\nFROM dbo.LHP_LCN g\nJOIN dbo.LOPHOCPHAN hp ON g.MaLHP = hp.MaLHP\nJOIN dbo.MONHOC mh ON hp.MaMH = mh.MaMH\nJOIN dbo.PHANCONGGIANGDAY pc ON hp.MaLHP = pc.MaLHP\nJOIN dbo.LICHGIANGDAY l ON pc.MaPC = l.MaPC\nWHERE g.MaLCN = 'TTNT60' AND pc.TrangThai = N'Đã duyệt'\n  AND l.NgayHoc BETWEEN '2026-08-01' AND '2026-08-31' AND l.TrangThai <> N'Nghỉ';"),

    (11, "Tìm các lớp chuyên ngành theo học đầy đủ cả 3 môn của Bộ môn BMTTHCM gồm 48AE, 45AK và 50AC trong học kỳ HK1_2627.",
     "LHP_LCN, LOPHOCPHAN, MONHOC, LOPCHUYENNGANH",
     "LHP_LCN(MaLHP, MaLCN); LOPHOCPHAN(MaLHP, MaMH, MaHK); MONHOC(MaMH); LOPCHUYENNGANH(MaLCN, TenLCN)",
     "R ← π_{MaLCN, MaMH}(σ_{MaHK='HK1_2627'}(LHP_LCN ⋈ LOPHOCPHAN))\nS ← π_{MaMH}(σ_{MaMH∈{'48AE','45AK','50AC'}}(MONHOC))\nKQ ← π_{MaLCN, TenLCN}((R ÷ S) ⋈ LOPCHUYENNGANH)",
     "Dùng phép chia ÷: R chứa các cặp (MaLCN, MaMH) trong HK1_2627; S chứa đúng 3 mã môn {48AE, 45AK, 50AC}. Thương R ÷ S trả về các MaLCN gắn với mọi bộ trong S. Trong SQL thể hiện bằng NOT EXISTS kép.",
     "SELECT lcn.MaLCN, lcn.TenLCN\nFROM dbo.LOPCHUYENNGANH lcn\nWHERE NOT EXISTS (\n    SELECT 1 FROM dbo.MONHOC mh WHERE mh.MaMH IN ('48AE','45AK','50AC')\n    AND NOT EXISTS (\n        SELECT 1 FROM dbo.LHP_LCN g JOIN dbo.LOPHOCPHAN hp ON g.MaLHP = hp.MaLHP\n        WHERE g.MaLCN = lcn.MaLCN AND hp.MaHK = 'HK1_2627' AND hp.MaMH = mh.MaMH\n    )\n);"),

    (12, "Tìm các giảng viên đã được phân công (Đã duyệt) với đầy đủ tất cả các vai trò giảng dạy hiện có trong hệ thống (Giảng chính và Trợ giảng).",
     "PHANCONGGIANGDAY, GIAOVIEN",
     "PHANCONGGIANGDAY(MaGV, VaiTro, TrangThai); GIAOVIEN(MaGV, HoTen, MaBM)",
     "R ← π_{MaGV, VaiTro}(σ_{TrangThai='Đã duyệt'}(PHANCONGGIANGDAY))\nS ← π_{VaiTro}(PHANCONGGIANGDAY)\nKQ ← π_{MaGV, HoTen, MaBM}((R ÷ S) ⋈ GIAOVIEN)",
     "Phép chia R ÷ S tìm các MaGV xuất hiện cùng mọi VaiTro có trong tập S. Khác với bài 6 (cố định trong HK1_2627), bài này xét trên toàn bộ các vai trò của hệ thống.",
     "SELECT gv.MaGV, gv.HoTen, gv.MaBM\nFROM dbo.GIAOVIEN gv\nWHERE NOT EXISTS (\n    SELECT DISTINCT VaiTro FROM dbo.PHANCONGGIANGDAY vt\n    WHERE NOT EXISTS (\n        SELECT 1 FROM dbo.PHANCONGGIANGDAY pc\n        WHERE pc.MaGV = gv.MaGV AND pc.TrangThai = N'Đã duyệt' AND pc.VaiTro = vt.VaiTro\n    )\n);"),

    (13, "Thống kê số lượng bộ môn và số lượng giảng viên trực thuộc mỗi Khoa (kể cả Khoa chưa có bộ môn hoặc giảng viên).",
     "KHOA, BOMON, GIAOVIEN",
     "KHOA(MaKhoa, TenKhoa); BOMON(MaBM, MaKhoa); GIAOVIEN(MaGV, MaBM)",
     "KQ ← _{MaKhoa, TenKhoa}γ_{COUNT(DISTINCT MaBM)→SoBM, COUNT(DISTINCT MaGV)→SoGV}(KHOA ⟕ BOMON ⟕ GIAOVIEN)",
     "Dùng nối ngoài trái ⟕ để bảo toàn cả những Khoa chưa có Bộ môn hoặc Bộ môn chưa có Giảng viên, sau đó áp dụng phép gom nhóm mở rộng γ với COUNT(DISTINCT) để tránh đếm trùng khi nối nhiều tầng.",
     "SELECT k.MaKhoa, k.TenKhoa, COUNT(DISTINCT bm.MaBM) AS SoBM, COUNT(DISTINCT gv.MaGV) AS SoGV\nFROM dbo.KHOA k\nLEFT JOIN dbo.BOMON bm ON k.MaKhoa = bm.MaKhoa\nLEFT JOIN dbo.GIAOVIEN gv ON bm.MaBM = gv.MaBM\nGROUP BY k.MaKhoa, k.TenKhoa;"),

    (14, "Tính tổng số lớp học phần và tổng số tiết đã duyệt của từng giảng viên trong học kỳ HK1_2627 kèm định mức tiết chuẩn.",
     "PHANCONGGIANGDAY, LOPHOCPHAN, GIAOVIEN",
     "PHANCONGGIANGDAY(MaGV, MaLHP, SoTietPhanCong, TrangThai); LOPHOCPHAN(MaLHP, MaHK); GIAOVIEN(MaGV, HoTen, DinhMucTiet)",
     "PC_HK1 ← σ_{TrangThai='Đã duyệt' ∧ MaHK='HK1_2627'}(PHANCONGGIANGDAY ⋈ LOPHOCPHAN)\nKQ ← _{MaGV, HoTen, DinhMucTiet}γ_{COUNT(DISTINCT MaLHP)→SoLop, SUM(SoTietPhanCong)→TongTiet}(PC_HK1 ⋈ GIAOVIEN)",
     "Bước 1: Lọc phân công đã duyệt thuộc HK1_2627. Bước 2: Kết với GIAOVIEN và gom nhóm γ theo giảng viên để tính tổng số lớp và tổng tiết phân công.",
     "SELECT gv.MaGV, gv.HoTen, gv.DinhMucTiet, COUNT(DISTINCT pc.MaLHP) AS SoLop, ISNULL(SUM(pc.SoTietPhanCong), 0) AS TongTiet\nFROM dbo.GIAOVIEN gv\nJOIN dbo.PHANCONGGIANGDAY pc ON gv.MaGV = pc.MaGV\nJOIN dbo.LOPHOCPHAN hp ON pc.MaLHP = hp.MaLHP\nWHERE pc.TrangThai = N'Đã duyệt' AND hp.MaHK = 'HK1_2627'\nGROUP BY gv.MaGV, gv.HoTen, gv.DinhMucTiet;"),

    (15, "Liệt kê tất cả các tài khoản người dùng đang hoạt động kèm họ tên giảng viên liên kết (giữ lại cả tài khoản Admin có MaGV = NULL).",
     "NGUOIDUNG, GIAOVIEN",
     "NGUOIDUNG(MaND, TenDangNhap, VaiTro, TrangThai, MaGV); GIAOVIEN(MaGV, HoTen)",
     "KQ ← π_{MaND, TenDangNhap, VaiTro, MaGV, HoTen}(σ_{TrangThai='Hoạt động'}(NGUOIDUNG) ⟕ GIAOVIEN)",
     "Nếu dùng phép kết tự nhiên ⋈ thông thường, tài khoản Admin có MaGV = NULL sẽ bị loại bỏ. Phép nối ngoài trái ⟕ giữ nguyên dòng của NGUOIDUNG và điền NULL cho HoTen khi không có MaGV khớp.",
     "SELECT nd.MaND, nd.TenDangNhap, nd.VaiTro, nd.MaGV, gv.HoTen\nFROM dbo.NGUOIDUNG nd\nLEFT JOIN dbo.GIAOVIEN gv ON nd.MaGV = gv.MaGV\nWHERE nd.TrangThai = N'Hoạt động';"),

    (16, "Thống kê số buổi sử dụng và tổng số tiết của từng phòng học (không tính buổi Nghỉ, giữ lại cả phòng chưa có lịch).",
     "PHONGHOC, LICHGIANGDAY",
     "PHONGHOC(MaPhong, TenPhong, SucChua); LICHGIANGDAY(MaLich, MaPhong, SoTiet, TrangThai)",
     "LICH_HD ← σ_{TrangThai≠'Nghỉ'}(LICHGIANGDAY)\nKQ ← _{MaPhong, TenPhong, SucChua}γ_{COUNT(MaLich)→SoBuoi, SUM(SoTiet)→TongTiet}(PHONGHOC ⟕ LICH_HD)",
     "Lọc bỏ buổi Nghỉ trước khi thực hiện phép nối ngoài trái ⟕ với PHONGHOC (tương đương đặt điều kiện vào mệnh đề ON trong SQL để không làm mất phòng chưa xếp lịch), sau đó gom nhóm γ.",
     "SELECT ph.MaPhong, ph.TenPhong, ph.SucChua, COUNT(l.MaLich) AS SoBuoi, ISNULL(SUM(l.SoTiet), 0) AS TongTiet\nFROM dbo.PHONGHOC ph\nLEFT JOIN dbo.LICHGIANGDAY l ON ph.MaPhong = l.MaPhong AND l.TrangThai <> N'Nghỉ'\nGROUP BY ph.MaPhong, ph.TenPhong, ph.SucChua;"),

    (17, "Liệt kê lịch thi (TrangThai = 'Thi') của các lớp học phần trong học kỳ HK1_2627 kèm ngày thi, khung tiết, phòng thi, tên môn học và giảng viên phụ trách.",
     "LICHGIANGDAY, PHANCONGGIANGDAY, LOPHOCPHAN, MONHOC, GIAOVIEN",
     "LICHGIANGDAY(NgayHoc, TietBatDau, TietKetThuc, MaPhong, TrangThai, MaPC); PHANCONGGIANGDAY(MaPC, MaGV, MaLHP); LOPHOCPHAN(MaLHP, MaMH, MaHK); MONHOC(MaMH, TenMH); GIAOVIEN(MaGV, HoTen)",
     "KQ ← π_{NgayHoc, TietBatDau, TietKetThuc, MaPhong, MaLHP, TenMH, HoTen}(σ_{LICHGIANGDAY.TrangThai='Thi' ∧ MaHK='HK1_2627'}(LICHGIANGDAY ⋈ PHANCONGGIANGDAY ⋈ LOPHOCPHAN ⋈ MONHOC ⋈ GIAOVIEN))",
     "Kết 5 bảng theo chuỗi khóa ngoại MaPC → MaLHP → MaMH và MaGV; lọc theo trạng thái buổi học 'Thi' và học kỳ HK1_2627, rồi chiếu lấy 7 thuộc tính cần thiết.",
     "SELECT DISTINCT l.NgayHoc, l.TietBatDau, l.TietKetThuc, l.MaPhong, hp.MaLHP, mh.TenMH, gv.HoTen\nFROM dbo.LICHGIANGDAY l\nJOIN dbo.PHANCONGGIANGDAY pc ON l.MaPC = pc.MaPC\nJOIN dbo.LOPHOCPHAN hp ON pc.MaLHP = hp.MaLHP\nJOIN dbo.MONHOC mh ON hp.MaMH = mh.MaMH\nJOIN dbo.GIAOVIEN gv ON pc.MaGV = gv.MaGV\nWHERE l.TrangThai = N'Thi' AND hp.MaHK = 'HK1_2627';"),

    (18, "Tìm các phòng học chưa từng được sử dụng để xếp lịch Thi trong học kỳ HK1_2627.",
     "PHONGHOC, LICHGIANGDAY, PHANCONGGIANGDAY, LOPHOCPHAN",
     "PHONGHOC(MaPhong, TenPhong, Toa, SucChua); LICHGIANGDAY(MaPhong, TrangThai, MaPC); PHANCONGGIANGDAY(MaPC, MaLHP); LOPHOCPHAN(MaLHP, MaHK)",
     "P_TatCa ← π_{MaPhong}(PHONGHOC)\nP_CoThi ← π_{MaPhong}(σ_{LICHGIANGDAY.TrangThai='Thi' ∧ MaHK='HK1_2627'}(LICHGIANGDAY ⋈ PHANCONGGIANGDAY ⋈ LOPHOCPHAN))\nKQ ← π_{MaPhong, TenPhong, Toa, SucChua}((P_TatCa − P_CoThi) ⋈ PHONGHOC)",
     "Lấy hiệu giữa tập toàn bộ MaPhong và tập MaPhong đã xếp lịch Thi trong HK1_2627, rồi kết với PHONGHOC để lấy tên, tòa nhà và sức chứa.",
     "SELECT ph.MaPhong, ph.TenPhong, ph.Toa, ph.SucChua\nFROM dbo.PHONGHOC ph\nWHERE ph.MaPhong IN (\n    SELECT MaPhong FROM dbo.PHONGHOC\n    EXCEPT\n    SELECT l.MaPhong FROM dbo.LICHGIANGDAY l JOIN dbo.PHANCONGGIANGDAY pc ON l.MaPC = pc.MaPC JOIN dbo.LOPHOCPHAN hp ON pc.MaLHP = hp.MaLHP\n    WHERE l.TrangThai = N'Thi' AND hp.MaHK = 'HK1_2627'\n);"),

    (19, "Tìm các lớp học phần có ghép từ 3 lớp chuyên ngành trở lên kèm tên môn học, số lớp ghép và tổng sĩ số.",
     "LOPHOCPHAN, MONHOC, LHP_LCN, LOPCHUYENNGANH",
     "LOPHOCPHAN(MaLHP, SiSoToiDa, MaMH); MONHOC(MaMH, TenMH); LHP_LCN(MaLHP, MaLCN); LOPCHUYENNGANH(MaLCN, SiSo)",
     "T ← _{MaLHP, TenMH, SiSoToiDa}γ_{COUNT(MaLCN)→SoLopGhep, SUM(SiSo)→TongSiSo}(LOPHOCPHAN ⋈ MONHOC ⋈ LHP_LCN ⋈ LOPCHUYENNGANH)\nKQ ← σ_{SoLopGhep ≥ 3}(T)",
     "Kết 4 bảng để lấy danh sách lớp chuyên ngành ghép vào từng lớp học phần, gom nhóm γ đếm số lớp ghép và tổng sĩ số, rồi dùng phép chọn σ lọc SoLopGhep ≥ 3 (tương ứng HAVING trong SQL).",
     "SELECT hp.MaLHP, mh.TenMH, hp.SiSoToiDa, COUNT(g.MaLCN) AS SoLopGhep, SUM(lcn.SiSo) AS TongSiSo\nFROM dbo.LOPHOCPHAN hp\nJOIN dbo.MONHOC mh ON hp.MaMH = mh.MaMH\nJOIN dbo.LHP_LCN g ON hp.MaLHP = g.MaLHP\nJOIN dbo.LOPCHUYENNGANH lcn ON g.MaLCN = lcn.MaLCN\nGROUP BY hp.MaLHP, mh.TenMH, hp.SiSoToiDa\nHAVING COUNT(g.MaLCN) >= 3;"),

    (20, "Thống kê số lượt thao tác trên hệ thống theo từng tài khoản người dùng và vai trò trên bảng NHATKY_HETHONG.",
     "NGUOIDUNG, NHATKY_HETHONG",
     "NGUOIDUNG(TenDangNhap, VaiTro); NHATKY_HETHONG(MaNK, TenDangNhap)",
     "KQ ← _{NGUOIDUNG.TenDangNhap, VaiTro}γ_{COUNT(MaNK)→SoLuotThaoTac}(NGUOIDUNG ⟕_{NGUOIDUNG.TenDangNhap = NHATKY_HETHONG.TenDangNhap} NHATKY_HETHONG)",
     "Lưu ý tên bảng thực tế trong CSDL là NHATKY_HETHONG (khác với NHATKYHETHONG ở báo cáo cũ). Vì bảng này không khai báo khóa ngoại tới NGUOIDUNG, sử dụng phép nối ngoài trái có điều kiện theo TenDangNhap rồi gom nhóm γ đếm số lượt thao tác (COUNT(MaNK) trả về 0 với tài khoản chưa phát sinh nhật ký).",
     "SELECT nd.TenDangNhap, nd.VaiTro, COUNT(nk.MaNK) AS SoLuotThaoTac\nFROM dbo.NGUOIDUNG nd\nLEFT JOIN dbo.NHATKY_HETHONG nk ON nd.TenDangNhap = nk.TenDangNhap\nGROUP BY nd.TenDangNhap, nd.VaiTro;")
]

PROBLEMS_21_40 = [
    (21, "Liệt kê các phiếu phân công đã duyệt kèm tên học kỳ, năm học, tên bộ môn, tên khoa và hạn nộp.",
     "PHIEUPHANCONG, HOCKY, BOMON, KHOA",
     "PHIEUPHANCONG(MaPhieu, MaHK, MaBM, TrangThai, HanNop); HOCKY(MaHK, TenHK, NamHoc); BOMON(MaBM, TenBM, MaKhoa); KHOA(MaKhoa, TenKhoa)",
     "KQ ← π_{MaPhieu, TenHK, NamHoc, TenBM, TenKhoa, TrangThai, HanNop}(σ_{TrangThai='Đã duyệt'}(PHIEUPHANCONG) ⋈ HOCKY ⋈ BOMON ⋈ KHOA)",
     "Bước 1: Chọn các phiếu có TrangThai = 'Đã duyệt' từ PHIEUPHANCONG. Bước 2: Kết tự nhiên lần lượt với HOCKY, BOMON và KHOA. Bước 3: Chiếu lấy các thuộc tính hiển thị.",
     "SELECT DISTINCT p.MaPhieu, hk.TenHK, hk.NamHoc, bm.TenBM, k.TenKhoa, p.TrangThai, p.HanNop\nFROM dbo.PHIEUPHANCONG p JOIN dbo.HOCKY hk ON p.MaHK = hk.MaHK JOIN dbo.BOMON bm ON p.MaBM = bm.MaBM JOIN dbo.KHOA k ON bm.MaKhoa = k.MaKhoa\nWHERE p.TrangThai = N'Đã duyệt';"),

    (22, "Tìm các chi tiết phiếu phân công mà số tiết phân công cho giảng viên lớn hơn một nửa tổng số tiết của môn học trên phiếu.",
     "CHITIET_PHIEUPHANCONG, MONHOC, GIAOVIEN",
     "CHITIET_PHIEUPHANCONG(MaPhieu, MaMH, SoTietMon, MaGV, VaiTro, SoTietPhanCong); MONHOC(MaMH, TenMH); GIAOVIEN(MaGV, HoTen)",
     "KQ ← π_{MaPhieu, MaMH, TenMH, SoTietMon, HoTen, VaiTro, SoTietPhanCong}(σ_{SoTietPhanCong > SoTietMon / 2}(CHITIET_PHIEUPHANCONG) ⋈ MONHOC ⋈ GIAOVIEN)",
     "Sử dụng phép chọn so sánh liên thuộc tính trên cùng bộ (SoTietPhanCong > SoTietMon / 2), sau đó kết tự nhiên với MONHOC và GIAOVIEN (tự động loại các dòng có MaGV = NULL).",
     "SELECT DISTINCT ct.MaPhieu, mh.MaMH, mh.TenMH, ct.SoTietMon, gv.HoTen, ct.VaiTro, ct.SoTietPhanCong\nFROM dbo.CHITIET_PHIEUPHANCONG ct JOIN dbo.MONHOC mh ON ct.MaMH = mh.MaMH JOIN dbo.GIAOVIEN gv ON ct.MaGV = gv.MaGV\nWHERE ct.SoTietPhanCong > ct.SoTietMon / 2;"),

    (23, "Tìm các phiếu phân công và môn học chưa được Bộ môn gán giảng viên (MaGV IS NULL).",
     "PHIEUPHANCONG, BOMON, CHITIET_PHIEUPHANCONG, MONHOC",
     "PHIEUPHANCONG(MaPhieu, MaBM); BOMON(MaBM, TenBM); CHITIET_PHIEUPHANCONG(MaPhieu, MaMH, MaGV); MONHOC(MaMH, TenMH)",
     "KQ ← π_{MaPhieu, TenBM, MaMH, TenMH}(PHIEUPHANCONG ⋈ BOMON ⋈ σ_{MaGV = NULL}(CHITIET_PHIEUPHANCONG) ⋈ MONHOC)",
     "Phép chọn σ_{MaGV = NULL} lọc riêng các dòng chi tiết chưa gán giảng viên trước khi kết với PHIEUPHANCONG, BOMON và MONHOC.",
     "SELECT DISTINCT p.MaPhieu, bm.TenBM, mh.MaMH, mh.TenMH\nFROM dbo.PHIEUPHANCONG p JOIN dbo.BOMON bm ON p.MaBM = bm.MaBM JOIN dbo.CHITIET_PHIEUPHANCONG ct ON p.MaPhieu = ct.MaPhieu JOIN dbo.MONHOC mh ON ct.MaMH = mh.MaMH\nWHERE ct.MaGV IS NULL;"),

    (24, "Liệt kê mã, tên môn học, tổng số tiết và tên bộ môn của các môn học có tiết thực hành (> 0) hoặc có số tín chỉ từ 4 trở lên.",
     "MONHOC, BOMON",
     "MONHOC(MaMH, TenMH, SoTinChi, SoTietTH, TongSoTiet, MaBM); BOMON(MaBM, TenBM)",
     "M1 ← π_{MaMH, TenMH, TongSoTiet, TenBM}(σ_{SoTietTH > 0}(MONHOC ⋈ BOMON))\nM2 ← π_{MaMH, TenMH, TongSoTiet, TenBM}(σ_{SoTinChi ≥ 4}(MONHOC ⋈ BOMON))\nKQ ← M1 ∪ M2",
     "Hai quan hệ M1 và M2 khả hợp trên 4 thuộc tính; phép hợp ∪ tự động loại bỏ các môn vừa có tiết thực hành vừa có từ 4 tín chỉ trở lên (tương đương UNION trong SQL).",
     "SELECT mh.MaMH, mh.TenMH, mh.TongSoTiet, bm.TenBM FROM dbo.MONHOC mh JOIN dbo.BOMON bm ON mh.MaBM = bm.MaBM WHERE mh.SoTietTH > 0\nUNION\nSELECT mh.MaMH, mh.TenMH, mh.TongSoTiet, bm.TenBM FROM dbo.MONHOC mh JOIN dbo.BOMON bm ON mh.MaBM = bm.MaBM WHERE mh.SoTinChi >= 4;"),

    (25, "Tìm các giảng viên vừa có phân công Đã duyệt trên bảng PHANCONGGIANGDAY vừa được đề xuất trên Phiếu phân công trong học kỳ HK1_2627.",
     "PHANCONGGIANGDAY, LOPHOCPHAN, CHITIET_PHIEUPHANCONG, PHIEUPHANCONG, GIAOVIEN",
     "PHANCONGGIANGDAY(MaGV, MaLHP, TrangThai); LOPHOCPHAN(MaLHP, MaHK); CHITIET_PHIEUPHANCONG(MaPhieu, MaGV); PHIEUPHANCONG(MaPhieu, MaHK); GIAOVIEN(MaGV, HoTen, HocVi)",
     "G_PC ← π_{MaGV}(σ_{MaHK='HK1_2627' ∧ TrangThai='Đã duyệt'}(PHANCONGGIANGDAY ⋈ LOPHOCPHAN))\nG_PH ← π_{MaGV}(σ_{MaHK='HK1_2627' ∧ MaGV ≠ NULL}(CHITIET_PHIEUPHANCONG ⋈ PHIEUPHANCONG))\nKQ ← π_{MaGV, HoTen, HocVi}((G_PC ∩ G_PH) ⋈ GIAOVIEN)",
     "Phép giao ∩ trên tập mã giảng viên kiểm tra tính đồng bộ giữa bảng phân công lớp học phần và bảng chi tiết phiếu phân công trong cùng học kỳ HK1_2627.",
     "SELECT gv.MaGV, gv.HoTen, gv.HocVi FROM dbo.GIAOVIEN gv WHERE gv.MaGV IN (SELECT pc.MaGV FROM dbo.PHANCONGGIANGDAY pc JOIN dbo.LOPHOCPHAN hp ON pc.MaLHP = hp.MaLHP WHERE hp.MaHK = 'HK1_2627' AND pc.TrangThai = N'Đã duyệt' INTERSECT SELECT ct.MaGV FROM dbo.CHITIET_PHIEUPHANCONG ct JOIN dbo.PHIEUPHANCONG p ON ct.MaPhieu = p.MaPhieu WHERE p.MaHK = 'HK1_2627' AND ct.MaGV IS NOT NULL);"),

    (26, "Tìm các giảng viên đang giảng dạy nhưng chưa có phân công Đã duyệt nào trong học kỳ HK1_2627.",
     "GIAOVIEN, BOMON, PHANCONGGIANGDAY, LOPHOCPHAN",
     "GIAOVIEN(MaGV, HoTen, DinhMucTiet, TrangThai, MaBM); BOMON(MaBM, TenBM); PHANCONGGIANGDAY(MaGV, MaLHP, TrangThai); LOPHOCPHAN(MaLHP, MaHK)",
     "GV_DD ← π_{MaGV}(σ_{TrangThai='Đang giảng dạy'}(GIAOVIEN))\nGV_PC ← π_{MaGV}(σ_{MaHK='HK1_2627' ∧ TrangThai='Đã duyệt'}(PHANCONGGIANGDAY ⋈ LOPHOCPHAN))\nKQ ← π_{MaGV, HoTen, DinhMucTiet, TenBM}((GV_DD − GV_PC) ⋈ GIAOVIEN ⋈ BOMON)",
     "Dùng phép hiệu − giữa tập giảng viên đang công tác và tập giảng viên đã có phân công được duyệt trong HK1_2627.",
     "SELECT gv.MaGV, gv.HoTen, gv.DinhMucTiet, bm.TenBM FROM dbo.GIAOVIEN gv JOIN dbo.BOMON bm ON gv.MaBM = bm.MaBM WHERE gv.MaGV IN (SELECT MaGV FROM dbo.GIAOVIEN WHERE TrangThai = N'Đang giảng dạy' EXCEPT SELECT pc.MaGV FROM dbo.PHANCONGGIANGDAY pc JOIN dbo.LOPHOCPHAN hp ON pc.MaLHP = hp.MaLHP WHERE hp.MaHK = 'HK1_2627' AND pc.TrangThai = N'Đã duyệt');"),

    (27, "Tìm các lớp học phần đang mở trong HK1_2627 nhưng chưa có phân công Đã duyệt nào.",
     "LOPHOCPHAN, MONHOC, PHANCONGGIANGDAY",
     "LOPHOCPHAN(MaLHP, TenLop, TrangThai, MaMH, MaHK); MONHOC(MaMH, TenMH); PHANCONGGIANGDAY(MaLHP, TrangThai)",
     "L_MO ← π_{MaLHP}(σ_{MaHK='HK1_2627' ∧ TrangThai='Đang mở'}(LOPHOCPHAN))\nL_PC ← π_{MaLHP}(σ_{TrangThai='Đã duyệt'}(PHANCONGGIANGDAY))\nKQ ← π_{MaLHP, TenLop, TenMH, MaHK}((L_MO − L_PC) ⋈ LOPHOCPHAN ⋈ MONHOC)",
     "Dùng phép hiệu − để phát hiện các lớp học phần đang mở nhưng chưa hoàn tất duyệt phân công giảng dạy.",
     "SELECT DISTINCT hp.MaLHP, hp.TenLop, mh.TenMH, hp.MaHK FROM dbo.LOPHOCPHAN hp JOIN dbo.MONHOC mh ON hp.MaMH = mh.MaMH WHERE hp.MaLHP IN (SELECT MaLHP FROM dbo.LOPHOCPHAN WHERE MaHK = 'HK1_2627' AND TrangThai = N'Đang mở' EXCEPT SELECT MaLHP FROM dbo.PHANCONGGIANGDAY WHERE TrangThai = N'Đã duyệt');"),

    (28, "Tìm các cặp giảng viên (MaGV1 < MaGV2) cùng được phân công trên cùng một môn học trong cùng một Phiếu phân công.",
     "CHITIET_PHIEUPHANCONG",
     "CHITIET_PHIEUPHANCONG(MaPhieu, MaMH, MaGV)",
     "C1 ← ρ_{C1(MaPhieu1, MaMH1, MaGV1)}(π_{MaPhieu, MaMH, MaGV}(σ_{MaGV ≠ NULL}(CHITIET_PHIEUPHANCONG)))\nC2 ← ρ_{C2(MaPhieu2, MaMH2, MaGV2)}(π_{MaPhieu, MaMH, MaGV}(σ_{MaGV ≠ NULL}(CHITIET_PHIEUPHANCONG)))\nKQ ← π_{MaPhieu1, MaMH1, MaGV1, MaGV2}(C1 ⋈_{MaPhieu1=MaPhieu2 ∧ MaMH1=MaMH2 ∧ MaGV1<MaGV2} C2)",
     "Loại bỏ NULL trước khi chiếu, đổi tên tạo C1, C2 và tự kết theo cặp điều kiện cùng phiếu, cùng môn học và MaGV1 < MaGV2.",
     "SELECT DISTINCT p1.MaPhieu, p1.MaMH, p1.MaGV AS MaGV1, p2.MaGV AS MaGV2 FROM dbo.CHITIET_PHIEUPHANCONG p1 JOIN dbo.CHITIET_PHIEUPHANCONG p2 ON p1.MaPhieu = p2.MaPhieu AND p1.MaMH = p2.MaMH AND p1.MaGV < p2.MaGV WHERE p1.MaGV IS NOT NULL AND p2.MaGV IS NOT NULL;"),

    (29, "Lập danh sách tổ hợp cán bộ quản lý (Trưởng khoa, Chủ nhiệm bộ môn) gắn với học kỳ HK1_2627 bằng tích Đề-các.",
     "NGUOIDUNG, HOCKY",
     "NGUOIDUNG(MaND, TenDangNhap, VaiTro); HOCKY(MaHK)",
     "CB ← σ_{VaiTro='Trưởng khoa' ∨ VaiTro='Chủ nhiệm bộ môn'}(NGUOIDUNG)\nHK ← σ_{MaHK='HK1_2627'}(HOCKY)\nKQ ← π_{MaND, TenDangNhap, VaiTro, MaHK}(CB × HK)",
     "Lọc tập cán bộ quản lý CB và học kỳ HK1_2627 (1 bộ), sau đó thực hiện tích Đề-các CB × HK để gán ngữ cảnh học kỳ kiểm tra.",
     "SELECT DISTINCT nd.MaND, nd.TenDangNhap, nd.VaiTro FROM dbo.NGUOIDUNG nd CROSS JOIN dbo.HOCKY hk WHERE hk.MaHK = 'HK1_2627' AND nd.VaiTro IN (N'Trưởng khoa', N'Chủ nhiệm bộ môn');"),

    (30, "Tra cứu các phân công Đã duyệt kèm tên giảng viên, tài khoản người đề xuất (NguoiDeXuat) và tài khoản người phê duyệt (NguoiDuyet).",
     "PHANCONGGIANGDAY, LOPHOCPHAN, GIAOVIEN, NGUOIDUNG",
     "PHANCONGGIANGDAY(MaPC, MaLHP, MaGV, TrangThai, NguoiDeXuat, NguoiDuyet, NgayDuyet); LOPHOCPHAN(MaLHP); GIAOVIEN(MaGV, HoTen); NGUOIDUNG(MaND, TenDangNhap)",
     "ND1 ← ρ_{ND1(MaND1, TenDX)}(π_{MaND, TenDangNhap}(NGUOIDUNG))\nND2 ← ρ_{ND2(MaND2, TenDuyet)}(π_{MaND, TenDangNhap}(NGUOIDUNG))\nPC_D ← σ_{TrangThai='Đã duyệt'}(PHANCONGGIANGDAY)\nKQ ← π_{MaPC, MaLHP, HoTen, TenDX, TenDuyet, NgayDuyet}(PC_D ⋈ LOPHOCPHAN ⋈ GIAOVIEN ⋈_{NguoiDeXuat=MaND1} ND1 ⋈_{NguoiDuyet=MaND2} ND2)",
     "Vì PHANCONGGIANGDAY có 2 khóa ngoại cùng tham chiếu tới NGUOIDUNG (NguoiDeXuat và NguoiDuyet), bắt buộc dùng phép đổi tên ρ tạo hai quan hệ ND1 và ND2 trước khi kết.",
     "SELECT DISTINCT pc.MaPC, hp.MaLHP, gv.HoTen AS GiangVien, nd1.TenDangNhap AS NguoiDeXuat, nd2.TenDangNhap AS NguoiDuyet, pc.NgayDuyet FROM dbo.PHANCONGGIANGDAY pc JOIN dbo.LOPHOCPHAN hp ON pc.MaLHP = hp.MaLHP JOIN dbo.GIAOVIEN gv ON pc.MaGV = gv.MaGV JOIN dbo.NGUOIDUNG nd1 ON pc.NguoiDeXuat = nd1.MaND JOIN dbo.NGUOIDUNG nd2 ON pc.NguoiDuyet = nd2.MaND WHERE pc.TrangThai = N'Đã duyệt';"),

    (31, "Tìm các Bộ môn đã được lập Phiếu phân công cho tất cả các học kỳ trong năm học 2026-2027 (phép chia).",
     "PHIEUPHANCONG, HOCKY, BOMON",
     "PHIEUPHANCONG(MaBM, MaHK); HOCKY(MaHK, NamHoc); BOMON(MaBM, TenBM)",
     "R ← π_{MaBM, MaHK}(PHIEUPHANCONG)\nS ← π_{MaHK}(σ_{NamHoc='2026-2027'}(HOCKY))\nKQ ← π_{MaBM, TenBM}((R ÷ S) ⋈ BOMON)",
     "Phép chia R ÷ S trả về các MaBM có mặt ở mọi học kỳ thuộc năm học 2026-2027 trong bảng PHIEUPHANCONG.",
     "SELECT bm.MaBM, bm.TenBM FROM dbo.BOMON bm WHERE NOT EXISTS (SELECT 1 FROM dbo.HOCKY hk WHERE hk.NamHoc = '2026-2027' AND NOT EXISTS (SELECT 1 FROM dbo.PHIEUPHANCONG p WHERE p.MaBM = bm.MaBM AND p.MaHK = hk.MaHK));"),

    (32, "Tìm các Khoa có mở lớp học phần ở tất cả các học kỳ trong năm học 2026-2027 (phép chia).",
     "LOPHOCPHAN, MONHOC, BOMON, KHOA, HOCKY",
     "LOPHOCPHAN(MaMH, MaHK); MONHOC(MaMH, MaBM); BOMON(MaBM, MaKhoa); KHOA(MaKhoa, TenKhoa); HOCKY(MaHK, NamHoc)",
     "R ← π_{MaKhoa, MaHK}(LOPHOCPHAN ⋈ MONHOC ⋈ BOMON)\nS ← π_{MaHK}(σ_{NamHoc='2026-2027'}(HOCKY))\nKQ ← π_{MaKhoa, TenKhoa}((R ÷ S) ⋈ KHOA)",
     "Kết LOPHOCPHAN → MONHOC → BOMON để lấy quan hệ R(MaKhoa, MaHK), chia cho tập học kỳ S của năm học 2026-2027.",
     "SELECT k.MaKhoa, k.TenKhoa FROM dbo.KHOA k WHERE NOT EXISTS (SELECT 1 FROM dbo.HOCKY hk WHERE hk.NamHoc = '2026-2027' AND NOT EXISTS (SELECT 1 FROM dbo.LOPHOCPHAN hp JOIN dbo.MONHOC mh ON hp.MaMH = mh.MaMH JOIN dbo.BOMON bm ON mh.MaBM = bm.MaBM WHERE bm.MaKhoa = k.MaKhoa AND hp.MaHK = hk.MaHK));"),

    (33, "Thống kê số lượng môn học và tổng số tiết đã phân công trên từng Phiếu phân công.",
     "PHIEUPHANCONG, BOMON, CHITIET_PHIEUPHANCONG",
     "PHIEUPHANCONG(MaPhieu, MaBM, TrangThai); BOMON(MaBM, TenBM); CHITIET_PHIEUPHANCONG(MaPhieu, MaMH, SoTietPhanCong)",
     "KQ ← _{MaPhieu, TenBM, TrangThai}γ_{COUNT(DISTINCT MaMH)→SoMon, SUM(SoTietPhanCong)→TongTietPC}((PHIEUPHANCONG ⋈ BOMON) ⟕ CHITIET_PHIEUPHANCONG)",
     "Dùng nối ngoài trái ⟕ để giữ cả những phiếu chưa có dòng chi tiết và gom nhóm γ theo từng phiếu.",
     "SELECT p.MaPhieu, bm.TenBM, p.TrangThai, COUNT(DISTINCT ct.MaMH) AS SoMon, ISNULL(SUM(ct.SoTietPhanCong), 0) AS TongTietPC FROM dbo.PHIEUPHANCONG p JOIN dbo.BOMON bm ON p.MaBM = bm.MaBM LEFT JOIN dbo.CHITIET_PHIEUPHANCONG ct ON p.MaPhieu = ct.MaPhieu GROUP BY p.MaPhieu, bm.TenBM, p.TrangThai;"),

    (34, "Thống kê số lớp học phần đã mở và tổng sĩ số tối đa theo từng Môn học trong học kỳ HK1_2627.",
     "MONHOC, BOMON, LOPHOCPHAN",
     "MONHOC(MaMH, TenMH, MaBM); BOMON(MaBM, TenBM); LOPHOCPHAN(MaLHP, MaMH, MaHK, SiSoToiDa)",
     "L_HK1 ← σ_{MaHK='HK1_2627'}(LOPHOCPHAN)\nKQ ← _{MaMH, TenMH, TenBM}γ_{COUNT(DISTINCT MaLHP)→SoLopMo, SUM(SiSoToiDa)→TongSiSo}((MONHOC ⋈ BOMON) ⟕ L_HK1)",
     "Lọc lớp học phần thuộc HK1_2627 trước khi nối ngoài trái với MONHOC để thống kê cả những môn chưa mở lớp.",
     "SELECT mh.MaMH, mh.TenMH, bm.TenBM, COUNT(DISTINCT hp.MaLHP) AS SoLopMo, ISNULL(SUM(hp.SiSoToiDa), 0) AS TongSiSo FROM dbo.MONHOC mh JOIN dbo.BOMON bm ON mh.MaBM = bm.MaBM LEFT JOIN dbo.LOPHOCPHAN hp ON mh.MaMH = hp.MaMH AND hp.MaHK = 'HK1_2627' GROUP BY mh.MaMH, mh.TenMH, bm.TenBM;"),

    (35, "Thống kê tổng số buổi dạy và tổng số tiết đã xếp lịch thực tế (không tính Nghỉ) của từng giảng viên.",
     "GIAOVIEN, BOMON, PHANCONGGIANGDAY, LICHGIANGDAY",
     "GIAOVIEN(MaGV, HoTen, MaBM); BOMON(MaBM, TenBM); PHANCONGGIANGDAY(MaPC, MaGV, TrangThai); LICHGIANGDAY(MaLich, MaPC, SoTiet, TrangThai)",
     "PC_D ← σ_{TrangThai='Đã duyệt'}(PHANCONGGIANGDAY)\nL_HD ← σ_{TrangThai≠'Nghỉ'}(LICHGIANGDAY)\nKQ ← _{MaGV, HoTen, TenBM}γ_{COUNT(MaLich)→SoBuoiDay, SUM(SoTiet)→TongTietDay}((GIAOVIEN ⋈ BOMON) ⟕ PC_D ⟕ L_HD)",
     "Chuỗi nối ngoài trái 2 tầng bảo toàn toàn bộ 209 giảng viên kể cả giảng viên chưa xếp lịch.",
     "SELECT gv.MaGV, gv.HoTen, bm.TenBM, COUNT(l.MaLich) AS SoBuoiDay, ISNULL(SUM(l.SoTiet), 0) AS TongTietDay FROM dbo.GIAOVIEN gv JOIN dbo.BOMON bm ON gv.MaBM = bm.MaBM LEFT JOIN dbo.PHANCONGGIANGDAY pc ON gv.MaGV = pc.MaGV AND pc.TrangThai = N'Đã duyệt' LEFT JOIN dbo.LICHGIANGDAY l ON pc.MaPC = l.MaPC AND l.TrangThai <> N'Nghỉ' GROUP BY gv.MaGV, gv.HoTen, bm.TenBM;"),

    (36, "Thống kê số lượng lớp học phần mà mỗi Lớp chuyên ngành tham gia học ghép.",
     "LOPCHUYENNGANH, LHP_LCN",
     "LOPCHUYENNGANH(MaLCN, TenLCN, SiSo); LHP_LCN(MaLHP, MaLCN)",
     "KQ ← _{MaLCN, TenLCN, SiSo}γ_{COUNT(DISTINCT MaLHP)→SoLopHP}(LOPCHUYENNGANH ⟕ LHP_LCN)",
     "Nối ngoài trái LOPCHUYENNGANH với LHP_LCN theo MaLCN rồi gom nhóm γ đếm số lớp học phần.",
     "SELECT lcn.MaLCN, lcn.TenLCN, lcn.SiSo, COUNT(DISTINCT g.MaLHP) AS SoLopHP FROM dbo.LOPCHUYENNGANH lcn LEFT JOIN dbo.LHP_LCN g ON lcn.MaLCN = g.MaLCN GROUP BY lcn.MaLCN, lcn.TenLCN, lcn.SiSo;"),

    (37, "Liệt kê các buổi học bình thường diễn ra vào sáng Thứ Hai (Thu = 2, TietBatDau ≤ 6) kèm phòng học và tên môn học.",
     "LICHGIANGDAY, PHONGHOC, PHANCONGGIANGDAY, LOPHOCPHAN, MONHOC",
     "LICHGIANGDAY(MaLich, NgayHoc, Thu, TietBatDau, TietKetThuc, TrangThai, MaPhong, MaPC); PHONGHOC(MaPhong); PHANCONGGIANGDAY(MaPC, MaLHP); LOPHOCPHAN(MaLHP, MaMH); MONHOC(MaMH, TenMH)",
     "KQ ← π_{MaLich, NgayHoc, Thu, TietBatDau, TietKetThuc, MaPhong, MaLHP, TenMH}(σ_{Thu=2 ∧ TietBatDau≤6 ∧ LICHGIANGDAY.TrangThai='Bình thường'}(LICHGIANGDAY ⋈ PHONGHOC ⋈ PHANCONGGIANGDAY ⋈ LOPHOCPHAN ⋈ MONHOC))",
     "Khai thác trực tiếp cột tính toán PERSISTED Thu trong bảng LICHGIANGDAY thực tế, kết 5 bảng và chiếu lấy lịch sáng Thứ Hai.",
     "SELECT DISTINCT l.MaLich, l.NgayHoc, l.Thu, l.TietBatDau, l.TietKetThuc, ph.MaPhong, hp.MaLHP, mh.TenMH FROM dbo.LICHGIANGDAY l JOIN dbo.PHONGHOC ph ON l.MaPhong = ph.MaPhong JOIN dbo.PHANCONGGIANGDAY pc ON l.MaPC = pc.MaPC JOIN dbo.LOPHOCPHAN hp ON pc.MaLHP = hp.MaLHP JOIN dbo.MONHOC mh ON hp.MaMH = mh.MaMH WHERE l.Thu = 2 AND l.TietBatDau <= 6 AND l.TrangThai = N'Bình thường';"),

    (38, "Tìm các phòng Thực hành còn trống hoàn toàn trong ngày 14/09/2026 (phép hiệu).",
     "PHONGHOC, LICHGIANGDAY",
     "PHONGHOC(MaPhong, TenPhong, Toa, SucChua, LoaiPhong); LICHGIANGDAY(MaPhong, NgayHoc, TrangThai)",
     "P_TH ← π_{MaPhong}(σ_{LoaiPhong='Thực hành'}(PHONGHOC))\nP_BAN ← π_{MaPhong}(σ_{NgayHoc='2026-09-14' ∧ TrangThai≠'Nghỉ'}(LICHGIANGDAY))\nKQ ← π_{MaPhong, TenPhong, Toa, SucChua}((P_TH − P_BAN) ⋈ PHONGHOC)",
     "Lấy hiệu giữa tập phòng Thực hành và tập phòng có lịch học ngày 14/09/2026 (khác Nghỉ), sau đó kết lại với PHONGHOC.",
     "SELECT ph.MaPhong, ph.TenPhong, ph.Toa, ph.SucChua FROM dbo.PHONGHOC ph WHERE ph.MaPhong IN (SELECT MaPhong FROM dbo.PHONGHOC WHERE LoaiPhong = N'Thực hành' EXCEPT SELECT l.MaPhong FROM dbo.LICHGIANGDAY l WHERE l.NgayHoc = '2026-09-14' AND l.TrangThai <> N'Nghỉ');"),

    (39, "Thống kê số lượng lớp học phần và số phiếu phân công của từng Học kỳ.",
     "HOCKY, LOPHOCPHAN, PHIEUPHANCONG",
     "HOCKY(MaHK, TenHK, NamHoc); LOPHOCPHAN(MaLHP, MaHK); PHIEUPHANCONG(MaPhieu, MaHK)",
     "KQ ← _{MaHK, TenHK, NamHoc}γ_{COUNT(DISTINCT MaLHP)→SoLopHP, COUNT(DISTINCT MaPhieu)→SoPhieuPC}(HOCKY ⟕ LOPHOCPHAN ⟕ PHIEUPHANCONG)",
     "Dùng COUNT(DISTINCT) khi nối ngoài trái 2 nhánh song song từ HOCKY để tránh nhân bản số lượng giữa lớp học phần và phiếu phân công.",
     "SELECT hk.MaHK, hk.TenHK, hk.NamHoc, COUNT(DISTINCT hp.MaLHP) AS SoLopHP, COUNT(DISTINCT p.MaPhieu) AS SoPhieuPC FROM dbo.HOCKY hk LEFT JOIN dbo.LOPHOCPHAN hp ON hk.MaHK = hp.MaHK LEFT JOIN dbo.PHIEUPHANCONG p ON hk.MaHK = p.MaHK GROUP BY hk.MaHK, hk.TenHK, hk.NamHoc;"),

    (40, "Thống kê số lượng bộ môn, lớp chuyên ngành và môn học trực thuộc mỗi Khoa.",
     "KHOA, BOMON, LOPCHUYENNGANH, MONHOC",
     "KHOA(MaKhoa, TenKhoa); BOMON(MaBM, MaKhoa); LOPCHUYENNGANH(MaLCN, MaBM); MONHOC(MaMH, MaBM)",
     "KQ ← _{TenKhoa}γ_{COUNT(DISTINCT MaBM)→SoBoMon, COUNT(DISTINCT MaLCN)→SoLopCN, COUNT(DISTINCT MaMH)→SoMonHoc}(KHOA ⟕ BOMON ⟕ LOPCHUYENNGANH ⟕ MONHOC)",
     "Nối ngoài trái từ KHOA qua BOMON tới LOPCHUYENNGANH và MONHOC, dùng COUNT(DISTINCT) để thống kê chính xác quy mô đào tạo từng Khoa.",
     "SELECT k.TenKhoa, COUNT(DISTINCT bm.MaBM) AS SoBoMon, COUNT(DISTINCT lcn.MaLCN) AS SoLopCN, COUNT(DISTINCT mh.MaMH) AS SoMonHoc FROM dbo.KHOA k LEFT JOIN dbo.BOMON bm ON k.MaKhoa = bm.MaKhoa LEFT JOIN dbo.LOPCHUYENNGANH lcn ON bm.MaBM = lcn.MaBM LEFT JOIN dbo.MONHOC mh ON bm.MaBM = mh.MaBM GROUP BY k.TenKhoa;")
]

def build_chapter2(doc):
    doc.add_heading("CHƯƠNG 2. KHAI THÁC CƠ SỞ DỮ LIỆU BẰNG ĐẠI SỐ QUAN HỆ", level=1)

    doc.add_heading("2.1. Lược đồ cơ sở dữ liệu quan hệ phục vụ khai thác", level=2)
    add_p(doc, "Chương 2 trình bày đầy đủ 40 bài toán khai thác dữ liệu nghiệp vụ bằng Đại số quan hệ trên lược đồ 15 bảng thực tế của CSDL PhanCongGiangDay đã chuẩn hóa tại Chương 1, phân công đều cho hai thành viên: Lê Anh Minh (Bài 01–20) và Bùi Nam Đông (Bài 21–40). Mỗi bài toán bao gồm: phát biểu yêu cầu, các quan hệ và thuộc tính tham gia, biểu thức đại số quan hệ chuẩn xác, giải thích từng bước (bao gồm xử lý ngữ nghĩa tập hợp và giá trị NULL), câu truy vấn SQL đối chiếu và kết quả chạy kiểm chứng thực tế trên SQL Server.")

    res_map = {}
    for fname in ["dsqh_20_results.csv", "dsqh_21_40_results.csv"]:
        with open(os.path.join(SQL_DIR, fname), encoding="utf-8-sig") as f:
            for r in csv.DictReader(f):
                res_map[r["Id"]] = r

    doc.add_heading("2.2. Hệ thống 40 bài toán Đại số quan hệ", level=2)
    summary_rows = []

    def render_group(group_title, items):
        doc.add_heading(group_title, level=3)
        for num, title, rels, attrs, expr, explain, sql in items:
            doc.add_heading(f"Bài toán {num:02d}: {title}", level=4)
            add_bullet(doc, "Các quan hệ tham gia: ", rels)
            add_bullet(doc, "Các thuộc tính sử dụng: ", attrs)
            add_p(doc, "Biểu thức đại số quan hệ:", bold=True, indent=0, space_after=2)
            add_plain_expr(doc, expr)
            add_p(doc, f"Giải thích: {explain}")
            add_p(doc, "Câu truy vấn SQL tương đương để đối chiếu:", bold=True, indent=0, space_after=2)
            add_sql_block(doc, sql)

            r = res_map.get(f"DSQH-{num:02d}", {})
            status = r.get("Status", "N/A")
            rows_cnt = r.get("Rows", "0")
            ms = r.get("Ms", "0")
            sample = r.get("Sample", "")
            if len(sample) > 160:
                sample = sample[:160] + "..."
            add_p(doc, f"Kết quả thực thi thực tế: {status} — {rows_cnt} dòng ({ms} ms). Dòng đầu tiên minh họa: {sample or 'Không có dòng thỏa điều kiện tại thời điểm truy vấn.'}")
            summary_rows.append([str(num), "Lê Anh Minh" if num <= 20 else "Bùi Nam Đông", title[:58] + ("..." if len(title)>58 else ""), rels, f"{status} ({rows_cnt} dòng)"])

    render_group("2.2.A. Thành viên Lê Anh Minh (Bài 01 – Bài 20)", PROBLEMS_1_20)
    render_group("2.2.B. Thành viên Bùi Nam Đông (Bài 21 – Bài 40)", PROBLEMS_21_40)

    doc.add_heading("2.3. Bảng tổng hợp 40 bài toán Đại số quan hệ", level=2)
    add_styled_table(doc, ["STT", "Thành viên", "Yêu cầu khai thác", "Các quan hệ tham gia", "Kiểm chứng SQL"], summary_rows, [1.0, 2.5, 5.7, 4.4, 2.9], "2.1", "Tổng hợp 40 bài toán Đại số quan hệ và kết quả kiểm chứng", col_aligns=[WD_ALIGN_PARAGRAPH.CENTER, WD_ALIGN_PARAGRAPH.LEFT, WD_ALIGN_PARAGRAPH.LEFT, WD_ALIGN_PARAGRAPH.LEFT, WD_ALIGN_PARAGRAPH.CENTER])
