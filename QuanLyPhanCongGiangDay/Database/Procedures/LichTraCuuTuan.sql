SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
GO
CREATE OR ALTER PROCEDURE dbo.sp_Lich_TraCuuTuan
    @MaND varchar(10), @VaiTro nvarchar(30), @Dau date, @Cuoi date
AS
BEGIN
    SET NOCOUNT ON;
    SELECT l.NgayHoc AS [Ngày học], l.TietBatDau AS [Từ tiết], l.TietKetThuc AS [Đến tiết],
           hp.TenLop AS [Lớp học phần], mh.TenMH AS [Môn học], p.TenPhong AS [Phòng],
           l.TrangThai AS [Trạng thái]
    FROM dbo.LICHGIANGDAY AS l
    JOIN dbo.LOPHOCPHAN AS hp ON hp.MaLHP = l.MaLHP
    JOIN dbo.MONHOC AS mh ON mh.MaMH = hp.MaMH
    JOIN dbo.BOMON AS bm ON bm.MaBM = mh.MaBM
    JOIN dbo.PHONGHOC AS p ON p.MaPhong = l.MaPhong
    JOIN dbo.NGUOIDUNG AS nd ON nd.MaND = @MaND AND nd.TrangThai = N'Hoạt động' AND nd.VaiTro = @VaiTro
    LEFT JOIN dbo.PHANCONGGIANGDAY AS pcB ON pcB.MaPC = l.MaPC
    WHERE l.NgayHoc BETWEEN @Dau AND @Cuoi
      AND (nd.VaiTro = N'Admin'
           OR (nd.VaiTro = N'Giảng viên' AND (
               (l.MaPC IS NOT NULL AND pcB.MaGV = nd.MaGV)
               OR (l.MaPC IS NULL AND EXISTS (
                   SELECT 1 FROM dbo.PHANCONGGIANGDAY pc WHERE pc.MaLHP = l.MaLHP
                   AND pc.MaGV = nd.MaGV AND pc.TrangThai = N'Đã duyệt'))))
           OR (nd.VaiTro = N'Trưởng khoa' AND EXISTS (
               SELECT 1 FROM dbo.GIAOVIEN gv JOIN dbo.BOMON bm2 ON bm2.MaBM = gv.MaBM
               WHERE gv.MaGV = nd.MaGV AND bm2.MaKhoa = bm.MaKhoa)))
    ORDER BY l.NgayHoc, l.TietBatDau, l.MaLich;
END;
GO
