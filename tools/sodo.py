from pathlib import Path
import pyodbc,subprocess
conn=pyodbc.connect(r'DRIVER={ODBC Driver 18 for SQL Server};Server=.\SQLEXPRESS;Trusted_Connection=yes;TrustServerCertificate=yes;Database=PhanCongGiangDay_Final')
q=lambda sql:conn.execute(sql).fetchall()
fk=q("select object_name(parent_object_id),col_name(parent_object_id,parent_column_id),object_name(referenced_object_id),col_name(referenced_object_id,referenced_column_id) from sys.foreign_key_columns order by 1,2")
pk={(a,b) for a,b in q("select object_name(i.object_id),col_name(i.object_id,c.column_id) from sys.indexes i join sys.index_columns c on i.object_id=c.object_id and i.index_id=c.index_id where i.is_primary_key=1")}
tables={}
for t,c in q("select t.name,c.name from sys.tables t join sys.columns c on c.object_id=t.object_id where schema_name(t.schema_id)='dbo' order by t.name,c.column_id"):tables.setdefault(t,[]).append(c)
out=Path('docs')
def draw(name,body):
 p=out/(name+'.dot')
 p.write_text('digraph G {graph [pad=0.35,ranksep=1,nodesep=0.55,rankdir=LR,bgcolor="white",splines=polyline];node[fontname="Arial",fontsize=11,shape=plain];edge[fontname="Arial",fontsize=9,color="#697b86",arrowsize=.8];\n'+'\n'.join(body)+'\n}',encoding='utf8')
 for fmt in ('svg','pdf'):subprocess.run(['dot','-T'+fmt,str(p),'-o',str(p.with_suffix('.'+fmt))],check=True)
body=[]
for t,cols in tables.items():
 rows=''
 for c in cols:
  key='PK' if (t,c) in pk else 'FK' if any(f[:2]==(t,c) for f in fk) else ' '
  rows+=f'<TR><TD><FONT COLOR="#825000">{key}</FONT></TD><TD PORT="{c}" ALIGN="LEFT">{c}</TD></TR>'
 body.append(f'{t} [label=<<TABLE BORDER="1" COLOR="#9CA6AE" CELLBORDER="1" CELLSPACING="0" CELLPADDING="4"><TR><TD BGCOLOR="#ECEEF0" COLSPAN="2" ALIGN="LEFT"><B>{t}</B></TD></TR>{rows}</TABLE>>];')
for a,b,c,d in fk:body.append(f'{c}:{d}:e -> {a}:{b}:w [dir=both,arrowtail=tee,arrowhead={"odottee" if b in ("MaCT","MaCTDieuChinh") or a=="NGUOIDUNG" else "crow"}];')
draw('QuanHe_B',body)
body=['node[shape=box,style=filled,fillcolor="#edf5f1",color="#2b5948",margin="0.16,0.12"];']
for t in tables:
 if t!='LHP_LCN':
  header='<B>'+t+'</B>'
  fields=[('<U>'+z+'</U>') if (t,z) in pk else z for z in tables[t] if (t,z) in pk or not any(f[0]==t and f[1]==z for f in fk)]
  body.append(t+' [label=<'+header+'<BR/>'+('<BR/>'.join(', '.join(fields[i:i+3]) for i in range(0,len(fields),3)))+'>];')
labels={'MaHK':'Thuộc kỳ','MaBM':'Phụ trách','MaKhoa':'Quản lý','MaPhieu':'Gồm','MaMH':'Mở lớp','MaGV':'Giao nhiệm vụ','MaLHP':'Theo lớp','MaPhong':'Tại phòng','MaPC':'Xếp lịch','MaCT':'Triển khai','MaYC':'Chi tiết','MaCTDieuChinh':'Cập nhật','MaPCCu':'Tham chiếu cũ','NguoiTao':'Lập','NguoiNop':'Nộp','NguoiDuyet':'Duyệt','NguoiTrienKhai':'Triển khai','NguoiDeXuat':'Đề xuất','NguoiDeNghi':'Đề nghị'}
nulls={(a,b) for a,b in q("select object_name(object_id),name from sys.columns where is_nullable=1")}
for i,(a,b,c,d) in enumerate(fk):
 if a=='LHP_LCN':continue
 card='0,1' if (a,b) in nulls else '1,1'
 other='0,1' if b in ('MaCT','MaCTDieuChinh') or a=='NGUOIDUNG' else '0,n'
 title=labels.get(b,b)
 if a=='NGUOIDUNG':title='Tài khoản'
 body.append(f'r{i}[shape=diamond,fillcolor="#fff6df",label="{title}"];{c}->r{i}[dir=none,taillabel="({other})"];r{i}->{a}[dir=none,headlabel="({card})"];')
body.append('ghep[shape=diamond,fillcolor="#fff6df",label="Học ghép"]; LOPHOCPHAN->ghep[dir=none,taillabel="(0,n)"];ghep->LOPCHUYENNGANH[dir=none,headlabel="(0,n)"];')
draw('ERD_B',body)
