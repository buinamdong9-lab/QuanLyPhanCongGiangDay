SET QUOTED_IDENTIFIER ON;
SET ANSI_NULLS ON;
GO
CREATE OR ALTER PROCEDURE dbo.sp_DangNhap_LayTaiKhoan
    @TenDangNhap varchar(50)
AS
BEGIN
    SET NOCOUNT ON;
    SELECT MaND, TenDangNhap, MatKhau, VaiTro, TrangThai, MaGV
    FROM dbo.NGUOIDUNG
    WHERE TenDangNhap = @TenDangNhap;
END;
GO

CREATE OR ALTER PROCEDURE dbo.sp_NguoiDung_ChonGiaoVien
    @MaND varchar(10)
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;
    BEGIN TRY
        BEGIN TRANSACTION;
        IF NOT EXISTS (SELECT 1 FROM dbo.NGUOIDUNG WITH (HOLDLOCK) WHERE MaND = @MaND AND VaiTro = N'Admin' AND TrangThai = N'Hoạt động')
            THROW 51001, N'Tài khoản không có quyền quản lý người dùng.', 1;
        SELECT MaGV, HoTen + N' (' + MaGV + N' · ' + TrangThai + N')' AS HienThi
        FROM dbo.GIAOVIEN
        ORDER BY HoTen, MaGV;
        COMMIT;
    END TRY
    BEGIN CATCH
        IF XACT_STATE() <> 0 ROLLBACK;
        THROW;
    END CATCH
END;
GO

CREATE OR ALTER PROCEDURE dbo.sp_NguoiDung_LayCanDatLai
    @MaND varchar(10)
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;
    BEGIN TRY
        BEGIN TRANSACTION;
        IF NOT EXISTS (SELECT 1 FROM dbo.NGUOIDUNG WITH (HOLDLOCK) WHERE MaND = @MaND AND VaiTro = N'Admin' AND TrangThai = N'Hoạt động')
            THROW 51001, N'Tài khoản không có quyền quản lý người dùng.', 1;
        SELECT MaND, TenDangNhap
        FROM dbo.NGUOIDUNG
        WHERE NOT (LEN(MatKhau) = 60 AND LEFT(MatKhau, 4) IN ('$2a$', '$2b$', '$2y$'))
        ORDER BY MaND;
        COMMIT;
    END TRY
    BEGIN CATCH
        IF XACT_STATE() <> 0 ROLLBACK;
        THROW;
    END CATCH
END;
GO

CREATE OR ALTER PROCEDURE dbo.sp_NguoiDung_LayTrang
    @MaND varchar(10),
    @TuTim nvarchar(100),
    @LocVaiTro nvarchar(30) = NULL,
    @LocTrangThai nvarchar(20) = NULL,
    @Trang bigint,
    @CoTrang int
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;
    BEGIN TRY
        BEGIN TRANSACTION;
        IF NOT EXISTS (SELECT 1 FROM dbo.NGUOIDUNG WITH (HOLDLOCK) WHERE MaND = @MaND AND VaiTro = N'Admin' AND TrangThai = N'Hoạt động')
            THROW 51001, N'Tài khoản không có quyền quản lý người dùng.', 1;
        IF @Trang < 1 OR @CoTrang NOT IN (20, 50, 100)
            THROW 51002, N'Tham số phân trang tài khoản không hợp lệ.', 1;

        DECLARE @Pat nvarchar(102) = CASE WHEN NULLIF(LTRIM(RTRIM(@TuTim)), N'') IS NULL THEN NULL
            ELSE N'%' + REPLACE(REPLACE(REPLACE(LTRIM(RTRIM(@TuTim)), N'!', N'!!'), N'%', N'!%'), N'_', N'!_') + N'%' END;
        DECLARE @Tong bigint = 0, @TrangCuoi bigint;

        SELECT @Tong = COUNT_BIG(*)
        FROM dbo.NGUOIDUNG AS nd
        LEFT JOIN dbo.GIAOVIEN AS gv ON gv.MaGV = nd.MaGV
        WHERE (@LocVaiTro IS NULL OR nd.VaiTro = @LocVaiTro)
          AND (@LocTrangThai IS NULL OR nd.TrangThai = @LocTrangThai)
          AND (@Pat IS NULL OR nd.MaND LIKE @Pat ESCAPE N'!' OR nd.TenDangNhap LIKE @Pat ESCAPE N'!'
               OR ISNULL(nd.MaGV, '') LIKE @Pat ESCAPE N'!' OR ISNULL(gv.HoTen, N'') LIKE @Pat ESCAPE N'!');

        SET @TrangCuoi = CASE WHEN @Tong = 0 THEN 1 ELSE (@Tong - 1) / @CoTrang + 1 END;
        IF @Trang > @TrangCuoi SET @Trang = @TrangCuoi;
        SELECT @Tong AS Tong, @Trang AS Trang;

        SELECT nd.MaND, nd.TenDangNhap, nd.VaiTro, nd.TrangThai, nd.MaGV,
               ISNULL(gv.HoTen, N'') AS HoTenGV, nd.NgayTao,
               CASE WHEN LEN(nd.MatKhau) = 60 AND LEFT(nd.MatKhau, 4) IN ('$2a$', '$2b$', '$2y$')
                    THEN N'Đã bảo mật' ELSE N'Cần đặt lại' END AS TinhTrangMatKhau
        FROM dbo.NGUOIDUNG AS nd
        LEFT JOIN dbo.GIAOVIEN AS gv ON gv.MaGV = nd.MaGV
        WHERE (@LocVaiTro IS NULL OR nd.VaiTro = @LocVaiTro)
          AND (@LocTrangThai IS NULL OR nd.TrangThai = @LocTrangThai)
          AND (@Pat IS NULL OR nd.MaND LIKE @Pat ESCAPE N'!' OR nd.TenDangNhap LIKE @Pat ESCAPE N'!'
               OR ISNULL(nd.MaGV, '') LIKE @Pat ESCAPE N'!' OR ISNULL(gv.HoTen, N'') LIKE @Pat ESCAPE N'!')
        ORDER BY nd.MaND
        OFFSET ((@Trang - 1) * @CoTrang) ROWS FETCH NEXT @CoTrang ROWS ONLY;
        COMMIT;
    END TRY
    BEGIN CATCH
        IF XACT_STATE() <> 0 ROLLBACK;
        THROW;
    END CATCH
END;
GO

CREATE OR ALTER PROCEDURE dbo.sp_NguoiDung_LayCanDatLai
    @MaND varchar(10)
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;
    BEGIN TRY
        BEGIN TRANSACTION;
        IF NOT EXISTS (SELECT 1 FROM dbo.NGUOIDUNG WITH (HOLDLOCK) WHERE MaND = @MaND AND VaiTro = N'Admin' AND TrangThai = N'Hoạt động')
            THROW 51001, N'Tài khoản không có quyền quản lý người dùng.', 1;
        SELECT MaND, TenDangNhap
        FROM dbo.NGUOIDUNG
        WHERE NOT (LEN(MatKhau) = 60 AND LEFT(MatKhau, 4) IN ('$2a$', '$2b$', '$2y$'))
        ORDER BY MaND;
        COMMIT;
    END TRY
    BEGIN CATCH
        IF XACT_STATE() <> 0 ROLLBACK;
        THROW;
    END CATCH
END;
GO

CREATE OR ALTER PROCEDURE dbo.sp_NguoiDung_LayCanDatLai
    @MaND varchar(10)
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;
    BEGIN TRY
        BEGIN TRANSACTION;
        IF NOT EXISTS (SELECT 1 FROM dbo.NGUOIDUNG WITH (HOLDLOCK) WHERE MaND = @MaND AND VaiTro = N'Admin' AND TrangThai = N'Hoạt động')
            THROW 51001, N'Tài khoản không có quyền quản lý người dùng.', 1;
        SELECT MaND, TenDangNhap
        FROM dbo.NGUOIDUNG
        WHERE NOT (LEN(MatKhau) = 60 AND LEFT(MatKhau, 4) IN ('$2a$', '$2b$', '$2y$'))
        ORDER BY MaND;
        COMMIT;
    END TRY
    BEGIN CATCH
        IF XACT_STATE() <> 0 ROLLBACK;
        THROW;
    END CATCH
END;
GO

CREATE OR ALTER PROCEDURE dbo.sp_NguoiDung_LayTheoMa
    @MaND varchar(10),
    @MaCanLay varchar(10)
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;
    BEGIN TRY
        BEGIN TRANSACTION;
        IF NOT EXISTS (SELECT 1 FROM dbo.NGUOIDUNG WITH (HOLDLOCK) WHERE MaND = @MaND AND VaiTro = N'Admin' AND TrangThai = N'Hoạt động')
            THROW 51001, N'Tài khoản không có quyền quản lý người dùng.', 1;
        SELECT nd.MaND, nd.TenDangNhap, nd.VaiTro, nd.TrangThai, nd.MaGV,
               ISNULL(gv.HoTen, N'') AS HoTenGV, nd.NgayTao,
               CASE WHEN LEN(nd.MatKhau) = 60 AND LEFT(nd.MatKhau, 4) IN ('$2a$', '$2b$', '$2y$')
                    THEN N'Đã bảo mật' ELSE N'Cần đặt lại' END AS TinhTrangMatKhau
        FROM dbo.NGUOIDUNG AS nd
        LEFT JOIN dbo.GIAOVIEN AS gv ON gv.MaGV = nd.MaGV
        WHERE nd.MaND = @MaCanLay;
        COMMIT;
    END TRY
    BEGIN CATCH
        IF XACT_STATE() <> 0 ROLLBACK;
        THROW;
    END CATCH
END;
GO

CREATE OR ALTER PROCEDURE dbo.sp_NguoiDung_LayCanDatLai
    @MaND varchar(10)
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;
    BEGIN TRY
        BEGIN TRANSACTION;
        IF NOT EXISTS (SELECT 1 FROM dbo.NGUOIDUNG WITH (HOLDLOCK) WHERE MaND = @MaND AND VaiTro = N'Admin' AND TrangThai = N'Hoạt động')
            THROW 51001, N'Tài khoản không có quyền quản lý người dùng.', 1;
        SELECT MaND, TenDangNhap
        FROM dbo.NGUOIDUNG
        WHERE NOT (LEN(MatKhau) = 60 AND LEFT(MatKhau, 4) IN ('$2a$', '$2b$', '$2y$'))
        ORDER BY MaND;
        COMMIT;
    END TRY
    BEGIN CATCH
        IF XACT_STATE() <> 0 ROLLBACK;
        THROW;
    END CATCH
END;
GO

CREATE OR ALTER PROCEDURE dbo.sp_NguoiDung_LayHashCaNhan
    @MaND varchar(10)
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;
    BEGIN TRY
        BEGIN TRANSACTION;
        DECLARE @Hash varchar(255);
        SELECT @Hash = MatKhau
        FROM dbo.NGUOIDUNG WITH (HOLDLOCK)
        WHERE MaND = @MaND
          AND TrangThai = N'Hoạt động'
          AND VaiTro IN (N'Admin', N'Trưởng khoa', N'Chủ nhiệm bộ môn', N'Giảng viên');
        IF @Hash IS NULL
            THROW 51001, N'Tài khoản không còn hoạt động hoặc không có quyền đổi mật khẩu.', 1;
        SELECT @Hash AS MatKhau;
        COMMIT;
    END TRY
    BEGIN CATCH
        IF XACT_STATE() <> 0 ROLLBACK;
        THROW;
    END CATCH
END;
GO

CREATE OR ALTER PROCEDURE dbo.sp_NguoiDung_LayCanDatLai
    @MaND varchar(10)
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;
    BEGIN TRY
        BEGIN TRANSACTION;
        IF NOT EXISTS (SELECT 1 FROM dbo.NGUOIDUNG WITH (HOLDLOCK) WHERE MaND = @MaND AND VaiTro = N'Admin' AND TrangThai = N'Hoạt động')
            THROW 51001, N'Tài khoản không có quyền quản lý người dùng.', 1;
        SELECT MaND, TenDangNhap
        FROM dbo.NGUOIDUNG
        WHERE NOT (LEN(MatKhau) = 60 AND LEFT(MatKhau, 4) IN ('$2a$', '$2b$', '$2y$'))
        ORDER BY MaND;
        COMMIT;
    END TRY
    BEGIN CATCH
        IF XACT_STATE() <> 0 ROLLBACK;
        THROW;
    END CATCH
END;
GO
