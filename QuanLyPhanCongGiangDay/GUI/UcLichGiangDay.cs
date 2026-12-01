using QuanLyPhanCongGiangDay.BLL;
using QuanLyPhanCongGiangDay.DTO;

namespace QuanLyPhanCongGiangDay.GUI;

public partial class UcLichGiangDay : UserControl
{
    private Phien? _phien;
    private DuLieuLich? _duLieu;
    private long _trang = 1, _cuoi = 1;
    private string _tim = "";
    private string? _locHk, _locPhong, _locTrangThai;
    private bool _ban, _xemTuan, _dangKhoiTao;

    public UcLichGiangDay()
    {
        InitializeComponent();
        dgvDanhSach.AutoGenerateColumns = false;
        _dangKhoiTao = true;
        cboLocTrangThai.SelectedIndex = 0;
        cboCo.SelectedIndex = 1;
        dtpTuan.Value = DateTime.Today;
        _dangKhoiTao = false;
        CapNhatNut();
    }

    internal async Task MoAsync(Phien phien)
    {
        _phien = phien;
        await ThucHien(TaiLai);
    }

    private LichGiangDay? BuoiChon => dgvDanhSach.CurrentRow?.DataBoundItem as LichGiangDay;
    private static string? TuyChon(string s) => string.IsNullOrWhiteSpace(s) ? null : s.Trim();

    private static void GanLoc<T>(ComboBox cbo, List<T> ds, ref string? giaTri)
    {
        cbo.DataSource = ds;
        cbo.SelectedValue = giaTri ?? "";
        if (cbo.SelectedIndex < 0) { cbo.SelectedIndex = 0; giaTri = null; }
    }

    private async Task TaiLai()
    {
        _duLieu = await LichBLL.ChonDuLieu(_phien!);
        if (IsDisposed) return;
        _dangKhoiTao = true;
        try
        {
            var hk = new List<LuaChonHocKyLich> { new("", "Tất cả học kỳ", DateTime.Today, DateTime.Today) };
            hk.AddRange(_duLieu.HocKy);
            GanLoc(cboLocHocKy, hk, ref _locHk);
            var ph = new List<LuaChonPhongLich> { new("", "Tất cả phòng", 0, "") };
            ph.AddRange(_duLieu.PhongHoc);
            GanLoc(cboLocPhong, ph, ref _locPhong);
        }
        finally { _dangKhoiTao = false; }
        await Tai(_trang);
    }

    private async Task Tai(long trang, int? chonMaLich = null)
    {
        DateTime? tu = chkTheoTuan.Checked ? DaoTao.DauTuan(dtpTuan.Value) : null;
        DateTime? den = tu?.AddDays(6);
        int co = _xemTuan ? 100 : int.Parse(cboCo.Text);
        var kq = await LichBLL.LayTrang(_phien!, _tim, _locHk, _locPhong, _locTrangThai, tu, den, trang, co);
        if (IsDisposed) return;
        _trang = kq.Trang;
        _cuoi = kq.Tong == 0 ? 1 : (kq.Tong - 1) / co + 1;
        dgvDanhSach.DataSource = kq.DanhSach;
        ChonTheoMaLich(chonMaLich);
        HienLuoiTuan(DaoTao.DauTuan(dtpTuan.Value), kq.DanhSach);
        lblTrang.Text = $"Trang {_trang}/{_cuoi} · {kq.Tong} buổi học";
        lblBao.Text = kq.Tong == 0 ? "Không có buổi giảng dạy phù hợp." : "";
    }

    private void ChonTheoMaLich(int? maLich)
    {
        if (!maLich.HasValue) return;
        for (int i = 0; i < dgvDanhSach.Rows.Count; i++)
            if (dgvDanhSach.Rows[i].DataBoundItem is LichGiangDay l && l.MaLich == maLich.Value)
            { dgvDanhSach.CurrentCell = dgvDanhSach.Rows[i].Cells[0]; return; }
    }

    private void HienLuoiTuan(DateTime dau, List<LichGiangDay> ds)
    {
        dgvTuan.Rows.Clear();
        string[] thu = ["Thứ hai", "Thứ ba", "Thứ tư", "Thứ năm", "Thứ sáu", "Thứ bảy", "Chủ nhật"];
        for (int i = 0; i < 7; i++) dgvTuan.Columns[i + 1].HeaderText = $"{thu[i]}\n{dau.AddDays(i):dd/MM}";
        for (int tiet = 1; tiet <= 12; tiet++) dgvTuan.Rows.Add(tiet.ToString());
        foreach (var b in ds)
        {
            int cot = (b.NgayHoc.Date - dau.Date).Days + 1;
            if (cot is < 1 or > 7) continue;
            string gv = string.IsNullOrEmpty(b.GiaoVienPhanCong) ? "" : $"\n{b.GiaoVienPhanCong}";
            string nd = $"{b.TenMH} · {b.MaPhong}\n{b.MaLHP} · {b.TrangThai}{gv}";
            for (int t = b.TietBatDau; t <= b.TietKetThuc; t++)
            {
                var o = dgvTuan.Rows[t - 1].Cells[cot];
                o.Value = o.Value == null ? nd : $"{o.Value}\n\n{nd}";
            }
        }
        dgvTuan.ClearSelection();
    }

    private void CapNhatNut()
    {
        bool coBuoi = BuoiChon != null;
        btnThem.Enabled = _duLieu != null;
        btnSua.Enabled = !_xemTuan && coBuoi;
        btnHuy.Enabled = !_xemTuan && coBuoi && BuoiChon?.TrangThai != "Nghỉ";
        btnTruocTuan.Enabled = btnSauTuan.Enabled = btnTuanNay.Enabled = dtpTuan.Enabled = chkTheoTuan.Checked;
        btnDau.Enabled = btnTruoc.Enabled = _trang > 1;
        btnSau.Enabled = btnCuoi.Enabled = _trang < _cuoi;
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

    private async Task MoHopThoaiAsync(LichGiangDay? banGoc, DateTime? ngayMacDinh = null, int tietMacDinh = 1)
    {
        if (_phien == null || _duLieu == null) return;
        using var frm = new FrmThemLichGiangDay(_phien, _duLieu, banGoc, ngayMacDinh, tietMacDinh);
        if (frm.ShowDialog(this) != DialogResult.OK) return;
        int ma = frm.MaLichDaLuu;
        await ThucHien(async () =>
        {
            await Tai(_trang, ma);
            if (!IsDisposed) lblBao.Text = banGoc == null ? $"Đã thêm buổi học #{ma}." : $"Đã cập nhật buổi học #{ma}.";
        });
    }

    private void ChonBuoi(object? sender, EventArgs e) { if (!_ban) CapNhatNut(); }

    private async void Them_Click(object? sender, EventArgs e) =>
        await MoHopThoaiAsync(null, chkTheoTuan.Checked ? dtpTuan.Value.Date : DateTime.Today);

    private async void Sua_Click(object? sender, EventArgs e)
    {
        var chon = BuoiChon;
        if (chon == null || _phien == null) return;
        LichGiangDay? moiNhat = null;
        await ThucHien(async () =>
        {
            moiNhat = await LichBLL.LayTheoMa(_phien, chon.MaLich)
                ?? throw new InvalidOperationException("Buổi học đã bị xóa. Hãy làm mới danh sách.");
        });
        if (moiNhat != null && !IsDisposed) await MoHopThoaiAsync(moiNhat);
    }

    private async void Huy_Click(object? sender, EventArgs e)
    {
        var chon = BuoiChon;
        if (chon == null || chon.TrangThai == "Nghỉ") return;
        if (MessageBox.Show(this, $"Hủy buổi học #{chon.MaLich} ({chon.MaLHP}, {chon.NgayHoc:dd/MM/yyyy}, tiết {chon.TietBatDau}-{chon.TietKetThuc}) sang trạng thái Nghỉ?",
            "Xác nhận hủy buổi học", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) != DialogResult.Yes) return;
        await ThucHien(async () =>
        {
            var moiNhat = await LichBLL.LayTheoMa(_phien!, chon.MaLich)
                ?? throw new InvalidOperationException("Buổi học đã bị xóa. Hãy làm mới danh sách.");
            await LichBLL.Huy(_phien!, moiNhat);
            await Tai(_trang, chon.MaLich);
            if (!IsDisposed) lblBao.Text = $"Đã chuyển buổi học #{chon.MaLich} sang trạng thái Nghỉ.";
        });
    }

    private async void CheDo_Click(object? sender, EventArgs e)
    {
        _xemTuan = !_xemTuan;
        dgvTuan.Visible = _xemTuan;
        dgvDanhSach.Visible = !_xemTuan;
        btnCheDo.Text = _xemTuan ? "Xem danh sách" : "Xem lưới tuần";
        if (_xemTuan && !chkTheoTuan.Checked) chkTheoTuan.Checked = true;
        else await ThucHien(() => Tai(1));
    }

    private async void LuoiTuan_DoubleClick(object? sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex < 0 || e.ColumnIndex < 1) return;
        DateTime ngay = DaoTao.DauTuan(dtpTuan.Value).AddDays(e.ColumnIndex - 1);
        await MoHopThoaiAsync(null, ngay, e.RowIndex + 1);
    }

    private async void LocTuan_Changed(object? sender, EventArgs e)
    {
        CapNhatNut();
        if (!_dangKhoiTao) await ThucHien(() => Tai(1));
    }

    private async void NgayTuan_Changed(object? sender, EventArgs e)
    {
        if (!_dangKhoiTao && chkTheoTuan.Checked) await ThucHien(() => Tai(1));
    }

    private void DoiTuan_Click(object? sender, EventArgs e) => dtpTuan.Value = dtpTuan.Value.Date.AddDays(sender == btnSauTuan ? 7 : -7);
    private void TuanNay_Click(object? sender, EventArgs e) => dtpTuan.Value = DateTime.Today;

    private async void Tim_Click(object? sender, EventArgs e)
    {
        _tim = txtTim.Text.Trim();
        _locHk = TuyChon(cboLocHocKy.SelectedValue as string ?? "");
        _locPhong = TuyChon(cboLocPhong.SelectedValue as string ?? "");
        _locTrangThai = cboLocTrangThai.SelectedIndex > 0 ? cboLocTrangThai.Text : null;
        await ThucHien(() => Tai(1));
    }

    private void Tim_KeyDown(object? sender, KeyEventArgs e)
    {
        if (e.KeyCode == Keys.Enter) { e.SuppressKeyPress = true; btnTim.PerformClick(); }
    }

    private async void Moi_Click(object? sender, EventArgs e) => await ThucHien(TaiLai);
    private async void CoTrang_Changed(object? sender, EventArgs e) { if (!_dangKhoiTao) await ThucHien(() => Tai(1)); }

    private async void Trang_Click(object? sender, EventArgs e)
    {
        long trang = sender == btnDau ? 1 : sender == btnCuoi ? _cuoi : sender == btnSau ? _trang + 1 : _trang - 1;
        await ThucHien(() => Tai(trang));
    }
}
