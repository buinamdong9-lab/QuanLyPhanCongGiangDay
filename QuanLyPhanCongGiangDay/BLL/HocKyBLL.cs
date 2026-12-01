using QuanLyPhanCongGiangDay.DAL;
using QuanLyPhanCongGiangDay.DTO;

namespace QuanLyPhanCongGiangDay.BLL;

internal static class HocKyBLL
{
    public static bool CoQuyen(Phien phien) => phien.VaiTro == "Admin";

    private static void KiemTraQuyen(Phien phien)
    {
        if (!CoQuyen(phien)) throw new UnauthorizedAccessException("Bạn không có quyền quản lý học kỳ.");
    }

    public static Task<TrangHocKy> LayTrang(Phien phien, string tim, long trang, int co)
    {
        KiemTraQuyen(phien);
        if (tim.Length > 100 || trang < 1 || co is not (20 or 50 or 100))
            throw new ArgumentException("Bộ lọc hoặc kích thước trang không hợp lệ.");
        return HocKyDAL.LayTrang(phien, tim.Trim(), trang, co);
    }

    public static Task Luu(Phien phien, HocKy? cu, HocKy moi)
    {
        KiemTraQuyen(phien);
        if (string.IsNullOrWhiteSpace(moi.MaHK) || moi.MaHK.Length > 10 ||
            string.IsNullOrWhiteSpace(moi.TenHK) || moi.TenHK.Length > 30)
            throw new ArgumentException("Nhập mã học kỳ (tối đa 10 ký tự) và tên học kỳ (tối đa 30 ký tự).");
        if (cu != null && cu.MaHK != moi.MaHK) throw new ArgumentException("Mã học kỳ đã lưu phải được giữ nguyên.");
        if (string.IsNullOrWhiteSpace(moi.NamHoc) || moi.NamHoc.Length > 9)
            throw new ArgumentException("Nhập năm học, tối đa 9 ký tự.");
        if (moi.NgayKetThuc.Date <= moi.NgayBatDau.Date)
            throw new ArgumentException("Ngày kết thúc phải sau ngày bắt đầu.");
        return HocKyDAL.Ghi(phien, cu, moi);
    }

    public static Task Xoa(Phien phien, HocKy cu)
    {
        KiemTraQuyen(phien);
        return HocKyDAL.Ghi(phien, cu, null);
    }
}
