namespace QuanLyPhanCongGiangDay.GUI;

partial class FrmBoMonPhanCongPhieu
{
    private Label lblGiaoVien = null!;
    private ComboBox cboGv = null!;
    private Label lblVaiTro = null!;
    private ComboBox cboVt = null!;
    private Label lblSoTiet = null!;
    private NumericUpDown nudTiet = null!;
    private Label lblGhiChu = null!;
    private TextBox txtGc = null!;
    private CheckBox chkThemMoi = null!;
    private Button btnLuu = null!;
    private Button btnThoat = null!;

    private void InitializeComponent()
    {
        lblGiaoVien = new Label();
        cboGv = new ComboBox();
        lblVaiTro = new Label();
        cboVt = new ComboBox();
        lblSoTiet = new Label();
        nudTiet = new NumericUpDown();
        lblGhiChu = new Label();
        txtGc = new TextBox();
        chkThemMoi = new CheckBox();
        btnLuu = new Button();
        btnThoat = new Button();
        ((System.ComponentModel.ISupportInitialize)nudTiet).BeginInit();
        SuspendLayout();

        lblGiaoVien.Name = "lblGiaoVien";
        lblGiaoVien.Left = 16;
        lblGiaoVien.Top = 22;
        lblGiaoVien.Width = 110;
        lblGiaoVien.Text = "Giảng viên:";

        cboGv.Name = "cboGv";
        cboGv.Left = 130;
        cboGv.Top = 18;
        cboGv.Width = 315;
        cboGv.DropDownStyle = ComboBoxStyle.DropDownList;

        lblVaiTro.Name = "lblVaiTro";
        lblVaiTro.Left = 16;
        lblVaiTro.Top = 60;
        lblVaiTro.Width = 110;
        lblVaiTro.Text = "Vai trò:";

        cboVt.Name = "cboVt";
        cboVt.Left = 130;
        cboVt.Top = 56;
        cboVt.Width = 170;
        cboVt.DropDownStyle = ComboBoxStyle.DropDownList;
        cboVt.Items.AddRange(new object[] { "Giảng chính", "Trợ giảng" });

        lblSoTiet.Name = "lblSoTiet";
        lblSoTiet.Left = 16;
        lblSoTiet.Top = 98;
        lblSoTiet.Width = 110;
        lblSoTiet.Text = "Số tiết PC:";

        nudTiet.Name = "nudTiet";
        nudTiet.Left = 130;
        nudTiet.Top = 94;
        nudTiet.Width = 110;
        nudTiet.Minimum = 1;
        nudTiet.Maximum = 500;

        lblGhiChu.Name = "lblGhiChu";
        lblGhiChu.Left = 16;
        lblGhiChu.Top = 136;
        lblGhiChu.Width = 110;
        lblGhiChu.Text = "Ghi chú:";

        txtGc.Name = "txtGc";
        txtGc.Left = 130;
        txtGc.Top = 132;
        txtGc.Width = 315;
        txtGc.MaxLength = 200;

        chkThemMoi.Name = "chkThemMoi";
        chkThemMoi.Left = 130;
        chkThemMoi.Top = 166;
        chkThemMoi.Width = 315;
        chkThemMoi.Text = "Thêm thành dòng GV mới cho cùng môn học này";

        btnLuu.Name = "btnLuu";
        btnLuu.Left = 265;
        btnLuu.Top = 206;
        btnLuu.Width = 90;
        btnLuu.Height = 32;
        btnLuu.Text = "Lưu";
        btnLuu.DialogResult = DialogResult.OK;

        btnThoat.Name = "btnThoat";
        btnThoat.Left = 365;
        btnThoat.Top = 206;
        btnThoat.Width = 80;
        btnThoat.Height = 32;
        btnThoat.Text = "Hủy";
        btnThoat.DialogResult = DialogResult.Cancel;

        AutoScaleMode = AutoScaleMode.Font;
        AcceptButton = btnLuu;
        CancelButton = btnThoat;
        ClientSize = new Size(470, 260);
        Controls.Add(lblGiaoVien);
        Controls.Add(cboGv);
        Controls.Add(lblVaiTro);
        Controls.Add(cboVt);
        Controls.Add(lblSoTiet);
        Controls.Add(nudTiet);
        Controls.Add(lblGhiChu);
        Controls.Add(txtGc);
        Controls.Add(chkThemMoi);
        Controls.Add(btnLuu);
        Controls.Add(btnThoat);
        Font = new Font("Segoe UI", 9.5F);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        Name = "FrmBoMonPhanCongPhieu";
        StartPosition = FormStartPosition.CenterParent;

        ((System.ComponentModel.ISupportInitialize)nudTiet).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }
}
