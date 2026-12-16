using QuanLyPhanCongGiangDay.DAL;
using QuanLyPhanCongGiangDay.DTO;

namespace QuanLyPhanCongGiangDay.BLL;

internal static class PhieuPhanCongBLL
{
    public static bool CoQuyen(Phien phien) => phien.VaiTro is "Admin" or "Trưởng khoa" or "Chủ nhiệm bộ môn";
    public static bool CoQuyenKhoa(Phien phien) => phien.VaiTro == "Trưởng khoa";
    public static bool CoQuyenBoMon(Phien phien) => phien.VaiTro == "Chủ nhiệm bộ môn";

    private static void KiemTraQuyen(Phien phien)
    {
        if (!CoQuyen(phien)) throw new UnauthorizedAccessException("Không có quyền thực hiện.");
    }

    public static Task<DuLieuPhieuPhanCong> ChonDuLieuAsync(Phien phien)
    {
        KiemTraQuyen(phien);
        return PhieuPhanCongDAL.ChonDuLieuAsync(phien);
    }

    public static Task<List<PhieuPhanCong>> LayDanhSachAsync(
        Phien phien, string? locHk, string? locKhoa, string? locBm, string? locTrangThai)
    {
        KiemTraQuyen(phien);
        return PhieuPhanCongDAL.LayDanhSachAsync(phien, locHk, locKhoa, locBm, locTrangThai);
    }

    public static Task<List<ChiTietPhieuPc>> LayChiTietAsync(
        Phien phien, int? maPhieu, string? maHk = null, string? maKhoa = null)
    {
        KiemTraQuyen(phien);
        return PhieuPhanCongDAL.LayChiTietAsync(phien, maPhieu, maHk, maKhoa);
    }

    public static async Task<int> TaoVaGuiBoMonAsync(
        Phien phien, string maHk, string maBm, DateTime? hanNop, string? ghiChuKhoa, List<MonGiaoKhoa> dsMon)
    {
        if (!CoQuyenKhoa(phien))
            throw new UnauthorizedAccessException("Không có quyền thực hiện.");
        if (string.IsNullOrWhiteSpace(maHk) || string.IsNullOrWhiteSpace(maBm))
            throw new ArgumentException("Chọn Học kỳ và Bộ môn.");
        if (dsMon == null || dsMon.Count == 0)
            throw new ArgumentException("Chọn ít nhất một môn học.");
        if (dsMon.Any(m => string.IsNullOrWhiteSpace(m.MaMH) || m.SoTietMon <= 0))
            throw new ArgumentException("Số tiết môn học phải lớn hơn 0.");

        int maPhieu = await PhieuPhanCongDAL.TaoVaGuiBoMonAsync(phien, maHk.Trim(), maBm.Trim(), hanNop, ghiChuKhoa?.Trim(), dsMon);
        await NhatKyBLL.GhiAnToanAsync(phien, "Tạo phiếu phân công", "Phiếu phân công", maPhieu.ToString(), $"{maHk} · {maBm} ({dsMon.Count} môn).");
        return maPhieu;
    }

    /// <summary>
    /// Kiểm tra định mức giảng viên tại tầng BLL từ số liệu thô lấy về từ CSDL.
    /// </summary>
    internal static string? KiemTraCanhBaoDinhMuc(string maGv, int dinhMucTiet, int tongTietHk)
    {
        if (dinhMucTiet <= 0 || tongTietHk <= dinhMucTiet) return null;
        return $"Vượt định mức: {tongTietHk}/{dinhMucTiet} tiết.";
    }

    public static async Task<KetQuaPhanCongMon> BoMonPhanCongAsync(
        Phien phien, int maPhieu, int? maCt, string? maMh, int? soTietMon,
        string? maGv, string? vaiTro, int? soTietPc, string? ghiChu, string hanhDong)
    {
        KiemTraQuyen(phien);
        if (maPhieu <= 0) throw new ArgumentException("Chọn phiếu hợp lệ.");
        if (hanhDong is "CapNhat" or "ThemDong")
        {
            if (string.IsNullOrWhiteSpace(maGv))
                throw new ArgumentException("Chọn giảng viên.");
            if (vaiTro is not ("Giảng chính" or "Trợ giảng"))
                throw new ArgumentException("Vai trò không hợp lệ.");
            if (!soTietPc.HasValue || soTietPc.Value <= 0)
                throw new ArgumentException("Số tiết phải lớn hơn 0.");
        }

        var raw = await PhieuPhanCongDAL.BoMonPhanCongAsync(
            phien, maPhieu, maCt, maMh?.Trim(), soTietMon, maGv?.Trim(), vaiTro, soTietPc, ghiChu?.Trim(), hanhDong);

        string? canhBao = hanhDong is "CapNhat" or "ThemDong" && !string.IsNullOrWhiteSpace(maGv)
            ? KiemTraCanhBaoDinhMuc(maGv.Trim(), raw.DinhMucTiet, raw.TongTietHK)
            : null;

        await NhatKyBLL.GhiAnToanAsync(phien, "Phân công trên phiếu", "Phiếu phân công", maPhieu.ToString(),
            $"{hanhDong} · {maMh} · {maGv ?? "Bỏ GV"} ({soTietPc ?? 0}t).");
        return raw with { CanhBaoDinhMuc = canhBao };
    }

    public static async Task BoMonNopKhoaAsync(Phien phien, int maPhieu, string? ghiChuBoMon)
    {
        if (!CoQuyenBoMon(phien))
            throw new UnauthorizedAccessException("Không có quyền thực hiện.");
        if (maPhieu <= 0) throw new ArgumentException("Chọn phiếu cần nộp.");
        await PhieuPhanCongDAL.BoMonNopKhoaAsync(phien, maPhieu, ghiChuBoMon?.Trim());
        await NhatKyBLL.GhiAnToanAsync(phien, "BM nộp phiếu lên Khoa", "Phiếu phân công", maPhieu.ToString());
    }

    public static async Task<int> KhoaDuyetAsync(Phien phien, int maPhieu)
    {
        if (!CoQuyenKhoa(phien))
            throw new UnauthorizedAccessException("Không có quyền thực hiện.");
        int n = await PhieuPhanCongDAL.KhoaXuLyAsync(phien, maPhieu, null, null, "Duyet", null);
        await NhatKyBLL.GhiAnToanAsync(phien, "Khoa duyệt phiếu", "Phiếu phân công", maPhieu.ToString());
        return n;
    }

    public static async Task<int> KhoaTraLaiBoMonAsync(Phien phien, int maPhieu, string lyDo)
    {
        if (!CoQuyenKhoa(phien))
            throw new UnauthorizedAccessException("Không có quyền thực hiện.");
        if (string.IsNullOrWhiteSpace(lyDo))
            throw new ArgumentException("Vui lòng nhập ghi chú chỉnh sửa.");
        int n = await PhieuPhanCongDAL.KhoaXuLyAsync(phien, maPhieu, null, null, "TraLaiBoMon", lyDo.Trim());
        await NhatKyBLL.GhiAnToanAsync(phien, "Khoa trả lại BM", "Phiếu phân công", maPhieu.ToString(), lyDo.Trim());
        return n;
    }

    public static async Task<int> TaoPhieuHangLoatChoKhoaAsync(
        Phien phien, string maHk, DateTime? hanNop, string? ghiChuKhoa, DuLieuPhieuPhanCong dl, IEnumerable<PhieuPhanCong> daCo)
    {
        if (!CoQuyenKhoa(phien))
            throw new UnauthorizedAccessException("Không có quyền thực hiện.");
        if (string.IsNullOrWhiteSpace(maHk))
            throw new ArgumentException("Chọn Học kỳ.");
        var bmDaCo = daCo.Where(p => p.MaHK == maHk).Select(p => p.MaBM).ToHashSet(StringComparer.OrdinalIgnoreCase);
        int dem = 0;
        foreach (var bm in dl.BoMon)
        {
            if (bmDaCo.Contains(bm.MaBM)) continue;
            var dsMon = dl.MonHoc.Where(m => m.MaBM == bm.MaBM).Select(m => new MonGiaoKhoa(m.MaMH, m.TongSoTiet)).ToList();
            if (dsMon.Count == 0) continue;
            await PhieuPhanCongDAL.TaoVaGuiBoMonAsync(phien, maHk.Trim(), bm.MaBM, hanNop, ghiChuKhoa?.Trim(), dsMon);
            dem++;
        }
        if (dem == 0)
            throw new InvalidOperationException("Tất cả bộ môn đều đã có phiếu.");
        await NhatKyBLL.GhiAnToanAsync(phien, "Tạo phiếu hàng loạt", "Phiếu phân công", maHk, $"Đã tạo {dem} phiếu.");
        return dem;
    }

    public static async Task SuaPhieuKhoaAsync(
        Phien phien, int maPhieu, DateTime? hanNop, string? ghiChuKhoa, List<MonGiaoKhoa> dsMon)
    {
        if (!CoQuyenKhoa(phien))
            throw new UnauthorizedAccessException("Không có quyền thực hiện.");
        if (maPhieu <= 0) throw new ArgumentException("Chọn phiếu cần sửa.");
        if (dsMon == null || dsMon.Count == 0)
            throw new ArgumentException("Chọn ít nhất một môn học.");
        if (dsMon.Any(m => string.IsNullOrWhiteSpace(m.MaMH) || m.SoTietMon <= 0))
            throw new ArgumentException("Số tiết môn học phải lớn hơn 0.");

        await PhieuPhanCongDAL.SuaNoiDungKhoaAsync(phien, maPhieu, hanNop, ghiChuKhoa?.Trim(), dsMon, "CapNhat");
        await NhatKyBLL.GhiAnToanAsync(phien, "Sửa phiếu phân công", "Phiếu phân công", maPhieu.ToString(), $"Cập nhật {dsMon.Count} môn.");
    }

    public static async Task XoaPhieuKhoaAsync(Phien phien, int maPhieu)
    {
        if (!CoQuyenKhoa(phien))
            throw new UnauthorizedAccessException("Không có quyền thực hiện.");
        if (maPhieu <= 0) throw new ArgumentException("Chọn phiếu cần xóa.");
        await PhieuPhanCongDAL.SuaNoiDungKhoaAsync(phien, maPhieu, null, null, null, "XoaPhieu");
        await NhatKyBLL.GhiAnToanAsync(phien, "Xóa phiếu phân công", "Phiếu phân công", maPhieu.ToString());
    }
}
