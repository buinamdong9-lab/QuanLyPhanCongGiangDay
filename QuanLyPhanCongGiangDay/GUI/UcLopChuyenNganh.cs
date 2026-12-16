using QuanLyPhanCongGiangDay.BLL;
using QuanLyPhanCongGiangDay.DTO;

namespace QuanLyPhanCongGiangDay.GUI;

public partial class UcLopChuyenNganh : UserControl
{
    private Phien? _phien;
    private LopChuyenNganh? _banGoc;
    private long _trang = 1, _cuoi = 1;
    private string _loc = "";
    private string? _locBoMon;
    private bool _sua, _ban;

    public UcLopChuyenNganh()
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
        var tBm = LopChuyenNganhBLL.ChonBoMon(_phien!);
        var tTrang = LopChuyenNganhBLL.LayTrang(_phien!, _loc, _locBoMon, _trang, co);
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
        var kq = await LopChuyenNganhBLL.LayTrang(_phien!, _loc, _locBoMon, trang, co);
        if (IsDisposed) return;
        ApDungTrang(kq, co);
    }

    private void ApDungTrang(TrangLopChuyenNganh kq, int co)
    {
        _trang = kq.Trang;
        _cuoi = kq.Tong == 0 ? 1 : (kq.Tong - 1) / co + 1;
        dgv.DataSource = kq.DanhSach;
        lblTrang.Text = $"Trang {_trang}/{_cuoi} · {kq.Tong} lớp CN";
        lblBao.Text = kq.Tong == 0 ? "Không có lớp chuyên ngành phù hợp." : "";
        Hien(Chon);
    }

    private LopChuyenNganh? Chon => dgv.CurrentRow?.DataBoundItem as LopChuyenNganh;

    private void Hien(LopChuyenNganh? k)
    {
        txtMa.Text = k?.MaLCN;
        txtTen.Text = k?.TenLCN;
        txtKhoaHoc.Text = k?.KhoaHoc;
        nudSiSo.Value = k == null ? 30 : Math.Clamp(k.SiSo, 1, int.MaxValue);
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

    private void BienTap(LopChuyenNganh? k)
    {
        _banGoc = k;
        _sua = true;
        Hien(k);
        lblBao.Text = k == null ? "Nhập thông tin lớp chuyên ngành mới." : $"Đang sửa {k.MaLCN}.";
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

    private void ChonLop(object? sender, EventArgs e)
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
        var lop = new LopChuyenNganh(txtMa.Text.Trim(), txtTen.Text.Trim(), txtKhoaHoc.Text.Trim(),
            (int)nudSiSo.Value, cboBoMon.SelectedValue as string ?? "", cboBoMon.Text);
        bool laThem = _banGoc == null;
        await ThucHien(async () =>
        {
            await LopChuyenNganhBLL.Luu(_phien!, _banGoc, lop);
            _sua = false;
            _banGoc = null;
            await Tai(_trang);
            bool timThay = UxDesktopHelper.ChonDongTheoMa(dgv, lop.MaLCN);
            UxDesktopHelper.BaoKetQuaThaoTac(this, lblBao,
                laThem ? "Thêm lớp chuyên ngành thành công" : "Cập nhật lớp chuyên ngành thành công",
                $"Đã lưu lớp chuyên ngành {lop.MaLCN} — {lop.TenLCN} ({lop.SiSo} SV).",
                hienHopThoai: true, timThaySauTai: timThay,
                ghiChuNgoaiBoLoc: "Lớp chuyên ngành vừa lưu không còn khớp bộ lọc bộ môn/từ khóa hiện tại.");
        });
    }

    private async void Xoa_Click(object? sender, EventArgs e)
    {
        var lop = Chon;
        if (lop == null || MessageBox.Show(this, $"Xóa lớp chuyên ngành {lop.TenLCN} ({lop.MaLCN})?",
            "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) != DialogResult.Yes) return;
        await ThucHien(async () =>
        {
            await LopChuyenNganhBLL.Xoa(_phien!, lop);
            await Tai(_trang);
            UxDesktopHelper.BaoKetQuaThaoTac(this, lblBao, "Xóa lớp chuyên ngành thành công",
                $"Đã xóa lớp chuyên ngành {lop.MaLCN} — {lop.TenLCN}.");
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
