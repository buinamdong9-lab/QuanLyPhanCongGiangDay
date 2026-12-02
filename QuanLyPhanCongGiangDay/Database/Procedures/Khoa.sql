SET QUOTED_IDENTIFIER ON;
SET ANSI_NULLS ON;
GO
CREATE OR ALTER PROCEDURE dbo.sp_Khoa_LayTrang
    @MaND varchar(10), @TuKhoa nvarchar(100), @Trang bigint, @CoTrang int
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;
    BEGIN TRY
        BEGIN TRANSACTION;
        IF NOT EXISTS (SELECT 1 FROM dbo.NGUOIDUNG WITH (HOLDLOCK) WHERE MaND = @MaND AND VaiTro = N'Admin' AND TrangThai = N'Hoạt động')
            THROW 51001, N'Tài khoản không có quyền quản lý khoa.', 1;
        IF @Trang < 1 OR @CoTrang NOT IN (20, 50, 100)
            THROW 51002, N'Tham số trang không hợp lệ.', 1;
        DECLARE @Tong bigint, @TrangCuoi bigint;
        SELECT @Tong = COUNT_BIG(*) FROM dbo.KHOA
        WHERE CHARINDEX(@TuKhoa, MaKhoa) > 0 OR CHARINDEX(@TuKhoa, TenKhoa) > 0 OR @TuKhoa = N'';
        SET @TrangCuoi = CASE WHEN @Tong = 0 THEN 1 ELSE (@Tong - 1) / @CoTrang + 1 END;
        IF @Trang > @TrangCuoi SET @Trang = @TrangCuoi;
        SELECT @Tong AS Tong, @Trang AS Trang;
        SELECT k.MaKhoa, k.TenKhoa, k.DienThoai, k.Email,
               ISNULL(tk.TruongKhoa, N'Chưa bổ nhiệm') AS TruongKhoa
        FROM dbo.KHOA AS k
        OUTER APPLY (
            SELECT STRING_AGG(CAST(gv.HoTen + N' (' + gv.MaGV + N')' AS nvarchar(max)), N', ') AS TruongKhoa
            FROM dbo.NGUOIDUNG AS nd
            JOIN dbo.GIAOVIEN AS gv ON gv.MaGV = nd.MaGV
            JOIN dbo.BOMON AS bm ON bm.MaBM = gv.MaBM
            WHERE bm.MaKhoa = k.MaKhoa AND nd.VaiTro = N'Trưởng khoa' AND nd.TrangThai = N'Hoạt động'
        ) AS tk
        WHERE CHARINDEX(@TuKhoa, k.MaKhoa) > 0 OR CHARINDEX(@TuKhoa, k.TenKhoa) > 0 OR @TuKhoa = N''
        ORDER BY k.MaKhoa OFFSET ((@Trang - 1) * @CoTrang) ROWS FETCH NEXT @CoTrang ROWS ONLY;
        COMMIT;
    END TRY
    BEGIN CATCH
        IF XACT_STATE() <> 0 ROLLBACK;
        THROW;
    END CATCH
END;
GO

CREATE OR ALTER PROCEDURE dbo.sp_Khoa_LayTheoMa
    @MaND varchar(10), @MaKhoa varchar(10)
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;
    BEGIN TRY
        BEGIN TRANSACTION;
        IF NOT EXISTS (SELECT 1 FROM dbo.NGUOIDUNG WITH (HOLDLOCK) WHERE MaND = @MaND AND VaiTro = N'Admin' AND TrangThai = N'Hoạt động')
            THROW 51001, N'Tài khoản không có quyền quản lý khoa.', 1;
        SELECT k.MaKhoa, k.TenKhoa, k.DienThoai, k.Email,
               ISNULL(tk.TruongKhoa, N'Chưa bổ nhiệm') AS TruongKhoa
        FROM dbo.KHOA AS k
        OUTER APPLY (
            SELECT STRING_AGG(CAST(gv.HoTen + N' (' + gv.MaGV + N')' AS nvarchar(max)), N', ') AS TruongKhoa
            FROM dbo.NGUOIDUNG AS nd
            JOIN dbo.GIAOVIEN AS gv ON gv.MaGV = nd.MaGV
            JOIN dbo.BOMON AS bm ON bm.MaBM = gv.MaBM
            WHERE bm.MaKhoa = k.MaKhoa AND nd.VaiTro = N'Trưởng khoa' AND nd.TrangThai = N'Hoạt động'
        ) AS tk
        WHERE k.MaKhoa = @MaKhoa;
        COMMIT;
    END TRY
    BEGIN CATCH
        IF XACT_STATE() <> 0 ROLLBACK;
        THROW;
    END CATCH
END;
GO

CREATE OR ALTER PROCEDURE dbo.sp_Khoa_Them
    @MaND varchar(10), @MaKhoa varchar(10), @TenKhoa nvarchar(100), @DienThoai varchar(15), @Email varchar(100)
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;
    BEGIN TRY
        BEGIN TRANSACTION;
        IF NOT EXISTS (SELECT 1 FROM dbo.NGUOIDUNG WITH (HOLDLOCK) WHERE MaND = @MaND AND VaiTro = N'Admin' AND TrangThai = N'Hoạt động')
            THROW 51001, N'Tài khoản không có quyền quản lý khoa.', 1;
        INSERT dbo.KHOA (MaKhoa, TenKhoa, DienThoai, Email) VALUES (@MaKhoa, @TenKhoa, @DienThoai, @Email);
        COMMIT;
    END TRY
    BEGIN CATCH
        IF XACT_STATE() <> 0 ROLLBACK;
        THROW;
    END CATCH
END;
GO

CREATE OR ALTER PROCEDURE dbo.sp_Khoa_Sua
    @MaND varchar(10), @MaKhoa varchar(10), @TenKhoa nvarchar(100), @DienThoai varchar(15), @Email varchar(100),
    @TenCu nvarchar(100), @DienThoaiCu varchar(15), @EmailCu varchar(100)
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;
    BEGIN TRY
        BEGIN TRANSACTION;
        IF NOT EXISTS (SELECT 1 FROM dbo.NGUOIDUNG WITH (HOLDLOCK) WHERE MaND = @MaND AND VaiTro = N'Admin' AND TrangThai = N'Hoạt động')
            THROW 51001, N'Tài khoản không có quyền quản lý khoa.', 1;
        UPDATE dbo.KHOA SET TenKhoa = @TenKhoa, DienThoai = @DienThoai, Email = @Email
        WHERE MaKhoa = @MaKhoa AND NOT EXISTS (SELECT TenKhoa, DienThoai, Email EXCEPT SELECT @TenCu, @DienThoaiCu, @EmailCu);
        IF @@ROWCOUNT = 0 THROW 51003, N'Khoa đã thay đổi hoặc đã bị xóa. Hãy tải lại.', 1;
        COMMIT;
    END TRY
    BEGIN CATCH
        IF XACT_STATE() <> 0 ROLLBACK;
        THROW;
    END CATCH
END;
GO

CREATE OR ALTER PROCEDURE dbo.sp_Khoa_Xoa
    @MaND varchar(10), @MaKhoa varchar(10), @TenCu nvarchar(100), @DienThoaiCu varchar(15), @EmailCu varchar(100)
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;
    BEGIN TRY
        BEGIN TRANSACTION;
        IF NOT EXISTS (SELECT 1 FROM dbo.NGUOIDUNG WITH (HOLDLOCK) WHERE MaND = @MaND AND VaiTro = N'Admin' AND TrangThai = N'Hoạt động')
            THROW 51001, N'Tài khoản không có quyền quản lý khoa.', 1;
        DELETE FROM dbo.KHOA WHERE MaKhoa = @MaKhoa AND NOT EXISTS (SELECT TenKhoa, DienThoai, Email EXCEPT SELECT @TenCu, @DienThoaiCu, @EmailCu);
        IF @@ROWCOUNT = 0 THROW 51003, N'Khoa đã thay đổi hoặc đã bị xóa. Hãy tải lại.', 1;
        COMMIT;
    END TRY
    BEGIN CATCH
        IF XACT_STATE() <> 0 ROLLBACK;
        THROW;
    END CATCH
END;
GO
