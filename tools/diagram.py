from collections import defaultdict
import pymupdf as fitz,pyodbc,heapq
db=pyodbc.connect(r'DRIVER={ODBC Driver 18 for SQL Server};Server=.\SQLEXPRESS;Database=PhanCongGiangDay_Final;Trusted_Connection=yes;TrustServerCertificate=yes')
cols=defaultdict(list)
for t,c in db.execute("select t.name,c.name from sys.tables t join sys.columns c on c.object_id=t.object_id where t.schema_id=1 order by c.column_id"):cols[t].append(c)
pk=set(map(tuple,db.execute('select object_name(i.object_id),col_name(i.object_id,k.column_id) from sys.indexes i join sys.index_columns k on i.object_id=k.object_id and i.index_id=k.index_id where i.is_primary_key=1')))
fk=list(db.execute('select object_name(parent_object_id),col_name(parent_object_id,parent_column_id),object_name(referenced_object_id),col_name(referenced_object_id,referenced_column_id) from sys.foreign_key_columns'))
groups=[
'KHOA BOMON LOPCHUYENNGANH LHP_LCN YEUCAUPHONG_MONHOC',
'GIAOVIEN_MONHOC MONHOC LOPHOCPHAN CHITIET_PHIEUPHANCONG',
'THOIGIANBAN_GIAOVIEN GIAOVIEN PHANCONGGIANGDAY LICHGIANGDAY_GIAOVIEN',
'NGUOIDUNG PHIEUPHANCONG CHITIET_DIEUCHINH',
'NHATKY_HETHONG YEUCAUDIEUCHINH HOCKY NGAYNGHI_HOCKY',
'PHONGHOC LICHGIANGDAY']
# Keep the busiest links near the centre
groups=['KHOA BOMON LOPCHUYENNGANH LHP_LCN YEUCAUPHONG_MONHOC',
'GIAOVIEN_MONHOC MONHOC LOPHOCPHAN THOIGIANBAN_GIAOVIEN PHONGHOC',
'GIAOVIEN PHANCONGGIANGDAY LICHGIANGDAY_GIAOVIEN',
'NGUOIDUNG CHITIET_PHIEUPHANCONG CHITIET_DIEUCHINH LICHGIANGDAY',
'PHIEUPHANCONG YEUCAUDIEUCHINH HOCKY NGAYNGHI_HOCKY NHATKY_HETHONG']
groups[4]=groups[4].replace(' NHATKY_HETHONG','')
groups[2]+=' NHATKY_HETHONG'
w=44;step=58;W=step*5;H=176;scale=6
pos={};ports={};ob=set();used=set();marks=set()
for j,names in enumerate(groups):
 names=names.split();gap=(H-8-sum(3*(1+len(cols[t])) for t in names))//(len(names)-1)
 x=j*step+7;y=4
 for t in names:
  h=(1+len(cols[t]))*3
  pos[t]=x,y,h
  for i,c in enumerate(cols[t]):ports[t,c]=[(x-1,y+5+3*i),(x+w+1,y+5+3*i)]
  ob.update((a,b) for a in range(x,x+w+1) for b in range(y,y+h+1))
  y+=h+gap
assert len(pos)==22
def route(starts,ends):
 ends=set(ends);queue=[];best={};prev={}
 for z in starts:
  state=z+(0,0);heapq.heappush(queue,(0,state));best[state]=0
 while queue:
  dist,state=heapq.heappop(queue);x,y,a,b=state
  if best[state]!=dist:continue
  if (x,y) in ends:
   path=[]
   while state:
    path.append(state[:2]);state=prev.get(state)
   return path[::-1]
  for u,v in [(0,1),(0,-1),(1,0),(-1,0)]:
   n=x+u,y+v
   if not(0<n[0]<W and 0<n[1]<H) or n in ob:continue
   cost=dist+1+((u,v)!=(a,b))*6+(n in used)*12+((x,y,n) in marks)*65
   ns=n+(u,v)
   if cost<best.get(ns,1e9):
    best[ns]=cost;prev[ns]=state;heapq.heappush(queue,(cost,ns))
doc=fitz.open();p=doc.new_page(width=W*scale,height=H*scale)
def xy(a,b):return a*scale,b*scale
gray=(.43,.46,.5);black=(.04,.11,.18);gold=(1,.81,.13)
def key(x,y):
 a,b=xy(x,y)
 p.draw_circle((a-2,b),3.2,color=(.4,.3,.01),fill=gold,width=.65)
 p.draw_line((a+1,b),(a+7,b),color=(.75,.54,0),width=2)
 p.draw_line((a+5,b),(a+5,b+3),color=(.75,.54,0),width=2)
counts=defaultdict(int)
for a,b,t,c in sorted(fk,key=lambda f:abs(pos[f[0]][0]-pos[f[2]][0])):
 idx=counts[t,c];counts[t,c]+=1
 ends=[(x+(-2 if x<pos[t][0] else 2),y+((idx+1)//2)*(1 if idx%2 else -1)) for x,y in ports[t,c]]
 starts=[(x+(-2 if x<pos[a][0] else 2),y) for x,y in ports[a,b]]
 path=route(starts,ends);used.update(path)
 for z,n in zip(path,path[1:]):marks.update([(*z,n),(*n,z)])
 points=[xy(*path[0])]+[xy(*q) for z,q,n in zip(path,path[1:],path[2:]) if z[0]!=n[0] and z[1]!=n[1]]+[xy(*path[-1])]
 p.draw_polyline(points,color=(1,1,1),width=3.7);p.draw_polyline(points,color=gray,width=1.35)
 for i,tab in [(0,a),(-1,t)]:
  x,y=path[i];end=pos[tab][0]+(w if x>pos[tab][0] else 0)
  p.draw_line(xy(x,y),xy(end,y),color=gray,width=1.2)
  if i==0:
   for j in (-.57,.57):p.draw_circle(xy((x+end)/2+j,y),3.35,color=black,fill=(1,1,1),width=1.1)
  elif tab=='GIAOVIEN' and a=='NGUOIDUNG':key((x+end)/2,y)
  else:key((x+end)/2,y)
for t,(x,y,h) in pos.items():
 p.draw_rect((*xy(x,y),*xy(x+w,y+h)),color=gray,fill=(1,1,1),width=1.4)
 p.draw_rect((*xy(x,y),*xy(x+w,y+3)),color=gray,fill=(.92,.93,.94),width=1)
 p.insert_text(xy(x+.65,y+2.35),t,fontname='hebo',fontsize=min(14,(w-1)*scale/fitz.get_text_length(t,fontname='hebo',fontsize=1)),color=black)
 for i,c in enumerate(cols[t]):
  yy=y+3+i*3
  p.draw_line(xy(x,yy+3),xy(x+w,yy+3),color=(.82,.84,.86),width=.72)
  if (t,c) in pk:key(x+1.75,yy+1.55)
  p.insert_text(xy(x+4,yy+2.26),c,fontsize=13.5,color=black)
 p.draw_line(xy(x+3.45,y+3),xy(x+3.45,y+h),color=gray,width=.75)
doc.save('docs/QuanHe_B.pdf',deflate=True,garbage=4)
from pathlib import Path
Path('docs/QuanHe_B.svg').write_text(p.get_svg_image(),'utf-8')
p.get_pixmap(matrix=fitz.Matrix(.52,.52)).save('docs/rel.png')

