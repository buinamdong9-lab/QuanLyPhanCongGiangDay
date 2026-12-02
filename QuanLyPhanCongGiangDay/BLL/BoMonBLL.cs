using QuanLyPhanCongGiangDay.DAL;
using QuanLyPhanCongGiangDay.DTO;

namespace QuanLyPhanCongGiangDay.BLL;

internal static class BoMonBLL
{
    public static bool CoQuyen(Phien phien) => phien.VaiTro is "Admin" or "Trưởng khoa";
    public static bool CoQuyenThemXoa(Phien phien) => phien.VaiTro == "Admin";

    private static void KiemTraQuyen(Phien phien)
    {
        if (!CoQuyen(phien)) throw new UnauthorizedAccessException("Bạn không có quyền quản lý bộ môn.");
    }

    private static void KiemTraThemXoa(Phien phien, string hanhDong)
    {
        if (!CoQuyenThemXoa(phien)) throw new UnauthorizedAccessException($"Chỉ Phòng Đào tạo (Admin) mới có quyền {hanhDong} bộ môn.");
    }

    public static Task<TrangBoMon> LayTrang(Phien phien, string tim, string? locKhoa, long trang, int co)
    {
        KiemTraQuyen(phien);
        if (tim.Length > 100 || trang < 1 || co is not (20 or 50 or 100))
            throw new ArgumentException("Bộ lọc hoặc kích thước trang không hợp lệ.");
        return BoMonDAL.LayTrang(phien, tim.Trim(), locKhoa, trang, co);
    }

    public static Task<List<LuaChonKhoa>> ChonKhoa(Phien phien)
    {
        KiemTraQuyen(phien);
        return BoMonDAL.ChonKhoa(phien);
    }

    public static Task Luu(Phien phien, BoMon? cu, BoMon moi)
    {
        KiemTraQuyen(phien);
        if (cu == null) KiemTraThemXoa(phien, "thêm");
        if (string.IsNullOrWhiteSpace(moi.MaBM) || moi.MaBM.Length > 20 ||
            string.IsNullOrWhiteSpace(moi.TenBM) || moi.TenBM.Length > 100)
            throw new ArgumentException("Nhập mã bộ môn (tối đa 20 ký tự) và tên bộ môn (tối đa 100 ký tự).");
        if (string.IsNullOrWhiteSpace(moi.MaKhoa) || moi.MaKhoa.Length > 10) throw new ArgumentException("Chọn khoa quản lý bộ môn.");
        if (cu != null && cu.MaBM != moi.MaBM) throw new ArgumentException("Mã bộ môn đã lưu phải được giữ nguyên.");
        if (moi.DienThoai?.Length > 15 || moi.Email?.Length > 100 || (moi.Email != null && !moi.Email.Contains('@')))
            throw new ArgumentException("Kiểm tra điện thoại (tối đa 15 ký tự) và email có ký tự @.");
        return BoMonDAL.Ghi(phien, cu, moi);
    }

    public static Task Xoa(Phien phien, BoMon cu)
    {
        KiemTraThemXoa(phien, "xóa");
        return BoMonDAL.Ghi(phien, cu, null);
    }
}
