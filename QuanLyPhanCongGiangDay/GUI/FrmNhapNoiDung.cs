namespace QuanLyPhanCongGiangDay.GUI;

internal sealed partial class FrmNhapNoiDung : Form
{
    internal string NoiDung => txtNoiDung.Text.Trim();

    public FrmNhapNoiDung() { InitializeComponent(); }

    internal FrmNhapNoiDung(string tieuDe, string nhan, string macDinh, string nutOkText = "Xác nhận")
    {
        InitializeComponent();
        Text = tieuDe;
        lblNhan.Text = nhan;
        lblNhan.ForeColor = MilitaryTheme.Primary;
        txtNoiDung.Text = macDinh;
        btnOk.Text = nutOkText;
        BackColor = MilitaryTheme.Nen;
        MilitaryTheme.GanTrangThaiNut(btnOk, MilitaryTheme.Primary, Color.White);
        MilitaryTheme.GanTrangThaiNut(btnHuy, Color.White, MilitaryTheme.Primary);
        AntdMilitaryDesignSystem.NangCapManHinh(this);
    }
}
