namespace QuanLyPhanCongGiangDay.GUI;

partial class FrmNhapNoiDung
{
    private Label lblNhan = null!;
    private TextBox txtNoiDung = null!;
    private Button btnOk = null!;
    private Button btnHuy = null!;

    private void InitializeComponent()
    {
        lblNhan = new Label();
        txtNoiDung = new TextBox();
        btnOk = new Button();
        btnHuy = new Button();
        SuspendLayout();

        lblNhan.Name = "lblNhan";
        lblNhan.Left = 16;
        lblNhan.Top = 14;
        lblNhan.Width = 428;
        lblNhan.Height = 22;

        txtNoiDung.Name = "txtNoiDung";
        txtNoiDung.Left = 16;
        txtNoiDung.Top = 42;
        txtNoiDung.Width = 428;
        txtNoiDung.Height = 64;
        txtNoiDung.Multiline = true;
        txtNoiDung.MaxLength = 300;

        btnOk.Name = "btnOk";
        btnOk.Left = 270;
        btnOk.Top = 122;
        btnOk.Width = 85;
        btnOk.Height = 32;
        btnOk.Text = "Xác nhận";
        btnOk.DialogResult = DialogResult.OK;

        btnHuy.Name = "btnHuy";
        btnHuy.Left = 364;
        btnHuy.Top = 122;
        btnHuy.Width = 80;
        btnHuy.Height = 32;
        btnHuy.Text = "Hủy";
        btnHuy.DialogResult = DialogResult.Cancel;

        AutoScaleMode = AutoScaleMode.Font;
        AcceptButton = btnOk;
        CancelButton = btnHuy;
        ClientSize = new Size(460, 175);
        Controls.Add(lblNhan);
        Controls.Add(txtNoiDung);
        Controls.Add(btnOk);
        Controls.Add(btnHuy);
        Font = new Font("Segoe UI", 9.5F);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        Name = "FrmNhapNoiDung";
        StartPosition = FormStartPosition.CenterParent;

        ResumeLayout(false);
        PerformLayout();
    }
}
