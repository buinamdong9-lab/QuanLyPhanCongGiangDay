using QuanLyPhanCongGiangDay.BLL;
using QuanLyPhanCongGiangDay.DTO;

namespace QuanLyPhanCongGiangDay.GUI;

public partial class UcNhatKyHeThong : UserControl
{
    private Phien? _phien;
    private long _trang = 1, _cuoi = 1;
    private bool _ban;
    private List<NhatKyHeThong> _hienTai = [];

    public UcNhatKyHeThong()
    {
        InitializeComponent();
        dgv.AutoGenerateColumns = false;
        ComboBoxTimKiemHelper.ChuanHoaTatCaComboBox(this);
        cboCo.SelectedIndex = 1;
        cboLocDoiTuong.SelectedIndex = 0;
        cboLoaiImport.SelectedIndex = 0;
        GanSuKien();
        CapNhatNutTrang();
    }

    internal async Task MoAsync(Phien phien)
    {
        _phien = phien;
        await ThucHien(() => Tai(_trang));
    }

    private void GanSuKien()
    {
        btnTim.Click += async (_, _) => await ThucHien(() => Tai(1));
        txtTim.KeyDown += (_, e) => { if (e.KeyCode == Keys.Enter) { e.SuppressKeyPress = true; btnTim.PerformClick(); } };
        cboLocDoiTuong.SelectedIndexChanged += async (_, _) => { if (_phien != null) await ThucHien(() => Tai(1)); };
        btnMoi.Click += async (_, _) => { txtTim.Clear(); cboLocDoiTuong.SelectedIndex = 0; await ThucHien(() => Tai(1)); };
        btnDau.Click += async (_, _) => await ThucHien(() => Tai(1));
        btnTruoc.Click += async (_, _) => await ThucHien(() => Tai(_trang - 1));
        btnSau.Click += async (_, _) => await ThucHien(() => Tai(_trang + 1));
        btnCuoi.Click += async (_, _) => await ThucHien(() => Tai(_cuoi));
        cboCo.SelectedIndexChanged += async (_, _) => { if (_phien != null) await ThucHien(() => Tai(1)); };
        btnXuatExcel.Click += XuatExcel_Click;
        btnTaiMau.Click += TaiMau_Click;
        btnImport.Click += Import_Click;
    }

    private async Task Tai(long trang)
    {
        int co = int.Parse(cboCo.Text);
        string? doiTuong = cboLocDoiTuong.SelectedIndex <= 0 ? null : cboLocDoiTuong.Text;
        var kq = await NhatKyBLL.LayTrangAsync(_phien!, txtTim.Text, doiTuong, null, null, trang, co);
        if (IsDisposed) return;
        _trang = kq.Trang;
        _cuoi = kq.Tong == 0 ? 1 : (kq.Tong - 1) / co + 1;
        _hienTai = kq.DanhSach;
        dgv.DataSource = _hienTai;
        lblTrang.Text = $"Trang {_trang}/{_cuoi} · {kq.Tong} bản ghi";
        lblBao.ForeColor = kq.Tong == 0 ? MilitaryTheme.Secondary : MilitaryTheme.Primary;
        lblBao.Text = kq.Tong == 0 ? "Chưa có nhật ký phù hợp." : "";
        CapNhatNutTrang();
    }

    private void XuatExcel_Click(object? sender, EventArgs e)
    {
        if (_hienTai.Count == 0) { lblBao.ForeColor = MilitaryTheme.Secondary; lblBao.Text = "Chưa có dòng nhật ký để xuất."; return; }
        using var dlg = new SaveFileDialog { Filter = "Excel Workbook (*.xlsx)|*.xlsx", FileName = $"NhatKy_{DateTime.Now:yyyyMMdd}.xlsx" };
        if (dlg.ShowDialog(this) != DialogResult.OK) return;
        string[] cot = ["Mã NK", "Thời gian", "Tài khoản", "Hành động", "Đối tượng", "Mã ĐT", "Chi tiết"];
        var rows = _hienTai.Select(x => (IReadOnlyList<object?>)[x.MaNK, x.ThoiGianHienThi, x.TenDangNhap, x.HanhDong, x.DoiTuong, x.MaDoiTuong, x.ChiTiet]).ToList();
        XuatBaoCaoExcel.XuatBang(dlg.FileName, "NhatKy", "NHẬT KÝ HỆ THỐNG", $"Ngày xuất: {DateTime.Now:dd/MM/yyyy HH:mm}", cot, rows);
        lblBao.ForeColor = MilitaryTheme.Primary;
        lblBao.Text = $"Đã xuất nhật ký ra {dlg.FileName}";
    }

    private void TaiMau_Click(object? sender, EventArgs e)
    {
        string loai = cboLoaiImport.Text;
        using var dlg = new SaveFileDialog { Filter = "Excel Workbook (*.xlsx)|*.xlsx", FileName = $"MauImport_{loai}.xlsx" };
        if (dlg.ShowDialog(this) != DialogResult.OK) return;
        string[] cot = ImportDanhMucBLL.LayCotMau(loai);
        XuatBaoCaoExcel.XuatBang(dlg.FileName, loai, $"MẪU NHẬP {loai.ToUpperInvariant()}", "Điền dữ liệu từ dòng 5 (giữ nguyên thứ tự cột).", cot, []);
        lblBao.ForeColor = MilitaryTheme.Primary;
        lblBao.Text = $"Đã tạo tệp mẫu tại {dlg.FileName}";
    }

    private async void Import_Click(object? sender, EventArgs e)
    {
        if (_phien == null) return;
        using var dlg = new OpenFileDialog { Filter = "Excel / CSV (*.xlsx;*.csv)|*.xlsx;*.csv", Title = $"Chọn tệp nhập {cboLoaiImport.Text}" };
        if (dlg.ShowDialog(this) != DialogResult.OK) return;
        await ThucHien(async () =>
        {
            var kq = await ImportDanhMucBLL.NhapTuTepAsync(_phien, cboLoaiImport.Text, dlg.FileName);
            await Tai(1);
            if (IsDisposed) return;
            lblBao.ForeColor = kq.Loi.Count > 0 ? MilitaryTheme.Danger : MilitaryTheme.Primary;
            lblBao.Text = kq.Loi.Count == 0
                ? $"Nhập {cboLoaiImport.Text} thành công {kq.ThanhCong} dòng."
                : $"Nhập thành công {kq.ThanhCong} dòng, lỗi {kq.Loi.Count} dòng (ví dụ: {kq.Loi[0]}).";
        });
    }

    private async Task ThucHien(Func<Task> viec)
    {
        if (_ban || _phien == null) return;
        _ban = true;
        UseWaitCursor = true;
        try { await viec(); }
        catch (Exception ex) when (ex is ArgumentException or InvalidOperationException or UnauthorizedAccessException or IOException)
        {
            if (!IsDisposed) { lblBao.ForeColor = MilitaryTheme.Danger; lblBao.Text = ex.Message; }
        }
        finally { _ban = false; if (!IsDisposed) { UseWaitCursor = false; CapNhatNutTrang(); } }
    }

    private void CapNhatNutTrang()
    {
        btnDau.Enabled = btnTruoc.Enabled = _trang > 1;
        btnSau.Enabled = btnCuoi.Enabled = _trang < _cuoi;
    }
}
