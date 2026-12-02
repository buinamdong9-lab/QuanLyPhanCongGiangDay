SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
GO
CREATE OR ALTER FUNCTION dbo.fn_TienDoLopHocPhan(@MaLHP varchar(15))
RETURNS TABLE
AS RETURN
(
    SELECT hp.MaLHP, hp.TenLop, hp.MaMH, mh.TenMH, mh.MaBM, bm.TenBM, bm.MaKhoa,
           hp.MaHK, hk.TenHK + N' (' + hk.NamHoc + N')' AS TenHK, hp.TrangThai AS TrangThaiLop,
           ISNULL(mh.TongSoTiet, mh.SoTietLT + mh.SoTietTH) AS SoTietYeuCau,
           ISNULL(pc.TietGC, 0) AS TietGiangChinh, ISNULL(pc.TietTG, 0) AS TietTroGiang,
           CASE WHEN ISNULL(mh.TongSoTiet, mh.SoTietLT + mh.SoTietTH) > ISNULL(pc.TietGC, 0)
                THEN ISNULL(mh.TongSoTiet, mh.SoTietLT + mh.SoTietTH) - ISNULL(pc.TietGC, 0) ELSE 0 END AS SoTietConLai,
           ISNULL(pc.SoGV, 0) AS SoGiaoVien,
           CASE WHEN ISNULL(pc.SoDong, 0) = 0 AND ISNULL(pc.SoChoDuyet, 0) > 0 THEN N'Chờ duyệt'
                WHEN ISNULL(pc.SoDong, 0) = 0 THEN N'Chưa phân công'
                WHEN ISNULL(pc.TietGC, 0) < ISNULL(mh.TongSoTiet, mh.SoTietLT + mh.SoTietTH) AND ISNULL(pc.SoChoDuyet, 0) > 0 THEN N'Chờ duyệt'
                WHEN ISNULL(pc.TietGC, 0) < ISNULL(mh.TongSoTiet, mh.SoTietLT + mh.SoTietTH) THEN N'Thiếu tiết'
                WHEN ISNULL(pc.TietGC, 0) = ISNULL(mh.TongSoTiet, mh.SoTietLT + mh.SoTietTH) THEN N'Đủ tiết'
                ELSE N'Vượt tiết' END AS TrangThaiPhanCong
    FROM dbo.LOPHOCPHAN AS hp
    JOIN dbo.MONHOC AS mh ON mh.MaMH = hp.MaMH
    JOIN dbo.BOMON AS bm ON bm.MaBM = mh.MaBM
    JOIN dbo.HOCKY AS hk ON hk.MaHK = hp.MaHK
    OUTER APPLY (
        SELECT SUM(CASE WHEN p.TrangThai = N'Đã duyệt' AND p.VaiTro = N'Giảng chính' THEN p.SoTietPhanCong ELSE 0 END) AS TietGC,
               SUM(CASE WHEN p.TrangThai = N'Đã duyệt' AND p.VaiTro = N'Trợ giảng' THEN p.SoTietPhanCong ELSE 0 END) AS TietTG,
               COUNT(DISTINCT CASE WHEN p.TrangThai = N'Đã duyệt' THEN p.MaGV END) AS SoGV,
               SUM(CASE WHEN p.TrangThai = N'Đã duyệt' THEN 1 ELSE 0 END) AS SoDong,
               SUM(CASE WHEN p.TrangThai = N'Chờ duyệt' THEN 1 ELSE 0 END) AS SoChoDuyet
        FROM dbo.PHANCONGGIANGDAY AS p WHERE p.MaLHP = hp.MaLHP
    ) AS pc
    WHERE hp.MaLHP = @MaLHP
);
GO

CREATE OR ALTER FUNCTION dbo.fn_DoiChieuDinhMucGV(@MaGV varchar(10), @MaHK varchar(10))
RETURNS TABLE
AS RETURN
(
    SELECT gv.MaGV, gv.HoTen, hk.MaHK, gv.DinhMucTiet,
           ISNULL(k.SoLop, 0) AS SoLop, ISNULL(k.TietGiangChinh, 0) AS TietGiangChinh,
           ISNULL(k.TietTroGiang, 0) AS TietTroGiang, ISNULL(k.TongTiet, 0) AS TongTiet,
           gv.DinhMucTiet - ISNULL(k.TongTiet, 0) AS ChenhLechDinhMuc
    FROM dbo.GIAOVIEN AS gv
    JOIN dbo.HOCKY AS hk ON hk.MaHK = @MaHK
    LEFT JOIN dbo.fn_KhoiLuongGiaoVien(@MaHK) AS k ON k.MaGV = gv.MaGV
    WHERE gv.MaGV = @MaGV
);
GO

CREATE OR ALTER PROCEDURE dbo.sp_PhanCong_TienDoLop
    @MaND varchar(10), @MaLHP varchar(15)
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;
    BEGIN TRY
        BEGIN TRANSACTION;
        DECLARE @VaiTro nvarchar(30), @MaBMND varchar(20), @MaKhoaND varchar(10);
        SELECT @VaiTro = nd.VaiTro, @MaBMND = gv.MaBM, @MaKhoaND = bm.MaKhoa
        FROM dbo.NGUOIDUNG AS nd WITH (HOLDLOCK)
        LEFT JOIN dbo.GIAOVIEN AS gv ON gv.MaGV = nd.MaGV
        LEFT JOIN dbo.BOMON AS bm ON bm.MaBM = gv.MaBM
        WHERE nd.MaND = @MaND AND nd.TrangThai = N'Hoạt động'
          AND nd.VaiTro IN (N'Admin', N'Trưởng khoa', N'Chủ nhiệm bộ môn');
        IF @VaiTro IS NULL
            THROW 51001, N'Tài khoản không có quyền tra cứu phân công.', 1;
        IF NULLIF(TRIM(@MaLHP), '') IS NULL
            THROW 51002, N'Thiếu mã tra cứu bắt buộc.', 1;

        DECLARE @MaBMLop varchar(20), @MaKhoaLop varchar(10);
        SELECT @MaBMLop = mh.MaBM, @MaKhoaLop = bm.MaKhoa
        FROM dbo.LOPHOCPHAN AS hp JOIN dbo.MONHOC AS mh ON mh.MaMH = hp.MaMH JOIN dbo.BOMON AS bm ON bm.MaBM = mh.MaBM
        WHERE hp.MaLHP = @MaLHP;
        IF @VaiTro = N'Trưởng khoa' AND @MaKhoaLop IS NOT NULL AND (@MaKhoaND IS NULL OR @MaKhoaLop <> @MaKhoaND)
            THROW 51001, N'Trưởng khoa chỉ được tra cứu phân công thuộc khoa mình.', 1;
        IF @VaiTro = N'Chủ nhiệm bộ môn' AND @MaBMLop IS NOT NULL AND (@MaBMND IS NULL OR @MaBMLop <> @MaBMND)
            THROW 51001, N'Chủ nhiệm bộ môn chỉ được tra cứu phân công thuộc bộ môn mình.', 1;

        SELECT MaLHP, TenLop, MaMH, TenMH, MaBM, TenBM, MaKhoa, MaHK, TenHK, TrangThaiLop,
               SoTietYeuCau, TietGiangChinh, TietTroGiang, SoTietConLai, SoGiaoVien, TrangThaiPhanCong
        FROM dbo.fn_TienDoLopHocPhan(@MaLHP);
        COMMIT;
    END TRY
    BEGIN CATCH
        IF XACT_STATE() <> 0 ROLLBACK;
        THROW;
    END CATCH
END;
GO

CREATE OR ALTER PROCEDURE dbo.sp_ThongKe_DoiChieuDinhMucGV
    @MaND varchar(10), @MaGV varchar(10), @MaHK varchar(10)
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;
    BEGIN TRY
        BEGIN TRANSACTION;
        DECLARE @VaiTro nvarchar(30), @MaBMND varchar(20), @MaKhoaND varchar(10);
        SELECT @VaiTro = nd.VaiTro, @MaBMND = gv.MaBM, @MaKhoaND = bm.MaKhoa
        FROM dbo.NGUOIDUNG AS nd WITH (HOLDLOCK)
        LEFT JOIN dbo.GIAOVIEN AS gv ON gv.MaGV = nd.MaGV
        LEFT JOIN dbo.BOMON AS bm ON bm.MaBM = gv.MaBM
        WHERE nd.MaND = @MaND AND nd.TrangThai = N'Hoạt động'
          AND nd.VaiTro IN (N'Admin', N'Trưởng khoa', N'Chủ nhiệm bộ môn');
        IF @VaiTro IS NULL
            THROW 51001, N'Tài khoản không có quyền tra cứu phân công.', 1;
        IF NULLIF(TRIM(@MaGV), '') IS NULL OR NULLIF(TRIM(@MaHK), '') IS NULL
            THROW 51002, N'Thiếu mã tra cứu bắt buộc.', 1;
        IF @VaiTro = N'Trưởng khoa' AND (
            @MaKhoaND IS NULL OR NOT EXISTS (
                SELECT 1 FROM dbo.GIAOVIEN AS gv JOIN dbo.BOMON AS bm ON bm.MaBM = gv.MaBM
                WHERE gv.MaGV = @MaGV AND bm.MaKhoa = @MaKhoaND))
            THROW 51001, N'Trưởng khoa chỉ được đối chiếu định mức giáo viên thuộc khoa mình.', 1;
        IF @VaiTro = N'Chủ nhiệm bộ môn' AND (
            @MaBMND IS NULL OR NOT EXISTS (
                SELECT 1 FROM dbo.GIAOVIEN AS gv WHERE gv.MaGV = @MaGV AND gv.MaBM = @MaBMND))
            THROW 51001, N'Chủ nhiệm bộ môn chỉ được đối chiếu định mức giáo viên thuộc bộ môn mình.', 1;
        SELECT MaGV, HoTen, MaHK, DinhMucTiet, SoLop, TietGiangChinh, TietTroGiang, TongTiet, ChenhLechDinhMuc
        FROM dbo.fn_DoiChieuDinhMucGV(@MaGV, @MaHK);
        COMMIT;
    END TRY
    BEGIN CATCH
        IF XACT_STATE() <> 0 ROLLBACK;
        THROW;
    END CATCH
END;
GO
