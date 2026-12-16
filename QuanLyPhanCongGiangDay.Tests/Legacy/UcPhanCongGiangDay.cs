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
        int tongDaPc = lop.TietGiangChinh + lop.TietTroGiang;
        if (lop.TrangThaiLop != "Đang mở")
        {
            lblTienDo.Text = $"Lớp {lop.MaLHP} ({lop.TenMH}) · [{lop.TrangThaiLop}]";
            lblTienDo.ForeColor = MilitaryTheme.Danger;
            prgTienDo.Value = lop.SoTietYeuCau <= 0 ? 0 : (int)Math.Clamp(tongDaPc * 100L / lop.SoTietYeuCau, 0, 100);
            return;
        }
        lblTienDo.Text = $"Lớp {lop.MaLHP} ({lop.TenMH}) · Đã PC: {tongDaPc}/{lop.SoTietYeuCau} (GC: {lop.TietGiangChinh}, TG: {lop.TietTroGiang}) · Còn thiếu: {lop.SoTietConLai} ({lop.TrangThaiPhanCong})";
        lblTienDo.ForeColor = tongDaPc > lop.SoTietYeuCau ? MilitaryTheme.Danger : MilitaryTheme.Primary;
        prgTienDo.Value = lop.SoTietYeuCau <= 0 ? 0 : (int)Math.Clamp(tongDaPc * 100L / lop.SoTietYeuCau, 0, 100);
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
}
