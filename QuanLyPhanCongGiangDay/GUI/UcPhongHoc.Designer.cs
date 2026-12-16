namespace QuanLyPhanCongGiangDay.GUI;

partial class UcPhongHoc
{
    private TableLayoutPanel khung = null!;
    private Label lblTieuDe = null!;
    private FlowLayoutPanel pnlTim = null!;
    private TextBox txtTim = null!;
    private ComboBox cboLocLoai = null!;
    private Button btnTim = null!;
    private Button btnMoi = null!;
    private TableLayoutPanel pnlNhap = null!;
    private Label lblMa = null!;
    private TextBox txtMa = null!;
    private Label lblTen = null!;
    private TextBox txtTen = null!;
    private Label lblSucChua = null!;
    private NumericUpDown nudSucChua = null!;
    private Label lblToa = null!;
    private TextBox txtToa = null!;
    private Label lblLoaiPhong = null!;
    private ComboBox cboLoaiPhong = null!;
    private FlowLayoutPanel pnlLenh = null!;
    private Button btnThem = null!;
    private Button btnSua = null!;
    private Button btnXoa = null!;
    private Button btnLuu = null!;
    private Button btnHuy = null!;
    private DataGridView dgv = null!;
    private DataGridViewTextBoxColumn colMaPhong = null!;
    private DataGridViewTextBoxColumn colTenPhong = null!;
    private DataGridViewTextBoxColumn colSucChua = null!;
    private DataGridViewTextBoxColumn colToa = null!;
    private DataGridViewTextBoxColumn colLoaiPhong = null!;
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
        cboLocLoai = new ComboBox();
        btnTim = new Button();
        btnMoi = new Button();
        pnlNhap = new TableLayoutPanel();
        lblMa = new Label();
        txtMa = new TextBox();
        lblTen = new Label();
        txtTen = new TextBox();
        lblSucChua = new Label();
        nudSucChua = new NumericUpDown();
        lblToa = new Label();
        txtToa = new TextBox();
        lblLoaiPhong = new Label();
        cboLoaiPhong = new ComboBox();
        pnlLenh = new FlowLayoutPanel();
        btnThem = new Button();
        btnSua = new Button();
        btnXoa = new Button();
        btnLuu = new Button();
        btnHuy = new Button();
        dgv = new DataGridView();
        colMaPhong = new DataGridViewTextBoxColumn();
        colTenPhong = new DataGridViewTextBoxColumn();
        colSucChua = new DataGridViewTextBoxColumn();
        colToa = new DataGridViewTextBoxColumn();
        colLoaiPhong = new DataGridViewTextBoxColumn();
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
        ((System.ComponentModel.ISupportInitialize)nudSucChua).BeginInit();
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
        lblTieuDe.Size = new Size(360, 46);
        lblTieuDe.TabIndex = 0;
        lblTieuDe.Text = "Danh mục phòng học";
        // 
        // pnlTim
        // 
        pnlTim.AutoSize = true;
        pnlTim.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        pnlTim.Controls.Add(txtTim);
        pnlTim.Controls.Add(cboLocLoai);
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
        txtTim.PlaceholderText = "Mã, tên phòng, tòa hoặc loại";
        txtTim.Size = new Size(240, 32);
        txtTim.TabIndex = 0;
        txtTim.KeyDown += Tim_KeyDown;
        // 
        // cboLocLoai
        // 
        cboLocLoai.AccessibleName = "Lọc theo loại phòng";
        cboLocLoai.DropDownStyle = ComboBoxStyle.DropDownList;
        cboLocLoai.Location = new Point(249, 3);
        cboLocLoai.Name = "cboLocLoai";
        cboLocLoai.Size = new Size(180, 33);
        cboLocLoai.TabIndex = 1;
        // 
        // btnTim
        // 
        btnTim.AutoSize = true;
        btnTim.BackColor = Color.White;
        btnTim.FlatStyle = FlatStyle.Flat;
        btnTim.Location = new Point(435, 3);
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
        btnMoi.Location = new Point(541, 3);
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
        pnlNhap.Controls.Add(lblSucChua, 0, 1);
        pnlNhap.Controls.Add(nudSucChua, 1, 1);
        pnlNhap.Controls.Add(lblToa, 2, 1);
        pnlNhap.Controls.Add(txtToa, 3, 1);
        pnlNhap.Controls.Add(lblLoaiPhong, 0, 2);
        pnlNhap.Controls.Add(cboLoaiPhong, 1, 2);
        pnlNhap.Dock = DockStyle.Fill;
        pnlNhap.Location = new Point(19, 117);
        pnlNhap.Name = "pnlNhap";
        pnlNhap.RowCount = 3;
        pnlNhap.RowStyles.Add(new RowStyle());
        pnlNhap.RowStyles.Add(new RowStyle());
        pnlNhap.RowStyles.Add(new RowStyle());
        pnlNhap.Size = new Size(970, 110);
        pnlNhap.TabIndex = 2;
        // 
        // lblMa
        // 
        lblMa.Anchor = AnchorStyles.Left;
        lblMa.AutoSize = true;
        lblMa.Location = new Point(3, 6);
        lblMa.Name = "lblMa";
        lblMa.Size = new Size(99, 25);
        lblMa.TabIndex = 0;
        lblMa.Text = "Mã phòng";
        // 
        // txtMa
        // 
        txtMa.AccessibleName = "Mã phòng";
        txtMa.Dock = DockStyle.Top;
        txtMa.Location = new Point(116, 3);
        txtMa.MaxLength = 10;
        txtMa.Name = "txtMa";
        txtMa.Size = new Size(369, 32);
        txtMa.TabIndex = 1;
        // 
        // lblTen
        // 
        lblTen.Anchor = AnchorStyles.Left;
        lblTen.AutoSize = true;
        lblTen.Location = new Point(491, 6);
        lblTen.Name = "lblTen";
        lblTen.Size = new Size(101, 25);
        lblTen.TabIndex = 2;
        lblTen.Text = "Tên phòng";
        // 
        // txtTen
        // 
        txtTen.AccessibleName = "Tên phòng";
        txtTen.Dock = DockStyle.Top;
        txtTen.Location = new Point(598, 3);
        txtTen.MaxLength = 100;
        txtTen.Name = "txtTen";
        txtTen.Size = new Size(369, 32);
        txtTen.TabIndex = 3;
        // 
        // lblSucChua
        // 
        lblSucChua.Anchor = AnchorStyles.Left;
        lblSucChua.AutoSize = true;
        lblSucChua.Location = new Point(3, 44);
        lblSucChua.Name = "lblSucChua";
        lblSucChua.Size = new Size(88, 25);
        lblSucChua.TabIndex = 4;
        lblSucChua.Text = "Sức chứa";
        // 
        // nudSucChua
        // 
        nudSucChua.AccessibleName = "Sức chứa";
        nudSucChua.Dock = DockStyle.Top;
        nudSucChua.Location = new Point(116, 41);
        nudSucChua.Maximum = new decimal(new int[] { int.MaxValue, 0, 0, 0 });
        nudSucChua.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
        nudSucChua.Font = new Font("Segoe UI", 12F);
        nudSucChua.Name = "nudSucChua";
        nudSucChua.Size = new Size(369, 32);
        nudSucChua.TabIndex = 5;
        nudSucChua.Value = new decimal(new int[] { 40, 0, 0, 0 });
        // 
        // lblToa
        // 
        lblToa.Anchor = AnchorStyles.Left;
        lblToa.AutoSize = true;
        lblToa.Location = new Point(491, 44);
        lblToa.Name = "lblToa";
        lblToa.Size = new Size(41, 25);
        lblToa.TabIndex = 6;
        lblToa.Text = "Tòa";
        // 
        // txtToa
        // 
        txtToa.AccessibleName = "Tòa";
        txtToa.Dock = DockStyle.Top;
        txtToa.Location = new Point(598, 41);
        txtToa.MaxLength = 60;
        txtToa.Name = "txtToa";
        txtToa.Size = new Size(369, 32);
        txtToa.TabIndex = 7;
        // 
        // lblLoaiPhong
        // 
        lblLoaiPhong.Anchor = AnchorStyles.Left;
        lblLoaiPhong.AutoSize = true;
        lblLoaiPhong.Location = new Point(3, 80);
        lblLoaiPhong.Name = "lblLoaiPhong";
        lblLoaiPhong.Size = new Size(107, 25);
        lblLoaiPhong.TabIndex = 8;
        lblLoaiPhong.Text = "Loại phòng";
        // 
        // cboLoaiPhong
        // 
        cboLoaiPhong.AccessibleName = "Loại phòng";
        cboLoaiPhong.Dock = DockStyle.Top;
        cboLoaiPhong.Location = new Point(116, 79);
        cboLoaiPhong.MaxLength = 60;
        cboLoaiPhong.Name = "cboLoaiPhong";
        cboLoaiPhong.Size = new Size(369, 33);
        cboLoaiPhong.TabIndex = 9;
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
        pnlLenh.Location = new Point(19, 233);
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
        dgv.AutoGenerateColumns = false;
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
        dgv.Columns.AddRange(new DataGridViewColumn[] { colMaPhong, colTenPhong, colSucChua, colToa, colLoaiPhong });
        dgv.Dock = DockStyle.Fill;
        dgv.EnableHeadersVisualStyles = false;
        dgv.Location = new Point(19, 285);
        dgv.MultiSelect = false;
        dgv.Name = "dgv";
        dgv.ReadOnly = true;
        dgv.RowHeadersVisible = false;
        dgv.RowHeadersWidth = 51;
        dgv.RowTemplate.Height = 36;
        dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgv.Size = new Size(970, 206);
        dgv.TabIndex = 4;
        dgv.SelectionChanged += ChonPhongHoc;
        // 
        // colMaPhong
        // 
        colMaPhong.DataPropertyName = "MaPhong";
        colMaPhong.HeaderText = "Mã phòng";
        colMaPhong.Name = "colMaPhong";
        colMaPhong.ReadOnly = true;
        // 
        // colTenPhong
        // 
        colTenPhong.DataPropertyName = "TenPhong";
        colTenPhong.HeaderText = "Tên phòng";
        colTenPhong.Name = "colTenPhong";
        colTenPhong.ReadOnly = true;
        // 
        // colSucChua
        // 
        colSucChua.DataPropertyName = "SucChua";
        colSucChua.HeaderText = "Sức chứa";
        colSucChua.Name = "colSucChua";
        colSucChua.ReadOnly = true;
        // 
        // colToa
        // 
        colToa.DataPropertyName = "Toa";
        colToa.HeaderText = "Tòa";
        colToa.Name = "colToa";
        colToa.ReadOnly = true;
        // 
        // colLoaiPhong
        // 
        colLoaiPhong.DataPropertyName = "LoaiPhong";
        colLoaiPhong.HeaderText = "Loại phòng";
        colLoaiPhong.Name = "colLoaiPhong";
        colLoaiPhong.ReadOnly = true;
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
        // UcPhongHoc
        // 
        AutoScaleDimensions = new SizeF(120F, 120F);
        AutoScaleMode = AutoScaleMode.Dpi;
        Controls.Add(khung);
        Font = new Font("Segoe UI", 11F);
        Name = "UcPhongHoc";
        Size = new Size(1008, 587);
        khung.ResumeLayout(false);
        khung.PerformLayout();
        pnlTim.ResumeLayout(false);
        pnlTim.PerformLayout();
        pnlNhap.ResumeLayout(false);
        pnlNhap.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)nudSucChua).EndInit();
        pnlLenh.ResumeLayout(false);
        pnlLenh.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)dgv).EndInit();
        pnlTrang.ResumeLayout(false);
        pnlTrang.PerformLayout();
        ResumeLayout(false);
    }
}
