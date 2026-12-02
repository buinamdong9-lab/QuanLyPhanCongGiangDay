namespace QuanLyPhanCongGiangDay.GUI;

partial class UcThoiKhoaBieu
{
    private TableLayoutPanel khung = null!;
    private Label lblTieuDe = null!;
    private Label lblPhamVi = null!;
    private TableLayoutPanel pnlTuan = null!;
    private Button truoc = null!;
    private DateTimePicker dtpNgay = null!;
    private Button sau = null!;
    private Button nay = null!;
    private Button btnThemLich = null!;
    private Button tai = null!;
    private FlowLayoutPanel pnlLoc = null!;
    private ComboBox cboLocHocKy = null!;
    private ComboBox cboLocKhoaHoc = null!;
    private ComboBox cboLocGiaoVien = null!;
    private ComboBox cboLocPhong = null!;
    private ComboBox cboLocLhp = null!;
    private ComboBox cboLocLcn = null!;
    private Button btnApDung = null!;
    private Button btnXoaLoc = null!;
    private Button btnXuatExcel = null!;
    private Button btnIn = null!;
    private ComboBox cboCaMau = null!;
    private Button btnXemMauHv = null!;
    private Button btnXuatPdfHv = null!;
    private Label lblTrangThai = null!;
    private Panel pnlBang = null!;
    private DataGridView dgvTuan = null!;
    private DataGridView dgvLich = null!;
    private DataGridViewTextBoxColumn colThu0 = null!;
    private DataGridViewTextBoxColumn colThu1 = null!;
    private DataGridViewTextBoxColumn colThu2 = null!;
    private DataGridViewTextBoxColumn colThu3 = null!;
    private DataGridViewTextBoxColumn colThu4 = null!;
    private DataGridViewTextBoxColumn colThu5 = null!;
    private DataGridViewTextBoxColumn colThu6 = null!;
    private DataGridViewTextBoxColumn colThu7 = null!;
    private DataGridViewTextBoxColumn colLich0 = null!;
    private DataGridViewTextBoxColumn colLich1 = null!;
    private DataGridViewTextBoxColumn colLich2 = null!;
    private DataGridViewTextBoxColumn colLich3 = null!;
    private DataGridViewTextBoxColumn colLich4 = null!;
    private DataGridViewTextBoxColumn colLich5 = null!;
    private DataGridViewTextBoxColumn colLich6 = null!;
    private DataGridViewTextBoxColumn colLich7 = null!;
    private Label lblChiTiet = null!;

    private void InitializeComponent()
    {
        DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
        DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
        DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
        DataGridViewCellStyle dataGridViewCellStyle4 = new DataGridViewCellStyle();
        DataGridViewCellStyle dataGridViewCellStyle5 = new DataGridViewCellStyle();
        DataGridViewCellStyle dataGridViewCellStyle6 = new DataGridViewCellStyle();
        khung = new TableLayoutPanel();
        lblTieuDe = new Label();
        lblPhamVi = new Label();
        pnlTuan = new TableLayoutPanel();
        truoc = new Button();
        dtpNgay = new DateTimePicker();
        sau = new Button();
        nay = new Button();
        btnThemLich = new Button();
        tai = new Button();
        pnlLoc = new FlowLayoutPanel();
        cboLocHocKy = new ComboBox();
        cboLocKhoaHoc = new ComboBox();
        cboLocGiaoVien = new ComboBox();
        cboLocPhong = new ComboBox();
        cboLocLhp = new ComboBox();
        cboLocLcn = new ComboBox();
        btnApDung = new Button();
        btnXoaLoc = new Button();
        btnXuatExcel = new Button();
        btnIn = new Button();
        cboCaMau = new ComboBox();
        btnXemMauHv = new Button();
        btnXuatPdfHv = new Button();
        lblTrangThai = new Label();
        pnlBang = new Panel();
        dgvTuan = new DataGridView();
        colThu0 = new DataGridViewTextBoxColumn();
        colThu1 = new DataGridViewTextBoxColumn();
        colThu2 = new DataGridViewTextBoxColumn();
        colThu3 = new DataGridViewTextBoxColumn();
        colThu4 = new DataGridViewTextBoxColumn();
        colThu5 = new DataGridViewTextBoxColumn();
        colThu6 = new DataGridViewTextBoxColumn();
        colThu7 = new DataGridViewTextBoxColumn();
        dgvLich = new DataGridView();
        colLich0 = new DataGridViewTextBoxColumn();
        colLich1 = new DataGridViewTextBoxColumn();
        colLich2 = new DataGridViewTextBoxColumn();
        colLich3 = new DataGridViewTextBoxColumn();
        colLich4 = new DataGridViewTextBoxColumn();
        colLich5 = new DataGridViewTextBoxColumn();
        colLich6 = new DataGridViewTextBoxColumn();
        colLich7 = new DataGridViewTextBoxColumn();
        lblChiTiet = new Label();
        khung.SuspendLayout();
        pnlTuan.SuspendLayout();
        pnlLoc.SuspendLayout();
        pnlBang.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)dgvTuan).BeginInit();
        ((System.ComponentModel.ISupportInitialize)dgvLich).BeginInit();
        SuspendLayout();
        // 
        // khung
        // 
        khung.BackColor = Color.FromArgb(243, 245, 239);
        khung.ColumnCount = 1;
        khung.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        khung.Controls.Add(lblTieuDe, 0, 0);
        khung.Controls.Add(lblPhamVi, 0, 1);
        khung.Controls.Add(pnlTuan, 0, 2);
        khung.Controls.Add(pnlLoc, 0, 3);
        khung.Controls.Add(lblTrangThai, 0, 4);
        khung.Controls.Add(pnlBang, 0, 5);
        khung.Controls.Add(lblChiTiet, 0, 6);
        khung.Dock = DockStyle.Fill;
        khung.Location = new Point(0, 0);
        khung.Margin = new Padding(0);
        khung.Name = "khung";
        khung.Padding = new Padding(20, 14, 20, 14);
        khung.RowCount = 7;
        khung.RowStyles.Add(new RowStyle());
        khung.RowStyles.Add(new RowStyle());
        khung.RowStyles.Add(new RowStyle(SizeType.Absolute, 52F));
        khung.RowStyles.Add(new RowStyle());
        khung.RowStyles.Add(new RowStyle());
        khung.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        khung.RowStyles.Add(new RowStyle(SizeType.Absolute, 38F));
        khung.Size = new Size(1160, 740);
        khung.TabIndex = 0;
        // 
        // lblTieuDe
        // 
        lblTieuDe.Anchor = AnchorStyles.Left;
        lblTieuDe.AutoSize = true;
        lblTieuDe.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
        lblTieuDe.ForeColor = Color.FromArgb(35, 61, 36);
        lblTieuDe.Location = new Point(20, 14);
        lblTieuDe.Margin = new Padding(0);
        lblTieuDe.Name = "lblTieuDe";
        lblTieuDe.Size = new Size(257, 46);
        lblTieuDe.TabIndex = 0;
        lblTieuDe.Text = "Thời khóa biểu";
        // 
        // lblPhamVi
        // 
        lblPhamVi.Anchor = AnchorStyles.Left;
        lblPhamVi.AutoSize = true;
        lblPhamVi.Font = new Font("Segoe UI", 11F);
        lblPhamVi.Location = new Point(20, 62);
        lblPhamVi.Margin = new Padding(0, 2, 0, 10);
        lblPhamVi.Name = "lblPhamVi";
        lblPhamVi.Size = new Size(220, 25);
        lblPhamVi.TabIndex = 1;
        lblPhamVi.Text = "Lịch giảng dạy theo tuần";
        // 
        // pnlTuan
        // 
        pnlTuan.BackColor = Color.White;
        pnlTuan.ColumnCount = 7;
        pnlTuan.ColumnStyles.Add(new ColumnStyle());
        pnlTuan.ColumnStyles.Add(new ColumnStyle());
        pnlTuan.ColumnStyles.Add(new ColumnStyle());
        pnlTuan.ColumnStyles.Add(new ColumnStyle());
        pnlTuan.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        pnlTuan.ColumnStyles.Add(new ColumnStyle());
        pnlTuan.ColumnStyles.Add(new ColumnStyle());
        pnlTuan.Controls.Add(truoc, 0, 0);
        pnlTuan.Controls.Add(dtpNgay, 1, 0);
        pnlTuan.Controls.Add(sau, 2, 0);
        pnlTuan.Controls.Add(nay, 3, 0);
        pnlTuan.Controls.Add(btnThemLich, 5, 0);
        pnlTuan.Controls.Add(tai, 6, 0);
        pnlTuan.Dock = DockStyle.Fill;
        pnlTuan.Location = new Point(20, 97);
        pnlTuan.Margin = new Padding(0, 0, 0, 6);
        pnlTuan.Name = "pnlTuan";
        pnlTuan.Padding = new Padding(8, 6, 8, 6);
        pnlTuan.RowCount = 1;
        pnlTuan.RowStyles.Add(new RowStyle());
        pnlTuan.Size = new Size(1120, 46);
        pnlTuan.TabIndex = 2;
        // 
        // truoc
        // 
        truoc.BackColor = Color.White;
        truoc.FlatAppearance.BorderColor = Color.FromArgb(205, 213, 199);
        truoc.FlatStyle = FlatStyle.Flat;
        truoc.ForeColor = Color.FromArgb(35, 61, 36);
        truoc.Location = new Point(8, 6);
        truoc.Margin = new Padding(0, 0, 8, 0);
        truoc.Name = "truoc";
        truoc.Size = new Size(80, 38);
        truoc.TabIndex = 0;
        truoc.Text = "‹  Trước";
        truoc.UseVisualStyleBackColor = false;
        truoc.Click += Truoc_Click;
        // 
        // dtpNgay
        // 
        dtpNgay.Anchor = AnchorStyles.Left;
        dtpNgay.CustomFormat = "dd/MM/yyyy";
        dtpNgay.Format = DateTimePickerFormat.Custom;
        dtpNgay.Location = new Point(96, 9);
        dtpNgay.Margin = new Padding(0, 0, 8, 0);
        dtpNgay.Name = "dtpNgay";
        dtpNgay.Size = new Size(138, 32);
        dtpNgay.TabIndex = 1;
        dtpNgay.ValueChanged += TaiLich_Click;
        // 
        // sau
        // 
        sau.BackColor = Color.White;
        sau.FlatAppearance.BorderColor = Color.FromArgb(205, 213, 199);
        sau.FlatStyle = FlatStyle.Flat;
        sau.ForeColor = Color.FromArgb(35, 61, 36);
        sau.Location = new Point(242, 6);
        sau.Margin = new Padding(0, 0, 8, 0);
        sau.Name = "sau";
        sau.Size = new Size(72, 38);
        sau.TabIndex = 2;
        sau.Text = "Sau  ›";
        sau.UseVisualStyleBackColor = false;
        sau.Click += Sau_Click;
        // 
        // nay
        // 
        nay.BackColor = Color.White;
        nay.FlatAppearance.BorderColor = Color.FromArgb(205, 213, 199);
        nay.FlatStyle = FlatStyle.Flat;
        nay.ForeColor = Color.FromArgb(35, 61, 36);
        nay.Location = new Point(322, 6);
        nay.Margin = new Padding(0, 0, 8, 0);
        nay.Name = "nay";
        nay.Size = new Size(106, 38);
        nay.TabIndex = 3;
        nay.Text = "Tuần này";
        nay.UseVisualStyleBackColor = false;
        nay.Click += Nay_Click;
        // 
        // btnThemLich
        // 
        btnThemLich.BackColor = Color.White;
        btnThemLich.FlatAppearance.BorderColor = Color.FromArgb(205, 213, 199);
        btnThemLich.FlatStyle = FlatStyle.Flat;
        btnThemLich.ForeColor = Color.FromArgb(35, 61, 36);
        btnThemLich.Location = new Point(896, 6);
        btnThemLich.Margin = new Padding(0, 0, 8, 0);
        btnThemLich.Name = "btnThemLich";
        btnThemLich.Size = new Size(128, 38);
        btnThemLich.TabIndex = 4;
        btnThemLich.Text = "Thêm / Sửa lịch";
        btnThemLich.UseVisualStyleBackColor = false;
        btnThemLich.Visible = false;
        btnThemLich.Click += ThemSuaLich_Click;
        // 
        // tai
        // 
        tai.AutoSize = true;
        tai.BackColor = Color.FromArgb(53, 78, 50);
        tai.FlatAppearance.BorderColor = Color.FromArgb(205, 213, 199);
        tai.FlatAppearance.BorderSize = 0;
        tai.FlatStyle = FlatStyle.Flat;
        tai.ForeColor = Color.White;
        tai.Location = new Point(1032, 6);
        tai.Margin = new Padding(0);
        tai.MinimumSize = new Size(80, 38);
        tai.Name = "tai";
        tai.Size = new Size(80, 38);
        tai.TabIndex = 5;
        tai.Text = "Tải lại";
        tai.UseVisualStyleBackColor = false;
        tai.Click += TaiLich_Click;
        // 
        // pnlLoc
        // 
        pnlLoc.AutoSize = true;
        pnlLoc.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        pnlLoc.BackColor = Color.White;
        pnlLoc.Controls.Add(cboLocHocKy);
        pnlLoc.Controls.Add(cboLocKhoaHoc);
        pnlLoc.Controls.Add(cboLocGiaoVien);
        pnlLoc.Controls.Add(cboLocPhong);
        pnlLoc.Controls.Add(cboLocLhp);
        pnlLoc.Controls.Add(cboLocLcn);
        pnlLoc.Controls.Add(btnApDung);
        pnlLoc.Controls.Add(btnXoaLoc);
        pnlLoc.Controls.Add(btnXuatExcel);
        pnlLoc.Controls.Add(btnIn);
        pnlLoc.Controls.Add(cboCaMau);
        pnlLoc.Controls.Add(btnXemMauHv);
        pnlLoc.Controls.Add(btnXuatPdfHv);
        pnlLoc.Dock = DockStyle.Fill;
        pnlLoc.Location = new Point(20, 149);
        pnlLoc.Margin = new Padding(0);
        pnlLoc.Name = "pnlLoc";
        pnlLoc.Padding = new Padding(6, 4, 6, 4);
        pnlLoc.Size = new Size(1120, 51);
        pnlLoc.TabIndex = 3;
        // 
        // cboLocHocKy
        // 
        cboLocHocKy.AccessibleName = "Lọc theo học kỳ";
        cboLocHocKy.DisplayMember = "TenHienThi";
        cboLocHocKy.DropDownStyle = ComboBoxStyle.DropDownList;
        cboLocHocKy.Location = new Point(9, 7);
        cboLocHocKy.Name = "cboLocHocKy";
        cboLocHocKy.Size = new Size(165, 33);
        cboLocHocKy.TabIndex = 0;
        cboLocHocKy.ValueMember = "MaHK";
        cboLocHocKy.SelectedIndexChanged += LocHocKy_Changed;
        // 
        // cboLocKhoaHoc
        // 
        cboLocKhoaHoc.AccessibleName = "Lọc theo khóa học";
        cboLocKhoaHoc.DisplayMember = "HienThi";
        cboLocKhoaHoc.DropDownStyle = ComboBoxStyle.DropDownList;
        cboLocKhoaHoc.Location = new Point(180, 7);
        cboLocKhoaHoc.Name = "cboLocKhoaHoc";
        cboLocKhoaHoc.Size = new Size(128, 33);
        cboLocKhoaHoc.TabIndex = 1;
        cboLocKhoaHoc.ValueMember = "Ma";
        cboLocKhoaHoc.SelectedIndexChanged += LocKhoaHoc_Changed;
        // 
        // cboLocGiaoVien
        // 
        cboLocGiaoVien.AccessibleName = "Lọc theo giáo viên";
        cboLocGiaoVien.DisplayMember = "HienThi";
        cboLocGiaoVien.DropDownStyle = ComboBoxStyle.DropDownList;
        cboLocGiaoVien.Location = new Point(180, 7);
        cboLocGiaoVien.Name = "cboLocGiaoVien";
        cboLocGiaoVien.Size = new Size(175, 33);
        cboLocGiaoVien.TabIndex = 1;
        cboLocGiaoVien.ValueMember = "Ma";
        // 
        // cboLocPhong
        // 
        cboLocPhong.AccessibleName = "Lọc theo phòng học";
        cboLocPhong.DisplayMember = "HienThi";
        cboLocPhong.DropDownStyle = ComboBoxStyle.DropDownList;
        cboLocPhong.Location = new Point(361, 7);
        cboLocPhong.Name = "cboLocPhong";
        cboLocPhong.Size = new Size(165, 33);
        cboLocPhong.TabIndex = 2;
        cboLocPhong.ValueMember = "Ma";
        // 
        // cboLocLhp
        // 
        cboLocLhp.AccessibleName = "Lọc theo lớp học phần";
        cboLocLhp.DisplayMember = "HienThi";
        cboLocLhp.DropDownStyle = ComboBoxStyle.DropDownList;
        cboLocLhp.Location = new Point(532, 7);
        cboLocLhp.Name = "cboLocLhp";
        cboLocLhp.Size = new Size(185, 33);
        cboLocLhp.TabIndex = 3;
        cboLocLhp.ValueMember = "Ma";
        // 
        // cboLocLcn
        // 
        cboLocLcn.AccessibleName = "Lọc theo lớp chuyên ngành";
        cboLocLcn.DisplayMember = "HienThi";
        cboLocLcn.DropDownStyle = ComboBoxStyle.DropDownList;
        cboLocLcn.Location = new Point(723, 7);
        cboLocLcn.Name = "cboLocLcn";
        cboLocLcn.Size = new Size(175, 33);
        cboLocLcn.TabIndex = 4;
        cboLocLcn.ValueMember = "Ma";
        // 
        // btnApDung
        // 
        btnApDung.AutoSize = true;
        btnApDung.BackColor = Color.FromArgb(53, 78, 50);
        btnApDung.FlatStyle = FlatStyle.Flat;
        btnApDung.ForeColor = Color.White;
        btnApDung.Location = new Point(904, 7);
        btnApDung.Name = "btnApDung";
        btnApDung.Size = new Size(96, 37);
        btnApDung.TabIndex = 5;
        btnApDung.Text = "Áp dụng";
        btnApDung.UseVisualStyleBackColor = false;
        btnApDung.Click += TaiLich_Click;
        // 
        // btnXoaLoc
        // 
        btnXoaLoc.AutoSize = true;
        btnXoaLoc.BackColor = Color.White;
        btnXoaLoc.FlatAppearance.BorderColor = Color.FromArgb(205, 213, 199);
        btnXoaLoc.FlatStyle = FlatStyle.Flat;
        btnXoaLoc.Location = new Point(1006, 7);
        btnXoaLoc.Name = "btnXoaLoc";
        btnXoaLoc.Size = new Size(86, 37);
        btnXoaLoc.TabIndex = 6;
        btnXoaLoc.Text = "Xóa lọc";
        btnXoaLoc.UseVisualStyleBackColor = false;
        btnXoaLoc.Click += XoaLoc_Click;
        // 
        // btnXuatExcel
        // 
        btnXuatExcel.AutoSize = true;
        btnXuatExcel.BackColor = Color.White;
        btnXuatExcel.FlatAppearance.BorderColor = Color.FromArgb(205, 213, 199);
        btnXuatExcel.FlatStyle = FlatStyle.Flat;
        btnXuatExcel.ForeColor = Color.FromArgb(35, 61, 36);
        btnXuatExcel.Location = new Point(1098, 7);
        btnXuatExcel.Name = "btnXuatExcel";
        btnXuatExcel.Size = new Size(102, 37);
        btnXuatExcel.TabIndex = 7;
        btnXuatExcel.Text = "Xuất Excel";
        btnXuatExcel.UseVisualStyleBackColor = false;
        btnXuatExcel.Click += XuatExcel_Click;
        // 
        // btnIn
        // 
        btnIn.AutoSize = true;
        btnIn.BackColor = Color.White;
        btnIn.FlatAppearance.BorderColor = Color.FromArgb(205, 213, 199);
        btnIn.FlatStyle = FlatStyle.Flat;
        btnIn.ForeColor = Color.FromArgb(35, 61, 36);
        btnIn.Location = new Point(1206, 7);
        btnIn.Name = "btnIn";
        btnIn.Size = new Size(60, 37);
        btnIn.TabIndex = 8;
        btnIn.Text = "In";
        btnIn.UseVisualStyleBackColor = false;
        btnIn.Click += In_Click;
        // 
        // cboCaMau
        // 
        cboCaMau.AccessibleName = "Ca xuất mẫu Học viện";
        cboCaMau.DropDownStyle = ComboBoxStyle.DropDownList;
        cboCaMau.FormattingEnabled = true;
        cboCaMau.Location = new Point(1272, 7);
        cboCaMau.Name = "cboCaMau";
        cboCaMau.Size = new Size(226, 33);
        cboCaMau.TabIndex = 9;
        cboCaMau.SelectedIndexChanged += CaMau_Changed;
        // 
        // btnXemMauHv
        // 
        btnXemMauHv.AutoSize = true;
        btnXemMauHv.BackColor = Color.White;
        btnXemMauHv.FlatAppearance.BorderColor = Color.FromArgb(205, 213, 199);
        btnXemMauHv.FlatStyle = FlatStyle.Flat;
        btnXemMauHv.ForeColor = Color.FromArgb(35, 61, 36);
        btnXemMauHv.Location = new Point(1504, 7);
        btnXemMauHv.Name = "btnXemMauHv";
        btnXemMauHv.Size = new Size(106, 37);
        btnXemMauHv.TabIndex = 10;
        btnXemMauHv.Text = "Xem mẫu HV";
        btnXemMauHv.UseVisualStyleBackColor = false;
        btnXemMauHv.Click += XemMauHv_Click;
        // 
        // btnXuatPdfHv
        // 
        btnXuatPdfHv.AutoSize = true;
        btnXuatPdfHv.BackColor = Color.FromArgb(53, 78, 50);
        btnXuatPdfHv.FlatStyle = FlatStyle.Flat;
        btnXuatPdfHv.ForeColor = Color.White;
        btnXuatPdfHv.Location = new Point(1616, 7);
        btnXuatPdfHv.Name = "btnXuatPdfHv";
        btnXuatPdfHv.Size = new Size(106, 37);
        btnXuatPdfHv.TabIndex = 11;
        btnXuatPdfHv.Text = "Xuất PDF HV";
        btnXuatPdfHv.UseVisualStyleBackColor = false;
        btnXuatPdfHv.Click += XuatPdfHv_Click;
        // 
        // lblTrangThai
        // 
        lblTrangThai.Anchor = AnchorStyles.Left;
        lblTrangThai.AutoSize = true;
        lblTrangThai.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        lblTrangThai.ForeColor = Color.FromArgb(53, 78, 50);
        lblTrangThai.Location = new Point(20, 208);
        lblTrangThai.Margin = new Padding(0, 8, 0, 6);
        lblTrangThai.Name = "lblTrangThai";
        lblTrangThai.Size = new Size(179, 23);
        lblTrangThai.TabIndex = 4;
        lblTrangThai.Text = "Chọn tuần để tra cứu";
        // 
        // pnlBang
        // 
        pnlBang.Controls.Add(dgvTuan);
        pnlBang.Controls.Add(dgvLich);
        pnlBang.Dock = DockStyle.Fill;
        pnlBang.Location = new Point(20, 237);
        pnlBang.Margin = new Padding(0);
        pnlBang.Name = "pnlBang";
        pnlBang.Size = new Size(1120, 448);
        pnlBang.TabIndex = 5;
        // 
        // dgvTuan
        // 
        dgvTuan.AllowUserToAddRows = false;
        dgvTuan.AllowUserToDeleteRows = false;
        dgvTuan.AllowUserToResizeRows = false;
        dataGridViewCellStyle1.BackColor = Color.FromArgb(243, 245, 239);
        dgvTuan.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
        dgvTuan.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgvTuan.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
        dgvTuan.BackgroundColor = Color.White;
        dgvTuan.BorderStyle = BorderStyle.None;
        dgvTuan.CellBorderStyle = DataGridViewCellBorderStyle.Single;
        dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
        dataGridViewCellStyle2.BackColor = Color.FromArgb(53, 78, 50);
        dataGridViewCellStyle2.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        dataGridViewCellStyle2.ForeColor = Color.White;
        dataGridViewCellStyle2.SelectionBackColor = Color.FromArgb(53, 78, 50);
        dataGridViewCellStyle2.SelectionForeColor = SystemColors.HighlightText;
        dataGridViewCellStyle2.WrapMode = DataGridViewTriState.True;
        dgvTuan.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
        dgvTuan.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        dgvTuan.Columns.AddRange(new DataGridViewColumn[] { colThu0, colThu1, colThu2, colThu3, colThu4, colThu5, colThu6, colThu7 });
        dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
        dataGridViewCellStyle3.BackColor = SystemColors.Window;
        dataGridViewCellStyle3.Font = new Font("Segoe UI", 9.5F);
        dataGridViewCellStyle3.ForeColor = SystemColors.ControlText;
        dataGridViewCellStyle3.SelectionBackColor = Color.FromArgb(222, 233, 207);
        dataGridViewCellStyle3.SelectionForeColor = Color.FromArgb(35, 61, 36);
        dataGridViewCellStyle3.WrapMode = DataGridViewTriState.True;
        dgvTuan.DefaultCellStyle = dataGridViewCellStyle3;
        dgvTuan.Dock = DockStyle.Fill;
        dgvTuan.EnableHeadersVisualStyles = false;
        dgvTuan.GridColor = Color.FromArgb(205, 213, 199);
        dgvTuan.Location = new Point(0, 0);
        dgvTuan.Margin = new Padding(0);
        dgvTuan.Name = "dgvTuan";
        dgvTuan.ReadOnly = true;
        dgvTuan.RowHeadersVisible = false;
        dgvTuan.RowHeadersWidth = 51;
        dgvTuan.RowTemplate.Height = 38;
        dgvTuan.SelectionMode = DataGridViewSelectionMode.CellSelect;
        dgvTuan.Size = new Size(1120, 448);
        dgvTuan.TabIndex = 0;
        dgvTuan.CellClick += O_TuanClick;
        dgvTuan.CellDoubleClick += O_TuanDoubleClick;
        // 
        // colThu0
        // 
        colThu0.FillWeight = 45F;
        colThu0.HeaderText = "Tiết";
        colThu0.MinimumWidth = 50;
        colThu0.Name = "colThu0";
        colThu0.ReadOnly = true;
        colThu0.SortMode = DataGridViewColumnSortMode.NotSortable;
        // 
        // colThu1
        // 
        colThu1.HeaderText = "Thứ hai";
        colThu1.MinimumWidth = 6;
        colThu1.Name = "colThu1";
        colThu1.ReadOnly = true;
        colThu1.SortMode = DataGridViewColumnSortMode.NotSortable;
        // 
        // colThu2
        // 
        colThu2.HeaderText = "Thứ ba";
        colThu2.MinimumWidth = 6;
        colThu2.Name = "colThu2";
        colThu2.ReadOnly = true;
        colThu2.SortMode = DataGridViewColumnSortMode.NotSortable;
        // 
        // colThu3
        // 
        colThu3.HeaderText = "Thứ tư";
        colThu3.MinimumWidth = 6;
        colThu3.Name = "colThu3";
        colThu3.ReadOnly = true;
        colThu3.SortMode = DataGridViewColumnSortMode.NotSortable;
        // 
        // colThu4
        // 
        colThu4.HeaderText = "Thứ năm";
        colThu4.MinimumWidth = 6;
        colThu4.Name = "colThu4";
        colThu4.ReadOnly = true;
        colThu4.SortMode = DataGridViewColumnSortMode.NotSortable;
        // 
        // colThu5
        // 
        colThu5.HeaderText = "Thứ sáu";
        colThu5.MinimumWidth = 6;
        colThu5.Name = "colThu5";
        colThu5.ReadOnly = true;
        colThu5.SortMode = DataGridViewColumnSortMode.NotSortable;
        // 
        // colThu6
        // 
        colThu6.HeaderText = "Thứ bảy";
        colThu6.MinimumWidth = 6;
        colThu6.Name = "colThu6";
        colThu6.ReadOnly = true;
        colThu6.SortMode = DataGridViewColumnSortMode.NotSortable;
        // 
        // colThu7
        // 
        colThu7.HeaderText = "Chủ nhật";
        colThu7.MinimumWidth = 6;
        colThu7.Name = "colThu7";
        colThu7.ReadOnly = true;
        colThu7.SortMode = DataGridViewColumnSortMode.NotSortable;
        // 
        // dgvLich
        // 
        dgvLich.AllowUserToAddRows = false;
        dgvLich.AllowUserToDeleteRows = false;
        dgvLich.AllowUserToResizeRows = false;
        dataGridViewCellStyle4.BackColor = Color.FromArgb(243, 245, 239);
        dgvLich.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle4;
        dgvLich.AutoGenerateColumns = false;
        dgvLich.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgvLich.BackgroundColor = Color.White;
        dgvLich.BorderStyle = BorderStyle.None;
        dgvLich.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
        dataGridViewCellStyle5.Alignment = DataGridViewContentAlignment.MiddleLeft;
        dataGridViewCellStyle5.BackColor = Color.FromArgb(53, 78, 50);
        dataGridViewCellStyle5.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        dataGridViewCellStyle5.ForeColor = Color.White;
        dataGridViewCellStyle5.SelectionBackColor = Color.FromArgb(53, 78, 50);
        dataGridViewCellStyle5.SelectionForeColor = SystemColors.HighlightText;
        dataGridViewCellStyle5.WrapMode = DataGridViewTriState.True;
        dgvLich.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle5;
        dgvLich.ColumnHeadersHeight = 40;
        dgvLich.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
        dgvLich.Columns.AddRange(new DataGridViewColumn[] { colLich0, colLich1, colLich2, colLich3, colLich4, colLich5, colLich6, colLich7 });
        dataGridViewCellStyle6.Alignment = DataGridViewContentAlignment.MiddleLeft;
        dataGridViewCellStyle6.BackColor = SystemColors.Window;
        dataGridViewCellStyle6.Font = new Font("Segoe UI", 10F);
        dataGridViewCellStyle6.ForeColor = SystemColors.ControlText;
        dataGridViewCellStyle6.SelectionBackColor = Color.FromArgb(222, 233, 207);
        dataGridViewCellStyle6.SelectionForeColor = Color.FromArgb(35, 61, 36);
        dataGridViewCellStyle6.WrapMode = DataGridViewTriState.False;
        dgvLich.DefaultCellStyle = dataGridViewCellStyle6;
        dgvLich.Dock = DockStyle.Fill;
        dgvLich.EnableHeadersVisualStyles = false;
        dgvLich.GridColor = Color.FromArgb(205, 213, 199);
        dgvLich.Location = new Point(0, 0);
        dgvLich.Margin = new Padding(0);
        dgvLich.Name = "dgvLich";
        dgvLich.ReadOnly = true;
        dgvLich.RowHeadersVisible = false;
        dgvLich.RowHeadersWidth = 51;
        dgvLich.RowTemplate.Height = 38;
        dgvLich.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvLich.Size = new Size(1120, 448);
        dgvLich.TabIndex = 1;
        dgvLich.Visible = false;
        dgvLich.CurrentCellChanged += ChonBuoiDanhSach;
        // 
        // colLich0
        // 
        colLich0.DataPropertyName = "NgayHoc";
        colLich0.DefaultCellStyle.Format = "dd/MM/yyyy";
        colLich0.FillWeight = 85F;
        colLich0.HeaderText = "Ngày học";
        colLich0.MinimumWidth = 50;
        colLich0.Name = "colLich0";
        colLich0.ReadOnly = true;
        colLich0.SortMode = DataGridViewColumnSortMode.NotSortable;
        // 
        // colLich1
        // 
        colLich1.DataPropertyName = "TietBatDau";
        colLich1.FillWeight = 50F;
        colLich1.HeaderText = "Từ tiết";
        colLich1.MinimumWidth = 68;
        colLich1.Name = "colLich1";
        colLich1.ReadOnly = true;
        colLich1.SortMode = DataGridViewColumnSortMode.NotSortable;
        // 
        // colLich2
        // 
        colLich2.DataPropertyName = "TietKetThuc";
        colLich2.FillWeight = 50F;
        colLich2.HeaderText = "Đến tiết";
        colLich2.MinimumWidth = 68;
        colLich2.Name = "colLich2";
        colLich2.ReadOnly = true;
        colLich2.SortMode = DataGridViewColumnSortMode.NotSortable;
        // 
        // colLich3
        // 
        colLich3.DataPropertyName = "MaLHP";
        colLich3.FillWeight = 120F;
        colLich3.HeaderText = "Lớp học phần";
        colLich3.MinimumWidth = 68;
        colLich3.Name = "colLich3";
        colLich3.ReadOnly = true;
        colLich3.SortMode = DataGridViewColumnSortMode.NotSortable;
        // 
        // colLich4
        // 
        colLich4.DataPropertyName = "TenMH";
        colLich4.FillWeight = 150F;
        colLich4.HeaderText = "Môn học";
        colLich4.MinimumWidth = 68;
        colLich4.Name = "colLich4";
        colLich4.ReadOnly = true;
        colLich4.SortMode = DataGridViewColumnSortMode.NotSortable;
        // 
        // colLich5
        // 
        colLich5.DataPropertyName = "MaPhong";
        colLich5.FillWeight = 75F;
        colLich5.HeaderText = "Phòng";
        colLich5.MinimumWidth = 68;
        colLich5.Name = "colLich5";
        colLich5.ReadOnly = true;
        colLich5.SortMode = DataGridViewColumnSortMode.NotSortable;
        // 
        // colLich6
        // 
        colLich6.DataPropertyName = "TrangThai";
        colLich6.FillWeight = 85F;
        colLich6.HeaderText = "Trạng thái";
        colLich6.MinimumWidth = 68;
        colLich6.Name = "colLich6";
        colLich6.ReadOnly = true;
        colLich6.SortMode = DataGridViewColumnSortMode.NotSortable;
        // 
        // colLich7
        // 
        colLich7.DataPropertyName = "GiaoVien";
        colLich7.FillWeight = 130F;
        colLich7.HeaderText = "Người dạy";
        colLich7.MinimumWidth = 68;
        colLich7.Name = "colLich7";
        colLich7.ReadOnly = true;
        colLich7.SortMode = DataGridViewColumnSortMode.NotSortable;
        // 
        // lblChiTiet
        // 
        lblChiTiet.AutoEllipsis = true;
        lblChiTiet.BackColor = Color.White;
        lblChiTiet.Dock = DockStyle.Fill;
        lblChiTiet.Font = new Font("Segoe UI", 9.5F);
        lblChiTiet.ForeColor = Color.FromArgb(35, 61, 36);
        lblChiTiet.Location = new Point(20, 691);
        lblChiTiet.Margin = new Padding(0, 6, 0, 0);
        lblChiTiet.Name = "lblChiTiet";
        lblChiTiet.Padding = new Padding(10, 6, 10, 6);
        lblChiTiet.Size = new Size(1120, 32);
        lblChiTiet.TabIndex = 6;
        lblChiTiet.Text = "Chọn một buổi học để xem chi tiết.";
        lblChiTiet.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // UcThoiKhoaBieu
        // 
        AutoScaleDimensions = new SizeF(120F, 120F);
        AutoScaleMode = AutoScaleMode.Dpi;
        Controls.Add(khung);
        Font = new Font("Segoe UI", 11F);
        Name = "UcThoiKhoaBieu";
        Size = new Size(1160, 740);
        khung.ResumeLayout(false);
        khung.PerformLayout();
        pnlTuan.ResumeLayout(false);
        pnlTuan.PerformLayout();
        pnlLoc.ResumeLayout(false);
        pnlLoc.PerformLayout();
        pnlBang.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)dgvTuan).EndInit();
        ((System.ComponentModel.ISupportInitialize)dgvLich).EndInit();
        ResumeLayout(false);
    }
}
