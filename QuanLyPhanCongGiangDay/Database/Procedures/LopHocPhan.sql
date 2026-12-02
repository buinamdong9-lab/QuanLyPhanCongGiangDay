SET QUOTED_IDENTIFIER ON;
SET ANSI_NULLS ON;
GO
CREATE OR ALTER PROCEDURE dbo.sp_LopHocPhan_LayTrang
    @MaND varchar(10), @TuTim nvarchar(100), @LocHK varchar(10) = NULL, @LocMH varchar(10) = NULL,
    @LocTrangThai nvarchar(40) = NULL, @Trang bigint, @CoTrang int, @LocBM varchar(20) = NULL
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
            THROW 51001, N'Tài khoản không có quyền quản lý lớp học phần.', 1;
        IF @VaiTroND = N'Trưởng khoa' AND @MaKhoaND IS NULL
            THROW 51001, N'Tài khoản Trưởng khoa chưa được gán vào khoa hợp lệ.', 1;
        IF @Trang < 1 OR @CoTrang NOT IN (20, 50, 100)
            THROW 51002, N'Tham số trang không hợp lệ.', 1;
        DECLARE @Tong bigint, @TrangCuoi bigint;
        SELECT @Tong = COUNT_BIG(*)
        FROM dbo.LOPHOCPHAN AS hp
        JOIN dbo.MONHOC AS mh ON mh.MaMH = hp.MaMH
        JOIN dbo.BOMON AS bm ON bm.MaBM = mh.MaBM
        WHERE (@VaiTroND = N'Admin' OR bm.MaKhoa = @MaKhoaND)
          AND (@LocHK IS NULL OR hp.MaHK = @LocHK)
          AND (@LocBM IS NULL OR mh.MaBM = @LocBM)
          AND (@LocMH IS NULL OR hp.MaMH = @LocMH)
          AND (@LocTrangThai IS NULL OR hp.TrangThai = @LocTrangThai)
          AND (@TuTim = N'' OR CHARINDEX(@TuTim, hp.MaLHP) > 0 OR CHARINDEX(@TuTim, hp.TenLop) > 0
               OR CHARINDEX(@TuTim, mh.TenMH) > 0 OR CHARINDEX(@TuTim, bm.TenBM) > 0);
        SET @TrangCuoi = CASE WHEN @Tong = 0 THEN 1 ELSE (@Tong - 1) / @CoTrang + 1 END;
        IF @Trang > @TrangCuoi SET @Trang = @TrangCuoi;
        SELECT @Tong AS Tong, @Trang AS Trang;
        SELECT hp.MaLHP, hp.TenLop, hp.SiSoToiDa, hp.TrangThai, hp.MaMH, mh.TenMH, hp.MaHK,
               hk.TenHK + N' (' + hk.NamHoc + N')' AS TenHK,
               ISNULL(g.TongSiSo, 0) AS TongSiSoGhep, ISNULL(g.SoLop, 0) AS SoLopGhep,
               mh.MaBM, bm.TenBM, bm.MaKhoa, k.TenKhoa
        FROM dbo.LOPHOCPHAN AS hp
        JOIN dbo.MONHOC AS mh ON mh.MaMH = hp.MaMH
        JOIN dbo.BOMON AS bm ON bm.MaBM = mh.MaBM
        JOIN dbo.KHOA AS k ON k.MaKhoa = bm.MaKhoa
        JOIN dbo.HOCKY AS hk ON hk.MaHK = hp.MaHK
        OUTER APPLY (
            SELECT SUM(lcn.SiSo) AS TongSiSo, COUNT(*) AS SoLop
            FROM dbo.LHP_LCN AS gl
            JOIN dbo.LOPCHUYENNGANH AS lcn ON lcn.MaLCN = gl.MaLCN
            WHERE gl.MaLHP = hp.MaLHP
        ) AS g
        WHERE (@VaiTroND = N'Admin' OR bm.MaKhoa = @MaKhoaND)
          AND (@LocHK IS NULL OR hp.MaHK = @LocHK)
          AND (@LocBM IS NULL OR mh.MaBM = @LocBM)
          AND (@LocMH IS NULL OR hp.MaMH = @LocMH)
          AND (@LocTrangThai IS NULL OR hp.TrangThai = @LocTrangThai)
          AND (@TuTim = N'' OR CHARINDEX(@TuTim, hp.MaLHP) > 0 OR CHARINDEX(@TuTim, hp.TenLop) > 0
               OR CHARINDEX(@TuTim, mh.TenMH) > 0 OR CHARINDEX(@TuTim, bm.TenBM) > 0)
        ORDER BY hk.NgayBatDau DESC, hp.MaLHP
        OFFSET ((@Trang - 1) * @CoTrang) ROWS FETCH NEXT @CoTrang ROWS ONLY;
        COMMIT;
    END TRY
    BEGIN CATCH
        IF XACT_STATE() <> 0 ROLLBACK;
        THROW;
    END CATCH
END;
GO

CREATE OR ALTER PROCEDURE dbo.sp_LopHocPhan_LayTheoMa
    @MaND varchar(10), @MaLHP varchar(15)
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
            THROW 51001, N'Tài khoản không có quyền quản lý lớp học phần.', 1;
        IF @VaiTroND = N'Trưởng khoa' AND @MaKhoaND IS NULL
            THROW 51001, N'Tài khoản Trưởng khoa chưa được gán vào khoa hợp lệ.', 1;
        SELECT hp.MaLHP, hp.TenLop, hp.SiSoToiDa, hp.TrangThai, hp.MaMH, mh.TenMH, hp.MaHK,
               hk.TenHK + N' (' + hk.NamHoc + N')' AS TenHK,
               ISNULL(g.TongSiSo, 0) AS TongSiSoGhep, ISNULL(g.SoLop, 0) AS SoLopGhep,
               mh.MaBM, bm.TenBM, bm.MaKhoa, k.TenKhoa
        FROM dbo.LOPHOCPHAN AS hp
        JOIN dbo.MONHOC AS mh ON mh.MaMH = hp.MaMH
        JOIN dbo.BOMON AS bm ON bm.MaBM = mh.MaBM
        JOIN dbo.KHOA AS k ON k.MaKhoa = bm.MaKhoa
        JOIN dbo.HOCKY AS hk ON hk.MaHK = hp.MaHK
        OUTER APPLY (
            SELECT SUM(lcn.SiSo) AS TongSiSo, COUNT(*) AS SoLop
            FROM dbo.LHP_LCN AS gl
            JOIN dbo.LOPCHUYENNGANH AS lcn ON lcn.MaLCN = gl.MaLCN
            WHERE gl.MaLHP = hp.MaLHP
        ) AS g
        WHERE hp.MaLHP = @MaLHP AND (@VaiTroND = N'Admin' OR bm.MaKhoa = @MaKhoaND);
        SELECT lcn.MaLCN, lcn.TenLCN, lcn.KhoaHoc, lcn.SiSo, lcn.MaBM, bm.TenBM
        FROM dbo.LHP_LCN AS gl
        JOIN dbo.LOPCHUYENNGANH AS lcn ON lcn.MaLCN = gl.MaLCN
        JOIN dbo.BOMON AS bm ON bm.MaBM = lcn.MaBM
        JOIN dbo.LOPHOCPHAN AS hp ON hp.MaLHP = gl.MaLHP
        JOIN dbo.MONHOC AS mh ON mh.MaMH = hp.MaMH
        JOIN dbo.BOMON AS bmMh ON bmMh.MaBM = mh.MaBM
        WHERE gl.MaLHP = @MaLHP AND (@VaiTroND = N'Admin' OR bmMh.MaKhoa = @MaKhoaND)
        ORDER BY lcn.MaLCN;
        COMMIT;
    END TRY
    BEGIN CATCH
        IF XACT_STATE() <> 0 ROLLBACK;
        THROW;
    END CATCH
END;
GO

CREATE OR ALTER PROCEDURE dbo.sp_LopHocPhan_ChonDuLieu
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
            THROW 51001, N'Tài khoản không có quyền quản lý lớp học phần.', 1;
        IF @VaiTroND = N'Trưởng khoa' AND @MaKhoaND IS NULL
            THROW 51001, N'Tài khoản Trưởng khoa chưa được gán vào khoa hợp lệ.', 1;
        SELECT mh.MaMH, mh.TenMH, mh.MaBM, bm.TenBM, k.TenKhoa
        FROM dbo.MONHOC AS mh
        JOIN dbo.BOMON AS bm ON bm.MaBM = mh.MaBM
        JOIN dbo.KHOA AS k ON k.MaKhoa = bm.MaKhoa
        WHERE @VaiTroND = N'Admin' OR bm.MaKhoa = @MaKhoaND
        ORDER BY mh.TenMH, mh.MaMH;
        SELECT MaHK, TenHK + N' (' + NamHoc + N')' AS HienThi FROM dbo.HOCKY ORDER BY NgayBatDau DESC, MaHK;
        SELECT lcn.MaLCN, lcn.TenLCN, lcn.KhoaHoc, lcn.SiSo, lcn.MaBM, bm.TenBM
        FROM dbo.LOPCHUYENNGANH AS lcn JOIN dbo.BOMON AS bm ON bm.MaBM = lcn.MaBM
        ORDER BY lcn.MaLCN;
        SELECT bm.MaBM, bm.TenBM, k.TenKhoa
        FROM dbo.BOMON AS bm
        JOIN dbo.KHOA AS k ON k.MaKhoa = bm.MaKhoa
        WHERE @VaiTroND = N'Admin' OR bm.MaKhoa = @MaKhoaND
        ORDER BY bm.TenBM, bm.MaBM;
        COMMIT;
    END TRY
    BEGIN CATCH
        IF XACT_STATE() <> 0 ROLLBACK;
        THROW;
    END CATCH
END;
GO

CREATE OR ALTER PROCEDURE dbo.sp_LopHocPhan_Them
    @MaND varchar(10), @MaLHP varchar(15), @TenLop nvarchar(200), @SiSoToiDa int,
    @TrangThai nvarchar(40), @MaMH varchar(10), @MaHK varchar(10), @MaLcnJson nvarchar(max)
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
            THROW 51001, N'Tài khoản không có quyền quản lý lớp học phần.', 1;
        IF @VaiTroND = N'Trưởng khoa' AND (@MaKhoaND IS NULL OR NOT EXISTS (
            SELECT 1 FROM dbo.MONHOC AS mh WITH (HOLDLOCK)
            JOIN dbo.BOMON AS bm WITH (HOLDLOCK) ON bm.MaBM = mh.MaBM
            WHERE mh.MaMH = @MaMH AND bm.MaKhoa = @MaKhoaND))
            THROW 51001, N'Trưởng khoa chỉ được thêm lớp học phần cho môn học thuộc khoa mình.', 1;
        IF @MaLcnJson IS NULL OR ISJSON(@MaLcnJson) <> 1
            THROW 51002, N'Danh sách lớp ghép không hợp lệ.', 1;
        DECLARE @Moi TABLE (MaLCN varchar(15) NOT NULL PRIMARY KEY);
        DECLARE @DemJson int = 0;
        SELECT @DemJson = COUNT(*) FROM OPENJSON(@MaLcnJson);
        INSERT @Moi (MaLCN) SELECT DISTINCT CAST([value] AS varchar(15)) FROM OPENJSON(@MaLcnJson);
        IF @@ROWCOUNT <> @DemJson THROW 51004, N'Không được ghép trùng lớp chuyên ngành.', 1;
        DECLARE @SoTonTai int = 0, @TongMoi int = 0;
        SELECT @SoTonTai = COUNT(*), @TongMoi = ISNULL(SUM(lcn.SiSo), 0)
        FROM @Moi AS m JOIN dbo.LOPCHUYENNGANH AS lcn WITH (UPDLOCK, HOLDLOCK) ON lcn.MaLCN = m.MaLCN;
        IF @SoTonTai <> @DemJson THROW 51006, N'Có lớp chuyên ngành đã chọn không còn tồn tại.', 1;
        IF @TongMoi > @SiSoToiDa
        BEGIN
            DECLARE @LoiSiSo nvarchar(200) = N'Tổng sĩ số ghép (' + CAST(@TongMoi AS nvarchar(10))
                + N') vượt sĩ số tối đa (' + CAST(@SiSoToiDa AS nvarchar(10)) + N').';
            THROW 51004, @LoiSiSo, 1;
        END
        INSERT dbo.LOPHOCPHAN (MaLHP, TenLop, SiSoToiDa, TrangThai, MaMH, MaHK)
        VALUES (@MaLHP, @TenLop, @SiSoToiDa, @TrangThai, @MaMH, @MaHK);
        INSERT dbo.LHP_LCN (MaLHP, MaLCN) SELECT @MaLHP, MaLCN FROM @Moi;
        COMMIT;
    END TRY
    BEGIN CATCH
        IF XACT_STATE() <> 0 ROLLBACK;
        THROW;
    END CATCH
END;
GO

CREATE OR ALTER PROCEDURE dbo.sp_LopHocPhan_Sua
    @MaND varchar(10), @MaLHP varchar(15), @TenLop nvarchar(200), @SiSoToiDa int,
    @TrangThai nvarchar(40), @MaMH varchar(10), @MaHK varchar(10), @MaLcnJson nvarchar(max),
    @TenLopCu nvarchar(200), @SiSoToiDaCu int, @TrangThaiCu nvarchar(40),
    @MaMHCu varchar(10), @MaHKCu varchar(10), @MaLcnCuJson nvarchar(max)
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
            THROW 51001, N'Tài khoản không có quyền quản lý lớp học phần.', 1;
        IF @VaiTroND = N'Trưởng khoa' AND (@MaKhoaND IS NULL
            OR NOT EXISTS (SELECT 1 FROM dbo.MONHOC AS mh WITH (HOLDLOCK) JOIN dbo.BOMON AS bm WITH (HOLDLOCK) ON bm.MaBM = mh.MaBM WHERE mh.MaMH = @MaMHCu AND bm.MaKhoa = @MaKhoaND)
            OR NOT EXISTS (SELECT 1 FROM dbo.MONHOC AS mh WITH (HOLDLOCK) JOIN dbo.BOMON AS bm WITH (HOLDLOCK) ON bm.MaBM = mh.MaBM WHERE mh.MaMH = @MaMH AND bm.MaKhoa = @MaKhoaND))
            THROW 51001, N'Trưởng khoa chỉ được sửa lớp học phần thuộc khoa mình.', 1;
        IF @MaLcnJson IS NULL OR ISJSON(@MaLcnJson) <> 1 OR @MaLcnCuJson IS NULL OR ISJSON(@MaLcnCuJson) <> 1
            THROW 51002, N'Danh sách lớp ghép không hợp lệ.', 1;
        UPDATE dbo.LOPHOCPHAN
        SET TenLop = @TenLop, SiSoToiDa = @SiSoToiDa, TrangThai = @TrangThai, MaMH = @MaMH, MaHK = @MaHK
        WHERE MaLHP = @MaLHP
          AND (@VaiTroND = N'Admin' OR EXISTS (
              SELECT 1 FROM dbo.MONHOC AS mh JOIN dbo.BOMON AS bm ON bm.MaBM = mh.MaBM
              WHERE mh.MaMH = dbo.LOPHOCPHAN.MaMH AND bm.MaKhoa = @MaKhoaND))
          AND NOT EXISTS (SELECT TenLop, SiSoToiDa, TrangThai, MaMH, MaHK EXCEPT SELECT @TenLopCu, @SiSoToiDaCu, @TrangThaiCu, @MaMHCu, @MaHKCu);
        IF @@ROWCOUNT = 0 THROW 51003, N'Lớp học phần đã thay đổi hoặc đã bị xóa. Hãy tải lại.', 1;

        DECLARE @Cu TABLE (MaLCN varchar(15) NOT NULL PRIMARY KEY);
        INSERT @Cu (MaLCN) SELECT DISTINCT CAST([value] AS varchar(15)) FROM OPENJSON(@MaLcnCuJson);
        IF EXISTS (SELECT MaLCN FROM dbo.LHP_LCN WITH (UPDLOCK, HOLDLOCK) WHERE MaLHP = @MaLHP EXCEPT SELECT MaLCN FROM @Cu)
           OR EXISTS (SELECT MaLCN FROM @Cu EXCEPT SELECT MaLCN FROM dbo.LHP_LCN WITH (UPDLOCK, HOLDLOCK) WHERE MaLHP = @MaLHP)
            THROW 51003, N'Tập lớp ghép của lớp học phần đã thay đổi. Hãy tải lại.', 1;

        DECLARE @Moi TABLE (MaLCN varchar(15) NOT NULL PRIMARY KEY);
        DECLARE @DemJson int = 0;
        SELECT @DemJson = COUNT(*) FROM OPENJSON(@MaLcnJson);
        INSERT @Moi (MaLCN) SELECT DISTINCT CAST([value] AS varchar(15)) FROM OPENJSON(@MaLcnJson);
        IF @@ROWCOUNT <> @DemJson THROW 51004, N'Không được ghép trùng lớp chuyên ngành.', 1;

        DECLARE @SoTonTai int = 0, @TongMoi int = 0, @TongCu int = 0;
        SELECT @TongCu = ISNULL(SUM(lcn.SiSo), 0)
        FROM @Cu AS c JOIN dbo.LOPCHUYENNGANH AS lcn WITH (HOLDLOCK) ON lcn.MaLCN = c.MaLCN;
        SELECT @SoTonTai = COUNT(*), @TongMoi = ISNULL(SUM(lcn.SiSo), 0)
        FROM @Moi AS m JOIN dbo.LOPCHUYENNGANH AS lcn WITH (UPDLOCK, HOLDLOCK) ON lcn.MaLCN = m.MaLCN;
        IF @SoTonTai <> @DemJson THROW 51006, N'Có lớp chuyên ngành đã chọn không còn tồn tại.', 1;
        IF @TongMoi > @SiSoToiDa
        BEGIN
            DECLARE @LoiSiSo nvarchar(200) = N'Tổng sĩ số ghép (' + CAST(@TongMoi AS nvarchar(10))
                + N') vượt sĩ số tối đa (' + CAST(@SiSoToiDa AS nvarchar(10)) + N').';
            THROW 51004, @LoiSiSo, 1;
        END

        DELETE FROM dbo.LHP_LCN WHERE MaLHP = @MaLHP;
        INSERT dbo.LHP_LCN (MaLHP, MaLCN) SELECT @MaLHP, MaLCN FROM @Moi;

        IF @MaHK <> @MaHKCu
        BEGIN
            DECLARE @NgayNgoai date;
            SELECT TOP (1) @NgayNgoai = l.NgayHoc
            FROM dbo.LICHGIANGDAY AS l WITH (HOLDLOCK)
            JOIN dbo.HOCKY AS hk WITH (HOLDLOCK) ON hk.MaHK = @MaHK
            WHERE l.MaLHP = @MaLHP AND (l.NgayHoc < hk.NgayBatDau OR l.NgayHoc > hk.NgayKetThuc)
            ORDER BY l.NgayHoc, l.TietBatDau;
            IF @NgayNgoai IS NOT NULL
            BEGIN
                DECLARE @LoiHK nvarchar(200) = N'Buổi học ngày ' + CONVERT(nvarchar(10), @NgayNgoai, 103)
                    + N' nằm ngoài khoảng ngày của học kỳ mới.';
                THROW 51006, @LoiHK, 1;
            END
        END

        DECLARE @SiSoCu int = CASE WHEN EXISTS (SELECT 1 FROM @Cu) THEN @TongCu ELSE @SiSoToiDaCu END;
        DECLARE @SiSoMoi int = CASE WHEN @DemJson > 0 THEN @TongMoi ELSE @SiSoToiDa END;
        IF @SiSoMoi > @SiSoCu
        BEGIN
            DECLARE @MaPhong varchar(10), @NgayPhong date, @SucChua int;
            SELECT TOP (1) @MaPhong = p.MaPhong, @NgayPhong = l.NgayHoc, @SucChua = p.SucChua
            FROM dbo.LICHGIANGDAY AS l WITH (HOLDLOCK)
            JOIN dbo.PHONGHOC AS p WITH (HOLDLOCK) ON p.MaPhong = l.MaPhong
            WHERE l.MaLHP = @MaLHP AND @SiSoMoi > p.SucChua
            ORDER BY l.NgayHoc, l.TietBatDau, l.MaLich;
            IF @MaPhong IS NOT NULL
            BEGIN
                DECLARE @LoiPhong nvarchar(220) = N'Sĩ số mới (' + CAST(@SiSoMoi AS nvarchar(10))
                    + N') vượt sức chứa phòng ' + @MaPhong + N' (' + CAST(@SucChua AS nvarchar(10))
                    + N' chỗ, buổi ngày ' + CONVERT(nvarchar(10), @NgayPhong, 103) + N').';
                THROW 51005, @LoiPhong, 1;
            END
        END

        DECLARE @LcnTrung varchar(15), @LhpTrung varchar(15), @NgayTrung date, @TuTrung tinyint, @DenTrung tinyint;
        SELECT TOP (1) @LcnTrung = g2.MaLCN, @LhpTrung = l2.MaLHP, @NgayTrung = l1.NgayHoc,
                       @TuTrung = l1.TietBatDau, @DenTrung = l1.TietKetThuc
        FROM @Moi AS m
        JOIN dbo.LICHGIANGDAY AS l1 WITH (HOLDLOCK) ON l1.MaLHP = @MaLHP
        JOIN dbo.LHP_LCN AS g2 WITH (HOLDLOCK) ON g2.MaLCN = m.MaLCN AND g2.MaLHP <> @MaLHP
        JOIN dbo.LICHGIANGDAY AS l2 WITH (HOLDLOCK) ON l2.MaLHP = g2.MaLHP
            AND l2.NgayHoc = l1.NgayHoc AND l1.TietBatDau <= l2.TietKetThuc AND l2.TietBatDau <= l1.TietKetThuc
        WHERE NOT EXISTS (SELECT 1 FROM @Cu AS c WHERE c.MaLCN = m.MaLCN)
        ORDER BY l1.NgayHoc, l1.TietBatDau, l1.MaLich;
        IF @LcnTrung IS NOT NULL
        BEGIN
            DECLARE @LoiTrung nvarchar(250) = N'Lớp ghép mới ' + @LcnTrung + N' bị trùng lịch với ' + @LhpTrung
                + N' ngày ' + CONVERT(nvarchar(10), @NgayTrung, 103) + N' (tiết '
                + CAST(@TuTrung AS nvarchar(5)) + N'-' + CAST(@DenTrung AS nvarchar(5)) + N').';
            THROW 51005, @LoiTrung, 1;
        END
        COMMIT;
    END TRY
    BEGIN CATCH
        IF XACT_STATE() <> 0 ROLLBACK;
        THROW;
    END CATCH
END;
GO

CREATE OR ALTER PROCEDURE dbo.sp_LopHocPhan_Xoa
    @MaND varchar(10), @MaLHP varchar(15),
    @TenLopCu nvarchar(200), @SiSoToiDaCu int, @TrangThaiCu nvarchar(40),
    @MaMHCu varchar(10), @MaHKCu varchar(10), @MaLcnCuJson nvarchar(max)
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
            THROW 51001, N'Tài khoản không có quyền quản lý lớp học phần.', 1;
        IF @VaiTroND = N'Trưởng khoa' AND (@MaKhoaND IS NULL OR NOT EXISTS (
            SELECT 1 FROM dbo.MONHOC AS mh WITH (HOLDLOCK) JOIN dbo.BOMON AS bm WITH (HOLDLOCK) ON bm.MaBM = mh.MaBM
            WHERE mh.MaMH = @MaMHCu AND bm.MaKhoa = @MaKhoaND))
            THROW 51001, N'Trưởng khoa chỉ được xóa lớp học phần thuộc khoa mình.', 1;
        IF @MaLcnCuJson IS NULL OR ISJSON(@MaLcnCuJson) <> 1
            THROW 51002, N'Danh sách lớp ghép không hợp lệ.', 1;
        DECLARE @Cu TABLE (MaLCN varchar(15) NOT NULL PRIMARY KEY);
        INSERT @Cu (MaLCN) SELECT DISTINCT CAST([value] AS varchar(15)) FROM OPENJSON(@MaLcnCuJson);
        IF EXISTS (SELECT MaLCN FROM dbo.LHP_LCN WITH (UPDLOCK, HOLDLOCK) WHERE MaLHP = @MaLHP EXCEPT SELECT MaLCN FROM @Cu)
           OR EXISTS (SELECT MaLCN FROM @Cu EXCEPT SELECT MaLCN FROM dbo.LHP_LCN WITH (UPDLOCK, HOLDLOCK) WHERE MaLHP = @MaLHP)
            THROW 51003, N'Tập lớp ghép của lớp học phần đã thay đổi. Hãy tải lại.', 1;
        DELETE FROM dbo.LOPHOCPHAN
        WHERE MaLHP = @MaLHP
          AND (@VaiTroND = N'Admin' OR EXISTS (
              SELECT 1 FROM dbo.MONHOC AS mh JOIN dbo.BOMON AS bm ON bm.MaBM = mh.MaBM
              WHERE mh.MaMH = dbo.LOPHOCPHAN.MaMH AND bm.MaKhoa = @MaKhoaND))
          AND NOT EXISTS (SELECT TenLop, SiSoToiDa, TrangThai, MaMH, MaHK EXCEPT SELECT @TenLopCu, @SiSoToiDaCu, @TrangThaiCu, @MaMHCu, @MaHKCu);
        IF @@ROWCOUNT = 0 THROW 51003, N'Lớp học phần đã thay đổi hoặc đã bị xóa. Hãy tải lại.', 1;
        COMMIT;
    END TRY
    BEGIN CATCH
        IF XACT_STATE() <> 0 ROLLBACK;
        THROW;
    END CATCH
END;
GO
