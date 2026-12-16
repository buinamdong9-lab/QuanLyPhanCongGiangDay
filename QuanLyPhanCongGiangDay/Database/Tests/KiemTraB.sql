-- Kiểm tra các nhóm lớp, phân công đích danh, sức chứa và lịch chồng tiết.
SET NOCOUNT ON;
IF EXISTS(SELECT g.MaLHP FROM dbo.LHP_LCN g JOIN dbo.LOPCHUYENNGANH l ON l.MaLCN=g.MaLCN
 JOIN dbo.BOMON b ON b.MaBM=l.MaBM GROUP BY g.MaLHP
 HAVING MIN(l.KhoaHoc)<>MAX(l.KhoaHoc) OR MIN(b.MaKhoa)<>MAX(b.MaKhoa))
 PRINT N'Cảnh báo điều kiện liên khoa. Xem kiểm tra độc lập KiemTraNhomTheoKhoa.sql.';
IF EXISTS(SELECT g.MaLHP FROM dbo.LHP_LCN g JOIN dbo.LOPCHUYENNGANH l ON l.MaLCN=g.MaLCN GROUP BY g.MaLHP HAVING MIN(l.KhoaHoc)<>MAX(l.KhoaHoc)) THROW 51141,N'Lớp khác khóa',1;
IF EXISTS(SELECT 1 FROM dbo.LICHGIANGDAY g LEFT JOIN dbo.PHANCONGGIANGDAY p ON p.MaPC=g.MaPC WHERE p.MaLHP IS NULL)
 THROW 51142,N'Lịch thuộc phân công của lớp khác.',1;
IF EXISTS(SELECT 1 FROM (SELECT lg.*,pc.MaLHP FROM LICHGIANGDAY lg JOIN PHANCONGGIANGDAY pc ON lg.MaPC=pc.MaPC) l JOIN dbo.LOPHOCPHAN h ON h.MaLHP=l.MaLHP
 JOIN dbo.HOCKY k ON k.MaHK=h.MaHK WHERE l.NgayHoc NOT BETWEEN k.NgayBatDau AND k.NgayKetThuc)
 THROW 51143,N'Lịch ngoài học kỳ.',1;
SELECT g.MaLHP,SUM(l.SiSo) SiSo INTO #SiSoKT FROM dbo.LHP_LCN g JOIN dbo.LOPCHUYENNGANH l ON l.MaLCN=g.MaLCN GROUP BY g.MaLHP;
IF EXISTS(SELECT 1 FROM #SiSoKT s JOIN dbo.LOPHOCPHAN h ON h.MaLHP=s.MaLHP WHERE s.SiSo>h.SiSoToiDa)
 OR EXISTS(SELECT 1 FROM #SiSoKT s JOIN (SELECT lg.*,pc.MaLHP FROM LICHGIANGDAY lg JOIN PHANCONGGIANGDAY pc ON lg.MaPC=pc.MaPC) l ON l.MaLHP=s.MaLHP JOIN dbo.PHONGHOC r ON r.MaPhong=l.MaPhong WHERE l.TrangThai<>N'Nghỉ' AND s.SiSo>r.SucChua)
 THROW 51144,N'Vượt sức chứa.',1;
SELECT l.MaLich,l.MaLHP,l.MaPhong,l.MaPC,l.NgayHoc,t.Tiet INTO #TietKT
 FROM (SELECT lg.*,pc.MaLHP FROM LICHGIANGDAY lg JOIN PHANCONGGIANGDAY pc ON lg.MaPC=pc.MaPC) l CROSS JOIN (VALUES(1),(2),(3),(4),(5),(6),(7),(8),(9),(10),(11),(12))t(Tiet)
 WHERE l.TrangThai<>N'Nghỉ' AND t.Tiet BETWEEN l.TietBatDau AND l.TietKetThuc;
IF EXISTS(SELECT 1 FROM #TietKT GROUP BY NgayHoc,Tiet,MaPhong HAVING COUNT(*)>1)
 OR EXISTS(SELECT 1 FROM #TietKT t JOIN dbo.LHP_LCN g ON g.MaLHP=t.MaLHP GROUP BY t.NgayHoc,t.Tiet,g.MaLCN HAVING COUNT(*)>1)
 OR EXISTS(SELECT 1 FROM #TietKT t JOIN dbo.PHANCONGGIANGDAY p ON p.MaLHP=t.MaLHP
 AND (p.MaPC=t.MaPC OR (t.MaPC IS NULL AND p.TrangThai=N'Đã duyệt'))
 GROUP BY t.NgayHoc,t.Tiet,p.MaGV HAVING COUNT(*)>1)
 THROW 51145,N'Trùng lịch phòng, lớp chuyên ngành hoặc giáo viên.',1;
DROP TABLE #TietKT,#SiSoKT;
PRINT 'PASS: cohort, assignment, term, capacity, room, class, teacher';
GO
