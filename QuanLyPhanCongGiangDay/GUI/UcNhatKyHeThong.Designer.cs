namespace QuanLyPhanCongGiangDay.GUI;

partial class UcNhatKyHeThong
{
    private TableLayoutPanel khung = null!;
    private Label lblTieuDe = null!;
    private FlowLayoutPanel pnlTim = null!;
    private TextBox txtTim = null!;
    private ComboBox cboLocDoiTuong = null!;
    private Button btnTim = null!;
    private Button btnMoi = null!;
    private Button btnXuatExcel = null!;
    private FlowLayoutPanel pnlImport = null!;
    private Label lblImport = null!;
    private ComboBox cboLoaiImport = null!;
    private Button btnTaiMau = null!;
    private Button btnImport = null!;
    private DataGridView dgv = null!;
    private DataGridViewTextBoxColumn colMaNK = null!;
    private DataGridViewTextBoxColumn colThoiGian = null!;
    private DataGridViewTextBoxColumn colTenDangNhap = null!;
    private DataGridViewTextBoxColumn colHanhDong = null!;
    private DataGridViewTextBoxColumn colDoiTuong = null!;
    private DataGridViewTextBoxColumn colMaDoiTuong = null!;
    private DataGridViewTextBoxColumn colChiTiet = null!;
    private FlowLayoutPanel pnlTrang = null!;
    private Button btnDau = null!;
    private Button btnTruoc = null!;
    private Button btnSau = null!;
    private Button btnCuoi = null!;
    private ComboBox cboCo = null!;
    private Label lblTrang = null!;
    private Label lblBao = null!;

    private void InitializeComponent()
    {
        DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
        DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
        DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
        khung = new TableLayoutPanel();
        lblTieuDe = new Label();
        pnlTim = new FlowLayoutPanel();
        txtTim = new TextBox();
        cboLocDoiTuong = new ComboBox();
        btnTim = new Button();
        btnMoi = new Button();
        btnXuatExcel = new Button();
        pnlImport = new FlowLayoutPanel();
        lblImport = new Label();
        cboLoaiImport = new ComboBox();
        btnTaiMau = new Button();
        btnImport = new Button();
        dgv = new DataGridView();
        colMaNK = new DataGridViewTextBoxColumn();
        colThoiGian = new DataGridViewTextBoxColumn();
        colTenDangNhap = new DataGridViewTextBoxColumn();
        colHanhDong = new DataGridViewTextBoxColumn();
        colDoiTuong = new DataGridViewTextBoxColumn();
        colMaDoiTuong = new DataGridViewTextBoxColumn();
        colChiTiet = new DataGridViewTextBoxColumn();
        pnlTrang = new FlowLayoutPanel();
        btnDau = new Button();
        btnTruoc = new Button();
        btnSau = new Button();
        btnCuoi = new Button();
        cboCo = new ComboBox();
        lblTrang = new Label();
        lblBao = new Label();
        khung.SuspendLayout();
        pnlTim.SuspendLayout();
        pnlImport.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)dgv).BeginInit();
        pnlTrang.SuspendLayout();
        SuspendLayout();
        // 
        // khung
        // 
        khung.BackColor = Color.FromArgb(243, 245, 239);
        khung.ColumnCount = 1;
        khung.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        khung.Controls.Add(lblTieuDe, 0, 0);
        khung.Controls.Add(pnlTim, 0, 1);
        khung.Controls.Add(pnlImport, 0, 2);
        khung.Controls.Add(dgv, 0, 3);
        khung.Controls.Add(pnlTrang, 0, 4);
        khung.Controls.Add(lblBao, 0, 5);
        khung.Dock = DockStyle.Fill;
        khung.Location = new Point(0, 0);
        khung.Name = "khung";
        khung.Padding = new Padding(16);
        khung.RowCount = 6;
        khung.RowStyles.Add(new RowStyle());
        khung.RowStyles.Add(new RowStyle());
        khung.RowStyles.Add(new RowStyle());
        khung.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        khung.RowStyles.Add(new RowStyle());
        khung.RowStyles.Add(new RowStyle());
        khung.Size = new Size(1060, 680);
        khung.TabIndex = 0;
        // 
        // lblTieuDe
        // 
        lblTieuDe.AutoSize = true;
        lblTieuDe.Font = new Font("Segoe UI", 17F, FontStyle.Bold);
        lblTieuDe.ForeColor = Color.FromArgb(35, 61, 36);
        lblTieuDe.Location = new Point(19, 16);
        lblTieuDe.Name = "lblTieuDe";
        lblTieuDe.Size = new Size(403, 40);
        lblTieuDe.TabIndex = 0;
        lblTieuDe.Text = "Nhật ký hệ thống & Nhập liệu";
        // 
        // pnlTim
        // 
        pnlTim.AutoSize = true;
        pnlTim.BackColor = Color.White;
        pnlTim.Controls.Add(txtTim);
        pnlTim.Controls.Add(cboLocDoiTuong);
        pnlTim.Controls.Add(btnTim);
        pnlTim.Controls.Add(btnMoi);
        pnlTim.Controls.Add(btnXuatExcel);
        pnlTim.Dock = DockStyle.Fill;
        pnlTim.Location = new Point(19, 59);
        pnlTim.Margin = new Padding(3, 3, 3, 6);
        pnlTim.Name = "pnlTim";
        pnlTim.Padding = new Padding(6, 4, 6, 4);
        pnlTim.Size = new Size(1022, 49);
        pnlTim.TabIndex = 1;
        // 
        // txtTim
        // 
        txtTim.Location = new Point(9, 7);
        txtTim.Name = "txtTim";
        txtTim.PlaceholderText = "Tìm tài khoản, hành động, mã hoặc chi tiết...";
        txtTim.Size = new Size(290, 30);
        txtTim.TabIndex = 0;
        // 
        // cboLocDoiTuong
        // 
        cboLocDoiTuong.DropDownStyle = ComboBoxStyle.DropDownList;
        cboLocDoiTuong.Items.AddRange(new object[] { "Tất cả đối tượng", "Tài khoản", "Người dùng", "Phân công", "Lịch giảng dạy", "Khoa", "BoMon", "GiaoVien", "MonHoc", "PhongHoc", "LopChuyenNganh" });
        cboLocDoiTuong.Location = new Point(305, 7);
        cboLocDoiTuong.Name = "cboLocDoiTuong";
        cboLocDoiTuong.Size = new Size(180, 31);
        cboLocDoiTuong.TabIndex = 1;
        // 
        // btnTim
        // 
        btnTim.AutoSize = true;
        btnTim.BackColor = Color.FromArgb(53, 78, 50);
        btnTim.FlatAppearance.BorderSize = 0;
        btnTim.FlatStyle = FlatStyle.Flat;
        btnTim.ForeColor = Color.White;
        btnTim.Location = new Point(491, 7);
        btnTim.Name = "btnTim";
        btnTim.Size = new Size(78, 34);
        btnTim.TabIndex = 2;
        btnTim.Text = "Tìm";
        btnTim.UseVisualStyleBackColor = false;
        // 
        // btnMoi
        // 
        btnMoi.AutoSize = true;
        btnMoi.BackColor = Color.White;
        btnMoi.FlatAppearance.BorderColor = Color.FromArgb(205, 213, 199);
        btnMoi.FlatStyle = FlatStyle.Flat;
        btnMoi.ForeColor = Color.FromArgb(35, 61, 36);
        btnMoi.Location = new Point(575, 7);
        btnMoi.Name = "btnMoi";
        btnMoi.Size = new Size(88, 35);
        btnMoi.TabIndex = 3;
        btnMoi.Text = "Làm mới";
        btnMoi.UseVisualStyleBackColor = false;
        // 
        // btnXuatExcel
        // 
        btnXuatExcel.AutoSize = true;
        btnXuatExcel.BackColor = Color.White;
        btnXuatExcel.FlatAppearance.BorderColor = Color.FromArgb(205, 213, 199);
        btnXuatExcel.FlatStyle = FlatStyle.Flat;
        btnXuatExcel.ForeColor = Color.FromArgb(35, 61, 36);
        btnXuatExcel.Location = new Point(669, 7);
        btnXuatExcel.Name = "btnXuatExcel";
        btnXuatExcel.Size = new Size(102, 35);
        btnXuatExcel.TabIndex = 4;
        btnXuatExcel.Text = "Xuất Excel";
        btnXuatExcel.UseVisualStyleBackColor = false;
        // 
        // pnlImport
        // 
        pnlImport.AutoSize = true;
        pnlImport.BackColor = Color.White;
        pnlImport.Controls.Add(lblImport);
        pnlImport.Controls.Add(cboLoaiImport);
        pnlImport.Controls.Add(btnTaiMau);
        pnlImport.Controls.Add(btnImport);
        pnlImport.Dock = DockStyle.Fill;
        pnlImport.Location = new Point(19, 114);
        pnlImport.Margin = new Padding(3, 0, 3, 8);
        pnlImport.Name = "pnlImport";
        pnlImport.Padding = new Padding(6, 4, 6, 4);
        pnlImport.Size = new Size(1022, 49);
        pnlImport.TabIndex = 2;
        // 
        // lblImport
        // 
        lblImport.Anchor = AnchorStyles.Left;
        lblImport.AutoSize = true;
        lblImport.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        lblImport.ForeColor = Color.FromArgb(35, 61, 36);
        lblImport.Location = new Point(9, 14);
        lblImport.Name = "lblImport";
        lblImport.Size = new Size(213, 21);
        lblImport.TabIndex = 0;
        lblImport.Text = "Nhập danh mục hàng loạt:";
        // 
        // cboLoaiImport
        // 
        cboLoaiImport.DropDownStyle = ComboBoxStyle.DropDownList;
        cboLoaiImport.Items.AddRange(new object[] { "Khoa", "BoMon", "GiaoVien", "MonHoc", "PhongHoc", "LopChuyenNganh" });
        cboLoaiImport.Location = new Point(228, 7);
        cboLoaiImport.Name = "cboLoaiImport";
        cboLoaiImport.Size = new Size(170, 31);
        cboLoaiImport.TabIndex = 1;
        // 
        // btnTaiMau
        // 
        btnTaiMau.AutoSize = true;
        btnTaiMau.BackColor = Color.White;
        btnTaiMau.FlatAppearance.BorderColor = Color.FromArgb(205, 213, 199);
        btnTaiMau.FlatStyle = FlatStyle.Flat;
        btnTaiMau.ForeColor = Color.FromArgb(35, 61, 36);
        btnTaiMau.Location = new Point(404, 7);
        btnTaiMau.Name = "btnTaiMau";
        btnTaiMau.Size = new Size(126, 35);
        btnTaiMau.TabIndex = 2;
        btnTaiMau.Text = "Tải mẫu Excel";
        btnTaiMau.UseVisualStyleBackColor = false;
        // 
        // btnImport
        // 
        btnImport.AutoSize = true;
        btnImport.BackColor = Color.FromArgb(89, 107, 59);
        btnImport.FlatAppearance.BorderSize = 0;
        btnImport.FlatStyle = FlatStyle.Flat;
        btnImport.ForeColor = Color.White;
        btnImport.Location = new Point(536, 7);
        btnImport.Name = "btnImport";
        btnImport.Size = new Size(153, 34);
        btnImport.TabIndex = 3;
        btnImport.Text = "Nhập CSV / Excel";
        btnImport.UseVisualStyleBackColor = false;
        // 
        // dgv
        // 
        dgv.AllowUserToAddRows = false;
        dgv.AllowUserToDeleteRows = false;
        dataGridViewCellStyle1.BackColor = Color.FromArgb(248, 250, 245);
        dgv.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
        dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgv.BackgroundColor = Color.White;
        dgv.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
        dgv.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
        dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
        dataGridViewCellStyle2.BackColor = Color.FromArgb(53, 78, 50);
        dataGridViewCellStyle2.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        dataGridViewCellStyle2.ForeColor = Color.White;
        dataGridViewCellStyle2.SelectionBackColor = Color.FromArgb(53, 78, 50);
        dataGridViewCellStyle2.SelectionForeColor = Color.White;
        dgv.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
        dgv.ColumnHeadersHeight = 36;
        dgv.Columns.AddRange(new DataGridViewColumn[] { colMaNK, colThoiGian, colTenDangNhap, colHanhDong, colDoiTuong, colMaDoiTuong, colChiTiet });
        dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
        dataGridViewCellStyle3.BackColor = Color.White;
        dataGridViewCellStyle3.Font = new Font("Segoe UI", 10F);
        dataGridViewCellStyle3.ForeColor = Color.FromArgb(30, 38, 29);
        dataGridViewCellStyle3.SelectionBackColor = Color.FromArgb(222, 233, 207);
        dataGridViewCellStyle3.SelectionForeColor = Color.FromArgb(35, 61, 36);
        dataGridViewCellStyle3.WrapMode = DataGridViewTriState.False;
        dgv.DefaultCellStyle = dataGridViewCellStyle3;
        dgv.Dock = DockStyle.Fill;
        dgv.EnableHeadersVisualStyles = false;
        dgv.GridColor = Color.FromArgb(205, 213, 199);
        dgv.Location = new Point(19, 174);
        dgv.MultiSelect = false;
        dgv.Name = "dgv";
        dgv.ReadOnly = true;
        dgv.RowHeadersVisible = false;
        dgv.RowHeadersWidth = 51;
        dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgv.Size = new Size(1022, 417);
        dgv.TabIndex = 3;
        // 
        // colMaNK
        // 
        colMaNK.DataPropertyName = "MaNK";
        colMaNK.FillWeight = 55F;
        colMaNK.HeaderText = "Mã NK";
        colMaNK.MinimumWidth = 60;
        colMaNK.Name = "colMaNK";
        colMaNK.ReadOnly = true;
        // 
        // colThoiGian
        // 
        colThoiGian.DataPropertyName = "ThoiGianHienThi";
        colThoiGian.FillWeight = 115F;
        colThoiGian.HeaderText = "Thời gian";
        colThoiGian.MinimumWidth = 120;
        colThoiGian.Name = "colThoiGian";
        colThoiGian.ReadOnly = true;
        // 
        // colTenDangNhap
        // 
        colTenDangNhap.DataPropertyName = "TenDangNhap";
        colTenDangNhap.FillWeight = 85F;
        colTenDangNhap.HeaderText = "Tài khoản";
        colTenDangNhap.MinimumWidth = 90;
        colTenDangNhap.Name = "colTenDangNhap";
        colTenDangNhap.ReadOnly = true;
        // 
        // colHanhDong
        // 
        colHanhDong.DataPropertyName = "HanhDong";
        colHanhDong.FillWeight = 105F;
        colHanhDong.HeaderText = "Hành động";
        colHanhDong.MinimumWidth = 110;
        colHanhDong.Name = "colHanhDong";
        colHanhDong.ReadOnly = true;
        // 
        // colDoiTuong
        // 
        colDoiTuong.DataPropertyName = "DoiTuong";
        colDoiTuong.FillWeight = 85F;
        colDoiTuong.HeaderText = "Đối tượng";
        colDoiTuong.MinimumWidth = 90;
        colDoiTuong.Name = "colDoiTuong";
        colDoiTuong.ReadOnly = true;
        // 
        // colMaDoiTuong
        // 
        colMaDoiTuong.DataPropertyName = "MaDoiTuong";
        colMaDoiTuong.FillWeight = 70F;
        colMaDoiTuong.HeaderText = "Mã ĐT";
        colMaDoiTuong.MinimumWidth = 70;
        colMaDoiTuong.Name = "colMaDoiTuong";
        colMaDoiTuong.ReadOnly = true;
        // 
        // colChiTiet
        // 
        colChiTiet.DataPropertyName = "ChiTiet";
        colChiTiet.FillWeight = 185F;
        colChiTiet.HeaderText = "Chi tiết";
        colChiTiet.MinimumWidth = 160;
        colChiTiet.Name = "colChiTiet";
        colChiTiet.ReadOnly = true;
        // 
        // pnlTrang
        // 
        pnlTrang.AutoSize = true;
        pnlTrang.Controls.Add(btnDau);
        pnlTrang.Controls.Add(btnTruoc);
        pnlTrang.Controls.Add(btnSau);
        pnlTrang.Controls.Add(btnCuoi);
        pnlTrang.Controls.Add(cboCo);
        pnlTrang.Controls.Add(lblTrang);
        pnlTrang.Dock = DockStyle.Fill;
        pnlTrang.Location = new Point(19, 597);
        pnlTrang.Name = "pnlTrang";
        pnlTrang.Size = new Size(1022, 41);
        pnlTrang.TabIndex = 4;
        // 
        // btnDau
        // 
        btnDau.AutoSize = true;
        btnDau.BackColor = Color.White;
        btnDau.FlatStyle = FlatStyle.Flat;
        btnDau.Location = new Point(3, 3);
        btnDau.Name = "btnDau";
        btnDau.Size = new Size(60, 35);
        btnDau.TabIndex = 0;
        btnDau.Text = "Đầu";
        btnDau.UseVisualStyleBackColor = false;
        // 
        // btnTruoc
        // 
        btnTruoc.AutoSize = true;
        btnTruoc.BackColor = Color.White;
        btnTruoc.FlatStyle = FlatStyle.Flat;
        btnTruoc.Location = new Point(69, 3);
        btnTruoc.Name = "btnTruoc";
        btnTruoc.Size = new Size(72, 35);
        btnTruoc.TabIndex = 1;
        btnTruoc.Text = "Trước";
        btnTruoc.UseVisualStyleBackColor = false;
        // 
        // btnSau
        // 
        btnSau.AutoSize = true;
        btnSau.BackColor = Color.White;
        btnSau.FlatStyle = FlatStyle.Flat;
        btnSau.Location = new Point(147, 3);
        btnSau.Name = "btnSau";
        btnSau.Size = new Size(60, 35);
        btnSau.TabIndex = 2;
        btnSau.Text = "Sau";
        btnSau.UseVisualStyleBackColor = false;
        // 
        // btnCuoi
        // 
        btnCuoi.AutoSize = true;
        btnCuoi.BackColor = Color.White;
        btnCuoi.FlatStyle = FlatStyle.Flat;
        btnCuoi.Location = new Point(213, 3);
        btnCuoi.Name = "btnCuoi";
        btnCuoi.Size = new Size(62, 35);
        btnCuoi.TabIndex = 3;
        btnCuoi.Text = "Cuối";
        btnCuoi.UseVisualStyleBackColor = false;
        // 
        // cboCo
        // 
        cboCo.DropDownStyle = ComboBoxStyle.DropDownList;
        cboCo.Items.AddRange(new object[] { "20", "50", "100" });
        cboCo.Location = new Point(281, 3);
        cboCo.Name = "cboCo";
        cboCo.Size = new Size(70, 31);
        cboCo.TabIndex = 4;
        // 
        // lblTrang
        // 
        lblTrang.Anchor = AnchorStyles.Left;
        lblTrang.AutoSize = true;
        lblTrang.Location = new Point(357, 9);
        lblTrang.Name = "lblTrang";
        lblTrang.Size = new Size(169, 23);
        lblTrang.TabIndex = 5;
        lblTrang.Text = "Trang 1/1 · 0 bản ghi";
        // 
        // lblBao
        // 
        lblBao.AutoSize = true;
        lblBao.ForeColor = Color.FromArgb(35, 61, 36);
        lblBao.Location = new Point(19, 641);
        lblBao.Name = "lblBao";
        lblBao.Size = new Size(0, 23);
        lblBao.TabIndex = 5;
        // 
        // UcNhatKyHeThong
        // 
        AutoScaleDimensions = new SizeF(120F, 120F);
        AutoScaleMode = AutoScaleMode.Dpi;
        Controls.Add(khung);
        Font = new Font("Segoe UI", 10F);
        Name = "UcNhatKyHeThong";
        Size = new Size(1060, 680);
        khung.ResumeLayout(false);
        khung.PerformLayout();
        pnlTim.ResumeLayout(false);
        pnlTim.PerformLayout();
        pnlImport.ResumeLayout(false);
        pnlImport.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)dgv).EndInit();
        pnlTrang.ResumeLayout(false);
        pnlTrang.PerformLayout();
        ResumeLayout(false);
    }
}
