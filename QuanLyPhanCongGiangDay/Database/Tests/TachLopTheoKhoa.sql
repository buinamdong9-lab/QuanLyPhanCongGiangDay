-- Chạy bằng sqlcmd từ thư mục Database trên bản sao phục hồi. Rollback toàn bộ phép thử.
SET NOCOUNT ON;
SET XACT_ABORT ON;
BEGIN TRANSACTION;
SELECT g.MaLHP,g.MaLCN,l.KhoaHoc,h.MaMH,h.MaHK,h.TrangThai,
       MIN(l.KhoaHoc) OVER(PARTITION BY g.MaLHP) AS KhoaGiuMa
INTO #Truoc FROM dbo.LHP_LCN g JOIN dbo.LOPCHUYENNGANH l ON l.MaLCN=g.MaLCN
JOIN dbo.LOPHOCPHAN h ON h.MaLHP=g.MaLHP;
SELECT * INTO #Lich FROM dbo.LICHGIANGDAY;
SELECT * INTO #PC FROM dbo.PHANCONGGIANGDAY;
SELECT COUNT(*) + (SELECT COUNT(*) FROM (SELECT DISTINCT MaLHP,KhoaHoc FROM #Truoc WHERE KhoaHoc<>KhoaGiuMa) k) AS Tong INTO #DuKien FROM dbo.LOPHOCPHAN;
EXEC sys.sp_set_session_context N'TachCaLopCoLichSu',1;
GO
:r Maintenance/TachLopTheoKhoa.sql
:r Maintenance/TachLopTheoKhoa.sql
GO
IF (SELECT Tong FROM #DuKien)<>(SELECT COUNT(*) FROM dbo.LOPHOCPHAN) THROW 51105,N'Sai số lớp sau khi chạy lại.',1;
IF EXISTS (SELECT MaLHP FROM dbo.LHP_LCN g JOIN dbo.LOPCHUYENNGANH l ON l.MaLCN=g.MaLCN
           GROUP BY MaLHP HAVING MIN(KhoaHoc)<>MAX(KhoaHoc))
    THROW 51102,N'Còn lớp ghép khác khóa.',1;
IF (SELECT COUNT(*) FROM #Truoc)<>(SELECT COUNT(*) FROM dbo.LHP_LCN)
 OR EXISTS (SELECT CASE WHEN KhoaHoc=KhoaGiuMa THEN MaLHP ELSE MaLHP+'-'+KhoaHoc END,MaLCN,MaMH,MaHK,TrangThai FROM #Truoc
 EXCEPT SELECT g.MaLHP,g.MaLCN,h.MaMH,h.MaHK,h.TrangThai FROM dbo.LHP_LCN g JOIN dbo.LOPHOCPHAN h ON h.MaLHP=g.MaLHP)
    THROW 51103,N'Sai ánh xạ lớp chuyên ngành/môn/kỳ/trạng thái.',1;
IF EXISTS (SELECT * FROM #Lich EXCEPT SELECT * FROM dbo.LICHGIANGDAY)
 OR EXISTS (SELECT * FROM dbo.LICHGIANGDAY EXCEPT SELECT * FROM #Lich)
 OR EXISTS (SELECT * FROM #PC EXCEPT SELECT * FROM dbo.PHANCONGGIANGDAY)
 OR EXISTS (SELECT * FROM dbo.PHANCONGGIANGDAY EXCEPT SELECT * FROM #PC)
    THROW 51104,N'Lịch hoặc phân công gốc thay đổi.',1;
ROLLBACK;
EXEC sys.sp_set_session_context N'TachCaLopCoLichSu',NULL;
PRINT 'PASS';



