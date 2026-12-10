-- Câu 21 (Thành viên 1 - Nhóm A.2): Xếp hạng giảng viên theo Khoa bằng CTE và DENSE_RANK()
WITH TaiGiangDay AS (
    SELECT k.TenKhoa, bm.TenBM, gv.MaGV, gv.HoTen, gv.DinhMucTiet,
           SUM(pc.SoTietPhanCong) AS TongTiet
    FROM dbo.PHANCONGGIANGDAY AS pc
    JOIN dbo.GIAOVIEN   AS gv ON gv.MaGV  = pc.MaGV
    JOIN dbo.BOMON      AS bm ON bm.MaBM  = gv.MaBM
    JOIN dbo.KHOA       AS k  ON k.MaKhoa = bm.MaKhoa
    JOIN dbo.LOPHOCPHAN AS hp ON hp.MaLHP = pc.MaLHP
    WHERE pc.TrangThai = N'Đã duyệt' AND hp.MaHK = 'HK2627_1'
    GROUP BY k.TenKhoa, bm.TenBM, gv.MaGV, gv.HoTen, gv.DinhMucTiet
)
SELECT TenKhoa, TenBM, MaGV, HoTen, TongTiet, DinhMucTiet,
       DENSE_RANK() OVER (PARTITION BY TenKhoa ORDER BY TongTiet DESC) AS HangTrongKhoa
FROM TaiGiangDay
ORDER BY TenKhoa, HangTrongKhoa, MaGV;
