SET QUOTED_IDENTIFIER ON;
SET ANSI_NULLS ON;
GO
CREATE OR ALTER PROCEDURE dbo.sp_PhongHoc_LayTrang
    @MaND varchar(10), @TuTim nvarchar(100), @LocLoai nvarchar(60) = NULL, @Trang bigint, @CoTrang int
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;
    BEGIN TRY
        BEGIN TRANSACTION;
        IF NOT EXISTS (SELECT 1 FROM dbo.NGUOIDUNG WITH (HOLDLOCK) WHERE MaND = @MaND AND VaiTro = N'Admin' AND TrangThai = N'Hoạt động')
            THROW 51001, N'Tài khoản không có quyền quản lý phòng học.', 1;
        IF @Trang < 1 OR @CoTrang NOT IN (20, 50, 100)
            THROW 51002, N'Tham số trang không hợp lệ.', 1;
        DECLARE @Tong bigint, @TrangCuoi bigint;
        SELECT @Tong = COUNT_BIG(*) FROM dbo.PHONGHOC AS p
        WHERE (@LocLoai IS NULL OR p.LoaiPhong = @LocLoai)
          AND (@TuTim = N'' OR CHARINDEX(@TuTim, p.MaPhong) > 0 OR CHARINDEX(@TuTim, p.TenPhong) > 0
               OR CHARINDEX(@TuTim, ISNULL(p.Toa, N'')) > 0 OR CHARINDEX(@TuTim, ISNULL(p.LoaiPhong, N'')) > 0);
        SET @TrangCuoi = CASE WHEN @Tong = 0 THEN 1 ELSE (@Tong - 1) / @CoTrang + 1 END;
        IF @Trang > @TrangCuoi SET @Trang = @TrangCuoi;
        SELECT @Tong AS Tong, @Trang AS Trang;
        SELECT p.MaPhong, p.TenPhong, p.SucChua, p.Toa, p.LoaiPhong
        FROM dbo.PHONGHOC AS p
        WHERE (@LocLoai IS NULL OR p.LoaiPhong = @LocLoai)
          AND (@TuTim = N'' OR CHARINDEX(@TuTim, p.MaPhong) > 0 OR CHARINDEX(@TuTim, p.TenPhong) > 0
               OR CHARINDEX(@TuTim, ISNULL(p.Toa, N'')) > 0 OR CHARINDEX(@TuTim, ISNULL(p.LoaiPhong, N'')) > 0)
        ORDER BY p.MaPhong OFFSET ((@Trang - 1) * @CoTrang) ROWS FETCH NEXT @CoTrang ROWS ONLY;
        COMMIT;
    END TRY
    BEGIN CATCH
        IF XACT_STATE() <> 0 ROLLBACK;
        THROW;
    END CATCH
END;
GO

CREATE OR ALTER PROCEDURE dbo.sp_PhongHoc_LayTheoMa
    @MaND varchar(10), @MaPhong varchar(10)
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;
    BEGIN TRY
        BEGIN TRANSACTION;
        IF NOT EXISTS (SELECT 1 FROM dbo.NGUOIDUNG WITH (HOLDLOCK) WHERE MaND = @MaND AND VaiTro = N'Admin' AND TrangThai = N'Hoạt động')
            THROW 51001, N'Tài khoản không có quyền quản lý phòng học.', 1;
        SELECT MaPhong, TenPhong, SucChua, Toa, LoaiPhong FROM dbo.PHONGHOC WHERE MaPhong = @MaPhong;
        COMMIT;
    END TRY
    BEGIN CATCH
        IF XACT_STATE() <> 0 ROLLBACK;
        THROW;
    END CATCH
END;
GO

CREATE OR ALTER PROCEDURE dbo.sp_PhongHoc_ChonLoai
    @MaND varchar(10)
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;
    BEGIN TRY
        BEGIN TRANSACTION;
        IF NOT EXISTS (SELECT 1 FROM dbo.NGUOIDUNG WITH (HOLDLOCK) WHERE MaND = @MaND AND VaiTro = N'Admin' AND TrangThai = N'Hoạt động')
            THROW 51001, N'Tài khoản không có quyền quản lý phòng học.', 1;
        SELECT DISTINCT LoaiPhong FROM dbo.PHONGHOC WHERE LoaiPhong IS NOT NULL AND LoaiPhong <> N'' ORDER BY LoaiPhong;
        COMMIT;
    END TRY
    BEGIN CATCH
        IF XACT_STATE() <> 0 ROLLBACK;
        THROW;
    END CATCH
END;
GO

CREATE OR ALTER PROCEDURE dbo.sp_PhongHoc_Them
    @MaND varchar(10), @MaPhong varchar(10), @TenPhong nvarchar(100), @SucChua int, @Toa nvarchar(60), @LoaiPhong nvarchar(60)
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;
    BEGIN TRY
        BEGIN TRANSACTION;
        IF NOT EXISTS (SELECT 1 FROM dbo.NGUOIDUNG WITH (HOLDLOCK) WHERE MaND = @MaND AND VaiTro = N'Admin' AND TrangThai = N'Hoạt động')
            THROW 51001, N'Tài khoản không có quyền quản lý phòng học.', 1;
        INSERT dbo.PHONGHOC (MaPhong, TenPhong, SucChua, Toa, LoaiPhong)
        VALUES (@MaPhong, @TenPhong, @SucChua, @Toa, @LoaiPhong);
        COMMIT;
    END TRY
    BEGIN CATCH
        IF XACT_STATE() <> 0 ROLLBACK;
        THROW;
    END CATCH
END;
GO

CREATE OR ALTER PROCEDURE dbo.sp_PhongHoc_Sua
    @MaND varchar(10), @MaPhong varchar(10),
    @TenPhong nvarchar(100), @SucChua int, @Toa nvarchar(60), @LoaiPhong nvarchar(60),
    @TenPhongCu nvarchar(100), @SucChuaCu int, @ToaCu nvarchar(60), @LoaiPhongCu nvarchar(60)
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;
    BEGIN TRY
        BEGIN TRANSACTION;
        IF NOT EXISTS (SELECT 1 FROM dbo.NGUOIDUNG WITH (HOLDLOCK) WHERE MaND = @MaND AND VaiTro = N'Admin' AND TrangThai = N'Hoạt động')
            THROW 51001, N'Tài khoản không có quyền quản lý phòng học.', 1;
        UPDATE dbo.PHONGHOC
        SET TenPhong = @TenPhong, SucChua = @SucChua, Toa = @Toa, LoaiPhong = @LoaiPhong
        WHERE MaPhong = @MaPhong
          AND NOT EXISTS (
              SELECT TenPhong, SucChua, Toa, LoaiPhong
              EXCEPT
              SELECT @TenPhongCu, @SucChuaCu, @ToaCu, @LoaiPhongCu
          );
        IF @@ROWCOUNT = 0 THROW 51003, N'Phòng học đã thay đổi hoặc đã bị xóa. Hãy tải lại.', 1;

        IF @SucChua < @SucChuaCu
        BEGIN
            DECLARE @MaLHP varchar(15), @NgayHoc date, @SiSoCan int;
            SELECT TOP (1)
                @MaLHP = l.MaLHP,
                @NgayHoc = l.NgayHoc,
                @SiSoCan = COALESCE(g.TongSiSo, hp.SiSoToiDa)
            FROM dbo.LICHGIANGDAY AS l WITH (HOLDLOCK)
            JOIN dbo.LOPHOCPHAN AS hp WITH (HOLDLOCK) ON hp.MaLHP = l.MaLHP
            OUTER APPLY (
                SELECT SUM(lcn.SiSo) AS TongSiSo
                FROM dbo.LHP_LCN AS gl WITH (HOLDLOCK)
                JOIN dbo.LOPCHUYENNGANH AS lcn WITH (HOLDLOCK) ON lcn.MaLCN = gl.MaLCN
                WHERE gl.MaLHP = hp.MaLHP
            ) AS g
            WHERE l.MaPhong = @MaPhong
              AND COALESCE(g.TongSiSo, hp.SiSoToiDa) > @SucChua
            ORDER BY l.NgayHoc, l.TietBatDau, l.MaLich;

            IF @MaLHP IS NOT NULL
            BEGIN
                DECLARE @Loi nvarchar(250) = N'Sức chứa mới nhỏ hơn sĩ số buổi học đã xếp ('
                    + @MaLHP + N', ngày ' + CONVERT(nvarchar(10), @NgayHoc, 103)
                    + N', cần tối thiểu ' + CAST(@SiSoCan AS nvarchar(10)) + N' chỗ).';
                THROW 51004, @Loi, 1;
            END
        END
        COMMIT;
    END TRY
    BEGIN CATCH
        IF XACT_STATE() <> 0 ROLLBACK;
        THROW;
    END CATCH
END;
GO

CREATE OR ALTER PROCEDURE dbo.sp_PhongHoc_Xoa
    @MaND varchar(10), @MaPhong varchar(10),
    @TenPhongCu nvarchar(100), @SucChuaCu int, @ToaCu nvarchar(60), @LoaiPhongCu nvarchar(60)
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;
    BEGIN TRY
        BEGIN TRANSACTION;
        IF NOT EXISTS (SELECT 1 FROM dbo.NGUOIDUNG WITH (HOLDLOCK) WHERE MaND = @MaND AND VaiTro = N'Admin' AND TrangThai = N'Hoạt động')
            THROW 51001, N'Tài khoản không có quyền quản lý phòng học.', 1;
        DELETE FROM dbo.PHONGHOC
        WHERE MaPhong = @MaPhong
          AND NOT EXISTS (
              SELECT TenPhong, SucChua, Toa, LoaiPhong
              EXCEPT
              SELECT @TenPhongCu, @SucChuaCu, @ToaCu, @LoaiPhongCu
          );
        IF @@ROWCOUNT = 0 THROW 51003, N'Phòng học đã thay đổi hoặc đã bị xóa. Hãy tải lại.', 1;
        COMMIT;
    END TRY
    BEGIN CATCH
        IF XACT_STATE() <> 0 ROLLBACK;
        THROW;
    END CATCH
END;
GO
