using QuanLyPhanCongGiangDay.DAL;
using QuanLyPhanCongGiangDay.DTO;

namespace QuanLyPhanCongGiangDay.BLL;

internal static class PhanCongBLL
{
    public static bool CoQuyen(Phien phien) => phien.VaiTro == "Admin";
    public static bool CoQuyenDeXuat(Phien phien) => phien.VaiTro == "Admin";
    public static bool CoQuyenDuyet(Phien phien) => phien.VaiTro == "Admin";

    private static void KiemTraQuyen(Phien phien)
    {
        if (!CoQuyen(phien)) throw new UnauthorizedAccessException("Bạn không có quyền truy cập phân công giảng dạy.");
    }

    private static void KiemTraDeXuat(Phien phien)
    {
        if (!CoQuyenDeXuat(phien)) throw new UnauthorizedAccessException("Chỉ Chủ nhiệm bộ môn, Trưởng khoa hoặc Phòng Đào tạo mới được đề xuất, giao hoặc điều chỉnh phân công.");
    }

    private static void KiemTraDuyet(Phien phien)
    {
        if (!CoQuyenDuyet(phien)) throw new UnauthorizedAccessException("Chỉ Trưởng khoa hoặc Phòng Đào tạo mới có quyền duyệt hoặc từ chối phân công.");
    }

    private static void KiemTraNhap(string maLhp, string maGv, string vaiTro, int soTiet, DateTime ngay)
    {
        if (string.IsNullOrWhiteSpace(maLhp) || maLhp.Length > 15)
            throw new ArgumentException("Chọn lớp học phần cần phân công.");
        if (string.IsNullOrWhiteSpace(maGv) || maGv.Length > 10)
            throw new ArgumentException("Chọn giáo viên để phân công.");
        if (vaiTro is not ("Giảng chính" or "Trợ giảng"))
            throw new ArgumentException("Vai trò phân công phải là Giảng chính hoặc Trợ giảng.");
        if (soTiet <= 0)
            throw new ArgumentException("Số tiết phân công phải lớn hơn 0.");
        if (ngay.Year is < 2000 or > 2100)
            throw new ArgumentException("Ngày phân công không hợp lệ.");
    }

    public static Task<DuLieuPhanCong> ChonDuLieu(Phien phien)
    {
        KiemTraQuyen(phien);
        return PhanCongDAL.ChonDuLieu(phien);
    }

    public static Task<TrangLopPhanCong> LayTrang(
        Phien phien, string tim, string? locHk, string? locKhoa, string? locBm, string? locTrangThai, long trang, int co)
    {
        KiemTraQuyen(phien);
        if (tim.Length > 100 || (locHk != null && locHk.Length > 10) || (locKhoa != null && locKhoa.Length > 10) ||
            (locBm != null && locBm.Length > 20) ||
            (locTrangThai != null && locTrangThai is not ("Chờ duyệt" or "Chưa phân công" or "Thiếu tiết" or "Đủ tiết" or "Vượt tiết")) ||
            trang < 1 || co is not (20 or 50 or 100))
            throw new ArgumentException("Bộ lọc hoặc kích thước trang không hợp lệ.");
        return PhanCongDAL.LayTrang(phien, tim.Trim(), locHk, locKhoa, locBm, locTrangThai, trang, co);
    }

    public static Task<TrangGiaoVienPhanCong> LayGiaoVien(
        Phien phien, string tim, string? locKhoa, string? locBm, string? locHk, string? maBmUuTien, bool chiDangDay, long trang, int co)
    {
        KiemTraQuyen(phien);
        if (tim.Length > 100 || (locKhoa != null && locKhoa.Length > 10) || (locBm != null && locBm.Length > 20) ||
            (locHk != null && locHk.Length > 10) || (maBmUuTien != null && maBmUuTien.Length > 20) ||
            trang < 1 || co is not (20 or 50 or 100))
            throw new ArgumentException("Bộ lọc giáo viên hoặc kích thước trang không hợp lệ.");
        return PhanCongDAL.LayGiaoVien(phien, tim.Trim(), locKhoa, locBm, locHk, maBmUuTien, chiDangDay, trang, co);
    }

    public static Task<ChiTietPhanCongLop?> LayTheoLop(Phien phien, string maLhp)
    {
        KiemTraQuyen(phien);
        if (string.IsNullOrWhiteSpace(maLhp) || maLhp.Length > 15)
            throw new ArgumentException("Mã lớp học phần không hợp lệ.");
        return PhanCongDAL.LayTheoLop(phien, maLhp.Trim());
    }

    public static async Task<KetQuaPhanCong> Giao(
        Phien phien, string maLhp, string maGv, string vaiTro, int soTiet, DateTime ngay)
    {
        KiemTraDeXuat(phien);
        KiemTraNhap(maLhp, maGv, vaiTro, soTiet, ngay);
        var kq = await PhanCongDAL.Them(phien, maLhp.Trim(), maGv.Trim(), vaiTro, soTiet, ngay);
        string hanhDong = phien.VaiTro is "Admin" or "Trưởng khoa" ? "Giao phân công" : "Đề xuất phân công";
        await NhatKyBLL.GhiAnToanAsync(phien, hanhDong, "Phân công", kq.MaPC.ToString(), $"{maLhp.Trim()} · {maGv.Trim()} ({vaiTro}, {soTiet} tiết).");
        return kq;
    }

    public static async Task<KetQuaPhanCong> CapNhat(
        Phien phien, PhanCong cu, string maGv, string vaiTro, int soTiet, DateTime ngay)
    {
        KiemTraDeXuat(phien);
        bool hopLe = cu.MaPC > 0 && (cu.TrangThai == "Chờ duyệt" || (cu.TrangThai == "Đã duyệt" && phien.VaiTro is "Admin" or "Trưởng khoa"));
        if (!hopLe)
            throw new ArgumentException("Chủ nhiệm bộ môn chỉ điều chỉnh được đề xuất Chờ duyệt; Trưởng khoa và Admin điều chỉnh được Chờ duyệt hoặc Đã duyệt.");
        KiemTraNhap(cu.MaLHP, maGv, vaiTro, soTiet, ngay);
        var kq = await PhanCongDAL.CapNhat(phien, cu, maGv.Trim(), vaiTro, soTiet, ngay);
        await NhatKyBLL.GhiAnToanAsync(phien, "Điều chỉnh phân công", "Phân công", kq.MaPC.ToString(), $"{cu.MaLHP} · {maGv.Trim()} ({vaiTro}, {soTiet} tiết).");
        return kq;
    }

    public static async Task<KetQuaPhanCong> Huy(Phien phien, PhanCong cu)
    {
        KiemTraDeXuat(phien);
        bool hopLe = cu.MaPC > 0 && (cu.TrangThai == "Chờ duyệt" || (cu.TrangThai == "Đã duyệt" && phien.VaiTro is "Admin" or "Trưởng khoa"));
        if (!hopLe)
            throw new ArgumentException("Chủ nhiệm bộ môn chỉ hủy được đề xuất Chờ duyệt; Trưởng khoa và Admin hủy được Chờ duyệt hoặc Đã duyệt.");
        var kq = await PhanCongDAL.Huy(phien, cu);
        await NhatKyBLL.GhiAnToanAsync(phien, "Hủy phân công", "Phân công", kq.MaPC.ToString(), $"{cu.MaLHP} · {cu.MaGV}.");
        return kq;
    }

    public static async Task<KetQuaPhanCong> Duyet(Phien phien, PhanCong cu)
    {
        KiemTraDuyet(phien);
        if (cu.MaPC <= 0 || cu.TrangThai != "Chờ duyệt")
            throw new ArgumentException("Chỉ duyệt được phân công đang ở trạng thái Chờ duyệt.");
        var kq = await PhanCongDAL.Duyet(phien, cu);
        await NhatKyBLL.GhiAnToanAsync(phien, "Duyệt phân công", "Phân công", kq.MaPC.ToString(), $"{cu.MaLHP} · {cu.MaGV} ({cu.VaiTro}, {cu.SoTietPhanCong} tiết).");
        return kq;
    }

    public static async Task<KetQuaPhanCong> TuChoi(Phien phien, PhanCong cu, string? lyDoTuChoi = null)
    {
        KiemTraDuyet(phien);
        if (cu.MaPC <= 0 || cu.TrangThai != "Chờ duyệt")
            throw new ArgumentException("Chỉ từ chối được phân công đang ở trạng thái Chờ duyệt.");
        string? lyDo = string.IsNullOrWhiteSpace(lyDoTuChoi) ? null : lyDoTuChoi.Trim();
        if (lyDo != null && lyDo.Length > 300)
            throw new ArgumentException("Lý do từ chối không được vượt quá 300 ký tự.");
        var kq = await PhanCongDAL.TuChoi(phien, cu, lyDo);
        string chiTiet = lyDo == null ? $"{cu.MaLHP} · {cu.MaGV}." : $"{cu.MaLHP} · {cu.MaGV} ({lyDo}).";
        await NhatKyBLL.GhiAnToanAsync(phien, "Từ chối phân công", "Phân công", kq.MaPC.ToString(), chiTiet);
        return kq;
    }
}
