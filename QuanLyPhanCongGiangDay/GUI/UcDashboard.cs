using QuanLyPhanCongGiangDay.BLL;
using QuanLyPhanCongGiangDay.DTO;

namespace QuanLyPhanCongGiangDay.GUI;

public partial class UcDashboard : UserControl
{
    private Phien? _phien;
    private DuLieuDashboard? _duLieuHienTai;
    private CancellationTokenSource? _huy;
    private bool _dangNapBoLoc, _daNapHocKy;

    public UcDashboard()
    {
        InitializeComponent();
        dgvBoMon.AutoGenerateColumns = dgvCanhBao.AutoGenerateColumns = false;
        ComboBoxTimKiemHelper.ChuanHoaTatCaComboBox(this);
        ApDungGiaoDien();
        cboHocKy.SelectedIndexChanged += async (_, _) =>
        {
            if (!_dangNapBoLoc && !ComboBoxTimKiemHelper.DangLoc(cboHocKy)) await TaiDashboardAsync();
        };
        btnTaiLai.Click += async (_, _) => await TaiDashboardAsync();
        btnPhanTichAi.Click += (_, _) => MoPhanTichAi();
        dgvCanhBao.CellFormatting += ToMauCanhBao;
    }

    internal void AnTieuDeChoTab()
    {
        lblTieuDe.Visible = false;
        khung.Padding = new Padding(0, 8, 0, 0);
    }

    internal async Task MoAsync(Phien phien)
    {
        bool doiPhien = _phien?.MaND != phien.MaND;
        _phien = phien;
        await TaiDashboardAsync(napHocKy: !_daNapHocKy || doiPhien);
    }

    private async Task TaiDashboardAsync(bool napHocKy = false)
    {
        if (_phien == null) return;
        _huy?.Cancel();
        _huy?.Dispose();
        var cts = new CancellationTokenSource();
        _huy = cts;
        lblBao.Text = "Đang tải tổng quan đào tạo...";
        try
        {
            bool canHocKy = napHocKy || cboHocKy.Items.Count == 0;
            string? maHk = canHocKy ? null : LayMaHocKyDangChon();

            Task<DuLieuLocThongKe>? tLoc = canHocKy ? ThongKeBLL.ChonDuLieu(_phien, cts.Token) : null;
            var tDash = ThongKeBLL.LayDashboard(_phien, maHk, cts.Token);
            if (tLoc != null) await Task.WhenAll(tLoc, tDash);
            else await tDash;

            if (IsDisposed || cts.IsCancellationRequested) return;
            if (tLoc != null)
            {
                NapHocKy(tLoc.Result.HocKy);
                _daNapHocKy = true;
            }
            HienDuLieu(tDash.Result);
        }
        catch (OperationCanceledException) { }
        catch (Exception ex) when (ex is UnauthorizedAccessException or ArgumentException or InvalidOperationException)
        {
            if (!IsDisposed) lblBao.Text = ex.Message;
        }
        catch (Exception)
        {
            if (!IsDisposed) lblBao.Text = "Không thể kết nối hoặc tải dữ liệu tổng quan từ SQL Server. Hãy kiểm tra kết nối và thử lại.";
        }
    }

    private void NapHocKy(List<LuaChonHocKy> ds)
    {
        string? maCu = LayMaHocKyDangChon();
        _dangNapBoLoc = true;
        try
        {
            var items = new List<LuaChonHocKy>(ds.Count + 1) { new("", "Tất cả học kỳ") };
            items.AddRange(ds);
            int idx = maCu == null ? -1 : items.FindIndex(x => x.MaHK == maCu);
            ComboBoxTimKiemHelper.GanNguonNhanh(cboHocKy, items, nameof(LuaChonHocKy.HienThi), nameof(LuaChonHocKy.MaHK),
                idx >= 0 ? idx : 0);
        }
        finally { _dangNapBoLoc = false; }
    }

    private string? LayMaHocKyDangChon()
        => cboHocKy.SelectedItem is LuaChonHocKy hk && !string.IsNullOrEmpty(hk.MaHK) ? hk.MaHK : null;

    private void HienDuLieu(DuLieuDashboard d)
    {
        _duLieuHienTai = d;
        var k = d.Kpi;
        lblKpiGvSo.Text = $"{k.TongGiaoVien} GV · {k.TongMonHoc} môn";
        lblKpiGvPhu.Text = $"{k.GiaoVienDangDay} GV đang giảng dạy";
        lblKpiLopSo.Text = $"{k.TongLopHocPhan} lớp";
        lblKpiLopPhu.Text = $"Đủ: {k.LopDuTiet} · Vượt: {k.LopVuotTiet} · Thiếu: {k.LopThieuTiet} · Chưa PC: {k.LopChuaPhanCong}";
        lblKpiTietSo.Text = $"{k.TongTietGiangChinh} / {k.TongTietYeuCau}";
        lblKpiTietPhu.Text = $"Trợ giảng: {k.TongTietTroGiang} tiết";

        int soCanhBao = k.LopChuaPhanCong + k.LopThieuTiet;
        lblKpiCbSo.Text = $"{soCanhBao} lớp";
        lblKpiCbSo.ForeColor = soCanhBao > 0 ? MilitaryTheme.Danger : MilitaryTheme.Primary;
        lblKpiCbPhu.Text = $"{k.LopChuaPhanCong} chưa phân công · {k.LopThieuTiet} thiếu tiết";

        decimal tyLe = k.TongTietYeuCau == 0 ? 0m
            : Math.Min(100m, Math.Round(k.TongTietGiangChinh * 100m / k.TongTietYeuCau, 1));
        lblTyLe.Text = $"Phủ giảng chính: {tyLe:0.0}%";
        prgTyLe.Value = Math.Clamp((int)Math.Round(tyLe), 0, 100);

        dgvBoMon.DataSource = d.TienDoTheoBoMon;
        dgvCanhBao.DataSource = d.LopThieuPhanCong;
        lblBao.Text = soCanhBao > 0
            ? $"Có {soCanhBao} lớp chưa đủ tiết giảng chính cần xử lý."
            : "Tất cả lớp học phần đang hoạt động đã đủ tiết giảng chính.";
        lblBao.ForeColor = soCanhBao > 0 ? MilitaryTheme.Danger : MilitaryTheme.Secondary;
    }

    private void ToMauCanhBao(object? sender, DataGridViewCellFormattingEventArgs e)
    {
        if (e.RowIndex < 0 || e.RowIndex >= dgvCanhBao.Rows.Count) return;
        if (dgvCanhBao.Rows[e.RowIndex].DataBoundItem is not LopCanhBao item) return;
        if (e.CellStyle == null) return;
        e.CellStyle.ForeColor = item.TrangThaiPhanCong == "Chưa phân công"
            ? MilitaryTheme.Danger
            : Color.FromArgb(148, 92, 12);
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            _huy?.Cancel();
            _huy?.Dispose();
        }
        base.Dispose(disposing);
    }

    private void MoPhanTichAi()
    {
        if (_phien == null) return;
        string hocKy = cboHocKy.Text;
        string tomTat = _duLieuHienTai == null
            ? "Chưa có dữ liệu tổng quan."
            : $"• Giáo viên: {_duLieuHienTai.Kpi.GiaoVienDangDay}/{_duLieuHienTai.Kpi.TongGiaoVien} đang giảng dạy\n" +
              $"• Lớp học phần: {_duLieuHienTai.Kpi.TongLopHocPhan} (Chưa phân công: {_duLieuHienTai.Kpi.LopChuaPhanCong}, Thiếu tiết: {_duLieuHienTai.Kpi.LopThieuTiet}, Đủ: {_duLieuHienTai.Kpi.LopDuTiet}, Vượt: {_duLieuHienTai.Kpi.LopVuotTiet})\n" +
              $"• Tiết giảng chính: {_duLieuHienTai.Kpi.TongTietGiangChinh}/{_duLieuHienTai.Kpi.TongTietYeuCau} · Trợ giảng: {_duLieuHienTai.Kpi.TongTietTroGiang}";

        using var dlg = new FrmPhanTichAi(_phien, new AiYeuCauPhanTichUi($"Dashboard · {hocKy}", tomTat));
        dlg.ShowDialog(FindForm());
    }

    private void ApDungGiaoDien()
    {
        MilitaryTheme.GanTrangThaiNut(btnTaiLai, MilitaryTheme.Secondary, Color.White);
        MilitaryTheme.GanTrangThaiNut(btnPhanTichAi, MilitaryTheme.Olive, Color.White);
        MilitaryTheme.ChuanHoaBang(dgvBoMon);
        MilitaryTheme.ChuanHoaBang(dgvCanhBao);
    }
}
