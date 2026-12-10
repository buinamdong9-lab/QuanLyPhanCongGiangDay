SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
GO
CREATE OR ALTER TRIGGER dbo.trg_PhanCong_ChongTrungDuyet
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
CREATE OR ALTER TRIGGER dbo.trg_Lich_NgayTrongHocKy
ON dbo.LICHGIANGDAY AFTER INSERT, UPDATE
AS
BEGIN
    SET NOCOUNT ON;
    IF NOT (UPDATE(NgayHoc) OR UPDATE(MaLHP)) RETURN;
    IF EXISTS (
        SELECT 1 FROM inserted AS i
        JOIN dbo.LOPHOCPHAN AS p WITH (HOLDLOCK) ON p.MaLHP = i.MaLHP
        JOIN dbo.HOCKY AS h WITH (HOLDLOCK) ON h.MaHK = p.MaHK
        WHERE i.NgayHoc NOT BETWEEN h.NgayBatDau AND h.NgayKetThuc
    )
        THROW 51006, N'Ngày học nằm ngoài học kỳ của lớp học phần.', 1;
END;
GO
CREATE OR ALTER TRIGGER dbo.trg_LopHocPhan_DoiKyCoLich
ON dbo.LOPHOCPHAN AFTER UPDATE
AS
BEGIN
    SET NOCOUNT ON;
    IF NOT UPDATE(MaHK) RETURN;
    IF EXISTS (
        SELECT 1 FROM inserted AS i
        JOIN deleted AS d ON d.MaLHP = i.MaLHP AND d.MaHK <> i.MaHK
        JOIN dbo.HOCKY AS h WITH (HOLDLOCK) ON h.MaHK = i.MaHK
        JOIN dbo.LICHGIANGDAY AS l WITH (HOLDLOCK) ON l.MaLHP = i.MaLHP
        WHERE l.NgayHoc NOT BETWEEN h.NgayBatDau AND h.NgayKetThuc
    )
        THROW 51006, N'Lớp có buổi học nằm ngoài học kỳ mới.', 1;
END;
GO
CREATE OR ALTER TRIGGER dbo.trg_HocKy_DoiNgayCoLich
ON dbo.HOCKY AFTER UPDATE
AS
BEGIN
    SET NOCOUNT ON;
    IF NOT (UPDATE(NgayBatDau) OR UPDATE(NgayKetThuc)) RETURN;
    IF EXISTS (
        SELECT 1 FROM inserted AS i
        JOIN dbo.LOPHOCPHAN AS p WITH (HOLDLOCK) ON p.MaHK = i.MaHK
        JOIN dbo.LICHGIANGDAY AS l WITH (HOLDLOCK) ON l.MaLHP = p.MaLHP
        WHERE l.NgayHoc NOT BETWEEN i.NgayBatDau AND i.NgayKetThuc
    )
        THROW 51004, N'Có buổi học nằm ngoài khoảng ngày mới của học kỳ.', 1;
END;
GO

CREATE OR ALTER TRIGGER dbo.trg_LHP_LCN_CungKhoa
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
CREATE OR ALTER TRIGGER dbo.trg_LCN_DoiKhoaKhiDaGhep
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
