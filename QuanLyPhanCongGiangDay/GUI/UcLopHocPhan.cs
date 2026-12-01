using QuanLyPhanCongGiangDay.BLL;
using QuanLyPhanCongGiangDay.DTO;

namespace QuanLyPhanCongGiangDay.GUI;

public partial class UcLopHocPhan : UserControl
{
    private sealed record MucLopGhep(LopChuyenNganh Lop)
    {
        public override string ToString() => $"{Lop.MaLCN} · {Lop.TenLCN} ({Lop.SiSo})";
    }

    private Phien? _phien;
    private ChiTietLopHocPhan? _banGoc;
    private List<LopChuyenNganh> _tatCaLcn = [];
    private long _trang = 1, _cuoi = 1, _chonSeq;
    private string _loc = "";
    private string? _locHk, _locMh, _locTrangThai, _maDangHien;
    private bool _sua, _ban;

    public UcLopHocPhan()
    {
        InitializeComponent();
        dgv.AutoGenerateColumns = false;
        cboLocTrangThai.SelectedIndex = 0;
        cboTrangThai.SelectedIndex = 0;
        cboCo.SelectedIndex = 1;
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
        var duLieu = await LopHocPhanBLL.ChonDuLieu(_phien!);
        if (IsDisposed) return;
        _tatCaLcn = duLieu.LopChuyenNganh;

        cboMonHoc.DataSource = duLieu.MonHoc;
        var locMh = new List<LuaChonMonHoc> { new("", "Tất cả môn học") };
        locMh.AddRange(duLieu.MonHoc);
        cboLocMonHoc.DataSource = locMh;
        cboLocMonHoc.SelectedValue = _locMh ?? "";
        if (cboLocMonHoc.SelectedIndex < 0) { cboLocMonHoc.SelectedIndex = 0; _locMh = null; }

        cboHocKy.DataSource = duLieu.HocKy;
        var locHk = new List<LuaChonHocKy> { new("", "Tất cả học kỳ") };
        locHk.AddRange(duLieu.HocKy);
        cboLocHocKy.DataSource = locHk;
        cboLocHocKy.SelectedValue = _locHk ?? "";
        if (cboLocHocKy.SelectedIndex < 0) { cboLocHocKy.SelectedIndex = 0; _locHk = null; }

        await Tai(_trang);
    }

    private async Task Tai(long trang)
    {
        var co = int.Parse(cboCo.Text);
        var kq = await LopHocPhanBLL.LayTrang(_phien!, _loc, _locHk, _locMh, _locTrangThai, trang, co);
        if (IsDisposed) return;
        _trang = kq.Trang;
        _cuoi = kq.Tong == 0 ? 1 : (kq.Tong - 1) / co + 1;
        _maDangHien = null;
        dgv.DataSource = kq.DanhSach;
        lblTrang.Text = $"Trang {_trang}/{_cuoi} · {kq.Tong} lớp HP";
        lblBao.Text = kq.Tong == 0 ? "Không có lớp học phần phù hợp." : "";
        await HienChiTietAsync(Chon);
    }

    private LopHocPhan? Chon => dgv.CurrentRow?.DataBoundItem as LopHocPhan;

    private async Task HienChiTietAsync(LopHocPhan? hp)
    {
        long seq = ++_chonSeq;
        _maDangHien = hp?.MaLHP;
        Hien(hp, null);
        if (hp == null || _phien == null) return;
        try
        {
            var ct = await LopHocPhanBLL.LayTheoMa(_phien, hp.MaLHP);
            if (IsDisposed || _sua || seq != _chonSeq) return;
            if (ct != null) Hien(ct.Lop, ct.DaGhep);
        }
        catch (Exception ex) when (ex is ArgumentException or InvalidOperationException or UnauthorizedAccessException)
        {
            if (!IsDisposed && !_sua) lblBao.Text = "Không tải được chi tiết lớp ghép.";
        }
    }

    private void Hien(LopHocPhan? hp, List<LopChuyenNganh>? daGhep)
    {
        txtMa.Text = hp?.MaLHP;
        txtTen.Text = hp?.TenLop;
        nudSiSo.Value = hp == null ? 50 : Math.Clamp(hp.SiSoToiDa, 1, int.MaxValue);
        cboTrangThai.SelectedItem = hp?.TrangThai ?? "Đang mở";
        if (cboMonHoc.Items.Count > 0) cboMonHoc.SelectedValue = hp?.MaMH ?? _locMh ?? ((LuaChonMonHoc)cboMonHoc.Items[0]!).MaMH;
        if (cboHocKy.Items.Count > 0) cboHocKy.SelectedValue = hp?.MaHK ?? _locHk ?? ((LuaChonHocKy)cboHocKy.Items[0]!).MaHK;
        NapDanhSachGhep(daGhep ?? []);
    }

    private void NapDanhSachGhep(List<LopChuyenNganh> daGhep)
    {
        var maDaGhep = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        lstDaGhep.Items.Clear();
        foreach (var item in daGhep)
        {
            maDaGhep.Add(item.MaLCN);
            lstDaGhep.Items.Add(new MucLopGhep(item));
        }
        lstCoTheGhep.Items.Clear();
        foreach (var item in _tatCaLcn)
            if (!maDaGhep.Contains(item.MaLCN)) lstCoTheGhep.Items.Add(new MucLopGhep(item));
        CapNhatTongSiSo();
    }

    private List<LopChuyenNganh> LayLopDaGhep()
    {
        var ds = new List<LopChuyenNganh>(lstDaGhep.Items.Count);
        foreach (MucLopGhep muc in lstDaGhep.Items) ds.Add(muc.Lop);
        return ds;
    }

    private void CapNhatTongSiSo()
    {
        long tong = 0;
        foreach (MucLopGhep muc in lstDaGhep.Items) tong += muc.Lop.SiSo;
        int toiDa = (int)nudSiSo.Value;
        lblTongSiSo.Text = tong > toiDa
            ? $"Ghép lớp chuyên ngành · Sĩ số: {tong} / {toiDa} (vượt tối đa)"
            : $"Ghép lớp chuyên ngành · Sĩ số: {tong} / {toiDa}";
        lblTongSiSo.ForeColor = tong > toiDa ? MilitaryTheme.Danger : MilitaryTheme.Primary;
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

    private void BienTap(ChiTietLopHocPhan? ct)
    {
        _banGoc = ct;
        _sua = true;
        Hien(ct?.Lop, ct?.DaGhep);
        lblBao.Text = ct == null ? "Nhập thông tin lớp học phần mới và chọn lớp ghép." : $"Đang sửa {ct.Lop.MaLHP}.";
        CapNhatNut();
        (ct == null ? txtMa : txtTen).Focus();
    }

    private async Task ThucHien(Func<Task> viec)
    {
        if (_ban || _phien == null) return;
        _ban = true;
        Enabled = false;
        try { await viec(); }
        catch (Exception ex) when (ex is ArgumentException or InvalidOperationException or UnauthorizedAccessException)
        {
            if (!IsDisposed) lblBao.Text = ex.Message;
        }
        finally
        {
            _ban = false;
            if (!IsDisposed) { Enabled = true; CapNhatNut(); }
        }
    }

    private async void ChonLopHocPhan(object? sender, EventArgs e)
    {
        if (_sua || _ban) return;
        CapNhatNut();
        var chon = Chon;
        if (chon?.MaLHP == _maDangHien) return;
        await HienChiTietAsync(chon);
    }

    private void Them_Click(object? sender, EventArgs e) => BienTap(null);

    private async void Sua_Click(object? sender, EventArgs e)
    {
        var chon = Chon;
        if (chon == null) return;
        await ThucHien(async () =>
        {
            var ct = await LopHocPhanBLL.LayTheoMa(_phien!, chon.MaLHP)
                ?? throw new InvalidOperationException("Lớp học phần đã bị xóa. Hãy làm mới danh sách.");
            if (!IsDisposed) BienTap(ct);
        });
    }

    private async void Huy_Click(object? sender, EventArgs e)
    {
        _sua = false;
        _banGoc = null;
        _maDangHien = null;
        lblBao.Text = "";
        CapNhatNut();
        await HienChiTietAsync(Chon);
    }

    private static void ChuyenMuc(ListBox nguon, ListBox dich)
    {
        var chon = new List<MucLopGhep>(nguon.SelectedItems.Count);
        foreach (MucLopGhep muc in nguon.SelectedItems) chon.Add(muc);
        foreach (var muc in chon)
        {
            nguon.Items.Remove(muc);
            dich.Items.Add(muc);
        }
    }

    private void GhepThem_Click(object? sender, EventArgs e)
    {
        if (!_sua || lstCoTheGhep.SelectedItems.Count == 0) return;
        ChuyenMuc(lstCoTheGhep, lstDaGhep);
        CapNhatTongSiSo();
    }

    private void GhepBo_Click(object? sender, EventArgs e)
    {
        if (!_sua || lstDaGhep.SelectedItems.Count == 0) return;
        ChuyenMuc(lstDaGhep, lstCoTheGhep);
        CapNhatTongSiSo();
    }

    private void SiSoToiDa_Changed(object? sender, EventArgs e) => CapNhatTongSiSo();

    private async void Luu_Click(object? sender, EventArgs e)
    {
        var daGhep = LayLopDaGhep();
        var lop = new LopHocPhan(txtMa.Text.Trim(), txtTen.Text.Trim(), (int)nudSiSo.Value,
            cboTrangThai.Text, cboMonHoc.SelectedValue as string ?? "", cboMonHoc.Text,
            cboHocKy.SelectedValue as string ?? "", cboHocKy.Text, 0, daGhep.Count);
        await ThucHien(async () =>
        {
            await LopHocPhanBLL.Luu(_phien!, _banGoc, lop, daGhep);
            _sua = false;
            _banGoc = null;
            await Tai(_trang);
            if (!IsDisposed) lblBao.Text = $"Đã lưu lớp học phần {lop.MaLHP}.";
        });
    }

    private async void Xoa_Click(object? sender, EventArgs e)
    {
        var lop = Chon;
        if (lop == null || MessageBox.Show(this, $"Xóa lớp học phần {lop.TenLop} ({lop.MaLHP})?",
            "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) != DialogResult.Yes) return;
        await ThucHien(async () =>
        {
            var ct = await LopHocPhanBLL.LayTheoMa(_phien!, lop.MaLHP)
                ?? throw new InvalidOperationException("Lớp học phần đã bị xóa. Hãy làm mới danh sách.");
            await LopHocPhanBLL.Xoa(_phien!, ct);
            await Tai(_trang);
            if (!IsDisposed) lblBao.Text = $"Đã xóa lớp học phần {lop.MaLHP}.";
        });
    }

    private static string? TuyChon(string s) => string.IsNullOrWhiteSpace(s) ? null : s.Trim();

    private async void Tim_Click(object? sender, EventArgs e)
    {
        _loc = txtTim.Text.Trim();
        _locHk = TuyChon(cboLocHocKy.SelectedValue as string ?? "");
        _locMh = TuyChon(cboLocMonHoc.SelectedValue as string ?? "");
        _locTrangThai = cboLocTrangThai.SelectedIndex > 0 ? cboLocTrangThai.Text : null;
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
