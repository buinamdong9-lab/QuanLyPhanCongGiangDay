SET QUOTED_IDENTIFIER ON;
SET ANSI_NULLS ON;
GO
CREATE OR ALTER PROCEDURE dbo.sp_ThemLichGiangDay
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

        DECLARE @SucChua int;
        SELECT @SucChua = SucChua FROM dbo.PHONGHOC WITH (UPDLOCK, HOLDLOCK) WHERE MaPhong = @MaPhong;
        IF @SucChua IS NULL THROW 51006, N'Phòng học không tồn tại.', 1;

        IF @TrangThai <> N'Nghỉ'
        BEGIN
            IF @SiSoApDung > @SucChua
                THROW 51005, N'Sức chứa phòng nhỏ hơn sĩ số áp dụng của lớp học phần.', 1;

            DECLARE @LhpTrung nvarchar(20), @TuTrung tinyint, @DenTrung tinyint, @TenTrung nvarchar(150);
            SELECT TOP (1) @TuTrung = l2.TietBatDau, @DenTrung = l2.TietKetThuc FROM dbo.LICHGIANGDAY AS l2 WITH (HOLDLOCK)
            WHERE l2.MaLHP = @MaLHP AND l2.NgayHoc = @NgayHoc AND l2.TrangThai <> N'Nghỉ'
              AND l2.TietBatDau <= @TietKetThuc AND @TietBatDau <= l2.TietKetThuc;
            IF @TuTrung IS NOT NULL THROW 51005, N'Lớp học phần đã có buổi giảng dạy trùng thời gian trong cùng ngày.', 1;

            SELECT TOP (1) @LhpTrung = l2.MaLHP, @TuTrung = l2.TietBatDau, @DenTrung = l2.TietKetThuc FROM dbo.LICHGIANGDAY AS l2 WITH (HOLDLOCK)
            WHERE l2.MaPhong = @MaPhong AND l2.NgayHoc = @NgayHoc AND l2.TrangThai <> N'Nghỉ'
              AND l2.TietBatDau <= @TietKetThuc AND @TietBatDau <= l2.TietKetThuc;
            IF @LhpTrung IS NOT NULL THROW 51005, N'Trùng lịch phòng học với lớp khác trong cùng khung tiết.', 1;

            IF @MaGVBuoi IS NOT NULL
                SELECT TOP (1) @TenTrung = gv.HoTen + N' (' + @MaGVBuoi + N')', @LhpTrung = l2.MaLHP, @TuTrung = l2.TietBatDau, @DenTrung = l2.TietKetThuc
                FROM dbo.LICHGIANGDAY AS l2 WITH (HOLDLOCK)
                JOIN dbo.GIAOVIEN AS gv ON gv.MaGV = @MaGVBuoi
                LEFT JOIN dbo.PHANCONGGIANGDAY AS pc2b WITH (HOLDLOCK) ON pc2b.MaPC = l2.MaPC
                WHERE l2.MaLHP <> @MaLHP AND l2.NgayHoc = @NgayHoc AND l2.TrangThai <> N'Nghỉ'
                  AND l2.TietBatDau <= @TietKetThuc AND @TietBatDau <= l2.TietKetThuc
                  AND ((l2.MaPC IS NOT NULL AND pc2b.MaGV = @MaGVBuoi)
                       OR (l2.MaPC IS NULL AND EXISTS (SELECT 1 FROM dbo.PHANCONGGIANGDAY pc2 WITH (HOLDLOCK) WHERE pc2.MaLHP = l2.MaLHP AND pc2.MaGV = @MaGVBuoi AND pc2.TrangThai = N'Đã duyệt')));
            ELSE
                SELECT TOP (1) @TenTrung = gv.HoTen + N' (' + pc1.MaGV + N')', @LhpTrung = l2.MaLHP, @TuTrung = l2.TietBatDau, @DenTrung = l2.TietKetThuc
                FROM dbo.PHANCONGGIANGDAY AS pc1 WITH (HOLDLOCK)
                JOIN dbo.GIAOVIEN AS gv ON gv.MaGV = pc1.MaGV
                JOIN dbo.LICHGIANGDAY AS l2 WITH (HOLDLOCK) ON l2.MaLHP <> @MaLHP AND l2.NgayHoc = @NgayHoc AND l2.TrangThai <> N'Nghỉ'
                    AND l2.TietBatDau <= @TietKetThuc AND @TietBatDau <= l2.TietKetThuc
                LEFT JOIN dbo.PHANCONGGIANGDAY AS pc2b WITH (HOLDLOCK) ON pc2b.MaPC = l2.MaPC
                WHERE pc1.MaLHP = @MaLHP AND pc1.TrangThai = N'Đã duyệt'
                  AND ((l2.MaPC IS NOT NULL AND pc2b.MaGV = pc1.MaGV)
                       OR (l2.MaPC IS NULL AND EXISTS (SELECT 1 FROM dbo.PHANCONGGIANGDAY pc2 WITH (HOLDLOCK) WHERE pc2.MaLHP = l2.MaLHP AND pc2.MaGV = pc1.MaGV AND pc2.TrangThai = N'Đã duyệt')));
            IF @LhpTrung IS NOT NULL
            BEGIN
                DECLARE @LoiGv nvarchar(240) = N'Trùng lịch giáo viên ' + @TenTrung + N' với lớp ' + @LhpTrung + N' (tiết ' + CAST(@TuTrung AS nvarchar(5)) + N'-' + CAST(@DenTrung AS nvarchar(5)) + N').';
                THROW 51005, @LoiGv, 1;
            END

            SELECT TOP (1) @TenTrung = g1.MaLCN, @LhpTrung = l2.MaLHP, @TuTrung = l2.TietBatDau, @DenTrung = l2.TietKetThuc
            FROM dbo.LHP_LCN AS g1 WITH (HOLDLOCK)
            JOIN dbo.LHP_LCN AS g2 WITH (HOLDLOCK) ON g2.MaLCN = g1.MaLCN AND g2.MaLHP <> @MaLHP
            JOIN dbo.LICHGIANGDAY AS l2 WITH (HOLDLOCK) ON l2.MaLHP = g2.MaLHP AND l2.NgayHoc = @NgayHoc AND l2.TrangThai <> N'Nghỉ'
                AND l2.TietBatDau <= @TietKetThuc AND @TietBatDau <= l2.TietKetThuc
            WHERE g1.MaLHP = @MaLHP;
            IF @LhpTrung IS NOT NULL THROW 51005, N'Trùng lịch lớp chuyên ngành ghép chung với lớp học phần khác.', 1;
        END

        INSERT dbo.LICHGIANGDAY (MaLHP, MaPhong, NgayHoc, TietBatDau, TietKetThuc, TrangThai, MaPC)
        VALUES (@MaLHP, @MaPhong, @NgayHoc, @TietBatDau, @TietKetThuc, @TrangThai, @MaPC);
        SELECT CAST(SCOPE_IDENTITY() AS int) AS MaLich;
        COMMIT;
    END TRY
    BEGIN CATCH
        IF XACT_STATE() <> 0 ROLLBACK;
        THROW;
    END CATCH
END;
GO

CREATE OR ALTER PROCEDURE dbo.sp_Lich_Sua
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
            SELECT 1 FROM dbo.LICHGIANGDAY WITH (UPDLOCK, HOLDLOCK)
            WHERE MaLich = @MaLich AND NOT EXISTS (
                SELECT MaLHP, MaPhong, NgayHoc, TietBatDau, TietKetThuc, TrangThai, MaPC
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
            IF EXISTS (SELECT 1 FROM dbo.LICHGIANGDAY WITH (HOLDLOCK)
                       WHERE MaLHP = @MaLHP AND MaLich <> @MaLich AND NgayHoc = @NgayHoc AND TrangThai <> N'Nghỉ'
                         AND TietBatDau <= @TietKetThuc AND @TietBatDau <= TietKetThuc)
                THROW 51005, N'Lớp học phần đã có buổi giảng dạy trùng thời gian trong cùng ngày.', 1;

            SELECT TOP (1) @LhpTrung = l2.MaLHP, @TuTrung = l2.TietBatDau, @DenTrung = l2.TietKetThuc
            FROM dbo.LICHGIANGDAY AS l2 WITH (HOLDLOCK)
            WHERE l2.MaPhong = @MaPhong AND l2.MaLich <> @MaLich AND l2.NgayHoc = @NgayHoc AND l2.TrangThai <> N'Nghỉ'
              AND l2.TietBatDau <= @TietKetThuc AND @TietBatDau <= l2.TietKetThuc;
            IF @LhpTrung IS NOT NULL
            BEGIN
                DECLARE @LoiPh nvarchar(220) = N'Trùng lịch phòng ' + @MaPhong + N' với lớp ' + @LhpTrung
                    + N' (tiết ' + CAST(@TuTrung AS nvarchar(5)) + N'-' + CAST(@DenTrung AS nvarchar(5)) + N').';
                THROW 51005, @LoiPh, 1;
            END

            IF @MaGVBuoi IS NOT NULL
                SELECT TOP (1) @TenTrung = gv.HoTen + N' (' + @MaGVBuoi + N')', @LhpTrung = l2.MaLHP, @TuTrung = l2.TietBatDau, @DenTrung = l2.TietKetThuc
                FROM dbo.LICHGIANGDAY AS l2 WITH (HOLDLOCK)
                JOIN dbo.GIAOVIEN AS gv ON gv.MaGV = @MaGVBuoi
                LEFT JOIN dbo.PHANCONGGIANGDAY AS pc2b WITH (HOLDLOCK) ON pc2b.MaPC = l2.MaPC
                WHERE l2.MaLHP <> @MaLHP AND l2.MaLich <> @MaLich AND l2.NgayHoc = @NgayHoc AND l2.TrangThai <> N'Nghỉ'
                  AND l2.TietBatDau <= @TietKetThuc AND @TietBatDau <= l2.TietKetThuc
                  AND ((l2.MaPC IS NOT NULL AND pc2b.MaGV = @MaGVBuoi)
                       OR (l2.MaPC IS NULL AND EXISTS (SELECT 1 FROM dbo.PHANCONGGIANGDAY pc2 WITH (HOLDLOCK) WHERE pc2.MaLHP = l2.MaLHP AND pc2.MaGV = @MaGVBuoi AND pc2.TrangThai = N'Đã duyệt')));
            ELSE
                SELECT TOP (1) @TenTrung = gv.HoTen + N' (' + pc1.MaGV + N')', @LhpTrung = l2.MaLHP, @TuTrung = l2.TietBatDau, @DenTrung = l2.TietKetThuc
                FROM dbo.PHANCONGGIANGDAY AS pc1 WITH (HOLDLOCK)
                JOIN dbo.GIAOVIEN AS gv ON gv.MaGV = pc1.MaGV
                JOIN dbo.LICHGIANGDAY AS l2 WITH (HOLDLOCK) ON l2.MaLHP <> @MaLHP AND l2.MaLich <> @MaLich AND l2.NgayHoc = @NgayHoc AND l2.TrangThai <> N'Nghỉ'
                    AND l2.TietBatDau <= @TietKetThuc AND @TietBatDau <= l2.TietKetThuc
                LEFT JOIN dbo.PHANCONGGIANGDAY AS pc2b WITH (HOLDLOCK) ON pc2b.MaPC = l2.MaPC
                WHERE pc1.MaLHP = @MaLHP AND pc1.TrangThai = N'Đã duyệt'
                  AND ((l2.MaPC IS NOT NULL AND pc2b.MaGV = pc1.MaGV)
                       OR (l2.MaPC IS NULL AND EXISTS (SELECT 1 FROM dbo.PHANCONGGIANGDAY pc2 WITH (HOLDLOCK) WHERE pc2.MaLHP = l2.MaLHP AND pc2.MaGV = pc1.MaGV AND pc2.TrangThai = N'Đã duyệt')));
            IF @LhpTrung IS NOT NULL
            BEGIN
                DECLARE @LoiGv nvarchar(240) = N'Trùng lịch giáo viên ' + @TenTrung + N' với lớp ' + @LhpTrung
                    + N' (tiết ' + CAST(@TuTrung AS nvarchar(5)) + N'-' + CAST(@DenTrung AS nvarchar(5)) + N').';
                THROW 51005, @LoiGv, 1;
            END

            SELECT TOP (1) @TenTrung = g1.MaLCN, @LhpTrung = l2.MaLHP, @TuTrung = l2.TietBatDau, @DenTrung = l2.TietKetThuc
            FROM dbo.LHP_LCN AS g1 WITH (HOLDLOCK)
            JOIN dbo.LHP_LCN AS g2 WITH (HOLDLOCK) ON g2.MaLCN = g1.MaLCN AND g2.MaLHP <> @MaLHP
            JOIN dbo.LICHGIANGDAY AS l2 WITH (HOLDLOCK) ON l2.MaLHP = g2.MaLHP AND l2.MaLich <> @MaLich AND l2.NgayHoc = @NgayHoc AND l2.TrangThai <> N'Nghỉ'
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
        SET MaLHP = @MaLHP, MaPhong = @MaPhong, NgayHoc = @NgayHoc, TietBatDau = @TietBatDau, TietKetThuc = @TietKetThuc, TrangThai = @TrangThai, MaPC = @MaPC
        WHERE MaLich = @MaLich;
        SELECT @MaLich AS MaLich;
        COMMIT;
    END TRY
    BEGIN CATCH IF XACT_STATE() <> 0 ROLLBACK; THROW; END CATCH
END;
GO

CREATE OR ALTER PROCEDURE dbo.sp_Lich_Huy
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
            SELECT 1 FROM dbo.LICHGIANGDAY WITH (UPDLOCK, HOLDLOCK)
            WHERE MaLich = @MaLich AND TrangThai <> N'Nghỉ'
              AND NOT EXISTS (SELECT MaLHP, MaPhong, NgayHoc, TietBatDau, TietKetThuc, TrangThai
                              EXCEPT SELECT @MaLHPCu, @MaPhongCu, @NgayCu, @TietBatDauCu, @TietKetThucCu, @TrangThaiCu))
            THROW 51003, N'Buổi học đã thay đổi hoặc đã được hủy trước đó. Hãy tải lại.', 1;
        UPDATE dbo.LICHGIANGDAY SET TrangThai = N'Nghỉ' WHERE MaLich = @MaLich;
        SELECT @MaLich AS MaLich;
        COMMIT;
    END TRY
    BEGIN CATCH IF XACT_STATE() <> 0 ROLLBACK; THROW; END CATCH
END;
GO
