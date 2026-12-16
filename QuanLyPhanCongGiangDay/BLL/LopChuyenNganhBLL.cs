using QuanLyPhanCongGiangDay.DAL;
using QuanLyPhanCongGiangDay.DTO;

namespace QuanLyPhanCongGiangDay.BLL;

internal static class LopChuyenNganhBLL
{
    public static bool CoQuyen(Phien phien) => phien.VaiTro == "Admin";

    private static void KiemTraQuyen(Phien phien)
    {
        if (!CoQuyen(phien)) throw new UnauthorizedAccessException("Bạn không có quyền quản lý lớp chuyên ngành.");
    }

    public static Task<TrangLopChuyenNganh> LayTrang(Phien phien, string tim, string? locBoMon, long trang, int co)
    {
        KiemTraQuyen(phien);
        if (tim.Length > 100 || (locBoMon != null && locBoMon.Length > 20) || trang < 1 || co is not (20 or 50 or 100))
            throw new ArgumentException("Bộ lọc hoặc kích thước trang không hợp lệ.");
        return LopChuyenNganhDAL.LayTrang(phien, tim.Trim(), locBoMon, trang, co);
    }

    public static Task<List<LuaChonBoMon>> ChonBoMon(Phien phien)
    {
        KiemTraQuyen(phien);
        return MonHocDAL.ChonBoMon(phien);
    }

    public static Task Luu(Phien phien, LopChuyenNganh? cu, LopChuyenNganh moi)
    {
        KiemTraQuyen(phien);
        if (string.IsNullOrWhiteSpace(moi.MaLCN) || moi.MaLCN.Length > 15 ||
            string.IsNullOrWhiteSpace(moi.TenLCN) || moi.TenLCN.Length > 200)
            throw new ArgumentException("Nhập mã lớp chuyên ngành (tối đa 15 ký tự) và tên lớp (tối đa 200 ký tự).");
        if (string.IsNullOrWhiteSpace(moi.KhoaHoc) || moi.KhoaHoc.Length > 10)
            throw new ArgumentException("Nhập khóa học, tối đa 10 ký tự.");
        if (moi.SiSo <= 0)
            throw new ArgumentException("Sĩ số lớp chuyên ngành phải lớn hơn 0.");
        if (string.IsNullOrWhiteSpace(moi.MaBM) || moi.MaBM.Length > 20)
            throw new ArgumentException("Chọn bộ môn quản lý lớp chuyên ngành.");
        if (cu != null && cu.MaLCN != moi.MaLCN)
            throw new ArgumentException("Mã lớp chuyên ngành đã lưu phải được giữ nguyên.");
        return LopChuyenNganhDAL.Ghi(phien, cu, moi);
    }

    public static Task Xoa(Phien phien, LopChuyenNganh cu)
    {
        KiemTraQuyen(phien);
        return LopChuyenNganhDAL.Ghi(phien, cu, null);
    }
}
