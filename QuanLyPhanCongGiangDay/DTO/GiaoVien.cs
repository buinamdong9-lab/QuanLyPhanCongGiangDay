namespace QuanLyPhanCongGiangDay.DTO;

internal sealed record GiaoVien(string MaGV, string HoTen, DateTime NgaySinh, string? GioiTinh, string? HocVi,
    string Email, string? SDT, string TrangThai, int DinhMucTiet, string MaBM, string TenBM, string VaiTro = "Chưa cấp TK");
internal sealed record TrangGiaoVien(List<GiaoVien> DanhSach, long Tong, long Trang);
