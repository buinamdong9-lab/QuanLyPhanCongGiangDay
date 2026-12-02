using QuanLyPhanCongGiangDay.BLL;
using QuanLyPhanCongGiangDay.DTO;

namespace QuanLyPhanCongGiangDay.GUI;

public partial class FrmPhanCongGiaoVien : Form
{
    private readonly Phien _phien;
    private readonly LopPhanCong _lop;
    private readonly PhanCong? _banGoc;
    private readonly string? _locKhoa;
    private readonly string? _locBm;
    private readonly string? _locHk;
    private long _trangGv = 1, _cuoiGv = 1;
    private string _timGv = "";
    private string? _maGvDangChon;
    private bool _ban, _dangKhoiTao;

    internal KetQuaPhanCong? KetQuaDaLuu { get; private set; }
    internal string ThongBaoKetQua { get; private set; } = "";
    internal string ChiTietKetQua { get; private set; } = "";

    public FrmPhanCongGiaoVien()
    {
        InitializeComponent();
        MilitaryTheme.ChuanHoaTatCaBang(this);
        AntdMilitaryDesignSystem.NangCapManHinh(this);
        ComboBoxTimKiemHelper.ChuanHoaTatCaComboBox(this);
        dgvGiaoVien.CellFormatting += FormatGiaoVien;
        _phien = new Phien("", "", "");
        _lop = new LopPhanCong("", "", "", "", "", "", "", "", "", "Đang mở", 45, 0, 0, 45, 0, "Chưa phân công");
        _dangKhoiTao = true;
        cboVaiTro.SelectedIndex = 0;
        cboCoGv.SelectedIndex = 1;
        _dangKhoiTao = false;
    }

    internal FrmPhanCongGiaoVien(
        Phien phien, LopPhanCong lop, PhanCong? banGoc,
        string? locKhoa, string? locBm, string? locHk)
    {
        InitializeComponent();
        MilitaryTheme.ChuanHoaTatCaBang(this);
        AntdMilitaryDesignSystem.NangCapManHinh(this);
        ComboBoxTimKiemHelper.ChuanHoaTatCaComboBox(this);
        dgvGiaoVien.CellFormatting += FormatGiaoVien;

        _phien = phien;
        _lop = lop;
        _banGoc = banGoc;
        _locKhoa = locKhoa;
        _locBm = locBm;
        _locHk = locHk ?? lop.MaHK;

        _dangKhoiTao = true;
        cboVaiTro.SelectedIndex = 0;
        cboCoGv.SelectedIndex = 1;
        dtpNgay.Value = DateTime.Today;
        _dangKhoiTao = false;

        lblTieuDeLop.Text = $"Lớp {lop.MaLHP} · {lop.TenMH} ({lop.TenLop})";
        lblChiTietLop.Text = $"Bộ môn: {lop.TenBM} · {lop.TenHK} · Giảng chính: {lop.TietGiangChinh}/{lop.SoTietYeuCau} · Còn thiếu: {lop.SoTietConLai} tiết ({lop.TrangThaiPhanCong})";

        if (banGoc != null)
        {
            Text = $"Điều chỉnh phân công #{banGoc.MaPC} — {lop.MaLHP}";
            btnXacNhan.Text = "Lưu điều chỉnh";
            _maGvDangChon = banGoc.MaGV;
            txtGiaoVien.Text = $"{banGoc.MaGV} · {banGoc.HoTen} ({banGoc.TrangThaiGV})";
            cboVaiTro.SelectedItem = banGoc.VaiTro;
            nudSoTiet.Value = Math.Clamp(banGoc.SoTietPhanCong, 1, 500);
            dtpNgay.Value = banGoc.NgayPhanCong;
        }
        else
        {
            bool laCnbm = phien.VaiTro == "Chủ nhiệm bộ môn";
            Text = laCnbm ? $"Đề xuất phân công — {lop.MaLHP}" : $"Giao phân công — {lop.MaLHP}";
            btnXacNhan.Text = laCnbm ? "Gửi đề xuất PC" : "Giao phân công";
            nudSoTiet.Value = Math.Clamp(lop.SoTietConLai > 0 ? lop.SoTietConLai : 15, 1, 500);
        }

        Shown += async (_, _) => await ThucHien(() => TaiGiaoVien(1, _maGvDangChon));
        CapNhatNut();
    }

    private GiaoVienPhanCong? GiaoVienChon => dgvGiaoVien.CurrentRow?.DataBoundItem as GiaoVienPhanCong;

    private async Task TaiGiaoVien(long trang, string? giuMaGv = null)
    {
        if (string.IsNullOrEmpty(_phien.MaND)) return;
        string? mucTieu = giuMaGv ?? _maGvDangChon;
        int co = int.Parse(cboCoGv.Text);
        var kq = await PhanCongBLL.LayGiaoVien(
            _phien, _timGv, _locKhoa, _locBm, _locHk, _lop.MaBM, chkChiDangDay.Checked, trang, co);
        if (IsDisposed) return;

        _trangGv = kq.Trang;
        _cuoiGv = kq.Tong == 0 ? 1 : (kq.Tong - 1) / co + 1;
        dgvGiaoVien.DataSource = kq.DanhSach;
        ChonTheoMa(mucTieu);
        lblTrangGv.Text = $"Trang {_trangGv}/{_cuoiGv} · {kq.Tong} GV";
        if (kq.Tong == 0)
            lblBao.Text = "Không tìm thấy giáo viên phù hợp với bộ lọc hiện tại.";
        else if (_banGoc == null)
            CapNhatGvTuLuoi();
    }

    private void ChonTheoMa(string? maGv)
    {
        if (string.IsNullOrEmpty(maGv)) return;
        for (int i = 0; i < dgvGiaoVien.Rows.Count; i++)
        {
            if (Equals(dgvGiaoVien.Rows[i].Cells[0].Value, maGv))
            {
                dgvGiaoVien.CurrentCell = dgvGiaoVien.Rows[i].Cells[0];
                return;
            }
        }
    }

    private void CapNhatGvTuLuoi()
    {
        var gv = GiaoVienChon;
        if (gv == null) return;
        _maGvDangChon = gv.MaGV;
        txtGiaoVien.Text = $"{gv.MaGV} · {gv.HoTen} · {gv.ChucVu} ({gv.TaiGiangDay} tiết)";
    }

    private void CapNhatNut()
    {
        bool coGv = !string.IsNullOrEmpty(_maGvDangChon);
        btnXacNhan.Enabled = !_ban && coGv;
        btnGoiY.Enabled = !_ban;
        btnTimGv.Enabled = !_ban;
        btnDauGv.Enabled = btnTruocGv.Enabled = !_ban && _trangGv > 1;
        btnSauGv.Enabled = btnCuoiGv.Enabled = !_ban && _trangGv < _cuoiGv;
    }

    private void FormatGiaoVien(object? sender, DataGridViewCellFormattingEventArgs e)
    {
        if (e.RowIndex < 0 || e.RowIndex >= dgvGiaoVien.Rows.Count || e.CellStyle == null) return;
        if (dgvGiaoVien.Rows[e.RowIndex].DataBoundItem is not GiaoVienPhanCong gv) return;
        if (dgvGiaoVien.Columns[e.ColumnIndex].DataPropertyName == "TaiGiangDay" && gv.DinhMucTiet > 0 && gv.TongTietHK > gv.DinhMucTiet)
            e.CellStyle.ForeColor = MilitaryTheme.Danger;
        else if (gv.TrangThai != "Đang giảng dạy")
            e.CellStyle.ForeColor = Color.FromArgb(110, 120, 108);
    }

    private async Task ThucHien(Func<Task> viec)
    {
        if (_ban || string.IsNullOrEmpty(_phien.MaND)) return;
        _ban = true;
        UseWaitCursor = true;
        CapNhatNut();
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

    private void ChonGiaoVien(object? sender, EventArgs e)
    {
        if (_ban || _dangKhoiTao || GiaoVienChon == null) return;
        CapNhatGvTuLuoi();
        CapNhatNut();
    }

    private void ChonNhanhGiaoVien(object? sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex < 0 || _ban || GiaoVienChon == null) return;
        CapNhatGvTuLuoi();
        if (_banGoc == null && _lop.SoTietConLai > 0)
            nudSoTiet.Value = Math.Clamp(_lop.SoTietConLai, 1, 500);
        lblBao.ForeColor = MilitaryTheme.Primary;
        lblBao.Text = $"Đã chọn {GiaoVienChon.HoTen} ({GiaoVienChon.ChucVu}) — kiểm tra số tiết rồi bấm \"{btnXacNhan.Text}\".";
        nudSoTiet.Focus();
    }

    private async void TimGv_Click(object? sender, EventArgs e)
    {
        if (_dangKhoiTao) return;
        _timGv = txtTimGv.Text.Trim();
        lblBao.ForeColor = MilitaryTheme.Primary;
        await ThucHien(() => TaiGiaoVien(1));
    }

    private void TimGv_KeyDown(object? sender, KeyEventArgs e)
    {
        if (e.KeyCode != Keys.Enter) return;
        e.SuppressKeyPress = true;
        btnTimGv.PerformClick();
    }

    private async void CoTrangGv_Changed(object? sender, EventArgs e)
    {
        if (_dangKhoiTao) return;
        await ThucHien(() => TaiGiaoVien(1));
    }

    private async void TrangGv_Click(object? sender, EventArgs e)
    {
        long trang = sender == btnDauGv ? 1 : sender == btnCuoiGv ? _cuoiGv : sender == btnSauGv ? _trangGv + 1 : _trangGv - 1;
        await ThucHien(() => TaiGiaoVien(trang));
    }

    private async void GoiY_Click(object? sender, EventArgs e)
    {
        await ThucHien(async () =>
        {
            var ds = await GoiYDaoTaoBLL.LayGoiYGiaoVien(_phien, _lop.MaLHP);
            if (IsDisposed) return;
            if (ds.Count == 0)
            {
                lblBao.ForeColor = MilitaryTheme.Danger;
                lblBao.Text = "Không tìm thấy giáo viên phù hợp chưa được phân công.";
                return;
            }
            var top = ds[0];
            _maGvDangChon = top.MaGV;
            txtGiaoVien.Text = $"{top.MaGV} · {top.HoTen} ({top.TenBM})";
            ChonTheoMa(top.MaGV);
            var tomTat = string.Join("  |  ", ds.Take(3).Select((g, i) => $"#{i + 1} {g.HoTen} ({g.LyDo})"));
            lblBao.ForeColor = MilitaryTheme.Primary;
            lblBao.Text = $"Gợi ý phù hợp: {tomTat}.";
        });
    }

    private async void XacNhan_Click(object? sender, EventArgs e)
    {
        if (string.IsNullOrEmpty(_maGvDangChon)) return;
        await ThucHien(async () =>
        {
            if (_banGoc == null)
            {
                var kq = await PhanCongBLL.Giao(_phien, _lop.MaLHP, _maGvDangChon, cboVaiTro.Text, (int)nudSoTiet.Value, dtpNgay.Value.Date);
                KetQuaDaLuu = kq;
                bool duyetNgay = _phien.VaiTro is "Admin" or "Trưởng khoa";
                string nhan = duyetNgay ? "Đã giao phân công" : "Đã gửi đề xuất phân công";
                string trangThai = duyetNgay ? "Đã duyệt (có hiệu lực ngay)" : "Chờ duyệt (chờ Trưởng khoa phê duyệt)";
                ThongBaoKetQua = $"{nhan} #{kq.MaPC} cho {_lop.MaLHP} · GV: {txtGiaoVien.Text} ({cboVaiTro.Text}, {(int)nudSoTiet.Value} tiết) · Còn thiếu {kq.SoTietConLai} tiết.";
                ChiTietKetQua =
                    $"{nhan} thành công!\n\n" +
                    $"• Mã phân công: #{kq.MaPC}\n" +
                    $"• Lớp học phần: {_lop.MaLHP} — {_lop.TenMH}\n" +
                    $"• Giáo viên: {txtGiaoVien.Text}\n" +
                    $"• Vai trò & số tiết: {cboVaiTro.Text} · {(int)nudSoTiet.Value} tiết (ngày {dtpNgay.Value:dd/MM/yyyy})\n" +
                    $"• Trạng thái: {trangThai}\n" +
                    $"• Tiến độ lớp sau lưu: Giảng chính {kq.TietGiangChinh}/{_lop.SoTietYeuCau} tiết · Trợ giảng {kq.TietTroGiang} tiết · Còn thiếu {kq.SoTietConLai} tiết.";
            }
            else
            {
                var kq = await PhanCongBLL.CapNhat(_phien, _banGoc, _maGvDangChon, cboVaiTro.Text, (int)nudSoTiet.Value, dtpNgay.Value.Date);
                KetQuaDaLuu = kq;
                ThongBaoKetQua = $"Đã cập nhật phân công #{kq.MaPC} cho {_lop.MaLHP} · GV: {txtGiaoVien.Text} ({cboVaiTro.Text}, {(int)nudSoTiet.Value} tiết) · Còn thiếu {kq.SoTietConLai} tiết.";
                ChiTietKetQua =
                    $"Đã điều chỉnh phân công thành công!\n\n" +
                    $"• Mã phân công: #{kq.MaPC}\n" +
                    $"• Lớp học phần: {_lop.MaLHP} — {_lop.TenMH}\n" +
                    $"• Giáo viên mới: {txtGiaoVien.Text}\n" +
                    $"• Vai trò & số tiết: {cboVaiTro.Text} · {(int)nudSoTiet.Value} tiết (ngày {dtpNgay.Value:dd/MM/yyyy})\n" +
                    $"• Tiến độ lớp sau lưu: Giảng chính {kq.TietGiangChinh}/{_lop.SoTietYeuCau} tiết · Trợ giảng {kq.TietTroGiang} tiết · Còn thiếu {kq.SoTietConLai} tiết.";
            }
            DialogResult = DialogResult.OK;
            Close();
        });
    }
}
