using QuanLyPhanCongGiangDay.BLL;
using QuanLyPhanCongGiangDay.DTO;

namespace QuanLyPhanCongGiangDay.GUI;

public partial class UcPhanCongGiangDay
{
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

        using var dlg = new Form
        {
            Text = $"Phân công giảng viên · {ct.MaMH} - {ct.TenMH}",
            ClientSize = new Size(470, 260),
            FormBorderStyle = FormBorderStyle.FixedDialog,
            MaximizeBox = false,
            MinimizeBox = false,
            StartPosition = FormStartPosition.CenterParent,
            Font = new Font("Segoe UI", 9.5F)
        };
        var cboGv = new ComboBox { Left = 130, Top = 18, Width = 315, DropDownStyle = ComboBoxStyle.DropDownList, DisplayMember = "HienThi", ValueMember = "MaGV", DataSource = dsGv };
        if (!string.IsNullOrEmpty(ct.MaGV)) cboGv.SelectedValue = ct.MaGV;
        var cboVt = new ComboBox { Left = 130, Top = 56, Width = 170, DropDownStyle = ComboBoxStyle.DropDownList };
        cboVt.Items.AddRange(["Giảng chính", "Trợ giảng"]);
        cboVt.SelectedItem = string.IsNullOrEmpty(ct.VaiTro) ? "Giảng chính" : ct.VaiTro;
        var nudTiet = new NumericUpDown { Left = 130, Top = 94, Width = 110, Minimum = 1, Maximum = 500, Value = ct.SoTietPhanCong > 0 ? ct.SoTietPhanCong : ct.SoTietMon };
        var txtGc = new TextBox { Left = 130, Top = 132, Width = 315, MaxLength = 200, Text = ct.GhiChu };
        var chkThemMoi = new CheckBox { Left = 130, Top = 166, Width = 315, Text = "Thêm thành dòng GV mới cho cùng môn học này", Checked = false, Enabled = !string.IsNullOrEmpty(ct.MaGV) };
        var btnLuu = new Button { Left = 265, Top = 206, Width = 90, Height = 32, Text = "Lưu", DialogResult = DialogResult.OK };
        var btnThoat = new Button { Left = 365, Top = 206, Width = 80, Height = 32, Text = "Hủy", DialogResult = DialogResult.Cancel };
        MilitaryTheme.GanTrangThaiNut(btnLuu, MilitaryTheme.Primary, Color.White);
        MilitaryTheme.GanTrangThaiNut(btnThoat, Color.White, MilitaryTheme.Primary);
        dlg.BackColor = MilitaryTheme.Nen;

        dlg.Controls.AddRange([
            new Label { Left = 16, Top = 22, Width = 110, Text = "Giảng viên:" }, cboGv,
            new Label { Left = 16, Top = 60, Width = 110, Text = "Vai trò:" }, cboVt,
            new Label { Left = 16, Top = 98, Width = 110, Text = "Số tiết PC:" }, nudTiet,
            new Label { Left = 16, Top = 136, Width = 110, Text = "Ghi chú:" }, txtGc,
            chkThemMoi, btnLuu, btnThoat
        ]);
        dlg.AcceptButton = btnLuu;
        dlg.CancelButton = btnThoat;
        AntdMilitaryDesignSystem.NangCapManHinh(dlg);
        ComboBoxTimKiemHelper.ChuanHoaTatCaComboBox(dlg);
        if (dlg.ShowDialog(this) != DialogResult.OK) return;

        string maGv = cboGv.SelectedValue as string ?? "";
        string vaiTro = cboVt.Text;
        int soTiet = (int)nudTiet.Value;
        string hanhDong = chkThemMoi.Checked ? "ThemDong" : "CapNhat";

        await BmThucHienAsync(async () =>
        {
            var kq = await PhieuPhanCongBLL.BoMonPhanCongAsync(_phien, p.MaPhieu, ct.MaCT, ct.MaMH, ct.SoTietMon, maGv, vaiTro, soTiet, txtGc.Text, hanhDong);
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

        using var dlg = new Form
        {
            Text = "Nộp phiếu lên Khoa",
            ClientSize = new Size(460, 175),
            FormBorderStyle = FormBorderStyle.FixedDialog,
            MaximizeBox = false,
            MinimizeBox = false,
            StartPosition = FormStartPosition.CenterParent,
            Font = new Font("Segoe UI", 9.5F),
            BackColor = MilitaryTheme.Nen
        };
        var txt = new TextBox { Left = 16, Top = 42, Width = 428, Height = 64, Multiline = true, MaxLength = 300, Text = p.GhiChu };
        var btnOk = new Button { Left = 270, Top = 122, Width = 85, Height = 32, Text = "Nộp Khoa", DialogResult = DialogResult.OK };
        var btnHuy = new Button { Left = 364, Top = 122, Width = 80, Height = 32, Text = "Hủy", DialogResult = DialogResult.Cancel };
        MilitaryTheme.GanTrangThaiNut(btnOk, MilitaryTheme.Primary, Color.White);
        MilitaryTheme.GanTrangThaiNut(btnHuy, Color.White, MilitaryTheme.Primary);
        dlg.Controls.AddRange([new Label { Left = 16, Top = 14, Width = 428, Text = "Ghi chú gửi Khoa (không bắt buộc):", ForeColor = MilitaryTheme.Primary }, txt, btnOk, btnHuy]);
        dlg.AcceptButton = btnOk;
        dlg.CancelButton = btnHuy;
        AntdMilitaryDesignSystem.NangCapManHinh(dlg);
        if (dlg.ShowDialog(this) != DialogResult.OK) return;

        await BmThucHienAsync(async () =>
        {
            await PhieuPhanCongBLL.BoMonNopKhoaAsync(_phien, p.MaPhieu, txt.Text.Trim());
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
}
