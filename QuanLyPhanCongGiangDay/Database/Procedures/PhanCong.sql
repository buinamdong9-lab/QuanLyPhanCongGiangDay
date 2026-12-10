SET QUOTED_IDENTIFIER ON;
SET ANSI_NULLS ON;
GO
CREATE OR ALTER PROCEDURE dbo.sp_PhanCongGiangDay
    @MaND varchar(10), @MaLHP varchar(15), @MaGV varchar(10),
    @VaiTro nvarchar(20), @SoTietPhanCong int, @NgayPhanCong date
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;
    BEGIN TRY
        BEGIN TRANSACTION;
        DECLARE @VaiTroND nvarchar(30), @MaBMND varchar(20), @MaKhoaND varchar(10);
        SELECT @VaiTroND = nd.VaiTro, @MaBMND = gv.MaBM, @MaKhoaND = bmND.MaKhoa
        FROM dbo.NGUOIDUNG AS nd WITH (HOLDLOCK)
        LEFT JOIN dbo.GIAOVIEN AS gv ON gv.MaGV = nd.MaGV
        LEFT JOIN dbo.BOMON AS bmND ON bmND.MaBM = gv.MaBM
        WHERE nd.MaND = @MaND AND nd.TrangThai = N'Hoạt động' AND nd.VaiTro IN (N'Admin', N'Trưởng khoa', N'Chủ nhiệm bộ môn');
        IF @VaiTroND IS NULL
            THROW 51001, N'Tài khoản không có quyền đề xuất hoặc giao phân công giảng dạy.', 1;
        IF @VaiTro NOT IN (N'Giảng chính', N'Trợ giảng') OR @SoTietPhanCong <= 0 OR @NgayPhanCong IS NULL
            THROW 51004, N'Vai trò, số tiết hoặc ngày phân công không hợp lệ.', 1;

        DECLARE @TrangThaiLop nvarchar(20), @SoTietYeuCau int, @MaBMLop varchar(20), @MaKhoaLop varchar(10),
                @TrangThaiGV nvarchar(20), @MaBMGV varchar(20), @MaKhoaGV varchar(10);
        SELECT @TrangThaiLop = hp.TrangThai, @SoTietYeuCau = ISNULL(mh.TongSoTiet, mh.SoTietLT + mh.SoTietTH),
               @MaBMLop = mh.MaBM, @MaKhoaLop = bmLop.MaKhoa
        FROM dbo.LOPHOCPHAN AS hp WITH (UPDLOCK, HOLDLOCK)
        JOIN dbo.MONHOC AS mh WITH (HOLDLOCK) ON mh.MaMH = hp.MaMH
        JOIN dbo.BOMON AS bmLop WITH (HOLDLOCK) ON bmLop.MaBM = mh.MaBM
        WHERE hp.MaLHP = @MaLHP;
        IF @TrangThaiLop IS NULL THROW 51006, N'Lớp học phần không tồn tại.', 1;
        IF @VaiTroND = N'Trưởng khoa' AND (@MaKhoaND IS NULL OR @MaKhoaLop <> @MaKhoaND)
            THROW 51001, N'Trưởng khoa chỉ được phân công lớp học phần thuộc khoa mình.', 1;
        IF @VaiTroND = N'Chủ nhiệm bộ môn' AND (@MaBMND IS NULL OR @MaBMLop <> @MaBMND)
            THROW 51001, N'Chủ nhiệm bộ môn chỉ được phân công lớp học phần thuộc bộ môn mình.', 1;
        IF @TrangThaiLop <> N'Đang mở' THROW 51006, N'Chỉ phân công cho lớp học phần đang mở.', 1;

        SELECT @TrangThaiGV = gv.TrangThai, @MaBMGV = gv.MaBM, @MaKhoaGV = bmGv.MaKhoa
        FROM dbo.GIAOVIEN AS gv WITH (UPDLOCK, HOLDLOCK)
        JOIN dbo.BOMON AS bmGv WITH (HOLDLOCK) ON bmGv.MaBM = gv.MaBM
        WHERE gv.MaGV = @MaGV;
        IF @TrangThaiGV IS NULL THROW 51006, N'Giáo viên không tồn tại.', 1;
        IF @VaiTroND = N'Trưởng khoa' AND (@MaKhoaND IS NULL OR @MaKhoaGV <> @MaKhoaND)
            THROW 51001, N'Trưởng khoa chỉ được phân công giáo viên thuộc khoa mình.', 1;
        IF @VaiTroND = N'Trưởng khoa' AND EXISTS (
            SELECT 1 FROM dbo.NGUOIDUNG WITH (HOLDLOCK)
            WHERE MaGV = @MaGV AND TrangThai = N'Hoạt động' AND VaiTro = N'Admin')
            THROW 51001, N'Trưởng khoa không được phân công giảng dạy cho quản trị viên.', 1;
        IF @VaiTroND = N'Chủ nhiệm bộ môn' AND @MaBMGV <> @MaBMND
            THROW 51001, N'Chủ nhiệm bộ môn chỉ được phân công giáo viên thuộc bộ môn mình.', 1;
        IF @VaiTroND = N'Chủ nhiệm bộ môn' AND EXISTS (
            SELECT 1 FROM dbo.NGUOIDUNG WITH (HOLDLOCK)
            WHERE MaGV = @MaGV AND TrangThai = N'Hoạt động' AND VaiTro IN (N'Admin', N'Trưởng khoa'))
            THROW 51001, N'Chủ nhiệm bộ môn không được phân công giảng dạy cho Trưởng khoa hoặc quản trị viên.', 1;
        IF @TrangThaiGV <> N'Đang giảng dạy' THROW 51005, N'Chỉ được phân công giáo viên đang giảng dạy.', 1;

        IF EXISTS (SELECT 1 FROM dbo.PHANCONGGIANGDAY WITH (UPDLOCK, HOLDLOCK) WHERE MaLHP = @MaLHP AND MaGV = @MaGV AND TrangThai IN (N'Chờ duyệt', N'Đã duyệt'))
            THROW 51004, N'Giáo viên này đã có phân công chờ duyệt hoặc đã duyệt ở lớp học phần.', 1;

        DECLARE @TongGC int = 0, @TongTG int = 0;
        SELECT @TongGC = ISNULL(SUM(CASE WHEN VaiTro = N'Giảng chính' THEN SoTietPhanCong ELSE 0 END), 0),
               @TongTG = ISNULL(SUM(CASE WHEN VaiTro = N'Trợ giảng' THEN SoTietPhanCong ELSE 0 END), 0)
        FROM dbo.PHANCONGGIANGDAY WITH (HOLDLOCK) WHERE MaLHP = @MaLHP AND TrangThai IN (N'Chờ duyệt', N'Đã duyệt');

        IF @VaiTro = N'Giảng chính' AND @TongGC + @SoTietPhanCong > @SoTietYeuCau
        BEGIN
            DECLARE @ConLai int = CASE WHEN @SoTietYeuCau > @TongGC THEN @SoTietYeuCau - @TongGC ELSE 0 END;
            DECLARE @LoiGC nvarchar(220) = N'Tổng tiết giảng chính gồm chờ duyệt (' + CAST(@TongGC + @SoTietPhanCong AS nvarchar(10))
                + N') vượt số tiết yêu cầu (' + CAST(@SoTietYeuCau AS nvarchar(10)) + N'). Còn lại ' + CAST(@ConLai AS nvarchar(10)) + N' tiết.';
            THROW 51004, @LoiGC, 1;
        END
        IF @VaiTro = N'Trợ giảng' AND @TongTG + @SoTietPhanCong > @SoTietYeuCau
            THROW 51004, N'Tổng tiết trợ giảng vượt số tiết môn học.', 1;

        DECLARE @TrangThaiMoi nvarchar(20) = CASE WHEN @VaiTroND IN (N'Admin', N'Trưởng khoa') THEN N'Đã duyệt' ELSE N'Chờ duyệt' END;
        IF @TrangThaiMoi = N'Đã duyệt'
        BEGIN
            DECLARE @NgayTrungLich date, @TuTrungLich tinyint, @DenTrungLich tinyint, @LhpTrungLich varchar(15);
            SELECT TOP (1)
                   @NgayTrungLich = l1.NgayHoc,
                   @TuTrungLich = l1.TietBatDau,
                   @DenTrungLich = l1.TietKetThuc,
                   @LhpTrungLich = l2.MaLHP
            FROM dbo.LICHGIANGDAY AS l1 WITH (HOLDLOCK)
            JOIN dbo.LICHGIANGDAY AS l2 WITH (HOLDLOCK)
              ON l2.MaLHP <> @MaLHP
             AND l2.NgayHoc = l1.NgayHoc
             AND l2.TrangThai <> N'Nghỉ'
             AND l1.TietBatDau <= l2.TietKetThuc
             AND l2.TietBatDau <= l1.TietKetThuc
            LEFT JOIN dbo.PHANCONGGIANGDAY AS pc2b WITH (HOLDLOCK) ON pc2b.MaPC = l2.MaPC
            WHERE l1.MaLHP = @MaLHP
              AND l1.MaPC IS NULL
              AND l1.TrangThai <> N'Nghỉ'
              AND (
                   (l2.MaPC IS NOT NULL AND pc2b.MaGV = @MaGV AND pc2b.TrangThai = N'Đã duyệt')
                   OR (l2.MaPC IS NULL AND EXISTS (
                       SELECT 1 FROM dbo.PHANCONGGIANGDAY AS pc2 WITH (HOLDLOCK)
                       WHERE pc2.MaLHP = l2.MaLHP AND pc2.MaGV = @MaGV AND pc2.TrangThai = N'Đã duyệt'))
                  )
            ORDER BY l1.NgayHoc, l1.TietBatDau, l1.MaLich;
            IF @LhpTrungLich IS NOT NULL
            BEGIN
                DECLARE @LoiTrungLich nvarchar(260) = N'Giáo viên ' + @MaGV
                    + N' bị trùng giờ với lớp ' + @LhpTrungLich
                    + N' vào ngày ' + CONVERT(nvarchar(10), @NgayTrungLich, 103)
                    + N' (tiết ' + CAST(@TuTrungLich AS nvarchar(5)) + N'-' + CAST(@DenTrungLich AS nvarchar(5))
                    + N') do lớp ' + @MaLHP + N' đã có lịch chung.';
                THROW 51005, @LoiTrungLich, 1;
            END
        END

        DECLARE @NguoiDuyetMoi varchar(10) = CASE WHEN @VaiTroND IN (N'Admin', N'Trưởng khoa') THEN @MaND ELSE NULL END;
        DECLARE @NgayDuyetMoi datetime2(0) = CASE WHEN @VaiTroND IN (N'Admin', N'Trưởng khoa') THEN SYSDATETIME() ELSE NULL END;
        INSERT dbo.PHANCONGGIANGDAY (MaLHP, MaGV, VaiTro, SoTietPhanCong, NgayPhanCong, TrangThai, NguoiDeXuat, NguoiDuyet, NgayDuyet)
        VALUES (@MaLHP, @MaGV, @VaiTro, @SoTietPhanCong, @NgayPhanCong, @TrangThaiMoi, @MaND, @NguoiDuyetMoi, @NgayDuyetMoi);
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

CREATE OR ALTER PROCEDURE dbo.sp_CapNhatPhanCong
    @MaND varchar(10), @MaPC int, @MaLHP varchar(15),
    @MaGV varchar(10), @VaiTro nvarchar(20), @SoTietPhanCong int, @NgayPhanCong date,
    @MaGVCu varchar(10), @VaiTroCu nvarchar(20), @SoTietCu int, @NgayCu date, @TrangThaiCu nvarchar(20)
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;
    BEGIN TRY
        BEGIN TRANSACTION;
        DECLARE @VaiTroND nvarchar(30), @MaBMND varchar(20), @MaKhoaND varchar(10);
        SELECT @VaiTroND = nd.VaiTro, @MaBMND = gv.MaBM, @MaKhoaND = bmND.MaKhoa
        FROM dbo.NGUOIDUNG AS nd WITH (HOLDLOCK)
        LEFT JOIN dbo.GIAOVIEN AS gv ON gv.MaGV = nd.MaGV
        LEFT JOIN dbo.BOMON AS bmND ON bmND.MaBM = gv.MaBM
        WHERE nd.MaND = @MaND AND nd.TrangThai = N'Hoạt động' AND nd.VaiTro IN (N'Admin', N'Trưởng khoa', N'Chủ nhiệm bộ môn');
        IF @VaiTroND IS NULL
            THROW 51001, N'Tài khoản không có quyền điều chỉnh phân công giảng dạy.', 1;
        IF @VaiTro NOT IN (N'Giảng chính', N'Trợ giảng') OR @SoTietPhanCong <= 0 OR @NgayPhanCong IS NULL
            THROW 51004, N'Vai trò, số tiết hoặc ngày phân công không hợp lệ.', 1;

        DECLARE @TrangThaiLop nvarchar(20), @SoTietYeuCau int, @MaBMLop varchar(20), @MaKhoaLop varchar(10),
                @TrangThaiGV nvarchar(20), @MaBMGV varchar(20), @MaKhoaGV varchar(10);
        SELECT @TrangThaiLop = hp.TrangThai, @SoTietYeuCau = ISNULL(mh.TongSoTiet, mh.SoTietLT + mh.SoTietTH),
               @MaBMLop = mh.MaBM, @MaKhoaLop = bmLop.MaKhoa
        FROM dbo.LOPHOCPHAN AS hp WITH (UPDLOCK, HOLDLOCK)
        JOIN dbo.MONHOC AS mh WITH (HOLDLOCK) ON mh.MaMH = hp.MaMH
        JOIN dbo.BOMON AS bmLop WITH (HOLDLOCK) ON bmLop.MaBM = mh.MaBM
        WHERE hp.MaLHP = @MaLHP;
        IF @TrangThaiLop IS NULL THROW 51006, N'Lớp học phần không tồn tại.', 1;
        IF @VaiTroND = N'Trưởng khoa' AND (@MaKhoaND IS NULL OR @MaKhoaLop <> @MaKhoaND)
            THROW 51001, N'Trưởng khoa chỉ được điều chỉnh phân công thuộc khoa mình.', 1;
        IF @VaiTroND = N'Chủ nhiệm bộ môn' AND (@MaBMND IS NULL OR @MaBMLop <> @MaBMND)
            THROW 51001, N'Chủ nhiệm bộ môn chỉ được điều chỉnh phân công thuộc bộ môn mình.', 1;
        IF @TrangThaiLop <> N'Đang mở' THROW 51006, N'Chỉ điều chỉnh phân công cho lớp học phần đang mở.', 1;

        -- Khóa GIAOVIEN trước PHANCONGGIANGDAY (đồng nhất thứ tự khóa LOPHOCPHAN -> GIAOVIEN -> PHANCONGGIANGDAY với sp_ThemLichGiangDay)
        SELECT @TrangThaiGV = gv.TrangThai, @MaBMGV = gv.MaBM, @MaKhoaGV = bmGv.MaKhoa
        FROM dbo.GIAOVIEN AS gv WITH (UPDLOCK, HOLDLOCK)
        JOIN dbo.BOMON AS bmGv WITH (HOLDLOCK) ON bmGv.MaBM = gv.MaBM
        WHERE gv.MaGV = @MaGV;

        IF NOT EXISTS (
            SELECT 1 FROM dbo.PHANCONGGIANGDAY WITH (UPDLOCK, HOLDLOCK)
            WHERE MaPC = @MaPC AND MaLHP = @MaLHP AND TrangThai IN (N'Chờ duyệt', N'Đã duyệt')
              AND NOT EXISTS (SELECT MaGV, VaiTro, SoTietPhanCong, NgayPhanCong, TrangThai
                              EXCEPT SELECT @MaGVCu, @VaiTroCu, @SoTietCu, @NgayCu, @TrangThaiCu))
            THROW 51003, N'Phân công đã thay đổi, đã hủy hoặc đã được xử lý. Hãy tải lại.', 1;
        IF @VaiTroND = N'Chủ nhiệm bộ môn' AND @TrangThaiCu <> N'Chờ duyệt'
            THROW 51001, N'Chủ nhiệm bộ môn chỉ được điều chỉnh đề xuất đang chờ duyệt.', 1;

        IF @TrangThaiGV IS NULL THROW 51006, N'Giáo viên không tồn tại.', 1;
        IF @VaiTroND = N'Trưởng khoa' AND (@MaKhoaND IS NULL OR @MaKhoaGV <> @MaKhoaND)
            THROW 51001, N'Trưởng khoa chỉ được phân công giáo viên thuộc khoa mình.', 1;
        IF @VaiTroND = N'Trưởng khoa' AND EXISTS (
            SELECT 1 FROM dbo.NGUOIDUNG WITH (HOLDLOCK)
            WHERE MaGV = @MaGV AND TrangThai = N'Hoạt động' AND VaiTro = N'Admin')
            THROW 51001, N'Trưởng khoa không được phân công giảng dạy cho quản trị viên.', 1;
        IF @VaiTroND = N'Chủ nhiệm bộ môn' AND @MaBMGV <> @MaBMND
            THROW 51001, N'Chủ nhiệm bộ môn chỉ được phân công giáo viên thuộc bộ môn mình.', 1;
        IF @VaiTroND = N'Chủ nhiệm bộ môn' AND EXISTS (
            SELECT 1 FROM dbo.NGUOIDUNG WITH (HOLDLOCK)
            WHERE MaGV = @MaGV AND TrangThai = N'Hoạt động' AND VaiTro IN (N'Admin', N'Trưởng khoa'))
            THROW 51001, N'Chủ nhiệm bộ môn không được phân công giảng dạy cho Trưởng khoa hoặc quản trị viên.', 1;
        IF @TrangThaiGV <> N'Đang giảng dạy' THROW 51005, N'Chỉ được phân công giáo viên đang giảng dạy.', 1;

        IF EXISTS (SELECT 1 FROM dbo.PHANCONGGIANGDAY WITH (HOLDLOCK) WHERE MaLHP = @MaLHP AND MaGV = @MaGV AND TrangThai IN (N'Chờ duyệt', N'Đã duyệt') AND MaPC <> @MaPC)
            THROW 51004, N'Giáo viên này đã có phân công chờ duyệt hoặc đã duyệt khác trong lớp học phần.', 1;

        IF @TrangThaiCu = N'Đã duyệt' AND @VaiTroCu = N'Giảng chính' AND @VaiTro <> N'Giảng chính'
           AND EXISTS (SELECT 1 FROM dbo.LICHGIANGDAY WITH (HOLDLOCK) WHERE MaLHP = @MaLHP AND TrangThai <> N'Nghỉ')
           AND NOT EXISTS (SELECT 1 FROM dbo.PHANCONGGIANGDAY WHERE MaLHP = @MaLHP AND MaPC <> @MaPC AND TrangThai = N'Đã duyệt' AND VaiTro = N'Giảng chính')
            THROW 51005, N'Lớp học phần vẫn còn buổi giảng dạy; phải còn ít nhất một phân công giảng chính đang duyệt.', 1;
        IF @TrangThaiCu = N'Đã duyệt' AND @MaGV <> @MaGVCu AND EXISTS (SELECT 1 FROM dbo.LICHGIANGDAY WITH (HOLDLOCK) WHERE MaPC = @MaPC AND TrangThai <> N'Nghỉ')
            THROW 51005, N'Phân công đang được gán cho buổi giảng dạy hoạt động; không thể đổi sang giáo viên khác trước khi điều chỉnh lịch.', 1;
        IF @TrangThaiCu = N'Đã duyệt' AND @MaGV <> @MaGVCu
        BEGIN
            DECLARE @NgayTrungSua date, @TuTrungSua tinyint, @DenTrungSua tinyint, @LhpTrungSua varchar(15);
            SELECT TOP (1)
                   @NgayTrungSua = l1.NgayHoc,
                   @TuTrungSua = l1.TietBatDau,
                   @DenTrungSua = l1.TietKetThuc,
                   @LhpTrungSua = l2.MaLHP
            FROM dbo.LICHGIANGDAY AS l1 WITH (HOLDLOCK)
            JOIN dbo.LICHGIANGDAY AS l2 WITH (HOLDLOCK)
              ON l2.MaLHP <> @MaLHP
             AND l2.NgayHoc = l1.NgayHoc
             AND l2.TrangThai <> N'Nghỉ'
             AND l1.TietBatDau <= l2.TietKetThuc
             AND l2.TietBatDau <= l1.TietKetThuc
            LEFT JOIN dbo.PHANCONGGIANGDAY AS pc2b WITH (HOLDLOCK) ON pc2b.MaPC = l2.MaPC
            WHERE l1.MaLHP = @MaLHP
              AND l1.MaPC IS NULL
              AND l1.TrangThai <> N'Nghỉ'
              AND (
                   (l2.MaPC IS NOT NULL AND pc2b.MaGV = @MaGV AND pc2b.TrangThai = N'Đã duyệt')
                   OR (l2.MaPC IS NULL AND EXISTS (
                       SELECT 1 FROM dbo.PHANCONGGIANGDAY AS pc2 WITH (HOLDLOCK)
                       WHERE pc2.MaLHP = l2.MaLHP AND pc2.MaGV = @MaGV AND pc2.TrangThai = N'Đã duyệt'))
                  )
            ORDER BY l1.NgayHoc, l1.TietBatDau, l1.MaLich;
            IF @LhpTrungSua IS NOT NULL
            BEGIN
                DECLARE @LoiTrungSua nvarchar(260) = N'Giáo viên ' + @MaGV
                    + N' bị trùng giờ với lớp ' + @LhpTrungSua
                    + N' vào ngày ' + CONVERT(nvarchar(10), @NgayTrungSua, 103)
                    + N' (tiết ' + CAST(@TuTrungSua AS nvarchar(5)) + N'-' + CAST(@DenTrungSua AS nvarchar(5))
                    + N') do lớp ' + @MaLHP + N' đã có lịch chung.';
                THROW 51005, @LoiTrungSua, 1;
            END
        END

        DECLARE @TongGCCu int = 0, @TongTGCu int = 0, @TongGCKhac int = 0, @TongTGKhac int = 0;
        SELECT @TongGCCu = ISNULL(SUM(CASE WHEN VaiTro = N'Giảng chính' THEN SoTietPhanCong ELSE 0 END), 0),
               @TongTGCu = ISNULL(SUM(CASE WHEN VaiTro = N'Trợ giảng' THEN SoTietPhanCong ELSE 0 END), 0),
               @TongGCKhac = ISNULL(SUM(CASE WHEN VaiTro = N'Giảng chính' AND MaPC <> @MaPC THEN SoTietPhanCong ELSE 0 END), 0),
               @TongTGKhac = ISNULL(SUM(CASE WHEN VaiTro = N'Trợ giảng' AND MaPC <> @MaPC THEN SoTietPhanCong ELSE 0 END), 0)
        FROM dbo.PHANCONGGIANGDAY WITH (HOLDLOCK) WHERE MaLHP = @MaLHP AND TrangThai IN (N'Chờ duyệt', N'Đã duyệt');

        DECLARE @TongGCMoi int = @TongGCKhac + CASE WHEN @VaiTro = N'Giảng chính' THEN @SoTietPhanCong ELSE 0 END;
        DECLARE @TongTGMoi int = @TongTGKhac + CASE WHEN @VaiTro = N'Trợ giảng' THEN @SoTietPhanCong ELSE 0 END;
        IF @VaiTro = N'Giảng chính' AND @TongGCMoi > @SoTietYeuCau AND (@VaiTroCu <> N'Giảng chính' OR @TongGCMoi > @TongGCCu)
            THROW 51004, N'Số tiết giảng chính sau điều chỉnh vượt quá số tiết yêu cầu của lớp học phần.', 1;
        IF @VaiTro = N'Trợ giảng' AND @TongTGMoi > @SoTietYeuCau AND (@VaiTroCu <> N'Trợ giảng' OR @TongTGMoi > @TongTGCu)
            THROW 51004, N'Số tiết trợ giảng sau điều chỉnh vượt quá số tiết của môn học.', 1;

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

CREATE OR ALTER PROCEDURE dbo.sp_PhanCong_Huy
    @MaND varchar(10), @MaPC int, @MaLHP varchar(15),
    @MaGVCu varchar(10), @VaiTroCu nvarchar(20), @SoTietCu int, @NgayCu date, @TrangThaiCu nvarchar(20)
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;
    BEGIN TRY
        BEGIN TRANSACTION;
        DECLARE @VaiTroND nvarchar(30), @MaBMND varchar(20), @MaKhoaND varchar(10);
        SELECT @VaiTroND = nd.VaiTro, @MaBMND = gv.MaBM, @MaKhoaND = bmND.MaKhoa
        FROM dbo.NGUOIDUNG AS nd WITH (HOLDLOCK)
        LEFT JOIN dbo.GIAOVIEN AS gv ON gv.MaGV = nd.MaGV
        LEFT JOIN dbo.BOMON AS bmND ON bmND.MaBM = gv.MaBM
        WHERE nd.MaND = @MaND AND nd.TrangThai = N'Hoạt động' AND nd.VaiTro IN (N'Admin', N'Trưởng khoa', N'Chủ nhiệm bộ môn');
        IF @VaiTroND IS NULL
            THROW 51001, N'Tài khoản không có quyền hủy phân công giảng dạy.', 1;

        DECLARE @SoTietYeuCau int = 0, @MaBMLop varchar(20), @MaKhoaLop varchar(10);
        SELECT @SoTietYeuCau = ISNULL(mh.TongSoTiet, mh.SoTietLT + mh.SoTietTH), @MaBMLop = mh.MaBM, @MaKhoaLop = bmLop.MaKhoa
        FROM dbo.LOPHOCPHAN AS hp WITH (UPDLOCK, HOLDLOCK)
        JOIN dbo.MONHOC AS mh WITH (HOLDLOCK) ON mh.MaMH = hp.MaMH
        JOIN dbo.BOMON AS bmLop WITH (HOLDLOCK) ON bmLop.MaBM = mh.MaBM
        WHERE hp.MaLHP = @MaLHP;
        IF @VaiTroND = N'Trưởng khoa' AND (@MaKhoaND IS NULL OR @MaKhoaLop <> @MaKhoaND)
            THROW 51001, N'Trưởng khoa chỉ được hủy phân công thuộc khoa mình.', 1;
        IF @VaiTroND = N'Chủ nhiệm bộ môn' AND (@MaBMND IS NULL OR @MaBMLop <> @MaBMND)
            THROW 51001, N'Chủ nhiệm bộ môn chỉ được hủy phân công thuộc bộ môn mình.', 1;

        IF NOT EXISTS (
            SELECT 1 FROM dbo.PHANCONGGIANGDAY WITH (UPDLOCK, HOLDLOCK)
            WHERE MaPC = @MaPC AND MaLHP = @MaLHP AND TrangThai IN (N'Chờ duyệt', N'Đã duyệt')
              AND NOT EXISTS (SELECT MaGV, VaiTro, SoTietPhanCong, NgayPhanCong, TrangThai
                              EXCEPT SELECT @MaGVCu, @VaiTroCu, @SoTietCu, @NgayCu, @TrangThaiCu))
            THROW 51003, N'Phân công đã thay đổi hoặc đã được hủy trước đó. Hãy tải lại.', 1;
        IF @VaiTroND = N'Chủ nhiệm bộ môn' AND @TrangThaiCu <> N'Chờ duyệt'
            THROW 51001, N'Chủ nhiệm bộ môn chỉ được hủy đề xuất đang chờ duyệt.', 1;

        IF @TrangThaiCu = N'Đã duyệt' AND EXISTS (SELECT 1 FROM dbo.LICHGIANGDAY WITH (HOLDLOCK) WHERE MaPC = @MaPC AND TrangThai <> N'Nghỉ')
            THROW 51005, N'Phân công này đang được gán trực tiếp cho buổi giảng dạy hoạt động. Hãy đổi giáo viên hoặc hủy buổi học trước.', 1;
        IF @TrangThaiCu = N'Đã duyệt' AND EXISTS (SELECT 1 FROM dbo.LICHGIANGDAY WITH (HOLDLOCK) WHERE MaLHP = @MaLHP AND TrangThai <> N'Nghỉ')
           AND NOT EXISTS (SELECT 1 FROM dbo.PHANCONGGIANGDAY WHERE MaLHP = @MaLHP AND MaPC <> @MaPC AND TrangThai = N'Đã duyệt' AND VaiTro = N'Giảng chính')
            THROW 51005, N'Lớp học phần vẫn còn buổi giảng dạy; phải còn ít nhất một phân công giảng chính đang duyệt trước khi hủy.', 1;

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
