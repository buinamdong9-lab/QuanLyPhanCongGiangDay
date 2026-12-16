CREATE OR ALTER VIEW dbo.vB_Lop AS
SELECT h.MaLHP,h.MaHK,h.MaMH,h.TrangThai,m.TenMH,m.MaBM,m.TongSoTiet,b.MaKhoa
FROM LOPHOCPHAN h JOIN MONHOC m ON h.MaMH=m.MaMH JOIN BOMON b ON b.MaBM=m.MaBM;
GO
CREATE OR ALTER VIEW dbo.vB_Nguoi AS
SELECT n.MaND,n.TenDangNhap,n.VaiTro,g.MaBM,b.MaKhoa FROM NGUOIDUNG n
LEFT JOIN GIAOVIEN g ON g.MaGV=n.MaGV LEFT JOIN BOMON b ON b.MaBM=g.MaBM WHERE n.TrangThai=N'Hoạt động';
GO
CREATE OR ALTER PROCEDURE dbo.sp_B_Ghi
 @MaND varchar(10), @Lenh varchar(20), @Id int=0, @Ban varchar(18)=NULL,
 @HK varchar(10)=NULL,@BM varchar(20)=NULL,@Lop varchar(15)=NULL,
 @LyDo nvarchar(300)=NULL,@Han date=NULL,@Json nvarchar(max)=N'[]'
AS
BEGIN
 SET NOCOUNT ON; SET XACT_ABORT ON;
 BEGIN TRAN;
 DECLARE @lock int;
 EXEC @lock=sys.sp_getapplock @Resource='PhanCong_B',@LockMode='Exclusive',@LockOwner='Transaction',@LockTimeout=5000;
 IF @lock<0 THROW 51002,N'Hệ thống đang cập nhật. Hãy thử lại.',1;
 DECLARE @role nvarchar(30),@khoa varchar(20),@donvi varchar(20),@tt nvarchar(30),@user varchar(10),@ver varchar(18),@rev int,@nv nvarchar(50);
 SELECT @role=VaiTro,@khoa=MaKhoa,@donvi=MaBM FROM vB_Nguoi WITH(HOLDLOCK) WHERE MaND=@MaND;
 IF @role IS NULL OR NOT (
 (@role=N'Trưởng khoa' AND @Lenh IN('Tao','ThemLop','Sua','Xoa','Tra','Duyet','ChapNhan','TuChoi')) OR
 (@role=N'Chủ nhiệm bộ môn' AND @Lenh IN('Luu','Nop','ThuHoi','DeNghi')) OR (@role='Admin' AND @Lenh='TrienKhai'))
 THROW 51001,N'Không có quyền thực hiện.',1;
 SET @LyDo=NULLIF(TRIM(@LyDo),N'');
 IF @Lenh IN('Tra','DeNghi','TuChoi') AND @LyDo IS NULL THROW 51002,N'Cần nhập lý do.',1;
 IF @Lenh IN('ChapNhan','TuChoi')
 BEGIN
  SELECT @Lop=y.MaLHP,@user=y.NguoiDeNghi,@ver=CONVERT(varchar(18),CONVERT(binary(8),y.PhienBan),1),@rev=y.PhienBanGoc
  FROM YEUCAUDIEUCHINH y WITH(UPDLOCK) JOIN vB_Lop h ON h.MaLHP=y.MaLHP
  WHERE y.MaYC=@Id AND y.TrangThai=N'Chờ duyệt' AND h.MaKhoa=@khoa;
 END
 ELSE IF @Lenh='DeNghi'
 BEGIN
  IF NOT EXISTS(SELECT 1 FROM vB_Lop WHERE MaLHP=@Lop AND MaBM=@donvi) THROW 51001,N'Lớp ngoài bộ môn.',1;
  SELECT @ver=CONVERT(varchar(18),MAX(CONVERT(binary(8),PhienBan)),1),@rev=MAX(MaPC) FROM PHANCONGGIANGDAY WHERE MaLHP=@Lop AND TrangThai=N'Đã duyệt';
 END
 ELSE IF @Lenh<>'Tao'
 BEGIN
  SELECT @BM=p.MaBM,@HK=p.MaHK,@tt=p.TrangThai,@ver=CONVERT(varchar(18),CONVERT(binary(8),p.PhienBan),1)
  FROM PHIEUPHANCONG p WITH(UPDLOCK) JOIN BOMON b ON b.MaBM=p.MaBM WHERE p.MaPhieu=@Id
    AND (@role='Admin' OR (@role=N'Trưởng khoa' AND b.MaKhoa=@khoa) OR (@role=N'Chủ nhiệm bộ môn' AND p.MaBM=@donvi));
 END
 IF @Lenh<>'Tao' AND (@ver IS NULL OR @Ban IS NULL OR @ver<>@Ban) THROW 51003,N'Dữ liệu đã thay đổi hoặc ngoài phạm vi. Hãy tải lại.',1;
 DECLARE @x TABLE(l varchar(15) NOT NULL,g varchar(10),v nvarchar(20),s int);
 INSERT @x SELECT l,NULLIF(g,''),NULLIF(v,N''),s FROM OPENJSON(@Json) WITH(l varchar(15),g varchar(10),v nvarchar(20),s int);
 IF @Lenh='Sua'
 BEGIN
  IF @tt NOT IN(N'Chờ phân công',N'Đang phân công',N'Cần chỉnh sửa')
   THROW 51004,N'Phiếu đã khóa. Không thể sửa.',1;
  IF NOT EXISTS(SELECT 1 FROM @x) OR EXISTS(SELECT l FROM @x GROUP BY l HAVING COUNT(*)>1)
   THROW 51004,N'Chọn ít nhất một lớp và không lặp mã lớp.',1;
  IF EXISTS(SELECT 1 FROM @x x WHERE x.g IS NOT NULL OR x.v IS NOT NULL OR x.s IS NOT NULL OR NOT EXISTS(
     SELECT 1 FROM vB_Lop h WITH(HOLDLOCK) WHERE h.MaLHP=x.l AND h.MaHK=@HK AND h.MaBM=@BM
     AND (h.TrangThai=N'Đang mở' OR EXISTS(SELECT 1 FROM CHITIET_PHIEUPHANCONG WHERE MaPhieu=@Id AND MaLHP=x.l))))
   OR EXISTS(SELECT 1 FROM @x x JOIN CHITIET_PHIEUPHANCONG c WITH(UPDLOCK,HOLDLOCK) ON c.MaLHP=x.l WHERE c.MaPhieu<>@Id)
   THROW 51004,N'Chỉ chọn lớp đang mở đúng học kỳ, bộ môn và chưa giao trên phiếu khác.',1;
  IF EXISTS(SELECT 1 FROM CHITIET_PHIEUPHANCONG c WHERE c.MaPhieu=@Id AND c.MaGV IS NOT NULL
      AND NOT EXISTS(SELECT 1 FROM @x x WHERE x.l=c.MaLHP))
   THROW 51004,N'Không thể bỏ lớp đã có giáo viên.',1;
  DECLARE @bo int,@them int;
  DELETE c FROM CHITIET_PHIEUPHANCONG c WHERE c.MaPhieu=@Id AND c.MaGV IS NULL
    AND NOT EXISTS(SELECT 1 FROM @x x WHERE x.l=c.MaLHP);
  SET @bo=@@ROWCOUNT;
  INSERT CHITIET_PHIEUPHANCONG(MaPhieu,MaLHP)
    SELECT @Id,l FROM @x x WHERE NOT EXISTS(SELECT 1 FROM CHITIET_PHIEUPHANCONG c WHERE c.MaLHP=x.l);
  SET @them=@@ROWCOUNT;
  UPDATE PHIEUPHANCONG SET HanNop=@Han,GhiChu=@LyDo WHERE MaPhieu=@Id;
  SET @LyDo=CONCAT(N'Thêm ',@them,N' lớp, bỏ ',@bo,N' lớp. Hạn nộp ',ISNULL(CONVERT(varchar(10),@Han,103),N'—'),N'. ',@LyDo);
 END
 IF @Lenh='Xoa'
 BEGIN
  IF @tt<>N'Chờ phân công' OR EXISTS(SELECT 1 FROM CHITIET_PHIEUPHANCONG WITH(UPDLOCK,HOLDLOCK) WHERE MaPhieu=@Id AND MaGV IS NOT NULL)
   THROW 51004,N'Chỉ được xóa phiếu chờ phân công chưa giao giáo viên.',1;
  SET @LyDo=CONCAT(@HK,N' / ',@BM,N' • ',(SELECT COUNT(*) FROM CHITIET_PHIEUPHANCONG WHERE MaPhieu=@Id),N' lớp');
  DELETE FROM CHITIET_PHIEUPHANCONG WHERE MaPhieu=@Id;
  DELETE FROM PHIEUPHANCONG WHERE MaPhieu=@Id;
 END
 IF @Lenh='ThuHoi'
 BEGIN
  IF @tt<>N'Chờ duyệt' THROW 51004,N'Chỉ thu hồi được phiếu đang chờ khoa duyệt.',1;
  UPDATE PHIEUPHANCONG SET TrangThai=N'Đang phân công',NguoiNop=NULL,NgayNop=NULL WHERE MaPhieu=@Id;
  SET @LyDo=N'Bộ môn thu hồi phiếu trước khi khoa duyệt. Giữ nguyên các dòng phân công.';
 END
 IF @Lenh IN('Tao','ThemLop')
 BEGIN
  IF NOT EXISTS(SELECT 1 FROM BOMON WHERE MaBM=@BM AND MaKhoa=@khoa) THROW 51001,N'Bộ môn ngoài khoa.',1;
  IF NOT EXISTS(SELECT 1 FROM @x) OR EXISTS(SELECT 1 FROM @x x WHERE NOT EXISTS(
    SELECT 1 FROM vB_Lop h WITH(HOLDLOCK) WHERE h.MaLHP=x.l AND h.MaHK=@HK AND h.MaBM=@BM AND h.TrangThai=N'Đang mở')
    OR EXISTS(SELECT 1 FROM CHITIET_PHIEUPHANCONG c WHERE c.MaLHP=x.l))
    THROW 51004,N'Chọn lớp đang mở đúng bộ môn, học kỳ và chưa có trên phiếu.',1;
  IF @Lenh='Tao'
  BEGIN
   IF EXISTS(SELECT 1 FROM PHIEUPHANCONG WHERE MaBM=@BM AND MaHK=@HK AND TrangThai<>N'Đã triển khai')
    THROW 51004,N'Hãy bổ sung vào phiếu chưa triển khai.',1;
   INSERT PHIEUPHANCONG(MaHK,MaBM,LoaiPhieu,HanNop,GhiChu,NguoiTao)
   SELECT @HK,@BM,CASE WHEN EXISTS(SELECT 1 FROM PHIEUPHANCONG WHERE MaBM=@BM AND MaHK=@HK) THEN N'Bổ sung' ELSE N'Chính' END,@Han,@LyDo,@MaND;
   SET @Id=SCOPE_IDENTITY();
  END
  ELSE IF @tt NOT IN(N'Chờ phân công',N'Đang phân công',N'Cần chỉnh sửa') THROW 51004,N'Không thể bổ sung lớp.',1;
  INSERT CHITIET_PHIEUPHANCONG(MaPhieu,MaLHP) SELECT DISTINCT @Id,l FROM @x;
  UPDATE PHIEUPHANCONG SET TrangThai=TrangThai WHERE MaPhieu=@Id;
 END
 IF @Lenh='Tra'
 BEGIN
  IF @tt<>N'Chờ duyệt' THROW 51004,N'Phiếu không chờ duyệt.',1;
  UPDATE PHIEUPHANCONG SET TrangThai=N'Cần chỉnh sửa',LyDoTraLai=@LyDo WHERE MaPhieu=@Id;
 END
 IF @Lenh IN('Luu','Nop','Duyet','TrienKhai','DeNghi','ChapNhan')
 BEGIN
  IF @Lenh IN('Luu','Nop')
  BEGIN
   IF @tt NOT IN(N'Chờ phân công',N'Đang phân công',N'Cần chỉnh sửa') THROW 51004,N'Phiếu đã khóa.',1;
   IF EXISTS(SELECT MaLHP FROM CHITIET_PHIEUPHANCONG WHERE MaPhieu=@Id EXCEPT SELECT l FROM @x)
    OR EXISTS(SELECT l FROM @x EXCEPT SELECT MaLHP FROM CHITIET_PHIEUPHANCONG WHERE MaPhieu=@Id)
     THROW 51004,N'Danh sách lớp đã thay đổi.',1;
  END
  IF @Lenh IN('Duyet','TrienKhai')
  BEGIN
   DELETE @x;
   INSERT @x SELECT MaLHP,MaGV,VaiTro,SoTietPhanCong FROM CHITIET_PHIEUPHANCONG WHERE MaPhieu=@Id;
   IF (@Lenh='Duyet' AND @tt<>N'Chờ duyệt') OR (@Lenh='TrienKhai' AND @tt<>N'Đã duyệt') THROW 51004,N'Trạng thái phiếu không phù hợp.',1;
  END
  IF @Lenh='ChapNhan'
  BEGIN
   DELETE @x;
   INSERT @x SELECT @Lop,MaGV,VaiTro,SoTietPhanCong FROM CHITIET_DIEUCHINH WHERE MaYC=@Id AND MaPCCu IS NULL;
   IF @rev<>ISNULL((SELECT MAX(MaPC) FROM PHANCONGGIANGDAY WHERE MaLHP=@Lop AND TrangThai=N'Đã duyệt'),0)
    OR EXISTS(SELECT MaPCCu,MaGV,VaiTro,SoTietPhanCong FROM CHITIET_DIEUCHINH WHERE MaYC=@Id AND MaPCCu IS NOT NULL
      EXCEPT SELECT MaPC,MaGV,VaiTro,SoTietPhanCong FROM PHANCONGGIANGDAY WHERE MaLHP=@Lop AND TrangThai=N'Đã duyệt')
     THROW 51003,N'Phân công gốc đã thay đổi.',1;
  END
  IF NOT EXISTS(SELECT 1 FROM @x) OR EXISTS(SELECT 1 FROM @x x LEFT JOIN vB_Lop h WITH(HOLDLOCK) ON h.MaLHP=x.l
   LEFT JOIN GIAOVIEN g WITH(HOLDLOCK) ON g.MaGV=x.g AND g.MaBM=h.MaBM AND g.TrangThai=N'Đang giảng dạy'
   WHERE h.MaLHP IS NULL OR h.TrangThai<>N'Đang mở'
    OR (@Lenh IN('DeNghi','ChapNhan') AND x.l<>@Lop)
    OR (@Lenh NOT IN('DeNghi','ChapNhan') AND (h.MaBM<>@BM OR h.MaHK<>@HK))
    OR (x.g IS NULL AND (@Lenh<>'Luu' OR x.v IS NOT NULL OR x.s IS NOT NULL))
    OR (x.g IS NOT NULL AND (g.MaGV IS NULL OR ISNULL(x.v,'') NOT IN(N'Giảng chính',N'Trợ giảng') OR ISNULL(x.s,0)<=0)))
   THROW 51004,N'Kiểm tra lớp, giáo viên trong bộ môn, vai trò và số tiết.',1;
  IF EXISTS(SELECT 1 FROM @x GROUP BY l,g HAVING COUNT(*)>1) OR EXISTS(SELECT 1 FROM @x GROUP BY l HAVING COUNT(g)>0 AND COUNT(g)<COUNT(*))
   THROW 51004,N'Mỗi giáo viên chỉ được giao một lần trong lớp. Xóa dòng trống thừa.',1;
  IF EXISTS(SELECT 1 FROM @x x JOIN vB_Lop h ON h.MaLHP=x.l GROUP BY l HAVING
   SUM(CASE WHEN v=N'Giảng chính' THEN s ELSE 0 END)>MAX(h.TongSoTiet) OR
   SUM(CASE WHEN v=N'Trợ giảng' THEN s ELSE 0 END)>MAX(h.TongSoTiet) OR
   (@Lenh<>'Luu' AND SUM(CASE WHEN v=N'Giảng chính' THEN s ELSE 0 END)<>MAX(h.TongSoTiet)))
    THROW 51004,N'Kiểm tra số tiết từng lớp. Khi nộp phải đủ tiết giảng chính, trợ giảng tính riêng.',1;
 END
 IF @Lenh IN('Luu','Nop')
 BEGIN
  DELETE CHITIET_PHIEUPHANCONG WHERE MaPhieu=@Id;
  INSERT CHITIET_PHIEUPHANCONG(MaPhieu,MaLHP,MaGV,VaiTro,SoTietPhanCong) SELECT @Id,l,g,v,s FROM @x;
  UPDATE PHIEUPHANCONG SET TrangThai=IIF(@Lenh='Nop',N'Chờ duyệt',N'Đang phân công'),
   NguoiNop=IIF(@Lenh='Nop',@MaND,NULL),NgayNop=IIF(@Lenh='Nop',sysdatetime(),NULL) WHERE MaPhieu=@Id;
 END
 IF @Lenh='Duyet'
 BEGIN
  UPDATE c SET SoTietKhiDuyet=h.TongSoTiet FROM CHITIET_PHIEUPHANCONG c JOIN vB_Lop h ON c.MaLHP=h.MaLHP WHERE MaPhieu=@Id;
  UPDATE PHIEUPHANCONG SET TrangThai=N'Đã duyệt',NguoiDuyet=@MaND,NgayDuyet=sysdatetime() WHERE MaPhieu=@Id;
 END
 IF @Lenh='TrienKhai'
 BEGIN
  INSERT PHANCONGGIANGDAY(MaCT,MaLHP,MaGV,VaiTro,SoTietPhanCong,NguoiDeXuat,NguoiDuyet,NgayDuyet)
  SELECT c.MaCT,c.MaLHP,c.MaGV,c.VaiTro,c.SoTietPhanCong,p.NguoiNop,p.NguoiDuyet,p.NgayDuyet
  FROM PHIEUPHANCONG p JOIN CHITIET_PHIEUPHANCONG c ON p.MaPhieu=c.MaPhieu WHERE p.MaPhieu=@Id;
  UPDATE PHIEUPHANCONG SET TrangThai=N'Đã triển khai',NguoiTrienKhai=@MaND,NgayTrienKhai=sysdatetime() WHERE MaPhieu=@Id;
 END
 IF @Lenh='DeNghi'
 BEGIN
  IF EXISTS(SELECT 1 FROM YEUCAUDIEUCHINH WHERE MaLHP=@Lop AND TrangThai=N'Chờ duyệt') THROW 51004,N'Lớp có đề nghị đang chờ duyệt.',1;
  IF NOT EXISTS(SELECT g,v,s FROM @x EXCEPT SELECT MaGV,VaiTro,SoTietPhanCong FROM PHANCONGGIANGDAY WHERE MaLHP=@Lop AND TrangThai=N'Đã duyệt')
  AND NOT EXISTS(SELECT MaGV,VaiTro,SoTietPhanCong FROM PHANCONGGIANGDAY WHERE MaLHP=@Lop AND TrangThai=N'Đã duyệt' EXCEPT SELECT g,v,s FROM @x)
  THROW 51004,N'Phương án chưa có thay đổi.',1;
  INSERT YEUCAUDIEUCHINH(MaLHP,NguoiDeNghi,LyDo,PhienBanGoc) VALUES(@Lop,@MaND,@LyDo,@rev);
  SET @Id=SCOPE_IDENTITY();
  INSERT CHITIET_DIEUCHINH(MaYC,MaPCCu,MaGV,VaiTro,SoTietPhanCong)
  SELECT @Id,MaPC,MaGV,VaiTro,SoTietPhanCong FROM PHANCONGGIANGDAY WHERE MaLHP=@Lop AND TrangThai=N'Đã duyệt';
  INSERT CHITIET_DIEUCHINH(MaYC,MaGV,VaiTro,SoTietPhanCong) SELECT @Id,g,v,s FROM @x;
 END
 IF @Lenh='ChapNhan'
 BEGIN
  UPDATE PHANCONGGIANGDAY SET TrangThai=N'Đã thay thế',KetThucHieuLuc=sysdatetime() WHERE MaLHP=@Lop AND TrangThai=N'Đã duyệt';
  INSERT PHANCONGGIANGDAY(MaCTDieuChinh,MaLHP,MaGV,VaiTro,SoTietPhanCong,NguoiDeXuat,NguoiDuyet,NgayDuyet)
  SELECT MaCTDC,@Lop,MaGV,VaiTro,SoTietPhanCong,@user,@MaND,sysdatetime() FROM CHITIET_DIEUCHINH WHERE MaYC=@Id AND MaPCCu IS NULL;
 END
 IF @Lenh IN ('ChapNhan','TuChoi')
  UPDATE YEUCAUDIEUCHINH SET TrangThai=IIF(@Lenh='ChapNhan',N'Đã duyệt',N'Từ chối'),NguoiDuyet=@MaND,NgayDuyet=sysdatetime(),LyDoTuChoi=IIF(@Lenh='TuChoi',@LyDo,NULL) WHERE MaYC=@Id;
 INSERT NHATKY_HETHONG(MaND,TenDangNhap,HanhDong,DoiTuong,MaDoiTuong,ChiTiet)
 SELECT @MaND,TenDangNhap,@Lenh,IIF(@Lenh IN('ChapNhan','TuChoi','DeNghi'),N'Điều chỉnh',N'Phiếu phân công'),@Id,@LyDo FROM NGUOIDUNG WHERE MaND=@MaND;
 COMMIT;
 SELECT @Id AS Id;
END
