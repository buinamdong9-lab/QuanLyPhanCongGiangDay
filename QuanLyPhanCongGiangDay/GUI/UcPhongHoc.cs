using QuanLyPhanCongGiangDay.BLL;
using QuanLyPhanCongGiangDay.DTO;

namespace QuanLyPhanCongGiangDay.GUI;

public partial class UcPhongHoc : UserControl
{
    private static readonly string[] LoaiMacDinh = ["Lý thuyết", "Thực hành", "Hội trường"];
    private Phien? _phien;
    private PhongHoc? _banGoc;
    private long _trang = 1, _cuoi = 1;
    private string _loc = "";
    private string? _locLoai;
    private bool _sua, _ban;

    public UcPhongHoc()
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

    private void NapLoaiPhong(List<string> tuDb)
    {
        cboLocLoai.Items.Clear();
        cboLocLoai.Items.Add("Tất cả loại phòng");
        foreach (string item in tuDb) cboLocLoai.Items.Add(item);
        if (_locLoai != null && cboLocLoai.Items.Contains(_locLoai))
            cboLocLoai.SelectedItem = _locLoai;
        else
        {
            cboLocLoai.SelectedIndex = 0;
            _locLoai = null;
        }

        string loaiHienTai = cboLoaiPhong.Text;
        cboLoaiPhong.Items.Clear();
        foreach (string item in LoaiMacDinh) cboLoaiPhong.Items.Add(item);
        foreach (string item in tuDb)
            if (!cboLoaiPhong.Items.Contains(item)) cboLoaiPhong.Items.Add(item);
        cboLoaiPhong.Text = loaiHienTai;
    }

    private async Task TaiLai()
    {
        var co = int.Parse(cboCo.Text);
        var tLoai = PhongHocBLL.ChonLoai(_phien!);
        var tTrang = PhongHocBLL.LayTrang(_phien!, _loc, _locLoai, _trang, co);
        await Task.WhenAll(tLoai, tTrang);
        if (IsDisposed) return;

        NapLoaiPhong(tLoai.Result);
        ApDungTrang(tTrang.Result, co);
    }

    private async Task Tai(long trang)
    {
        var co = int.Parse(cboCo.Text);
        var kq = await PhongHocBLL.LayTrang(_phien!, _loc, _locLoai, trang, co);
        if (IsDisposed) return;
        ApDungTrang(kq, co);
    }

    private void ApDungTrang(TrangPhongHoc kq, int co)
    {
        _trang = kq.Trang;
        _cuoi = kq.Tong == 0 ? 1 : (kq.Tong - 1) / co + 1;
        dgv.DataSource = kq.DanhSach;
        lblTrang.Text = $"Trang {_trang}/{_cuoi} · {kq.Tong} phòng học";
        lblBao.Text = kq.Tong == 0 ? "Không có phòng học phù hợp." : "";
        Hien(Chon);
    }

    private PhongHoc? Chon => dgv.CurrentRow?.DataBoundItem as PhongHoc;

    private void Hien(PhongHoc? p)
    {
        txtMa.Text = p?.MaPhong;
        txtTen.Text = p?.TenPhong;
        nudSucChua.Value = p == null ? 40 : Math.Clamp(p.SucChua, 1, int.MaxValue);
        txtToa.Text = p?.Toa;
        cboLoaiPhong.Text = p?.LoaiPhong ?? "";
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

    private void BienTap(PhongHoc? p)
    {
        _banGoc = p;
        _sua = true;
        Hien(p);
        lblBao.Text = p == null ? "Nhập thông tin phòng học mới." : $"Đang sửa {p.MaPhong}.";
        CapNhatNut();
        (p == null ? txtMa : txtTen).Focus();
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

    private void ChonPhongHoc(object? sender, EventArgs e)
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
        var phong = new PhongHoc(txtMa.Text.Trim(), txtTen.Text.Trim(), (int)nudSucChua.Value,
            UxDesktopHelper.ChuoiTuyChon(txtToa.Text), UxDesktopHelper.ChuoiTuyChon(cboLoaiPhong.Text));
        bool laThem = _banGoc == null;
        await ThucHien(async () =>
        {
            await PhongHocBLL.Luu(_phien!, _banGoc, phong);
            _sua = false;
            _banGoc = null;
            await TaiLai();
            bool timThay = UxDesktopHelper.ChonDongTheoMa(dgv, phong.MaPhong);
            UxDesktopHelper.BaoKetQuaThaoTac(this, lblBao,
                laThem ? "Thêm phòng học thành công" : "Cập nhật phòng học thành công",
                $"Đã lưu phòng học {phong.MaPhong} — {phong.TenPhong} ({phong.SucChua} chỗ).",
                hienHopThoai: true, timThaySauTai: timThay,
                ghiChuNgoaiBoLoc: "Phòng học vừa lưu không còn khớp bộ lọc loại phòng/từ khóa hiện tại.");
        });
    }

    private async void Xoa_Click(object? sender, EventArgs e)
    {
        var phong = Chon;
        if (phong == null || MessageBox.Show(this, $"Xóa phòng học {phong.TenPhong} ({phong.MaPhong})?",
            "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) != DialogResult.Yes) return;
        await ThucHien(async () =>
        {
            await PhongHocBLL.Xoa(_phien!, phong);
            await TaiLai();
            UxDesktopHelper.BaoKetQuaThaoTac(this, lblBao, "Xóa phòng học thành công",
                $"Đã xóa phòng học {phong.MaPhong} — {phong.TenPhong}.");
        });
    }

    private async void Tim_Click(object? sender, EventArgs e)
    {
        _loc = txtTim.Text.Trim();
        _locLoai = cboLocLoai.SelectedIndex > 0 ? cboLocLoai.Text : null;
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
