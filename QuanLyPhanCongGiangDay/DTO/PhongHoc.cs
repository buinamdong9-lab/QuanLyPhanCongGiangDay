namespace QuanLyPhanCongGiangDay.DTO;

internal sealed record PhongHoc(string MaPhong, string TenPhong, int SucChua, string? Toa, string? LoaiPhong);
internal sealed record TrangPhongHoc(List<PhongHoc> DanhSach, long Tong, long Trang);
