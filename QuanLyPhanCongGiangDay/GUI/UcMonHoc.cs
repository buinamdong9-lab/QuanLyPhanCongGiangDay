using QuanLyPhanCongGiangDay.BLL;
using QuanLyPhanCongGiangDay.DTO;

namespace QuanLyPhanCongGiangDay.GUI;

public partial class UcMonHoc : UserControl
{
    private Phien? _phien;
    private MonHoc? _banGoc;
    private long _trang = 1, _cuoi = 1;
    private string _loc = "";
    private string? _locBoMon;
    private bool _sua, _ban;

    public UcMonHoc()
    {
        InitializeComponent();
        dgv.AutoGenerateColumns = false;
        ComboBoxTimKiemHelper.ChuanHoaTatCaComboBox(this);
        cboCo.SelectedIndex = 1;
        CapNhatNut();
    }

    internal async Task MoAsync(Phien phien)
    {
        if (_phien != null && _sua) return;
        _phien = phien;
        await ThucHien(TaiLai);
    }

    private async Task TaiLai()
    {
        var co = int.Parse(cboCo.Text);
        var tBm = MonHocBLL.ChonBoMon(_phien!);
        var tTrang = MonHocBLL.LayTrang(_phien!, _loc, _locBoMon, _trang, co);
        await Task.WhenAll(tBm, tTrang);
        if (IsDisposed) return;

        var boMon = tBm.Result;
        ComboBoxTimKiemHelper.GanNguonNhanh(cboBoMon, boMon);
        var loc = new List<LuaChonBoMon>(boMon.Count + 1) { new("", "Tất cả bộ môn") };
        loc.AddRange(boMon);
        ComboBoxTimKiemHelper.GanNguonNhanh(cboLocBoMon, loc);
        cboLocBoMon.SelectedValue = _locBoMon ?? "";
        if (cboLocBoMon.SelectedIndex < 0) { cboLocBoMon.SelectedIndex = 0; _locBoMon = null; }
        ApDungTrang(tTrang.Result, co);
    }

    private async Task Tai(long trang)
    {
        var co = int.Parse(cboCo.Text);
        var kq = await MonHocBLL.LayTrang(_phien!, _loc, _locBoMon, trang, co);
        if (IsDisposed) return;
        ApDungTrang(kq, co);
    }

    private void ApDungTrang(TrangMonHoc kq, int co)
    {
        _trang = kq.Trang;
        _cuoi = kq.Tong == 0 ? 1 : (kq.Tong - 1) / co + 1;
        dgv.DataSource = kq.DanhSach;
        lblTrang.Text = $"Trang {_trang}/{_cuoi} · {kq.Tong} môn học";
        lblBao.Text = kq.Tong == 0 ? "Không có môn học phù hợp." : "";
        Hien(Chon);
    }

    private MonHoc? Chon => dgv.CurrentRow?.DataBoundItem as MonHoc;

    private void Hien(MonHoc? k)
    {
        txtMa.Text = k?.MaMH;
        txtTen.Text = k?.TenMH;
        nudTinChi.Value = k?.SoTinChi ?? 1;
        nudLT.Value = k?.SoTietLT ?? 0;
        nudTH.Value = k?.SoTietTH ?? 0;
        cboBoMon.SelectedValue = k?.MaBM ?? _locBoMon ?? "";
    }

    private void CapNhatNut()
    {
        pnlNhap.Enabled = _sua;
        txtMa.ReadOnly = _banGoc != null;
        dgv.Enabled = pnlTim.Enabled = pnlTrang.Enabled = !_sua;
        btnSua.Enabled = btnXoa.Enabled = !_sua && Chon != null;
        btnThem.Enabled = !_sua;
        btnLuu.Enabled = btnHuy.Enabled = _sua;
        btnDau.Enabled = btnTruoc.Enabled = _trang > 1;
        btnSau.Enabled = btnCuoi.Enabled = _trang < _cuoi;
    }

    private void BienTap(MonHoc? k)
    {
        _banGoc = k;
        _sua = true;
        Hien(k);
        lblBao.Text = k == null ? "Nhập thông tin môn học mới." : $"Đang sửa {k.MaMH}.";
        CapNhatNut();
        (k == null ? txtMa : txtTen).Focus();
    }

    private async Task ThucHien(Func<Task> viec)
    {
        if (_ban || _phien == null) return;
        _ban = true;
        UseWaitCursor = true;
        try { await viec(); }
        catch (Exception ex) when (ex is ArgumentException or InvalidOperationException or UnauthorizedAccessException)
        {
            if (!IsDisposed) lblBao.Text = ex.Message;
        }
        finally
        {
            _ban = false;
            if (!IsDisposed) { UseWaitCursor = false; CapNhatNut(); }
        }
    }

    private void ChonMonHoc(object? sender, EventArgs e)
    {
        if (!_sua) { Hien(Chon); CapNhatNut(); }
    }

    private void Them_Click(object? sender, EventArgs e) => BienTap(null);
    private void Sua_Click(object? sender, EventArgs e) { if (Chon != null) BienTap(Chon); }

    private void Huy_Click(object? sender, EventArgs e)
    {
        _sua = false;
        _banGoc = null;
        lblBao.Text = "";
        Hien(Chon);
        CapNhatNut();
    }


    private async void Luu_Click(object? sender, EventArgs e)
    {
        var monHoc = new MonHoc(txtMa.Text.Trim(), txtTen.Text.Trim(), (byte)nudTinChi.Value, (int)nudLT.Value, (int)nudTH.Value,
            cboBoMon.SelectedValue as string ?? "", cboBoMon.Text, 0);
        bool laThem = _banGoc == null;
        await ThucHien(async () =>
        {
            await MonHocBLL.Luu(_phien!, _banGoc, monHoc);
            _sua = false;
            _banGoc = null;
            await Tai(_trang);
            bool timThay = UxDesktopHelper.ChonDongTheoMa(dgv, monHoc.MaMH);
            UxDesktopHelper.BaoKetQuaThaoTac(this, lblBao,
                laThem ? "Thêm môn học thành công" : "Cập nhật môn học thành công",
                $"Đã lưu môn học {monHoc.MaMH} — {monHoc.TenMH}.",
                hienHopThoai: true, timThaySauTai: timThay,
                ghiChuNgoaiBoLoc: "Môn học vừa lưu không còn khớp bộ lọc bộ môn/từ khóa hiện tại.");
        });
    }

    private async void Xoa_Click(object? sender, EventArgs e)
    {
        var monHoc = Chon;
        if (monHoc == null || MessageBox.Show(this, $"Xóa môn học {monHoc.TenMH} ({monHoc.MaMH})?",
            "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) != DialogResult.Yes) return;
        await ThucHien(async () =>
        {
            await MonHocBLL.Xoa(_phien!, monHoc);
            await Tai(_trang);
            UxDesktopHelper.BaoKetQuaThaoTac(this, lblBao, "Xóa môn học thành công",
                $"Đã xóa môn học {monHoc.MaMH} — {monHoc.TenMH}.");
        });
    }

    private async void Tim_Click(object? sender, EventArgs e)
    {
        _loc = txtTim.Text.Trim();
        _locBoMon = UxDesktopHelper.ChuoiTuyChon(cboLocBoMon.SelectedValue as string ?? "");
        await ThucHien(() => Tai(1));
    }

    private void Tim_KeyDown(object? sender, KeyEventArgs e)
    {
        if (e.KeyCode != Keys.Enter) return;
        e.SuppressKeyPress = true;
        btnTim.PerformClick();
    }

    private async void Moi_Click(object? sender, EventArgs e) => await ThucHien(TaiLai);
    private async void CoTrang_Changed(object? sender, EventArgs e) => await ThucHien(() => Tai(1));

    private async void Trang_Click(object? sender, EventArgs e)
    {
        long trang = sender == btnDau ? 1 : sender == btnCuoi ? _cuoi : sender == btnSau ? _trang + 1 : _trang - 1;
        await ThucHien(() => Tai(trang));
    }
}
