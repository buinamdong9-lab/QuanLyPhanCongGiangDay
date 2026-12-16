import json,pyodbc
db=pyodbc.connect(r"DRIVER={ODBC Driver 18 for SQL Server};SERVER=.\SQLEXPRESS;Trusted_Connection=yes;TrustServerCertificate=yes;DATABASE=PhanCongGiangDay_Final_Test",autocommit=True)
def val(q,*a):return db.execute(q,*a).fetchval()
assert val("select db_name()")=="PhanCongGiangDay_Final_Test"
def lop(i):return [r[0] for r in db.execute("select distinct MaLHP from CHITIET_PHIEUPHANCONG where MaPhieu=? order by MaLHP",i)]
def ver(i):return val("select convert(varchar(18),convert(binary(8),PhienBan),1) from PHIEUPHANCONG where MaPhieu=?",i)
def ghi(u,op,i,ls=None,old=None):
    ban=old or ver(i)
    x=json.dumps([dict(l=l) for l in (ls if ls is not None else lop(i))])
    assert val("exec sp_B_Ghi @MaND=?,@Lenh=?,@Id=?,@Ban=?,@Json=?,@LyDo=N'ghi chu',@Han='20271221'",u,op,i,ban,x)==i
    assert val("select top 1 HanhDong from NHATKY_HETHONG where MaND=? and MaDoiTuong=? order by MaNK desc",u,str(i))==op
def run(name,fn,code=None):
    db.execute("begin tran")
    try:
        fn()
        assert not code
    except pyodbc.Error as e:
        if not code or str(code) not in str(e):raise
    finally:db.execute("if @@trancount>0 rollback")
    print("PASS",name)
def edit():
    ls=lop(7)
    ghi("ND011","Sua",7,ls[1:])
    assert lop(7)==ls[1:] and val("select count(*) from PHIEUPHANCONG where MaPhieu=7 and GhiChu=N'ghi chu' and HanNop='20271221'")==1
    ghi("ND011","Sua",7,ls)
    assert lop(7)==ls
def delete():
    ghi("ND011","Xoa",7)
    assert not ver(7) and not lop(7)
def recall():
    ls=lop(5)
    ghi("ND023","ThuHoi",5)
    assert lop(5)==ls and val("select TrangThai from PHIEUPHANCONG where MaPhieu=5 and NguoiNop is null and NgayNop is null")=="Đang phân công"
run("edit remove restore audit",edit)
run("delete",delete)
run("recall",recall)
for name,u,op,i,ls,code in [
 ("locked class","ND013","Sua",6,lop(6)[1:],51004),
 ("wrong role","ND008","Sua",7,None,51001),
 ("other faculty","ND013","Sua",7,None,51003),
 ("submitted","ND014","Sua",5,None,51004),
 ("approved","ND011","Sua",3,None,51004),
 ("deployed","ND012","Sua",1,None,51004),
 ("delete draft","ND013","Xoa",6,None,51004),
 ("recall draft","ND008","ThuHoi",7,None,51004),
 ("empty","ND011","Sua",7,[],51004),
 ("duplicate","ND011","Sua",7,lop(7)*2,51004),
 ("foreign class","ND011","Sua",7,lop(6),51004)]:
    run(name,lambda:ghi(u,op,i,ls),code)
run("stale",lambda:ghi("ND011","Sua",7,old="0x0000000000000000"),51003)
