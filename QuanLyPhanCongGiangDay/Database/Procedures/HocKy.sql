CREATE OR ALTER PROCEDURE dbo.sp_HocKy_LayTrang
    @MaND varchar(10), @TuTim nvarchar(100), @Trang bigint, @CoTrang int
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;
    BEGIN TRY
        BEGIN TRANSACTION;
        IF NOT EXISTS (SELECT 1 FROM dbo.NGUOIDUNG WITH (HOLDLOCK) WHERE MaND = @MaND AND VaiTro = N'Admin' AND TrangThai = N'Hoạt động')
            THROW 51001, N'Tài khoản không có quyền quản lý học kỳ.', 1;
        IF @Trang < 1 OR @CoTrang NOT IN (20, 50, 100)
            THROW 51002, N'Tham số trang không hợp lệ.', 1;
        DECLARE @Tong bigint, @TrangCuoi bigint;
        SELECT @Tong = COUNT_BIG(*) FROM dbo.HOCKY
        WHERE CHARINDEX(@TuTim, MaHK) > 0 OR CHARINDEX(@TuTim, TenHK) > 0 OR CHARINDEX(@TuTim, NamHoc) > 0 OR @TuTim = N'';
        SET @TrangCuoi = CASE WHEN @Tong = 0 THEN 1 ELSE (@Tong - 1) / @CoTrang + 1 END;
        IF @Trang > @TrangCuoi SET @Trang = @TrangCuoi;
        SELECT @Tong AS Tong, @Trang AS Trang;
        SELECT MaHK, TenHK, NamHoc, NgayBatDau, NgayKetThuc FROM dbo.HOCKY
        WHERE CHARINDEX(@TuTim, MaHK) > 0 OR CHARINDEX(@TuTim, TenHK) > 0 OR CHARINDEX(@TuTim, NamHoc) > 0 OR @TuTim = N''
        ORDER BY NgayBatDau DESC, MaHK OFFSET ((@Trang - 1) * @CoTrang) ROWS FETCH NEXT @CoTrang ROWS ONLY;
        COMMIT;
    END TRY
    BEGIN CATCH
        IF XACT_STATE() <> 0 ROLLBACK;
        THROW;
    END CATCH
END;
GO

CREATE OR ALTER PROCEDURE dbo.sp_HocKy_LayTheoMa
    @MaND varchar(10), @MaHK varchar(10)
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;
    BEGIN TRY
        BEGIN TRANSACTION;
        IF NOT EXISTS (SELECT 1 FROM dbo.NGUOIDUNG WITH (HOLDLOCK) WHERE MaND = @MaND AND VaiTro = N'Admin' AND TrangThai = N'Hoạt động')
            THROW 51001, N'Tài khoản không có quyền quản lý học kỳ.', 1;
        SELECT MaHK, TenHK, NamHoc, NgayBatDau, NgayKetThuc FROM dbo.HOCKY WHERE MaHK = @MaHK;
        COMMIT;
    END TRY
    BEGIN CATCH
        IF XACT_STATE() <> 0 ROLLBACK;
        THROW;
    END CATCH
END;
GO

CREATE OR ALTER PROCEDURE dbo.sp_HocKy_Them
    @MaND varchar(10), @MaHK varchar(10), @TenHK nvarchar(30), @NamHoc varchar(9), @BatDau date, @KetThuc date
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;
    BEGIN TRY
        BEGIN TRANSACTION;
        IF NOT EXISTS (SELECT 1 FROM dbo.NGUOIDUNG WITH (HOLDLOCK) WHERE MaND = @MaND AND VaiTro = N'Admin' AND TrangThai = N'Hoạt động')
            THROW 51001, N'Tài khoản không có quyền quản lý học kỳ.', 1;
        INSERT dbo.HOCKY (MaHK, TenHK, NamHoc, NgayBatDau, NgayKetThuc) VALUES (@MaHK, @TenHK, @NamHoc, @BatDau, @KetThuc);
        COMMIT;
    END TRY
    BEGIN CATCH
        IF XACT_STATE() <> 0 ROLLBACK;
        THROW;
    END CATCH
END;
GO

CREATE OR ALTER PROCEDURE dbo.sp_HocKy_Sua
    @MaND varchar(10), @MaHK varchar(10), @TenHK nvarchar(30), @NamHoc varchar(9), @BatDau date, @KetThuc date,
    @TenCu nvarchar(30), @NamHocCu varchar(9), @BatDauCu date, @KetThucCu date
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;
    BEGIN TRY
        BEGIN TRANSACTION;
        IF NOT EXISTS (SELECT 1 FROM dbo.NGUOIDUNG WITH (HOLDLOCK) WHERE MaND = @MaND AND VaiTro = N'Admin' AND TrangThai = N'Hoạt động')
            THROW 51001, N'Tài khoản không có quyền quản lý học kỳ.', 1;
        UPDATE dbo.HOCKY SET TenHK = @TenHK, NamHoc = @NamHoc, NgayBatDau = @BatDau, NgayKetThuc = @KetThuc
        WHERE MaHK = @MaHK AND NOT EXISTS (SELECT TenHK, NamHoc, NgayBatDau, NgayKetThuc EXCEPT SELECT @TenCu, @NamHocCu, @BatDauCu, @KetThucCu);
        IF @@ROWCOUNT = 0 THROW 51003, N'Học kỳ đã thay đổi hoặc đã bị xóa. Hãy tải lại.', 1;
        IF (@BatDau <> @BatDauCu OR @KetThuc <> @KetThucCu) AND EXISTS (
            SELECT 1 FROM dbo.LOPHOCPHAN AS hp WITH (HOLDLOCK)
            JOIN dbo.LICHGIANGDAY AS l WITH (HOLDLOCK) ON l.MaLHP = hp.MaLHP
            WHERE hp.MaHK = @MaHK AND (l.NgayHoc < @BatDau OR l.NgayHoc > @KetThuc))
            THROW 51004, N'Có lịch giảng dạy nằm ngoài khoảng ngày mới.', 1;
        COMMIT;
    END TRY
    BEGIN CATCH
        IF XACT_STATE() <> 0 ROLLBACK;
        THROW;
    END CATCH
END;
GO

CREATE OR ALTER PROCEDURE dbo.sp_HocKy_Xoa
    @MaND varchar(10), @MaHK varchar(10), @TenCu nvarchar(30), @NamHocCu varchar(9), @BatDauCu date, @KetThucCu date
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;
    BEGIN TRY
        BEGIN TRANSACTION;
        IF NOT EXISTS (SELECT 1 FROM dbo.NGUOIDUNG WITH (HOLDLOCK) WHERE MaND = @MaND AND VaiTro = N'Admin' AND TrangThai = N'Hoạt động')
            THROW 51001, N'Tài khoản không có quyền quản lý học kỳ.', 1;
        DELETE FROM dbo.HOCKY WHERE MaHK = @MaHK AND NOT EXISTS (SELECT TenHK, NamHoc, NgayBatDau, NgayKetThuc EXCEPT SELECT @TenCu, @NamHocCu, @BatDauCu, @KetThucCu);
        IF @@ROWCOUNT = 0 THROW 51003, N'Học kỳ đã thay đổi hoặc đã bị xóa. Hãy tải lại.', 1;
        COMMIT;
    END TRY
    BEGIN CATCH
        IF XACT_STATE() <> 0 ROLLBACK;
        THROW;
    END CATCH
END;
GO
