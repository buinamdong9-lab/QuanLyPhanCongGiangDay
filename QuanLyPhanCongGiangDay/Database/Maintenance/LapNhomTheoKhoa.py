"""Lập kế hoạch tách/ghép dữ liệu mẫu từ bản sao SQL Server, không ghi DB."""
import collections as c
import subprocess, sys
from datetime import date,timedelta
from pathlib import Path
db, output = sys.argv[1:]
def rows(query):
    raw = subprocess.check_output(["sqlcmd","-S",r".\SQLEXPRESS","-E","-C","-b","-d",db,"-f","65001","-h","-1","-W","-s","|","-Q","SET NOCOUNT ON; "+query])
    return [r.strip().split("|") for r in raw.decode("utf-8").lstrip("\ufeff").splitlines() if r.strip()]
def index(query):
    return {k:v for k,*v in rows(query)}
hp=index("SELECT MaLHP,MaMH,MaHK,TrangThai,SiSoToiDa FROM LOPHOCPHAN ORDER BY MaLHP")
lcn=index("SELECT l.MaLCN,l.KhoaHoc,b.MaKhoa,l.SiSo FROM LOPCHUYENNGANH l JOIN BOMON b ON b.MaBM=l.MaBM")
room=index("SELECT MaPhong,SucChua,LoaiPhong FROM PHONGHOC ORDER BY MaPhong")
gv=index("SELECT MaGV,MaBM,TrangThai FROM GIAOVIEN ORDER BY MaGV")
groups=c.defaultdict(lambda:c.defaultdict(list))
for h,l in rows("SELECT MaLHP,MaLCN FROM LHP_LCN ORDER BY MaLHP,MaLCN"):
    groups[h][tuple(lcn[l][:2])].append(l)
ky=index("SELECT MaHK,NgayBatDau,NgayKetThuc FROM HOCKY")
pc=c.defaultdict(dict)
for h,i,g,st,role,hrs in rows("SELECT MaLHP,MaPC,MaGV,TrangThai,VaiTro,SoTietPhanCong FROM PHANCONGGIANGDAY ORDER BY MaPC"):
    pc[h][i]=(g,st,role,hrs)
sessions=c.defaultdict(list)
for h,i,d,a,b,r,p,st in rows("SELECT MaLHP,MaLich,NgayHoc,TietBatDau,TietKetThuc,MaPhong,MaPC,TrangThai FROM LICHGIANGDAY ORDER BY NgayHoc,TietBatDau,MaLich"):
    sessions[h].append((i,d,int(a),int(b),r,p,st))
roomstarts={(r,d,a) for data in sessions.values() for _,d,a,b,r,p,st in data}
busy=c.defaultdict(set)
def slots(d,a,b):return {(d,t) for t in range(a,b+1)}
def teachers(h,p):
    if p!='NULL':return [pc[h][p][0]]
    return [v[0] for v in pc[h].values() if v[1]=='Đã duyệt']
for h,ls in sessions.items():
    for i,d,a,b,r,p,st in ls:
        if st=='Nghỉ':continue
        for who in [r]+teachers(h,p)+[l for ls in groups[h].values() for l in ls]:busy[who].update(slots(d,a,b))
def size(ls):return sum(int(lcn[l][2]) for l in ls)
def key(h,k):
    # Chỉ nhập nhóm có cùng chương trình và cùng lịch, kể cả trạng thái buổi.
    return (k,tuple(hp[h][:3]),tuple(sorted((b-a+1,st) for _,d,a,b,_,_,st in sessions[h])),
            tuple(sorted((v[1],v[2],v[3]) for v in pc[h].values())))
targets=c.defaultdict(list); used={}; todo=[]
for h,gs in groups.items():
    keys=sorted(gs,key=lambda k:(int(k[0][1:]) if k[0][1:].isdigit() else 999,k))
    k=keys[0];used[h]=size(gs[k]);targets[key(h,k)].append(h)
    for k in keys[1:]:todo.append((h,k,gs[k]))
rooms=[];extra=[];new=[];moves=[]; assignments=[]; lessons=[]; orig={h:h for h in hp}
for h,k,ls in todo:
    n=size(ls); sig=key(h,k);dest=None
    for cand in targets[sig]:
        src=orig[cand]
        cap=min([int(hp[src][3])]+[int(room[s[4]][0]) for s in sessions[src] if s[-1]!='Nghỉ'])
        occupied={(d,t) for _,d,a,b,_,_,st in sessions[src] if st!='Nghỉ' for t in range(a,b+1)}
        old={(d,t) for _,d,a,b,_,_,st in sessions[h] if st!='Nghỉ' for t in range(a,b+1)}
        if any((busy[l]-old) & occupied for l in ls): continue
        if used[cand]+n<=cap and cand in hp and not any(l in groups[cand].get(k,[]) for l in ls):
            dest=cand;used[cand]+=n
            for l in ls:busy[l].difference_update(old);busy[l].update(occupied)
            break
    if not dest:
        dest='TK%07d'%(len(new)+1)
        if dest in hp:raise ValueError(dest)
        new.append((dest,h,k[0],k[1]));used[dest]=n;orig[dest]=h
        # Giữ ngày/tiết của lớp chuyên ngành; chọn GV cùng bộ môn rảnh toàn bộ lịch.
        assigned={}; chosen=set()
        for pid,(g,status,role,hrs) in pc[h].items():
            times=set()
            for _,d,a,b,_,p,st in sessions[h]:
                if st!='Nghỉ' and (p==pid or (p=='NULL' and status=='Đã duyệt')):times.update(slots(d,a,b))
            options=[v for v in gv if gv[v][0]==gv[g][0] and (v==g or gv[v][1]=='Đang giảng dạy') and v not in chosen and not times & busy[v]]
            if not options:
                teacher="TGV%05d"%(len(extra)+1)
                if teacher in gv:raise ValueError(teacher)
                extra.append((teacher,g))
                gv[teacher]=[gv[g][0],"Đang giảng dạy"]
                options=[teacher]
            v=min(options,key=lambda v:(v!=g,len(busy[v]),v));chosen.add(v);assigned[pid]=v
            assignments.append((dest,pid,v))
        for _,d,a,b,_,_,st in sessions[h]:
            if st!='Nghỉ':
                for l in ls:busy[l].difference_update(slots(d,a,b))
        for i,d,a,b,r,p,st in sessions[h]:
            times=slots(d,a,b)
            people=ls+([assigned[p]] if p!='NULL' else [assigned[q] for q in assigned if pc[h][q][1]=='Đã duyệt'])
            dt=date.fromisoformat(d); start,end=map(date.fromisoformat,ky[hp[h][1]])
            length=b-a+1; found=False
            for delta in [0]+[sign*n for n in range(1,(end-start).days+1) for sign in (1,-1)]:
                day=dt+timedelta(days=delta)
                if not start<=day<=end:continue
                for first in [a]+[t for t in range(1,14-length) if t!=a and (t<=6)==(a<=6) and (t-1)//6==(t+length-2)//6]:
                    times=slots(day.isoformat(),first,first+length-1)
                    if st!='Nghỉ' and any(times & busy[v] for v in people):continue
                    opts=[v for v in room if room[v][1]==room[r][1] and int(room[v][0])>=n and (v,day.isoformat(),first) not in roomstarts and (st=='Nghỉ' or not times & busy[v])]
                    if not opts and delta==0 and first==a:
                        added="TP%05d"%(len(rooms)+1)
                        if added in room:raise ValueError(added)
                        room[added]=[str(max(n,int(room[r][0]))),room[r][1]]
                        rooms.append((added,r,room[added][0]))
                        opts=[added]
                    if opts:
                        v=min(opts,key=lambda v:(v!=r,int(room[v][0]),v));found=True;break
                if found:break
            if not found:print(d,a,b,room[r],len(options),len(times),day,[(z,room[z]) for z in room if room[z][1]==room[r][1]][:4]);raise ValueError(('khong xep duoc',h,i,n,people,[(v,len(busy[v])) for v in people],start,end))
            if st!='Nghỉ':
                for who in people+[v]:busy[who].update(times)
            roomstarts.add((v,day.isoformat(),first))
            lessons.append((dest,i,v,day.isoformat(),first,first+length-1))
    moves.extend((h,l,dest) for l in ls)
def batch(table,data):
    for j in range(0,len(data),500):
        vals=[ '('+','.join("N'"+str(v).replace("'","''")+"'" for v in row)+')' for row in data[j:j+500]]
        yield 'INSERT '+table+' VALUES '+',\n'.join(vals)+';'
with Path(output).open('w',encoding='utf-8-sig') as out:
    for tab,data in [('#Phong',rooms),('#NhanSu',extra),('#Moi',new),('#Chuyen',moves),('#GV',assignments),('#Buoi',lessons)]:
        for stmt in batch(tab,data):print(stmt,file=out)
print('Phòng bổ sung',len(rooms),'GV bổ sung',len(extra),'Nhóm xử lý',len(todo),'lớp mới',len(new),'ghép vào lớp cũ',len(todo)-len(new),'phân công',len(assignments),'buổi',len(lessons))
