using QuanLyPhanCongGiangDay.DTO;

namespace QuanLyPhanCongGiangDay.GUI;

public partial class FrmTaoPhieuKhoa : Form
{
    private readonly DuLieuPhieuPhanCong _dl;
    private readonly Dictionary<string, int>? _monHienCo;

    internal string MaHK => cboHocKy.SelectedValue as string ?? "";
    internal string MaBM => cboBoMon.SelectedValue as string ?? "";
    internal bool TaoTatCaBoMon => chkTaoTatCaBoMon.Visible && chkTaoTatCaBoMon.Checked;
    internal DateTime? HanNop => dtpHanNop.Checked ? dtpHanNop.Value.Date : null;
    internal string GhiChuKhoa => txtGhiChu.Text.Trim();
    internal List<MonGiaoKhoa> DanhSachMon { get; private set; } = [];

    public FrmTaoPhieuKhoa() : this(new DuLieuPhieuPhanCong([],[],[],[],[]),null,(string?)null) { }

    internal FrmTaoPhieuKhoa(DuLieuPhieuPhanCong dl, string? macDinhHk, string? macDinhBm)
    {
        _dl = dl;
        InitializeComponent();
        MilitaryTheme.GanTrangThaiNut(btnLuu, MilitaryTheme.Primary, Color.White);
        MilitaryTheme.GanTrangThaiNut(btnHuy, Color.White, MilitaryTheme.Primary);
        AntdMilitaryDesignSystem.NangCapManHinh(this);
        MilitaryTheme.ChuanHoaTatCaBang(this);
        dgvMonHoc.ReadOnly = false;
        colMonSoTietGiao.ReadOnly = false;
        dgvMonHoc.EditMode = DataGridViewEditMode.EditOnEnter;
        dgvMonHoc.CellClick += (_, e) =>
        {
            if (e.RowIndex >= 0 && e.ColumnIndex == colMonSoTietGiao.Index)
                dgvMonHoc.BeginEdit(true);
        };

        cboHocKy.DisplayMember = "HienThi";
        cboHocKy.ValueMember = "MaHK";
        cboHocKy.DataSource = dl.HocKy.ToList();
        if (!string.IsNullOrEmpty(macDinhHk)) cboHocKy.SelectedValue = macDinhHk;

        cboBoMon.DisplayMember = "TenBM";
        cboBoMon.ValueMember = "MaBM";
        cboBoMon.DataSource = dl.BoMon.ToList();
        if (!string.IsNullOrEmpty(macDinhBm)) cboBoMon.SelectedValue = macDinhBm;

        dtpHanNop.Value = DateTime.Today.AddDays(7);
        dtpHanNop.Checked = true;
        chkTaoTatCaBoMon.Visible = dl.BoMon.Count > 1;
        NapMonTheoBoMon();
    }

    internal FrmTaoPhieuKhoa(DuLieuPhieuPhanCong dl, PhieuPhanCong phieuSua, List<ChiTietPhieuPc> chiTietHienTai)
        : this(dl, phieuSua.MaHK, phieuSua.MaBM)
    {
        _monHienCo = chiTietHienTai
            .GroupBy(x => x.MaMH, StringComparer.OrdinalIgnoreCase)
            .ToDictionary(g => g.Key, g => g.First().SoTietMon, StringComparer.OrdinalIgnoreCase);

        Text = $"Sửa phiếu phân công #{phieuSua.MaPhieu} · {phieuSua.TenBM}";
        btnLuu.Text = "Lưu thay đổi phiếu";
        cboHocKy.Enabled = false;
        cboBoMon.Enabled = false;
        chkTaoTatCaBoMon.Visible = false;
        if (phieuSua.HanNop.HasValue)
        {
            dtpHanNop.Value = phieuSua.HanNop.Value;
            dtpHanNop.Checked = true;
        }
        else
        {
            dtpHanNop.Checked = false;
        }
        txtGhiChu.Text = phieuSua.GhiChu;
        NapMonTheoBoMon();
    }

    private void BoMon_SelectedIndexChanged(object? sender, EventArgs e) => NapMonTheoBoMon();

    private void TaoTatCaBoMon_CheckedChanged(object? sender, EventArgs e)
    {
        bool hangLoat = chkTaoTatCaBoMon.Checked;
        cboBoMon.Enabled = !hangLoat;
        dgvMonHoc.Enabled = !hangLoat;
        btnLuu.Text = hangLoat ? "Tạo hàng loạt cho cả Khoa" : "Tạo & Gửi về Bộ môn";
    }

    private void NapMonTheoBoMon()
    {
        dgvMonHoc.Rows.Clear();
        string maBm = MaBM;
        foreach (var mh in _dl.MonHoc.Where(m => m.MaBM == maBm))
        {
            bool chon = _monHienCo == null || _monHienCo.ContainsKey(mh.MaMH);
            int soTiet = _monHienCo != null && _monHienCo.TryGetValue(mh.MaMH, out int cu) ? cu : mh.TongSoTiet;
            dgvMonHoc.Rows.Add(chon, mh.MaMH, mh.TenMH, mh.SoTinChi, mh.SoTietLT, mh.SoTietTH, soTiet);
        }
    }

    private void Luu_Click(object? sender, EventArgs e)
    {
        dgvMonHoc.EndEdit();
        if (string.IsNullOrEmpty(MaHK))
        {
            MessageBox.Show(this, "Vui lòng chọn Học kỳ.", "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }
        if (TaoTatCaBoMon)
        {
            DialogResult = DialogResult.OK;
            Close();
            return;
        }
        if (string.IsNullOrEmpty(MaBM))
        {
            MessageBox.Show(this, "Vui lòng chọn Bộ môn.", "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }
        var ds = new List<MonGiaoKhoa>();
        foreach (DataGridViewRow r in dgvMonHoc.Rows)
        {
            bool chon = r.Cells[0].Value is bool b && b;
            if (!chon) continue;
            string maMh = Convert.ToString(r.Cells[1].Value) ?? "";
            if (!int.TryParse(Convert.ToString(r.Cells[6].Value), out int soTiet) || soTiet <= 0)
            {
                MessageBox.Show(this, $"Số tiết giao của môn {maMh} phải là số nguyên lớn hơn 0.", "Dữ liệu chưa hợp lệ", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            ds.Add(new MonGiaoKhoa(maMh, soTiet));
        }
        if (ds.Count == 0)
        {
            MessageBox.Show(this, "Chọn ít nhất một môn học để gửi về Bộ môn.", "Thiếu môn học", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }
        DanhSachMon = ds;
        DialogResult = DialogResult.OK;
        Close();
    }

    private void Huy_Click(object? sender, EventArgs e)
    {
        DialogResult = DialogResult.Cancel;
        Close();
    }
}
