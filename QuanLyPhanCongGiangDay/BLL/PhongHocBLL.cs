using QuanLyPhanCongGiangDay.DAL;
using QuanLyPhanCongGiangDay.DTO;

namespace QuanLyPhanCongGiangDay.BLL;

internal static class PhongHocBLL
{
    public static bool CoQuyen(Phien phien) => phien.VaiTro == "Admin";

    private static void KiemTraQuyen(Phien phien)
    {
        if (!CoQuyen(phien)) throw new UnauthorizedAccessException("Bạn không có quyền quản lý phòng học.");
    }

    public static Task<TrangPhongHoc> LayTrang(Phien phien, string tim, string? locLoai, long trang, int co)
    {
        KiemTraQuyen(phien);
        if (tim.Length > 100 || (locLoai != null && locLoai.Length > 60) || trang < 1 || co is not (20 or 50 or 100))
            throw new ArgumentException("Bộ lọc hoặc kích thước trang không hợp lệ.");
        return PhongHocDAL.LayTrang(phien, tim.Trim(), locLoai, trang, co);
    }

    public static Task<List<string>> ChonLoai(Phien phien)
    {
        KiemTraQuyen(phien);
        return PhongHocDAL.ChonLoai(phien);
    }

    public static Task Luu(Phien phien, PhongHoc? cu, PhongHoc moi)
    {
        KiemTraQuyen(phien);
        if (string.IsNullOrWhiteSpace(moi.MaPhong) || moi.MaPhong.Length > 10 ||
            string.IsNullOrWhiteSpace(moi.TenPhong) || moi.TenPhong.Length > 100)
            throw new ArgumentException("Nhập mã phòng học (tối đa 10 ký tự) và tên phòng học (tối đa 100 ký tự).");
        if (cu != null && cu.MaPhong != moi.MaPhong) throw new ArgumentException("Mã phòng học đã lưu phải được giữ nguyên.");
        if (moi.SucChua <= 0) throw new ArgumentException("Sức chứa phòng học phải lớn hơn 0.");
        if (moi.Toa?.Length > 60 || moi.LoaiPhong?.Length > 60)
            throw new ArgumentException("Tên tòa hoặc loại phòng tối đa 60 ký tự.");
        return PhongHocDAL.Ghi(phien, cu, moi);
    }

    public static Task Xoa(Phien phien, PhongHoc cu)
    {
        KiemTraQuyen(phien);
        return PhongHocDAL.Ghi(phien, cu, null);
    }
}
