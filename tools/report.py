from pathlib import Path
import re,docx,pyodbc,copy
from docx.shared import Pt,Cm,RGBColor
from docx.oxml import OxmlElement
from docx.oxml.ns import qn
from docx.table import Table
from docx.text.paragraph import Paragraph
from docx.enum.text import WD_ALIGN_PARAGRAPH as Align
from collections import defaultdict
import pymupdf as fitz
source=next(Path('../QuanLyPhanCongGiangDay').glob('*v6.docx'))
d=docx.Document(source);P=d.paragraphs;T=d.tables
out=Path('BaoCao');docs=Path('docs')
db=pyodbc.connect(r'DRIVER={ODBC Driver 18 for SQL Server};Server=.\SQLEXPRESS;Database=PhanCongGiangDay_Final;Trusted_Connection=yes;TrustServerCertificate=yes',autocommit=True)
def q(s):return db.execute(s).fetchall()
def one(s):return db.execute(s).fetchval()
def rm(v):
 e=v._element
 if e.getparent() is not None:e.getparent().remove(e)
def setp(i,text):
 p=P[i];p.clear();p.add_run(text)
def sql(i):return any(r.font.name=='Cascadia Mono' for r in P[i].runs)
idx=[i for i in range(626,2598) if re.match(r'Câu \d+\.',P[i].text)]+[2598]
assert len(idx)==81
items=[];logs=[]
for n,(a,b) in enumerate(zip(idx,idx[1:]),1):
 code=[i for i in range(a+1,b) if sql(i)]
 if not code:print('Missing',n);continue
 x,y=min(code),max(code)
 text='\n'.join(P[i].text for i in range(x,y+1)).strip()
 if n<=30 or 41<=n<=70:
  if n==44:
   text=text.replace('COUNT(ct.MaCT) AS SoChiTietMon','COUNT(DISTINCT ct.MaLHP) AS SoLop')
   setp(a,'Câu 44. Thống kê số lớp học phần và tổng số tiết đã ghi trên từng phiếu.')
  if n==45:
   text=text.replace('ct.SoTietMon','mh.TongSoTiet').replace('JOIN dbo.MONHOC                AS mh ON mh.MaMH   = ct.MaMH','JOIN dbo.LOPHOCPHAN AS h ON h.MaLHP = ct.MaLHP\nJOIN dbo.MONHOC AS mh ON mh.MaMH = h.MaMH')
  if re.search(r'\b(INSERT|UPDATE|DELETE|DROP|ALTER|CREATE|EXEC|TRUNCATE|MERGE|INTO)\b',text,re.I):
   print('check',n,text[:60]);continue
  try:
   r=q(text);logs.append(f'{n}\t{len(r)}')
   if y+1<b and P[y+1].text and not re.match(r'^[a-z]\)',P[y+1].text):
    desc=P[y+1].text
    desc=re.sub(r'\b[\d.]+(?= (?:dòng|bản ghi|kết quả))',f'{len(r):,}'.replace(',','.'),desc)
    if n==18:desc=desc.replace('312 phân công',str(len(r))+' phân công')
    if not re.search(r'dòng|bản ghi|kết quả',desc):print('result',n,desc[:60])
    setp(y+1,desc)
  except Exception as e:print('ERROR',n,str(e)[:170])
 else:
  obj=re.search(r'dbo\.(\w+)',text).group(1)
  if n in (37,77,78):
   obj,title,desc={37:('sp_B_Ghi','Ghi, duyệt và triển khai phiếu theo lớp học phần','Thủ tục kiểm tra người thực hiện, phiên bản phiếu và số tiết trước khi chuyển trạng thái. Chỉ lệnh triển khai của Admin mới sinh phân công từ phiếu đã duyệt.'),77:('sp_AutoDoc','Lấy dữ liệu đầu vào cho hai thuật toán','Chủ nhiệm bộ môn đọc năng lực theo phiếu đang lập. Admin nhận lịch đã có, sĩ số, phòng học và các thời gian cần loại trừ.'),78:('sp_LuuLichHangLoat','Lưu phương án xếp lịch đã xác nhận','Sau khi lấy khóa giao dịch, thủ tục kiểm tra dữ liệu hiện hành. Nếu phát hiện một buổi không hợp lệ, SQL Server hoàn tác cả lô.')}[n]
   setp(a,f'Câu {n}. {title}');setp(a+1,desc)
  text=one("select object_definition(object_id('dbo."+obj+"'))")
  if not text:print('missing',obj);continue
  logs.append(f'{n}\t{obj}')
 items.append((n,a,x,y,text.strip()))
(out/'Nhom8_SQL_DoiChieu.sql').write_text('USE [PhanCongGiangDay_Final]\nGO\n'+'\nGO\n'.join('-- '+P[a].text+'\n'+(text if n<=30 or 41<=n<=70 else "EXEC sys.sp_helptext N'dbo."+dict(z.split('\t') for z in logs)[str(n)]+"';") for n,a,x,y,text in items)+'\nGO\n','utf-8-sig')
(docs/'SQL80.txt').write_text('\n'.join(logs),'utf-8-sig')
print(len(items))

from algebra import queries
import datetime
def cell(c,text):
 p=c.paragraphs[0];r=p.runs[0] if p.runs else p.add_run()
 for a in p.runs[1:]:a.clear()
 r.text=str(text)
 r.font.name='Times New Roman';r.font.size=Pt(11);r.font.color.rgb=RGBColor(0,0,0)
def row(r,v):
 for c,s in zip(r.cells,v):cell(c,s)
def add(t,v):
 el=copy.deepcopy(t.rows[-1]._tr);t._tbl.append(el);row(t.rows[-1],v)
def before(i,text,style=31):
 z=copy.deepcopy(P[style]._p);P[i]._p.addprevious(z);p=Paragraph(z,d);p.clear();p.add_run(text);return p
def pic(i,file,width=16.1,height=11):
 from PIL import Image
 f=Path(file)
 if f.suffix=='.pdf':
  page=fitz.open(f)[0];f=f.with_suffix('.png');page.get_pixmap(matrix=fitz.Matrix(4200/page.rect.width,4200/page.rect.width)).save(f)
 w,h=Image.open(f).size
 p=P[i];p.clear();p.alignment=Align.CENTER;p.paragraph_format.keep_with_next=True;p.paragraph_format.line_spacing=1
 p.add_run().add_picture(str(f),width=Cm(min(width,height*w/h)))
def table(i,template):
 e=copy.deepcopy(T[template]._tbl);P[i]._p.addprevious(e);return Table(e,d)
def populate(t,rows):
 for r in list(t.rows)[2:]:t._tbl.remove(r._tr)
 row(t.rows[1],rows[0])
 for r in rows[1:]:add(t,r)
def protect(t):
 for i,r in enumerate(t.rows):
  props=r._tr.get_or_add_trPr();props.append(OxmlElement('w:cantSplit'))
  if i==0:props.append(OxmlElement('w:tblHeader'))
  for c in r.cells:
   for p in c.paragraphs:
    p.paragraph_format.keep_with_next=i==0
    for run in p.runs:
     if i==0:run.bold=True
for i in [38,39,42,46,47,48,55,76,78,82,83,91,92,93,95,109,111,112,148,342,380,621,622,624,2602,2605,2666,2667,2668,2670,2671,2672,2674,2675,2676,2681,2682,2683,2686,2721,2724,2727,2728,2732,2733,2734,2735,2736]:
 pass
changes={
38:'Khoa giao các lớp học phần cho bộ môn trên phiếu. Chủ nhiệm bộ môn chọn giáo viên, vai trò và số tiết cho từng lớp rồi nộp phiếu. Trưởng khoa có thể trả lại kèm lý do hoặc duyệt nội dung đã nhận.',
39:'Sau khi kiểm tra phiếu đã duyệt, quản trị viên chọn Triển khai phiếu. Hệ thống ghi các phân công trong cùng một giao dịch. Nếu cần đổi giáo viên hoặc số tiết sau đó, bộ môn lập đề nghị riêng để khoa xét duyệt. Phiếu ban đầu được giữ nguyên.',
42:'Chủ nhiệm bộ môn có thể tự chọn giáo viên hoặc yêu cầu hệ thống đề xuất phương án cho cả phiếu. Các dòng đã khóa trong phiên làm việc được giữ lại. Trước khi nộp, bộ môn phải giao đủ số tiết giảng chính của từng môn. Khối lượng trợ giảng được theo dõi riêng.',
46:'Dữ liệu khảo sát có 172 lớp học phần và 373 liên kết với 33 lớp chuyên ngành. Có 22 lớp học phần tổ chức cho học viên thuộc nhiều khoa. Khi xếp lịch, chỉ cần hai lớp học phần có chung một lớp chuyên ngành thì các buổi của chúng không được trùng tiết.',
47:'Mỗi buổi gắn với một phân công phụ trách. Khi có giáo viên phối hợp, hệ thống lưu thêm mã phân công trợ giảng cho chính buổi đó. Chẳng hạn, ba tiết thực hành có hai giáo viên tham gia vẫn chỉ chiếm ba tiết của lớp và của phòng.',
48:'Một bộ môn có tối đa một phiếu chính trong một học kỳ và có thể nhận phiếu bổ sung. Mỗi phân công có một nguồn, hoặc dòng trên phiếu đã triển khai, hoặc dòng điều chỉnh được khoa chấp nhận.',
50:'Ở bước khảo sát, nhóm nhận diện 12 tập thực thể và 16 liên kết theo nghiệp vụ ban đầu. Hình 1.1 dùng hình chữ nhật cho tập thực thể, hình thoi cho liên kết và gạch chân thuộc tính khóa. Các quan hệ về điều chỉnh và xếp lịch được bổ sung khi hoàn thiện thiết kế.',
55:'Trong mô hình khảo sát, một dòng giao môn có thể chưa xác định giáo viên. Khi triển khai, nhóm thay đơn vị giao việc trên phiếu bằng lớp học phần để phân biệt các lớp cùng học một môn.',
76:'Để xác định chính xác lớp được giao, nhóm thay MaMH trên chi tiết phiếu bằng MaLHP. Từ lớp học phần có thể tra cứu môn học và học kỳ. Số tiết tại thời điểm duyệt được giữ lại để đối chiếu khi chương trình đào tạo thay đổi.',
78:'Hai quan hệ YEUCAUDIEUCHINH và CHITIET_DIEUCHINH ghi lại đề nghị, người xét duyệt và phương án trước, sau thay đổi. Năm quan hệ khác mô tả năng lực theo môn, ngày nghỉ, lịch bận, yêu cầu phòng và giáo viên phối hợp. Lược đồ hoàn chỉnh có 22 bảng nghiệp vụ.',
82:'MaPhieu xác định nội dung một phiếu. Chỉ mục duy nhất trên cặp MaHK và MaBM chỉ áp dụng cho phiếu chính. Vì cùng bộ môn có thể nhận nhiều phiếu bổ sung trong một kỳ, cặp thuộc tính này không phải khóa ứng viên của toàn bộ quan hệ.',
83:'MaLich xác định một buổi học. Chỉ mục theo phòng và ngày hỗ trợ tìm khoảng tiết giao nhau. Hai buổi bắt đầu ở các tiết khác nhau vẫn có thể trùng thời gian. Điều kiện này cần được kiểm tra trên khoảng tiết, đồng thời loại buổi nghỉ.',
91:'Xét quan hệ giả định R(MaCT, MaLHP, MaMH, MaGV, VaiTro, SoTietPhanCong). MaCT xác định các thuộc tính còn lại. Mỗi lớp học phần thuộc một môn nên MaLHP xác định MaMH. Một lớp có thể có nhiều giáo viên nên MaLHP không phải siêu khóa của R.',
92:'Nhóm tách R thành R₁(MaLHP, MaMH) và R₂(MaCT, MaLHP, MaGV, VaiTro, SoTietPhanCong). Phần giao là MaLHP, khóa của R₁. Mỗi dòng R₂ nối với đúng một dòng của R₁ nên phép phân rã không làm mất thông tin hoặc sinh thêm bộ.',
93:'Phụ thuộc từ MaLHP đến MaMH được bảo toàn trong R₁. MaCT xác định các thuộc tính của R₂ và xác định MaMH qua MaLHP. Trong thiết kế thực tế, LOPHOCPHAN lưu liên hệ lớp và môn. CHITIET_PHIEUPHANCONG tham chiếu lớp và lưu thêm số tiết tại thời điểm duyệt.',
95:'Hình 1.2 thể hiện 154 cột và 39 khóa ngoại của 22 bảng nghiệp vụ. Hai bảng lưu phiếu theo môn của hệ thống trước nằm trong lược đồ archive và không tham gia quy trình ghi mới. Bản sơ đồ PDF đi kèm cho phép phóng to từng liên kết.',
109:'Trong phiên bản trình diễn, trợ lý nhận diện từ khóa và trả lời theo mẫu. Cửa sổ phân tích nhận các số liệu tổng hợp đã lọc. Hình 1.3 minh họa phương án tích hợp mô hình ngôn ngữ trong tương lai.',
111:'Hình 1.3. Kiến trúc dự kiến khi tích hợp mô hình ngôn ngữ',
112:'Hai chức năng tự động hoạt động độc lập với trợ lý. Bộ giải CP-SAT nhận biến quyết định, điều kiện ràng buộc và hàm mục tiêu từ ứng dụng C#. Kết quả dự kiến chỉ được ghi khi người phụ trách xác nhận.',
148:'Bảng sau quy ước ký hiệu cho 15 quan hệ được dùng trong các bài tập. Ký hiệu # đứng trước thuộc tính tham chiếu. Các quan hệ hỗ trợ lập lịch và điều chỉnh được đặc tả ở mục 1.7.',
342:'Thống kê số lớp học phần đã mở trong mỗi học kỳ, kể cả học kỳ chưa có lớp.',
380:'Để cài đặt trên SQL Server, nhóm tạo các bảng danh mục trước, sau đó tạo phiếu, nguồn phân công và các quan hệ phục vụ lập lịch. Đoạn mã sau minh họa các ràng buộc chính. Bộ lệnh cài đặt đầy đủ nằm trong thư mục db của ứng dụng.',
621:'Trong 39 khóa ngoại, MaCT và MaCTDieuChinh xác định hai nguồn hình thành một phân công. Ràng buộc CHECK yêu cầu đúng một trong hai thuộc tính có giá trị. Chỉ mục duy nhất có điều kiện ngăn một dòng nguồn sinh hai phân công.',
622:'Khi cần thay đổi phân công, hệ thống ghi thời điểm kết thúc hiệu lực và giữ dòng cũ để tra cứu lịch sử. Lịch hiện có không tự chuyển sang giáo viên mới. Với buổi nghỉ, cán bộ cập nhật trạng thái để giữ thông tin về ngày và phòng.',
624:'Mỗi học viên thực hiện 30 truy vấn đọc và phân tích 10 đối tượng SQL. Các số liệu được ghi nhận trước khi trình diễn trên bộ dữ liệu có lịch sử học kỳ I và các lớp mô phỏng học kỳ II. Mã định nghĩa dùng để nghiên cứu, không chạy lại trên các đối tượng đã tồn tại.',
2602:'Bảng 4.1. Các cửa sổ và thành phần giao diện của ứng dụng',
2605:'Quyền mở màn hình khác với quyền ghi dữ liệu. Trưởng khoa có thể xem chi tiết nhưng chỉ được duyệt hoặc trả lại phiếu thuộc khoa mình. Bộ môn lập phương án, còn Admin chỉ triển khai nội dung đã được duyệt và quản lý lịch.',
2666:'Hình 4.13a. Danh sách phiếu thuộc phạm vi quản lý của khoa',
2667:'Trưởng khoa chọn học kỳ, bộ môn và các lớp đang mở. Mỗi lớp chỉ thuộc một phiếu. Có thể lọc phiếu theo học kỳ, bộ môn và trạng thái, sau đó nháy đúp vào một dòng để mở rộng phần chi tiết. Khi in hoặc xuất Excel, hệ thống lấy toàn bộ nội dung phiếu, kể cả các dòng ở trang khác.',
2668:'Thủ tục    sp_B_Doc, sp_B_Ghi',
2670:'Hình 4.14. Theo dõi phiếu tại bộ môn',
2671:'Chủ nhiệm bộ môn mở phiếu để xem danh sách lớp và khối lượng cần giao. Trong thời gian chờ khoa duyệt, Chủ nhiệm bộ môn có thể thu hồi phiếu để chỉnh lại phương án. Hệ thống giữ các dòng phân công đã nhập. Phiếu được trả lại hiển thị lý do để người phụ trách điều chỉnh trước lần nộp tiếp theo.',
2672:'Thủ tục    sp_B_Doc, sp_B_Ghi',
2674:'Hình 4.15. Danh sách phiếu chờ Admin triển khai',
2675:'Admin đối chiếu nội dung rồi bấm Triển khai phiếu. Nếu phiên bản phiếu đã thay đổi, ứng dụng yêu cầu tải lại. Một giao dịch thành công tạo toàn bộ phân công của phiếu và chuyển trạng thái sang Đã triển khai.',
2676:'Thủ tục    sp_B_Doc, sp_B_Ghi',
2681:'Hình 4.16. Giao giáo viên, vai trò và số tiết theo lớp học phần',
2682:'Bộ môn có thể khóa từng dòng trong lần lập phương án, chọn giáo viên bằng tay hoặc chạy bộ giải. Nút Áp dụng đưa kết quả về biểu mẫu để kiểm tra. Nút Lưu nháp cho phép tiếp tục xử lý khi còn lớp chưa giao đủ tiết.',
2683:'Thủ tục    sp_AutoDoc, sp_B_Ghi',
2686:'Admin có thể nhập từng buổi hoặc tạo lịch dự kiến cho một học kỳ, khoa, bộ môn, phiếu hay lớp học phần. Hệ thống giữ các buổi đã có và kiểm tra xung đột trước khi ghi.',
2721:'Cả bốn vai trò đều có thể mở trợ lý. Chức năng hỏi đáp hiện dùng từ khóa và mẫu phản hồi để minh họa cách tra cứu bằng tiếng Việt.',
2724:'Người dùng chọn câu hỏi gợi ý hoặc nhập yêu cầu. Khi cần kiểm tra lịch chính thức, giáo viên mở thời khóa biểu theo tuần.',
2727:'Cửa sổ phân tích trình bày nhận xét mẫu dựa trên số liệu tổng hợp theo bộ lọc người dùng vừa chọn.',
2728:'Bảng 4.3 liên hệ thao tác trên từng nhóm màn hình với nguồn dữ liệu và thủ tục được gọi.',
2732:'Nhóm xây dựng 22 bảng nghiệp vụ với 39 khóa ngoại. Mỗi phân công mới có thể truy về chi tiết phiếu hoặc đề nghị điều chỉnh. Khi bộ môn thay giáo viên sau triển khai, phiếu đã duyệt vẫn là căn cứ đối chiếu ban đầu.',
2733:'Bốn mươi bài đại số quan hệ và tám mươi yêu cầu SQL tập trung vào những câu hỏi phát sinh trong quản lý đào tạo, từ xác định khối lượng từng giáo viên đến tìm phòng trống và kiểm tra tiến độ của lớp.',
2734:'Ứng dụng cho phép bộ môn lập phương án phân công và Admin tạo lịch dự kiến. Hai chức năng giữ vai trò hỗ trợ quyết định. Những lớp thiếu giáo viên hoặc thiếu khung giờ được liệt kê để người phụ trách xử lý.',
2735:'Dữ liệu lịch sử dùng quy tắc tính tiết khác quy tắc hiện hành. Kinh nghiệm giảng dạy chỉ là một căn cứ để đề xuất chuyên môn. Việc thay giáo viên chưa tự điều chỉnh lịch đã xếp. Bộ giải lập lịch theo từng phân công nên có thể bỏ lỡ phương án tốt hơn trên toàn học kỳ.',
2736:'Trong giai đoạn tiếp theo, nhóm dự kiến đối chiếu chuyên môn với hồ sơ được xác nhận, thử nghiệm tối ưu đồng thời nhiều lớp và kiểm tra thêm các tình huống nhiều người cùng cập nhật. Trợ lý ngôn ngữ hiện ở mức mô phỏng. Trước khi triển khai thực tế, hệ thống cần thay đổi cách lưu mật khẩu và giới hạn quyền truy cập trực tiếp vào SQL Server.'}
for i,text in changes.items():setp(i,text)
for i in (2677,2679):rm(P[i])
for i,nm in [(2665,'ND011'),(2669,'ND008'),(2673,'ND001'),(2680,'Phieu')]:pic(i,out/(nm+'.png'),16,9.3)
pic(97,docs/'QuanHe_B.pdf',25,15.3)
for i in [98,111,2666,2670,2674,2681]:
 for r in P[i].runs:r.italic=True;r.font.size=Pt(12)
 P[i].alignment=Align.CENTER
def insertpic(i,file,cap):
 p=before(i,'');p.paragraph_format.keep_with_next=True;p.paragraph_format.line_spacing=1;p.alignment=Align.CENTER;p.add_run().add_picture(str(out/file),width=Cm(16))
 p=before(i,cap);p.alignment=Align.CENTER;p.runs[0].italic=True;p.runs[0].font.size=Pt(12)
before(2669,'Trước khi bộ môn nộp phiếu hoặc khi khoa đã trả lại, Trưởng khoa có thể sửa hạn nộp, ghi chú và danh sách lớp. Học kỳ và bộ môn được giữ cố định. Lớp đã có giáo viên phải được giữ lại. Khoa chỉ được xóa phiếu ở trạng thái chờ phân công khi chưa có lớp nào được giao giáo viên.')
insertpic(2669,'SuaPhieu.png','Hình 4.13b. Cập nhật hạn nộp, ghi chú và lớp học phần trên phiếu')
before(2730,'4.2.7. Lập và kiểm tra phương án tự động',2606)
before(2730,'Khi bộ môn xử lý phiếu 25, hệ thống xét giáo viên đang giảng dạy trong bộ môn và có khả năng đảm nhiệm từng môn. Những lớp ít ứng viên được xét trước. Thuật toán tham lam cung cấp lựa chọn ban đầu cho CP-SAT. Mỗi biến nhị phân biểu diễn việc giao một phần việc cho một giáo viên.')
before(2730,'Bộ giải ưu tiên giao đủ tiết chính, sau đó xét trợ giảng, độ phù hợp chuyên môn và chênh lệch định mức. Buổi thực hành có thể có thêm trợ giảng. Với dữ liệu của phiếu 25, môn 73DJ chưa có giáo viên giảng chính thỏa điều kiện trong bộ môn. Ứng dụng giữ trống dòng này để bộ môn kiểm tra.')
insertpic(2730,'PhanCong.png','Hình 4.26. Phương án phân công và lớp còn thiếu giáo viên')
before(2730,'Khi lập lịch, ứng dụng trừ các tiết đã xếp khỏi số tiết được giao. Buổi nghỉ và buổi thi không làm giảm số tiết giảng dạy còn thiếu. Lịch thi vẫn chiếm thời gian của phòng, lớp và giáo viên. Với mỗi buổi, chương trình lọc khung giờ, tìm phòng phù hợp rồi giữ tối đa tám lựa chọn gần ngày dự kiến.')
before(2730,'Bộ giải ưu tiên số tiết xếp được và hạn chế độ lệch so với ngày dự kiến. Các lớp đông được xét trước. Kết quả của mỗi phân công được dùng làm điều kiện khi xếp phân công tiếp theo. Cách xử lý này giới hạn số biến nhưng không bảo đảm tối ưu toàn cục.')
insertpic(2730,'Lich.png','Hình 4.27. Xếp bổ sung lịch học kỳ II trước khi ghi dữ liệu')
before(2730,'Ở lần trình diễn này, 169 buổi dự kiến tương ứng với 504 tiết. Một cảnh báo còn lại liên quan đến khối lượng trợ giảng. Admin xem lưới tuần, kiểm tra cảnh báo và quyết định lưu hoặc thay đổi điều kiện để tạo lại phương án.')
insertpic(2730,'Tuan.png','Hình 4.28. Kiểm tra phương án theo tuần')
before(2730,'Thủ tục    sp_AutoDoc, sp_AutoCauHinh, sp_LuuLichHangLoat')
before(2730,'Khung nhìn    vBuoiGV, vTienDo')
before(2730,'Trigger    trg_B_BaoVeLich, trg_Lich_KiemTraTrungPhong')

import collections
cols=collections.defaultdict(list)
for t,c,k,l,null,calc in q("select t.name,c.name,type_name(c.user_type_id),c.max_length,c.is_nullable,c.is_computed from sys.tables t join sys.columns c on c.object_id=t.object_id where t.schema_id=1 order by c.column_id"):
 cols[t].append((c,k.upper()+('('+str(l//(2 if k=='nvarchar' else 1))+')' if k in ('varchar','nvarchar') else ''),null,calc))
pk=collections.defaultdict(list);fk=collections.defaultdict(dict)
for t,c in q('select object_name(i.object_id),col_name(i.object_id,k.column_id) from sys.indexes i join sys.index_columns k on i.object_id=k.object_id and i.index_id=k.index_id where i.is_primary_key=1 order by k.key_ordinal'):pk[t].append(c)
for t,c,r in q('select object_name(parent_object_id),col_name(parent_object_id,parent_column_id),object_name(referenced_object_id) from sys.foreign_key_columns'):fk[t][c]=r
extra={'YEUCAUDIEUCHINH':'Yêu cầu đổi phân công','CHITIET_DIEUCHINH':'Các dòng trước và sau điều chỉnh','GIAOVIEN_MONHOC':'Năng lực theo môn','NGAYNGHI_HOCKY':'Ngày không xếp lịch','THOIGIANBAN_GIAOVIEN':'Khoảng tiết bận','LICHGIANGDAY_GIAOVIEN':'Phân công phối hợp','YEUCAUPHONG_MONHOC':'Loại phòng theo môn'}
notes=dict(MaYC='Mã yêu cầu',MaCTDC='Mã dòng thay đổi',NguoiDeNghi='Tài khoản đề nghị',NgayDeNghi='Thời điểm gửi',PhienBanGoc='Phiên bản đối chiếu',LyDo='Lý do điều chỉnh',MaPCCu='Phân công trước thay đổi',MucDoPhuHop='Điểm từ 1 đến 5',CoTheGiangChinh='Đủ điều kiện giảng chính',CoTheTroGiang='Có thể trợ giảng',Ngay='Ngày áp dụng',Tu='Tiết đầu',Den='Tiết cuối',ThucHanh='Phân biệt thực hành với lý thuyết',LoaiPhong='Nhóm phòng cần dùng',MaCT='Mã dòng phiếu',MaCTDieuChinh='Dòng điều chỉnh',KetThucHieuLuc='Thời điểm thay thế',PhienBan='Kiểm tra cập nhật đồng thời',KhoaLich='Khóa buổi học',LoaiPhieu='Chính hoặc bổ sung',NguoiTao='Người lập phiếu',NguoiNop='Người nộp',NgayNop='Thời điểm nộp',NguoiTrienKhai='Admin triển khai',NgayTrienKhai='Thời điểm triển khai',LyDoTraLai='Nội dung cần sửa',DuLieuCu='Đánh dấu lịch sử nhập',SoTietKhiDuyet='Số tiết khi duyệt',MaLHP='Mã lớp học phần',MaPC='Mã phân công',MaGV='Mã giáo viên',MaMH='Mã môn',MaHK='Mã học kỳ',MaLich='Mã buổi học',GhiChu='Thông tin bổ sung',NgayDuyet='Ngày duyệt',NguoiDuyet='Người xét duyệt',LyDoTuChoi='Lý do từ chối',TrangThai='Trạng thái xử lý',VaiTro='Vai trò giảng dạy',SoTietPhanCong='Số tiết được giao')
for i in [143,144,146,147]:
 t=P[i].text.split('(')[0];setp(i,t+'('+', '.join(('#' if c in fk[t] else '')+c for c,*_ in cols[t])+')')
for i in [14,15,17,18]+list(range(19,26)):
 if i<19:
  t=P[i+111].text.split()[-1];tab=T[i]
 else:
  t=list(extra)[i-19]
  before(130,'Bảng 1.'+str(i+1)+'. Đặc tả quan hệ '+t,115)
  tab=table(130,4)
  add(T[1],[t,', '.join(pk[t]),'Không có'])
  add(T[61],[t,', '.join(pk[t]),', '.join(fk[t]),extra[t]])
 old={r.cells[0].text:r.cells[-1].text for r in tab.rows}
 data=[]
 for c,k,null,calc in cols[t]:
  keys=[]
  if c in pk[t]:keys.append('PK')
  if c in fk[t]:keys.append('FK')
  if calc:keys.append('Tính toán')
  if c=='MucDoPhuHop':keys.append('1 đến 5')
  data.append([c,'ROWVERSION' if k=='TIMESTAMP' else k,'Có' if null else 'Không',', '.join(keys) or '—',old.get(c,notes.get(c,c))])
 populate(tab,data)
for r in T[61].rows[1:]:
 t=r.cells[0].text
 if t in cols:cell(r.cells[2],', '.join(fk[t]) or 'Không có')
 if t=='CHITIET_PHIEUPHANCONG':cell(r.cells[3],'Giao lớp và số tiết')
cell(T[1].rows[-9].cells[2],'Chỉ duy nhất có điều kiện')
row(T[2].rows[-1],['CHITIET_PHIEUPHANCONG','MaCT → MaLHP, MaGV, VaiTro','Số tiết tại thời điểm duyệt được lưu để đối chiếu với môn học sau này.'])
for i in (14,15,16,17):
 name,kind,fn=[('UcPhieuB','UserControl','Phiếu, triển khai và điều chỉnh'),('FrmPhuongAnB','Form','Lập phiếu và phân công'),('FrmToiUu','Form','Phân công và xếp lịch tự động'),('','', '')][i-14]
 if name:row(T[62].rows[i],[i,name,kind,fn])
rm(T[62].rows[17])
for i,r in enumerate(T[62].rows[1:],1):cell(r.cells[0],i)
row(T[63].rows[5],['Phiếu','Triển khai','Lập và duyệt','Nhận và nộp','Không'])
row(T[63].rows[6],['Phân công','Đối chiếu','Xét duyệt','Chọn giáo viên','Không'])
add(T[63],['Tự động phân công','Không','Không','Trong bộ môn','Không'])
add(T[63],['Tự động lập lịch','Có','Không','Không','Không'])
add(T[63],['Điều chỉnh','Xem','Duyệt','Đề nghị','Không'])
row(T[64].rows[5],['Giao lớp','PHIEUPHANCONG','sp_B_Doc, sp_B_Ghi'])
row(T[64].rows[6],['Phân công','PHANCONGGIANGDAY','sp_B_Ghi, sp_AutoDoc'])
add(T[64],['Xếp tự động','LICHGIANGDAY','sp_LuuLichHangLoat'])
al=[]
for n,query in enumerate(queries,1):
 r=q(query);al.append(str(n)+'\t'+str(len(r)))
 t=T[19+n];cell(T[60].rows[n].cells[-1],len(r))
 if not r:
  rm(t);i=next(i for i,p in enumerate(P[:375]) if p.text.startswith(f'Bảng 2.{n}.'))
  setp(i,P[i].text+' (0 dòng)');before(i+1,'Trong bộ dữ liệu trình diễn, cả 93 môn đã có lớp học phần ở học kỳ II nên phép hiệu trả về tập rỗng.')
 else:
  for j,z in enumerate(list(t.rows)[1:]):
   if j>=len(r):rm(z);continue
   values=[v.strftime('%d-%m-%Y') if isinstance(v,datetime.date) else '—' if v is None else str(v) for v in r[j]]
   row(z,values)
(docs/'DaiSo40.txt').write_text('\n'.join(al),'utf-8-sig')
(out/'DaiSo40.sql').write_text('USE PhanCongGiangDay_Final\nGO\n'+'\nGO\n'.join('-- Bài '+str(n)+'\n'+z for n,z in enumerate(queries,1)),'utf-8-sig')
for t in d.tables:protect(t)
def lines(text):
 for z in text.splitlines():
  if not z.strip():continue
  z=z.expandtabs(4).rstrip()
  z=' '*min(12,len(z)-len(z.lstrip()))+z.lstrip()
  if z.lstrip().startswith('--'):continue
  while len(z)>79:
   quoted=False;br=False;cut=[]
   for i,c in enumerate(z[:79]):
    if c=="'":quoted=not quoted
    if c=='[':br=True
    if c==']':br=False
    if not quoted and not br and c==' ' and i>=23:cut.append(i)
   if not cut or '--' in z:break
   pos=cut[-1];yield z[:pos];z='    '+z[pos:].lstrip()
  yield z
base=copy.deepcopy(P[628]._p)
def codeblock(i,text):
 for line in lines(text):
  el=copy.deepcopy(base);P[i]._p.addprevious(el);p=Paragraph(el,d);p.clear()
  p.paragraph_format.keep_with_next=False;p.paragraph_format.keep_together=True
  p.paragraph_format.left_indent=Cm(0);p.paragraph_format.first_line_indent=Cm(0)
  p.paragraph_format.space_after=Pt(0);p.paragraph_format.line_spacing=1.0;p.alignment=Align.LEFT
  prev='';part=''
  for word in re.findall(r"--.*|N?'(?:''|[^'])*'|[@#]?\w+|[^\w]",line)+[None]:
   if word==None:color=''
   elif word.startswith('--'):color='008000'
   elif "'" in word:color='FF0000'
   elif word.upper() in 'CREATE ALTER TABLE VIEW PROCEDURE PROC TRIGGER FUNCTION DROP AS BEGIN END DECLARE IF ELSE RETURN RETURNS UPDATE INSERT DELETE FROM INTO ON WITH GROUP ORDER BY SELECT WHERE THROW TRY CATCH TRAN TRANSACTION COMMIT ROLLBACK EXEC SET VALUES PRIMARY KEY FOREIGN REFERENCES UNIQUE CONSTRAINT CHECK NOT NULL DEFAULT AND OR IS IN INSTEAD AFTER FOR DISTINCT TOP ASC DESC CASE WHEN THEN OUTPUT UNION ALL HAVING INNER JOIN LEFT RIGHT OUTER APPLY CROSS INDEX IDENTITY VARCHAR NVARCHAR INT BIGINT TINYINT DATE DATETIME DATETIME2 BIT ROWVERSION TIME CHAR SMALLINT'.split():color='0000FF'
   elif word.upper() in 'COUNT SUM ISNULL COALESCE MIN MAX AVG STRING_AGG LEN CONVERT CAST GETDATE SYSDATETIME IIF CONCAT DATEADD DATEDIFF ROW_NUMBER OPENJSON'.split():color='FF00FF'
   elif word in '.,=<>+-*/':color='808080'
   else:color='000000'
   if color!=prev and part:
    r=p.add_run(part);r.font.name='Cascadia Mono';r.font.size=Pt(9.5);r.font.color.rgb=RGBColor.from_string(prev);part=''
   prev=color;part+=word or ''
for n,a,x,y,text in items:
 if n in (44,45) or 31<=n<=40 or n>=71:
  codeblock(x,text)
  for i in range(x,y+1):rm(P[i])
for i in range(520,619):rm(P[i])
for n,fn in enumerate(['01_Base.sql','02_Phieu.sql','07_Optimization.sql']):
 src=Path('db',fn).read_text('utf-8-sig')
 if n==0:
  src=src[src.index('CREATE TABLE dbo.PHANCONGGIANGDAY'):src.index('CREATE UNIQUE INDEX')]
  src+='\n'+'\n'.join(s for s in Path('db',fn).read_text('utf-8-sig').splitlines() if re.match(r'ALTER TABLE (PHANCONGGIANGDAY|LICHGIANGDAY|NHATKY_HETHONG) ',s))
 elif n==1:src=src.split('CREATE TRIGGER')[0]+'\n'+'\n'.join(Path('db/02_ZImport.sql').read_text('utf-8-sig').splitlines()[1:5])
 else:src=src[:src.index('INSERT GIAOVIEN_MONHOC')]+src[src.index('CREATE TABLE NGAYNGHI'):]
 before(619,['Phân công, lịch và nhật ký','Phiếu và hồ sơ điều chỉnh','Các quan hệ hỗ trợ lập lịch và phân công'][n],381)
 codeblock(619,src)
for p in d.paragraphs:
 if p.text.startswith('Hình ') and p.text[5].isnumeric():
  p.paragraph_format.keep_with_next=False;p.paragraph_format.keep_together=True
 if p._p.xpath('.//w:drawing'):p.paragraph_format.keep_with_next=True
rm(P[55])
setp(373,'Bảng 2.41 tổng hợp các phép toán và số dòng thu được. Ở Bài 40, mỗi dòng biểu diễn một cặp tòa nhà và loại phòng. Trong học kỳ I năm học 2026–2027, các phòng được sử dụng cho 2.312 buổi học và 138 buổi thi.')
setp(374,'Số dòng trong các bảng trích dẫn chỉ là một phần của kết quả. Ở Bài 27, học kỳ II đã có lớp của cả 93 môn nên tập kết quả rỗng.')
P[372].paragraph_format.page_break_before=True
t=T[60];extraTable=copy.deepcopy(t._tbl)
for r in list(t.rows)[21:]:rm(r)
T2=Table(extraTable,d)
for r in list(T2.rows)[1:21]:rm(r)
continuation=before(376,'Bảng 2.41. Phép toán chính và quy mô kết quả đối chiếu (tiếp theo)',375)
continuation.paragraph_format.page_break_before=True
continuation._p.addnext(extraTable)
for i in [51,78,131,2605]:
 P[i].paragraph_format.keep_with_next=False
setp(51,'Trong sơ đồ khảo sát, chi tiết phiếu ghi môn cần giao. Khi chuyển sang nghiệp vụ theo lớp, nhóm dùng mã lớp học phần để phân biệt các lớp cùng học một môn.')
setp(131,'Từ lược đồ đã xây dựng, nhóm biểu diễn 40 yêu cầu bằng đại số quan hệ. Các phép tính xét dữ liệu tại thời điểm khởi tạo, gồm lịch sử học kỳ I và các lớp mô phỏng học kỳ II. Chẳng hạn, phép hiệu cho biết môn nào chưa mở lớp trong kỳ được chọn.')
setp(78,'Hệ thống lưu đề nghị điều chỉnh và các dòng liên quan để đối chiếu phương án cũ với phương án được duyệt. Năm quan hệ bổ sung mô tả năng lực theo môn, ngày nghỉ, lịch bận, yêu cầu phòng và giáo viên phối hợp. Lược đồ hoàn chỉnh có 22 bảng nghiệp vụ.')
for p in d.paragraphs:
 if p.text.startswith('Thủ tục    sp_AutoDoc, sp_AutoCauHinh'):p.paragraph_format.keep_with_next=True
 if p.text.startswith('Khung nhìn    vBuoiGV'):p.paragraph_format.keep_with_next=True
 if p.text.startswith('Trong mô hình khảo sát'):rm(p)
before(2730,'4.2.8. Đánh giá phương án và giới hạn thử nghiệm',2606)
before(2730,'Nhóm kiểm tra khả năng xếp lịch trên bốn bộ dữ liệu mô phỏng. Mỗi lớp được giao 45 tiết, gồm 30 tiết lý thuyết và 15 tiết thực hành. Thời lượng một buổi là ba tiết. Các lớp dùng chung 80 mã giáo viên và 33 nhóm học viên theo chu kỳ. Lịch ban đầu của phép thử để trống.')
before(2730,'Bảng 4.4. Kết quả xếp lịch trên các bộ dữ liệu mô phỏng',375)
tt=table(2730,62);row(tt.rows[0],['Lớp','Số buổi','Thiếu tiết','Thời gian (ms)'])
tr=[]
for n in [10,50,170,300]:
 a1=re.findall(r'\d+',Path('docs/Perf'+str(n)+'.txt').read_text('utf-8-sig'))
 tr.append(a1[:4])
populate(tt,tr);protect(tt)
before(2730,'Thời gian trong bảng chỉ tính từ lúc khởi tạo bộ xếp lịch đến khi nhận phương án trong bộ nhớ. Nhóm kiểm tra từng tiết để phát hiện trường hợp dùng chung phòng, giáo viên hoặc nhóm học viên cùng lúc. Các bộ thử này chưa phản ánh đầy đủ lịch bận, lịch thi và biến động nhân sự trong một học kỳ thực tế.')
before(2730,'Khi thử lưu trùng một lô lịch, SQL Server từ chối lần ghi lặp. Nhóm đối chiếu số buổi trước và sau khi hoàn tác giao dịch trên CSDL thử nghiệm. Tình huống này cho thấy cần kiểm tra lại dữ liệu ở thời điểm ghi, kể cả khi phương án đã qua bước kiểm tra trong bộ nhớ.')
before(2598,'3.3. Đối chiếu kết quả triển khai phiếu và lập lịch',32)
before(2598,'Nhóm thực hiện một lần thử trên CSDL riêng để theo dõi thời điểm phát sinh phân công chính thức. Phiếu thử gồm chín lớp của bộ môn An toàn thông tin. Trong lần lập phương án đầu tiên, một lớp còn trống vì thiếu thông tin chuyên môn. Nhóm bổ sung dữ liệu năng lực mô phỏng trong phạm vi giao dịch thử rồi chạy lại với lựa chọn bố trí trợ giảng.')
before(2598,'Sau khi bộ môn nộp phiếu và khoa duyệt, số dòng trong PHANCONGGIANGDAY vẫn giữ nguyên. Chỉ khi Admin triển khai, bảng mới tăng thêm 18 dòng, đúng bằng số dòng phân công đã được chốt trên phiếu.')
before(2598,'Bộ xếp lịch tạo 160 buổi cho chín lớp. Mỗi buổi chỉ có một dòng trong LICHGIANGDAY. Giáo viên phối hợp được ghi qua LICHGIANGDAY_GIAOVIEN nên số tiết sử dụng phòng không bị nhân đôi. Khi lọc thời khóa biểu theo mã trợ giảng, nhóm tra cứu được buổi thực hành mà giáo viên đó tham gia.')
before(2598,'Sau khi đối chiếu, nhóm hoàn tác giao dịch để giữ nguyên dữ liệu thử. Vì vậy, các con số trên phản ánh một lần xử lý trọn quy trình, còn các bảng kết quả ở Chương 2 phản ánh dữ liệu trước khi thử.')
d.save(out/'Nhom8_BaoCaoCSDL_B_Final_Phieu.docx')

