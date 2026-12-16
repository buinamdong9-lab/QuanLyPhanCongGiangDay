namespace QuanLyPhanCongGiangDay.DTO;

internal sealed record Khoa(string MaKhoa, string TenKhoa, string? DienThoai, string? Email, string TruongKhoa = "Chưa bổ nhiệm");
internal sealed record TrangKhoa(List<Khoa> DanhSach, long Tong, long Trang);
