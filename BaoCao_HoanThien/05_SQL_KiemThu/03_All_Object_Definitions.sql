-- === SQL_INLINE_TABLE_VALUED_FUNCTION: dbo.fn_DoiChieuDinhMucGV ===

CREATE   FUNCTION dbo.fn_DoiChieuDinhMucGV(@MaGV varchar(10), @MaHK varchar(10))
RETURNS TABLE
AS RETURN
(
    SELECT gv.MaGV, gv.HoTen, hk.MaHK, gv.DinhMucTiet,
           ISNULL(k.SoLop, 0) AS SoLop, ISNULL(k.TietGiangChinh, 0) AS TietGiangChinh,
           ISNULL(k.TietTroGiang, 0) AS TietTroGiang, ISNULL(k.TongTiet, 0) AS TongTiet,
           gv.DinhMucTiet - ISNULL(k.TongTiet, 0) AS ChenhLechDinhMuc
    FROM dbo.GIAOVIEN AS gv
    JOIN dbo.HOCKY AS hk ON hk.MaHK = @MaHK
    LEFT JOIN dbo.fn_KhoiLuongGiaoVien(@MaHK) AS k ON k.MaGV = gv.MaGV
    WHERE gv.MaGV = @MaGV
);

GO

-- === SQL_INLINE_TABLE_VALUED_FUNCTION: dbo.fn_KhoiLuongGiaoVien ===

CREATE   FUNCTION dbo.fn_KhoiLuongGiaoVien(@MaHK varchar(10))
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

-- === SQL_INLINE_TABLE_VALUED_FUNCTION: dbo.fn_TienDoLopHocPhan ===
CREATE   FUNCTION dbo.fn_TienDoLopHocPhan(@MaLHP varchar(15))
RETURNS TABLE
AS RETURN
(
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
    WHERE hp.MaLHP = @MaLHP
);

GO

-- === SQL_STORED_PROCEDURE: dbo.sp_BaoCao_TongHopHocKy ===
CREATE   PROCEDURE dbo.sp_BaoCao_TongHopHocKy
    @MaND varchar(10), @MaHK varchar(10) = NULL
AS
BEGIN
    SET NOCOUNT ON;
        DECLARE @VaiTro nvarchar(30), @MaKhoaND varchar(10), @MaBMND varchar(20);
        SELECT @VaiTro = nd.VaiTro, @MaKhoaND = bm.MaKhoa, @MaBMND = gv.MaBM
        FROM dbo.NGUOIDUNG AS nd
        LEFT JOIN dbo.GIAOVIEN AS gv ON gv.MaGV = nd.MaGV
        LEFT JOIN dbo.BOMON AS bm ON bm.MaBM = gv.MaBM
        WHERE nd.MaND = @MaND AND nd.TrangThai = N'Hoạt động' AND nd.VaiTro IN (N'Admin', N'Trưởng khoa', N'Chủ nhiệm bộ môn');
        IF @VaiTro IS NULL
            THROW 51001, N'Tài khoản không có quyền xem báo cáo tổng hợp.', 1;
        IF @VaiTro = N'Trưởng khoa' AND @MaKhoaND IS NULL SET @MaKhoaND = '';
        IF @VaiTro = N'Chủ nhiệm bộ môn' AND @MaBMND IS NULL SET @MaBMND = '';

        ;WITH Lop AS (
            SELECT hp.MaHK, COUNT_BIG(*) AS SoLop
            FROM dbo.LOPHOCPHAN AS hp
            JOIN dbo.MONHOC AS mh ON mh.MaMH = hp.MaMH
            JOIN dbo.BOMON AS bm ON bm.MaBM = mh.MaBM
            WHERE hp.TrangThai <> N'Đã hủy'
              AND (@VaiTro = N'Admin' OR (@VaiTro = N'Trưởng khoa' AND bm.MaKhoa = @MaKhoaND) OR (@VaiTro = N'Chủ nhiệm bộ môn' AND mh.MaBM = @MaBMND))
            GROUP BY hp.MaHK
        ), Chua AS (
            SELECT v.MaHK, COUNT_BIG(*) AS SoLop
            FROM dbo.vw_LopChuaPhanCong AS v
            JOIN dbo.MONHOC AS mh ON mh.MaMH = v.MaMH
            JOIN dbo.BOMON AS bm ON bm.MaBM = mh.MaBM
            WHERE @VaiTro = N'Admin' OR (@VaiTro = N'Trưởng khoa' AND bm.MaKhoa = @MaKhoaND) OR (@VaiTro = N'Chủ nhiệm bộ môn' AND mh.MaBM = @MaBMND)
            GROUP BY v.MaHK
        ), PhanCong AS (
            SELECT v.MaHK, COUNT(DISTINCT v.MaGV) AS SoGV,
                   SUM(CASE WHEN v.VaiTro = N'Giảng chính' THEN CONVERT(bigint,v.SoTietPhanCong) ELSE 0 END) AS TietGC,
                   SUM(CASE WHEN v.VaiTro = N'Trợ giảng' THEN CONVERT(bigint,v.SoTietPhanCong) ELSE 0 END) AS TietTG
            FROM dbo.vw_ChiTietPhanCong AS v
            JOIN dbo.LOPHOCPHAN AS hp ON hp.MaLHP = v.MaLHP
            JOIN dbo.MONHOC AS mh ON mh.MaMH = hp.MaMH
            JOIN dbo.BOMON AS bm ON bm.MaBM = mh.MaBM
            WHERE v.TrangThai = N'Đã duyệt' AND hp.TrangThai <> N'Đã hủy'
              AND (@VaiTro = N'Admin' OR (@VaiTro = N'Trưởng khoa' AND bm.MaKhoa = @MaKhoaND) OR (@VaiTro = N'Chủ nhiệm bộ môn' AND mh.MaBM = @MaBMND))
            GROUP BY v.MaHK
        ), Lich AS (
            SELECT v.MaHK, COUNT_BIG(*) AS SoBuoi
            FROM dbo.vw_ThoiKhoaBieu AS v
            JOIN dbo.LOPHOCPHAN AS hp ON hp.MaLHP = v.MaLHP
            JOIN dbo.MONHOC AS mh ON mh.MaMH = hp.MaMH
            JOIN dbo.BOMON AS bm ON bm.MaBM = mh.MaBM
            WHERE v.TrangThai <> N'Nghỉ' AND hp.TrangThai <> N'Đã hủy'
              AND (@VaiTro = N'Admin' OR (@VaiTro = N'Trưởng khoa' AND bm.MaKhoa = @MaKhoaND) OR (@VaiTro = N'Chủ nhiệm bộ môn' AND mh.MaBM = @MaBMND))
            GROUP BY v.MaHK
        )
        SELECT hk.MaHK, hk.TenHK, hk.NamHoc, ISNULL(l.SoLop,0) AS SoLop,
               ISNULL(c.SoLop,0) AS LopChuaPhanCong, ISNULL(p.SoGV,0) AS SoGiaoVien,
               ISNULL(p.TietGC,0) AS TietGiangChinh, ISNULL(p.TietTG,0) AS TietTroGiang,
               ISNULL(b.SoBuoi,0) AS SoBuoiCoLich
        FROM dbo.HOCKY AS hk
        LEFT JOIN Lop AS l ON l.MaHK = hk.MaHK
        LEFT JOIN Chua AS c ON c.MaHK = hk.MaHK
        LEFT JOIN PhanCong AS p ON p.MaHK = hk.MaHK
        LEFT JOIN Lich AS b ON b.MaHK = hk.MaHK
        WHERE @MaHK IS NULL OR hk.MaHK = @MaHK
        ORDER BY hk.NgayBatDau DESC, hk.MaHK;
END;
GO

-- === SQL_STORED_PROCEDURE: dbo.sp_BoMon_ChonKhoa ===
CREATE   PROCEDURE dbo.sp_BoMon_ChonKhoa
    @MaND varchar(10)
AS
BEGIN
    SET NOCOUNT ON;
        DECLARE @VaiTroND nvarchar(30), @MaKhoaND varchar(10);
        SELECT @VaiTroND = nd.VaiTro, @MaKhoaND = bmND.MaKhoa
        FROM dbo.NGUOIDUNG AS nd
        LEFT JOIN dbo.GIAOVIEN AS gvND ON gvND.MaGV = nd.MaGV
        LEFT JOIN dbo.BOMON AS bmND ON bmND.MaBM = gvND.MaBM
        WHERE nd.MaND = @MaND AND nd.VaiTro IN (N'Admin', N'Trưởng khoa') AND nd.TrangThai = N'Hoạt động';
        IF @VaiTroND IS NULL
            THROW 51001, N'Tài khoản không có quyền quản lý bộ môn.', 1;
        SELECT MaKhoa, TenKhoa FROM dbo.KHOA
        WHERE @VaiTroND = N'Admin' OR MaKhoa = @MaKhoaND
        ORDER BY TenKhoa, MaKhoa;
END;
GO

-- === SQL_STORED_PROCEDURE: dbo.sp_BoMon_LayTrang ===
CREATE   PROCEDURE dbo.sp_BoMon_LayTrang
    @MaND varchar(10), @TuTim nvarchar(100), @LocKhoa varchar(10), @Trang bigint, @CoTrang int
AS
BEGIN
    SET NOCOUNT ON;
        DECLARE @VaiTroND nvarchar(30), @MaKhoaND varchar(10);
        SELECT @VaiTroND = nd.VaiTro, @MaKhoaND = bmND.MaKhoa
        FROM dbo.NGUOIDUNG AS nd
        LEFT JOIN dbo.GIAOVIEN AS gvND ON gvND.MaGV = nd.MaGV
        LEFT JOIN dbo.BOMON AS bmND ON bmND.MaBM = gvND.MaBM
        WHERE nd.MaND = @MaND AND nd.VaiTro IN (N'Admin', N'Trưởng khoa') AND nd.TrangThai = N'Hoạt động';
        IF @VaiTroND IS NULL
            THROW 51001, N'Tài khoản không có quyền quản lý bộ môn.', 1;
        IF @Trang < 1 OR @CoTrang NOT IN (20, 50, 100)
            THROW 51002, N'Tham số trang không hợp lệ.', 1;
        IF @VaiTroND = N'Trưởng khoa'
        BEGIN
            IF @MaKhoaND IS NULL
                THROW 51001, N'Tài khoản Trưởng khoa chưa được gán vào khoa hợp lệ.', 1;
            IF @LocKhoa IS NOT NULL AND @LocKhoa <> @MaKhoaND
                THROW 51001, N'Trưởng khoa chỉ được quản lý bộ môn thuộc khoa mình.', 1;
            SET @LocKhoa = @MaKhoaND;
        END
        DECLARE @Tong bigint, @TrangCuoi bigint;
        SELECT @Tong = COUNT_BIG(*) FROM dbo.BOMON AS b
        WHERE (@LocKhoa IS NULL OR b.MaKhoa = @LocKhoa)
          AND (CHARINDEX(@TuTim, b.MaBM) > 0 OR CHARINDEX(@TuTim, b.TenBM) > 0 OR @TuTim = N'');
        SET @TrangCuoi = CASE WHEN @Tong = 0 THEN 1 ELSE (@Tong - 1) / @CoTrang + 1 END;
        IF @Trang > @TrangCuoi SET @Trang = @TrangCuoi;
        SELECT @Tong AS Tong, @Trang AS Trang;
        SELECT b.MaBM, b.TenBM, b.DienThoai, b.Email, b.MaKhoa, k.TenKhoa,
               ISNULL(cn.ChuNhiemBM, N'Chưa bổ nhiệm') AS ChuNhiemBM
        FROM dbo.BOMON AS b
        JOIN dbo.KHOA AS k ON k.MaKhoa = b.MaKhoa
        OUTER APPLY (
            SELECT STRING_AGG(CAST(gv.HoTen + N' (' + gv.MaGV + N')' AS nvarchar(max)), N', ') AS ChuNhiemBM
            FROM dbo.NGUOIDUNG AS nd
            JOIN dbo.GIAOVIEN AS gv ON gv.MaGV = nd.MaGV
            WHERE gv.MaBM = b.MaBM AND nd.VaiTro = N'Chủ nhiệm bộ môn' AND nd.TrangThai = N'Hoạt động'
        ) AS cn
        WHERE (@LocKhoa IS NULL OR b.MaKhoa = @LocKhoa)
          AND (CHARINDEX(@TuTim, b.MaBM) > 0 OR CHARINDEX(@TuTim, b.TenBM) > 0 OR @TuTim = N'')
        ORDER BY b.MaBM OFFSET ((@Trang - 1) * @CoTrang) ROWS FETCH NEXT @CoTrang ROWS ONLY;
END;
GO

-- === SQL_STORED_PROCEDURE: dbo.sp_BoMon_Sua ===

CREATE   PROCEDURE dbo.sp_BoMon_Sua
    @MaND varchar(10), @MaBM varchar(20), @TenBM nvarchar(100), @DienThoai varchar(15), @Email varchar(100), @MaKhoa varchar(10),
    @TenCu nvarchar(100), @DienThoaiCu varchar(15), @EmailCu varchar(100), @KhoaCu varchar(10)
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
            THROW 51001, N'Tài khoản không có quyền quản lý bộ môn.', 1;
        IF @VaiTroND = N'Trưởng khoa' AND (@MaKhoaND IS NULL OR @KhoaCu <> @MaKhoaND OR @MaKhoa <> @MaKhoaND)
            THROW 51001, N'Trưởng khoa chỉ được sửa bộ môn thuộc khoa mình.', 1;
        UPDATE dbo.BOMON SET TenBM = @TenBM, DienThoai = @DienThoai, Email = @Email, MaKhoa = @MaKhoa
        WHERE MaBM = @MaBM
          AND (@VaiTroND = N'Admin' OR MaKhoa = @MaKhoaND)
          AND NOT EXISTS (SELECT TenBM, DienThoai, Email, MaKhoa EXCEPT SELECT @TenCu, @DienThoaiCu, @EmailCu, @KhoaCu);
        IF @@ROWCOUNT = 0 THROW 51003, N'Bộ môn đã thay đổi hoặc đã bị xóa. Hãy tải lại.', 1;
        COMMIT;
    END TRY
    BEGIN CATCH
        IF XACT_STATE() <> 0 ROLLBACK;
        THROW;
    END CATCH
END;

GO

-- === SQL_STORED_PROCEDURE: dbo.sp_BoMon_Them ===

CREATE   PROCEDURE dbo.sp_BoMon_Them
    @MaND varchar(10), @MaBM varchar(20), @TenBM nvarchar(100), @DienThoai varchar(15), @Email varchar(100), @MaKhoa varchar(10)
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;
    BEGIN TRY
        BEGIN TRANSACTION;
        IF NOT EXISTS (SELECT 1 FROM dbo.NGUOIDUNG WITH (HOLDLOCK) WHERE MaND = @MaND AND VaiTro = N'Admin' AND TrangThai = N'Hoạt động')
            THROW 51001, N'Chỉ Phòng Đào tạo (Admin) mới có quyền thêm bộ môn mới.', 1;
        INSERT dbo.BOMON (MaBM, TenBM, DienThoai, Email, MaKhoa) VALUES (@MaBM, @TenBM, @DienThoai, @Email, @MaKhoa);
        COMMIT;
    END TRY
    BEGIN CATCH
        IF XACT_STATE() <> 0 ROLLBACK;
        THROW;
    END CATCH
END;

GO

-- === SQL_STORED_PROCEDURE: dbo.sp_BoMon_Xoa ===

CREATE   PROCEDURE dbo.sp_BoMon_Xoa
    @MaND varchar(10), @MaBM varchar(20), @TenCu nvarchar(100), @DienThoaiCu varchar(15), @EmailCu varchar(100), @KhoaCu varchar(10)
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;
    BEGIN TRY
        BEGIN TRANSACTION;
        IF NOT EXISTS (SELECT 1 FROM dbo.NGUOIDUNG WITH (HOLDLOCK) WHERE MaND = @MaND AND VaiTro = N'Admin' AND TrangThai = N'Hoạt động')
            THROW 51001, N'Chỉ Phòng Đào tạo (Admin) mới có quyền xóa bộ môn.', 1;
        DELETE FROM dbo.BOMON
        WHERE MaBM = @MaBM
          AND NOT EXISTS (SELECT TenBM, DienThoai, Email, MaKhoa EXCEPT SELECT @TenCu, @DienThoaiCu, @EmailCu, @KhoaCu);
        IF @@ROWCOUNT = 0 THROW 51003, N'Bộ môn đã thay đổi hoặc đã bị xóa. Hãy tải lại.', 1;
        COMMIT;
    END TRY
    BEGIN CATCH
        IF XACT_STATE() <> 0 ROLLBACK;
        THROW;
    END CATCH
END;

GO

-- === SQL_STORED_PROCEDURE: dbo.sp_CapNhatPhanCong ===

CREATE   PROCEDURE dbo.sp_CapNhatPhanCong
    @MaND varchar(10), @MaPC int, @MaLHP varchar(15),
    @MaGV varchar(10), @VaiTro nvarchar(20), @SoTietPhanCong int, @NgayPhanCong date,
    @MaGVCu varchar(10), @VaiTroCu nvarchar(20), @SoTietCu int, @NgayCu date, @TrangThaiCu nvarchar(20)
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;
    BEGIN TRY
        BEGIN TRANSACTION;
        IF NOT EXISTS (SELECT 1 FROM dbo.NGUOIDUNG WITH (HOLDLOCK) WHERE MaND = @MaND AND TrangThai = N'Hoạt động' AND VaiTro = N'Admin')
            THROW 51001, N'Không có quyền thực hiện.', 1;
        IF @VaiTro NOT IN (N'Giảng chính', N'Trợ giảng') OR @SoTietPhanCong <= 0 OR @NgayPhanCong IS NULL
            THROW 51004, N'Thông tin phân công không hợp lệ.', 1;

        DECLARE @TrangThaiLop nvarchar(20), @SoTietYeuCau int, @MaBMLop varchar(20),
                @MaHKLop varchar(10), @MaMHLop varchar(10), @TrangThaiGV nvarchar(20);
        SELECT @TrangThaiLop = hp.TrangThai, @SoTietYeuCau = ISNULL(mh.TongSoTiet, mh.SoTietLT + mh.SoTietTH),
               @MaBMLop = mh.MaBM, @MaHKLop = hp.MaHK, @MaMHLop = hp.MaMH
        FROM dbo.LOPHOCPHAN AS hp WITH (UPDLOCK, HOLDLOCK)
        JOIN dbo.MONHOC AS mh WITH (HOLDLOCK) ON mh.MaMH = hp.MaMH
        WHERE hp.MaLHP = @MaLHP;
        IF @TrangThaiLop IS NULL THROW 51006, N'Lớp học phần không tồn tại.', 1;
        IF @TrangThaiLop <> N'Đang mở' THROW 51006, N'Lớp học phần không đang mở.', 1;

        SELECT @TrangThaiGV = gv.TrangThai FROM dbo.GIAOVIEN AS gv WITH (UPDLOCK, HOLDLOCK) WHERE gv.MaGV = @MaGV;

        IF NOT EXISTS (
            SELECT 1 FROM dbo.PHANCONGGIANGDAY WITH (UPDLOCK, HOLDLOCK)
            WHERE MaPC = @MaPC AND MaLHP = @MaLHP AND TrangThai IN (N'Chờ duyệt', N'Đã duyệt')
              AND NOT EXISTS (SELECT MaGV, VaiTro, SoTietPhanCong, NgayPhanCong, TrangThai
                              EXCEPT SELECT @MaGVCu, @VaiTroCu, @SoTietCu, @NgayCu, @TrangThaiCu))
            THROW 51003, N'Dữ liệu đã thay đổi, hãy tải lại.', 1;

        IF @TrangThaiGV IS NULL THROW 51006, N'Giáo viên không tồn tại.', 1;
        IF @TrangThaiGV <> N'Đang giảng dạy' THROW 51005, N'Giáo viên không đang giảng dạy.', 1;

        IF @MaGV <> @MaGVCu AND NOT EXISTS (
            SELECT 1
            FROM dbo.PHIEUPHANCONG AS pp WITH (HOLDLOCK)
            JOIN dbo.CHITIET_PHIEUPHANCONG AS ct WITH (HOLDLOCK) ON ct.MaPhieu = pp.MaPhieu
            WHERE pp.MaHK = @MaHKLop AND pp.MaBM = @MaBMLop AND pp.TrangThai = N'Đã duyệt'
              AND ct.MaMH = @MaMHLop AND ct.MaGV = @MaGV)
            THROW 51006, N'Chưa có phiếu đã duyệt cho môn và giảng viên này.', 1;

        IF EXISTS (SELECT 1 FROM dbo.PHANCONGGIANGDAY WITH (HOLDLOCK) WHERE MaLHP = @MaLHP AND MaGV = @MaGV AND TrangThai IN (N'Chờ duyệt', N'Đã duyệt') AND MaPC <> @MaPC)
            THROW 51004, N'Giáo viên đã có phân công khác trong lớp.', 1;

        IF @TrangThaiCu = N'Đã duyệt' AND @VaiTroCu = N'Giảng chính' AND @VaiTro <> N'Giảng chính'
           AND EXISTS (SELECT 1 FROM dbo.LICHGIANGDAY AS lg WITH (HOLDLOCK) JOIN dbo.PHANCONGGIANGDAY AS pcc WITH (HOLDLOCK) ON pcc.MaPC = lg.MaPC WHERE pcc.MaLHP = @MaLHP AND lg.TrangThai <> N'Nghỉ')
           AND NOT EXISTS (SELECT 1 FROM dbo.PHANCONGGIANGDAY WHERE MaLHP = @MaLHP AND MaPC <> @MaPC AND TrangThai = N'Đã duyệt' AND VaiTro = N'Giảng chính')
            THROW 51005, N'Lớp vẫn còn lịch học, cần ít nhất một giảng chính.', 1;
        IF @TrangThaiCu = N'Đã duyệt' AND @MaGV <> @MaGVCu AND EXISTS (SELECT 1 FROM dbo.LICHGIANGDAY WITH (HOLDLOCK) WHERE MaPC = @MaPC AND TrangThai <> N'Nghỉ')
            THROW 51005, N'Phân công đang có lịch dạy, hãy điều chỉnh lịch trước.', 1;

        DECLARE @TongGCCu int = 0, @TongTGCu int = 0, @TongGCKhac int = 0, @TongTGKhac int = 0;
        SELECT @TongGCCu = ISNULL(SUM(CASE WHEN VaiTro = N'Giảng chính' THEN SoTietPhanCong ELSE 0 END), 0),
               @TongTGCu = ISNULL(SUM(CASE WHEN VaiTro = N'Trợ giảng' THEN SoTietPhanCong ELSE 0 END), 0),
               @TongGCKhac = ISNULL(SUM(CASE WHEN VaiTro = N'Giảng chính' AND MaPC <> @MaPC THEN SoTietPhanCong ELSE 0 END), 0),
               @TongTGKhac = ISNULL(SUM(CASE WHEN VaiTro = N'Trợ giảng' AND MaPC <> @MaPC THEN SoTietPhanCong ELSE 0 END), 0)
        FROM dbo.PHANCONGGIANGDAY WITH (HOLDLOCK) WHERE MaLHP = @MaLHP AND TrangThai IN (N'Chờ duyệt', N'Đã duyệt');

        DECLARE @TongGCMoi int = @TongGCKhac + CASE WHEN @VaiTro = N'Giảng chính' THEN @SoTietPhanCong ELSE 0 END;
        DECLARE @TongTGMoi int = @TongTGKhac + CASE WHEN @VaiTro = N'Trợ giảng' THEN @SoTietPhanCong ELSE 0 END;
        IF @VaiTro = N'Giảng chính' AND @TongGCMoi > @SoTietYeuCau AND (@VaiTroCu <> N'Giảng chính' OR @TongGCMoi > @TongGCCu)
            THROW 51004, N'Tổng tiết giảng chính vượt số tiết yêu cầu.', 1;
        IF @VaiTro = N'Trợ giảng' AND @TongTGMoi > @SoTietYeuCau AND (@VaiTroCu <> N'Trợ giảng' OR @TongTGMoi > @TongTGCu)
            THROW 51004, N'Tổng tiết trợ giảng vượt số tiết môn học.', 1;

        UPDATE dbo.PHANCONGGIANGDAY
        SET MaGV = @MaGV, VaiTro = @VaiTro, SoTietPhanCong = @SoTietPhanCong, NgayPhanCong = @NgayPhanCong
        WHERE MaPC = @MaPC;

        DECLARE @DuyetGC int = 0, @DuyetTG int = 0;
        SELECT @DuyetGC = ISNULL(SUM(CASE WHEN VaiTro = N'Giảng chính' THEN SoTietPhanCong ELSE 0 END), 0),
               @DuyetTG = ISNULL(SUM(CASE WHEN VaiTro = N'Trợ giảng' THEN SoTietPhanCong ELSE 0 END), 0)
        FROM dbo.PHANCONGGIANGDAY WHERE MaLHP = @MaLHP AND TrangThai = N'Đã duyệt';
        SELECT @MaPC AS MaPC, @DuyetGC AS TietGiangChinh, @DuyetTG AS TietTroGiang,
               CASE WHEN @SoTietYeuCau > @DuyetGC THEN @SoTietYeuCau - @DuyetGC ELSE 0 END AS SoTietConLai;
        COMMIT;
    END TRY
    BEGIN CATCH
        IF XACT_STATE() <> 0 ROLLBACK;
        THROW;
    END CATCH
END;

GO

-- === SQL_STORED_PROCEDURE: dbo.sp_DangNhap_LayTaiKhoan ===
CREATE   PROCEDURE dbo.sp_DangNhap_LayTaiKhoan
    @TenDangNhap varchar(50)
AS
BEGIN
    SET NOCOUNT ON;
    SELECT MaND, TenDangNhap, MatKhau, VaiTro, TrangThai, MaGV
    FROM dbo.NGUOIDUNG
    WHERE TenDangNhap = @TenDangNhap;
END;

GO

-- === SQL_STORED_PROCEDURE: dbo.sp_Dashboard_TongQuan ===
CREATE   PROCEDURE dbo.sp_Dashboard_TongQuan
    @MaND varchar(10), @LocHK varchar(10) = NULL
AS
BEGIN
    SET NOCOUNT ON;
        DECLARE @VaiTro nvarchar(30), @MaKhoaND varchar(10), @MaBMND varchar(20);
        SELECT @VaiTro = nd.VaiTro, @MaKhoaND = bm.MaKhoa, @MaBMND = gv.MaBM
        FROM dbo.NGUOIDUNG AS nd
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
END;
GO

-- === SQL_STORED_PROCEDURE: dbo.sp_GiaoVien_LayTrang ===
CREATE   PROCEDURE dbo.sp_GiaoVien_LayTrang
    @MaND varchar(10), @TuTim nvarchar(100), @LocBoMon varchar(20), @LocTrangThai nvarchar(20), @Trang bigint, @CoTrang int,
    @LocVaiTro nvarchar(30) = NULL
AS
BEGIN
    SET NOCOUNT ON;
        DECLARE @VaiTroND nvarchar(30), @MaKhoaND varchar(10);
        SELECT @VaiTroND = nd.VaiTro, @MaKhoaND = bmND.MaKhoa
        FROM dbo.NGUOIDUNG AS nd
        LEFT JOIN dbo.GIAOVIEN AS gvND ON gvND.MaGV = nd.MaGV
        LEFT JOIN dbo.BOMON AS bmND ON bmND.MaBM = gvND.MaBM
        WHERE nd.MaND = @MaND AND nd.VaiTro IN (N'Admin', N'Trưởng khoa') AND nd.TrangThai = N'Hoạt động';
        IF @VaiTroND IS NULL
            THROW 51001, N'Tài khoản không có quyền quản lý giáo viên.', 1;
        IF @VaiTroND = N'Trưởng khoa' AND @MaKhoaND IS NULL
            THROW 51001, N'Tài khoản Trưởng khoa chưa được gán vào khoa hợp lệ.', 1;
        IF @Trang < 1 OR @CoTrang NOT IN (20, 50, 100)
            THROW 51002, N'Tham số trang không hợp lệ.', 1;
        DECLARE @Tong bigint, @TrangCuoi bigint;
        SELECT @Tong = COUNT_BIG(*)
        FROM dbo.GIAOVIEN AS b
        JOIN dbo.BOMON AS k ON k.MaBM = b.MaBM
        OUTER APPLY (
            SELECT TOP (1) nd.VaiTro
            FROM dbo.NGUOIDUNG AS nd
            WHERE nd.MaGV = b.MaGV
            ORDER BY CASE WHEN nd.TrangThai = N'Hoạt động' THEN 0 ELSE 1 END,
                     CASE nd.VaiTro WHEN N'Admin' THEN 0 WHEN N'Trưởng khoa' THEN 1 WHEN N'Chủ nhiệm bộ môn' THEN 2 ELSE 3 END,
                     nd.MaND
        ) AS vt
        WHERE (@VaiTroND = N'Admin' OR k.MaKhoa = @MaKhoaND)
          AND (@LocBoMon IS NULL OR b.MaBM = @LocBoMon)
          AND (@LocTrangThai IS NULL OR b.TrangThai = @LocTrangThai)
          AND (@LocVaiTro IS NULL
               OR (@LocVaiTro = N'Chưa cấp TK' AND vt.VaiTro IS NULL)
               OR (@LocVaiTro <> N'Chưa cấp TK' AND vt.VaiTro = @LocVaiTro))
          AND (CHARINDEX(@TuTim, b.MaGV) > 0 OR CHARINDEX(@TuTim, b.HoTen) > 0 OR CHARINDEX(@TuTim, b.Email) > 0 OR @TuTim = N'');
        SET @TrangCuoi = CASE WHEN @Tong = 0 THEN 1 ELSE (@Tong - 1) / @CoTrang + 1 END;
        IF @Trang > @TrangCuoi SET @Trang = @TrangCuoi;
        SELECT @Tong AS Tong, @Trang AS Trang;
        SELECT b.MaGV, b.HoTen, b.NgaySinh, b.GioiTinh, b.HocVi, b.Email, b.SDT, b.TrangThai, b.DinhMucTiet, b.MaBM, k.TenBM,
               ISNULL(vt.VaiTro, N'Chưa cấp TK') AS VaiTro
        FROM dbo.GIAOVIEN AS b
        JOIN dbo.BOMON AS k ON k.MaBM = b.MaBM
        OUTER APPLY (
            SELECT TOP (1) nd.VaiTro
            FROM dbo.NGUOIDUNG AS nd
            WHERE nd.MaGV = b.MaGV
            ORDER BY CASE WHEN nd.TrangThai = N'Hoạt động' THEN 0 ELSE 1 END,
                     CASE nd.VaiTro WHEN N'Admin' THEN 0 WHEN N'Trưởng khoa' THEN 1 WHEN N'Chủ nhiệm bộ môn' THEN 2 ELSE 3 END,
                     nd.MaND
        ) AS vt
        WHERE (@VaiTroND = N'Admin' OR k.MaKhoa = @MaKhoaND)
          AND (@LocBoMon IS NULL OR b.MaBM = @LocBoMon)
          AND (@LocTrangThai IS NULL OR b.TrangThai = @LocTrangThai)
          AND (@LocVaiTro IS NULL
               OR (@LocVaiTro = N'Chưa cấp TK' AND vt.VaiTro IS NULL)
               OR (@LocVaiTro <> N'Chưa cấp TK' AND vt.VaiTro = @LocVaiTro))
          AND (CHARINDEX(@TuTim, b.MaGV) > 0 OR CHARINDEX(@TuTim, b.HoTen) > 0 OR CHARINDEX(@TuTim, b.Email) > 0 OR @TuTim = N'')
        ORDER BY CASE vt.VaiTro WHEN N'Trưởng khoa' THEN 0 WHEN N'Chủ nhiệm bộ môn' THEN 1 WHEN N'Admin' THEN 2 WHEN N'Giảng viên' THEN 3 ELSE 4 END, b.MaGV
        OFFSET ((@Trang - 1) * @CoTrang) ROWS FETCH NEXT @CoTrang ROWS ONLY;
END;
GO

-- === SQL_STORED_PROCEDURE: dbo.sp_GiaoVien_Sua ===

CREATE   PROCEDURE dbo.sp_GiaoVien_Sua
    @MaND varchar(10), @MaGV varchar(10),
    @HoTen nvarchar(100), @NgaySinh date, @GioiTinh nvarchar(3), @HocVi nvarchar(30), @Email varchar(100), @SDT varchar(15), @TrangThai nvarchar(20), @DinhMucTiet int, @MaBM varchar(20),
    @HoTenCu nvarchar(100), @NgaySinhCu date, @GioiTinhCu nvarchar(3), @HocViCu nvarchar(30), @EmailCu varchar(100), @SDTCu varchar(15), @TrangThaiCu nvarchar(20), @DinhMucTietCu int, @MaBMCu varchar(20)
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
            THROW 51001, N'Tài khoản không có quyền quản lý giáo viên.', 1;
        IF @VaiTroND = N'Trưởng khoa' AND (@MaKhoaND IS NULL
            OR NOT EXISTS (SELECT 1 FROM dbo.BOMON WITH (HOLDLOCK) WHERE MaBM = @MaBMCu AND MaKhoa = @MaKhoaND)
            OR NOT EXISTS (SELECT 1 FROM dbo.BOMON WITH (HOLDLOCK) WHERE MaBM = @MaBM AND MaKhoa = @MaKhoaND))
            THROW 51001, N'Trưởng khoa chỉ được sửa giáo viên trong phạm vi các bộ môn thuộc khoa mình.', 1;
        UPDATE dbo.GIAOVIEN SET
            HoTen = @HoTen, NgaySinh = @NgaySinh, GioiTinh = @GioiTinh, HocVi = @HocVi, Email = @Email, SDT = @SDT, TrangThai = @TrangThai, DinhMucTiet = @DinhMucTiet, MaBM = @MaBM
        WHERE MaGV = @MaGV
          AND (@VaiTroND = N'Admin' OR EXISTS (SELECT 1 FROM dbo.BOMON AS bm WHERE bm.MaBM = dbo.GIAOVIEN.MaBM AND bm.MaKhoa = @MaKhoaND))
          AND NOT EXISTS (
            SELECT HoTen, NgaySinh, GioiTinh, HocVi, Email, SDT, TrangThai, DinhMucTiet, MaBM
            EXCEPT SELECT @HoTenCu, @NgaySinhCu, @GioiTinhCu, @HocViCu, @EmailCu, @SDTCu, @TrangThaiCu, @DinhMucTietCu, @MaBMCu);
        IF @@ROWCOUNT = 0 THROW 51003, N'Giáo viên đã thay đổi hoặc đã bị xóa. Hãy tải lại.', 1;
        COMMIT;
    END TRY
    BEGIN CATCH
        IF XACT_STATE() <> 0 ROLLBACK;
        THROW;
    END CATCH
END;

GO

-- === SQL_STORED_PROCEDURE: dbo.sp_GiaoVien_Them ===

CREATE   PROCEDURE dbo.sp_GiaoVien_Them
    @MaND varchar(10), @MaGV varchar(10),
    @HoTen nvarchar(100), @NgaySinh date, @GioiTinh nvarchar(3), @HocVi nvarchar(30), @Email varchar(100), @SDT varchar(15), @TrangThai nvarchar(20), @DinhMucTiet int, @MaBM varchar(20)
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
            THROW 51001, N'Tài khoản không có quyền quản lý giáo viên.', 1;
        IF @VaiTroND = N'Trưởng khoa' AND (@MaKhoaND IS NULL OR NOT EXISTS (
            SELECT 1 FROM dbo.BOMON WITH (HOLDLOCK) WHERE MaBM = @MaBM AND MaKhoa = @MaKhoaND))
            THROW 51001, N'Trưởng khoa chỉ được thêm giáo viên vào bộ môn thuộc khoa mình.', 1;
        INSERT dbo.GIAOVIEN (MaGV, HoTen, NgaySinh, GioiTinh, HocVi, Email, SDT, TrangThai, DinhMucTiet, MaBM)
        VALUES (@MaGV, @HoTen, @NgaySinh, @GioiTinh, @HocVi, @Email, @SDT, @TrangThai, @DinhMucTiet, @MaBM);
        COMMIT;
    END TRY
    BEGIN CATCH
        IF XACT_STATE() <> 0 ROLLBACK;
        THROW;
    END CATCH
END;

GO

-- === SQL_STORED_PROCEDURE: dbo.sp_GiaoVien_Xoa ===

CREATE   PROCEDURE dbo.sp_GiaoVien_Xoa
    @MaND varchar(10), @MaGV varchar(10),
    @HoTenCu nvarchar(100), @NgaySinhCu date, @GioiTinhCu nvarchar(3), @HocViCu nvarchar(30), @EmailCu varchar(100), @SDTCu varchar(15), @TrangThaiCu nvarchar(20), @DinhMucTietCu int, @MaBMCu varchar(20)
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
            THROW 51001, N'Tài khoản không có quyền quản lý giáo viên.', 1;
        IF @VaiTroND = N'Trưởng khoa' AND (@MaKhoaND IS NULL
            OR NOT EXISTS (SELECT 1 FROM dbo.BOMON WITH (HOLDLOCK) WHERE MaBM = @MaBMCu AND MaKhoa = @MaKhoaND))
            THROW 51001, N'Trưởng khoa chỉ được xóa giáo viên thuộc khoa mình.', 1;
        IF @VaiTroND = N'Trưởng khoa' AND EXISTS (
            SELECT 1 FROM dbo.NGUOIDUNG WITH (HOLDLOCK)
            WHERE MaGV = @MaGV AND TrangThai = N'Hoạt động' AND VaiTro IN (N'Admin', N'Trưởng khoa'))
            THROW 51001, N'Trưởng khoa không được xóa giáo viên đang giữ tài khoản Trưởng khoa hoặc quản trị viên.', 1;
        DELETE FROM dbo.GIAOVIEN
        WHERE MaGV = @MaGV
          AND (@VaiTroND = N'Admin' OR EXISTS (SELECT 1 FROM dbo.BOMON AS bm WHERE bm.MaBM = dbo.GIAOVIEN.MaBM AND bm.MaKhoa = @MaKhoaND))
          AND NOT EXISTS (
            SELECT HoTen, NgaySinh, GioiTinh, HocVi, Email, SDT, TrangThai, DinhMucTiet, MaBM
            EXCEPT SELECT @HoTenCu, @NgaySinhCu, @GioiTinhCu, @HocViCu, @EmailCu, @SDTCu, @TrangThaiCu, @DinhMucTietCu, @MaBMCu);
        IF @@ROWCOUNT = 0 THROW 51003, N'Giáo viên đã thay đổi hoặc đã bị xóa. Hãy tải lại.', 1;
        COMMIT;
    END TRY
    BEGIN CATCH
        IF XACT_STATE() <> 0 ROLLBACK;
        THROW;
    END CATCH
END;

GO

-- === SQL_STORED_PROCEDURE: dbo.sp_GoiY_LichGiangDay ===

CREATE   PROCEDURE dbo.sp_GoiY_LichGiangDay
    @MaND varchar(10),
    @MaLHP varchar(15),
    @NgayHoc date,
    @SoTiet tinyint,
    @MaPC int = NULL
AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @VaiTro nvarchar(30), @MaKhoaND varchar(10);
    SELECT @VaiTro = nd.VaiTro, @MaKhoaND = bmND.MaKhoa
    FROM dbo.NGUOIDUNG AS nd
    LEFT JOIN dbo.GIAOVIEN AS gvND ON gvND.MaGV = nd.MaGV
    LEFT JOIN dbo.BOMON AS bmND ON bmND.MaBM = gvND.MaBM
    WHERE nd.MaND = @MaND AND nd.TrangThai = N'Hoạt động' AND nd.VaiTro IN (N'Admin', N'Trưởng khoa');
    IF @VaiTro IS NULL
        THROW 51001, N'Tài khoản không có quyền nhận gợi ý lịch.', 1;
    IF @NgayHoc IS NULL OR @SoTiet < 1 OR @SoTiet > 12
        THROW 51004, N'Ngày học hoặc số tiết gợi ý (1–12) không hợp lệ.', 1;

    DECLARE @TrangThaiLop nvarchar(20), @NgayBD date, @NgayKT date, @SiSoToiDa int, @MaKhoaLop varchar(10);
    SELECT @TrangThaiLop = hp.TrangThai, @NgayBD = hk.NgayBatDau, @NgayKT = hk.NgayKetThuc, @SiSoToiDa = hp.SiSoToiDa, @MaKhoaLop = bm.MaKhoa
    FROM dbo.LOPHOCPHAN AS hp
    JOIN dbo.HOCKY AS hk ON hk.MaHK = hp.MaHK
    JOIN dbo.MONHOC AS mh ON mh.MaMH = hp.MaMH
    JOIN dbo.BOMON AS bm ON bm.MaBM = mh.MaBM
    WHERE hp.MaLHP = @MaLHP;
    IF @TrangThaiLop IS NULL THROW 51006, N'Lớp học phần không tồn tại.', 1;
    IF @VaiTro = N'Trưởng khoa' AND (@MaKhoaND IS NULL OR @MaKhoaLop <> @MaKhoaND)
        THROW 51001, N'Trưởng khoa chỉ được nhận gợi ý lịch cho lớp thuộc khoa mình.', 1;
    IF @TrangThaiLop <> N'Đang mở' THROW 51006, N'Chỉ gợi ý lịch cho lớp học phần đang mở.', 1;
    IF @NgayHoc < @NgayBD OR @NgayHoc > @NgayKT THROW 51006, N'Ngày học nằm ngoài phạm vi học kỳ.', 1;
    IF NOT EXISTS (SELECT 1 FROM dbo.PHANCONGGIANGDAY WHERE MaLHP = @MaLHP AND TrangThai = N'Đã duyệt')
        THROW 51006, N'Lớp học phần chưa có phân công giảng dạy đã duyệt.', 1;

    DECLARE @MaGVBuoi varchar(10) = NULL;
    IF @MaPC IS NOT NULL
    BEGIN
        SELECT @MaGVBuoi = MaGV FROM dbo.PHANCONGGIANGDAY WHERE MaPC = @MaPC AND MaLHP = @MaLHP AND TrangThai = N'Đã duyệt';
        IF @MaGVBuoi IS NULL THROW 51006, N'Phân công được chọn không hợp lệ.', 1;
    END

    DECLARE @SoLop int = 0, @TongGhep int = 0, @SiSoApDung int;
    SELECT @SoLop = COUNT(*), @TongGhep = ISNULL(SUM(lcn.SiSo), 0)
    FROM dbo.LHP_LCN AS gl JOIN dbo.LOPCHUYENNGANH AS lcn ON lcn.MaLCN = gl.MaLCN WHERE gl.MaLHP = @MaLHP;
    SET @SiSoApDung = CASE WHEN @SoLop > 0 THEN @TongGhep ELSE @SiSoToiDa END;

    ;WITH Khung AS (
        SELECT 1 AS TietBatDau UNION ALL SELECT TietBatDau + 1 FROM Khung WHERE TietBatDau < 12
    )
    SELECT TOP (15)
        p.MaPhong, p.TenPhong, p.SucChua,
        CAST(k.TietBatDau AS tinyint) AS TietBatDau,
        CAST(k.TietBatDau + @SoTiet - 1 AS tinyint) AS TietKetThuc,
        N'Phù hợp sĩ số (' + CAST(@SiSoApDung AS nvarchar(10)) + N'/' + CAST(p.SucChua AS nvarchar(10)) + N') · Tiết '
            + CAST(k.TietBatDau AS nvarchar(5)) + N'–' + CAST(k.TietBatDau + @SoTiet - 1 AS nvarchar(5)) AS LyDo
    FROM Khung AS k
    CROSS JOIN dbo.PHONGHOC AS p
    WHERE k.TietBatDau + @SoTiet - 1 <= 12
      AND p.SucChua >= @SiSoApDung
      AND NOT EXISTS (
          SELECT 1 FROM dbo.LICHGIANGDAY AS l2
          JOIN dbo.PHANCONGGIANGDAY AS pcL2 ON pcL2.MaPC = l2.MaPC
          WHERE pcL2.MaLHP = @MaLHP AND l2.NgayHoc = @NgayHoc AND l2.TrangThai <> N'Nghỉ'
            AND l2.TietBatDau <= k.TietBatDau + @SoTiet - 1 AND k.TietBatDau <= l2.TietKetThuc)
      AND NOT EXISTS (
          SELECT 1 FROM dbo.LICHGIANGDAY AS l2
          WHERE l2.MaPhong = p.MaPhong AND l2.NgayHoc = @NgayHoc AND l2.TrangThai <> N'Nghỉ'
            AND l2.TietBatDau <= k.TietBatDau + @SoTiet - 1 AND k.TietBatDau <= l2.TietKetThuc)
      AND NOT EXISTS (
          SELECT 1 FROM dbo.LHP_LCN AS g1
          JOIN dbo.LHP_LCN AS g2 ON g2.MaLCN = g1.MaLCN AND g2.MaLHP <> @MaLHP
          JOIN dbo.PHANCONGGIANGDAY AS pcL2 ON pcL2.MaLHP = g2.MaLHP
          JOIN dbo.LICHGIANGDAY AS l2 ON l2.MaPC = pcL2.MaPC AND l2.NgayHoc = @NgayHoc AND l2.TrangThai <> N'Nghỉ'
            AND l2.TietBatDau <= k.TietBatDau + @SoTiet - 1 AND k.TietBatDau <= l2.TietKetThuc
          WHERE g1.MaLHP = @MaLHP)
      AND (
          (@MaGVBuoi IS NOT NULL AND NOT EXISTS (
              SELECT 1 FROM dbo.LICHGIANGDAY AS l2
              JOIN dbo.PHANCONGGIANGDAY AS pc2b ON pc2b.MaPC = l2.MaPC
              WHERE pc2b.MaLHP <> @MaLHP AND l2.NgayHoc = @NgayHoc AND l2.TrangThai <> N'Nghỉ'
                AND l2.TietBatDau <= k.TietBatDau + @SoTiet - 1 AND k.TietBatDau <= l2.TietKetThuc
                AND pc2b.MaGV = @MaGVBuoi))
          OR (@MaGVBuoi IS NULL AND NOT EXISTS (
              SELECT 1 FROM dbo.PHANCONGGIANGDAY AS pc1
              JOIN dbo.PHANCONGGIANGDAY AS pc2b ON pc2b.MaLHP <> @MaLHP AND pc2b.MaGV = pc1.MaGV
              JOIN dbo.LICHGIANGDAY AS l2 ON l2.MaPC = pc2b.MaPC AND l2.NgayHoc = @NgayHoc AND l2.TrangThai <> N'Nghỉ'
                AND l2.TietBatDau <= k.TietBatDau + @SoTiet - 1 AND k.TietBatDau <= l2.TietKetThuc
              WHERE pc1.MaLHP = @MaLHP AND pc1.TrangThai = N'Đã duyệt'))
      )
    ORDER BY (p.SucChua - @SiSoApDung) ASC, k.TietBatDau ASC, p.MaPhong ASC;
END;

GO

-- === SQL_STORED_PROCEDURE: dbo.sp_GoiY_PhanCong ===

CREATE   PROCEDURE dbo.sp_GoiY_PhanCong
    @MaND varchar(10),
    @MaLHP varchar(15)
AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @VaiTro nvarchar(30), @MaBMND varchar(20), @MaKhoaND varchar(10);
    SELECT @VaiTro = nd.VaiTro, @MaBMND = gv.MaBM, @MaKhoaND = bmND.MaKhoa
    FROM dbo.NGUOIDUNG AS nd
    LEFT JOIN dbo.GIAOVIEN AS gv ON gv.MaGV = nd.MaGV
    LEFT JOIN dbo.BOMON AS bmND ON bmND.MaBM = gv.MaBM
    WHERE nd.MaND = @MaND AND nd.TrangThai = N'Hoạt động' AND nd.VaiTro IN (N'Admin', N'Trưởng khoa', N'Chủ nhiệm bộ môn');
    IF @VaiTro IS NULL
        THROW 51001, N'Tài khoản không có quyền nhận gợi ý phân công.', 1;

    DECLARE @MaBM varchar(20), @MaKhoa varchar(10), @MaHK varchar(10);
    SELECT @MaBM = mh.MaBM, @MaKhoa = bm.MaKhoa, @MaHK = hp.MaHK
    FROM dbo.LOPHOCPHAN AS hp
    JOIN dbo.MONHOC AS mh ON mh.MaMH = hp.MaMH
    JOIN dbo.BOMON AS bm ON bm.MaBM = mh.MaBM
    WHERE hp.MaLHP = @MaLHP;
    IF @MaBM IS NULL THROW 51006, N'Lớp học phần không tồn tại.', 1;
    IF @VaiTro = N'Trưởng khoa' AND (@MaKhoaND IS NULL OR @MaKhoa <> @MaKhoaND)
        THROW 51001, N'Trưởng khoa chỉ được nhận gợi ý giảng viên cho lớp thuộc khoa mình.', 1;
    IF @VaiTro = N'Chủ nhiệm bộ môn' AND (@MaBMND IS NULL OR @MaBM <> @MaBMND)
        THROW 51001, N'Chủ nhiệm bộ môn chỉ được nhận gợi ý giảng viên cho lớp thuộc bộ môn mình.', 1;

    SELECT TOP (15)
        gv.MaGV, gv.HoTen, ISNULL(gv.HocVi, N'') AS HocVi, bm.TenBM,
        CAST(CASE WHEN gv.MaBM = @MaBM THEN 1 ELSE 0 END AS bit) AS CungBoMon,
        tk.Tong AS TongTietHK, gv.DinhMucTiet, gv.DinhMucTiet - tk.Tong AS ConDinhMuc,
        (CASE WHEN gv.MaBM = @MaBM THEN N'Cùng bộ môn' WHEN bm.MaKhoa = @MaKhoa THEN N'Cùng khoa' ELSE N'Ngoài khoa' END
         + CASE WHEN gv.DinhMucTiet - tk.Tong > 0 THEN N' · Còn ' + CAST(gv.DinhMucTiet - tk.Tong AS nvarchar(10)) + N' tiết định mức'
                ELSE N' · Đã đạt/vượt định mức' END) AS LyDo
    FROM dbo.GIAOVIEN AS gv
    JOIN dbo.BOMON AS bm ON bm.MaBM = gv.MaBM
    OUTER APPLY (
        SELECT ISNULL(SUM(pc2.SoTietPhanCong), 0) AS Tong
        FROM dbo.PHANCONGGIANGDAY AS pc2
        JOIN dbo.LOPHOCPHAN AS hp2 ON hp2.MaLHP = pc2.MaLHP
        WHERE pc2.MaGV = gv.MaGV AND pc2.TrangThai = N'Đã duyệt' AND hp2.MaHK = @MaHK
    ) AS tk
    WHERE gv.TrangThai = N'Đang giảng dạy'
      AND (@VaiTro = N'Admin'
           OR (@VaiTro = N'Trưởng khoa' AND bm.MaKhoa = @MaKhoaND)
           OR (@VaiTro = N'Chủ nhiệm bộ môn' AND gv.MaBM = @MaBMND))
      AND (@VaiTro <> N'Trưởng khoa' OR NOT EXISTS (
          SELECT 1 FROM dbo.NGUOIDUNG AS ndA
          WHERE ndA.MaGV = gv.MaGV AND ndA.TrangThai = N'Hoạt động' AND ndA.VaiTro = N'Admin'))
      AND (@VaiTro <> N'Chủ nhiệm bộ môn' OR NOT EXISTS (
          SELECT 1 FROM dbo.NGUOIDUNG AS ndC
          WHERE ndC.MaGV = gv.MaGV AND ndC.TrangThai = N'Hoạt động' AND ndC.VaiTro IN (N'Admin', N'Trưởng khoa')))
      AND NOT EXISTS (SELECT 1 FROM dbo.PHANCONGGIANGDAY AS pc WHERE pc.MaLHP = @MaLHP AND pc.MaGV = gv.MaGV AND pc.TrangThai IN (N'Chờ duyệt', N'Đã duyệt'))
    ORDER BY CASE WHEN gv.MaBM = @MaBM THEN 1 ELSE 0 END DESC,
             CASE WHEN bm.MaKhoa = @MaKhoa THEN 1 ELSE 0 END DESC,
             CASE WHEN gv.DinhMucTiet - tk.Tong > 0 THEN 1 ELSE 0 END DESC,
             tk.Tong ASC, gv.HoTen ASC;
END;

GO

-- === SQL_STORED_PROCEDURE: dbo.sp_HocKy_LayTrang ===
CREATE   PROCEDURE dbo.sp_HocKy_LayTrang
    @MaND varchar(10), @TuTim nvarchar(100), @Trang bigint, @CoTrang int
AS
BEGIN
    SET NOCOUNT ON;
        IF NOT EXISTS (SELECT 1 FROM dbo.NGUOIDUNG WHERE MaND = @MaND AND VaiTro = N'Admin' AND TrangThai = N'Hoạt động')
            THROW 51001, N'Tài khoản không có quyền quản lý học kỳ.', 1;
        IF @Trang < 1 OR @CoTrang NOT IN (20, 50, 100)
            THROW 51002, N'Tham số trang không hợp lệ.', 1;
        DECLARE @Tong bigint, @TrangCuoi bigint;
        SELECT @Tong = COUNT_BIG(*) FROM dbo.HOCKY
        WHERE CHARINDEX(@TuTim, MaHK) > 0 OR CHARINDEX(@TuTim, TenHK) > 0 OR CHARINDEX(@TuTim, NamHoc) > 0 OR @TuTim = N'';
        SET @TrangCuoi = CASE WHEN @Tong = 0 THEN 1 ELSE (@Tong - 1) / @CoTrang + 1 END;
        IF @Trang > @TrangCuoi SET @Trang = @TrangCuoi;
        SELECT @Tong AS Tong, @Trang AS Trang;
        SELECT MaHK, TenHK, NamHoc, NgayBatDau, NgayKetThuc FROM dbo.HOCKY
        WHERE CHARINDEX(@TuTim, MaHK) > 0 OR CHARINDEX(@TuTim, TenHK) > 0 OR CHARINDEX(@TuTim, NamHoc) > 0 OR @TuTim = N''
        ORDER BY NgayBatDau DESC, MaHK OFFSET ((@Trang - 1) * @CoTrang) ROWS FETCH NEXT @CoTrang ROWS ONLY;
END;
GO

-- === SQL_STORED_PROCEDURE: dbo.sp_HocKy_Sua ===

CREATE   PROCEDURE dbo.sp_HocKy_Sua
    @MaND varchar(10), @MaHK varchar(10), @TenHK nvarchar(30), @NamHoc varchar(9), @BatDau date, @KetThuc date,
    @TenCu nvarchar(30), @NamHocCu varchar(9), @BatDauCu date, @KetThucCu date
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;
    BEGIN TRY
        BEGIN TRANSACTION;
        IF NOT EXISTS (SELECT 1 FROM dbo.NGUOIDUNG WITH (HOLDLOCK) WHERE MaND = @MaND AND VaiTro = N'Admin' AND TrangThai = N'Hoạt động')
            THROW 51001, N'Tài khoản không có quyền quản lý học kỳ.', 1;
        UPDATE dbo.HOCKY SET TenHK = @TenHK, NamHoc = @NamHoc, NgayBatDau = @BatDau, NgayKetThuc = @KetThuc
        WHERE MaHK = @MaHK AND NOT EXISTS (SELECT TenHK, NamHoc, NgayBatDau, NgayKetThuc EXCEPT SELECT @TenCu, @NamHocCu, @BatDauCu, @KetThucCu);
        IF @@ROWCOUNT = 0 THROW 51003, N'Học kỳ đã thay đổi hoặc đã bị xóa. Hãy tải lại.', 1;
        IF (@BatDau <> @BatDauCu OR @KetThuc <> @KetThucCu) AND EXISTS (
            SELECT 1 FROM dbo.LOPHOCPHAN AS hp WITH (HOLDLOCK)
            JOIN dbo.PHANCONGGIANGDAY AS pc WITH (HOLDLOCK) ON pc.MaLHP = hp.MaLHP
            JOIN dbo.LICHGIANGDAY AS l WITH (HOLDLOCK) ON l.MaPC = pc.MaPC
            WHERE hp.MaHK = @MaHK AND (l.NgayHoc < @BatDau OR l.NgayHoc > @KetThuc))
            THROW 51004, N'Có lịch giảng dạy nằm ngoài khoảng ngày mới.', 1;
        COMMIT;
    END TRY
    BEGIN CATCH
        IF XACT_STATE() <> 0 ROLLBACK;
        THROW;
    END CATCH
END;

GO

-- === SQL_STORED_PROCEDURE: dbo.sp_HocKy_Them ===

CREATE   PROCEDURE dbo.sp_HocKy_Them
    @MaND varchar(10), @MaHK varchar(10), @TenHK nvarchar(30), @NamHoc varchar(9), @BatDau date, @KetThuc date
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;
    BEGIN TRY
        BEGIN TRANSACTION;
        IF NOT EXISTS (SELECT 1 FROM dbo.NGUOIDUNG WITH (HOLDLOCK) WHERE MaND = @MaND AND VaiTro = N'Admin' AND TrangThai = N'Hoạt động')
            THROW 51001, N'Tài khoản không có quyền quản lý học kỳ.', 1;
        INSERT dbo.HOCKY (MaHK, TenHK, NamHoc, NgayBatDau, NgayKetThuc) VALUES (@MaHK, @TenHK, @NamHoc, @BatDau, @KetThuc);
        COMMIT;
    END TRY
    BEGIN CATCH
        IF XACT_STATE() <> 0 ROLLBACK;
        THROW;
    END CATCH
END;

GO

-- === SQL_STORED_PROCEDURE: dbo.sp_HocKy_Xoa ===

CREATE   PROCEDURE dbo.sp_HocKy_Xoa
    @MaND varchar(10), @MaHK varchar(10), @TenCu nvarchar(30), @NamHocCu varchar(9), @BatDauCu date, @KetThucCu date
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;
    BEGIN TRY
        BEGIN TRANSACTION;
        IF NOT EXISTS (SELECT 1 FROM dbo.NGUOIDUNG WITH (HOLDLOCK) WHERE MaND = @MaND AND VaiTro = N'Admin' AND TrangThai = N'Hoạt động')
            THROW 51001, N'Tài khoản không có quyền quản lý học kỳ.', 1;
        DELETE FROM dbo.HOCKY WHERE MaHK = @MaHK AND NOT EXISTS (SELECT TenHK, NamHoc, NgayBatDau, NgayKetThuc EXCEPT SELECT @TenCu, @NamHocCu, @BatDauCu, @KetThucCu);
        IF @@ROWCOUNT = 0 THROW 51003, N'Học kỳ đã thay đổi hoặc đã bị xóa. Hãy tải lại.', 1;
        COMMIT;
    END TRY
    BEGIN CATCH
        IF XACT_STATE() <> 0 ROLLBACK;
        THROW;
    END CATCH
END;

GO

-- === SQL_STORED_PROCEDURE: dbo.sp_Khoa_LayTrang ===
CREATE   PROCEDURE dbo.sp_Khoa_LayTrang
    @MaND varchar(10), @TuKhoa nvarchar(100), @Trang bigint, @CoTrang int
AS
BEGIN
    SET NOCOUNT ON;
        IF NOT EXISTS (SELECT 1 FROM dbo.NGUOIDUNG WHERE MaND = @MaND AND VaiTro = N'Admin' AND TrangThai = N'Hoạt động')
            THROW 51001, N'Tài khoản không có quyền quản lý khoa.', 1;
        IF @Trang < 1 OR @CoTrang NOT IN (20, 50, 100)
            THROW 51002, N'Tham số trang không hợp lệ.', 1;
        DECLARE @Tong bigint, @TrangCuoi bigint;
        SELECT @Tong = COUNT_BIG(*) FROM dbo.KHOA
        WHERE CHARINDEX(@TuKhoa, MaKhoa) > 0 OR CHARINDEX(@TuKhoa, TenKhoa) > 0 OR @TuKhoa = N'';
        SET @TrangCuoi = CASE WHEN @Tong = 0 THEN 1 ELSE (@Tong - 1) / @CoTrang + 1 END;
        IF @Trang > @TrangCuoi SET @Trang = @TrangCuoi;
        SELECT @Tong AS Tong, @Trang AS Trang;
        SELECT k.MaKhoa, k.TenKhoa, k.DienThoai, k.Email,
               ISNULL(tk.TruongKhoa, N'Chưa bổ nhiệm') AS TruongKhoa
        FROM dbo.KHOA AS k
        OUTER APPLY (
            SELECT STRING_AGG(CAST(gv.HoTen + N' (' + gv.MaGV + N')' AS nvarchar(max)), N', ') AS TruongKhoa
            FROM dbo.NGUOIDUNG AS nd
            JOIN dbo.GIAOVIEN AS gv ON gv.MaGV = nd.MaGV
            JOIN dbo.BOMON AS bm ON bm.MaBM = gv.MaBM
            WHERE bm.MaKhoa = k.MaKhoa AND nd.VaiTro = N'Trưởng khoa' AND nd.TrangThai = N'Hoạt động'
        ) AS tk
        WHERE CHARINDEX(@TuKhoa, k.MaKhoa) > 0 OR CHARINDEX(@TuKhoa, k.TenKhoa) > 0 OR @TuKhoa = N''
        ORDER BY k.MaKhoa OFFSET ((@Trang - 1) * @CoTrang) ROWS FETCH NEXT @CoTrang ROWS ONLY;
END;
GO

-- === SQL_STORED_PROCEDURE: dbo.sp_Khoa_Sua ===

CREATE   PROCEDURE dbo.sp_Khoa_Sua
    @MaND varchar(10), @MaKhoa varchar(10), @TenKhoa nvarchar(100), @DienThoai varchar(15), @Email varchar(100),
    @TenCu nvarchar(100), @DienThoaiCu varchar(15), @EmailCu varchar(100)
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;
    BEGIN TRY
        BEGIN TRANSACTION;
        IF NOT EXISTS (SELECT 1 FROM dbo.NGUOIDUNG WITH (HOLDLOCK) WHERE MaND = @MaND AND VaiTro = N'Admin' AND TrangThai = N'Hoạt động')
            THROW 51001, N'Tài khoản không có quyền quản lý khoa.', 1;
        UPDATE dbo.KHOA SET TenKhoa = @TenKhoa, DienThoai = @DienThoai, Email = @Email
        WHERE MaKhoa = @MaKhoa AND NOT EXISTS (SELECT TenKhoa, DienThoai, Email EXCEPT SELECT @TenCu, @DienThoaiCu, @EmailCu);
        IF @@ROWCOUNT = 0 THROW 51003, N'Khoa đã thay đổi hoặc đã bị xóa. Hãy tải lại.', 1;
        COMMIT;
    END TRY
    BEGIN CATCH
        IF XACT_STATE() <> 0 ROLLBACK;
        THROW;
    END CATCH
END;

GO

-- === SQL_STORED_PROCEDURE: dbo.sp_Khoa_Them ===

CREATE   PROCEDURE dbo.sp_Khoa_Them
    @MaND varchar(10), @MaKhoa varchar(10), @TenKhoa nvarchar(100), @DienThoai varchar(15), @Email varchar(100)
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;
    BEGIN TRY
        BEGIN TRANSACTION;
        IF NOT EXISTS (SELECT 1 FROM dbo.NGUOIDUNG WITH (HOLDLOCK) WHERE MaND = @MaND AND VaiTro = N'Admin' AND TrangThai = N'Hoạt động')
            THROW 51001, N'Tài khoản không có quyền quản lý khoa.', 1;
        INSERT dbo.KHOA (MaKhoa, TenKhoa, DienThoai, Email) VALUES (@MaKhoa, @TenKhoa, @DienThoai, @Email);
        COMMIT;
    END TRY
    BEGIN CATCH
        IF XACT_STATE() <> 0 ROLLBACK;
        THROW;
    END CATCH
END;

GO

-- === SQL_STORED_PROCEDURE: dbo.sp_Khoa_Xoa ===

CREATE   PROCEDURE dbo.sp_Khoa_Xoa
    @MaND varchar(10), @MaKhoa varchar(10), @TenCu nvarchar(100), @DienThoaiCu varchar(15), @EmailCu varchar(100)
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;
    BEGIN TRY
        BEGIN TRANSACTION;
        IF NOT EXISTS (SELECT 1 FROM dbo.NGUOIDUNG WITH (HOLDLOCK) WHERE MaND = @MaND AND VaiTro = N'Admin' AND TrangThai = N'Hoạt động')
            THROW 51001, N'Tài khoản không có quyền quản lý khoa.', 1;
        DELETE FROM dbo.KHOA WHERE MaKhoa = @MaKhoa AND NOT EXISTS (SELECT TenKhoa, DienThoai, Email EXCEPT SELECT @TenCu, @DienThoaiCu, @EmailCu);
        IF @@ROWCOUNT = 0 THROW 51003, N'Khoa đã thay đổi hoặc đã bị xóa. Hãy tải lại.', 1;
        COMMIT;
    END TRY
    BEGIN CATCH
        IF XACT_STATE() <> 0 ROLLBACK;
        THROW;
    END CATCH
END;

GO

-- === SQL_STORED_PROCEDURE: dbo.sp_Lich_ChonDuLieu ===
CREATE   PROCEDURE dbo.sp_Lich_ChonDuLieu
    @MaND varchar(10)
AS
BEGIN
    SET NOCOUNT ON;
        DECLARE @VaiTroND nvarchar(30), @MaKhoaND varchar(10);
        SELECT @VaiTroND = nd.VaiTro, @MaKhoaND = bmND.MaKhoa
        FROM dbo.NGUOIDUNG AS nd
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
END;
GO

-- === SQL_STORED_PROCEDURE: dbo.sp_Lich_Huy ===

CREATE   PROCEDURE dbo.sp_Lich_Huy
    @MaND varchar(10), @MaLich int,
    @MaLHPCu varchar(15), @MaPhongCu varchar(10), @NgayCu date, @TietBatDauCu tinyint, @TietKetThucCu tinyint, @TrangThaiCu nvarchar(50)
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;
    BEGIN TRY
        BEGIN TRANSACTION;
        IF NOT EXISTS (SELECT 1 FROM dbo.NGUOIDUNG WITH (HOLDLOCK) WHERE MaND = @MaND AND VaiTro = N'Admin' AND TrangThai = N'Hoạt động')
            THROW 51001, N'Chỉ Phòng Đào tạo (Admin) mới có quyền hủy buổi giảng dạy.', 1;
        DECLARE @KhoaNgay nvarchar(40) = N'MTA_LICH_' + CONVERT(nvarchar(10), @NgayCu, 120);
        EXEC sys.sp_getapplock @Resource = @KhoaNgay, @LockMode = 'Exclusive', @LockOwner = 'Transaction', @LockTimeout = 10000;
        IF NOT EXISTS (
            SELECT 1 FROM dbo.LICHGIANGDAY AS l WITH (UPDLOCK, HOLDLOCK)
            JOIN dbo.PHANCONGGIANGDAY AS pcCu WITH (HOLDLOCK) ON pcCu.MaPC = l.MaPC
            WHERE l.MaLich = @MaLich AND l.TrangThai <> N'Nghỉ'
              AND NOT EXISTS (SELECT pcCu.MaLHP, l.MaPhong, l.NgayHoc, l.TietBatDau, l.TietKetThuc, l.TrangThai
                              EXCEPT SELECT @MaLHPCu, @MaPhongCu, @NgayCu, @TietBatDauCu, @TietKetThucCu, @TrangThaiCu))
            THROW 51003, N'Buổi học đã thay đổi hoặc đã được hủy trước đó. Hãy tải lại.', 1;
        UPDATE dbo.LICHGIANGDAY SET TrangThai = N'Nghỉ' WHERE MaLich = @MaLich;
        SELECT @MaLich AS MaLich;
        COMMIT;
    END TRY
    BEGIN CATCH IF XACT_STATE() <> 0 ROLLBACK; THROW; END CATCH
END;

GO

-- === SQL_STORED_PROCEDURE: dbo.sp_Lich_LayTheoMa ===
CREATE   PROCEDURE dbo.sp_Lich_LayTheoMa
    @MaND varchar(10), @MaLich int
AS
BEGIN
    SET NOCOUNT ON;
        DECLARE @VaiTroND nvarchar(30), @MaKhoaND varchar(10);
        SELECT @VaiTroND = nd.VaiTro, @MaKhoaND = bmND.MaKhoa
        FROM dbo.NGUOIDUNG AS nd
        LEFT JOIN dbo.GIAOVIEN AS gvND ON gvND.MaGV = nd.MaGV
        LEFT JOIN dbo.BOMON AS bmND ON bmND.MaBM = gvND.MaBM
        WHERE nd.MaND = @MaND AND nd.VaiTro IN (N'Admin', N'Trưởng khoa') AND nd.TrangThai = N'Hoạt động';
        IF @VaiTroND IS NULL
            THROW 51001, N'Tài khoản không có quyền lập lịch giảng dạy.', 1;
        IF @VaiTroND = N'Trưởng khoa' AND @MaKhoaND IS NULL
            THROW 51001, N'Tài khoản Trưởng khoa chưa được gán vào khoa hợp lệ.', 1;
        SELECT l.MaLich, hp.MaLHP, hp.TenLop, mh.TenMH, hp.MaHK, hk.TenHK + N' (' + hk.NamHoc + N')' AS TenHK,
               l.MaPhong, p.TenPhong, p.SucChua, l.NgayHoc, l.TietBatDau, l.TietKetThuc,
               ISNULL(l.SoTiet, l.TietKetThuc - l.TietBatDau + 1) AS SoTiet,
               ISNULL(l.Thu, CASE DATEPART(weekday, l.NgayHoc) WHEN 1 THEN 8 ELSE DATEPART(weekday, l.NgayHoc) END) AS Thu,
               l.TrangThai,
               CASE WHEN ISNULL(g.SoLop, 0) > 0 THEN ISNULL(g.TongSiSo, 0) ELSE hp.SiSoToiDa END AS SiSoApDung,
               ISNULL(gvB.HoTen + N' (' + pcB.VaiTro + N')', N'') AS GiaoVienPhanCong,
               l.MaPC
        FROM dbo.LICHGIANGDAY AS l
        JOIN dbo.PHANCONGGIANGDAY AS pcB ON pcB.MaPC = l.MaPC
        JOIN dbo.LOPHOCPHAN AS hp ON hp.MaLHP = pcB.MaLHP
        JOIN dbo.MONHOC AS mh ON mh.MaMH = hp.MaMH
        JOIN dbo.BOMON AS bm ON bm.MaBM = mh.MaBM
        JOIN dbo.HOCKY AS hk ON hk.MaHK = hp.MaHK
        JOIN dbo.PHONGHOC AS p ON p.MaPhong = l.MaPhong
        LEFT JOIN dbo.GIAOVIEN AS gvB ON gvB.MaGV = pcB.MaGV
        OUTER APPLY (
            SELECT COUNT(*) AS SoLop, SUM(lcn.SiSo) AS TongSiSo
            FROM dbo.LHP_LCN AS gl JOIN dbo.LOPCHUYENNGANH AS lcn ON lcn.MaLCN = gl.MaLCN
            WHERE gl.MaLHP = hp.MaLHP
        ) AS g
        WHERE l.MaLich = @MaLich AND (@VaiTroND = N'Admin' OR bm.MaKhoa = @MaKhoaND);
END;
GO

-- === SQL_STORED_PROCEDURE: dbo.sp_Lich_LayTrang ===
CREATE   PROCEDURE dbo.sp_Lich_LayTrang
    @MaND varchar(10), @TuTim nvarchar(100), @LocHK varchar(10) = NULL,
    @LocPhong varchar(10) = NULL, @LocTrangThai nvarchar(50) = NULL,
    @TuNgay date = NULL, @DenNgay date = NULL, @Trang bigint, @CoTrang int
AS
BEGIN
    SET NOCOUNT ON;
        DECLARE @VaiTroND nvarchar(30), @MaKhoaND varchar(10);
        SELECT @VaiTroND = nd.VaiTro, @MaKhoaND = bmND.MaKhoa
        FROM dbo.NGUOIDUNG AS nd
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
        JOIN dbo.PHANCONGGIANGDAY AS pcB ON pcB.MaPC = l.MaPC
        JOIN dbo.LOPHOCPHAN AS hp ON hp.MaLHP = pcB.MaLHP
        JOIN dbo.MONHOC AS mh ON mh.MaMH = hp.MaMH
        JOIN dbo.BOMON AS bm ON bm.MaBM = mh.MaBM
        JOIN dbo.PHONGHOC AS p ON p.MaPhong = l.MaPhong
        WHERE (@VaiTroND = N'Admin' OR bm.MaKhoa = @MaKhoaND)
          AND (@LocHK IS NULL OR hp.MaHK = @LocHK)
          AND (@LocPhong IS NULL OR l.MaPhong = @LocPhong)
          AND (@LocTrangThai IS NULL OR l.TrangThai = @LocTrangThai)
          AND (@TuNgay IS NULL OR l.NgayHoc >= @TuNgay)
          AND (@DenNgay IS NULL OR l.NgayHoc <= @DenNgay)
          AND (@TuTim = N'' OR CHARINDEX(@TuTim, hp.MaLHP) > 0 OR CHARINDEX(@TuTim, hp.TenLop) > 0
               OR CHARINDEX(@TuTim, mh.TenMH) > 0 OR CHARINDEX(@TuTim, l.MaPhong) > 0 OR CHARINDEX(@TuTim, p.TenPhong) > 0) OPTION (RECOMPILE, MAXDOP 1, MAX_GRANT_PERCENT = 1);
        SET @TrangCuoi = CASE WHEN @Tong = 0 THEN 1 ELSE (@Tong - 1) / @CoTrang + 1 END;
        IF @Trang > @TrangCuoi SET @Trang = @TrangCuoi;
        SELECT @Tong AS Tong, @Trang AS Trang;

        ;WITH TrangKhoa AS (
            SELECT l.MaLich, ROW_NUMBER() OVER (ORDER BY l.NgayHoc DESC, l.TietBatDau ASC, l.MaLich ASC) AS ThuTu
            FROM dbo.LICHGIANGDAY AS l
            JOIN dbo.PHANCONGGIANGDAY AS pcB ON pcB.MaPC = l.MaPC
            JOIN dbo.LOPHOCPHAN AS hp ON hp.MaLHP = pcB.MaLHP
            JOIN dbo.MONHOC AS mh ON mh.MaMH = hp.MaMH
            JOIN dbo.BOMON AS bm ON bm.MaBM = mh.MaBM
            JOIN dbo.PHONGHOC AS p ON p.MaPhong = l.MaPhong
            WHERE (@VaiTroND = N'Admin' OR bm.MaKhoa = @MaKhoaND)
              AND (@LocHK IS NULL OR hp.MaHK = @LocHK)
              AND (@LocPhong IS NULL OR l.MaPhong = @LocPhong)
              AND (@LocTrangThai IS NULL OR l.TrangThai = @LocTrangThai)
              AND (@TuNgay IS NULL OR l.NgayHoc >= @TuNgay)
              AND (@DenNgay IS NULL OR l.NgayHoc <= @DenNgay)
              AND (@TuTim = N'' OR CHARINDEX(@TuTim, hp.MaLHP) > 0 OR CHARINDEX(@TuTim, hp.TenLop) > 0
                   OR CHARINDEX(@TuTim, mh.TenMH) > 0 OR CHARINDEX(@TuTim, l.MaPhong) > 0 OR CHARINDEX(@TuTim, p.TenPhong) > 0)
            ORDER BY l.NgayHoc DESC, l.TietBatDau ASC, l.MaLich ASC
            OFFSET ((@Trang - 1) * @CoTrang) ROWS FETCH NEXT @CoTrang ROWS ONLY
        )
        SELECT l.MaLich, hp.MaLHP, hp.TenLop, mh.TenMH, hp.MaHK, hk.TenHK + N' (' + hk.NamHoc + N')' AS TenHK,
               l.MaPhong, p.TenPhong, p.SucChua, l.NgayHoc, l.TietBatDau, l.TietKetThuc,
               ISNULL(l.SoTiet, l.TietKetThuc - l.TietBatDau + 1) AS SoTiet,
               ISNULL(l.Thu, CASE DATEPART(weekday, l.NgayHoc) WHEN 1 THEN 8 ELSE DATEPART(weekday, l.NgayHoc) END) AS Thu,
               l.TrangThai,
               CASE WHEN ISNULL(g.SoLop, 0) > 0 THEN ISNULL(g.TongSiSo, 0) ELSE hp.SiSoToiDa END AS SiSoApDung,
               ISNULL(gvB.HoTen + N' (' + pcB.VaiTro + N')', N'') AS GiaoVienPhanCong,
               l.MaPC
        FROM TrangKhoa AS tk
        JOIN dbo.LICHGIANGDAY AS l ON l.MaLich = tk.MaLich
        JOIN dbo.PHANCONGGIANGDAY AS pcB ON pcB.MaPC = l.MaPC
        JOIN dbo.LOPHOCPHAN AS hp ON hp.MaLHP = pcB.MaLHP
        JOIN dbo.MONHOC AS mh ON mh.MaMH = hp.MaMH
        JOIN dbo.HOCKY AS hk ON hk.MaHK = hp.MaHK
        JOIN dbo.PHONGHOC AS p ON p.MaPhong = l.MaPhong
        LEFT JOIN dbo.GIAOVIEN AS gvB ON gvB.MaGV = pcB.MaGV
        OUTER APPLY (
            SELECT COUNT(*) AS SoLop, SUM(lcn.SiSo) AS TongSiSo
            FROM dbo.LHP_LCN AS gl JOIN dbo.LOPCHUYENNGANH AS lcn ON lcn.MaLCN = gl.MaLCN
            WHERE gl.MaLHP = hp.MaLHP
        ) AS g
        ORDER BY tk.ThuTu OPTION (RECOMPILE, MAXDOP 1, MAX_GRANT_PERCENT = 1);
END;
GO

-- === SQL_STORED_PROCEDURE: dbo.sp_Lich_Sua ===

CREATE   PROCEDURE dbo.sp_Lich_Sua
    @MaND varchar(10), @MaLich int, @MaLHP varchar(15), @MaPhong varchar(10), @NgayHoc date,
    @TietBatDau tinyint, @TietKetThuc tinyint, @TrangThai nvarchar(50), @MaGVKiemTra varchar(10) = NULL,
    @MaLHPCu varchar(15), @MaPhongCu varchar(10), @NgayCu date, @TietBatDauCu tinyint, @TietKetThucCu tinyint, @TrangThaiCu nvarchar(50),
    @MaPC int = NULL, @MaPCCu int = NULL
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
        IF @TrangThai NOT IN (N'Bình thường', N'Đã học', N'Nghỉ', N'Thi') OR @NgayHoc IS NULL
           OR @TietBatDau < 1 OR @TietBatDau > 12 OR @TietKetThuc < 1 OR @TietKetThuc > 12 OR @TietBatDau > @TietKetThuc
            THROW 51004, N'Ngày học, khoảng tiết (1-12) hoặc trạng thái buổi học không hợp lệ.', 1;

        DECLARE @Ngay1 date = CASE WHEN @NgayCu <= @NgayHoc THEN @NgayCu ELSE @NgayHoc END;
        DECLARE @Ngay2 date = CASE WHEN @NgayCu >= @NgayHoc THEN @NgayCu ELSE @NgayHoc END;
        DECLARE @Khoa1 nvarchar(40) = N'MTA_LICH_' + CONVERT(nvarchar(10), @Ngay1, 120);
        DECLARE @Khoa2 nvarchar(40) = N'MTA_LICH_' + CONVERT(nvarchar(10), @Ngay2, 120);
        EXEC sys.sp_getapplock @Resource = @Khoa1, @LockMode = 'Exclusive', @LockOwner = 'Transaction', @LockTimeout = 10000;
        IF @Khoa2 <> @Khoa1
            EXEC sys.sp_getapplock @Resource = @Khoa2, @LockMode = 'Exclusive', @LockOwner = 'Transaction', @LockTimeout = 10000;

        DECLARE @LockDummy int, @LockGvCheck nvarchar(20);
        SELECT @LockDummy = COUNT(TrangThai) FROM dbo.LOPHOCPHAN WITH (UPDLOCK, HOLDLOCK) WHERE MaLHP IN (@MaLHP, @MaLHPCu);
        SELECT @LockDummy = COUNT(SiSo) FROM dbo.LOPCHUYENNGANH WITH (UPDLOCK, HOLDLOCK)
        WHERE MaLCN IN (SELECT MaLCN FROM dbo.LHP_LCN WITH (HOLDLOCK) WHERE MaLHP IN (@MaLHP, @MaLHPCu));

        DECLARE @DsGvSuaLock TABLE (MaGV varchar(10) PRIMARY KEY);
        INSERT INTO @DsGvSuaLock (MaGV)
        SELECT DISTINCT MaGV FROM dbo.PHANCONGGIANGDAY WHERE MaLHP IN (@MaLHP, @MaLHPCu) AND TrangThai = N'Đã duyệt';
        SELECT @LockGvCheck = MAX(gv.TrangThai)
        FROM dbo.GIAOVIEN AS gv WITH (UPDLOCK, HOLDLOCK)
        JOIN @DsGvSuaLock AS d ON d.MaGV = gv.MaGV;

        SELECT @LockDummy = COUNT(SucChua) FROM dbo.PHONGHOC WITH (UPDLOCK, HOLDLOCK) WHERE MaPhong IN (@MaPhong, @MaPhongCu);

        IF @VaiTroND = N'Trưởng khoa' AND (@MaKhoaND IS NULL
            OR NOT EXISTS (SELECT 1 FROM dbo.LOPHOCPHAN hp JOIN dbo.MONHOC mh ON mh.MaMH = hp.MaMH JOIN dbo.BOMON bm ON bm.MaBM = mh.MaBM WHERE hp.MaLHP = @MaLHPCu AND bm.MaKhoa = @MaKhoaND)
            OR NOT EXISTS (SELECT 1 FROM dbo.LOPHOCPHAN hp JOIN dbo.MONHOC mh ON mh.MaMH = hp.MaMH JOIN dbo.BOMON bm ON bm.MaBM = mh.MaBM WHERE hp.MaLHP = @MaLHP AND bm.MaKhoa = @MaKhoaND))
            THROW 51001, N'Trưởng khoa chỉ được sửa lịch giảng dạy của lớp học phần thuộc khoa mình.', 1;

        IF NOT EXISTS (
            SELECT 1 FROM dbo.LICHGIANGDAY AS l WITH (UPDLOCK, HOLDLOCK)
            JOIN dbo.PHANCONGGIANGDAY AS pcCu WITH (HOLDLOCK) ON pcCu.MaPC = l.MaPC
            WHERE l.MaLich = @MaLich AND NOT EXISTS (
                SELECT pcCu.MaLHP, l.MaPhong, l.NgayHoc, l.TietBatDau, l.TietKetThuc, l.TrangThai, l.MaPC
                EXCEPT SELECT @MaLHPCu, @MaPhongCu, @NgayCu, @TietBatDauCu, @TietKetThucCu, @TrangThaiCu, @MaPCCu))
            THROW 51003, N'Buổi học đã thay đổi hoặc đã bị xóa. Hãy tải lại.', 1;

        DECLARE @TrangThaiLop nvarchar(20), @NgayBD date, @NgayKT date, @SiSoToiDa int;
        SELECT @TrangThaiLop = hp.TrangThai, @NgayBD = hk.NgayBatDau, @NgayKT = hk.NgayKetThuc, @SiSoToiDa = hp.SiSoToiDa
        FROM dbo.LOPHOCPHAN AS hp JOIN dbo.HOCKY AS hk WITH (HOLDLOCK) ON hk.MaHK = hp.MaHK
        WHERE hp.MaLHP = @MaLHP;
        IF @TrangThaiLop IS NULL THROW 51006, N'Lớp học phần không tồn tại.', 1;
        IF @TrangThai <> N'Nghỉ' AND @TrangThaiLop = N'Đã hủy'
            THROW 51006, N'Không thể giữ lịch hoạt động cho lớp học phần đã hủy.', 1;
        IF @NgayHoc < @NgayBD OR @NgayHoc > @NgayKT
        BEGIN
            DECLARE @LoiHK nvarchar(220) = N'Ngày học ' + CONVERT(nvarchar(10), @NgayHoc, 103)
                + N' nằm ngoài học kỳ (' + CONVERT(nvarchar(10), @NgayBD, 103) + N' - ' + CONVERT(nvarchar(10), @NgayKT, 103) + N').';
            THROW 51006, @LoiHK, 1;
        END

        DECLARE @MaGVBuoi varchar(10) = NULL;
        IF @MaPC IS NOT NULL
        BEGIN
            SELECT @MaGVBuoi = MaGV FROM dbo.PHANCONGGIANGDAY WITH (HOLDLOCK)
            WHERE MaPC = @MaPC AND MaLHP = @MaLHP AND TrangThai = N'Đã duyệt' AND (@MaGVKiemTra IS NULL OR MaGV = @MaGVKiemTra);
            IF @MaGVBuoi IS NULL THROW 51006, N'Phân công được chọn không hợp lệ hoặc không thuộc lớp học phần.', 1;
        END
        ELSE IF @MaGVKiemTra IS NOT NULL
        BEGIN
            SELECT TOP (1) @MaPC = MaPC, @MaGVBuoi = MaGV FROM dbo.PHANCONGGIANGDAY WITH (HOLDLOCK)
            WHERE MaLHP = @MaLHP AND MaGV = @MaGVKiemTra AND TrangThai = N'Đã duyệt';
            IF @MaPC IS NULL THROW 51006, N'Giáo viên được chọn không thuộc phân công đang duyệt của lớp học phần.', 1;
        END
        ELSE
        BEGIN
            SELECT TOP (1) @MaPC = MaPC, @MaGVBuoi = MaGV FROM dbo.PHANCONGGIANGDAY WITH (HOLDLOCK)
            WHERE MaLHP = @MaLHP AND TrangThai = N'Đã duyệt'
            ORDER BY CASE WHEN MaPC = @MaPCCu THEN 0 ELSE 1 END, CASE WHEN VaiTro = N'Giảng chính' THEN 0 ELSE 1 END, MaPC;
            IF @MaPC IS NULL SET @MaPC = @MaPCCu;
        END

        IF @TrangThai <> N'Nghỉ'
        BEGIN
            IF NOT EXISTS (SELECT 1 FROM dbo.PHANCONGGIANGDAY WHERE MaLHP = @MaLHP AND TrangThai = N'Đã duyệt')
                THROW 51006, N'Lớp học phần chưa có phân công giảng dạy đã duyệt nên chưa thể lập lịch.', 1;

            DECLARE @SoLop int = 0, @TongGhep int = 0, @SiSoApDung int, @SucChua int;
            SELECT @SoLop = COUNT(*), @TongGhep = ISNULL(SUM(lcn.SiSo), 0)
            FROM dbo.LHP_LCN AS gl JOIN dbo.LOPCHUYENNGANH AS lcn ON lcn.MaLCN = gl.MaLCN WHERE gl.MaLHP = @MaLHP;
            SET @SiSoApDung = CASE WHEN @SoLop > 0 THEN @TongGhep ELSE @SiSoToiDa END;
            SELECT @SucChua = SucChua FROM dbo.PHONGHOC WHERE MaPhong = @MaPhong;
            IF @SucChua IS NULL THROW 51006, N'Phòng học không tồn tại.', 1;
            IF @SiSoApDung > @SucChua
                THROW 51005, N'Sức chứa phòng nhỏ hơn sĩ số áp dụng của lớp học phần.', 1;

            DECLARE @LhpTrung nvarchar(20), @TuTrung tinyint, @DenTrung tinyint, @TenTrung nvarchar(150);
            IF EXISTS (SELECT 1 FROM dbo.LICHGIANGDAY AS l2 WITH (HOLDLOCK)
                       JOIN dbo.PHANCONGGIANGDAY AS pcL2 WITH (HOLDLOCK) ON pcL2.MaPC = l2.MaPC
                       WHERE pcL2.MaLHP = @MaLHP AND l2.MaLich <> @MaLich AND l2.NgayHoc = @NgayHoc AND l2.TrangThai <> N'Nghỉ'
                         AND l2.TietBatDau <= @TietKetThuc AND @TietBatDau <= l2.TietKetThuc)
                THROW 51005, N'Lớp học phần đã có buổi giảng dạy trùng thời gian trong cùng ngày.', 1;

            SELECT TOP (1) @LhpTrung = pcL2.MaLHP, @TuTrung = l2.TietBatDau, @DenTrung = l2.TietKetThuc
            FROM dbo.LICHGIANGDAY AS l2 WITH (HOLDLOCK)
            JOIN dbo.PHANCONGGIANGDAY AS pcL2 WITH (HOLDLOCK) ON pcL2.MaPC = l2.MaPC
            WHERE l2.MaPhong = @MaPhong AND l2.MaLich <> @MaLich AND l2.NgayHoc = @NgayHoc AND l2.TrangThai <> N'Nghỉ'
              AND l2.TietBatDau <= @TietKetThuc AND @TietBatDau <= l2.TietKetThuc;
            IF @LhpTrung IS NOT NULL
            BEGIN
                DECLARE @LoiPh nvarchar(220) = N'Trùng lịch phòng ' + @MaPhong + N' với lớp ' + @LhpTrung
                    + N' (tiết ' + CAST(@TuTrung AS nvarchar(5)) + N'-' + CAST(@DenTrung AS nvarchar(5)) + N').';
                THROW 51005, @LoiPh, 1;
            END

            IF @MaGVBuoi IS NOT NULL
                SELECT TOP (1) @TenTrung = gv.HoTen + N' (' + @MaGVBuoi + N')', @LhpTrung = pc2b.MaLHP, @TuTrung = l2.TietBatDau, @DenTrung = l2.TietKetThuc
                FROM dbo.LICHGIANGDAY AS l2 WITH (HOLDLOCK)
                JOIN dbo.PHANCONGGIANGDAY AS pc2b WITH (HOLDLOCK) ON pc2b.MaPC = l2.MaPC
                JOIN dbo.GIAOVIEN AS gv ON gv.MaGV = @MaGVBuoi
                WHERE pc2b.MaLHP <> @MaLHP AND l2.MaLich <> @MaLich AND l2.NgayHoc = @NgayHoc AND l2.TrangThai <> N'Nghỉ'
                  AND l2.TietBatDau <= @TietKetThuc AND @TietBatDau <= l2.TietKetThuc
                  AND pc2b.MaGV = @MaGVBuoi;
            ELSE
                SELECT TOP (1) @TenTrung = gv.HoTen + N' (' + pc1.MaGV + N')', @LhpTrung = pc2b.MaLHP, @TuTrung = l2.TietBatDau, @DenTrung = l2.TietKetThuc
                FROM dbo.PHANCONGGIANGDAY AS pc1 WITH (HOLDLOCK)
                JOIN dbo.GIAOVIEN AS gv ON gv.MaGV = pc1.MaGV
                JOIN dbo.PHANCONGGIANGDAY AS pc2b WITH (HOLDLOCK) ON pc2b.MaLHP <> @MaLHP AND pc2b.MaGV = pc1.MaGV
                JOIN dbo.LICHGIANGDAY AS l2 WITH (HOLDLOCK) ON l2.MaPC = pc2b.MaPC AND l2.MaLich <> @MaLich AND l2.NgayHoc = @NgayHoc AND l2.TrangThai <> N'Nghỉ'
                    AND l2.TietBatDau <= @TietKetThuc AND @TietBatDau <= l2.TietKetThuc
                WHERE pc1.MaLHP = @MaLHP AND pc1.TrangThai = N'Đã duyệt';
            IF @LhpTrung IS NOT NULL
            BEGIN
                DECLARE @LoiGv nvarchar(240) = N'Trùng lịch giáo viên ' + @TenTrung + N' với lớp ' + @LhpTrung
                    + N' (tiết ' + CAST(@TuTrung AS nvarchar(5)) + N'-' + CAST(@DenTrung AS nvarchar(5)) + N').';
                THROW 51005, @LoiGv, 1;
            END

            SELECT TOP (1) @TenTrung = g1.MaLCN, @LhpTrung = pcL2.MaLHP, @TuTrung = l2.TietBatDau, @DenTrung = l2.TietKetThuc
            FROM dbo.LHP_LCN AS g1 WITH (HOLDLOCK)
            JOIN dbo.LHP_LCN AS g2 WITH (HOLDLOCK) ON g2.MaLCN = g1.MaLCN AND g2.MaLHP <> @MaLHP
            JOIN dbo.PHANCONGGIANGDAY AS pcL2 WITH (HOLDLOCK) ON pcL2.MaLHP = g2.MaLHP
            JOIN dbo.LICHGIANGDAY AS l2 WITH (HOLDLOCK) ON l2.MaPC = pcL2.MaPC AND l2.MaLich <> @MaLich AND l2.NgayHoc = @NgayHoc AND l2.TrangThai <> N'Nghỉ'
                AND l2.TietBatDau <= @TietKetThuc AND @TietBatDau <= l2.TietKetThuc
            WHERE g1.MaLHP = @MaLHP;
            IF @LhpTrung IS NOT NULL
            BEGIN
                DECLARE @LoiLcn nvarchar(240) = N'Trùng lịch lớp chuyên ngành ' + @TenTrung + N' với lớp ' + @LhpTrung
                    + N' (tiết ' + CAST(@TuTrung AS nvarchar(5)) + N'-' + CAST(@DenTrung AS nvarchar(5)) + N').';
                THROW 51005, @LoiLcn, 1;
            END
        END

        UPDATE dbo.LICHGIANGDAY
        SET MaPhong = @MaPhong, NgayHoc = @NgayHoc, TietBatDau = @TietBatDau, TietKetThuc = @TietKetThuc, TrangThai = @TrangThai, MaPC = @MaPC
        WHERE MaLich = @MaLich;
        SELECT @MaLich AS MaLich;
        COMMIT;
    END TRY
    BEGIN CATCH IF XACT_STATE() <> 0 ROLLBACK; THROW; END CATCH
END;

GO

-- === SQL_STORED_PROCEDURE: dbo.sp_LopChuyenNganh_LayTrang ===
CREATE   PROCEDURE dbo.sp_LopChuyenNganh_LayTrang
    @MaND varchar(10), @TuTim nvarchar(100), @LocBoMon varchar(20) = NULL, @Trang bigint, @CoTrang int
AS
BEGIN
    SET NOCOUNT ON;
        IF NOT EXISTS (SELECT 1 FROM dbo.NGUOIDUNG WHERE MaND = @MaND AND VaiTro = N'Admin' AND TrangThai = N'Hoạt động')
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
END;
GO

-- === SQL_STORED_PROCEDURE: dbo.sp_LopChuyenNganh_Sua ===

CREATE   PROCEDURE dbo.sp_LopChuyenNganh_Sua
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
            JOIN dbo.PHANCONGGIANGDAY AS pc WITH (HOLDLOCK) ON pc.MaLHP = hp.MaLHP
            JOIN dbo.LICHGIANGDAY AS l WITH (HOLDLOCK) ON l.MaPC = pc.MaPC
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

-- === SQL_STORED_PROCEDURE: dbo.sp_LopChuyenNganh_Them ===

CREATE   PROCEDURE dbo.sp_LopChuyenNganh_Them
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

-- === SQL_STORED_PROCEDURE: dbo.sp_LopChuyenNganh_Xoa ===

CREATE   PROCEDURE dbo.sp_LopChuyenNganh_Xoa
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

-- === SQL_STORED_PROCEDURE: dbo.sp_LopHocPhan_ChonDuLieu ===
CREATE   PROCEDURE dbo.sp_LopHocPhan_ChonDuLieu
    @MaND varchar(10)
AS
BEGIN
    SET NOCOUNT ON;
        DECLARE @VaiTroND nvarchar(30), @MaKhoaND varchar(10);
        SELECT @VaiTroND = nd.VaiTro, @MaKhoaND = bmND.MaKhoa
        FROM dbo.NGUOIDUNG AS nd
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
END;
GO

-- === SQL_STORED_PROCEDURE: dbo.sp_LopHocPhan_LayTheoMa ===
CREATE   PROCEDURE dbo.sp_LopHocPhan_LayTheoMa
    @MaND varchar(10), @MaLHP varchar(15)
AS
BEGIN
    SET NOCOUNT ON;
        DECLARE @VaiTroND nvarchar(30), @MaKhoaND varchar(10);
        SELECT @VaiTroND = nd.VaiTro, @MaKhoaND = bmND.MaKhoa
        FROM dbo.NGUOIDUNG AS nd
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
END;
GO

-- === SQL_STORED_PROCEDURE: dbo.sp_LopHocPhan_LayTrang ===
CREATE   PROCEDURE dbo.sp_LopHocPhan_LayTrang
    @MaND varchar(10), @TuTim nvarchar(100), @LocHK varchar(10) = NULL, @LocMH varchar(10) = NULL,
    @LocTrangThai nvarchar(40) = NULL, @Trang bigint, @CoTrang int, @LocBM varchar(20) = NULL
AS
BEGIN
    SET NOCOUNT ON;
        DECLARE @VaiTroND nvarchar(30), @MaKhoaND varchar(10);
        SELECT @VaiTroND = nd.VaiTro, @MaKhoaND = bmND.MaKhoa
        FROM dbo.NGUOIDUNG AS nd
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
END;
GO

-- === SQL_STORED_PROCEDURE: dbo.sp_LopHocPhan_Sua ===

CREATE   PROCEDURE dbo.sp_LopHocPhan_Sua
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
            JOIN dbo.PHANCONGGIANGDAY AS pc WITH (HOLDLOCK) ON pc.MaPC = l.MaPC
            JOIN dbo.HOCKY AS hk WITH (HOLDLOCK) ON hk.MaHK = @MaHK
            WHERE pc.MaLHP = @MaLHP AND (l.NgayHoc < hk.NgayBatDau OR l.NgayHoc > hk.NgayKetThuc)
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
            JOIN dbo.PHANCONGGIANGDAY AS pc WITH (HOLDLOCK) ON pc.MaPC = l.MaPC
            JOIN dbo.PHONGHOC AS p WITH (HOLDLOCK) ON p.MaPhong = l.MaPhong
            WHERE pc.MaLHP = @MaLHP AND @SiSoMoi > p.SucChua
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
        SELECT TOP (1) @LcnTrung = g2.MaLCN, @LhpTrung = pc2.MaLHP, @NgayTrung = l1.NgayHoc,
                       @TuTrung = l1.TietBatDau, @DenTrung = l1.TietKetThuc
        FROM @Moi AS m
        JOIN dbo.PHANCONGGIANGDAY AS pc1 WITH (HOLDLOCK) ON pc1.MaLHP = @MaLHP
        JOIN dbo.LICHGIANGDAY AS l1 WITH (HOLDLOCK) ON l1.MaPC = pc1.MaPC
        JOIN dbo.LHP_LCN AS g2 WITH (HOLDLOCK) ON g2.MaLCN = m.MaLCN AND g2.MaLHP <> @MaLHP
        JOIN dbo.PHANCONGGIANGDAY AS pc2 WITH (HOLDLOCK) ON pc2.MaLHP = g2.MaLHP
        JOIN dbo.LICHGIANGDAY AS l2 WITH (HOLDLOCK) ON l2.MaPC = pc2.MaPC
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

-- === SQL_STORED_PROCEDURE: dbo.sp_LopHocPhan_Them ===

CREATE   PROCEDURE dbo.sp_LopHocPhan_Them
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

-- === SQL_STORED_PROCEDURE: dbo.sp_LopHocPhan_Xoa ===

CREATE   PROCEDURE dbo.sp_LopHocPhan_Xoa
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

-- === SQL_STORED_PROCEDURE: dbo.sp_MonHoc_ChonBoMon ===
CREATE   PROCEDURE dbo.sp_MonHoc_ChonBoMon
    @MaND varchar(10)
AS
BEGIN
    SET NOCOUNT ON;
        DECLARE @VaiTroND nvarchar(30), @MaKhoaND varchar(10);
        SELECT @VaiTroND = nd.VaiTro, @MaKhoaND = bmND.MaKhoa
        FROM dbo.NGUOIDUNG AS nd
        LEFT JOIN dbo.GIAOVIEN AS gvND ON gvND.MaGV = nd.MaGV
        LEFT JOIN dbo.BOMON AS bmND ON bmND.MaBM = gvND.MaBM
        WHERE nd.MaND = @MaND AND nd.VaiTro IN (N'Admin', N'Trưởng khoa') AND nd.TrangThai = N'Hoạt động';
        IF @VaiTroND IS NULL
            THROW 51001, N'Tài khoản không có quyền quản lý môn học.', 1;
        SELECT MaBM, TenBM FROM dbo.BOMON
        WHERE @VaiTroND = N'Admin' OR MaKhoa = @MaKhoaND
        ORDER BY TenBM, MaBM;
END;
GO

-- === SQL_STORED_PROCEDURE: dbo.sp_MonHoc_LayTrang ===
CREATE   PROCEDURE dbo.sp_MonHoc_LayTrang
    @MaND varchar(10), @TuTim nvarchar(100), @LocBoMon varchar(20), @Trang bigint, @CoTrang int
AS
BEGIN
    SET NOCOUNT ON;
        DECLARE @VaiTroND nvarchar(30), @MaKhoaND varchar(10);
        SELECT @VaiTroND = nd.VaiTro, @MaKhoaND = bmND.MaKhoa
        FROM dbo.NGUOIDUNG AS nd
        LEFT JOIN dbo.GIAOVIEN AS gvND ON gvND.MaGV = nd.MaGV
        LEFT JOIN dbo.BOMON AS bmND ON bmND.MaBM = gvND.MaBM
        WHERE nd.MaND = @MaND AND nd.VaiTro IN (N'Admin', N'Trưởng khoa') AND nd.TrangThai = N'Hoạt động';
        IF @VaiTroND IS NULL
            THROW 51001, N'Tài khoản không có quyền quản lý môn học.', 1;
        IF @VaiTroND = N'Trưởng khoa' AND @MaKhoaND IS NULL
            THROW 51001, N'Tài khoản Trưởng khoa chưa được gán vào khoa hợp lệ.', 1;
        IF @Trang < 1 OR @CoTrang NOT IN (20, 50, 100)
            THROW 51002, N'Tham số trang không hợp lệ.', 1;
        DECLARE @Tong bigint, @TrangCuoi bigint;
        SELECT @Tong = COUNT_BIG(*)
        FROM dbo.MONHOC AS b
        JOIN dbo.BOMON AS k ON k.MaBM = b.MaBM
        WHERE (@VaiTroND = N'Admin' OR k.MaKhoa = @MaKhoaND)
          AND (@LocBoMon IS NULL OR b.MaBM = @LocBoMon)
          AND (CHARINDEX(@TuTim, b.MaMH) > 0 OR CHARINDEX(@TuTim, b.TenMH) > 0 OR @TuTim = N'');
        SET @TrangCuoi = CASE WHEN @Tong = 0 THEN 1 ELSE (@Tong - 1) / @CoTrang + 1 END;
        IF @Trang > @TrangCuoi SET @Trang = @TrangCuoi;
        SELECT @Tong AS Tong, @Trang AS Trang;
        SELECT b.MaMH, b.TenMH, b.SoTinChi, b.SoTietLT, b.SoTietTH, b.MaBM, k.TenBM, b.TongSoTiet
        FROM dbo.MONHOC AS b JOIN dbo.BOMON AS k ON k.MaBM = b.MaBM
        WHERE (@VaiTroND = N'Admin' OR k.MaKhoa = @MaKhoaND)
          AND (@LocBoMon IS NULL OR b.MaBM = @LocBoMon)
          AND (CHARINDEX(@TuTim, b.MaMH) > 0 OR CHARINDEX(@TuTim, b.TenMH) > 0 OR @TuTim = N'')
        ORDER BY b.MaMH OFFSET ((@Trang - 1) * @CoTrang) ROWS FETCH NEXT @CoTrang ROWS ONLY;
END;
GO

-- === SQL_STORED_PROCEDURE: dbo.sp_MonHoc_Sua ===

CREATE   PROCEDURE dbo.sp_MonHoc_Sua
    @MaND varchar(10), @MaMH varchar(10), @TenMH nvarchar(150), @SoTinChi tinyint, @SoTietLT int, @SoTietTH int, @MaBM varchar(20),
    @TenCu nvarchar(150), @TinChiCu tinyint, @LTCu int, @THCu int, @BoMonCu varchar(20)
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
            THROW 51001, N'Tài khoản không có quyền quản lý môn học.', 1;
        IF @VaiTroND = N'Trưởng khoa' AND (@MaKhoaND IS NULL
            OR NOT EXISTS (SELECT 1 FROM dbo.BOMON WITH (HOLDLOCK) WHERE MaBM = @BoMonCu AND MaKhoa = @MaKhoaND)
            OR NOT EXISTS (SELECT 1 FROM dbo.BOMON WITH (HOLDLOCK) WHERE MaBM = @MaBM AND MaKhoa = @MaKhoaND))
            THROW 51001, N'Trưởng khoa chỉ được sửa môn học thuộc các bộ môn trong khoa mình.', 1;
        UPDATE dbo.MONHOC SET TenMH = @TenMH, SoTinChi = @SoTinChi, SoTietLT = @SoTietLT, SoTietTH = @SoTietTH, MaBM = @MaBM
        WHERE MaMH = @MaMH
          AND (@VaiTroND = N'Admin' OR EXISTS (SELECT 1 FROM dbo.BOMON AS bm WHERE bm.MaBM = dbo.MONHOC.MaBM AND bm.MaKhoa = @MaKhoaND))
          AND NOT EXISTS (SELECT TenMH, SoTinChi, SoTietLT, SoTietTH, MaBM EXCEPT SELECT @TenCu, @TinChiCu, @LTCu, @THCu, @BoMonCu);
        IF @@ROWCOUNT = 0 THROW 51003, N'Môn học đã thay đổi hoặc đã bị xóa. Hãy tải lại.', 1;
        COMMIT;
    END TRY
    BEGIN CATCH
        IF XACT_STATE() <> 0 ROLLBACK;
        THROW;
    END CATCH
END;

GO

-- === SQL_STORED_PROCEDURE: dbo.sp_MonHoc_Them ===

CREATE   PROCEDURE dbo.sp_MonHoc_Them
    @MaND varchar(10), @MaMH varchar(10), @TenMH nvarchar(150), @SoTinChi tinyint, @SoTietLT int, @SoTietTH int, @MaBM varchar(20)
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
            THROW 51001, N'Tài khoản không có quyền quản lý môn học.', 1;
        IF @VaiTroND = N'Trưởng khoa' AND (@MaKhoaND IS NULL OR NOT EXISTS (
            SELECT 1 FROM dbo.BOMON WITH (HOLDLOCK) WHERE MaBM = @MaBM AND MaKhoa = @MaKhoaND))
            THROW 51001, N'Trưởng khoa chỉ được thêm môn học cho bộ môn thuộc khoa mình.', 1;
        INSERT dbo.MONHOC (MaMH, TenMH, SoTinChi, SoTietLT, SoTietTH, MaBM) VALUES (@MaMH, @TenMH, @SoTinChi, @SoTietLT, @SoTietTH, @MaBM);
        COMMIT;
    END TRY
    BEGIN CATCH
        IF XACT_STATE() <> 0 ROLLBACK;
        THROW;
    END CATCH
END;

GO

-- === SQL_STORED_PROCEDURE: dbo.sp_MonHoc_Xoa ===

CREATE   PROCEDURE dbo.sp_MonHoc_Xoa
    @MaND varchar(10), @MaMH varchar(10), @TenCu nvarchar(150), @TinChiCu tinyint, @LTCu int, @THCu int, @BoMonCu varchar(20)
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
            THROW 51001, N'Tài khoản không có quyền quản lý môn học.', 1;
        IF @VaiTroND = N'Trưởng khoa' AND (@MaKhoaND IS NULL
            OR NOT EXISTS (SELECT 1 FROM dbo.BOMON WITH (HOLDLOCK) WHERE MaBM = @BoMonCu AND MaKhoa = @MaKhoaND))
            THROW 51001, N'Trưởng khoa chỉ được xóa môn học thuộc khoa mình.', 1;
        DELETE FROM dbo.MONHOC
        WHERE MaMH = @MaMH
          AND (@VaiTroND = N'Admin' OR EXISTS (SELECT 1 FROM dbo.BOMON AS bm WHERE bm.MaBM = dbo.MONHOC.MaBM AND bm.MaKhoa = @MaKhoaND))
          AND NOT EXISTS (SELECT TenMH, SoTinChi, SoTietLT, SoTietTH, MaBM EXCEPT SELECT @TenCu, @TinChiCu, @LTCu, @THCu, @BoMonCu);
        IF @@ROWCOUNT = 0 THROW 51003, N'Môn học đã thay đổi hoặc đã bị xóa. Hãy tải lại.', 1;
        COMMIT;
    END TRY
    BEGIN CATCH
        IF XACT_STATE() <> 0 ROLLBACK;
        THROW;
    END CATCH
END;

GO

-- === SQL_STORED_PROCEDURE: dbo.sp_NguoiDung_ChonGiaoVien ===
CREATE   PROCEDURE dbo.sp_NguoiDung_ChonGiaoVien
    @MaND varchar(10)
AS
BEGIN
    SET NOCOUNT ON;
        IF NOT EXISTS (SELECT 1 FROM dbo.NGUOIDUNG WHERE MaND = @MaND AND VaiTro = N'Admin' AND TrangThai = N'Hoạt động')
            THROW 51001, N'Tài khoản không có quyền quản lý người dùng.', 1;
        SELECT MaGV, HoTen + N' (' + MaGV + N' · ' + TrangThai + N')' AS HienThi
        FROM dbo.GIAOVIEN
        ORDER BY HoTen, MaGV;
END;
GO

-- === SQL_STORED_PROCEDURE: dbo.sp_NguoiDung_DatLaiMatKhau ===

CREATE   PROCEDURE dbo.sp_NguoiDung_DatLaiMatKhau
    @MaND varchar(10),
    @MaSua varchar(10),
    @MatKhauBamMoi varchar(255)
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;
    BEGIN TRY
        BEGIN TRANSACTION;
        IF NOT EXISTS (SELECT 1 FROM dbo.NGUOIDUNG WITH (HOLDLOCK) WHERE MaND = @MaND AND VaiTro = N'Admin' AND TrangThai = N'Hoạt động')
            THROW 51001, N'Tài khoản không có quyền đặt lại mật khẩu.', 1;
        IF NULLIF(LTRIM(RTRIM(@MatKhauBamMoi)), '') IS NULL
            THROW 51002, N'Mật khẩu mới không được để trống.', 1;
        IF NOT EXISTS (SELECT 1 FROM dbo.NGUOIDUNG WITH (UPDLOCK, HOLDLOCK) WHERE MaND = @MaSua)
            THROW 51002, N'Tài khoản cần đặt lại mật khẩu không tồn tại.', 1;

        UPDATE dbo.NGUOIDUNG SET MatKhau = @MatKhauBamMoi WHERE MaND = @MaSua;
        COMMIT;
    END TRY
    BEGIN CATCH
        IF XACT_STATE() <> 0 ROLLBACK;
        THROW;
    END CATCH
END;

GO

-- === SQL_STORED_PROCEDURE: dbo.sp_NguoiDung_DoiMatKhau ===

CREATE   PROCEDURE dbo.sp_NguoiDung_DoiMatKhau
    @MaND varchar(10),
    @MatKhauBamCu varchar(255),
    @MatKhauBamMoi varchar(255)
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;
    BEGIN TRY
        BEGIN TRANSACTION;
        IF NULLIF(LTRIM(RTRIM(@MatKhauBamMoi)), '') IS NULL
            THROW 51002, N'Mật khẩu mới không được để trống.', 1;

        DECLARE @MkHien varchar(255), @TtHien nvarchar(20), @VtHien nvarchar(30);
        SELECT @MkHien = MatKhau, @TtHien = TrangThai, @VtHien = VaiTro
        FROM dbo.NGUOIDUNG WITH (UPDLOCK, HOLDLOCK) WHERE MaND = @MaND;
        IF @MkHien IS NULL OR @TtHien <> N'Hoạt động' OR @VtHien NOT IN (N'Admin', N'Trưởng khoa', N'Chủ nhiệm bộ môn', N'Giảng viên')
            THROW 51001, N'Tài khoản không còn quyền đổi mật khẩu.', 1;
        IF @MkHien <> @MatKhauBamCu
            THROW 51003, N'Mật khẩu tài khoản vừa thay đổi ở phiên khác. Hãy thử lại.', 1;

        UPDATE dbo.NGUOIDUNG SET MatKhau = @MatKhauBamMoi WHERE MaND = @MaND;
        COMMIT;
    END TRY
    BEGIN CATCH
        IF XACT_STATE() <> 0 ROLLBACK;
        THROW;
    END CATCH
END;

GO

-- === SQL_STORED_PROCEDURE: dbo.sp_NguoiDung_DoiTrangThai ===

CREATE   PROCEDURE dbo.sp_NguoiDung_DoiTrangThai
    @MaND varchar(10),
    @MaSua varchar(10),
    @TrangThaiCu nvarchar(20),
    @TrangThaiMoi nvarchar(20)
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;
    BEGIN TRY
        BEGIN TRANSACTION;
        IF NOT EXISTS (SELECT 1 FROM dbo.NGUOIDUNG WITH (HOLDLOCK) WHERE MaND = @MaND AND VaiTro = N'Admin' AND TrangThai = N'Hoạt động')
            THROW 51001, N'Tài khoản không có quyền quản lý người dùng.', 1;
        IF @TrangThaiMoi NOT IN (N'Hoạt động', N'Bị khóa')
            THROW 51002, N'Trạng thái tài khoản không hợp lệ.', 1;

        DECLARE @TtHien nvarchar(20), @VtHien nvarchar(30);
        SELECT @TtHien = TrangThai, @VtHien = VaiTro
        FROM dbo.NGUOIDUNG WITH (UPDLOCK, HOLDLOCK) WHERE MaND = @MaSua;
        IF @TtHien IS NULL
            THROW 51002, N'Tài khoản không tồn tại.', 1;
        IF @TtHien <> @TrangThaiCu
            THROW 51003, N'Trạng thái tài khoản vừa thay đổi ở phiên khác. Hãy tải lại.', 1;
        IF @MaSua = @MaND AND @TrangThaiMoi = N'Bị khóa'
            THROW 51004, N'Không thể tự khóa tài khoản đang đăng nhập.', 1;
        IF @VtHien = N'Admin' AND @TrangThaiMoi = N'Bị khóa'
           AND (SELECT COUNT(*) FROM dbo.NGUOIDUNG WITH (HOLDLOCK) WHERE VaiTro = N'Admin' AND TrangThai = N'Hoạt động' AND MaND <> @MaSua) = 0
            THROW 51004, N'Không thể khóa tài khoản Admin hoạt động cuối cùng.', 1;

        UPDATE dbo.NGUOIDUNG SET TrangThai = @TrangThaiMoi WHERE MaND = @MaSua;
        COMMIT;
    END TRY
    BEGIN CATCH
        IF XACT_STATE() <> 0 ROLLBACK;
        THROW;
    END CATCH
END;

GO

-- === SQL_STORED_PROCEDURE: dbo.sp_NguoiDung_LayHashCaNhan ===
CREATE   PROCEDURE dbo.sp_NguoiDung_LayHashCaNhan
    @MaND varchar(10)
AS
BEGIN
    SET NOCOUNT ON;
        DECLARE @Hash varchar(255);
        SELECT @Hash = MatKhau
        FROM dbo.NGUOIDUNG
        WHERE MaND = @MaND
          AND TrangThai = N'Hoạt động'
          AND VaiTro IN (N'Admin', N'Trưởng khoa', N'Chủ nhiệm bộ môn', N'Giảng viên');
        IF @Hash IS NULL
            THROW 51001, N'Tài khoản không còn hoạt động hoặc không có quyền đổi mật khẩu.', 1;
        SELECT @Hash AS MatKhau;
END;
GO

-- === SQL_STORED_PROCEDURE: dbo.sp_NguoiDung_LayTheoMa ===
CREATE   PROCEDURE dbo.sp_NguoiDung_LayTheoMa
    @MaND varchar(10),
    @MaCanLay varchar(10)
AS
BEGIN
    SET NOCOUNT ON;
        IF NOT EXISTS (SELECT 1 FROM dbo.NGUOIDUNG WHERE MaND = @MaND AND VaiTro = N'Admin' AND TrangThai = N'Hoạt động')
            THROW 51001, N'Tài khoản không có quyền quản lý người dùng.', 1;
        SELECT nd.MaND, nd.TenDangNhap, nd.VaiTro, nd.TrangThai, nd.MaGV,
               ISNULL(gv.HoTen, N'') AS HoTenGV, nd.NgayTao,
               CASE WHEN LEN(nd.MatKhau) = 60 AND LEFT(nd.MatKhau, 4) IN ('$2a$', '$2b$', '$2y$')
                    THEN N'Đã bảo mật' ELSE N'Cần đặt lại' END AS TinhTrangMatKhau
        FROM dbo.NGUOIDUNG AS nd
        LEFT JOIN dbo.GIAOVIEN AS gv ON gv.MaGV = nd.MaGV
        WHERE nd.MaND = @MaCanLay;
END;
GO

-- === SQL_STORED_PROCEDURE: dbo.sp_NguoiDung_LayTrang ===
CREATE   PROCEDURE dbo.sp_NguoiDung_LayTrang
    @MaND varchar(10),
    @TuTim nvarchar(100),
    @LocVaiTro nvarchar(30) = NULL,
    @LocTrangThai nvarchar(20) = NULL,
    @Trang bigint,
    @CoTrang int
AS
BEGIN
    SET NOCOUNT ON;
        IF NOT EXISTS (SELECT 1 FROM dbo.NGUOIDUNG WHERE MaND = @MaND AND VaiTro = N'Admin' AND TrangThai = N'Hoạt động')
            THROW 51001, N'Tài khoản không có quyền quản lý người dùng.', 1;
        IF @Trang < 1 OR @CoTrang NOT IN (20, 50, 100)
            THROW 51002, N'Tham số phân trang tài khoản không hợp lệ.', 1;

        DECLARE @Pat nvarchar(102) = CASE WHEN NULLIF(LTRIM(RTRIM(@TuTim)), N'') IS NULL THEN NULL
            ELSE N'%' + REPLACE(REPLACE(REPLACE(LTRIM(RTRIM(@TuTim)), N'!', N'!!'), N'%', N'!%'), N'_', N'!_') + N'%' END;
        DECLARE @Tong bigint = 0, @TrangCuoi bigint;

        SELECT @Tong = COUNT_BIG(*)
        FROM dbo.NGUOIDUNG AS nd
        LEFT JOIN dbo.GIAOVIEN AS gv ON gv.MaGV = nd.MaGV
        WHERE (@LocVaiTro IS NULL OR nd.VaiTro = @LocVaiTro)
          AND (@LocTrangThai IS NULL OR nd.TrangThai = @LocTrangThai)
          AND (@Pat IS NULL OR nd.MaND LIKE @Pat ESCAPE N'!' OR nd.TenDangNhap LIKE @Pat ESCAPE N'!'
               OR ISNULL(nd.MaGV, '') LIKE @Pat ESCAPE N'!' OR ISNULL(gv.HoTen, N'') LIKE @Pat ESCAPE N'!');

        SET @TrangCuoi = CASE WHEN @Tong = 0 THEN 1 ELSE (@Tong - 1) / @CoTrang + 1 END;
        IF @Trang > @TrangCuoi SET @Trang = @TrangCuoi;
        SELECT @Tong AS Tong, @Trang AS Trang;

        SELECT nd.MaND, nd.TenDangNhap, nd.VaiTro, nd.TrangThai, nd.MaGV,
               ISNULL(gv.HoTen, N'') AS HoTenGV, nd.NgayTao,
               CASE WHEN LEN(nd.MatKhau) = 60 AND LEFT(nd.MatKhau, 4) IN ('$2a$', '$2b$', '$2y$')
                    THEN N'Đã bảo mật' ELSE N'Cần đặt lại' END AS TinhTrangMatKhau
        FROM dbo.NGUOIDUNG AS nd
        LEFT JOIN dbo.GIAOVIEN AS gv ON gv.MaGV = nd.MaGV
        WHERE (@LocVaiTro IS NULL OR nd.VaiTro = @LocVaiTro)
          AND (@LocTrangThai IS NULL OR nd.TrangThai = @LocTrangThai)
          AND (@Pat IS NULL OR nd.MaND LIKE @Pat ESCAPE N'!' OR nd.TenDangNhap LIKE @Pat ESCAPE N'!'
               OR ISNULL(nd.MaGV, '') LIKE @Pat ESCAPE N'!' OR ISNULL(gv.HoTen, N'') LIKE @Pat ESCAPE N'!')
        ORDER BY nd.MaND
        OFFSET ((@Trang - 1) * @CoTrang) ROWS FETCH NEXT @CoTrang ROWS ONLY;
END;
GO

-- === SQL_STORED_PROCEDURE: dbo.sp_NguoiDung_Sua ===

CREATE   PROCEDURE dbo.sp_NguoiDung_Sua
    @MaND varchar(10),
    @MaSua varchar(10),
    @VaiTroCu nvarchar(30),
    @MaGVCu varchar(10) = NULL,
    @VaiTro nvarchar(30),
    @MaGV varchar(10) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;
    BEGIN TRY
        BEGIN TRANSACTION;
        IF NOT EXISTS (SELECT 1 FROM dbo.NGUOIDUNG WITH (HOLDLOCK) WHERE MaND = @MaND AND VaiTro = N'Admin' AND TrangThai = N'Hoạt động')
            THROW 51001, N'Tài khoản không có quyền quản lý người dùng.', 1;
        IF @VaiTro NOT IN (N'Admin', N'Trưởng khoa', N'Chủ nhiệm bộ môn', N'Giảng viên')
            THROW 51002, N'Vai trò người dùng không hợp lệ.', 1;

        DECLARE @VtHien nvarchar(30), @GvHien varchar(10);
        SELECT @VtHien = VaiTro, @GvHien = MaGV
        FROM dbo.NGUOIDUNG WITH (UPDLOCK, HOLDLOCK) WHERE MaND = @MaSua;
        IF @VtHien IS NULL
            THROW 51002, N'Tài khoản không tồn tại hoặc đã bị xóa.', 1;
        IF @VtHien <> @VaiTroCu OR ISNULL(@GvHien, '') <> ISNULL(@MaGVCu, '')
            THROW 51003, N'Thông tin tài khoản vừa thay đổi ở phiên khác. Hãy tải lại.', 1;
        IF @MaSua = @MaND AND @VaiTro <> N'Admin'
            THROW 51004, N'Không thể tự hạ quyền Admin của tài khoản đang đăng nhập.', 1;
        IF @VtHien = N'Admin' AND @VaiTro <> N'Admin'
           AND (SELECT COUNT(*) FROM dbo.NGUOIDUNG WITH (HOLDLOCK) WHERE VaiTro = N'Admin' AND TrangThai = N'Hoạt động' AND MaND <> @MaSua) = 0
            THROW 51004, N'Hệ thống phải có ít nhất một tài khoản Admin đang hoạt động.', 1;
        IF @MaGV IS NOT NULL AND NOT EXISTS (SELECT 1 FROM dbo.GIAOVIEN WITH (HOLDLOCK) WHERE MaGV = @MaGV)
            THROW 51002, N'Giáo viên liên kết không tồn tại.', 1;

        UPDATE dbo.NGUOIDUNG SET VaiTro = @VaiTro, MaGV = @MaGV WHERE MaND = @MaSua;
        COMMIT;
    END TRY
    BEGIN CATCH
        IF XACT_STATE() <> 0 ROLLBACK;
        THROW;
    END CATCH
END;

GO

-- === SQL_STORED_PROCEDURE: dbo.sp_NguoiDung_Them ===
CREATE   PROCEDURE dbo.sp_NguoiDung_Them
    @MaND varchar(10),
    @MaMoi varchar(10),
    @TenDangNhap varchar(50),
    @VaiTro nvarchar(30),
    @TrangThai nvarchar(20),
    @MaGV varchar(10) = NULL,
    @MatKhauBam varchar(255)
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;
    BEGIN TRY
        BEGIN TRANSACTION;
        IF NOT EXISTS (SELECT 1 FROM dbo.NGUOIDUNG WITH (HOLDLOCK) WHERE MaND = @MaND AND VaiTro = N'Admin' AND TrangThai = N'Hoạt động')
            THROW 51001, N'Tài khoản không có quyền quản lý người dùng.', 1;
        IF NULLIF(LTRIM(RTRIM(@MaMoi)), '') IS NULL OR NULLIF(LTRIM(RTRIM(@TenDangNhap)), '') IS NULL
           OR @VaiTro NOT IN (N'Admin', N'Trưởng khoa', N'Chủ nhiệm bộ môn', N'Giảng viên')
           OR @TrangThai NOT IN (N'Hoạt động', N'Bị khóa')
           OR NULLIF(LTRIM(RTRIM(@MatKhauBam)), '') IS NULL
            THROW 51002, N'Thông tin tài khoản mới hoặc định dạng mật khẩu không hợp lệ.', 1;
        IF EXISTS (SELECT 1 FROM dbo.NGUOIDUNG WITH (UPDLOCK, HOLDLOCK) WHERE MaND = @MaMoi)
            THROW 51004, N'Mã người dùng đã tồn tại.', 1;
        IF EXISTS (SELECT 1 FROM dbo.NGUOIDUNG WITH (UPDLOCK, HOLDLOCK) WHERE TenDangNhap = @TenDangNhap)
            THROW 51004, N'Tên đăng nhập đã được sử dụng.', 1;
        IF @MaGV IS NOT NULL AND NOT EXISTS (SELECT 1 FROM dbo.GIAOVIEN WITH (HOLDLOCK) WHERE MaGV = @MaGV)
            THROW 51002, N'Giáo viên liên kết không tồn tại.', 1;

        INSERT INTO dbo.NGUOIDUNG (MaND, TenDangNhap, MatKhau, VaiTro, TrangThai, MaGV)
        VALUES (@MaMoi, @TenDangNhap, @MatKhauBam, @VaiTro, @TrangThai, @MaGV);
        COMMIT;
    END TRY
    BEGIN CATCH
        IF XACT_STATE() <> 0 ROLLBACK;
        THROW;
    END CATCH
END;

GO

-- === SQL_STORED_PROCEDURE: dbo.sp_NhatKy_Ghi ===

CREATE   PROCEDURE dbo.sp_NhatKy_Ghi
    @MaND varchar(10),
    @HanhDong nvarchar(60),
    @DoiTuong nvarchar(60),
    @MaDoiTuong nvarchar(40) = NULL,
    @ChiTiet nvarchar(400) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @TenDangNhap varchar(50) = NULL;
    SELECT @TenDangNhap = TenDangNhap FROM dbo.NGUOIDUNG WHERE MaND = @MaND;
    INSERT dbo.NHATKY_HETHONG (MaND, TenDangNhap, HanhDong, DoiTuong, MaDoiTuong, ChiTiet)
    VALUES (@MaND, @TenDangNhap, @HanhDong, @DoiTuong, @MaDoiTuong, @ChiTiet);
END;

GO

-- === SQL_STORED_PROCEDURE: dbo.sp_NhatKy_LayTrang ===
CREATE   PROCEDURE dbo.sp_NhatKy_LayTrang
    @MaND varchar(10),
    @TuTim nvarchar(100),
    @LocDoiTuong nvarchar(60) = NULL,
    @TuNgay date = NULL,
    @DenNgay date = NULL,
    @Trang bigint,
    @CoTrang int
AS
BEGIN
    SET NOCOUNT ON;
        IF NOT EXISTS (SELECT 1 FROM dbo.NGUOIDUNG WHERE MaND = @MaND AND VaiTro = N'Admin' AND TrangThai = N'Hoạt động')
            THROW 51001, N'Tài khoản không có quyền xem nhật ký hệ thống.', 1;
        IF @Trang < 1 OR @CoTrang NOT IN (20, 50, 100)
            THROW 51002, N'Tham số trang không hợp lệ.', 1;

        DECLARE @DenThoiGian datetime2(0) = CASE WHEN @DenNgay IS NULL THEN NULL ELSE DATEADD(day, 1, CAST(@DenNgay AS datetime2(0))) END;
        DECLARE @Tong bigint, @TrangCuoi bigint;
        SELECT @Tong = COUNT_BIG(*)
        FROM dbo.NHATKY_HETHONG AS nk
        WHERE (@LocDoiTuong IS NULL OR nk.DoiTuong = @LocDoiTuong)
          AND (@TuNgay IS NULL OR nk.ThoiGian >= CAST(@TuNgay AS datetime2(0)))
          AND (@DenThoiGian IS NULL OR nk.ThoiGian < @DenThoiGian)
          AND (@TuTim = N'' OR CHARINDEX(@TuTim, ISNULL(nk.TenDangNhap, '')) > 0
               OR CHARINDEX(@TuTim, nk.HanhDong) > 0 OR CHARINDEX(@TuTim, nk.DoiTuong) > 0
               OR CHARINDEX(@TuTim, ISNULL(nk.MaDoiTuong, N'')) > 0 OR CHARINDEX(@TuTim, ISNULL(nk.ChiTiet, N'')) > 0);

        SET @TrangCuoi = CASE WHEN @Tong = 0 THEN 1 ELSE (@Tong - 1) / @CoTrang + 1 END;
        IF @Trang > @TrangCuoi SET @Trang = @TrangCuoi;
        SELECT @Tong AS Tong, @Trang AS Trang;

        SELECT nk.MaNK, nk.ThoiGian, ISNULL(nk.MaND, '') AS MaND, ISNULL(nk.TenDangNhap, '') AS TenDangNhap,
               nk.HanhDong, nk.DoiTuong, ISNULL(nk.MaDoiTuong, N'') AS MaDoiTuong, ISNULL(nk.ChiTiet, N'') AS ChiTiet
        FROM dbo.NHATKY_HETHONG AS nk
        WHERE (@LocDoiTuong IS NULL OR nk.DoiTuong = @LocDoiTuong)
          AND (@TuNgay IS NULL OR nk.ThoiGian >= CAST(@TuNgay AS datetime2(0)))
          AND (@DenThoiGian IS NULL OR nk.ThoiGian < @DenThoiGian)
          AND (@TuTim = N'' OR CHARINDEX(@TuTim, ISNULL(nk.TenDangNhap, '')) > 0
               OR CHARINDEX(@TuTim, nk.HanhDong) > 0 OR CHARINDEX(@TuTim, nk.DoiTuong) > 0
               OR CHARINDEX(@TuTim, ISNULL(nk.MaDoiTuong, N'')) > 0 OR CHARINDEX(@TuTim, ISNULL(nk.ChiTiet, N'')) > 0)
        ORDER BY nk.ThoiGian DESC, nk.MaNK DESC
        OFFSET ((@Trang - 1) * @CoTrang) ROWS FETCH NEXT @CoTrang ROWS ONLY;
END;
GO

-- === SQL_STORED_PROCEDURE: dbo.sp_PhanCong_ChonDuLieu ===
CREATE   PROCEDURE dbo.sp_PhanCong_ChonDuLieu
    @MaND varchar(10)
AS
BEGIN
    SET NOCOUNT ON;
        DECLARE @VaiTro nvarchar(30), @MaBMND varchar(20), @MaKhoaND varchar(10);
        SELECT @VaiTro = nd.VaiTro, @MaBMND = gv.MaBM, @MaKhoaND = bm.MaKhoa
        FROM dbo.NGUOIDUNG AS nd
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
END;
GO

-- === SQL_STORED_PROCEDURE: dbo.sp_PhanCong_Duyet ===

CREATE   PROCEDURE dbo.sp_PhanCong_Duyet
    @MaND varchar(10), @MaPC int, @MaLHP varchar(15),
    @MaGVCu varchar(10), @VaiTroCu nvarchar(20), @SoTietCu int, @NgayCu date, @TrangThaiCu nvarchar(20)
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;
    BEGIN TRY
        BEGIN TRANSACTION;
        DECLARE @VaiTroND nvarchar(30), @MaKhoaND varchar(10);
        SELECT @VaiTroND = nd.VaiTro, @MaKhoaND = bm.MaKhoa
        FROM dbo.NGUOIDUNG AS nd WITH (HOLDLOCK)
        LEFT JOIN dbo.GIAOVIEN AS gv ON gv.MaGV = nd.MaGV
        LEFT JOIN dbo.BOMON AS bm ON bm.MaBM = gv.MaBM
        WHERE nd.MaND = @MaND AND nd.TrangThai = N'Hoạt động' AND nd.VaiTro IN (N'Admin', N'Trưởng khoa');
        IF @VaiTroND IS NULL
            THROW 51001, N'Tài khoản không có quyền duyệt phân công giảng dạy.', 1;

        DECLARE @TrangThaiLop nvarchar(20), @SoTietYeuCau int, @MaKhoaLop varchar(10);
        SELECT @TrangThaiLop = hp.TrangThai,
               @SoTietYeuCau = ISNULL(mh.TongSoTiet, mh.SoTietLT + mh.SoTietTH),
               @MaKhoaLop = bm.MaKhoa
        FROM dbo.LOPHOCPHAN AS hp WITH (UPDLOCK, HOLDLOCK)
        JOIN dbo.MONHOC AS mh WITH (HOLDLOCK) ON mh.MaMH = hp.MaMH
        JOIN dbo.BOMON AS bm WITH (HOLDLOCK) ON bm.MaBM = mh.MaBM
        WHERE hp.MaLHP = @MaLHP;
        IF @TrangThaiLop IS NULL THROW 51006, N'Lớp học phần không tồn tại.', 1;
        IF @VaiTroND = N'Trưởng khoa' AND (@MaKhoaND IS NULL OR @MaKhoaLop <> @MaKhoaND)
            THROW 51001, N'Trưởng khoa chỉ được duyệt phân công thuộc khoa mình.', 1;
        IF @TrangThaiLop <> N'Đang mở'
            THROW 51006, N'Chỉ duyệt phân công cho lớp học phần đang mở.', 1;

        DECLARE @TrangThaiGV nvarchar(20);
        SELECT @TrangThaiGV = TrangThai FROM dbo.GIAOVIEN WITH (UPDLOCK, HOLDLOCK) WHERE MaGV = @MaGVCu;
        IF @TrangThaiGV IS NULL OR @TrangThaiGV <> N'Đang giảng dạy'
            THROW 51005, N'Giáo viên được đề xuất hiện không còn ở trạng thái Đang giảng dạy.', 1;

        IF NOT EXISTS (
            SELECT 1 FROM dbo.PHANCONGGIANGDAY WITH (UPDLOCK, HOLDLOCK)
            WHERE MaPC = @MaPC AND MaLHP = @MaLHP AND TrangThai = N'Chờ duyệt'
              AND NOT EXISTS (SELECT MaGV, VaiTro, SoTietPhanCong, NgayPhanCong, TrangThai
                              EXCEPT SELECT @MaGVCu, @VaiTroCu, @SoTietCu, @NgayCu, @TrangThaiCu))
            THROW 51003, N'Phân công đã được xử lý hoặc thay đổi ở phiên khác. Hãy tải lại.', 1;

        IF EXISTS (SELECT 1 FROM dbo.PHANCONGGIANGDAY WITH (HOLDLOCK) WHERE MaLHP = @MaLHP AND MaGV = @MaGVCu AND TrangThai = N'Đã duyệt' AND MaPC <> @MaPC)
            THROW 51004, N'Giáo viên này đã có phân công đang duyệt khác trong lớp học phần.', 1;

        DECLARE @NgayTrungLich date, @TuTrungLich tinyint, @DenTrungLich tinyint, @LhpTrungLich varchar(15);
        SELECT TOP (1)
               @NgayTrungLich = l1.NgayHoc,
               @TuTrungLich = l1.TietBatDau,
               @DenTrungLich = l1.TietKetThuc,
               @LhpTrungLich = pc2b.MaLHP
        FROM dbo.LICHGIANGDAY AS l1 WITH (HOLDLOCK)
        JOIN dbo.PHANCONGGIANGDAY AS pc1b WITH (HOLDLOCK) ON pc1b.MaPC = l1.MaPC
        JOIN dbo.LICHGIANGDAY AS l2 WITH (HOLDLOCK)
          ON l2.NgayHoc = l1.NgayHoc
         AND l2.TrangThai <> N'Nghỉ'
         AND l1.TietBatDau <= l2.TietKetThuc
         AND l2.TietBatDau <= l1.TietKetThuc
        JOIN dbo.PHANCONGGIANGDAY AS pc2b WITH (HOLDLOCK) ON pc2b.MaPC = l2.MaPC
        WHERE pc1b.MaLHP = @MaLHP
          AND l1.MaPC IS NULL
          AND l1.TrangThai <> N'Nghỉ'
          AND pc2b.MaLHP <> @MaLHP
          AND pc2b.MaGV = @MaGVCu AND pc2b.TrangThai = N'Đã duyệt'
        ORDER BY l1.NgayHoc, l1.TietBatDau, l1.MaLich;
        IF @LhpTrungLich IS NOT NULL
        BEGIN
            DECLARE @LoiTrungLich nvarchar(260) = N'Không thể duyệt vì giáo viên ' + @MaGVCu
                + N' bị trùng giờ với lớp ' + @LhpTrungLich
                + N' vào ngày ' + CONVERT(nvarchar(10), @NgayTrungLich, 103)
                + N' (tiết ' + CAST(@TuTrungLich AS nvarchar(5)) + N'-' + CAST(@DenTrungLich AS nvarchar(5))
                + N') do lớp ' + @MaLHP + N' đã có lịch chung.';
            THROW 51005, @LoiTrungLich, 1;
        END

        DECLARE @TongGC int = 0, @TongTG int = 0;
        SELECT @TongGC = ISNULL(SUM(CASE WHEN VaiTro = N'Giảng chính' THEN SoTietPhanCong ELSE 0 END), 0),
               @TongTG = ISNULL(SUM(CASE WHEN VaiTro = N'Trợ giảng' THEN SoTietPhanCong ELSE 0 END), 0)
        FROM dbo.PHANCONGGIANGDAY WITH (HOLDLOCK) WHERE MaLHP = @MaLHP AND TrangThai = N'Đã duyệt';

        IF @VaiTroCu = N'Giảng chính' AND @TongGC + @SoTietCu > @SoTietYeuCau
            THROW 51004, N'Tổng tiết giảng chính sau duyệt vượt quá số tiết yêu cầu của lớp học phần.', 1;
        IF @VaiTroCu = N'Trợ giảng' AND @TongTG + @SoTietCu > @SoTietYeuCau
            THROW 51004, N'Tổng tiết trợ giảng sau duyệt vượt quá số tiết của môn học.', 1;

        UPDATE dbo.PHANCONGGIANGDAY
        SET TrangThai = N'Đã duyệt', NguoiDuyet = @MaND, NgayDuyet = SYSDATETIME(), LyDoTuChoi = NULL
        WHERE MaPC = @MaPC;
        DECLARE @MoiGC int = @TongGC + CASE WHEN @VaiTroCu = N'Giảng chính' THEN @SoTietCu ELSE 0 END;
        DECLARE @MoiTG int = @TongTG + CASE WHEN @VaiTroCu = N'Trợ giảng' THEN @SoTietCu ELSE 0 END;
        SELECT @MaPC AS MaPC, @MoiGC AS TietGiangChinh, @MoiTG AS TietTroGiang,
               CASE WHEN @SoTietYeuCau > @MoiGC THEN @SoTietYeuCau - @MoiGC ELSE 0 END AS SoTietConLai;
        COMMIT;
    END TRY
    BEGIN CATCH
        IF XACT_STATE() <> 0 ROLLBACK;
        THROW;
    END CATCH
END;

GO

-- === SQL_STORED_PROCEDURE: dbo.sp_PhanCong_Huy ===

CREATE   PROCEDURE dbo.sp_PhanCong_Huy
    @MaND varchar(10), @MaPC int, @MaLHP varchar(15),
    @MaGVCu varchar(10), @VaiTroCu nvarchar(20), @SoTietCu int, @NgayCu date, @TrangThaiCu nvarchar(20)
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;
    BEGIN TRY
        BEGIN TRANSACTION;
        IF NOT EXISTS (SELECT 1 FROM dbo.NGUOIDUNG WITH (HOLDLOCK) WHERE MaND = @MaND AND TrangThai = N'Hoạt động' AND VaiTro = N'Admin')
            THROW 51001, N'Không có quyền thực hiện.', 1;

        DECLARE @SoTietYeuCau int = 0;
        SELECT @SoTietYeuCau = ISNULL(mh.TongSoTiet, mh.SoTietLT + mh.SoTietTH)
        FROM dbo.LOPHOCPHAN AS hp WITH (UPDLOCK, HOLDLOCK)
        JOIN dbo.MONHOC AS mh WITH (HOLDLOCK) ON mh.MaMH = hp.MaMH
        WHERE hp.MaLHP = @MaLHP;

        IF NOT EXISTS (
            SELECT 1 FROM dbo.PHANCONGGIANGDAY WITH (UPDLOCK, HOLDLOCK)
            WHERE MaPC = @MaPC AND MaLHP = @MaLHP AND TrangThai IN (N'Chờ duyệt', N'Đã duyệt')
              AND NOT EXISTS (SELECT MaGV, VaiTro, SoTietPhanCong, NgayPhanCong, TrangThai
                              EXCEPT SELECT @MaGVCu, @VaiTroCu, @SoTietCu, @NgayCu, @TrangThaiCu))
            THROW 51003, N'Dữ liệu đã thay đổi, hãy tải lại.', 1;

        IF @TrangThaiCu = N'Đã duyệt' AND EXISTS (SELECT 1 FROM dbo.LICHGIANGDAY WITH (HOLDLOCK) WHERE MaPC = @MaPC AND TrangThai <> N'Nghỉ')
            THROW 51005, N'Phân công đang có lịch dạy, hãy hủy lịch trước.', 1;
        IF @TrangThaiCu = N'Đã duyệt' AND EXISTS (SELECT 1 FROM dbo.LICHGIANGDAY AS lg WITH (HOLDLOCK) JOIN dbo.PHANCONGGIANGDAY AS pcc WITH (HOLDLOCK) ON pcc.MaPC = lg.MaPC WHERE pcc.MaLHP = @MaLHP AND lg.TrangThai <> N'Nghỉ')
           AND NOT EXISTS (SELECT 1 FROM dbo.PHANCONGGIANGDAY WHERE MaLHP = @MaLHP AND MaPC <> @MaPC AND TrangThai = N'Đã duyệt' AND VaiTro = N'Giảng chính')
            THROW 51005, N'Lớp vẫn còn lịch học, cần ít nhất một giảng chính.', 1;

        UPDATE dbo.PHANCONGGIANGDAY SET TrangThai = N'Đã hủy' WHERE MaPC = @MaPC;

        DECLARE @MoiGC int = 0, @MoiTG int = 0;
        SELECT @MoiGC = ISNULL(SUM(CASE WHEN VaiTro = N'Giảng chính' THEN SoTietPhanCong ELSE 0 END), 0),
               @MoiTG = ISNULL(SUM(CASE WHEN VaiTro = N'Trợ giảng' THEN SoTietPhanCong ELSE 0 END), 0)
        FROM dbo.PHANCONGGIANGDAY WHERE MaLHP = @MaLHP AND TrangThai = N'Đã duyệt';
        SELECT @MaPC AS MaPC, @MoiGC AS TietGiangChinh, @MoiTG AS TietTroGiang,
               CASE WHEN @SoTietYeuCau > @MoiGC THEN @SoTietYeuCau - @MoiGC ELSE 0 END AS SoTietConLai;
        COMMIT;
    END TRY
    BEGIN CATCH
        IF XACT_STATE() <> 0 ROLLBACK;
        THROW;
    END CATCH
END;

GO

-- === SQL_STORED_PROCEDURE: dbo.sp_PhanCong_LayGiaoVien ===
CREATE   PROCEDURE dbo.sp_PhanCong_LayGiaoVien
    @MaND varchar(10), @TuTim nvarchar(100), @LocKhoa varchar(10) = NULL,
    @LocBM varchar(20) = NULL, @LocHK varchar(10) = NULL,
    @MaBMUuTien varchar(20) = NULL, @ChiDangDay bit = 0, @Trang bigint, @CoTrang int
AS
BEGIN
    SET NOCOUNT ON;
        DECLARE @VaiTro nvarchar(30), @MaBMND varchar(20), @MaKhoaND varchar(10);
        SELECT @VaiTro = nd.VaiTro, @MaBMND = gv.MaBM, @MaKhoaND = bm.MaKhoa
        FROM dbo.NGUOIDUNG AS nd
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
END;
GO

-- === SQL_STORED_PROCEDURE: dbo.sp_PhanCong_LayTheoLop ===
CREATE   PROCEDURE dbo.sp_PhanCong_LayTheoLop
    @MaND varchar(10), @MaLHP varchar(15)
AS
BEGIN
    SET NOCOUNT ON;
        DECLARE @VaiTro nvarchar(30), @MaBMND varchar(20), @MaKhoaND varchar(10);
        SELECT @VaiTro = nd.VaiTro, @MaBMND = gv.MaBM, @MaKhoaND = bm.MaKhoa
        FROM dbo.NGUOIDUNG AS nd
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
END;
GO

-- === SQL_STORED_PROCEDURE: dbo.sp_PhanCong_LayTrang ===
CREATE   PROCEDURE dbo.sp_PhanCong_LayTrang
    @MaND varchar(10), @TuTim nvarchar(100), @LocHK varchar(10) = NULL,
    @LocKhoa varchar(10) = NULL, @LocBM varchar(20) = NULL,
    @LocTrangThai nvarchar(30) = NULL, @Trang bigint, @CoTrang int
AS
BEGIN
    SET NOCOUNT ON;
        DECLARE @VaiTro nvarchar(30), @MaBMND varchar(20), @MaKhoaND varchar(10);
        SELECT @VaiTro = nd.VaiTro, @MaBMND = gv.MaBM, @MaKhoaND = bm.MaKhoa
        FROM dbo.NGUOIDUNG AS nd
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
END;
GO

-- === SQL_STORED_PROCEDURE: dbo.sp_PhanCong_TuChoi ===

CREATE   PROCEDURE dbo.sp_PhanCong_TuChoi
    @MaND varchar(10), @MaPC int, @MaLHP varchar(15),
    @MaGVCu varchar(10), @VaiTroCu nvarchar(20), @SoTietCu int, @NgayCu date, @TrangThaiCu nvarchar(20),
    @LyDoTuChoi nvarchar(300) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;
    BEGIN TRY
        BEGIN TRANSACTION;
        DECLARE @VaiTroND nvarchar(30), @MaKhoaND varchar(10);
        SELECT @VaiTroND = nd.VaiTro, @MaKhoaND = bm.MaKhoa
        FROM dbo.NGUOIDUNG AS nd WITH (HOLDLOCK)
        LEFT JOIN dbo.GIAOVIEN AS gv ON gv.MaGV = nd.MaGV
        LEFT JOIN dbo.BOMON AS bm ON bm.MaBM = gv.MaBM
        WHERE nd.MaND = @MaND AND nd.TrangThai = N'Hoạt động' AND nd.VaiTro IN (N'Admin', N'Trưởng khoa');
        IF @VaiTroND IS NULL
            THROW 51001, N'Tài khoản không có quyền từ chối phân công giảng dạy.', 1;

        DECLARE @SoTietYeuCau int = 0, @MaKhoaLop varchar(10);
        SELECT @SoTietYeuCau = ISNULL(mh.TongSoTiet, mh.SoTietLT + mh.SoTietTH),
               @MaKhoaLop = bm.MaKhoa
        FROM dbo.LOPHOCPHAN AS hp WITH (UPDLOCK, HOLDLOCK)
        JOIN dbo.MONHOC AS mh WITH (HOLDLOCK) ON mh.MaMH = hp.MaMH
        JOIN dbo.BOMON AS bm WITH (HOLDLOCK) ON bm.MaBM = mh.MaBM
        WHERE hp.MaLHP = @MaLHP;
        IF @MaKhoaLop IS NULL THROW 51006, N'Lớp học phần không tồn tại.', 1;
        IF @VaiTroND = N'Trưởng khoa' AND (@MaKhoaND IS NULL OR @MaKhoaLop <> @MaKhoaND)
            THROW 51001, N'Trưởng khoa chỉ được từ chối phân công thuộc khoa mình.', 1;

        IF NOT EXISTS (
            SELECT 1 FROM dbo.PHANCONGGIANGDAY WITH (UPDLOCK, HOLDLOCK)
            WHERE MaPC = @MaPC AND MaLHP = @MaLHP AND TrangThai = N'Chờ duyệt'
              AND NOT EXISTS (SELECT MaGV, VaiTro, SoTietPhanCong, NgayPhanCong, TrangThai
                              EXCEPT SELECT @MaGVCu, @VaiTroCu, @SoTietCu, @NgayCu, @TrangThaiCu))
            THROW 51003, N'Phân công đã được xử lý hoặc thay đổi ở phiên khác. Hãy tải lại.', 1;

        UPDATE dbo.PHANCONGGIANGDAY
        SET TrangThai = N'Từ chối', NguoiDuyet = @MaND, NgayDuyet = SYSDATETIME(),
            LyDoTuChoi = NULLIF(LTRIM(RTRIM(@LyDoTuChoi)), N'')
        WHERE MaPC = @MaPC;
        DECLARE @MoiGC int = 0, @MoiTG int = 0;
        SELECT @MoiGC = ISNULL(SUM(CASE WHEN VaiTro = N'Giảng chính' THEN SoTietPhanCong ELSE 0 END), 0),
               @MoiTG = ISNULL(SUM(CASE WHEN VaiTro = N'Trợ giảng' THEN SoTietPhanCong ELSE 0 END), 0)
        FROM dbo.PHANCONGGIANGDAY WHERE MaLHP = @MaLHP AND TrangThai = N'Đã duyệt';
        SELECT @MaPC AS MaPC, @MoiGC AS TietGiangChinh, @MoiTG AS TietTroGiang,
               CASE WHEN @SoTietYeuCau > @MoiGC THEN @SoTietYeuCau - @MoiGC ELSE 0 END AS SoTietConLai;
        COMMIT;
    END TRY
    BEGIN CATCH
        IF XACT_STATE() <> 0 ROLLBACK;
        THROW;
    END CATCH
END;

GO

-- === SQL_STORED_PROCEDURE: dbo.sp_PhanCongGiangDay ===

CREATE   PROCEDURE dbo.sp_PhanCongGiangDay
    @MaND varchar(10), @MaLHP varchar(15), @MaGV varchar(10),
    @VaiTro nvarchar(20), @SoTietPhanCong int, @NgayPhanCong date
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;
    BEGIN TRY
        BEGIN TRANSACTION;
        IF NOT EXISTS (SELECT 1 FROM dbo.NGUOIDUNG WITH (HOLDLOCK) WHERE MaND = @MaND AND TrangThai = N'Hoạt động' AND VaiTro = N'Admin')
            THROW 51001, N'Không có quyền thực hiện.', 1;
        IF @VaiTro NOT IN (N'Giảng chính', N'Trợ giảng') OR @SoTietPhanCong <= 0 OR @NgayPhanCong IS NULL
            THROW 51004, N'Thông tin phân công không hợp lệ.', 1;

        DECLARE @TrangThaiLop nvarchar(20), @SoTietYeuCau int, @MaBMLop varchar(20),
                @MaHKLop varchar(10), @MaMHLop varchar(10), @TrangThaiGV nvarchar(20);
        SELECT @TrangThaiLop = hp.TrangThai, @SoTietYeuCau = ISNULL(mh.TongSoTiet, mh.SoTietLT + mh.SoTietTH),
               @MaBMLop = mh.MaBM, @MaHKLop = hp.MaHK, @MaMHLop = hp.MaMH
        FROM dbo.LOPHOCPHAN AS hp WITH (UPDLOCK, HOLDLOCK)
        JOIN dbo.MONHOC AS mh WITH (HOLDLOCK) ON mh.MaMH = hp.MaMH
        WHERE hp.MaLHP = @MaLHP;
        IF @TrangThaiLop IS NULL THROW 51006, N'Lớp học phần không tồn tại.', 1;
        IF @TrangThaiLop <> N'Đang mở' THROW 51006, N'Lớp học phần không đang mở.', 1;

        IF NOT EXISTS (
            SELECT 1
            FROM dbo.PHIEUPHANCONG AS pp WITH (HOLDLOCK)
            JOIN dbo.CHITIET_PHIEUPHANCONG AS ct WITH (HOLDLOCK) ON ct.MaPhieu = pp.MaPhieu
            WHERE pp.MaHK = @MaHKLop AND pp.MaBM = @MaBMLop AND pp.TrangThai = N'Đã duyệt'
              AND ct.MaMH = @MaMHLop AND ct.MaGV = @MaGV)
            THROW 51006, N'Chưa có phiếu đã duyệt cho môn và giảng viên này.', 1;

        SELECT @TrangThaiGV = gv.TrangThai FROM dbo.GIAOVIEN AS gv WITH (UPDLOCK, HOLDLOCK) WHERE gv.MaGV = @MaGV;
        IF @TrangThaiGV IS NULL THROW 51006, N'Giáo viên không tồn tại.', 1;
        IF @TrangThaiGV <> N'Đang giảng dạy' THROW 51005, N'Giáo viên không đang giảng dạy.', 1;

        IF EXISTS (SELECT 1 FROM dbo.PHANCONGGIANGDAY WITH (UPDLOCK, HOLDLOCK) WHERE MaLHP = @MaLHP AND MaGV = @MaGV AND TrangThai IN (N'Chờ duyệt', N'Đã duyệt'))
            THROW 51004, N'Giáo viên đã được phân công ở lớp học phần này.', 1;

        DECLARE @TongGC int = 0, @TongTG int = 0;
        SELECT @TongGC = ISNULL(SUM(CASE WHEN VaiTro = N'Giảng chính' THEN SoTietPhanCong ELSE 0 END), 0),
               @TongTG = ISNULL(SUM(CASE WHEN VaiTro = N'Trợ giảng' THEN SoTietPhanCong ELSE 0 END), 0)
        FROM dbo.PHANCONGGIANGDAY WITH (HOLDLOCK) WHERE MaLHP = @MaLHP AND TrangThai IN (N'Chờ duyệt', N'Đã duyệt');

        IF @VaiTro = N'Giảng chính' AND @TongGC + @SoTietPhanCong > @SoTietYeuCau
            THROW 51004, N'Tổng tiết giảng chính vượt số tiết yêu cầu.', 1;
        IF @VaiTro = N'Trợ giảng' AND @TongTG + @SoTietPhanCong > @SoTietYeuCau
            THROW 51004, N'Tổng tiết trợ giảng vượt số tiết môn học.', 1;

        INSERT dbo.PHANCONGGIANGDAY (MaLHP, MaGV, VaiTro, SoTietPhanCong, NgayPhanCong, TrangThai, NguoiDeXuat, NguoiDuyet, NgayDuyet)
        VALUES (@MaLHP, @MaGV, @VaiTro, @SoTietPhanCong, @NgayPhanCong, N'Đã duyệt', @MaND, @MaND, SYSDATETIME());
        DECLARE @MaPC int = CAST(SCOPE_IDENTITY() AS int);

        DECLARE @DuyetGC int = 0, @DuyetTG int = 0;
        SELECT @DuyetGC = ISNULL(SUM(CASE WHEN VaiTro = N'Giảng chính' THEN SoTietPhanCong ELSE 0 END), 0),
               @DuyetTG = ISNULL(SUM(CASE WHEN VaiTro = N'Trợ giảng' THEN SoTietPhanCong ELSE 0 END), 0)
        FROM dbo.PHANCONGGIANGDAY WHERE MaLHP = @MaLHP AND TrangThai = N'Đã duyệt';
        SELECT @MaPC AS MaPC, @DuyetGC AS TietGiangChinh, @DuyetTG AS TietTroGiang,
               CASE WHEN @SoTietYeuCau > @DuyetGC THEN @SoTietYeuCau - @DuyetGC ELSE 0 END AS SoTietConLai;
        COMMIT;
    END TRY
    BEGIN CATCH
        IF XACT_STATE() <> 0 ROLLBACK;
        THROW;
    END CATCH
END;

GO

-- === SQL_STORED_PROCEDURE: dbo.sp_PhieuPhanCong_BoMonNopKhoa ===

CREATE   PROCEDURE dbo.sp_PhieuPhanCong_BoMonNopKhoa
    @MaND varchar(10),
    @MaPhieu int,
    @GhiChuBoMon nvarchar(300) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;
    BEGIN TRY
        BEGIN TRANSACTION;
        DECLARE @MaBMND varchar(20);
        SELECT @MaBMND = gv.MaBM
        FROM dbo.NGUOIDUNG AS nd WITH (HOLDLOCK)
        JOIN dbo.GIAOVIEN AS gv ON gv.MaGV = nd.MaGV
        WHERE nd.MaND = @MaND AND nd.TrangThai = N'Hoạt động' AND nd.VaiTro = N'Chủ nhiệm bộ môn';
        IF @MaBMND IS NULL THROW 51001, N'Không có quyền thực hiện.', 1;

        DECLARE @MaBMPhieu varchar(20), @TrangThai nvarchar(30);
        SELECT @MaBMPhieu = MaBM, @TrangThai = TrangThai
        FROM dbo.PHIEUPHANCONG WITH (UPDLOCK, HOLDLOCK)
        WHERE MaPhieu = @MaPhieu;
        IF @MaBMPhieu IS NULL THROW 51002, N'Phiếu không tồn tại.', 1;
        IF @MaBMPhieu <> @MaBMND THROW 51001, N'Không có quyền thực hiện.', 1;
        IF @TrangThai NOT IN (N'Chờ duyệt', N'Cần chỉnh sửa')
            THROW 51004, N'Phiếu đã duyệt, không thể nộp lại.', 1;

        IF NOT EXISTS (SELECT 1 FROM dbo.CHITIET_PHIEUPHANCONG WHERE MaPhieu = @MaPhieu)
            OR EXISTS (SELECT 1 FROM dbo.CHITIET_PHIEUPHANCONG WHERE MaPhieu = @MaPhieu AND (MaGV IS NULL OR ISNULL(SoTietPhanCong, 0) <= 0))
            THROW 51004, N'Còn môn học chưa phân công hoặc số tiết không hợp lệ.', 1;
        IF EXISTS (
            SELECT ct.MaMH FROM dbo.CHITIET_PHIEUPHANCONG AS ct
            WHERE ct.MaPhieu = @MaPhieu AND ct.VaiTro = N'Giảng chính'
            GROUP BY ct.MaMH HAVING SUM(ct.SoTietPhanCong) > MAX(ct.SoTietMon))
            THROW 51004, N'Số tiết Giảng chính vượt số tiết môn học.', 1;

        UPDATE dbo.PHIEUPHANCONG
        SET TrangThai = N'Chờ duyệt',
            GhiChu = CASE WHEN NULLIF(LTRIM(RTRIM(@GhiChuBoMon)), N'') IS NOT NULL THEN LTRIM(RTRIM(@GhiChuBoMon)) ELSE GhiChu END
        WHERE MaPhieu = @MaPhieu;
        COMMIT;
    END TRY
    BEGIN CATCH
        IF XACT_STATE() <> 0 ROLLBACK;
        THROW;
    END CATCH
END;

GO

-- === SQL_STORED_PROCEDURE: dbo.sp_PhieuPhanCong_BoMonPhanCong ===

CREATE   PROCEDURE dbo.sp_PhieuPhanCong_BoMonPhanCong
    @MaND varchar(10),
    @MaPhieu int,
    @MaCT int = NULL,
    @MaMH varchar(10) = NULL,
    @SoTietMon int = NULL,
    @MaGV varchar(10) = NULL,
    @VaiTro nvarchar(20) = NULL,
    @SoTietPhanCong int = NULL,
    @GhiChu nvarchar(200) = NULL,
    @HanhDong varchar(20)
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;
    BEGIN TRY
        BEGIN TRANSACTION;
        DECLARE @MaBMND varchar(20);
        SELECT @MaBMND = gv.MaBM
        FROM dbo.NGUOIDUNG AS nd WITH (HOLDLOCK)
        JOIN dbo.GIAOVIEN AS gv ON gv.MaGV = nd.MaGV
        WHERE nd.MaND = @MaND AND nd.TrangThai = N'Hoạt động' AND nd.VaiTro = N'Chủ nhiệm bộ môn';
        IF @MaBMND IS NULL THROW 51001, N'Không có quyền thực hiện.', 1;

        DECLARE @MaBMPhieu varchar(20), @MaHK varchar(10), @TrangThai nvarchar(30);
        SELECT @MaBMPhieu = p.MaBM, @MaHK = p.MaHK, @TrangThai = p.TrangThai
        FROM dbo.PHIEUPHANCONG AS p WITH (UPDLOCK, HOLDLOCK)
        WHERE p.MaPhieu = @MaPhieu;
        IF @MaBMPhieu IS NULL THROW 51002, N'Phiếu không tồn tại.', 1;
        IF @MaBMPhieu <> @MaBMND THROW 51001, N'Không có quyền thực hiện.', 1;
        IF @TrangThai NOT IN (N'Chờ duyệt', N'Cần chỉnh sửa')
            THROW 51004, N'Phiếu đã duyệt, không thể phân công.', 1;

        DECLARE @MonDong varchar(10) = @MaMH, @TietMonDong int = @SoTietMon;
        IF @HanhDong = 'CapNhat' AND @MaCT IS NOT NULL
            SELECT @MonDong = MaMH, @TietMonDong = SoTietMon FROM dbo.CHITIET_PHIEUPHANCONG WHERE MaCT = @MaCT AND MaPhieu = @MaPhieu;

        IF @HanhDong IN ('CapNhat', 'ThemDong')
        BEGIN
            IF @MaGV IS NULL OR @VaiTro NOT IN (N'Giảng chính', N'Trợ giảng') OR ISNULL(@SoTietPhanCong, 0) <= 0
                THROW 51002, N'Thông tin phân công không hợp lệ.', 1;
            IF NOT EXISTS (SELECT 1 FROM dbo.GIAOVIEN WHERE MaGV = @MaGV AND MaBM = @MaBMPhieu AND TrangThai = N'Đang giảng dạy')
                THROW 51002, N'Giảng viên không hợp lệ.', 1;
            IF EXISTS (SELECT 1 FROM dbo.CHITIET_PHIEUPHANCONG
                       WHERE MaPhieu = @MaPhieu AND MaMH = @MonDong AND MaGV = @MaGV AND VaiTro = @VaiTro
                         AND (@HanhDong = 'ThemDong' OR MaCT <> @MaCT))
                THROW 51004, N'Giảng viên đã được phân công vai trò này ở môn học.', 1;
            IF @VaiTro = N'Giảng chính'
            BEGIN
                DECLARE @TongGcKhac int = ISNULL((
                    SELECT SUM(SoTietPhanCong) FROM dbo.CHITIET_PHIEUPHANCONG
                    WHERE MaPhieu = @MaPhieu AND MaMH = @MonDong AND VaiTro = N'Giảng chính'
                      AND (@HanhDong = 'ThemDong' OR MaCT <> @MaCT)), 0);
                IF @TongGcKhac + @SoTietPhanCong > @TietMonDong
                    THROW 51004, N'Số tiết Giảng chính vượt số tiết môn học.', 1;
            END
        END

        DECLARE @KetQuaMaCT int = ISNULL(@MaCT, 0);
        IF @HanhDong = 'CapNhat'
        BEGIN
            UPDATE dbo.CHITIET_PHIEUPHANCONG
            SET MaGV = @MaGV, VaiTro = @VaiTro, SoTietPhanCong = @SoTietPhanCong, GhiChu = NULLIF(LTRIM(RTRIM(@GhiChu)), N'')
            WHERE MaCT = @MaCT AND MaPhieu = @MaPhieu;
            IF @@ROWCOUNT = 0 THROW 51003, N'Không thể cập nhật phân công.', 1;
        END
        ELSE IF @HanhDong = 'ThemDong'
        BEGIN
            IF @MonDong IS NULL OR ISNULL(@TietMonDong, 0) <= 0
                THROW 51002, N'Thiếu thông tin môn học.', 1;
            INSERT INTO dbo.CHITIET_PHIEUPHANCONG (MaPhieu, MaMH, SoTietMon, MaGV, VaiTro, SoTietPhanCong, GhiChu)
            VALUES (@MaPhieu, @MonDong, @TietMonDong, @MaGV, @VaiTro, @SoTietPhanCong, NULLIF(LTRIM(RTRIM(@GhiChu)), N''));
            SET @KetQuaMaCT = CAST(SCOPE_IDENTITY() AS int);
        END
        ELSE IF @HanhDong = 'XoaDong'
        BEGIN
            DECLARE @MonXoa varchar(10);
            SELECT @MonXoa = MaMH FROM dbo.CHITIET_PHIEUPHANCONG WHERE MaCT = @MaCT AND MaPhieu = @MaPhieu;
            IF @MonXoa IS NULL THROW 51002, N'Dòng phân công không tồn tại.', 1;
            IF (SELECT COUNT(*) FROM dbo.CHITIET_PHIEUPHANCONG WHERE MaPhieu = @MaPhieu AND MaMH = @MonXoa) > 1
                DELETE FROM dbo.CHITIET_PHIEUPHANCONG WHERE MaCT = @MaCT AND MaPhieu = @MaPhieu;
            ELSE
                UPDATE dbo.CHITIET_PHIEUPHANCONG SET MaGV = NULL, VaiTro = NULL, SoTietPhanCong = NULL, GhiChu = NULL WHERE MaCT = @MaCT AND MaPhieu = @MaPhieu;
        END
        ELSE
            THROW 51002, N'Hành động không hợp lệ.', 1;

        DECLARE @DinhMuc int = 0, @TongTietHK int = 0;
        IF @MaGV IS NOT NULL
        BEGIN
            SELECT @DinhMuc = ISNULL(DinhMucTiet, 0) FROM dbo.GIAOVIEN WHERE MaGV = @MaGV;
            SELECT @TongTietHK = ISNULL(SUM(ct.SoTietPhanCong), 0)
            FROM dbo.CHITIET_PHIEUPHANCONG AS ct
            JOIN dbo.PHIEUPHANCONG AS pp ON pp.MaPhieu = ct.MaPhieu
            WHERE ct.MaGV = @MaGV AND pp.MaHK = @MaHK;
        END

        SELECT @KetQuaMaCT AS MaCT, @DinhMuc AS DinhMucTiet, @TongTietHK AS TongTietHK;
        COMMIT;
    END TRY
    BEGIN CATCH
        IF XACT_STATE() <> 0 ROLLBACK;
        THROW;
    END CATCH
END;

GO

-- === SQL_STORED_PROCEDURE: dbo.sp_PhieuPhanCong_ChonDuLieu ===

CREATE   PROCEDURE dbo.sp_PhieuPhanCong_ChonDuLieu
    @MaND varchar(10)
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;
    BEGIN TRY
        DECLARE @VaiTro nvarchar(30), @MaKhoaND varchar(10), @MaBMND varchar(20);
        SELECT @VaiTro = nd.VaiTro, @MaKhoaND = bm.MaKhoa, @MaBMND = gv.MaBM
        FROM dbo.NGUOIDUNG AS nd
        LEFT JOIN dbo.GIAOVIEN AS gv ON gv.MaGV = nd.MaGV
        LEFT JOIN dbo.BOMON AS bm ON bm.MaBM = gv.MaBM
        WHERE nd.MaND = @MaND AND nd.TrangThai = N'Hoạt động'
          AND nd.VaiTro IN (N'Admin', N'Trưởng khoa', N'Chủ nhiệm bộ môn');
        IF @VaiTro IS NULL THROW 51001, N'Không có quyền thực hiện.', 1;

        SELECT MaHK, TenHK + N' (' + NamHoc + N')' AS HienThi FROM dbo.HOCKY ORDER BY NgayBatDau DESC, MaHK;

        SELECT k.MaKhoa, k.TenKhoa FROM dbo.KHOA AS k
        WHERE @VaiTro = N'Admin' OR k.MaKhoa = @MaKhoaND
        ORDER BY k.TenKhoa;

        SELECT b.MaBM, b.TenBM, b.MaKhoa FROM dbo.BOMON AS b
        WHERE @VaiTro = N'Admin'
           OR (@VaiTro = N'Trưởng khoa' AND b.MaKhoa = @MaKhoaND)
           OR (@VaiTro = N'Chủ nhiệm bộ môn' AND b.MaBM = @MaBMND)
        ORDER BY b.TenBM;

        SELECT mh.MaMH, mh.TenMH, CAST(mh.SoTinChi AS int) AS SoTinChi, mh.SoTietLT, mh.SoTietTH,
               ISNULL(mh.TongSoTiet, mh.SoTietLT + mh.SoTietTH) AS TongSoTiet, mh.MaBM
        FROM dbo.MONHOC AS mh
        JOIN dbo.BOMON AS b ON b.MaBM = mh.MaBM
        WHERE @VaiTro = N'Admin'
           OR (@VaiTro = N'Trưởng khoa' AND b.MaKhoa = @MaKhoaND)
           OR (@VaiTro = N'Chủ nhiệm bộ môn' AND mh.MaBM = @MaBMND)
        ORDER BY mh.MaBM, mh.TenMH;

        SELECT gv.MaGV, gv.HoTen, ISNULL(gv.HocVi, N'') AS HocVi, gv.MaBM, gv.TrangThai
        FROM dbo.GIAOVIEN AS gv
        JOIN dbo.BOMON AS b ON b.MaBM = gv.MaBM
        WHERE gv.TrangThai = N'Đang giảng dạy'
          AND (@VaiTro = N'Admin'
               OR (@VaiTro = N'Trưởng khoa' AND b.MaKhoa = @MaKhoaND)
               OR (@VaiTro = N'Chủ nhiệm bộ môn' AND gv.MaBM = @MaBMND))
        ORDER BY gv.MaBM, gv.HoTen;
    END TRY
    BEGIN CATCH
        THROW;
    END CATCH
END;

GO

-- === SQL_STORED_PROCEDURE: dbo.sp_PhieuPhanCong_KhoaXuLy ===

CREATE   PROCEDURE dbo.sp_PhieuPhanCong_KhoaXuLy
    @MaND varchar(10),
    @MaPhieu int = NULL,
    @MaHK varchar(10) = NULL,
    @MaKhoa varchar(10) = NULL,
    @HanhDong varchar(20),
    @NoiDung nvarchar(300) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;
    BEGIN TRY
        BEGIN TRANSACTION;
        DECLARE @MaKhoaND varchar(10);
        SELECT @MaKhoaND = bm.MaKhoa
        FROM dbo.NGUOIDUNG AS nd WITH (HOLDLOCK)
        JOIN dbo.GIAOVIEN AS gv ON gv.MaGV = nd.MaGV
        JOIN dbo.BOMON AS bm ON bm.MaBM = gv.MaBM
        WHERE nd.MaND = @MaND AND nd.TrangThai = N'Hoạt động' AND nd.VaiTro = N'Trưởng khoa';
        IF @MaKhoaND IS NULL THROW 51001, N'Không có quyền thực hiện.', 1;

        DECLARE @MaKhoaPhieu varchar(10), @TrangThai nvarchar(30);
        SELECT @MaKhoaPhieu = b.MaKhoa, @TrangThai = p.TrangThai
        FROM dbo.PHIEUPHANCONG AS p WITH (UPDLOCK, HOLDLOCK)
        JOIN dbo.BOMON AS b ON b.MaBM = p.MaBM
        WHERE p.MaPhieu = @MaPhieu;
        IF @MaKhoaPhieu IS NULL THROW 51002, N'Phiếu không tồn tại.', 1;
        IF @MaKhoaPhieu <> @MaKhoaND THROW 51001, N'Không có quyền thực hiện.', 1;

        IF @HanhDong = 'Duyet'
        BEGIN
            IF @TrangThai <> N'Chờ duyệt'
                THROW 51004, N'Chỉ duyệt được phiếu đang Chờ duyệt.', 1;
            IF NOT EXISTS (SELECT 1 FROM dbo.CHITIET_PHIEUPHANCONG WITH (HOLDLOCK) WHERE MaPhieu = @MaPhieu)
                OR EXISTS (SELECT 1 FROM dbo.CHITIET_PHIEUPHANCONG WITH (HOLDLOCK) WHERE MaPhieu = @MaPhieu AND (MaGV IS NULL OR ISNULL(SoTietPhanCong, 0) <= 0))
                THROW 51004, N'Còn môn học chưa phân công hoặc số tiết không hợp lệ.', 1;
            IF EXISTS (
                SELECT ct.MaMH FROM dbo.CHITIET_PHIEUPHANCONG AS ct WITH (HOLDLOCK)
                WHERE ct.MaPhieu = @MaPhieu AND ct.VaiTro = N'Giảng chính'
                GROUP BY ct.MaMH HAVING SUM(ct.SoTietPhanCong) > MAX(ct.SoTietMon))
                THROW 51004, N'Số tiết Giảng chính vượt số tiết môn học.', 1;

            UPDATE dbo.PHIEUPHANCONG SET TrangThai = N'Đã duyệt' WHERE MaPhieu = @MaPhieu;
            SELECT 1 AS SoPhieuDaXuLy;
        END
        ELSE IF @HanhDong = 'TraLaiBoMon'
        BEGIN
            IF @TrangThai NOT IN (N'Chờ duyệt', N'Đã duyệt')
                THROW 51004, N'Phiếu đang ở trạng thái Cần chỉnh sửa.', 1;
            IF NULLIF(LTRIM(RTRIM(@NoiDung)), N'') IS NULL
                THROW 51002, N'Vui lòng nhập ghi chú chỉnh sửa.', 1;

            UPDATE dbo.PHIEUPHANCONG
            SET TrangThai = N'Cần chỉnh sửa', GhiChu = LTRIM(RTRIM(@NoiDung))
            WHERE MaPhieu = @MaPhieu;
            SELECT 1 AS SoPhieuDaXuLy;
        END
        ELSE
            THROW 51002, N'Hành động không hợp lệ.', 1;

        COMMIT;
    END TRY
    BEGIN CATCH
        IF XACT_STATE() <> 0 ROLLBACK;
        THROW;
    END CATCH
END;

GO

-- === SQL_STORED_PROCEDURE: dbo.sp_PhieuPhanCong_LayChiTiet ===

CREATE   PROCEDURE dbo.sp_PhieuPhanCong_LayChiTiet
    @MaND varchar(10),
    @MaPhieu int = NULL,
    @MaHK varchar(10) = NULL,
    @MaKhoa varchar(10) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;
    BEGIN TRY
        DECLARE @VaiTro nvarchar(30), @MaKhoaND varchar(10), @MaBMND varchar(20);
        SELECT @VaiTro = nd.VaiTro, @MaKhoaND = bm.MaKhoa, @MaBMND = gv.MaBM
        FROM dbo.NGUOIDUNG AS nd
        LEFT JOIN dbo.GIAOVIEN AS gv ON gv.MaGV = nd.MaGV
        LEFT JOIN dbo.BOMON AS bm ON bm.MaBM = gv.MaBM
        WHERE nd.MaND = @MaND AND nd.TrangThai = N'Hoạt động'
          AND nd.VaiTro IN (N'Admin', N'Trưởng khoa', N'Chủ nhiệm bộ môn');
        IF @VaiTro IS NULL THROW 51001, N'Không có quyền thực hiện.', 1;

        SELECT ct.MaCT, ct.MaPhieu, p.MaBM, b.TenBM,
               ct.MaMH, mh.TenMH, CAST(mh.SoTinChi AS int) AS SoTinChi, mh.SoTietLT, mh.SoTietTH,
               ct.SoTietMon,
               ISNULL(ct.MaGV, '') AS MaGV,
               ISNULL(gv.HoTen, N'') AS HoTenGV,
               ISNULL(gv.HocVi, N'') AS HocVi,
               ISNULL(ct.VaiTro, N'') AS VaiTro,
               ISNULL(ct.SoTietPhanCong, 0) AS SoTietPhanCong,
               ISNULL(ct.GhiChu, N'') AS GhiChu
        FROM dbo.CHITIET_PHIEUPHANCONG AS ct
        JOIN dbo.PHIEUPHANCONG AS p ON p.MaPhieu = ct.MaPhieu
        JOIN dbo.BOMON AS b ON b.MaBM = p.MaBM
        JOIN dbo.MONHOC AS mh ON mh.MaMH = ct.MaMH
        LEFT JOIN dbo.GIAOVIEN AS gv ON gv.MaGV = ct.MaGV
        WHERE ((@VaiTro = N'Admin' AND p.TrangThai = N'Đã duyệt')
               OR (@VaiTro = N'Trưởng khoa' AND b.MaKhoa = @MaKhoaND)
               OR (@VaiTro = N'Chủ nhiệm bộ môn' AND p.MaBM = @MaBMND))
          AND ((@MaPhieu IS NOT NULL AND ct.MaPhieu = @MaPhieu)
               OR (@MaPhieu IS NULL AND p.MaHK = @MaHK AND b.MaKhoa = @MaKhoa))
        ORDER BY b.TenBM, ct.MaMH, ct.MaCT;
    END TRY
    BEGIN CATCH
        THROW;
    END CATCH
END;

GO

-- === SQL_STORED_PROCEDURE: dbo.sp_PhieuPhanCong_LayDanhSach ===

CREATE   PROCEDURE dbo.sp_PhieuPhanCong_LayDanhSach
    @MaND varchar(10),
    @LocHK varchar(10) = NULL,
    @LocKhoa varchar(10) = NULL,
    @LocBM varchar(20) = NULL,
    @LocTrangThai nvarchar(30) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;
    BEGIN TRY
        DECLARE @VaiTro nvarchar(30), @MaKhoaND varchar(10), @MaBMND varchar(20);
        SELECT @VaiTro = nd.VaiTro, @MaKhoaND = bm.MaKhoa, @MaBMND = gv.MaBM
        FROM dbo.NGUOIDUNG AS nd
        LEFT JOIN dbo.GIAOVIEN AS gv ON gv.MaGV = nd.MaGV
        LEFT JOIN dbo.BOMON AS bm ON bm.MaBM = gv.MaBM
        WHERE nd.MaND = @MaND AND nd.TrangThai = N'Hoạt động'
          AND nd.VaiTro IN (N'Admin', N'Trưởng khoa', N'Chủ nhiệm bộ môn');
        IF @VaiTro IS NULL THROW 51001, N'Không có quyền thực hiện.', 1;

        SELECT p.MaPhieu, p.MaHK, hk.TenHK + N' (' + hk.NamHoc + N')' AS TenHK,
               b.MaKhoa, k.TenKhoa, p.MaBM, b.TenBM, p.TrangThai, p.HanNop,
               ISNULL(p.GhiChu, N'') AS GhiChu,
               p.NgayTao,
               ISNULL(tk.SoMonHoc, 0) AS SoMonHoc,
               ISNULL(tk.SoMonDaGanGV, 0) AS SoDongDaGanGV,
               ISNULL(tkm.TongTietMon, 0) AS TongTietMon,
               ISNULL(tk.TongTietDaPC, 0) AS TongTietDaPC
        FROM dbo.PHIEUPHANCONG AS p
        JOIN dbo.HOCKY AS hk ON hk.MaHK = p.MaHK
        JOIN dbo.BOMON AS b ON b.MaBM = p.MaBM
        JOIN dbo.KHOA AS k ON k.MaKhoa = b.MaKhoa
        OUTER APPLY (
            SELECT COUNT(DISTINCT ct.MaMH) AS SoMonHoc,
                   COUNT(DISTINCT CASE WHEN ct.MaGV IS NOT NULL THEN ct.MaMH END) AS SoMonDaGanGV,
                   ISNULL(SUM(ISNULL(ct.SoTietPhanCong, 0)), 0) AS TongTietDaPC
            FROM dbo.CHITIET_PHIEUPHANCONG AS ct
            WHERE ct.MaPhieu = p.MaPhieu
        ) AS tk
        OUTER APPLY (
            SELECT ISNULL(SUM(x.SoTietMon), 0) AS TongTietMon
            FROM (SELECT ct.MaMH, MAX(ct.SoTietMon) AS SoTietMon
                  FROM dbo.CHITIET_PHIEUPHANCONG AS ct
                  WHERE ct.MaPhieu = p.MaPhieu
                  GROUP BY ct.MaMH) AS x
        ) AS tkm
        WHERE ((@VaiTro = N'Admin' AND p.TrangThai = N'Đã duyệt')
               OR (@VaiTro = N'Trưởng khoa' AND b.MaKhoa = @MaKhoaND)
               OR (@VaiTro = N'Chủ nhiệm bộ môn' AND p.MaBM = @MaBMND))
          AND (@LocHK IS NULL OR p.MaHK = @LocHK)
          AND (@LocKhoa IS NULL OR b.MaKhoa = @LocKhoa)
          AND (@LocBM IS NULL OR p.MaBM = @LocBM)
          AND (@LocTrangThai IS NULL OR p.TrangThai = @LocTrangThai)
        ORDER BY hk.NgayBatDau DESC, k.TenKhoa, b.TenBM, p.MaPhieu DESC;
    END TRY
    BEGIN CATCH
        THROW;
    END CATCH
END;

GO

-- === SQL_STORED_PROCEDURE: dbo.sp_PhieuPhanCong_SuaNoiDungKhoa ===

CREATE   PROCEDURE dbo.sp_PhieuPhanCong_SuaNoiDungKhoa
    @MaND varchar(10),
    @MaPhieu int,
    @HanNop date = NULL,
    @GhiChuKhoa nvarchar(300) = NULL,
    @DsMonJson nvarchar(max) = NULL,
    @HanhDong varchar(20)
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;
    BEGIN TRY
        BEGIN TRANSACTION;
        DECLARE @MaKhoaND varchar(10);
        SELECT @MaKhoaND = bm.MaKhoa
        FROM dbo.NGUOIDUNG AS nd WITH (HOLDLOCK)
        JOIN dbo.GIAOVIEN AS gv ON gv.MaGV = nd.MaGV
        JOIN dbo.BOMON AS bm ON bm.MaBM = gv.MaBM
        WHERE nd.MaND = @MaND AND nd.TrangThai = N'Hoạt động' AND nd.VaiTro = N'Trưởng khoa';
        IF @MaKhoaND IS NULL THROW 51001, N'Không có quyền thực hiện.', 1;

        DECLARE @MaBM varchar(20), @MaKhoaPhieu varchar(10), @TrangThai nvarchar(30);
        SELECT @MaBM = p.MaBM, @MaKhoaPhieu = b.MaKhoa, @TrangThai = p.TrangThai
        FROM dbo.PHIEUPHANCONG AS p WITH (UPDLOCK, HOLDLOCK)
        JOIN dbo.BOMON AS b ON b.MaBM = p.MaBM
        WHERE p.MaPhieu = @MaPhieu;
        IF @MaBM IS NULL THROW 51002, N'Phiếu không tồn tại.', 1;
        IF @MaKhoaPhieu <> @MaKhoaND THROW 51001, N'Không có quyền thực hiện.', 1;

        IF @HanhDong = 'XoaPhieu'
        BEGIN
            IF @TrangThai = N'Đã duyệt' THROW 51004, N'Không thể xóa phiếu đã duyệt.', 1;
            DELETE FROM dbo.PHIEUPHANCONG WHERE MaPhieu = @MaPhieu;
        END
        ELSE IF @HanhDong = 'CapNhat'
        BEGIN
            IF @TrangThai NOT IN (N'Chờ duyệt', N'Cần chỉnh sửa')
                THROW 51004, N'Phiếu đã duyệt, không thể chỉnh sửa.', 1;

            DECLARE @Mon TABLE (MaMH varchar(10) PRIMARY KEY, SoTietMon int NOT NULL);
            INSERT INTO @Mon (MaMH, SoTietMon)
            SELECT j.MaMH, j.SoTietMon
            FROM OPENJSON(@DsMonJson) WITH (MaMH varchar(10) '$.MaMH', SoTietMon int '$.SoTietMon') AS j;

            IF NOT EXISTS (SELECT 1 FROM @Mon) THROW 51002, N'Cần chọn ít nhất một môn học.', 1;
            IF EXISTS (SELECT 1 FROM @Mon WHERE SoTietMon <= 0) THROW 51002, N'Số tiết môn học phải lớn hơn 0.', 1;
            IF EXISTS (SELECT 1 FROM @Mon AS m LEFT JOIN dbo.MONHOC AS mh ON mh.MaMH = m.MaMH AND mh.MaBM = @MaBM WHERE mh.MaMH IS NULL)
                THROW 51002, N'Có môn học không thuộc bộ môn.', 1;

            UPDATE dbo.PHIEUPHANCONG
            SET HanNop = @HanNop, GhiChu = NULLIF(LTRIM(RTRIM(@GhiChuKhoa)), N'')
            WHERE MaPhieu = @MaPhieu;

            DELETE ct FROM dbo.CHITIET_PHIEUPHANCONG AS ct
            WHERE ct.MaPhieu = @MaPhieu AND NOT EXISTS (SELECT 1 FROM @Mon AS m WHERE m.MaMH = ct.MaMH);

            UPDATE ct SET ct.SoTietMon = m.SoTietMon
            FROM dbo.CHITIET_PHIEUPHANCONG AS ct
            JOIN @Mon AS m ON m.MaMH = ct.MaMH
            WHERE ct.MaPhieu = @MaPhieu;

            INSERT INTO dbo.CHITIET_PHIEUPHANCONG (MaPhieu, MaMH, SoTietMon)
            SELECT @MaPhieu, m.MaMH, m.SoTietMon
            FROM @Mon AS m
            WHERE NOT EXISTS (SELECT 1 FROM dbo.CHITIET_PHIEUPHANCONG AS ct WHERE ct.MaPhieu = @MaPhieu AND ct.MaMH = m.MaMH);
        END
        ELSE
            THROW 51002, N'Hành động không hợp lệ.', 1;

        COMMIT;
    END TRY
    BEGIN CATCH
        IF XACT_STATE() <> 0 ROLLBACK;
        THROW;
    END CATCH
END;

GO

-- === SQL_STORED_PROCEDURE: dbo.sp_PhieuPhanCong_TaoVaGuiBoMon ===

CREATE   PROCEDURE dbo.sp_PhieuPhanCong_TaoVaGuiBoMon
    @MaND varchar(10),
    @MaHK varchar(10),
    @MaBM varchar(20),
    @HanNop date = NULL,
    @GhiChuKhoa nvarchar(300) = NULL,
    @DsMonJson nvarchar(max)
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;
    BEGIN TRY
        BEGIN TRANSACTION;
        DECLARE @MaKhoaND varchar(10);
        SELECT @MaKhoaND = bm.MaKhoa
        FROM dbo.NGUOIDUNG AS nd WITH (HOLDLOCK)
        JOIN dbo.GIAOVIEN AS gv ON gv.MaGV = nd.MaGV
        JOIN dbo.BOMON AS bm ON bm.MaBM = gv.MaBM
        WHERE nd.MaND = @MaND AND nd.TrangThai = N'Hoạt động' AND nd.VaiTro = N'Trưởng khoa';
        IF @MaKhoaND IS NULL THROW 51001, N'Không có quyền thực hiện.', 1;

        IF NOT EXISTS (SELECT 1 FROM dbo.HOCKY WHERE MaHK = @MaHK)
            THROW 51002, N'Học kỳ không tồn tại.', 1;
        DECLARE @MaKhoaBM varchar(10);
        SELECT @MaKhoaBM = MaKhoa FROM dbo.BOMON WHERE MaBM = @MaBM;
        IF @MaKhoaBM IS NULL THROW 51002, N'Bộ môn không tồn tại.', 1;
        IF @MaKhoaBM <> @MaKhoaND THROW 51001, N'Bộ môn không thuộc khoa phụ trách.', 1;
        IF EXISTS (SELECT 1 FROM dbo.PHIEUPHANCONG WITH (HOLDLOCK) WHERE MaHK = @MaHK AND MaBM = @MaBM)
            THROW 51004, N'Bộ môn đã có phiếu trong học kỳ này.', 1;

        DECLARE @Mon TABLE (MaMH varchar(10) PRIMARY KEY, SoTietMon int NOT NULL);
        INSERT INTO @Mon (MaMH, SoTietMon)
        SELECT j.MaMH, j.SoTietMon
        FROM OPENJSON(@DsMonJson) WITH (MaMH varchar(10) '$.MaMH', SoTietMon int '$.SoTietMon') AS j;

        IF NOT EXISTS (SELECT 1 FROM @Mon) THROW 51002, N'Cần chọn ít nhất một môn học.', 1;
        IF EXISTS (SELECT 1 FROM @Mon WHERE SoTietMon <= 0) THROW 51002, N'Số tiết môn học phải lớn hơn 0.', 1;
        IF EXISTS (SELECT 1 FROM @Mon AS m LEFT JOIN dbo.MONHOC AS mh ON mh.MaMH = m.MaMH AND mh.MaBM = @MaBM WHERE mh.MaMH IS NULL)
            THROW 51002, N'Có môn học không thuộc bộ môn.', 1;

        INSERT INTO dbo.PHIEUPHANCONG (MaHK, MaBM, TrangThai, HanNop, GhiChu)
        VALUES (@MaHK, @MaBM, N'Chờ duyệt', @HanNop, NULLIF(LTRIM(RTRIM(@GhiChuKhoa)), N''));
        DECLARE @MaPhieu int = CAST(SCOPE_IDENTITY() AS int);

        INSERT INTO dbo.CHITIET_PHIEUPHANCONG (MaPhieu, MaMH, SoTietMon)
        SELECT @MaPhieu, MaMH, SoTietMon FROM @Mon;

        SELECT @MaPhieu AS MaPhieu;
        COMMIT;
    END TRY
    BEGIN CATCH
        IF XACT_STATE() <> 0 ROLLBACK;
        THROW;
    END CATCH
END;

GO

-- === SQL_STORED_PROCEDURE: dbo.sp_PhongHoc_ChonLoai ===
CREATE   PROCEDURE dbo.sp_PhongHoc_ChonLoai
    @MaND varchar(10)
AS
BEGIN
    SET NOCOUNT ON;
        IF NOT EXISTS (SELECT 1 FROM dbo.NGUOIDUNG WHERE MaND = @MaND AND VaiTro = N'Admin' AND TrangThai = N'Hoạt động')
            THROW 51001, N'Tài khoản không có quyền quản lý phòng học.', 1;
        SELECT DISTINCT LoaiPhong FROM dbo.PHONGHOC WHERE LoaiPhong IS NOT NULL AND LoaiPhong <> N'' ORDER BY LoaiPhong;
END;
GO

-- === SQL_STORED_PROCEDURE: dbo.sp_PhongHoc_LayTrang ===
CREATE   PROCEDURE dbo.sp_PhongHoc_LayTrang
    @MaND varchar(10), @TuTim nvarchar(100), @LocLoai nvarchar(60) = NULL, @Trang bigint, @CoTrang int
AS
BEGIN
    SET NOCOUNT ON;
        IF NOT EXISTS (SELECT 1 FROM dbo.NGUOIDUNG WHERE MaND = @MaND AND VaiTro = N'Admin' AND TrangThai = N'Hoạt động')
            THROW 51001, N'Tài khoản không có quyền quản lý phòng học.', 1;
        IF @Trang < 1 OR @CoTrang NOT IN (20, 50, 100)
            THROW 51002, N'Tham số trang không hợp lệ.', 1;
        DECLARE @Tong bigint, @TrangCuoi bigint;
        SELECT @Tong = COUNT_BIG(*) FROM dbo.PHONGHOC AS p
        WHERE (@LocLoai IS NULL OR p.LoaiPhong = @LocLoai)
          AND (@TuTim = N'' OR CHARINDEX(@TuTim, p.MaPhong) > 0 OR CHARINDEX(@TuTim, p.TenPhong) > 0
               OR CHARINDEX(@TuTim, ISNULL(p.Toa, N'')) > 0 OR CHARINDEX(@TuTim, ISNULL(p.LoaiPhong, N'')) > 0);
        SET @TrangCuoi = CASE WHEN @Tong = 0 THEN 1 ELSE (@Tong - 1) / @CoTrang + 1 END;
        IF @Trang > @TrangCuoi SET @Trang = @TrangCuoi;
        SELECT @Tong AS Tong, @Trang AS Trang;
        SELECT p.MaPhong, p.TenPhong, p.SucChua, p.Toa, p.LoaiPhong
        FROM dbo.PHONGHOC AS p
        WHERE (@LocLoai IS NULL OR p.LoaiPhong = @LocLoai)
          AND (@TuTim = N'' OR CHARINDEX(@TuTim, p.MaPhong) > 0 OR CHARINDEX(@TuTim, p.TenPhong) > 0
               OR CHARINDEX(@TuTim, ISNULL(p.Toa, N'')) > 0 OR CHARINDEX(@TuTim, ISNULL(p.LoaiPhong, N'')) > 0)
        ORDER BY p.MaPhong OFFSET ((@Trang - 1) * @CoTrang) ROWS FETCH NEXT @CoTrang ROWS ONLY;
END;
GO

-- === SQL_STORED_PROCEDURE: dbo.sp_PhongHoc_Sua ===

CREATE   PROCEDURE dbo.sp_PhongHoc_Sua
    @MaND varchar(10), @MaPhong varchar(10),
    @TenPhong nvarchar(100), @SucChua int, @Toa nvarchar(60), @LoaiPhong nvarchar(60),
    @TenPhongCu nvarchar(100), @SucChuaCu int, @ToaCu nvarchar(60), @LoaiPhongCu nvarchar(60)
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;
    BEGIN TRY
        BEGIN TRANSACTION;
        IF NOT EXISTS (SELECT 1 FROM dbo.NGUOIDUNG WITH (HOLDLOCK) WHERE MaND = @MaND AND VaiTro = N'Admin' AND TrangThai = N'Hoạt động')
            THROW 51001, N'Tài khoản không có quyền quản lý phòng học.', 1;
        UPDATE dbo.PHONGHOC
        SET TenPhong = @TenPhong, SucChua = @SucChua, Toa = @Toa, LoaiPhong = @LoaiPhong
        WHERE MaPhong = @MaPhong
          AND NOT EXISTS (
              SELECT TenPhong, SucChua, Toa, LoaiPhong
              EXCEPT
              SELECT @TenPhongCu, @SucChuaCu, @ToaCu, @LoaiPhongCu
          );
        IF @@ROWCOUNT = 0 THROW 51003, N'Phòng học đã thay đổi hoặc đã bị xóa. Hãy tải lại.', 1;

        IF @SucChua < @SucChuaCu
        BEGIN
            DECLARE @MaLHP varchar(15), @NgayHoc date, @SiSoCan int;
            SELECT TOP (1)
                @MaLHP = pc.MaLHP,
                @NgayHoc = l.NgayHoc,
                @SiSoCan = COALESCE(g.TongSiSo, hp.SiSoToiDa)
            FROM dbo.LICHGIANGDAY AS l WITH (HOLDLOCK)
            JOIN dbo.PHANCONGGIANGDAY AS pc WITH (HOLDLOCK) ON pc.MaPC = l.MaPC
            JOIN dbo.LOPHOCPHAN AS hp WITH (HOLDLOCK) ON hp.MaLHP = pc.MaLHP
            OUTER APPLY (
                SELECT SUM(lcn.SiSo) AS TongSiSo
                FROM dbo.LHP_LCN AS gl WITH (HOLDLOCK)
                JOIN dbo.LOPCHUYENNGANH AS lcn WITH (HOLDLOCK) ON lcn.MaLCN = gl.MaLCN
                WHERE gl.MaLHP = hp.MaLHP
            ) AS g
            WHERE l.MaPhong = @MaPhong
              AND COALESCE(g.TongSiSo, hp.SiSoToiDa) > @SucChua
            ORDER BY l.NgayHoc, l.TietBatDau, l.MaLich;

            IF @MaLHP IS NOT NULL
            BEGIN
                DECLARE @Loi nvarchar(250) = N'Sức chứa mới nhỏ hơn sĩ số buổi học đã xếp ('
                    + @MaLHP + N', ngày ' + CONVERT(nvarchar(10), @NgayHoc, 103)
                    + N', cần tối thiểu ' + CAST(@SiSoCan AS nvarchar(10)) + N' chỗ).';
                THROW 51004, @Loi, 1;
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

-- === SQL_STORED_PROCEDURE: dbo.sp_PhongHoc_Them ===

CREATE   PROCEDURE dbo.sp_PhongHoc_Them
    @MaND varchar(10), @MaPhong varchar(10), @TenPhong nvarchar(100), @SucChua int, @Toa nvarchar(60), @LoaiPhong nvarchar(60)
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;
    BEGIN TRY
        BEGIN TRANSACTION;
        IF NOT EXISTS (SELECT 1 FROM dbo.NGUOIDUNG WITH (HOLDLOCK) WHERE MaND = @MaND AND VaiTro = N'Admin' AND TrangThai = N'Hoạt động')
            THROW 51001, N'Tài khoản không có quyền quản lý phòng học.', 1;
        INSERT dbo.PHONGHOC (MaPhong, TenPhong, SucChua, Toa, LoaiPhong)
        VALUES (@MaPhong, @TenPhong, @SucChua, @Toa, @LoaiPhong);
        COMMIT;
    END TRY
    BEGIN CATCH
        IF XACT_STATE() <> 0 ROLLBACK;
        THROW;
    END CATCH
END;

GO

-- === SQL_STORED_PROCEDURE: dbo.sp_PhongHoc_Xoa ===

CREATE   PROCEDURE dbo.sp_PhongHoc_Xoa
    @MaND varchar(10), @MaPhong varchar(10),
    @TenPhongCu nvarchar(100), @SucChuaCu int, @ToaCu nvarchar(60), @LoaiPhongCu nvarchar(60)
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;
    BEGIN TRY
        BEGIN TRANSACTION;
        IF NOT EXISTS (SELECT 1 FROM dbo.NGUOIDUNG WITH (HOLDLOCK) WHERE MaND = @MaND AND VaiTro = N'Admin' AND TrangThai = N'Hoạt động')
            THROW 51001, N'Tài khoản không có quyền quản lý phòng học.', 1;
        DELETE FROM dbo.PHONGHOC
        WHERE MaPhong = @MaPhong
          AND NOT EXISTS (
              SELECT TenPhong, SucChua, Toa, LoaiPhong
              EXCEPT
              SELECT @TenPhongCu, @SucChuaCu, @ToaCu, @LoaiPhongCu
          );
        IF @@ROWCOUNT = 0 THROW 51003, N'Phòng học đã thay đổi hoặc đã bị xóa. Hãy tải lại.', 1;
        COMMIT;
    END TRY
    BEGIN CATCH
        IF XACT_STATE() <> 0 ROLLBACK;
        THROW;
    END CATCH
END;

GO

-- === SQL_STORED_PROCEDURE: dbo.sp_ThemLichGiangDay ===
CREATE   PROCEDURE dbo.sp_ThemLichGiangDay
    @MaND varchar(10), @MaLHP varchar(15), @MaPhong varchar(10), @NgayHoc date,
    @TietBatDau tinyint, @TietKetThuc tinyint, @TrangThai nvarchar(50),
    @MaGVKiemTra varchar(10) = NULL, @MaPC int = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;
    BEGIN TRY
        BEGIN TRANSACTION;
        IF NOT EXISTS (SELECT 1 FROM dbo.NGUOIDUNG WITH (HOLDLOCK) WHERE MaND = @MaND AND VaiTro = N'Admin' AND TrangThai = N'Hoạt động')
            THROW 51001, N'Chỉ Phòng Đào tạo (Admin) mới có quyền thêm buổi giảng dạy mới.', 1;
        IF @TrangThai NOT IN (N'Bình thường', N'Đã học', N'Nghỉ', N'Thi') OR @NgayHoc IS NULL
           OR @TietBatDau < 1 OR @TietBatDau > 12 OR @TietKetThuc < 1 OR @TietKetThuc > 12 OR @TietBatDau > @TietKetThuc
            THROW 51004, N'Ngày học, khoảng tiết (1-12) hoặc trạng thái buổi học không hợp lệ.', 1;

        DECLARE @KhoaNgay nvarchar(40) = N'MTA_LICH_' + CONVERT(nvarchar(10), @NgayHoc, 120);
        EXEC sys.sp_getapplock @Resource = @KhoaNgay, @LockMode = 'Exclusive', @LockOwner = 'Transaction', @LockTimeout = 10000;

        DECLARE @TrangThaiLop nvarchar(20), @NgayBD date, @NgayKT date, @SiSoToiDa int;
        SELECT @TrangThaiLop = hp.TrangThai, @NgayBD = hk.NgayBatDau, @NgayKT = hk.NgayKetThuc, @SiSoToiDa = hp.SiSoToiDa
        FROM dbo.LOPHOCPHAN AS hp WITH (UPDLOCK, HOLDLOCK)
        JOIN dbo.HOCKY AS hk WITH (HOLDLOCK) ON hk.MaHK = hp.MaHK
        WHERE hp.MaLHP = @MaLHP;
        IF @TrangThaiLop IS NULL THROW 51006, N'Lớp học phần không tồn tại.', 1;
        IF @TrangThaiLop <> N'Đang mở' THROW 51006, N'Chỉ lập lịch cho lớp học phần đang mở.', 1;
        IF @NgayHoc < @NgayBD OR @NgayHoc > @NgayKT THROW 51006, N'Ngày học nằm ngoài thời gian của học kỳ.', 1;

        DECLARE @SoLop int = 0, @TongGhep int = 0, @SiSoApDung int;
        SELECT @SoLop = COUNT(*), @TongGhep = ISNULL(SUM(lcn.SiSo), 0)
        FROM dbo.LHP_LCN AS gl WITH (HOLDLOCK)
        JOIN dbo.LOPCHUYENNGANH AS lcn WITH (UPDLOCK, HOLDLOCK) ON lcn.MaLCN = gl.MaLCN WHERE gl.MaLHP = @MaLHP;
        SET @SiSoApDung = CASE WHEN @SoLop > 0 THEN @TongGhep ELSE @SiSoToiDa END;

        -- Đọc danh sách GV của lớp trước (không giữ RangeS-S trên PHANCONGGIANGDAY) rồi khóa GIAOVIEN (UPDLOCK, HOLDLOCK) trước khi kiểm tra PHANCONGGIANGDAY để triệt tiêu deadlock với sp_PhanCong_Duyet
        DECLARE @DsGvLock TABLE (MaGV varchar(10) PRIMARY KEY);
        INSERT INTO @DsGvLock (MaGV)
        SELECT DISTINCT MaGV FROM dbo.PHANCONGGIANGDAY WHERE MaLHP = @MaLHP AND TrangThai = N'Đã duyệt';

        DECLARE @KhoaGvCheck nvarchar(20);
        SELECT @KhoaGvCheck = MAX(gv.TrangThai)
        FROM dbo.GIAOVIEN AS gv WITH (UPDLOCK, HOLDLOCK)
        JOIN @DsGvLock AS d ON d.MaGV = gv.MaGV;

        DECLARE @SoPC int = 0, @MaGVBuoi varchar(10) = NULL;
        SELECT @SoPC = COUNT(*)
        FROM dbo.PHANCONGGIANGDAY WITH (HOLDLOCK)
        WHERE MaLHP = @MaLHP AND TrangThai = N'Đã duyệt';
        IF @SoPC = 0 THROW 51006, N'Lớp học phần chưa có phân công giảng dạy đã duyệt nên chưa thể lập lịch.', 1;
        IF @MaPC IS NOT NULL
        BEGIN
            SELECT @MaGVBuoi = MaGV FROM dbo.PHANCONGGIANGDAY WITH (HOLDLOCK)
            WHERE MaPC = @MaPC AND MaLHP = @MaLHP AND TrangThai = N'Đã duyệt' AND (@MaGVKiemTra IS NULL OR MaGV = @MaGVKiemTra);
            IF @MaGVBuoi IS NULL THROW 51006, N'Phân công được chọn không hợp lệ hoặc không thuộc lớp học phần.', 1;
        END
        ELSE IF @MaGVKiemTra IS NOT NULL
        BEGIN
            SELECT TOP (1) @MaPC = MaPC, @MaGVBuoi = MaGV FROM dbo.PHANCONGGIANGDAY WITH (HOLDLOCK)
            WHERE MaLHP = @MaLHP AND MaGV = @MaGVKiemTra AND TrangThai = N'Đã duyệt';
            IF @MaPC IS NULL THROW 51006, N'Giáo viên được chọn không thuộc phân công đang duyệt của lớp học phần.', 1;
        END
        ELSE
        BEGIN
            SELECT TOP (1) @MaPC = MaPC, @MaGVBuoi = MaGV FROM dbo.PHANCONGGIANGDAY WITH (HOLDLOCK)
            WHERE MaLHP = @MaLHP AND TrangThai = N'Đã duyệt'
            ORDER BY CASE WHEN VaiTro = N'Giảng chính' THEN 0 ELSE 1 END, MaPC;
        END

        DECLARE @SucChua int;
        SELECT @SucChua = SucChua FROM dbo.PHONGHOC WITH (UPDLOCK, HOLDLOCK) WHERE MaPhong = @MaPhong;
        IF @SucChua IS NULL THROW 51006, N'Phòng học không tồn tại.', 1;

        IF @TrangThai <> N'Nghỉ'
        BEGIN
            IF @SiSoApDung > @SucChua
                THROW 51005, N'Sức chứa phòng nhỏ hơn sĩ số áp dụng của lớp học phần.', 1;

            DECLARE @LhpTrung nvarchar(20), @TuTrung tinyint, @DenTrung tinyint, @TenTrung nvarchar(150);
            SELECT TOP (1) @TuTrung = l2.TietBatDau, @DenTrung = l2.TietKetThuc
            FROM dbo.LICHGIANGDAY AS l2 WITH (HOLDLOCK)
            JOIN dbo.PHANCONGGIANGDAY AS pcL2 WITH (HOLDLOCK) ON pcL2.MaPC = l2.MaPC
            WHERE pcL2.MaLHP = @MaLHP AND l2.NgayHoc = @NgayHoc AND l2.TrangThai <> N'Nghỉ'
              AND l2.TietBatDau <= @TietKetThuc AND @TietBatDau <= l2.TietKetThuc;
            IF @TuTrung IS NOT NULL THROW 51005, N'Lớp học phần đã có buổi giảng dạy trùng thời gian trong cùng ngày.', 1;

            SELECT TOP (1) @LhpTrung = pcL2.MaLHP, @TuTrung = l2.TietBatDau, @DenTrung = l2.TietKetThuc
            FROM dbo.LICHGIANGDAY AS l2 WITH (HOLDLOCK)
            JOIN dbo.PHANCONGGIANGDAY AS pcL2 WITH (HOLDLOCK) ON pcL2.MaPC = l2.MaPC
            WHERE l2.MaPhong = @MaPhong AND l2.NgayHoc = @NgayHoc AND l2.TrangThai <> N'Nghỉ'
              AND l2.TietBatDau <= @TietKetThuc AND @TietBatDau <= l2.TietKetThuc;
            IF @LhpTrung IS NOT NULL THROW 51005, N'Trùng lịch phòng học với lớp khác trong cùng khung tiết.', 1;

            IF @MaGVBuoi IS NOT NULL
                SELECT TOP (1) @TenTrung = gv.HoTen + N' (' + @MaGVBuoi + N')', @LhpTrung = pc2b.MaLHP, @TuTrung = l2.TietBatDau, @DenTrung = l2.TietKetThuc
                FROM dbo.LICHGIANGDAY AS l2 WITH (HOLDLOCK)
                JOIN dbo.PHANCONGGIANGDAY AS pc2b WITH (HOLDLOCK) ON pc2b.MaPC = l2.MaPC
                JOIN dbo.GIAOVIEN AS gv ON gv.MaGV = @MaGVBuoi
                WHERE pc2b.MaLHP <> @MaLHP AND l2.NgayHoc = @NgayHoc AND l2.TrangThai <> N'Nghỉ'
                  AND l2.TietBatDau <= @TietKetThuc AND @TietBatDau <= l2.TietKetThuc
                  AND pc2b.MaGV = @MaGVBuoi;
            ELSE
                SELECT TOP (1) @TenTrung = gv.HoTen + N' (' + pc1.MaGV + N')', @LhpTrung = pc2b.MaLHP, @TuTrung = l2.TietBatDau, @DenTrung = l2.TietKetThuc
                FROM dbo.PHANCONGGIANGDAY AS pc1 WITH (HOLDLOCK)
                JOIN dbo.GIAOVIEN AS gv ON gv.MaGV = pc1.MaGV
                JOIN dbo.PHANCONGGIANGDAY AS pc2b WITH (HOLDLOCK) ON pc2b.MaLHP <> @MaLHP AND pc2b.MaGV = pc1.MaGV
                JOIN dbo.LICHGIANGDAY AS l2 WITH (HOLDLOCK) ON l2.MaPC = pc2b.MaPC AND l2.NgayHoc = @NgayHoc AND l2.TrangThai <> N'Nghỉ'
                    AND l2.TietBatDau <= @TietKetThuc AND @TietBatDau <= l2.TietKetThuc
                WHERE pc1.MaLHP = @MaLHP AND pc1.TrangThai = N'Đã duyệt';
            IF @LhpTrung IS NOT NULL
            BEGIN
                DECLARE @LoiGv nvarchar(240) = N'Trùng lịch giáo viên ' + @TenTrung + N' với lớp ' + @LhpTrung + N' (tiết ' + CAST(@TuTrung AS nvarchar(5)) + N'-' + CAST(@DenTrung AS nvarchar(5)) + N').';
                THROW 51005, @LoiGv, 1;
            END

            SELECT TOP (1) @TenTrung = g1.MaLCN, @LhpTrung = pcL2.MaLHP, @TuTrung = l2.TietBatDau, @DenTrung = l2.TietKetThuc
            FROM dbo.LHP_LCN AS g1 WITH (HOLDLOCK)
            JOIN dbo.LHP_LCN AS g2 WITH (HOLDLOCK) ON g2.MaLCN = g1.MaLCN AND g2.MaLHP <> @MaLHP
            JOIN dbo.PHANCONGGIANGDAY AS pcL2 WITH (HOLDLOCK) ON pcL2.MaLHP = g2.MaLHP
            JOIN dbo.LICHGIANGDAY AS l2 WITH (HOLDLOCK) ON l2.MaPC = pcL2.MaPC AND l2.NgayHoc = @NgayHoc AND l2.TrangThai <> N'Nghỉ'
                AND l2.TietBatDau <= @TietKetThuc AND @TietBatDau <= l2.TietKetThuc
            WHERE g1.MaLHP = @MaLHP;
            IF @LhpTrung IS NOT NULL THROW 51005, N'Trùng lịch lớp chuyên ngành ghép chung với lớp học phần khác.', 1;
        END

        INSERT dbo.LICHGIANGDAY (MaPhong, NgayHoc, TietBatDau, TietKetThuc, TrangThai, MaPC)
        VALUES (@MaPhong, @NgayHoc, @TietBatDau, @TietKetThuc, @TrangThai, @MaPC);
        SELECT CAST(SCOPE_IDENTITY() AS int) AS MaLich;
        COMMIT;
    END TRY
    BEGIN CATCH
        IF XACT_STATE() <> 0 ROLLBACK;
        THROW;
    END CATCH
END;

GO

-- === SQL_STORED_PROCEDURE: dbo.sp_ThoiKhoaBieu_ChonDuLieu ===
CREATE   PROCEDURE dbo.sp_ThoiKhoaBieu_ChonDuLieu
    @MaND varchar(10)
AS
BEGIN
    SET NOCOUNT ON;
        DECLARE @VaiTro nvarchar(30), @MaGV varchar(10), @MaKhoa varchar(10), @MaBM varchar(20);
        SELECT @VaiTro = nd.VaiTro, @MaGV = nd.MaGV, @MaKhoa = bm.MaKhoa, @MaBM = gv.MaBM
        FROM dbo.NGUOIDUNG AS nd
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
END;
GO

-- === SQL_STORED_PROCEDURE: dbo.sp_ThoiKhoaBieu_LayTuan ===
CREATE   PROCEDURE dbo.sp_ThoiKhoaBieu_LayTuan
    @MaND varchar(10), @DauTuan date, @LocHK varchar(10) = NULL,
    @LocGV varchar(10) = NULL, @LocPhong varchar(10) = NULL,
    @LocLHP varchar(15) = NULL, @LocLCN varchar(15) = NULL,
    @LocKhoaHoc varchar(10) = NULL
AS
BEGIN
    SET NOCOUNT ON;
        DECLARE @VaiTro nvarchar(30), @MaGV varchar(10), @MaKhoa varchar(10), @MaBM varchar(20);
        SELECT @VaiTro = nd.VaiTro, @MaGV = nd.MaGV, @MaKhoa = bm.MaKhoa, @MaBM = gv.MaBM
        FROM dbo.NGUOIDUNG AS nd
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
               hp.MaLHP, hp.TenLop, mh.TenMH, hp.MaHK, l.MaPhong, p.TenPhong, l.TrangThai, l.MaPC,
               ISNULL(gvB.HoTen + N' (' + pcB.VaiTro + N')', N'') AS GiaoVienTrucTiep
        INTO #BuoiTuan
        FROM dbo.LICHGIANGDAY AS l
        JOIN dbo.PHANCONGGIANGDAY AS pcB ON pcB.MaPC = l.MaPC
        JOIN dbo.LOPHOCPHAN AS hp ON hp.MaLHP = pcB.MaLHP
        JOIN dbo.MONHOC AS mh ON mh.MaMH = hp.MaMH
        JOIN dbo.BOMON AS bm ON bm.MaBM = mh.MaBM
        JOIN dbo.PHONGHOC AS p ON p.MaPhong = l.MaPhong
        LEFT JOIN dbo.GIAOVIEN AS gvB ON gvB.MaGV = pcB.MaGV
        WHERE l.NgayHoc >= @DauTuan AND l.NgayHoc <= @CuoiTuan
          AND hp.TrangThai <> N'Đã hủy'
          AND (@VaiTro = N'Admin'
               OR (@VaiTro = N'Giảng viên' AND @MaGV IS NOT NULL AND pcB.MaGV = @MaGV)
               OR (@VaiTro = N'Trưởng khoa' AND @MaKhoa IS NOT NULL AND bm.MaKhoa = @MaKhoa)
               OR (@VaiTro = N'Chủ nhiệm bộ môn' AND @MaBM IS NOT NULL AND mh.MaBM = @MaBM))
          AND (@LocHK IS NULL OR hp.MaHK = @LocHK)
          AND (@LocPhong IS NULL OR l.MaPhong = @LocPhong)
          AND (@LocLHP IS NULL OR hp.MaLHP = @LocLHP)
          AND (@LocGV IS NULL OR pcB.MaGV = @LocGV)
          AND (@LocLCN IS NULL OR EXISTS (
              SELECT 1 FROM dbo.LHP_LCN AS gl2 WHERE gl2.MaLHP = hp.MaLHP AND gl2.MaLCN = @LocLCN))
          AND (@LocKhoaHoc IS NULL OR EXISTS (
              SELECT 1 FROM dbo.LHP_LCN AS glk
              JOIN dbo.LOPCHUYENNGANH AS lcnk ON lcnk.MaLCN = glk.MaLCN
              WHERE glk.MaLHP = hp.MaLHP AND lcnk.KhoaHoc = @LocKhoaHoc))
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
END;
GO

-- === SQL_STORED_PROCEDURE: dbo.sp_ThoiKhoaBieu_MauHocVien ===
CREATE   PROCEDURE dbo.sp_ThoiKhoaBieu_MauHocVien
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

        DECLARE @VaiTro nvarchar(30), @MaGV varchar(10), @MaKhoa varchar(10), @MaBM varchar(20);
        SELECT @VaiTro = nd.VaiTro, @MaGV = nd.MaGV, @MaKhoa = bm.MaKhoa, @MaBM = gv.MaBM
        FROM dbo.NGUOIDUNG AS nd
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
              JOIN dbo.PHANCONGGIANGDAY AS pcp ON pcp.MaPC = lp.MaPC
              WHERE pcp.MaLHP = hp.MaLHP AND lp.MaPhong = @LocPhong));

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
                         JOIN dbo.PHANCONGGIANGDAY AS pc2p ON pc2p.MaPC = l2.MaPC
                         WHERE pc2p.MaLHP = m.MaLHP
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
        JOIN dbo.PHANCONGGIANGDAY AS pcB ON pcB.MaLHP = m.MaLHP
        JOIN dbo.LICHGIANGDAY AS l ON l.MaPC = pcB.MaPC
        JOIN dbo.PHONGHOC AS p ON p.MaPhong = l.MaPhong
        WHERE (@LocPhong IS NULL OR l.MaPhong = @LocPhong)
          AND (@VaiTro <> N'Giảng viên' OR @MaGV IS NULL OR pcB.MaGV = @MaGV)
          AND (@LocGV IS NULL OR pcB.MaGV = @LocGV)
        ORDER BY m.KhoaHoc, m.MaLCN, l.NgayHoc, l.TietBatDau, l.MaLich;

END;
GO

-- === SQL_STORED_PROCEDURE: dbo.sp_ThongKe_ChonDuLieu ===
CREATE   PROCEDURE dbo.sp_ThongKe_ChonDuLieu
    @MaND varchar(10)
AS
BEGIN
    SET NOCOUNT ON;
        DECLARE @VaiTro nvarchar(30), @MaKhoaND varchar(10), @MaBMND varchar(20);
        SELECT @VaiTro = nd.VaiTro, @MaKhoaND = bm.MaKhoa, @MaBMND = gv.MaBM
        FROM dbo.NGUOIDUNG AS nd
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
END;
GO

-- === SQL_STORED_PROCEDURE: dbo.sp_ThongKe_DoiChieuDinhMucGV ===
CREATE   PROCEDURE dbo.sp_ThongKe_DoiChieuDinhMucGV
    @MaND varchar(10), @MaGV varchar(10), @MaHK varchar(10)
AS
BEGIN
    SET NOCOUNT ON;
        DECLARE @VaiTro nvarchar(30), @MaBMND varchar(20), @MaKhoaND varchar(10);
        SELECT @VaiTro = nd.VaiTro, @MaBMND = gv.MaBM, @MaKhoaND = bm.MaKhoa
        FROM dbo.NGUOIDUNG AS nd
        LEFT JOIN dbo.GIAOVIEN AS gv ON gv.MaGV = nd.MaGV
        LEFT JOIN dbo.BOMON AS bm ON bm.MaBM = gv.MaBM
        WHERE nd.MaND = @MaND AND nd.TrangThai = N'Hoạt động'
          AND nd.VaiTro IN (N'Admin', N'Trưởng khoa', N'Chủ nhiệm bộ môn');
        IF @VaiTro IS NULL
            THROW 51001, N'Tài khoản không có quyền tra cứu phân công.', 1;
        IF NULLIF(TRIM(@MaGV), '') IS NULL OR NULLIF(TRIM(@MaHK), '') IS NULL
            THROW 51002, N'Thiếu mã tra cứu bắt buộc.', 1;
        IF @VaiTro = N'Trưởng khoa' AND (
            @MaKhoaND IS NULL OR NOT EXISTS (
                SELECT 1 FROM dbo.GIAOVIEN AS gv JOIN dbo.BOMON AS bm ON bm.MaBM = gv.MaBM
                WHERE gv.MaGV = @MaGV AND bm.MaKhoa = @MaKhoaND))
            THROW 51001, N'Trưởng khoa chỉ được đối chiếu định mức giáo viên thuộc khoa mình.', 1;
        IF @VaiTro = N'Chủ nhiệm bộ môn' AND (
            @MaBMND IS NULL OR NOT EXISTS (
                SELECT 1 FROM dbo.GIAOVIEN AS gv WHERE gv.MaGV = @MaGV AND gv.MaBM = @MaBMND))
            THROW 51001, N'Chủ nhiệm bộ môn chỉ được đối chiếu định mức giáo viên thuộc bộ môn mình.', 1;
        SELECT MaGV, HoTen, MaHK, DinhMucTiet, SoLop, TietGiangChinh, TietTroGiang, TongTiet, ChenhLechDinhMuc
        FROM dbo.fn_DoiChieuDinhMucGV(@MaGV, @MaHK);
END;
GO

-- === SQL_STORED_PROCEDURE: dbo.sp_ThongKe_LayTrang ===
CREATE   PROCEDURE dbo.sp_ThongKe_LayTrang
    @MaND varchar(10), @LoaiBaoCao varchar(30), @LocHK varchar(10) = NULL,
    @LocKhoa varchar(10) = NULL, @LocBM varchar(20) = NULL, @LocGV varchar(10) = NULL,
    @Trang bigint, @CoTrang int
AS
BEGIN
    SET NOCOUNT ON;
        DECLARE @VaiTro nvarchar(30), @MaKhoaND varchar(10), @MaBMND varchar(20);
        SELECT @VaiTro = nd.VaiTro, @MaKhoaND = bm.MaKhoa, @MaBMND = gv.MaBM
        FROM dbo.NGUOIDUNG AS nd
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
                JOIN dbo.PHANCONGGIANGDAY AS pc ON pc.MaPC = l.MaPC
                JOIN dbo.LOPHOCPHAN AS hp ON hp.MaLHP = pc.MaLHP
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
END;
GO

-- === SQL_STORED_PROCEDURE: dbo.sp_ThongKeGioDay ===
CREATE   PROCEDURE dbo.sp_ThongKeGioDay
    @MaND varchar(10), @LocHK varchar(10) = NULL,
    @LocKhoa varchar(10) = NULL, @LocBM varchar(20) = NULL, @LocGV varchar(10) = NULL
AS
BEGIN
    SET NOCOUNT ON;
        DECLARE @VaiTro nvarchar(30), @MaKhoaND varchar(10), @MaBMND varchar(20);
        SELECT @VaiTro = nd.VaiTro, @MaKhoaND = bm.MaKhoa, @MaBMND = gv.MaBM
        FROM dbo.NGUOIDUNG AS nd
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
END;
GO

-- === SQL_TRIGGER: dbo.trg_HocKy_DoiNgayCoLich ===
CREATE   TRIGGER dbo.trg_HocKy_DoiNgayCoLich
ON dbo.HOCKY AFTER UPDATE
AS
BEGIN
    SET NOCOUNT ON;
    IF NOT (UPDATE(NgayBatDau) OR UPDATE(NgayKetThuc)) RETURN;
    IF EXISTS (
        SELECT 1 FROM inserted AS i
        JOIN dbo.LOPHOCPHAN AS p WITH (HOLDLOCK) ON p.MaHK = i.MaHK
        JOIN dbo.PHANCONGGIANGDAY AS pc WITH (HOLDLOCK) ON pc.MaLHP = p.MaLHP
        JOIN dbo.LICHGIANGDAY AS l WITH (HOLDLOCK) ON l.MaPC = pc.MaPC
        WHERE l.NgayHoc NOT BETWEEN i.NgayBatDau AND i.NgayKetThuc
    )
        THROW 51004, N'Có buổi học nằm ngoài khoảng ngày mới của học kỳ.', 1;
END;

GO

-- === SQL_TRIGGER: dbo.trg_LCN_DoiKhoaKhiDaGhep ===
CREATE   TRIGGER dbo.trg_LCN_DoiKhoaKhiDaGhep
ON dbo.LOPCHUYENNGANH AFTER UPDATE
AS
BEGIN
    SET NOCOUNT ON;
    IF NOT UPDATE(KhoaHoc) RETURN;
    IF EXISTS (
        SELECT 1 FROM inserted i JOIN deleted d ON d.MaLCN = i.MaLCN
        JOIN dbo.LHP_LCN g WITH (UPDLOCK, HOLDLOCK) ON g.MaLCN = i.MaLCN
        JOIN dbo.LHP_LCN khac WITH (HOLDLOCK) ON khac.MaLHP = g.MaLHP
        JOIN dbo.LOPCHUYENNGANH l WITH (HOLDLOCK) ON l.MaLCN = khac.MaLCN
        WHERE i.KhoaHoc <> d.KhoaHoc AND i.KhoaHoc <> l.KhoaHoc
    ) THROW 51005, N'Đổi khóa sẽ làm lớp học phần đang ghép có nhiều khóa tuyển sinh.', 1;
END;

GO

-- === SQL_TRIGGER: dbo.trg_LHP_LCN_CungKhoa ===

CREATE   TRIGGER dbo.trg_LHP_LCN_CungKhoa
ON dbo.LHP_LCN AFTER INSERT, UPDATE
AS
BEGIN
    SET NOCOUNT ON;
    IF EXISTS (
        SELECT g.MaLHP FROM dbo.LHP_LCN g WITH (UPDLOCK, HOLDLOCK)
        JOIN dbo.LOPCHUYENNGANH l WITH (HOLDLOCK) ON l.MaLCN = g.MaLCN
        WHERE g.MaLHP IN (SELECT MaLHP FROM inserted)
        GROUP BY g.MaLHP HAVING MIN(l.KhoaHoc) <> MAX(l.KhoaHoc)
    ) THROW 51005, N'Chỉ được ghép các lớp chuyên ngành cùng khóa tuyển sinh.', 1;
END;

GO

-- === SQL_TRIGGER: dbo.trg_Lich_KiemTraTrungPhong ===
CREATE   TRIGGER dbo.trg_Lich_KiemTraTrungPhong
ON dbo.LICHGIANGDAY
AFTER INSERT, UPDATE
AS
BEGIN
    SET NOCOUNT ON;
    IF NOT (UPDATE(MaPhong) OR UPDATE(NgayHoc) OR UPDATE(TietBatDau)
            OR UPDATE(TietKetThuc) OR UPDATE(TrangThai)) RETURN;

    IF EXISTS (
        SELECT 1
        FROM inserted AS i
        JOIN dbo.LICHGIANGDAY AS l WITH (UPDLOCK, HOLDLOCK)
          ON l.MaPhong = i.MaPhong AND l.NgayHoc = i.NgayHoc AND l.MaLich <> i.MaLich
         AND l.TietBatDau <= i.TietKetThuc AND i.TietBatDau <= l.TietKetThuc
        WHERE i.TrangThai <> N'Nghỉ' AND l.TrangThai <> N'Nghỉ'
    )
        THROW 51005, N'Phòng đã có lịch trùng tiết trong ngày.', 1;
END;

GO

-- === SQL_TRIGGER: dbo.trg_Lich_NgayTrongHocKy ===
CREATE   TRIGGER dbo.trg_Lich_NgayTrongHocKy
ON dbo.LICHGIANGDAY AFTER INSERT, UPDATE
AS
BEGIN
    SET NOCOUNT ON;
    IF NOT (UPDATE(NgayHoc) OR UPDATE(MaPC)) RETURN;
    IF EXISTS (
        SELECT 1 FROM inserted AS i
        JOIN dbo.PHANCONGGIANGDAY AS pc WITH (HOLDLOCK) ON pc.MaPC = i.MaPC
        JOIN dbo.LOPHOCPHAN AS p WITH (HOLDLOCK) ON p.MaLHP = pc.MaLHP
        JOIN dbo.HOCKY AS h WITH (HOLDLOCK) ON h.MaHK = p.MaHK
        WHERE i.NgayHoc NOT BETWEEN h.NgayBatDau AND h.NgayKetThuc
    )
        THROW 51006, N'Ngày học nằm ngoài học kỳ của lớp học phần.', 1;
END;

GO

-- === SQL_TRIGGER: dbo.trg_LopHocPhan_DoiKyCoLich ===
CREATE   TRIGGER dbo.trg_LopHocPhan_DoiKyCoLich
ON dbo.LOPHOCPHAN AFTER UPDATE
AS
BEGIN
    SET NOCOUNT ON;
    IF NOT UPDATE(MaHK) RETURN;
    IF EXISTS (
        SELECT 1 FROM inserted AS i
        JOIN deleted AS d ON d.MaLHP = i.MaLHP AND d.MaHK <> i.MaHK
        JOIN dbo.HOCKY AS h WITH (HOLDLOCK) ON h.MaHK = i.MaHK
        JOIN dbo.PHANCONGGIANGDAY AS pc WITH (HOLDLOCK) ON pc.MaLHP = i.MaLHP
        JOIN dbo.LICHGIANGDAY AS l WITH (HOLDLOCK) ON l.MaPC = pc.MaPC
        WHERE l.NgayHoc NOT BETWEEN h.NgayBatDau AND h.NgayKetThuc
    )
        THROW 51006, N'Lớp có buổi học nằm ngoài học kỳ mới.', 1;
END;

GO

-- === SQL_TRIGGER: dbo.trg_NguoiDung_GiuAdmin ===
CREATE   TRIGGER dbo.trg_NguoiDung_GiuAdmin
ON dbo.NGUOIDUNG
AFTER UPDATE, DELETE
AS
BEGIN
    SET NOCOUNT ON;
    IF EXISTS (SELECT 1 FROM deleted WHERE VaiTro = N'Admin' AND TrangThai = N'Hoạt động')
       AND NOT EXISTS (
           SELECT 1 FROM dbo.NGUOIDUNG WITH (UPDLOCK, HOLDLOCK)
           WHERE VaiTro = N'Admin' AND TrangThai = N'Hoạt động'
       )
        THROW 51004, N'Hệ thống phải có ít nhất một tài khoản Admin đang hoạt động.', 1;
END;

GO

-- === SQL_TRIGGER: dbo.trg_PhanCong_ChongTrungDuyet ===
CREATE   TRIGGER dbo.trg_PhanCong_ChongTrungDuyet
ON dbo.PHANCONGGIANGDAY AFTER INSERT, UPDATE
AS
BEGIN
    SET NOCOUNT ON;
    IF NOT (UPDATE(MaGV) OR UPDATE(MaLHP) OR UPDATE(TrangThai)) RETURN;
    IF EXISTS (
        SELECT 1 FROM inserted AS i
        JOIN dbo.PHANCONGGIANGDAY AS p WITH (UPDLOCK, HOLDLOCK)
          ON p.MaGV = i.MaGV AND p.MaLHP = i.MaLHP AND p.MaPC <> i.MaPC
        WHERE i.TrangThai IN (N'Chờ duyệt', N'Đã duyệt')
          AND p.TrangThai IN (N'Chờ duyệt', N'Đã duyệt')
    )
        THROW 51004, N'Giáo viên đã có phân công đang chờ duyệt hoặc đã duyệt trong lớp học phần.', 1;
END;

GO

-- === VIEW: dbo.vw_ChiTietPhanCong ===
CREATE   VIEW dbo.vw_ChiTietPhanCong AS
SELECT pc.MaPC, hp.MaHK, hp.MaLHP, hp.TenLop, mh.MaMH, mh.TenMH,
       gv.MaGV, gv.HoTen, pc.VaiTro, pc.SoTietPhanCong, pc.NgayPhanCong, pc.TrangThai
FROM dbo.PHANCONGGIANGDAY AS pc
JOIN dbo.LOPHOCPHAN AS hp ON hp.MaLHP = pc.MaLHP
JOIN dbo.MONHOC AS mh ON mh.MaMH = hp.MaMH
JOIN dbo.GIAOVIEN AS gv ON gv.MaGV = pc.MaGV;

GO

-- === VIEW: dbo.vw_LopChuaPhanCong ===
CREATE   VIEW dbo.vw_LopChuaPhanCong AS
SELECT hp.MaHK, hp.MaLHP, hp.TenLop, hp.MaMH, mh.TenMH, hp.TrangThai AS TrangThaiLop
FROM dbo.LOPHOCPHAN AS hp
JOIN dbo.MONHOC AS mh ON mh.MaMH = hp.MaMH
WHERE hp.TrangThai <> N'Đã hủy'
  AND NOT EXISTS (SELECT 1 FROM dbo.PHANCONGGIANGDAY AS pc
                  WHERE pc.MaLHP = hp.MaLHP AND pc.TrangThai = N'Đã duyệt');

GO

-- === VIEW: dbo.vw_ThoiKhoaBieu ===
CREATE   VIEW dbo.vw_ThoiKhoaBieu AS
SELECT l.MaLich, hp.MaHK, hp.MaLHP, hp.TenLop, mh.TenMH, l.NgayHoc,
       l.TietBatDau, l.TietKetThuc, l.SoTiet, p.MaPhong, p.TenPhong, l.TrangThai
FROM dbo.LICHGIANGDAY AS l
JOIN dbo.PHANCONGGIANGDAY AS pc ON pc.MaPC = l.MaPC
JOIN dbo.LOPHOCPHAN AS hp ON hp.MaLHP = pc.MaLHP
JOIN dbo.MONHOC AS mh ON mh.MaMH = hp.MaMH
JOIN dbo.PHONGHOC AS p ON p.MaPhong = l.MaPhong;

GO

