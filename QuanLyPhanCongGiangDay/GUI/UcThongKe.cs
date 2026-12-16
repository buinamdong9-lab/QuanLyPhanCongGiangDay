using QuanLyPhanCongGiangDay.BLL;
using QuanLyPhanCongGiangDay.DTO;

namespace QuanLyPhanCongGiangDay.GUI;

public partial class UcThongKe : UserControl
{
    private Phien? _phien;
    private CancellationTokenSource? _huy;
    private List<LuaChonBoMonPc> _tatCaBoMon = new();
    private List<KhoiLuongNhom> _theoBoMon = new();
    private readonly ToolTip _goiY = new();
    private string? _mucTooltip;
    private string _loaiBaoCao = "TongQuan";
    private long _trang = 1, _cuoi = 1;
    private bool _dangNapBoLoc, _daNapBoLoc;

    private readonly Func<Phien, string?, CancellationToken, Task<List<TongHopHocKy>>> _layTongHop;

    public UcThongKe() : this(ThongKeBLL.LayTongHopHocKy) { }

    internal UcThongKe(Func<Phien, string?, CancellationToken, Task<List<TongHopHocKy>>> layTongHop)
    {
        _layTongHop = layTongHop;
        InitializeComponent();
        ucDashboard.AnTieuDeChoTab();
        dgvBaoCao.AutoGenerateColumns = false;
        ComboBoxTimKiemHelper.ChuanHoaTatCaComboBox(this);
        typeof(Control).GetProperty("DoubleBuffered", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic)?.SetValue(pnlBieuDo, true);
        cboCo.SelectedIndex = 0;
        GanSuKien();
        CapNhatBoCucTheoLoai();
        CapNhatNutLoai();
        CauHinhCot();
        CapNhatNutTrang();
    }
    internal async Task MoAsync(Phien phien)
    {
        bool doiPhien = _phien?.MaND != phien.MaND;
        _phien = phien;
        if (doiPhien) _daNapBoLoc = false;
        if (_loaiBaoCao == "TongQuan")
        {
            CapNhatBoCucTheoLoai();
            await ucDashboard.MoAsync(phien);
            return;
        }
        await TaiTatCaAsync(napBoLoc: !_daNapBoLoc || doiPhien, taiTongKe: true);
    }

    private void GanSuKien()
    {
        cboLocKhoa.SelectedIndexChanged += (_, _) => { if (!_dangNapBoLoc && !ComboBoxTimKiemHelper.DangLoc(cboLocKhoa)) NapBoMonTheoKhoa(); };
        btnLoc.Click += async (_, _) => { _trang = 1; await TaiTatCaAsync(false, true); };
        btnMoi.Click += async (_, _) => { DatLaiBoLoc(); _trang = 1; await TaiTatCaAsync(false, true); };
        foreach (Control c in pnlLoai.Controls)
            if (c is Button btn) btn.Click += async (_, _) => await DoiBaoCaoAsync((string)btn.Tag!);

        btnDau.Click += async (_, _) => { _trang = 1; await TaiTatCaAsync(false, false); };
        btnTruoc.Click += async (_, _) => { if (_trang > 1) { _trang--; await TaiTatCaAsync(false, false); } };
        btnSau.Click += async (_, _) => { if (_trang < _cuoi) { _trang++; await TaiTatCaAsync(false, false); } };
        btnCuoi.Click += async (_, _) => { _trang = _cuoi; await TaiTatCaAsync(false, false); };
        btnXuatExcel.Click += async (_, _) => await XuatHoacInAsync(true);
        btnIn.Click += async (_, _) => await XuatHoacInAsync(false);
        btnPhanTichAi.Click += (_, _) => MoPhanTichAi();
        MilitaryTheme.GanTrangThaiNut(btnPhanTichAi, MilitaryTheme.Olive, Color.White);
        cboCo.SelectedIndexChanged += async (_, _) => { if (!_dangNapBoLoc) { _trang = 1; await TaiTatCaAsync(false, false); } };
        pnlBieuDo.Paint += (_, e) => ThongKeBieuDoRenderer.Ve(e.Graphics, pnlBieuDo.ClientSize, _theoBoMon);
        pnlBieuDo.MouseMove += (_, e) =>
        {
            var m = ThongKeBieuDoRenderer.TimMucTaiViTri(pnlBieuDo.ClientSize, _theoBoMon, e.Location);
            string? txt = m == null ? null : $"{m.Ten}: Giảng chính {m.TietGiangChinh} + Trợ giảng {m.TietTroGiang} = {m.TongTiet} tiết";
            if (txt != _mucTooltip) { _mucTooltip = txt; _goiY.SetToolTip(pnlBieuDo, txt ?? ""); }
        };
    }

    private void MoPhanTichAi()
    {
        if (_phien == null) return;
        string boLoc = $"Báo cáo: {_loaiBaoCao} · Học kỳ: {cboLocHocKy.Text} · Khoa: {cboLocKhoa.Text} · Bộ môn: {cboLocBoMon.Text}";
        string tomTat = $"• Số dòng đang hiển thị: {dgvBaoCao.Rows.Count}\n" +
                        (pnlKpi.Visible ? $"• {lblKpiGv.Text} | {lblKpiTiet.Text} | {lblKpiTb.Text}" : "• Đang xem bảng đối chiếu/tổng hợp học kỳ.");
        using var dlg = new FrmPhanTichAi(_phien, new AiYeuCauPhanTichUi(boLoc, tomTat));
        dlg.ShowDialog(FindForm());
    }

    private void CapNhatBoCucTheoLoai()
    {
        bool laTongQuan = _loaiBaoCao == "TongQuan";
        bool chiHocKy = _loaiBaoCao == "TongHopHocKy";
        bool coBieuDo = !laTongQuan && !chiHocKy && _loaiBaoCao != "DoiChieuDinhMuc";

        pnlLocVien.Visible = !laTongQuan;
        pnlCuoi.Visible = !laTongQuan;
        dgvBaoCao.Visible = !laTongQuan;
        ucDashboard.Visible = laTongQuan;

        cboLocGiaoVien.Visible = !laTongQuan && !chiHocKy;
        cboLocKhoa.Visible = cboLocBoMon.Visible = coBieuDo;
        pnlTrang.Visible = pnlKpi.Visible = pnlBieuDo.Visible = coBieuDo;
        khung.RowStyles[4].SizeType = coBieuDo ? SizeType.Absolute : SizeType.AutoSize;
    }

    internal async Task DoiBaoCaoAsync(string loai)
    {
        if (_loaiBaoCao == loai && (loai == "TongQuan" || dgvBaoCao.DataSource != null)) return;
        bool canTaiLaiBieuDo = _loaiBaoCao is "TongQuan" or "TongHopHocKy" or "DoiChieuDinhMuc";
        _loaiBaoCao = loai;
        _trang = 1;
        CapNhatBoCucTheoLoai();
        CapNhatNutLoai();
        if (loai == "TongQuan")
        {
            if (_phien != null) await ucDashboard.MoAsync(_phien);
            return;
        }
        CauHinhCot();
        await TaiTatCaAsync(!_daNapBoLoc, canTaiLaiBieuDo);
    }

    internal async Task TaiTatCaAsync(bool napBoLoc, bool taiTongKe)
    {
        if (_phien == null) return;
        _huy?.Cancel();
        _huy?.Dispose();
        var cts = new CancellationTokenSource();
        _huy = cts;
        lblBao.Text = "Đang tải dữ liệu thống kê...";
        try
        {
            bool canBoLoc = napBoLoc || cboLocHocKy.Items.Count == 0;
            string? hk = canBoLoc ? null : LayMa(cboLocHocKy);
            string? khoa = canBoLoc ? null : LayMa(cboLocKhoa);
            string? bm = canBoLoc ? null : LayMa(cboLocBoMon);
            string? gv = canBoLoc ? null : LayMa(cboLocGiaoVien);

            switch (_loaiBaoCao)
            {
                case "TongHopHocKy":
                    await TaiTongHopHocKyAsync(_phien, hk, canBoLoc, cts.Token);
                    break;
                case "DoiChieuDinhMuc":
                    await TaiDoiChieuAsync(_phien, gv, hk, canBoLoc, cts.Token);
                    break;
                default:
                    await TaiChiTietAsync(_phien, hk, khoa, bm, gv, canBoLoc, taiTongKe, cts.Token);
                    break;
            }
        }
        catch (OperationCanceledException) { }
        catch (Exception ex) when (ex is UnauthorizedAccessException or ArgumentException or InvalidOperationException) { if (!IsDisposed && !cts.IsCancellationRequested) lblBao.Text = ex.Message; }
        catch (Exception) { if (!IsDisposed && !cts.IsCancellationRequested) lblBao.Text = "Không thể kết nối hoặc tải báo cáo từ SQL Server. Hãy kiểm tra kết nối và thử lại."; }
    }

    private async Task TaiTongHopHocKyAsync(Phien phien, string? hk, bool canBoLoc, CancellationToken token)
    {
        var boLoc = NapBoLocNeuCanAsync(phien, canBoLoc, token);
        var tongHop = _layTongHop(phien, hk, token);
        await Task.WhenAll(boLoc, tongHop);
        if (IsDisposed || token.IsCancellationRequested) return;
        var danhSach = await tongHop;
        dgvBaoCao.DataSource = danhSach;
        lblBao.Text = danhSach.Count == 0 ? "Không có học kỳ phù hợp." : "";
    }

    private async Task TaiDoiChieuAsync(Phien phien, string? gv, string? hk, bool canBoLoc, CancellationToken token)
    {
        await NapBoLocNeuCanAsync(phien, canBoLoc, token);
        if (IsDisposed || token.IsCancellationRequested) return;
        await NapDinhMucAsync(phien, gv, hk, token);
    }

    private async Task NapBoLocNeuCanAsync(Phien phien, bool canBoLoc, CancellationToken token)
    {
        if (!canBoLoc) return;
        var boLoc = await ThongKeBLL.ChonDuLieu(phien, token);
        if (IsDisposed || token.IsCancellationRequested) return;
        NapBoLoc(boLoc);
        _daNapBoLoc = true;
    }

    private async Task TaiChiTietAsync(Phien phien, string? hk, string? khoa, string? bm, string? gv,
        bool canBoLoc, bool taiTongKe, CancellationToken token)
    {
        var boLoc = NapBoLocNeuCanAsync(phien, canBoLoc, token);
        var bang = NapBangBaoCaoAsync(hk, khoa, bm, gv, token);
        if (!taiTongKe)
        {
            await Task.WhenAll(boLoc, bang);
            return;
        }
        var tongKe = ThongKeBLL.LayThongKeGioDay(phien, hk, khoa, bm, gv, token);
        await Task.WhenAll(boLoc, bang, tongKe);
        if (!IsDisposed && !token.IsCancellationRequested) HienKpiVaBieuDo(await tongKe);
    }

    private async Task XuatHoacInAsync(bool xuatExcel)
    {
        if (_phien == null) return;
        btnXuatExcel.Enabled = btnIn.Enabled = false;
        try
        {
            string? path = await BaoCaoXuatInHelper.XuatHoacInThongKeAsync(
                this, _phien, _loaiBaoCao, LayMa(cboLocHocKy), LayMa(cboLocKhoa), LayMa(cboLocBoMon), LayMa(cboLocGiaoVien), xuatExcel, CancellationToken.None);
            if (!IsDisposed && !string.IsNullOrEmpty(path)) lblBao.Text = $"Đã xuất báo cáo ra tệp: {path}";
        }
        catch (Exception ex) when (ex is UnauthorizedAccessException or ArgumentException or InvalidOperationException or IOException) { if (!IsDisposed) lblBao.Text = ex.Message; }
        finally { if (!IsDisposed) btnXuatExcel.Enabled = btnIn.Enabled = true; }
    }

    private async Task NapDinhMucAsync(Phien phien, string? gv, string? hk, CancellationToken token)
    {
        dgvBaoCao.DataSource = null;
        if (gv == null || hk == null) { lblBao.Text = "Chọn một học kỳ và một giáo viên, rồi bấm Áp dụng."; return; }
        var dong = await ThongKeBLL.LayDoiChieuDinhMuc(phien, gv, hk, token);
        if (IsDisposed || token.IsCancellationRequested) return;
        if (dong == null) { lblBao.Text = "Không tìm thấy học kỳ hoặc giáo viên đã chọn."; return; }
        dgvBaoCao.DataSource = new[] { dong };
        lblBao.Text = dong.ChenhLechDinhMuc switch
        {
            > 0 => $"Còn thiếu {dong.ChenhLechDinhMuc} tiết so với định mức.",
            < 0 => $"Vượt định mức {-dong.ChenhLechDinhMuc} tiết.",
            _ => "Đã đủ định mức."
        };
    }

    private async Task NapBangBaoCaoAsync(string? hk, string? khoa, string? bm, string? gv, CancellationToken token)
    {
        int co = int.Parse(cboCo.Text);
        switch (_loaiBaoCao)
        {
            case "LopThieuTiet":
                HienTrang(await ThongKeBLL.LayBaoCaoLopThieuTiet(_phien!, hk, khoa, bm, gv, _trang, co, token), co, token);
                break;
            case "SuDungPhong":
                HienTrang(await ThongKeBLL.LayBaoCaoSuDungPhong(_phien!, hk, khoa, bm, gv, _trang, co, token), co, token);
                break;
            case "GiaoVienTheoMon":
                HienTrang(await ThongKeBLL.LayBaoCaoGvTheoMon(_phien!, hk, khoa, bm, gv, _trang, co, token), co, token);
                break;
            default:
                HienTrang(await ThongKeBLL.LayBaoCaoKhoiLuongGv(_phien!, hk, khoa, bm, gv, _trang, co, token), co, token);
                break;
        }
    }

    private void HienTrang<T>(TrangBaoCao<T> ketQua, int co, CancellationToken token)
    {
        if (IsDisposed || token.IsCancellationRequested) return;
        long tong = ketQua.Tong;
        _trang = ketQua.Trang;
        _cuoi = tong == 0 ? 1 : (tong - 1) / co + 1;
        dgvBaoCao.DataSource = ketQua.DanhSach;
        lblTrang.Text = $"Trang {_trang}/{_cuoi} · {tong} bản ghi";
        CapNhatNutTrang();
        lblBao.ForeColor = tong == 0 ? MilitaryTheme.Secondary : MilitaryTheme.Primary;
        lblBao.Text = tong == 0 ? "Không có dữ liệu phù hợp với bộ lọc hiện tại." : "";
    }

    private void NapBoLoc(DuLieuLocThongKe dl)
    {
        _dangNapBoLoc = true;
        try
        {
            _tatCaBoMon = dl.BoMon;
            GanDanhSach(cboLocHocKy, new List<LuaChonHocKy> { new("", "Tất cả học kỳ") }, dl.HocKy, nameof(LuaChonHocKy.HienThi), nameof(LuaChonHocKy.MaHK));
            bool coGioiHan = _phien?.VaiTro is "Trưởng khoa" or "Chủ nhiệm bộ môn";
            GanDanhSach(cboLocKhoa, coGioiHan ? [] : new List<LuaChonKhoaPc> { new("", "Tất cả khoa") }, dl.Khoa, nameof(LuaChonKhoaPc.TenKhoa), nameof(LuaChonKhoaPc.MaKhoa));
            cboLocKhoa.Enabled = !coGioiHan;
            GanDanhSach(cboLocGiaoVien, new List<LuaChonTkb> { new("", "Tất cả giáo viên") }, dl.GiaoVien, nameof(LuaChonTkb.HienThi), nameof(LuaChonTkb.Ma));
            NapBoMonTheoKhoa();
        }
        finally { _dangNapBoLoc = false; }
    }

    private static void GanDanhSach<T>(ComboBox cbo, List<T> dau, List<T> nguon, string hienThi, string giaTri)
    {
        dau.AddRange(nguon);
        ComboBoxTimKiemHelper.GanNguonNhanh(cbo, dau, hienThi, giaTri, chonIndex: 0, hoanNapWin32: true);
    }

    private void NapBoMonTheoKhoa()
    {
        string? maKhoa = LayMa(cboLocKhoa);
        bool laCnbm = _phien?.VaiTro == "Chủ nhiệm bộ môn";
        var ds = laCnbm ? new List<LuaChonBoMonPc>() : new List<LuaChonBoMonPc> { new("", "Tất cả bộ môn", "") };
        foreach (var bm in _tatCaBoMon)
            if (maKhoa == null || bm.MaKhoa == maKhoa) ds.Add(bm);
        ComboBoxTimKiemHelper.GanNguonNhanh(cboLocBoMon, ds, nameof(LuaChonBoMonPc.TenBM), nameof(LuaChonBoMonPc.MaBM),
            ds.Count > 0 ? 0 : null);
        cboLocBoMon.Enabled = !laCnbm;
    }

    private void DatLaiBoLoc()
    {
        _dangNapBoLoc = true;
        try
        {
            if (cboLocHocKy.Items.Count > 0) cboLocHocKy.SelectedIndex = 0;
            if (cboLocKhoa.Items.Count > 0) cboLocKhoa.SelectedIndex = 0;
            NapBoMonTheoKhoa();
            if (cboLocGiaoVien.Items.Count > 0) cboLocGiaoVien.SelectedIndex = 0;
        }
        finally { _dangNapBoLoc = false; }
    }

    private static string? LayMa(ComboBox cbo) => cbo.SelectedValue is string s && !string.IsNullOrEmpty(s) ? s : null;

    private void HienKpiVaBieuDo(ThongKeGioDayKq kq)
    {
        var k = kq.Kpi;
        lblKpiGv.Text = $"GV có PC: {k.SoGiaoVienCoPhanCong} / {k.TongGiaoVien}";
        lblKpiTiet.Text = $"Tổng tiết: {k.TongTiet} (GC: {k.TongTietGiangChinh} · TG: {k.TongTietTroGiang})";
        lblKpiTb.Text = $"Trung bình: {k.TietTrungBinh:0.0} tiết/GV";
        _theoBoMon = kq.TheoBoMon;
        pnlBieuDo.Invalidate();
    }

    private void CapNhatNutLoai()
    {
        foreach (Control c in pnlLoai.Controls)
        {
            if (c is not Button btn) continue;
            bool chon = (string?)btn.Tag == _loaiBaoCao;
            btn.BackColor = chon ? MilitaryTheme.Primary : Color.White;
            btn.ForeColor = chon ? Color.White : MilitaryTheme.Primary;
        }
    }

    private void CapNhatNutTrang() { btnDau.Enabled = btnTruoc.Enabled = _trang > 1; btnSau.Enabled = btnCuoi.Enabled = _trang < _cuoi; }
    private void CauHinhCot()
    {
        dgvBaoCao.DataSource = null;
        dgvBaoCao.Columns.Clear();
        if (_loaiBaoCao == "TongHopHocKy")
            dgvBaoCao.Columns.AddRange(Cot("MaHK", "Mã học kỳ", 105), Cot("TenHK", "Học kỳ", 105),
                Cot("NamHoc", "Năm học", 115), Cot("SoLop", "Số lớp", 75, true),
                Cot("LopChuaPhanCong", "Lớp chưa phân công", 165, true), Cot("SoGiaoVien", "Số giáo viên", 115, true),
                Cot("TietGiangChinh", "Tiết giảng chính", 145, true), Cot("TietTroGiang", "Tiết trợ giảng", 130, true),
                Cot("SoBuoiCoLich", "Buổi có lịch", 110, true));
        else if (_loaiBaoCao == "DoiChieuDinhMuc")
            dgvBaoCao.Columns.AddRange(Cot("MaGV", "Mã GV", 80), Cot("HoTen", "Họ tên", 155),
                Cot("MaHK", "Mã học kỳ", 110), Cot("SoLop", "Số lớp", 75, true),
                Cot("TietGiangChinh", "Tiết giảng chính", 135, true), Cot("TietTroGiang", "Tiết trợ giảng", 120, true),
                Cot("TongTiet", "Tổng tiết", 90, true), Cot("DinhMucTiet", "Định mức", 95, true),
                Cot("ChenhLechDinhMuc", "Chênh lệch", 110, true));
        else if (_loaiBaoCao == "LopThieuTiet")
            dgvBaoCao.Columns.AddRange(Cot("MaLHP", "Mã LHP", 85), Cot("TenLop", "Tên lớp", 130), Cot("TenMH", "Môn học", 130),
                Cot("TenBM", "Bộ môn", 115), Cot("TenHK", "Học kỳ", 110), Cot("SoTietYeuCau", "Tiết YC", 65, true),
                Cot("TietGiangChinh", "Tiết GC", 65, true), Cot("TietTroGiang", "Tiết TG", 65, true),
                Cot("SoTietConLai", "Còn thiếu", 70, true), Cot("TrangThaiPhanCong", "Trạng thái", 105));
        else if (_loaiBaoCao == "SuDungPhong")
            dgvBaoCao.Columns.AddRange(Cot("MaPhong", "Mã phòng", 90), Cot("TenPhong", "Tên phòng", 150), Cot("Toa", "Tòa nhà", 90),
                Cot("SucChua", "Sức chứa", 80, true), Cot("SoBuoiHoatDong", "Buổi hoạt động", 100, true),
                Cot("TongSoTietLich", "Tổng tiết lịch", 100, true), Cot("SoBuoiNghi", "Buổi nghỉ", 85, true));
        else if (_loaiBaoCao == "GiaoVienTheoMon")
            dgvBaoCao.Columns.AddRange(Cot("MaMH", "Mã môn", 85), Cot("TenMH", "Tên môn học", 160), Cot("TenBM", "Bộ môn", 130),
                Cot("SoLop", "Số lớp", 65, true), Cot("SoGiaoVien", "Số GV", 65, true),
                Cot("TietGiangChinh", "Tiết GC", 70, true), Cot("TietTroGiang", "Tiết TG", 70, true),
                Cot("DanhSachGiaoVien", "Giáo viên phân công", 200));
        else
            dgvBaoCao.Columns.AddRange(Cot("MaGV", "Mã GV", 80), Cot("HoTen", "Họ tên", 145), Cot("HocVi", "Học vị", 85),
                Cot("TenBM", "Bộ môn", 125), Cot("TrangThai", "Trạng thái", 110), Cot("SoLop", "Số lớp", 60, true),
                Cot("TietGiangChinh", "Tiết GC", 65, true), Cot("TietTroGiang", "Tiết TG", 65, true),
                Cot("TongTiet", "Tổng tiết", 70, true), Cot("DinhMucTiet", "Định mức", 70, true));
    }

    private static DataGridViewTextBoxColumn Cot(string prop, string tieuDe, int minW, bool canPhai = false)
    {
        var col = new DataGridViewTextBoxColumn { DataPropertyName = prop, HeaderText = tieuDe, MinimumWidth = minW, FillWeight = minW };
        if (canPhai) col.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
        return col;
    }
    protected override void Dispose(bool disposing) { if (disposing) { _huy?.Cancel(); _huy?.Dispose(); _goiY.Dispose(); } base.Dispose(disposing); }
}
