USE PhanCongGiangDay_Final
GO
-- Bài 1
SELECT g.MaGV,g.HoTen,g.HocVi,b.TenBM from GIAOVIEN g join BOMON b on g.MaBM=b.MaBM join KHOA k on b.MaKhoa=k.MaKhoa where g.TrangThai=N'Đang giảng dạy' and k.MaKhoa='CNTT-TT' ORDER BY 1, 2;
GO
-- Bài 2
SELECT h.MaLHP,m.TenMH,m.SoTinChi,m.TongSoTiet,k.TenHK,k.NamHoc from LOPHOCPHAN h join MONHOC m on m.MaMH=h.MaMH join HOCKY k on h.MaHK=k.MaHK where h.MaHK='HK1_2627' and h.TrangThai=N'Đang mở' ORDER BY 1, 2;
GO
-- Bài 3
SELECT r.MaPhong,r.TenPhong,r.SucChua,r.Toa,h.SiSoToiDa from PHONGHOC r join LOPHOCPHAN h on r.SucChua>=h.SiSoToiDa where h.MaLHP='03EG' ORDER BY 1, 2;
GO
-- Bài 4
SELECT g.MaGV,g.HoTen,g.HocVi,m.TenMH from GIAOVIEN g join MONHOC m on m.MaBM=g.MaBM where m.MaMH='02AB' ORDER BY 1, 2;
GO
-- Bài 5
SELECT g.MaGV,g.HoTen,b.TenBM from GIAOVIEN g join BOMON b on g.MaBM=b.MaBM join KHOA k on b.MaKhoa=k.MaKhoa where b.MaBM in ('BMATTT','BMKHMT') ORDER BY 1, 2;
GO
-- Bài 6
SELECT g.MaGV,g.HoTen,g.HocVi from GIAOVIEN g join (select p.* from PHANCONGGIANGDAY p join LOPHOCPHAN h on p.MaLHP=h.MaLHP where h.MaHK='HK1_2627' and p.TrangThai=N'Đã duyệt') p on p.MaGV=g.MaGV group by g.MaGV,g.HoTen,g.HocVi having count(distinct p.VaiTro)=2 ORDER BY 1, 2;
GO
-- Bài 7
SELECT g.MaGV,g.HoTen,g.Email,b.TenBM from GIAOVIEN g join BOMON b on g.MaBM=b.MaBM join KHOA k on b.MaKhoa=k.MaKhoa where g.TrangThai=N'Đang giảng dạy' and not exists(select 1 from NGUOIDUNG n where n.MaGV=g.MaGV) ORDER BY 1, 2;
GO
-- Bài 8
SELECT c.MaLCN,c.TenLCN,c.MaBM from LOPCHUYENNGANH c where (select count(distinct h.MaMH) from LHP_LCN a join LOPHOCPHAN h on h.MaLHP=a.MaLHP where a.MaLCN=c.MaLCN and h.MaHK='HK1_2627' and h.MaMH in ('48AE'))=1 and not exists(select 1 from LHP_LCN a join LOPHOCPHAN h on h.MaLHP=a.MaLHP where a.MaLCN=c.MaLCN and h.MaHK='HK1_2627' and h.MaMH='72BN') ORDER BY 1, 2;
GO
-- Bài 9
SELECT p.MaLHP,p.MaGV,p.VaiTro,q.MaGV,q.VaiTro from PHANCONGGIANGDAY p join PHANCONGGIANGDAY q on p.MaLHP=q.MaLHP and p.MaGV<q.MaGV where p.TrangThai=N'Đã duyệt' and q.TrangThai=p.TrangThai ORDER BY 1, 2;
GO
-- Bài 10
SELECT l.NgayHoc,l.TietBatDau,l.TietKetThuc,l.MaPhong,h.MaLHP,m.TenMH from LICHGIANGDAY l join (select p.* from PHANCONGGIANGDAY p join LOPHOCPHAN h on p.MaLHP=h.MaLHP where h.MaHK='HK1_2627' and p.TrangThai=N'Đã duyệt') p on p.MaPC=l.MaPC join LOPHOCPHAN h join MONHOC m on m.MaMH=h.MaMH on h.MaLHP=p.MaLHP join PHONGHOC r on r.MaPhong=l.MaPhong join LHP_LCN a on h.MaLHP=a.MaLHP where a.MaLCN='TTNT60' and l.NgayHoc between '20260801' and '20260831' and l.TrangThai<>N'Nghỉ' ORDER BY 1, 2;
GO
-- Bài 11
SELECT c.MaLCN,c.TenLCN from LOPCHUYENNGANH c where (select count(distinct h.MaMH) from LHP_LCN a join LOPHOCPHAN h on h.MaLHP=a.MaLHP where a.MaLCN=c.MaLCN and h.MaHK='HK1_2627' and h.MaMH in ('48AE','45AK','50AC'))=3 ORDER BY 1, 2;
GO
-- Bài 12
SELECT g.MaGV,g.HoTen,g.MaBM from GIAOVIEN g join PHANCONGGIANGDAY p on p.MaGV=g.MaGV where p.TrangThai=N'Đã duyệt' group by g.MaGV,g.HoTen,g.MaBM having count(distinct p.VaiTro)=2 ORDER BY 1, 2;
GO
-- Bài 13
SELECT k.MaKhoa,k.TenKhoa,count(distinct b.MaBM),count(g.MaGV) from KHOA k left join BOMON b on b.MaKhoa=k.MaKhoa left join GIAOVIEN g on g.MaBM=b.MaBM group by k.MaKhoa,k.TenKhoa ORDER BY 1, 2;
GO
-- Bài 14
SELECT g.MaGV,g.HoTen,g.DinhMucTiet,count(distinct p.MaLHP),isnull(sum(p.SoTietPhanCong),0) from GIAOVIEN g left join (select p.* from PHANCONGGIANGDAY p join LOPHOCPHAN h on p.MaLHP=h.MaLHP where h.MaHK='HK1_2627' and p.TrangThai=N'Đã duyệt') p on p.MaGV=g.MaGV group by g.MaGV,g.HoTen,g.DinhMucTiet ORDER BY 1, 2;
GO
-- Bài 15
SELECT n.MaND,n.TenDangNhap,n.VaiTro,g.MaGV,g.HoTen from NGUOIDUNG n left join GIAOVIEN g on n.MaGV=g.MaGV where n.TrangThai=N'Hoạt động' ORDER BY 1, 2;
GO
-- Bài 16
SELECT r.MaPhong,r.TenPhong,r.SucChua,count(l.MaLich),isnull(sum(l.SoTiet),0) from PHONGHOC r left join LICHGIANGDAY l on r.MaPhong=l.MaPhong and l.TrangThai<>N'Nghỉ' group by r.MaPhong,r.TenPhong,r.SucChua ORDER BY 1, 2;
GO
-- Bài 17
SELECT l.NgayHoc,l.TietBatDau,l.TietKetThuc,l.MaPhong,h.MaLHP,m.TenMH,g.HoTen from LICHGIANGDAY l join (select p.* from PHANCONGGIANGDAY p join LOPHOCPHAN h on p.MaLHP=h.MaLHP where h.MaHK='HK1_2627' and p.TrangThai=N'Đã duyệt') p on p.MaPC=l.MaPC join LOPHOCPHAN h join MONHOC m on m.MaMH=h.MaMH on h.MaLHP=p.MaLHP join PHONGHOC r on r.MaPhong=l.MaPhong join GIAOVIEN g on g.MaGV=p.MaGV where l.TrangThai=N'Thi' ORDER BY 1, 2;
GO
-- Bài 18
SELECT r.MaPhong,r.TenPhong,r.Toa,r.SucChua from PHONGHOC r where not exists(select 1 from LICHGIANGDAY l join (select p.* from PHANCONGGIANGDAY p join LOPHOCPHAN h on p.MaLHP=h.MaLHP where h.MaHK='HK1_2627' and p.TrangThai=N'Đã duyệt') p on p.MaPC=l.MaPC where l.MaPhong=r.MaPhong and l.TrangThai=N'Thi') ORDER BY 1, 2;
GO
-- Bài 19
SELECT h.MaLHP,m.TenMH,h.SiSoToiDa,count(*),sum(c.SiSo) from LOPHOCPHAN h join MONHOC m on m.MaMH=h.MaMH join LHP_LCN a on a.MaLHP=h.MaLHP join LOPCHUYENNGANH c on c.MaLCN=a.MaLCN group by h.MaLHP,m.TenMH,h.SiSoToiDa having count(*)>=3 ORDER BY 1, 2;
GO
-- Bài 20
SELECT n.TenDangNhap,n.VaiTro,count(j.MaNK) from NGUOIDUNG n left join NHATKY_HETHONG j on j.TenDangNhap=n.TenDangNhap group by n.TenDangNhap,n.VaiTro ORDER BY 1, 2;
GO
-- Bài 21
SELECT g.MaGV,g.HoTen,g.DinhMucTiet,b.TenBM,k.TenKhoa from GIAOVIEN g join BOMON b on g.MaBM=b.MaBM join KHOA k on b.MaKhoa=k.MaKhoa where g.HocVi=N'Tiến sĩ' ORDER BY 1, 2;
GO
-- Bài 22
SELECT m.MaMH,m.TenMH,m.SoTinChi,m.SoTietTH,b.TenBM from MONHOC m join BOMON b on m.MaBM=b.MaBM join KHOA k on k.MaKhoa=b.MaKhoa where k.MaKhoa='CNTT-TT' and m.SoTietTH>0 ORDER BY 1, 2;
GO
-- Bài 23
SELECT l.NgayHoc,l.TietBatDau,l.TietKetThuc,l.MaPhong,r.SucChua,h.MaLHP,m.TenMH from LICHGIANGDAY l join (select p.* from PHANCONGGIANGDAY p join LOPHOCPHAN h on p.MaLHP=h.MaLHP where h.MaHK='HK1_2627' and p.TrangThai=N'Đã duyệt') p on p.MaPC=l.MaPC join LOPHOCPHAN h join MONHOC m on m.MaMH=h.MaMH on h.MaLHP=p.MaLHP join PHONGHOC r on r.MaPhong=l.MaPhong where r.SucChua>=120 and l.TrangThai<>N'Nghỉ' ORDER BY 1, 2;
GO
-- Bài 24
SELECT c.MaLCN,c.TenLCN,c.KhoaHoc,m.TenMH from LOPCHUYENNGANH c join MONHOC m on m.MaBM=c.MaBM where m.MaMH='02CC' ORDER BY 1, 2;
GO
-- Bài 25
SELECT c.MaLCN,c.TenLCN,k.TenKhoa from LOPCHUYENNGANH c join BOMON b on b.MaBM=c.MaBM join KHOA k on k.MaKhoa=b.MaKhoa where k.MaKhoa in ('CNTT-TT','VTDT') ORDER BY 1, 2;
GO
-- Bài 26
SELECT c.MaLCN,c.TenLCN,c.MaBM from LOPCHUYENNGANH c where (select count(distinct h.MaMH) from LHP_LCN a join LOPHOCPHAN h on h.MaLHP=a.MaLHP where a.MaLCN=c.MaLCN and h.MaHK='HK1_2627' and h.MaMH in ('03EG','04DU'))=2 ORDER BY 1, 2;
GO
-- Bài 27
SELECT m.MaMH,m.TenMH,m.SoTinChi,b.TenBM from MONHOC m join BOMON b on m.MaBM=b.MaBM join KHOA k on k.MaKhoa=b.MaKhoa where not exists(select 1 from LOPHOCPHAN h where h.MaMH=m.MaMH and h.MaHK='HK2_2627') ORDER BY 1, 2;
GO
-- Bài 28
SELECT g.MaGV,g.HoTen,g.HocVi,b.TenBM from GIAOVIEN g join BOMON b on g.MaBM=b.MaBM join KHOA k on b.MaKhoa=k.MaKhoa where g.TrangThai=N'Đang giảng dạy' and not exists(select 1 from PHANCONGGIANGDAY p join LOPHOCPHAN h on h.MaLHP=p.MaLHP where h.MaHK='HK2_2627' and p.MaGV=g.MaGV and p.TrangThai in (N'Đã duyệt',N'Chờ duyệt')) ORDER BY 1, 2;
GO
-- Bài 29
SELECT m.MaBM,m.MaMH,m.TenMH,n.MaMH,n.TenMH,m.SoTinChi from MONHOC m join MONHOC n on m.MaBM=n.MaBM and m.MaMH<n.MaMH and m.SoTinChi=n.SoTinChi ORDER BY 1, 2;
GO
-- Bài 30
SELECT l.NgayHoc,l.TietBatDau,l.TietKetThuc,l.MaPhong,h.MaLHP,m.TenMH from LICHGIANGDAY l join (select p.* from PHANCONGGIANGDAY p join LOPHOCPHAN h on p.MaLHP=h.MaLHP where h.MaHK='HK1_2627' and p.TrangThai=N'Đã duyệt') p on p.MaPC=l.MaPC join LOPHOCPHAN h join MONHOC m on m.MaMH=h.MaMH on h.MaLHP=p.MaLHP join PHONGHOC r on r.MaPhong=l.MaPhong where p.MaGV='GV001' and l.TrangThai<>N'Nghỉ' ORDER BY 1, 2;
GO
-- Bài 31
SELECT c.MaLCN,c.TenLCN,c.MaBM from LOPCHUYENNGANH c where (select count(distinct h.MaMH) from LHP_LCN a join LOPHOCPHAN h on h.MaLHP=a.MaLHP where a.MaLCN=c.MaLCN and h.MaHK='HK1_2627' and h.MaMH in ('03EG','03BJ','03BQ'))=3 ORDER BY 1, 2;
GO
-- Bài 32
SELECT Toa from PHONGHOC where LoaiPhong in (N'Lý thuyết',N'Giảng đường lớn') group by Toa having count(distinct LoaiPhong)=2 ORDER BY 1;
GO
-- Bài 33
SELECT k.MaKhoa,k.TenKhoa,count(*),sum(m.SoTinChi),sum(m.SoTietLT),sum(m.SoTietTH) from MONHOC m join BOMON b on m.MaBM=b.MaBM join KHOA k on k.MaKhoa=b.MaKhoa group by k.MaKhoa,k.TenKhoa ORDER BY 1, 2;
GO
-- Bài 34
SELECT k.TenKhoa,b.MaBM,b.TenBM,count(c.MaLCN),isnull(sum(c.SiSo),0) from KHOA k join BOMON b on k.MaKhoa=b.MaKhoa left join LOPCHUYENNGANH c on c.MaBM=b.MaBM and c.KhoaHoc='K60' group by k.TenKhoa,b.MaBM,b.TenBM ORDER BY 1, 2;
GO
-- Bài 35
SELECT k.MaHK,k.TenHK,k.NamHoc,count(h.MaLHP) from HOCKY k left join LOPHOCPHAN h on h.MaHK=k.MaHK group by k.MaHK,k.TenHK,k.NamHoc ORDER BY 1, 2;
GO
-- Bài 36
SELECT r.MaPhong,r.TenPhong,r.SucChua,l.NgayHoc,p.MaLHP from PHONGHOC r left join (LICHGIANGDAY l join (select p.* from PHANCONGGIANGDAY p join LOPHOCPHAN h on p.MaLHP=h.MaLHP where h.MaHK='HK1_2627' and p.TrangThai=N'Đã duyệt') p on p.MaPC=l.MaPC) on l.MaPhong=r.MaPhong and l.TrangThai=N'Thi' where r.Toa=N'Tòa H5' ORDER BY 1, 2;
GO
-- Bài 37
SELECT n.MaND,n.TenDangNhap,n.VaiTro,g.HoTen,b.TenBM,k.TenKhoa from GIAOVIEN g join BOMON b on g.MaBM=b.MaBM join KHOA k on b.MaKhoa=k.MaKhoa join NGUOIDUNG n on n.MaGV=g.MaGV where n.VaiTro in (N'Trưởng khoa',N'Chủ nhiệm bộ môn') ORDER BY 1, 2;
GO
-- Bài 38
SELECT g.MaGV,g.HoTen,g.HocVi,g.MaBM from GIAOVIEN g join BOMON b on g.MaBM=b.MaBM join KHOA k on b.MaKhoa=k.MaKhoa where k.MaKhoa='CNTT-TT' and not exists(select 1 from (select p.* from PHANCONGGIANGDAY p join LOPHOCPHAN h on p.MaLHP=h.MaLHP where h.MaHK='HK1_2627' and p.TrangThai=N'Đã duyệt') p join LOPHOCPHAN h on p.MaLHP=h.MaLHP where h.MaMH='03EG' and p.MaGV=g.MaGV) ORDER BY 1, 2;
GO
-- Bài 39
SELECT g.MaGV,g.HoTen,b.TenBM,g.DinhMucTiet,sum(p.SoTietPhanCong) from GIAOVIEN g join BOMON b on g.MaBM=b.MaBM join KHOA k on b.MaKhoa=k.MaKhoa join (select p.* from PHANCONGGIANGDAY p join LOPHOCPHAN h on p.MaLHP=h.MaLHP where h.MaHK='HK1_2627' and p.TrangThai=N'Đã duyệt') p on g.MaGV=p.MaGV group by g.MaGV,g.HoTen,b.TenBM,g.DinhMucTiet having sum(p.SoTietPhanCong)>=90 ORDER BY 1, 2;
GO
-- Bài 40
SELECT r.Toa,r.LoaiPhong,count(*),sum(l.SoTiet) from LICHGIANGDAY l join (select p.* from PHANCONGGIANGDAY p join LOPHOCPHAN h on p.MaLHP=h.MaLHP where h.MaHK='HK1_2627' and p.TrangThai=N'Đã duyệt') p on p.MaPC=l.MaPC join LOPHOCPHAN h join MONHOC m on m.MaMH=h.MaMH on h.MaLHP=p.MaLHP join PHONGHOC r on r.MaPhong=l.MaPhong where l.TrangThai<>N'Nghỉ' group by r.Toa,r.LoaiPhong ORDER BY 1, 2;