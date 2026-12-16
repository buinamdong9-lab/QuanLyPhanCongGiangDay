using QuanLyPhanCongGiangDay.DAL;
using QuanLyPhanCongGiangDay.DTO;

namespace QuanLyPhanCongGiangDay.BLL;

internal static class LopHocPhanBLL
{
    public static bool CoQuyen(Phien phien) => phien.VaiTro == "Admin";

    private static void KiemTraQuyen(Phien phien)
    {
        if (!CoQuyen(phien)) throw new UnauthorizedAccessException("Bạn không có quyền quản lý lớp học phần.");
    }

    public static Task<TrangLopHocPhan> LayTrang(
        Phien phien, string tim, string? locHk, string? locMh, string? locTrangThai, long trang, int co, string? locBm = null)
    {
        KiemTraQuyen(phien);
        if (tim.Length > 100 || (locHk != null && locHk.Length > 10) || (locBm != null && locBm.Length > 20) ||
            (locMh != null && locMh.Length > 10) ||
            (locTrangThai != null && locTrangThai is not ("Đang mở" or "Đã đóng" or "Đã hủy")) ||
            trang < 1 || co is not (20 or 50 or 100))
            throw new ArgumentException("Bộ lọc hoặc kích thước trang không hợp lệ.");
        return LopHocPhanDAL.LayTrang(phien, tim.Trim(), locHk, locMh, locTrangThai, trang, co, locBm);
    }

    public static Task<ChiTietLopHocPhan?> LayTheoMa(Phien phien, string maLhp)
    {
        KiemTraQuyen(phien);
        if (string.IsNullOrWhiteSpace(maLhp) || maLhp.Length > 15)
            throw new ArgumentException("Mã lớp học phần không hợp lệ.");
        return LopHocPhanDAL.LayTheoMa(phien, maLhp);
    }

    public static Task<DuLieuLopHocPhan> ChonDuLieu(Phien phien)
    {
        KiemTraQuyen(phien);
        return LopHocPhanDAL.ChonDuLieu(phien);
    }

    public static Task Luu(Phien phien, ChiTietLopHocPhan? cu, LopHocPhan moi, List<LopChuyenNganh> daGhep)
    {
        KiemTraQuyen(phien);
        if (string.IsNullOrWhiteSpace(moi.MaLHP) || moi.MaLHP.Length > 15 ||
            string.IsNullOrWhiteSpace(moi.TenLop) || moi.TenLop.Length > 200)
            throw new ArgumentException("Nhập mã lớp học phần (tối đa 15 ký tự) và tên lớp (tối đa 200 ký tự).");
        if (cu != null && cu.Lop.MaLHP != moi.MaLHP)
            throw new ArgumentException("Mã lớp học phần đã lưu phải được giữ nguyên.");
        if (moi.SiSoToiDa <= 0)
            throw new ArgumentException("Sĩ số tối đa phải lớn hơn 0.");
        if (moi.TrangThai is not ("Đang mở" or "Đã đóng" or "Đã hủy"))
            throw new ArgumentException("Trạng thái lớp học phần không hợp lệ.");
        if (string.IsNullOrWhiteSpace(moi.MaMH) || moi.MaMH.Length > 10 ||
            string.IsNullOrWhiteSpace(moi.MaHK) || moi.MaHK.Length > 10)
            throw new ArgumentException("Chọn môn học và học kỳ cho lớp học phần.");

        var maLcn = new List<string>(daGhep.Count);
        var daCo = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        long tong = 0;
        foreach (var lcn in daGhep)
        {
            if (string.IsNullOrWhiteSpace(lcn.MaLCN) || lcn.MaLCN.Length > 15)
                throw new ArgumentException("Mã lớp chuyên ngành ghép không hợp lệ.");
            if (!daCo.Add(lcn.MaLCN))
                throw new ArgumentException($"Không được ghép trùng lớp chuyên ngành {lcn.MaLCN}.");
            if (!string.Equals(lcn.KhoaHoc.Trim(), daGhep[0].KhoaHoc.Trim(), StringComparison.OrdinalIgnoreCase))
                throw new ArgumentException("Các lớp chuyên ngành thuộc hai khóa khác nhau phải học ở hai lớp học phần riêng.");
            maLcn.Add(lcn.MaLCN);
            tong += lcn.SiSo;
        }
        if (tong > moi.SiSoToiDa)
            throw new ArgumentException($"Tổng sĩ số ghép ({tong}) vượt sĩ số tối đa ({moi.SiSoToiDa}).");

        return LopHocPhanDAL.Ghi(phien, cu, moi, maLcn);
    }

    public static Task Xoa(Phien phien, ChiTietLopHocPhan cu)
    {
        KiemTraQuyen(phien);
        return LopHocPhanDAL.Ghi(phien, cu, null, null);
    }
}
