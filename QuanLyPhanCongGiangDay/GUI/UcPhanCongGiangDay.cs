using QuanLyPhanCongGiangDay.BLL;
using QuanLyPhanCongGiangDay.DTO;

namespace QuanLyPhanCongGiangDay.GUI;

public partial class UcPhanCongGiangDay : UserControl
{
    private Phien? _phien;
    private PhanCong? _banGoc;
    private List<LuaChonBoMonPc> _tatCaBoMon = [];
    private long _trangLop = 1, _cuoiLop = 1, _trangGv = 1, _cuoiGv = 1, _chonSeq;
    private string _timLop = "", _timGv = "";
    private string? _locHk, _locKhoa, _locBm, _locTrangThai, _maLhpDangHien, _maGvDangChon, _hkGvDangTai, _bmUuTienDangTai;
    private bool _sua, _ban, _dangNapLoc;

    public UcPhanCongGiangDay()
    {
        InitializeComponent();
        dgvLop.AutoGenerateColumns = dgvGiaoVien.AutoGenerateColumns = dgvPhanCong.AutoGenerateColumns = false;
        cboLocTrangThai.SelectedIndex = 0;
        cboVaiTro.SelectedIndex = 0;
        cboCoLop.SelectedIndex = 1;
        cboCoGv.SelectedIndex = 1;
        CapNhatNut();
    }

    internal async Task MoAsync(Phien phien)
    {
        if (_phien != null && _sua) return;
        _phien = phien;
        await ThucHien(TaiLai);
    }

    private LopPhanCong? LopChon => dgvLop.CurrentRow?.DataBoundItem as LopPhanCong;
    private GiaoVienPhanCong? GiaoVienChon => dgvGiaoVien.CurrentRow?.DataBoundItem as GiaoVienPhanCong;
    private PhanCong? PhanCongChon => dgvPhanCong.CurrentRow?.DataBoundItem as PhanCong;
    private static string? TuyChon(string s) => string.IsNullOrWhiteSpace(s) ? null : s.Trim();

    private static void GanLoc<T>(ComboBox cbo, List<T> ds, ref string? giaTri)
    {
        cbo.DataSource = ds;
        cbo.SelectedValue = giaTri ?? "";
        if (cbo.SelectedIndex < 0) { cbo.SelectedIndex = 0; giaTri = null; }
    }

    private static void ChonTheoMa(DataGridView luoi, string? ma)
    {
        if (string.IsNullOrEmpty(ma)) return;
        for (int i = 0; i < luoi.Rows.Count; i++)
            if (Equals(luoi.Rows[i].Cells[0].Value, ma)) { luoi.CurrentCell = luoi.Rows[i].Cells[0]; return; }
    }

    private async Task TaiLai()
    {
        var dl = await PhanCongBLL.ChonDuLieu(_phien!);
        if (IsDisposed) return;
        _dangNapLoc = true;
        try
        {
            _tatCaBoMon = dl.BoMon;
            var hk = new List<LuaChonHocKy> { new("", "Tất cả học kỳ") }; hk.AddRange(dl.HocKy);
            GanLoc(cboLocHocKy, hk, ref _locHk);
            var khoa = new List<LuaChonKhoaPc> { new("", "Tất cả khoa") }; khoa.AddRange(dl.Khoa);
            GanLoc(cboLocKhoa, khoa, ref _locKhoa);
            NapLocBoMon(_locKhoa);
        }
        finally { _dangNapLoc = false; }
        await TaiLop(_trangLop, _maLhpDangHien);
    }

    private void NapLocBoMon(string? maKhoa)
    {
        var ds = new List<LuaChonBoMonPc> { new("", "Tất cả bộ môn", "") };
        foreach (var bm in _tatCaBoMon)
            if (string.IsNullOrEmpty(maKhoa) || bm.MaKhoa == maKhoa) ds.Add(bm);
        GanLoc(cboLocBoMon, ds, ref _locBm);
    }

    private async Task TaiLop(long trang, string? giuMaLhp = null)
    {
        int co = int.Parse(cboCoLop.Text);
        var kq = await PhanCongBLL.LayTrang(_phien!, _timLop, _locHk, _locKhoa, _locBm, _locTrangThai, trang, co);
        if (IsDisposed) return;
        _trangLop = kq.Trang;
        _cuoiLop = kq.Tong == 0 ? 1 : (kq.Tong - 1) / co + 1;
        _maLhpDangHien = null;
        dgvLop.DataSource = kq.DanhSach;
        ChonTheoMa(dgvLop, giuMaLhp);
        lblTrangLop.Text = $"Trang {_trangLop}/{_cuoiLop} · {kq.Tong} lớp";
        lblBao.Text = kq.Tong == 0 ? "Không có lớp học phần phù hợp." : "";
        await HienLopAsync(LopChon, taiLaiGv: true);
    }

    private async Task TaiGiaoVien(long trang, string? giuMaGv = null)
    {
        string? mucTieu = giuMaGv ?? _maGvDangChon;
        var lop = LopChon;
        _hkGvDangTai = _locHk ?? lop?.MaHK;
        _bmUuTienDangTai = lop?.MaBM;
        int co = int.Parse(cboCoGv.Text);
        var kq = await PhanCongBLL.LayGiaoVien(_phien!, _timGv, _locKhoa, _locBm, _hkGvDangTai,
            _bmUuTienDangTai, chkChiDangDay.Checked, trang, co);
        if (IsDisposed) return;
        _trangGv = kq.Trang;
        _cuoiGv = kq.Tong == 0 ? 1 : (kq.Tong - 1) / co + 1;
        dgvGiaoVien.DataSource = kq.DanhSach;
        ChonTheoMa(dgvGiaoVien, mucTieu);
        lblTrangGv.Text = $"Trang {_trangGv}/{_cuoiGv} · {kq.Tong} GV";
        CapNhatGvChonTuLuoi();
    }

    private void CapNhatGvChonTuLuoi()
    {
        if (_sua) return;
        var gv = GiaoVienChon;
        _maGvDangChon = gv?.MaGV;
        txtGiaoVien.Text = gv == null ? "" : $"{gv.MaGV} · {gv.HoTen} ({gv.TrangThai})";
    }

    private async Task HienLopAsync(LopPhanCong? lop, bool taiLaiGv)
    {
        long seq = ++_chonSeq;
        _maLhpDangHien = lop?.MaLHP;
        if (lop == null)
        {
            CapNhatTienDo(null);
            dgvPhanCong.DataSource = new List<PhanCong>();
            if (taiLaiGv) await TaiGiaoVien(1);
            return;
        }
        CapNhatTienDo(lop);
        if (!_sua) nudSoTiet.Value = Math.Clamp(lop.SoTietConLai > 0 ? lop.SoTietConLai : 1, -100, 500);
        try
        {
            var ct = await PhanCongBLL.LayTheoLop(_phien!, lop.MaLHP);
            if (IsDisposed || seq != _chonSeq) return;
            CapNhatTienDo(ct?.Lop ?? lop);
            dgvPhanCong.DataSource = ct?.DanhSach ?? [];
            string? hk = _locHk ?? lop.MaHK;
            if (taiLaiGv || _hkGvDangTai != hk || _bmUuTienDangTai != lop.MaBM)
                await TaiGiaoVien(taiLaiGv ? _trangGv : 1, _maGvDangChon);
        }
        catch (Exception ex) when (ex is ArgumentException or InvalidOperationException or UnauthorizedAccessException)
        {
            if (!IsDisposed) lblBao.Text = "Không tải được chi tiết phân công của lớp.";
        }
    }

    private void CapNhatTienDo(LopPhanCong? lop)
    {
        if (lop == null) { lblTienDo.Text = "Chưa chọn lớp học phần"; lblTienDo.ForeColor = MilitaryTheme.Primary; prgTienDo.Value = 0; return; }
        lblTienDo.Text = $"Lớp {lop.MaLHP} ({lop.TenMH}) · Giảng chính: {lop.TietGiangChinh}/{lop.SoTietYeuCau} · Trợ giảng: {lop.TietTroGiang} · Còn: {lop.SoTietConLai} ({lop.TrangThaiPhanCong})";
        lblTienDo.ForeColor = lop.TietGiangChinh > lop.SoTietYeuCau ? MilitaryTheme.Danger : MilitaryTheme.Primary;
        prgTienDo.Value = lop.SoTietYeuCau <= 0 ? 0 : (int)Math.Clamp(lop.TietGiangChinh * 100L / lop.SoTietYeuCau, 0, 100);
    }

    private void CapNhatNut()
    {
        bool coLop = LopChon != null, coGv = !string.IsNullOrEmpty(_maGvDangChon), coPcDuyet = PhanCongChon?.TrangThai == "Đã duyệt";
        dgvLop.Enabled = pnlTim.Enabled = pnlTrangLop.Enabled = !_sua;
        btnGiao.Enabled = !_sua && coLop && coGv;
        btnGoiY.Enabled = !_sua && coLop;
        btnSua.Enabled = btnHuyPc.Enabled = !_sua && coPcDuyet;
        btnLuu.Enabled = btnHuySua.Enabled = _sua && coGv;
        btnDauLop.Enabled = btnTruocLop.Enabled = _trangLop > 1;
        btnSauLop.Enabled = btnCuoiLop.Enabled = _trangLop < _cuoiLop;
        btnDauGv.Enabled = btnTruocGv.Enabled = _trangGv > 1;
        btnSauGv.Enabled = btnCuoiGv.Enabled = _trangGv < _cuoiGv;
    }

    private async Task ThucHien(Func<Task> viec)
    {
        if (_ban || _phien == null) return;
        _ban = true;
        Enabled = false;
        try { await viec(); }
        catch (Exception ex) when (ex is ArgumentException or InvalidOperationException or UnauthorizedAccessException) { if (!IsDisposed) lblBao.Text = ex.Message; }
        finally { _ban = false; if (!IsDisposed) { Enabled = true; CapNhatNut(); } }
    }

    private async void ChonLop(object? sender, EventArgs e)
    {
        if (_sua || _ban) return;
        var chon = LopChon;
        if (chon?.MaLHP == _maLhpDangHien) { CapNhatNut(); return; }
        await HienLopAsync(chon, taiLaiGv: false);
        CapNhatNut();
    }

    private void ChonGiaoVien(object? sender, EventArgs e)
    {
        if (_ban) return;
        var gv = GiaoVienChon;
        if (gv == null) return;
        _maGvDangChon = gv.MaGV;
        txtGiaoVien.Text = $"{gv.MaGV} · {gv.HoTen} ({gv.TrangThai})";
        CapNhatNut();
    }

    private void ChonPhanCong(object? sender, EventArgs e) { if (!_ban && !_sua) CapNhatNut(); }

    private async void Giao_Click(object? sender, EventArgs e)
    {
        var lop = LopChon;
        if (lop == null || string.IsNullOrEmpty(_maGvDangChon)) return;
        await ThucHien(async () =>
        {
            var kq = await PhanCongBLL.Giao(_phien!, lop.MaLHP, _maGvDangChon, cboVaiTro.Text, (int)nudSoTiet.Value, dtpNgay.Value.Date);
            await TaiLop(_trangLop, lop.MaLHP);
            if (!IsDisposed) lblBao.Text = $"Đã phân công mã #{kq.MaPC} cho {lop.MaLHP}. Còn lại {kq.SoTietConLai} tiết.";
        });
    }

    private async void GoiY_Click(object? sender, EventArgs e)
    {
        var lop = LopChon;
        if (lop == null) return;
        await ThucHien(async () =>
        {
            var ds = await GoiYDaoTaoBLL.LayGoiYGiaoVien(_phien!, lop.MaLHP);
            if (IsDisposed) return;
            if (ds.Count == 0) { lblBao.Text = "Không tìm thấy giáo viên phù hợp chưa được phân công."; return; }
            var top = ds[0];
            _maGvDangChon = top.MaGV; txtGiaoVien.Text = $"{top.MaGV} · {top.HoTen}";
            ChonTheoMa(dgvGiaoVien, top.MaGV);
            lblBao.Text = $"Gợi ý #1: {top.HoTen} ({top.TenBM}) — {top.LyDo}.";
        });
    }

    private void Sua_Click(object? sender, EventArgs e)
    {
        var pc = PhanCongChon;
        if (pc == null || pc.TrangThai != "Đã duyệt") return;
        _banGoc = pc; _sua = true; _maGvDangChon = pc.MaGV;
        txtGiaoVien.Text = $"{pc.MaGV} · {pc.HoTen} ({pc.TrangThaiGV})";
        cboVaiTro.SelectedItem = pc.VaiTro;
        nudSoTiet.Value = Math.Clamp(pc.SoTietPhanCong, -100, 500);
        dtpNgay.Value = pc.NgayPhanCong;
        ChonTheoMa(dgvGiaoVien, pc.MaGV);
        lblBao.Text = $"Đang điều chỉnh phân công #{pc.MaPC} ({pc.HoTen}).";
        CapNhatNut(); nudSoTiet.Focus();
    }

    private async void Luu_Click(object? sender, EventArgs e)
    {
        if (_banGoc == null || string.IsNullOrEmpty(_maGvDangChon)) return;
        var goc = _banGoc;
        await ThucHien(async () =>
        {
            var kq = await PhanCongBLL.CapNhat(_phien!, goc, _maGvDangChon, cboVaiTro.Text, (int)nudSoTiet.Value, dtpNgay.Value.Date);
            _sua = false; _banGoc = null;
            await TaiLop(_trangLop, goc.MaLHP);
            if (!IsDisposed) lblBao.Text = $"Đã cập nhật phân công #{kq.MaPC}. Còn lại {kq.SoTietConLai} tiết.";
        });
    }

    private void HuySua_Click(object? sender, EventArgs e) { _sua = false; _banGoc = null; lblBao.Text = ""; CapNhatGvChonTuLuoi(); CapNhatNut(); }

    private async void HuyPc_Click(object? sender, EventArgs e)
    {
        var pc = PhanCongChon;
        if (pc == null || pc.TrangThai != "Đã duyệt") return;
        if (MessageBox.Show(this, $"Hủy phân công #{pc.MaPC} của {pc.HoTen} ({pc.VaiTro}, {pc.SoTietPhanCong} tiết)?",
            "Xác nhận hủy", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) != DialogResult.Yes) return;
        await ThucHien(async () =>
        {
            var kq = await PhanCongBLL.Huy(_phien!, pc);
            await TaiLop(_trangLop, pc.MaLHP);
            if (!IsDisposed) lblBao.Text = $"Đã hủy phân công #{kq.MaPC}. Còn lại {kq.SoTietConLai} tiết.";
        });
    }

    private void LocKhoa_Changed(object? sender, EventArgs e) { if (!_dangNapLoc) { _locBm = null; NapLocBoMon(TuyChon(cboLocKhoa.SelectedValue as string ?? "")); } }

    private async void Tim_Click(object? sender, EventArgs e)
    {
        _timLop = txtTim.Text.Trim(); _locHk = TuyChon(cboLocHocKy.SelectedValue as string ?? "");
        _locKhoa = TuyChon(cboLocKhoa.SelectedValue as string ?? ""); _locBm = TuyChon(cboLocBoMon.SelectedValue as string ?? "");
        _locTrangThai = cboLocTrangThai.SelectedIndex > 0 ? cboLocTrangThai.Text : null;
        lblBao.Text = ""; await ThucHien(() => TaiLop(1));
    }

    private void Tim_KeyDown(object? sender, KeyEventArgs e) { if (e.KeyCode == Keys.Enter) { e.SuppressKeyPress = true; btnTim.PerformClick(); } }

    private async void TimGv_Click(object? sender, EventArgs e) { _timGv = txtTimGv.Text.Trim(); await ThucHien(() => TaiGiaoVien(1)); }

    private void TimGv_KeyDown(object? sender, KeyEventArgs e) { if (e.KeyCode == Keys.Enter) { e.SuppressKeyPress = true; btnTimGv.PerformClick(); } }

    private async void Moi_Click(object? sender, EventArgs e) { lblBao.Text = ""; await ThucHien(TaiLai); }
    private async void CoTrangLop_Changed(object? sender, EventArgs e) => await ThucHien(() => TaiLop(1, _maLhpDangHien));
    private async void CoTrangGv_Changed(object? sender, EventArgs e) => await ThucHien(() => TaiGiaoVien(1));

    private async void TrangLop_Click(object? sender, EventArgs e) =>
        await ThucHien(() => TaiLop(sender == btnDauLop ? 1 : sender == btnCuoiLop ? _cuoiLop : sender == btnSauLop ? _trangLop + 1 : _trangLop - 1));

    private async void TrangGv_Click(object? sender, EventArgs e) =>
        await ThucHien(() => TaiGiaoVien(sender == btnDauGv ? 1 : sender == btnCuoiGv ? _cuoiGv : sender == btnSauGv ? _trangGv + 1 : _trangGv - 1));
}
