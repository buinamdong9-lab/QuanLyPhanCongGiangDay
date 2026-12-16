USE [PhanCongGiangDay_Final]
GO
-- Câu 1. Liệt kê danh sách giáo viên đang giảng dạy kèm tên bộ môn và tên khoa quản lý
SELECT gv.MaGV, gv.HoTen, gv.HocVi, gv.DinhMucTiet, bm.TenBM, k.TenKhoa
FROM dbo.GIAOVIEN AS gv
JOIN dbo.BOMON    AS bm ON bm.MaBM  = gv.MaBM
JOIN dbo.KHOA     AS k  ON k.MaKhoa = bm.MaKhoa
WHERE gv.TrangThai = N'Đang giảng dạy'
ORDER BY k.TenKhoa, bm.TenBM, gv.HoTen;
GO
-- Câu 2. Thống kê số lượng bộ môn và số lượng giáo viên trực thuộc từng khoa
SELECT k.MaKhoa, k.TenKhoa,
       COUNT(DISTINCT bm.MaBM) AS SoBoMon,
       COUNT(gv.MaGV)          AS SoGiangVien
FROM dbo.KHOA AS k
LEFT JOIN dbo.BOMON    AS bm ON bm.MaKhoa = k.MaKhoa
LEFT JOIN dbo.GIAOVIEN AS gv ON gv.MaBM   = bm.MaBM
GROUP BY k.MaKhoa, k.TenKhoa
ORDER BY SoGiangVien DESC, k.MaKhoa;
GO
-- Câu 3. Liệt kê các môn học thuộc Khoa Công nghệ thông tin và Truyền thông (CNTT-TT) có số tiết thực hành lớn hơn 0
SELECT mh.MaMH, mh.TenMH, mh.SoTinChi, mh.SoTietLT, mh.SoTietTH,
    mh.TongSoTiet, bm.TenBM
FROM dbo.MONHOC AS mh
JOIN dbo.BOMON  AS bm ON bm.MaBM  = mh.MaBM
JOIN dbo.KHOA   AS k  ON k.MaKhoa = bm.MaKhoa
WHERE k.MaKhoa = 'CNTT-TT' AND mh.SoTietTH > 0
ORDER BY mh.TongSoTiet DESC, mh.MaMH;
GO
-- Câu 4. Liệt kê các tài khoản người dùng đang hoạt động kèm họ tên giáo viên và bộ môn công tác (nếu có)
SELECT nd.MaND, nd.TenDangNhap, nd.VaiTro, gv.MaGV, gv.HoTen, bm.TenBM
FROM dbo.NGUOIDUNG AS nd
LEFT JOIN dbo.GIAOVIEN AS gv ON gv.MaGV = nd.MaGV
LEFT JOIN dbo.BOMON    AS bm ON bm.MaBM = gv.MaBM
WHERE nd.TrangThai = N'Hoạt động'
ORDER BY nd.VaiTro, nd.TenDangNhap;
GO
-- Câu 5. Tìm danh sách giáo viên đang giảng dạy nhưng chưa được cấp tài khoản đăng nhập hệ thống
SELECT gv.MaGV, gv.HoTen, gv.Email, bm.TenBM, k.TenKhoa
FROM dbo.GIAOVIEN AS gv
JOIN dbo.BOMON    AS bm ON bm.MaBM  = gv.MaBM
JOIN dbo.KHOA     AS k  ON k.MaKhoa = bm.MaKhoa
LEFT JOIN dbo.NGUOIDUNG AS nd ON nd.MaGV = gv.MaGV
WHERE gv.TrangThai = N'Đang giảng dạy' AND nd.MaND IS NULL
ORDER BY k.TenKhoa, gv.MaGV;
GO
-- Câu 6. Thống kê số lượng lớp chuyên ngành và tổng sĩ số học viên theo từng bộ môn và khoa
SELECT k.TenKhoa, bm.MaBM, bm.TenBM,
       COUNT(lcn.MaLCN)         AS SoLopChuyenNganh,
       ISNULL(SUM(lcn.SiSo), 0) AS TongSiSo
FROM dbo.BOMON AS bm
JOIN dbo.KHOA  AS k ON k.MaKhoa = bm.MaKhoa
LEFT JOIN dbo.LOPCHUYENNGANH AS lcn ON lcn.MaBM = bm.MaBM
GROUP BY k.TenKhoa, bm.MaBM, bm.TenBM
ORDER BY TongSiSo DESC;
GO
-- Câu 7. Liệt kê các lớp học phần đang mở trong học kỳ HK1_2627 kèm tên môn học, tín chỉ và tổng số tiết
SELECT hp.MaLHP, hp.TenLop, hp.SiSoToiDa, mh.MaMH, mh.TenMH,
       mh.SoTinChi, mh.TongSoTiet, hk.TenHK, hk.NamHoc
FROM dbo.LOPHOCPHAN AS hp
JOIN dbo.MONHOC     AS mh ON mh.MaMH = hp.MaMH
JOIN dbo.HOCKY      AS hk ON hk.MaHK = hp.MaHK
WHERE hp.MaHK = 'HK1_2627' AND hp.TrangThai = N'Đang mở'
ORDER BY mh.MaMH, hp.MaLHP;
GO
-- Câu 8. Thống kê các lớp học phần có ghép từ 2 lớp chuyên ngành trở lên kèm tổng sĩ số ghép
SELECT hp.MaLHP, hp.TenLop, mh.TenMH, hp.SiSoToiDa,
       COUNT(g.MaLCN) AS SoLopGhep,
       SUM(lcn.SiSo)  AS TongSiSoGhep
FROM dbo.LOPHOCPHAN     AS hp
JOIN dbo.MONHOC         AS mh  ON mh.MaMH   = hp.MaMH
JOIN dbo.LHP_LCN        AS g   ON g.MaLHP   = hp.MaLHP
JOIN dbo.LOPCHUYENNGANH AS lcn ON lcn.MaLCN = g.MaLCN
GROUP BY hp.MaLHP, hp.TenLop, mh.TenMH, hp.SiSoToiDa
HAVING COUNT(g.MaLCN) >= 2
ORDER BY TongSiSoGhep DESC;
GO
-- Câu 9. Liệt kê các môn học mà lớp chuyên ngành TTNT60 theo học trong học kỳ HK1_2627
SELECT lcn.MaLCN, lcn.TenLCN, hp.MaLHP, mh.MaMH, mh.TenMH,
       mh.SoTinChi, mh.TongSoTiet
FROM dbo.LOPCHUYENNGANH AS lcn
JOIN dbo.LHP_LCN        AS g  ON g.MaLCN = lcn.MaLCN
JOIN dbo.LOPHOCPHAN     AS hp ON hp.MaLHP = g.MaLHP
JOIN dbo.MONHOC         AS mh ON mh.MaMH  = hp.MaMH
WHERE lcn.MaLCN = 'TTNT60' AND hp.MaHK = 'HK1_2627'
ORDER BY mh.MaMH;
GO
-- Câu 10. Liệt kê chi tiết các phân công giảng dạy đã duyệt kèm giáo viên, bộ môn, vai trò và lớp học phần
SELECT pc.MaPC, hp.MaLHP, mh.TenMH, gv.MaGV, gv.HoTen,
       bm.TenBM, pc.VaiTro, pc.SoTietPhanCong, pc.NgayPhanCong
FROM dbo.PHANCONGGIANGDAY AS pc
JOIN dbo.LOPHOCPHAN       AS hp ON hp.MaLHP = pc.MaLHP
JOIN dbo.MONHOC           AS mh ON mh.MaMH  = hp.MaMH
JOIN dbo.GIAOVIEN         AS gv ON gv.MaGV  = pc.MaGV
JOIN dbo.BOMON            AS bm ON bm.MaBM  = gv.MaBM
WHERE pc.TrangThai = N'Đã duyệt'
ORDER BY pc.NgayPhanCong DESC, pc.MaPC;
GO
-- Câu 11. Thống kê số lớp và số tiết của các giáo viên có phân công đã duyệt trong HK1_2627
SELECT gv.MaGV, gv.HoTen, bm.TenBM, k.TenKhoa,
       COUNT(DISTINCT pc.MaLHP) AS SoLopGiangDay,
       SUM(pc.SoTietPhanCong)   AS TongSoTietDuyet,
       gv.DinhMucTiet
FROM dbo.PHANCONGGIANGDAY AS pc
JOIN dbo.GIAOVIEN   AS gv ON gv.MaGV  = pc.MaGV
JOIN dbo.BOMON      AS bm ON bm.MaBM  = gv.MaBM
JOIN dbo.KHOA       AS k  ON k.MaKhoa = bm.MaKhoa
JOIN dbo.LOPHOCPHAN AS hp ON hp.MaLHP = pc.MaLHP
WHERE pc.TrangThai = N'Đã duyệt' AND hp.MaHK = 'HK1_2627'
GROUP BY gv.MaGV, gv.HoTen, bm.TenBM, k.TenKhoa, gv.DinhMucTiet
ORDER BY TongSoTietDuyet DESC, gv.MaGV;
GO
-- Câu 12. Liệt kê các lớp học phần có cả Giảng chính và Trợ giảng cùng được duyệt giảng dạy
SELECT hp.MaLHP, hp.TenLop, mh.TenMH,
       COUNT(DISTINCT pc.MaGV) AS SoGiangVien
FROM dbo.LOPHOCPHAN       AS hp
JOIN dbo.MONHOC           AS mh ON mh.MaMH  = hp.MaMH
JOIN dbo.PHANCONGGIANGDAY AS pc ON pc.MaLHP = hp.MaLHP
WHERE pc.TrangThai = N'Đã duyệt'
GROUP BY hp.MaLHP, hp.TenLop, mh.TenMH
HAVING COUNT(DISTINCT pc.VaiTro) = 2
ORDER BY hp.MaLHP;
GO
-- Câu 13. Tra cứu thời khóa biểu chi tiết các buổi học diễn ra trong tháng 09/2026
SELECT l.NgayHoc, DATEPART(WEEKDAY, l.NgayHoc) AS ThuTrongTuan,
       l.TietBatDau, l.TietKetThuc, l.SoTiet,
       ph.MaPhong, ph.Toa, hp.MaLHP, mh.TenMH, gv.HoTen
FROM dbo.LICHGIANGDAY     AS l
JOIN dbo.PHONGHOC         AS ph ON ph.MaPhong = l.MaPhong
JOIN dbo.PHANCONGGIANGDAY AS pc ON pc.MaPC    = l.MaPC
JOIN dbo.LOPHOCPHAN       AS hp ON hp.MaLHP   = pc.MaLHP
JOIN dbo.MONHOC           AS mh ON mh.MaMH    = hp.MaMH
JOIN dbo.GIAOVIEN         AS gv ON gv.MaGV    = pc.MaGV
WHERE YEAR(l.NgayHoc) = 2026 AND MONTH(l.NgayHoc) = 9
  AND l.TrangThai <> N'Nghỉ'
ORDER BY l.NgayHoc, l.TietBatDau, ph.MaPhong;
GO
-- Câu 14. Thống kê số buổi sử dụng và tổng số tiết đã xếp của từng phòng học (không tính buổi Nghỉ)
SELECT ph.MaPhong, ph.TenPhong, ph.Toa, ph.LoaiPhong, ph.SucChua,
       COUNT(l.MaLich)          AS SoBuoiSuDung,
       ISNULL(SUM(l.SoTiet), 0) AS TongSoTiet
FROM dbo.PHONGHOC AS ph
LEFT JOIN dbo.LICHGIANGDAY AS l
       ON l.MaPhong = ph.MaPhong AND l.TrangThai <> N'Nghỉ'
GROUP BY ph.MaPhong, ph.TenPhong, ph.Toa, ph.LoaiPhong, ph.SucChua
ORDER BY TongSoTiet DESC, ph.MaPhong;
GO
-- Câu 15. Liệt kê lịch thi (TrangThai = N'Thi') của các lớp học phần kèm ngày thi, tiết thi, phòng thi và giáo viên
SELECT l.NgayHoc AS NgayThi, l.TietBatDau, l.TietKetThuc,
       ph.MaPhong, ph.TenPhong, hp.MaLHP, mh.TenMH,
       gv.HoTen AS GiangVienPhuTrach
FROM dbo.LICHGIANGDAY     AS l
JOIN dbo.PHONGHOC         AS ph ON ph.MaPhong = l.MaPhong
JOIN dbo.PHANCONGGIANGDAY AS pc ON pc.MaPC    = l.MaPC
JOIN dbo.LOPHOCPHAN       AS hp ON hp.MaLHP   = pc.MaLHP
JOIN dbo.MONHOC           AS mh ON mh.MaMH    = hp.MaMH
JOIN dbo.GIAOVIEN         AS gv ON gv.MaGV    = pc.MaGV
WHERE l.TrangThai = N'Thi'
ORDER BY l.NgayHoc, l.TietBatDau;
GO
-- Câu 16. Thống kê số lượng buổi học sáng (tiết 1–6) và buổi học chiều (tiết 7–12) theo từng tòa nhà
SELECT ISNULL(ph.Toa, N'Chưa phân tòa') AS ToaNha,
       SUM(CASE WHEN l.TietBatDau <= 6 THEN 1 ELSE 0 END) AS SoBuoiSang,
       SUM(CASE WHEN l.TietBatDau >= 7 THEN 1 ELSE 0 END) AS SoBuoiChieu,
       COUNT(l.MaLich) AS TongSoBuoi
FROM dbo.LICHGIANGDAY AS l
JOIN dbo.PHONGHOC     AS ph ON ph.MaPhong = l.MaPhong
WHERE l.TrangThai <> N'Nghỉ'
GROUP BY ph.Toa
ORDER BY TongSoBuoi DESC;
GO
-- Câu 17. Liệt kê các buổi giảng dạy diễn ra tại phòng H5-413 kèm tên môn học, lớp học phần và giáo viên
SELECT l.NgayHoc, l.TietBatDau, l.TietKetThuc,
       hp.MaLHP, mh.TenMH, gv.HoTen, l.TrangThai
FROM dbo.LICHGIANGDAY     AS l
JOIN dbo.PHONGHOC         AS ph ON ph.MaPhong = l.MaPhong
JOIN dbo.PHANCONGGIANGDAY AS pc ON pc.MaPC    = l.MaPC
JOIN dbo.LOPHOCPHAN       AS hp ON hp.MaLHP   = pc.MaLHP
JOIN dbo.MONHOC           AS mh ON mh.MaMH    = hp.MaMH
JOIN dbo.GIAOVIEN         AS gv ON gv.MaGV    = pc.MaGV
WHERE ph.MaPhong = 'H5-413' AND l.TrangThai <> N'Nghỉ'
ORDER BY l.NgayHoc, l.TietBatDau;
GO
-- Câu 18. Đối chiếu số tiết đã xếp lịch với số tiết được giao cho từng phân công đã duyệt, không tính buổi nghỉ và buổi thi
SELECT pc.MaPC, pc.MaLHP, mh.TenMH, gv.HoTen, pc.VaiTro,
       pc.SoTietPhanCong,
       ISNULL(SUM(l.SoTiet), 0) AS SoTietDaXepLich,
       pc.SoTietPhanCong - ISNULL(SUM(l.SoTiet), 0) AS ConChuaXep
FROM dbo.PHANCONGGIANGDAY AS pc
JOIN dbo.LOPHOCPHAN       AS hp ON hp.MaLHP = pc.MaLHP
JOIN dbo.MONHOC           AS mh ON mh.MaMH  = hp.MaMH
JOIN dbo.GIAOVIEN         AS gv ON gv.MaGV  = pc.MaGV
LEFT JOIN dbo.LICHGIANGDAY AS l
       ON l.MaPC = pc.MaPC AND l.TrangThai NOT IN (N'Nghỉ', N'Thi')
WHERE pc.TrangThai = N'Đã duyệt'
GROUP BY pc.MaPC, pc.MaLHP, mh.TenMH, gv.HoTen, pc.VaiTro, pc.SoTietPhanCong
ORDER BY ConChuaXep DESC, pc.MaPC;
GO
-- Câu 19. Thống kê số lượt thao tác trên hệ thống theo từng tài khoản người dùng và vai trò (đối chiếu NHATKY_HETHONG)
SELECT nd.MaND, nd.TenDangNhap, nd.VaiTro,
       COUNT(nk.MaNK)   AS SoLuotThaoTac,
       MAX(nk.ThoiGian) AS LanThaoTacGanNhat
FROM dbo.NGUOIDUNG AS nd
LEFT JOIN dbo.NHATKY_HETHONG AS nk ON nk.TenDangNhap = nd.TenDangNhap
GROUP BY nd.MaND, nd.TenDangNhap, nd.VaiTro
ORDER BY SoLuotThaoTac DESC, nd.TenDangNhap;
GO
-- Câu 20. Thống kê tổng số lớp học phần, tổng số tín chỉ và tổng số tiết yêu cầu theo từng bộ môn trong năm học 2026-2027
SELECT k.TenKhoa, bm.MaBM, bm.TenBM,
       COUNT(DISTINCT hp.MaLHP) AS SoLopHocPhan,
       SUM(mh.SoTinChi)         AS TongTinChi,
       SUM(mh.TongSoTiet)       AS TongSoTietYeuCau
FROM dbo.LOPHOCPHAN AS hp
JOIN dbo.HOCKY      AS hk ON hk.MaHK  = hp.MaHK
JOIN dbo.MONHOC     AS mh ON mh.MaMH  = hp.MaMH
JOIN dbo.BOMON      AS bm ON bm.MaBM  = mh.MaBM
JOIN dbo.KHOA       AS k  ON k.MaKhoa = bm.MaKhoa
WHERE hk.NamHoc = '2026-2027' AND hp.TrangThai <> N'Đã hủy'
GROUP BY k.TenKhoa, bm.MaBM, bm.TenBM
ORDER BY TongSoTietYeuCau DESC;
GO
-- Câu 21. Xếp hạng giáo viên theo tổng số tiết đã duyệt trong từng Khoa bằng CTE và hàm cửa sổ DENSE_RANK()
WITH TaiGiangDay AS (
    SELECT k.TenKhoa, bm.TenBM, gv.MaGV, gv.HoTen, gv.DinhMucTiet,
           SUM(pc.SoTietPhanCong) AS TongTiet
    FROM dbo.PHANCONGGIANGDAY AS pc
    JOIN dbo.GIAOVIEN   AS gv ON gv.MaGV  = pc.MaGV
    JOIN dbo.BOMON      AS bm ON bm.MaBM  = gv.MaBM
    JOIN dbo.KHOA       AS k  ON k.MaKhoa = bm.MaKhoa
    JOIN dbo.LOPHOCPHAN AS hp ON hp.MaLHP = pc.MaLHP
    WHERE pc.TrangThai = N'Đã duyệt' AND hp.MaHK = 'HK1_2627'
    GROUP BY k.TenKhoa, bm.TenBM, gv.MaGV, gv.HoTen, gv.DinhMucTiet
)
SELECT TenKhoa, TenBM, MaGV, HoTen, TongTiet, DinhMucTiet,
       DENSE_RANK() OVER (PARTITION BY TenKhoa
          ORDER BY TongTiet DESC) AS HangTrongKhoa
FROM TaiGiangDay
ORDER BY TenKhoa, HangTrongKhoa, MaGV;
GO
-- Câu 22. Trong học kỳ HK1_2627, tìm giáo viên có tổng số tiết đã duyệt cao hơn mức trung bình của các giáo viên có phân công đã duyệt trong cùng bộ môn.
WITH GioDayGV AS (
    SELECT gv.MaGV, gv.HoTen, gv.MaBM, bm.TenBM,
           SUM(pc.SoTietPhanCong) AS TongTiet
    FROM dbo.PHANCONGGIANGDAY AS pc
    JOIN dbo.GIAOVIEN   AS gv ON gv.MaGV  = pc.MaGV
    JOIN dbo.BOMON      AS bm ON bm.MaBM  = gv.MaBM
    JOIN dbo.LOPHOCPHAN AS hp ON hp.MaLHP = pc.MaLHP
    WHERE pc.TrangThai = N'Đã duyệt' AND hp.MaHK = 'HK1_2627'
    GROUP BY gv.MaGV, gv.HoTen, gv.MaBM, bm.TenBM
)
SELECT g.MaGV, g.HoTen, g.TenBM, g.TongTiet,
       (SELECT CAST(AVG(CAST(g2.TongTiet AS FLOAT)) AS DECIMAL(10,1))
        FROM GioDayGV AS g2 WHERE g2.MaBM = g.MaBM) AS TrungBinhBoMon
FROM GioDayGV AS g
WHERE g.TongTiet > (
    SELECT AVG(CAST(g2.TongTiet AS FLOAT))
    FROM GioDayGV AS g2 WHERE g2.MaBM = g.MaBM
)
ORDER BY g.TenBM, g.TongTiet DESC;
GO
-- Câu 23. Tìm các phòng học còn trống và đủ sức chứa cho lớp học phần 03EG vào sáng ngày 14/09/2026 (tiết 1–3) bằng NOT EXISTS
SELECT ph.MaPhong, ph.TenPhong, ph.Toa, ph.LoaiPhong, ph.SucChua
FROM dbo.PHONGHOC   AS ph
JOIN dbo.LOPHOCPHAN AS hp ON hp.MaLHP = '03EG'
WHERE ph.SucChua >= hp.SiSoToiDa
  AND NOT EXISTS (
      SELECT 1
      FROM dbo.LICHGIANGDAY AS l
      WHERE l.MaPhong = ph.MaPhong
        AND l.NgayHoc = '2026-09-14'
        AND l.TrangThai <> N'Nghỉ'
        AND l.TietBatDau <= 3 AND l.TietKetThuc >= 1
  )
ORDER BY ph.SucChua ASC, ph.MaPhong;
GO
-- Câu 24. Lập bảng xoay chéo (PIVOT) thống kê tổng số tiết giảng dạy của từng phòng học theo các tháng 8–12 năm 2026
SELECT MaPhong, TenPhong,
       ISNULL([8],  0) AS Thang08,
       ISNULL([9],  0) AS Thang09,
       ISNULL([10], 0) AS Thang10,
       ISNULL([11], 0) AS Thang11,
       ISNULL([12], 0) AS Thang12
FROM (
    SELECT ph.MaPhong, ph.TenPhong, MONTH(l.NgayHoc) AS Thang, l.SoTiet
    FROM dbo.LICHGIANGDAY AS l
    JOIN dbo.PHONGHOC     AS ph ON ph.MaPhong = l.MaPhong
    WHERE YEAR(l.NgayHoc) = 2026
      AND MONTH(l.NgayHoc) IN (8, 9, 10, 11, 12)
      AND l.TrangThai <> N'Nghỉ'
) AS Nguon
PIVOT (
    SUM(SoTiet) FOR Thang IN ([8], [9], [10], [11], [12])
) AS BangXoay
ORDER BY (ISNULL([8],0)+ISNULL([9],0)+ISNULL([10],0)+ISNULL([11],0)+ISNULL([12],0)) DESC;
GO
-- Câu 25. Tính lũy kế (Running Total) số tiết giảng dạy theo từng ngày của lớp học phần 03EG bằng SUM() OVER
SELECT l.NgayHoc, l.TietBatDau, l.TietKetThuc, l.MaPhong, l.SoTiet,
       SUM(l.SoTiet) OVER (
           PARTITION BY pc.MaLHP
           ORDER BY l.NgayHoc, l.TietBatDau
           ROWS BETWEEN UNBOUNDED PRECEDING AND CURRENT ROW
       ) AS TietLuyKe,
       mh.TongSoTiet AS TietYeuCau
FROM dbo.LICHGIANGDAY     AS l
JOIN dbo.PHANCONGGIANGDAY AS pc ON pc.MaPC  = l.MaPC
JOIN dbo.LOPHOCPHAN       AS hp ON hp.MaLHP = pc.MaLHP
JOIN dbo.MONHOC           AS mh ON mh.MaMH  = hp.MaMH
WHERE pc.MaLHP = '03EG' AND l.TrangThai NOT IN (N'Nghỉ', N'Thi')
ORDER BY l.NgayHoc, l.TietBatDau;
GO
-- Câu 26. Báo cáo tổng hợp số lớp học phần và tổng số tiết phân công đa cấp Khoa → Bộ môn → Vai trò bằng GROUP BY ROLLUP
SELECT ISNULL(k.TenKhoa, N'[Tổng toàn Học viện]') AS Khoa,
       ISNULL(bm.TenBM,  N'[Tổng cấp Khoa]')       AS BoMon,
       ISNULL(pc.VaiTro, N'[Tổng cấp Bộ môn]')     AS VaiTro,
       COUNT(DISTINCT pc.MaLHP) AS SoLopHocPhan,
       SUM(pc.SoTietPhanCong)   AS TongSoTiet
FROM dbo.PHANCONGGIANGDAY AS pc
JOIN dbo.LOPHOCPHAN AS hp ON hp.MaLHP = pc.MaLHP
JOIN dbo.MONHOC     AS mh ON mh.MaMH  = hp.MaMH
JOIN dbo.BOMON      AS bm ON bm.MaBM  = mh.MaBM
JOIN dbo.KHOA       AS k  ON k.MaKhoa = bm.MaKhoa
WHERE pc.TrangThai = N'Đã duyệt' AND hp.MaHK = 'HK1_2627'
GROUP BY ROLLUP (k.TenKhoa, bm.TenBM, pc.VaiTro);
GO
-- Câu 27. Tìm các giáo viên đang giảng dạy nhưng chưa được phân công bất kỳ lớp học phần nào trong học kỳ HK1_2627 (NOT EXISTS)
SELECT gv.MaGV, gv.HoTen, gv.HocVi, gv.DinhMucTiet, bm.TenBM, k.TenKhoa
FROM dbo.GIAOVIEN AS gv
JOIN dbo.BOMON    AS bm ON bm.MaBM  = gv.MaBM
JOIN dbo.KHOA     AS k  ON k.MaKhoa = bm.MaKhoa
WHERE gv.TrangThai = N'Đang giảng dạy'
  AND NOT EXISTS (
      SELECT 1
      FROM dbo.PHANCONGGIANGDAY AS pc
      JOIN dbo.LOPHOCPHAN       AS hp ON hp.MaLHP = pc.MaLHP
      WHERE pc.MaGV = gv.MaGV
        AND hp.MaHK = 'HK1_2627'
        AND pc.TrangThai IN (N'Chờ duyệt', N'Đã duyệt')
  )
ORDER BY k.TenKhoa, bm.TenBM, gv.MaGV;
GO
-- Câu 28. Tìm các lớp học phần có tổng sĩ số học viên ghép lớn hơn hoặc bằng sức chứa của tất cả các phòng Thực hành (ALL)
SELECT hp.MaLHP, hp.TenLop, mh.TenMH, SUM(lcn.SiSo) AS TongSiSoGhep
FROM dbo.LOPHOCPHAN     AS hp
JOIN dbo.MONHOC         AS mh  ON mh.MaMH   = hp.MaMH
JOIN dbo.LHP_LCN        AS g   ON g.MaLHP   = hp.MaLHP
JOIN dbo.LOPCHUYENNGANH AS lcn ON lcn.MaLCN = g.MaLCN
GROUP BY hp.MaLHP, hp.TenLop, mh.TenMH
HAVING SUM(lcn.SiSo) >= ALL (
    SELECT ph.SucChua FROM dbo.PHONGHOC AS ph
        WHERE ph.LoaiPhong = N'Thực hành'
)
ORDER BY TongSiSoGhep DESC;
GO
-- Câu 29. Phân tích tiến độ phân công và tiến độ xếp lịch của từng lớp học phần trong HK1_2627 bằng OUTER APPLY đa tầng
SELECT hp.MaLHP, mh.TenMH, mh.TongSoTiet AS TietYeuCau,
       ISNULL(pc.TietGC,   0) AS TietGiangChinhDuyet,
       ISNULL(pc.ChoDuyet, 0) AS SoDeXuatChoDuyet,
       ISNULL(lg.TietLich, 0) AS TietDaXepLich,
       CASE
           WHEN ISNULL(pc.TietGC, 0) = 0             THEN N'Chưa phân công'
           WHEN ISNULL(pc.TietGC, 0) < mh.TongSoTiet THEN N'Thiếu tiết'
           WHEN ISNULL(pc.TietGC, 0) = mh.TongSoTiet THEN N'Đủ tiết'
           ELSE N'Vượt tiết'
       END AS TrangThaiPhanCong
FROM dbo.LOPHOCPHAN AS hp
JOIN dbo.MONHOC     AS mh ON mh.MaMH = hp.MaMH
OUTER APPLY (
    SELECT SUM(CASE WHEN p.TrangThai = N'Đã duyệt'
        AND p.VaiTro = N'Giảng chính' THEN p.SoTietPhanCong
        ELSE 0 END) AS TietGC,
           SUM(CASE WHEN p.TrangThai = N'Chờ duyệt' THEN 1
          ELSE 0 END) AS ChoDuyet
    FROM dbo.PHANCONGGIANGDAY AS p
    WHERE p.MaLHP = hp.MaLHP
) AS pc
OUTER APPLY (
    SELECT SUM(l.SoTiet) AS TietLich
    FROM dbo.LICHGIANGDAY     AS l
    JOIN dbo.PHANCONGGIANGDAY AS p2 ON p2.MaPC = l.MaPC
    WHERE p2.MaLHP = hp.MaLHP AND l.TrangThai NOT IN (N'Nghỉ', N'Thi')
) AS lg
WHERE hp.MaHK = 'HK1_2627'
ORDER BY TrangThaiPhanCong, hp.MaLHP;
GO
-- Câu 30. Tìm ba ngày có tổng số tiết cao nhất, kể cả các ngày đồng hạng ở vị trí cuối, và liệt kê lớp học phần tương ứng
SELECT TOP (3) WITH TIES
       l.NgayHoc,
       COUNT(l.MaLich) AS SoBuoiHoc,
       SUM(l.SoTiet)   AS TongSoTietTrongNgay,
       STRING_AGG(CAST(pc.MaLHP AS NVARCHAR(MAX)), N', ')
           WITHIN GROUP (ORDER BY l.TietBatDau) AS DanhSachLop
FROM dbo.LICHGIANGDAY     AS l
JOIN dbo.PHANCONGGIANGDAY AS pc ON pc.MaPC = l.MaPC
WHERE l.TrangThai <> N'Nghỉ'
GROUP BY l.NgayHoc
ORDER BY TongSoTietTrongNgay DESC;
GO
-- Câu 31. Ngăn hai buổi học trùng phòng và giao nhau về tiết học
EXEC sys.sp_helptext N'dbo.trg_Lich_KiemTraTrungPhong';
GO
-- Câu 32. Kiểm soát phân công đã duyệt trùng giáo viên và lớp học phần
EXEC sys.sp_helptext N'dbo.trg_PhanCong_ChongTrungDuyet';
GO
-- Câu 33. Kiểm tra khóa tuyển sinh khi ghép lớp
EXEC sys.sp_helptext N'dbo.trg_LHP_LCN_CungKhoa';
GO
-- Câu 34. Kiểm soát việc đổi khóa của lớp chuyên ngành đã ghép
EXEC sys.sp_helptext N'dbo.trg_LCN_DoiKhoaKhiDaGhep';
GO
-- Câu 35. Tính tiến độ phân công của một lớp học phần
EXEC sys.sp_helptext N'dbo.fn_TienDoLopHocPhan';
GO
-- Câu 36. Tổng hợp khối lượng giảng dạy của giáo viên
EXEC sys.sp_helptext N'dbo.fn_KhoiLuongGiaoVien';
GO
-- Câu 37. Ghi, duyệt và triển khai phiếu theo lớp học phần
EXEC sys.sp_helptext N'dbo.sp_B_Ghi';
GO
-- Câu 38. Thêm buổi học và kiểm tra các điều kiện lập lịch
EXEC sys.sp_helptext N'dbo.sp_ThemLichGiangDay';
GO
-- Câu 39. Gợi ý giáo viên cho lớp học phần
EXEC sys.sp_helptext N'dbo.sp_GoiY_PhanCong';
GO
-- Câu 40. Thống kê giờ dạy theo học kỳ
EXEC sys.sp_helptext N'dbo.sp_ThongKeGioDay';
GO
-- Câu 41. Liệt kê danh sách giáo viên có học vị Tiến sĩ kèm bộ môn và khoa công tác
SELECT gv.MaGV, gv.HoTen, gv.HocVi, gv.DinhMucTiet, bm.TenBM, k.TenKhoa
FROM dbo.GIAOVIEN AS gv
JOIN dbo.BOMON    AS bm ON bm.MaBM  = gv.MaBM
JOIN dbo.KHOA     AS k  ON k.MaKhoa = bm.MaKhoa
WHERE gv.HocVi IN (N'Tiến sĩ', N'PGS.TS', N'GS.TS')
ORDER BY k.TenKhoa, gv.HocVi, gv.HoTen;
GO
-- Câu 42. Thống kê số lượng môn học, tổng số tín chỉ và tổng số tiết lý thuyết/thực hành theo từng khoa
SELECT k.MaKhoa, k.TenKhoa,
       COUNT(mh.MaMH)             AS SoMonHoc,
       ISNULL(SUM(mh.SoTinChi),0) AS TongTinChi,
       ISNULL(SUM(mh.SoTietLT),0) AS TongTietLT,
       ISNULL(SUM(mh.SoTietTH),0) AS TongTietTH
FROM dbo.KHOA AS k
LEFT JOIN dbo.BOMON  AS bm ON bm.MaKhoa = k.MaKhoa
LEFT JOIN dbo.MONHOC AS mh ON mh.MaBM   = bm.MaBM
GROUP BY k.MaKhoa, k.TenKhoa
ORDER BY SoMonHoc DESC;
GO
-- Câu 43. Liệt kê các phòng học có sức chứa từ 100 trở lên kèm số buổi đã xếp lịch trong học kỳ HK1_2627
SELECT ph.MaPhong, ph.TenPhong, ph.Toa, ph.SucChua,
       COUNT(l.MaLich) AS SoBuoiTrongHK
FROM dbo.PHONGHOC AS ph
LEFT JOIN dbo.LICHGIANGDAY     AS l  ON l.MaPhong = ph.MaPhong
    AND l.TrangThai <> N'Nghỉ'
LEFT JOIN dbo.PHANCONGGIANGDAY AS pc ON pc.MaPC   = l.MaPC
LEFT JOIN dbo.LOPHOCPHAN       AS hp ON hp.MaLHP  = pc.MaLHP
    AND hp.MaHK = 'HK1_2627'
WHERE ph.SucChua >= 100
GROUP BY ph.MaPhong, ph.TenPhong, ph.Toa, ph.SucChua
ORDER BY SoBuoiTrongHK DESC, ph.SucChua DESC;
GO
-- Câu 44. Thống kê số lớp học phần và tổng số tiết đã ghi trên từng phiếu.
SELECT p.MaPhieu, hk.TenHK, hk.NamHoc, bm.TenBM, p.TrangThai, p.HanNop,
       COUNT(DISTINCT ct.MaLHP) AS SoLop,
       ISNULL(SUM(ct.SoTietPhanCong), 0) AS TongTietDeXuat
FROM dbo.PHIEUPHANCONG AS p
JOIN dbo.HOCKY         AS hk ON hk.MaHK   = p.MaHK
JOIN dbo.BOMON         AS bm ON bm.MaBM   = p.MaBM
LEFT JOIN dbo.CHITIET_PHIEUPHANCONG AS ct ON ct.MaPhieu = p.MaPhieu
GROUP BY p.MaPhieu, hk.TenHK, hk.NamHoc, bm.TenBM, p.TrangThai, p.HanNop,
    p.NgayTao
ORDER BY p.NgayTao DESC, p.MaPhieu;
GO
-- Câu 45. Liệt kê chi tiết các dòng phân công trong phiếu (CHITIET_PHIEUPHANCONG) kèm môn học, giáo viên và trạng thái phiếu
SELECT p.MaPhieu, p.TrangThai AS TrangThaiPhieu, bm.TenBM,
       mh.MaMH, mh.TenMH, mh.TongSoTiet,
       gv.MaGV, gv.HoTen AS GiangVienDeXuat, ct.VaiTro, ct.SoTietPhanCong
FROM dbo.CHITIET_PHIEUPHANCONG AS ct
JOIN dbo.PHIEUPHANCONG         AS p  ON p.MaPhieu = ct.MaPhieu
JOIN dbo.BOMON                 AS bm ON bm.MaBM   = p.MaBM
JOIN dbo.LOPHOCPHAN AS h ON h.MaLHP = ct.MaLHP
JOIN dbo.MONHOC AS mh ON mh.MaMH = h.MaMH
LEFT JOIN dbo.GIAOVIEN         AS gv ON gv.MaGV   = ct.MaGV
ORDER BY p.MaPhieu, mh.MaMH;
GO
-- Câu 46. Thống kê số lượng lớp học phần theo từng trạng thái (Đang mở, Đã đóng, Đã hủy) của mỗi học kỳ
SELECT hk.MaHK, hk.TenHK, hk.NamHoc,
       SUM(CASE WHEN hp.TrangThai = N'Đang mở' THEN 1
          ELSE 0 END) AS LopDangMo,
       SUM(CASE WHEN hp.TrangThai = N'Đã đóng' THEN 1
          ELSE 0 END) AS LopDaDong,
       SUM(CASE WHEN hp.TrangThai = N'Đã hủy'  THEN 1
          ELSE 0 END) AS LopDaHuy,
       COUNT(hp.MaLHP) AS TongLopHP
FROM dbo.HOCKY AS hk
LEFT JOIN dbo.LOPHOCPHAN AS hp ON hp.MaHK = hk.MaHK
GROUP BY hk.MaHK, hk.TenHK, hk.NamHoc, hk.NgayBatDau
ORDER BY hk.NgayBatDau DESC;
GO
-- Câu 47. Tìm các môn học chưa mở bất kỳ lớp học phần nào trong học kỳ HK2_2627 kèm tên bộ môn và khoa
SELECT mh.MaMH, mh.TenMH, mh.SoTinChi, bm.TenBM, k.TenKhoa
FROM dbo.MONHOC AS mh
JOIN dbo.BOMON  AS bm ON bm.MaBM  = mh.MaBM
JOIN dbo.KHOA   AS k  ON k.MaKhoa = bm.MaKhoa
LEFT JOIN dbo.LOPHOCPHAN AS hp
       ON hp.MaMH = mh.MaMH AND hp.MaHK = 'HK2_2627'
WHERE hp.MaLHP IS NULL
ORDER BY k.TenKhoa, bm.TenBM, mh.MaMH;
GO
-- Câu 48. Liệt kê các lớp chuyên ngành khóa K60 kèm bộ môn, khoa và số lượng lớp học phần đã ghép
SELECT lcn.MaLCN, lcn.TenLCN, lcn.SiSo, bm.TenBM, k.TenKhoa,
       COUNT(g.MaLHP) AS SoLopHocPhanGhep
FROM dbo.LOPCHUYENNGANH AS lcn
JOIN dbo.BOMON          AS bm ON bm.MaBM  = lcn.MaBM
JOIN dbo.KHOA           AS k  ON k.MaKhoa = bm.MaKhoa
LEFT JOIN dbo.LHP_LCN   AS g  ON g.MaLCN  = lcn.MaLCN
WHERE lcn.KhoaHoc = 'K60'
GROUP BY lcn.MaLCN, lcn.TenLCN, lcn.SiSo, bm.TenBM, k.TenKhoa
ORDER BY SoLopHocPhanGhep DESC, lcn.MaLCN;
GO
-- Câu 49. Thống kê tổng số tiết Giảng chính và Trợ giảng đã duyệt theo từng khoa trong học kỳ HK1_2627
SELECT k.MaKhoa, k.TenKhoa,
       SUM(CASE WHEN pc.VaiTro = N'Giảng chính' THEN pc.SoTietPhanCong
          ELSE 0 END) AS TongTietGiangChinh,
       SUM(CASE WHEN pc.VaiTro = N'Trợ giảng'   THEN pc.SoTietPhanCong
          ELSE 0 END) AS TongTietTroGiang,
       SUM(pc.SoTietPhanCong) AS TongCong
FROM dbo.PHANCONGGIANGDAY AS pc
JOIN dbo.LOPHOCPHAN AS hp ON hp.MaLHP = pc.MaLHP
JOIN dbo.MONHOC     AS mh ON mh.MaMH  = hp.MaMH
JOIN dbo.BOMON      AS bm ON bm.MaBM  = mh.MaBM
JOIN dbo.KHOA       AS k  ON k.MaKhoa = bm.MaKhoa
WHERE pc.TrangThai = N'Đã duyệt' AND hp.MaHK = 'HK1_2627'
GROUP BY k.MaKhoa, k.TenKhoa
ORDER BY TongCong DESC;
GO
-- Câu 50. Liệt kê các giáo viên có tổng số tiết đã duyệt đạt từ 50% định mức giờ chuẩn trở lên trong HK1_2627
SELECT gv.MaGV, gv.HoTen, bm.TenBM, k.TenKhoa, gv.DinhMucTiet,
       SUM(pc.SoTietPhanCong) AS TongTietDuyet,
       CAST(SUM(pc.SoTietPhanCong) * 100.0 / gv.DinhMucTiet AS
          DECIMAL(5,1)) AS TyLePct
FROM dbo.PHANCONGGIANGDAY AS pc
JOIN dbo.GIAOVIEN   AS gv ON gv.MaGV  = pc.MaGV
JOIN dbo.BOMON      AS bm ON bm.MaBM  = gv.MaBM
JOIN dbo.KHOA       AS k  ON k.MaKhoa = bm.MaKhoa
JOIN dbo.LOPHOCPHAN AS hp ON hp.MaLHP = pc.MaLHP
WHERE pc.TrangThai = N'Đã duyệt' AND hp.MaHK = 'HK1_2627'
    AND gv.DinhMucTiet > 0
GROUP BY gv.MaGV, gv.HoTen, bm.TenBM, k.TenKhoa, gv.DinhMucTiet
HAVING SUM(pc.SoTietPhanCong) >= gv.DinhMucTiet * 0.5
ORDER BY TyLePct DESC;
GO
-- Câu 51. Liệt kê các buổi học diễn ra vào Thứ Sáu (DATEPART(WEEKDAY) = 6) trong tháng 08/2026 kèm phòng học và giáo viên
SELECT l.NgayHoc, l.TietBatDau, l.TietKetThuc, ph.MaPhong,
       hp.MaLHP, mh.TenMH, gv.HoTen
FROM dbo.LICHGIANGDAY     AS l
JOIN dbo.PHONGHOC         AS ph ON ph.MaPhong = l.MaPhong
JOIN dbo.PHANCONGGIANGDAY AS pc ON pc.MaPC    = l.MaPC
JOIN dbo.LOPHOCPHAN       AS hp ON hp.MaLHP   = pc.MaLHP
JOIN dbo.MONHOC           AS mh ON mh.MaMH    = hp.MaMH
JOIN dbo.GIAOVIEN         AS gv ON gv.MaGV    = pc.MaGV
WHERE DATEPART(WEEKDAY, l.NgayHoc) = 6
  AND YEAR(l.NgayHoc) = 2026 AND MONTH(l.NgayHoc) = 8
  AND l.TrangThai <> N'Nghỉ'
ORDER BY l.NgayHoc, l.TietBatDau;
GO
-- Câu 52. Thống kê tổng số buổi và tỷ lệ (%) buổi Thi theo từng khoa trong học kỳ HK1_2627
SELECT k.TenKhoa,
       COUNT(l.MaLich) AS TongBuoi,
       SUM(CASE WHEN l.TrangThai = N'Thi' THEN 1 ELSE 0 END) AS SoBuoiThi,
       CAST(SUM(CASE WHEN l.TrangThai = N'Thi' THEN 1 ELSE 0 END) * 100.0
            / NULLIF(COUNT(l.MaLich), 0) AS DECIMAL(5,2)) AS TyLeThiPct
FROM dbo.LICHGIANGDAY     AS l
JOIN dbo.PHANCONGGIANGDAY AS pc ON pc.MaPC  = l.MaPC
JOIN dbo.LOPHOCPHAN       AS hp ON hp.MaLHP = pc.MaLHP
JOIN dbo.MONHOC           AS mh ON mh.MaMH  = hp.MaMH
JOIN dbo.BOMON            AS bm ON bm.MaBM  = mh.MaBM
JOIN dbo.KHOA             AS k  ON k.MaKhoa = bm.MaKhoa
WHERE hp.MaHK = 'HK1_2627'
GROUP BY k.TenKhoa
ORDER BY TyLeThiPct DESC;
GO
-- Câu 53. Liệt kê danh sách tài khoản Trưởng khoa và Chủ nhiệm bộ môn kèm họ tên, bộ môn và khoa quản lý
SELECT nd.MaND, nd.TenDangNhap, nd.VaiTro, nd.TrangThai,
       gv.MaGV, gv.HoTen, bm.TenBM, k.TenKhoa
FROM dbo.NGUOIDUNG AS nd
JOIN dbo.GIAOVIEN  AS gv ON gv.MaGV  = nd.MaGV
JOIN dbo.BOMON     AS bm ON bm.MaBM  = gv.MaBM
JOIN dbo.KHOA      AS k  ON k.MaKhoa = bm.MaKhoa
WHERE nd.VaiTro IN (N'Trưởng khoa', N'Chủ nhiệm bộ môn')
ORDER BY k.TenKhoa, nd.VaiTro, bm.TenBM;
GO
-- Câu 54. Thống kê số lượng buổi giảng theo từng thứ trong tuần và loại phòng học
SELECT DATEPART(WEEKDAY, l.NgayHoc) AS ThuTrongTuan,
       ISNULL(ph.LoaiPhong, N'Khác') AS LoaiPhong,
       COUNT(l.MaLich) AS SoBuoiGiang,
       SUM(l.SoTiet)   AS TongSoTiet
FROM dbo.LICHGIANGDAY AS l
JOIN dbo.PHONGHOC     AS ph ON ph.MaPhong = l.MaPhong
WHERE l.TrangThai <> N'Nghỉ'
GROUP BY DATEPART(WEEKDAY, l.NgayHoc), ph.LoaiPhong
ORDER BY ThuTrongTuan, TongSoTiet DESC;
GO
-- Câu 55. Đối chiếu sĩ số tối đa của lớp học phần với sức chứa phòng học đã xếp lịch (tìm độ dư chỗ ngồi nhỏ nhất)
SELECT DISTINCT hp.MaLHP, hp.TenLop, mh.TenMH, hp.SiSoToiDa,
       ph.MaPhong, ph.TenPhong, ph.SucChua,
       (ph.SucChua - hp.SiSoToiDa) AS ChoNgoiDu
FROM dbo.LICHGIANGDAY     AS l
JOIN dbo.PHANCONGGIANGDAY AS pc ON pc.MaPC    = l.MaPC
JOIN dbo.LOPHOCPHAN       AS hp ON hp.MaLHP   = pc.MaLHP
JOIN dbo.MONHOC           AS mh ON mh.MaMH    = hp.MaMH
JOIN dbo.PHONGHOC         AS ph ON ph.MaPhong = l.MaPhong
WHERE l.TrangThai <> N'Nghỉ'
ORDER BY ChoNgoiDu ASC, hp.MaLHP;
GO
-- Câu 56. Thống kê số lượng giáo viên theo từng học vị trong mỗi khoa
SELECT k.TenKhoa, ISNULL(gv.HocVi, N'Chưa cập nhật') AS HocVi,
       COUNT(gv.MaGV) AS SoGiangVien
FROM dbo.GIAOVIEN AS gv
JOIN dbo.BOMON    AS bm ON bm.MaBM  = gv.MaBM
JOIN dbo.KHOA     AS k  ON k.MaKhoa = bm.MaKhoa
WHERE gv.TrangThai = N'Đang giảng dạy'
GROUP BY k.TenKhoa, gv.HocVi
ORDER BY k.TenKhoa, SoGiangVien DESC;
GO
-- Câu 57. Tra cứu lịch giảng dạy chi tiết của giáo viên GV001 trong học kỳ HK1_2627 kèm phòng học và môn học
SELECT gv.MaGV, gv.HoTen, l.NgayHoc, DATEPART(WEEKDAY, l.NgayHoc) AS Thu,
       l.TietBatDau, l.TietKetThuc, ph.MaPhong, hp.MaLHP, mh.TenMH,
          l.TrangThai
FROM dbo.LICHGIANGDAY     AS l
JOIN dbo.PHANCONGGIANGDAY AS pc ON pc.MaPC    = l.MaPC
JOIN dbo.GIAOVIEN         AS gv ON gv.MaGV    = pc.MaGV
JOIN dbo.LOPHOCPHAN       AS hp ON hp.MaLHP   = pc.MaLHP
JOIN dbo.MONHOC           AS mh ON mh.MaMH    = hp.MaMH
JOIN dbo.PHONGHOC         AS ph ON ph.MaPhong = l.MaPhong
WHERE gv.MaGV = 'GV001' AND hp.MaHK = 'HK1_2627' AND l.TrangThai <> N'Nghỉ'
ORDER BY l.NgayHoc, l.TietBatDau;
GO
-- Câu 58. Thống kê tổng số buổi giảng và tổng số tiết đã xếp lịch theo từng bộ môn
SELECT k.TenKhoa, bm.TenBM,
       COUNT(l.MaLich)          AS SoBuoiDaXep,
       ISNULL(SUM(l.SoTiet), 0) AS TongTietDaXep
FROM dbo.BOMON AS bm
JOIN dbo.KHOA  AS k ON k.MaKhoa = bm.MaKhoa
LEFT JOIN dbo.MONHOC           AS mh ON mh.MaBM  = bm.MaBM
LEFT JOIN dbo.LOPHOCPHAN       AS hp ON hp.MaMH  = mh.MaMH
LEFT JOIN dbo.PHANCONGGIANGDAY AS pc ON pc.MaLHP = hp.MaLHP
    AND pc.TrangThai = N'Đã duyệt'
LEFT JOIN dbo.LICHGIANGDAY     AS l  ON l.MaPC   = pc.MaPC
    AND l.TrangThai NOT IN (N'Nghỉ', N'Thi')
GROUP BY k.TenKhoa, bm.TenBM
ORDER BY TongTietDaXep DESC;
GO
-- Câu 59. Liệt kê các bản ghi nhật ký hệ thống gần nhất kèm vai trò người thực hiện từ bảng NGUOIDUNG
SELECT TOP (20)
       nk.MaNK, nk.ThoiGian, nk.TenDangNhap, nd.VaiTro,
       nk.HanhDong, nk.DoiTuong, nk.MaDoiTuong, nk.ChiTiet
FROM dbo.NHATKY_HETHONG AS nk
LEFT JOIN dbo.NGUOIDUNG AS nd ON nd.TenDangNhap = nk.TenDangNhap
ORDER BY nk.ThoiGian DESC;
GO
-- Câu 60. Thống kê số lượng tài khoản đang hoạt động và bị khóa theo từng khoa thông qua liên kết giáo viên
SELECT k.TenKhoa,
       SUM(CASE WHEN nd.TrangThai = N'Hoạt động' THEN 1
          ELSE 0 END) AS TaiKhoanHoatDong,
       SUM(CASE WHEN nd.TrangThai = N'Bị khóa'      THEN 1
          ELSE 0 END) AS TaiKhoanKhoa,
       COUNT(nd.MaND) AS TongTaiKhoan
FROM dbo.NGUOIDUNG AS nd
JOIN dbo.GIAOVIEN  AS gv ON gv.MaGV  = nd.MaGV
JOIN dbo.BOMON     AS bm ON bm.MaBM  = gv.MaBM
JOIN dbo.KHOA      AS k  ON k.MaKhoa = bm.MaKhoa
GROUP BY k.TenKhoa
ORDER BY TongTaiKhoan DESC;
GO
-- Câu 61. Dùng CTE và ROW_NUMBER() để chọn hai giáo viên có tổng số tiết đã duyệt cao nhất ở mỗi bộ môn trong học kỳ HK1_2627. Nếu bằng số tiết, ưu tiên mã giáo viên nhỏ hơn.
WITH XepHangBM AS (
    SELECT bm.MaBM, bm.TenBM, k.TenKhoa, gv.MaGV, gv.HoTen,
           SUM(pc.SoTietPhanCong) AS TongTiet,
           ROW_NUMBER() OVER (PARTITION BY bm.MaBM
          ORDER BY SUM(pc.SoTietPhanCong) DESC, gv.MaGV) AS ThuHang
    FROM dbo.PHANCONGGIANGDAY AS pc
    JOIN dbo.GIAOVIEN   AS gv ON gv.MaGV  = pc.MaGV
    JOIN dbo.BOMON      AS bm ON bm.MaBM  = gv.MaBM
    JOIN dbo.KHOA       AS k  ON k.MaKhoa = bm.MaKhoa
    JOIN dbo.LOPHOCPHAN AS hp ON hp.MaLHP = pc.MaLHP
    WHERE pc.TrangThai = N'Đã duyệt' AND hp.MaHK = 'HK1_2627'
    GROUP BY bm.MaBM, bm.TenBM, k.TenKhoa, gv.MaGV, gv.HoTen
)
SELECT TenKhoa, TenBM, ThuHang, MaGV, HoTen, TongTiet
FROM XepHangBM
WHERE ThuHang <= 2
ORDER BY TenKhoa, TenBM, ThuHang;
GO
-- Câu 62. Tính tỷ trọng (%) số tiết giảng dạy của từng bộ môn trên tổng số tiết toàn Khoa bằng SUM() OVER (PARTITION BY)
WITH TietBM AS (
    SELECT k.MaKhoa, k.TenKhoa, bm.MaBM, bm.TenBM,
           SUM(pc.SoTietPhanCong) AS TongTietBM
    FROM dbo.PHANCONGGIANGDAY AS pc
    JOIN dbo.LOPHOCPHAN AS hp ON hp.MaLHP = pc.MaLHP
    JOIN dbo.MONHOC     AS mh ON mh.MaMH  = hp.MaMH
    JOIN dbo.BOMON      AS bm ON bm.MaBM  = mh.MaBM
    JOIN dbo.KHOA       AS k  ON k.MaKhoa = bm.MaKhoa
    WHERE pc.TrangThai = N'Đã duyệt' AND hp.MaHK = 'HK1_2627'
    GROUP BY k.MaKhoa, k.TenKhoa, bm.MaBM, bm.TenBM
)
SELECT TenKhoa, TenBM, TongTietBM,
       SUM(TongTietBM) OVER (PARTITION BY MaKhoa) AS TongTietKhoa,
       CAST(TongTietBM * 100.0 / NULLIF(SUM(TongTietBM) OVER (PARTITION BY
          MaKhoa), 0) AS DECIMAL(5,2)) AS TyTrongKhoaPct
FROM TietBM
ORDER BY TenKhoa, TyTrongKhoaPct DESC;
GO
-- Câu 63. Tìm các giáo viên vừa đảm nhận vai trò Giảng chính vừa đảm nhận vai trò Trợ giảng trong HK1_2627 bằng INTERSECT
WITH GvHaiVaiTro AS (
    SELECT pc.MaGV
    FROM dbo.PHANCONGGIANGDAY AS pc
    JOIN dbo.LOPHOCPHAN AS hp ON hp.MaLHP = pc.MaLHP
    WHERE hp.MaHK = 'HK1_2627' AND pc.TrangThai = N'Đã duyệt'
        AND pc.VaiTro = N'Giảng chính'
    INTERSECT
    SELECT pc.MaGV
    FROM dbo.PHANCONGGIANGDAY AS pc
    JOIN dbo.LOPHOCPHAN AS hp ON hp.MaLHP = pc.MaLHP
    WHERE hp.MaHK = 'HK1_2627' AND pc.TrangThai = N'Đã duyệt'
        AND pc.VaiTro = N'Trợ giảng'
)
SELECT gv.MaGV, gv.HoTen, gv.HocVi, bm.TenBM, k.TenKhoa
FROM GvHaiVaiTro AS g
JOIN dbo.GIAOVIEN AS gv ON gv.MaGV  = g.MaGV
JOIN dbo.BOMON    AS bm ON bm.MaBM  = gv.MaBM
JOIN dbo.KHOA     AS k  ON k.MaKhoa = bm.MaKhoa
ORDER BY k.TenKhoa, gv.MaGV;
GO
-- Câu 64. Tìm các lớp chuyên ngành học môn Tư tưởng Hồ Chí Minh (48AE) nhưng không học môn Tiếng Anh A22 (72BN) bằng EXCEPT
WITH LopChiHoc48AE AS (
    SELECT g.MaLCN
    FROM dbo.LHP_LCN    AS g
    JOIN dbo.LOPHOCPHAN AS hp ON hp.MaLHP = g.MaLHP
    WHERE hp.MaMH = '48AE' AND hp.MaHK = 'HK1_2627'
    EXCEPT
    SELECT g.MaLCN
    FROM dbo.LHP_LCN    AS g
    JOIN dbo.LOPHOCPHAN AS hp ON hp.MaLHP = g.MaLHP
    WHERE hp.MaMH = '72BN' AND hp.MaHK = 'HK1_2627'
)
SELECT lcn.MaLCN, lcn.TenLCN, lcn.SiSo, bm.TenBM, k.TenKhoa
FROM LopChiHoc48AE AS x
JOIN dbo.LOPCHUYENNGANH AS lcn ON lcn.MaLCN = x.MaLCN
JOIN dbo.BOMON          AS bm  ON bm.MaBM   = lcn.MaBM
JOIN dbo.KHOA           AS k   ON k.MaKhoa  = bm.MaKhoa
ORDER BY k.TenKhoa, lcn.MaLCN;
GO
-- Câu 65. Lập bảng xoay chéo (PIVOT) thống kê số lượng phân công theo 4 trạng thái cho từng Khoa
SELECT TenKhoa,
       ISNULL([Chờ duyệt], 0) AS ChoDuyet,
       ISNULL([Đã duyệt],  0) AS DaDuyet,
       ISNULL([Từ chối],   0) AS TuChoi,
       ISNULL([Đã hủy],    0) AS DaHuy
FROM (
    SELECT k.TenKhoa, pc.TrangThai, pc.MaPC
    FROM dbo.PHANCONGGIANGDAY AS pc
    JOIN dbo.LOPHOCPHAN AS hp ON hp.MaLHP = pc.MaLHP
    JOIN dbo.MONHOC     AS mh ON mh.MaMH  = hp.MaMH
    JOIN dbo.BOMON      AS bm ON bm.MaBM  = mh.MaBM
    JOIN dbo.KHOA       AS k  ON k.MaKhoa = bm.MaKhoa
) AS Nguon
PIVOT (
    COUNT(MaPC) FOR TrangThai IN ([Chờ duyệt], [Đã duyệt], [Từ chối],
        [Đã hủy])
) AS BangTrangThai
ORDER BY DaDuyet DESC;
GO
-- Câu 66. Thống kê đa chiều số buổi học và tổng số tiết theo Khoa và Loại phòng bằng GROUP BY CUBE
SELECT ISNULL(k.TenKhoa, N'[Tất cả Khoa]')        AS Khoa,
       ISNULL(ph.LoaiPhong, N'[Tất cả Loại phòng]') AS LoaiPhong,
       COUNT(l.MaLich) AS SoBuoiHoc,
       SUM(l.SoTiet)   AS TongSoTiet
FROM dbo.LICHGIANGDAY     AS l
JOIN dbo.PHONGHOC         AS ph ON ph.MaPhong = l.MaPhong
JOIN dbo.PHANCONGGIANGDAY AS pc ON pc.MaPC    = l.MaPC
JOIN dbo.LOPHOCPHAN       AS hp ON hp.MaLHP   = pc.MaLHP
JOIN dbo.MONHOC           AS mh ON mh.MaMH    = hp.MaMH
JOIN dbo.BOMON            AS bm ON bm.MaBM    = mh.MaBM
JOIN dbo.KHOA             AS k  ON k.MaKhoa   = bm.MaKhoa
WHERE l.TrangThai <> N'Nghỉ' AND hp.MaHK = 'HK1_2627'
GROUP BY CUBE (k.TenKhoa, ph.LoaiPhong);
GO
-- Câu 67. Tìm các phòng học chưa từng được sử dụng để xếp lịch Thi trong học kỳ HK1_2627 bằng NOT EXISTS
SELECT ph.MaPhong, ph.TenPhong, ph.Toa, ph.LoaiPhong, ph.SucChua
FROM dbo.PHONGHOC AS ph
WHERE NOT EXISTS (
    SELECT 1
    FROM dbo.LICHGIANGDAY     AS l
    JOIN dbo.PHANCONGGIANGDAY AS pc ON pc.MaPC  = l.MaPC
    JOIN dbo.LOPHOCPHAN       AS hp ON hp.MaLHP = pc.MaLHP
    WHERE l.MaPhong   = ph.MaPhong
      AND hp.MaHK     = 'HK1_2627'
      AND l.TrangThai = N'Thi'
)
ORDER BY ph.Toa, ph.MaPhong;
GO
-- Câu 68. Tìm các cặp giáo viên cùng được phân công giảng dạy chung một lớp học phần bằng Self-Join trên PHANCONGGIANGDAY
SELECT hp.MaLHP, mh.TenMH,
       gv1.MaGV AS MaGV1, gv1.HoTen AS GiangVien1, p1.VaiTro AS VaiTro1,
       gv2.MaGV AS MaGV2, gv2.HoTen AS GiangVien2, p2.VaiTro AS VaiTro2
FROM dbo.PHANCONGGIANGDAY AS p1
JOIN dbo.PHANCONGGIANGDAY AS p2
  ON p2.MaLHP = p1.MaLHP AND p2.MaGV > p1.MaGV
 AND p1.TrangThai = N'Đã duyệt' AND p2.TrangThai = N'Đã duyệt'
JOIN dbo.LOPHOCPHAN AS hp  ON hp.MaLHP = p1.MaLHP
JOIN dbo.MONHOC     AS mh  ON mh.MaMH  = hp.MaMH
JOIN dbo.GIAOVIEN   AS gv1 ON gv1.MaGV = p1.MaGV
JOIN dbo.GIAOVIEN   AS gv2 ON gv2.MaGV = p2.MaGV
ORDER BY hp.MaLHP, gv1.MaGV;
GO
-- Câu 69. Phân loại mức tải giảng dạy (Quá tải, Đạt định mức, Thiếu tải, Chưa phân công) và đếm số giáo viên theo Khoa bằng CTE đa tầng
WITH TaiGV AS (
    SELECT k.TenKhoa, gv.MaGV, gv.DinhMucTiet,
           ISNULL(SUM(pc.SoTietPhanCong), 0) AS TongTiet
    FROM dbo.GIAOVIEN AS gv
    JOIN dbo.BOMON    AS bm ON bm.MaBM  = gv.MaBM
    JOIN dbo.KHOA     AS k  ON k.MaKhoa = bm.MaKhoa
    LEFT JOIN dbo.PHANCONGGIANGDAY AS pc
           ON pc.MaGV = gv.MaGV AND pc.TrangThai = N'Đã duyệt'
          AND EXISTS (SELECT 1 FROM dbo.LOPHOCPHAN AS hp
          WHERE hp.MaLHP = pc.MaLHP AND hp.MaHK = 'HK1_2627')
    WHERE gv.TrangThai = N'Đang giảng dạy'
    GROUP BY k.TenKhoa, gv.MaGV, gv.DinhMucTiet
),
PhanLoai AS (
    SELECT TenKhoa,
           CASE
               WHEN TongTiet = 0
          THEN N'Chưa phân công'
               WHEN DinhMucTiet > 0 AND TongTiet > DinhMucTiet
          THEN N'Quá tải'
               WHEN DinhMucTiet > 0 AND TongTiet = DinhMucTiet
          THEN N'Đạt định mức'
               ELSE N'Thiếu tải'
           END AS MucTai
    FROM TaiGV
)
SELECT TenKhoa, MucTai, COUNT(*) AS SoGiangVien
FROM PhanLoai
GROUP BY TenKhoa, MucTai
ORDER BY TenKhoa, MucTai;
GO
-- Câu 70. So sánh khoảng cách tiết học giữa buổi hiện tại với buổi liền trước và liền sau tại phòng H5-413 bằng LAG() và LEAD()
SELECT l.NgayHoc, l.TietBatDau, l.TietKetThuc, pc.MaLHP,
       LAG(l.TietKetThuc) OVER (PARTITION BY l.MaPhong, l.NgayHoc
          ORDER BY l.TietBatDau) AS TietKetThucBuoiTruoc,
       LEAD(l.TietBatDau) OVER (PARTITION BY l.MaPhong, l.NgayHoc
          ORDER BY l.TietBatDau) AS TietBatDauBuoiSau
FROM dbo.LICHGIANGDAY     AS l
JOIN dbo.PHANCONGGIANGDAY AS pc ON pc.MaPC = l.MaPC
WHERE l.MaPhong = 'H5-413' AND l.TrangThai <> N'Nghỉ'
ORDER BY l.NgayHoc, l.TietBatDau;
GO
-- Câu 71. Kiểm tra ngày học thuộc khoảng thời gian của học kỳ
EXEC sys.sp_helptext N'dbo.trg_Lich_NgayTrongHocKy';
GO
-- Câu 72. Duy trì tài khoản quản trị hoạt động
EXEC sys.sp_helptext N'dbo.trg_NguoiDung_GiuAdmin';
GO
-- Câu 73. Kiểm soát việc đổi học kỳ của lớp đã có lịch
EXEC sys.sp_helptext N'dbo.trg_LopHocPhan_DoiKyCoLich';
GO
-- Câu 74. Kiểm tra lịch hiện hữu khi thay đổi ngày của học kỳ
EXEC sys.sp_helptext N'dbo.trg_HocKy_DoiNgayCoLich';
GO
-- Câu 75. Đối chiếu khối lượng giảng dạy với định mức
EXEC sys.sp_helptext N'dbo.fn_DoiChieuDinhMucGV';
GO
-- Câu 76. Tra cứu chi tiết phân công qua khung nhìn
EXEC sys.sp_helptext N'dbo.vw_ChiTietPhanCong';
GO
-- Câu 77. Lấy dữ liệu đầu vào cho hai thuật toán
EXEC sys.sp_helptext N'dbo.sp_AutoDoc';
GO
-- Câu 78. Lưu phương án xếp lịch đã xác nhận
EXEC sys.sp_helptext N'dbo.sp_LuuLichHangLoat';
GO
-- Câu 79. Gợi ý phòng và thời gian học
EXEC sys.sp_helptext N'dbo.sp_GoiY_LichGiangDay';
GO
-- Câu 80. Tổng hợp số liệu đào tạo theo phạm vi quản lý
EXEC sys.sp_helptext N'dbo.sp_Dashboard_TongQuan';
GO
