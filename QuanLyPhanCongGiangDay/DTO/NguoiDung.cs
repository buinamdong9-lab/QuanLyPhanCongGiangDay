namespace QuanLyPhanCongGiangDay.DTO;

internal sealed record NguoiDung(
    string MaND,
    string TenDangNhap,
    string VaiTro,
    string TrangThai,
    string? MaGV,
    string HoTenGV,
    DateTime NgayTao,
    string TinhTrangMatKhau);

internal sealed record LuaChonGvTaiKhoan(string MaGV, string HienThi);
internal sealed record TrangNguoiDung(List<NguoiDung> DanhSach, long Tong, long Trang);
internal sealed record ThongTinDangNhap(Phien Phien, string MatKhauBam, string TrangThai, string? MaGV);
