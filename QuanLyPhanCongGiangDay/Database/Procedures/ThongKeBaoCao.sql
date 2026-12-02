SET QUOTED_IDENTIFIER ON;
SET ANSI_NULLS ON;
GO
CREATE OR ALTER PROCEDURE dbo.sp_ThongKe_ChonDuLieu
    @MaND varchar(10)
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
        IF @VaiTro = N'Trưởng khoa' AND @MaKhoaND IS NULL SET @MaKhoaND = '';
        IF @VaiTro = N'Chủ nhiệm bộ môn' BEGIN IF @MaKhoaND IS NULL SET @MaKhoaND = ''; IF @MaBMND IS NULL SET @MaBMND = ''; END
        SELECT MaHK, TenHK + N' (' + NamHoc + N')' AS HienThi FROM dbo.HOCKY ORDER BY NgayBatDau DESC, MaHK;
        SELECT MaKhoa, TenKhoa FROM dbo.KHOA WHERE @VaiTro = N'Admin' OR MaKhoa = @MaKhoaND ORDER BY TenKhoa, MaKhoa;
        SELECT MaBM, TenBM, MaKhoa FROM dbo.BOMON
        WHERE @VaiTro = N'Admin'
           OR (@VaiTro = N'Trưởng khoa' AND MaKhoa = @MaKhoaND)
           OR (@VaiTro = N'Chủ nhiệm bộ môn' AND MaBM = @MaBMND)
        ORDER BY TenBM, MaBM;
        SELECT gv.MaGV, gv.HoTen + N' (' + gv.MaGV + N')' AS HienThi
        FROM dbo.GIAOVIEN AS gv
        JOIN dbo.BOMON AS bm ON bm.MaBM = gv.MaBM
        WHERE @VaiTro = N'Admin'
           OR (@VaiTro = N'Trưởng khoa' AND bm.MaKhoa = @MaKhoaND)
           OR (@VaiTro = N'Chủ nhiệm bộ môn' AND gv.MaBM = @MaBMND)
        ORDER BY gv.HoTen, gv.MaGV;
        COMMIT;
    END TRY
    BEGIN CATCH
        IF XACT_STATE() <> 0 ROLLBACK;
        THROW;
    END CATCH
END;
GO

CREATE OR ALTER FUNCTION dbo.fn_KhoiLuongGiaoVien(@MaHK varchar(10))
RETURNS TABLE
AS
RETURN
(
    SELECT p.MaGV,
           COUNT(DISTINCT p.MaLHP) AS SoLop,
           SUM(CASE WHEN p.VaiTro = N'Giảng chính' THEN p.SoTietPhanCong ELSE 0 END) AS TietGiangChinh,
           SUM(CASE WHEN p.VaiTro = N'Trợ giảng' THEN p.SoTietPhanCong ELSE 0 END) AS TietTroGiang,
           SUM(p.SoTietPhanCong) AS TongTiet
    FROM dbo.PHANCONGGIANGDAY AS p
    JOIN dbo.LOPHOCPHAN AS hp ON hp.MaLHP = p.MaLHP
    WHERE p.TrangThai = N'Đã duyệt' AND hp.TrangThai <> N'Đã hủy' AND (@MaHK IS NULL OR hp.MaHK = @MaHK)
    GROUP BY p.MaGV
);
GO

CREATE OR ALTER PROCEDURE dbo.sp_ThongKe_LayTrang
    @MaND varchar(10), @LoaiBaoCao varchar(30), @LocHK varchar(10) = NULL,
    @LocKhoa varchar(10) = NULL, @LocBM varchar(20) = NULL, @LocGV varchar(10) = NULL,
    @Trang bigint, @CoTrang int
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
                THROW 51001, N'Trưởng khoa chỉ được phép xem báo cáo thuộc khoa của mình.', 1;
            SET @LocKhoa = ISNULL(@MaKhoaND, '');
        END
        ELSE IF @VaiTro = N'Chủ nhiệm bộ môn'
        BEGIN
            IF (@LocKhoa IS NOT NULL AND (@MaKhoaND IS NULL OR @LocKhoa <> @MaKhoaND))
               OR (@LocBM IS NOT NULL AND (@MaBMND IS NULL OR @LocBM <> @MaBMND))
                THROW 51001, N'Chủ nhiệm bộ môn chỉ được phép xem báo cáo thuộc bộ môn của mình.', 1;
            SET @LocKhoa = ISNULL(@MaKhoaND, '');
            SET @LocBM = ISNULL(@MaBMND, '');
        END
        IF @LoaiBaoCao NOT IN ('KhoiLuongGV', 'LopThieuTiet', 'SuDungPhong', 'GiaoVienTheoMon')
           OR @Trang < 1 OR @CoTrang NOT IN (20, 50, 100)
            THROW 51002, N'Loại báo cáo hoặc tham số phân trang không hợp lệ.', 1;

        DECLARE @Tong bigint = 0, @TrangCuoi bigint;
        IF @LoaiBaoCao = 'KhoiLuongGV'
        BEGIN
            SELECT @Tong = COUNT_BIG(*) FROM dbo.GIAOVIEN AS gv JOIN dbo.BOMON AS bm ON bm.MaBM = gv.MaBM
            WHERE (@LocKhoa IS NULL OR bm.MaKhoa = @LocKhoa) AND (@LocBM IS NULL OR gv.MaBM = @LocBM) AND (@LocGV IS NULL OR gv.MaGV = @LocGV);
            SET @TrangCuoi = CASE WHEN @Tong = 0 THEN 1 ELSE (@Tong - 1) / @CoTrang + 1 END;
            IF @Trang > @TrangCuoi SET @Trang = @TrangCuoi;
            SELECT @Tong AS Tong, @Trang AS Trang;
            SELECT gv.MaGV, gv.HoTen, ISNULL(gv.HocVi, N'') AS HocVi, bm.TenBM, gv.TrangThai,
                   ISNULL(pc.SoLop, 0) AS SoLop,
                   ISNULL(pc.TietGiangChinh, 0) AS TietGiangChinh,
                   ISNULL(pc.TietTroGiang, 0) AS TietTroGiang,
                   ISNULL(pc.TongTiet, 0) AS TongTiet, gv.DinhMucTiet
            FROM dbo.GIAOVIEN AS gv
            JOIN dbo.BOMON AS bm ON bm.MaBM = gv.MaBM
            LEFT JOIN dbo.fn_KhoiLuongGiaoVien(@LocHK) AS pc ON pc.MaGV = gv.MaGV
            WHERE (@LocKhoa IS NULL OR bm.MaKhoa = @LocKhoa) AND (@LocBM IS NULL OR gv.MaBM = @LocBM) AND (@LocGV IS NULL OR gv.MaGV = @LocGV)
            ORDER BY TongTiet DESC, gv.MaGV
            OFFSET ((@Trang - 1) * @CoTrang) ROWS FETCH NEXT @CoTrang ROWS ONLY;
        END
        ELSE IF @LoaiBaoCao = 'LopThieuTiet'
        BEGIN
            CREATE TABLE #PcLop (
                MaLHP varchar(15) COLLATE DATABASE_DEFAULT NOT NULL PRIMARY KEY,
                TietGC int NOT NULL, TietTG int NOT NULL, SoDong int NOT NULL
            );
            INSERT INTO #PcLop (MaLHP, TietGC, TietTG, SoDong)
            SELECT p.MaLHP,
                   SUM(CASE WHEN p.VaiTro = N'Giảng chính' THEN p.SoTietPhanCong ELSE 0 END),
                   SUM(CASE WHEN p.VaiTro = N'Trợ giảng' THEN p.SoTietPhanCong ELSE 0 END),
                   COUNT(*)
            FROM dbo.PHANCONGGIANGDAY AS p
            WHERE p.TrangThai = N'Đã duyệt'
            GROUP BY p.MaLHP;

            SELECT hp.MaLHP, hp.TenLop, mh.TenMH, bm.TenBM, hk.TenHK + N' (' + hk.NamHoc + N')' AS TenHK,
                   ISNULL(mh.TongSoTiet, mh.SoTietLT + mh.SoTietTH) AS SoTietYeuCau,
                   ISNULL(pc.TietGC, 0) AS TietGiangChinh, ISNULL(pc.TietTG, 0) AS TietTroGiang,
                   ISNULL(mh.TongSoTiet, mh.SoTietLT + mh.SoTietTH) - ISNULL(pc.TietGC, 0) AS SoTietConLai,
                   CASE WHEN ISNULL(pc.SoDong, 0) = 0 THEN N'Chưa phân công' ELSE N'Thiếu tiết' END AS TrangThaiPhanCong
            INTO #LopThieu
            FROM dbo.LOPHOCPHAN AS hp
            JOIN dbo.MONHOC AS mh ON mh.MaMH = hp.MaMH
            JOIN dbo.BOMON AS bm ON bm.MaBM = mh.MaBM
            JOIN dbo.HOCKY AS hk ON hk.MaHK = hp.MaHK
            LEFT JOIN #PcLop AS pc ON pc.MaLHP = hp.MaLHP
            WHERE hp.TrangThai <> N'Đã hủy' AND (@LocHK IS NULL OR hp.MaHK = @LocHK)
              AND (@LocKhoa IS NULL OR bm.MaKhoa = @LocKhoa) AND (@LocBM IS NULL OR mh.MaBM = @LocBM)
              AND (ISNULL(pc.SoDong, 0) = 0 OR ISNULL(pc.TietGC, 0) < ISNULL(mh.TongSoTiet, mh.SoTietLT + mh.SoTietTH));

            SELECT @Tong = COUNT_BIG(*) FROM #LopThieu;
            SET @TrangCuoi = CASE WHEN @Tong = 0 THEN 1 ELSE (@Tong - 1) / @CoTrang + 1 END;
            IF @Trang > @TrangCuoi SET @Trang = @TrangCuoi;
            SELECT @Tong AS Tong, @Trang AS Trang;
            SELECT MaLHP, TenLop, TenMH, TenBM, TenHK, SoTietYeuCau, TietGiangChinh, TietTroGiang, SoTietConLai, TrangThaiPhanCong
            FROM #LopThieu
            ORDER BY SoTietConLai DESC, MaLHP
            OFFSET ((@Trang - 1) * @CoTrang) ROWS FETCH NEXT @CoTrang ROWS ONLY;
        END
        ELSE IF @LoaiBaoCao = 'SuDungPhong'
        BEGIN
            SELECT @Tong = COUNT_BIG(*) FROM dbo.PHONGHOC;
            SET @TrangCuoi = CASE WHEN @Tong = 0 THEN 1 ELSE (@Tong - 1) / @CoTrang + 1 END;
            IF @Trang > @TrangCuoi SET @Trang = @TrangCuoi;
            SELECT @Tong AS Tong, @Trang AS Trang;
            SELECT ph.MaPhong, ph.TenPhong, ISNULL(ph.Toa, N'') AS Toa, ph.SucChua,
                   ISNULL(lg.SoBuoiHoatDong, 0) AS SoBuoiHoatDong,
                   ISNULL(lg.TongSoTietLich, 0) AS TongSoTietLich,
                   ISNULL(lg.SoBuoiNghi, 0) AS SoBuoiNghi
            FROM dbo.PHONGHOC AS ph
            LEFT JOIN (
                SELECT l.MaPhong,
                       SUM(CASE WHEN l.TrangThai <> N'Nghỉ' THEN 1 ELSE 0 END) AS SoBuoiHoatDong,
                       SUM(CASE WHEN l.TrangThai <> N'Nghỉ' THEN ISNULL(l.SoTiet, l.TietKetThuc - l.TietBatDau + 1) ELSE 0 END) AS TongSoTietLich,
                       SUM(CASE WHEN l.TrangThai = N'Nghỉ' THEN 1 ELSE 0 END) AS SoBuoiNghi
                FROM dbo.LICHGIANGDAY AS l
                JOIN dbo.LOPHOCPHAN AS hp ON hp.MaLHP = l.MaLHP
                JOIN dbo.MONHOC AS mh ON mh.MaMH = hp.MaMH
                JOIN dbo.BOMON AS bm ON bm.MaBM = mh.MaBM
                WHERE (@LocHK IS NULL OR hp.MaHK = @LocHK) AND (@LocKhoa IS NULL OR bm.MaKhoa = @LocKhoa) AND (@LocBM IS NULL OR mh.MaBM = @LocBM)
                GROUP BY l.MaPhong
            ) AS lg ON lg.MaPhong = ph.MaPhong
            ORDER BY TongSoTietLich DESC, ph.MaPhong
            OFFSET ((@Trang - 1) * @CoTrang) ROWS FETCH NEXT @CoTrang ROWS ONLY;
        END
        ELSE
        BEGIN
            SELECT @Tong = COUNT_BIG(*) FROM dbo.MONHOC AS mh JOIN dbo.BOMON AS bm ON bm.MaBM = mh.MaBM
            WHERE (@LocKhoa IS NULL OR bm.MaKhoa = @LocKhoa) AND (@LocBM IS NULL OR mh.MaBM = @LocBM);
            SET @TrangCuoi = CASE WHEN @Tong = 0 THEN 1 ELSE (@Tong - 1) / @CoTrang + 1 END;
            IF @Trang > @TrangCuoi SET @Trang = @TrangCuoi;
            SELECT @Tong AS Tong, @Trang AS Trang;

            CREATE TABLE #TrangMon (
                MaMH varchar(10) COLLATE DATABASE_DEFAULT NOT NULL PRIMARY KEY,
                TenMH nvarchar(150) COLLATE DATABASE_DEFAULT NOT NULL,
                TenBM nvarchar(100) COLLATE DATABASE_DEFAULT NOT NULL
            );
            INSERT INTO #TrangMon (MaMH, TenMH, TenBM)
            SELECT mh.MaMH, mh.TenMH, bm.TenBM
            FROM dbo.MONHOC AS mh
            JOIN dbo.BOMON AS bm ON bm.MaBM = mh.MaBM
            WHERE (@LocKhoa IS NULL OR bm.MaKhoa = @LocKhoa) AND (@LocBM IS NULL OR mh.MaBM = @LocBM)
            ORDER BY mh.TenMH, mh.MaMH
            OFFSET ((@Trang - 1) * @CoTrang) ROWS FETCH NEXT @CoTrang ROWS ONLY;

            CREATE TABLE #MonThongKe (
                MaMH varchar(10) COLLATE DATABASE_DEFAULT NOT NULL PRIMARY KEY,
                SoLop int NOT NULL, SoGiaoVien int NOT NULL, TietGiangChinh int NOT NULL, TietTroGiang int NOT NULL
            );
            INSERT INTO #MonThongKe (MaMH, SoLop, SoGiaoVien, TietGiangChinh, TietTroGiang)
            SELECT m.MaMH,
                   COUNT(DISTINCT hp.MaLHP),
                   COUNT(DISTINCT CASE WHEN p.MaPC IS NOT NULL THEN p.MaGV END),
                   ISNULL(SUM(CASE WHEN p.VaiTro = N'Giảng chính' THEN p.SoTietPhanCong ELSE 0 END), 0),
                   ISNULL(SUM(CASE WHEN p.VaiTro = N'Trợ giảng' THEN p.SoTietPhanCong ELSE 0 END), 0)
            FROM #TrangMon AS m
            LEFT JOIN dbo.LOPHOCPHAN AS hp ON hp.MaMH = m.MaMH AND hp.TrangThai <> N'Đã hủy' AND (@LocHK IS NULL OR hp.MaHK = @LocHK)
            LEFT JOIN dbo.PHANCONGGIANGDAY AS p ON p.MaLHP = hp.MaLHP AND p.TrangThai = N'Đã duyệt' AND (@LocGV IS NULL OR p.MaGV = @LocGV)
            GROUP BY m.MaMH;

            SELECT m.MaMH, m.TenMH, m.TenBM, tk.SoLop, tk.SoGiaoVien, tk.TietGiangChinh, tk.TietTroGiang,
                   ISNULL(ds.DanhSachGiaoVien, N'') AS DanhSachGiaoVien
            FROM #TrangMon AS m
            JOIN #MonThongKe AS tk ON tk.MaMH = m.MaMH
            LEFT JOIN (
                SELECT x.MaMH, STRING_AGG(CAST(x.HoTen AS nvarchar(max)), N', ') AS DanhSachGiaoVien
                FROM (
                    SELECT DISTINCT hp2.MaMH, gv.HoTen
                    FROM #TrangMon AS m2
                    JOIN dbo.LOPHOCPHAN AS hp2 ON hp2.MaMH = m2.MaMH AND hp2.TrangThai <> N'Đã hủy' AND (@LocHK IS NULL OR hp2.MaHK = @LocHK)
                    JOIN dbo.PHANCONGGIANGDAY AS pc2 ON pc2.MaLHP = hp2.MaLHP AND pc2.TrangThai = N'Đã duyệt' AND (@LocGV IS NULL OR pc2.MaGV = @LocGV)
                    JOIN dbo.GIAOVIEN AS gv ON gv.MaGV = pc2.MaGV
                ) AS x
                GROUP BY x.MaMH
            ) AS ds ON ds.MaMH = m.MaMH
            ORDER BY m.TenMH, m.MaMH;
        END
        COMMIT;
    END TRY
    BEGIN CATCH
        IF XACT_STATE() <> 0 ROLLBACK;
        THROW;
    END CATCH
END;
GO
