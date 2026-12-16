-- Dữ liệu mẫu chỉ tạo sau khi cài mới.
DECLARE @i int=0,@id int,@bm varchar(20),@gv varchar(10),@gv2 varchar(10),@hk varchar(10)='HK2_2627',@k varchar(10),@u varchar(10),@ad varchar(10),@j nvarchar(max),@ban varchar(18),@l varchar(15),@s int;
SELECT TOP 1 @ad=MaND FROM vB_Nguoi WHERE VaiTro='Admin';
WHILE @i<7
BEGIN
 SET @i+=1;
 SET @bm=CHOOSE(@i,'BMTTHCM','BMKHMT','BMHTTT','BMTDH','BMDAN','BMRD','BMATTT');
 SELECT @u=n.MaND,@k=k.MaND FROM vB_Nguoi n JOIN vB_Nguoi k ON k.MaKhoa=n.MaKhoa AND k.VaiTro=N'Trưởng khoa' WHERE n.MaBM=@bm AND n.VaiTro=N'Chủ nhiệm bộ môn';
 SELECT @gv=MIN(MaGV),@gv2=MAX(MaGV) FROM GIAOVIEN WHERE MaBM=@bm AND TrangThai=N'Đang giảng dạy';
 SET @j=(SELECT TOP(9) MaLHP l FROM vB_Lop WHERE MaHK=@hk AND MaBM=@bm AND TrangThai=N'Đang mở' AND (@i<>1 OR MaMH='50AC') ORDER BY MaLHP FOR JSON PATH);
 EXEC sp_B_Ghi @k,'Tao',@HK=@hk,@BM=@bm,@Json=@j,@LyDo=N'Kế hoạch giảng dạy học kỳ II';
 SELECT @id=MaPhieu,@ban=CONVERT(varchar(18),CONVERT(binary(8),PhienBan),1) FROM PHIEUPHANCONG WHERE MaHK=@hk AND MaBM=@bm;
 IF @i=7 CONTINUE;
 SELECT @l=MIN(MaLHP) FROM CHITIET_PHIEUPHANCONG WHERE MaPhieu=@id;
 SELECT @s=TongSoTiet FROM vB_Lop WHERE MaLHP=@l;
 SET @j=(SELECT * FROM (
 SELECT h.MaLHP l,@gv g,N'Giảng chính' v,CASE WHEN @i=6 THEN 1 WHEN @i=2 AND h.MaLHP=@l THEN @s-5 ELSE h.TongSoTiet END s
 FROM vB_Lop h JOIN CHITIET_PHIEUPHANCONG c ON h.MaLHP=c.MaLHP WHERE c.MaPhieu=@id
 UNION ALL SELECT @l,@gv2,IIF(@i=2,N'Giảng chính',N'Trợ giảng'),5 WHERE @i IN(1,2)) d FOR JSON PATH);
 IF @i=6 BEGIN EXEC sp_B_Ghi @u,'Luu',@id,@ban,@Json=@j; CONTINUE; END
 EXEC sp_B_Ghi @u,'Nop',@id,@ban,@Json=@j;
 IF @i=5 CONTINUE;
 SELECT @ban=CONVERT(varchar(18),CONVERT(binary(8),PhienBan),1) FROM PHIEUPHANCONG WHERE MaPhieu=@id;
 IF @i=4 BEGIN EXEC sp_B_Ghi @k,'Tra',@id,@ban,@LyDo=N'Cân đối lại số tiết giữa các giáo viên'; CONTINUE; END
 EXEC sp_B_Ghi @k,'Duyet',@id,@ban;
 IF @i=3 CONTINUE;
 SELECT @ban=CONVERT(varchar(18),CONVERT(binary(8),PhienBan),1) FROM PHIEUPHANCONG WHERE MaPhieu=@id;
 EXEC sp_B_Ghi @ad,'TrienKhai',@id,@ban;
 IF @i=1
 BEGIN
  DECLARE @room varchar(10),@pc int,@n int=0;
  SELECT TOP 1 @room=MaPhong FROM PHONGHOC ORDER BY SucChua DESC;
  SELECT @pc=MaPC FROM PHANCONGGIANGDAY WHERE MaLHP=@l AND MaGV=@gv;
  EXEC sp_ThemLichGiangDay @ad,@l,@room,'20270315',1,3,N'Bình thường',@gv,@pc;
  EXEC sp_ThemLichGiangDay @ad,@l,@room,'20270322',4,6,N'Bình thường',@gv,@pc;
  WHILE @n<3
  BEGIN
   SET @n+=1;
   SELECT @l=MaLHP,@ban=CONVERT(varchar(18),CONVERT(binary(8),PhienBan),1) FROM PHANCONGGIANGDAY WHERE MaGV=@gv AND MaLHP=CONCAT('B_50AC_N0',@n+1);
   SET @j=(SELECT @l l,@gv2 g,N'Giảng chính' v,30 s FOR JSON PATH);
   EXEC sp_B_Ghi @u,'DeNghi',@Ban=@ban,@Lop=@l,@LyDo=N'Điều hòa khối lượng',@Json=@j;
   SELECT @id=MaYC,@ban=CONVERT(varchar(18),CONVERT(binary(8),PhienBan),1) FROM YEUCAUDIEUCHINH WHERE MaLHP=@l;
   IF @n=1 EXEC sp_B_Ghi @k,'ChapNhan',@id,@ban;
   IF @n=2 EXEC sp_B_Ghi @k,'TuChoi',@id,@ban,@LyDo=N'Giữ phương án ban đầu';
  END
 END
END
