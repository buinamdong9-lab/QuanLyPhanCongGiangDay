SET QUOTED_IDENTIFIER ON;
SET ANSI_NULLS ON;
GO
CREATE OR ALTER PROCEDURE dbo.sp_Lich_ChonDuLieu
    @MaND varchar(10)
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;
    BEGIN TRY
        BEGIN TRANSACTION;
        IF NOT EXISTS (SELECT 1 FROM dbo.NGUOIDUNG WITH (HOLDLOCK) WHERE MaND = @MaND AND VaiTro = N'Admin' AND TrangThai = N'Hoạt động')
            THROW 51001, N'Tài khoản không có quyền lập lịch giảng dạy.', 1;
        SELECT MaHK, TenHK + N' (' + NamHoc + N')' AS TenHienThi, NgayBatDau, NgayKetThuc
        FROM dbo.HOCKY ORDER BY NgayBatDau DESC, MaHK;
        SELECT hp.MaLHP, hp.TenLop, hp.MaMH, mh.TenMH, hp.MaHK, hk.NgayBatDau, hk.NgayKetThuc, hp.TrangThai,
               CASE WHEN ISNULL(g.SoLop, 0) > 0 THEN ISNULL(g.TongSiSo, 0) ELSE hp.SiSoToiDa END AS SiSoApDung,
               ISNULL((SELECT STRING_AGG(CAST(gv.HoTen + N' (' + pc.VaiTro + N')' AS nvarchar(max)), N', ')
                       FROM dbo.PHANCONGGIANGDAY AS pc JOIN dbo.GIAOVIEN AS gv ON gv.MaGV = pc.MaGV
                       WHERE pc.MaLHP = hp.MaLHP AND pc.TrangThai = N'Đã duyệt'), N'') AS GiaoVienPhanCong
        FROM dbo.LOPHOCPHAN AS hp
        JOIN dbo.MONHOC AS mh ON mh.MaMH = hp.MaMH
        JOIN dbo.HOCKY AS hk ON hk.MaHK = hp.MaHK
        OUTER APPLY (
            SELECT COUNT(*) AS SoLop, SUM(lcn.SiSo) AS TongSiSo
            FROM dbo.LHP_LCN AS gl JOIN dbo.LOPCHUYENNGANH AS lcn ON lcn.MaLCN = gl.MaLCN
            WHERE gl.MaLHP = hp.MaLHP
        ) AS g
        ORDER BY hk.NgayBatDau DESC, hp.MaLHP;
        SELECT MaPhong, TenPhong, SucChua, ISNULL(Toa, N'') AS Toa
        FROM dbo.PHONGHOC ORDER BY MaPhong;
        SELECT pc.MaPC, pc.MaLHP, pc.MaGV, gv.HoTen + N' (' + pc.VaiTro + N' · ' + gv.TrangThai + N')' AS HienThi
        FROM dbo.PHANCONGGIANGDAY AS pc
        JOIN dbo.GIAOVIEN AS gv ON gv.MaGV = pc.MaGV
        WHERE pc.TrangThai = N'Đã duyệt'
        ORDER BY pc.MaLHP, CASE WHEN pc.VaiTro = N'Giảng chính' THEN 0 ELSE 1 END, pc.MaGV;
        COMMIT;
    END TRY
    BEGIN CATCH
        IF XACT_STATE() <> 0 ROLLBACK;
        THROW;
    END CATCH
END;
GO

CREATE OR ALTER PROCEDURE dbo.sp_Lich_LayTrang
    @MaND varchar(10), @TuTim nvarchar(100), @LocHK varchar(10) = NULL,
    @LocPhong varchar(10) = NULL, @LocTrangThai nvarchar(50) = NULL,
    @TuNgay date = NULL, @DenNgay date = NULL, @Trang bigint, @CoTrang int
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;
    BEGIN TRY
        BEGIN TRANSACTION;
        IF NOT EXISTS (SELECT 1 FROM dbo.NGUOIDUNG WITH (HOLDLOCK) WHERE MaND = @MaND AND VaiTro = N'Admin' AND TrangThai = N'Hoạt động')
            THROW 51001, N'Tài khoản không có quyền lập lịch giảng dạy.', 1;
        IF @Trang < 1 OR @CoTrang NOT IN (20, 50, 100)
            THROW 51002, N'Tham số trang không hợp lệ.', 1;
        DECLARE @Tong bigint, @TrangCuoi bigint;
        SELECT @Tong = COUNT_BIG(*)
        FROM dbo.LICHGIANGDAY AS l
        JOIN dbo.LOPHOCPHAN AS hp ON hp.MaLHP = l.MaLHP
        JOIN dbo.MONHOC AS mh ON mh.MaMH = hp.MaMH
        JOIN dbo.PHONGHOC AS p ON p.MaPhong = l.MaPhong
        WHERE (@LocHK IS NULL OR hp.MaHK = @LocHK)
          AND (@LocPhong IS NULL OR l.MaPhong = @LocPhong)
          AND (@LocTrangThai IS NULL OR l.TrangThai = @LocTrangThai)
          AND (@TuNgay IS NULL OR l.NgayHoc >= @TuNgay)
          AND (@DenNgay IS NULL OR l.NgayHoc <= @DenNgay)
          AND (@TuTim = N'' OR CHARINDEX(@TuTim, l.MaLHP) > 0 OR CHARINDEX(@TuTim, hp.TenLop) > 0
               OR CHARINDEX(@TuTim, mh.TenMH) > 0 OR CHARINDEX(@TuTim, l.MaPhong) > 0 OR CHARINDEX(@TuTim, p.TenPhong) > 0);
        SET @TrangCuoi = CASE WHEN @Tong = 0 THEN 1 ELSE (@Tong - 1) / @CoTrang + 1 END;
        IF @Trang > @TrangCuoi SET @Trang = @TrangCuoi;
        SELECT @Tong AS Tong, @Trang AS Trang;
        SELECT l.MaLich, l.MaLHP, hp.TenLop, mh.TenMH, hp.MaHK, hk.TenHK + N' (' + hk.NamHoc + N')' AS TenHK,
               l.MaPhong, p.TenPhong, p.SucChua, l.NgayHoc, l.TietBatDau, l.TietKetThuc,
               ISNULL(l.SoTiet, l.TietKetThuc - l.TietBatDau + 1) AS SoTiet,
               ISNULL(l.Thu, CASE DATEPART(weekday, l.NgayHoc) WHEN 1 THEN 8 ELSE DATEPART(weekday, l.NgayHoc) END) AS Thu,
               l.TrangThai,
               CASE WHEN ISNULL(g.SoLop, 0) > 0 THEN ISNULL(g.TongSiSo, 0) ELSE hp.SiSoToiDa END AS SiSoApDung,
               CASE WHEN l.MaPC IS NOT NULL
                    THEN ISNULL(gvB.HoTen + N' (' + pcB.VaiTro + N')', N'')
                    ELSE ISNULL((SELECT STRING_AGG(CAST(gv.HoTen + N' (' + pc.VaiTro + N')' AS nvarchar(max)), N', ')
                                 FROM dbo.PHANCONGGIANGDAY AS pc JOIN dbo.GIAOVIEN AS gv ON gv.MaGV = pc.MaGV
                                 WHERE pc.MaLHP = l.MaLHP AND pc.TrangThai = N'Đã duyệt'), N'') END AS GiaoVienPhanCong,
               l.MaPC
        FROM dbo.LICHGIANGDAY AS l
        JOIN dbo.LOPHOCPHAN AS hp ON hp.MaLHP = l.MaLHP
        JOIN dbo.MONHOC AS mh ON mh.MaMH = hp.MaMH
        JOIN dbo.HOCKY AS hk ON hk.MaHK = hp.MaHK
        JOIN dbo.PHONGHOC AS p ON p.MaPhong = l.MaPhong
        LEFT JOIN dbo.PHANCONGGIANGDAY AS pcB ON pcB.MaPC = l.MaPC
        LEFT JOIN dbo.GIAOVIEN AS gvB ON gvB.MaGV = pcB.MaGV
        OUTER APPLY (
            SELECT COUNT(*) AS SoLop, SUM(lcn.SiSo) AS TongSiSo
            FROM dbo.LHP_LCN AS gl JOIN dbo.LOPCHUYENNGANH AS lcn ON lcn.MaLCN = gl.MaLCN
            WHERE gl.MaLHP = l.MaLHP
        ) AS g
        WHERE (@LocHK IS NULL OR hp.MaHK = @LocHK)
          AND (@LocPhong IS NULL OR l.MaPhong = @LocPhong)
          AND (@LocTrangThai IS NULL OR l.TrangThai = @LocTrangThai)
          AND (@TuNgay IS NULL OR l.NgayHoc >= @TuNgay)
          AND (@DenNgay IS NULL OR l.NgayHoc <= @DenNgay)
          AND (@TuTim = N'' OR CHARINDEX(@TuTim, l.MaLHP) > 0 OR CHARINDEX(@TuTim, hp.TenLop) > 0
               OR CHARINDEX(@TuTim, mh.TenMH) > 0 OR CHARINDEX(@TuTim, l.MaPhong) > 0 OR CHARINDEX(@TuTim, p.TenPhong) > 0)
        ORDER BY l.NgayHoc DESC, l.TietBatDau, l.MaLich
        OFFSET ((@Trang - 1) * @CoTrang) ROWS FETCH NEXT @CoTrang ROWS ONLY;
        COMMIT;
    END TRY
    BEGIN CATCH
        IF XACT_STATE() <> 0 ROLLBACK;
        THROW;
    END CATCH
END;
GO

CREATE OR ALTER PROCEDURE dbo.sp_Lich_LayTheoMa
    @MaND varchar(10), @MaLich int
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;
    BEGIN TRY
        BEGIN TRANSACTION;
        IF NOT EXISTS (SELECT 1 FROM dbo.NGUOIDUNG WITH (HOLDLOCK) WHERE MaND = @MaND AND VaiTro = N'Admin' AND TrangThai = N'Hoạt động')
            THROW 51001, N'Tài khoản không có quyền lập lịch giảng dạy.', 1;
        SELECT l.MaLich, l.MaLHP, hp.TenLop, mh.TenMH, hp.MaHK, hk.TenHK + N' (' + hk.NamHoc + N')' AS TenHK,
               l.MaPhong, p.TenPhong, p.SucChua, l.NgayHoc, l.TietBatDau, l.TietKetThuc,
               ISNULL(l.SoTiet, l.TietKetThuc - l.TietBatDau + 1) AS SoTiet,
               ISNULL(l.Thu, CASE DATEPART(weekday, l.NgayHoc) WHEN 1 THEN 8 ELSE DATEPART(weekday, l.NgayHoc) END) AS Thu,
               l.TrangThai,
               CASE WHEN ISNULL(g.SoLop, 0) > 0 THEN ISNULL(g.TongSiSo, 0) ELSE hp.SiSoToiDa END AS SiSoApDung,
               CASE WHEN l.MaPC IS NOT NULL
                    THEN ISNULL(gvB.HoTen + N' (' + pcB.VaiTro + N')', N'')
                    ELSE ISNULL((SELECT STRING_AGG(CAST(gv.HoTen + N' (' + pc.VaiTro + N')' AS nvarchar(max)), N', ')
                                 FROM dbo.PHANCONGGIANGDAY AS pc JOIN dbo.GIAOVIEN AS gv ON gv.MaGV = pc.MaGV
                                 WHERE pc.MaLHP = l.MaLHP AND pc.TrangThai = N'Đã duyệt'), N'') END AS GiaoVienPhanCong,
               l.MaPC
        FROM dbo.LICHGIANGDAY AS l
        JOIN dbo.LOPHOCPHAN AS hp ON hp.MaLHP = l.MaLHP
        JOIN dbo.MONHOC AS mh ON mh.MaMH = hp.MaMH
        JOIN dbo.HOCKY AS hk ON hk.MaHK = hp.MaHK
        JOIN dbo.PHONGHOC AS p ON p.MaPhong = l.MaPhong
        LEFT JOIN dbo.PHANCONGGIANGDAY AS pcB ON pcB.MaPC = l.MaPC
        LEFT JOIN dbo.GIAOVIEN AS gvB ON gvB.MaGV = pcB.MaGV
        OUTER APPLY (
            SELECT COUNT(*) AS SoLop, SUM(lcn.SiSo) AS TongSiSo
            FROM dbo.LHP_LCN AS gl JOIN dbo.LOPCHUYENNGANH AS lcn ON lcn.MaLCN = gl.MaLCN
            WHERE gl.MaLHP = l.MaLHP
        ) AS g
        WHERE l.MaLich = @MaLich;
        COMMIT;
    END TRY
    BEGIN CATCH
        IF XACT_STATE() <> 0 ROLLBACK;
        THROW;
    END CATCH
END;
GO
