using QuanLyPhanCongGiangDay.BLL;
using QuanLyPhanCongGiangDay.DTO;

namespace QuanLyPhanCongGiangDay.GUI;

public partial class FrmThemLichGiangDay : Form
{
    private readonly Phien _phien;
    private readonly DuLieuLich _duLieu;
    private readonly LichGiangDay? _banGoc;
    private bool _ban;
    internal int MaLichDaLuu { get; private set; }

    public FrmThemLichGiangDay()
    {
        InitializeComponent();
        AntdMilitaryDesignSystem.NangCapManHinh(this);
        ComboBoxTimKiemHelper.ChuanHoaTatCaComboBox(this);
        _phien = new Phien("", "", "");
        _duLieu = new DuLieuLich([], [], [], []);
    }

    internal FrmThemLichGiangDay(
        Phien phien, DuLieuLich duLieu, LichGiangDay? banGoc, DateTime? ngayMacDinh = null, int tietMacDinh = 1)
    {
        InitializeComponent();
        AntdMilitaryDesignSystem.NangCapManHinh(this);
        ComboBoxTimKiemHelper.ChuanHoaTatCaComboBox(this);
        _phien = phien;
        _duLieu = duLieu;
        _banGoc = banGoc;

        cboLop.DataSource = duLieu.LopHocPhan;
        cboPhong.DataSource = duLieu.PhongHoc;
        if (banGoc != null)
        {
            Text = $"Sửa buổi học #{banGoc.MaLich}";
            cboLop.SelectedValue = banGoc.MaLHP;
            cboPhong.SelectedValue = banGoc.MaPhong;
            dtpNgay.Value = banGoc.NgayHoc;
            nudTietBatDau.Value = banGoc.TietBatDau;
            nudTietKetThuc.Value = banGoc.TietKetThuc;
            cboTrangThai.SelectedItem = banGoc.TrangThai;
        }
        else
        {
            dtpNgay.Value = ngayMacDinh ?? DateTime.Today;
            int batDau = Math.Clamp(tietMacDinh, 1, 12);
            nudTietBatDau.Value = batDau;
            nudTietKetThuc.Value = Math.Min(12, batDau + 2);
            cboTrangThai.SelectedIndex = 0;
        }
        CapNhatThongTinLop();
        CapNhatThongTinNgayTiet();
    }

    private LuaChonLopLich? LopChon => cboLop.SelectedItem as LuaChonLopLich;
    private LuaChonPhongLich? PhongChon => cboPhong.SelectedItem as LuaChonPhongLich;

    private void CapNhatThongTinLop()
    {
        var lop = LopChon;
        if (lop == null)
        {
            lblThongTinLop.Text = "Chưa có lớp học phần.";
            cboGiaoVien.DataSource = null;
            CapNhatThongTinPhong();
            return;
        }
        lblThongTinLop.Text = $"{lop.TenMH} · {lop.TrangThai} · Sĩ số áp dụng: {lop.SiSoApDung} · Kỳ: {lop.NgayBatDau:dd/MM/yyyy} – {lop.NgayKetThuc:dd/MM/yyyy}";
        var dsGv = new List<LuaChonGvLich>();
        foreach (var gv in _duLieu.GiaoVienPhanCong)
            if (gv.MaLHP == lop.MaLHP) dsGv.Add(gv);
        if (dsGv.Count == 0) dsGv.Add(new LuaChonGvLich(null, lop.MaLHP, "", "(Chưa có giáo viên phân công)"));
        else if (dsGv.Count >= 2) dsGv.Insert(0, new LuaChonGvLich(null, lop.MaLHP, "", "(Cả lớp — tất cả giáo viên phân công)"));
        cboGiaoVien.DataSource = dsGv;
        if (_banGoc != null && _banGoc.MaLHP == lop.MaLHP && _banGoc.MaPC.HasValue)
        {
            int idx = dsGv.FindIndex(x => x.MaPC == _banGoc.MaPC);
            if (idx >= 0) cboGiaoVien.SelectedIndex = idx;
        }
        CapNhatThongTinPhong();
    }

    private void CapNhatThongTinPhong()
    {
        var lop = LopChon;
        var phong = PhongChon;
        if (phong == null) { lblThongTinPhong.Text = ""; return; }
        int siSo = lop?.SiSoApDung ?? 0;
        lblThongTinPhong.Text = siSo > phong.SucChua
            ? $"Sức chứa {phong.SucChua} chỗ không đủ cho sĩ số áp dụng {siSo}."
            : $"Sức chứa {phong.SucChua} chỗ ({(string.IsNullOrEmpty(phong.Toa) ? "Không rõ tòa" : phong.Toa)}) · Đạt yêu cầu sĩ số {siSo}.";
        lblThongTinPhong.ForeColor = siSo > phong.SucChua ? MilitaryTheme.Danger : MilitaryTheme.Primary;
    }

    private void CapNhatThongTinNgayTiet()
    {
        DateTime d = dtpNgay.Value.Date;
        string tenThu = d.DayOfWeek == DayOfWeek.Sunday ? "Chủ nhật (8)" : $"Thứ {(int)d.DayOfWeek + 1}";
        lblThongTinNgay.Text = $"{tenThu} · Ngày {d.Day:00}/{d.Month:00}/{d.Year} (theo quy ước cột tự tính)";
        int tu = (int)nudTietBatDau.Value, den = (int)nudTietKetThuc.Value;
        lblSoTiet.Text = tu <= den ? $"Số tiết tự tính: {den - tu + 1} (tiết {tu} – {den})" : $"Khoảng tiết không hợp lệ ({tu} > {den})";
        lblSoTiet.ForeColor = tu <= den ? MilitaryTheme.Primary : MilitaryTheme.Danger;
    }

    private void Lop_Changed(object? sender, EventArgs e) { if (!ComboBoxTimKiemHelper.DangLoc(cboLop)) CapNhatThongTinLop(); }
    private void Phong_Changed(object? sender, EventArgs e) { if (!ComboBoxTimKiemHelper.DangLoc(cboPhong)) CapNhatThongTinPhong(); }
    private void Ngay_Changed(object? sender, EventArgs e) => CapNhatThongTinNgayTiet();
    private void Tiet_Changed(object? sender, EventArgs e) => CapNhatThongTinNgayTiet();

    private async void GoiY_Click(object? sender, EventArgs e)
    {
        if (_ban) return;
        string maLhp = cboLop.SelectedValue as string ?? "";
        int? maPc = (cboGiaoVien.SelectedItem as LuaChonGvLich)?.MaPC;
        int soTiet = Math.Clamp((int)nudTietKetThuc.Value - (int)nudTietBatDau.Value + 1, 1, 12);
        _ban = true;
        Enabled = false;
        lblLoi.Text = "";
        try
        {
            var ds = await GoiYDaoTaoBLL.LayGoiYKhungLich(_phien, maLhp, dtpNgay.Value.Date, soTiet, maPc);
            if (IsDisposed) return;
            if (ds.Count == 0) { lblLoi.Text = "Không có phòng hoặc khung tiết trống phù hợp trong ngày đã chọn."; return; }
            var top = ds[0];
            cboPhong.SelectedValue = top.MaPhong;
            nudTietBatDau.Value = top.TietBatDau;
            nudTietKetThuc.Value = top.TietKetThuc;
            lblLoi.ForeColor = MilitaryTheme.Primary;
            lblLoi.Text = $"Gợi ý #1: Phòng {top.MaPhong} ({top.LyDo}).";
        }
        catch (Exception ex) when (ex is ArgumentException or InvalidOperationException or UnauthorizedAccessException)
        {
            if (!IsDisposed) { lblLoi.ForeColor = MilitaryTheme.Danger; lblLoi.Text = ex.Message; }
        }
        finally { _ban = false; if (!IsDisposed) Enabled = true; }
    }

    private async void Luu_Click(object? sender, EventArgs e)
    {
        if (_ban) return;
        string maLhp = cboLop.SelectedValue as string ?? "";
        string maPhong = cboPhong.SelectedValue as string ?? "";
        var chonGv = cboGiaoVien.SelectedItem as LuaChonGvLich;
        string? maGv = string.IsNullOrWhiteSpace(chonGv?.MaGV) ? null : chonGv.MaGV;
        int? maPc = chonGv?.MaPC;
        _ban = true;
        Enabled = false;
        lblLoi.Text = "";
        try
        {
            MaLichDaLuu = _banGoc == null
                ? await LichBLL.Them(_phien, maLhp, maPhong, dtpNgay.Value.Date, (int)nudTietBatDau.Value, (int)nudTietKetThuc.Value, cboTrangThai.Text, maGv, maPc)
                : await LichBLL.Sua(_phien, _banGoc, maLhp, maPhong, dtpNgay.Value.Date, (int)nudTietBatDau.Value, (int)nudTietKetThuc.Value, cboTrangThai.Text, maGv, maPc);
            DialogResult = DialogResult.OK;
            Close();
        }
        catch (Exception ex) when (ex is ArgumentException or InvalidOperationException or UnauthorizedAccessException)
        {
            if (!IsDisposed) lblLoi.Text = ex.Message;
        }
        finally
        {
            _ban = false;
            if (!IsDisposed) Enabled = true;
        }
    }
}
