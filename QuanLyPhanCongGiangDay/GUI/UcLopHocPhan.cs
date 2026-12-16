using QuanLyPhanCongGiangDay.BLL;
using QuanLyPhanCongGiangDay.DTO;

namespace QuanLyPhanCongGiangDay.GUI;

public partial class UcLopHocPhan : UserControl
{
    private sealed record MucLopGhep(LopChuyenNganh Lop)
    {
        public override string ToString() => $"{Lop.MaLCN} · {Lop.TenLCN} · {Lop.KhoaHoc} ({Lop.SiSo})";
    }

    private Phien? _phien;
    private ChiTietLopHocPhan? _banGoc;
    private List<LopChuyenNganh> _tatCaLcn = [];
    private List<LuaChonMonHoc> _tatCaMonHoc = [];
    private long _trang = 1, _cuoi = 1, _chonSeq;
    private string _loc = "";
    private string? _locHk, _locBm, _locMh, _locTrangThai, _maDangHien;
    private bool _sua, _ban, _dangNapLoc;

    public UcLopHocPhan()
    {
        InitializeComponent();
        dgv.AutoGenerateColumns = false;
        ComboBoxTimKiemHelper.ChuanHoaTatCaComboBox(this);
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
        var co = int.Parse(cboCo.Text);
        var tDl = LopHocPhanBLL.ChonDuLieu(_phien!);
        var tTrang = LopHocPhanBLL.LayTrang(_phien!, _loc, _locHk, _locMh, _locTrangThai, _trang, co, _locBm);
        await Task.WhenAll(tDl, tTrang);
        if (IsDisposed) return;

        var duLieu = tDl.Result;
        _tatCaLcn = duLieu.LopChuyenNganh;
        _tatCaMonHoc = duLieu.MonHoc;

        _dangNapLoc = true;
        try
        {
            ComboBoxTimKiemHelper.GanNguonNhanh(cboMonHoc, _tatCaMonHoc);

            var dsBm = duLieu.BoMon ?? [];
            var locBm = new List<LuaChonBoMonLhp>(dsBm.Count + 1) { new("", "Tất cả bộ môn") };
            locBm.AddRange(dsBm);
            ComboBoxTimKiemHelper.GanNguonNhanh(cboLocBoMon, locBm);
            cboLocBoMon.SelectedValue = _locBm ?? "";
            if (cboLocBoMon.SelectedIndex < 0) { cboLocBoMon.SelectedIndex = 0; _locBm = null; }

            NapLocMonHoc(_locBm);

            ComboBoxTimKiemHelper.GanNguonNhanh(cboHocKy, duLieu.HocKy);
            var locHk = new List<LuaChonHocKy>(duLieu.HocKy.Count + 1) { new("", "Tất cả học kỳ") };
            locHk.AddRange(duLieu.HocKy);
            ComboBoxTimKiemHelper.GanNguonNhanh(cboLocHocKy, locHk);
            cboLocHocKy.SelectedValue = _locHk ?? "";
            if (cboLocHocKy.SelectedIndex < 0) { cboLocHocKy.SelectedIndex = 0; _locHk = null; }
        }
        finally { _dangNapLoc = false; }

        await ApDungTrangAsync(tTrang.Result, co);
    }

    private void NapLocMonHoc(string? maBm)
    {
        var locMh = new List<LuaChonMonHoc>(_tatCaMonHoc.Count + 1) { new("", "Tất cả môn học") };
        foreach (var mh in _tatCaMonHoc)
            if (string.IsNullOrEmpty(maBm) || string.Equals(mh.MaBM, maBm, StringComparison.OrdinalIgnoreCase))
                locMh.Add(mh);
        ComboBoxTimKiemHelper.GanNguonNhanh(cboLocMonHoc, locMh);
        cboLocMonHoc.SelectedValue = _locMh ?? "";
        if (cboLocMonHoc.SelectedIndex < 0) { cboLocMonHoc.SelectedIndex = 0; _locMh = null; }
    }

    private async Task Tai(long trang)
    {
        var co = int.Parse(cboCo.Text);
        var kq = await LopHocPhanBLL.LayTrang(_phien!, _loc, _locHk, _locMh, _locTrangThai, trang, co, _locBm);
        if (IsDisposed) return;
        await ApDungTrangAsync(kq, co);
    }

    private async Task ApDungTrangAsync(TrangLopHocPhan kq, int co)
    {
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
        if (hp == null || _phien == null)
        {
            Hien(null, null);
            return;
        }
        try
        {
            var ct = await LopHocPhanBLL.LayTheoMa(_phien, hp.MaLHP);
            if (IsDisposed || _sua || seq != _chonSeq) return;
            Hien(ct?.Lop ?? hp, ct?.DaGhep);
        }
        catch (Exception ex) when (ex is ArgumentException or InvalidOperationException or UnauthorizedAccessException)
        {
            if (!IsDisposed && !_sua)
            {
                Hien(hp, null);
                lblBao.Text = "Không tải được chi tiết lớp ghép.";
            }
        }
    }

    private void Hien(LopHocPhan? hp, List<LopChuyenNganh>? daGhep)
    {
        txtMa.Text = hp?.MaLHP;
        txtTen.Text = hp?.TenLop;
        nudSiSo.Value = hp == null ? 50 : Math.Clamp(hp.SiSoToiDa, 1, int.MaxValue);
        cboTrangThai.SelectedItem = hp?.TrangThai ?? "Đang mở";
        if (cboMonHoc.Items.Count > 0) cboMonHoc.SelectedValue = hp?.MaMH ?? _locMh ?? ((LuaChonMonHoc)cboMonHoc.Items[0]!).MaMH;
        CapNhatPhuTrach(hp);
        if (cboHocKy.Items.Count > 0) cboHocKy.SelectedValue = hp?.MaHK ?? _locHk ?? ((LuaChonHocKy)cboHocKy.Items[0]!).MaHK;
        NapDanhSachGhep(daGhep ?? []);
    }

    private void CapNhatPhuTrach(LopHocPhan? hp = null)
    {
        if (cboMonHoc.SelectedItem is LuaChonMonHoc mh && !string.IsNullOrEmpty(mh.TenBM))
        {
            txtPhuTrach.Text = string.IsNullOrEmpty(mh.TenKhoa) ? $"Bộ môn {mh.TenBM}" : $"Bộ môn {mh.TenBM} · Khoa {mh.TenKhoa}";
            return;
        }
        if (hp != null && !string.IsNullOrEmpty(hp.TenBM))
        {
            txtPhuTrach.Text = string.IsNullOrEmpty(hp.TenKhoa) ? $"Bộ môn {hp.TenBM}" : $"Bộ môn {hp.TenBM} · Khoa {hp.TenKhoa}";
            return;
        }
        txtPhuTrach.Text = "";
    }

    private void MonHoc_Changed(object? sender, EventArgs e)
    {
        if (!_dangNapLoc) CapNhatPhuTrach();
    }

    private void NapDanhSachGhep(List<LopChuyenNganh> daGhep)
    {
        var maDaGhep = new HashSet<string>(daGhep.Count, StringComparer.OrdinalIgnoreCase);
        var mangDaGhep = new object[daGhep.Count];
        for (int i = 0; i < daGhep.Count; i++)
        {
            maDaGhep.Add(daGhep[i].MaLCN);
            mangDaGhep[i] = new MucLopGhep(daGhep[i]);
        }

        var coThe = new List<object>(_tatCaLcn.Count);
        foreach (var item in _tatCaLcn)
            if (!maDaGhep.Contains(item.MaLCN)) coThe.Add(new MucLopGhep(item));

        lstDaGhep.BeginUpdate();
        lstCoTheGhep.BeginUpdate();
        try
        {
            lstDaGhep.Items.Clear();
            if (mangDaGhep.Length > 0) lstDaGhep.Items.AddRange(mangDaGhep);
            lstCoTheGhep.Items.Clear();
            if (coThe.Count > 0) lstCoTheGhep.Items.AddRange(coThe.ToArray());
        }
        finally
        {
            lstCoTheGhep.EndUpdate();
            lstDaGhep.EndUpdate();
        }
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
        var cacKhoa = lstDaGhep.Items.Cast<MucLopGhep>().Concat(lstCoTheGhep.SelectedItems.Cast<MucLopGhep>())
            .Select(muc => muc.Lop.KhoaHoc.Trim()).Distinct(StringComparer.OrdinalIgnoreCase);
        if (cacKhoa.Skip(1).Any())
        {
            lblBao.Text = "Chỉ được ghép các lớp chuyên ngành cùng khóa tuyển sinh.";
            return;
        }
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
        bool laThem = _banGoc == null;
        var lop = new LopHocPhan(txtMa.Text.Trim(), txtTen.Text.Trim(), (int)nudSiSo.Value,
            cboTrangThai.Text, cboMonHoc.SelectedValue as string ?? "", cboMonHoc.Text,
            cboHocKy.SelectedValue as string ?? "", cboHocKy.Text, 0, daGhep.Count);
        await ThucHien(async () =>
        {
            await LopHocPhanBLL.Luu(_phien!, _banGoc, lop, daGhep);
            _sua = false;
            _banGoc = null;
            await Tai(_trang);
            bool timThay = UxDesktopHelper.ChonDongTheoMa(dgv, lop.MaLHP);
            string hanhDong = laThem ? "Thêm lớp học phần thành công" : "Cập nhật lớp học phần thành công";
            UxDesktopHelper.BaoKetQuaThaoTac(this, lblBao, hanhDong,
                $"Đã lưu lớp học phần {lop.MaLHP} ({lop.TrangThai}, {daGhep.Count} lớp ghép).",
                $"{hanhDong}!\n\n• Mã lớp HP: {lop.MaLHP}\n• Tên lớp: {lop.TenLop}\n• Môn học: {cboMonHoc.Text}\n• Phụ trách: {txtPhuTrach.Text}\n• Trạng thái: {lop.TrangThai} · Đã ghép {daGhep.Count} lớp.",
                hienHopThoai: true, timThaySauTai: timThay,
                ghiChuNgoaiBoLoc: "Lớp vừa lưu không còn nằm trong điều kiện lọc/trang hiện tại (bấm Làm mới hoặc bỏ lọc để xem).");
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
            UxDesktopHelper.BaoKetQuaThaoTac(this, lblBao, "Xóa lớp học phần thành công",
                $"Đã xóa lớp học phần {lop.MaLHP} ({lop.TenLop}).");
        });
    }


    private async void LocBoMon_Changed(object? sender, EventArgs e)
    {
        if (_dangNapLoc || _phien == null || ComboBoxTimKiemHelper.DangLoc(cboLocBoMon)) return;
        _dangNapLoc = true;
        try
        {
            _locBm = UxDesktopHelper.ChuoiTuyChon(cboLocBoMon.SelectedValue as string ?? "");
            _locMh = null;
            NapLocMonHoc(_locBm);
        }
        finally { _dangNapLoc = false; }
        _loc = txtTim.Text.Trim();
        _locHk = UxDesktopHelper.ChuoiTuyChon(cboLocHocKy.SelectedValue as string ?? "");
        _locTrangThai = cboLocTrangThai.SelectedIndex > 0 ? cboLocTrangThai.Text : null;
        await ThucHien(() => Tai(1));
    }

    private async void Tim_Click(object? sender, EventArgs e)
    {
        _loc = txtTim.Text.Trim();
        _locHk = UxDesktopHelper.ChuoiTuyChon(cboLocHocKy.SelectedValue as string ?? "");
        _locBm = UxDesktopHelper.ChuoiTuyChon(cboLocBoMon.SelectedValue as string ?? "");
        _locMh = UxDesktopHelper.ChuoiTuyChon(cboLocMonHoc.SelectedValue as string ?? "");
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
