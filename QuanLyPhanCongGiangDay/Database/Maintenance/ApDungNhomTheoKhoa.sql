-- Từ thư mục Database: chạy LapNhomTheoKhoa.py với đích Maintenance/KeHoachNhom.local.sql trước khi dùng sqlcmd.
SET NOCOUNT ON;
SET XACT_ABORT ON;
SET QUOTED_IDENTIFIER ON;
SET TRANSACTION ISOLATION LEVEL SERIALIZABLE;
BEGIN TRAN;
CREATE TABLE #Moi(dest varchar(15) COLLATE DATABASE_DEFAULT PRIMARY KEY,src varchar(15) COLLATE DATABASE_DEFAULT,k varchar(10) COLLATE DATABASE_DEFAULT,faculty varchar(10) COLLATE DATABASE_DEFAULT);
CREATE TABLE #Chuyen(src varchar(15) COLLATE DATABASE_DEFAULT,lcn varchar(15) COLLATE DATABASE_DEFAULT,dest varchar(15) COLLATE DATABASE_DEFAULT,PRIMARY KEY(src,lcn));
CREATE TABLE #GV(dest varchar(15) COLLATE DATABASE_DEFAULT,pid int,gv varchar(10) COLLATE DATABASE_DEFAULT, PRIMARY KEY(dest,pid));
CREATE TABLE #Buoi(dest varchar(15) COLLATE DATABASE_DEFAULT,lid int,r varchar(10) COLLATE DATABASE_DEFAULT,d date,a int,b int,PRIMARY KEY(dest,lid));
CREATE TABLE #Phong(id varchar(10) COLLATE DATABASE_DEFAULT PRIMARY KEY,src varchar(10) COLLATE DATABASE_DEFAULT,n int);
CREATE TABLE #NhanSu(id varchar(10) COLLATE DATABASE_DEFAULT PRIMARY KEY,src varchar(10) COLLATE DATABASE_DEFAULT);
:r Maintenance/KeHoachNhom.local.sql
SELECT * INTO #Goc FROM dbo.LHP_LCN WITH(TABLOCKX,HOLDLOCK);
SELECT * INTO #LichGoc FROM dbo.LICHGIANGDAY WITH(TABLOCKX,HOLDLOCK);
SELECT * INTO #PCGoc FROM dbo.PHANCONGGIANGDAY WITH(TABLOCKX,HOLDLOCK);
INSERT dbo.GIAOVIEN(MaGV,HoTen,NgaySinh,Email,TrangThai,DinhMucTiet,MaBM)
 SELECT n.id,N'Giảng viên mẫu '+n.id,'19800101',n.id+'@example.invalid',N'Đang giảng dạy',g.DinhMucTiet,g.MaBM
 FROM #NhanSu n JOIN dbo.GIAOVIEN g ON g.MaGV=n.src;
INSERT dbo.PHONGHOC(MaPhong,TenPhong,SucChua,LoaiPhong)
 SELECT n.id,N'Phòng mẫu '+n.id,n.n,r.LoaiPhong FROM #Phong n JOIN dbo.PHONGHOC r ON r.MaPhong=n.src;
INSERT dbo.LOPHOCPHAN(MaLHP,TenLop,SiSoToiDa,TrangThai,MaMH,MaHK)
 SELECT m.dest,LEFT(h.TenLop,60)+N' / '+m.k+N' '+m.faculty+N' ('+m.src+N')',h.SiSoToiDa,h.TrangThai,h.MaMH,h.MaHK
 FROM #Moi m JOIN dbo.LOPHOCPHAN h ON h.MaLHP=m.src;
-- Gỡ toàn bộ liên kết cần chuyển trước khi ghép lại, cùng một giao dịch.
DELETE g FROM dbo.LHP_LCN g JOIN #Chuyen c ON c.src=g.MaLHP AND c.lcn=g.MaLCN;
INSERT dbo.LHP_LCN(MaLHP,MaLCN) SELECT dest,lcn FROM #Chuyen;
INSERT dbo.PHANCONGGIANGDAY(MaLHP,MaGV,VaiTro,SoTietPhanCong,NgayPhanCong,TrangThai)
 SELECT n.dest,n.gv,p.VaiTro,p.SoTietPhanCong,p.NgayPhanCong,p.TrangThai
 FROM #GV n JOIN #PCGoc p ON p.MaPC=n.pid;
INSERT dbo.LICHGIANGDAY(MaLHP,NgayHoc,TietBatDau,TietKetThuc,MaPhong,TrangThai,MaPC)
 SELECT n.dest,n.d,n.a,n.b,n.r,l.TrangThai,p.MaPC FROM #Buoi n JOIN #LichGoc l ON l.MaLich=n.lid
 LEFT JOIN #GV g ON g.dest=n.dest AND g.pid=l.MaPC
 LEFT JOIN dbo.PHANCONGGIANGDAY p ON p.MaLHP=n.dest AND p.MaGV=g.gv;
IF EXISTS(SELECT * FROM #PCGoc EXCEPT SELECT * FROM dbo.PHANCONGGIANGDAY)
 OR EXISTS(SELECT * FROM #LichGoc EXCEPT SELECT * FROM dbo.LICHGIANGDAY)
 THROW 51146,N'Lịch hoặc phân công gốc đã thay đổi.',1;
IF EXISTS(SELECT COALESCE(c.dest,g.MaLHP),g.MaLCN FROM #Goc g LEFT JOIN #Chuyen c ON c.src=g.MaLHP AND c.lcn=g.MaLCN
 EXCEPT SELECT MaLHP,MaLCN FROM dbo.LHP_LCN)
 OR (SELECT COUNT(*) FROM #Goc)<>(SELECT COUNT(*) FROM dbo.LHP_LCN)
 THROW 51147,N'Mất hoặc thừa lớp chuyên ngành.',1;
IF EXISTS(SELECT 1 FROM #Chuyen c JOIN dbo.LOPHOCPHAN a ON a.MaLHP=c.src JOIN dbo.LOPHOCPHAN b ON b.MaLHP=c.dest
 WHERE a.MaMH<>b.MaMH OR a.MaHK<>b.MaHK OR a.TrangThai<>b.TrangThai)
 THROW 51148,N'Sai môn, kỳ hoặc trạng thái.',1;
-- Mỗi nhóm chuyển giữ nguyên tổng buổi và số tiết theo trạng thái, kể cả nhóm được ghép lại.
SELECT MaLHP,TrangThai,COUNT(*) SoBuoi,SUM(SoTiet) SoTiet INTO #TaiLich FROM dbo.LICHGIANGDAY GROUP BY MaLHP,TrangThai;
SELECT MaLHP,TrangThai,VaiTro,COUNT(*) SoGV,SUM(SoTietPhanCong) SoTiet INTO #TaiGV FROM dbo.PHANCONGGIANGDAY GROUP BY MaLHP,TrangThai,VaiTro;
IF EXISTS(SELECT 1 FROM #Chuyen c WHERE EXISTS
 (SELECT TrangThai,SoBuoi,SoTiet FROM #TaiLich WHERE MaLHP=c.src EXCEPT SELECT TrangThai,SoBuoi,SoTiet FROM #TaiLich WHERE MaLHP=c.dest)
 OR EXISTS (SELECT TrangThai,VaiTro,SoGV,SoTiet FROM #TaiGV WHERE MaLHP=c.src EXCEPT SELECT TrangThai,VaiTro,SoGV,SoTiet FROM #TaiGV WHERE MaLHP=c.dest))
 THROW 51149,N'Thiếu buổi hoặc thiếu phân công sau khi ghép.',1;
GO
:r Tests/KiemTraNhomTheoKhoa.sql
:r Maintenance/BaoVeNhomTheoKhoa.sql
COMMIT;
GO
