using QuanLyPhanCongGiangDay.BLL;
using QuanLyPhanCongGiangDay.DTO;

namespace QuanLyPhanCongGiangDay.GUI;

public partial class UcBoMon : UserControl
{
    private Phien? _phien;
    private BoMon? _banGoc;
    private long _trang = 1, _cuoi = 1;
    private string _loc = "";
    private string? _locKhoa;
    private bool _sua, _ban;

    public UcBoMon()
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
        bool coThemXoa = BoMonBLL.CoQuyenThemXoa(phien);
        btnThem.Visible = btnXoa.Visible = coThemXoa;
        CapNhatNut();
        await ThucHien(TaiLai);
    }

    private async Task TaiLai()
    {
        var co = int.Parse(cboCo.Text);
        var tKhoa = BoMonBLL.ChonKhoa(_phien!);
        var tTrang = BoMonBLL.LayTrang(_phien!, _loc, _locKhoa, _trang, co);
        await Task.WhenAll(tKhoa, tTrang);
        if (IsDisposed) return;

        var khoa = tKhoa.Result;
        bool laAdmin = _phien!.VaiTro == "Admin";
        ComboBoxTimKiemHelper.GanNguonNhanh(cboKhoa, khoa);
        var loc = laAdmin ? new List<LuaChonKhoa>(khoa.Count + 1) { new("", "Tất cả khoa") } : new List<LuaChonKhoa>(khoa.Count);
        loc.AddRange(khoa);
        ComboBoxTimKiemHelper.GanNguonNhanh(cboLocKhoa, loc);
        if (!laAdmin && khoa.Count > 0) _locKhoa = khoa[0].MaKhoa;
        cboLocKhoa.SelectedValue = _locKhoa ?? "";
        if (cboLocKhoa.SelectedIndex < 0 && loc.Count > 0) { cboLocKhoa.SelectedIndex = 0; _locKhoa = laAdmin ? null : khoa.FirstOrDefault()?.MaKhoa; }
        cboLocKhoa.Enabled = laAdmin;
        cboKhoa.Enabled = laAdmin;
        ApDungTrang(tTrang.Result, co);
    }

    private async Task Tai(long trang)
    {
        var co = int.Parse(cboCo.Text);
        var kq = await BoMonBLL.LayTrang(_phien!, _loc, _locKhoa, trang, co);
        if (IsDisposed) return;
        ApDungTrang(kq, co);
    }

    private void ApDungTrang(TrangBoMon kq, int co)
    {
        _trang = kq.Trang;
        _cuoi = kq.Tong == 0 ? 1 : (kq.Tong - 1) / co + 1;
        dgv.DataSource = kq.DanhSach;
        lblTrang.Text = $"Trang {_trang}/{_cuoi} · {kq.Tong} bộ môn";
        lblBao.Text = kq.Tong == 0 ? "Không có bộ môn phù hợp." : "";
        Hien(Chon);
    }

    private BoMon? Chon => dgv.CurrentRow?.DataBoundItem as BoMon;

    private void Hien(BoMon? k)
    {
        txtMa.Text = k?.MaBM;
        txtTen.Text = k?.TenBM;
        txtDienThoai.Text = k?.DienThoai;
        txtEmail.Text = k?.Email;
        cboKhoa.SelectedValue = k?.MaKhoa ?? _locKhoa ?? "";
    }

    private void CapNhatNut()
    {
        bool coThemXoa = _phien != null && BoMonBLL.CoQuyenThemXoa(_phien);
        pnlNhap.Enabled = _sua;
        txtMa.ReadOnly = _banGoc != null;
        dgv.Enabled = pnlTim.Enabled = pnlTrang.Enabled = !_sua;
        btnSua.Enabled = !_sua && Chon != null;
        btnXoa.Enabled = coThemXoa && !_sua && Chon != null;
        btnThem.Enabled = coThemXoa && !_sua;
        btnLuu.Enabled = btnHuy.Enabled = _sua;
        btnDau.Enabled = btnTruoc.Enabled = _trang > 1;
        btnSau.Enabled = btnCuoi.Enabled = _trang < _cuoi;
    }

    private void BienTap(BoMon? k)
    {
        _banGoc = k;
        _sua = true;
        Hien(k);
        lblBao.Text = k == null ? "Nhập thông tin bộ môn mới." : $"Đang sửa {k.MaBM}.";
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

    private void ChonBoMon(object? sender, EventArgs e)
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
        var boMon = new BoMon(txtMa.Text.Trim(), txtTen.Text.Trim(), UxDesktopHelper.ChuoiTuyChon(txtDienThoai.Text), UxDesktopHelper.ChuoiTuyChon(txtEmail.Text),
            cboKhoa.SelectedValue as string ?? "", cboKhoa.Text);
        bool laThem = _banGoc == null;
        await ThucHien(async () =>
        {
            await BoMonBLL.Luu(_phien!, _banGoc, boMon);
            _sua = false;
            _banGoc = null;
            await Tai(_trang);
            bool timThay = UxDesktopHelper.ChonDongTheoMa(dgv, boMon.MaBM);
            UxDesktopHelper.BaoKetQuaThaoTac(this, lblBao,
                laThem ? "Thêm bộ môn thành công" : "Cập nhật bộ môn thành công",
                $"Đã lưu bộ môn {boMon.MaBM} — {boMon.TenBM}.",
                hienHopThoai: true, timThaySauTai: timThay,
                ghiChuNgoaiBoLoc: "Bộ môn vừa lưu không còn khớp bộ lọc khoa/từ khóa hiện tại.");
        });
    }

    private async void Xoa_Click(object? sender, EventArgs e)
    {
        var boMon = Chon;
        if (boMon == null || MessageBox.Show(this, $"Xóa bộ môn {boMon.TenBM} ({boMon.MaBM})?",
            "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) != DialogResult.Yes) return;
        await ThucHien(async () =>
        {
            await BoMonBLL.Xoa(_phien!, boMon);
            await Tai(_trang);
            UxDesktopHelper.BaoKetQuaThaoTac(this, lblBao, "Xóa bộ môn thành công",
                $"Đã xóa bộ môn {boMon.MaBM} — {boMon.TenBM}.");
        });
    }

    private async void Tim_Click(object? sender, EventArgs e)
    {
        _loc = txtTim.Text.Trim();
        _locKhoa = UxDesktopHelper.ChuoiTuyChon(cboLocKhoa.SelectedValue as string ?? "");
        await ThucHien(() => Tai(1));
    }

    private void Tim_KeyDown(object? sender, KeyEventArgs e)
    {
        if (e.KeyCode != Keys.Enter) return;
        e.SuppressKeyPress = true;
        btnTim.PerformClick();
    }

    private async void Moi_Click(object? sender, EventArgs e) => await ThucHien(TaiLai);
    private async void CoTrang_Changed(object? sender, EventArgs e) => await ThucHien(() => Tai(1));

    private async void Trang_Click(object? sender, EventArgs e)
    {
        long trang = sender == btnDau ? 1 : sender == btnCuoi ? _cuoi : sender == btnSau ? _trang + 1 : _trang - 1;
        await ThucHien(() => Tai(trang));
    }
}
