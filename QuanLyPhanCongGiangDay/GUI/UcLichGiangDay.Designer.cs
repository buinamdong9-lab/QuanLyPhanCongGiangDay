namespace QuanLyPhanCongGiangDay.GUI;

partial class UcLichGiangDay
{
    private TableLayoutPanel khung = null!;
    private Label lblTieuDe = null!;
    private FlowLayoutPanel pnlTim = null!;
    private TextBox txtTim = null!;
    private ComboBox cboLocHocKy = null!;
    private ComboBox cboLocPhong = null!;
    private ComboBox cboLocTrangThai = null!;
    private CheckBox chkTheoTuan = null!;
    private Button btnTruocTuan = null!;
    private DateTimePicker dtpTuan = null!;
    private Button btnSauTuan = null!;
    private Button btnTuanNay = null!;
    private Button btnTim = null!;
    private Button btnMoi = null!;
    private FlowLayoutPanel pnlLenh = null!;
    private Button btnAuto = null!;
    private Button btnThem = null!;
    private Button btnSua = null!;
    private Button btnHuy = null!;
    private Button btnCheDo = null!;
    private Panel pnlBang = null!;
    private DataGridView dgvDanhSach = null!;
    private DataGridViewTextBoxColumn colMaLich = null!;
    private DataGridViewTextBoxColumn colNgay = null!;
    private DataGridViewTextBoxColumn colThu = null!;
    private DataGridViewTextBoxColumn colTietBD = null!;
    private DataGridViewTextBoxColumn colTietKT = null!;
    private DataGridViewTextBoxColumn colSoTiet = null!;
    private DataGridViewTextBoxColumn colMaLHP = null!;
    private DataGridViewTextBoxColumn colTenMH = null!;
    private DataGridViewTextBoxColumn colPhong = null!;
    private DataGridViewTextBoxColumn colGiaoVien = null!;
    private DataGridViewTextBoxColumn colTrangThai = null!;
    private DataGridView dgvTuan = null!;
    private DataGridViewTextBoxColumn colTuanTiet = null!;
    private DataGridViewTextBoxColumn colTuan2 = null!;
    private DataGridViewTextBoxColumn colTuan3 = null!;
    private DataGridViewTextBoxColumn colTuan4 = null!;
    private DataGridViewTextBoxColumn colTuan5 = null!;
    private DataGridViewTextBoxColumn colTuan6 = null!;
    private DataGridViewTextBoxColumn colTuan7 = null!;
    private DataGridViewTextBoxColumn colTuan8 = null!;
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
        DataGridViewCellStyle dataGridViewCellStyle4 = new DataGridViewCellStyle();
        DataGridViewCellStyle dataGridViewCellStyle5 = new DataGridViewCellStyle();
        DataGridViewCellStyle dataGridViewCellStyle6 = new DataGridViewCellStyle();
        khung = new TableLayoutPanel();
        lblTieuDe = new Label();
        pnlTim = new FlowLayoutPanel();
        txtTim = new TextBox();
        cboLocHocKy = new ComboBox();
        cboLocPhong = new ComboBox();
        cboLocTrangThai = new ComboBox();
        chkTheoTuan = new CheckBox();
        btnTruocTuan = new Button();
        dtpTuan = new DateTimePicker();
        btnSauTuan = new Button();
        btnTuanNay = new Button();
        btnTim = new Button();
        btnMoi = new Button();
        pnlLenh = new FlowLayoutPanel();
        btnAuto = new Button();
        btnThem = new Button();
        btnSua = new Button();
        btnHuy = new Button();
        btnCheDo = new Button();
        pnlBang = new Panel();
        dgvTuan = new DataGridView();
        colTuanTiet = new DataGridViewTextBoxColumn();
        colTuan2 = new DataGridViewTextBoxColumn();
        colTuan3 = new DataGridViewTextBoxColumn();
        colTuan4 = new DataGridViewTextBoxColumn();
        colTuan5 = new DataGridViewTextBoxColumn();
        colTuan6 = new DataGridViewTextBoxColumn();
        colTuan7 = new DataGridViewTextBoxColumn();
        colTuan8 = new DataGridViewTextBoxColumn();
        dgvDanhSach = new DataGridView();
        colMaLich = new DataGridViewTextBoxColumn();
        colNgay = new DataGridViewTextBoxColumn();
        colThu = new DataGridViewTextBoxColumn();
        colTietBD = new DataGridViewTextBoxColumn();
        colTietKT = new DataGridViewTextBoxColumn();
        colSoTiet = new DataGridViewTextBoxColumn();
        colMaLHP = new DataGridViewTextBoxColumn();
        colTenMH = new DataGridViewTextBoxColumn();
        colPhong = new DataGridViewTextBoxColumn();
        colGiaoVien = new DataGridViewTextBoxColumn();
        colTrangThai = new DataGridViewTextBoxColumn();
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
        pnlLenh.SuspendLayout();
        pnlBang.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)dgvTuan).BeginInit();
        ((System.ComponentModel.ISupportInitialize)dgvDanhSach).BeginInit();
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
        khung.Controls.Add(pnlLenh, 0, 2);
        khung.Controls.Add(pnlBang, 0, 3);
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
        khung.Size = new Size(1160, 740);
        khung.TabIndex = 0;
        // 
        // lblTieuDe
        // 
        lblTieuDe.AutoSize = true;
        lblTieuDe.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
        lblTieuDe.ForeColor = Color.FromArgb(35, 61, 36);
        lblTieuDe.Location = new Point(19, 16);
        lblTieuDe.Name = "lblTieuDe";
        lblTieuDe.Size = new Size(307, 46);
        lblTieuDe.TabIndex = 0;
        lblTieuDe.Text = "Lập lịch giảng dạy";
        // 
        // pnlTim
        // 
        pnlTim.AutoSize = true;
        pnlTim.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        pnlTim.Controls.Add(txtTim);
        pnlTim.Controls.Add(cboLocHocKy);
        pnlTim.Controls.Add(cboLocPhong);
        pnlTim.Controls.Add(cboLocTrangThai);
        pnlTim.Controls.Add(chkTheoTuan);
        pnlTim.Controls.Add(btnTruocTuan);
        pnlTim.Controls.Add(dtpTuan);
        pnlTim.Controls.Add(btnSauTuan);
        pnlTim.Controls.Add(btnTuanNay);
        pnlTim.Controls.Add(btnTim);
        pnlTim.Controls.Add(btnMoi);
        pnlTim.Dock = DockStyle.Fill;
        pnlTim.Location = new Point(19, 65);
        pnlTim.Name = "pnlTim";
        pnlTim.Size = new Size(1122, 87);
        pnlTim.TabIndex = 1;
        // 
        // txtTim
        // 
        txtTim.Location = new Point(3, 3);
        txtTim.MaxLength = 100;
        txtTim.Name = "txtTim";
        txtTim.PlaceholderText = "Mã LHP, môn học hoặc phòng";
        txtTim.Size = new Size(195, 32);
        txtTim.TabIndex = 0;
        txtTim.KeyDown += Tim_KeyDown;
        // 
        // cboLocHocKy
        // 
        cboLocHocKy.AccessibleName = "Lọc theo học kỳ";
        cboLocHocKy.DisplayMember = "TenHienThi";
        cboLocHocKy.DropDownStyle = ComboBoxStyle.DropDownList;
        cboLocHocKy.Location = new Point(204, 3);
        cboLocHocKy.Name = "cboLocHocKy";
        cboLocHocKy.Size = new Size(175, 33);
        cboLocHocKy.TabIndex = 1;
        cboLocHocKy.ValueMember = "MaHK";
        // 
        // cboLocPhong
        // 
        cboLocPhong.AccessibleName = "Lọc theo phòng học";
        cboLocPhong.DisplayMember = "HienThi";
        cboLocPhong.DropDownStyle = ComboBoxStyle.DropDownList;
        cboLocPhong.Location = new Point(385, 3);
        cboLocPhong.Name = "cboLocPhong";
        cboLocPhong.Size = new Size(185, 33);
        cboLocPhong.TabIndex = 2;
        cboLocPhong.ValueMember = "MaPhong";
        // 
        // cboLocTrangThai
        // 
        cboLocTrangThai.AccessibleName = "Lọc theo trạng thái";
        cboLocTrangThai.DropDownStyle = ComboBoxStyle.DropDownList;
        cboLocTrangThai.Items.AddRange(new object[] { "Tất cả trạng thái", "Bình thường", "Đã học", "Nghỉ", "Thi" });
        cboLocTrangThai.Location = new Point(576, 3);
        cboLocTrangThai.Name = "cboLocTrangThai";
        cboLocTrangThai.Size = new Size(145, 33);
        cboLocTrangThai.TabIndex = 3;
        // 
        // chkTheoTuan
        // 
        chkTheoTuan.Anchor = AnchorStyles.Left;
        chkTheoTuan.AutoSize = true;
        chkTheoTuan.Location = new Point(730, 7);
        chkTheoTuan.Margin = new Padding(6, 6, 4, 6);
        chkTheoTuan.Name = "chkTheoTuan";
        chkTheoTuan.Size = new Size(106, 29);
        chkTheoTuan.TabIndex = 4;
        chkTheoTuan.Text = "Lọc tuần";
        chkTheoTuan.CheckedChanged += LocTuan_Changed;
        // 
        // btnTruocTuan
        // 
        btnTruocTuan.AutoSize = true;
        btnTruocTuan.BackColor = Color.White;
        btnTruocTuan.FlatStyle = FlatStyle.Flat;
        btnTruocTuan.Location = new Point(843, 3);
        btnTruocTuan.Name = "btnTruocTuan";
        btnTruocTuan.Size = new Size(96, 36);
        btnTruocTuan.TabIndex = 5;
        btnTruocTuan.Text = "‹ Trước";
        btnTruocTuan.UseVisualStyleBackColor = false;
        btnTruocTuan.Click += DoiTuan_Click;
        // 
        // dtpTuan
        // 
        dtpTuan.AccessibleName = "Ngày thuộc tuần";
        dtpTuan.Format = DateTimePickerFormat.Short;
        dtpTuan.Location = new Point(926, 3);
        dtpTuan.Name = "dtpTuan";
        dtpTuan.Size = new Size(130, 32);
        dtpTuan.TabIndex = 6;
        dtpTuan.ValueChanged += NgayTuan_Changed;
        // 
        // btnSauTuan
        // 
        btnSauTuan.AutoSize = true;
        btnSauTuan.BackColor = Color.White;
        btnSauTuan.FlatStyle = FlatStyle.Flat;
        btnSauTuan.Location = new Point(3, 46);
        btnSauTuan.Name = "btnSauTuan";
        btnSauTuan.Size = new Size(96, 36);
        btnSauTuan.TabIndex = 7;
        btnSauTuan.Text = "Sau ›";
        btnSauTuan.UseVisualStyleBackColor = false;
        btnSauTuan.Click += DoiTuan_Click;
        // 
        // btnTuanNay
        // 
        btnTuanNay.AutoSize = true;
        btnTuanNay.BackColor = Color.White;
        btnTuanNay.FlatStyle = FlatStyle.Flat;
        btnTuanNay.Location = new Point(86, 46);
        btnTuanNay.Name = "btnTuanNay";
        btnTuanNay.Size = new Size(110, 36);
        btnTuanNay.TabIndex = 8;
        btnTuanNay.Text = "Tuần này";
        btnTuanNay.UseVisualStyleBackColor = false;
        btnTuanNay.Click += TuanNay_Click;
        // 
        // btnTim
        // 
        btnTim.AutoSize = true;
        btnTim.BackColor = Color.White;
        btnTim.FlatStyle = FlatStyle.Flat;
        btnTim.Location = new Point(193, 46);
        btnTim.Name = "btnTim";
        btnTim.Size = new Size(100, 38);
        btnTim.TabIndex = 9;
        btnTim.Text = "Tìm kiếm";
        btnTim.UseVisualStyleBackColor = false;
        btnTim.Click += Tim_Click;
        // 
        // btnMoi
        // 
        btnMoi.AutoSize = true;
        btnMoi.BackColor = Color.White;
        btnMoi.FlatStyle = FlatStyle.Flat;
        btnMoi.Location = new Point(299, 46);
        btnMoi.Name = "btnMoi";
        btnMoi.Size = new Size(96, 38);
        btnMoi.TabIndex = 10;
        btnMoi.Text = "Làm mới";
        btnMoi.UseVisualStyleBackColor = false;
        btnMoi.Click += Moi_Click;
        // 
        // pnlLenh
        // 
        pnlLenh.AutoSize = true;
        pnlLenh.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        btnAuto.Name = "btnAuto";
        btnAuto.Text = "Tự động lập lịch";
        btnAuto.AutoSize = true;
        btnAuto.MinimumSize = new Size(152,38);
        btnAuto.BackColor = Color.FromArgb(30,75,53);
        btnAuto.ForeColor = Color.White;
        btnAuto.FlatStyle = FlatStyle.Flat;
        btnAuto.Visible = false;
        btnAuto.Click+=LapTuDong;
        pnlLenh.Controls.Add(btnAuto);
        pnlLenh.Controls.Add(btnThem);
        pnlLenh.Controls.Add(btnSua);
        pnlLenh.Controls.Add(btnHuy);
        pnlLenh.Controls.Add(btnCheDo);
        pnlLenh.Dock = DockStyle.Fill;
        pnlLenh.Location = new Point(19, 158);
        pnlLenh.Name = "pnlLenh";
        pnlLenh.Size = new Size(1122, 44);
        pnlLenh.TabIndex = 2;
        // 
        // btnThem
        // 
        btnThem.AutoSize = true;
        btnThem.BackColor = Color.FromArgb(53, 78, 50);
        btnThem.FlatStyle = FlatStyle.Flat;
        btnThem.ForeColor = Color.White;
        btnThem.Location = new Point(3, 3);
        btnThem.Name = "btnThem";
        btnThem.Size = new Size(150, 38);
        btnThem.TabIndex = 0;
        btnThem.Text = "Thêm buổi học";
        btnThem.UseVisualStyleBackColor = false;
        btnThem.Click += Them_Click;
        // 
        // btnSua
        // 
        btnSua.AutoSize = true;
        btnSua.BackColor = Color.White;
        btnSua.FlatStyle = FlatStyle.Flat;
        btnSua.Location = new Point(159, 3);
        btnSua.Name = "btnSua";
        btnSua.Size = new Size(134, 38);
        btnSua.TabIndex = 1;
        btnSua.Text = "Sửa buổi học";
        btnSua.UseVisualStyleBackColor = false;
        btnSua.Click += Sua_Click;
        // 
        // btnHuy
        // 
        btnHuy.AutoSize = true;
        btnHuy.BackColor = Color.White;
        btnHuy.FlatStyle = FlatStyle.Flat;
        btnHuy.ForeColor = Color.FromArgb(168, 50, 50);
        btnHuy.Location = new Point(299, 3);
        btnHuy.Name = "btnHuy";
        btnHuy.Size = new Size(136, 38);
        btnHuy.TabIndex = 2;
        btnHuy.Text = "Hủy buổi học";
        btnHuy.UseVisualStyleBackColor = false;
        btnHuy.Click += Huy_Click;
        // 
        // btnCheDo
        // 
        btnCheDo.AutoSize = true;
        btnCheDo.BackColor = Color.White;
        btnCheDo.FlatStyle = FlatStyle.Flat;
        btnCheDo.Location = new Point(441, 3);
        btnCheDo.Name = "btnCheDo";
        btnCheDo.Size = new Size(141, 38);
        btnCheDo.TabIndex = 3;
        btnCheDo.Text = "Xem lưới tuần";
        btnCheDo.UseVisualStyleBackColor = false;
        btnCheDo.Click += CheDo_Click;
        // 
        // pnlBang
        // 
        pnlBang.Controls.Add(dgvTuan);
        pnlBang.Controls.Add(dgvDanhSach);
        pnlBang.Dock = DockStyle.Fill;
        pnlBang.Location = new Point(19, 208);
        pnlBang.Name = "pnlBang";
        pnlBang.Size = new Size(1122, 439);
        pnlBang.TabIndex = 3;
        // 
        // dgvTuan
        // 
        dgvTuan.AllowUserToAddRows = false;
        dgvTuan.AllowUserToDeleteRows = false;
        dataGridViewCellStyle1.BackColor = Color.FromArgb(243, 245, 239);
        dgvTuan.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
        dgvTuan.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgvTuan.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
        dgvTuan.BackgroundColor = Color.White;
        dgvTuan.BorderStyle = BorderStyle.None;
        dgvTuan.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
        dataGridViewCellStyle2.BackColor = Color.FromArgb(53, 78, 50);
        dataGridViewCellStyle2.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        dataGridViewCellStyle2.ForeColor = Color.White;
        dataGridViewCellStyle2.WrapMode = DataGridViewTriState.True;
        dgvTuan.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
        dgvTuan.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        dgvTuan.Columns.AddRange(new DataGridViewColumn[] { colTuanTiet, colTuan2, colTuan3, colTuan4, colTuan5, colTuan6, colTuan7, colTuan8 });
        dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
        dataGridViewCellStyle3.BackColor = SystemColors.Window;
        dataGridViewCellStyle3.Font = new Font("Segoe UI", 9.5F);
        dataGridViewCellStyle3.ForeColor = SystemColors.ControlText;
        dataGridViewCellStyle3.SelectionBackColor = SystemColors.Highlight;
        dataGridViewCellStyle3.SelectionForeColor = SystemColors.HighlightText;
        dataGridViewCellStyle3.WrapMode = DataGridViewTriState.True;
        dgvTuan.DefaultCellStyle = dataGridViewCellStyle3;
        dgvTuan.Dock = DockStyle.Fill;
        dgvTuan.EnableHeadersVisualStyles = false;
        dgvTuan.Location = new Point(0, 0);
        dgvTuan.Name = "dgvTuan";
        dgvTuan.ReadOnly = true;
        dgvTuan.RowHeadersVisible = false;
        dgvTuan.RowHeadersWidth = 51;
        dgvTuan.RowTemplate.Height = 36;
        dgvTuan.SelectionMode = DataGridViewSelectionMode.CellSelect;
        dgvTuan.Size = new Size(1122, 439);
        dgvTuan.TabIndex = 0;
        dgvTuan.Visible = false;
        dgvTuan.CellDoubleClick += LuoiTuan_DoubleClick;
        // 
        // colTuanTiet
        // 
        colTuanTiet.FillWeight = 45F;
        colTuanTiet.HeaderText = "Tiết";
        colTuanTiet.MinimumWidth = 6;
        colTuanTiet.Name = "colTuanTiet";
        colTuanTiet.ReadOnly = true;
        colTuanTiet.SortMode = DataGridViewColumnSortMode.NotSortable;
        // 
        // colTuan2
        // 
        colTuan2.HeaderText = "Thứ hai";
        colTuan2.MinimumWidth = 6;
        colTuan2.Name = "colTuan2";
        colTuan2.ReadOnly = true;
        colTuan2.SortMode = DataGridViewColumnSortMode.NotSortable;
        // 
        // colTuan3
        // 
        colTuan3.HeaderText = "Thứ ba";
        colTuan3.MinimumWidth = 6;
        colTuan3.Name = "colTuan3";
        colTuan3.ReadOnly = true;
        colTuan3.SortMode = DataGridViewColumnSortMode.NotSortable;
        // 
        // colTuan4
        // 
        colTuan4.HeaderText = "Thứ tư";
        colTuan4.MinimumWidth = 6;
        colTuan4.Name = "colTuan4";
        colTuan4.ReadOnly = true;
        colTuan4.SortMode = DataGridViewColumnSortMode.NotSortable;
        // 
        // colTuan5
        // 
        colTuan5.HeaderText = "Thứ năm";
        colTuan5.MinimumWidth = 6;
        colTuan5.Name = "colTuan5";
        colTuan5.ReadOnly = true;
        colTuan5.SortMode = DataGridViewColumnSortMode.NotSortable;
        // 
        // colTuan6
        // 
        colTuan6.HeaderText = "Thứ sáu";
        colTuan6.MinimumWidth = 6;
        colTuan6.Name = "colTuan6";
        colTuan6.ReadOnly = true;
        colTuan6.SortMode = DataGridViewColumnSortMode.NotSortable;
        // 
        // colTuan7
        // 
        colTuan7.HeaderText = "Thứ bảy";
        colTuan7.MinimumWidth = 6;
        colTuan7.Name = "colTuan7";
        colTuan7.ReadOnly = true;
        colTuan7.SortMode = DataGridViewColumnSortMode.NotSortable;
        // 
        // colTuan8
        // 
        colTuan8.HeaderText = "Chủ nhật";
        colTuan8.MinimumWidth = 6;
        colTuan8.Name = "colTuan8";
        colTuan8.ReadOnly = true;
        colTuan8.SortMode = DataGridViewColumnSortMode.NotSortable;
        // 
        // dgvDanhSach
        // 
        dgvDanhSach.AllowUserToAddRows = false;
        dgvDanhSach.AllowUserToDeleteRows = false;
        dataGridViewCellStyle4.BackColor = Color.FromArgb(243, 245, 239);
        dgvDanhSach.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle4;
        dgvDanhSach.AutoGenerateColumns = false;
        dgvDanhSach.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgvDanhSach.BackgroundColor = Color.White;
        dgvDanhSach.BorderStyle = BorderStyle.None;
        dataGridViewCellStyle5.BackColor = Color.FromArgb(53, 78, 50);
        dataGridViewCellStyle5.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
        dataGridViewCellStyle5.ForeColor = Color.White;
        dgvDanhSach.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle5;
        dgvDanhSach.ColumnHeadersHeight = 34;
        dgvDanhSach.Columns.AddRange(new DataGridViewColumn[] { colMaLich, colNgay, colThu, colTietBD, colTietKT, colSoTiet, colMaLHP, colTenMH, colPhong, colGiaoVien, colTrangThai });
        dgvDanhSach.Dock = DockStyle.Fill;
        dgvDanhSach.EnableHeadersVisualStyles = false;
        dgvDanhSach.Location = new Point(0, 0);
        dgvDanhSach.MultiSelect = false;
        dgvDanhSach.Name = "dgvDanhSach";
        dgvDanhSach.ReadOnly = true;
        dgvDanhSach.RowHeadersVisible = false;
        dgvDanhSach.RowHeadersWidth = 51;
        dgvDanhSach.RowTemplate.Height = 36;
        dgvDanhSach.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvDanhSach.Size = new Size(1122, 439);
        dgvDanhSach.TabIndex = 1;
        dgvDanhSach.CurrentCellChanged += ChonBuoi;
        // 
        // colMaLich
        // 
        colMaLich.DataPropertyName = "MaLich";
        colMaLich.FillWeight = 45F;
        colMaLich.HeaderText = "Mã";
        colMaLich.Name = "colMaLich";
        colMaLich.ReadOnly = true;
        // 
        // colNgay
        // 
        colNgay.DataPropertyName = "NgayHoc";
        dataGridViewCellStyle6.Format = "dd/MM/yyyy";
        colNgay.DefaultCellStyle = dataGridViewCellStyle6;
        colNgay.FillWeight = 82F;
        colNgay.HeaderText = "Ngày học";
        colNgay.Name = "colNgay";
        colNgay.ReadOnly = true;
        // 
        // colThu
        // 
        colThu.DataPropertyName = "Thu";
        colThu.FillWeight = 42F;
        colThu.HeaderText = "Thứ";
        colThu.Name = "colThu";
        colThu.ReadOnly = true;
        // 
        // colTietBD
        // 
        colTietBD.DataPropertyName = "TietBatDau";
        colTietBD.FillWeight = 45F;
        colTietBD.HeaderText = "Từ tiết";
        colTietBD.Name = "colTietBD";
        colTietBD.ReadOnly = true;
        // 
        // colTietKT
        // 
        colTietKT.DataPropertyName = "TietKetThuc";
        colTietKT.FillWeight = 48F;
        colTietKT.HeaderText = "Đến tiết";
        colTietKT.Name = "colTietKT";
        colTietKT.ReadOnly = true;
        // 
        // colSoTiet
        // 
        colSoTiet.DataPropertyName = "SoTiet";
        colSoTiet.FillWeight = 48F;
        colSoTiet.HeaderText = "Số tiết";
        colSoTiet.Name = "colSoTiet";
        colSoTiet.ReadOnly = true;
        // 
        // colMaLHP
        // 
        colMaLHP.DataPropertyName = "MaLHP";
        colMaLHP.FillWeight = 92F;
        colMaLHP.HeaderText = "Lớp học phần";
        colMaLHP.Name = "colMaLHP";
        colMaLHP.ReadOnly = true;
        // 
        // colTenMH
        // 
        colTenMH.DataPropertyName = "TenMH";
        colTenMH.FillWeight = 125F;
        colTenMH.HeaderText = "Môn học";
        colTenMH.Name = "colTenMH";
        colTenMH.ReadOnly = true;
        // 
        // colPhong
        // 
        colPhong.DataPropertyName = "MaPhong";
        colPhong.FillWeight = 58F;
        colPhong.HeaderText = "Phòng";
        colPhong.Name = "colPhong";
        colPhong.ReadOnly = true;
        // 
        // colGiaoVien
        // 
        colGiaoVien.DataPropertyName = "GiaoVienPhanCong";
        colGiaoVien.FillWeight = 140F;
        colGiaoVien.HeaderText = "Giáo viên phân công";
        colGiaoVien.Name = "colGiaoVien";
        colGiaoVien.ReadOnly = true;
        // 
        // colTrangThai
        // 
        colTrangThai.DataPropertyName = "TrangThai";
        colTrangThai.FillWeight = 78F;
        colTrangThai.HeaderText = "Trạng thái";
        colTrangThai.Name = "colTrangThai";
        colTrangThai.ReadOnly = true;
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
        pnlTrang.Location = new Point(19, 653);
        pnlTrang.Name = "pnlTrang";
        pnlTrang.Size = new Size(1122, 43);
        pnlTrang.TabIndex = 4;
        // 
        // btnDau
        // 
        btnDau.AutoSize = true;
        btnDau.BackColor = Color.White;
        btnDau.FlatStyle = FlatStyle.Flat;
        btnDau.Location = new Point(3, 3);
        btnDau.Name = "btnDau";
        btnDau.Size = new Size(75, 37);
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
        btnTruoc.Size = new Size(75, 37);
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
        btnSau.Size = new Size(75, 37);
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
        btnCuoi.Size = new Size(75, 37);
        btnCuoi.TabIndex = 3;
        btnCuoi.Text = "Cuối";
        btnCuoi.UseVisualStyleBackColor = false;
        btnCuoi.Click += Trang_Click;
        // 
        // cboCo
        // 
        cboCo.AccessibleName = "Số buổi mỗi trang";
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
        lblTrang.Location = new Point(399, 9);
        lblTrang.Name = "lblTrang";
        lblTrang.Size = new Size(0, 25);
        lblTrang.TabIndex = 5;
        // 
        // lblBao
        // 
        lblBao.Anchor = AnchorStyles.Left;
        lblBao.AutoSize = true;
        lblBao.Location = new Point(19, 699);
        lblBao.Name = "lblBao";
        lblBao.Size = new Size(0, 25);
        lblBao.TabIndex = 5;
        // 
        // UcLichGiangDay
        // 
        AutoScaleDimensions = new SizeF(120F, 120F);
        AutoScaleMode = AutoScaleMode.Dpi;
        Controls.Add(khung);
        Font = new Font("Segoe UI", 11F);
        Name = "UcLichGiangDay";
        Size = new Size(1160, 740);
        khung.ResumeLayout(false);
        khung.PerformLayout();
        pnlTim.ResumeLayout(false);
        pnlTim.PerformLayout();
        pnlLenh.ResumeLayout(false);
        pnlLenh.PerformLayout();
        pnlBang.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)dgvTuan).EndInit();
        ((System.ComponentModel.ISupportInitialize)dgvDanhSach).EndInit();
        pnlTrang.ResumeLayout(false);
        pnlTrang.PerformLayout();
        ResumeLayout(false);
    }
}
