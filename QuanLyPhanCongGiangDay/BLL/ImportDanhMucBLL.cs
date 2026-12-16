using System.Globalization;
using QuanLyPhanCongGiangDay.DTO;

namespace QuanLyPhanCongGiangDay.BLL;

internal static class ImportDanhMucBLL
{
    public static string[] LayCotMau(string loai) => loai switch
    {
        "Khoa" => ["MaKhoa", "TenKhoa", "DienThoai", "Email"],
        "BoMon" => ["MaBM", "TenBM", "DienThoai", "Email", "MaKhoa"],
        "GiaoVien" => ["MaGV", "HoTen", "NgaySinh (yyyy-MM-dd)", "GioiTinh", "HocVi", "Email", "SDT", "TrangThai", "DinhMucTiet", "MaBM"],
        "MonHoc" => ["MaMH", "TenMH", "SoTinChi", "SoTietLT", "SoTietTH", "MaBM"],
        "PhongHoc" => ["MaPhong", "TenPhong", "SucChua", "Toa", "LoaiPhong"],
        "LopChuyenNganh" => ["MaLCN", "TenLCN", "KhoaHoc", "SiSo", "MaBM"],
        _ => throw new ArgumentException("Loại danh mục nhập không hợp lệ.")
    };

    public static async Task<KetQuaImport> NhapTuTepAsync(Phien phien, string loai, string duongDan)
    {
        if (phien.VaiTro != "Admin")
            throw new UnauthorizedAccessException("Bạn không có quyền nhập dữ liệu danh mục.");
        string[] cotMau = LayCotMau(loai);
        var (header, rows) = DocBangImport.DocTep(duongDan);
        if (header.Count < cotMau.Length)
            throw new ArgumentException($"Tệp mẫu {loai} cần tối thiểu {cotMau.Length} cột ({string.Join(", ", cotMau)}).");

        int thanhCong = 0;
        var loi = new List<string>();
        for (int i = 0; i < rows.Count; i++)
        {
            var r = rows[i];
            int soDong = i + 2;
            try
            {
                await NhapMotDongAsync(phien, loai, r);
                thanhCong++;
            }
            catch (Exception ex) when (ex is ArgumentException or InvalidOperationException or FormatException)
            {
                loi.Add($"Dòng {soDong}: {ex.Message}");
            }
        }

        await NhatKyBLL.GhiAnToanAsync(phien, "Import dữ liệu", loai, null,
            $"Thành công {thanhCong} dòng, lỗi {loi.Count} dòng từ tệp {Path.GetFileName(duongDan)}.");
        return new KetQuaImport(thanhCong, loi);
    }

    private static string O(List<string> r, int idx) => idx < r.Count ? r[idx].Trim() : "";
    private static string? TuyChon(List<string> r, int idx) { string s = O(r, idx); return s.Length == 0 ? null : s; }
    private static int SoNguyen(List<string> r, int idx, string tenCot) =>
        int.TryParse(O(r, idx), out int kq) ? kq : throw new ArgumentException($"Cột {tenCot} phải là số nguyên.");

    private static DateTime Ngay(List<string> r, int idx)
    {
        string s = O(r, idx);
        string[] fmt = ["yyyy-MM-dd", "dd/MM/yyyy", "d/M/yyyy", "MM/dd/yyyy"];
        if (DateTime.TryParseExact(s, fmt, CultureInfo.InvariantCulture, DateTimeStyles.None, out var d)) return d;
        if (DateTime.TryParse(s, CultureInfo.CurrentCulture, DateTimeStyles.None, out d)) return d;
        throw new ArgumentException($"Ngày sinh '{s}' không đúng định dạng (yyyy-MM-dd hoặc dd/MM/yyyy).");
    }

    private static Task NhapMotDongAsync(Phien phien, string loai, List<string> r) => loai switch
    {
        "Khoa" => KhoaBLL.Luu(phien, null, new Khoa(O(r, 0), O(r, 1), TuyChon(r, 2), TuyChon(r, 3))),
        "BoMon" => BoMonBLL.Luu(phien, null, new BoMon(O(r, 0), O(r, 1), TuyChon(r, 2), TuyChon(r, 3), O(r, 4), "")),
        "GiaoVien" => GiaoVienBLL.Luu(phien, null, new GiaoVien(
            O(r, 0), O(r, 1), Ngay(r, 2), TuyChon(r, 3), TuyChon(r, 4), O(r, 5), TuyChon(r, 6),
            string.IsNullOrEmpty(O(r, 7)) ? "Đang giảng dạy" : O(r, 7), SoNguyen(r, 8, "DinhMucTiet"), O(r, 9), "")),
        "MonHoc" => MonHocBLL.Luu(phien, null, new MonHoc(
            O(r, 0), O(r, 1), (byte)Math.Clamp(SoNguyen(r, 2, "SoTinChi"), 0, 255),
            SoNguyen(r, 3, "SoTietLT"), SoNguyen(r, 4, "SoTietTH"), O(r, 5), "", 0)),
        "PhongHoc" => PhongHocBLL.Luu(phien, null, new PhongHoc(
            O(r, 0), O(r, 1), SoNguyen(r, 2, "SucChua"), TuyChon(r, 3), TuyChon(r, 4))),
        _ => LopChuyenNganhBLL.Luu(phien, null, new LopChuyenNganh(
            O(r, 0), O(r, 1), O(r, 2), SoNguyen(r, 3, "SiSo"), O(r, 4), ""))
    };
}
