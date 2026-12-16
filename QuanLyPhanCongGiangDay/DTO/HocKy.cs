namespace QuanLyPhanCongGiangDay.DTO;

internal sealed record HocKy(string MaHK, string TenHK, string NamHoc, DateTime NgayBatDau, DateTime NgayKetThuc);
internal sealed record TrangHocKy(List<HocKy> DanhSach, long Tong, long Trang);
