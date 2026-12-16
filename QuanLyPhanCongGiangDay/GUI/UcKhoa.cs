using QuanLyPhanCongGiangDay.BLL;
using QuanLyPhanCongGiangDay.DTO;

namespace QuanLyPhanCongGiangDay.GUI;

public partial class UcKhoa : UserControl
{
    private Phien? _phien;
    private Khoa? _banGoc;
    private long _trang = 1, _cuoi = 1;
    private string _loc = "";
    private bool _sua, _ban;

    public UcKhoa()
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
        var kq = await KhoaBLL.LayTrang(_phien!, _loc, trang, co);
        if (IsDisposed) return;
        _trang = kq.Trang;
        _cuoi = kq.Tong == 0 ? 1 : (kq.Tong - 1) / co + 1;
        dgv.DataSource = kq.DanhSach;
        lblTrang.Text = $"Trang {_trang}/{_cuoi} · {kq.Tong} khoa";
        lblBao.Text = kq.Tong == 0 ? "Không có khoa phù hợp." : "";
        Hien(Chon);
    }

    private Khoa? Chon => dgv.CurrentRow?.DataBoundItem as Khoa;

    private void Hien(Khoa? k)
    {
        txtMa.Text = k?.MaKhoa;
        txtTen.Text = k?.TenKhoa;
        txtDienThoai.Text = k?.DienThoai;
        txtEmail.Text = k?.Email;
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

    private void BienTap(Khoa? k)
    {
        _banGoc = k;
        _sua = true;
        Hien(k);
        lblBao.Text = k == null ? "Nhập thông tin khoa mới." : $"Đang sửa {k.MaKhoa}.";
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

    private void ChonKhoa(object? sender, EventArgs e)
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


    private async void Luu_Click(object? sender, EventArgs e)
    {
        var khoa = new Khoa(txtMa.Text.Trim(), txtTen.Text.Trim(), UxDesktopHelper.ChuoiTuyChon(txtDienThoai.Text), UxDesktopHelper.ChuoiTuyChon(txtEmail.Text));
        bool laThem = _banGoc == null;
        await ThucHien(async () =>
        {
            await KhoaBLL.Luu(_phien!, _banGoc, khoa);
            _sua = false;
            _banGoc = null;
            await Tai(_trang);
            bool timThay = UxDesktopHelper.ChonDongTheoMa(dgv, khoa.MaKhoa);
            UxDesktopHelper.BaoKetQuaThaoTac(this, lblBao,
                laThem ? "Thêm khoa thành công" : "Cập nhật khoa thành công",
                $"Đã lưu khoa {khoa.MaKhoa} — {khoa.TenKhoa}.",
                hienHopThoai: true, timThaySauTai: timThay,
                ghiChuNgoaiBoLoc: "Khoa vừa lưu không còn khớp từ khóa tìm kiếm hiện tại.");
        });
    }

    private async void Xoa_Click(object? sender, EventArgs e)
    {
        var khoa = Chon;
        if (khoa == null || MessageBox.Show(this, $"Xóa khoa {khoa.TenKhoa} ({khoa.MaKhoa})?",
            "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) != DialogResult.Yes) return;
        await ThucHien(async () =>
        {
            await KhoaBLL.Xoa(_phien!, khoa);
            await Tai(_trang);
            UxDesktopHelper.BaoKetQuaThaoTac(this, lblBao, "Xóa khoa thành công",
                $"Đã xóa khoa {khoa.MaKhoa} — {khoa.TenKhoa}.");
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
