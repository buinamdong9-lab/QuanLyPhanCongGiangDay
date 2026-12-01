SET QUOTED_IDENTIFIER ON;
SET ANSI_NULLS ON;
GO
CREATE PROCEDURE dbo.sp_MonHoc_LayTrang
    @MaND varchar(10), @TuTim nvarchar(100), @LocBoMon varchar(20), @Trang bigint, @CoTrang int
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;
    BEGIN TRY
        BEGIN TRANSACTION;
        IF NOT EXISTS (SELECT 1 FROM dbo.NGUOIDUNG WITH (HOLDLOCK) WHERE MaND = @MaND AND VaiTro = N'Admin' AND TrangThai = N'Hoạt động')
            THROW 51001, N'Tài khoản không có quyền quản lý môn học.', 1;
        IF @Trang < 1 OR @CoTrang NOT IN (20, 50, 100)
            THROW 51002, N'Tham số trang không hợp lệ.', 1;
        DECLARE @Tong bigint, @TrangCuoi bigint;
        SELECT @Tong = COUNT_BIG(*) FROM dbo.MONHOC AS b
        WHERE (@LocBoMon IS NULL OR b.MaBM = @LocBoMon)
          AND (CHARINDEX(@TuTim, b.MaMH) > 0 OR CHARINDEX(@TuTim, b.TenMH) > 0 OR @TuTim = N'');
        SET @TrangCuoi = CASE WHEN @Tong = 0 THEN 1 ELSE (@Tong - 1) / @CoTrang + 1 END;
        IF @Trang > @TrangCuoi SET @Trang = @TrangCuoi;
        SELECT @Tong AS Tong, @Trang AS Trang;
        SELECT b.MaMH, b.TenMH, b.SoTinChi, b.SoTietLT, b.SoTietTH, b.MaBM, k.TenBM, b.TongSoTiet
        FROM dbo.MONHOC AS b JOIN dbo.BOMON AS k ON k.MaBM = b.MaBM
        WHERE (@LocBoMon IS NULL OR b.MaBM = @LocBoMon)
          AND (CHARINDEX(@TuTim, b.MaMH) > 0 OR CHARINDEX(@TuTim, b.TenMH) > 0 OR @TuTim = N'')
        ORDER BY MaMH OFFSET ((@Trang - 1) * @CoTrang) ROWS FETCH NEXT @CoTrang ROWS ONLY;
        COMMIT;
    END TRY
    BEGIN CATCH
        IF XACT_STATE() <> 0 ROLLBACK;
        THROW;
    END CATCH
END;
GO

CREATE PROCEDURE dbo.sp_MonHoc_LayTheoMa
    @MaND varchar(10), @MaMH varchar(10)
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;
    BEGIN TRY
        BEGIN TRANSACTION;
        IF NOT EXISTS (SELECT 1 FROM dbo.NGUOIDUNG WITH (HOLDLOCK) WHERE MaND = @MaND AND VaiTro = N'Admin' AND TrangThai = N'Hoạt động')
            THROW 51001, N'Tài khoản không có quyền quản lý môn học.', 1;
        SELECT b.MaMH, b.TenMH, b.SoTinChi, b.SoTietLT, b.SoTietTH, b.MaBM, k.TenBM, b.TongSoTiet
        FROM dbo.MONHOC AS b JOIN dbo.BOMON AS k ON k.MaBM = b.MaBM WHERE MaMH = @MaMH;
        COMMIT;
    END TRY
    BEGIN CATCH
        IF XACT_STATE() <> 0 ROLLBACK;
        THROW;
    END CATCH
END;
GO

CREATE PROCEDURE dbo.sp_MonHoc_Them
    @MaND varchar(10), @MaMH varchar(10), @TenMH nvarchar(150), @SoTinChi tinyint, @SoTietLT int, @SoTietTH int, @MaBM varchar(20)
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;
    BEGIN TRY
        BEGIN TRANSACTION;
        IF NOT EXISTS (SELECT 1 FROM dbo.NGUOIDUNG WITH (HOLDLOCK) WHERE MaND = @MaND AND VaiTro = N'Admin' AND TrangThai = N'Hoạt động')
            THROW 51001, N'Tài khoản không có quyền quản lý môn học.', 1;
        INSERT dbo.MONHOC (MaMH, TenMH, SoTinChi, SoTietLT, SoTietTH, MaBM) VALUES (@MaMH, @TenMH, @SoTinChi, @SoTietLT, @SoTietTH, @MaBM);
        COMMIT;
    END TRY
    BEGIN CATCH
        IF XACT_STATE() <> 0 ROLLBACK;
        THROW;
    END CATCH
END;
GO

CREATE PROCEDURE dbo.sp_MonHoc_Sua
    @MaND varchar(10), @MaMH varchar(10), @TenMH nvarchar(150), @SoTinChi tinyint, @SoTietLT int, @SoTietTH int, @MaBM varchar(20),
    @TenCu nvarchar(150), @TinChiCu tinyint, @LTCu int, @THCu int, @BoMonCu varchar(20)
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;
    BEGIN TRY
        BEGIN TRANSACTION;
        IF NOT EXISTS (SELECT 1 FROM dbo.NGUOIDUNG WITH (HOLDLOCK) WHERE MaND = @MaND AND VaiTro = N'Admin' AND TrangThai = N'Hoạt động')
            THROW 51001, N'Tài khoản không có quyền quản lý môn học.', 1;
        UPDATE dbo.MONHOC SET TenMH = @TenMH, SoTinChi = @SoTinChi, SoTietLT = @SoTietLT, SoTietTH = @SoTietTH, MaBM = @MaBM
        WHERE MaMH = @MaMH AND NOT EXISTS (SELECT TenMH, SoTinChi, SoTietLT, SoTietTH, MaBM EXCEPT SELECT @TenCu, @TinChiCu, @LTCu, @THCu, @BoMonCu);
        IF @@ROWCOUNT = 0 THROW 51003, N'Môn học đã thay đổi hoặc đã bị xóa. Hãy tải lại.', 1;
        COMMIT;
    END TRY
    BEGIN CATCH
        IF XACT_STATE() <> 0 ROLLBACK;
        THROW;
    END CATCH
END;
GO

CREATE PROCEDURE dbo.sp_MonHoc_Xoa
    @MaND varchar(10), @MaMH varchar(10), @TenCu nvarchar(150), @TinChiCu tinyint, @LTCu int, @THCu int, @BoMonCu varchar(20)
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;
    BEGIN TRY
        BEGIN TRANSACTION;
        IF NOT EXISTS (SELECT 1 FROM dbo.NGUOIDUNG WITH (HOLDLOCK) WHERE MaND = @MaND AND VaiTro = N'Admin' AND TrangThai = N'Hoạt động')
            THROW 51001, N'Tài khoản không có quyền quản lý môn học.', 1;
        DELETE FROM dbo.MONHOC WHERE MaMH = @MaMH AND NOT EXISTS (SELECT TenMH, SoTinChi, SoTietLT, SoTietTH, MaBM EXCEPT SELECT @TenCu, @TinChiCu, @LTCu, @THCu, @BoMonCu);
        IF @@ROWCOUNT = 0 THROW 51003, N'Môn học đã thay đổi hoặc đã bị xóa. Hãy tải lại.', 1;
        COMMIT;
    END TRY
    BEGIN CATCH
        IF XACT_STATE() <> 0 ROLLBACK;
        THROW;
    END CATCH
END;
GO

CREATE PROCEDURE dbo.sp_MonHoc_ChonBoMon
    @MaND varchar(10)
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;
    BEGIN TRY
        BEGIN TRANSACTION;
        IF NOT EXISTS (SELECT 1 FROM dbo.NGUOIDUNG WITH (HOLDLOCK) WHERE MaND = @MaND AND VaiTro = N'Admin' AND TrangThai = N'Hoạt động')
            THROW 51001, N'Tài khoản không có quyền quản lý môn học.', 1;
        SELECT MaBM, TenBM FROM dbo.BOMON ORDER BY TenBM, MaBM;
        COMMIT;
    END TRY
    BEGIN CATCH
        IF XACT_STATE() <> 0 ROLLBACK;
        THROW;
    END CATCH
END;
GO
