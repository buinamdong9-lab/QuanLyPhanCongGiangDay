SET QUOTED_IDENTIFIER ON;
SET ANSI_NULLS ON;
GO

CREATE OR ALTER PROCEDURE dbo.sp_PhanCong_Duyet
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

        IF NOT EXISTS (
            SELECT 1 FROM dbo.PHANCONGGIANGDAY WITH (UPDLOCK, HOLDLOCK)
            WHERE MaPC = @MaPC AND MaLHP = @MaLHP AND TrangThai = N'Chờ duyệt'
              AND NOT EXISTS (SELECT MaGV, VaiTro, SoTietPhanCong, NgayPhanCong, TrangThai
                              EXCEPT SELECT @MaGVCu, @VaiTroCu, @SoTietCu, @NgayCu, @TrangThaiCu))
            THROW 51003, N'Phân công đã được xử lý hoặc thay đổi ở phiên khác. Hãy tải lại.', 1;

        DECLARE @TrangThaiGV nvarchar(20);
        SELECT @TrangThaiGV = TrangThai FROM dbo.GIAOVIEN WITH (UPDLOCK, HOLDLOCK) WHERE MaGV = @MaGVCu;
        IF @TrangThaiGV IS NULL OR @TrangThaiGV <> N'Đang giảng dạy'
            THROW 51005, N'Giáo viên được đề xuất hiện không còn ở trạng thái Đang giảng dạy.', 1;

        IF EXISTS (SELECT 1 FROM dbo.PHANCONGGIANGDAY WITH (HOLDLOCK) WHERE MaLHP = @MaLHP AND MaGV = @MaGVCu AND TrangThai = N'Đã duyệt' AND MaPC <> @MaPC)
            THROW 51004, N'Giáo viên này đã có phân công đang duyệt khác trong lớp học phần.', 1;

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
               (l2.MaPC IS NOT NULL AND pc2b.MaGV = @MaGVCu AND pc2b.TrangThai = N'Đã duyệt')
               OR (l2.MaPC IS NULL AND EXISTS (
                   SELECT 1 FROM dbo.PHANCONGGIANGDAY AS pc2 WITH (HOLDLOCK)
                   WHERE pc2.MaLHP = l2.MaLHP AND pc2.MaGV = @MaGVCu AND pc2.TrangThai = N'Đã duyệt'))
              )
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

CREATE OR ALTER PROCEDURE dbo.sp_PhanCong_TuChoi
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
