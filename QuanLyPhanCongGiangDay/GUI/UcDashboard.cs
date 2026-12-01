using QuanLyPhanCongGiangDay.BLL;
using QuanLyPhanCongGiangDay.DTO;

namespace QuanLyPhanCongGiangDay.GUI;

public partial class UcDashboard : UserControl
{
    private Phien? _phien;
    private CancellationTokenSource? _huy;
    private bool _dangNapBoLoc;

    public UcDashboard()
    {
        InitializeComponent();
        dgvBoMon.AutoGenerateColumns = dgvCanhBao.AutoGenerateColumns = false;
        ApDungGiaoDien();
        cboHocKy.SelectedIndexChanged += async (_, _) =>
        {
            if (!_dangNapBoLoc) await TaiDashboardAsync();
        };
        btnTaiLai.Click += async (_, _) => await TaiDashboardAsync();
        dgvCanhBao.CellFormatting += ToMauCanhBao;
    }

    internal async Task MoAsync(Phien phien)
    {
        _phien = phien;
        await TaiDashboardAsync(napHocKy: true);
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
            if (napHocKy || cboHocKy.Items.Count == 0)
            {
                var boLoc = await ThongKeBLL.ChonDuLieu(_phien, cts.Token);
                if (IsDisposed || cts.IsCancellationRequested) return;
                NapHocKy(boLoc.HocKy);
            }
            string? maHk = LayMaHocKyDangChon();
            var duLieu = await ThongKeBLL.LayDashboard(_phien, maHk, cts.Token);
            if (IsDisposed || cts.IsCancellationRequested) return;
            HienDuLieu(duLieu);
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
            var items = new List<LuaChonHocKy> { new("", "Tất cả học kỳ") };
            items.AddRange(ds);
            cboHocKy.DataSource = null;
            cboHocKy.DisplayMember = nameof(LuaChonHocKy.HienThi);
            cboHocKy.ValueMember = nameof(LuaChonHocKy.MaHK);
            cboHocKy.DataSource = items;
            int idx = maCu == null ? -1 : items.FindIndex(x => x.MaHK == maCu);
            cboHocKy.SelectedIndex = idx >= 0 ? idx : 0;
        }
        finally { _dangNapBoLoc = false; }
    }

    private string? LayMaHocKyDangChon()
        => cboHocKy.SelectedItem is LuaChonHocKy hk && !string.IsNullOrEmpty(hk.MaHK) ? hk.MaHK : null;

    private void HienDuLieu(DuLieuDashboard d)
    {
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

    private void ApDungGiaoDien()
    {
        MilitaryTheme.GanTrangThaiNut(btnTaiLai, MilitaryTheme.Secondary, Color.White);
        MilitaryTheme.ChuanHoaBang(dgvBoMon);
        MilitaryTheme.ChuanHoaBang(dgvCanhBao);
    }
}
