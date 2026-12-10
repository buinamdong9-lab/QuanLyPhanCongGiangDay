-- Câu 11 (Thành viên 1 - Nhóm A.1): Thống kê tổng số lớp và số tiết đã duyệt theo giảng viên (HK2627_1)
SELECT gv.MaGV, gv.HoTen, bm.TenBM, k.TenKhoa,
       COUNT(DISTINCT pc.MaLHP) AS SoLopGiangDay,
       SUM(pc.SoTietPhanCong)   AS TongSoTietDuyet,
       gv.DinhMucTiet
FROM dbo.PHANCONGGIANGDAY AS pc
JOIN dbo.GIAOVIEN   AS gv ON gv.MaGV  = pc.MaGV
JOIN dbo.BOMON      AS bm ON bm.MaBM  = gv.MaBM
JOIN dbo.KHOA       AS k  ON k.MaKhoa = bm.MaKhoa
JOIN dbo.LOPHOCPHAN AS hp ON hp.MaLHP = pc.MaLHP
WHERE pc.TrangThai = N'Đã duyệt' AND hp.MaHK = 'HK2627_1'
GROUP BY gv.MaGV, gv.HoTen, bm.TenBM, k.TenKhoa, gv.DinhMucTiet
ORDER BY TongSoTietDuyet DESC, gv.MaGV;
