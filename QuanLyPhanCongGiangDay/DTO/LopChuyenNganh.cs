namespace QuanLyPhanCongGiangDay.DTO;

internal sealed record LopChuyenNganh(string MaLCN, string TenLCN, string KhoaHoc, int SiSo, string MaBM, string TenBM);
internal sealed record TrangLopChuyenNganh(List<LopChuyenNganh> DanhSach, long Tong, long Trang);
