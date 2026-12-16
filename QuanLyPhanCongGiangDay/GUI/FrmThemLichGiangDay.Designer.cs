namespace QuanLyPhanCongGiangDay.GUI;

partial class FrmThemLichGiangDay
{
    private TableLayoutPanel khung = null!;
    private Label lblLop = null!;
    private ComboBox cboLop = null!;
    private Label lblThongTinLop = null!;
    private Label lblGiaoVien = null!;
    private ComboBox cboGiaoVien = null!;
    private Label lblPhong = null!;
    private ComboBox cboPhong = null!;
    private Label lblThongTinPhong = null!;
    private Label lblNgay = null!;
    private DateTimePicker dtpNgay = null!;
    private Label lblThongTinNgay = null!;
    private Label lblTietBatDau = null!;
    private NumericUpDown nudTietBatDau = null!;
    private Label lblTietKetThuc = null!;
    private NumericUpDown nudTietKetThuc = null!;
    private Label lblSoTiet = null!;
    private Label lblTrangThai = null!;
    private ComboBox cboTrangThai = null!;
    private Label lblLoi = null!;
    private FlowLayoutPanel pnlNut = null!;
    private Button btnLuu = null!;
    private Button btnHuy = null!;
    private Button btnGoiY = null!;

    private void InitializeComponent()
    {
        khung = new TableLayoutPanel();
        lblLop = new Label();
        cboLop = new ComboBox();
        lblThongTinLop = new Label();
        lblGiaoVien = new Label();
        cboGiaoVien = new ComboBox();
        lblPhong = new Label();
        cboPhong = new ComboBox();
        lblThongTinPhong = new Label();
        lblNgay = new Label();
        dtpNgay = new DateTimePicker();
        lblThongTinNgay = new Label();
        lblTietBatDau = new Label();
        nudTietBatDau = new NumericUpDown();
        lblTietKetThuc = new Label();
        nudTietKetThuc = new NumericUpDown();
        lblSoTiet = new Label();
        lblTrangThai = new Label();
        cboTrangThai = new ComboBox();
        lblLoi = new Label();
        pnlNut = new FlowLayoutPanel();
        btnLuu = new Button();
        btnHuy = new Button();
        btnGoiY = new Button();
        khung.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)nudTietBatDau).BeginInit();
        ((System.ComponentModel.ISupportInitialize)nudTietKetThuc).BeginInit();
        pnlNut.SuspendLayout();
        SuspendLayout();
        // 
        // khung
        // 
        khung.BackColor = Color.FromArgb(243, 245, 239);
        khung.ColumnCount = 2;
        khung.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 145F));
        khung.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        khung.Controls.Add(lblLop, 0, 0);
        khung.Controls.Add(cboLop, 1, 0);
        khung.Controls.Add(lblThongTinLop, 1, 1);
        khung.Controls.Add(lblGiaoVien, 0, 2);
        khung.Controls.Add(cboGiaoVien, 1, 2);
        khung.Controls.Add(lblPhong, 0, 3);
        khung.Controls.Add(cboPhong, 1, 3);
        khung.Controls.Add(lblThongTinPhong, 1, 4);
        khung.Controls.Add(lblNgay, 0, 5);
        khung.Controls.Add(dtpNgay, 1, 5);
        khung.Controls.Add(lblThongTinNgay, 1, 6);
        khung.Controls.Add(lblTietBatDau, 0, 7);
        khung.Controls.Add(nudTietBatDau, 1, 7);
        khung.Controls.Add(lblTietKetThuc, 0, 8);
        khung.Controls.Add(nudTietKetThuc, 1, 8);
        khung.Controls.Add(lblSoTiet, 1, 9);
        khung.Controls.Add(lblTrangThai, 0, 10);
        khung.Controls.Add(cboTrangThai, 1, 10);
        khung.Controls.Add(lblLoi, 0, 11);
        khung.Controls.Add(pnlNut, 0, 12);
        khung.Dock = DockStyle.Fill;
        khung.Location = new Point(0, 0);
        khung.Name = "khung";
        khung.Padding = new Padding(18);
        khung.RowCount = 13;
        khung.RowStyles.Add(new RowStyle());
        khung.RowStyles.Add(new RowStyle());
        khung.RowStyles.Add(new RowStyle());
        khung.RowStyles.Add(new RowStyle());
        khung.RowStyles.Add(new RowStyle());
        khung.RowStyles.Add(new RowStyle());
        khung.RowStyles.Add(new RowStyle());
        khung.RowStyles.Add(new RowStyle());
        khung.RowStyles.Add(new RowStyle());
        khung.RowStyles.Add(new RowStyle());
        khung.RowStyles.Add(new RowStyle());
        khung.RowStyles.Add(new RowStyle());
        khung.RowStyles.Add(new RowStyle());
        khung.Size = new Size(1032, 594);
        khung.TabIndex = 0;
        // 
        // lblLop
        // 
        lblLop.Anchor = AnchorStyles.Left;
        lblLop.AutoSize = true;
        lblLop.Location = new Point(21, 25);
        lblLop.Name = "lblLop";
        lblLop.Size = new Size(127, 25);
        lblLop.TabIndex = 0;
        lblLop.Text = "Lớp học phần";
        // 
        // cboLop
        // 
        cboLop.AccessibleName = "Lớp học phần";
        cboLop.DisplayMember = "HienThi";
        cboLop.Dock = DockStyle.Top;
        cboLop.DropDownStyle = ComboBoxStyle.DropDownList;
        cboLop.Location = new Point(166, 21);
        cboLop.Name = "cboLop";
        cboLop.Size = new Size(845, 33);
        cboLop.TabIndex = 0;
        cboLop.ValueMember = "MaLHP";
        cboLop.SelectedIndexChanged += Lop_Changed;
        // 
        // lblThongTinLop
        // 
        lblThongTinLop.AutoSize = true;
        lblThongTinLop.Font = new Font("Segoe UI", 9.5F);
        lblThongTinLop.ForeColor = Color.FromArgb(53, 78, 50);
        lblThongTinLop.Location = new Point(166, 57);
        lblThongTinLop.Margin = new Padding(3, 0, 3, 6);
        lblThongTinLop.Name = "lblThongTinLop";
        lblThongTinLop.Size = new Size(0, 21);
        lblThongTinLop.TabIndex = 1;
        // 
        // lblGiaoVien
        // 
        lblGiaoVien.Anchor = AnchorStyles.Left;
        lblGiaoVien.AutoSize = true;
        lblGiaoVien.Location = new Point(21, 91);
        lblGiaoVien.Name = "lblGiaoVien";
        lblGiaoVien.Size = new Size(119, 25);
        lblGiaoVien.TabIndex = 2;
        lblGiaoVien.Text = "Giáo viên PC";
        // 
        // cboGiaoVien
        // 
        cboGiaoVien.AccessibleName = "Giáo viên đã phân công";
        cboGiaoVien.DisplayMember = "HienThi";
        cboGiaoVien.Dock = DockStyle.Top;
        cboGiaoVien.DropDownStyle = ComboBoxStyle.DropDownList;
        cboGiaoVien.Location = new Point(166, 87);
        cboGiaoVien.Name = "cboGiaoVien";
        cboGiaoVien.Size = new Size(845, 33);
        cboGiaoVien.TabIndex = 1;
        cboGiaoVien.ValueMember = "MaGV";
        // 
        // lblPhong
        // 
        lblPhong.Anchor = AnchorStyles.Left;
        lblPhong.AutoSize = true;
        lblPhong.Location = new Point(21, 130);
        lblPhong.Name = "lblPhong";
        lblPhong.Size = new Size(103, 25);
        lblPhong.TabIndex = 3;
        lblPhong.Text = "Phòng học";
        // 
        // cboPhong
        // 
        cboPhong.AccessibleName = "Phòng học";
        cboPhong.DisplayMember = "HienThi";
        cboPhong.Dock = DockStyle.Top;
        cboPhong.DropDownStyle = ComboBoxStyle.DropDownList;
        cboPhong.Location = new Point(166, 126);
        cboPhong.Name = "cboPhong";
        cboPhong.Size = new Size(845, 33);
        cboPhong.TabIndex = 2;
        cboPhong.ValueMember = "MaPhong";
        cboPhong.SelectedIndexChanged += Phong_Changed;
        // 
        // lblThongTinPhong
        // 
        lblThongTinPhong.AutoSize = true;
        lblThongTinPhong.Font = new Font("Segoe UI", 9.5F);
        lblThongTinPhong.Location = new Point(166, 162);
        lblThongTinPhong.Margin = new Padding(3, 0, 3, 6);
        lblThongTinPhong.Name = "lblThongTinPhong";
        lblThongTinPhong.Size = new Size(0, 21);
        lblThongTinPhong.TabIndex = 4;
        // 
        // lblNgay
        // 
        lblNgay.Anchor = AnchorStyles.Left;
        lblNgay.AutoSize = true;
        lblNgay.Location = new Point(21, 195);
        lblNgay.Name = "lblNgay";
        lblNgay.Size = new Size(92, 25);
        lblNgay.TabIndex = 5;
        lblNgay.Text = "Ngày học";
        // 
        // dtpNgay
        // 
        dtpNgay.AccessibleName = "Ngày học";
        dtpNgay.Dock = DockStyle.Top;
        dtpNgay.Format = DateTimePickerFormat.Short;
        dtpNgay.Location = new Point(166, 192);
        dtpNgay.Name = "dtpNgay";
        dtpNgay.Size = new Size(845, 32);
        dtpNgay.TabIndex = 3;
        dtpNgay.ValueChanged += Ngay_Changed;
        // 
        // lblThongTinNgay
        // 
        lblThongTinNgay.AutoSize = true;
        lblThongTinNgay.Font = new Font("Segoe UI", 9.5F);
        lblThongTinNgay.ForeColor = Color.FromArgb(53, 78, 50);
        lblThongTinNgay.Location = new Point(166, 227);
        lblThongTinNgay.Margin = new Padding(3, 0, 3, 6);
        lblThongTinNgay.Name = "lblThongTinNgay";
        lblThongTinNgay.Size = new Size(0, 21);
        lblThongTinNgay.TabIndex = 6;
        // 
        // lblTietBatDau
        // 
        lblTietBatDau.Anchor = AnchorStyles.Left;
        lblTietBatDau.AutoSize = true;
        lblTietBatDau.Location = new Point(21, 260);
        lblTietBatDau.Name = "lblTietBatDau";
        lblTietBatDau.Size = new Size(112, 25);
        lblTietBatDau.TabIndex = 7;
        lblTietBatDau.Text = "Tiết bắt đầu";
        // 
        // nudTietBatDau
        // 
        nudTietBatDau.AccessibleName = "Tiết bắt đầu";
        nudTietBatDau.Dock = DockStyle.Top;
        nudTietBatDau.Location = new Point(166, 257);
        nudTietBatDau.Maximum = new decimal(new int[] { 12, 0, 0, 0 });
        nudTietBatDau.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
        nudTietBatDau.Name = "nudTietBatDau";
        nudTietBatDau.Size = new Size(845, 32);
        nudTietBatDau.TabIndex = 4;
        nudTietBatDau.Value = new decimal(new int[] { 1, 0, 0, 0 });
        nudTietBatDau.ValueChanged += Tiet_Changed;
        // 
        // lblTietKetThuc
        // 
        lblTietKetThuc.Anchor = AnchorStyles.Left;
        lblTietKetThuc.AutoSize = true;
        lblTietKetThuc.Location = new Point(21, 298);
        lblTietKetThuc.Name = "lblTietKetThuc";
        lblTietKetThuc.Size = new Size(115, 25);
        lblTietKetThuc.TabIndex = 8;
        lblTietKetThuc.Text = "Tiết kết thúc";
        // 
        // nudTietKetThuc
        // 
        nudTietKetThuc.AccessibleName = "Tiết kết thúc";
        nudTietKetThuc.Dock = DockStyle.Top;
        nudTietKetThuc.Location = new Point(166, 295);
        nudTietKetThuc.Maximum = new decimal(new int[] { 12, 0, 0, 0 });
        nudTietKetThuc.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
        nudTietKetThuc.Name = "nudTietKetThuc";
        nudTietKetThuc.Size = new Size(845, 32);
        nudTietKetThuc.TabIndex = 5;
        nudTietKetThuc.Value = new decimal(new int[] { 3, 0, 0, 0 });
        nudTietKetThuc.ValueChanged += Tiet_Changed;
        // 
        // lblSoTiet
        // 
        lblSoTiet.AutoSize = true;
        lblSoTiet.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        lblSoTiet.Location = new Point(166, 330);
        lblSoTiet.Margin = new Padding(3, 0, 3, 6);
        lblSoTiet.Name = "lblSoTiet";
        lblSoTiet.Size = new Size(0, 21);
        lblSoTiet.TabIndex = 9;
        // 
        // lblTrangThai
        // 
        lblTrangThai.Anchor = AnchorStyles.Left;
        lblTrangThai.AutoSize = true;
        lblTrangThai.Location = new Point(21, 364);
        lblTrangThai.Name = "lblTrangThai";
        lblTrangThai.Size = new Size(96, 25);
        lblTrangThai.TabIndex = 10;
        lblTrangThai.Text = "Trạng thái";
        // 
        // cboTrangThai
        // 
        cboTrangThai.AccessibleName = "Trạng thái buổi học";
        cboTrangThai.Dock = DockStyle.Top;
        cboTrangThai.DropDownStyle = ComboBoxStyle.DropDownList;
        cboTrangThai.Items.AddRange(new object[] { "Bình thường", "Đã học", "Nghỉ", "Thi" });
        cboTrangThai.Location = new Point(166, 360);
        cboTrangThai.Name = "cboTrangThai";
        cboTrangThai.Size = new Size(845, 33);
        cboTrangThai.TabIndex = 6;
        // 
        // lblLoi
        // 
        lblLoi.AutoSize = true;
        khung.SetColumnSpan(lblLoi, 2);
        lblLoi.ForeColor = Color.FromArgb(168, 50, 50);
        lblLoi.Location = new Point(21, 404);
        lblLoi.Margin = new Padding(3, 8, 3, 6);
        lblLoi.MaximumSize = new Size(560, 0);
        lblLoi.Name = "lblLoi";
        lblLoi.Size = new Size(0, 25);
        lblLoi.TabIndex = 11;
        // 
        // pnlNut
        // 
        pnlNut.AutoSize = true;
        khung.SetColumnSpan(pnlNut, 2);
        pnlNut.Controls.Add(btnLuu);
        pnlNut.Controls.Add(btnHuy);
        pnlNut.Controls.Add(btnGoiY);
        pnlNut.Dock = DockStyle.Fill;
        pnlNut.FlowDirection = FlowDirection.RightToLeft;
        pnlNut.Location = new Point(18, 443);
        pnlNut.Margin = new Padding(0, 8, 0, 0);
        pnlNut.Name = "pnlNut";
        pnlNut.Size = new Size(996, 133);
        pnlNut.TabIndex = 12;
        // 
        // btnLuu
        // 
        btnLuu.AutoSize = true;
        btnLuu.BackColor = Color.FromArgb(53, 78, 50);
        btnLuu.FlatStyle = FlatStyle.Flat;
        btnLuu.ForeColor = Color.White;
        btnLuu.Location = new Point(859, 3);
        btnLuu.Name = "btnLuu";
        btnLuu.Size = new Size(134, 38);
        btnLuu.TabIndex = 7;
        btnLuu.Text = "Lưu buổi học";
        btnLuu.UseVisualStyleBackColor = false;
        btnLuu.Click += Luu_Click;
        // 
        // btnHuy
        // 
        btnHuy.AutoSize = true;
        btnHuy.BackColor = Color.White;
        btnHuy.DialogResult = DialogResult.Cancel;
        btnHuy.FlatStyle = FlatStyle.Flat;
        btnHuy.Location = new Point(765, 3);
        btnHuy.Name = "btnHuy";
        btnHuy.Size = new Size(88, 38);
        btnHuy.TabIndex = 8;
        btnHuy.Text = "Hủy";
        btnHuy.UseVisualStyleBackColor = false;
        // 
        // btnGoiY
        // 
        btnGoiY.AutoSize = true;
        btnGoiY.BackColor = Color.FromArgb(248, 250, 245);
        btnGoiY.FlatAppearance.BorderColor = Color.FromArgb(89, 107, 59);
        btnGoiY.FlatStyle = FlatStyle.Flat;
        btnGoiY.ForeColor = Color.FromArgb(35, 61, 36);
        btnGoiY.Location = new Point(598, 3);
        btnGoiY.Name = "btnGoiY";
        btnGoiY.Size = new Size(161, 38);
        btnGoiY.TabIndex = 9;
        btnGoiY.Text = "Gợi ý phòng/tiết";
        btnGoiY.UseVisualStyleBackColor = false;
        btnGoiY.Click += GoiY_Click;
        // 
        // FrmThemLichGiangDay
        // 
        AcceptButton = btnLuu;
        AutoScaleDimensions = new SizeF(120F, 120F);
        AutoScaleMode = AutoScaleMode.Dpi;
        CancelButton = btnHuy;
        ClientSize = new Size(1032, 594);
        Controls.Add(khung);
        Font = new Font("Segoe UI", 11F);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        Name = "FrmThemLichGiangDay";
        StartPosition = FormStartPosition.CenterParent;
        Text = "Thêm buổi giảng dạy";
        khung.ResumeLayout(false);
        khung.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)nudTietBatDau).EndInit();
        ((System.ComponentModel.ISupportInitialize)nudTietKetThuc).EndInit();
        pnlNut.ResumeLayout(false);
        pnlNut.PerformLayout();
        ResumeLayout(false);
    }
}
