from docx.shared import Cm, Pt
from docx.enum.text import WD_ALIGN_PARAGRAPH
from docx.enum.section import WD_SECTION
from .doc_helpers import apply_a4_margins, add_p, add_styled_table, add_page_number_footer, BLACK

def build_front_matter(doc):
    # --- SECTION 0: COVER PAGE (No page number) ---
    add_p(doc, "BỘ QUỐC PHÒNG", bold=True, align=WD_ALIGN_PARAGRAPH.CENTER, indent=0, space_after=2)
    add_p(doc, "HỌC VIỆN KỸ THUẬT QUÂN SỰ", bold=True, align=WD_ALIGN_PARAGRAPH.CENTER, indent=0, space_after=36)

    p = doc.add_paragraph()
    p.alignment = WD_ALIGN_PARAGRAPH.CENTER
    p.paragraph_format.first_line_indent = Cm(0)
    p.paragraph_format.space_after = Pt(10)
    r = p.add_run("BÁO CÁO BÀI TẬP LỚN")
    r.font.name = "Times New Roman"; r.font.size = Pt(22); r.font.bold = True; r.font.color.rgb = BLACK

    add_p(doc, "MÔN HỌC: CƠ SỞ DỮ LIỆU", bold=True, align=WD_ALIGN_PARAGRAPH.CENTER, indent=0, space_after=30)
    add_p(doc, "ĐỀ TÀI:", bold=True, align=WD_ALIGN_PARAGRAPH.CENTER, indent=0, space_after=10)

    p2 = doc.add_paragraph()
    p2.alignment = WD_ALIGN_PARAGRAPH.CENTER
    p2.paragraph_format.first_line_indent = Cm(0)
    p2.paragraph_format.space_after = Pt(42)
    r2 = p2.add_run("QUẢN LÝ PHÂN CÔNG GIẢNG DẠY CHO GIÁO VIÊN")
    r2.font.name = "Times New Roman"; r2.font.size = Pt(16); r2.font.bold = True; r2.font.color.rgb = BLACK

    info_rows = [
        ["Nhóm thực hiện:", "Nhóm 8"],
        ["Thành viên:", "1. Lê Anh Minh\n2. Bùi Nam Đông"],
        ["Hệ quản trị CSDL:", "Microsoft SQL Server 2025 Express (.\\SQLEXPRESS)"],
        ["Nền tảng ứng dụng:", "C# .NET 10 Windows Forms (AntdUI, ADO.NET, BCrypt)"],
        ["Cơ sở dữ liệu:", "PhanCongGiangDay (15 bảng nghiệp vụ, 83 SP, 3 FN, 3 View, 8 Trigger)"]
    ]
    add_styled_table(doc, ["Thông tin đồ án", "Chi tiết thực tế"], info_rows, [5.5, 11.0])

    add_p(doc, "", indent=0, space_after=48)
    add_p(doc, "HÀ NỘI, NĂM 2026", bold=True, align=WD_ALIGN_PARAGRAPH.CENTER, indent=0, space_after=0)

    # --- SECTION 1: BODY (With page numbers centered in footer) ---
    sec1 = doc.add_section(WD_SECTION.NEW_PAGE)
    apply_a4_margins(sec1)
    add_page_number_footer(sec1)

    p_pc = doc.add_paragraph()
    p_pc.alignment = WD_ALIGN_PARAGRAPH.CENTER
    p_pc.paragraph_format.first_line_indent = Cm(0)
    p_pc.paragraph_format.space_after = Pt(8)
    r_pc = p_pc.add_run("BẢNG PHÂN CÔNG NHIỆM VỤ THÀNH VIÊN NHÓM 8")
    r_pc.font.name = "Times New Roman"; r_pc.font.size = Pt(13); r_pc.font.bold = True

    pc_rows = [
        ["1", "Lê Anh Minh", "Khảo sát nghiệp vụ, thiết kế ERD, mô hình quan hệ, chuẩn hóa BCNF; Chương 2 (40 phép ĐSQH — Bài 01–20); Chương 3 (Câu 01–40: 20 đa bảng, 10 phức tạp, 10 T-SQL); xây dựng Stored Procedure & Trigger đào tạo/lịch; phát triển giao diện phân công & lập lịch."],
        ["2", "Bùi Nam Đông", "Đặc tả 15 bảng, ràng buộc toàn vẹn; Chương 2 (40 phép ĐSQH — Bài 21–40); Chương 3 (Câu 41–80: 20 đa bảng, 10 phức tạp, 10 T-SQL); kiểm kê Function, View, Trigger; phát triển tầng DAL/BLL, giao diện danh mục, thống kê, phân quyền & kiểm thử đối chiếu hệ thống."]
    ]
    add_styled_table(
        doc,
        ["STT", "Thành viên", "Nhiệm vụ đảm nhận"],
        pc_rows,
        [1.2, 4.0, 11.3],
        "0.1", "Phân công nhiệm vụ thành viên Nhóm 8",
        col_aligns=[WD_ALIGN_PARAGRAPH.CENTER, WD_ALIGN_PARAGRAPH.LEFT, WD_ALIGN_PARAGRAPH.LEFT]
    )

    # Danh mục từ viết tắt
    doc.add_page_break()
    p_vt = doc.add_paragraph()
    p_vt.alignment = WD_ALIGN_PARAGRAPH.CENTER
    p_vt.paragraph_format.first_line_indent = Cm(0)
    p_vt.paragraph_format.space_after = Pt(8)
    r_vt = p_vt.add_run("DANH MỤC TỪ VIẾT TẮT")
    r_vt.font.name = "Times New Roman"; r_vt.font.size = Pt(13); r_vt.font.bold = True

    vt_rows = [
        ["BCNF", "Boyce-Codd Normal Form (Dạng chuẩn Boyce-Codd)"],
        ["BLL", "Business Logic Layer (Tầng xử lý nghiệp vụ)"],
        ["CNBM", "Chủ nhiệm bộ môn"],
        ["CSDL", "Cơ sở dữ liệu"],
        ["DAL", "Data Access Layer (Tầng truy cập dữ liệu)"],
        ["DTO", "Data Transfer Object (Đối tượng truyền dữ liệu)"],
        ["ĐSQH", "Đại số quan hệ"],
        ["ERD", "Entity-Relationship Diagram (Sơ đồ thực thể liên kết)"],
        ["FK / PK", "Foreign Key (Khóa ngoại) / Primary Key (Khóa chính)"],
        ["FN", "Function (Hàm trong SQL Server)"],
        ["GUI", "Graphical User Interface (Tầng giao diện người dùng)"],
        ["GV / LHP / LCN", "Giáo viên / Lớp học phần / Lớp chuyên ngành"],
        ["SP", "Stored Procedure (Thủ tục lưu trữ)"],
        ["TRG / VW", "Trigger / View trong SQL Server"],
        ["UI / UX", "User Interface / User Experience"]
    ]
    add_styled_table(doc, ["Từ viết tắt", "Ý nghĩa đầy đủ"], vt_rows, [4.5, 12.0], "0.2", "Danh mục từ viết tắt")

    # Lời nói đầu
    doc.add_page_break()
    p_lnd = doc.add_paragraph()
    p_lnd.alignment = WD_ALIGN_PARAGRAPH.CENTER
    p_lnd.paragraph_format.first_line_indent = Cm(0)
    p_lnd.paragraph_format.space_after = Pt(10)
    r_lnd = p_lnd.add_run("LỜI NÓI ĐẦU")
    r_lnd.font.name = "Times New Roman"; r_lnd.font.size = Pt(13); r_lnd.font.bold = True

    add_p(doc, "Công tác phân công giảng dạy và lập thời khóa biểu tại các cơ sở đào tạo đại học như Học viện Kỹ thuật Quân sự đòi hỏi sự chính xác cao về ràng buộc chuyên môn, định mức giờ chuẩn, sức chứa phòng học và tính đồng bộ giữa các cấp quản lý từ Bộ môn, Khoa đến Phòng Đào tạo. Việc xây dựng một hệ thống cơ sở dữ liệu chặt chẽ kết hợp với phần mềm quản lý trực quan là yêu cầu cấp thiết nhằm thay thế phương thức tổng hợp thủ công, hạn chế sai sót trùng lịch và đảm bảo khả năng truy vết lịch sử thay đổi.")
    add_p(doc, "Báo cáo bài tập lớn môn Cơ sở dữ liệu này trình bày toàn diện quá trình phân tích, thiết kế, cài đặt và khai thác hệ thống Quản lý phân công giảng dạy cho giáo viên (CSDL PhanCongGiangDay trên Microsoft SQL Server 2025 Express và ứng dụng C# .NET 10 Windows Forms). Toàn bộ số liệu, lược đồ 15 bảng, 3 hàm (Function), 3 khung nhìn (View), 83 thủ tục lưu trữ (Stored Procedure), 8 Trigger, 40 bài toán Đại số quan hệ, 80 yêu cầu khai thác SQL và các màn hình giao diện đều đã được kiểm chứng trực tiếp từ CSDL sau khi restore và mã nguồn thực tế của dự án.")
    add_p(doc, "Nhóm 8 xin trân trọng cảm ơn giảng viên hướng dẫn môn Cơ sở dữ liệu đã định hướng và góp ý để nhóm hoàn thành đồ án với tính thống nhất cao giữa lý thuyết và thực tiễn triển khai.")
