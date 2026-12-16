namespace QuanLyPhanCongGiangDay.DTO;

internal sealed record BoMon(string MaBM, string TenBM, string? DienThoai, string? Email, string MaKhoa, string TenKhoa, string ChuNhiemBM = "Chưa bổ nhiệm");
internal sealed record TrangBoMon(List<BoMon> DanhSach, long Tong, long Trang);
internal sealed record LuaChonKhoa(string MaKhoa, string TenKhoa);
