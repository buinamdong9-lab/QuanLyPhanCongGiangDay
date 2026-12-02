SET QUOTED_IDENTIFIER ON;
SET ANSI_NULLS ON;
GO
CREATE OR ALTER PROCEDURE dbo.sp_NguoiDung_Them
    @MaND varchar(10),
    @MaMoi varchar(10),
    @TenDangNhap varchar(50),
    @VaiTro nvarchar(30),
    @TrangThai nvarchar(20),
    @MaGV varchar(10) = NULL,
    @MatKhauBam varchar(255)
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;
    BEGIN TRY
        BEGIN TRANSACTION;
        IF NOT EXISTS (SELECT 1 FROM dbo.NGUOIDUNG WITH (HOLDLOCK) WHERE MaND = @MaND AND VaiTro = N'Admin' AND TrangThai = N'Hoạt động')
            THROW 51001, N'Tài khoản không có quyền quản lý người dùng.', 1;
        IF NULLIF(LTRIM(RTRIM(@MaMoi)), '') IS NULL OR NULLIF(LTRIM(RTRIM(@TenDangNhap)), '') IS NULL
           OR @VaiTro NOT IN (N'Admin', N'Trưởng khoa', N'Chủ nhiệm bộ môn', N'Giảng viên')
           OR @TrangThai NOT IN (N'Hoạt động', N'Bị khóa')
           OR LEN(@MatKhauBam) <> 60 OR LEFT(@MatKhauBam, 4) NOT IN ('$2a$', '$2b$', '$2y$')
            THROW 51002, N'Thông tin tài khoản mới hoặc định dạng mật khẩu không hợp lệ.', 1;
        IF EXISTS (SELECT 1 FROM dbo.NGUOIDUNG WITH (UPDLOCK, HOLDLOCK) WHERE MaND = @MaMoi)
            THROW 51004, N'Mã người dùng đã tồn tại.', 1;
        IF EXISTS (SELECT 1 FROM dbo.NGUOIDUNG WITH (UPDLOCK, HOLDLOCK) WHERE TenDangNhap = @TenDangNhap)
            THROW 51004, N'Tên đăng nhập đã được sử dụng.', 1;
        IF @MaGV IS NOT NULL AND NOT EXISTS (SELECT 1 FROM dbo.GIAOVIEN WITH (HOLDLOCK) WHERE MaGV = @MaGV)
            THROW 51002, N'Giáo viên liên kết không tồn tại.', 1;

        INSERT INTO dbo.NGUOIDUNG (MaND, TenDangNhap, MatKhau, VaiTro, TrangThai, MaGV)
        VALUES (@MaMoi, @TenDangNhap, @MatKhauBam, @VaiTro, @TrangThai, @MaGV);
        COMMIT;
    END TRY
    BEGIN CATCH
        IF XACT_STATE() <> 0 ROLLBACK;
        THROW;
    END CATCH
END;
GO

CREATE OR ALTER PROCEDURE dbo.sp_NguoiDung_Sua
    @MaND varchar(10),
    @MaSua varchar(10),
    @VaiTroCu nvarchar(30),
    @MaGVCu varchar(10) = NULL,
    @VaiTro nvarchar(30),
    @MaGV varchar(10) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;
    BEGIN TRY
        BEGIN TRANSACTION;
        IF NOT EXISTS (SELECT 1 FROM dbo.NGUOIDUNG WITH (HOLDLOCK) WHERE MaND = @MaND AND VaiTro = N'Admin' AND TrangThai = N'Hoạt động')
            THROW 51001, N'Tài khoản không có quyền quản lý người dùng.', 1;
        IF @VaiTro NOT IN (N'Admin', N'Trưởng khoa', N'Chủ nhiệm bộ môn', N'Giảng viên')
            THROW 51002, N'Vai trò người dùng không hợp lệ.', 1;

        DECLARE @VtHien nvarchar(30), @GvHien varchar(10);
        SELECT @VtHien = VaiTro, @GvHien = MaGV
        FROM dbo.NGUOIDUNG WITH (UPDLOCK, HOLDLOCK) WHERE MaND = @MaSua;
        IF @VtHien IS NULL
            THROW 51002, N'Tài khoản không tồn tại hoặc đã bị xóa.', 1;
        IF @VtHien <> @VaiTroCu OR ISNULL(@GvHien, '') <> ISNULL(@MaGVCu, '')
            THROW 51003, N'Thông tin tài khoản vừa thay đổi ở phiên khác. Hãy tải lại.', 1;
        IF @MaSua = @MaND AND @VaiTro <> N'Admin'
            THROW 51004, N'Không thể tự hạ quyền Admin của tài khoản đang đăng nhập.', 1;
        IF @VtHien = N'Admin' AND @VaiTro <> N'Admin'
           AND (SELECT COUNT(*) FROM dbo.NGUOIDUNG WITH (HOLDLOCK) WHERE VaiTro = N'Admin' AND TrangThai = N'Hoạt động' AND MaND <> @MaSua) = 0
            THROW 51004, N'Hệ thống phải có ít nhất một tài khoản Admin đang hoạt động.', 1;
        IF @MaGV IS NOT NULL AND NOT EXISTS (SELECT 1 FROM dbo.GIAOVIEN WITH (HOLDLOCK) WHERE MaGV = @MaGV)
            THROW 51002, N'Giáo viên liên kết không tồn tại.', 1;

        UPDATE dbo.NGUOIDUNG SET VaiTro = @VaiTro, MaGV = @MaGV WHERE MaND = @MaSua;
        COMMIT;
    END TRY
    BEGIN CATCH
        IF XACT_STATE() <> 0 ROLLBACK;
        THROW;
    END CATCH
END;
GO

CREATE OR ALTER PROCEDURE dbo.sp_NguoiDung_DoiTrangThai
    @MaND varchar(10),
    @MaSua varchar(10),
    @TrangThaiCu nvarchar(20),
    @TrangThaiMoi nvarchar(20)
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;
    BEGIN TRY
        BEGIN TRANSACTION;
        IF NOT EXISTS (SELECT 1 FROM dbo.NGUOIDUNG WITH (HOLDLOCK) WHERE MaND = @MaND AND VaiTro = N'Admin' AND TrangThai = N'Hoạt động')
            THROW 51001, N'Tài khoản không có quyền quản lý người dùng.', 1;
        IF @TrangThaiMoi NOT IN (N'Hoạt động', N'Bị khóa')
            THROW 51002, N'Trạng thái tài khoản không hợp lệ.', 1;

        DECLARE @TtHien nvarchar(20), @VtHien nvarchar(30);
        SELECT @TtHien = TrangThai, @VtHien = VaiTro
        FROM dbo.NGUOIDUNG WITH (UPDLOCK, HOLDLOCK) WHERE MaND = @MaSua;
        IF @TtHien IS NULL
            THROW 51002, N'Tài khoản không tồn tại.', 1;
        IF @TtHien <> @TrangThaiCu
            THROW 51003, N'Trạng thái tài khoản vừa thay đổi ở phiên khác. Hãy tải lại.', 1;
        IF @MaSua = @MaND AND @TrangThaiMoi = N'Bị khóa'
            THROW 51004, N'Không thể tự khóa tài khoản đang đăng nhập.', 1;
        IF @VtHien = N'Admin' AND @TrangThaiMoi = N'Bị khóa'
           AND (SELECT COUNT(*) FROM dbo.NGUOIDUNG WITH (HOLDLOCK) WHERE VaiTro = N'Admin' AND TrangThai = N'Hoạt động' AND MaND <> @MaSua) = 0
            THROW 51004, N'Không thể khóa tài khoản Admin hoạt động cuối cùng.', 1;

        UPDATE dbo.NGUOIDUNG SET TrangThai = @TrangThaiMoi WHERE MaND = @MaSua;
        COMMIT;
    END TRY
    BEGIN CATCH
        IF XACT_STATE() <> 0 ROLLBACK;
        THROW;
    END CATCH
END;
GO

CREATE OR ALTER PROCEDURE dbo.sp_NguoiDung_DatLaiMatKhau
    @MaND varchar(10),
    @MaSua varchar(10),
    @MatKhauBamMoi varchar(255)
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;
    BEGIN TRY
        BEGIN TRANSACTION;
        IF NOT EXISTS (SELECT 1 FROM dbo.NGUOIDUNG WITH (HOLDLOCK) WHERE MaND = @MaND AND VaiTro = N'Admin' AND TrangThai = N'Hoạt động')
            THROW 51001, N'Tài khoản không có quyền đặt lại mật khẩu.', 1;
        IF LEN(@MatKhauBamMoi) <> 60 OR LEFT(@MatKhauBamMoi, 4) NOT IN ('$2a$', '$2b$', '$2y$')
            THROW 51002, N'Định dạng mật khẩu băm không hợp lệ.', 1;
        IF NOT EXISTS (SELECT 1 FROM dbo.NGUOIDUNG WITH (UPDLOCK, HOLDLOCK) WHERE MaND = @MaSua)
            THROW 51002, N'Tài khoản cần đặt lại mật khẩu không tồn tại.', 1;

        UPDATE dbo.NGUOIDUNG SET MatKhau = @MatKhauBamMoi WHERE MaND = @MaSua;
        COMMIT;
    END TRY
    BEGIN CATCH
        IF XACT_STATE() <> 0 ROLLBACK;
        THROW;
    END CATCH
END;
GO

CREATE OR ALTER PROCEDURE dbo.sp_NguoiDung_DoiMatKhau
    @MaND varchar(10),
    @MatKhauBamCu varchar(255),
    @MatKhauBamMoi varchar(255)
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;
    BEGIN TRY
        BEGIN TRANSACTION;
        IF LEN(@MatKhauBamMoi) <> 60 OR LEFT(@MatKhauBamMoi, 4) NOT IN ('$2a$', '$2b$', '$2y$')
            THROW 51002, N'Định dạng mật khẩu mới không hợp lệ.', 1;

        DECLARE @MkHien varchar(255), @TtHien nvarchar(20), @VtHien nvarchar(30);
        SELECT @MkHien = MatKhau, @TtHien = TrangThai, @VtHien = VaiTro
        FROM dbo.NGUOIDUNG WITH (UPDLOCK, HOLDLOCK) WHERE MaND = @MaND;
        IF @MkHien IS NULL OR @TtHien <> N'Hoạt động' OR @VtHien NOT IN (N'Admin', N'Trưởng khoa', N'Chủ nhiệm bộ môn', N'Giảng viên')
            THROW 51001, N'Tài khoản không còn quyền đổi mật khẩu.', 1;
        IF @MkHien <> @MatKhauBamCu
            THROW 51003, N'Mật khẩu tài khoản vừa thay đổi ở phiên khác. Hãy thử lại.', 1;

        UPDATE dbo.NGUOIDUNG SET MatKhau = @MatKhauBamMoi WHERE MaND = @MaND;
        COMMIT;
    END TRY
    BEGIN CATCH
        IF XACT_STATE() <> 0 ROLLBACK;
        THROW;
    END CATCH
END;
GO
