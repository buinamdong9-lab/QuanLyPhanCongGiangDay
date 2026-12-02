SET QUOTED_IDENTIFIER ON;
SET ANSI_NULLS ON;
GO
CREATE OR ALTER PROCEDURE dbo.sp_BoMon_LayTrang
    @MaND varchar(10), @TuTim nvarchar(100), @LocKhoa varchar(10), @Trang bigint, @CoTrang int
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
            THROW 51001, N'Tài khoản không có quyền quản lý bộ môn.', 1;
        IF @Trang < 1 OR @CoTrang NOT IN (20, 50, 100)
            THROW 51002, N'Tham số trang không hợp lệ.', 1;
        IF @VaiTroND = N'Trưởng khoa'
        BEGIN
            IF @MaKhoaND IS NULL
                THROW 51001, N'Tài khoản Trưởng khoa chưa được gán vào khoa hợp lệ.', 1;
            IF @LocKhoa IS NOT NULL AND @LocKhoa <> @MaKhoaND
                THROW 51001, N'Trưởng khoa chỉ được quản lý bộ môn thuộc khoa mình.', 1;
            SET @LocKhoa = @MaKhoaND;
        END
        DECLARE @Tong bigint, @TrangCuoi bigint;
        SELECT @Tong = COUNT_BIG(*) FROM dbo.BOMON AS b
        WHERE (@LocKhoa IS NULL OR b.MaKhoa = @LocKhoa)
          AND (CHARINDEX(@TuTim, b.MaBM) > 0 OR CHARINDEX(@TuTim, b.TenBM) > 0 OR @TuTim = N'');
        SET @TrangCuoi = CASE WHEN @Tong = 0 THEN 1 ELSE (@Tong - 1) / @CoTrang + 1 END;
        IF @Trang > @TrangCuoi SET @Trang = @TrangCuoi;
        SELECT @Tong AS Tong, @Trang AS Trang;
        SELECT b.MaBM, b.TenBM, b.DienThoai, b.Email, b.MaKhoa, k.TenKhoa,
               ISNULL(cn.ChuNhiemBM, N'Chưa bổ nhiệm') AS ChuNhiemBM
        FROM dbo.BOMON AS b
        JOIN dbo.KHOA AS k ON k.MaKhoa = b.MaKhoa
        OUTER APPLY (
            SELECT STRING_AGG(CAST(gv.HoTen + N' (' + gv.MaGV + N')' AS nvarchar(max)), N', ') AS ChuNhiemBM
            FROM dbo.NGUOIDUNG AS nd
            JOIN dbo.GIAOVIEN AS gv ON gv.MaGV = nd.MaGV
            WHERE gv.MaBM = b.MaBM AND nd.VaiTro = N'Chủ nhiệm bộ môn' AND nd.TrangThai = N'Hoạt động'
        ) AS cn
        WHERE (@LocKhoa IS NULL OR b.MaKhoa = @LocKhoa)
          AND (CHARINDEX(@TuTim, b.MaBM) > 0 OR CHARINDEX(@TuTim, b.TenBM) > 0 OR @TuTim = N'')
        ORDER BY b.MaBM OFFSET ((@Trang - 1) * @CoTrang) ROWS FETCH NEXT @CoTrang ROWS ONLY;
        COMMIT;
    END TRY
    BEGIN CATCH
        IF XACT_STATE() <> 0 ROLLBACK;
        THROW;
    END CATCH
END;
GO

CREATE OR ALTER PROCEDURE dbo.sp_BoMon_LayTheoMa
    @MaND varchar(10), @MaBM varchar(20)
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
            THROW 51001, N'Tài khoản không có quyền quản lý bộ môn.', 1;
        IF @VaiTroND = N'Trưởng khoa' AND @MaKhoaND IS NULL
            THROW 51001, N'Tài khoản Trưởng khoa chưa được gán vào khoa hợp lệ.', 1;
        SELECT b.MaBM, b.TenBM, b.DienThoai, b.Email, b.MaKhoa, k.TenKhoa,
               ISNULL(cn.ChuNhiemBM, N'Chưa bổ nhiệm') AS ChuNhiemBM
        FROM dbo.BOMON AS b
        JOIN dbo.KHOA AS k ON k.MaKhoa = b.MaKhoa
        OUTER APPLY (
            SELECT STRING_AGG(CAST(gv.HoTen + N' (' + gv.MaGV + N')' AS nvarchar(max)), N', ') AS ChuNhiemBM
            FROM dbo.NGUOIDUNG AS nd
            JOIN dbo.GIAOVIEN AS gv ON gv.MaGV = nd.MaGV
            WHERE gv.MaBM = b.MaBM AND nd.VaiTro = N'Chủ nhiệm bộ môn' AND nd.TrangThai = N'Hoạt động'
        ) AS cn
        WHERE b.MaBM = @MaBM AND (@VaiTroND = N'Admin' OR b.MaKhoa = @MaKhoaND);
        COMMIT;
    END TRY
    BEGIN CATCH
        IF XACT_STATE() <> 0 ROLLBACK;
        THROW;
    END CATCH
END;
GO

CREATE OR ALTER PROCEDURE dbo.sp_BoMon_Them
    @MaND varchar(10), @MaBM varchar(20), @TenBM nvarchar(100), @DienThoai varchar(15), @Email varchar(100), @MaKhoa varchar(10)
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;
    BEGIN TRY
        BEGIN TRANSACTION;
        IF NOT EXISTS (SELECT 1 FROM dbo.NGUOIDUNG WITH (HOLDLOCK) WHERE MaND = @MaND AND VaiTro = N'Admin' AND TrangThai = N'Hoạt động')
            THROW 51001, N'Chỉ Phòng Đào tạo (Admin) mới có quyền thêm bộ môn mới.', 1;
        INSERT dbo.BOMON (MaBM, TenBM, DienThoai, Email, MaKhoa) VALUES (@MaBM, @TenBM, @DienThoai, @Email, @MaKhoa);
        COMMIT;
    END TRY
    BEGIN CATCH
        IF XACT_STATE() <> 0 ROLLBACK;
        THROW;
    END CATCH
END;
GO

CREATE OR ALTER PROCEDURE dbo.sp_BoMon_Sua
    @MaND varchar(10), @MaBM varchar(20), @TenBM nvarchar(100), @DienThoai varchar(15), @Email varchar(100), @MaKhoa varchar(10),
    @TenCu nvarchar(100), @DienThoaiCu varchar(15), @EmailCu varchar(100), @KhoaCu varchar(10)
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
            THROW 51001, N'Tài khoản không có quyền quản lý bộ môn.', 1;
        IF @VaiTroND = N'Trưởng khoa' AND (@MaKhoaND IS NULL OR @KhoaCu <> @MaKhoaND OR @MaKhoa <> @MaKhoaND)
            THROW 51001, N'Trưởng khoa chỉ được sửa bộ môn thuộc khoa mình.', 1;
        UPDATE dbo.BOMON SET TenBM = @TenBM, DienThoai = @DienThoai, Email = @Email, MaKhoa = @MaKhoa
        WHERE MaBM = @MaBM
          AND (@VaiTroND = N'Admin' OR MaKhoa = @MaKhoaND)
          AND NOT EXISTS (SELECT TenBM, DienThoai, Email, MaKhoa EXCEPT SELECT @TenCu, @DienThoaiCu, @EmailCu, @KhoaCu);
        IF @@ROWCOUNT = 0 THROW 51003, N'Bộ môn đã thay đổi hoặc đã bị xóa. Hãy tải lại.', 1;
        COMMIT;
    END TRY
    BEGIN CATCH
        IF XACT_STATE() <> 0 ROLLBACK;
        THROW;
    END CATCH
END;
GO

CREATE OR ALTER PROCEDURE dbo.sp_BoMon_Xoa
    @MaND varchar(10), @MaBM varchar(20), @TenCu nvarchar(100), @DienThoaiCu varchar(15), @EmailCu varchar(100), @KhoaCu varchar(10)
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;
    BEGIN TRY
        BEGIN TRANSACTION;
        IF NOT EXISTS (SELECT 1 FROM dbo.NGUOIDUNG WITH (HOLDLOCK) WHERE MaND = @MaND AND VaiTro = N'Admin' AND TrangThai = N'Hoạt động')
            THROW 51001, N'Chỉ Phòng Đào tạo (Admin) mới có quyền xóa bộ môn.', 1;
        DELETE FROM dbo.BOMON
        WHERE MaBM = @MaBM
          AND NOT EXISTS (SELECT TenBM, DienThoai, Email, MaKhoa EXCEPT SELECT @TenCu, @DienThoaiCu, @EmailCu, @KhoaCu);
        IF @@ROWCOUNT = 0 THROW 51003, N'Bộ môn đã thay đổi hoặc đã bị xóa. Hãy tải lại.', 1;
        COMMIT;
    END TRY
    BEGIN CATCH
        IF XACT_STATE() <> 0 ROLLBACK;
        THROW;
    END CATCH
END;
GO

CREATE OR ALTER PROCEDURE dbo.sp_BoMon_ChonKhoa
    @MaND varchar(10)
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
            THROW 51001, N'Tài khoản không có quyền quản lý bộ môn.', 1;
        SELECT MaKhoa, TenKhoa FROM dbo.KHOA
        WHERE @VaiTroND = N'Admin' OR MaKhoa = @MaKhoaND
        ORDER BY TenKhoa, MaKhoa;
        COMMIT;
    END TRY
    BEGIN CATCH
        IF XACT_STATE() <> 0 ROLLBACK;
        THROW;
    END CATCH
END;
GO
