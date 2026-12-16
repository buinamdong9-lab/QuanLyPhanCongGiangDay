using QuanLyPhanCongGiangDay.DAL;
using QuanLyPhanCongGiangDay.DTO;

namespace QuanLyPhanCongGiangDay.BLL;

internal static class ThongKeBLL
{
    internal static Task<DoiChieuDinhMuc?> LayDoiChieuDinhMuc(Phien phien, string gv, string hk, CancellationToken huy)
    {
        KiemTraQuyen(phien);
        if (string.IsNullOrWhiteSpace(gv) || string.IsNullOrWhiteSpace(hk))
            throw new ArgumentException("Chọn học kỳ và giáo viên để đối chiếu.");
        KiemTraBoLoc(hk, null, null, gv);
        return ThongKeDAL.LayDoiChieuDinhMuc(phien, gv, hk, huy);
    }

    internal static Task<List<TongHopHocKy>> LayTongHopHocKy(Phien phien, string? maHK, CancellationToken huy)
    {
        KiemTraQuyen(phien);
        var hk = ChuanHoa(maHK);
        KiemTraBoLoc(hk, null, null, null);
        return ThongKeDAL.LayTongHopHocKy(phien, hk, huy);
    }

    public static bool CoQuyen(Phien phien) => phien.VaiTro is "Admin" or "Trưởng khoa" or "Chủ nhiệm bộ môn";

    private static void KiemTraQuyen(Phien phien)
    {
        if (!CoQuyen(phien)) throw new UnauthorizedAccessException("Bạn không có quyền xem thống kê đào tạo.");
    }

    private static string? ChuanHoa(string? ma) => string.IsNullOrWhiteSpace(ma) ? null : ma.Trim();

    private static void KiemTraBoLoc(string? locHk, string? locKhoa, string? locBm, string? locGv)
    {
        if ((locHk != null && locHk.Length > 10) || (locKhoa != null && locKhoa.Length > 10) ||
            (locBm != null && locBm.Length > 20) || (locGv != null && locGv.Length > 10))
            throw new ArgumentException("Tham số bộ lọc thống kê không hợp lệ.");
    }

    private static void KiemTraTrang(string? locHk, string? locKhoa, string? locBm, string? locGv, long trang, int co)
    {
        KiemTraBoLoc(locHk, locKhoa, locBm, locGv);
        if (trang < 1 || co is not (20 or 50 or 100))
            throw new ArgumentException("Số trang hoặc kích thước trang không hợp lệ.");
    }

    public static Task<DuLieuDashboard> LayDashboard(
        Phien phien, string? locHk = null, CancellationToken huy = default)
    {
        KiemTraQuyen(phien);
        var hk = ChuanHoa(locHk);
        if (hk != null && hk.Length > 10) throw new ArgumentException("Mã học kỳ lọc không hợp lệ.");
        return ThongKeDAL.LayDashboard(phien, hk, huy);
    }

    public static Task<ThongKeGioDayKq> LayThongKeGioDay(
        Phien phien, string? locHk = null, string? locKhoa = null,
        string? locBm = null, string? locGv = null, CancellationToken huy = default)
    {
        KiemTraQuyen(phien);
        var hk = ChuanHoa(locHk);
        var khoa = ChuanHoa(locKhoa);
        var bm = ChuanHoa(locBm);
        var gv = ChuanHoa(locGv);
        KiemTraBoLoc(hk, khoa, bm, gv);
        return ThongKeDAL.LayThongKeGioDay(phien, hk, khoa, bm, gv, huy);
    }

    public static Task<DuLieuLocThongKe> ChonDuLieu(Phien phien, CancellationToken huy = default)
    {
        KiemTraQuyen(phien);
        return ThongKeDAL.ChonDuLieu(phien, huy);
    }

    public static Task<TrangBaoCao<BaoCaoKhoiLuongGv>> LayBaoCaoKhoiLuongGv(
        Phien phien, string? locHk, string? locKhoa, string? locBm, string? locGv,
        long trang, int co, CancellationToken huy = default)
    {
        KiemTraQuyen(phien);
        var hk = ChuanHoa(locHk);
        var khoa = ChuanHoa(locKhoa);
        var bm = ChuanHoa(locBm);
        var gv = ChuanHoa(locGv);
        KiemTraTrang(hk, khoa, bm, gv, trang, co);
        return ThongKeDAL.LayBaoCaoKhoiLuongGv(phien, hk, khoa, bm, gv, trang, co, huy);
    }

    public static Task<TrangBaoCao<BaoCaoLopThieuTiet>> LayBaoCaoLopThieuTiet(
        Phien phien, string? locHk, string? locKhoa, string? locBm, string? locGv,
        long trang, int co, CancellationToken huy = default)
    {
        KiemTraQuyen(phien);
        var hk = ChuanHoa(locHk);
        var khoa = ChuanHoa(locKhoa);
        var bm = ChuanHoa(locBm);
        var gv = ChuanHoa(locGv);
        KiemTraTrang(hk, khoa, bm, gv, trang, co);
        return ThongKeDAL.LayBaoCaoLopThieuTiet(phien, hk, khoa, bm, gv, trang, co, huy);
    }

    public static Task<TrangBaoCao<BaoCaoSuDungPhong>> LayBaoCaoSuDungPhong(
        Phien phien, string? locHk, string? locKhoa, string? locBm, string? locGv,
        long trang, int co, CancellationToken huy = default)
    {
        KiemTraQuyen(phien);
        var hk = ChuanHoa(locHk);
        var khoa = ChuanHoa(locKhoa);
        var bm = ChuanHoa(locBm);
        var gv = ChuanHoa(locGv);
        KiemTraTrang(hk, khoa, bm, gv, trang, co);
        return ThongKeDAL.LayBaoCaoSuDungPhong(phien, hk, khoa, bm, gv, trang, co, huy);
    }

    public static Task<TrangBaoCao<BaoCaoGvTheoMon>> LayBaoCaoGvTheoMon(
        Phien phien, string? locHk, string? locKhoa, string? locBm, string? locGv,
        long trang, int co, CancellationToken huy = default)
    {
        KiemTraQuyen(phien);
        var hk = ChuanHoa(locHk);
        var khoa = ChuanHoa(locKhoa);
        var bm = ChuanHoa(locBm);
        var gv = ChuanHoa(locGv);
        KiemTraTrang(hk, khoa, bm, gv, trang, co);
        return ThongKeDAL.LayBaoCaoGvTheoMon(phien, hk, khoa, bm, gv, trang, co, huy);
    }
}
