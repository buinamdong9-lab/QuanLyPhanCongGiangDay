using QuanLyPhanCongGiangDay.BLL;
using QuanLyPhanCongGiangDay.DTO;

namespace QuanLyPhanCongGiangDay.GUI;

public partial class UcGiaoVien : UserControl
{
    private Phien? _phien;
    private GiaoVien? _banGoc;
    private long _trang = 1, _cuoi = 1;
    private string _loc = "";
    private string? _locBoMon, _locVaiTro, _locTrangThai;
    private bool _sua, _ban, _dangNapLoc;

    public UcGiaoVien()
    {
        InitializeComponent();
        dgv.AutoGenerateColumns = false;
        ComboBoxTimKiemHelper.ChuanHoaTatCaComboBox(this);
        _dangNapLoc = true;
        cboLocVaiTro.SelectedIndex = 0;
        cboLocTrangThai.SelectedIndex = 0;
        cboCo.SelectedIndex = 1;
        _dangNapLoc = false;
        CapNhatNut();
    }

    internal async Task MoAsync(Phien phien)
    {
        if (_phien != null && _sua) return;
        _phien = phien;
        await ThucHien(TaiLai);
    }

    private async Task TaiLai()
    {
        var co = int.Parse(cboCo.Text);
        var tBm = GiaoVienBLL.ChonBoMon(_phien!);
        var tTrang = GiaoVienBLL.LayTrang(_phien!, _loc, _locBoMon, _locTrangThai, _trang, co, _locVaiTro);
        await Task.WhenAll(tBm, tTrang);
        if (IsDisposed) return;

        var boMon = tBm.Result;
        _dangNapLoc = true;
        try
        {
            ComboBoxTimKiemHelper.GanNguonNhanh(cboBoMon, boMon);
            var loc = new List<LuaChonBoMon>(boMon.Count + 1) { new("", "Tất cả bộ môn") };
            loc.AddRange(boMon);
            ComboBoxTimKiemHelper.GanNguonNhanh(cboLocBoMon, loc);
            cboLocBoMon.SelectedValue = _locBoMon ?? "";
            if (cboLocBoMon.SelectedIndex < 0) { cboLocBoMon.SelectedIndex = 0; _locBoMon = null; }
        }
        finally { _dangNapLoc = false; }
        ApDungTrang(tTrang.Result, co);
    }

    private async Task Tai(long trang)
    {
        var co = int.Parse(cboCo.Text);
        var kq = await GiaoVienBLL.LayTrang(_phien!, _loc, _locBoMon, _locTrangThai, trang, co, _locVaiTro);
        if (IsDisposed) return;
        ApDungTrang(kq, co);
    }

    private void ApDungTrang(TrangGiaoVien kq, int co)
    {
        _trang = kq.Trang;
        _cuoi = kq.Tong == 0 ? 1 : (kq.Tong - 1) / co + 1;
        dgv.DataSource = kq.DanhSach;
        lblTrang.Text = $"Trang {_trang}/{_cuoi} · {kq.Tong} giáo viên";
        lblBao.Text = kq.Tong == 0 ? "Không có giáo viên phù hợp." : "";
        Hien(Chon);
    }

    private GiaoVien? Chon => dgv.CurrentRow?.DataBoundItem as GiaoVien;

    private void Hien(GiaoVien? k)
    {
        txtMa.Text = k?.MaGV;
        txtTen.Text = k?.HoTen;
        txtNgaySinh.Text = k?.NgaySinh.ToString("dd/MM/yyyy");
        cboGioiTinh.SelectedItem = k?.GioiTinh ?? "";
        txtHocVi.Text = k?.HocVi;
        txtEmail.Text = k?.Email;
        txtSDT.Text = k?.SDT;
        cboTrangThai.SelectedItem = k?.TrangThai ?? "Đang giảng dạy";
        nudDinhMuc.Value = k?.DinhMucTiet ?? 0;
        cboBoMon.SelectedValue = k?.MaBM ?? _locBoMon ?? "";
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

    private void BienTap(GiaoVien? k)
    {
        _banGoc = k;
        _sua = true;
        Hien(k);
        lblBao.Text = k == null ? "Nhập thông tin giáo viên mới." : $"Đang sửa {k.MaGV}.";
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

    private void ChonGiaoVien(object? sender, EventArgs e)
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
        if (!DateTime.TryParseExact(txtNgaySinh.Text.Trim(), "dd/MM/yyyy",
            System.Globalization.CultureInfo.InvariantCulture, System.Globalization.DateTimeStyles.None, out var ngaySinh))
        {
            lblBao.Text = "Nhập ngày sinh theo định dạng dd/MM/yyyy.";
            txtNgaySinh.Focus();
            return;
        }
        var giaoVien = new GiaoVien(txtMa.Text.Trim(), txtTen.Text.Trim(), ngaySinh,
            UxDesktopHelper.ChuoiTuyChon(cboGioiTinh.Text), UxDesktopHelper.ChuoiTuyChon(txtHocVi.Text), txtEmail.Text.Trim(), UxDesktopHelper.ChuoiTuyChon(txtSDT.Text),
            cboTrangThai.Text, (int)nudDinhMuc.Value, cboBoMon.SelectedValue as string ?? "", cboBoMon.Text);
        bool laThem = _banGoc == null;
        await ThucHien(async () =>
        {
            await GiaoVienBLL.Luu(_phien!, _banGoc, giaoVien);
            _sua = false;
            _banGoc = null;
            await Tai(_trang);
            bool timThay = UxDesktopHelper.ChonDongTheoMa(dgv, giaoVien.MaGV);
            UxDesktopHelper.BaoKetQuaThaoTac(this, lblBao,
                laThem ? "Thêm giáo viên thành công" : "Cập nhật giáo viên thành công",
                $"Đã lưu giáo viên {giaoVien.MaGV} — {giaoVien.HoTen} ({giaoVien.TrangThai}).",
                hienHopThoai: true, timThaySauTai: timThay,
                ghiChuNgoaiBoLoc: "Giáo viên vừa lưu không còn khớp bộ lọc hiện tại (bộ môn / trạng thái / vai trò).");
        });
    }

    private async void Xoa_Click(object? sender, EventArgs e)
    {
        var giaoVien = Chon;
        if (giaoVien == null || MessageBox.Show(this, $"Xóa giáo viên {giaoVien.HoTen} ({giaoVien.MaGV})?",
            "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) != DialogResult.Yes) return;
        await ThucHien(async () =>
        {
            await GiaoVienBLL.Xoa(_phien!, giaoVien);
            await Tai(_trang);
            UxDesktopHelper.BaoKetQuaThaoTac(this, lblBao, "Xóa giáo viên thành công",
                $"Đã xóa giáo viên {giaoVien.MaGV} — {giaoVien.HoTen}.");
        });
    }

    private async void LocNhanh_Changed(object? sender, EventArgs e)
    {
        if (_dangNapLoc || _phien == null || _sua) return;
        if (sender is ComboBox cbo && ComboBoxTimKiemHelper.DangLoc(cbo)) return;
        _loc = txtTim.Text.Trim();
        _locVaiTro = cboLocVaiTro.SelectedIndex > 0 ? cboLocVaiTro.Text : null;
        _locTrangThai = cboLocTrangThai.SelectedIndex > 0 ? cboLocTrangThai.Text : null;
        _locBoMon = UxDesktopHelper.ChuoiTuyChon(cboLocBoMon.SelectedValue as string ?? "");
        await ThucHien(() => Tai(1));
    }

    private async void Tim_Click(object? sender, EventArgs e)
    {
        _loc = txtTim.Text.Trim();
        _locVaiTro = cboLocVaiTro.SelectedIndex > 0 ? cboLocVaiTro.Text : null;
        _locTrangThai = cboLocTrangThai.SelectedIndex > 0 ? cboLocTrangThai.Text : null;
        _locBoMon = UxDesktopHelper.ChuoiTuyChon(cboLocBoMon.SelectedValue as string ?? "");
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
