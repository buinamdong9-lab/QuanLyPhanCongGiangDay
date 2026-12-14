using QuanLyPhanCongGiangDay.BLL;
using QuanLyPhanCongGiangDay.DTO;

namespace QuanLyPhanCongGiangDay.GUI;

public partial class FrmMain : Form
{
    private readonly Phien? _phien;
    private readonly HashSet<Control> _daChuanHoa = [];
    private Control? _manHinhHienTai;
    private RadioButton? _nutHienTai;
    internal bool DangXuat { get; private set; }

    public FrmMain()
    {
        InitializeComponent();
        _daChuanHoa.Add(pnlContent);
        _manHinhHienTai = pnlContent;
        _nutHienTai = btnLich;
        AntdMilitaryDesignSystem.NangCapManHinh(this);
        MilitaryTheme.ChuanHoaTatCaBang(pnlContent);
    }

    internal FrmMain(Phien phien) : this()
    {
        _phien = phien;
        bool laAdmin = NguoiDungBLL.CoQuyenQuanLy(phien);
        bool coThongKe = ThongKeBLL.CoQuyen(phien);
        lblDanhMuc.Visible = laAdmin || BoMonBLL.CoQuyen(phien) || MonHocBLL.CoQuyen(phien) || GiaoVienBLL.CoQuyen(phien);
        lblDaoTao.Visible = laAdmin || coThongKe || PhanCongBLL.CoQuyen(phien);
        btnNhatKy.Visible = btnNguoiDung.Visible = laAdmin;
        lblHeThong.Visible = laAdmin;

        btnThongKe.Visible = coThongKe;
        btnDashboard.Visible = false;
        btnLapLich.Visible = LichBLL.CoQuyen(phien);
        btnPhanCong.Visible = phien.VaiTro is "Admin" or "Chủ nhiệm bộ môn";
        btnPhanCong.Text = "Phân công giảng dạy";
        btnPhieuPhanCong.Visible = phien.VaiTro is "Admin" or "Trưởng khoa";
        btnPhieuPhanCong.Text = "Phiếu phân công";
        btnLopHocPhan.Visible = LopHocPhanBLL.CoQuyen(phien);
        btnLopChuyenNganh.Visible = LopChuyenNganhBLL.CoQuyen(phien);
        btnPhongHoc.Visible = PhongHocBLL.CoQuyen(phien);
        btnHocKy.Visible = HocKyBLL.CoQuyen(phien);
        btnGiaoVien.Visible = GiaoVienBLL.CoQuyen(phien);
        btnMonHoc.Visible = MonHocBLL.CoQuyen(phien);
        btnBoMon.Visible = BoMonBLL.CoQuyen(phien);
        btnKhoa.Visible = KhoaBLL.CoQuyen(phien);
        btnDoiMatKhau.Visible = NguoiDungBLL.CoQuyenDoiMatKhau(phien);

        lblTaiKhoan.Text = $"{phien.TenDangNhap}   ·   {phien.VaiTro}";
        lblKetNoi.Text = "SQL Server · Đã xác thực";
        lblPhienBan.Text = $"Phiên bản {typeof(FrmMain).Assembly.GetName().Version?.ToString(3)}";
        pnlContent.TrangThaiKetNoi += (_, trangThai) => lblKetNoi.Text = trangThai;
        ucPhieuPhanCong.YeuCauMoLopHocPhan += (_, _) => LopHocPhan_Click(this, EventArgs.Empty);
    }

    private async void FrmMain_Shown(object? sender, EventArgs e)
    {
        if (_phien != null) await pnlContent.MoAsync(_phien);
    }

    private void FrmMain_FormClosed(object? sender, FormClosedEventArgs e) => pnlContent.HuyTai();

    protected override bool ProcessCmdKey(ref Message msg, Keys keyData) =>
        UxDesktopHelper.XuLyPhimTat(_manHinhHienTai, keyData) || base.ProcessCmdKey(ref msg, keyData);

    private bool HienManHinh(Control manHinh, RadioButton nut)
    {
        if (_manHinhHienTai != null && _manHinhHienTai != manHinh && !UxDesktopHelper.XacNhanChuyenManHinh(this, _manHinhHienTai))
        {
            if (_nutHienTai != null) _nutHienTai.Checked = true;
            return false;
        }
        if (_daChuanHoa.Add(manHinh))
        {
            MilitaryTheme.ChuanHoaTatCaBang(manHinh);
            UxDesktopHelper.GanErrorProviderVaTrangThai(manHinh, s => { if (!IsDisposed) lblKetNoi.Text = s; });
        }
        nut.Checked = true;
        foreach (Control muc in pnlNoiDung.Controls)
            muc.Visible = muc == manHinh;
        _manHinhHienTai = manHinh;
        _nutHienTai = nut;
        return true;
    }

    private void Lich_Click(object? sender, EventArgs e) => MoLich(false);
    private void DanhSach_Click(object? sender, EventArgs e) => MoLich(true);

    private void TroLyAi_Click(object? sender, EventArgs e)
    {
        if (_phien == null || !HienManHinh(ucTroLyAi, btnTroLyAi)) return;
        ucTroLyAi.Mo(_phien);
    }

    private void MoLich(bool danhSach)
    {
        if (!HienManHinh(pnlContent, danhSach ? btnDanhSach : btnLich)) return;
        pnlContent.XemDanhSach(danhSach);
    }

    private async void Khoa_Click(object? sender, EventArgs e)
    {
        if (_phien == null || !KhoaBLL.CoQuyen(_phien) || !HienManHinh(ucKhoa, btnKhoa)) return;
        await ucKhoa.MoAsync(_phien);
    }

    private async void BoMon_Click(object? sender, EventArgs e)
    {
        if (_phien == null || !BoMonBLL.CoQuyen(_phien) || !HienManHinh(ucBoMon, btnBoMon)) return;
        await ucBoMon.MoAsync(_phien);
    }

    private async void MonHoc_Click(object? sender, EventArgs e)
    {
        if (_phien == null || !MonHocBLL.CoQuyen(_phien) || !HienManHinh(ucMonHoc, btnMonHoc)) return;
        await ucMonHoc.MoAsync(_phien);
    }

    private async void GiaoVien_Click(object? sender, EventArgs e)
    {
        if (_phien == null || !GiaoVienBLL.CoQuyen(_phien) || !HienManHinh(ucGiaoVien, btnGiaoVien)) return;
        await ucGiaoVien.MoAsync(_phien);
    }

    private async void HocKy_Click(object? sender, EventArgs e)
    {
        if (_phien == null || !HocKyBLL.CoQuyen(_phien) || !HienManHinh(ucHocKy, btnHocKy)) return;
        await ucHocKy.MoAsync(_phien);
    }

    private async void PhongHoc_Click(object? sender, EventArgs e)
    {
        if (_phien == null || !PhongHocBLL.CoQuyen(_phien) || !HienManHinh(ucPhongHoc, btnPhongHoc)) return;
        await ucPhongHoc.MoAsync(_phien);
    }

    private async void LopChuyenNganh_Click(object? sender, EventArgs e)
    {
        if (_phien == null || !LopChuyenNganhBLL.CoQuyen(_phien) || !HienManHinh(ucLopChuyenNganh, btnLopChuyenNganh)) return;
        await ucLopChuyenNganh.MoAsync(_phien);
    }

    private async void LopHocPhan_Click(object? sender, EventArgs e)
    {
        if (_phien == null || !LopHocPhanBLL.CoQuyen(_phien) || !HienManHinh(ucLopHocPhan, btnLopHocPhan)) return;
        await ucLopHocPhan.MoAsync(_phien);
    }

    private async void PhanCong_Click(object? sender, EventArgs e)
    {
        if (_phien == null || _phien.VaiTro is not ("Admin" or "Chủ nhiệm bộ môn") || !HienManHinh(ucPhanCongGiangDay, btnPhanCong)) return;
        await ucPhanCongGiangDay.MoAsync(_phien);
    }

    private async void PhieuPhanCong_Click(object? sender, EventArgs e)
    {
        if (_phien == null || _phien.VaiTro is not ("Admin" or "Trưởng khoa") || !HienManHinh(ucPhieuPhanCong, btnPhieuPhanCong)) return;
        await ucPhieuPhanCong.MoAsync(_phien);
    }

    private async void LapLich_Click(object? sender, EventArgs e)
    {
        if (_phien == null || !LichBLL.CoQuyen(_phien) || !HienManHinh(ucLichGiangDay, btnLapLich)) return;
        await ucLichGiangDay.MoAsync(_phien);
    }

    private async void Dashboard_Click(object? sender, EventArgs e)
    {
        if (_phien == null || !ThongKeBLL.CoQuyen(_phien) || !HienManHinh(ucDashboard, btnDashboard)) return;
        await ucDashboard.MoAsync(_phien);
    }

    private async void ThongKe_Click(object? sender, EventArgs e)
    {
        if (_phien == null || !ThongKeBLL.CoQuyen(_phien) || !HienManHinh(ucThongKe, btnThongKe)) return;
        await ucThongKe.MoAsync(_phien);
    }

    private async void NguoiDung_Click(object? sender, EventArgs e)
    {
        if (_phien == null || !NguoiDungBLL.CoQuyenQuanLy(_phien) || !HienManHinh(ucNguoiDung, btnNguoiDung)) return;
        await ucNguoiDung.MoAsync(_phien);
    }

    private async void NhatKy_Click(object? sender, EventArgs e)
    {
        if (_phien == null || !NhatKyBLL.CoQuyen(_phien) || !HienManHinh(ucNhatKyHeThong, btnNhatKy)) return;
        await ucNhatKyHeThong.MoAsync(_phien);
    }

    private void DoiMatKhau_Click(object? sender, EventArgs e)
    {
        if (_phien == null || !NguoiDungBLL.CoQuyenDoiMatKhau(_phien)) return;
        using var dlg = new FrmDoiMatKhau(_phien);
        if (dlg.ShowDialog(this) == DialogResult.OK)
            lblKetNoi.Text = $"Đã cập nhật mật khẩu cho {_phien.TenDangNhap}";
    }

    private void DangXuat_Click(object? sender, EventArgs e)
    {
        DangXuat = true;
        Close();
    }

    private void pnlNhanDien_Paint(object sender, PaintEventArgs e)
    {

    }
}
