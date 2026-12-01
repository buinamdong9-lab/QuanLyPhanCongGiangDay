using QuanLyPhanCongGiangDay.BLL;
using QuanLyPhanCongGiangDay.DTO;

namespace QuanLyPhanCongGiangDay.GUI;

public partial class UcThoiKhoaBieu : UserControl
{
    private Phien? _phien;
    private readonly CancellationTokenSource _huy = new();
    private readonly Dictionary<(int, int), List<BuoiThoiKhoaBieu>> _oTuan = new();
    private List<BuoiThoiKhoaBieu> _danhSach = [];
    private List<LuaChonTkb> _tatCaLcn = [];
    private bool _dangNapLoc, _tamDungTaiNgay;
    internal event EventHandler<string>? TrangThaiKetNoi;

    public UcThoiKhoaBieu()
    {
        InitializeComponent();
        dgvLich.AutoGenerateColumns = false;
    }

    internal async Task MoAsync(Phien phien)
    {
        _phien = phien;
        btnThemLich.Visible = LichBLL.CoQuyen(phien);
        lblPhamVi.Text = phien.VaiTro switch
        {
            "Giảng viên" => "Lịch của các lớp bạn được phân công",
            "Trưởng khoa" => "Lịch các môn học thuộc khoa của bạn",
            _ => "Lịch các lớp học phần toàn học viện"
        };
        await NapBoLocAsync();
        if (!_huy.IsCancellationRequested && !IsDisposed) await TaiLichAsync();
    }

    internal void XemDanhSach(bool danhSach)
    {
        dgvTuan.Visible = !danhSach;
        dgvLich.Visible = danhSach;
        lblTieuDe.Text = danhSach ? "Danh sách buổi học" : "Thời khóa biểu";
    }

    internal void HuyTai() => _huy.Cancel();
    private static string? TuyChon(ComboBox cbo) => cbo.SelectedValue is string s && !string.IsNullOrWhiteSpace(s) ? s : null;

    private async Task NapBoLocAsync()
    {
        if (_phien == null) return;
        _dangNapLoc = true;
        try
        {
            var dl = await LichBLL.ChonDuLieuThoiKhoaBieu(_phien, _huy.Token);
            if (_huy.IsCancellationRequested || IsDisposed) return;

            var hk = new List<LuaChonHocKyLich> { new("", "Tất cả học kỳ", DateTime.Today, DateTime.Today) };
            hk.AddRange(dl.HocKy);
            cboLocHocKy.DataSource = hk;
            cboLocHocKy.SelectedIndex = 0;

            _tatCaLcn = dl.LopChuyenNganh;
            XuatMauTkbHocVien.GanLoc(cboLocKhoaHoc, "Tất cả khóa", dl.KhoaHoc);
            XuatMauTkbHocVien.GanLoc(cboLocPhong, "Tất cả phòng", dl.PhongHoc);
            XuatMauTkbHocVien.GanLoc(cboLocLhp, "Tất cả lớp HP", dl.LopHocPhan);
            XuatMauTkbHocVien.NapLcnTheoKhoa(cboLocLcn, _tatCaLcn, null);

            if (_phien.VaiTro == "Giảng viên")
            {
                cboLocGiaoVien.DataSource = dl.GiaoVien.Count > 0
                    ? dl.GiaoVien
                    : [new LuaChonTkb("", "(Chưa liên kết giáo viên)")];
                cboLocGiaoVien.SelectedIndex = 0;
                cboLocGiaoVien.Enabled = false;
            }
            else
            {
                XuatMauTkbHocVien.GanLoc(cboLocGiaoVien, "Tất cả giáo viên", dl.GiaoVien);
                cboLocGiaoVien.Enabled = true;
            }
            XuatMauTkbHocVien.NapCheDoKip(cboCaMau);
        }
        catch (OperationCanceledException) when (_huy.IsCancellationRequested) { }
        catch (Exception) when (!IsDisposed) { TrangThaiKetNoi?.Invoke(this, "SQL Server · Lỗi tải bộ lọc"); }
        finally { _dangNapLoc = false; }
    }

    private async Task TaiLichAsync()
    {
        if (_phien == null || !pnlTuan.Enabled) return;
        pnlTuan.Enabled = pnlLoc.Enabled = false;
        DateTime dau = DaoTao.DauTuan(dtpNgay.Value);
        dgvTuan.Rows.Clear();
        _oTuan.Clear();
        lblTrangThai.Text = "Đang tải lịch…";
        try
        {
            string? maHk = TuyChon(cboLocHocKy), locKhoa = TuyChon(cboLocKhoaHoc);
            string? locGv = _phien.VaiTro == "Giảng viên" ? null : TuyChon(cboLocGiaoVien);
            _danhSach = await LichBLL.LayThoiKhoaBieuTuan(_phien, dau,
                maHk, locGv, TuyChon(cboLocPhong), TuyChon(cboLocLhp), TuyChon(cboLocLcn), locKhoa, _huy.Token);
            if (_huy.IsCancellationRequested || IsDisposed) return;

            var hienThi = XuatMauTkbHocVien.LocBuoiTuanTheoKip(_danhSach, XuatMauTkbHocVien.DocCaMau(cboCaMau), locKhoa, maHk);
            dgvLich.DataSource = hienThi;
            XuatMauTkbHocVien.HienLuoiTuan(dgvTuan, _oTuan, dau, hienThi);
            string soBuoi = hienThi.Count == 0 ? "Chưa có buổi học khớp bộ lọc" : $"{hienThi.Count} buổi học";
            lblTrangThai.Text = $"{dau:dd/MM} – {dau.AddDays(6):dd/MM/yyyy}   ·   {soBuoi}";
            lblChiTiet.Text = XuatMauTkbHocVien.ThongBaoChiTiet(hienThi, locKhoa, maHk);
            TrangThaiKetNoi?.Invoke(this, "SQL Server · Đã tải dữ liệu");
        }
        catch (OperationCanceledException) when (_huy.IsCancellationRequested) { return; }
        catch (UnauthorizedAccessException ex)
        {
            if (_huy.IsCancellationRequested || IsDisposed) return;
            lblTrangThai.Text = ex.Message;
            lblChiTiet.Text = ex.Message;
        }
        catch (Exception)
        {
            if (_huy.IsCancellationRequested || IsDisposed) return;
            lblTrangThai.Text = "Không tải được lịch. Kiểm tra kết nối rồi chọn Tải lại.";
            TrangThaiKetNoi?.Invoke(this, "SQL Server · Lỗi tải dữ liệu");
        }
        finally
        {
            if (!IsDisposed) pnlTuan.Enabled = pnlLoc.Enabled = true;
        }
    }

    private void HienChiTiet(List<BuoiThoiKhoaBieu>? muc)
    {
        if (muc == null || muc.Count == 0)
        {
            lblChiTiet.Text = _phien != null && LichBLL.CoQuyen(_phien)
                ? "Ô trống · Nhấp đúp để thêm buổi giảng mới."
                : "Ô trống · Không có buổi học vào khung tiết này.";
            return;
        }
        var dong = new List<string>(muc.Count);
        foreach (var b in muc)
        {
            string lcn = string.IsNullOrEmpty(b.LopChuyenNganh) ? "Chưa ghép" : b.LopChuyenNganh;
            string gv = string.IsNullOrEmpty(b.GiaoVien) ? "Chưa phân công" : b.GiaoVien;
            dong.Add($"#{b.MaLich} · {b.NgayHoc:dd/MM/yyyy} (tiết {b.TietBatDau}–{b.TietKetThuc}) · {b.MaLHP} ({b.TenMH}) · Phòng {b.MaPhong} · GV: {gv} · Lớp CN: {lcn} · {b.TrangThai}");
        }
        lblChiTiet.Text = string.Join("  |  ", dong);
    }

    private void O_TuanClick(object? sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex < 0 || e.ColumnIndex < 1) return;
        _oTuan.TryGetValue((e.RowIndex, e.ColumnIndex), out var muc);
        HienChiTiet(muc);
    }

    private void ChonBuoiDanhSach(object? sender, EventArgs e)
    {
        if (dgvLich.CurrentRow?.DataBoundItem is BuoiThoiKhoaBieu b) HienChiTiet([b]);
    }

    private async void O_TuanDoubleClick(object? sender, DataGridViewCellEventArgs e)
    {
        if (_phien == null || !LichBLL.CoQuyen(_phien) || e.RowIndex < 0 || e.ColumnIndex < 1) return;
        _oTuan.TryGetValue((e.RowIndex, e.ColumnIndex), out var muc);
        await MoHopThoaiLichAsync(muc is { Count: 1 } ? muc[0].MaLich : null, DaoTao.DauTuan(dtpNgay.Value).AddDays(e.ColumnIndex - 1), e.RowIndex + 1);
    }

    private async void ThemSuaLich_Click(object? sender, EventArgs e)
    {
        int? maSua = dgvLich.Visible && dgvLich.CurrentRow?.DataBoundItem is BuoiThoiKhoaBieu b ? b.MaLich : null;
        await MoHopThoaiLichAsync(maSua, dtpNgay.Value.Date, 1);
    }

    private async Task MoHopThoaiLichAsync(int? maLichSua, DateTime ngay, int tiet)
    {
        if (_phien == null || !LichBLL.CoQuyen(_phien) || !pnlTuan.Enabled) return;
        try
        {
            var dl = await LichBLL.ChonDuLieu(_phien);
            LichGiangDay? banGoc = maLichSua.HasValue ? await LichBLL.LayTheoMa(_phien, maLichSua.Value) : null;
            if (IsDisposed) return;
            using var frm = new FrmThemLichGiangDay(_phien, dl, banGoc, ngay, tiet);
            if (frm.ShowDialog(this) == DialogResult.OK && !IsDisposed) await TaiLichAsync();
        }
        catch (Exception) when (!IsDisposed) { lblChiTiet.Text = "Không mở được hộp thoại lập lịch."; }
    }

    private void LocHocKy_Changed(object? sender, EventArgs e)
    {
        if (_dangNapLoc || cboLocHocKy.SelectedItem is not LuaChonHocKyLich hk || string.IsNullOrEmpty(hk.MaHK)) return;
        DateTime cur = dtpNgay.Value.Date;
        if (cur < hk.NgayBatDau.Date || cur > hk.NgayKetThuc.Date)
        {
            _tamDungTaiNgay = true;
            dtpNgay.Value = hk.NgayBatDau;
            _tamDungTaiNgay = false;
        }
    }

    private async void LocKhoaHoc_Changed(object? sender, EventArgs e)
    {
        if (_dangNapLoc) return;
        _dangNapLoc = true;
        XuatMauTkbHocVien.NapLcnTheoKhoa(cboLocLcn, _tatCaLcn, TuyChon(cboLocKhoaHoc));
        _dangNapLoc = false;
        await TaiLichAsync();
    }

    private async void CaMau_Changed(object? sender, EventArgs e)
    {
        if (!_dangNapLoc && _phien != null) await TaiLichAsync();
    }

    private async void XoaLoc_Click(object? sender, EventArgs e)
    {
        _dangNapLoc = true;
        cboLocHocKy.SelectedIndex = 0;
        cboLocKhoaHoc.SelectedIndex = 0;
        if (_phien?.VaiTro != "Giảng viên") cboLocGiaoVien.SelectedIndex = 0;
        cboLocPhong.SelectedIndex = cboLocLhp.SelectedIndex = 0;
        XuatMauTkbHocVien.NapLcnTheoKhoa(cboLocLcn, _tatCaLcn, null);
        cboCaMau.SelectedIndex = 0;
        _dangNapLoc = false;
        await TaiLichAsync();
    }

    private async void TaiLich_Click(object? sender, EventArgs e) { if (!_tamDungTaiNgay) await TaiLichAsync(); }
    private void Truoc_Click(object? sender, EventArgs e) => DoiTuan(-7);
    private void Sau_Click(object? sender, EventArgs e) => DoiTuan(7);
    private void Nay_Click(object? sender, EventArgs e) => dtpNgay.Value = DateTime.Today;
    private void XuatExcel_Click(object? sender, EventArgs e) => XuatHoacIn(true);
    private void In_Click(object? sender, EventArgs e) => XuatHoacIn(false);
    private async void XemMauHv_Click(object? sender, EventArgs e) => await XuatMauHocVienAsync(false);
    private async void XuatPdfHv_Click(object? sender, EventArgs e) => await XuatMauHocVienAsync(true);

    private void XuatHoacIn(bool xuatExcel)
    {
        try
        {
            string loc = string.IsNullOrEmpty(cboLocHocKy.Text) ? "" : cboLocHocKy.Text;
            string? path = BaoCaoXuatInHelper.XuatHoacInThoiKhoaBieu(this, _danhSach, DaoTao.DauTuan(dtpNgay.Value), loc, xuatExcel);
            if (!string.IsNullOrEmpty(path)) lblChiTiet.Text = $"Đã xuất thời khóa biểu ra tệp: {path}";
        }
        catch (Exception ex) when (ex is InvalidOperationException or IOException) { lblChiTiet.Text = ex.Message; }
    }

    private async Task XuatMauHocVienAsync(bool xuatPdf)
    {
        if (_phien == null || !pnlLoc.Enabled) return;
        pnlTuan.Enabled = pnlLoc.Enabled = false;
        try
        {
            string maHk = XuatMauTkbHocVien.TimMaHocKy(TuyChon(cboLocHocKy), cboLocHocKy.DataSource, dtpNgay.Value);
            string? locKhoa = TuyChon(cboLocKhoaHoc);
            string? locGv = _phien.VaiTro == "Giảng viên" ? null : TuyChon(cboLocGiaoVien);
            var dl = await MauTkbBLL.LayDuLieuAsync(_phien, maHk, TuyChon(cboLocLcn), locGv, TuyChon(cboLocPhong), TuyChon(cboLocLhp), locKhoa, _huy.Token);
            if (_huy.IsCancellationRequested || IsDisposed) return;
            var ca = XuatMauTkbHocVien.DocCaMau(cboCaMau);
            int soTrang = XuatMauTkbHocVien.DemTrangIn(dl, ca);
            if (xuatPdf)
            {
                string? path = XuatMauTkbHocVien.ChonVaXuatPdf(this, dl, ca, _phien.TenDangNhap, locKhoa);
                if (!string.IsNullOrEmpty(path)) lblChiTiet.Text = $"Đã xuất {soTrang} trang TKB ({dl.DanhSachLop.Count} lớp) ra PDF: {path}";
            }
            else
            {
                XuatMauTkbHocVien.XemTruocVaIn(this, dl, ca, _phien.TenDangNhap);
                lblChiTiet.Text = $"Đã dựng bản xem trước {soTrang} trang TKB ({dl.DanhSachLop.Count} lớp, {dl.TenHK} - {dl.NamHoc}).";
            }
        }
        catch (OperationCanceledException) when (_huy.IsCancellationRequested) { }
        catch (Exception ex) when (ex is InvalidOperationException or IOException or UnauthorizedAccessException or ArgumentException)
        {
            if (!IsDisposed) lblChiTiet.Text = ex.Message;
        }
        finally { if (!IsDisposed) pnlTuan.Enabled = pnlLoc.Enabled = true; }
    }

    private void DoiTuan(int soNgay)
    {
        DateTime ngay = dtpNgay.Value.Date.AddDays(soNgay);
        if (ngay >= dtpNgay.MinDate && ngay <= dtpNgay.MaxDate) dtpNgay.Value = ngay;
    }
}
