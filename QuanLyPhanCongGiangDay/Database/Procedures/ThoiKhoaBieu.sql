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
        DECLARE @VaiTro nvarchar(30), @MaGV varchar(10), @MaKhoa varchar(10);
        SELECT @VaiTro = nd.VaiTro, @MaGV = nd.MaGV, @MaKhoa = bm.MaKhoa
        FROM dbo.NGUOIDUNG AS nd WITH (HOLDLOCK)
        LEFT JOIN dbo.GIAOVIEN AS gv ON gv.MaGV = nd.MaGV
        LEFT JOIN dbo.BOMON AS bm ON bm.MaBM = gv.MaBM
        WHERE nd.MaND = @MaND AND nd.TrangThai = N'Hoạt động'
          AND nd.VaiTro IN (N'Admin', N'Trưởng khoa', N'Giảng viên');
        IF @VaiTro IS NULL
            THROW 51001, N'Tài khoản không hợp lệ hoặc không còn quyền truy cập thời khóa biểu.', 1;

        SELECT @MaGV AS MaGvNguoiDung;
        SELECT MaHK, TenHK + N' (' + NamHoc + N')' AS TenHienThi, NgayBatDau, NgayKetThuc
        FROM dbo.HOCKY ORDER BY NgayBatDau DESC, MaHK;

        SELECT gv.MaGV, gv.HoTen + N' (' + gv.MaGV + N')' AS HienThi
        FROM dbo.GIAOVIEN AS gv
        JOIN dbo.BOMON AS bm ON bm.MaBM = gv.MaBM
        WHERE @VaiTro = N'Admin'
           OR (@VaiTro = N'Trưởng khoa' AND @MaKhoa IS NOT NULL AND bm.MaKhoa = @MaKhoa)
           OR (@VaiTro = N'Giảng viên' AND @MaGV IS NOT NULL AND gv.MaGV = @MaGV)
        ORDER BY gv.HoTen, gv.MaGV;

        SELECT MaPhong, MaPhong + N' · ' + TenPhong AS HienThi
        FROM dbo.PHONGHOC ORDER BY MaPhong;

        SELECT hp.MaLHP, hp.MaLHP + N' · ' + hp.TenLop AS HienThi
        FROM dbo.LOPHOCPHAN AS hp
        JOIN dbo.MONHOC AS mh ON mh.MaMH = hp.MaMH
        JOIN dbo.BOMON AS bm ON bm.MaBM = mh.MaBM
        JOIN dbo.HOCKY AS hk ON hk.MaHK = hp.MaHK
        WHERE @VaiTro = N'Admin'
           OR (@VaiTro = N'Trưởng khoa' AND @MaKhoa IS NOT NULL AND bm.MaKhoa = @MaKhoa)
           OR (@VaiTro = N'Giảng viên' AND @MaGV IS NOT NULL AND EXISTS (
               SELECT 1 FROM dbo.PHANCONGGIANGDAY AS pc
               WHERE pc.MaLHP = hp.MaLHP AND pc.MaGV = @MaGV AND pc.TrangThai = N'Đã duyệt'))
        ORDER BY hk.NgayBatDau DESC, hp.MaLHP;

        SELECT lcn.MaLCN, lcn.MaLCN + N' · ' + lcn.TenLCN AS HienThi, lcn.KhoaHoc
        FROM dbo.LOPCHUYENNGANH AS lcn
        JOIN dbo.BOMON AS bm ON bm.MaBM = lcn.MaBM
        WHERE @VaiTro = N'Admin'
           OR (@VaiTro = N'Trưởng khoa' AND @MaKhoa IS NOT NULL AND bm.MaKhoa = @MaKhoa)
           OR (@VaiTro = N'Giảng viên' AND @MaGV IS NOT NULL AND EXISTS (
               SELECT 1 FROM dbo.LHP_LCN AS gl
               JOIN dbo.PHANCONGGIANGDAY AS pc ON pc.MaLHP = gl.MaLHP
               WHERE gl.MaLCN = lcn.MaLCN AND pc.MaGV = @MaGV AND pc.TrangThai = N'Đã duyệt'))
        ORDER BY lcn.KhoaHoc, lcn.MaLCN;

        SELECT DISTINCT lcn.KhoaHoc, N'Khóa ' + lcn.KhoaHoc AS HienThi
        FROM dbo.LOPCHUYENNGANH AS lcn
        JOIN dbo.BOMON AS bm ON bm.MaBM = lcn.MaBM
        WHERE @VaiTro = N'Admin'
           OR (@VaiTro = N'Trưởng khoa' AND @MaKhoa IS NOT NULL AND bm.MaKhoa = @MaKhoa)
           OR (@VaiTro = N'Giảng viên' AND @MaGV IS NOT NULL AND EXISTS (
               SELECT 1 FROM dbo.LHP_LCN AS gl
               JOIN dbo.PHANCONGGIANGDAY AS pc ON pc.MaLHP = gl.MaLHP
               WHERE gl.MaLCN = lcn.MaLCN AND pc.MaGV = @MaGV AND pc.TrangThai = N'Đã duyệt'))
        ORDER BY lcn.KhoaHoc;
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
        DECLARE @VaiTro nvarchar(30), @MaGV varchar(10), @MaKhoa varchar(10);
        SELECT @VaiTro = nd.VaiTro, @MaGV = nd.MaGV, @MaKhoa = bm.MaKhoa
        FROM dbo.NGUOIDUNG AS nd WITH (HOLDLOCK)
        LEFT JOIN dbo.GIAOVIEN AS gv ON gv.MaGV = nd.MaGV
        LEFT JOIN dbo.BOMON AS bm ON bm.MaBM = gv.MaBM
        WHERE nd.MaND = @MaND AND nd.TrangThai = N'Hoạt động'
          AND nd.VaiTro IN (N'Admin', N'Trưởng khoa', N'Giảng viên');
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

        DECLARE @CuoiTuan date = DATEADD(day, 6, @DauTuan);
        SELECT l.MaLich, l.NgayHoc, l.TietBatDau, l.TietKetThuc,
               ISNULL(l.SoTiet, l.TietKetThuc - l.TietBatDau + 1) AS SoTiet,
               ISNULL(l.Thu, CASE DATEPART(weekday, l.NgayHoc) WHEN 1 THEN 8 ELSE DATEPART(weekday, l.NgayHoc) END) AS Thu,
               l.MaLHP, hp.TenLop, mh.TenMH, hp.MaHK, l.MaPhong, p.TenPhong, l.TrangThai,
               CASE WHEN l.MaPC IS NOT NULL
                    THEN ISNULL(gvB.HoTen + N' (' + pcB.VaiTro + N')', N'')
                    ELSE ISNULL((SELECT STRING_AGG(CAST(gv.HoTen + N' (' + pc.VaiTro + N')' AS nvarchar(max)), N', ')
                                 FROM dbo.PHANCONGGIANGDAY AS pc JOIN dbo.GIAOVIEN AS gv ON gv.MaGV = pc.MaGV
                                 WHERE pc.MaLHP = l.MaLHP AND pc.TrangThai = N'Đã duyệt'), N'') END AS GiaoVien,
               ISNULL((SELECT STRING_AGG(CAST(gl.MaLCN AS nvarchar(max)), N', ')
                       FROM dbo.LHP_LCN AS gl WHERE gl.MaLHP = l.MaLHP), N'') AS LopChuyenNganh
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
               OR (@VaiTro = N'Trưởng khoa' AND @MaKhoa IS NOT NULL AND bm.MaKhoa = @MaKhoa))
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
        ORDER BY l.NgayHoc, l.TietBatDau, l.MaLich;
        COMMIT;
    END TRY
    BEGIN CATCH
        IF XACT_STATE() <> 0 ROLLBACK;
        THROW;
    END CATCH
END;
GO
