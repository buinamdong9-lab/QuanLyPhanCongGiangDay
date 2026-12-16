using QuanLyPhanCongGiangDay.BLL;
using QuanLyPhanCongGiangDay.DTO;

namespace QuanLyPhanCongGiangDay.GUI;

public partial class UcPhieuPhanCong : UserControl
{
    private Phien? _phien;
    private DuLieuPhieuPhanCong? _duLieu;
    private List<PhieuPhanCong> _dsPhieuHienTai = [];
    private List<ChiTietPhieuPc> _chiTietHienTai = [];
    private bool _ban, _dangNapLoc;
    private string? _locHk, _locKhoa, _locBm, _locTrangThai;

    internal event EventHandler? YeuCauMoLopHocPhan;

    public UcPhieuPhanCong()
    {
        InitializeComponent();
        ApDungGiaoDien();
        dgvPhieu.AutoGenerateColumns = dgvChiTiet.AutoGenerateColumns = false;
        ComboBoxTimKiemHelper.ChuanHoaTatCaComboBox(this);
        dgvPhieu.CellFormatting += FormatPhieu;
        dgvChiTiet.CellFormatting += FormatChiTiet;
        _dangNapLoc = true;
        cboLocTrangThai.SelectedIndex = 0;
        _dangNapLoc = false;
        CapNhatNut();
    }

    private void ApDungGiaoDien()
    {
        MilitaryTheme.GanTrangThaiNut(btnTaiLai, Color.White, MilitaryTheme.Primary);
        MilitaryTheme.GanTrangThaiNut(btnTaoPhieu, MilitaryTheme.Primary, Color.White);
        MilitaryTheme.GanTrangThaiNut(btnSuaPhieu, Color.White, MilitaryTheme.Primary);
        MilitaryTheme.GanTrangThaiNut(btnXoaPhieu, MilitaryTheme.Danger, Color.White);
        MilitaryTheme.GanTrangThaiNut(btnKhoaDuyet, MilitaryTheme.Olive, Color.White);
        MilitaryTheme.GanTrangThaiNut(btnTraLaiBoMon, Color.White, MilitaryTheme.Danger);
        MilitaryTheme.GanTrangThaiNut(btnMoLopHocPhan, MilitaryTheme.Primary, Color.White);
        MilitaryTheme.GanTrangThaiNut(btnXuatExcel, Color.White, MilitaryTheme.Primary);
        MilitaryTheme.GanTrangThaiNut(btnInPhieu, Color.White, MilitaryTheme.Primary);
        MilitaryTheme.ChuanHoaBang(dgvPhieu);
        MilitaryTheme.ChuanHoaBang(dgvChiTiet);
    }

    internal async Task MoAsync(Phien phien)
    {
        _phien = phien;
        bool khoa = PhieuPhanCongBLL.CoQuyenKhoa(phien);
        bool laAdmin = phien.VaiTro == "Admin";

        btnTaoPhieu.Visible = btnSuaPhieu.Visible = btnXoaPhieu.Visible = khoa;
        btnKhoaDuyet.Visible = btnTraLaiBoMon.Visible = khoa;
        btnMoLopHocPhan.Visible = laAdmin;

        lblLocKhoa.Visible = cboLocKhoa.Visible = laAdmin;
        lblLocBoMon.Visible = cboLocBoMon.Visible = true;
        lblLocTrangThai.Visible = cboLocTrangThai.Visible = khoa;
        lblTieuDe.Text = "PHIẾU PHÂN CÔNG";

        CapNhatNut();
        await ThucHienAsync(TaiLaiAsync);
    }

    private PhieuPhanCong? PhieuChon => dgvPhieu.CurrentRow?.DataBoundItem as PhieuPhanCong;

    private async Task TaiLaiAsync()
    {
        _duLieu = await PhieuPhanCongBLL.ChonDuLieuAsync(_phien!);
        if (IsDisposed) return;

        _dangNapLoc = true;
        try
        {
            var dsHk = new List<LuaChonHocKy>(_duLieu.HocKy.Count + 1) { new("", "Tất cả học kỳ") };
            dsHk.AddRange(_duLieu.HocKy);
            GanLoc(cboLocHocKy, dsHk, ref _locHk);

            bool laAdmin = _phien!.VaiTro == "Admin";
            var dsKhoa = laAdmin ? new List<LuaChonKhoaPc>(_duLieu.Khoa.Count + 1) { new("", "Tất cả khoa") } : new List<LuaChonKhoaPc>(_duLieu.Khoa.Count);
            dsKhoa.AddRange(_duLieu.Khoa);
            GanLoc(cboLocKhoa, dsKhoa, ref _locKhoa);
            cboLocKhoa.Enabled = laAdmin;

            NapLocBoMon(_locKhoa);
        }
        finally { _dangNapLoc = false; }

        await TaiDanhSachPhieuAsync(PhieuChon?.MaPhieu);
    }

    private void NapLocBoMon(string? maKhoa)
    {
        if (_duLieu == null) return;
        bool laCnbm = _phien?.VaiTro == "Chủ nhiệm bộ môn";
        var dsBm = laCnbm ? new List<LuaChonBoMonPc>() : new List<LuaChonBoMonPc> { new("", "Tất cả bộ môn", "") };
        foreach (var bm in _duLieu.BoMon)
            if (string.IsNullOrEmpty(maKhoa) || bm.MaKhoa == maKhoa) dsBm.Add(bm);
        GanLoc(cboLocBoMon, dsBm, ref _locBm);
        cboLocBoMon.Enabled = !laCnbm;
    }

    private static void GanLoc<T>(ComboBox cbo, List<T> ds, ref string? giaTri)
    {
        ComboBoxTimKiemHelper.GanNguonNhanh(cbo, ds);
        cbo.SelectedValue = giaTri ?? "";
        if (cbo.SelectedIndex < 0 && ds.Count > 0) { cbo.SelectedIndex = 0; giaTri = null; }
    }

    private async Task TaiDanhSachPhieuAsync(int? chonMaPhieu = null)
    {
        _dsPhieuHienTai = await PhieuPhanCongBLL.LayDanhSachAsync(_phien!, _locHk, _locKhoa, _locBm, _locTrangThai);
        if (IsDisposed) return;

        dgvPhieu.DataSource = _dsPhieuHienTai;
        if (chonMaPhieu.HasValue)
        {
            for (int i = 0; i < dgvPhieu.Rows.Count; i++)
                if (dgvPhieu.Rows[i].DataBoundItem is PhieuPhanCong p && p.MaPhieu == chonMaPhieu.Value)
                { dgvPhieu.CurrentCell = dgvPhieu.Rows[i].Cells[0]; break; }
        }
        lblDanhSachPhieu.Text = $"Danh sách Phiếu phân công ({_dsPhieuHienTai.Count} phiếu)";
        await TaiChiTietPhieuAsync();
    }

    private async Task TaiChiTietPhieuAsync()
    {
        var p = PhieuChon;
        if (p == null)
        {
            _chiTietHienTai = [];
            dgvChiTiet.DataSource = _chiTietHienTai;
            lblChiTietPhieu.Text = "Chi tiết Môn học & Phân công giảng viên trên phiếu";
            CapNhatNut();
            return;
        }
        _chiTietHienTai = await PhieuPhanCongBLL.LayChiTietAsync(_phien!, p.MaPhieu);
        if (IsDisposed) return;
        dgvChiTiet.DataSource = _chiTietHienTai;
        string ghiChu = string.IsNullOrEmpty(p.GhiChu) ? "" : $" · Ghi chú: {p.GhiChu}";
        lblChiTietPhieu.Text = $"Phiếu #{p.MaPhieu} · {p.TenKhoa} / {p.TenBM} · {p.TenHK} · [{p.TrangThai}]{ghiChu}";
        CapNhatNut();
    }

    private void CapNhatNut()
    {
        var p = PhieuChon;
        bool ranh = !_ban && _phien != null;
        string tt = p?.TrangThai ?? "";

        btnTaoPhieu.Enabled = ranh && _duLieu != null && _duLieu.HocKy.Count > 0 && _duLieu.BoMon.Count > 0;
        btnSuaPhieu.Enabled = ranh && p != null && tt is "Chờ duyệt" or "Cần chỉnh sửa";
        btnXoaPhieu.Enabled = ranh && p != null && tt != "Đã duyệt";

        btnKhoaDuyet.Enabled = ranh && p != null && tt == "Chờ duyệt";
        btnTraLaiBoMon.Enabled = ranh && p != null && tt is "Chờ duyệt" or "Đã duyệt";

        btnMoLopHocPhan.Enabled = ranh;
        bool coDuLieuXuat = p != null || (!string.IsNullOrEmpty(_locHk) && !string.IsNullOrEmpty(_locKhoa));
        btnXuatExcel.Enabled = btnInPhieu.Enabled = ranh && coDuLieuXuat;
    }

    private void Bao(string noiDung, Color mau)
    {
        lblBao.ForeColor = mau;
        lblBao.Text = noiDung;
        AntdMilitaryDesignSystem.HienToastNeuHopLe(this, noiDung, mau == MilitaryTheme.Danger);
    }

    private async Task ThucHienAsync(Func<Task> tacVu)
    {
        if (_ban || _phien == null) return;
        _ban = true;
        Cursor = Cursors.WaitCursor;
        CapNhatNut();
        try { await tacVu(); }
        catch (Exception ex) when (ex is ArgumentException or InvalidOperationException or UnauthorizedAccessException)
        {
            if (!IsDisposed) Bao(ex.Message, MilitaryTheme.Danger);
        }
        finally
        {
            if (!IsDisposed)
            {
                _ban = false;
                Cursor = Cursors.Default;
                CapNhatNut();
            }
        }
    }

    private async void LocKhoa_SelectedIndexChanged(object? sender, EventArgs e)
    {
        if (_dangNapLoc) return;
        _locKhoa = cboLocKhoa.SelectedValue as string;
        if (string.IsNullOrEmpty(_locKhoa)) _locKhoa = null;
        _dangNapLoc = true;
        try { NapLocBoMon(_locKhoa); } finally { _dangNapLoc = false; }
        await ThucHienAsync(() => TaiDanhSachPhieuAsync());
    }

    private async void Loc_SelectedIndexChanged(object? sender, EventArgs e)
    {
        if (_dangNapLoc) return;
        _locHk = string.IsNullOrEmpty(cboLocHocKy.SelectedValue as string) ? null : cboLocHocKy.SelectedValue as string;
        _locBm = string.IsNullOrEmpty(cboLocBoMon.SelectedValue as string) ? null : cboLocBoMon.SelectedValue as string;
        _locTrangThai = cboLocTrangThai.SelectedIndex <= 0 ? null : cboLocTrangThai.Text;
        await ThucHienAsync(() => TaiDanhSachPhieuAsync());
    }

    private async void TaiLai_Click(object? sender, EventArgs e) => await ThucHienAsync(TaiLaiAsync);

    private async void Phieu_SelectionChanged(object? sender, EventArgs e)
    {
        if (_ban) return;
        await ThucHienAsync(TaiChiTietPhieuAsync);
    }

    private void ChiTiet_SelectionChanged(object? sender, EventArgs e) => CapNhatNut();

    private async void TaoPhieu_Click(object? sender, EventArgs e)
    {
        if (_duLieu == null || _phien == null) return;
        using var dlg = new FrmTaoPhieuKhoa(_duLieu, _locHk, _locBm);
        if (dlg.ShowDialog(this) != DialogResult.OK) return;

        await ThucHienAsync(async () =>
        {
            if (dlg.TaoTatCaBoMon)
            {
                int dem = await PhieuPhanCongBLL.TaoPhieuHangLoatChoKhoaAsync(_phien, dlg.MaHK, dlg.HanNop, dlg.GhiChuKhoa, _duLieu, _dsPhieuHienTai);
                await TaiDanhSachPhieuAsync();
                Bao($"Đã tạo {dem} phiếu.", MilitaryTheme.Primary);
            }
            else
            {
                int maPhieu = await PhieuPhanCongBLL.TaoVaGuiBoMonAsync(_phien, dlg.MaHK, dlg.MaBM, dlg.HanNop, dlg.GhiChuKhoa, dlg.DanhSachMon);
                await TaiDanhSachPhieuAsync(maPhieu);
                Bao("Đã tạo phiếu.", MilitaryTheme.Primary);
            }
        });
    }

    private async void SuaPhieu_Click(object? sender, EventArgs e)
    {
        var p = PhieuChon;
        if (p == null || _duLieu == null || _phien == null) return;
        using var dlg = new FrmTaoPhieuKhoa(_duLieu, p, _chiTietHienTai);
        if (dlg.ShowDialog(this) != DialogResult.OK) return;

        await ThucHienAsync(async () =>
        {
            await PhieuPhanCongBLL.SuaPhieuKhoaAsync(_phien, p.MaPhieu, dlg.HanNop, dlg.GhiChuKhoa, dlg.DanhSachMon);
            await TaiDanhSachPhieuAsync(p.MaPhieu);
            Bao("Đã cập nhật phiếu.", MilitaryTheme.Primary);
        });
    }

    private async void XoaPhieu_Click(object? sender, EventArgs e)
    {
        var p = PhieuChon;
        if (p == null || _phien == null) return;
        if (MessageBox.Show(this, $"Xóa Phiếu #{p.MaPhieu} ({p.TenBM})?", "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes)
            return;
        await ThucHienAsync(async () =>
        {
            await PhieuPhanCongBLL.XoaPhieuKhoaAsync(_phien, p.MaPhieu);
            await TaiDanhSachPhieuAsync();
            Bao("Đã xóa phiếu.", MilitaryTheme.Primary);
        });
    }

    private async void KhoaDuyet_Click(object? sender, EventArgs e)
    {
        var p = PhieuChon;
        if (p == null || _phien == null) return;
        await ThucHienAsync(async () =>
        {
            await PhieuPhanCongBLL.KhoaDuyetAsync(_phien, p.MaPhieu);
            await TaiDanhSachPhieuAsync(p.MaPhieu);
            Bao("Đã duyệt phiếu.", MilitaryTheme.Primary);
        });
    }

    private async void TraLaiBoMon_Click(object? sender, EventArgs e)
    {
        var p = PhieuChon;
        if (p == null || _phien == null) return;
        string? lyDo = NhapNoiDung("Trả lại Bộ môn", "Nhập ghi chú chỉnh sửa:", "", batBuoc: true);
        if (string.IsNullOrWhiteSpace(lyDo)) return;
        await ThucHienAsync(async () =>
        {
            await PhieuPhanCongBLL.KhoaTraLaiBoMonAsync(_phien, p.MaPhieu, lyDo);
            await TaiDanhSachPhieuAsync(p.MaPhieu);
            Bao("Đã trả lại Bộ môn.", MilitaryTheme.Primary);
        });
    }

    private void MoLopHocPhan_Click(object? sender, EventArgs e) => YeuCauMoLopHocPhan?.Invoke(this, EventArgs.Empty);

    private async void XuatExcel_Click(object? sender, EventArgs e) => await XuatHoacInAsync(true);
    private async void InPhieu_Click(object? sender, EventArgs e) => await XuatHoacInAsync(false);

    private async Task XuatHoacInAsync(bool xuatExcel)
    {
        if (_phien == null) return;
        var p = PhieuChon;
        bool caKhoa = false;
        if (p != null && _phien.VaiTro is "Admin" or "Trưởng khoa")
        {
            var r = MessageBox.Show(this, "Chọn YES để xuất/in PHIẾU TỔNG HỢP TOÀN KHOA gửi Phòng Đào tạo.\nChọn NO để chỉ xuất/in phiếu Bộ môn đang chọn.", "Chọn phạm vi phiếu", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question);
            if (r == DialogResult.Cancel) return;
            caKhoa = r == DialogResult.Yes;
        }
        else if (p == null)
        {
            caKhoa = true;
        }

        await ThucHienAsync(async () =>
        {
            string maHk = p?.MaHK ?? _locHk ?? throw new ArgumentException("Chọn Học kỳ trước khi xuất/in.");
            string maKhoa = p?.MaKhoa ?? _locKhoa ?? throw new ArgumentException("Chọn Khoa trước khi xuất/in.");
            string tenHk = p?.TenHK ?? cboLocHocKy.Text;
            string tenKhoa = p?.TenKhoa ?? cboLocKhoa.Text;
            string? tenBm = caKhoa ? null : p!.TenBM;
            bool laPhieuKhoaGuiBm = !caKhoa && p!.TrangThai == "Chờ duyệt" && p.SoDongDaGanGV == 0;

            var ds = caKhoa
                ? await PhieuPhanCongBLL.LayChiTietAsync(_phien, null, maHk, maKhoa)
                : _chiTietHienTai;
            string? file = BaoCaoXuatInHelper.XuatHoacInPhieuPhanCong(this, ds, tenHk, tenKhoa, tenBm, maHk, maKhoa, laPhieuKhoaGuiBm, xuatExcel);
            if (!string.IsNullOrEmpty(file))
                Bao("Đã xuất phiếu.", MilitaryTheme.Primary);
        });
    }

    private string? NhapNoiDung(string tieuDe, string nhan, string macDinh, bool batBuoc)
    {
        using var dlg = new Form
        {
            Text = tieuDe,
            ClientSize = new Size(460, 175),
            FormBorderStyle = FormBorderStyle.FixedDialog,
            MaximizeBox = false,
            MinimizeBox = false,
            StartPosition = FormStartPosition.CenterParent,
            Font = new Font("Segoe UI", 9.5F)
        };
        var txt = new TextBox { Left = 16, Top = 42, Width = 428, Height = 64, Multiline = true, MaxLength = 300, Text = macDinh };
        var btnOk = new Button { Left = 270, Top = 122, Width = 85, Height = 32, Text = "Xác nhận", DialogResult = DialogResult.OK };
        var btnHuy = new Button { Left = 364, Top = 122, Width = 80, Height = 32, Text = "Hủy", DialogResult = DialogResult.Cancel };
        MilitaryTheme.GanTrangThaiNut(btnOk, MilitaryTheme.Primary, Color.White);
        MilitaryTheme.GanTrangThaiNut(btnHuy, Color.White, MilitaryTheme.Primary);
        dlg.BackColor = MilitaryTheme.Nen;
        dlg.Controls.AddRange([new Label { Left = 16, Top = 14, Width = 428, Text = nhan, ForeColor = MilitaryTheme.Primary }, txt, btnOk, btnHuy]);
        dlg.AcceptButton = btnOk;
        dlg.CancelButton = btnHuy;
        AntdMilitaryDesignSystem.NangCapManHinh(dlg);
        if (dlg.ShowDialog(this) != DialogResult.OK) return null;
        if (batBuoc && string.IsNullOrWhiteSpace(txt.Text))
        {
            Bao("Vui lòng nhập đầy đủ lý do.", MilitaryTheme.Danger);
            return null;
        }
        return txt.Text.Trim();
    }

    private void FormatPhieu(object? sender, DataGridViewCellFormattingEventArgs e)
    {
        if (e.RowIndex < 0 || e.ColumnIndex != colPhieuTrangThai.Index || e.Value is not string tt) return;
        e.CellStyle!.ForeColor = tt switch
        {
            "Đã duyệt" => Color.FromArgb(30, 110, 56),
            "Cần chỉnh sửa" => MilitaryTheme.Danger,
            _ => Color.FromArgb(156, 92, 0)
        };
    }

    private void FormatChiTiet(object? sender, DataGridViewCellFormattingEventArgs e)
    {
        if (e.RowIndex < 0 || e.Value is not string s) return;
        if (e.ColumnIndex == colCtGiaoVien.Index && s == "Chưa phân công")
            e.CellStyle!.ForeColor = Color.FromArgb(156, 92, 0);
    }
}
