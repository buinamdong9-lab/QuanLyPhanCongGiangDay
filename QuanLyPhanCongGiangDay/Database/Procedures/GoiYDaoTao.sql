SET QUOTED_IDENTIFIER ON;
SET ANSI_NULLS ON;
GO

CREATE OR ALTER PROCEDURE dbo.sp_GoiY_PhanCong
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

CREATE OR ALTER PROCEDURE dbo.sp_GoiY_LichGiangDay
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
          WHERE l2.MaLHP = @MaLHP AND l2.NgayHoc = @NgayHoc AND l2.TrangThai <> N'Nghỉ'
            AND l2.TietBatDau <= k.TietBatDau + @SoTiet - 1 AND k.TietBatDau <= l2.TietKetThuc)
      AND NOT EXISTS (
          SELECT 1 FROM dbo.LICHGIANGDAY AS l2
          WHERE l2.MaPhong = p.MaPhong AND l2.NgayHoc = @NgayHoc AND l2.TrangThai <> N'Nghỉ'
            AND l2.TietBatDau <= k.TietBatDau + @SoTiet - 1 AND k.TietBatDau <= l2.TietKetThuc)
      AND NOT EXISTS (
          SELECT 1 FROM dbo.LHP_LCN AS g1
          JOIN dbo.LHP_LCN AS g2 ON g2.MaLCN = g1.MaLCN AND g2.MaLHP <> @MaLHP
          JOIN dbo.LICHGIANGDAY AS l2 ON l2.MaLHP = g2.MaLHP AND l2.NgayHoc = @NgayHoc AND l2.TrangThai <> N'Nghỉ'
            AND l2.TietBatDau <= k.TietBatDau + @SoTiet - 1 AND k.TietBatDau <= l2.TietKetThuc
          WHERE g1.MaLHP = @MaLHP)
      AND (
          (@MaGVBuoi IS NOT NULL AND NOT EXISTS (
              SELECT 1 FROM dbo.LICHGIANGDAY AS l2
              LEFT JOIN dbo.PHANCONGGIANGDAY AS pc2b ON pc2b.MaPC = l2.MaPC
              WHERE l2.MaLHP <> @MaLHP AND l2.NgayHoc = @NgayHoc AND l2.TrangThai <> N'Nghỉ'
                AND l2.TietBatDau <= k.TietBatDau + @SoTiet - 1 AND k.TietBatDau <= l2.TietKetThuc
                AND ((l2.MaPC IS NOT NULL AND pc2b.MaGV = @MaGVBuoi)
                     OR (l2.MaPC IS NULL AND EXISTS (SELECT 1 FROM dbo.PHANCONGGIANGDAY pc2 WHERE pc2.MaLHP = l2.MaLHP AND pc2.MaGV = @MaGVBuoi AND pc2.TrangThai = N'Đã duyệt')))))
          OR (@MaGVBuoi IS NULL AND NOT EXISTS (
              SELECT 1 FROM dbo.PHANCONGGIANGDAY AS pc1
              JOIN dbo.LICHGIANGDAY AS l2 ON l2.MaLHP <> @MaLHP AND l2.NgayHoc = @NgayHoc AND l2.TrangThai <> N'Nghỉ'
                AND l2.TietBatDau <= k.TietBatDau + @SoTiet - 1 AND k.TietBatDau <= l2.TietKetThuc
              LEFT JOIN dbo.PHANCONGGIANGDAY AS pc2b ON pc2b.MaPC = l2.MaPC
              WHERE pc1.MaLHP = @MaLHP AND pc1.TrangThai = N'Đã duyệt'
                AND ((l2.MaPC IS NOT NULL AND pc2b.MaGV = pc1.MaGV)
                     OR (l2.MaPC IS NULL AND EXISTS (SELECT 1 FROM dbo.PHANCONGGIANGDAY pc2 WHERE pc2.MaLHP = l2.MaLHP AND pc2.MaGV = pc1.MaGV AND pc2.TrangThai = N'Đã duyệt')))))
      )
    ORDER BY (p.SucChua - @SiSoApDung) ASC, k.TietBatDau ASC, p.MaPhong ASC;
END;
GO
