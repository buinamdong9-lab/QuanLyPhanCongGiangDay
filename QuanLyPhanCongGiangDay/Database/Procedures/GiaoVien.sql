SET QUOTED_IDENTIFIER ON;
SET ANSI_NULLS ON;
GO
CREATE OR ALTER PROCEDURE dbo.sp_GiaoVien_LayTrang
    @MaND varchar(10), @TuTim nvarchar(100), @LocBoMon varchar(20), @LocTrangThai nvarchar(20), @Trang bigint, @CoTrang int,
    @LocVaiTro nvarchar(30) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;
    BEGIN TRY
        BEGIN TRANSACTION;
        DECLARE @VaiTroND nvarchar(30), @MaKhoaND varchar(10);
        SELECT @VaiTroND = nd.VaiTro, @MaKhoaND = bmND.MaKhoa
        FROM dbo.NGUOIDUNG AS nd WITH (HOLDLOCK)
        LEFT JOIN dbo.GIAOVIEN AS gvND ON gvND.MaGV = nd.MaGV
        LEFT JOIN dbo.BOMON AS bmND ON bmND.MaBM = gvND.MaBM
        WHERE nd.MaND = @MaND AND nd.VaiTro IN (N'Admin', N'Trưởng khoa') AND nd.TrangThai = N'Hoạt động';
        IF @VaiTroND IS NULL
            THROW 51001, N'Tài khoản không có quyền quản lý giáo viên.', 1;
        IF @VaiTroND = N'Trưởng khoa' AND @MaKhoaND IS NULL
            THROW 51001, N'Tài khoản Trưởng khoa chưa được gán vào khoa hợp lệ.', 1;
        IF @Trang < 1 OR @CoTrang NOT IN (20, 50, 100)
            THROW 51002, N'Tham số trang không hợp lệ.', 1;
        DECLARE @Tong bigint, @TrangCuoi bigint;
        SELECT @Tong = COUNT_BIG(*)
        FROM dbo.GIAOVIEN AS b
        JOIN dbo.BOMON AS k ON k.MaBM = b.MaBM
        OUTER APPLY (
            SELECT TOP (1) nd.VaiTro
            FROM dbo.NGUOIDUNG AS nd
            WHERE nd.MaGV = b.MaGV
            ORDER BY CASE WHEN nd.TrangThai = N'Hoạt động' THEN 0 ELSE 1 END,
                     CASE nd.VaiTro WHEN N'Admin' THEN 0 WHEN N'Trưởng khoa' THEN 1 WHEN N'Chủ nhiệm bộ môn' THEN 2 ELSE 3 END,
                     nd.MaND
        ) AS vt
        WHERE (@VaiTroND = N'Admin' OR k.MaKhoa = @MaKhoaND)
          AND (@LocBoMon IS NULL OR b.MaBM = @LocBoMon)
          AND (@LocTrangThai IS NULL OR b.TrangThai = @LocTrangThai)
          AND (@LocVaiTro IS NULL
               OR (@LocVaiTro = N'Chưa cấp TK' AND vt.VaiTro IS NULL)
               OR (@LocVaiTro <> N'Chưa cấp TK' AND vt.VaiTro = @LocVaiTro))
          AND (CHARINDEX(@TuTim, b.MaGV) > 0 OR CHARINDEX(@TuTim, b.HoTen) > 0 OR CHARINDEX(@TuTim, b.Email) > 0 OR @TuTim = N'');
        SET @TrangCuoi = CASE WHEN @Tong = 0 THEN 1 ELSE (@Tong - 1) / @CoTrang + 1 END;
        IF @Trang > @TrangCuoi SET @Trang = @TrangCuoi;
        SELECT @Tong AS Tong, @Trang AS Trang;
        SELECT b.MaGV, b.HoTen, b.NgaySinh, b.GioiTinh, b.HocVi, b.Email, b.SDT, b.TrangThai, b.DinhMucTiet, b.MaBM, k.TenBM,
               ISNULL(vt.VaiTro, N'Chưa cấp TK') AS VaiTro
        FROM dbo.GIAOVIEN AS b
        JOIN dbo.BOMON AS k ON k.MaBM = b.MaBM
        OUTER APPLY (
            SELECT TOP (1) nd.VaiTro
            FROM dbo.NGUOIDUNG AS nd
            WHERE nd.MaGV = b.MaGV
            ORDER BY CASE WHEN nd.TrangThai = N'Hoạt động' THEN 0 ELSE 1 END,
                     CASE nd.VaiTro WHEN N'Admin' THEN 0 WHEN N'Trưởng khoa' THEN 1 WHEN N'Chủ nhiệm bộ môn' THEN 2 ELSE 3 END,
                     nd.MaND
        ) AS vt
        WHERE (@VaiTroND = N'Admin' OR k.MaKhoa = @MaKhoaND)
          AND (@LocBoMon IS NULL OR b.MaBM = @LocBoMon)
          AND (@LocTrangThai IS NULL OR b.TrangThai = @LocTrangThai)
          AND (@LocVaiTro IS NULL
               OR (@LocVaiTro = N'Chưa cấp TK' AND vt.VaiTro IS NULL)
               OR (@LocVaiTro <> N'Chưa cấp TK' AND vt.VaiTro = @LocVaiTro))
          AND (CHARINDEX(@TuTim, b.MaGV) > 0 OR CHARINDEX(@TuTim, b.HoTen) > 0 OR CHARINDEX(@TuTim, b.Email) > 0 OR @TuTim = N'')
        ORDER BY CASE vt.VaiTro WHEN N'Trưởng khoa' THEN 0 WHEN N'Chủ nhiệm bộ môn' THEN 1 WHEN N'Admin' THEN 2 WHEN N'Giảng viên' THEN 3 ELSE 4 END, b.MaGV
        OFFSET ((@Trang - 1) * @CoTrang) ROWS FETCH NEXT @CoTrang ROWS ONLY;
        COMMIT;
    END TRY
    BEGIN CATCH
        IF XACT_STATE() <> 0 ROLLBACK;
        THROW;
    END CATCH
END;
GO

CREATE OR ALTER PROCEDURE dbo.sp_GiaoVien_LayTheoMa
    @MaND varchar(10), @MaGV varchar(10)
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;
    BEGIN TRY
        BEGIN TRANSACTION;
        DECLARE @VaiTroND nvarchar(30), @MaKhoaND varchar(10);
        SELECT @VaiTroND = nd.VaiTro, @MaKhoaND = bmND.MaKhoa
        FROM dbo.NGUOIDUNG AS nd WITH (HOLDLOCK)
        LEFT JOIN dbo.GIAOVIEN AS gvND ON gvND.MaGV = nd.MaGV
        LEFT JOIN dbo.BOMON AS bmND ON bmND.MaBM = gvND.MaBM
        WHERE nd.MaND = @MaND AND nd.VaiTro IN (N'Admin', N'Trưởng khoa') AND nd.TrangThai = N'Hoạt động';
        IF @VaiTroND IS NULL
            THROW 51001, N'Tài khoản không có quyền quản lý giáo viên.', 1;
        IF @VaiTroND = N'Trưởng khoa' AND @MaKhoaND IS NULL
            THROW 51001, N'Tài khoản Trưởng khoa chưa được gán vào khoa hợp lệ.', 1;
        SELECT b.MaGV, b.HoTen, b.NgaySinh, b.GioiTinh, b.HocVi, b.Email, b.SDT, b.TrangThai, b.DinhMucTiet, b.MaBM, k.TenBM,
               ISNULL(vt.VaiTro, N'Chưa cấp TK') AS VaiTro
        FROM dbo.GIAOVIEN AS b
        JOIN dbo.BOMON AS k ON k.MaBM = b.MaBM
        OUTER APPLY (
            SELECT TOP (1) nd.VaiTro
            FROM dbo.NGUOIDUNG AS nd
            WHERE nd.MaGV = b.MaGV
            ORDER BY CASE WHEN nd.TrangThai = N'Hoạt động' THEN 0 ELSE 1 END,
                     CASE nd.VaiTro WHEN N'Admin' THEN 0 WHEN N'Trưởng khoa' THEN 1 WHEN N'Chủ nhiệm bộ môn' THEN 2 ELSE 3 END,
                     nd.MaND
        ) AS vt
        WHERE b.MaGV = @MaGV AND (@VaiTroND = N'Admin' OR k.MaKhoa = @MaKhoaND);
        COMMIT;
    END TRY
    BEGIN CATCH
        IF XACT_STATE() <> 0 ROLLBACK;
        THROW;
    END CATCH
END;
GO

CREATE OR ALTER PROCEDURE dbo.sp_GiaoVien_Them
    @MaND varchar(10), @MaGV varchar(10),
    @HoTen nvarchar(100), @NgaySinh date, @GioiTinh nvarchar(3), @HocVi nvarchar(30), @Email varchar(100), @SDT varchar(15), @TrangThai nvarchar(20), @DinhMucTiet int, @MaBM varchar(20)
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;
    BEGIN TRY
        BEGIN TRANSACTION;
        DECLARE @VaiTroND nvarchar(30), @MaKhoaND varchar(10);
        SELECT @VaiTroND = nd.VaiTro, @MaKhoaND = bmND.MaKhoa
        FROM dbo.NGUOIDUNG AS nd WITH (HOLDLOCK)
        LEFT JOIN dbo.GIAOVIEN AS gvND ON gvND.MaGV = nd.MaGV
        LEFT JOIN dbo.BOMON AS bmND ON bmND.MaBM = gvND.MaBM
        WHERE nd.MaND = @MaND AND nd.VaiTro IN (N'Admin', N'Trưởng khoa') AND nd.TrangThai = N'Hoạt động';
        IF @VaiTroND IS NULL
            THROW 51001, N'Tài khoản không có quyền quản lý giáo viên.', 1;
        IF @VaiTroND = N'Trưởng khoa' AND (@MaKhoaND IS NULL OR NOT EXISTS (
            SELECT 1 FROM dbo.BOMON WITH (HOLDLOCK) WHERE MaBM = @MaBM AND MaKhoa = @MaKhoaND))
            THROW 51001, N'Trưởng khoa chỉ được thêm giáo viên vào bộ môn thuộc khoa mình.', 1;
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

CREATE OR ALTER PROCEDURE dbo.sp_GiaoVien_Sua
    @MaND varchar(10), @MaGV varchar(10),
    @HoTen nvarchar(100), @NgaySinh date, @GioiTinh nvarchar(3), @HocVi nvarchar(30), @Email varchar(100), @SDT varchar(15), @TrangThai nvarchar(20), @DinhMucTiet int, @MaBM varchar(20),
    @HoTenCu nvarchar(100), @NgaySinhCu date, @GioiTinhCu nvarchar(3), @HocViCu nvarchar(30), @EmailCu varchar(100), @SDTCu varchar(15), @TrangThaiCu nvarchar(20), @DinhMucTietCu int, @MaBMCu varchar(20)
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;
    BEGIN TRY
        BEGIN TRANSACTION;
        DECLARE @VaiTroND nvarchar(30), @MaKhoaND varchar(10);
        SELECT @VaiTroND = nd.VaiTro, @MaKhoaND = bmND.MaKhoa
        FROM dbo.NGUOIDUNG AS nd WITH (HOLDLOCK)
        LEFT JOIN dbo.GIAOVIEN AS gvND ON gvND.MaGV = nd.MaGV
        LEFT JOIN dbo.BOMON AS bmND ON bmND.MaBM = gvND.MaBM
        WHERE nd.MaND = @MaND AND nd.VaiTro IN (N'Admin', N'Trưởng khoa') AND nd.TrangThai = N'Hoạt động';
        IF @VaiTroND IS NULL
            THROW 51001, N'Tài khoản không có quyền quản lý giáo viên.', 1;
        IF @VaiTroND = N'Trưởng khoa' AND (@MaKhoaND IS NULL
            OR NOT EXISTS (SELECT 1 FROM dbo.BOMON WITH (HOLDLOCK) WHERE MaBM = @MaBMCu AND MaKhoa = @MaKhoaND)
            OR NOT EXISTS (SELECT 1 FROM dbo.BOMON WITH (HOLDLOCK) WHERE MaBM = @MaBM AND MaKhoa = @MaKhoaND))
            THROW 51001, N'Trưởng khoa chỉ được sửa giáo viên trong phạm vi các bộ môn thuộc khoa mình.', 1;
        UPDATE dbo.GIAOVIEN SET
            HoTen = @HoTen, NgaySinh = @NgaySinh, GioiTinh = @GioiTinh, HocVi = @HocVi, Email = @Email, SDT = @SDT, TrangThai = @TrangThai, DinhMucTiet = @DinhMucTiet, MaBM = @MaBM
        WHERE MaGV = @MaGV
          AND (@VaiTroND = N'Admin' OR EXISTS (SELECT 1 FROM dbo.BOMON AS bm WHERE bm.MaBM = dbo.GIAOVIEN.MaBM AND bm.MaKhoa = @MaKhoaND))
          AND NOT EXISTS (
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

CREATE OR ALTER PROCEDURE dbo.sp_GiaoVien_Xoa
    @MaND varchar(10), @MaGV varchar(10),
    @HoTenCu nvarchar(100), @NgaySinhCu date, @GioiTinhCu nvarchar(3), @HocViCu nvarchar(30), @EmailCu varchar(100), @SDTCu varchar(15), @TrangThaiCu nvarchar(20), @DinhMucTietCu int, @MaBMCu varchar(20)
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;
    BEGIN TRY
        BEGIN TRANSACTION;
        DECLARE @VaiTroND nvarchar(30), @MaKhoaND varchar(10);
        SELECT @VaiTroND = nd.VaiTro, @MaKhoaND = bmND.MaKhoa
        FROM dbo.NGUOIDUNG AS nd WITH (HOLDLOCK)
        LEFT JOIN dbo.GIAOVIEN AS gvND ON gvND.MaGV = nd.MaGV
        LEFT JOIN dbo.BOMON AS bmND ON bmND.MaBM = gvND.MaBM
        WHERE nd.MaND = @MaND AND nd.VaiTro IN (N'Admin', N'Trưởng khoa') AND nd.TrangThai = N'Hoạt động';
        IF @VaiTroND IS NULL
            THROW 51001, N'Tài khoản không có quyền quản lý giáo viên.', 1;
        IF @VaiTroND = N'Trưởng khoa' AND (@MaKhoaND IS NULL
            OR NOT EXISTS (SELECT 1 FROM dbo.BOMON WITH (HOLDLOCK) WHERE MaBM = @MaBMCu AND MaKhoa = @MaKhoaND))
            THROW 51001, N'Trưởng khoa chỉ được xóa giáo viên thuộc khoa mình.', 1;
        IF @VaiTroND = N'Trưởng khoa' AND EXISTS (
            SELECT 1 FROM dbo.NGUOIDUNG WITH (HOLDLOCK)
            WHERE MaGV = @MaGV AND TrangThai = N'Hoạt động' AND VaiTro IN (N'Admin', N'Trưởng khoa'))
            THROW 51001, N'Trưởng khoa không được xóa giáo viên đang giữ tài khoản Trưởng khoa hoặc quản trị viên.', 1;
        DELETE FROM dbo.GIAOVIEN
        WHERE MaGV = @MaGV
          AND (@VaiTroND = N'Admin' OR EXISTS (SELECT 1 FROM dbo.BOMON AS bm WHERE bm.MaBM = dbo.GIAOVIEN.MaBM AND bm.MaKhoa = @MaKhoaND))
          AND NOT EXISTS (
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
