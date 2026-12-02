SET QUOTED_IDENTIFIER ON;
SET ANSI_NULLS ON;
GO
CREATE OR ALTER PROCEDURE dbo.sp_Dashboard_TongQuan
    @MaND varchar(10), @LocHK varchar(10) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;
    BEGIN TRY
        BEGIN TRANSACTION;
        DECLARE @VaiTro nvarchar(30), @MaKhoaND varchar(10), @MaBMND varchar(20);
        SELECT @VaiTro = nd.VaiTro, @MaKhoaND = bm.MaKhoa, @MaBMND = gv.MaBM
        FROM dbo.NGUOIDUNG AS nd WITH (HOLDLOCK)
        LEFT JOIN dbo.GIAOVIEN AS gv ON gv.MaGV = nd.MaGV
        LEFT JOIN dbo.BOMON AS bm ON bm.MaBM = gv.MaBM
        WHERE nd.MaND = @MaND AND nd.TrangThai = N'Hoạt động' AND nd.VaiTro IN (N'Admin', N'Trưởng khoa', N'Chủ nhiệm bộ môn');
        IF @VaiTro IS NULL
            THROW 51001, N'Tài khoản không có quyền xem tổng quan đào tạo.', 1;
        IF @VaiTro = N'Trưởng khoa' AND @MaKhoaND IS NULL SET @MaKhoaND = '';
        IF @VaiTro = N'Chủ nhiệm bộ môn' AND @MaBMND IS NULL SET @MaBMND = '';

        DECLARE @TongGV int = 0, @GvDangDay int = 0, @TongMH int = 0;
        SELECT @TongGV = COUNT(*),
               @GvDangDay = ISNULL(SUM(CASE WHEN gv.TrangThai = N'Đang giảng dạy' THEN 1 ELSE 0 END), 0)
        FROM dbo.GIAOVIEN AS gv
        JOIN dbo.BOMON AS bm ON bm.MaBM = gv.MaBM
        WHERE @VaiTro = N'Admin'
           OR (@VaiTro = N'Trưởng khoa' AND bm.MaKhoa = @MaKhoaND)
           OR (@VaiTro = N'Chủ nhiệm bộ môn' AND gv.MaBM = @MaBMND);

        CREATE TABLE #LopPC (
            MaLHP varchar(15) COLLATE DATABASE_DEFAULT NOT NULL PRIMARY KEY,
            TenLop nvarchar(100) COLLATE DATABASE_DEFAULT NOT NULL,
            MaMH varchar(10) COLLATE DATABASE_DEFAULT NOT NULL,
            TenMH nvarchar(150) COLLATE DATABASE_DEFAULT NOT NULL,
            MaBM varchar(20) COLLATE DATABASE_DEFAULT NOT NULL,
            MaHK varchar(10) COLLATE DATABASE_DEFAULT NOT NULL,
            SoTietYeuCau int NOT NULL,
            TietGC int NOT NULL,
            TietTG int NOT NULL,
            TrangThaiPC nvarchar(20) COLLATE DATABASE_DEFAULT NOT NULL
        );

        INSERT INTO #LopPC (MaLHP, TenLop, MaMH, TenMH, MaBM, MaHK, SoTietYeuCau, TietGC, TietTG, TrangThaiPC)
        SELECT hp.MaLHP, hp.TenLop, mh.MaMH, mh.TenMH, mh.MaBM, hp.MaHK,
               ISNULL(mh.TongSoTiet, mh.SoTietLT + mh.SoTietTH),
               ISNULL(pc.TietGC, 0), ISNULL(pc.TietTG, 0),
               CASE WHEN ISNULL(pc.SoDong, 0) = 0 THEN N'Chưa phân công'
                    WHEN ISNULL(pc.TietGC, 0) < ISNULL(mh.TongSoTiet, mh.SoTietLT + mh.SoTietTH) THEN N'Thiếu tiết'
                    WHEN ISNULL(pc.TietGC, 0) = ISNULL(mh.TongSoTiet, mh.SoTietLT + mh.SoTietTH) THEN N'Đủ tiết'
                    ELSE N'Vượt tiết' END
        FROM dbo.LOPHOCPHAN AS hp
        JOIN dbo.MONHOC AS mh ON mh.MaMH = hp.MaMH
        JOIN dbo.BOMON AS bm ON bm.MaBM = mh.MaBM
        LEFT JOIN (
            SELECT p.MaLHP,
                   SUM(CASE WHEN p.VaiTro = N'Giảng chính' THEN p.SoTietPhanCong ELSE 0 END) AS TietGC,
                   SUM(CASE WHEN p.VaiTro = N'Trợ giảng' THEN p.SoTietPhanCong ELSE 0 END) AS TietTG,
                   COUNT(*) AS SoDong
            FROM dbo.PHANCONGGIANGDAY AS p
            WHERE p.TrangThai = N'Đã duyệt'
            GROUP BY p.MaLHP
        ) AS pc ON pc.MaLHP = hp.MaLHP
        WHERE hp.TrangThai <> N'Đã hủy' AND (@LocHK IS NULL OR hp.MaHK = @LocHK)
          AND (@VaiTro = N'Admin'
               OR (@VaiTro = N'Trưởng khoa' AND bm.MaKhoa = @MaKhoaND)
               OR (@VaiTro = N'Chủ nhiệm bộ môn' AND mh.MaBM = @MaBMND));

        SELECT @TongMH = CASE WHEN @LocHK IS NULL THEN (
            SELECT COUNT(*) FROM dbo.MONHOC AS m JOIN dbo.BOMON AS bm ON bm.MaBM = m.MaBM
            WHERE @VaiTro = N'Admin'
               OR (@VaiTro = N'Trưởng khoa' AND bm.MaKhoa = @MaKhoaND)
               OR (@VaiTro = N'Chủ nhiệm bộ môn' AND m.MaBM = @MaBMND))
                              ELSE (SELECT COUNT(DISTINCT MaMH) FROM #LopPC) END;

        SELECT @TongGV AS TongGiaoVien, @GvDangDay AS GiaoVienDangDay, @TongMH AS TongMonHoc,
               COUNT(*) AS TongLopHocPhan,
               ISNULL(SUM(CASE WHEN TrangThaiPC = N'Chưa phân công' THEN 1 ELSE 0 END), 0) AS LopChuaPhanCong,
               ISNULL(SUM(CASE WHEN TrangThaiPC = N'Thiếu tiết' THEN 1 ELSE 0 END), 0) AS LopThieuTiet,
               ISNULL(SUM(CASE WHEN TrangThaiPC = N'Đủ tiết' THEN 1 ELSE 0 END), 0) AS LopDuTiet,
               ISNULL(SUM(CASE WHEN TrangThaiPC = N'Vượt tiết' THEN 1 ELSE 0 END), 0) AS LopVuotTiet,
               ISNULL(SUM(SoTietYeuCau), 0) AS TongTietYeuCau,
               ISNULL(SUM(TietGC), 0) AS TongTietGiangChinh,
               ISNULL(SUM(TietTG), 0) AS TongTietTroGiang
        FROM #LopPC;

        SELECT bm.MaBM, bm.TenBM, k.TenKhoa,
               COUNT(l.MaLHP) AS SoLop,
               ISNULL(SUM(CASE WHEN l.TrangThaiPC = N'Chưa phân công' THEN 1 ELSE 0 END), 0) AS ChuaPhanCong,
               ISNULL(SUM(CASE WHEN l.TrangThaiPC = N'Thiếu tiết' THEN 1 ELSE 0 END), 0) AS ThieuTiet,
               ISNULL(SUM(CASE WHEN l.TrangThaiPC = N'Đủ tiết' THEN 1 ELSE 0 END), 0) AS DuTiet,
               ISNULL(SUM(CASE WHEN l.TrangThaiPC = N'Vượt tiết' THEN 1 ELSE 0 END), 0) AS VuotTiet,
               ISNULL(SUM(l.SoTietYeuCau), 0) AS TietYeuCau,
               ISNULL(SUM(l.TietGC), 0) AS TietGiangChinh,
               ISNULL(SUM(l.TietTG), 0) AS TietTroGiang,
               CASE WHEN ISNULL(SUM(l.SoTietYeuCau), 0) = 0 THEN CAST(0.0 AS decimal(5,1))
                    ELSE CAST(CASE WHEN SUM(l.TietGC) * 100.0 / SUM(l.SoTietYeuCau) > 100.0 THEN 100.0
                                   ELSE SUM(l.TietGC) * 100.0 / SUM(l.SoTietYeuCau) END AS decimal(5,1)) END AS TyLePhanCong
        FROM dbo.BOMON AS bm
        JOIN dbo.KHOA AS k ON k.MaKhoa = bm.MaKhoa
        LEFT JOIN #LopPC AS l ON l.MaBM = bm.MaBM
        WHERE @VaiTro = N'Admin'
           OR (@VaiTro = N'Trưởng khoa' AND bm.MaKhoa = @MaKhoaND)
           OR (@VaiTro = N'Chủ nhiệm bộ môn' AND bm.MaBM = @MaBMND)
        GROUP BY bm.MaBM, bm.TenBM, k.TenKhoa
        ORDER BY bm.TenBM, bm.MaBM;

        SELECT l.MaLHP, l.TenLop, l.TenMH, bm.TenBM,
               hk.TenHK + N' (' + hk.NamHoc + N')' AS TenHK,
               l.SoTietYeuCau, l.TietGC AS TietGiangChinh,
               l.SoTietYeuCau - l.TietGC AS SoTietConLai,
               l.TrangThaiPC AS TrangThaiPhanCong
        FROM #LopPC AS l
        JOIN dbo.BOMON AS bm ON bm.MaBM = l.MaBM
        JOIN dbo.HOCKY AS hk ON hk.MaHK = l.MaHK
        WHERE l.TrangThaiPC IN (N'Chưa phân công', N'Thiếu tiết')
        ORDER BY hk.NgayBatDau DESC, l.MaLHP;
        COMMIT;
    END TRY
    BEGIN CATCH
        IF XACT_STATE() <> 0 ROLLBACK;
        THROW;
    END CATCH
END;
GO

CREATE OR ALTER PROCEDURE dbo.sp_ThongKeGioDay
    @MaND varchar(10), @LocHK varchar(10) = NULL,
    @LocKhoa varchar(10) = NULL, @LocBM varchar(20) = NULL, @LocGV varchar(10) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;
    BEGIN TRY
        BEGIN TRANSACTION;
        DECLARE @VaiTro nvarchar(30), @MaKhoaND varchar(10), @MaBMND varchar(20);
        SELECT @VaiTro = nd.VaiTro, @MaKhoaND = bm.MaKhoa, @MaBMND = gv.MaBM
        FROM dbo.NGUOIDUNG AS nd WITH (HOLDLOCK)
        LEFT JOIN dbo.GIAOVIEN AS gv ON gv.MaGV = nd.MaGV
        LEFT JOIN dbo.BOMON AS bm ON bm.MaBM = gv.MaBM
        WHERE nd.MaND = @MaND AND nd.TrangThai = N'Hoạt động' AND nd.VaiTro IN (N'Admin', N'Trưởng khoa', N'Chủ nhiệm bộ môn');
        IF @VaiTro IS NULL
            THROW 51001, N'Tài khoản không có quyền xem thống kê đào tạo.', 1;
        IF @VaiTro = N'Trưởng khoa'
        BEGIN
            IF @LocKhoa IS NOT NULL AND (@MaKhoaND IS NULL OR @LocKhoa <> @MaKhoaND)
                THROW 51001, N'Trưởng khoa chỉ được phép xem thống kê thuộc khoa của mình.', 1;
            SET @LocKhoa = ISNULL(@MaKhoaND, '');
        END
        ELSE IF @VaiTro = N'Chủ nhiệm bộ môn'
        BEGIN
            IF (@LocKhoa IS NOT NULL AND (@MaKhoaND IS NULL OR @LocKhoa <> @MaKhoaND))
               OR (@LocBM IS NOT NULL AND (@MaBMND IS NULL OR @LocBM <> @MaBMND))
                THROW 51001, N'Chủ nhiệm bộ môn chỉ được phép xem thống kê thuộc bộ môn của mình.', 1;
            SET @LocKhoa = ISNULL(@MaKhoaND, '');
            SET @LocBM = ISNULL(@MaBMND, '');
        END

        SELECT COUNT(*) AS TongGiaoVien,
               ISNULL(SUM(CASE WHEN ISNULL(gpc.TongTiet, 0) > 0 THEN 1 ELSE 0 END), 0) AS SoGiaoVienCoPhanCong,
               ISNULL(SUM(ISNULL(gpc.TietGC, 0)), 0) AS TongTietGiangChinh,
               ISNULL(SUM(ISNULL(gpc.TietTG, 0)), 0) AS TongTietTroGiang,
               ISNULL(SUM(ISNULL(gpc.TongTiet, 0)), 0) AS TongTiet,
               CASE WHEN COUNT(*) = 0 THEN CAST(0.0 AS decimal(10,1))
                    ELSE CAST(ISNULL(SUM(ISNULL(gpc.TongTiet, 0)), 0) * 1.0 / COUNT(*) AS decimal(10,1)) END AS TietTrungBinh
        FROM dbo.GIAOVIEN AS gv
        JOIN dbo.BOMON AS bm ON bm.MaBM = gv.MaBM
        LEFT JOIN (
            SELECT p.MaGV,
                   SUM(CASE WHEN p.VaiTro = N'Giảng chính' THEN p.SoTietPhanCong ELSE 0 END) AS TietGC,
                   SUM(CASE WHEN p.VaiTro = N'Trợ giảng' THEN p.SoTietPhanCong ELSE 0 END) AS TietTG,
                   SUM(p.SoTietPhanCong) AS TongTiet
            FROM dbo.PHANCONGGIANGDAY AS p
            JOIN dbo.LOPHOCPHAN AS hp ON hp.MaLHP = p.MaLHP
            WHERE p.TrangThai = N'Đã duyệt' AND hp.TrangThai <> N'Đã hủy'
              AND (@LocHK IS NULL OR hp.MaHK = @LocHK)
            GROUP BY p.MaGV
        ) AS gpc ON gpc.MaGV = gv.MaGV
        WHERE (@LocKhoa IS NULL OR bm.MaKhoa = @LocKhoa)
          AND (@LocBM IS NULL OR gv.MaBM = @LocBM)
          AND (@LocGV IS NULL OR gv.MaGV = @LocGV);

        SELECT bm.MaBM, bm.TenBM,
               COUNT(gv.MaGV) AS SoGiaoVien,
               ISNULL(SUM(ISNULL(gpc.TietGC, 0)), 0) AS TietGiangChinh,
               ISNULL(SUM(ISNULL(gpc.TietTG, 0)), 0) AS TietTroGiang,
               ISNULL(SUM(ISNULL(gpc.TongTiet, 0)), 0) AS TongTiet
        FROM dbo.BOMON AS bm
        LEFT JOIN dbo.GIAOVIEN AS gv ON gv.MaBM = bm.MaBM AND (@LocGV IS NULL OR gv.MaGV = @LocGV)
        LEFT JOIN (
            SELECT p.MaGV,
                   SUM(CASE WHEN p.VaiTro = N'Giảng chính' THEN p.SoTietPhanCong ELSE 0 END) AS TietGC,
                   SUM(CASE WHEN p.VaiTro = N'Trợ giảng' THEN p.SoTietPhanCong ELSE 0 END) AS TietTG,
                   SUM(p.SoTietPhanCong) AS TongTiet
            FROM dbo.PHANCONGGIANGDAY AS p
            JOIN dbo.LOPHOCPHAN AS hp ON hp.MaLHP = p.MaLHP
            WHERE p.TrangThai = N'Đã duyệt' AND hp.TrangThai <> N'Đã hủy'
              AND (@LocHK IS NULL OR hp.MaHK = @LocHK)
            GROUP BY p.MaGV
        ) AS gpc ON gpc.MaGV = gv.MaGV
        WHERE (@LocKhoa IS NULL OR bm.MaKhoa = @LocKhoa)
          AND (@LocBM IS NULL OR bm.MaBM = @LocBM)
        GROUP BY bm.MaBM, bm.TenBM
        ORDER BY TongTiet DESC, bm.MaBM;
        COMMIT;
    END TRY
    BEGIN CATCH
        IF XACT_STATE() <> 0 ROLLBACK;
        THROW;
    END CATCH
END;
GO
