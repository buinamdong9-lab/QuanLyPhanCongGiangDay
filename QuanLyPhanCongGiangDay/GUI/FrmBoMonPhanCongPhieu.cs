using QuanLyPhanCongGiangDay.DTO;

namespace QuanLyPhanCongGiangDay.GUI;

internal sealed partial class FrmBoMonPhanCongPhieu : Form
{
    internal string MaGv => cboGv.SelectedValue as string ?? "";
    internal string VaiTro => cboVt.Text;
    internal int SoTiet => (int)nudTiet.Value;
    internal string GhiChu => txtGc.Text;
    internal bool ThemDongMoi => chkThemMoi.Checked;

    public FrmBoMonPhanCongPhieu() { InitializeComponent(); }

    internal FrmBoMonPhanCongPhieu(ChiTietPhieuPc ct, List<GiaoVienPhieuItem> dsGv)
    {
        InitializeComponent();
        Text = $"Phân công giảng viên · {ct.MaMH} - {ct.TenMH}";
        cboGv.DisplayMember = "HienThi";
        cboGv.ValueMember = "MaGV";
        cboGv.DataSource = dsGv;
        if (!string.IsNullOrEmpty(ct.MaGV)) cboGv.SelectedValue = ct.MaGV;

        cboVt.SelectedItem = string.IsNullOrEmpty(ct.VaiTro) ? "Giảng chính" : ct.VaiTro;
        nudTiet.Value = ct.SoTietPhanCong > 0 ? ct.SoTietPhanCong : ct.SoTietMon;
        txtGc.Text = ct.GhiChu;
        chkThemMoi.Checked = false;
        chkThemMoi.Enabled = !string.IsNullOrEmpty(ct.MaGV);

        BackColor = MilitaryTheme.Nen;
        MilitaryTheme.GanTrangThaiNut(btnLuu, MilitaryTheme.Primary, Color.White);
        MilitaryTheme.GanTrangThaiNut(btnThoat, Color.White, MilitaryTheme.Primary);
        AntdMilitaryDesignSystem.NangCapManHinh(this);
        ComboBoxTimKiemHelper.ChuanHoaTatCaComboBox(this);
    }
}
