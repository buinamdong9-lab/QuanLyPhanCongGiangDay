SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
GO
CREATE OR ALTER TRIGGER dbo.trg_Lich_KiemTraTrungPhong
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
CREATE OR ALTER TRIGGER dbo.trg_NguoiDung_GiuAdmin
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
