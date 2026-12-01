SET QUOTED_IDENTIFIER ON;
SET ANSI_NULLS ON;
GO
CREATE PROCEDURE dbo.sp_GiaoVien_LayTrang
    @MaND varchar(10), @TuTim nvarchar(100), @LocBoMon varchar(20), @LocTrangThai nvarchar(20), @Trang bigint, @CoTrang int
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;
    BEGIN TRY
        BEGIN TRANSACTION;
        IF NOT EXISTS (SELECT 1 FROM dbo.NGUOIDUNG WITH (HOLDLOCK) WHERE MaND = @MaND AND VaiTro = N'Admin' AND TrangThai = N'Hoạt động')
            THROW 51001, N'Tài khoản không có quyền quản lý giáo viên.', 1;
        IF @Trang < 1 OR @CoTrang NOT IN (20, 50, 100)
            THROW 51002, N'Tham số trang không hợp lệ.', 1;
        DECLARE @Tong bigint, @TrangCuoi bigint;
        SELECT @Tong = COUNT_BIG(*) FROM dbo.GIAOVIEN AS b
        WHERE (@LocBoMon IS NULL OR b.MaBM = @LocBoMon)
          AND (@LocTrangThai IS NULL OR b.TrangThai = @LocTrangThai)
          AND (CHARINDEX(@TuTim, b.MaGV) > 0 OR CHARINDEX(@TuTim, b.HoTen) > 0 OR CHARINDEX(@TuTim, b.Email) > 0 OR @TuTim = N'');
        SET @TrangCuoi = CASE WHEN @Tong = 0 THEN 1 ELSE (@Tong - 1) / @CoTrang + 1 END;
        IF @Trang > @TrangCuoi SET @Trang = @TrangCuoi;
        SELECT @Tong AS Tong, @Trang AS Trang;
        SELECT b.MaGV, b.HoTen, b.NgaySinh, b.GioiTinh, b.HocVi, b.Email, b.SDT, b.TrangThai, b.DinhMucTiet, b.MaBM, k.TenBM
        FROM dbo.GIAOVIEN AS b JOIN dbo.BOMON AS k ON k.MaBM = b.MaBM
        WHERE (@LocBoMon IS NULL OR b.MaBM = @LocBoMon)
          AND (@LocTrangThai IS NULL OR b.TrangThai = @LocTrangThai)
          AND (CHARINDEX(@TuTim, b.MaGV) > 0 OR CHARINDEX(@TuTim, b.HoTen) > 0 OR CHARINDEX(@TuTim, b.Email) > 0 OR @TuTim = N'')
        ORDER BY MaGV OFFSET ((@Trang - 1) * @CoTrang) ROWS FETCH NEXT @CoTrang ROWS ONLY;
        COMMIT;
    END TRY
    BEGIN CATCH
        IF XACT_STATE() <> 0 ROLLBACK;
        THROW;
    END CATCH
END;
GO

CREATE PROCEDURE dbo.sp_GiaoVien_LayTheoMa
    @MaND varchar(10), @MaGV varchar(10)
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;
    BEGIN TRY
        BEGIN TRANSACTION;
        IF NOT EXISTS (SELECT 1 FROM dbo.NGUOIDUNG WITH (HOLDLOCK) WHERE MaND = @MaND AND VaiTro = N'Admin' AND TrangThai = N'Hoạt động')
            THROW 51001, N'Tài khoản không có quyền quản lý giáo viên.', 1;
        SELECT b.MaGV, b.HoTen, b.NgaySinh, b.GioiTinh, b.HocVi, b.Email, b.SDT, b.TrangThai, b.DinhMucTiet, b.MaBM, k.TenBM
        FROM dbo.GIAOVIEN AS b JOIN dbo.BOMON AS k ON k.MaBM = b.MaBM WHERE MaGV = @MaGV;
        COMMIT;
    END TRY
    BEGIN CATCH
        IF XACT_STATE() <> 0 ROLLBACK;
        THROW;
    END CATCH
END;
GO

CREATE PROCEDURE dbo.sp_GiaoVien_Them
    @MaND varchar(10), @MaGV varchar(10),
    @HoTen nvarchar(100), @NgaySinh date, @GioiTinh nvarchar(3), @HocVi nvarchar(30), @Email varchar(100), @SDT varchar(15), @TrangThai nvarchar(20), @DinhMucTiet int, @MaBM varchar(20)
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;
    BEGIN TRY
        BEGIN TRANSACTION;
        IF NOT EXISTS (SELECT 1 FROM dbo.NGUOIDUNG WITH (HOLDLOCK) WHERE MaND = @MaND AND VaiTro = N'Admin' AND TrangThai = N'Hoạt động')
            THROW 51001, N'Tài khoản không có quyền quản lý giáo viên.', 1;
        INSERT dbo.GIAOVIEN (MaGV, HoTen, NgaySinh, GioiTinh, HocVi, Email, SDT, TrangThai, DinhMucTiet, MaBM)
        VALUES (@MaGV, @HoTen, @NgaySinh, @GioiTinh, @HocVi, @Email, @SDT, @TrangThai, @DinhMucTiet, @MaBM);
        COMMIT;
    END TRY
    BEGIN CATCH
        IF XACT_STATE() <> 0 ROLLBACK;
        THROW;
    END CATCH
END;
GO

CREATE PROCEDURE dbo.sp_GiaoVien_Sua
    @MaND varchar(10), @MaGV varchar(10),
    @HoTen nvarchar(100), @NgaySinh date, @GioiTinh nvarchar(3), @HocVi nvarchar(30), @Email varchar(100), @SDT varchar(15), @TrangThai nvarchar(20), @DinhMucTiet int, @MaBM varchar(20),
    @HoTenCu nvarchar(100), @NgaySinhCu date, @GioiTinhCu nvarchar(3), @HocViCu nvarchar(30), @EmailCu varchar(100), @SDTCu varchar(15), @TrangThaiCu nvarchar(20), @DinhMucTietCu int, @MaBMCu varchar(20)
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;
    BEGIN TRY
        BEGIN TRANSACTION;
        IF NOT EXISTS (SELECT 1 FROM dbo.NGUOIDUNG WITH (HOLDLOCK) WHERE MaND = @MaND AND VaiTro = N'Admin' AND TrangThai = N'Hoạt động')
            THROW 51001, N'Tài khoản không có quyền quản lý giáo viên.', 1;
        UPDATE dbo.GIAOVIEN SET
            HoTen = @HoTen, NgaySinh = @NgaySinh, GioiTinh = @GioiTinh, HocVi = @HocVi, Email = @Email, SDT = @SDT, TrangThai = @TrangThai, DinhMucTiet = @DinhMucTiet, MaBM = @MaBM
        WHERE MaGV = @MaGV AND NOT EXISTS (
            SELECT HoTen, NgaySinh, GioiTinh, HocVi, Email, SDT, TrangThai, DinhMucTiet, MaBM
            EXCEPT SELECT @HoTenCu, @NgaySinhCu, @GioiTinhCu, @HocViCu, @EmailCu, @SDTCu, @TrangThaiCu, @DinhMucTietCu, @MaBMCu);
        IF @@ROWCOUNT = 0 THROW 51003, N'Giáo viên đã thay đổi hoặc đã bị xóa. Hãy tải lại.', 1;
        COMMIT;
    END TRY
    BEGIN CATCH
        IF XACT_STATE() <> 0 ROLLBACK;
        THROW;
    END CATCH
END;
GO

CREATE PROCEDURE dbo.sp_GiaoVien_Xoa
    @MaND varchar(10), @MaGV varchar(10),
    @HoTenCu nvarchar(100), @NgaySinhCu date, @GioiTinhCu nvarchar(3), @HocViCu nvarchar(30), @EmailCu varchar(100), @SDTCu varchar(15), @TrangThaiCu nvarchar(20), @DinhMucTietCu int, @MaBMCu varchar(20)
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;
    BEGIN TRY
        BEGIN TRANSACTION;
        IF NOT EXISTS (SELECT 1 FROM dbo.NGUOIDUNG WITH (HOLDLOCK) WHERE MaND = @MaND AND VaiTro = N'Admin' AND TrangThai = N'Hoạt động')
            THROW 51001, N'Tài khoản không có quyền quản lý giáo viên.', 1;
        DELETE FROM dbo.GIAOVIEN
        WHERE MaGV = @MaGV AND NOT EXISTS (
            SELECT HoTen, NgaySinh, GioiTinh, HocVi, Email, SDT, TrangThai, DinhMucTiet, MaBM
            EXCEPT SELECT @HoTenCu, @NgaySinhCu, @GioiTinhCu, @HocViCu, @EmailCu, @SDTCu, @TrangThaiCu, @DinhMucTietCu, @MaBMCu);
        IF @@ROWCOUNT = 0 THROW 51003, N'Giáo viên đã thay đổi hoặc đã bị xóa. Hãy tải lại.', 1;
        COMMIT;
    END TRY
    BEGIN CATCH
        IF XACT_STATE() <> 0 ROLLBACK;
        THROW;
    END CATCH
END;
GO
