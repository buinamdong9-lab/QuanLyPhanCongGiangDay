namespace QuanLyPhanCongGiangDay.GUI;

partial class FrmChiTietBuoiHoc
{
    private TableLayoutPanel khung = null!;
    private TableLayoutPanel pnlDau = null!;
    private Label lblTieuDe = null!;
    private Label lblPhuDe = null!;
    private TextBox txtTim = null!;
    private DataGridView dgvBuoiHoc = null!;
    private DataGridViewTextBoxColumn colMaLich = null!;
    private DataGridViewTextBoxColumn colMaLhp = null!;
    private DataGridViewTextBoxColumn colMonHoc = null!;
    private DataGridViewTextBoxColumn colTiet = null!;
    private DataGridViewTextBoxColumn colPhong = null!;
    private DataGridViewTextBoxColumn colGiaoVien = null!;
    private DataGridViewTextBoxColumn colLopCn = null!;
    private DataGridViewTextBoxColumn colTrangThai = null!;
    private Panel pnlChiTiet = null!;
    private Label lblChiTiet = null!;
    private FlowLayoutPanel pnlNut = null!;
    private Button btnDong = null!;

    private void InitializeComponent()
    {
        DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
        DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
        DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
        khung = new TableLayoutPanel();
        pnlDau = new TableLayoutPanel();
        lblTieuDe = new Label();
        lblPhuDe = new Label();
        txtTim = new TextBox();
        dgvBuoiHoc = new DataGridView();
        colMaLich = new DataGridViewTextBoxColumn();
        colMaLhp = new DataGridViewTextBoxColumn();
        colMonHoc = new DataGridViewTextBoxColumn();
        colTiet = new DataGridViewTextBoxColumn();
        colPhong = new DataGridViewTextBoxColumn();
        colGiaoVien = new DataGridViewTextBoxColumn();
        colLopCn = new DataGridViewTextBoxColumn();
        colTrangThai = new DataGridViewTextBoxColumn();
        pnlChiTiet = new Panel();
        lblChiTiet = new Label();
        pnlNut = new FlowLayoutPanel();
        btnDong = new Button();
        khung.SuspendLayout();
        pnlDau.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)dgvBuoiHoc).BeginInit();
        pnlChiTiet.SuspendLayout();
        pnlNut.SuspendLayout();
        SuspendLayout();
        // 
        // khung
        // 
        khung.BackColor = Color.FromArgb(243, 245, 239);
        khung.ColumnCount = 1;
        khung.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        khung.Controls.Add(pnlDau, 0, 0);
        khung.Controls.Add(dgvBuoiHoc, 0, 1);
        khung.Controls.Add(pnlChiTiet, 0, 2);
        khung.Controls.Add(pnlNut, 0, 3);
        khung.Dock = DockStyle.Fill;
        khung.Location = new Point(0, 0);
        khung.Name = "khung";
        khung.Padding = new Padding(16);
        khung.RowCount = 4;
        khung.RowStyles.Add(new RowStyle());
        khung.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        khung.RowStyles.Add(new RowStyle());
        khung.RowStyles.Add(new RowStyle());
        khung.Size = new Size(1020, 560);
        khung.TabIndex = 0;
        // 
        // pnlDau
        // 
        pnlDau.AutoSize = true;
        pnlDau.ColumnCount = 2;
        pnlDau.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        pnlDau.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 300F));
        pnlDau.Controls.Add(lblTieuDe, 0, 0);
        pnlDau.Controls.Add(lblPhuDe, 0, 1);
        pnlDau.Controls.Add(txtTim, 1, 0);
        pnlDau.Dock = DockStyle.Fill;
        pnlDau.Location = new Point(16, 16);
        pnlDau.Margin = new Padding(0, 0, 0, 10);
        pnlDau.Name = "pnlDau";
        pnlDau.RowCount = 2;
        pnlDau.RowStyles.Add(new RowStyle());
        pnlDau.RowStyles.Add(new RowStyle());
        pnlDau.Size = new Size(988, 64);
        pnlDau.TabIndex = 0;
        // 
        // lblTieuDe
        // 
        lblTieuDe.AutoSize = true;
        lblTieuDe.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
        lblTieuDe.ForeColor = Color.FromArgb(35, 61, 36);
        lblTieuDe.Location = new Point(3, 0);
        lblTieuDe.Name = "lblTieuDe";
        lblTieuDe.Size = new Size(264, 37);
        lblTieuDe.TabIndex = 0;
        lblTieuDe.Text = "CHI TIẾT BUỔI HỌC";
        // 
        // lblPhuDe
        // 
        lblPhuDe.AutoSize = true;
        lblPhuDe.ForeColor = Color.FromArgb(89, 107, 59);
        lblPhuDe.Location = new Point(0, 39);
        lblPhuDe.Margin = new Padding(0, 2, 0, 0);
        lblPhuDe.Name = "lblPhuDe";
        lblPhuDe.Size = new Size(320, 25);
        lblPhuDe.TabIndex = 1;
        lblPhuDe.Text = "Danh sách môn học trong khung tiết";
        // 
        // txtTim
        // 
        txtTim.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        txtTim.Location = new Point(700, 16);
        txtTim.Margin = new Padding(12, 4, 0, 4);
        txtTim.Name = "txtTim";
        txtTim.PlaceholderText = "Tìm môn học, lớp, giảng viên, phòng...";
        pnlDau.SetRowSpan(txtTim, 2);
        txtTim.Size = new Size(288, 32);
        txtTim.TabIndex = 2;
        txtTim.TextChanged += Tim_TextChanged;
        // 
        // dgvBuoiHoc
        // 
        dgvBuoiHoc.AllowUserToAddRows = false;
        dgvBuoiHoc.AllowUserToDeleteRows = false;
        dataGridViewCellStyle1.BackColor = Color.FromArgb(248, 250, 245);
        dgvBuoiHoc.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
        dgvBuoiHoc.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgvBuoiHoc.BackgroundColor = Color.White;
        dgvBuoiHoc.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
        dgvBuoiHoc.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
        dataGridViewCellStyle2.BackColor = Color.FromArgb(53, 78, 50);
        dataGridViewCellStyle2.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        dataGridViewCellStyle2.ForeColor = Color.White;
        dataGridViewCellStyle2.Padding = new Padding(6, 0, 6, 0);
        dataGridViewCellStyle2.SelectionBackColor = Color.FromArgb(53, 78, 50);
        dataGridViewCellStyle2.SelectionForeColor = Color.White;
        dgvBuoiHoc.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
        dgvBuoiHoc.ColumnHeadersHeight = 38;
        dgvBuoiHoc.Columns.AddRange(new DataGridViewColumn[] { colMaLich, colMaLhp, colMonHoc, colTiet, colPhong, colGiaoVien, colLopCn, colTrangThai });
        dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
        dataGridViewCellStyle3.BackColor = Color.White;
        dataGridViewCellStyle3.Font = new Font("Segoe UI", 11F);
        dataGridViewCellStyle3.ForeColor = Color.FromArgb(30, 38, 29);
        dataGridViewCellStyle3.Padding = new Padding(6, 2, 6, 2);
        dataGridViewCellStyle3.SelectionBackColor = Color.FromArgb(222, 233, 207);
        dataGridViewCellStyle3.SelectionForeColor = Color.FromArgb(35, 61, 36);
        dataGridViewCellStyle3.WrapMode = DataGridViewTriState.False;
        dgvBuoiHoc.DefaultCellStyle = dataGridViewCellStyle3;
        dgvBuoiHoc.Dock = DockStyle.Fill;
        dgvBuoiHoc.EnableHeadersVisualStyles = false;
        dgvBuoiHoc.GridColor = Color.FromArgb(205, 213, 199);
        dgvBuoiHoc.Location = new Point(16, 90);
        dgvBuoiHoc.Margin = new Padding(0, 0, 0, 10);
        dgvBuoiHoc.MultiSelect = false;
        dgvBuoiHoc.Name = "dgvBuoiHoc";
        dgvBuoiHoc.ReadOnly = true;
        dgvBuoiHoc.RowHeadersVisible = false;
        dgvBuoiHoc.RowHeadersWidth = 51;
        dgvBuoiHoc.RowTemplate.Height = 36;
        dgvBuoiHoc.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvBuoiHoc.Size = new Size(988, 336);
        dgvBuoiHoc.TabIndex = 1;
        dgvBuoiHoc.SelectionChanged += BuoiHoc_SelectionChanged;
        // 
        // colMaLich
        // 
        colMaLich.DataPropertyName = "MaLich";
        colMaLich.FillWeight = 52F;
        colMaLich.HeaderText = "Mã lịch";
        colMaLich.MinimumWidth = 6;
        colMaLich.Name = "colMaLich";
        colMaLich.ReadOnly = true;
        // 
        // colMaLhp
        // 
        colMaLhp.DataPropertyName = "MaLHP";
        colMaLhp.FillWeight = 80F;
        colMaLhp.HeaderText = "Mã LHP";
        colMaLhp.MinimumWidth = 6;
        colMaLhp.Name = "colMaLhp";
        colMaLhp.ReadOnly = true;
        // 
        // colMonHoc
        // 
        colMonHoc.DataPropertyName = "TenMH";
        colMonHoc.FillWeight = 165F;
        colMonHoc.HeaderText = "Môn học";
        colMonHoc.MinimumWidth = 6;
        colMonHoc.Name = "colMonHoc";
        colMonHoc.ReadOnly = true;
        // 
        // colTiet
        // 
        colTiet.DataPropertyName = "TietHienThi";
        colTiet.FillWeight = 78F;
        colTiet.HeaderText = "Tiết";
        colTiet.MinimumWidth = 6;
        colTiet.Name = "colTiet";
        colTiet.ReadOnly = true;
        // 
        // colPhong
        // 
        colPhong.DataPropertyName = "PhongHienThi";
        colPhong.FillWeight = 85F;
        colPhong.HeaderText = "Phòng học";
        colPhong.MinimumWidth = 6;
        colPhong.Name = "colPhong";
        colPhong.ReadOnly = true;
        // 
        // colGiaoVien
        // 
        colGiaoVien.DataPropertyName = "GiaoVienHienThi";
        colGiaoVien.FillWeight = 135F;
        colGiaoVien.HeaderText = "Giảng viên";
        colGiaoVien.MinimumWidth = 6;
        colGiaoVien.Name = "colGiaoVien";
        colGiaoVien.ReadOnly = true;
        // 
        // colLopCn
        // 
        colLopCn.DataPropertyName = "LopCnHienThi";
        colLopCn.FillWeight = 115F;
        colLopCn.HeaderText = "Lớp chuyên ngành";
        colLopCn.MinimumWidth = 6;
        colLopCn.Name = "colLopCn";
        colLopCn.ReadOnly = true;
        // 
        // colTrangThai
        // 
        colTrangThai.DataPropertyName = "TrangThai";
        colTrangThai.FillWeight = 95F;
        colTrangThai.HeaderText = "Trạng thái";
        colTrangThai.MinimumWidth = 6;
        colTrangThai.Name = "colTrangThai";
        colTrangThai.ReadOnly = true;
        // 
        // pnlChiTiet
        // 
        pnlChiTiet.AutoSize = true;
        pnlChiTiet.BackColor = Color.White;
        pnlChiTiet.BorderStyle = BorderStyle.FixedSingle;
        pnlChiTiet.Controls.Add(lblChiTiet);
        pnlChiTiet.Dock = DockStyle.Fill;
        pnlChiTiet.Location = new Point(16, 436);
        pnlChiTiet.Margin = new Padding(0, 0, 0, 10);
        pnlChiTiet.MinimumSize = new Size(0, 56);
        pnlChiTiet.Name = "pnlChiTiet";
        pnlChiTiet.Padding = new Padding(12, 10, 12, 10);
        pnlChiTiet.Size = new Size(988, 56);
        pnlChiTiet.TabIndex = 2;
        // 
        // lblChiTiet
        // 
        lblChiTiet.AutoSize = true;
        lblChiTiet.Dock = DockStyle.Fill;
        lblChiTiet.ForeColor = Color.FromArgb(35, 61, 36);
        lblChiTiet.Location = new Point(12, 10);
        lblChiTiet.Name = "lblChiTiet";
        lblChiTiet.Size = new Size(0, 25);
        lblChiTiet.TabIndex = 0;
        // 
        // pnlNut
        // 
        pnlNut.AutoSize = true;
        pnlNut.Controls.Add(btnDong);
        pnlNut.Dock = DockStyle.Fill;
        pnlNut.FlowDirection = FlowDirection.RightToLeft;
        pnlNut.Location = new Point(16, 502);
        pnlNut.Margin = new Padding(0);
        pnlNut.Name = "pnlNut";
        pnlNut.Size = new Size(988, 42);
        pnlNut.TabIndex = 3;
        // 
        // btnDong
        // 
        btnDong.BackColor = Color.FromArgb(35, 61, 36);
        btnDong.DialogResult = DialogResult.Cancel;
        btnDong.FlatAppearance.BorderSize = 0;
        btnDong.FlatStyle = FlatStyle.Flat;
        btnDong.ForeColor = Color.White;
        btnDong.Location = new Point(885, 3);
        btnDong.Name = "btnDong";
        btnDong.Size = new Size(100, 36);
        btnDong.TabIndex = 0;
        btnDong.Text = "Đóng";
        btnDong.UseVisualStyleBackColor = false;
        // 
        // FrmChiTietBuoiHoc
        // 
        AcceptButton = btnDong;
        AutoScaleDimensions = new SizeF(120F, 120F);
        AutoScaleMode = AutoScaleMode.Dpi;
        BackColor = Color.FromArgb(243, 245, 239);
        CancelButton = btnDong;
        ClientSize = new Size(1020, 560);
        Controls.Add(khung);
        Font = new Font("Segoe UI", 11F);
        MinimizeBox = false;
        MinimumSize = new Size(760, 420);
        Name = "FrmChiTietBuoiHoc";
        StartPosition = FormStartPosition.CenterParent;
        Text = "Chi tiết buổi học";
        khung.ResumeLayout(false);
        khung.PerformLayout();
        pnlDau.ResumeLayout(false);
        pnlDau.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)dgvBuoiHoc).EndInit();
        pnlChiTiet.ResumeLayout(false);
        pnlChiTiet.PerformLayout();
        pnlNut.ResumeLayout(false);
        ResumeLayout(false);
    }
}
