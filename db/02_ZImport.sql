-- Chạy sau khi chép danh mục, trước khi cài các trigger nghiệp vụ.
ALTER TABLE PHIEUPHANCONG ALTER COLUMN NguoiTao varchar(10) NULL;
ALTER TABLE PHIEUPHANCONG ADD DuLieuCu bit NOT NULL DEFAULT 0;
GO
ALTER TABLE PHIEUPHANCONG ADD CHECK (DuLieuCu=1 OR NguoiTao IS NOT NULL);
SELECT * INTO #pc FROM PhanCongGiangDay.dbo.PHANCONGGIANGDAY;
ALTER TABLE #pc ALTER COLUMN MaLHP varchar(15) COLLATE DATABASE_DEFAULT NOT NULL;
INSERT PHIEUPHANCONG(MaHK,MaBM,LoaiPhieu,DuLieuCu,GhiChu,NgayTao)
SELECT h.MaHK,m.MaBM,N'Chính',1,N'Lịch sử nhập theo lớp từ phân công gốc. Giữ quy tắc tiết cũ.',MIN(p.NgayPhanCong)
FROM #pc p JOIN LOPHOCPHAN h ON h.MaLHP=p.MaLHP JOIN MONHOC m ON m.MaMH=h.MaMH GROUP BY h.MaHK,m.MaBM;
INSERT CHITIET_PHIEUPHANCONG(MaPhieu,MaLHP,MaGV,VaiTro,SoTietPhanCong,SoTietKhiDuyet,GhiChu)
SELECT f.MaPhieu,h.MaLHP,p.MaGV,p.VaiTro,p.SoTietPhanCong,m.TongSoTiet,concat('PC ',p.MaPC)
FROM #pc p JOIN LOPHOCPHAN h ON h.MaLHP=p.MaLHP JOIN MONHOC m ON m.MaMH=h.MaMH JOIN PHIEUPHANCONG f ON f.MaBM=m.MaBM AND f.MaHK=h.MaHK;
UPDATE PHIEUPHANCONG SET TrangThai=N'Đã triển khai' WHERE DuLieuCu=1;
SET IDENTITY_INSERT PHANCONGGIANGDAY ON;
INSERT PHANCONGGIANGDAY(MaPC,VaiTro,SoTietPhanCong,NgayPhanCong,TrangThai,MaGV,MaLHP,NguoiDeXuat,NguoiDuyet,NgayDuyet,LyDoTuChoi,MaCT)
SELECT p.MaPC,p.VaiTro,p.SoTietPhanCong,p.NgayPhanCong,p.TrangThai,p.MaGV,p.MaLHP,p.NguoiDeXuat,p.NguoiDuyet,p.NgayDuyet,p.LyDoTuChoi,c.MaCT
FROM #pc p JOIN CHITIET_PHIEUPHANCONG c ON c.MaLHP=p.MaLHP AND c.MaGV=p.MaGV COLLATE DATABASE_DEFAULT;
SET IDENTITY_INSERT PHANCONGGIANGDAY OFF;
SET IDENTITY_INSERT LICHGIANGDAY ON;
INSERT LICHGIANGDAY(MaLich,NgayHoc,TietBatDau,TietKetThuc,TrangThai,MaPhong,MaPC)
SELECT MaLich,NgayHoc,TietBatDau,TietKetThuc,TrangThai,MaPhong,MaPC FROM PhanCongGiangDay.dbo.LICHGIANGDAY;
SET IDENTITY_INSERT LICHGIANGDAY OFF;
SET IDENTITY_INSERT NHATKY_HETHONG ON;
INSERT NHATKY_HETHONG(MaNK,ThoiGian,MaND,TenDangNhap,HanhDong,DoiTuong,MaDoiTuong,ChiTiet)
SELECT MaNK,ThoiGian,MaND,TenDangNhap,HanhDong,DoiTuong,MaDoiTuong,ChiTiet FROM PhanCongGiangDay.dbo.NHATKY_HETHONG;
SET IDENTITY_INSERT NHATKY_HETHONG OFF;
-- Bản lưu phiếu theo môn ở schema riêng, không suy diễn liên kết khi chưa có mã lớp
EXEC('CREATE SCHEMA archive');
SELECT * INTO archive.Phieu FROM PhanCongGiangDay.dbo.PHIEUPHANCONG;
SELECT * INTO archive.ChiTiet FROM PhanCongGiangDay.dbo.CHITIET_PHIEUPHANCONG;
INSERT LOPHOCPHAN SELECT 'B_'+MaLHP,CONCAT(TenLop,N' • HK2'),SiSoToiDa,TrangThai,MaMH,'HK2_2627' FROM LOPHOCPHAN WHERE MaHK='HK1_2627';
INSERT LHP_LCN SELECT 'B_'+g.MaLHP,g.MaLCN FROM LHP_LCN g JOIN LOPHOCPHAN h ON h.MaLHP=g.MaLHP WHERE h.MaHK='HK1_2627';
