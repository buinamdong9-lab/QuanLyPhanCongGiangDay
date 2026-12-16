CREATE OR ALTER PROCEDURE dbo.sp_B_Doc @MaND varchar(10)
AS
BEGIN
 SET NOCOUNT ON;
 DECLARE @role nvarchar(30),@k varchar(20),@b varchar(20);
 SELECT @role=VaiTro,@k=MaKhoa,@b=MaBM FROM vB_Nguoi WHERE MaND=@MaND;
 IF @role IS NULL OR @role NOT IN('Admin',N'Trưởng khoa',N'Chủ nhiệm bộ môn') THROW 51001,N'Không có quyền.',1;
 SELECT MaBM INTO #bm FROM BOMON WHERE @role='Admin' OR (@role=N'Trưởng khoa' AND MaKhoa=@k) OR (@role=N'Chủ nhiệm bộ môn' AND MaBM=@b);
 SELECT p.MaPhieu Id,p.MaHK,p.MaBM,p.LoaiPhieu,p.TrangThai,a.SoLop,a.Tiet,a.Giao,p.HanNop,p.GhiChu,p.LyDoTraLai,p.NguoiTao,p.NguoiNop,p.NguoiDuyet,p.NguoiTrienKhai,CONVERT(varchar(18),CONVERT(binary(8),p.PhienBan),1) Ban
 FROM PHIEUPHANCONG p JOIN #bm b ON b.MaBM=p.MaBM
 OUTER APPLY(SELECT COUNT(*) SoLop,SUM(t) Tiet,SUM(s) Giao FROM
 (SELECT c.MaLHP, MAX(ISNULL(c.SoTietKhiDuyet,h.TongSoTiet)) t,SUM(IIF(c.VaiTro=N'Giảng chính',c.SoTietPhanCong,0)) s
 FROM CHITIET_PHIEUPHANCONG c JOIN vB_Lop h ON h.MaLHP=c.MaLHP WHERE c.MaPhieu=p.MaPhieu GROUP BY c.MaLHP) z)a
 WHERE @role<>'Admin' OR p.TrangThai IN(N'Đã duyệt',N'Đã triển khai') ORDER BY p.MaPhieu DESC;
 SELECT p.MaPhieu Id,c.MaLHP,h.MaMH,h.TenMH,ISNULL(c.SoTietKhiDuyet,h.TongSoTiet) Tiet,c.MaGV,g.HoTen,c.VaiTro,c.SoTietPhanCong Giao
 FROM CHITIET_PHIEUPHANCONG c JOIN PHIEUPHANCONG p ON c.MaPhieu=p.MaPhieu JOIN #bm b ON b.MaBM=p.MaBM JOIN vB_Lop h ON h.MaLHP=c.MaLHP LEFT JOIN GIAOVIEN g ON c.MaGV=g.MaGV
 WHERE @role<>'Admin' OR p.TrangThai IN(N'Đã duyệt',N'Đã triển khai') ORDER BY c.MaLHP,c.MaCT;
 SELECT h.MaHK,h.MaBM,p.MaLHP,h.TenMH,h.TongSoTiet Tiet,p.MaGV,g.HoTen,p.VaiTro,p.SoTietPhanCong Giao,p.MaPC,CONVERT(varchar(18),MAX(CONVERT(binary(8),p.PhienBan)) OVER(PARTITION BY p.MaLHP),1) Ban
 FROM PHANCONGGIANGDAY p JOIN vB_Lop h ON h.MaLHP=p.MaLHP JOIN #bm b ON b.MaBM=h.MaBM JOIN GIAOVIEN g ON g.MaGV=p.MaGV WHERE p.TrangThai=N'Đã duyệt' ORDER BY p.MaLHP,p.MaPC;
 SELECT y.MaYC Id,h.MaHK,h.MaBM,y.MaLHP,h.TenMH,y.TrangThai,y.LyDo,y.LyDoTuChoi,y.NguoiDeNghi,y.NgayDeNghi,y.NguoiDuyet,CONVERT(varchar(18),CONVERT(binary(8),y.PhienBan),1) Ban
 FROM YEUCAUDIEUCHINH y JOIN vB_Lop h ON h.MaLHP=y.MaLHP JOIN #bm b ON b.MaBM=h.MaBM ORDER BY y.MaYC DESC;
 SELECT c.MaYC Id,IIF(c.MaPCCu IS NULL,N'Đề nghị',N'Ban đầu') PhuongAn,c.MaGV,g.HoTen,c.VaiTro,c.SoTietPhanCong Giao
 FROM CHITIET_DIEUCHINH c JOIN YEUCAUDIEUCHINH y ON c.MaYC=y.MaYC JOIN vB_Lop h ON h.MaLHP=y.MaLHP JOIN #bm b ON b.MaBM=h.MaBM JOIN GIAOVIEN g ON g.MaGV=c.MaGV ORDER BY c.MaCTDC;
 SELECT h.MaHK,h.MaBM,h.MaLHP,h.MaMH,h.TenMH,h.TongSoTiet Tiet FROM vB_Lop h JOIN #bm b ON b.MaBM=h.MaBM WHERE h.TrangThai=N'Đang mở' AND NOT EXISTS(SELECT 1 FROM CHITIET_PHIEUPHANCONG c WHERE c.MaLHP=h.MaLHP) ORDER BY h.MaHK,h.MaBM,h.MaLHP;
 SELECT g.MaBM,g.MaGV,g.HoTen,g.DinhMucTiet FROM GIAOVIEN g JOIN #bm b ON b.MaBM=g.MaBM WHERE g.TrangThai=N'Đang giảng dạy';
END
