-- Câu 61 (Thành viên 2 - Nhóm B.2): Top 2 giảng viên có tổng số tiết cao nhất mỗi Bộ môn (ROW_NUMBER)
WITH XepHangBM AS (
    SELECT bm.MaBM, bm.TenBM, k.TenKhoa, gv.MaGV, gv.HoTen,
           SUM(pc.SoTietPhanCong) AS TongTiet,
           ROW_NUMBER() OVER (PARTITION BY bm.MaBM ORDER BY SUM(pc.SoTietPhanCong) DESC, gv.MaGV) AS ThuHang
    FROM dbo.PHANCONGGIANGDAY AS pc
    JOIN dbo.GIAOVIEN   AS gv ON gv.MaGV  = pc.MaGV
    JOIN dbo.BOMON      AS bm ON bm.MaBM  = gv.MaBM
    JOIN dbo.KHOA       AS k  ON k.MaKhoa = bm.MaKhoa
    JOIN dbo.LOPHOCPHAN AS hp ON hp.MaLHP = pc.MaLHP
    WHERE pc.TrangThai = N'Đã duyệt' AND hp.MaHK = 'HK2627_1'
    GROUP BY bm.MaBM, bm.TenBM, k.TenKhoa, gv.MaGV, gv.HoTen
)
SELECT TenKhoa, TenBM, ThuHang, MaGV, HoTen, TongTiet
FROM XepHangBM
WHERE ThuHang <= 2
ORDER BY TenKhoa, TenBM, ThuHang;
