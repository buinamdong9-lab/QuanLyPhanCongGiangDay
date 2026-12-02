SET QUOTED_IDENTIFIER ON;
SET ANSI_NULLS ON;
GO
CREATE OR ALTER PROCEDURE dbo.sp_LopChuyenNganh_LayTrang
    @MaND varchar(10), @TuTim nvarchar(100), @LocBoMon varchar(20) = NULL, @Trang bigint, @CoTrang int
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;
    BEGIN TRY
        BEGIN TRANSACTION;
        IF NOT EXISTS (SELECT 1 FROM dbo.NGUOIDUNG WITH (HOLDLOCK) WHERE MaND = @MaND AND VaiTro = N'Admin' AND TrangThai = N'Hoạt động')
            THROW 51001, N'Tài khoản không có quyền quản lý lớp chuyên ngành.', 1;
        IF @Trang < 1 OR @CoTrang NOT IN (20, 50, 100)
            THROW 51002, N'Tham số trang không hợp lệ.', 1;
        DECLARE @Tong bigint, @TrangCuoi bigint;
        SELECT @Tong = COUNT_BIG(*) FROM dbo.LOPCHUYENNGANH AS l
        WHERE (@LocBoMon IS NULL OR l.MaBM = @LocBoMon)
          AND (@TuTim = N'' OR CHARINDEX(@TuTim, l.MaLCN) > 0 OR CHARINDEX(@TuTim, l.TenLCN) > 0 OR CHARINDEX(@TuTim, l.KhoaHoc) > 0);
        SET @TrangCuoi = CASE WHEN @Tong = 0 THEN 1 ELSE (@Tong - 1) / @CoTrang + 1 END;
        IF @Trang > @TrangCuoi SET @Trang = @TrangCuoi;
        SELECT @Tong AS Tong, @Trang AS Trang;
        SELECT l.MaLCN, l.TenLCN, l.KhoaHoc, l.SiSo, l.MaBM, b.TenBM
        FROM dbo.LOPCHUYENNGANH AS l JOIN dbo.BOMON AS b ON b.MaBM = l.MaBM
        WHERE (@LocBoMon IS NULL OR l.MaBM = @LocBoMon)
          AND (@TuTim = N'' OR CHARINDEX(@TuTim, l.MaLCN) > 0 OR CHARINDEX(@TuTim, l.TenLCN) > 0 OR CHARINDEX(@TuTim, l.KhoaHoc) > 0)
        ORDER BY l.MaLCN OFFSET ((@Trang - 1) * @CoTrang) ROWS FETCH NEXT @CoTrang ROWS ONLY;
        COMMIT;
    END TRY
    BEGIN CATCH
        IF XACT_STATE() <> 0 ROLLBACK;
        THROW;
    END CATCH
END;
GO

CREATE OR ALTER PROCEDURE dbo.sp_LopChuyenNganh_LayTheoMa
    @MaND varchar(10), @MaLCN varchar(15)
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;
    BEGIN TRY
        BEGIN TRANSACTION;
        IF NOT EXISTS (SELECT 1 FROM dbo.NGUOIDUNG WITH (HOLDLOCK) WHERE MaND = @MaND AND VaiTro = N'Admin' AND TrangThai = N'Hoạt động')
            THROW 51001, N'Tài khoản không có quyền quản lý lớp chuyên ngành.', 1;
        SELECT l.MaLCN, l.TenLCN, l.KhoaHoc, l.SiSo, l.MaBM, b.TenBM
        FROM dbo.LOPCHUYENNGANH AS l JOIN dbo.BOMON AS b ON b.MaBM = l.MaBM
        WHERE l.MaLCN = @MaLCN;
        COMMIT;
    END TRY
    BEGIN CATCH
        IF XACT_STATE() <> 0 ROLLBACK;
        THROW;
    END CATCH
END;
GO

CREATE OR ALTER PROCEDURE dbo.sp_LopChuyenNganh_Them
    @MaND varchar(10), @MaLCN varchar(15), @TenLCN nvarchar(200), @KhoaHoc varchar(10), @SiSo int, @MaBM varchar(20)
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;
    BEGIN TRY
        BEGIN TRANSACTION;
        IF NOT EXISTS (SELECT 1 FROM dbo.NGUOIDUNG WITH (HOLDLOCK) WHERE MaND = @MaND AND VaiTro = N'Admin' AND TrangThai = N'Hoạt động')
            THROW 51001, N'Tài khoản không có quyền quản lý lớp chuyên ngành.', 1;
        INSERT dbo.LOPCHUYENNGANH (MaLCN, TenLCN, KhoaHoc, SiSo, MaBM)
        VALUES (@MaLCN, @TenLCN, @KhoaHoc, @SiSo, @MaBM);
        COMMIT;
    END TRY
    BEGIN CATCH
        IF XACT_STATE() <> 0 ROLLBACK;
        THROW;
    END CATCH
END;
GO

CREATE OR ALTER PROCEDURE dbo.sp_LopChuyenNganh_Sua
    @MaND varchar(10), @MaLCN varchar(15),
    @TenLCN nvarchar(200), @KhoaHoc varchar(10), @SiSo int, @MaBM varchar(20),
    @TenLCNCu nvarchar(200), @KhoaHocCu varchar(10), @SiSoCu int, @MaBMCu varchar(20)
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;
    BEGIN TRY
        BEGIN TRANSACTION;
        IF NOT EXISTS (SELECT 1 FROM dbo.NGUOIDUNG WITH (HOLDLOCK) WHERE MaND = @MaND AND VaiTro = N'Admin' AND TrangThai = N'Hoạt động')
            THROW 51001, N'Tài khoản không có quyền quản lý lớp chuyên ngành.', 1;
        UPDATE dbo.LOPCHUYENNGANH
        SET TenLCN = @TenLCN, KhoaHoc = @KhoaHoc, SiSo = @SiSo, MaBM = @MaBM
        WHERE MaLCN = @MaLCN
          AND NOT EXISTS (
              SELECT TenLCN, KhoaHoc, SiSo, MaBM
              EXCEPT
              SELECT @TenLCNCu, @KhoaHocCu, @SiSoCu, @MaBMCu
          );
        IF @@ROWCOUNT = 0 THROW 51003, N'Lớp chuyên ngành đã thay đổi hoặc đã bị xóa. Hãy tải lại.', 1;

        IF @SiSo > @SiSoCu
        BEGIN
            DECLARE @MaLHP varchar(15), @TongGhep int, @ToiDa int;
            SELECT TOP (1)
                @MaLHP = hp.MaLHP,
                @TongGhep = g.TongSiSo,
                @ToiDa = hp.SiSoToiDa
            FROM dbo.LHP_LCN AS gl WITH (HOLDLOCK)
            JOIN dbo.LOPHOCPHAN AS hp WITH (HOLDLOCK) ON hp.MaLHP = gl.MaLHP
            CROSS APPLY (
                SELECT SUM(l2.SiSo) AS TongSiSo
                FROM dbo.LHP_LCN AS g2 WITH (HOLDLOCK)
                JOIN dbo.LOPCHUYENNGANH AS l2 WITH (HOLDLOCK) ON l2.MaLCN = g2.MaLCN
                WHERE g2.MaLHP = hp.MaLHP
            ) AS g
            WHERE gl.MaLCN = @MaLCN AND g.TongSiSo > hp.SiSoToiDa
            ORDER BY hp.MaLHP;

            IF @MaLHP IS NOT NULL
            BEGIN
                DECLARE @LoiSiSo nvarchar(250) = N'Tổng sĩ số ghép của lớp học phần '
                    + @MaLHP + N' (' + CAST(@TongGhep AS nvarchar(10))
                    + N') vượt sĩ số tối đa (' + CAST(@ToiDa AS nvarchar(10)) + N').';
                THROW 51004, @LoiSiSo, 1;
            END

            DECLARE @MaPhong varchar(10), @NgayHoc date, @SucChua int;
            SELECT TOP (1)
                @MaLHP = hp.MaLHP,
                @MaPhong = p.MaPhong,
                @NgayHoc = l.NgayHoc,
                @TongGhep = g.TongSiSo,
                @SucChua = p.SucChua
            FROM dbo.LHP_LCN AS gl WITH (HOLDLOCK)
            JOIN dbo.LOPHOCPHAN AS hp WITH (HOLDLOCK) ON hp.MaLHP = gl.MaLHP
            JOIN dbo.LICHGIANGDAY AS l WITH (HOLDLOCK) ON l.MaLHP = hp.MaLHP
            JOIN dbo.PHONGHOC AS p WITH (HOLDLOCK) ON p.MaPhong = l.MaPhong
            CROSS APPLY (
                SELECT SUM(l2.SiSo) AS TongSiSo
                FROM dbo.LHP_LCN AS g2 WITH (HOLDLOCK)
                JOIN dbo.LOPCHUYENNGANH AS l2 WITH (HOLDLOCK) ON l2.MaLCN = g2.MaLCN
                WHERE g2.MaLHP = hp.MaLHP
            ) AS g
            WHERE gl.MaLCN = @MaLCN AND g.TongSiSo > p.SucChua
            ORDER BY l.NgayHoc, l.TietBatDau, l.MaLich;

            IF @MaLHP IS NOT NULL
            BEGIN
                DECLARE @LoiPhong nvarchar(250) = N'Tổng sĩ số ghép mới (' + CAST(@TongGhep AS nvarchar(10))
                    + N') vượt sức chứa phòng ' + @MaPhong + N' (' + CAST(@SucChua AS nvarchar(10))
                    + N' chỗ, buổi ' + @MaLHP + N' ngày ' + CONVERT(nvarchar(10), @NgayHoc, 103) + N').';
                THROW 51005, @LoiPhong, 1;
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

CREATE OR ALTER PROCEDURE dbo.sp_LopChuyenNganh_Xoa
    @MaND varchar(10), @MaLCN varchar(15),
    @TenLCNCu nvarchar(200), @KhoaHocCu varchar(10), @SiSoCu int, @MaBMCu varchar(20)
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;
    BEGIN TRY
        BEGIN TRANSACTION;
        IF NOT EXISTS (SELECT 1 FROM dbo.NGUOIDUNG WITH (HOLDLOCK) WHERE MaND = @MaND AND VaiTro = N'Admin' AND TrangThai = N'Hoạt động')
            THROW 51001, N'Tài khoản không có quyền quản lý lớp chuyên ngành.', 1;
        DELETE FROM dbo.LOPCHUYENNGANH
        WHERE MaLCN = @MaLCN
          AND NOT EXISTS (
              SELECT TenLCN, KhoaHoc, SiSo, MaBM
              EXCEPT
              SELECT @TenLCNCu, @KhoaHocCu, @SiSoCu, @MaBMCu
          );
        IF @@ROWCOUNT = 0 THROW 51003, N'Lớp chuyên ngành đã thay đổi hoặc đã bị xóa. Hãy tải lại.', 1;
        COMMIT;
    END TRY
    BEGIN CATCH
        IF XACT_STATE() <> 0 ROLLBACK;
        THROW;
    END CATCH
END;
GO
