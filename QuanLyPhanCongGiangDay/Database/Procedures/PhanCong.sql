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
        IF NOT EXISTS (SELECT 1 FROM dbo.NGUOIDUNG WITH (HOLDLOCK) WHERE MaND = @MaND AND VaiTro = N'Admin' AND TrangThai = N'Hoạt động')
            THROW 51001, N'Tài khoản không có quyền phân công giảng dạy.', 1;
        IF @VaiTro NOT IN (N'Giảng chính', N'Trợ giảng') OR @SoTietPhanCong <= 0 OR @NgayPhanCong IS NULL
            THROW 51004, N'Vai trò, số tiết hoặc ngày phân công không hợp lệ.', 1;

        DECLARE @TrangThaiLop nvarchar(20), @SoTietYeuCau int, @TrangThaiGV nvarchar(20);
        SELECT @TrangThaiLop = hp.TrangThai, @SoTietYeuCau = ISNULL(mh.TongSoTiet, mh.SoTietLT + mh.SoTietTH)
        FROM dbo.LOPHOCPHAN AS hp WITH (UPDLOCK, HOLDLOCK)
        JOIN dbo.MONHOC AS mh WITH (HOLDLOCK) ON mh.MaMH = hp.MaMH
        WHERE hp.MaLHP = @MaLHP;
        IF @TrangThaiLop IS NULL THROW 51006, N'Lớp học phần không tồn tại.', 1;
        IF @TrangThaiLop <> N'Đang mở' THROW 51006, N'Chỉ phân công cho lớp học phần đang mở.', 1;

        SELECT @TrangThaiGV = TrangThai FROM dbo.GIAOVIEN WITH (HOLDLOCK) WHERE MaGV = @MaGV;
        IF @TrangThaiGV IS NULL THROW 51006, N'Giáo viên không tồn tại.', 1;
        IF @TrangThaiGV <> N'Đang giảng dạy' THROW 51005, N'Chỉ được phân công giáo viên đang giảng dạy.', 1;

        IF EXISTS (SELECT 1 FROM dbo.PHANCONGGIANGDAY WITH (UPDLOCK, HOLDLOCK) WHERE MaLHP = @MaLHP AND MaGV = @MaGV AND TrangThai = N'Đã duyệt')
            THROW 51004, N'Giáo viên này đã có phân công đang duyệt ở lớp học phần. Hãy điều chỉnh dòng hiện có.', 1;

        DECLARE @TongGC int = 0, @TongTG int = 0;
        SELECT @TongGC = ISNULL(SUM(CASE WHEN VaiTro = N'Giảng chính' THEN SoTietPhanCong ELSE 0 END), 0),
               @TongTG = ISNULL(SUM(CASE WHEN VaiTro = N'Trợ giảng' THEN SoTietPhanCong ELSE 0 END), 0)
        FROM dbo.PHANCONGGIANGDAY WITH (HOLDLOCK) WHERE MaLHP = @MaLHP AND TrangThai = N'Đã duyệt';

        IF @VaiTro = N'Giảng chính' AND @TongGC + @SoTietPhanCong > @SoTietYeuCau
        BEGIN
            DECLARE @ConLai int = CASE WHEN @SoTietYeuCau > @TongGC THEN @SoTietYeuCau - @TongGC ELSE 0 END;
            DECLARE @LoiGC nvarchar(220) = N'Tổng tiết giảng chính (' + CAST(@TongGC + @SoTietPhanCong AS nvarchar(10))
                + N') vượt số tiết yêu cầu (' + CAST(@SoTietYeuCau AS nvarchar(10)) + N'). Còn lại ' + CAST(@ConLai AS nvarchar(10)) + N' tiết.';
            THROW 51004, @LoiGC, 1;
        END
        IF @VaiTro = N'Trợ giảng' AND @TongTG + @SoTietPhanCong > @SoTietYeuCau
        BEGIN
            DECLARE @LoiTG nvarchar(220) = N'Tổng tiết trợ giảng (' + CAST(@TongTG + @SoTietPhanCong AS nvarchar(10))
                + N') vượt số tiết môn học (' + CAST(@SoTietYeuCau AS nvarchar(10)) + N').';
            THROW 51004, @LoiTG, 1;
        END

        INSERT dbo.PHANCONGGIANGDAY (MaLHP, MaGV, VaiTro, SoTietPhanCong, NgayPhanCong, TrangThai)
        VALUES (@MaLHP, @MaGV, @VaiTro, @SoTietPhanCong, @NgayPhanCong, N'Đã duyệt');
        DECLARE @MaPC int = CAST(SCOPE_IDENTITY() AS int);
        DECLARE @MoiGC int = @TongGC + CASE WHEN @VaiTro = N'Giảng chính' THEN @SoTietPhanCong ELSE 0 END;
        DECLARE @MoiTG int = @TongTG + CASE WHEN @VaiTro = N'Trợ giảng' THEN @SoTietPhanCong ELSE 0 END;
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
        IF NOT EXISTS (SELECT 1 FROM dbo.NGUOIDUNG WITH (HOLDLOCK) WHERE MaND = @MaND AND VaiTro = N'Admin' AND TrangThai = N'Hoạt động')
            THROW 51001, N'Tài khoản không có quyền phân công giảng dạy.', 1;
        IF @VaiTro NOT IN (N'Giảng chính', N'Trợ giảng') OR @SoTietPhanCong <= 0 OR @NgayPhanCong IS NULL
            THROW 51004, N'Vai trò, số tiết hoặc ngày phân công không hợp lệ.', 1;

        DECLARE @TrangThaiLop nvarchar(20), @SoTietYeuCau int, @TrangThaiGV nvarchar(20);
        SELECT @TrangThaiLop = hp.TrangThai, @SoTietYeuCau = ISNULL(mh.TongSoTiet, mh.SoTietLT + mh.SoTietTH)
        FROM dbo.LOPHOCPHAN AS hp WITH (UPDLOCK, HOLDLOCK)
        JOIN dbo.MONHOC AS mh WITH (HOLDLOCK) ON mh.MaMH = hp.MaMH
        WHERE hp.MaLHP = @MaLHP;
        IF @TrangThaiLop IS NULL THROW 51006, N'Lớp học phần không tồn tại.', 1;
        IF @TrangThaiLop <> N'Đang mở' THROW 51006, N'Chỉ điều chỉnh phân công cho lớp học phần đang mở.', 1;

        IF NOT EXISTS (
            SELECT 1 FROM dbo.PHANCONGGIANGDAY WITH (UPDLOCK, HOLDLOCK)
            WHERE MaPC = @MaPC AND MaLHP = @MaLHP AND TrangThai = N'Đã duyệt'
              AND NOT EXISTS (SELECT MaGV, VaiTro, SoTietPhanCong, NgayPhanCong, TrangThai
                              EXCEPT SELECT @MaGVCu, @VaiTroCu, @SoTietCu, @NgayCu, @TrangThaiCu))
            THROW 51003, N'Phân công đã thay đổi, đã hủy hoặc đã bị xóa. Hãy tải lại.', 1;

        SELECT @TrangThaiGV = TrangThai FROM dbo.GIAOVIEN WITH (HOLDLOCK) WHERE MaGV = @MaGV;
        IF @TrangThaiGV IS NULL THROW 51006, N'Giáo viên không tồn tại.', 1;
        IF @TrangThaiGV <> N'Đang giảng dạy' THROW 51005, N'Chỉ được phân công giáo viên đang giảng dạy.', 1;

        IF EXISTS (SELECT 1 FROM dbo.PHANCONGGIANGDAY WITH (HOLDLOCK) WHERE MaLHP = @MaLHP AND MaGV = @MaGV AND TrangThai = N'Đã duyệt' AND MaPC <> @MaPC)
            THROW 51004, N'Giáo viên này đã có phân công đang duyệt khác trong lớp học phần.', 1;

        IF @VaiTroCu = N'Giảng chính' AND @VaiTro <> N'Giảng chính'
           AND EXISTS (SELECT 1 FROM dbo.LICHGIANGDAY WITH (HOLDLOCK) WHERE MaLHP = @MaLHP AND TrangThai <> N'Nghỉ')
           AND NOT EXISTS (SELECT 1 FROM dbo.PHANCONGGIANGDAY WHERE MaLHP = @MaLHP AND MaPC <> @MaPC AND TrangThai = N'Đã duyệt' AND VaiTro = N'Giảng chính')
            THROW 51005, N'Lớp học phần vẫn còn buổi giảng dạy; phải còn ít nhất một phân công giảng chính đang duyệt.', 1;
        IF @MaGV <> @MaGVCu AND EXISTS (SELECT 1 FROM dbo.LICHGIANGDAY WITH (HOLDLOCK) WHERE MaPC = @MaPC AND TrangThai <> N'Nghỉ')
            THROW 51005, N'Phân công đang được gán cho buổi giảng dạy hoạt động; không thể đổi sang giáo viên khác trước khi điều chỉnh lịch.', 1;

        DECLARE @TongGCCu int = 0, @TongTGCu int = 0, @TongGCKhac int = 0, @TongTGKhac int = 0;
        SELECT @TongGCCu = ISNULL(SUM(CASE WHEN VaiTro = N'Giảng chính' THEN SoTietPhanCong ELSE 0 END), 0),
               @TongTGCu = ISNULL(SUM(CASE WHEN VaiTro = N'Trợ giảng' THEN SoTietPhanCong ELSE 0 END), 0),
               @TongGCKhac = ISNULL(SUM(CASE WHEN VaiTro = N'Giảng chính' AND MaPC <> @MaPC THEN SoTietPhanCong ELSE 0 END), 0),
               @TongTGKhac = ISNULL(SUM(CASE WHEN VaiTro = N'Trợ giảng' AND MaPC <> @MaPC THEN SoTietPhanCong ELSE 0 END), 0)
        FROM dbo.PHANCONGGIANGDAY WITH (HOLDLOCK) WHERE MaLHP = @MaLHP AND TrangThai = N'Đã duyệt';

        DECLARE @TongGCMoi int = @TongGCKhac + CASE WHEN @VaiTro = N'Giảng chính' THEN @SoTietPhanCong ELSE 0 END;
        DECLARE @TongTGMoi int = @TongTGKhac + CASE WHEN @VaiTro = N'Trợ giảng' THEN @SoTietPhanCong ELSE 0 END;
        IF @VaiTro = N'Giảng chính' AND @TongGCMoi > @SoTietYeuCau AND (@VaiTroCu <> N'Giảng chính' OR @TongGCMoi > @TongGCCu)
            THROW 51004, N'Số tiết giảng chính sau điều chỉnh vượt quá số tiết yêu cầu của lớp học phần.', 1;
        IF @VaiTro = N'Trợ giảng' AND @TongTGMoi > @SoTietYeuCau AND (@VaiTroCu <> N'Trợ giảng' OR @TongTGMoi > @TongTGCu)
            THROW 51004, N'Số tiết trợ giảng sau điều chỉnh vượt quá số tiết của môn học.', 1;

        UPDATE dbo.PHANCONGGIANGDAY
        SET MaGV = @MaGV, VaiTro = @VaiTro, SoTietPhanCong = @SoTietPhanCong, NgayPhanCong = @NgayPhanCong
        WHERE MaPC = @MaPC;
        SELECT @MaPC AS MaPC, @TongGCMoi AS TietGiangChinh, @TongTGMoi AS TietTroGiang,
               CASE WHEN @SoTietYeuCau > @TongGCMoi THEN @SoTietYeuCau - @TongGCMoi ELSE 0 END AS SoTietConLai;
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
        IF NOT EXISTS (SELECT 1 FROM dbo.NGUOIDUNG WITH (HOLDLOCK) WHERE MaND = @MaND AND VaiTro = N'Admin' AND TrangThai = N'Hoạt động')
            THROW 51001, N'Tài khoản không có quyền phân công giảng dạy.', 1;

        DECLARE @SoTietYeuCau int = 0;
        SELECT @SoTietYeuCau = ISNULL(mh.TongSoTiet, mh.SoTietLT + mh.SoTietTH)
        FROM dbo.LOPHOCPHAN AS hp WITH (UPDLOCK, HOLDLOCK)
        JOIN dbo.MONHOC AS mh WITH (HOLDLOCK) ON mh.MaMH = hp.MaMH
        WHERE hp.MaLHP = @MaLHP;

        IF NOT EXISTS (
            SELECT 1 FROM dbo.PHANCONGGIANGDAY WITH (UPDLOCK, HOLDLOCK)
            WHERE MaPC = @MaPC AND MaLHP = @MaLHP AND TrangThai = N'Đã duyệt'
              AND NOT EXISTS (SELECT MaGV, VaiTro, SoTietPhanCong, NgayPhanCong, TrangThai
                              EXCEPT SELECT @MaGVCu, @VaiTroCu, @SoTietCu, @NgayCu, @TrangThaiCu))
            THROW 51003, N'Phân công đã thay đổi hoặc đã được hủy trước đó. Hãy tải lại.', 1;

        IF EXISTS (SELECT 1 FROM dbo.LICHGIANGDAY WITH (HOLDLOCK) WHERE MaPC = @MaPC AND TrangThai <> N'Nghỉ')
            THROW 51005, N'Phân công này đang được gán trực tiếp cho buổi giảng dạy hoạt động. Hãy đổi giáo viên hoặc hủy buổi học trước.', 1;
        IF EXISTS (SELECT 1 FROM dbo.LICHGIANGDAY WITH (HOLDLOCK) WHERE MaLHP = @MaLHP AND TrangThai <> N'Nghỉ')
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
