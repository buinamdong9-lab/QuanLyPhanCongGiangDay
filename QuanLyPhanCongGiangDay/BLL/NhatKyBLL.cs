using QuanLyPhanCongGiangDay.DAL;
using QuanLyPhanCongGiangDay.DTO;

namespace QuanLyPhanCongGiangDay.BLL;

internal static class NhatKyBLL
{
    public static bool CoQuyen(Phien phien) => phien.VaiTro == "Admin";

    private static void KiemTraQuyen(Phien phien)
    {
        if (!CoQuyen(phien)) throw new UnauthorizedAccessException("Bạn không có quyền xem nhật ký hệ thống.");
    }

    public static Task<TrangNhatKy> LayTrangAsync(
        Phien phien, string tim, string? locDoiTuong, DateTime? tuNgay, DateTime? denNgay, long trang, int co)
    {
        KiemTraQuyen(phien);
        if (tim.Length > 100 || (locDoiTuong != null && locDoiTuong.Length > 60) ||
            (tuNgay.HasValue && denNgay.HasValue && tuNgay.Value.Date > denNgay.Value.Date) ||
            trang < 1 || co is not (20 or 50 or 100))
            throw new ArgumentException("Bộ lọc nhật ký hoặc kích thước trang không hợp lệ.");
        return NhatKyDAL.LayTrangAsync(phien, tim.Trim(), locDoiTuong, tuNgay, denNgay, trang, co);
    }

    public static async Task GhiAnToanAsync(
        Phien phien, string hanhDong, string doiTuong, string? maDoiTuong = null, string? chiTiet = null)
    {
        if (string.IsNullOrWhiteSpace(phien.MaND)) return;
        try
        {
            string? maCat = maDoiTuong != null && maDoiTuong.Length > 40 ? maDoiTuong[..40] : maDoiTuong;
            string? ctCat = chiTiet != null && chiTiet.Length > 400 ? chiTiet[..400] : chiTiet;
            await NhatKyDAL.GhiAsync(phien, hanhDong, doiTuong, maCat, ctCat);
        }
        catch { }
    }
}
