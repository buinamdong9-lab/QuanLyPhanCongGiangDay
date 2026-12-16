using QuanLyPhanCongGiangDay.BLL;
using QuanLyPhanCongGiangDay.DTO;

namespace QuanLyPhanCongGiangDay.GUI;

public partial class UcNguoiDung : UserControl
{
    private Phien? _phien;
    private NguoiDung? _banGoc;
    private long _trang = 1, _cuoi = 1;
    private string _tim = "";
    private string? _locVt, _locTt;
    private int _cheDo; // 0 = xem, 1 = them, 2 = sua, 3 = dat lai mat khau
    private bool _ban, _dangNap;

    public UcNguoiDung()
    {
        InitializeComponent();
        ApDungGiaoDien();
        ComboBoxTimKiemHelper.ChuanHoaTatCaComboBox(this);
        CauHinhBang();
        cboCo.SelectedIndex = 1;
        cboLocVaiTro.SelectedIndex = 0;
        cboLocTrangThai.SelectedIndex = 0;
        GanSuKien();
        CapNhatNut();
    }

    internal async Task MoAsync(Phien phien)
    {
        if (_phien != null && _cheDo != 0) return;
        _phien = phien;
        await ThucHien(() => Task.WhenAll(NapGiaoVienAsync(), Tai(_trang)));
    }

    private void CauHinhBang()
    {
        dgv.AutoGenerateColumns = false;
        dgv.CellFormatting += (_, e) =>
        {
            if (e.RowIndex < 0 || e.RowIndex >= dgv.Rows.Count || e.CellStyle == null) return;
            if (dgv.Rows[e.RowIndex].DataBoundItem is not NguoiDung nd) return;
            if (nd.TrangThai == "Bị khóa") e.CellStyle.ForeColor = MilitaryTheme.Danger;
            else if (nd.TinhTrangMatKhau == "Cần đặt lại") e.CellStyle.ForeColor = Color.FromArgb(148, 92, 12);
        };
    }

    private void GanSuKien()
    {
        dgv.SelectionChanged += (_, _) => { if (_cheDo == 0) { Hien(Chon); CapNhatNut(); } };
        btnTim.Click += async (_, _) => { _tim = txtTim.Text.Trim(); DocBoLoc(); await ThucHien(() => Tai(1)); };
        txtTim.KeyDown += (_, e) => { if (e.KeyCode == Keys.Enter) { e.SuppressKeyPress = true; btnTim.PerformClick(); } };
        cboLocVaiTro.SelectedIndexChanged += async (_, _) => { if (!_dangNap && _phien != null) { DocBoLoc(); await ThucHien(() => Tai(1)); } };
        cboLocTrangThai.SelectedIndexChanged += async (_, _) => { if (!_dangNap && _phien != null) { DocBoLoc(); await ThucHien(() => Tai(1)); } };
        btnMoi.Click += async (_, _) => { DatLaiBoLoc(); await ThucHien(async () => { await NapGiaoVienAsync(); await Tai(1); }); };
        btnDau.Click += async (_, _) => await ThucHien(() => Tai(1));
        btnTruoc.Click += async (_, _) => await ThucHien(() => Tai(_trang - 1));
        btnSau.Click += async (_, _) => await ThucHien(() => Tai(_trang + 1));
        btnCuoi.Click += async (_, _) => await ThucHien(() => Tai(_cuoi));
        cboCo.SelectedIndexChanged += async (_, _) => { if (!_dangNap && _phien != null) await ThucHien(() => Tai(1)); };
        chkHien.CheckedChanged += (_, _) => { txtMatKhau.UseSystemPasswordChar = txtXacNhan.UseSystemPasswordChar = !chkHien.Checked; };
        btnThem.Click += (_, _) => VaoCheDo(1, null);
        btnSua.Click += (_, _) => { if (Chon != null) VaoCheDo(2, Chon); };
        btnDatLaiMk.Click += (_, _) => { if (Chon != null) VaoCheDo(3, Chon); };
        btnKhoaMo.Click += KhoaMo_Click;
        btnLuu.Click += Luu_Click;
        btnHuy.Click += (_, _) => { _cheDo = 0; _banGoc = null; lblBao.Text = ""; Hien(Chon); CapNhatNut(); };
    }

    private NguoiDung? Chon => dgv.CurrentRow?.DataBoundItem as NguoiDung;

    private async Task NapGiaoVienAsync()
    {
        var ds = new List<LuaChonGvTaiKhoan> { new("", "(Không gắn giáo viên)") };
        ds.AddRange(await NguoiDungBLL.ChonGiaoVienAsync(_phien!));
        if (IsDisposed) return;
        _dangNap = true;
        try
        {
            ComboBoxTimKiemHelper.GanNguonNhanh(cboGiaoVien, ds, nameof(LuaChonGvTaiKhoan.HienThi), nameof(LuaChonGvTaiKhoan.MaGV), chonIndex: 0);
        }
        finally { _dangNap = false; }
    }

    private async Task Tai(long trang)
    {
        int co = int.Parse(cboCo.Text);
        var kq = await NguoiDungBLL.LayTrangAsync(_phien!, _tim, _locVt, _locTt, trang, co);
        if (IsDisposed) return;
        _trang = kq.Trang;
        _cuoi = kq.Tong == 0 ? 1 : (kq.Tong - 1) / co + 1;
        dgv.DataSource = kq.DanhSach;
        lblTrang.Text = $"Trang {_trang}/{_cuoi} · {kq.Tong} tài khoản";
        if (kq.Tong == 0) { lblBao.ForeColor = MilitaryTheme.Secondary; lblBao.Text = "Không có tài khoản phù hợp."; }
        else lblBao.Text = "";
        Hien(Chon);
    }

    private void DocBoLoc()
    {
        _locVt = cboLocVaiTro.SelectedIndex <= 0 ? null : cboLocVaiTro.Text;
        _locTt = cboLocTrangThai.SelectedIndex <= 0 ? null : cboLocTrangThai.Text;
    }

    private void DatLaiBoLoc()
    {
        _dangNap = true;
        try { txtTim.Clear(); _tim = ""; cboLocVaiTro.SelectedIndex = 0; cboLocTrangThai.SelectedIndex = 0; DocBoLoc(); }
        finally { _dangNap = false; }
    }

    private void Hien(NguoiDung? nd)
    {
        txtMa.Text = nd?.MaND ?? "";
        txtTenDangNhap.Text = nd?.TenDangNhap ?? "";
        cboVaiTro.SelectedItem = nd?.VaiTro ?? "Giảng viên";
        cboTrangThai.SelectedItem = nd?.TrangThai ?? "Hoạt động";
        cboGiaoVien.SelectedValue = nd?.MaGV ?? "";
        txtMatKhau.Clear();
        txtXacNhan.Clear();
    }

    private void VaoCheDo(int cheDo, NguoiDung? nd)
    {
        _cheDo = cheDo;
        _banGoc = nd;
        Hien(nd);
        if (cheDo == 1)
        {
            cboVaiTro.SelectedItem = "Giảng viên";
            cboTrangThai.SelectedItem = "Hoạt động";
            cboGiaoVien.SelectedValue = "";
            lblMatKhau.Text = "Mật khẩu ban đầu:";
            lblBao.ForeColor = MilitaryTheme.Primary;
            lblBao.Text = "Nhập thông tin tài khoản mới.";
        }
        else if (cheDo == 2)
        {
            lblMatKhau.Text = "Mật khẩu:";
            lblBao.ForeColor = MilitaryTheme.Primary;
            lblBao.Text = $"Đang sửa vai trò / giáo viên liên kết cho {nd!.TenDangNhap}.";
        }
        else
        {
            lblMatKhau.Text = "Mật khẩu mới:";
            lblBao.ForeColor = MilitaryTheme.Primary;
            lblBao.Text = $"Đặt lại mật khẩu mới cho {nd!.TenDangNhap}.";
        }
        CapNhatNut();
        (cheDo == 1 ? (Control)txtMa : cheDo == 2 ? cboVaiTro : txtMatKhau).Focus();
    }

    private void CapNhatNut()
    {
        bool sua = _cheDo != 0;
        txtMa.ReadOnly = txtTenDangNhap.ReadOnly = _cheDo != 1;
        txtMa.BackColor = txtTenDangNhap.BackColor = _cheDo == 1 ? Color.White : MilitaryTheme.SurfaceAlt;
        cboVaiTro.Enabled = cboGiaoVien.Enabled = _cheDo is 1 or 2;
        cboTrangThai.Enabled = _cheDo == 1;
        txtMatKhau.Enabled = txtXacNhan.Enabled = chkHien.Enabled = _cheDo is 1 or 3;
        txtMatKhau.BackColor = txtXacNhan.BackColor = _cheDo is 1 or 3 ? Color.White : MilitaryTheme.SurfaceAlt;

        dgv.Enabled = pnlTim.Enabled = pnlTrang.Enabled = !sua;
        btnThem.Enabled = !sua;
        btnSua.Enabled = btnDatLaiMk.Enabled = btnKhoaMo.Enabled = !sua && Chon != null;
        bool dangKhoa = Chon?.TrangThai == "Bị khóa";
        btnKhoaMo.Text = dangKhoa ? "Mở khóa" : "Khóa TK";
        MilitaryTheme.DatMauNut(btnKhoaMo, dangKhoa ? MilitaryTheme.Olive : MilitaryTheme.Danger, Color.White);
        btnLuu.Enabled = btnHuy.Enabled = sua;
        btnDau.Enabled = btnTruoc.Enabled = _trang > 1;
        btnSau.Enabled = btnCuoi.Enabled = _trang < _cuoi;
    }

    private async void KhoaMo_Click(object? sender, EventArgs e)
    {
        var nd = Chon;
        if (nd == null) return;
        string dich = nd.TrangThai == "Bị khóa" ? "Hoạt động" : "Bị khóa";
        string hoi = dich == "Bị khóa" ? $"Khóa tài khoản {nd.TenDangNhap} ({nd.MaND})?" : $"Mở khóa tài khoản {nd.TenDangNhap} ({nd.MaND})?";
        if (MessageBox.Show(this, hoi, "Xác nhận đổi trạng thái", MessageBoxButtons.YesNo,
            MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) != DialogResult.Yes) return;
        await ThucHien(async () =>
        {
            await NguoiDungBLL.DoiTrangThaiAsync(_phien!, nd, dich);
            await Tai(_trang);
            bool timThay = UxDesktopHelper.ChonDongTheoMa(dgv, nd.MaND);
            UxDesktopHelper.BaoKetQuaThaoTac(this, lblBao, "Đổi trạng thái tài khoản thành công",
                $"Đã chuyển tài khoản {nd.TenDangNhap} sang trạng thái {dich}.",
                hienHopThoai: true, timThaySauTai: timThay,
                ghiChuNgoaiBoLoc: $"Tài khoản đã chuyển sang \"{dich}\" nên không còn khớp bộ lọc trạng thái hiện tại.");
        });
    }

    private async void Luu_Click(object? sender, EventArgs e)
    {
        await ThucHien(async () =>
        {
            string? maGv = cboGiaoVien.SelectedValue is string s && !string.IsNullOrEmpty(s) ? s : null;
            int cheDo = _cheDo;
            string maNd = cheDo == 1 ? txtMa.Text.Trim() : _banGoc!.MaND;
            string ten = cheDo == 1 ? txtTenDangNhap.Text.Trim() : _banGoc!.TenDangNhap;
            if (cheDo == 1)
                await NguoiDungBLL.ThemAsync(_phien!, txtMa.Text, txtTenDangNhap.Text, cboVaiTro.Text, cboTrangThai.Text, maGv, txtMatKhau.Text, txtXacNhan.Text);
            else if (cheDo == 2)
                await NguoiDungBLL.SuaAsync(_phien!, _banGoc!, cboVaiTro.Text, maGv);
            else
                await NguoiDungBLL.DatLaiMatKhauAsync(_phien!, _banGoc!.MaND, txtMatKhau.Text, txtXacNhan.Text);
            _cheDo = 0;
            _banGoc = null;
            await Tai(_trang);
            bool timThay = UxDesktopHelper.ChonDongTheoMa(dgv, maNd);
            string tieuDe = cheDo == 1 ? "Tạo tài khoản thành công" : cheDo == 2 ? "Cập nhật tài khoản thành công" : "Đặt lại mật khẩu thành công";
            string tb = cheDo == 3 ? $"Đã đặt lại mật khẩu cho tài khoản {ten}." : $"Đã lưu tài khoản {ten} ({cboVaiTro.Text}).";
            UxDesktopHelper.BaoKetQuaThaoTac(this, lblBao, tieuDe, tb, hienHopThoai: true, timThaySauTai: timThay,
                ghiChuNgoaiBoLoc: "Tài khoản vừa lưu không còn khớp bộ lọc vai trò/trạng thái hiện tại.");
        });
    }

    private async Task ThucHien(Func<Task> viec)
    {
        if (_ban || _phien == null) return;
        _ban = true;
        UseWaitCursor = true;
        try { await viec(); }
        catch (Exception ex) when (ex is ArgumentException or InvalidOperationException or UnauthorizedAccessException)
        {
            if (!IsDisposed) { lblBao.ForeColor = MilitaryTheme.Danger; lblBao.Text = ex.Message; }
        }
        catch (Exception)
        {
            if (!IsDisposed) { lblBao.ForeColor = MilitaryTheme.Danger; lblBao.Text = "Không thể kết nối hoặc thao tác tài khoản trên SQL Server."; }
        }
        finally
        {
            _ban = false;
            if (!IsDisposed) { UseWaitCursor = false; CapNhatNut(); }
        }
    }

    private void ApDungGiaoDien()
    {
        MilitaryTheme.GanTrangThaiNut(btnTim, MilitaryTheme.Secondary, Color.White);
        MilitaryTheme.GanTrangThaiNut(btnMoi, Color.White, MilitaryTheme.Primary);
        MilitaryTheme.GanTrangThaiNut(btnThem, MilitaryTheme.Secondary, Color.White);
        MilitaryTheme.GanTrangThaiNut(btnSua, Color.White, MilitaryTheme.Primary);
        MilitaryTheme.GanTrangThaiNut(btnDatLaiMk, Color.White, MilitaryTheme.Primary);
        MilitaryTheme.GanTrangThaiNut(btnKhoaMo, MilitaryTheme.Danger, Color.White);
        MilitaryTheme.GanTrangThaiNut(btnLuu, MilitaryTheme.Olive, Color.White);
        MilitaryTheme.GanTrangThaiNut(btnHuy, Color.White, MilitaryTheme.Primary);
        MilitaryTheme.ChuanHoaBang(dgv);
        MilitaryTheme.GanTrangThaiNut(btnDau, Color.White, MilitaryTheme.Primary);
        MilitaryTheme.GanTrangThaiNut(btnTruoc, Color.White, MilitaryTheme.Primary);
        MilitaryTheme.GanTrangThaiNut(btnSau, Color.White, MilitaryTheme.Primary);
        MilitaryTheme.GanTrangThaiNut(btnCuoi, Color.White, MilitaryTheme.Primary);
    }
}
