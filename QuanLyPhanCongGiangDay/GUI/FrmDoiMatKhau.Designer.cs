namespace QuanLyPhanCongGiangDay.GUI;

partial class FrmDoiMatKhau
{
    private TableLayoutPanel khung = null!;
    private Label lblTieuDe = null!;
    private Label lblTaiKhoan = null!;
    private Label lblCu = null!;
    private TextBox txtMatKhauCu = null!;
    private Label lblMoi = null!;
    private TextBox txtMatKhauMoi = null!;
    private Label lblXacNhan = null!;
    private TextBox txtXacNhan = null!;
    private CheckBox chkHien = null!;
    private Label lblBao = null!;
    private FlowLayoutPanel pnlNut = null!;
    private Button btnLuu = null!;
    private Button btnHuy = null!;

    private void InitializeComponent()
    {
        khung = new TableLayoutPanel();
        lblTieuDe = new Label();
        lblTaiKhoan = new Label();
        lblCu = new Label();
        txtMatKhauCu = new TextBox();
        lblMoi = new Label();
        txtMatKhauMoi = new TextBox();
        lblXacNhan = new Label();
        txtXacNhan = new TextBox();
        chkHien = new CheckBox();
        lblBao = new Label();
        pnlNut = new FlowLayoutPanel();
        btnHuy = new Button();
        btnLuu = new Button();
        khung.SuspendLayout();
        pnlNut.SuspendLayout();
        SuspendLayout();
        // 
        // khung
        // 
        khung.BackColor = Color.FromArgb(243, 245, 239);
        khung.ColumnCount = 1;
        khung.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        khung.Controls.Add(lblTieuDe, 0, 0);
        khung.Controls.Add(lblTaiKhoan, 0, 1);
        khung.Controls.Add(lblCu, 0, 2);
        khung.Controls.Add(txtMatKhauCu, 0, 3);
        khung.Controls.Add(lblMoi, 0, 4);
        khung.Controls.Add(txtMatKhauMoi, 0, 5);
        khung.Controls.Add(lblXacNhan, 0, 6);
        khung.Controls.Add(txtXacNhan, 0, 7);
        khung.Controls.Add(chkHien, 0, 8);
        khung.Controls.Add(lblBao, 0, 9);
        khung.Controls.Add(pnlNut, 0, 10);
        khung.Dock = DockStyle.Fill;
        khung.Location = new Point(0, 0);
        khung.Name = "khung";
        khung.Padding = new Padding(22, 18, 22, 18);
        khung.RowCount = 11;
        khung.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        khung.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        khung.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        khung.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        khung.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        khung.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        khung.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        khung.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        khung.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        khung.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        khung.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        khung.Size = new Size(440, 430);
        khung.TabIndex = 0;
        // 
        // lblTieuDe
        // 
        lblTieuDe.AutoSize = true;
        lblTieuDe.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
        lblTieuDe.ForeColor = Color.FromArgb(35, 61, 36);
        lblTieuDe.Margin = new Padding(0, 0, 0, 2);
        lblTieuDe.Name = "lblTieuDe";
        lblTieuDe.TabIndex = 0;
        lblTieuDe.Text = "ĐỔI MẬT KHẨU CÁ NHÂN";
        // 
        // lblTaiKhoan
        // 
        lblTaiKhoan.AutoSize = true;
        lblTaiKhoan.Font = new Font("Segoe UI", 9.5F);
        lblTaiKhoan.ForeColor = Color.FromArgb(53, 78, 50);
        lblTaiKhoan.Margin = new Padding(0, 0, 0, 10);
        lblTaiKhoan.Name = "lblTaiKhoan";
        lblTaiKhoan.TabIndex = 1;
        lblTaiKhoan.Text = "";
        // 
        // lblCu
        // 
        lblCu.AutoSize = true;
        lblCu.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        lblCu.ForeColor = Color.FromArgb(35, 61, 36);
        lblCu.Margin = new Padding(0, 6, 0, 3);
        lblCu.Name = "lblCu";
        lblCu.TabIndex = 2;
        lblCu.Text = "Mật khẩu hiện tại";
        // 
        // txtMatKhauCu
        // 
        txtMatKhauCu.Dock = DockStyle.Top;
        txtMatKhauCu.Font = new Font("Segoe UI", 10.5F);
        txtMatKhauCu.Margin = new Padding(0, 0, 0, 4);
        txtMatKhauCu.MaxLength = 100;
        txtMatKhauCu.Name = "txtMatKhauCu";
        txtMatKhauCu.TabIndex = 3;
        txtMatKhauCu.UseSystemPasswordChar = true;
        // 
        // lblMoi
        // 
        lblMoi.AutoSize = true;
        lblMoi.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        lblMoi.ForeColor = Color.FromArgb(35, 61, 36);
        lblMoi.Margin = new Padding(0, 6, 0, 3);
        lblMoi.Name = "lblMoi";
        lblMoi.TabIndex = 4;
        lblMoi.Text = "Mật khẩu mới (6–100 ký tự)";
        // 
        // txtMatKhauMoi
        // 
        txtMatKhauMoi.Dock = DockStyle.Top;
        txtMatKhauMoi.Font = new Font("Segoe UI", 10.5F);
        txtMatKhauMoi.Margin = new Padding(0, 0, 0, 4);
        txtMatKhauMoi.MaxLength = 100;
        txtMatKhauMoi.Name = "txtMatKhauMoi";
        txtMatKhauMoi.TabIndex = 5;
        txtMatKhauMoi.UseSystemPasswordChar = true;
        // 
        // lblXacNhan
        // 
        lblXacNhan.AutoSize = true;
        lblXacNhan.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        lblXacNhan.ForeColor = Color.FromArgb(35, 61, 36);
        lblXacNhan.Margin = new Padding(0, 6, 0, 3);
        lblXacNhan.Name = "lblXacNhan";
        lblXacNhan.TabIndex = 6;
        lblXacNhan.Text = "Xác nhận mật khẩu mới";
        // 
        // txtXacNhan
        // 
        txtXacNhan.Dock = DockStyle.Top;
        txtXacNhan.Font = new Font("Segoe UI", 10.5F);
        txtXacNhan.Margin = new Padding(0, 0, 0, 4);
        txtXacNhan.MaxLength = 100;
        txtXacNhan.Name = "txtXacNhan";
        txtXacNhan.TabIndex = 7;
        txtXacNhan.UseSystemPasswordChar = true;
        // 
        // chkHien
        // 
        chkHien.AutoSize = true;
        chkHien.Font = new Font("Segoe UI", 9.5F);
        chkHien.ForeColor = Color.FromArgb(35, 61, 36);
        chkHien.Margin = new Padding(0, 6, 0, 8);
        chkHien.Name = "chkHien";
        chkHien.TabIndex = 8;
        chkHien.Text = "Hiện mật khẩu";
        // 
        // lblBao
        // 
        lblBao.AutoSize = true;
        lblBao.Font = new Font("Segoe UI", 9.5F);
        lblBao.ForeColor = Color.FromArgb(168, 50, 50);
        lblBao.Margin = new Padding(0, 0, 0, 10);
        lblBao.MaximumSize = new Size(380, 0);
        lblBao.Name = "lblBao";
        lblBao.TabIndex = 9;
        // 
        // pnlNut
        // 
        pnlNut.AutoSize = true;
        pnlNut.Controls.Add(btnHuy);
        pnlNut.Controls.Add(btnLuu);
        pnlNut.Dock = DockStyle.Fill;
        pnlNut.FlowDirection = FlowDirection.RightToLeft;
        pnlNut.Margin = new Padding(0, 4, 0, 0);
        pnlNut.Name = "pnlNut";
        pnlNut.TabIndex = 10;
        // 
        // btnHuy
        // 
        btnHuy.BackColor = Color.White;
        btnHuy.DialogResult = DialogResult.Cancel;
        btnHuy.FlatAppearance.BorderColor = Color.FromArgb(205, 213, 199);
        btnHuy.FlatStyle = FlatStyle.Flat;
        btnHuy.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        btnHuy.ForeColor = Color.FromArgb(35, 61, 36);
        btnHuy.Margin = new Padding(0);
        btnHuy.Name = "btnHuy";
        btnHuy.Size = new Size(90, 36);
        btnHuy.TabIndex = 0;
        btnHuy.Text = "Hủy";
        btnHuy.UseVisualStyleBackColor = false;
        // 
        // btnLuu
        // 
        btnLuu.BackColor = Color.FromArgb(53, 78, 50);
        btnLuu.FlatAppearance.BorderSize = 0;
        btnLuu.FlatStyle = FlatStyle.Flat;
        btnLuu.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        btnLuu.ForeColor = Color.White;
        btnLuu.Margin = new Padding(0, 0, 8, 0);
        btnLuu.Name = "btnLuu";
        btnLuu.Size = new Size(136, 36);
        btnLuu.TabIndex = 1;
        btnLuu.Text = "Lưu mật khẩu";
        btnLuu.UseVisualStyleBackColor = false;
        // 
        // FrmDoiMatKhau
        // 
        AcceptButton = btnLuu;
        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        CancelButton = btnHuy;
        ClientSize = new Size(440, 430);
        Controls.Add(khung);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        Name = "FrmDoiMatKhau";
        StartPosition = FormStartPosition.CenterParent;
        Text = "Đổi mật khẩu";
        khung.ResumeLayout(false);
        khung.PerformLayout();
        pnlNut.ResumeLayout(false);
        ResumeLayout(false);
    }
}
