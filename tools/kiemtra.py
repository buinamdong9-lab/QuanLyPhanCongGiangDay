"""Chạy trên bản B_Test mới tạo, độc lập với dữ liệu vận hành."""
import pyodbc, concurrent.futures as fut, json, pathlib, threading,sys
sys.stdout.reconfigure(encoding='utf8')
def db():
 return pyodbc.connect(r'DRIVER={ODBC Driver 18 for SQL Server};Server=.\SQLEXPRESS;Trusted_Connection=yes;TrustServerCertificate=yes;Database=PhanCongGiangDay_Final_Test',autocommit=True)
con=db()
def first(sql,*args):
 return con.execute(sql,args).fetchone()[0]
assert first('select db_name()')=='PhanCongGiangDay_Final_Test'
def call(user,op,id=0,version=None,lop=None,rows=[],why='Kiểm tra B',cn=None):
 c=(cn or con).cursor()
 c.execute("EXEC dbo.sp_B_Ghi ?,?,?,?,'HK1_2627','BMCD',?,?,NULL,?",user,op,id,version,lop,why,json.dumps(rows))
 return c.fetchone()[0]
def ver(id,table='PHIEUPHANCONG',key='MaPhieu'):
 return first(f'select convert(varchar(18),convert(binary(8),PhienBan),1) from {table} where {key}=?',id)
def denied(fn,code):
 try:fn()
 except pyodbc.Error as e:
  if str(code) not in str(e): raise
  return
 raise RuntimeError('Đã cho phép thao tác trái quy tắc')
def ok(i):print(f'B{i:02}: PASS')
a,k,u='ND001','ND016','ND029'
def row(g,s,l='40AO'):return dict(g=g,v='Giảng chính',s=s,l=l)
r=[row('GV035',30),row('GV038',15)]
def active():
 return list(con.execute("select MaPC,MaGV,SoTietPhanCong from PHANCONGGIANGDAY where MaLHP='40AO' and TrangThai=N'Đã duyệt' order by MaGV"))
def request():
 return call(u,'DeNghi',0,ver(max(z[0] for z in active()),'PHANCONGGIANGDAY','MaPC'),'40AO',[row('GV055',45)])
def reset():
 # Chỉ dọn fixture 40AO của script, không xóa dữ liệu mẫu
 con.execute("""SET XACT_ABORT ON;BEGIN TRAN;
 IF EXISTS(SELECT 1 FROM PHIEUPHANCONG WHERE MaBM='BMCD' AND MaHK='HK1_2627' AND GhiChu=N'B_TEST_40AO')
 BEGIN
 DELETE FROM LICHGIANGDAY WHERE MaPC IN(SELECT MaPC FROM PHANCONGGIANGDAY WHERE MaLHP='40AO');
 UPDATE CHITIET_DIEUCHINH SET MaPCCu=NULL WHERE MaYC IN (SELECT MaYC FROM YEUCAUDIEUCHINH WHERE MaLHP='40AO');
 DELETE FROM PHANCONGGIANGDAY WHERE MaLHP='40AO';
 DELETE FROM CHITIET_DIEUCHINH WHERE MaYC IN (SELECT MaYC FROM YEUCAUDIEUCHINH WHERE MaLHP='40AO');
 DELETE FROM YEUCAUDIEUCHINH WHERE MaLHP='40AO';
 UPDATE PHIEUPHANCONG SET TrangThai=N'Chờ phân công' WHERE GhiChu=N'B_TEST_40AO';
 DELETE FROM CHITIET_PHIEUPHANCONG WHERE MaPhieu IN(SELECT MaPhieu FROM PHIEUPHANCONG WHERE GhiChu=N'B_TEST_40AO');
 DELETE FROM PHIEUPHANCONG WHERE GhiChu=N'B_TEST_40AO';END;COMMIT;""")
reset()
assert first("select sum(TongSoTiet) from vB_Lop where MaMH='50AC' and MaHK='HK1_2627'")==270
assert first("select sum(SoTietPhanCong) from CHITIET_PHIEUPHANCONG where MaLHP like '50AC%' and VaiTro=N'Giảng chính'")==270
ok(1)
denied(lambda:call('ND011','Tao',rows=r),51001);ok(2)
id=call(k,'Tao',rows=r,why='B_TEST_40AO')
def run(w,m,rs=[]):return call(w,m,id,ver(id),rows=rs)
denied(lambda:run(k,'ThemLop',r),51004);ok(3)
denied(lambda:run(u,'Nop',[row('GV001',45)]),51004);ok(4)
run(u,'Luu',r);ok(5)
denied(lambda:run(u,'Nop',[row('GV035',46)]),51004);ok(6)
denied(lambda:run(u,'Nop',r[:1]),51004);ok(7)
run(u,'Nop',r);run(k,'Tra');run(u,'Nop',r);run(k,'Duyet');ok(8)
denied(lambda:run(a,'Luu',r),51001);ok(9)
# Tiêm lỗi sau INSERT để kiểm chứng rollback trên CSDL test
con.execute("CREATE OR ALTER TRIGGER dbo.BTestFail ON PHANCONGGIANGDAY AFTER INSERT AS IF EXISTS(SELECT 1 FROM inserted WHERE MaLHP='40AO') THROW 51999,N'Lỗi mô phỏng',1;")
try:denied(lambda:run(a,'TrienKhai'),51999)
finally:con.execute("DROP TRIGGER dbo.BTestFail")
assert not active() and first("select TrangThai from PHIEUPHANCONG where MaPhieu=?",id)=='Đã duyệt';ok(12)
bar=threading.Barrier(2);v=ver(id)
def race(i):
 cn=db()
 try:
  bar.wait(10);call(a,'TrienKhai',id,v,cn=cn);return 1
 except pyodbc.Error as e:
  if '51003' not in str(e):raise
  return 0
 finally:cn.close()
with fut.ThreadPoolExecutor(2) as pool:assert sum(pool.map(race,range(2)))==1
assert len(active())==2;ok(10);ok(11)
old=active();oldV=ver(id)
con.execute("exec sp_ThemLichGiangDay 'ND001','40AO','H5-504','20261006',1,3,N'Bình thường','GV035',?",old[0][0]).fetchone()
yc=request()
def decide(op):return call(k,op,yc,ver(yc,'YEUCAUDIEUCHINH','MaYC'))
decide('TuChoi');assert old==active();ok(15)
yc=request()
con.execute('update PHANCONGGIANGDAY set SoTietPhanCong=29 where MaPC=?',old[0][0])
denied(lambda:decide('ChapNhan'),51003);ok(16)
con.execute('update PHANCONGGIANGDAY set SoTietPhanCong=30 where MaPC=?',old[0][0])
decide('ChapNhan')
assert ver(id)==oldV and active()[0][1]=='GV055';ok(13)
assert sum(z[2] for z in active())==45;ok(14)
assert first('select count(*) from LICHGIANGDAY where MaPC=?',old[0][0])==1;ok(17)
assert first("select TietGiangChinh from fn_TienDoLopHocPhan('40AO')")==45;ok(18)
denied(lambda:run('ND004','TrienKhai'),51001);ok(19)
reset()
