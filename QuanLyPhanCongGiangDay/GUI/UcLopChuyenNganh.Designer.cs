namespace QuanLyPhanCongGiangDay.GUI;

partial class UcLopChuyenNganh
{
    private TableLayoutPanel khung = null!;
    private Label lblTieuDe = null!;
    private FlowLayoutPanel pnlTim = null!;
    private TextBox txtTim = null!;
    private ComboBox cboLocBoMon = null!;
    private Button btnTim = null!;
    private Button btnMoi = null!;
    private TableLayoutPanel pnlNhap = null!;
    private Label lblMa = null!;
    private TextBox txtMa = null!;
    private Label lblTen = null!;
    private TextBox txtTen = null!;
    private Label lblKhoaHoc = null!;
    private TextBox txtKhoaHoc = null!;
    private Label lblSiSo = null!;
    private NumericUpDown nudSiSo = null!;
    private Label lblBoMon = null!;
    private ComboBox cboBoMon = null!;
    private FlowLayoutPanel pnlLenh = null!;
    private Button btnThem = null!;
    private Button btnSua = null!;
    private Button btnXoa = null!;
    private Button btnLuu = null!;
    private Button btnHuy = null!;
    private DataGridView dgv = null!;
    private DataGridViewTextBoxColumn colMaLCN = null!;
    private DataGridViewTextBoxColumn colTenLCN = null!;
    private DataGridViewTextBoxColumn colKhoaHoc = null!;
    private DataGridViewTextBoxColumn colSiSo = null!;
    private DataGridViewTextBoxColumn colBoMon = null!;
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
        khung = new TableLayoutPanel();
        lblTieuDe = new Label();
        pnlTim = new FlowLayoutPanel();
        txtTim = new TextBox();
        cboLocBoMon = new ComboBox();
        btnTim = new Button();
        btnMoi = new Button();
        pnlNhap = new TableLayoutPanel();
        lblMa = new Label();
        txtMa = new TextBox();
        lblTen = new Label();
        txtTen = new TextBox();
        lblKhoaHoc = new Label();
        txtKhoaHoc = new TextBox();
        lblSiSo = new Label();
        nudSiSo = new NumericUpDown();
        lblBoMon = new Label();
        cboBoMon = new ComboBox();
        pnlLenh = new FlowLayoutPanel();
        btnThem = new Button();
        btnSua = new Button();
        btnXoa = new Button();
        btnLuu = new Button();
        btnHuy = new Button();
        dgv = new DataGridView();
        colMaLCN = new DataGridViewTextBoxColumn();
        colTenLCN = new DataGridViewTextBoxColumn();
        colKhoaHoc = new DataGridViewTextBoxColumn();
        colSiSo = new DataGridViewTextBoxColumn();
        colBoMon = new DataGridViewTextBoxColumn();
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
        pnlNhap.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)nudSiSo).BeginInit();
        pnlLenh.SuspendLayout();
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
        khung.Controls.Add(pnlNhap, 0, 2);
        khung.Controls.Add(pnlLenh, 0, 3);
        khung.Controls.Add(dgv, 0, 4);
        khung.Controls.Add(pnlTrang, 0, 5);
        khung.Controls.Add(lblBao, 0, 6);
        khung.Dock = DockStyle.Fill;
        khung.Location = new Point(0, 0);
        khung.Name = "khung";
        khung.Padding = new Padding(16);
        khung.RowCount = 7;
        khung.RowStyles.Add(new RowStyle());
        khung.RowStyles.Add(new RowStyle());
        khung.RowStyles.Add(new RowStyle());
        khung.RowStyles.Add(new RowStyle());
        khung.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        khung.RowStyles.Add(new RowStyle());
        khung.RowStyles.Add(new RowStyle());
        khung.Size = new Size(1008, 587);
        khung.TabIndex = 0;
        // 
        // lblTieuDe
        // 
        lblTieuDe.AutoSize = true;
        lblTieuDe.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
        lblTieuDe.ForeColor = Color.FromArgb(35, 61, 36);
        lblTieuDe.Location = new Point(19, 16);
        lblTieuDe.Name = "lblTieuDe";
        lblTieuDe.Size = new Size(475, 46);
        lblTieuDe.TabIndex = 0;
        lblTieuDe.Text = "Danh mục lớp chuyên ngành";
        // 
        // pnlTim
        // 
        pnlTim.AutoSize = true;
        pnlTim.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        pnlTim.Controls.Add(txtTim);
        pnlTim.Controls.Add(cboLocBoMon);
        pnlTim.Controls.Add(btnTim);
        pnlTim.Controls.Add(btnMoi);
        pnlTim.Dock = DockStyle.Fill;
        pnlTim.Location = new Point(19, 65);
        pnlTim.Name = "pnlTim";
        pnlTim.Size = new Size(970, 46);
        pnlTim.TabIndex = 1;
        // 
        // txtTim
        // 
        txtTim.Location = new Point(3, 3);
        txtTim.MaxLength = 100;
        txtTim.Name = "txtTim";
        txtTim.PlaceholderText = "Mã, tên lớp hoặc khóa học";
        txtTim.Size = new Size(230, 32);
        txtTim.TabIndex = 0;
        txtTim.KeyDown += Tim_KeyDown;
        // 
        // cboLocBoMon
        // 
        cboLocBoMon.AccessibleName = "Lọc theo bộ môn";
        cboLocBoMon.DisplayMember = "TenBM";
        cboLocBoMon.DropDownStyle = ComboBoxStyle.DropDownList;
        cboLocBoMon.Location = new Point(239, 3);
        cboLocBoMon.Name = "cboLocBoMon";
        cboLocBoMon.Size = new Size(200, 33);
        cboLocBoMon.TabIndex = 1;
        cboLocBoMon.ValueMember = "MaBM";
        // 
        // btnTim
        // 
        btnTim.AutoSize = true;
        btnTim.BackColor = Color.White;
        btnTim.FlatStyle = FlatStyle.Flat;
        btnTim.Location = new Point(445, 3);
        btnTim.Name = "btnTim";
        btnTim.Size = new Size(100, 40);
        btnTim.TabIndex = 2;
        btnTim.Text = "Tìm kiếm";
        btnTim.UseVisualStyleBackColor = false;
        btnTim.Click += Tim_Click;
        // 
        // btnMoi
        // 
        btnMoi.AutoSize = true;
        btnMoi.BackColor = Color.White;
        btnMoi.FlatStyle = FlatStyle.Flat;
        btnMoi.Location = new Point(551, 3);
        btnMoi.Name = "btnMoi";
        btnMoi.Size = new Size(96, 40);
        btnMoi.TabIndex = 3;
        btnMoi.Text = "Làm mới";
        btnMoi.UseVisualStyleBackColor = false;
        btnMoi.Click += Moi_Click;
        // 
        // pnlNhap
        // 
        pnlNhap.AutoSize = true;
        pnlNhap.ColumnCount = 4;
        pnlNhap.ColumnStyles.Add(new ColumnStyle());
        pnlNhap.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
        pnlNhap.ColumnStyles.Add(new ColumnStyle());
        pnlNhap.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
        pnlNhap.Controls.Add(lblMa, 0, 0);
        pnlNhap.Controls.Add(txtMa, 1, 0);
        pnlNhap.Controls.Add(lblTen, 2, 0);
        pnlNhap.Controls.Add(txtTen, 3, 0);
        pnlNhap.Controls.Add(lblKhoaHoc, 0, 1);
        pnlNhap.Controls.Add(txtKhoaHoc, 1, 1);
        pnlNhap.Controls.Add(lblSiSo, 2, 1);
        pnlNhap.Controls.Add(nudSiSo, 3, 1);
        pnlNhap.Controls.Add(lblBoMon, 0, 2);
        pnlNhap.Controls.Add(cboBoMon, 1, 2);
        pnlNhap.Dock = DockStyle.Fill;
        pnlNhap.Location = new Point(19, 117);
        pnlNhap.Name = "pnlNhap";
        pnlNhap.RowCount = 3;
        pnlNhap.RowStyles.Add(new RowStyle());
        pnlNhap.RowStyles.Add(new RowStyle());
        pnlNhap.RowStyles.Add(new RowStyle());
        pnlNhap.Size = new Size(970, 112);
        pnlNhap.TabIndex = 2;
        // 
        // lblMa
        // 
        lblMa.Anchor = AnchorStyles.Left;
        lblMa.AutoSize = true;
        lblMa.Location = new Point(3, 6);
        lblMa.Name = "lblMa";
        lblMa.Size = new Size(102, 25);
        lblMa.TabIndex = 0;
        lblMa.Text = "Mã lớp CN";
        // 
        // txtMa
        // 
        txtMa.AccessibleName = "Mã lớp chuyên ngành";
        txtMa.Dock = DockStyle.Top;
        txtMa.Location = new Point(111, 3);
        txtMa.MaxLength = 15;
        txtMa.Name = "txtMa";
        txtMa.Size = new Size(370, 32);
        txtMa.TabIndex = 1;
        // 
        // lblTen
        // 
        lblTen.Anchor = AnchorStyles.Left;
        lblTen.AutoSize = true;
        lblTen.Location = new Point(487, 6);
        lblTen.Name = "lblTen";
        lblTen.Size = new Size(104, 25);
        lblTen.TabIndex = 2;
        lblTen.Text = "Tên lớp CN";
        // 
        // txtTen
        // 
        txtTen.AccessibleName = "Tên lớp chuyên ngành";
        txtTen.Dock = DockStyle.Top;
        txtTen.Location = new Point(597, 3);
        txtTen.MaxLength = 200;
        txtTen.Name = "txtTen";
        txtTen.Size = new Size(370, 32);
        txtTen.TabIndex = 3;
        // 
        // lblKhoaHoc
        // 
        lblKhoaHoc.Anchor = AnchorStyles.Left;
        lblKhoaHoc.AutoSize = true;
        lblKhoaHoc.Location = new Point(3, 45);
        lblKhoaHoc.Name = "lblKhoaHoc";
        lblKhoaHoc.Size = new Size(91, 25);
        lblKhoaHoc.TabIndex = 4;
        lblKhoaHoc.Text = "Khóa học";
        // 
        // txtKhoaHoc
        // 
        txtKhoaHoc.AccessibleName = "Khóa học";
        txtKhoaHoc.Dock = DockStyle.Top;
        txtKhoaHoc.Location = new Point(111, 41);
        txtKhoaHoc.MaxLength = 10;
        txtKhoaHoc.Name = "txtKhoaHoc";
        txtKhoaHoc.PlaceholderText = "K65";
        txtKhoaHoc.Size = new Size(370, 32);
        txtKhoaHoc.TabIndex = 5;
        // 
        // lblSiSo
        // 
        lblSiSo.Anchor = AnchorStyles.Left;
        lblSiSo.AutoSize = true;
        lblSiSo.Location = new Point(487, 45);
        lblSiSo.Name = "lblSiSo";
        lblSiSo.Size = new Size(51, 25);
        lblSiSo.TabIndex = 6;
        lblSiSo.Text = "Sĩ số";
        // 
        // nudSiSo
        // 
        nudSiSo.AccessibleName = "Sĩ số";
        nudSiSo.Dock = DockStyle.Top;
        nudSiSo.Font = new Font("Segoe UI", 12F);
        nudSiSo.Location = new Point(597, 41);
        nudSiSo.Maximum = new decimal(new int[] { int.MaxValue, 0, 0, 0 });
        nudSiSo.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
        nudSiSo.Name = "nudSiSo";
        nudSiSo.Size = new Size(370, 34);
        nudSiSo.TabIndex = 7;
        nudSiSo.Value = new decimal(new int[] { 30, 0, 0, 0 });
        // 
        // lblBoMon
        // 
        lblBoMon.Anchor = AnchorStyles.Left;
        lblBoMon.AutoSize = true;
        lblBoMon.Location = new Point(3, 82);
        lblBoMon.Name = "lblBoMon";
        lblBoMon.Size = new Size(77, 25);
        lblBoMon.TabIndex = 8;
        lblBoMon.Text = "Bộ môn";
        // 
        // cboBoMon
        // 
        cboBoMon.AccessibleName = "Bộ môn";
        cboBoMon.DisplayMember = "TenBM";
        cboBoMon.Dock = DockStyle.Top;
        cboBoMon.DropDownStyle = ComboBoxStyle.DropDownList;
        cboBoMon.Location = new Point(111, 81);
        cboBoMon.Name = "cboBoMon";
        cboBoMon.Size = new Size(370, 33);
        cboBoMon.TabIndex = 9;
        cboBoMon.ValueMember = "MaBM";
        // 
        // pnlLenh
        // 
        pnlLenh.AutoSize = true;
        pnlLenh.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        pnlLenh.Controls.Add(btnThem);
        pnlLenh.Controls.Add(btnSua);
        pnlLenh.Controls.Add(btnXoa);
        pnlLenh.Controls.Add(btnLuu);
        pnlLenh.Controls.Add(btnHuy);
        pnlLenh.Dock = DockStyle.Fill;
        pnlLenh.Location = new Point(19, 235);
        pnlLenh.Name = "pnlLenh";
        pnlLenh.Size = new Size(970, 46);
        pnlLenh.TabIndex = 3;
        // 
        // btnThem
        // 
        btnThem.AutoSize = true;
        btnThem.BackColor = Color.White;
        btnThem.FlatStyle = FlatStyle.Flat;
        btnThem.Location = new Point(3, 3);
        btnThem.Name = "btnThem";
        btnThem.Size = new Size(75, 40);
        btnThem.TabIndex = 0;
        btnThem.Text = "Thêm";
        btnThem.UseVisualStyleBackColor = false;
        btnThem.Click += Them_Click;
        // 
        // btnSua
        // 
        btnSua.AutoSize = true;
        btnSua.BackColor = Color.White;
        btnSua.FlatStyle = FlatStyle.Flat;
        btnSua.Location = new Point(84, 3);
        btnSua.Name = "btnSua";
        btnSua.Size = new Size(75, 40);
        btnSua.TabIndex = 1;
        btnSua.Text = "Sửa";
        btnSua.UseVisualStyleBackColor = false;
        btnSua.Click += Sua_Click;
        // 
        // btnXoa
        // 
        btnXoa.AutoSize = true;
        btnXoa.BackColor = Color.White;
        btnXoa.FlatStyle = FlatStyle.Flat;
        btnXoa.Location = new Point(165, 3);
        btnXoa.Name = "btnXoa";
        btnXoa.Size = new Size(75, 40);
        btnXoa.TabIndex = 2;
        btnXoa.Text = "Xóa";
        btnXoa.UseVisualStyleBackColor = false;
        btnXoa.Click += Xoa_Click;
        // 
        // btnLuu
        // 
        btnLuu.AutoSize = true;
        btnLuu.BackColor = Color.White;
        btnLuu.FlatStyle = FlatStyle.Flat;
        btnLuu.Location = new Point(246, 3);
        btnLuu.Name = "btnLuu";
        btnLuu.Size = new Size(75, 40);
        btnLuu.TabIndex = 3;
        btnLuu.Text = "Lưu";
        btnLuu.UseVisualStyleBackColor = false;
        btnLuu.Click += Luu_Click;
        // 
        // btnHuy
        // 
        btnHuy.AutoSize = true;
        btnHuy.BackColor = Color.White;
        btnHuy.FlatStyle = FlatStyle.Flat;
        btnHuy.Location = new Point(327, 3);
        btnHuy.Name = "btnHuy";
        btnHuy.Size = new Size(75, 40);
        btnHuy.TabIndex = 4;
        btnHuy.Text = "Hủy";
        btnHuy.UseVisualStyleBackColor = false;
        btnHuy.Click += Huy_Click;
        // 
        // dgv
        // 
        dgv.AllowUserToAddRows = false;
        dgv.AllowUserToDeleteRows = false;
        dataGridViewCellStyle1.BackColor = Color.FromArgb(243, 245, 239);
        dgv.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
        dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgv.BackgroundColor = Color.White;
        dgv.BorderStyle = BorderStyle.None;
        dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
        dataGridViewCellStyle2.BackColor = Color.FromArgb(53, 78, 50);
        dataGridViewCellStyle2.Font = new Font("Segoe UI", 11F);
        dataGridViewCellStyle2.ForeColor = Color.White;
        dataGridViewCellStyle2.SelectionBackColor = SystemColors.Highlight;
        dataGridViewCellStyle2.SelectionForeColor = SystemColors.HighlightText;
        dataGridViewCellStyle2.WrapMode = DataGridViewTriState.True;
        dgv.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
        dgv.ColumnHeadersHeight = 29;
        dgv.Columns.AddRange(new DataGridViewColumn[] { colMaLCN, colTenLCN, colKhoaHoc, colSiSo, colBoMon });
        dgv.Dock = DockStyle.Fill;
        dgv.EnableHeadersVisualStyles = false;
        dgv.Location = new Point(19, 287);
        dgv.MultiSelect = false;
        dgv.Name = "dgv";
        dgv.ReadOnly = true;
        dgv.RowHeadersVisible = false;
        dgv.RowHeadersWidth = 51;
        dgv.RowTemplate.Height = 36;
        dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgv.Size = new Size(970, 204);
        dgv.TabIndex = 4;
        dgv.SelectionChanged += ChonLop;
        // 
        // colMaLCN
        // 
        colMaLCN.DataPropertyName = "MaLCN";
        colMaLCN.HeaderText = "Mã lớp";
        colMaLCN.MinimumWidth = 6;
        colMaLCN.Name = "colMaLCN";
        colMaLCN.ReadOnly = true;
        // 
        // colTenLCN
        // 
        colTenLCN.DataPropertyName = "TenLCN";
        colTenLCN.HeaderText = "Tên lớp";
        colTenLCN.MinimumWidth = 6;
        colTenLCN.Name = "colTenLCN";
        colTenLCN.ReadOnly = true;
        // 
        // colKhoaHoc
        // 
        colKhoaHoc.DataPropertyName = "KhoaHoc";
        colKhoaHoc.HeaderText = "Khóa học";
        colKhoaHoc.MinimumWidth = 6;
        colKhoaHoc.Name = "colKhoaHoc";
        colKhoaHoc.ReadOnly = true;
        // 
        // colSiSo
        // 
        colSiSo.DataPropertyName = "SiSo";
        colSiSo.HeaderText = "Sĩ số";
        colSiSo.MinimumWidth = 6;
        colSiSo.Name = "colSiSo";
        colSiSo.ReadOnly = true;
        // 
        // colBoMon
        // 
        colBoMon.DataPropertyName = "TenBM";
        colBoMon.HeaderText = "Bộ môn";
        colBoMon.MinimumWidth = 6;
        colBoMon.Name = "colBoMon";
        colBoMon.ReadOnly = true;
        // 
        // pnlTrang
        // 
        pnlTrang.AutoSize = true;
        pnlTrang.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        pnlTrang.Controls.Add(btnDau);
        pnlTrang.Controls.Add(btnTruoc);
        pnlTrang.Controls.Add(btnSau);
        pnlTrang.Controls.Add(btnCuoi);
        pnlTrang.Controls.Add(cboCo);
        pnlTrang.Controls.Add(lblTrang);
        pnlTrang.Dock = DockStyle.Fill;
        pnlTrang.Location = new Point(19, 497);
        pnlTrang.Name = "pnlTrang";
        pnlTrang.Size = new Size(970, 46);
        pnlTrang.TabIndex = 5;
        // 
        // btnDau
        // 
        btnDau.AutoSize = true;
        btnDau.BackColor = Color.White;
        btnDau.FlatStyle = FlatStyle.Flat;
        btnDau.Location = new Point(3, 3);
        btnDau.Name = "btnDau";
        btnDau.Size = new Size(75, 40);
        btnDau.TabIndex = 0;
        btnDau.Text = "Đầu";
        btnDau.UseVisualStyleBackColor = false;
        btnDau.Click += Trang_Click;
        // 
        // btnTruoc
        // 
        btnTruoc.AutoSize = true;
        btnTruoc.BackColor = Color.White;
        btnTruoc.FlatStyle = FlatStyle.Flat;
        btnTruoc.Location = new Point(84, 3);
        btnTruoc.Name = "btnTruoc";
        btnTruoc.Size = new Size(75, 40);
        btnTruoc.TabIndex = 1;
        btnTruoc.Text = "Trước";
        btnTruoc.UseVisualStyleBackColor = false;
        btnTruoc.Click += Trang_Click;
        // 
        // btnSau
        // 
        btnSau.AutoSize = true;
        btnSau.BackColor = Color.White;
        btnSau.FlatStyle = FlatStyle.Flat;
        btnSau.Location = new Point(165, 3);
        btnSau.Name = "btnSau";
        btnSau.Size = new Size(75, 40);
        btnSau.TabIndex = 2;
        btnSau.Text = "Sau";
        btnSau.UseVisualStyleBackColor = false;
        btnSau.Click += Trang_Click;
        // 
        // btnCuoi
        // 
        btnCuoi.AutoSize = true;
        btnCuoi.BackColor = Color.White;
        btnCuoi.FlatStyle = FlatStyle.Flat;
        btnCuoi.Location = new Point(246, 3);
        btnCuoi.Name = "btnCuoi";
        btnCuoi.Size = new Size(75, 40);
        btnCuoi.TabIndex = 3;
        btnCuoi.Text = "Cuối";
        btnCuoi.UseVisualStyleBackColor = false;
        btnCuoi.Click += Trang_Click;
        // 
        // cboCo
        // 
        cboCo.AccessibleName = "Số dòng mỗi trang";
        cboCo.DropDownStyle = ComboBoxStyle.DropDownList;
        cboCo.Items.AddRange(new object[] { "20", "50", "100" });
        cboCo.Location = new Point(327, 3);
        cboCo.Name = "cboCo";
        cboCo.Size = new Size(66, 33);
        cboCo.TabIndex = 4;
        cboCo.SelectedIndexChanged += CoTrang_Changed;
        // 
        // lblTrang
        // 
        lblTrang.Anchor = AnchorStyles.Left;
        lblTrang.AutoSize = true;
        lblTrang.Location = new Point(399, 10);
        lblTrang.Name = "lblTrang";
        lblTrang.Size = new Size(0, 25);
        lblTrang.TabIndex = 5;
        // 
        // lblBao
        // 
        lblBao.Anchor = AnchorStyles.Left;
        lblBao.AutoSize = true;
        lblBao.Location = new Point(19, 546);
        lblBao.Name = "lblBao";
        lblBao.Size = new Size(0, 25);
        lblBao.TabIndex = 6;
        // 
        // UcLopChuyenNganh
        // 
        AutoScaleDimensions = new SizeF(120F, 120F);
        AutoScaleMode = AutoScaleMode.Dpi;
        Controls.Add(khung);
        Font = new Font("Segoe UI", 11F);
        Name = "UcLopChuyenNganh";
        Size = new Size(1008, 587);
        khung.ResumeLayout(false);
        khung.PerformLayout();
        pnlTim.ResumeLayout(false);
        pnlTim.PerformLayout();
        pnlNhap.ResumeLayout(false);
        pnlNhap.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)nudSiSo).EndInit();
        pnlLenh.ResumeLayout(false);
        pnlLenh.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)dgv).EndInit();
        pnlTrang.ResumeLayout(false);
        pnlTrang.PerformLayout();
        ResumeLayout(false);
    }
}
