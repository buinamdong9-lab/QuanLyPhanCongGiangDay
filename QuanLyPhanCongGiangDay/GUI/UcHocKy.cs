using QuanLyPhanCongGiangDay.BLL;
using QuanLyPhanCongGiangDay.DTO;

namespace QuanLyPhanCongGiangDay.GUI;

public partial class UcHocKy : UserControl
{
    private Phien? _phien;
    private HocKy? _banGoc;
    private long _trang = 1, _cuoi = 1;
    private string _loc = "";
    private bool _sua, _ban;

    public UcHocKy()
    {
        InitializeComponent();
        dgv.AutoGenerateColumns = false;
        ComboBoxTimKiemHelper.ChuanHoaTatCaComboBox(this);
        cboCo.SelectedIndex = 1;
        CapNhatNut();
    }

    internal async Task MoAsync(Phien phien)
    {
        if (_phien != null && _sua) return;
        _phien = phien;
        await ThucHien(() => Tai(_trang));
    }

    private async Task Tai(long trang)
    {
        var co = int.Parse(cboCo.Text);
        var kq = await HocKyBLL.LayTrang(_phien!, _loc, trang, co);
        if (IsDisposed) return;
        _trang = kq.Trang;
        _cuoi = kq.Tong == 0 ? 1 : (kq.Tong - 1) / co + 1;
        dgv.DataSource = kq.DanhSach;
        lblTrang.Text = $"Trang {_trang}/{_cuoi} · {kq.Tong} học kỳ";
        lblBao.Text = kq.Tong == 0 ? "Không có học kỳ phù hợp." : "";
        Hien(Chon);
    }

    private HocKy? Chon => dgv.CurrentRow?.DataBoundItem as HocKy;

    private void Hien(HocKy? k)
    {
        txtMa.Text = k?.MaHK;
        txtTen.Text = k?.TenHK;
        txtNamHoc.Text = k?.NamHoc;
        txtBatDau.Text = k?.NgayBatDau.ToString("dd/MM/yyyy");
        txtKetThuc.Text = k?.NgayKetThuc.ToString("dd/MM/yyyy");
    }

    private void CapNhatNut()
    {
        pnlNhap.Enabled = _sua;
        txtMa.ReadOnly = _banGoc != null;
        dgv.Enabled = pnlTim.Enabled = pnlTrang.Enabled = !_sua;
        btnSua.Enabled = btnXoa.Enabled = !_sua && Chon != null;
        btnThem.Enabled = !_sua;
        btnLuu.Enabled = btnHuy.Enabled = _sua;
        btnDau.Enabled = btnTruoc.Enabled = _trang > 1;
        btnSau.Enabled = btnCuoi.Enabled = _trang < _cuoi;
    }

    private void BienTap(HocKy? k)
    {
        _banGoc = k;
        _sua = true;
        Hien(k);
        lblBao.Text = k == null ? "Nhập thông tin học kỳ mới." : $"Đang sửa {k.MaHK}.";
        CapNhatNut();
        (k == null ? txtMa : txtTen).Focus();
    }

    private async Task ThucHien(Func<Task> viec)
    {
        if (_ban || _phien == null) return;
        _ban = true;
        UseWaitCursor = true;
        try { await viec(); }
        catch (Exception ex) when (ex is ArgumentException or InvalidOperationException or UnauthorizedAccessException)
        {
            if (!IsDisposed) lblBao.Text = ex.Message;
        }
        finally
        {
            _ban = false;
            if (!IsDisposed) { UseWaitCursor = false; CapNhatNut(); }
        }
    }

    private void ChonHocKy(object? sender, EventArgs e)
    {
        if (!_sua) { Hien(Chon); CapNhatNut(); }
    }

    private void Them_Click(object? sender, EventArgs e) => BienTap(null);
    private void Sua_Click(object? sender, EventArgs e) { if (Chon != null) BienTap(Chon); }

    private void Huy_Click(object? sender, EventArgs e)
    {
        _sua = false;
        _banGoc = null;
        lblBao.Text = "";
        Hien(Chon);
        CapNhatNut();
    }

    private static bool DocNgay(string s, out DateTime ngay) => DateTime.TryParseExact(s.Trim(), "dd/MM/yyyy",
        System.Globalization.CultureInfo.InvariantCulture, System.Globalization.DateTimeStyles.None, out ngay);

    private async void Luu_Click(object? sender, EventArgs e)
    {
        if (!DocNgay(txtBatDau.Text, out var dau) || !DocNgay(txtKetThuc.Text, out var cuoi))
        {
            lblBao.Text = "Nhập ngày bắt đầu và kết thúc theo định dạng dd/MM/yyyy.";
            return;
        }
        var hocKy = new HocKy(txtMa.Text.Trim(), txtTen.Text.Trim(), txtNamHoc.Text.Trim(), dau, cuoi);
        bool laThem = _banGoc == null;
        await ThucHien(async () =>
        {
            await HocKyBLL.Luu(_phien!, _banGoc, hocKy);
            _sua = false;
            _banGoc = null;
            await Tai(_trang);
            bool timThay = UxDesktopHelper.ChonDongTheoMa(dgv, hocKy.MaHK);
            UxDesktopHelper.BaoKetQuaThaoTac(this, lblBao,
                laThem ? "Thêm học kỳ thành công" : "Cập nhật học kỳ thành công",
                $"Đã lưu học kỳ {hocKy.MaHK} — {hocKy.TenHK} ({hocKy.NamHoc}).",
                hienHopThoai: true, timThaySauTai: timThay,
                ghiChuNgoaiBoLoc: "Học kỳ vừa lưu không còn khớp từ khóa tìm kiếm hiện tại.");
        });
    }

    private async void Xoa_Click(object? sender, EventArgs e)
    {
        var hocKy = Chon;
        if (hocKy == null || MessageBox.Show(this, $"Xóa học kỳ {hocKy.TenHK} ({hocKy.MaHK})?",
            "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) != DialogResult.Yes) return;
        await ThucHien(async () =>
        {
            await HocKyBLL.Xoa(_phien!, hocKy);
            await Tai(_trang);
            UxDesktopHelper.BaoKetQuaThaoTac(this, lblBao, "Xóa học kỳ thành công",
                $"Đã xóa học kỳ {hocKy.MaHK} — {hocKy.TenHK}.");
        });
    }

    private async void Tim_Click(object? sender, EventArgs e)
    {
        _loc = txtTim.Text.Trim();
        await ThucHien(() => Tai(1));
    }

    private void Tim_KeyDown(object? sender, KeyEventArgs e)
    {
        if (e.KeyCode != Keys.Enter) return;
        e.SuppressKeyPress = true;
        btnTim.PerformClick();
    }

    private async void Moi_Click(object? sender, EventArgs e) => await ThucHien(() => Tai(_trang));
    private async void CoTrang_Changed(object? sender, EventArgs e) => await ThucHien(() => Tai(1));

    private async void Trang_Click(object? sender, EventArgs e)
    {
        long trang = sender == btnDau ? 1 : sender == btnCuoi ? _cuoi : sender == btnSau ? _trang + 1 : _trang - 1;
        await ThucHien(() => Tai(trang));
    }
}
