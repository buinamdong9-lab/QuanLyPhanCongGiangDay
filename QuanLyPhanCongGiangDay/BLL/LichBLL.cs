using QuanLyPhanCongGiangDay.DAL;
using QuanLyPhanCongGiangDay.DTO;

namespace QuanLyPhanCongGiangDay.BLL;

internal static class LichBLL
{
    public static bool CoQuyen(Phien phien) => phien.VaiTro == "Admin";
    public static bool CoQuyenThemHuy(Phien phien) => phien.VaiTro == "Admin";
    public static bool CoQuyenXemLich(Phien phien) => phien.VaiTro is "Admin" or "Trưởng khoa" or "Chủ nhiệm bộ môn" or "Giảng viên";

    private static void KiemTraQuyen(Phien phien)
    {
        if (!CoQuyen(phien)) throw new UnauthorizedAccessException("Bạn không có quyền lập lịch giảng dạy.");
    }

    private static void KiemTraThemHuy(Phien phien, string hanhDong)
    {
        if (!CoQuyenThemHuy(phien)) throw new UnauthorizedAccessException($"Chỉ Phòng Đào tạo (Admin) mới có quyền {hanhDong} buổi giảng dạy.");
    }

    private static void KiemTraQuyenXem(Phien phien)
    {
        if (!CoQuyenXemLich(phien)) throw new UnauthorizedAccessException("Bạn không có quyền xem thời khóa biểu.");
    }

    private static void KiemTraDuLieu(
        string maLhp, string maPhong, DateTime ngayHoc, int tu, int den, string trangThai, string? maGvKiemTra)
    {
        if (string.IsNullOrWhiteSpace(maLhp) || maLhp.Length > 15)
            throw new ArgumentException("Chọn lớp học phần cần xếp lịch.");
        if (string.IsNullOrWhiteSpace(maPhong) || maPhong.Length > 10)
            throw new ArgumentException("Chọn phòng học cho buổi giảng.");
        if (ngayHoc.Year is < 2000 or > 2100)
            throw new ArgumentException("Ngày học không hợp lệ.");
        if (tu is < 1 or > 12 || den is < 1 or > 12 || tu > den)
            throw new ArgumentException("Tiết bắt đầu phải <= tiết kết thúc và nằm trong khoảng 1–12.");
        if (trangThai is not ("Bình thường" or "Đã học" or "Nghỉ" or "Thi"))
            throw new ArgumentException("Trạng thái buổi học không hợp lệ.");
        if (maGvKiemTra != null && maGvKiemTra.Length > 10)
            throw new ArgumentException("Mã giáo viên kiểm tra không hợp lệ.");
    }

    public static Task<DuLieuLich> ChonDuLieu(Phien phien)
    {
        KiemTraQuyen(phien);
        return LichDAL.ChonDuLieu(phien);
    }

    public static Task<TrangLichGiangDay> LayTrang(
        Phien phien, string tim, string? locHk, string? locPhong, string? locTrangThai,
        DateTime? tuNgay, DateTime? denNgay, long trang, int co)
    {
        KiemTraQuyen(phien);
        if (tim.Length > 100 || (locHk != null && locHk.Length > 10) || (locPhong != null && locPhong.Length > 10) ||
            (locTrangThai != null && locTrangThai is not ("Bình thường" or "Đã học" or "Nghỉ" or "Thi")) ||
            (tuNgay.HasValue && denNgay.HasValue && tuNgay.Value.Date > denNgay.Value.Date) ||
            trang < 1 || co is not (20 or 50 or 100))
            throw new ArgumentException("Bộ lọc hoặc kích thước trang không hợp lệ.");
        return LichDAL.LayTrang(phien, tim.Trim(), locHk, locPhong, locTrangThai, tuNgay, denNgay, trang, co);
    }

    public static Task<LichGiangDay?> LayTheoMa(Phien phien, int maLich)
    {
        KiemTraQuyen(phien);
        if (maLich <= 0) throw new ArgumentException("Mã lịch giảng dạy không hợp lệ.");
        return LichDAL.LayTheoMa(phien, maLich);
    }

    public static async Task<int> Them(
        Phien phien, string maLhp, string maPhong, DateTime ngayHoc, int tu, int den, string trangThai, string? maGvKiemTra = null, int? maPc = null)
    {
        KiemTraThemHuy(phien, "thêm");
        KiemTraDuLieu(maLhp, maPhong, ngayHoc, tu, den, trangThai, maGvKiemTra);
        if (maPc is <= 0) throw new ArgumentException("Mã phân công không hợp lệ.");
        int maLich = await LichDAL.Them(phien, maLhp.Trim(), maPhong.Trim(), ngayHoc, (byte)tu, (byte)den, trangThai, maGvKiemTra?.Trim(), maPc);
        await NhatKyBLL.GhiAnToanAsync(phien, "Thêm lịch dạy", "Lịch giảng dạy", maLich.ToString(), $"{maLhp.Trim()} · {maPhong.Trim()} ({ngayHoc:dd/MM/yyyy}, T{tu}-{den}).");
        return maLich;
    }

    public static async Task<int> Sua(
        Phien phien, LichGiangDay cu, string maLhp, string maPhong, DateTime ngayHoc, int tu, int den, string trangThai, string? maGvKiemTra = null, int? maPc = null)
    {
        KiemTraQuyen(phien);
        if (cu.MaLich <= 0) throw new ArgumentException("Mã lịch giảng dạy không hợp lệ.");
        KiemTraDuLieu(maLhp, maPhong, ngayHoc, tu, den, trangThai, maGvKiemTra);
        if (maPc is <= 0) throw new ArgumentException("Mã phân công không hợp lệ.");
        int maLich = await LichDAL.Sua(phien, cu, maLhp.Trim(), maPhong.Trim(), ngayHoc, (byte)tu, (byte)den, trangThai, maGvKiemTra?.Trim(), maPc);
        await NhatKyBLL.GhiAnToanAsync(phien, "Sửa lịch dạy", "Lịch giảng dạy", maLich.ToString(), $"{maLhp.Trim()} · {maPhong.Trim()} ({ngayHoc:dd/MM/yyyy}, T{tu}-{den}).");
        return maLich;
    }

    public static async Task<int> Huy(Phien phien, LichGiangDay cu)
    {
        KiemTraThemHuy(phien, "hủy");
        if (cu.MaLich <= 0 || cu.TrangThai == "Nghỉ")
            throw new ArgumentException("Chỉ hủy được buổi học chưa ở trạng thái Nghỉ.");
        int maLich = await LichDAL.Huy(phien, cu);
        await NhatKyBLL.GhiAnToanAsync(phien, "Hủy lịch dạy", "Lịch giảng dạy", maLich.ToString(), $"{cu.MaLHP} ({cu.NgayHoc:dd/MM/yyyy}).");
        return maLich;
    }

    public static Task<DuLieuThoiKhoaBieu> ChonDuLieuThoiKhoaBieu(Phien phien, CancellationToken huy = default)
    {
        KiemTraQuyenXem(phien);
        return LichDAL.ChonDuLieuThoiKhoaBieu(phien, huy);
    }

    public static Task<List<BuoiThoiKhoaBieu>> LayThoiKhoaBieuTuan(
        Phien phien, DateTime ngayTrongTuan, string? locHk = null, string? locGv = null,
        string? locPhong = null, string? locLhp = null, string? locLcn = null, string? locKhoaHoc = null, CancellationToken huy = default)
    {
        KiemTraQuyenXem(phien);
        if ((locHk != null && locHk.Length > 10) || (locGv != null && locGv.Length > 10) ||
            (locPhong != null && locPhong.Length > 10) || (locLhp != null && locLhp.Length > 15) ||
            (locLcn != null && locLcn.Length > 15) || (locKhoaHoc != null && locKhoaHoc.Length > 10))
            throw new ArgumentException("Tham số lọc thời khóa biểu không hợp lệ.");
        return LichDAL.LayThoiKhoaBieuTuan(phien, DaoTao.DauTuan(ngayTrongTuan), locHk, locGv, locPhong, locLhp, locLcn, locKhoaHoc, huy);
    }
}
