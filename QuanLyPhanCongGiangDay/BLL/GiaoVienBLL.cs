using QuanLyPhanCongGiangDay.DAL;
using QuanLyPhanCongGiangDay.DTO;

namespace QuanLyPhanCongGiangDay.BLL;

internal static class GiaoVienBLL
{
    public static bool CoQuyen(Phien phien) => phien.VaiTro is "Admin" or "Trưởng khoa";

    private static void KiemTraQuyen(Phien phien)
    {
        if (!CoQuyen(phien)) throw new UnauthorizedAccessException("Bạn không có quyền quản lý giáo viên.");
    }

    public static Task<TrangGiaoVien> LayTrang(Phien phien, string tim, string? locBoMon, string? trangThai, long trang, int co, string? locVaiTro = null)
    {
        KiemTraQuyen(phien);
        if (tim.Length > 100 || trang < 1 || co is not (20 or 50 or 100))
            throw new ArgumentException("Bộ lọc hoặc kích thước trang không hợp lệ.");
        return GiaoVienDAL.LayTrang(phien, tim.Trim(), locBoMon, trangThai, trang, co, locVaiTro);
    }

    public static Task<List<LuaChonBoMon>> ChonBoMon(Phien phien)
    {
        KiemTraQuyen(phien);
        return MonHocDAL.ChonBoMon(phien);
    }

    public static Task Luu(Phien phien, GiaoVien? cu, GiaoVien moi)
    {
        KiemTraQuyen(phien);
        if (string.IsNullOrWhiteSpace(moi.MaGV) || moi.MaGV.Length > 10 ||
            string.IsNullOrWhiteSpace(moi.HoTen) || moi.HoTen.Length > 100)
            throw new ArgumentException("Nhập mã giáo viên (tối đa 10 ký tự) và họ tên (tối đa 100 ký tự).");
        if (string.IsNullOrWhiteSpace(moi.MaBM) || moi.MaBM.Length > 20) throw new ArgumentException("Chọn bộ môn của giáo viên.");
        if (cu != null && cu.MaGV != moi.MaGV) throw new ArgumentException("Mã giáo viên đã lưu phải được giữ nguyên.");
        if (moi.NgaySinh.Date < new DateTime(1920, 1, 1) || moi.NgaySinh.Date > DateTime.Today.AddYears(-18))
            throw new ArgumentException("Ngày sinh phải từ 01/01/1920 trở đi và giáo viên phải đủ 18 tuổi.");
        if (moi.GioiTinh is not (null or "Nam" or "Nữ")) throw new ArgumentException("Giới tính không hợp lệ.");
        if (string.IsNullOrWhiteSpace(moi.Email) || moi.Email.Length > 100 || !LaEmailHopLe(moi.Email))
            throw new ArgumentException("Email là bắt buộc, đúng định dạng và tối đa 100 ký tự.");
        if (moi.SDT != null && !LaSdtHopLe(moi.SDT))
            throw new ArgumentException("Số điện thoại dài 9–15 ký tự, chỉ gồm chữ số, khoảng trắng, dấu +, -, (, ).");
        if (moi.HocVi?.Length > 30) throw new ArgumentException("Học vị tối đa 30 ký tự.");
        if (moi.TrangThai is not ("Đang giảng dạy" or "Tạm nghỉ" or "Đã nghỉ việc") || moi.DinhMucTiet < 0)
            throw new ArgumentException("Kiểm tra trạng thái và định mức tiết của giáo viên.");
        return GiaoVienDAL.Ghi(phien, cu, moi);
    }

    internal static bool LaEmailHopLe(string email)
    {
        try
        {
            var addr = new System.Net.Mail.MailAddress(email);
            return string.Equals(addr.Address, email, StringComparison.OrdinalIgnoreCase) && addr.Host.Contains('.');
        }
        catch { return false; }
    }

    internal static bool LaSdtHopLe(string sdt)
    {
        if (sdt.Length is < 9 or > 15) return false;
        int soChuSo = 0;
        foreach (char c in sdt)
        {
            if (char.IsDigit(c)) soChuSo++;
            else if (c is not ('+' or '-' or '(' or ')' or ' ')) return false;
        }
        return soChuSo >= 9;
    }

    public static Task Xoa(Phien phien, GiaoVien cu)
    {
        KiemTraQuyen(phien);
        return GiaoVienDAL.Ghi(phien, cu, null);
    }
}
