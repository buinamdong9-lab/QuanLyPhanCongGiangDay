# Biên bản đối chiếu báo cáo CSDL Nhóm 8

Ngày kiểm tra 15/12/2026. Nguồn dữ liệu là PhanCongGiangDay trên .\SQLEXPRESS, lược đồ dbo. Các phép đếm phản ánh thời điểm truy vấn và có thể thay đổi khi dữ liệu thay đổi.

## Tài liệu và hình thức

Đã xuất báo cáo bằng Microsoft Word và cập nhật mục lục. PDF gồm 94 trang. Các phần đều có lề trái 3 cm, phải 1,5 cm, trên và dưới 2 cm. Văn bản dùng Times New Roman, công thức dùng Word Equation và Cambria Math. Mã SQL dùng Cascadia Mono 9,5 pt theo mẫu RTF lấy trực tiếp từ SSMS 22. Các mệnh đề CASCADE được bổ sung theo metadata khóa ngoại và định dạng theo mẫu. Mã vẫn là văn bản chỉnh sửa được.

Sau khi thay hai bảng trên bìa bằng bố cục của mẫu và sắp xếp lại phần phân công, bản mới có 64 bảng, 30 hình nhúng và 97 đối tượng công thức. Đã xem ảnh thu nhỏ của toàn bộ các trang, kiểm tra chi tiết bìa, sơ đồ và các bảng có nhãn dài, điều chỉnh độ rộng cột và xuất lại. Chưa kiểm tra bản in giấy.

Hình 1.1 ở trang 7 trình bày 12 thực thể và 16 liên kết cùng thuộc tính của mô hình nghiệp vụ ban đầu. Các khóa ngoại được biểu diễn qua quan hệ. Hình 1.2 ở trang 12 hiển thị đủ 15 bảng và 102 cột của lược đồ sau khi bổ sung tài khoản, nhật ký, định mức, thông tin duyệt và các cột tính toán. Hình được dựng lại theo cách hiển thị SSMS, sắp xếp theo nhóm để không ẩn trường. Hình 3.1 sử dụng lại mô hình này để đối chiếu phần cài đặt.

## Phạm vi kiểm tra

Đã đọc danh mục SQL Server, đối chiếu tên và thứ tự 102 cột trong 15 bảng đặc tả, 20 khóa ngoại, 31 điều kiện CHECK, 11 giá trị mặc định, 6 cột tính toán và các khóa duy nhất. DDL là bản mô tả cấu trúc, không phải bản sao lưu. Chưa chạy dựng lại toàn bộ CSDL từ DDL.

Đã kiểm kê 83 thủ tục nghiệp vụ, 8 bộ kích hoạt, 3 hàm bảng nội tuyến và 3 khung nhìn. Đối chiếu tĩnh tên thủ tục trong DAL gồm tên đầy đủ và tên ghép bằng tiền tố. Có 10 Form và 17 UserControl tương ứng với bảng 4.1. Không coi sự hiện diện của mã nguồn là bằng chứng đã chạy tất cả các màn hình.

Đã chạy 40 truy vấn đối chiếu Chương 2 và 60 truy vấn đọc Chương 3. Các bảng Chương 2 trích tối đa ba dòng, không cam kết thứ tự khi thiếu ORDER BY. Số dòng là bằng chứng thực thi, chưa phải chứng minh độc lập tính đúng của mọi biểu thức. Bài 14 sử dụng nối ngoài để giữ cả giáo viên chưa có phân công. Ở bài 6, nối đúng theo MaLHP trả về 30 giáo viên, còn nối thêm TrangThai cho tập rỗng. Câu 51 áp dụng DATEFIRST = 7 theo phiên kiểm tra.

Đã kiểm tra 80 khối mã trong Word so với bản SQL, bỏ qua khác biệt khoảng trắng. Trong tệp SQL, phần tạo bảng và định nghĩa đối tượng được chuyển thành chú thích để tránh vô tình thay đổi CSDL. Chỉ các truy vấn đọc được để ở dạng thực thi. Chọn đúng CSDL PhanCongGiangDay trong SSMS trước khi chạy. Các lệnh GO phân tách từng khối.

## Thay đổi ở các bài lập trình

Các ví dụ _Demo được thay bằng định nghĩa có thật. Nội dung câu hỏi được điều chỉnh theo chức năng của đối tượng. Các câu 31–34 và 71–74 phản ánh tám trigger đang cài đặt. Câu 40 dùng sp_ThongKeGioDay vì hệ thống không có thủ tục sp_BaoCao_TongHopHocKy. Bảng dưới ghi đối tượng thay thế cho từng câu. Chưa thực hiện các giao dịch ghi hoặc thử các nhánh lỗi.

| Câu | Đối tượng đối chiếu |
|---:|---|
| 31 | `dbo.trg_Lich_KiemTraTrungPhong` |
| 32 | `dbo.trg_PhanCong_ChongTrungDuyet` |
| 33 | `dbo.trg_LHP_LCN_CungKhoa` |
| 34 | `dbo.trg_LCN_DoiKhoaKhiDaGhep` |
| 35 | `dbo.fn_TienDoLopHocPhan` |
| 36 | `dbo.fn_KhoiLuongGiaoVien` |
| 37 | `dbo.sp_PhanCongGiangDay` |
| 38 | `dbo.sp_ThemLichGiangDay` |
| 39 | `dbo.sp_GoiY_PhanCong` |
| 40 | `dbo.sp_ThongKeGioDay` |
| 71 | `dbo.trg_Lich_NgayTrongHocKy` |
| 72 | `dbo.trg_NguoiDung_GiuAdmin` |
| 73 | `dbo.trg_LopHocPhan_DoiKyCoLich` |
| 74 | `dbo.trg_HocKy_DoiNgayCoLich` |
| 75 | `dbo.fn_DoiChieuDinhMucGV` |
| 76 | `dbo.vw_ChiTietPhanCong` |
| 77 | `dbo.sp_PhanCong_Duyet` |
| 78 | `dbo.sp_PhanCong_TuChoi` |
| 79 | `dbo.sp_GoiY_LichGiangDay` |
| 80 | `dbo.sp_Dashboard_TongQuan` |

## Điểm cần kiểm thử trên bản sao

1. Hủy rồi thêm lại buổi cùng phòng, ngày và tiết đầu. Chỉ mục duy nhất không lọc trạng thái Nghỉ.
2. Kiểm tra quyền thay đổi lịch của Trưởng khoa giữa FrmMain, LichBLL và sp_Lich_Sua. Thử cả trường hợp chuyển trạng thái sang Nghỉ.
3. Kiểm tra hai yêu cầu lập lịch đồng thời, xử lý mã trả về của sp_getapplock và hoàn tác khi một bước thất bại.
4. Làm rõ quy tắc SoTietMon khi cùng môn có nhiều dòng trên một phiếu và cách truy vết từ phiếu sang phân công lớp.
5. Hai giao diện AI đang dùng AiMockFrontendAdapter. Chưa kiểm thử dịch vụ AI bên ngoài.

## Kết quả truy vấn đọc

| Bài Chương 2 | Số dòng | Câu Chương 3 | Số dòng |
|---:|---:|---:|---:|
| 1 | 30 | 1 | 184 |
| 2 | 170 | 2 | 7 |
| 3 | 35 | 3 | 17 |
| 4 | 12 | 4 | 29 |
| 5 | 23 | 5 | 156 |
| 6 | 30 | 6 | 17 |
| 7 | 156 | 7 | 170 |
| 8 | 11 | 8 | 117 |
| 9 | 142 | 9 | 11 |
| 10 | 31 | 10 | 312 |
| 11 | 13 | 11 | 182 |
| 12 | 30 | 12 | 142 |
| 13 | 7 | 13 | 621 |
| 14 | 184 | 14 | 54 |
| 15 | 29 | 15 | 138 |
| 16 | 54 | 16 | 7 |
| 17 | 138 | 17 | 115 |
| 18 | 11 | 18 | 312 |
| 19 | 53 | 19 | 29 |
| 20 | 29 | 20 | 17 |
| 21 | 120 | 21 | 182 |
| 22 | 17 | 22 | 84 |
| 23 | 674 | 23 | 34 |
| 24 | 6 | 24 | 53 |
| 25 | 15 | 25 | 24 |
| 26 | 7 | 26 | 59 |
| 27 | 93 | 27 | 2 |
| 28 | 184 | 28 | 53 |
| 29 | 107 | 29 | 170 |
| 30 | 28 | 30 | 7 |
| 31 | 6 | 41 | 120 |
| 32 | 3 | 42 | 7 |
| 33 | 7 | 43 | 16 |
| 34 | 17 | 44 | 18 |
| 35 | 3 | 45 | 313 |
| 36 | 34 | 46 | 3 |
| 37 | 24 | 47 | 93 |
| 38 | 28 | 48 | 33 |
| 39 | 24 | 49 | 7 |
| 40 | 15 | 50 | 4 |
|  |  | 51 | 106 |
|  |  | 52 | 7 |
|  |  | 53 | 24 |
|  |  | 54 | 33 |
|  |  | 55 | 164 |
|  |  | 56 | 14 |
|  |  | 57 | 28 |
|  |  | 58 | 17 |
|  |  | 59 | 20 |
|  |  | 60 | 7 |
|  |  | 61 | 34 |
|  |  | 62 | 17 |
|  |  | 63 | 30 |
|  |  | 64 | 11 |
|  |  | 65 | 7 |
|  |  | 66 | 38 |
|  |  | 67 | 11 |
|  |  | 68 | 142 |
|  |  | 69 | 9 |
|  |  | 70 | 115 |

## Mã kiểm tra SHA-256

Nhom8_BaocaoCSDL_TongKet_final.docx  
32c334b2423d908818285b79de3eb7544c3848ed05193af09e5482323f9ecc64

Nhom8_BaoCaoCSDL_HoanThien.docx  
ad92fc1bd4b92f9faeee7196b3f3e88315432a6ccf1719defb427a01ec4fe148

Nhom8_BaoCaoCSDL_HoanThien.pdf  
6ab0505cc4a8b419766a485c54552701e433878d05f6001020f1eedaa21ac300

Nhom8_SQL_DoiChieu.sql  
b5f5c34668805ffe6b14aa6a2de2f89cbbd5572bb449cebdf08fc2f83de9e3ff

