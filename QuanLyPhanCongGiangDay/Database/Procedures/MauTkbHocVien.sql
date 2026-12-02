SET QUOTED_IDENTIFIER ON;
SET ANSI_NULLS ON;
GO

CREATE OR ALTER PROCEDURE dbo.sp_ThoiKhoaBieu_MauHocVien
    @MaND varchar(10),
    @MaHK varchar(10),
    @LocLCN varchar(15) = NULL,
    @LocGV varchar(10) = NULL,
    @LocPhong varchar(10) = NULL,
    @LocLHP varchar(15) = NULL,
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
        WHERE nd.MaND = @MaND
          AND nd.TrangThai = N'Hoạt động'
          AND nd.VaiTro IN (N'Admin', N'Trưởng khoa', N'Chủ nhiệm bộ môn', N'Giảng viên');

        IF @VaiTro IS NULL
            THROW 51001, N'Tài khoản không hợp lệ hoặc không còn quyền xuất thời khóa biểu.', 1;

        IF @MaHK IS NULL OR NOT EXISTS (SELECT 1 FROM dbo.HOCKY WHERE MaHK = @MaHK)
            THROW 51002, N'Học kỳ được chọn không tồn tại.', 1;

        IF @VaiTro = N'Giảng viên' AND @LocGV IS NOT NULL AND (@MaGV IS NULL OR @LocGV <> @MaGV)
            THROW 51001, N'Giáo viên chỉ được phép xuất thời khóa biểu của chính mình.', 1;

        IF @VaiTro = N'Trưởng khoa' AND @LocGV IS NOT NULL AND (
            @MaKhoa IS NULL OR NOT EXISTS (
                SELECT 1
                FROM dbo.GIAOVIEN AS gv
                JOIN dbo.BOMON AS bm ON bm.MaBM = gv.MaBM
                WHERE gv.MaGV = @LocGV AND bm.MaKhoa = @MaKhoa))
            THROW 51001, N'Trưởng khoa chỉ được phép xuất lịch giảng viên thuộc khoa mình.', 1;

        IF @VaiTro = N'Chủ nhiệm bộ môn' AND @LocGV IS NOT NULL AND (
            @MaBM IS NULL OR NOT EXISTS (
                SELECT 1 FROM dbo.GIAOVIEN AS gv WHERE gv.MaGV = @LocGV AND gv.MaBM = @MaBM))
            THROW 51001, N'Chủ nhiệm bộ môn chỉ được phép xuất lịch giảng viên thuộc bộ môn mình.', 1;

        IF OBJECT_ID('tempdb..#LopMau') IS NOT NULL DROP TABLE #LopMau;
        CREATE TABLE #LopMau (
            MaLCN varchar(15) COLLATE DATABASE_DEFAULT NOT NULL,
            TenLCN nvarchar(100) COLLATE DATABASE_DEFAULT NOT NULL,
            KhoaHoc varchar(10) COLLATE DATABASE_DEFAULT NOT NULL,
            SiSo int NOT NULL,
            MaLHP varchar(15) COLLATE DATABASE_DEFAULT NOT NULL,
            MaMH varchar(10) COLLATE DATABASE_DEFAULT NOT NULL,
            TenMH nvarchar(150) COLLATE DATABASE_DEFAULT NOT NULL,
            SoTinChi int NOT NULL,
            SoTietLT int NOT NULL,
            SoTietTH int NOT NULL,
            TongSoTiet int NOT NULL,
            PRIMARY KEY (MaLCN, MaLHP)
        );

        INSERT INTO #LopMau (MaLCN, TenLCN, KhoaHoc, SiSo, MaLHP, MaMH, TenMH, SoTinChi, SoTietLT, SoTietTH, TongSoTiet)
        SELECT DISTINCT
               lcn.MaLCN, lcn.TenLCN, lcn.KhoaHoc, lcn.SiSo,
               hp.MaLHP, mh.MaMH, mh.TenMH,
               CAST(mh.SoTinChi AS int), mh.SoTietLT, mh.SoTietTH,
               ISNULL(mh.TongSoTiet, mh.SoTietLT + mh.SoTietTH)
        FROM dbo.LOPCHUYENNGANH AS lcn
        JOIN dbo.LHP_LCN AS gl ON gl.MaLCN = lcn.MaLCN
        JOIN dbo.LOPHOCPHAN AS hp ON hp.MaLHP = gl.MaLHP
        JOIN dbo.MONHOC AS mh ON mh.MaMH = hp.MaMH
        JOIN dbo.BOMON AS bm ON bm.MaBM = mh.MaBM
        WHERE hp.MaHK = @MaHK
          AND hp.TrangThai <> N'Đã hủy'
          AND (@LocLCN IS NULL OR lcn.MaLCN = @LocLCN)
          AND (@LocKhoaHoc IS NULL OR lcn.KhoaHoc = @LocKhoaHoc)
          AND (@LocLHP IS NULL OR hp.MaLHP = @LocLHP)
          AND (@VaiTro = N'Admin'
               OR (@VaiTro = N'Trưởng khoa' AND @MaKhoa IS NOT NULL AND bm.MaKhoa = @MaKhoa)
               OR (@VaiTro = N'Chủ nhiệm bộ môn' AND @MaBM IS NOT NULL AND mh.MaBM = @MaBM)
               OR (@VaiTro = N'Giảng viên' AND @MaGV IS NOT NULL AND EXISTS (
                   SELECT 1 FROM dbo.PHANCONGGIANGDAY AS pc
                   WHERE pc.MaLHP = hp.MaLHP AND pc.MaGV = @MaGV AND pc.TrangThai = N'Đã duyệt')))
          AND (@LocGV IS NULL OR EXISTS (
              SELECT 1 FROM dbo.PHANCONGGIANGDAY AS pc2
              WHERE pc2.MaLHP = hp.MaLHP AND pc2.MaGV = @LocGV AND pc2.TrangThai = N'Đã duyệt'))
          AND (@LocPhong IS NULL OR EXISTS (
              SELECT 1 FROM dbo.LICHGIANGDAY AS lp
              WHERE lp.MaLHP = hp.MaLHP AND lp.MaPhong = @LocPhong));

        /* Tập 1: Thông tin học kỳ */
        SELECT MaHK, TenHK, NamHoc, NgayBatDau, NgayKetThuc
        FROM dbo.HOCKY
        WHERE MaHK = @MaHK;

        /* Tập 2: Danh sách môn học theo lớp chuyên ngành */
        SELECT m.MaLCN, m.TenLCN, m.KhoaHoc, m.SiSo,
               m.MaLHP, m.MaMH, m.TenMH, m.SoTinChi, m.SoTietLT, m.SoTietTH, m.TongSoTiet,
               ISNULL((
                   SELECT STRING_AGG(CAST(dp.MaPhong AS nvarchar(max)), N', ')
                   FROM (SELECT DISTINCT l2.MaPhong
                         FROM dbo.LICHGIANGDAY AS l2
                         WHERE l2.MaLHP = m.MaLHP
                           AND (@LocPhong IS NULL OR l2.MaPhong = @LocPhong)) AS dp
               ), N'') AS DanhSachPhong,
               ISNULL((
                   SELECT STRING_AGG(CAST(gl2.MaLCN AS nvarchar(max)), N', ')
                   FROM dbo.LHP_LCN AS gl2
                   WHERE gl2.MaLHP = m.MaLHP AND gl2.MaLCN <> m.MaLCN
               ), N'') AS LopGhep,
               ISNULL((
                   SELECT STRING_AGG(
                       CAST(gv.HoTen + CASE WHEN pc.VaiTro = N'Trợ giảng' THEN N'(TG)' ELSE N'' END AS nvarchar(max)),
                       N', ')
                   FROM dbo.PHANCONGGIANGDAY AS pc
                   JOIN dbo.GIAOVIEN AS gv ON gv.MaGV = pc.MaGV
                   WHERE pc.MaLHP = m.MaLHP AND pc.TrangThai = N'Đã duyệt'
               ), N'') AS GiaoVien
        FROM #LopMau AS m
        ORDER BY m.KhoaHoc, m.MaLCN, m.MaMH, m.MaLHP;

        /* Tập 3: Buổi học trong học kỳ gắn theo lớp chuyên ngành */
        SELECT m.MaLCN, l.MaLich, l.NgayHoc, l.TietBatDau, l.TietKetThuc,
               ISNULL(l.Thu, CASE DATEPART(weekday, l.NgayHoc) WHEN 1 THEN 8 ELSE DATEPART(weekday, l.NgayHoc) END) AS Thu,
               m.MaLHP, m.MaMH, l.MaPhong,
               ISNULL(p.LoaiPhong, N'Lý thuyết') AS LoaiPhong,
               l.TrangThai
        FROM #LopMau AS m
        JOIN dbo.LICHGIANGDAY AS l ON l.MaLHP = m.MaLHP
        JOIN dbo.PHONGHOC AS p ON p.MaPhong = l.MaPhong
        LEFT JOIN dbo.PHANCONGGIANGDAY AS pcB ON pcB.MaPC = l.MaPC
        WHERE (@LocPhong IS NULL OR l.MaPhong = @LocPhong)
          AND (@VaiTro <> N'Giảng viên' OR @MaGV IS NULL
               OR (l.MaPC IS NOT NULL AND pcB.MaGV = @MaGV)
               OR (l.MaPC IS NULL AND EXISTS (
                   SELECT 1 FROM dbo.PHANCONGGIANGDAY AS pc
                   WHERE pc.MaLHP = l.MaLHP AND pc.MaGV = @MaGV AND pc.TrangThai = N'Đã duyệt')))
          AND (@LocGV IS NULL
               OR (l.MaPC IS NOT NULL AND pcB.MaGV = @LocGV)
               OR (l.MaPC IS NULL AND EXISTS (
                   SELECT 1 FROM dbo.PHANCONGGIANGDAY AS pc2
                   WHERE pc2.MaLHP = l.MaLHP AND pc2.MaGV = @LocGV AND pc2.TrangThai = N'Đã duyệt')))
        ORDER BY m.KhoaHoc, m.MaLCN, l.NgayHoc, l.TietBatDau, l.MaLich;

        COMMIT;
    END TRY
    BEGIN CATCH
        IF XACT_STATE() <> 0 ROLLBACK;
        THROW;
    END CATCH
END;
GO
