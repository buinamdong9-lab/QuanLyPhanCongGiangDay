using QuanLyPhanCongGiangDay.DAL;
using QuanLyPhanCongGiangDay.DTO;

namespace QuanLyPhanCongGiangDay.BLL;

internal static class KhoaBLL
{
    public static bool CoQuyen(Phien phien) => phien.VaiTro == "Admin";

    private static void KiemTraQuyen(Phien phien)
    {
        if (!CoQuyen(phien)) throw new UnauthorizedAccessException("Bạn không có quyền quản lý khoa.");
    }

    public static Task<TrangKhoa> LayTrang(Phien phien, string tim, long trang, int co)
    {
        KiemTraQuyen(phien);
        if (tim.Length > 100 || trang < 1 || co is not (20 or 50 or 100))
            throw new ArgumentException("Bộ lọc hoặc kích thước trang không hợp lệ.");
        return KhoaDAL.LayTrang(phien, tim.Trim(), trang, co);
    }

    public static Task Luu(Phien phien, Khoa? cu, Khoa moi)
    {
        KiemTraQuyen(phien);
        if (string.IsNullOrWhiteSpace(moi.MaKhoa) || moi.MaKhoa.Length > 10 ||
            string.IsNullOrWhiteSpace(moi.TenKhoa) || moi.TenKhoa.Length > 100)
            throw new ArgumentException("Nhập mã khoa (tối đa 10 ký tự) và tên khoa (tối đa 100 ký tự).");
        if (cu != null && cu.MaKhoa != moi.MaKhoa) throw new ArgumentException("Mã khoa đã lưu phải được giữ nguyên.");
        if (moi.DienThoai?.Length > 15 || moi.Email?.Length > 100 || (moi.Email != null && !moi.Email.Contains('@')))
            throw new ArgumentException("Kiểm tra điện thoại (tối đa 15 ký tự) và email có ký tự @.");
        return KhoaDAL.Ghi(phien, cu, moi);
    }

    public static Task Xoa(Phien phien, Khoa cu)
    {
        KiemTraQuyen(phien);
        return KhoaDAL.Ghi(phien, cu, null);
    }
}
