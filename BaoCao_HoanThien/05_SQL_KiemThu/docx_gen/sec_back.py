from .doc_helpers import add_p, add_bullet

def build_back_matter(doc, master):
    doc.add_heading("KẾT LUẬN", level=1)
    add_p(doc, "Qua quá trình kiểm kê lại cơ sở dữ liệu PhanCongGiangDay sau khi restore trên Microsoft SQL Server 2025 Express và đối chiếu trực tiếp với mã nguồn ứng dụng C# .NET 10 Windows Forms, Nhóm 8 đã hoàn thành đầy đủ các mục tiêu của bài tập lớn môn Cơ sở dữ liệu:")
    add_bullet(doc, "Về cơ sở dữ liệu: ", "Xây dựng và chuẩn hóa 15 bảng dữ liệu nghiệp vụ và quản trị (13/15 bảng đạt BCNF, 02 bảng thiết kế phi chuẩn có chủ đích để lưu vết lịch sử và snapshot phiếu phân công), thiết lập 20 khóa ngoại, 31 ràng buộc CHECK, 11 DEFAULT, 41 chỉ mục, 03 Inline TVF, 03 View, 83 Stored Procedure và 08 Trigger AFTER.")
    add_bullet(doc, "Về khai thác dữ liệu: ", "Hoàn thành và chạy kiểm chứng 40/40 bài toán Đại số quan hệ (kèm SQL đối chiếu, chia đều 20 bài/thành viên) và 60/60 câu truy vấn SELECT đa bảng/phức tạp trên dữ liệu thực tế sau khi restore; trình bày đầy đủ 20 yêu cầu lập trình T-SQL và toàn bộ 97 đối tượng SQL thực tế ngay tại Chương 3.")
    add_bullet(doc, "Về phần mềm ứng dụng: ", "Truy vết đầy đủ 27 Form/UserControl theo kiến trúc 4 tầng (GUI – BLL – DAL – SQL Server) và DTO dùng chung; sau khi restore CSDL, 100% (83/83) Stored Procedure nghiệp vụ đều được tầng DAL gọi trực tiếp, không còn đối tượng thừa.")
    add_bullet(doc, "Về chuẩn hóa giao diện: ", "Đã tách mã khởi tạo giao diện của FrmPhanTichAi, FrmNhapNoiDung, FrmBoMonPhanCongPhieu sang *.Designer.cs, chuẩn hóa UcTroLyAi.Designer.cs (tương thích CodeDom WinForms Designer) và bổ sung đầy đủ metadata UserAddedColumn cho các tệp .resx.")

    doc.add_heading("HƯỚNG PHÁT TRIỂN", level=1)
    add_bullet(doc, "Hoàn thiện tích hợp Trợ lý AI thực tế: ", "Xây dựng lớp cài đặt IAiFrontendAdapter kết nối tới dịch vụ mô hình ngôn ngữ có cơ chế Tool Calling chỉ đọc thay thế cho lớp giả lập AiMockFrontendAdapter hiện tại.")
    add_bullet(doc, "Mở rộng lập lịch tự động: ", "Bổ sung thuật toán xếp thời khóa biểu tự động toàn khóa học dựa trên ràng buộc cứng và mềm của giảng viên, phòng học.")

    doc.add_heading("TÀI LIỆU THAM KHẢO", level=1)
    add_bullet(doc, "[1] ", "Giáo trình và Bài giảng môn Cơ sở dữ liệu — Học viện Kỹ thuật Quân sự.")
    add_bullet(doc, "[2] ", "Elmasri, R., & Navathe, S. B. (2016). Fundamentals of Database Systems (7th ed.). Pearson.")
    add_bullet(doc, "[3] ", "Microsoft Learn. Transact-SQL Reference (Database Engine) & System Catalog Views (SQL Server 2025).")
    add_bullet(doc, "[4] ", "Microsoft Learn. .NET 10 Windows Forms & Microsoft.Data.SqlClient Documentation.")
