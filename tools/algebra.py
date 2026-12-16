G='GIAOVIEN g join BOMON b on g.MaBM=b.MaBM join KHOA k on b.MaKhoa=k.MaKhoa'
M='MONHOC m join BOMON b on m.MaBM=b.MaBM join KHOA k on k.MaKhoa=b.MaKhoa'
H='LOPHOCPHAN h join MONHOC m on m.MaMH=h.MaMH'
P="(select p.* from PHANCONGGIANGDAY p join LOPHOCPHAN h on p.MaLHP=h.MaLHP where h.MaHK='HK1_2627' and p.TrangThai=N'Đã duyệt')"
T=f"LICHGIANGDAY l join {P} p on p.MaPC=l.MaPC join {H} on h.MaLHP=p.MaLHP join PHONGHOC r on r.MaPhong=l.MaPhong"
F='l.NgayHoc,l.TietBatDau,l.TietKetThuc,l.MaPhong'
def day(mon,k='c.MaBM'):
 return f"c.MaLCN,c.TenLCN{','+k if k else ''} from LOPCHUYENNGANH c where (select count(distinct h.MaMH) from LHP_LCN a join LOPHOCPHAN h on h.MaLHP=a.MaLHP where a.MaLCN=c.MaLCN and h.MaHK='HK1_2627' and h.MaMH in ('"+mon.replace(' ',"','")+"'))="+str(len(mon.split()))
L=[
f"g.MaGV,g.HoTen,g.HocVi,b.TenBM from {G} where g.TrangThai=N'Đang giảng dạy' and k.MaKhoa='CNTT-TT'",
f"h.MaLHP,m.TenMH,m.SoTinChi,m.TongSoTiet,k.TenHK,k.NamHoc from {H} join HOCKY k on h.MaHK=k.MaHK where h.MaHK='HK1_2627' and h.TrangThai=N'Đang mở'",
"r.MaPhong,r.TenPhong,r.SucChua,r.Toa,h.SiSoToiDa from PHONGHOC r join LOPHOCPHAN h on r.SucChua>=h.SiSoToiDa where h.MaLHP='03EG'",
"g.MaGV,g.HoTen,g.HocVi,m.TenMH from GIAOVIEN g join MONHOC m on m.MaBM=g.MaBM where m.MaMH='02AB'",
f"g.MaGV,g.HoTen,b.TenBM from {G} where b.MaBM in ('BMATTT','BMKHMT')",
f"g.MaGV,g.HoTen,g.HocVi from GIAOVIEN g join {P} p on p.MaGV=g.MaGV group by g.MaGV,g.HoTen,g.HocVi having count(distinct p.VaiTro)=2",
f"g.MaGV,g.HoTen,g.Email,b.TenBM from {G} where g.TrangThai=N'Đang giảng dạy' and not exists(select 1 from NGUOIDUNG n where n.MaGV=g.MaGV)",
day("48AE")+" and not exists(select 1 from LHP_LCN a join LOPHOCPHAN h on h.MaLHP=a.MaLHP where a.MaLCN=c.MaLCN and h.MaHK='HK1_2627' and h.MaMH='72BN')",
"p.MaLHP,p.MaGV,p.VaiTro,q.MaGV,q.VaiTro from PHANCONGGIANGDAY p join PHANCONGGIANGDAY q on p.MaLHP=q.MaLHP and p.MaGV<q.MaGV where p.TrangThai=N'Đã duyệt' and q.TrangThai=p.TrangThai",
f"{F},h.MaLHP,m.TenMH from {T} join LHP_LCN a on h.MaLHP=a.MaLHP where a.MaLCN='TTNT60' and l.NgayHoc between '20260801' and '20260831' and l.TrangThai<>N'Nghỉ'",
day('48AE 45AK 50AC',''),
"g.MaGV,g.HoTen,g.MaBM from GIAOVIEN g join PHANCONGGIANGDAY p on p.MaGV=g.MaGV where p.TrangThai=N'Đã duyệt' group by g.MaGV,g.HoTen,g.MaBM having count(distinct p.VaiTro)=2",
"k.MaKhoa,k.TenKhoa,count(distinct b.MaBM),count(g.MaGV) from KHOA k left join BOMON b on b.MaKhoa=k.MaKhoa left join GIAOVIEN g on g.MaBM=b.MaBM group by k.MaKhoa,k.TenKhoa",
f"g.MaGV,g.HoTen,g.DinhMucTiet,count(distinct p.MaLHP),isnull(sum(p.SoTietPhanCong),0) from GIAOVIEN g left join {P} p on p.MaGV=g.MaGV group by g.MaGV,g.HoTen,g.DinhMucTiet",
"n.MaND,n.TenDangNhap,n.VaiTro,g.MaGV,g.HoTen from NGUOIDUNG n left join GIAOVIEN g on n.MaGV=g.MaGV where n.TrangThai=N'Hoạt động'",
"r.MaPhong,r.TenPhong,r.SucChua,count(l.MaLich),isnull(sum(l.SoTiet),0) from PHONGHOC r left join LICHGIANGDAY l on r.MaPhong=l.MaPhong and l.TrangThai<>N'Nghỉ' group by r.MaPhong,r.TenPhong,r.SucChua",
f"{F},h.MaLHP,m.TenMH,g.HoTen from {T} join GIAOVIEN g on g.MaGV=p.MaGV where l.TrangThai=N'Thi'",
f"r.MaPhong,r.TenPhong,r.Toa,r.SucChua from PHONGHOC r where not exists(select 1 from LICHGIANGDAY l join {P} p on p.MaPC=l.MaPC where l.MaPhong=r.MaPhong and l.TrangThai=N'Thi')",
f"h.MaLHP,m.TenMH,h.SiSoToiDa,count(*),sum(c.SiSo) from {H} join LHP_LCN a on a.MaLHP=h.MaLHP join LOPCHUYENNGANH c on c.MaLCN=a.MaLCN group by h.MaLHP,m.TenMH,h.SiSoToiDa having count(*)>=3",
"n.TenDangNhap,n.VaiTro,count(j.MaNK) from NGUOIDUNG n left join NHATKY_HETHONG j on j.TenDangNhap=n.TenDangNhap group by n.TenDangNhap,n.VaiTro",
f"g.MaGV,g.HoTen,g.DinhMucTiet,b.TenBM,k.TenKhoa from {G} where g.HocVi=N'Tiến sĩ'",
f"m.MaMH,m.TenMH,m.SoTinChi,m.SoTietTH,b.TenBM from {M} where k.MaKhoa='CNTT-TT' and m.SoTietTH>0",
f"{F},r.SucChua,h.MaLHP,m.TenMH from {T} where r.SucChua>=120 and l.TrangThai<>N'Nghỉ'",
"c.MaLCN,c.TenLCN,c.KhoaHoc,m.TenMH from LOPCHUYENNGANH c join MONHOC m on m.MaBM=c.MaBM where m.MaMH='02CC'",
"c.MaLCN,c.TenLCN,k.TenKhoa from LOPCHUYENNGANH c join BOMON b on b.MaBM=c.MaBM join KHOA k on k.MaKhoa=b.MaKhoa where k.MaKhoa in ('CNTT-TT','VTDT')",
day('03EG 04DU'),
f"m.MaMH,m.TenMH,m.SoTinChi,b.TenBM from {M} where not exists(select 1 from LOPHOCPHAN h where h.MaMH=m.MaMH and h.MaHK='HK2_2627')",
f"g.MaGV,g.HoTen,g.HocVi,b.TenBM from {G} where g.TrangThai=N'Đang giảng dạy' and not exists(select 1 from PHANCONGGIANGDAY p join LOPHOCPHAN h on h.MaLHP=p.MaLHP where h.MaHK='HK2_2627' and p.MaGV=g.MaGV and p.TrangThai in (N'Đã duyệt',N'Chờ duyệt'))",
"m.MaBM,m.MaMH,m.TenMH,n.MaMH,n.TenMH,m.SoTinChi from MONHOC m join MONHOC n on m.MaBM=n.MaBM and m.MaMH<n.MaMH and m.SoTinChi=n.SoTinChi",
f"{F},h.MaLHP,m.TenMH from {T} where p.MaGV='GV001' and l.TrangThai<>N'Nghỉ'",
day('03EG 03BJ 03BQ'),
"Toa from PHONGHOC where LoaiPhong in (N'Lý thuyết',N'Giảng đường lớn') group by Toa having count(distinct LoaiPhong)=2",
f"k.MaKhoa,k.TenKhoa,count(*),sum(m.SoTinChi),sum(m.SoTietLT),sum(m.SoTietTH) from {M} group by k.MaKhoa,k.TenKhoa",
"k.TenKhoa,b.MaBM,b.TenBM,count(c.MaLCN),isnull(sum(c.SiSo),0) from KHOA k join BOMON b on k.MaKhoa=b.MaKhoa left join LOPCHUYENNGANH c on c.MaBM=b.MaBM and c.KhoaHoc='K60' group by k.TenKhoa,b.MaBM,b.TenBM",
"k.MaHK,k.TenHK,k.NamHoc,count(h.MaLHP) from HOCKY k left join LOPHOCPHAN h on h.MaHK=k.MaHK group by k.MaHK,k.TenHK,k.NamHoc",
f"r.MaPhong,r.TenPhong,r.SucChua,l.NgayHoc,p.MaLHP from PHONGHOC r left join (LICHGIANGDAY l join {P} p on p.MaPC=l.MaPC) on l.MaPhong=r.MaPhong and l.TrangThai=N'Thi' where r.Toa=N'Tòa H5'",
f"n.MaND,n.TenDangNhap,n.VaiTro,g.HoTen,b.TenBM,k.TenKhoa from {G} join NGUOIDUNG n on n.MaGV=g.MaGV where n.VaiTro in (N'Trưởng khoa',N'Chủ nhiệm bộ môn')",
f"g.MaGV,g.HoTen,g.HocVi,g.MaBM from {G} where k.MaKhoa='CNTT-TT' and not exists(select 1 from {P} p join LOPHOCPHAN h on p.MaLHP=h.MaLHP where h.MaMH='03EG' and p.MaGV=g.MaGV)",
f"g.MaGV,g.HoTen,b.TenBM,g.DinhMucTiet,sum(p.SoTietPhanCong) from {G} join {P} p on g.MaGV=p.MaGV group by g.MaGV,g.HoTen,b.TenBM,g.DinhMucTiet having sum(p.SoTietPhanCong)>=90",
f"r.Toa,r.LoaiPhong,count(*),sum(l.SoTiet) from {T} where l.TrangThai<>N'Nghỉ' group by r.Toa,r.LoaiPhong"]
queries=['SELECT '+x+' ORDER BY 1, 2;' if i!=32 else 'SELECT '+x+' ORDER BY 1;' for i,x in enumerate(L,1)]
