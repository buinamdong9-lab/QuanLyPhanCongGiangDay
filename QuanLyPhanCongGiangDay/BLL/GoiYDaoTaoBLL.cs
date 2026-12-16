using QuanLyPhanCongGiangDay.DAL;
using QuanLyPhanCongGiangDay.DTO;

namespace QuanLyPhanCongGiangDay.BLL;

internal static class GoiYDaoTaoBLL
{
    private static void KiemTraQuyenPhanCong(Phien phien)
    {
        if (phien.VaiTro != "Admin") throw new UnauthorizedAccessException("Bạn không có quyền nhận gợi ý phân công giáo viên.");
    }

    private static void KiemTraQuyenLich(Phien phien)
    {
        if (phien.VaiTro is not ("Admin" or "Trưởng khoa")) throw new UnauthorizedAccessException("Bạn không có quyền sử dụng chức năng gợi ý lịch giảng dạy.");
    }

    public static Task<List<GoiYGiaoVien>> LayGoiYGiaoVien(Phien phien, string maLhp)
    {
        KiemTraQuyenPhanCong(phien);
        if (string.IsNullOrWhiteSpace(maLhp) || maLhp.Length > 15)
            throw new ArgumentException("Chọn lớp học phần cần gợi ý giáo viên.");
        return GoiYDAL.LayGoiYGiaoVienAsync(phien, maLhp.Trim());
    }

    public static Task<List<GoiYKhungLich>> LayGoiYKhungLich(
        Phien phien, string maLhp, DateTime ngayHoc, int soTiet, int? maPc = null)
    {
        KiemTraQuyenLich(phien);
        if (string.IsNullOrWhiteSpace(maLhp) || maLhp.Length > 15)
            throw new ArgumentException("Chọn lớp học phần cần gợi ý lịch.");
        if (ngayHoc.Year is < 2000 or > 2100)
            throw new ArgumentException("Ngày học gợi ý không hợp lệ.");
        if (soTiet is < 1 or > 12)
            throw new ArgumentException("Số tiết buổi học phải từ 1 đến 12.");
        if (maPc is <= 0) throw new ArgumentException("Mã phân công không hợp lệ.");
        return GoiYDAL.LayGoiYKhungLichAsync(phien, maLhp.Trim(), ngayHoc, (byte)soTiet, maPc);
    }
}
