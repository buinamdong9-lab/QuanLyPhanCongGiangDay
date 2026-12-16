using QuanLyPhanCongGiangDay.DTO;

namespace QuanLyPhanCongGiangDay.GUI;

public partial class FrmChiTietBuoiHoc : Form
{
    private sealed record DongBuoiHoc(
        BuoiThoiKhoaBieu Goc,
        int MaLich,
        string MaLHP,
        string TenMH,
        string TietHienThi,
        string PhongHienThi,
        string GiaoVienHienThi,
        string LopCnHienThi,
        string TrangThai);

    private readonly List<DongBuoiHoc> _tatCa;

    public FrmChiTietBuoiHoc() : this(DateTime.Today,1,[]) { }

    internal FrmChiTietBuoiHoc(DateTime ngay, int tiet, List<BuoiThoiKhoaBieu> danhSach)
    {
        InitializeComponent();
        dgvBuoiHoc.AutoGenerateColumns = false;
        MilitaryTheme.GanTrangThaiNut(btnDong, MilitaryTheme.Primary, Color.White);
        AntdMilitaryDesignSystem.NangCapManHinh(this);
        MilitaryTheme.ChuanHoaTatCaBang(this);

        string thu = ngay.DayOfWeek == DayOfWeek.Sunday
            ? "Chủ nhật"
            : $"Thứ {(int)ngay.DayOfWeek + 1}";

        Text = $"Chi tiết buổi học · {thu} ({ngay:dd/MM/yyyy}) · Tiết {tiet}";
        lblTieuDe.Text = $"CHI TIẾT BUỔI HỌC · {thu.ToUpperInvariant()} ({ngay:dd/MM/yyyy}) · TIẾT {tiet}";

        _tatCa = danhSach
            .OrderBy(b => b.TietBatDau)
            .ThenBy(b => b.MaPhong, StringComparer.OrdinalIgnoreCase)
            .ThenBy(b => b.MaLHP, StringComparer.OrdinalIgnoreCase)
            .Select(b => new DongBuoiHoc(
                b,
                b.MaLich,
                b.MaLHP,
                b.TenMH,
                $"Tiết {b.TietBatDau}–{b.TietKetThuc} ({b.SoTiet}t)",
                string.IsNullOrWhiteSpace(b.TenPhong) || string.Equals(b.TenPhong, b.MaPhong, StringComparison.OrdinalIgnoreCase)
                    ? b.MaPhong
                    : $"{b.MaPhong} · {b.TenPhong}",
                string.IsNullOrWhiteSpace(b.GiaoVien) ? "Chưa phân công" : b.GiaoVien,
                string.IsNullOrWhiteSpace(b.LopChuyenNganh) ? "Chưa ghép" : b.LopChuyenNganh,
                b.TrangThai))
            .ToList();

        ApDungLoc("");
    }

    private void Tim_TextChanged(object? sender, EventArgs e) => ApDungLoc(txtTim.Text.Trim());

    private void ApDungLoc(string tuKhoa)
    {
        List<DongBuoiHoc> ketQua = string.IsNullOrEmpty(tuKhoa)
            ? _tatCa
            : _tatCa.Where(x =>
                x.MaLHP.Contains(tuKhoa, StringComparison.OrdinalIgnoreCase)
                || x.TenMH.Contains(tuKhoa, StringComparison.OrdinalIgnoreCase)
                || x.PhongHienThi.Contains(tuKhoa, StringComparison.OrdinalIgnoreCase)
                || x.GiaoVienHienThi.Contains(tuKhoa, StringComparison.OrdinalIgnoreCase)
                || x.LopCnHienThi.Contains(tuKhoa, StringComparison.OrdinalIgnoreCase)
                || x.TrangThai.Contains(tuKhoa, StringComparison.OrdinalIgnoreCase)).ToList();

        dgvBuoiHoc.DataSource = ketQua;
        lblPhuDe.Text = string.IsNullOrEmpty(tuKhoa)
            ? $"{_tatCa.Count} buổi học trong khung tiết này"
            : $"Hiển thị {ketQua.Count}/{_tatCa.Count} buổi học";
        HienChiTietDong();
    }

    private void BuoiHoc_SelectionChanged(object? sender, EventArgs e) => HienChiTietDong();

    private void HienChiTietDong()
    {
        if (dgvBuoiHoc.CurrentRow?.DataBoundItem is not DongBuoiHoc d)
        {
            lblChiTiet.Text = "Không có buổi học phù hợp.";
            return;
        }
        var b = d.Goc;
        lblChiTiet.Text =
            $"Lớp học phần: {b.MaLHP} ({b.TenLop}) · Môn học: {b.TenMH} · Học kỳ: {b.MaHK}\r\n" +
            $"Thời gian: {b.NgayHoc:dd/MM/yyyy}, {d.TietHienThi} · Phòng: {d.PhongHienThi} · GV: {d.GiaoVienHienThi} · Lớp CN: {d.LopCnHienThi} · Trạng thái: {b.TrangThai}";
    }
}
