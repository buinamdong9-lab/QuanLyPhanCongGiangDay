using QuanLyPhanCongGiangDay.DAL;
using QuanLyPhanCongGiangDay.DTO;

namespace QuanLyPhanCongGiangDay.BLL;

internal static class MonHocBLL
{
    public static bool CoQuyen(Phien phien) => phien.VaiTro is "Admin" or "Trưởng khoa";

    private static void KiemTraQuyen(Phien phien)
    {
        if (!CoQuyen(phien)) throw new UnauthorizedAccessException("Bạn không có quyền quản lý môn học.");
    }

    public static Task<TrangMonHoc> LayTrang(Phien phien, string tim, string? locBoMon, long trang, int co)
    {
        KiemTraQuyen(phien);
        if (tim.Length > 100 || trang < 1 || co is not (20 or 50 or 100))
            throw new ArgumentException("Bộ lọc hoặc kích thước trang không hợp lệ.");
        return MonHocDAL.LayTrang(phien, tim.Trim(), locBoMon, trang, co);
    }

    public static Task<List<LuaChonBoMon>> ChonBoMon(Phien phien)
    {
        KiemTraQuyen(phien);
        return MonHocDAL.ChonBoMon(phien);
    }

    public static Task Luu(Phien phien, MonHoc? cu, MonHoc moi)
    {
        KiemTraQuyen(phien);
        if (string.IsNullOrWhiteSpace(moi.MaMH) || moi.MaMH.Length > 10 ||
            string.IsNullOrWhiteSpace(moi.TenMH) || moi.TenMH.Length > 150)
            throw new ArgumentException("Nhập mã môn học (tối đa 10 ký tự) và tên môn học (tối đa 150 ký tự).");
        if (string.IsNullOrWhiteSpace(moi.MaBM) || moi.MaBM.Length > 20) throw new ArgumentException("Chọn bộ môn phụ trách môn học.");
        if (cu != null && cu.MaMH != moi.MaMH) throw new ArgumentException("Mã môn học đã lưu phải được giữ nguyên.");
        if (moi.SoTinChi == 0 || moi.SoTietLT < 0 || moi.SoTietTH < 0 || (long)moi.SoTietLT + moi.SoTietTH > int.MaxValue)
            throw new ArgumentException("Tín chỉ phải dương; số tiết không âm và tổng số tiết phải nằm trong giới hạn của SQL Server.");
        return MonHocDAL.Ghi(phien, cu, moi);
    }

    public static Task Xoa(Phien phien, MonHoc cu)
    {
        KiemTraQuyen(phien);
        return MonHocDAL.Ghi(phien, cu, null);
    }
}
