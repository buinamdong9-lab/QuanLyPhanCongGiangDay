namespace QuanLyPhanCongGiangDay.GUI;

partial class UcPhieuPhanCong
{
    private TableLayoutPanel khung = null!;
    private Label lblTieuDe = null!;
    private FlowLayoutPanel pnlLoc = null!;
    private Label lblLocHocKy = null!;
    private ComboBox cboLocHocKy = null!;
    private Label lblLocKhoa = null!;
    private ComboBox cboLocKhoa = null!;
    private Label lblLocBoMon = null!;
    private ComboBox cboLocBoMon = null!;
    private Label lblLocTrangThai = null!;
    private ComboBox cboLocTrangThai = null!;
    private Button btnTaiLai = null!;
    private FlowLayoutPanel pnlLenh = null!;
    private Button btnTaoPhieu = null!;
    private Button btnSuaPhieu = null!;
    private Button btnXoaPhieu = null!;
    private Button btnKhoaDuyet = null!;
    private Button btnTraLaiBoMon = null!;
    private Button btnMoLopHocPhan = null!;
    private Button btnXuatExcel = null!;
    private Button btnInPhieu = null!;
    private Label lblDanhSachPhieu = null!;
    private DataGridView dgvPhieu = null!;
    private DataGridViewTextBoxColumn colPhieuMa = null!;
    private DataGridViewTextBoxColumn colPhieuHocKy = null!;
    private DataGridViewTextBoxColumn colPhieuKhoa = null!;
    private DataGridViewTextBoxColumn colPhieuBoMon = null!;
    private DataGridViewTextBoxColumn colPhieuTienDoGv = null!;
    private DataGridViewTextBoxColumn colPhieuTienDoTiet = null!;
    private DataGridViewTextBoxColumn colPhieuHanNop = null!;
    private DataGridViewTextBoxColumn colPhieuTrangThai = null!;
    private DataGridViewTextBoxColumn colPhieuLyDo = null!;
    private Label lblChiTietPhieu = null!;
    private DataGridView dgvChiTiet = null!;
    private DataGridViewTextBoxColumn colCtMaMon = null!;
    private DataGridViewTextBoxColumn colCtTenMon = null!;
    private DataGridViewTextBoxColumn colCtSoTinChi = null!;
    private DataGridViewTextBoxColumn colCtTietLyThuyet = null!;
    private DataGridViewTextBoxColumn colCtTietThucHanh = null!;
    private DataGridViewTextBoxColumn colCtSoTietMon = null!;
    private DataGridViewTextBoxColumn colCtGiaoVien = null!;
    private DataGridViewTextBoxColumn colCtVaiTro = null!;
    private DataGridViewTextBoxColumn colCtSoTietPhanCong = null!;
    private DataGridViewTextBoxColumn colCtGhiChu = null!;
    private Label lblBao = null!;

    private void InitializeComponent()
    {
        DataGridViewCellStyle altRowStyle = new DataGridViewCellStyle();
        DataGridViewCellStyle headerStyle = new DataGridViewCellStyle();
        DataGridViewCellStyle cellStyle = new DataGridViewCellStyle();
        khung = new TableLayoutPanel();
        lblTieuDe = new Label();
        pnlLoc = new FlowLayoutPanel();
        lblLocHocKy = new Label();
        cboLocHocKy = new ComboBox();
        lblLocKhoa = new Label();
        cboLocKhoa = new ComboBox();
        lblLocBoMon = new Label();
        cboLocBoMon = new ComboBox();
        lblLocTrangThai = new Label();
        cboLocTrangThai = new ComboBox();
        btnTaiLai = new Button();
        pnlLenh = new FlowLayoutPanel();
        btnTaoPhieu = new Button();
        btnSuaPhieu = new Button();
        btnXoaPhieu = new Button();
        btnKhoaDuyet = new Button();
        btnTraLaiBoMon = new Button();
        btnMoLopHocPhan = new Button();
        btnXuatExcel = new Button();
        btnInPhieu = new Button();
        lblDanhSachPhieu = new Label();
        dgvPhieu = new DataGridView();
        colPhieuMa = new DataGridViewTextBoxColumn();
        colPhieuHocKy = new DataGridViewTextBoxColumn();
        colPhieuKhoa = new DataGridViewTextBoxColumn();
        colPhieuBoMon = new DataGridViewTextBoxColumn();
        colPhieuTienDoGv = new DataGridViewTextBoxColumn();
        colPhieuTienDoTiet = new DataGridViewTextBoxColumn();
        colPhieuHanNop = new DataGridViewTextBoxColumn();
        colPhieuTrangThai = new DataGridViewTextBoxColumn();
        colPhieuLyDo = new DataGridViewTextBoxColumn();
        lblChiTietPhieu = new Label();
        dgvChiTiet = new DataGridView();
        colCtMaMon = new DataGridViewTextBoxColumn();
        colCtTenMon = new DataGridViewTextBoxColumn();
        colCtSoTinChi = new DataGridViewTextBoxColumn();
        colCtTietLyThuyet = new DataGridViewTextBoxColumn();
        colCtTietThucHanh = new DataGridViewTextBoxColumn();
        colCtSoTietMon = new DataGridViewTextBoxColumn();
        colCtGiaoVien = new DataGridViewTextBoxColumn();
        colCtVaiTro = new DataGridViewTextBoxColumn();
        colCtSoTietPhanCong = new DataGridViewTextBoxColumn();
        colCtGhiChu = new DataGridViewTextBoxColumn();
        lblBao = new Label();
        khung.SuspendLayout();
        pnlLoc.SuspendLayout();
        pnlLenh.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)dgvPhieu).BeginInit();
        ((System.ComponentModel.ISupportInitialize)dgvChiTiet).BeginInit();
        SuspendLayout();
        // 
        // khung
        // 
        khung.BackColor = Color.FromArgb(243, 245, 239);
        khung.ColumnCount = 1;
        khung.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        khung.Controls.Add(lblTieuDe, 0, 0);
        khung.Controls.Add(pnlLoc, 0, 1);
        khung.Controls.Add(pnlLenh, 0, 2);
        khung.Controls.Add(lblDanhSachPhieu, 0, 3);
        khung.Controls.Add(dgvPhieu, 0, 4);
        khung.Controls.Add(lblChiTietPhieu, 0, 5);
        khung.Controls.Add(dgvChiTiet, 0, 6);
        khung.Controls.Add(lblBao, 0, 7);
        khung.Dock = DockStyle.Fill;
        khung.Location = new Point(0, 0);
        khung.Name = "khung";
        khung.Padding = new Padding(16);
        khung.RowCount = 8;
        khung.RowStyles.Add(new RowStyle());
        khung.RowStyles.Add(new RowStyle());
        khung.RowStyles.Add(new RowStyle());
        khung.RowStyles.Add(new RowStyle());
        khung.RowStyles.Add(new RowStyle(SizeType.Percent, 45F));
        khung.RowStyles.Add(new RowStyle());
        khung.RowStyles.Add(new RowStyle(SizeType.Percent, 55F));
        khung.RowStyles.Add(new RowStyle());
        khung.Size = new Size(1212, 769);
        khung.TabIndex = 0;
        // 
        // lblTieuDe
        // 
        lblTieuDe.AutoSize = true;
        lblTieuDe.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
        lblTieuDe.ForeColor = Color.FromArgb(35, 61, 36);
        lblTieuDe.Location = new Point(16, 16);
        lblTieuDe.Margin = new Padding(0, 0, 0, 10);
        lblTieuDe.Name = "lblTieuDe";
        lblTieuDe.Size = new Size(334, 46);
        lblTieuDe.TabIndex = 0;
        lblTieuDe.Text = "PHIẾU PHÂN CÔNG";
        // 
        // pnlLoc
        // 
        pnlLoc.AutoSize = true;
        pnlLoc.Controls.Add(lblLocHocKy);
        pnlLoc.Controls.Add(cboLocHocKy);
        pnlLoc.Controls.Add(lblLocKhoa);
        pnlLoc.Controls.Add(cboLocKhoa);
        pnlLoc.Controls.Add(lblLocBoMon);
        pnlLoc.Controls.Add(cboLocBoMon);
        pnlLoc.Controls.Add(lblLocTrangThai);
        pnlLoc.Controls.Add(cboLocTrangThai);
        pnlLoc.Controls.Add(btnTaiLai);
        pnlLoc.Dock = DockStyle.Fill;
        pnlLoc.Location = new Point(16, 72);
        pnlLoc.Margin = new Padding(0, 0, 0, 6);
        pnlLoc.Name = "pnlLoc";
        pnlLoc.Size = new Size(1180, 66);
        pnlLoc.TabIndex = 1;
        // 
        // lblLocHocKy
        // 
        lblLocHocKy.AutoSize = true;
        lblLocHocKy.Location = new Point(0, 7);
        lblLocHocKy.Margin = new Padding(0, 7, 4, 0);
        lblLocHocKy.Name = "lblLocHocKy";
        lblLocHocKy.Size = new Size(72, 25);
        lblLocHocKy.TabIndex = 0;
        lblLocHocKy.Text = "Học kỳ:";
        // 
        // cboLocHocKy
        // 
        cboLocHocKy.DisplayMember = "HienThi";
        cboLocHocKy.DropDownStyle = ComboBoxStyle.DropDownList;
        cboLocHocKy.Location = new Point(76, 3);
        cboLocHocKy.Margin = new Padding(0, 3, 12, 3);
        cboLocHocKy.Name = "cboLocHocKy";
        cboLocHocKy.Size = new Size(210, 33);
        cboLocHocKy.TabIndex = 1;
        cboLocHocKy.ValueMember = "MaHK";
        cboLocHocKy.SelectedIndexChanged += Loc_SelectedIndexChanged;
        // 
        // lblLocKhoa
        // 
        lblLocKhoa.AutoSize = true;
        lblLocKhoa.Location = new Point(298, 7);
        lblLocKhoa.Margin = new Padding(0, 7, 4, 0);
        lblLocKhoa.Name = "lblLocKhoa";
        lblLocKhoa.Size = new Size(59, 25);
        lblLocKhoa.TabIndex = 2;
        lblLocKhoa.Text = "Khoa:";
        // 
        // cboLocKhoa
        // 
        cboLocKhoa.DisplayMember = "TenKhoa";
        cboLocKhoa.DropDownStyle = ComboBoxStyle.DropDownList;
        cboLocKhoa.Location = new Point(361, 3);
        cboLocKhoa.Margin = new Padding(0, 3, 12, 3);
        cboLocKhoa.Name = "cboLocKhoa";
        cboLocKhoa.Size = new Size(195, 33);
        cboLocKhoa.TabIndex = 3;
        cboLocKhoa.ValueMember = "MaKhoa";
        cboLocKhoa.SelectedIndexChanged += LocKhoa_SelectedIndexChanged;
        // 
        // lblLocBoMon
        // 
        lblLocBoMon.AutoSize = true;
        lblLocBoMon.Location = new Point(568, 7);
        lblLocBoMon.Margin = new Padding(0, 7, 4, 0);
        lblLocBoMon.Name = "lblLocBoMon";
        lblLocBoMon.Size = new Size(81, 25);
        lblLocBoMon.TabIndex = 4;
        lblLocBoMon.Text = "Bộ môn:";
        // 
        // cboLocBoMon
        // 
        cboLocBoMon.DisplayMember = "TenBM";
        cboLocBoMon.DropDownStyle = ComboBoxStyle.DropDownList;
        cboLocBoMon.Location = new Point(653, 3);
        cboLocBoMon.Margin = new Padding(0, 3, 12, 3);
        cboLocBoMon.Name = "cboLocBoMon";
        cboLocBoMon.Size = new Size(195, 33);
        cboLocBoMon.TabIndex = 5;
        cboLocBoMon.ValueMember = "MaBM";
        cboLocBoMon.SelectedIndexChanged += Loc_SelectedIndexChanged;
        // 
        // lblLocTrangThai
        // 
        lblLocTrangThai.AutoSize = true;
        lblLocTrangThai.Location = new Point(860, 7);
        lblLocTrangThai.Margin = new Padding(0, 7, 4, 0);
        lblLocTrangThai.Name = "lblLocTrangThai";
        lblLocTrangThai.Size = new Size(100, 25);
        lblLocTrangThai.TabIndex = 6;
        lblLocTrangThai.Text = "Trạng thái:";
        // 
        // cboLocTrangThai
        // 
        cboLocTrangThai.DropDownStyle = ComboBoxStyle.DropDownList;
        cboLocTrangThai.Items.AddRange(new object[] { "Tất cả trạng thái", "Chờ duyệt", "Cần chỉnh sửa", "Đã duyệt" });
        cboLocTrangThai.Location = new Point(964, 3);
        cboLocTrangThai.Margin = new Padding(0, 3, 12, 3);
        cboLocTrangThai.Name = "cboLocTrangThai";
        cboLocTrangThai.Size = new Size(175, 33);
        cboLocTrangThai.TabIndex = 7;
        cboLocTrangThai.SelectedIndexChanged += Loc_SelectedIndexChanged;
        // 
        // btnTaiLai
        // 
        btnTaiLai.FlatStyle = FlatStyle.Flat;
        btnTaiLai.Location = new Point(0, 36);
        btnTaiLai.Margin = new Padding(0, 2, 0, 2);
        btnTaiLai.Name = "btnTaiLai";
        btnTaiLai.Size = new Size(96, 34);
        btnTaiLai.TabIndex = 8;
        btnTaiLai.Text = "Tải lại";
        btnTaiLai.Click += TaiLai_Click;
        // 
        // pnlLenh
        // 
        pnlLenh.AutoSize = true;
        pnlLenh.Controls.Add(btnTaoPhieu);
        pnlLenh.Controls.Add(btnSuaPhieu);
        pnlLenh.Controls.Add(btnXoaPhieu);
        pnlLenh.Controls.Add(btnKhoaDuyet);
        pnlLenh.Controls.Add(btnTraLaiBoMon);
        pnlLenh.Controls.Add(btnMoLopHocPhan);
        pnlLenh.Controls.Add(btnXuatExcel);
        pnlLenh.Controls.Add(btnInPhieu);
        pnlLenh.Dock = DockStyle.Fill;
        pnlLenh.Location = new Point(16, 144);
        pnlLenh.Margin = new Padding(0, 0, 0, 8);
        pnlLenh.Name = "pnlLenh";
        pnlLenh.Size = new Size(1180, 36);
        pnlLenh.TabIndex = 2;
        // 
        // btnTaoPhieu
        // 
        btnTaoPhieu.BackColor = Color.FromArgb(53, 78, 50);
        btnTaoPhieu.FlatStyle = FlatStyle.Flat;
        btnTaoPhieu.ForeColor = Color.White;
        btnTaoPhieu.Location = new Point(0, 2);
        btnTaoPhieu.Margin = new Padding(0, 2, 6, 2);
        btnTaoPhieu.Name = "btnTaoPhieu";
        btnTaoPhieu.Size = new Size(145, 36);
        btnTaoPhieu.TabIndex = 0;
        btnTaoPhieu.Text = "+ Tạo phiếu";
        btnTaoPhieu.UseVisualStyleBackColor = false;
        btnTaoPhieu.Click += TaoPhieu_Click;
        // 
        // btnSuaPhieu
        // 
        btnSuaPhieu.FlatStyle = FlatStyle.Flat;
        btnSuaPhieu.Location = new Point(161, 2);
        btnSuaPhieu.Margin = new Padding(0, 2, 6, 2);
        btnSuaPhieu.Name = "btnSuaPhieu";
        btnSuaPhieu.Size = new Size(108, 36);
        btnSuaPhieu.TabIndex = 1;
        btnSuaPhieu.Text = "Sửa phiếu";
        btnSuaPhieu.Click += SuaPhieu_Click;
        // 
        // btnXoaPhieu
        // 
        btnXoaPhieu.FlatStyle = FlatStyle.Flat;
        btnXoaPhieu.Location = new Point(259, 2);
        btnXoaPhieu.Margin = new Padding(0, 2, 6, 2);
        btnXoaPhieu.Name = "btnXoaPhieu";
        btnXoaPhieu.Size = new Size(108, 36);
        btnXoaPhieu.TabIndex = 2;
        btnXoaPhieu.Text = "Xóa phiếu";
        btnXoaPhieu.Click += XoaPhieu_Click;
        // 
        // btnKhoaDuyet
        // 
        btnKhoaDuyet.BackColor = Color.FromArgb(46, 108, 72);
        btnKhoaDuyet.FlatStyle = FlatStyle.Flat;
        btnKhoaDuyet.ForeColor = Color.White;
        btnKhoaDuyet.Location = new Point(357, 2);
        btnKhoaDuyet.Margin = new Padding(0, 2, 6, 2);
        btnKhoaDuyet.Name = "btnKhoaDuyet";
        btnKhoaDuyet.Size = new Size(100, 36);
        btnKhoaDuyet.TabIndex = 6;
        btnKhoaDuyet.Text = "Duyệt";
        btnKhoaDuyet.UseVisualStyleBackColor = false;
        btnKhoaDuyet.Click += KhoaDuyet_Click;
        // 
        // btnTraLaiBoMon
        // 
        btnTraLaiBoMon.FlatStyle = FlatStyle.Flat;
        btnTraLaiBoMon.Location = new Point(473, 2);
        btnTraLaiBoMon.Margin = new Padding(0, 2, 6, 2);
        btnTraLaiBoMon.Name = "btnTraLaiBoMon";
        btnTraLaiBoMon.Size = new Size(100, 36);
        btnTraLaiBoMon.TabIndex = 7;
        btnTraLaiBoMon.Text = "Từ chối";
        btnTraLaiBoMon.Click += TraLaiBoMon_Click;
        // 
        // btnMoLopHocPhan
        // 
        btnMoLopHocPhan.BackColor = Color.FromArgb(31, 86, 134);
        btnMoLopHocPhan.FlatStyle = FlatStyle.Flat;
        btnMoLopHocPhan.ForeColor = Color.White;
        btnMoLopHocPhan.Location = new Point(584, 2);
        btnMoLopHocPhan.Margin = new Padding(0, 2, 6, 2);
        btnMoLopHocPhan.Name = "btnMoLopHocPhan";
        btnMoLopHocPhan.Size = new Size(195, 36);
        btnMoLopHocPhan.TabIndex = 9;
        btnMoLopHocPhan.Text = "Mở Lớp học phần →";
        btnMoLopHocPhan.UseVisualStyleBackColor = false;
        btnMoLopHocPhan.Click += MoLopHocPhan_Click;
        // 
        // btnXuatExcel
        // 
        btnXuatExcel.FlatStyle = FlatStyle.Flat;
        btnXuatExcel.Location = new Point(765, 2);
        btnXuatExcel.Margin = new Padding(0, 2, 6, 2);
        btnXuatExcel.Name = "btnXuatExcel";
        btnXuatExcel.Size = new Size(116, 36);
        btnXuatExcel.TabIndex = 10;
        btnXuatExcel.Text = "Xuất Excel";
        btnXuatExcel.Click += XuatExcel_Click;
        // 
        // btnInPhieu
        // 
        btnInPhieu.FlatStyle = FlatStyle.Flat;
        btnInPhieu.Location = new Point(866, 2);
        btnInPhieu.Margin = new Padding(0, 2, 0, 2);
        btnInPhieu.Name = "btnInPhieu";
        btnInPhieu.Size = new Size(104, 36);
        btnInPhieu.TabIndex = 11;
        btnInPhieu.Text = "In phiếu";
        btnInPhieu.Click += InPhieu_Click;
        // 
        // lblDanhSachPhieu
        // 
        lblDanhSachPhieu.AutoSize = true;
        lblDanhSachPhieu.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        lblDanhSachPhieu.ForeColor = Color.FromArgb(35, 61, 36);
        lblDanhSachPhieu.Location = new Point(16, 190);
        lblDanhSachPhieu.Margin = new Padding(0, 2, 0, 4);
        lblDanhSachPhieu.Name = "lblDanhSachPhieu";
        lblDanhSachPhieu.Size = new Size(440, 25);
        lblDanhSachPhieu.TabIndex = 3;
        lblDanhSachPhieu.Text = "Danh sách Phiếu phân công theo Khoa / Bộ môn";
        // 
        // dgvPhieu
        // 
        altRowStyle.BackColor = Color.FromArgb(248, 250, 245);
        headerStyle.BackColor = Color.FromArgb(53, 78, 50);
        headerStyle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        headerStyle.ForeColor = Color.White;
        headerStyle.Padding = new Padding(6, 0, 6, 0);
        headerStyle.SelectionBackColor = Color.FromArgb(53, 78, 50);
        headerStyle.SelectionForeColor = Color.White;
        cellStyle.BackColor = Color.White;
        cellStyle.ForeColor = Color.FromArgb(30, 38, 29);
        cellStyle.Padding = new Padding(6, 2, 6, 2);
        cellStyle.SelectionBackColor = Color.FromArgb(222, 233, 207);
        cellStyle.SelectionForeColor = Color.FromArgb(35, 61, 36);
        dgvPhieu.AllowUserToAddRows = false;
        dgvPhieu.AllowUserToDeleteRows = false;
        dgvPhieu.AlternatingRowsDefaultCellStyle = altRowStyle;
        dgvPhieu.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgvPhieu.BackgroundColor = Color.White;
        dgvPhieu.BorderStyle = BorderStyle.FixedSingle;
        dgvPhieu.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
        dgvPhieu.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
        dgvPhieu.ColumnHeadersDefaultCellStyle = headerStyle;
        dgvPhieu.ColumnHeadersHeight = 38;
        dgvPhieu.Columns.AddRange(new DataGridViewColumn[] { colPhieuMa, colPhieuHocKy, colPhieuKhoa, colPhieuBoMon, colPhieuTienDoGv, colPhieuTienDoTiet, colPhieuHanNop, colPhieuTrangThai, colPhieuLyDo });
        dgvPhieu.DefaultCellStyle = cellStyle;
        dgvPhieu.Dock = DockStyle.Fill;
        dgvPhieu.EnableHeadersVisualStyles = false;
        dgvPhieu.GridColor = Color.FromArgb(205, 213, 199);
        dgvPhieu.Location = new Point(16, 219);
        dgvPhieu.Margin = new Padding(0, 0, 0, 8);
        dgvPhieu.MultiSelect = false;
        dgvPhieu.Name = "dgvPhieu";
        dgvPhieu.ReadOnly = true;
        dgvPhieu.RowHeadersVisible = false;
        dgvPhieu.RowHeadersWidth = 51;
        dgvPhieu.RowTemplate.Height = 36;
        dgvPhieu.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvPhieu.Size = new Size(1180, 204);
        dgvPhieu.TabIndex = 4;
        dgvPhieu.SelectionChanged += Phieu_SelectionChanged;
        // 
        // colPhieuMa
        // 
        colPhieuMa.DataPropertyName = "MaPhieu";
        colPhieuMa.FillWeight = 38F;
        colPhieuMa.HeaderText = "Mã";
        colPhieuMa.MinimumWidth = 6;
        colPhieuMa.Name = "colPhieuMa";
        colPhieuMa.ReadOnly = true;
        // 
        // colPhieuHocKy
        // 
        colPhieuHocKy.DataPropertyName = "TenHK";
        colPhieuHocKy.FillWeight = 95F;
        colPhieuHocKy.HeaderText = "Học kỳ";
        colPhieuHocKy.MinimumWidth = 6;
        colPhieuHocKy.Name = "colPhieuHocKy";
        colPhieuHocKy.ReadOnly = true;
        // 
        // colPhieuKhoa
        // 
        colPhieuKhoa.DataPropertyName = "TenKhoa";
        colPhieuKhoa.FillWeight = 115F;
        colPhieuKhoa.HeaderText = "Khoa";
        colPhieuKhoa.MinimumWidth = 6;
        colPhieuKhoa.Name = "colPhieuKhoa";
        colPhieuKhoa.ReadOnly = true;
        // 
        // colPhieuBoMon
        // 
        colPhieuBoMon.DataPropertyName = "TenBM";
        colPhieuBoMon.FillWeight = 120F;
        colPhieuBoMon.HeaderText = "Bộ môn";
        colPhieuBoMon.MinimumWidth = 6;
        colPhieuBoMon.Name = "colPhieuBoMon";
        colPhieuBoMon.ReadOnly = true;
        // 
        // colPhieuTienDoGv
        // 
        colPhieuTienDoGv.DataPropertyName = "TienDoBoMon";
        colPhieuTienDoGv.FillWeight = 72F;
        colPhieuTienDoGv.HeaderText = "Đã gán GV";
        colPhieuTienDoGv.MinimumWidth = 6;
        colPhieuTienDoGv.Name = "colPhieuTienDoGv";
        colPhieuTienDoGv.ReadOnly = true;
        // 
        // colPhieuTienDoTiet
        // 
        colPhieuTienDoTiet.DataPropertyName = "TienDoTiet";
        colPhieuTienDoTiet.FillWeight = 72F;
        colPhieuTienDoTiet.HeaderText = "Tiết PC/Môn";
        colPhieuTienDoTiet.MinimumWidth = 6;
        colPhieuTienDoTiet.Name = "colPhieuTienDoTiet";
        colPhieuTienDoTiet.ReadOnly = true;
        // 
        // colPhieuHanNop
        // 
        colPhieuHanNop.DataPropertyName = "HanNopHienThi";
        colPhieuHanNop.FillWeight = 70F;
        colPhieuHanNop.HeaderText = "Hạn nộp";
        colPhieuHanNop.MinimumWidth = 6;
        colPhieuHanNop.Name = "colPhieuHanNop";
        colPhieuHanNop.ReadOnly = true;
        // 
        // colPhieuTrangThai
        // 
        colPhieuTrangThai.DataPropertyName = "TrangThai";
        colPhieuTrangThai.FillWeight = 120F;
        colPhieuTrangThai.HeaderText = "Trạng thái";
        colPhieuTrangThai.MinimumWidth = 6;
        colPhieuTrangThai.Name = "colPhieuTrangThai";
        colPhieuTrangThai.ReadOnly = true;
        // 
        // colPhieuLyDo
        // 
        colPhieuLyDo.DataPropertyName = "GhiChu";
        colPhieuLyDo.FillWeight = 125F;
        colPhieuLyDo.HeaderText = "Ghi chú";
        colPhieuLyDo.MinimumWidth = 6;
        colPhieuLyDo.Name = "colPhieuLyDo";
        colPhieuLyDo.ReadOnly = true;
        // 
        // lblChiTietPhieu
        // 
        lblChiTietPhieu.AutoSize = true;
        lblChiTietPhieu.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        lblChiTietPhieu.ForeColor = Color.FromArgb(35, 61, 36);
        lblChiTietPhieu.Location = new Point(16, 433);
        lblChiTietPhieu.Margin = new Padding(0, 2, 0, 4);
        lblChiTietPhieu.Name = "lblChiTietPhieu";
        lblChiTietPhieu.Size = new Size(458, 25);
        lblChiTietPhieu.TabIndex = 5;
        lblChiTietPhieu.Text = "Chi tiết Môn học & Phân công giảng viên trên phiếu";
        // 
        // dgvChiTiet
        // 
        dgvChiTiet.AllowUserToAddRows = false;
        dgvChiTiet.AllowUserToDeleteRows = false;
        dgvChiTiet.AlternatingRowsDefaultCellStyle = altRowStyle;
        dgvChiTiet.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgvChiTiet.BackgroundColor = Color.White;
        dgvChiTiet.BorderStyle = BorderStyle.FixedSingle;
        dgvChiTiet.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
        dgvChiTiet.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
        dgvChiTiet.ColumnHeadersDefaultCellStyle = headerStyle;
        dgvChiTiet.ColumnHeadersHeight = 38;
        dgvChiTiet.Columns.AddRange(new DataGridViewColumn[] { colCtMaMon, colCtTenMon, colCtSoTinChi, colCtTietLyThuyet, colCtTietThucHanh, colCtSoTietMon, colCtGiaoVien, colCtVaiTro, colCtSoTietPhanCong, colCtGhiChu });
        dgvChiTiet.DefaultCellStyle = cellStyle;
        dgvChiTiet.Dock = DockStyle.Fill;
        dgvChiTiet.EnableHeadersVisualStyles = false;
        dgvChiTiet.GridColor = Color.FromArgb(205, 213, 199);
        dgvChiTiet.Location = new Point(16, 462);
        dgvChiTiet.Margin = new Padding(0);
        dgvChiTiet.MultiSelect = false;
        dgvChiTiet.Name = "dgvChiTiet";
        dgvChiTiet.ReadOnly = true;
        dgvChiTiet.RowHeadersVisible = false;
        dgvChiTiet.RowHeadersWidth = 51;
        dgvChiTiet.RowTemplate.Height = 36;
        dgvChiTiet.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvChiTiet.Size = new Size(1180, 259);
        dgvChiTiet.TabIndex = 6;
        dgvChiTiet.SelectionChanged += ChiTiet_SelectionChanged;
        // 
        // colCtMaMon
        // 
        colCtMaMon.DataPropertyName = "MaMH";
        colCtMaMon.FillWeight = 58F;
        colCtMaMon.HeaderText = "Mã môn";
        colCtMaMon.MinimumWidth = 6;
        colCtMaMon.Name = "colCtMaMon";
        colCtMaMon.ReadOnly = true;
        // 
        // colCtTenMon
        // 
        colCtTenMon.DataPropertyName = "TenMH";
        colCtTenMon.FillWeight = 175F;
        colCtTenMon.HeaderText = "Tên môn học";
        colCtTenMon.MinimumWidth = 6;
        colCtTenMon.Name = "colCtTenMon";
        colCtTenMon.ReadOnly = true;
        // 
        // colCtSoTinChi
        // 
        colCtSoTinChi.DataPropertyName = "SoTinChi";
        colCtSoTinChi.FillWeight = 38F;
        colCtSoTinChi.HeaderText = "TC";
        colCtSoTinChi.MinimumWidth = 6;
        colCtSoTinChi.Name = "colCtSoTinChi";
        colCtSoTinChi.ReadOnly = true;
        // 
        // colCtTietLyThuyet
        // 
        colCtTietLyThuyet.DataPropertyName = "SoTietLT";
        colCtTietLyThuyet.FillWeight = 40F;
        colCtTietLyThuyet.HeaderText = "LT";
        colCtTietLyThuyet.MinimumWidth = 6;
        colCtTietLyThuyet.Name = "colCtTietLyThuyet";
        colCtTietLyThuyet.ReadOnly = true;
        // 
        // colCtTietThucHanh
        // 
        colCtTietThucHanh.DataPropertyName = "SoTietTH";
        colCtTietThucHanh.FillWeight = 40F;
        colCtTietThucHanh.HeaderText = "TH";
        colCtTietThucHanh.MinimumWidth = 6;
        colCtTietThucHanh.Name = "colCtTietThucHanh";
        colCtTietThucHanh.ReadOnly = true;
        // 
        // colCtSoTietMon
        // 
        colCtSoTietMon.DataPropertyName = "SoTietMon";
        colCtSoTietMon.FillWeight = 58F;
        colCtSoTietMon.HeaderText = "Tiết môn";
        colCtSoTietMon.MinimumWidth = 6;
        colCtSoTietMon.Name = "colCtSoTietMon";
        colCtSoTietMon.ReadOnly = true;
        // 
        // colCtGiaoVien
        // 
        colCtGiaoVien.DataPropertyName = "GiaoVienHienThi";
        colCtGiaoVien.FillWeight = 175F;
        colCtGiaoVien.HeaderText = "Giảng viên (BM phân công)";
        colCtGiaoVien.MinimumWidth = 6;
        colCtGiaoVien.Name = "colCtGiaoVien";
        colCtGiaoVien.ReadOnly = true;
        // 
        // colCtVaiTro
        // 
        colCtVaiTro.DataPropertyName = "VaiTro";
        colCtVaiTro.FillWeight = 78F;
        colCtVaiTro.HeaderText = "Vai trò";
        colCtVaiTro.MinimumWidth = 6;
        colCtVaiTro.Name = "colCtVaiTro";
        colCtVaiTro.ReadOnly = true;
        // 
        // colCtSoTietPhanCong
        // 
        colCtSoTietPhanCong.DataPropertyName = "SoTietPhanCong";
        colCtSoTietPhanCong.FillWeight = 58F;
        colCtSoTietPhanCong.HeaderText = "Tiết PC";
        colCtSoTietPhanCong.MinimumWidth = 6;
        colCtSoTietPhanCong.Name = "colCtSoTietPhanCong";
        colCtSoTietPhanCong.ReadOnly = true;
        // 
        // colCtGhiChu
        // 
        colCtGhiChu.DataPropertyName = "GhiChu";
        colCtGhiChu.FillWeight = 105F;
        colCtGhiChu.HeaderText = "Ghi chú";
        colCtGhiChu.MinimumWidth = 6;
        colCtGhiChu.Name = "colCtGhiChu";
        colCtGhiChu.ReadOnly = true;
        // 
        // lblBao
        // 
        lblBao.AutoSize = true;
        lblBao.Dock = DockStyle.Fill;
        lblBao.Location = new Point(16, 727);
        lblBao.Margin = new Padding(0, 6, 0, 0);
        lblBao.Name = "lblBao";
        lblBao.Size = new Size(1180, 26);
        lblBao.TabIndex = 7;
        // 
        // UcPhieuPhanCong
        // 
        AutoScaleDimensions = new SizeF(120F, 120F);
        AutoScaleMode = AutoScaleMode.Dpi;
        BackColor = Color.FromArgb(243, 245, 239);
        Controls.Add(khung);
        Font = new Font("Segoe UI", 11F);
        Name = "UcPhieuPhanCong";
        Size = new Size(1212, 769);
        khung.ResumeLayout(false);
        khung.PerformLayout();
        pnlLoc.ResumeLayout(false);
        pnlLoc.PerformLayout();
        pnlLenh.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)dgvPhieu).EndInit();
        ((System.ComponentModel.ISupportInitialize)dgvChiTiet).EndInit();
        ResumeLayout(false);
    }
}
