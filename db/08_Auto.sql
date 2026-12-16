CREATE OR ALTER VIEW dbo.vBuoiGV AS
SELECT MaLich,MaPC FROM LICHGIANGDAY UNION ALL SELECT MaLich,MaPC FROM LICHGIANGDAY_GIAOVIEN;
GO
CREATE OR ALTER VIEW dbo.vTienDo AS
SELECT p.MaPC,p.MaLHP,p.MaGV,p.VaiTro,p.SoTietPhanCong,
ISNULL(SUM(CASE WHEN l.TrangThai IN(N'Bình thường',N'Đã học') THEN l.SoTiet ELSE 0 END),0) DaXep,
ISNULL(SUM(CASE WHEN l.TrangThai IN(N'Bình thường',N'Đã học') AND l.ThucHanh=1 THEN l.SoTiet ELSE 0 END),0) DaTH
FROM PHANCONGGIANGDAY p LEFT JOIN vBuoiGV g ON g.MaPC=p.MaPC LEFT JOIN LICHGIANGDAY l ON l.MaLich=g.MaLich
WHERE p.TrangThai=N'Đã duyệt' GROUP BY p.MaPC,p.MaLHP,p.MaGV,p.VaiTro,p.SoTietPhanCong;
GO
CREATE OR ALTER PROC dbo.sp_AutoDoc @MaND varchar(10),@Id int=0 AS
BEGIN
SET NOCOUNT ON;
IF @Id>0
BEGIN
 IF NOT EXISTS(SELECT 1 FROM vB_Nguoi n JOIN PHIEUPHANCONG f ON f.MaBM=n.MaBM WHERE n.MaND=@MaND AND n.VaiTro=N'Chủ nhiệm bộ môn' AND f.MaPhieu=@Id AND f.TrangThai IN(N'Chờ phân công',N'Đang phân công',N'Cần chỉnh sửa')) THROW 51001,N'Phiếu ngoài quyền hoặc đã khóa.',1;
 SELECT DISTINCT c.MaLHP,h.MaMH,n.MaGV,n.MucDoPhuHop,n.CoTheGiangChinh,n.CoTheTroGiang,m.SoTietTH,n.GhiChu
 FROM CHITIET_PHIEUPHANCONG c JOIN vB_Lop h ON h.MaLHP=c.MaLHP JOIN MONHOC m ON h.MaMH=m.MaMH
 JOIN GIAOVIEN_MONHOC n ON h.MaMH=n.MaMH JOIN GIAOVIEN g ON g.MaGV=n.MaGV AND g.MaBM=h.MaBM
 WHERE c.MaPhieu=@Id AND g.TrangThai=N'Đang giảng dạy' AND h.TrangThai=N'Đang mở';
 RETURN;
END
IF NOT EXISTS(SELECT 1 FROM vB_Nguoi WHERE MaND=@MaND AND VaiTro='Admin') THROW 51001,N'Chỉ Admin được lập lịch.',1;
SELECT h.MaHK,h.MaKhoa,h.MaBM,ISNULL(c.MaPhieu,0) Phieu,h.MaLHP,h.MaMH,t.MaPC,t.MaGV,t.VaiTro,t.SoTietPhanCong-t.DaXep ConLai,m.SoTietTH,m.SoTietLT,t.DaTH,t.DaXep,
k.NgayBatDau,k.NgayKetThuc,ISNULL(ss.SiSo,l.SiSoToiDa) SiSo,ss.Lop,h.TenMH
FROM vTienDo t JOIN PHANCONGGIANGDAY p ON t.MaPC=p.MaPC LEFT JOIN CHITIET_PHIEUPHANCONG c ON c.MaCT=p.MaCT
JOIN vB_Lop h ON t.MaLHP=h.MaLHP JOIN LOPHOCPHAN l ON h.MaLHP=l.MaLHP JOIN HOCKY k ON h.MaHK=k.MaHK JOIN MONHOC m ON m.MaMH=h.MaMH
OUTER APPLY(SELECT SUM(z.SiSo) SiSo,STRING_AGG(z.MaLCN,',') Lop FROM LHP_LCN a JOIN LOPCHUYENNGANH z ON a.MaLCN=z.MaLCN WHERE a.MaLHP=h.MaLHP) ss
WHERE h.TrangThai=N'Đang mở' ORDER BY h.MaHK DESC,h.MaLHP,t.MaPC;
SELECT MaPhong,SucChua,LoaiPhong,Toa FROM PHONGHOC ORDER BY SucChua,MaPhong;
SELECT l.NgayHoc,l.TietBatDau,l.TietKetThuc,l.MaPhong,p.MaGV,p.MaLHP,
(SELECT STRING_AGG(MaLCN,',') FROM LHP_LCN WHERE MaLHP=p.MaLHP) Lop
FROM LICHGIANGDAY l JOIN vBuoiGV v ON l.MaLich=v.MaLich JOIN PHANCONGGIANGDAY p ON p.MaPC=v.MaPC WHERE l.TrangThai<>N'Nghỉ';
SELECT * FROM NGAYNGHI_HOCKY;
SELECT * FROM THOIGIANBAN_GIAOVIEN;
SELECT * FROM YEUCAUPHONG_MONHOC;
SELECT MaGV,HoTen,MaBM FROM GIAOVIEN ORDER BY MaGV;
SELECT MaMH,TenMH,MaBM FROM MONHOC ORDER BY MaMH;
SELECT * FROM GIAOVIEN_MONHOC;
END
GO
CREATE OR ALTER TRIGGER dbo.trg_B_BaoVeLich ON LICHGIANGDAY AFTER INSERT,UPDATE,DELETE AS
BEGIN
SET NOCOUNT ON;
IF EXISTS(SELECT 1 FROM deleted WHERE KhoaLich=1) THROW 51001,N'Buổi học đã khóa.',1;
IF EXISTS(SELECT 1 FROM deleted d JOIN LICHGIANGDAY_GIAOVIEN g ON g.MaLich=d.MaLich JOIN inserted i ON i.MaLich=d.MaLich WHERE i.TrangThai<>N'Nghỉ' AND (i.MaPC<>d.MaPC OR i.NgayHoc<>d.NgayHoc OR i.TietBatDau<>d.TietBatDau OR i.TietKetThuc<>d.TietKetThuc OR d.TrangThai=N'Nghỉ')) THROW 51001,N'Buổi phối hợp cần lập lại để kiểm tra tất cả giáo viên.',1;
IF EXISTS(SELECT 1 FROM inserted i JOIN PHANCONGGIANGDAY p ON p.MaPC=i.MaPC JOIN LOPHOCPHAN h ON h.MaLHP=p.MaLHP
WHERE i.TrangThai<>N'Nghỉ' AND (EXISTS(SELECT 1 FROM NGAYNGHI_HOCKY WHERE MaHK=h.MaHK AND Ngay=i.NgayHoc)
OR EXISTS(SELECT 1 FROM THOIGIANBAN_GIAOVIEN WHERE MaGV=p.MaGV AND Ngay=i.NgayHoc AND Tu<=i.TietKetThuc AND Den>=i.TietBatDau)
OR EXISTS(SELECT 1 FROM LICHGIANGDAY l WITH(UPDLOCK,HOLDLOCK) JOIN vBuoiGV v ON v.MaLich=l.MaLich JOIN PHANCONGGIANGDAY q ON q.MaPC=v.MaPC
WHERE l.NgayHoc=i.NgayHoc AND l.MaLich<>i.MaLich AND l.TrangThai<>N'Nghỉ' AND l.TietBatDau<=i.TietKetThuc AND l.TietKetThuc>=i.TietBatDau
AND (p.MaGV=q.MaGV OR p.MaLHP=q.MaLHP OR EXISTS(SELECT 1 FROM LHP_LCN a JOIN LHP_LCN b ON a.MaLCN=b.MaLCN WHERE a.MaLHP=p.MaLHP AND b.MaLHP=q.MaLHP)))))
THROW 51006,N'Trùng lịch giáo viên, lớp hoặc thời gian nghỉ.',1;
END
GO
CREATE OR ALTER PROC dbo.sp_LuuLichHangLoat @MaND varchar(10),@Json nvarchar(max) AS
BEGIN
SET NOCOUNT ON;SET XACT_ABORT ON;
BEGIN TRAN;
DECLARE @r int;
EXEC @r=sp_getapplock @Resource='FinalSchedule',@LockMode='Exclusive',@LockOwner='Transaction',@LockTimeout=10000;
IF @r<0 THROW 51006,N'Đang có phiên khác lưu lịch.',1;
IF NOT EXISTS(SELECT 1 FROM vB_Nguoi WHERE MaND=@MaND AND VaiTro='Admin') THROW 51001,N'Chỉ Admin được lưu lịch.',1;
SELECT * INTO #x FROM OPENJSON(@Json) WITH(Pc int,Ngay date,Tu int,Den int,Phong varchar(10),TH bit,Tro int);
IF NOT EXISTS(SELECT 1 FROM #x) THROW 51006,N'Chưa có buổi nào.',1;
IF EXISTS(SELECT 1 FROM #x x LEFT JOIN PHANCONGGIANGDAY p WITH(UPDLOCK,HOLDLOCK) ON p.MaPC=x.Pc
LEFT JOIN LOPHOCPHAN h WITH(HOLDLOCK) ON h.MaLHP=p.MaLHP LEFT JOIN HOCKY k ON k.MaHK=h.MaHK LEFT JOIN PHONGHOC r WITH(HOLDLOCK) ON r.MaPhong=x.Phong
WHERE p.MaPC IS NULL OR p.TrangThai<>N'Đã duyệt' OR p.VaiTro<>N'Giảng chính' OR h.TrangThai<>N'Đang mở' OR x.Ngay NOT BETWEEN k.NgayBatDau AND k.NgayKetThuc
OR r.MaPhong IS NULL OR r.SucChua<ISNULL((SELECT SUM(l.SiSo) FROM LHP_LCN a JOIN LOPCHUYENNGANH l ON a.MaLCN=l.MaLCN WHERE a.MaLHP=h.MaLHP),h.SiSoToiDa)
OR EXISTS(SELECT 1 FROM YEUCAUPHONG_MONHOC y WHERE y.MaMH=h.MaMH AND y.ThucHanh=x.TH AND y.LoaiPhong<>r.LoaiPhong)
OR (x.Tro>0 AND x.TH=0) OR (x.Tro>0 AND NOT EXISTS(SELECT 1 FROM PHANCONGGIANGDAY q WHERE q.MaPC=x.Tro AND q.MaLHP=p.MaLHP AND q.VaiTro=N'Trợ giảng' AND q.TrangThai=N'Đã duyệt')))
THROW 51006,N'Phân công, phòng hoặc học kỳ đã thay đổi.',1;
IF EXISTS(SELECT 1 FROM #x x JOIN PHANCONGGIANGDAY p ON x.Pc=p.MaPC JOIN vB_Lop h ON h.MaLHP=p.MaLHP WHERE
(SELECT SUM(s.SoTiet) FROM LICHGIANGDAY s JOIN PHANCONGGIANGDAY z ON z.MaPC=s.MaPC WHERE z.MaLHP=h.MaLHP AND s.TrangThai IN(N'Bình thường',N'Đã học'))+
(SELECT SUM(y.Den-y.Tu+1) FROM #x y JOIN PHANCONGGIANGDAY v ON v.MaPC=y.Pc WHERE v.MaLHP=h.MaLHP)>h.TongSoTiet)
THROW 51006,N'Lớp đã có đủ tiết hoặc dữ liệu thay đổi.',1;
IF EXISTS(SELECT 1 FROM #x x JOIN PHANCONGGIANGDAY p ON p.MaPC=x.Pc JOIN vB_Lop h ON h.MaLHP=p.MaLHP JOIN PHONGHOC r ON r.MaPhong=x.Phong
 WHERE NOT EXISTS(SELECT 1 FROM YEUCAUPHONG_MONHOC y WHERE y.MaMH=h.MaMH AND y.ThucHanh=x.TH)
 AND ((x.TH=1 AND ISNULL(r.LoaiPhong,N'') NOT LIKE N'%hành%' AND ISNULL(r.LoaiPhong,N'') NOT LIKE N'%nghiệm%' AND ISNULL(r.LoaiPhong,N'')<>N'Thực tập')
 OR (x.TH=0 AND ISNULL(r.LoaiPhong,N'') NOT LIKE N'%thuyết%' AND ISNULL(r.LoaiPhong,N'') NOT LIKE N'%Giảng đường%')))
 THROW 51006,N'Loại phòng không phù hợp.',1;
DECLARE @new TABLE(Id int,Pc int,Ngay date,Tu int);
INSERT LICHGIANGDAY(MaPC,NgayHoc,TietBatDau,TietKetThuc,MaPhong,TrangThai,ThucHanh)
OUTPUT inserted.MaLich,inserted.MaPC,inserted.NgayHoc,inserted.TietBatDau INTO @new
SELECT Pc,Ngay,Tu,Den,Phong,N'Bình thường',TH FROM #x;
INSERT LICHGIANGDAY_GIAOVIEN SELECT n.Id,x.Tro FROM @new n JOIN #x x ON n.Pc=x.Pc AND n.Ngay=x.Ngay AND n.Tu=x.Tu WHERE x.Tro>0;
IF EXISTS(SELECT 1 FROM vTienDo t JOIN #x x ON x.Pc=t.MaPC OR x.Tro=t.MaPC WHERE t.DaXep>t.SoTietPhanCong)
THROW 51006,N'Vượt số tiết phân công.',1;
IF EXISTS(SELECT 1 FROM #x x JOIN PHANCONGGIANGDAY p ON p.MaPC=x.Tro JOIN @new n ON n.Pc=x.Pc AND n.Ngay=x.Ngay AND n.Tu=x.Tu
WHERE EXISTS(SELECT 1 FROM THOIGIANBAN_GIAOVIEN WHERE MaGV=p.MaGV AND Ngay=x.Ngay AND Tu<=x.Den AND Den>=x.Tu)
OR EXISTS(SELECT 1 FROM LICHGIANGDAY l JOIN vBuoiGV v ON v.MaLich=l.MaLich JOIN PHANCONGGIANGDAY z ON z.MaPC=v.MaPC WHERE l.MaLich<>n.Id AND l.NgayHoc=x.Ngay AND l.TietBatDau<=x.Den AND l.TietKetThuc>=x.Tu AND z.MaGV=p.MaGV AND l.TrangThai<>N'Nghỉ'))
THROW 51006,N'Trùng lịch trợ giảng.',1;
INSERT NHATKY_HETHONG(MaND,HanhDong,DoiTuong,ChiTiet) SELECT @MaND,N'Lập lịch tự động','LICHGIANGDAY',CONCAT(COUNT(*),N' buổi') FROM @new;
COMMIT;
END
GO
CREATE OR ALTER PROC dbo.sp_AutoCauHinh @MaND varchar(10),@Json nvarchar(max) AS
BEGIN
SET XACT_ABORT ON; SET NOCOUNT ON;
IF NOT EXISTS(SELECT 1 FROM vB_Nguoi WHERE MaND=@MaND AND VaiTro='Admin') THROW 51001,N'Không đủ quyền.',1;
DECLARE @k int,@hk varchar(10),@gv varchar(10),@mh varchar(10),@d date,@a int,@b int,@x bit,@y bit,@s nvarchar(100),@del bit;
SELECT @k=k,@hk=hk,@gv=g,@mh=m,@d=d,@a=a,@b=b,@x=x,@y=y,@s=s,@del=del FROM OPENJSON(@Json) WITH(k int,hk varchar(10),g varchar(10),m varchar(10),d date,a int,b int,x bit,y bit,s nvarchar(100),del bit);
BEGIN TRAN;
IF @k=0
BEGIN
 IF NOT EXISTS(SELECT 1 FROM HOCKY WHERE MaHK=@hk AND @d BETWEEN NgayBatDau AND NgayKetThuc) THROW 51006,N'Ngày ngoài học kỳ.',1;
 DELETE NGAYNGHI_HOCKY WHERE MaHK=@hk AND Ngay=@d;
 IF @del=0 INSERT NGAYNGHI_HOCKY VALUES(@hk,@d,@s);
END
ELSE IF @k=1
BEGIN
 DELETE THOIGIANBAN_GIAOVIEN WHERE MaGV=@gv AND Ngay=@d AND Tu=@a;
 IF @del=0 INSERT THOIGIANBAN_GIAOVIEN VALUES(@gv,@d,@a,@b);
END
ELSE IF @k=2
BEGIN
 DELETE YEUCAUPHONG_MONHOC WHERE MaMH=@mh AND ThucHanh=@x;
 IF @del=0 AND EXISTS(SELECT 1 FROM PHONGHOC WHERE LoaiPhong=@s) INSERT YEUCAUPHONG_MONHOC VALUES(@mh,@x,@s);
 ELSE IF @del=0 THROW 51006,N'Chọn loại phòng hiện có.',1;
END
ELSE IF @k=3
BEGIN
 DELETE GIAOVIEN_MONHOC WHERE MaGV=@gv AND MaMH=@mh;
 IF @del=0 INSERT GIAOVIEN_MONHOC VALUES(@gv,@mh,@a,@x,@y,N'Admin xác nhận');
END
ELSE THROW 51006,N'Sai nhóm cấu hình.',1;
INSERT NHATKY_HETHONG(MaND,HanhDong,DoiTuong,ChiTiet) VALUES(@MaND,N'Cấu hình tự động','Auto',LEFT(@Json,400));
COMMIT;
END
GO

CREATE OR ALTER PROCEDURE dbo.sp_ThoiKhoaBieu_LayTuan
    @MaND varchar(10), @DauTuan date, @LocHK varchar(10) = NULL,
    @LocGV varchar(10) = NULL, @LocPhong varchar(10) = NULL,
    @LocLHP varchar(15) = NULL, @LocLCN varchar(15) = NULL,
    @LocKhoaHoc varchar(10) = NULL
AS
BEGIN
    SET NOCOUNT ON;
        DECLARE @VaiTro nvarchar(30), @MaGV varchar(10), @MaKhoa varchar(10), @MaBM varchar(20);
        SELECT @VaiTro = nd.VaiTro, @MaGV = nd.MaGV, @MaKhoa = bm.MaKhoa, @MaBM = gv.MaBM
        FROM dbo.NGUOIDUNG AS nd
        LEFT JOIN dbo.GIAOVIEN AS gv ON gv.MaGV = nd.MaGV
        LEFT JOIN dbo.BOMON AS bm ON bm.MaBM = gv.MaBM
        WHERE nd.MaND = @MaND AND nd.TrangThai = N'Hoạt động'
          AND nd.VaiTro IN (N'Admin', N'Trưởng khoa', N'Chủ nhiệm bộ môn', N'Giảng viên');
        IF @VaiTro IS NULL
            THROW 51001, N'Tài khoản không hợp lệ hoặc không còn quyền xem thời khóa biểu.', 1;
        IF @DauTuan IS NULL
            THROW 51002, N'Ngày đầu tuần không hợp lệ.', 1;

        IF @VaiTro = N'Giảng viên' AND @LocGV IS NOT NULL AND (@MaGV IS NULL OR @LocGV <> @MaGV)
            THROW 51001, N'Giáo viên chỉ được phép xem thời khóa biểu của chính mình.', 1;
        IF @VaiTro = N'Trưởng khoa' AND @LocGV IS NOT NULL AND (
            @MaKhoa IS NULL OR NOT EXISTS (
                SELECT 1 FROM dbo.GIAOVIEN AS gv JOIN dbo.BOMON AS bm ON bm.MaBM = gv.MaBM
                WHERE gv.MaGV = @LocGV AND bm.MaKhoa = @MaKhoa))
            THROW 51001, N'Trưởng khoa chỉ được phép xem lịch giảng viên thuộc khoa mình.', 1;
        IF @VaiTro = N'Chủ nhiệm bộ môn' AND @LocGV IS NOT NULL AND (
            @MaBM IS NULL OR NOT EXISTS (
                SELECT 1 FROM dbo.GIAOVIEN AS gv WHERE gv.MaGV = @LocGV AND gv.MaBM = @MaBM))
            THROW 51001, N'Chủ nhiệm bộ môn chỉ được phép xem lịch giảng viên thuộc bộ môn mình.', 1;

        DECLARE @CuoiTuan date = DATEADD(day, 6, @DauTuan);

        SELECT l.MaLich, l.NgayHoc, l.TietBatDau, l.TietKetThuc,
               ISNULL(l.SoTiet, l.TietKetThuc - l.TietBatDau + 1) AS SoTiet,
               ISNULL(l.Thu, CASE DATEPART(weekday, l.NgayHoc) WHEN 1 THEN 8 ELSE DATEPART(weekday, l.NgayHoc) END) AS Thu,
               hp.MaLHP, hp.TenLop, mh.TenMH, hp.MaHK, l.MaPhong, p.TenPhong, l.TrangThai, l.MaPC,
               ISNULL(gvB.HoTen + N' (' + pcB.VaiTro + N')', N'') + ISNULL((SELECT STRING_AGG(N', '+gv.HoTen+N' (Trợ giảng)',N'') FROM dbo.LICHGIANGDAY_GIAOVIEN z JOIN dbo.PHANCONGGIANGDAY pcx ON pcx.MaPC=z.MaPC JOIN dbo.GIAOVIEN gv ON gv.MaGV=pcx.MaGV WHERE z.MaLich=l.MaLich),N'') AS GiaoVienTrucTiep
        INTO #BuoiTuan
        FROM dbo.LICHGIANGDAY AS l
        JOIN dbo.PHANCONGGIANGDAY AS pcB ON pcB.MaPC = l.MaPC
        JOIN dbo.LOPHOCPHAN AS hp ON hp.MaLHP = pcB.MaLHP
        JOIN dbo.MONHOC AS mh ON mh.MaMH = hp.MaMH
        JOIN dbo.BOMON AS bm ON bm.MaBM = mh.MaBM
        JOIN dbo.PHONGHOC AS p ON p.MaPhong = l.MaPhong
        LEFT JOIN dbo.GIAOVIEN AS gvB ON gvB.MaGV = pcB.MaGV
        WHERE l.NgayHoc >= @DauTuan AND l.NgayHoc <= @CuoiTuan
          AND hp.TrangThai <> N'Đã hủy'
          AND (@VaiTro = N'Admin'
               OR (@VaiTro = N'Giảng viên' AND @MaGV IS NOT NULL AND (pcB.MaGV = @MaGV OR EXISTS(SELECT 1 FROM dbo.LICHGIANGDAY_GIAOVIEN z JOIN dbo.PHANCONGGIANGDAY pcx ON pcx.MaPC=z.MaPC WHERE z.MaLich=l.MaLich AND pcx.MaGV=@MaGV)))
               OR (@VaiTro = N'Trưởng khoa' AND @MaKhoa IS NOT NULL AND bm.MaKhoa = @MaKhoa)
               OR (@VaiTro = N'Chủ nhiệm bộ môn' AND @MaBM IS NOT NULL AND mh.MaBM = @MaBM))
          AND (@LocHK IS NULL OR hp.MaHK = @LocHK)
          AND (@LocPhong IS NULL OR l.MaPhong = @LocPhong)
          AND (@LocLHP IS NULL OR hp.MaLHP = @LocLHP)
          AND (@LocGV IS NULL OR (pcB.MaGV = @LocGV OR EXISTS(SELECT 1 FROM dbo.LICHGIANGDAY_GIAOVIEN z JOIN dbo.PHANCONGGIANGDAY pcx ON pcx.MaPC=z.MaPC WHERE z.MaLich=l.MaLich AND pcx.MaGV=@LocGV)))
          AND (@LocLCN IS NULL OR EXISTS (
              SELECT 1 FROM dbo.LHP_LCN AS gl2 WHERE gl2.MaLHP = hp.MaLHP AND gl2.MaLCN = @LocLCN))
          AND (@LocKhoaHoc IS NULL OR EXISTS (
              SELECT 1 FROM dbo.LHP_LCN AS glk
              JOIN dbo.LOPCHUYENNGANH AS lcnk ON lcnk.MaLCN = glk.MaLCN
              WHERE glk.MaLHP = hp.MaLHP AND lcnk.KhoaHoc = @LocKhoaHoc))
        OPTION (MAXDOP 1, MAX_GRANT_PERCENT = 1, RECOMPILE);

        ;WITH LopTrongTuan AS (
            SELECT DISTINCT MaLHP FROM #BuoiTuan
        ), GvTheoLop AS (
            SELECT lt.MaLHP,
                   STRING_AGG(CAST(gv.HoTen + N' (' + pc.VaiTro + N')' AS nvarchar(max)), N', ') AS DsGiaoVien
            FROM LopTrongTuan AS lt
            JOIN dbo.PHANCONGGIANGDAY AS pc ON pc.MaLHP = lt.MaLHP AND pc.TrangThai = N'Đã duyệt'
            JOIN dbo.GIAOVIEN AS gv ON gv.MaGV = pc.MaGV
            GROUP BY lt.MaLHP
        ), LcnTheoLop AS (
            SELECT lt.MaLHP,
                   STRING_AGG(CAST(gl.MaLCN AS nvarchar(max)), N', ') AS DsLcn
            FROM LopTrongTuan AS lt
            JOIN dbo.LHP_LCN AS gl ON gl.MaLHP = lt.MaLHP
            GROUP BY lt.MaLHP
        )
        SELECT b.MaLich, b.NgayHoc, b.TietBatDau, b.TietKetThuc, b.SoTiet, b.Thu,
               b.MaLHP, b.TenLop, b.TenMH, b.MaHK, b.MaPhong, b.TenPhong, b.TrangThai,
               CASE WHEN b.MaPC IS NOT NULL THEN b.GiaoVienTrucTiep ELSE ISNULL(gvl.DsGiaoVien, N'') END AS GiaoVien,
               ISNULL(lcn.DsLcn, N'') AS LopChuyenNganh
        FROM #BuoiTuan AS b
        LEFT JOIN GvTheoLop AS gvl ON gvl.MaLHP = b.MaLHP
        LEFT JOIN LcnTheoLop AS lcn ON lcn.MaLHP = b.MaLHP
        ORDER BY b.NgayHoc, b.TietBatDau, b.MaLich OPTION (MAXDOP 1, MAX_GRANT_PERCENT = 1, RECOMPILE);
END;
GO
