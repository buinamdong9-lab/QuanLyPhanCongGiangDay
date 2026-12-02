SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
GO
CREATE OR ALTER VIEW dbo.vw_ChiTietPhanCong AS
SELECT pc.MaPC, hp.MaHK, hp.MaLHP, hp.TenLop, mh.MaMH, mh.TenMH,
       gv.MaGV, gv.HoTen, pc.VaiTro, pc.SoTietPhanCong, pc.NgayPhanCong, pc.TrangThai
FROM dbo.PHANCONGGIANGDAY AS pc
JOIN dbo.LOPHOCPHAN AS hp ON hp.MaLHP = pc.MaLHP
JOIN dbo.MONHOC AS mh ON mh.MaMH = hp.MaMH
JOIN dbo.GIAOVIEN AS gv ON gv.MaGV = pc.MaGV;
GO
CREATE OR ALTER VIEW dbo.vw_ThoiKhoaBieu AS
SELECT l.MaLich, hp.MaHK, hp.MaLHP, hp.TenLop, mh.TenMH, l.NgayHoc,
       l.TietBatDau, l.TietKetThuc, l.SoTiet, p.MaPhong, p.TenPhong, l.TrangThai
FROM dbo.LICHGIANGDAY AS l
JOIN dbo.LOPHOCPHAN AS hp ON hp.MaLHP = l.MaLHP
JOIN dbo.MONHOC AS mh ON mh.MaMH = hp.MaMH
JOIN dbo.PHONGHOC AS p ON p.MaPhong = l.MaPhong;
GO
CREATE OR ALTER VIEW dbo.vw_LopChuaPhanCong AS
SELECT hp.MaHK, hp.MaLHP, hp.TenLop, hp.MaMH, mh.TenMH, hp.TrangThai AS TrangThaiLop
FROM dbo.LOPHOCPHAN AS hp
JOIN dbo.MONHOC AS mh ON mh.MaMH = hp.MaMH
WHERE hp.TrangThai <> N'Đã hủy'
  AND NOT EXISTS (SELECT 1 FROM dbo.PHANCONGGIANGDAY AS pc
                  WHERE pc.MaLHP = hp.MaLHP AND pc.TrangThai = N'Đã duyệt');
GO
CREATE OR ALTER PROCEDURE dbo.sp_BaoCao_TongHopHocKy
    @MaND varchar(10), @MaHK varchar(10) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;
    BEGIN TRY
        BEGIN TRANSACTION;
        DECLARE @VaiTro nvarchar(30), @MaKhoaND varchar(10), @MaBMND varchar(20);
        SELECT @VaiTro = nd.VaiTro, @MaKhoaND = bm.MaKhoa, @MaBMND = gv.MaBM
        FROM dbo.NGUOIDUNG AS nd WITH (HOLDLOCK)
        LEFT JOIN dbo.GIAOVIEN AS gv ON gv.MaGV = nd.MaGV
        LEFT JOIN dbo.BOMON AS bm ON bm.MaBM = gv.MaBM
        WHERE nd.MaND = @MaND AND nd.TrangThai = N'Hoạt động' AND nd.VaiTro IN (N'Admin', N'Trưởng khoa', N'Chủ nhiệm bộ môn');
        IF @VaiTro IS NULL
            THROW 51001, N'Tài khoản không có quyền xem báo cáo tổng hợp.', 1;
        IF @VaiTro = N'Trưởng khoa' AND @MaKhoaND IS NULL SET @MaKhoaND = '';
        IF @VaiTro = N'Chủ nhiệm bộ môn' AND @MaBMND IS NULL SET @MaBMND = '';

        ;WITH Lop AS (
            SELECT hp.MaHK, COUNT_BIG(*) AS SoLop
            FROM dbo.LOPHOCPHAN AS hp
            JOIN dbo.MONHOC AS mh ON mh.MaMH = hp.MaMH
            JOIN dbo.BOMON AS bm ON bm.MaBM = mh.MaBM
            WHERE hp.TrangThai <> N'Đã hủy'
              AND (@VaiTro = N'Admin' OR (@VaiTro = N'Trưởng khoa' AND bm.MaKhoa = @MaKhoaND) OR (@VaiTro = N'Chủ nhiệm bộ môn' AND mh.MaBM = @MaBMND))
            GROUP BY hp.MaHK
        ), Chua AS (
            SELECT v.MaHK, COUNT_BIG(*) AS SoLop
            FROM dbo.vw_LopChuaPhanCong AS v
            JOIN dbo.MONHOC AS mh ON mh.MaMH = v.MaMH
            JOIN dbo.BOMON AS bm ON bm.MaBM = mh.MaBM
            WHERE @VaiTro = N'Admin' OR (@VaiTro = N'Trưởng khoa' AND bm.MaKhoa = @MaKhoaND) OR (@VaiTro = N'Chủ nhiệm bộ môn' AND mh.MaBM = @MaBMND)
            GROUP BY v.MaHK
        ), PhanCong AS (
            SELECT v.MaHK, COUNT(DISTINCT v.MaGV) AS SoGV,
                   SUM(CASE WHEN v.VaiTro = N'Giảng chính' THEN CONVERT(bigint,v.SoTietPhanCong) ELSE 0 END) AS TietGC,
                   SUM(CASE WHEN v.VaiTro = N'Trợ giảng' THEN CONVERT(bigint,v.SoTietPhanCong) ELSE 0 END) AS TietTG
            FROM dbo.vw_ChiTietPhanCong AS v
            JOIN dbo.LOPHOCPHAN AS hp ON hp.MaLHP = v.MaLHP
            JOIN dbo.MONHOC AS mh ON mh.MaMH = hp.MaMH
            JOIN dbo.BOMON AS bm ON bm.MaBM = mh.MaBM
            WHERE v.TrangThai = N'Đã duyệt' AND hp.TrangThai <> N'Đã hủy'
              AND (@VaiTro = N'Admin' OR (@VaiTro = N'Trưởng khoa' AND bm.MaKhoa = @MaKhoaND) OR (@VaiTro = N'Chủ nhiệm bộ môn' AND mh.MaBM = @MaBMND))
            GROUP BY v.MaHK
        ), Lich AS (
            SELECT v.MaHK, COUNT_BIG(*) AS SoBuoi
            FROM dbo.vw_ThoiKhoaBieu AS v
            JOIN dbo.LOPHOCPHAN AS hp ON hp.MaLHP = v.MaLHP
            JOIN dbo.MONHOC AS mh ON mh.MaMH = hp.MaMH
            JOIN dbo.BOMON AS bm ON bm.MaBM = mh.MaBM
            WHERE v.TrangThai <> N'Nghỉ' AND hp.TrangThai <> N'Đã hủy'
              AND (@VaiTro = N'Admin' OR (@VaiTro = N'Trưởng khoa' AND bm.MaKhoa = @MaKhoaND) OR (@VaiTro = N'Chủ nhiệm bộ môn' AND mh.MaBM = @MaBMND))
            GROUP BY v.MaHK
        )
        SELECT hk.MaHK, hk.TenHK, hk.NamHoc, ISNULL(l.SoLop,0) AS SoLop,
               ISNULL(c.SoLop,0) AS LopChuaPhanCong, ISNULL(p.SoGV,0) AS SoGiaoVien,
               ISNULL(p.TietGC,0) AS TietGiangChinh, ISNULL(p.TietTG,0) AS TietTroGiang,
               ISNULL(b.SoBuoi,0) AS SoBuoiCoLich
        FROM dbo.HOCKY AS hk
        LEFT JOIN Lop AS l ON l.MaHK = hk.MaHK
        LEFT JOIN Chua AS c ON c.MaHK = hk.MaHK
        LEFT JOIN PhanCong AS p ON p.MaHK = hk.MaHK
        LEFT JOIN Lich AS b ON b.MaHK = hk.MaHK
        WHERE @MaHK IS NULL OR hk.MaHK = @MaHK
        ORDER BY hk.NgayBatDau DESC, hk.MaHK;
        COMMIT;
    END TRY
    BEGIN CATCH
        IF XACT_STATE() <> 0 ROLLBACK;
        THROW;
    END CATCH
END;
GO
