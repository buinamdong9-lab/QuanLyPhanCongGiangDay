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
        DECLARE @VaiTroND nvarchar(30), @MaKhoaND varchar(10);
        SELECT @VaiTroND = nd.VaiTro, @MaKhoaND = bmND.MaKhoa
        FROM dbo.NGUOIDUNG AS nd WITH (HOLDLOCK)
        LEFT JOIN dbo.GIAOVIEN AS gvND ON gvND.MaGV = nd.MaGV
        LEFT JOIN dbo.BOMON AS bmND ON bmND.MaBM = gvND.MaBM
        WHERE nd.MaND = @MaND AND nd.VaiTro IN (N'Admin', N'Trưởng khoa') AND nd.TrangThai = N'Hoạt động';
        IF @VaiTroND IS NULL
            THROW 51001, N'Tài khoản không có quyền lập lịch giảng dạy.', 1;
        IF @VaiTroND = N'Trưởng khoa' AND @MaKhoaND IS NULL
            THROW 51001, N'Tài khoản Trưởng khoa chưa được gán vào khoa hợp lệ.', 1;
        SELECT MaHK, TenHK + N' (' + NamHoc + N')' AS TenHienThi, NgayBatDau, NgayKetThuc
        FROM dbo.HOCKY ORDER BY NgayBatDau DESC, MaHK;

        ;WITH Ghep AS (
            SELECT gl.MaLHP, COUNT(*) AS SoLop, SUM(lcn.SiSo) AS TongSiSo
            FROM dbo.LHP_LCN AS gl
            JOIN dbo.LOPCHUYENNGANH AS lcn ON lcn.MaLCN = gl.MaLCN
            GROUP BY gl.MaLHP
        ), PcDuyet AS (
            SELECT pc.MaLHP,
                   STRING_AGG(CAST(gv.HoTen + N' (' + pc.VaiTro + N')' AS nvarchar(max)), N', ') AS GiaoVienPhanCong
            FROM dbo.PHANCONGGIANGDAY AS pc
            JOIN dbo.GIAOVIEN AS gv ON gv.MaGV = pc.MaGV
            WHERE pc.TrangThai = N'Đã duyệt'
            GROUP BY pc.MaLHP
        )
        SELECT hp.MaLHP, hp.TenLop, hp.MaMH, mh.TenMH, hp.MaHK, hk.NgayBatDau, hk.NgayKetThuc, hp.TrangThai,
               CASE WHEN ISNULL(g.SoLop, 0) > 0 THEN ISNULL(g.TongSiSo, 0) ELSE hp.SiSoToiDa END AS SiSoApDung,
               ISNULL(p.GiaoVienPhanCong, N'') AS GiaoVienPhanCong
        FROM dbo.LOPHOCPHAN AS hp
        JOIN dbo.MONHOC AS mh ON mh.MaMH = hp.MaMH
        JOIN dbo.BOMON AS bm ON bm.MaBM = mh.MaBM
        JOIN dbo.HOCKY AS hk ON hk.MaHK = hp.MaHK
        LEFT JOIN Ghep AS g ON g.MaLHP = hp.MaLHP
        LEFT JOIN PcDuyet AS p ON p.MaLHP = hp.MaLHP
        WHERE @VaiTroND = N'Admin' OR bm.MaKhoa = @MaKhoaND
        ORDER BY hk.NgayBatDau DESC, hp.MaLHP OPTION (RECOMPILE, MAXDOP 1, MAX_GRANT_PERCENT = 1);
        SELECT MaPhong, TenPhong, SucChua, ISNULL(Toa, N'') AS Toa
        FROM dbo.PHONGHOC ORDER BY MaPhong;
        SELECT pc.MaPC, pc.MaLHP, pc.MaGV, gv.HoTen + N' (' + pc.VaiTro + N' · ' + gv.TrangThai + N')' AS HienThi
        FROM dbo.PHANCONGGIANGDAY AS pc
        JOIN dbo.GIAOVIEN AS gv ON gv.MaGV = pc.MaGV
        JOIN dbo.LOPHOCPHAN AS hp ON hp.MaLHP = pc.MaLHP
        JOIN dbo.MONHOC AS mh ON mh.MaMH = hp.MaMH
        JOIN dbo.BOMON AS bm ON bm.MaBM = mh.MaBM
        WHERE pc.TrangThai = N'Đã duyệt'
          AND (@VaiTroND = N'Admin' OR bm.MaKhoa = @MaKhoaND)
        ORDER BY pc.MaLHP, CASE WHEN pc.VaiTro = N'Giảng chính' THEN 0 ELSE 1 END, pc.MaGV OPTION (RECOMPILE, MAXDOP 1, MAX_GRANT_PERCENT = 1);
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
        DECLARE @VaiTroND nvarchar(30), @MaKhoaND varchar(10);
        SELECT @VaiTroND = nd.VaiTro, @MaKhoaND = bmND.MaKhoa
        FROM dbo.NGUOIDUNG AS nd WITH (HOLDLOCK)
        LEFT JOIN dbo.GIAOVIEN AS gvND ON gvND.MaGV = nd.MaGV
        LEFT JOIN dbo.BOMON AS bmND ON bmND.MaBM = gvND.MaBM
        WHERE nd.MaND = @MaND AND nd.VaiTro IN (N'Admin', N'Trưởng khoa') AND nd.TrangThai = N'Hoạt động';
        IF @VaiTroND IS NULL
            THROW 51001, N'Tài khoản không có quyền lập lịch giảng dạy.', 1;
        IF @VaiTroND = N'Trưởng khoa' AND @MaKhoaND IS NULL
            THROW 51001, N'Tài khoản Trưởng khoa chưa được gán vào khoa hợp lệ.', 1;
        IF @Trang < 1 OR @CoTrang NOT IN (20, 50, 100)
            THROW 51002, N'Tham số trang không hợp lệ.', 1;
        DECLARE @Tong bigint, @TrangCuoi bigint;
        SELECT @Tong = COUNT_BIG(*)
        FROM dbo.LICHGIANGDAY AS l
        JOIN dbo.LOPHOCPHAN AS hp ON hp.MaLHP = l.MaLHP
        JOIN dbo.MONHOC AS mh ON mh.MaMH = hp.MaMH
        JOIN dbo.BOMON AS bm ON bm.MaBM = mh.MaBM
        JOIN dbo.PHONGHOC AS p ON p.MaPhong = l.MaPhong
        WHERE (@VaiTroND = N'Admin' OR bm.MaKhoa = @MaKhoaND)
          AND (@LocHK IS NULL OR hp.MaHK = @LocHK)
          AND (@LocPhong IS NULL OR l.MaPhong = @LocPhong)
          AND (@LocTrangThai IS NULL OR l.TrangThai = @LocTrangThai)
          AND (@TuNgay IS NULL OR l.NgayHoc >= @TuNgay)
          AND (@DenNgay IS NULL OR l.NgayHoc <= @DenNgay)
          AND (@TuTim = N'' OR CHARINDEX(@TuTim, l.MaLHP) > 0 OR CHARINDEX(@TuTim, hp.TenLop) > 0
               OR CHARINDEX(@TuTim, mh.TenMH) > 0 OR CHARINDEX(@TuTim, l.MaPhong) > 0 OR CHARINDEX(@TuTim, p.TenPhong) > 0) OPTION (RECOMPILE, MAXDOP 1, MAX_GRANT_PERCENT = 1);
        SET @TrangCuoi = CASE WHEN @Tong = 0 THEN 1 ELSE (@Tong - 1) / @CoTrang + 1 END;
        IF @Trang > @TrangCuoi SET @Trang = @TrangCuoi;
        SELECT @Tong AS Tong, @Trang AS Trang;

        ;WITH TrangKhoa AS (
            SELECT l.MaLich, ROW_NUMBER() OVER (ORDER BY l.NgayHoc DESC, l.TietBatDau ASC, l.MaLich ASC) AS ThuTu
            FROM dbo.LICHGIANGDAY AS l
            JOIN dbo.LOPHOCPHAN AS hp ON hp.MaLHP = l.MaLHP
            JOIN dbo.MONHOC AS mh ON mh.MaMH = hp.MaMH
            JOIN dbo.BOMON AS bm ON bm.MaBM = mh.MaBM
            JOIN dbo.PHONGHOC AS p ON p.MaPhong = l.MaPhong
            WHERE (@VaiTroND = N'Admin' OR bm.MaKhoa = @MaKhoaND)
              AND (@LocHK IS NULL OR hp.MaHK = @LocHK)
              AND (@LocPhong IS NULL OR l.MaPhong = @LocPhong)
              AND (@LocTrangThai IS NULL OR l.TrangThai = @LocTrangThai)
              AND (@TuNgay IS NULL OR l.NgayHoc >= @TuNgay)
              AND (@DenNgay IS NULL OR l.NgayHoc <= @DenNgay)
              AND (@TuTim = N'' OR CHARINDEX(@TuTim, l.MaLHP) > 0 OR CHARINDEX(@TuTim, hp.TenLop) > 0
                   OR CHARINDEX(@TuTim, mh.TenMH) > 0 OR CHARINDEX(@TuTim, l.MaPhong) > 0 OR CHARINDEX(@TuTim, p.TenPhong) > 0)
            ORDER BY l.NgayHoc DESC, l.TietBatDau ASC, l.MaLich ASC
            OFFSET ((@Trang - 1) * @CoTrang) ROWS FETCH NEXT @CoTrang ROWS ONLY
        )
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
        FROM TrangKhoa AS tk
        JOIN dbo.LICHGIANGDAY AS l ON l.MaLich = tk.MaLich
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
        ORDER BY tk.ThuTu OPTION (RECOMPILE, MAXDOP 1, MAX_GRANT_PERCENT = 1);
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
        DECLARE @VaiTroND nvarchar(30), @MaKhoaND varchar(10);
        SELECT @VaiTroND = nd.VaiTro, @MaKhoaND = bmND.MaKhoa
        FROM dbo.NGUOIDUNG AS nd WITH (HOLDLOCK)
        LEFT JOIN dbo.GIAOVIEN AS gvND ON gvND.MaGV = nd.MaGV
        LEFT JOIN dbo.BOMON AS bmND ON bmND.MaBM = gvND.MaBM
        WHERE nd.MaND = @MaND AND nd.VaiTro IN (N'Admin', N'Trưởng khoa') AND nd.TrangThai = N'Hoạt động';
        IF @VaiTroND IS NULL
            THROW 51001, N'Tài khoản không có quyền lập lịch giảng dạy.', 1;
        IF @VaiTroND = N'Trưởng khoa' AND @MaKhoaND IS NULL
            THROW 51001, N'Tài khoản Trưởng khoa chưa được gán vào khoa hợp lệ.', 1;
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
        JOIN dbo.BOMON AS bm ON bm.MaBM = mh.MaBM
        JOIN dbo.HOCKY AS hk ON hk.MaHK = hp.MaHK
        JOIN dbo.PHONGHOC AS p ON p.MaPhong = l.MaPhong
        LEFT JOIN dbo.PHANCONGGIANGDAY AS pcB ON pcB.MaPC = l.MaPC
        LEFT JOIN dbo.GIAOVIEN AS gvB ON gvB.MaGV = pcB.MaGV
        OUTER APPLY (
            SELECT COUNT(*) AS SoLop, SUM(lcn.SiSo) AS TongSiSo
            FROM dbo.LHP_LCN AS gl JOIN dbo.LOPCHUYENNGANH AS lcn ON lcn.MaLCN = gl.MaLCN
            WHERE gl.MaLHP = l.MaLHP
        ) AS g
        WHERE l.MaLich = @MaLich AND (@VaiTroND = N'Admin' OR bm.MaKhoa = @MaKhoaND);
        COMMIT;
    END TRY
    BEGIN CATCH
        IF XACT_STATE() <> 0 ROLLBACK;
        THROW;
    END CATCH
END;
GO
