using QuanLyPhanCongGiangDay.BLL;
using QuanLyPhanCongGiangDay.DTO;

namespace QuanLyPhanCongGiangDay.GUI;

public partial class UcPhanCongGiangDay : UserControl
{
    private Phien? _phien;
    private List<LuaChonBoMonPc> _tatCaBoMon = [];
    private LopPhanCong? _lopDangXem;
    private long _trangLop = 1, _cuoiLop = 1, _chonSeq;
    private string _timLop = "";
    private string? _locHk, _locKhoa, _locBm, _locTrangThai, _maLhpDangHien;
    private bool _ban, _dangNapLoc;

    public UcPhanCongGiangDay()
    {
        InitializeComponent();
        ApDungGiaoDienBoMon();
        dgvLop.AutoGenerateColumns = dgvPhanCong.AutoGenerateColumns = false;
        dgvPhieuBm.AutoGenerateColumns = dgvChiTietPhieuBm.AutoGenerateColumns = false;
        ComboBoxTimKiemHelper.ChuanHoaTatCaComboBox(this);
        dgvLop.CellFormatting += FormatLop;
        dgvLop.CellClick += Lop_CellClick;
        dgvPhanCong.CellFormatting += FormatPhanCong;
        dgvPhieuBm.CellFormatting += BmFormatPhieu;
        dgvChiTietPhieuBm.CellFormatting += BmFormatChiTiet;
        _dangNapLoc = true;
        cboLocTrangThai.SelectedIndex = 0;
        cboCoLop.SelectedIndex = 1;
        cboLocTrangThaiBm.SelectedIndex = 0;
        _dangNapLoc = false;
        CapNhatNut();
    }

    internal async Task MoAsync(Phien phien)
    {
        _phien = phien;
        if (phien.VaiTro == "Chủ nhiệm bộ môn")
        {
            khung.Visible = false;
            pnlPhieuBoMon.Visible = true;
            await MoCheDoBoMonAsync(phien);
            return;
        }
        pnlPhieuBoMon.Visible = false;
        khung.Visible = true;
        bool deXuat = PhanCongBLL.CoQuyenDeXuat(phien);
        btnGiao.Visible = btnSua.Visible = btnHuyPc.Visible = deXuat;
        btnDuyet.Visible = btnTuChoi.Visible = false;
        pnlLenhPc.Visible = deXuat;
        btnGiao.Text = "+ Gán GV từ Phiếu";
        lblLop.Text = "Danh sách lớp học phần";
        CapNhatNut();
        await ThucHien(TaiLai);
    }

    private LopPhanCong? LopChon => dgvLop.CurrentRow?.DataBoundItem as LopPhanCong;
    private PhanCong? PhanCongChon => dgvPhanCong.CurrentRow?.DataBoundItem as PhanCong;
    private bool CoTheSuaDong(PhanCong? pc) => pc != null && _phien != null && PhanCongBLL.CoQuyenDeXuat(_phien)
        && pc.TrangThai is "Chờ duyệt" or "Đã duyệt";

    private static void GanLoc<T>(ComboBox cbo, List<T> ds, ref string? giaTri)
    {
        ComboBoxTimKiemHelper.GanNguonNhanh(cbo, ds);
        cbo.SelectedValue = giaTri ?? "";
        if (cbo.SelectedIndex < 0 && ds.Count > 0) { cbo.SelectedIndex = 0; giaTri = null; }
    }

    private static bool ChonTheoMa(DataGridView luoi, string? ma)
    {
        if (string.IsNullOrEmpty(ma)) return false;
        for (int i = 0; i < luoi.Rows.Count; i++)
            if (Equals(luoi.Rows[i].Cells[0].Value, ma)) { luoi.CurrentCell = luoi.Rows[i].Cells[0]; return true; }
        return false;
    }

    private static void ChonPhanCongTheoMa(DataGridView luoi, int? maPc)
    {
        if (!maPc.HasValue) return;
        for (int i = 0; i < luoi.Rows.Count; i++)
            if (luoi.Rows[i].DataBoundItem is PhanCong pc && pc.MaPC == maPc.Value)
            { luoi.CurrentCell = luoi.Rows[i].Cells[0]; return; }
    }

    private async Task TaiLai()
    {
        int co = int.Parse(cboCoLop.Text);
        var tDl = PhanCongBLL.ChonDuLieu(_phien!);
        var tLop = PhanCongBLL.LayTrang(_phien!, _timLop, _locHk, _locKhoa, _locBm, _locTrangThai, _trangLop, co);
        await Task.WhenAll(tDl, tLop);
        if (IsDisposed) return;

        var dl = tDl.Result;
        _dangNapLoc = true;
        try
        {
            _tatCaBoMon = dl.BoMon;
            var hk = new List<LuaChonHocKy>(dl.HocKy.Count + 1) { new("", "Tất cả học kỳ") };
            hk.AddRange(dl.HocKy);
            GanLoc(cboLocHocKy, hk, ref _locHk);
            bool laAdmin = _phien!.VaiTro == "Admin";
            var khoa = laAdmin ? new List<LuaChonKhoaPc>(dl.Khoa.Count + 1) { new("", "Tất cả khoa") } : new List<LuaChonKhoaPc>(dl.Khoa.Count);
            khoa.AddRange(dl.Khoa);
            GanLoc(cboLocKhoa, khoa, ref _locKhoa);
            cboLocKhoa.Enabled = laAdmin;
            NapLocBoMon(_locKhoa);
        }
        finally { _dangNapLoc = false; }

        await ApDungTrangLopAsync(tLop.Result, co, _maLhpDangHien);
    }

    private void NapLocBoMon(string? maKhoa)
    {
        bool laCnbm = _phien?.VaiTro == "Chủ nhiệm bộ môn";
        var ds = laCnbm ? new List<LuaChonBoMonPc>() : new List<LuaChonBoMonPc> { new("", "Tất cả bộ môn", "") };
        foreach (var bm in _tatCaBoMon)
            if (string.IsNullOrEmpty(maKhoa) || bm.MaKhoa == maKhoa) ds.Add(bm);
        GanLoc(cboLocBoMon, ds, ref _locBm);
        cboLocBoMon.Enabled = !laCnbm;
    }

    private async Task<bool> TaiLop(long trang, string? giuMaLhp = null, int? chonMaPc = null)
    {
        int co = int.Parse(cboCoLop.Text);
        var kq = await PhanCongBLL.LayTrang(_phien!, _timLop, _locHk, _locKhoa, _locBm, _locTrangThai, trang, co);
        if (IsDisposed) return false;
        return await ApDungTrangLopAsync(kq, co, giuMaLhp, chonMaPc);
    }

    private async Task<bool> ApDungTrangLopAsync(TrangLopPhanCong kq, int co, string? giuMaLhp, int? chonMaPc = null)
    {
        _trangLop = kq.Trang;
        _cuoiLop = kq.Tong == 0 ? 1 : (kq.Tong - 1) / co + 1;
        _maLhpDangHien = null;
        dgvLop.DataSource = kq.DanhSach;
        bool timThay = ChonTheoMa(dgvLop, giuMaLhp);
        lblTrangLop.Text = $"Trang {_trangLop}/{_cuoiLop} · {kq.Tong} lớp";
        lblBao.ForeColor = MilitaryTheme.Primary;
        lblBao.Text = kq.Tong == 0 ? "Không có lớp học phần phù hợp." : "";

        if (!string.IsNullOrEmpty(giuMaLhp) && !timThay)
        {
            // Lớp vừa thao tác đã đổi trạng thái và rời khỏi bộ lọc hiện tại:
            // vẫn giữ chi tiết kết quả vừa lưu hiển thị ở Bước 2 để người dùng kiểm tra ngay!
            dgvLop.ClearSelection();
            await HienLopTheoMaAsync(giuMaLhp, chonMaPc);
            return false;
        }

        await HienLopAsync(LopChon, chonMaPc);
        return timThay;
    }

    private async Task HienLopTheoMaAsync(string maLhp, int? chonMaPc = null)
    {
        long seq = ++_chonSeq;
        _maLhpDangHien = maLhp;
        try
        {
            var ct = await PhanCongBLL.LayTheoLop(_phien!, maLhp);
            if (IsDisposed || seq != _chonSeq) return;
            _lopDangXem = ct?.Lop;
            CapNhatTienDo(ct?.Lop);
            dgvPhanCong.DataSource = ct?.DanhSach ?? [];
            ChonPhanCongTheoMa(dgvPhanCong, chonMaPc);
        }
        catch (Exception ex) when (ex is ArgumentException or InvalidOperationException or UnauthorizedAccessException)
        {
            if (!IsDisposed)
            {
                lblBao.ForeColor = MilitaryTheme.Danger;
                lblBao.Text = "Không tải được chi tiết phân công của lớp.";
            }
        }
    }

    private async Task HienLopAsync(LopPhanCong? lop, int? chonMaPc = null)
    {
        long seq = ++_chonSeq;
        _maLhpDangHien = lop?.MaLHP;
        _lopDangXem = lop;
        if (lop == null)
        {
            CapNhatTienDo(null);
            dgvPhanCong.DataSource = new List<PhanCong>();
            return;
        }
        CapNhatTienDo(lop);
        try
        {
            var ct = await PhanCongBLL.LayTheoLop(_phien!, lop.MaLHP);
            if (IsDisposed || seq != _chonSeq) return;
            _lopDangXem = ct?.Lop ?? lop;
            CapNhatTienDo(_lopDangXem);
            dgvPhanCong.DataSource = ct?.DanhSach ?? [];
            ChonPhanCongTheoMa(dgvPhanCong, chonMaPc);
        }
        catch (Exception ex) when (ex is ArgumentException or InvalidOperationException or UnauthorizedAccessException)
        {
            if (!IsDisposed)
            {
                lblBao.ForeColor = MilitaryTheme.Danger;
                lblBao.Text = "Không tải được chi tiết phân công của lớp.";
            }
        }
    }

    private void CapNhatTienDo(LopPhanCong? lop)
    {
        if (lop == null)
        {
            lblTienDo.Text = "Chi tiết phân công";
            lblTienDo.ForeColor = MilitaryTheme.Primary;
            prgTienDo.Value = 0;
            return;
        }
        if (lop.TrangThaiLop != "Đang mở")
        {
            lblTienDo.Text = $"Lớp {lop.MaLHP} ({lop.TenMH}) · [{lop.TrangThaiLop}]";
            lblTienDo.ForeColor = MilitaryTheme.Danger;
            prgTienDo.Value = lop.SoTietYeuCau <= 0 ? 0 : (int)Math.Clamp(lop.TietGiangChinh * 100L / lop.SoTietYeuCau, 0, 100);
            return;
        }
        lblTienDo.Text = $"Lớp {lop.MaLHP} ({lop.TenMH}) · Giảng chính: {lop.TietGiangChinh}/{lop.SoTietYeuCau} · Trợ giảng: {lop.TietTroGiang} · Còn thiếu: {lop.SoTietConLai} ({lop.TrangThaiPhanCong})";
        lblTienDo.ForeColor = lop.TietGiangChinh > lop.SoTietYeuCau ? MilitaryTheme.Danger : MilitaryTheme.Primary;
        prgTienDo.Value = lop.SoTietYeuCau <= 0 ? 0 : (int)Math.Clamp(lop.TietGiangChinh * 100L / lop.SoTietYeuCau, 0, 100);
    }

    private void CapNhatNut()
    {
        var lopHien = _lopDangXem ?? LopChon;
        bool lopDangMo = lopHien?.TrangThaiLop == "Đang mở";
        bool coSua = lopDangMo && CoTheSuaDong(PhanCongChon);
        bool coChoDuyet = lopDangMo && _phien != null && PhanCongBLL.CoQuyenDuyet(_phien) && PhanCongChon?.TrangThai == "Chờ duyệt";
        btnGiao.Enabled = !_ban && lopDangMo && _phien != null && PhanCongBLL.CoQuyenDeXuat(_phien);
        btnSua.Enabled = btnHuyPc.Enabled = !_ban && coSua;
        btnDuyet.Enabled = btnTuChoi.Enabled = !_ban && coChoDuyet;
        btnDauLop.Enabled = btnTruocLop.Enabled = _trangLop > 1;
        btnSauLop.Enabled = btnCuoiLop.Enabled = _trangLop < _cuoiLop;
    }

    private void FormatLop(object? sender, DataGridViewCellFormattingEventArgs e)
    {
        if (e.RowIndex < 0 || e.RowIndex >= dgvLop.Rows.Count || e.CellStyle == null) return;
        if (dgvLop.Rows[e.RowIndex].DataBoundItem is not LopPhanCong lop || lop.TrangThaiLop == "Đang mở") return;
        e.CellStyle.ForeColor = Color.FromArgb(120, 128, 120);
        if (dgvLop.Columns[e.ColumnIndex].Name == "colLhpTrangThai")
        {
            e.Value = lop.TrangThaiLop;
            e.FormattingApplied = true;
        }
    }

    private void FormatPhanCong(object? sender, DataGridViewCellFormattingEventArgs e)
    {
        if (e.RowIndex < 0 || e.RowIndex >= dgvPhanCong.Rows.Count || e.CellStyle == null) return;
        if (dgvPhanCong.Rows[e.RowIndex].DataBoundItem is not PhanCong pc) return;
        if (pc.TrangThai == "Chờ duyệt") e.CellStyle.ForeColor = Color.FromArgb(148, 92, 12);
        else if (pc.TrangThai is "Từ chối" or "Đã hủy") e.CellStyle.ForeColor = MilitaryTheme.Danger;
    }

    private async Task ThucHien(Func<Task> viec)
    {
        if (_ban || _phien == null) return;
        _ban = true;
        UseWaitCursor = true;
        try { await viec(); }
        catch (Exception ex) when (ex is ArgumentException or InvalidOperationException or UnauthorizedAccessException)
        {
            if (!IsDisposed)
            {
                lblBao.ForeColor = MilitaryTheme.Danger;
                lblBao.Text = ex.Message;
            }
        }
        finally
        {
            _ban = false;
            if (!IsDisposed) { UseWaitCursor = false; CapNhatNut(); }
        }
    }

    private void HienThongBaoThanhCong(string tieuDe, string chiTiet, string thongBaoNgan, bool timThayTrongLuoi)
    {
        string? ghiChu = null;
        if (!timThayTrongLuoi && !string.IsNullOrEmpty(_locTrangThai))
        {
            string ttMoi = _lopDangXem?.TrangThaiPhanCong ?? "trạng thái mới";
            ghiChu = $"Lớp đã chuyển sang \"{ttMoi}\".";
        }
        UxDesktopHelper.BaoKetQuaThaoTac(this, lblBao, tieuDe, thongBaoNgan, chiTiet, hienHopThoai: true, timThaySauTai: timThayTrongLuoi, ghiChuNgoaiBoLoc: ghiChu);
    }

    private async Task MoHopThoaiPhanCongAsync(PhanCong? banGoc)
    {
        var lop = _lopDangXem ?? LopChon;
        if (_phien == null || lop == null || !PhanCongBLL.CoQuyenDeXuat(_phien)) return;
        if (lop.TrangThaiLop != "Đang mở")
        {
            lblBao.ForeColor = MilitaryTheme.Danger;
            lblBao.Text = $"Lớp {lop.MaLHP} hiện ở trạng thái \"{lop.TrangThaiLop}\" — chỉ được phân công cho lớp học phần đang mở.";
            return;
        }
        using var frm = new FrmPhanCongGiaoVien(_phien, lop, banGoc, _locKhoa, _locBm, _locHk);
        if (frm.ShowDialog(this) != DialogResult.OK || IsDisposed) return;
        string tb = frm.ThongBaoKetQua;
        string ct = frm.ChiTietKetQua;
        int? maPcMoi = frm.KetQuaDaLuu?.MaPC;
        string tieuDe = banGoc == null
            ? (_phien.VaiTro == "Chủ nhiệm bộ môn" ? "Gửi đề xuất phân công thành công" : "Giao phân công thành công")
            : "Điều chỉnh phân công thành công";
        bool timThay = true;
        await ThucHien(async () =>
        {
            timThay = await TaiLop(_trangLop, lop.MaLHP, maPcMoi);
        });
        HienThongBaoThanhCong(tieuDe, ct, tb, timThay);
    }

    private async void Lop_CellClick(object? sender, DataGridViewCellEventArgs e)
    {
        if (_ban || e.RowIndex < 0 || e.RowIndex >= dgvLop.Rows.Count) return;
        if (dgvLop.Rows[e.RowIndex].DataBoundItem is not LopPhanCong chon) return;
        if (chon.MaLHP == _maLhpDangHien) { CapNhatNut(); return; }
        await HienLopAsync(chon);
        CapNhatNut();
    }

    private async void ChonLop(object? sender, EventArgs e)
    {
        if (_ban) return;
        var chon = LopChon;
        if (chon?.MaLHP == _maLhpDangHien) { CapNhatNut(); return; }
        await HienLopAsync(chon);
        CapNhatNut();
    }

    private async void Lop_DoubleClick(object? sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex < 0 || e.RowIndex >= dgvLop.Rows.Count || _ban) return;
        if (dgvLop.Rows[e.RowIndex].DataBoundItem is LopPhanCong chon) _lopDangXem = chon;
        await MoHopThoaiPhanCongAsync(null);
    }

    private void ChonPhanCong(object? sender, EventArgs e) { if (!_ban) CapNhatNut(); }
    private async void Giao_Click(object? sender, EventArgs e) => await MoHopThoaiPhanCongAsync(null);

    private async void Sua_Click(object? sender, EventArgs e)
    {
        var pc = PhanCongChon;
        if (!CoTheSuaDong(pc)) return;
        await MoHopThoaiPhanCongAsync(pc);
    }

    private async void HuyPc_Click(object? sender, EventArgs e)
    {
        var pc = PhanCongChon;
        if (!CoTheSuaDong(pc)) return;
        if (MessageBox.Show(this, $"Hủy phân công #{pc!.MaPC} của {pc.HoTen} ({pc.VaiTro}, {pc.SoTietPhanCong} tiết)?",
            "Xác nhận hủy", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) != DialogResult.Yes) return;
        KetQuaPhanCong? kqLuu = null;
        bool timThay = true;
        await ThucHien(async () =>
        {
            kqLuu = await PhanCongBLL.Huy(_phien!, pc);
            timThay = await TaiLop(_trangLop, pc.MaLHP, kqLuu.MaPC);
        });
        if (kqLuu != null)
        {
            string tb = $"Đã hủy phân công #{kqLuu.MaPC} ({pc.HoTen}) ở lớp {pc.MaLHP}. Còn thiếu {kqLuu.SoTietConLai} tiết.";
            string ct = $"Đã hủy phân công thành công!\n\n• Mã phân công: #{kqLuu.MaPC}\n• Lớp học phần: {pc.MaLHP}\n• Giáo viên: {pc.HoTen} ({pc.VaiTro}, {pc.SoTietPhanCong} tiết)\n• Tiến độ lớp sau hủy: Giảng chính {kqLuu.TietGiangChinh} tiết · Còn thiếu {kqLuu.SoTietConLai} tiết.";
            HienThongBaoThanhCong("Hủy phân công thành công", ct, tb, timThay);
        }
    }

    private async void Duyet_Click(object? sender, EventArgs e) => await XuLyDuyetAsync(true);
    private async void TuChoi_Click(object? sender, EventArgs e) => await XuLyDuyetAsync(false);

    private async Task XuLyDuyetAsync(bool duyet)
    {
        var pc = PhanCongChon;
        if (pc == null || pc.TrangThai != "Chờ duyệt" || _phien == null || !PhanCongBLL.CoQuyenDuyet(_phien)) return;
        string? lyDo = null;
        if (duyet)
        {
            if (MessageBox.Show(this, $"Duyệt đề xuất #{pc.MaPC}: {pc.HoTen} ({pc.VaiTro}, {pc.SoTietPhanCong} tiết)?",
                "Xác nhận duyệt", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1) != DialogResult.Yes) return;
        }
        else
        {
            if (MessageBox.Show(this, $"Từ chối đề xuất #{pc.MaPC} của {pc.HoTen}?",
                "Xác nhận từ chối", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) != DialogResult.Yes) return;
            lyDo = Microsoft.VisualBasic.Interaction.InputBox("Nhập lý do từ chối (có thể để trống):", "Lý do từ chối", "");
        }
        KetQuaPhanCong? kqLuu = null;
        bool timThay = true;
        await ThucHien(async () =>
        {
            kqLuu = duyet ? await PhanCongBLL.Duyet(_phien!, pc) : await PhanCongBLL.TuChoi(_phien!, pc, lyDo);
            timThay = await TaiLop(_trangLop, pc.MaLHP, kqLuu.MaPC);
        });
        if (kqLuu != null)
        {
            string hanhDong = duyet ? "Đã duyệt" : "Đã từ chối";
            string tb = $"{hanhDong} phân công #{kqLuu.MaPC} ({pc.HoTen}) ở lớp {pc.MaLHP}. Còn thiếu {kqLuu.SoTietConLai} tiết.";
            string lyDoDong = !duyet && !string.IsNullOrWhiteSpace(lyDo) ? $"\n• Lý do từ chối: {lyDo.Trim()}" : "";
            string ct = $"{hanhDong} phân công thành công!\n\n• Mã phân công: #{kqLuu.MaPC}\n• Lớp học phần: {pc.MaLHP}\n• Giáo viên: {pc.HoTen} ({pc.VaiTro}, {pc.SoTietPhanCong} tiết){lyDoDong}\n• Tiến độ lớp: Giảng chính {kqLuu.TietGiangChinh} tiết · Còn thiếu {kqLuu.SoTietConLai} tiết.";
            HienThongBaoThanhCong($"{hanhDong} phân công thành công", ct, tb, timThay);
        }
    }

    private async void LocKhoa_Changed(object? sender, EventArgs e)
    {
        if (_dangNapLoc || _phien == null || ComboBoxTimKiemHelper.DangLoc(cboLocKhoa)) return;
        _dangNapLoc = true;
        try
        {
            _locKhoa = UxDesktopHelper.ChuoiTuyChon(cboLocKhoa.SelectedValue as string ?? "");
            _locBm = null;
            NapLocBoMon(_locKhoa);
        }
        finally { _dangNapLoc = false; }
        await ApDungLocAsync();
    }

    private async void LocNhanh_Changed(object? sender, EventArgs e)
    {
        if (_dangNapLoc || _phien == null) return;
        if (sender is ComboBox cbo && ComboBoxTimKiemHelper.DangLoc(cbo)) return;
        await ApDungLocAsync();
    }

    private async Task ApDungLocAsync()
    {
        _timLop = txtTim.Text.Trim();
        _locHk = UxDesktopHelper.ChuoiTuyChon(cboLocHocKy.SelectedValue as string ?? "");
        _locKhoa = UxDesktopHelper.ChuoiTuyChon(cboLocKhoa.SelectedValue as string ?? "");
        _locBm = UxDesktopHelper.ChuoiTuyChon(cboLocBoMon.SelectedValue as string ?? "");
        _locTrangThai = cboLocTrangThai.SelectedIndex > 0 ? cboLocTrangThai.Text : null;
        lblBao.Text = "";
        await ThucHien(() => TaiLop(1));
    }

    private async void Tim_Click(object? sender, EventArgs e) => await ApDungLocAsync();
    private void Tim_KeyDown(object? sender, KeyEventArgs e) { if (e.KeyCode == Keys.Enter) { e.SuppressKeyPress = true; btnTim.PerformClick(); } }
    private async void Moi_Click(object? sender, EventArgs e) { lblBao.Text = ""; await ThucHien(TaiLai); }
    private async void CoTrangLop_Changed(object? sender, EventArgs e) => await ThucHien(() => TaiLop(1, _maLhpDangHien));
    private async void TrangLop_Click(object? sender, EventArgs e) =>
        await ThucHien(() => TaiLop(sender == btnDauLop ? 1 : sender == btnCuoiLop ? _cuoiLop : sender == btnSauLop ? _trangLop + 1 : _trangLop - 1));

    #region Chế độ Phiếu Bộ môn

    private DuLieuPhieuPhanCong? _bmDuLieu;
    private List<PhieuPhanCong> _bmDsPhieu = [];
    private List<ChiTietPhieuPc> _bmChiTiet = [];
    private bool _bmBan, _bmDangNapLoc;
    private string? _bmLocHk, _bmLocTrangThai;

    private PhieuPhanCong? BmPhieuChon => dgvPhieuBm.CurrentRow?.DataBoundItem as PhieuPhanCong;
    private ChiTietPhieuPc? BmDongChon => dgvChiTietPhieuBm.CurrentRow?.DataBoundItem as ChiTietPhieuPc;

    private void ApDungGiaoDienBoMon()
    {
        MilitaryTheme.GanTrangThaiNut(btnTaiLaiBm, Color.White, MilitaryTheme.Primary);
        MilitaryTheme.GanTrangThaiNut(btnBmPhanCongGv, MilitaryTheme.Primary, Color.White);
        MilitaryTheme.GanTrangThaiNut(btnBmBoGv, Color.White, MilitaryTheme.Danger);
        MilitaryTheme.GanTrangThaiNut(btnBmNopKhoa, MilitaryTheme.Olive, Color.White);
        MilitaryTheme.GanTrangThaiNut(btnBmXuatExcel, Color.White, MilitaryTheme.Primary);
        MilitaryTheme.GanTrangThaiNut(btnBmInPhieu, Color.White, MilitaryTheme.Primary);
        MilitaryTheme.ChuanHoaBang(dgvPhieuBm);
        MilitaryTheme.ChuanHoaBang(dgvChiTietPhieuBm);
    }

    private async Task MoCheDoBoMonAsync(Phien phien)
    {
        _phien = phien;
        BmCapNhatNut();
        await BmThucHienAsync(BmTaiLaiAsync);
    }

    private async Task BmTaiLaiAsync()
    {
        _bmDuLieu = await PhieuPhanCongBLL.ChonDuLieuAsync(_phien!);
        if (IsDisposed) return;

        _bmDangNapLoc = true;
        try
        {
            var dsHk = new List<LuaChonHocKy>(_bmDuLieu.HocKy.Count + 1) { new("", "Tất cả học kỳ") };
            dsHk.AddRange(_bmDuLieu.HocKy);
            GanLoc(cboLocHkBm, dsHk, ref _bmLocHk);
        }
        finally { _bmDangNapLoc = false; }

        await BmTaiDanhSachPhieuAsync(BmPhieuChon?.MaPhieu);
    }

    private async Task BmTaiDanhSachPhieuAsync(int? chonMaPhieu = null)
    {
        _bmDsPhieu = await PhieuPhanCongBLL.LayDanhSachAsync(_phien!, _bmLocHk, null, null, _bmLocTrangThai);
        if (IsDisposed) return;

        dgvPhieuBm.DataSource = _bmDsPhieu;
        if (chonMaPhieu.HasValue)
        {
            for (int i = 0; i < dgvPhieuBm.Rows.Count; i++)
                if (dgvPhieuBm.Rows[i].DataBoundItem is PhieuPhanCong p && p.MaPhieu == chonMaPhieu.Value)
                { dgvPhieuBm.CurrentCell = dgvPhieuBm.Rows[i].Cells[0]; break; }
        }
        lblDanhSachPhieuBm.Text = _bmDsPhieu.Count == 0
            ? "Danh sách Phiếu phân công (0 phiếu)"
            : $"Danh sách Phiếu phân công ({_bmDsPhieu.Count} phiếu)";
        await BmTaiChiTietAsync();
    }

    private async Task BmTaiChiTietAsync()
    {
        var p = BmPhieuChon;
        if (p == null)
        {
            _bmChiTiet = [];
            dgvChiTietPhieuBm.DataSource = _bmChiTiet;
            lblChiTietPhieuBm.Text = "Chi tiết phân công";
            BmCapNhatNut();
            return;
        }
        _bmChiTiet = await PhieuPhanCongBLL.LayChiTietAsync(_phien!, p.MaPhieu);
        if (IsDisposed) return;
        dgvChiTietPhieuBm.DataSource = _bmChiTiet;
        string ghiChu = string.IsNullOrEmpty(p.GhiChu) ? "" : $" · Ghi chú: {p.GhiChu}";
        lblChiTietPhieuBm.Text = $"Phiếu #{p.MaPhieu} ({p.TenHK}) · [{p.TrangThai}]{ghiChu}";
        BmCapNhatNut();
    }

    private void BmCapNhatNut()
    {
        var p = BmPhieuChon;
        var ct = BmDongChon;
        bool ranh = !_bmBan && _phien != null;
        string tt = p?.TrangThai ?? "";
        bool choSua = p != null && tt is "Chờ duyệt" or "Cần chỉnh sửa";

        btnBmPhanCongGv.Enabled = ranh && choSua && ct != null;
        btnBmBoGv.Enabled = ranh && choSua && ct != null && !string.IsNullOrEmpty(ct.MaGV);
        btnBmNopKhoa.Enabled = ranh && choSua;
        btnBmXuatExcel.Enabled = btnBmInPhieu.Enabled = ranh && p != null;
    }

    private void BmBao(string noiDung, Color mau)
    {
        lblBaoBm.ForeColor = mau;
        lblBaoBm.Text = noiDung;
        AntdMilitaryDesignSystem.HienToastNeuHopLe(this, noiDung, mau == MilitaryTheme.Danger);
    }

    private async Task BmThucHienAsync(Func<Task> tacVu)
    {
        if (_bmBan || _phien == null) return;
        _bmBan = true;
        Cursor = Cursors.WaitCursor;
        BmCapNhatNut();
        try { await tacVu(); }
        catch (Exception ex) when (ex is ArgumentException or InvalidOperationException or UnauthorizedAccessException)
        {
            if (!IsDisposed) BmBao(ex.Message, MilitaryTheme.Danger);
        }
        finally
        {
            if (!IsDisposed)
            {
                _bmBan = false;
                Cursor = Cursors.Default;
                BmCapNhatNut();
            }
        }
    }

    private async void BmLoc_SelectedIndexChanged(object? sender, EventArgs e)
    {
        if (_bmDangNapLoc) return;
        _bmLocHk = string.IsNullOrEmpty(cboLocHkBm.SelectedValue as string) ? null : cboLocHkBm.SelectedValue as string;
        _bmLocTrangThai = cboLocTrangThaiBm.SelectedIndex <= 0 ? null : cboLocTrangThaiBm.Text;
        await BmThucHienAsync(() => BmTaiDanhSachPhieuAsync());
    }

    private async void BmTaiLai_Click(object? sender, EventArgs e) => await BmThucHienAsync(BmTaiLaiAsync);

    private async void BmPhieu_SelectionChanged(object? sender, EventArgs e)
    {
        if (_bmBan) return;
        await BmThucHienAsync(BmTaiChiTietAsync);
    }

    private void BmChiTiet_SelectionChanged(object? sender, EventArgs e) => BmCapNhatNut();

    private void BmChiTiet_CellDoubleClick(object? sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex >= 0 && btnBmPhanCongGv.Enabled)
            BmPhanCongGv_Click(sender, EventArgs.Empty);
    }

    private async void BmPhanCongGv_Click(object? sender, EventArgs e)
    {
        var p = BmPhieuChon;
        var ct = BmDongChon;
        if (p == null || ct == null || _bmDuLieu == null || _phien == null) return;

        var dsGv = _bmDuLieu.GiaoVien.Where(g => g.MaBM == p.MaBM).ToList();
        if (dsGv.Count == 0)
        {
            BmBao("Bộ môn chưa có giảng viên nào đang giảng dạy.", MilitaryTheme.Danger);
            return;
        }

        using var dlg = new FrmBoMonPhanCongPhieu(ct, dsGv);
        if (dlg.ShowDialog(this) != DialogResult.OK) return;

        string maGv = dlg.MaGv;
        string vaiTro = dlg.VaiTro;
        int soTiet = dlg.SoTiet;
        string ghiChu = dlg.GhiChu;
        string hanhDong = dlg.ThemDongMoi ? "ThemDong" : "CapNhat";

        await BmThucHienAsync(async () =>
        {
            var kq = await PhieuPhanCongBLL.BoMonPhanCongAsync(_phien, p.MaPhieu, ct.MaCT, ct.MaMH, ct.SoTietMon, maGv, vaiTro, soTiet, ghiChu, hanhDong);
            await BmTaiDanhSachPhieuAsync(p.MaPhieu);
            if (!string.IsNullOrEmpty(kq.CanhBaoDinhMuc))
                BmBao($"Đã lưu phân công. {kq.CanhBaoDinhMuc}", Color.FromArgb(180, 92, 0));
            else
                BmBao("Đã lưu phân công.", MilitaryTheme.Primary);
        });
    }

    private async void BmBoGv_Click(object? sender, EventArgs e)
    {
        var p = BmPhieuChon;
        var ct = BmDongChon;
        if (p == null || ct == null || _phien == null) return;
        await BmThucHienAsync(async () =>
        {
            await PhieuPhanCongBLL.BoMonPhanCongAsync(_phien, p.MaPhieu, ct.MaCT, ct.MaMH, ct.SoTietMon, null, null, null, null, "XoaDong");
            await BmTaiDanhSachPhieuAsync(p.MaPhieu);
            BmBao("Đã bỏ phân công.", MilitaryTheme.Primary);
        });
    }

    private async void BmNopKhoa_Click(object? sender, EventArgs e)
    {
        var p = BmPhieuChon;
        if (p == null || _phien == null) return;

        using var dlg = new FrmNhapNoiDung("Nộp phiếu lên Khoa", "Ghi chú gửi Khoa (không bắt buộc):", p.GhiChu, "Nộp Khoa");
        if (dlg.ShowDialog(this) != DialogResult.OK) return;

        await BmThucHienAsync(async () =>
        {
            await PhieuPhanCongBLL.BoMonNopKhoaAsync(_phien, p.MaPhieu, dlg.NoiDung);
            await BmTaiDanhSachPhieuAsync(p.MaPhieu);
            BmBao("Đã nộp phiếu lên Khoa.", MilitaryTheme.Primary);
        });
    }

    private async void BmXuatExcel_Click(object? sender, EventArgs e) => await BmXuatHoacInAsync(true);
    private async void BmInPhieu_Click(object? sender, EventArgs e) => await BmXuatHoacInAsync(false);

    private async Task BmXuatHoacInAsync(bool xuatExcel)
    {
        var p = BmPhieuChon;
        if (p == null || _phien == null) return;
        await BmThucHienAsync(() =>
        {
            bool laPhieuKhoaGuiBm = p.TrangThai == "Chờ duyệt" && p.SoDongDaGanGV == 0;
            string? file = BaoCaoXuatInHelper.XuatHoacInPhieuPhanCong(this, _bmChiTiet, p.TenHK, p.TenKhoa, p.TenBM, p.MaHK, p.MaKhoa, laPhieuKhoaGuiBm, xuatExcel);
            if (!string.IsNullOrEmpty(file))
                BmBao("Đã xuất phiếu.", MilitaryTheme.Primary);
            return Task.CompletedTask;
        });
    }

    private void BmFormatPhieu(object? sender, DataGridViewCellFormattingEventArgs e)
    {
        if (e.RowIndex < 0 || e.ColumnIndex != colBmTrangThai.Index || e.Value is not string tt) return;
        e.CellStyle!.ForeColor = tt switch
        {
            "Đã duyệt" => Color.FromArgb(30, 110, 56),
            "Cần chỉnh sửa" => MilitaryTheme.Danger,
            _ => Color.FromArgb(156, 92, 0)
        };
    }

    private void BmFormatChiTiet(object? sender, DataGridViewCellFormattingEventArgs e)
    {
        if (e.RowIndex < 0 || e.Value is not string s) return;
        if (e.ColumnIndex == colBmCtGiaoVien.Index && s == "Chưa phân công")
            e.CellStyle!.ForeColor = Color.FromArgb(156, 92, 0);
    }

    #endregion
}
