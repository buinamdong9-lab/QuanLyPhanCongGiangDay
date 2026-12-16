using System.Data;
using QuanLyPhanCongGiangDay.DTO;
using QuanLyPhanCongGiangDay.DAL;

namespace QuanLyPhanCongGiangDay.BLL;

internal static class PhieuBBll
{
    public static bool ChoPhep(string vaiTro,string lenh) => vaiTro switch
    {
        "Admin" => lenh is "TrienKhai" or "Doc",
        "Trưởng khoa" => lenh is "Tao" or "ThemLop" or "Sua" or "Xoa" or "Tra" or "Duyet" or "ChapNhan" or "TuChoi" or "Doc",
        "Chủ nhiệm bộ môn" => lenh is "Luu" or "Nop" or "ThuHoi" or "DeNghi" or "Doc",
        _ => false
    };

    public static Task<DataSet> Doc(Phien p) => ChoPhep(p.VaiTro,"Doc") ?
        PhieuBDal.Doc(p) : throw new UnauthorizedAccessException("Không có quyền đọc phiếu.");

    public static Task<int> Ghi(Phien p,LenhB x)
    {
        if (!ChoPhep(p.VaiTro,x.Lenh)) throw new UnauthorizedAccessException("Không có quyền thực hiện.");
        if (x.Lenh is "Tra" or "TuChoi" or "DeNghi" && string.IsNullOrWhiteSpace(x.LyDo))
            throw new ArgumentException("Vui lòng nhập lý do.");
        if (x.LyDo?.Length > 300) throw new ArgumentException("Lý do tối đa 300 ký tự.");
        return PhieuBDal.Ghi(p,x);
    }
}
