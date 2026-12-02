SET QUOTED_IDENTIFIER ON;
SET ANSI_NULLS ON;
GO
CREATE OR ALTER PROCEDURE dbo.sp_PhanCong_ChonDuLieu
    @MaND varchar(10)
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;
    BEGIN TRY
        BEGIN TRANSACTION;
        DECLARE @VaiTro nvarchar(30), @MaBMND varchar(20), @MaKhoaND varchar(10);
        SELECT @VaiTro = nd.VaiTro, @MaBMND = gv.MaBM, @MaKhoaND = bm.MaKhoa
        FROM dbo.NGUOIDUNG AS nd WITH (HOLDLOCK)
        LEFT JOIN dbo.GIAOVIEN AS gv ON gv.MaGV = nd.MaGV
        LEFT JOIN dbo.BOMON AS bm ON bm.MaBM = gv.MaBM
        WHERE nd.MaND = @MaND AND nd.TrangThai = N'Hoạt động'
          AND nd.VaiTro IN (N'Admin', N'Trưởng khoa', N'Chủ nhiệm bộ môn');
        IF @VaiTro IS NULL
            THROW 51001, N'Tài khoản không có quyền phân công giảng dạy.', 1;
        IF @VaiTro = N'Trưởng khoa' AND @MaKhoaND IS NULL SET @MaKhoaND = '';
        IF @VaiTro = N'Chủ nhiệm bộ môn' AND @MaBMND IS NULL SET @MaBMND = '';

        SELECT MaHK, TenHK + N' (' + NamHoc + N')' AS HienThi FROM dbo.HOCKY ORDER BY NgayBatDau DESC, MaHK;
        SELECT MaKhoa, TenKhoa FROM dbo.KHOA
        WHERE @VaiTro = N'Admin' OR MaKhoa = @MaKhoaND ORDER BY TenKhoa, MaKhoa;
        SELECT MaBM, TenBM, MaKhoa FROM dbo.BOMON
        WHERE @VaiTro = N'Admin'
           OR (@VaiTro = N'Trưởng khoa' AND MaKhoa = @MaKhoaND)
           OR (@VaiTro = N'Chủ nhiệm bộ môn' AND MaBM = @MaBMND)
        ORDER BY TenBM, MaBM;
        COMMIT;
    END TRY
    BEGIN CATCH
        IF XACT_STATE() <> 0 ROLLBACK;
        THROW;
    END CATCH
END;
GO

CREATE OR ALTER PROCEDURE dbo.sp_PhanCong_LayTrang
    @MaND varchar(10), @TuTim nvarchar(100), @LocHK varchar(10) = NULL,
    @LocKhoa varchar(10) = NULL, @LocBM varchar(20) = NULL,
    @LocTrangThai nvarchar(30) = NULL, @Trang bigint, @CoTrang int
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;
    BEGIN TRY
        BEGIN TRANSACTION;
        DECLARE @VaiTro nvarchar(30), @MaBMND varchar(20), @MaKhoaND varchar(10);
        SELECT @VaiTro = nd.VaiTro, @MaBMND = gv.MaBM, @MaKhoaND = bm.MaKhoa
        FROM dbo.NGUOIDUNG AS nd WITH (HOLDLOCK)
        LEFT JOIN dbo.GIAOVIEN AS gv ON gv.MaGV = nd.MaGV
        LEFT JOIN dbo.BOMON AS bm ON bm.MaBM = gv.MaBM
        WHERE nd.MaND = @MaND AND nd.TrangThai = N'Hoạt động'
          AND nd.VaiTro IN (N'Admin', N'Trưởng khoa', N'Chủ nhiệm bộ môn');
        IF @VaiTro IS NULL
            THROW 51001, N'Tài khoản không có quyền phân công giảng dạy.', 1;
        IF @Trang < 1 OR @CoTrang NOT IN (20, 50, 100)
            THROW 51002, N'Tham số trang không hợp lệ.', 1;
        IF @VaiTro = N'Trưởng khoa'
        BEGIN
            IF @LocKhoa IS NOT NULL AND (@MaKhoaND IS NULL OR @LocKhoa <> @MaKhoaND)
                THROW 51001, N'Trưởng khoa chỉ được xem phân công thuộc khoa mình.', 1;
            SET @LocKhoa = ISNULL(@MaKhoaND, '');
        END
        ELSE IF @VaiTro = N'Chủ nhiệm bộ môn'
        BEGIN
            IF @LocBM IS NOT NULL AND (@MaBMND IS NULL OR @LocBM <> @MaBMND)
                THROW 51001, N'Chủ nhiệm bộ môn chỉ được xem phân công thuộc bộ môn mình.', 1;
            SET @LocKhoa = NULL;
            SET @LocBM = ISNULL(@MaBMND, '');
        END

        DECLARE @Tong bigint, @TrangCuoi bigint;
        SELECT @Tong = COUNT_BIG(*)
        FROM dbo.LOPHOCPHAN AS hp
        JOIN dbo.MONHOC AS mh ON mh.MaMH = hp.MaMH
        JOIN dbo.BOMON AS bm ON bm.MaBM = mh.MaBM
        OUTER APPLY (
            SELECT SUM(CASE WHEN p.TrangThai = N'Đã duyệt' AND p.VaiTro = N'Giảng chính' THEN p.SoTietPhanCong ELSE 0 END) AS TietGC,
                   SUM(CASE WHEN p.TrangThai = N'Đã duyệt' THEN 1 ELSE 0 END) AS SoDong,
                   SUM(CASE WHEN p.TrangThai = N'Chờ duyệt' THEN 1 ELSE 0 END) AS SoChoDuyet
            FROM dbo.PHANCONGGIANGDAY AS p WHERE p.MaLHP = hp.MaLHP
        ) AS pc
        WHERE (@LocHK IS NULL OR hp.MaHK = @LocHK)
          AND (@LocKhoa IS NULL OR bm.MaKhoa = @LocKhoa)
          AND (@LocBM IS NULL OR mh.MaBM = @LocBM)
          AND (@TuTim = N'' OR CHARINDEX(@TuTim, hp.MaLHP) > 0 OR CHARINDEX(@TuTim, hp.TenLop) > 0 OR CHARINDEX(@TuTim, mh.TenMH) > 0)
          AND (@LocTrangThai IS NULL
               OR (@LocTrangThai = N'Chờ duyệt' AND ISNULL(pc.SoChoDuyet, 0) > 0)
               OR (@LocTrangThai <> N'Chờ duyệt' AND
                   CASE WHEN ISNULL(pc.SoDong, 0) = 0 AND ISNULL(pc.SoChoDuyet, 0) > 0 THEN N'Chờ duyệt'
                        WHEN ISNULL(pc.SoDong, 0) = 0 THEN N'Chưa phân công'
                        WHEN ISNULL(pc.TietGC, 0) < ISNULL(mh.TongSoTiet, mh.SoTietLT + mh.SoTietTH) AND ISNULL(pc.SoChoDuyet, 0) > 0 THEN N'Chờ duyệt'
                        WHEN ISNULL(pc.TietGC, 0) < ISNULL(mh.TongSoTiet, mh.SoTietLT + mh.SoTietTH) THEN N'Thiếu tiết'
                        WHEN ISNULL(pc.TietGC, 0) = ISNULL(mh.TongSoTiet, mh.SoTietLT + mh.SoTietTH) THEN N'Đủ tiết'
                        ELSE N'Vượt tiết' END = @LocTrangThai));
        SET @TrangCuoi = CASE WHEN @Tong = 0 THEN 1 ELSE (@Tong - 1) / @CoTrang + 1 END;
        IF @Trang > @TrangCuoi SET @Trang = @TrangCuoi;
        SELECT @Tong AS Tong, @Trang AS Trang;

        SELECT hp.MaLHP, hp.TenLop, hp.MaMH, mh.TenMH, mh.MaBM, bm.TenBM, bm.MaKhoa,
               hp.MaHK, hk.TenHK + N' (' + hk.NamHoc + N')' AS TenHK, hp.TrangThai AS TrangThaiLop,
               ISNULL(mh.TongSoTiet, mh.SoTietLT + mh.SoTietTH) AS SoTietYeuCau,
               ISNULL(pc.TietGC, 0) AS TietGiangChinh, ISNULL(pc.TietTG, 0) AS TietTroGiang,
               CASE WHEN ISNULL(mh.TongSoTiet, mh.SoTietLT + mh.SoTietTH) > ISNULL(pc.TietGC, 0)
                    THEN ISNULL(mh.TongSoTiet, mh.SoTietLT + mh.SoTietTH) - ISNULL(pc.TietGC, 0) ELSE 0 END AS SoTietConLai,
               ISNULL(pc.SoGV, 0) AS SoGiaoVien,
               CASE WHEN ISNULL(pc.SoDong, 0) = 0 AND ISNULL(pc.SoChoDuyet, 0) > 0 THEN N'Chờ duyệt'
                    WHEN ISNULL(pc.SoDong, 0) = 0 THEN N'Chưa phân công'
                    WHEN ISNULL(pc.TietGC, 0) < ISNULL(mh.TongSoTiet, mh.SoTietLT + mh.SoTietTH) AND ISNULL(pc.SoChoDuyet, 0) > 0 THEN N'Chờ duyệt'
                    WHEN ISNULL(pc.TietGC, 0) < ISNULL(mh.TongSoTiet, mh.SoTietLT + mh.SoTietTH) THEN N'Thiếu tiết'
                    WHEN ISNULL(pc.TietGC, 0) = ISNULL(mh.TongSoTiet, mh.SoTietLT + mh.SoTietTH) THEN N'Đủ tiết'
                    ELSE N'Vượt tiết' END AS TrangThaiPhanCong
        FROM dbo.LOPHOCPHAN AS hp
        JOIN dbo.MONHOC AS mh ON mh.MaMH = hp.MaMH
        JOIN dbo.BOMON AS bm ON bm.MaBM = mh.MaBM
        JOIN dbo.HOCKY AS hk ON hk.MaHK = hp.MaHK
        OUTER APPLY (
            SELECT SUM(CASE WHEN p.TrangThai = N'Đã duyệt' AND p.VaiTro = N'Giảng chính' THEN p.SoTietPhanCong ELSE 0 END) AS TietGC,
                   SUM(CASE WHEN p.TrangThai = N'Đã duyệt' AND p.VaiTro = N'Trợ giảng' THEN p.SoTietPhanCong ELSE 0 END) AS TietTG,
                   COUNT(DISTINCT CASE WHEN p.TrangThai = N'Đã duyệt' THEN p.MaGV END) AS SoGV,
                   SUM(CASE WHEN p.TrangThai = N'Đã duyệt' THEN 1 ELSE 0 END) AS SoDong,
                   SUM(CASE WHEN p.TrangThai = N'Chờ duyệt' THEN 1 ELSE 0 END) AS SoChoDuyet
            FROM dbo.PHANCONGGIANGDAY AS p WHERE p.MaLHP = hp.MaLHP
        ) AS pc
        WHERE (@LocHK IS NULL OR hp.MaHK = @LocHK)
          AND (@LocKhoa IS NULL OR bm.MaKhoa = @LocKhoa)
          AND (@LocBM IS NULL OR mh.MaBM = @LocBM)
          AND (@TuTim = N'' OR CHARINDEX(@TuTim, hp.MaLHP) > 0 OR CHARINDEX(@TuTim, hp.TenLop) > 0 OR CHARINDEX(@TuTim, mh.TenMH) > 0)
          AND (@LocTrangThai IS NULL
               OR (@LocTrangThai = N'Chờ duyệt' AND ISNULL(pc.SoChoDuyet, 0) > 0)
               OR (@LocTrangThai <> N'Chờ duyệt' AND
                   CASE WHEN ISNULL(pc.SoDong, 0) = 0 AND ISNULL(pc.SoChoDuyet, 0) > 0 THEN N'Chờ duyệt'
                        WHEN ISNULL(pc.SoDong, 0) = 0 THEN N'Chưa phân công'
                        WHEN ISNULL(pc.TietGC, 0) < ISNULL(mh.TongSoTiet, mh.SoTietLT + mh.SoTietTH) AND ISNULL(pc.SoChoDuyet, 0) > 0 THEN N'Chờ duyệt'
                        WHEN ISNULL(pc.TietGC, 0) < ISNULL(mh.TongSoTiet, mh.SoTietLT + mh.SoTietTH) THEN N'Thiếu tiết'
                        WHEN ISNULL(pc.TietGC, 0) = ISNULL(mh.TongSoTiet, mh.SoTietLT + mh.SoTietTH) THEN N'Đủ tiết'
                        ELSE N'Vượt tiết' END = @LocTrangThai))
        ORDER BY CASE WHEN hp.TrangThai = N'Đang mở' THEN 0 WHEN hp.TrangThai = N'Đã đóng' THEN 1 ELSE 2 END,
                 CASE WHEN ISNULL(pc.SoChoDuyet, 0) > 0 THEN 0 ELSE 1 END,
                 hk.NgayBatDau DESC, hp.MaLHP
        OFFSET ((@Trang - 1) * @CoTrang) ROWS FETCH NEXT @CoTrang ROWS ONLY;
        COMMIT;
    END TRY
    BEGIN CATCH
        IF XACT_STATE() <> 0 ROLLBACK;
        THROW;
    END CATCH
END;
GO

CREATE OR ALTER PROCEDURE dbo.sp_PhanCong_LayGiaoVien
    @MaND varchar(10), @TuTim nvarchar(100), @LocKhoa varchar(10) = NULL,
    @LocBM varchar(20) = NULL, @LocHK varchar(10) = NULL,
    @MaBMUuTien varchar(20) = NULL, @ChiDangDay bit = 0, @Trang bigint, @CoTrang int
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;
    BEGIN TRY
        BEGIN TRANSACTION;
        DECLARE @VaiTro nvarchar(30), @MaBMND varchar(20), @MaKhoaND varchar(10);
        SELECT @VaiTro = nd.VaiTro, @MaBMND = gv.MaBM, @MaKhoaND = bm.MaKhoa
        FROM dbo.NGUOIDUNG AS nd WITH (HOLDLOCK)
        LEFT JOIN dbo.GIAOVIEN AS gv ON gv.MaGV = nd.MaGV
        LEFT JOIN dbo.BOMON AS bm ON bm.MaBM = gv.MaBM
        WHERE nd.MaND = @MaND AND nd.TrangThai = N'Hoạt động'
          AND nd.VaiTro IN (N'Admin', N'Trưởng khoa', N'Chủ nhiệm bộ môn');
        IF @VaiTro IS NULL
            THROW 51001, N'Tài khoản không có quyền phân công giảng dạy.', 1;
        IF @Trang < 1 OR @CoTrang NOT IN (20, 50, 100)
            THROW 51002, N'Tham số trang không hợp lệ.', 1;
        IF @VaiTro = N'Trưởng khoa' SET @LocKhoa = ISNULL(@MaKhoaND, '');
        ELSE IF @VaiTro = N'Chủ nhiệm bộ môn' BEGIN SET @LocKhoa = NULL; SET @LocBM = ISNULL(@MaBMND, ''); END

        DECLARE @Tong bigint, @TrangCuoi bigint;
        SELECT @Tong = COUNT_BIG(*)
        FROM dbo.GIAOVIEN AS gv JOIN dbo.BOMON AS bm ON bm.MaBM = gv.MaBM
        WHERE (@LocKhoa IS NULL OR bm.MaKhoa = @LocKhoa)
          AND (@LocBM IS NULL OR gv.MaBM = @LocBM)
          AND (@VaiTro <> N'Trưởng khoa' OR NOT EXISTS (
              SELECT 1 FROM dbo.NGUOIDUNG AS ndA
              WHERE ndA.MaGV = gv.MaGV AND ndA.TrangThai = N'Hoạt động' AND ndA.VaiTro = N'Admin'))
          AND (@VaiTro <> N'Chủ nhiệm bộ môn' OR NOT EXISTS (
              SELECT 1 FROM dbo.NGUOIDUNG AS ndC
              WHERE ndC.MaGV = gv.MaGV AND ndC.TrangThai = N'Hoạt động' AND ndC.VaiTro IN (N'Admin', N'Trưởng khoa')))
          AND (@ChiDangDay = 0 OR gv.TrangThai = N'Đang giảng dạy')
          AND (@TuTim = N'' OR CHARINDEX(@TuTim, gv.MaGV) > 0 OR CHARINDEX(@TuTim, gv.HoTen) > 0 OR CHARINDEX(@TuTim, ISNULL(gv.HocVi, N'')) > 0);
        SET @TrangCuoi = CASE WHEN @Tong = 0 THEN 1 ELSE (@Tong - 1) / @CoTrang + 1 END;
        IF @Trang > @TrangCuoi SET @Trang = @TrangCuoi;
        SELECT @Tong AS Tong, @Trang AS Trang;
        SELECT gv.MaGV, gv.HoTen, ISNULL(gv.HocVi, N'') AS HocVi, gv.MaBM, bm.TenBM, gv.TrangThai, gv.DinhMucTiet,
               ISNULL((SELECT SUM(p.SoTietPhanCong)
                       FROM dbo.PHANCONGGIANGDAY AS p
                       JOIN dbo.LOPHOCPHAN AS hp ON hp.MaLHP = p.MaLHP
                       WHERE p.MaGV = gv.MaGV AND p.TrangThai = N'Đã duyệt' AND (@LocHK IS NULL OR hp.MaHK = @LocHK)), 0) AS TongTietHK,
               ISNULL(vt.VaiTro, N'Giảng viên') AS ChucVu
        FROM dbo.GIAOVIEN AS gv
        JOIN dbo.BOMON AS bm ON bm.MaBM = gv.MaBM
        OUTER APPLY (
            SELECT TOP (1) nd.VaiTro
            FROM dbo.NGUOIDUNG AS nd
            WHERE nd.MaGV = gv.MaGV
            ORDER BY CASE WHEN nd.TrangThai = N'Hoạt động' THEN 0 ELSE 1 END,
                     CASE nd.VaiTro WHEN N'Trưởng khoa' THEN 0 WHEN N'Chủ nhiệm bộ môn' THEN 1 WHEN N'Admin' THEN 2 ELSE 3 END,
                     nd.MaND
        ) AS vt
        WHERE (@LocKhoa IS NULL OR bm.MaKhoa = @LocKhoa)
          AND (@LocBM IS NULL OR gv.MaBM = @LocBM)
          AND (@VaiTro <> N'Trưởng khoa' OR NOT EXISTS (
              SELECT 1 FROM dbo.NGUOIDUNG AS ndA
              WHERE ndA.MaGV = gv.MaGV AND ndA.TrangThai = N'Hoạt động' AND ndA.VaiTro = N'Admin'))
          AND (@VaiTro <> N'Chủ nhiệm bộ môn' OR NOT EXISTS (
              SELECT 1 FROM dbo.NGUOIDUNG AS ndC
              WHERE ndC.MaGV = gv.MaGV AND ndC.TrangThai = N'Hoạt động' AND ndC.VaiTro IN (N'Admin', N'Trưởng khoa')))
          AND (@ChiDangDay = 0 OR gv.TrangThai = N'Đang giảng dạy')
          AND (@TuTim = N'' OR CHARINDEX(@TuTim, gv.MaGV) > 0 OR CHARINDEX(@TuTim, gv.HoTen) > 0 OR CHARINDEX(@TuTim, ISNULL(gv.HocVi, N'')) > 0)
        ORDER BY CASE WHEN gv.TrangThai = N'Đang giảng dạy' THEN 0 ELSE 1 END,
                 CASE WHEN @MaBMUuTien IS NOT NULL AND gv.MaBM = @MaBMUuTien THEN 0 ELSE 1 END,
                 CASE vt.VaiTro WHEN N'Trưởng khoa' THEN 0 WHEN N'Chủ nhiệm bộ môn' THEN 1 ELSE 2 END,
                 gv.MaGV
        OFFSET ((@Trang - 1) * @CoTrang) ROWS FETCH NEXT @CoTrang ROWS ONLY;
        COMMIT;
    END TRY
    BEGIN CATCH
        IF XACT_STATE() <> 0 ROLLBACK;
        THROW;
    END CATCH
END;
GO

CREATE OR ALTER PROCEDURE dbo.sp_PhanCong_LayTheoLop
    @MaND varchar(10), @MaLHP varchar(15)
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;
    BEGIN TRY
        BEGIN TRANSACTION;
        DECLARE @VaiTro nvarchar(30), @MaBMND varchar(20), @MaKhoaND varchar(10);
        SELECT @VaiTro = nd.VaiTro, @MaBMND = gv.MaBM, @MaKhoaND = bm.MaKhoa
        FROM dbo.NGUOIDUNG AS nd WITH (HOLDLOCK)
        LEFT JOIN dbo.GIAOVIEN AS gv ON gv.MaGV = nd.MaGV
        LEFT JOIN dbo.BOMON AS bm ON bm.MaBM = gv.MaBM
        WHERE nd.MaND = @MaND AND nd.TrangThai = N'Hoạt động'
          AND nd.VaiTro IN (N'Admin', N'Trưởng khoa', N'Chủ nhiệm bộ môn');
        IF @VaiTro IS NULL
            THROW 51001, N'Tài khoản không có quyền phân công giảng dạy.', 1;

        DECLARE @MaBMLop varchar(20), @MaKhoaLop varchar(10);
        SELECT @MaBMLop = mh.MaBM, @MaKhoaLop = bm.MaKhoa
        FROM dbo.LOPHOCPHAN AS hp JOIN dbo.MONHOC AS mh ON mh.MaMH = hp.MaMH JOIN dbo.BOMON AS bm ON bm.MaBM = mh.MaBM
        WHERE hp.MaLHP = @MaLHP;
        IF @VaiTro = N'Trưởng khoa' AND @MaKhoaLop IS NOT NULL AND (@MaKhoaND IS NULL OR @MaKhoaLop <> @MaKhoaND)
            THROW 51001, N'Trưởng khoa chỉ được xem phân công thuộc khoa mình.', 1;
        IF @VaiTro = N'Chủ nhiệm bộ môn' AND @MaBMLop IS NOT NULL AND (@MaBMND IS NULL OR @MaBMLop <> @MaBMND)
            THROW 51001, N'Chủ nhiệm bộ môn chỉ được xem phân công thuộc bộ môn mình.', 1;

        SELECT MaLHP, TenLop, MaMH, TenMH, MaBM, TenBM, MaKhoa, MaHK, TenHK, TrangThaiLop,
               SoTietYeuCau, TietGiangChinh, TietTroGiang, SoTietConLai, SoGiaoVien, TrangThaiPhanCong
        FROM dbo.fn_TienDoLopHocPhan(@MaLHP);
        SELECT p.MaPC, p.MaLHP, p.MaGV, gv.HoTen, ISNULL(gv.HocVi, N'') AS HocVi, bm.TenBM,
               p.VaiTro, p.SoTietPhanCong, p.NgayPhanCong, p.TrangThai, gv.TrangThai AS TrangThaiGV,
               ISNULL(ndDx.TenDangNhap, '') AS NguoiDeXuat,
               ISNULL(ndDy.TenDangNhap, '') AS NguoiDuyet,
               p.NgayDuyet,
               ISNULL(p.LyDoTuChoi, N'') AS LyDoTuChoi
        FROM dbo.PHANCONGGIANGDAY AS p
        JOIN dbo.GIAOVIEN AS gv ON gv.MaGV = p.MaGV
        JOIN dbo.BOMON AS bm ON bm.MaBM = gv.MaBM
        LEFT JOIN dbo.NGUOIDUNG AS ndDx ON ndDx.MaND = p.NguoiDeXuat
        LEFT JOIN dbo.NGUOIDUNG AS ndDy ON ndDy.MaND = p.NguoiDuyet
        WHERE p.MaLHP = @MaLHP
        ORDER BY CASE p.TrangThai WHEN N'Chờ duyệt' THEN 0 WHEN N'Đã duyệt' THEN 1 WHEN N'Từ chối' THEN 2 ELSE 3 END, p.VaiTro, p.MaPC;
        COMMIT;
    END TRY
    BEGIN CATCH
        IF XACT_STATE() <> 0 ROLLBACK;
        THROW;
    END CATCH
END;
GO
