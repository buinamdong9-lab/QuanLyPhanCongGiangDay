SET QUOTED_IDENTIFIER ON;
SET ANSI_NULLS ON;
GO
CREATE OR ALTER PROCEDURE dbo.sp_ThoiKhoaBieu_ChonDuLieu
    @MaND varchar(10)
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;
    BEGIN TRY
        BEGIN TRANSACTION;
        DECLARE @VaiTro nvarchar(30), @MaGV varchar(10), @MaKhoa varchar(10), @MaBM varchar(20);
        SELECT @VaiTro = nd.VaiTro, @MaGV = nd.MaGV, @MaKhoa = bm.MaKhoa, @MaBM = gv.MaBM
        FROM dbo.NGUOIDUNG AS nd WITH (HOLDLOCK)
        LEFT JOIN dbo.GIAOVIEN AS gv ON gv.MaGV = nd.MaGV
        LEFT JOIN dbo.BOMON AS bm ON bm.MaBM = gv.MaBM
        WHERE nd.MaND = @MaND AND nd.TrangThai = N'Hoạt động'
          AND nd.VaiTro IN (N'Admin', N'Trưởng khoa', N'Chủ nhiệm bộ môn', N'Giảng viên');
        IF @VaiTro IS NULL
            THROW 51001, N'Tài khoản không hợp lệ hoặc không còn quyền truy cập thời khóa biểu.', 1;

        SELECT @MaGV AS MaGvNguoiDung;
        SELECT MaHK, TenHK + N' (' + NamHoc + N')' AS TenHienThi, NgayBatDau, NgayKetThuc
        FROM dbo.HOCKY ORDER BY NgayBatDau DESC, MaHK OPTION (MAXDOP 1, MAX_GRANT_PERCENT = 1, RECOMPILE);

        SELECT gv.MaGV, gv.HoTen + N' (' + gv.MaGV + N')' AS HienThi
        FROM dbo.GIAOVIEN AS gv
        JOIN dbo.BOMON AS bm ON bm.MaBM = gv.MaBM
        WHERE @VaiTro = N'Admin'
           OR (@VaiTro = N'Trưởng khoa' AND @MaKhoa IS NOT NULL AND bm.MaKhoa = @MaKhoa)
           OR (@VaiTro = N'Chủ nhiệm bộ môn' AND @MaBM IS NOT NULL AND gv.MaBM = @MaBM)
           OR (@VaiTro = N'Giảng viên' AND @MaGV IS NOT NULL AND gv.MaGV = @MaGV)
        ORDER BY gv.HoTen, gv.MaGV OPTION (MAXDOP 1, MAX_GRANT_PERCENT = 1, RECOMPILE);

        SELECT MaPhong, MaPhong + N' · ' + TenPhong AS HienThi
        FROM dbo.PHONGHOC ORDER BY MaPhong OPTION (MAXDOP 1, MAX_GRANT_PERCENT = 1, RECOMPILE);

        SELECT hp.MaLHP, hp.MaLHP + N' · ' + hp.TenLop AS HienThi
        FROM dbo.LOPHOCPHAN AS hp
        JOIN dbo.MONHOC AS mh ON mh.MaMH = hp.MaMH
        JOIN dbo.BOMON AS bm ON bm.MaBM = mh.MaBM
        JOIN dbo.HOCKY AS hk ON hk.MaHK = hp.MaHK
        WHERE @VaiTro = N'Admin'
           OR (@VaiTro = N'Trưởng khoa' AND @MaKhoa IS NOT NULL AND bm.MaKhoa = @MaKhoa)
           OR (@VaiTro = N'Chủ nhiệm bộ môn' AND @MaBM IS NOT NULL AND mh.MaBM = @MaBM)
           OR (@VaiTro = N'Giảng viên' AND @MaGV IS NOT NULL AND EXISTS (
               SELECT 1 FROM dbo.PHANCONGGIANGDAY AS pc
               WHERE pc.MaLHP = hp.MaLHP AND pc.MaGV = @MaGV AND pc.TrangThai = N'Đã duyệt'))
        ORDER BY hk.NgayBatDau DESC, hp.MaLHP OPTION (MAXDOP 1, MAX_GRANT_PERCENT = 1, RECOMPILE);

        SELECT lcn.MaLCN, lcn.MaLCN + N' · ' + lcn.TenLCN AS HienThi, lcn.KhoaHoc
        FROM dbo.LOPCHUYENNGANH AS lcn
        JOIN dbo.BOMON AS bm ON bm.MaBM = lcn.MaBM
        WHERE @VaiTro = N'Admin'
           OR (@VaiTro = N'Trưởng khoa' AND @MaKhoa IS NOT NULL AND bm.MaKhoa = @MaKhoa)
           OR (@VaiTro = N'Chủ nhiệm bộ môn' AND @MaBM IS NOT NULL AND lcn.MaBM = @MaBM)
           OR (@VaiTro = N'Giảng viên' AND @MaGV IS NOT NULL AND EXISTS (
               SELECT 1 FROM dbo.LHP_LCN AS gl
               JOIN dbo.PHANCONGGIANGDAY AS pc ON pc.MaLHP = gl.MaLHP
               WHERE gl.MaLCN = lcn.MaLCN AND pc.MaGV = @MaGV AND pc.TrangThai = N'Đã duyệt'))
        ORDER BY lcn.KhoaHoc, lcn.MaLCN OPTION (MAXDOP 1, MAX_GRANT_PERCENT = 1, RECOMPILE);

        SELECT DISTINCT lcn.KhoaHoc, N'Khóa ' + lcn.KhoaHoc AS HienThi
        FROM dbo.LOPCHUYENNGANH AS lcn
        JOIN dbo.BOMON AS bm ON bm.MaBM = lcn.MaBM
        WHERE @VaiTro = N'Admin'
           OR (@VaiTro = N'Trưởng khoa' AND @MaKhoa IS NOT NULL AND bm.MaKhoa = @MaKhoa)
           OR (@VaiTro = N'Chủ nhiệm bộ môn' AND @MaBM IS NOT NULL AND lcn.MaBM = @MaBM)
           OR (@VaiTro = N'Giảng viên' AND @MaGV IS NOT NULL AND EXISTS (
               SELECT 1 FROM dbo.LHP_LCN AS gl
               JOIN dbo.PHANCONGGIANGDAY AS pc ON pc.MaLHP = gl.MaLHP
               WHERE gl.MaLCN = lcn.MaLCN AND pc.MaGV = @MaGV AND pc.TrangThai = N'Đã duyệt'))
        ORDER BY lcn.KhoaHoc OPTION (MAXDOP 1, MAX_GRANT_PERCENT = 1, RECOMPILE);
        COMMIT;
    END TRY
    BEGIN CATCH
        IF XACT_STATE() <> 0 ROLLBACK;
        THROW;
    END CATCH
END;
GO

CREATE OR ALTER PROCEDURE dbo.sp_ThoiKhoaBieu_LayTuan
    @MaND varchar(10), @DauTuan date, @LocHK varchar(10) = NULL,
    @LocGV varchar(10) = NULL, @LocPhong varchar(10) = NULL,
    @LocLHP varchar(15) = NULL, @LocLCN varchar(15) = NULL,
    @LocKhoaHoc varchar(10) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;
    BEGIN TRY
        BEGIN TRANSACTION;
        DECLARE @VaiTro nvarchar(30), @MaGV varchar(10), @MaKhoa varchar(10), @MaBM varchar(20);
        SELECT @VaiTro = nd.VaiTro, @MaGV = nd.MaGV, @MaKhoa = bm.MaKhoa, @MaBM = gv.MaBM
        FROM dbo.NGUOIDUNG AS nd WITH (HOLDLOCK)
        LEFT JOIN dbo.GIAOVIEN AS gv ON gv.MaGV = nd.MaGV
        LEFT JOIN dbo.BOMON AS bm ON bm.MaBM = gv.MaBM
        WHERE nd.MaND = @MaND AND nd.TrangThai = N'Hoạt động'
          AND nd.VaiTro IN (N'Admin', N'Trưởng khoa', N'Chủ nhiệm bộ môn', N'Giảng viên');
        IF @VaiTro IS NULL
            THROW 51001, N'Tài khoản không hợp lệ hoặc không còn quyền xem thời khóa biểu.', 1;
        IF @DauTuan IS NULL
            THROW 51002, N'Ngày đầu tuần không hợp lệ.', 1;

        IF @VaiTro = N'Giảng viên' AND @LocGV IS NOT NULL AND (@MaGV IS NULL OR @LocGV <> @MaGV)
            THROW 51001, N'Giáo viên chỉ được phép xem thời khóa biểu của chính mình.', 1;
        IF @VaiTro = N'Trưởng khoa' AND @LocGV IS NOT NULL AND (
            @MaKhoa IS NULL OR NOT EXISTS (
                SELECT 1 FROM dbo.GIAOVIEN AS gv JOIN dbo.BOMON AS bm ON bm.MaBM = gv.MaBM
                WHERE gv.MaGV = @LocGV AND bm.MaKhoa = @MaKhoa))
            THROW 51001, N'Trưởng khoa chỉ được phép xem lịch giảng viên thuộc khoa mình.', 1;
        IF @VaiTro = N'Chủ nhiệm bộ môn' AND @LocGV IS NOT NULL AND (
            @MaBM IS NULL OR NOT EXISTS (
                SELECT 1 FROM dbo.GIAOVIEN AS gv WHERE gv.MaGV = @LocGV AND gv.MaBM = @MaBM))
            THROW 51001, N'Chủ nhiệm bộ môn chỉ được phép xem lịch giảng viên thuộc bộ môn mình.', 1;

        DECLARE @CuoiTuan date = DATEADD(day, 6, @DauTuan);

        SELECT l.MaLich, l.NgayHoc, l.TietBatDau, l.TietKetThuc,
               ISNULL(l.SoTiet, l.TietKetThuc - l.TietBatDau + 1) AS SoTiet,
               ISNULL(l.Thu, CASE DATEPART(weekday, l.NgayHoc) WHEN 1 THEN 8 ELSE DATEPART(weekday, l.NgayHoc) END) AS Thu,
               l.MaLHP, hp.TenLop, mh.TenMH, hp.MaHK, l.MaPhong, p.TenPhong, l.TrangThai, l.MaPC,
               ISNULL(gvB.HoTen + N' (' + pcB.VaiTro + N')', N'') AS GiaoVienTrucTiep
        INTO #BuoiTuan
        FROM dbo.LICHGIANGDAY AS l
        JOIN dbo.LOPHOCPHAN AS hp ON hp.MaLHP = l.MaLHP
        JOIN dbo.MONHOC AS mh ON mh.MaMH = hp.MaMH
        JOIN dbo.BOMON AS bm ON bm.MaBM = mh.MaBM
        JOIN dbo.PHONGHOC AS p ON p.MaPhong = l.MaPhong
        LEFT JOIN dbo.PHANCONGGIANGDAY AS pcB ON pcB.MaPC = l.MaPC
        LEFT JOIN dbo.GIAOVIEN AS gvB ON gvB.MaGV = pcB.MaGV
        WHERE l.NgayHoc >= @DauTuan AND l.NgayHoc <= @CuoiTuan
          AND hp.TrangThai <> N'Đã hủy'
          AND (@VaiTro = N'Admin'
               OR (@VaiTro = N'Giảng viên' AND @MaGV IS NOT NULL AND (
                   (l.MaPC IS NOT NULL AND pcB.MaGV = @MaGV)
                   OR (l.MaPC IS NULL AND EXISTS (
                       SELECT 1 FROM dbo.PHANCONGGIANGDAY AS pc
                       WHERE pc.MaLHP = l.MaLHP AND pc.MaGV = @MaGV AND pc.TrangThai = N'Đã duyệt'))))
               OR (@VaiTro = N'Trưởng khoa' AND @MaKhoa IS NOT NULL AND bm.MaKhoa = @MaKhoa)
               OR (@VaiTro = N'Chủ nhiệm bộ môn' AND @MaBM IS NOT NULL AND mh.MaBM = @MaBM))
          AND (@LocHK IS NULL OR hp.MaHK = @LocHK)
          AND (@LocPhong IS NULL OR l.MaPhong = @LocPhong)
          AND (@LocLHP IS NULL OR l.MaLHP = @LocLHP)
          AND (@LocGV IS NULL OR (
              (l.MaPC IS NOT NULL AND pcB.MaGV = @LocGV)
              OR (l.MaPC IS NULL AND EXISTS (
                  SELECT 1 FROM dbo.PHANCONGGIANGDAY AS pc2
                  WHERE pc2.MaLHP = l.MaLHP AND pc2.MaGV = @LocGV AND pc2.TrangThai = N'Đã duyệt'))))
          AND (@LocLCN IS NULL OR EXISTS (
              SELECT 1 FROM dbo.LHP_LCN AS gl2 WHERE gl2.MaLHP = l.MaLHP AND gl2.MaLCN = @LocLCN))
          AND (@LocKhoaHoc IS NULL OR EXISTS (
              SELECT 1 FROM dbo.LHP_LCN AS glk
              JOIN dbo.LOPCHUYENNGANH AS lcnk ON lcnk.MaLCN = glk.MaLCN
              WHERE glk.MaLHP = l.MaLHP AND lcnk.KhoaHoc = @LocKhoaHoc))
        OPTION (MAXDOP 1, MAX_GRANT_PERCENT = 1, RECOMPILE);

        ;WITH LopTrongTuan AS (
            SELECT DISTINCT MaLHP FROM #BuoiTuan
        ), GvTheoLop AS (
            SELECT lt.MaLHP,
                   STRING_AGG(CAST(gv.HoTen + N' (' + pc.VaiTro + N')' AS nvarchar(max)), N', ') AS DsGiaoVien
            FROM LopTrongTuan AS lt
            JOIN dbo.PHANCONGGIANGDAY AS pc ON pc.MaLHP = lt.MaLHP AND pc.TrangThai = N'Đã duyệt'
            JOIN dbo.GIAOVIEN AS gv ON gv.MaGV = pc.MaGV
            GROUP BY lt.MaLHP
        ), LcnTheoLop AS (
            SELECT lt.MaLHP,
                   STRING_AGG(CAST(gl.MaLCN AS nvarchar(max)), N', ') AS DsLcn
            FROM LopTrongTuan AS lt
            JOIN dbo.LHP_LCN AS gl ON gl.MaLHP = lt.MaLHP
            GROUP BY lt.MaLHP
        )
        SELECT b.MaLich, b.NgayHoc, b.TietBatDau, b.TietKetThuc, b.SoTiet, b.Thu,
               b.MaLHP, b.TenLop, b.TenMH, b.MaHK, b.MaPhong, b.TenPhong, b.TrangThai,
               CASE WHEN b.MaPC IS NOT NULL THEN b.GiaoVienTrucTiep ELSE ISNULL(gvl.DsGiaoVien, N'') END AS GiaoVien,
               ISNULL(lcn.DsLcn, N'') AS LopChuyenNganh
        FROM #BuoiTuan AS b
        LEFT JOIN GvTheoLop AS gvl ON gvl.MaLHP = b.MaLHP
        LEFT JOIN LcnTheoLop AS lcn ON lcn.MaLHP = b.MaLHP
        ORDER BY b.NgayHoc, b.TietBatDau, b.MaLich OPTION (MAXDOP 1, MAX_GRANT_PERCENT = 1, RECOMPILE);
        COMMIT;
    END TRY
    BEGIN CATCH
        IF XACT_STATE() <> 0 ROLLBACK;
        THROW;
    END CATCH
END;
GO
