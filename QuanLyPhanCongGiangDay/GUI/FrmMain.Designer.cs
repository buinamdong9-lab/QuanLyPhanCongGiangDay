#pragma warning disable CS8600
namespace QuanLyPhanCongGiangDay.GUI;

partial class FrmMain
{
    private TableLayoutPanel khung = null!;
    private TableLayoutPanel dau = null!;
    private PictureBox picMta = null!;
    private TableLayoutPanel pnlNhanDien = null!;
    private Label lblHocVien = null!;
    private Label lblUngDung = null!;
    private Label lblTaiKhoan = null!;
    private Panel pnlKeVang = null!;
    private TableLayoutPanel pnlThan = null!;
    private TableLayoutPanel pnlSidebar = null!;
    private TableLayoutPanel pnlMenu = null!;
    private TableLayoutPanel pnlMenuBottom = null!;
    private Panel pnlVachMenu = null!;
    private Label lblTraCuu = null!;
    private Label lblDanhMuc = null!;
    private Label lblDaoTao = null!;
    private Label lblHeThong = null!;
    private RadioButton btnLich = null!;
    private RadioButton btnDanhSach = null!;
    private RadioButton btnTroLyAi = null!;
    private RadioButton btnKhoa = null!;
    private Panel pnlNoiDung = null!;
    private RadioButton btnBoMon = null!;
    private RadioButton btnMonHoc = null!;
    private RadioButton btnGiaoVien = null!;
    private RadioButton btnHocKy = null!;
    private RadioButton btnPhongHoc = null!;
    private RadioButton btnLopChuyenNganh = null!;
    private RadioButton btnLopHocPhan = null!;
    private RadioButton btnPhanCong = null!;
    private RadioButton btnPhieuPhanCong = null!;
    private RadioButton btnLapLich = null!;
    private RadioButton btnDashboard = null!;
    private RadioButton btnThongKe = null!;
    private RadioButton btnNguoiDung = null!;
    private RadioButton btnNhatKy = null!;
    private Button btnDoiMatKhau = null!;
    private Button thoat = null!;
    private UcNhatKyHeThong ucNhatKyHeThong = null!;
    private UcTroLyAi ucTroLyAi = null!;
    private UcNguoiDung ucNguoiDung = null!;
    private UcDashboard ucDashboard = null!;
    private UcThongKe ucThongKe = null!;
    private UcLichGiangDay ucLichGiangDay = null!;
    private UcPhanCongGiangDay ucPhanCongGiangDay = null!;
    private UcPhieuPhanCong ucPhieuPhanCong = null!;
    private UcLopHocPhan ucLopHocPhan = null!;
    private UcLopChuyenNganh ucLopChuyenNganh = null!;
    private UcPhongHoc ucPhongHoc = null!;
    private UcHocKy ucHocKy = null!;
    private UcGiaoVien ucGiaoVien = null!;
    private UcMonHoc ucMonHoc = null!;
    private UcBoMon ucBoMon = null!;
    private UcKhoa ucKhoa = null!;
    private UcThoiKhoaBieu pnlContent = null!;
    private TableLayoutPanel pnlChan = null!;
    private Label lblKetNoi = null!;
    private Label lblPhienBan = null!;

    private void InitializeComponent()
    {
        System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmMain));
        khung = new TableLayoutPanel();
        dau = new TableLayoutPanel();
        picMta = new PictureBox();
        pnlNhanDien = new TableLayoutPanel();
        lblHocVien = new Label();
        lblUngDung = new Label();
        lblTaiKhoan = new Label();
        pnlKeVang = new Panel();
        pnlThan = new TableLayoutPanel();
        pnlSidebar = new TableLayoutPanel();
        pnlMenu = new TableLayoutPanel();
        lblTraCuu = new Label();
        btnLich = new RadioButton();
        btnDanhSach = new RadioButton();
        btnTroLyAi = new RadioButton();
        lblDanhMuc = new Label();
        btnKhoa = new RadioButton();
        btnBoMon = new RadioButton();
        btnMonHoc = new RadioButton();
        btnGiaoVien = new RadioButton();
        btnHocKy = new RadioButton();
        btnPhongHoc = new RadioButton();
        btnLopChuyenNganh = new RadioButton();
        lblDaoTao = new Label();
        btnPhieuPhanCong = new RadioButton();
        btnLopHocPhan = new RadioButton();
        btnPhanCong = new RadioButton();
        btnLapLich = new RadioButton();
        btnDashboard = new RadioButton();
        btnThongKe = new RadioButton();
        lblHeThong = new Label();
        btnNguoiDung = new RadioButton();
        btnNhatKy = new RadioButton();
        pnlMenuBottom = new TableLayoutPanel();
        pnlVachMenu = new Panel();
        btnDoiMatKhau = new Button();
        thoat = new Button();
        pnlNoiDung = new Panel();
        ucNhatKyHeThong = new UcNhatKyHeThong();
        ucNguoiDung = new UcNguoiDung();
        ucTroLyAi = new UcTroLyAi();
        ucDashboard = new UcDashboard();
        ucThongKe = new UcThongKe();
        ucLichGiangDay = new UcLichGiangDay();
        ucPhanCongGiangDay = new UcPhanCongGiangDay();
        ucPhieuPhanCong = new UcPhieuPhanCong();
        ucLopHocPhan = new UcLopHocPhan();
        ucLopChuyenNganh = new UcLopChuyenNganh();
        ucPhongHoc = new UcPhongHoc();
        ucHocKy = new UcHocKy();
        ucGiaoVien = new UcGiaoVien();
        ucMonHoc = new UcMonHoc();
        ucBoMon = new UcBoMon();
        ucKhoa = new UcKhoa();
        pnlContent = new UcThoiKhoaBieu();
        pnlChan = new TableLayoutPanel();
        lblKetNoi = new Label();
        lblPhienBan = new Label();
        khung.SuspendLayout();
        dau.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)picMta).BeginInit();
        pnlNhanDien.SuspendLayout();
        pnlThan.SuspendLayout();
        pnlSidebar.SuspendLayout();
        pnlMenu.SuspendLayout();
        pnlMenuBottom.SuspendLayout();
        pnlNoiDung.SuspendLayout();
        pnlChan.SuspendLayout();
        SuspendLayout();
        // 
        // khung
        // 
        khung.ColumnCount = 1;
        khung.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        khung.Controls.Add(dau, 0, 0);
        khung.Controls.Add(pnlKeVang, 0, 1);
        khung.Controls.Add(pnlThan, 0, 2);
        khung.Controls.Add(pnlChan, 0, 3);
        khung.Dock = DockStyle.Fill;
        khung.Location = new Point(0, 0);
        khung.Margin = new Padding(0);
        khung.Name = "khung";
        khung.RowCount = 4;
        khung.RowStyles.Add(new RowStyle());
        khung.RowStyles.Add(new RowStyle(SizeType.Absolute, 3F));
        khung.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        khung.RowStyles.Add(new RowStyle(SizeType.Absolute, 28F));
        khung.Size = new Size(1440, 900);
        khung.TabIndex = 0;
        // 
        // dau
        // 
        dau.BackColor = Color.FromArgb(35, 61, 36);
        dau.ColumnCount = 3;
        dau.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 68F));
        dau.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        dau.ColumnStyles.Add(new ColumnStyle());
        dau.Controls.Add(picMta, 0, 0);
        dau.Controls.Add(pnlNhanDien, 1, 0);
        dau.Controls.Add(lblTaiKhoan, 2, 0);
        dau.Dock = DockStyle.Fill;
        dau.Location = new Point(0, 0);
        dau.Margin = new Padding(0);
        dau.MinimumSize = new Size(0, 74);
        dau.Name = "dau";
        dau.Padding = new Padding(16, 10, 20, 10);
        dau.RowCount = 1;
        dau.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        dau.Size = new Size(1440, 74);
        dau.TabIndex = 0;
        // 
        // picMta
        // 
        picMta.AccessibleName = "Logo Học viện Kỹ thuật Quân sự";
        picMta.Anchor = AnchorStyles.Left;
        picMta.Image = (Image)resources.GetObject("picMta.Image");
        picMta.Location = new Point(16, 10);
        picMta.Margin = new Padding(0);
        picMta.Name = "picMta";
        picMta.Size = new Size(54, 54);
        picMta.SizeMode = PictureBoxSizeMode.Zoom;
        picMta.TabIndex = 0;
        picMta.TabStop = false;
        // 
        // pnlNhanDien
        // 
        pnlNhanDien.Anchor = AnchorStyles.Left;
        pnlNhanDien.AutoSize = true;
        pnlNhanDien.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        pnlNhanDien.ColumnCount = 1;
        pnlNhanDien.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        pnlNhanDien.Controls.Add(lblHocVien, 0, 0);
        pnlNhanDien.Controls.Add(lblUngDung, 0, 1);
        pnlNhanDien.Location = new Point(84, 10);
        pnlNhanDien.Margin = new Padding(0);
        pnlNhanDien.Name = "pnlNhanDien";
        pnlNhanDien.RowCount = 2;
        pnlNhanDien.RowStyles.Add(new RowStyle());
        pnlNhanDien.RowStyles.Add(new RowStyle());
        pnlNhanDien.Size = new Size(337, 53);
        pnlNhanDien.TabIndex = 1;
        pnlNhanDien.Paint += pnlNhanDien_Paint;
        // 
        // lblHocVien
        // 
        lblHocVien.Anchor = AnchorStyles.Left;
        lblHocVien.AutoSize = true;
        lblHocVien.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
        lblHocVien.ForeColor = Color.White;
        lblHocVien.Location = new Point(0, 0);
        lblHocVien.Margin = new Padding(0, 0, 0, 2);
        lblHocVien.Name = "lblHocVien";
        lblHocVien.Size = new Size(337, 30);
        lblHocVien.TabIndex = 1;
        lblHocVien.Text = "HỌC VIỆN KỸ THUẬT QUÂN SỰ";
        // 
        // lblUngDung
        // 
        lblUngDung.Anchor = AnchorStyles.Left;
        lblUngDung.AutoSize = true;
        lblUngDung.Font = new Font("Segoe UI", 9.5F);
        lblUngDung.ForeColor = Color.FromArgb(228, 234, 224);
        lblUngDung.Location = new Point(0, 32);
        lblUngDung.Margin = new Padding(0);
        lblUngDung.Name = "lblUngDung";
        lblUngDung.Size = new Size(278, 21);
        lblUngDung.TabIndex = 2;
        lblUngDung.Text = "Hệ thống quản lý phân công giảng dạy";
        // 
        // lblTaiKhoan
        // 
        lblTaiKhoan.Anchor = AnchorStyles.Right;
        lblTaiKhoan.AutoEllipsis = true;
        lblTaiKhoan.AutoSize = true;
        lblTaiKhoan.BackColor = Color.FromArgb(53, 78, 50);
        lblTaiKhoan.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        lblTaiKhoan.ForeColor = Color.White;
        lblTaiKhoan.Location = new Point(1312, 20);
        lblTaiKhoan.Margin = new Padding(12, 0, 0, 0);
        lblTaiKhoan.MaximumSize = new Size(320, 48);
        lblTaiKhoan.Name = "lblTaiKhoan";
        lblTaiKhoan.Padding = new Padding(12, 6, 12, 6);
        lblTaiKhoan.Size = new Size(108, 33);
        lblTaiKhoan.TabIndex = 2;
        lblTaiKhoan.Text = "Tài khoản";
        lblTaiKhoan.TextAlign = ContentAlignment.MiddleCenter;
        // 
        // pnlKeVang
        // 
        pnlKeVang.BackColor = Color.FromArgb(197, 163, 83);
        pnlKeVang.Dock = DockStyle.Fill;
        pnlKeVang.Location = new Point(0, 74);
        pnlKeVang.Margin = new Padding(0);
        pnlKeVang.Name = "pnlKeVang";
        pnlKeVang.Size = new Size(1440, 3);
        pnlKeVang.TabIndex = 1;
        // 
        // pnlThan
        // 
        pnlThan.ColumnCount = 2;
        pnlThan.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 228F));
        pnlThan.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        pnlThan.Controls.Add(pnlSidebar, 0, 0);
        pnlThan.Controls.Add(pnlNoiDung, 1, 0);
        pnlThan.Dock = DockStyle.Fill;
        pnlThan.Location = new Point(0, 77);
        pnlThan.Margin = new Padding(0);
        pnlThan.Name = "pnlThan";
        pnlThan.RowCount = 1;
        pnlThan.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        pnlThan.Size = new Size(1440, 795);
        pnlThan.TabIndex = 2;
        // 
        // pnlSidebar
        // 
        pnlSidebar.BackColor = Color.FromArgb(53, 78, 50);
        pnlSidebar.ColumnCount = 1;
        pnlSidebar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        pnlSidebar.Controls.Add(pnlMenu, 0, 0);
        pnlSidebar.Controls.Add(pnlMenuBottom, 0, 1);
        pnlSidebar.Dock = DockStyle.Fill;
        pnlSidebar.Location = new Point(0, 0);
        pnlSidebar.Margin = new Padding(0);
        pnlSidebar.Name = "pnlSidebar";
        pnlSidebar.RowCount = 2;
        pnlSidebar.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        pnlSidebar.RowStyles.Add(new RowStyle());
        pnlSidebar.Size = new Size(228, 795);
        pnlSidebar.TabIndex = 0;
        // 
        // pnlMenu
        // 
        pnlMenu.AutoScroll = true;
        pnlMenu.BackColor = Color.FromArgb(53, 78, 50);
        pnlMenu.ColumnCount = 1;
        pnlMenu.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        pnlMenu.Controls.Add(lblTraCuu, 0, 0);
        pnlMenu.Controls.Add(btnLich, 0, 1);
        pnlMenu.Controls.Add(btnDanhSach, 0, 2);
        pnlMenu.Controls.Add(btnTroLyAi, 0, 3);
        pnlMenu.Controls.Add(lblDanhMuc, 0, 4);
        pnlMenu.Controls.Add(btnKhoa, 0, 5);
        pnlMenu.Controls.Add(btnBoMon, 0, 6);
        pnlMenu.Controls.Add(btnMonHoc, 0, 7);
        pnlMenu.Controls.Add(btnGiaoVien, 0, 8);
        pnlMenu.Controls.Add(btnHocKy, 0, 9);
        pnlMenu.Controls.Add(btnPhongHoc, 0, 10);
        pnlMenu.Controls.Add(btnLopChuyenNganh, 0, 11);
        pnlMenu.Controls.Add(lblDaoTao, 0, 12);
        pnlMenu.Controls.Add(btnPhieuPhanCong, 0, 13);
        pnlMenu.Controls.Add(btnLopHocPhan, 0, 14);
        pnlMenu.Controls.Add(btnPhanCong, 0, 15);
        pnlMenu.Controls.Add(btnLapLich, 0, 16);
        pnlMenu.Controls.Add(btnDashboard, 0, 17);
        pnlMenu.Controls.Add(btnThongKe, 0, 18);
        pnlMenu.Controls.Add(lblHeThong, 0, 19);
        pnlMenu.Controls.Add(btnNguoiDung, 0, 20);
        pnlMenu.Controls.Add(btnNhatKy, 0, 21);
        pnlMenu.Dock = DockStyle.Fill;
        pnlMenu.Location = new Point(0, 0);
        pnlMenu.Margin = new Padding(0);
        pnlMenu.Name = "pnlMenu";
        pnlMenu.Padding = new Padding(10, 6, 10, 4);
        pnlMenu.RowCount = 22;
        pnlMenu.RowStyles.Add(new RowStyle());
        pnlMenu.RowStyles.Add(new RowStyle());
        pnlMenu.RowStyles.Add(new RowStyle());
        pnlMenu.RowStyles.Add(new RowStyle());
        pnlMenu.RowStyles.Add(new RowStyle());
        pnlMenu.RowStyles.Add(new RowStyle());
        pnlMenu.RowStyles.Add(new RowStyle());
        pnlMenu.RowStyles.Add(new RowStyle());
        pnlMenu.RowStyles.Add(new RowStyle());
        pnlMenu.RowStyles.Add(new RowStyle());
        pnlMenu.RowStyles.Add(new RowStyle());
        pnlMenu.RowStyles.Add(new RowStyle());
        pnlMenu.RowStyles.Add(new RowStyle());
        pnlMenu.RowStyles.Add(new RowStyle());
        pnlMenu.RowStyles.Add(new RowStyle());
        pnlMenu.RowStyles.Add(new RowStyle());
        pnlMenu.RowStyles.Add(new RowStyle());
        pnlMenu.RowStyles.Add(new RowStyle());
        pnlMenu.RowStyles.Add(new RowStyle());
        pnlMenu.RowStyles.Add(new RowStyle());
        pnlMenu.RowStyles.Add(new RowStyle());
        pnlMenu.RowStyles.Add(new RowStyle());
        pnlMenu.Size = new Size(228, 692);
        pnlMenu.TabIndex = 0;
        // 
        // lblTraCuu
        // 
        lblTraCuu.Anchor = AnchorStyles.Left;
        lblTraCuu.AutoSize = true;
        lblTraCuu.Font = new Font("Segoe UI", 8F, FontStyle.Bold);
        lblTraCuu.ForeColor = Color.FromArgb(197, 163, 83);
        lblTraCuu.Location = new Point(20, 8);
        lblTraCuu.Margin = new Padding(10, 2, 0, 1);
        lblTraCuu.Name = "lblTraCuu";
        lblTraCuu.Size = new Size(70, 19);
        lblTraCuu.TabIndex = 0;
        lblTraCuu.Text = "TRA CỨU";
        // 
        // btnLich
        // 
        btnLich.Appearance = Appearance.Button;
        btnLich.BackColor = Color.FromArgb(53, 78, 50);
        btnLich.Checked = true;
        btnLich.Cursor = Cursors.Hand;
        btnLich.Dock = DockStyle.Top;
        btnLich.FlatAppearance.BorderSize = 0;
        btnLich.FlatAppearance.CheckedBackColor = Color.FromArgb(89, 107, 59);
        btnLich.FlatAppearance.MouseDownBackColor = Color.FromArgb(89, 107, 59);
        btnLich.FlatAppearance.MouseOverBackColor = Color.FromArgb(69, 90, 56);
        btnLich.FlatStyle = FlatStyle.Flat;
        btnLich.Font = new Font("Segoe UI", 9.5F);
        btnLich.ForeColor = Color.White;
        btnLich.Location = new Point(10, 29);
        btnLich.Margin = new Padding(0, 1, 0, 0);
        btnLich.Name = "btnLich";
        btnLich.Padding = new Padding(12, 0, 6, 0);
        btnLich.Size = new Size(208, 28);
        btnLich.TabIndex = 1;
        btnLich.TabStop = true;
        btnLich.Text = "Thời khóa biểu";
        btnLich.UseVisualStyleBackColor = false;
        btnLich.Click += Lich_Click;
        // 
        // btnDanhSach
        // 
        btnDanhSach.Appearance = Appearance.Button;
        btnDanhSach.BackColor = Color.FromArgb(53, 78, 50);
        btnDanhSach.Cursor = Cursors.Hand;
        btnDanhSach.Dock = DockStyle.Top;
        btnDanhSach.FlatAppearance.BorderSize = 0;
        btnDanhSach.FlatAppearance.CheckedBackColor = Color.FromArgb(89, 107, 59);
        btnDanhSach.FlatAppearance.MouseDownBackColor = Color.FromArgb(89, 107, 59);
        btnDanhSach.FlatAppearance.MouseOverBackColor = Color.FromArgb(69, 90, 56);
        btnDanhSach.FlatStyle = FlatStyle.Flat;
        btnDanhSach.Font = new Font("Segoe UI", 9.5F);
        btnDanhSach.ForeColor = Color.White;
        btnDanhSach.Location = new Point(10, 58);
        btnDanhSach.Margin = new Padding(0, 1, 0, 0);
        btnDanhSach.Name = "btnDanhSach";
        btnDanhSach.Padding = new Padding(12, 0, 6, 0);
        btnDanhSach.Size = new Size(208, 28);
        btnDanhSach.TabIndex = 2;
        btnDanhSach.Text = "Danh sách buổi học";
        btnDanhSach.UseVisualStyleBackColor = false;
        btnDanhSach.Click += DanhSach_Click;
        // 
        // btnTroLyAi
        // 
        btnTroLyAi.Appearance = Appearance.Button;
        btnTroLyAi.BackColor = Color.FromArgb(53, 78, 50);
        btnTroLyAi.Cursor = Cursors.Hand;
        btnTroLyAi.Dock = DockStyle.Top;
        btnTroLyAi.FlatAppearance.BorderSize = 0;
        btnTroLyAi.FlatAppearance.CheckedBackColor = Color.FromArgb(89, 107, 59);
        btnTroLyAi.FlatAppearance.MouseDownBackColor = Color.FromArgb(89, 107, 59);
        btnTroLyAi.FlatAppearance.MouseOverBackColor = Color.FromArgb(69, 90, 56);
        btnTroLyAi.FlatStyle = FlatStyle.Flat;
        btnTroLyAi.Font = new Font("Segoe UI", 9.5F);
        btnTroLyAi.ForeColor = Color.White;
        btnTroLyAi.Location = new Point(10, 87);
        btnTroLyAi.Margin = new Padding(0, 1, 0, 0);
        btnTroLyAi.Name = "btnTroLyAi";
        btnTroLyAi.Padding = new Padding(12, 0, 6, 0);
        btnTroLyAi.Size = new Size(208, 28);
        btnTroLyAi.TabIndex = 3;
        btnTroLyAi.Text = "Trợ lý AI";
        btnTroLyAi.UseVisualStyleBackColor = false;
        btnTroLyAi.Click += TroLyAi_Click;
        // 
        // lblDanhMuc
        // 
        lblDanhMuc.Anchor = AnchorStyles.Left;
        lblDanhMuc.AutoSize = true;
        lblDanhMuc.Font = new Font("Segoe UI", 8F, FontStyle.Bold);
        lblDanhMuc.ForeColor = Color.FromArgb(197, 163, 83);
        lblDanhMuc.Location = new Point(20, 120);
        lblDanhMuc.Margin = new Padding(10, 5, 0, 1);
        lblDanhMuc.Name = "lblDanhMuc";
        lblDanhMuc.Size = new Size(87, 19);
        lblDanhMuc.TabIndex = 3;
        lblDanhMuc.Text = "DANH MỤC";
        // 
        // btnKhoa
        // 
        btnKhoa.Appearance = Appearance.Button;
        btnKhoa.BackColor = Color.FromArgb(53, 78, 50);
        btnKhoa.Cursor = Cursors.Hand;
        btnKhoa.Dock = DockStyle.Top;
        btnKhoa.FlatAppearance.BorderSize = 0;
        btnKhoa.FlatAppearance.CheckedBackColor = Color.FromArgb(89, 107, 59);
        btnKhoa.FlatAppearance.MouseDownBackColor = Color.FromArgb(89, 107, 59);
        btnKhoa.FlatAppearance.MouseOverBackColor = Color.FromArgb(69, 90, 56);
        btnKhoa.FlatStyle = FlatStyle.Flat;
        btnKhoa.Font = new Font("Segoe UI", 9.5F);
        btnKhoa.ForeColor = Color.White;
        btnKhoa.Location = new Point(10, 141);
        btnKhoa.Margin = new Padding(0, 1, 0, 0);
        btnKhoa.Name = "btnKhoa";
        btnKhoa.Padding = new Padding(12, 0, 6, 0);
        btnKhoa.Size = new Size(208, 28);
        btnKhoa.TabIndex = 4;
        btnKhoa.Text = "Khoa";
        btnKhoa.UseVisualStyleBackColor = false;
        btnKhoa.Click += Khoa_Click;
        // 
        // btnBoMon
        // 
        btnBoMon.Appearance = Appearance.Button;
        btnBoMon.BackColor = Color.FromArgb(53, 78, 50);
        btnBoMon.Cursor = Cursors.Hand;
        btnBoMon.Dock = DockStyle.Top;
        btnBoMon.FlatAppearance.BorderSize = 0;
        btnBoMon.FlatAppearance.CheckedBackColor = Color.FromArgb(89, 107, 59);
        btnBoMon.FlatAppearance.MouseDownBackColor = Color.FromArgb(89, 107, 59);
        btnBoMon.FlatAppearance.MouseOverBackColor = Color.FromArgb(69, 90, 56);
        btnBoMon.FlatStyle = FlatStyle.Flat;
        btnBoMon.Font = new Font("Segoe UI", 9.5F);
        btnBoMon.ForeColor = Color.White;
        btnBoMon.Location = new Point(10, 170);
        btnBoMon.Margin = new Padding(0, 1, 0, 0);
        btnBoMon.Name = "btnBoMon";
        btnBoMon.Padding = new Padding(12, 0, 6, 0);
        btnBoMon.Size = new Size(208, 28);
        btnBoMon.TabIndex = 5;
        btnBoMon.Text = "Bộ môn";
        btnBoMon.UseVisualStyleBackColor = false;
        btnBoMon.Click += BoMon_Click;
        // 
        // btnMonHoc
        // 
        btnMonHoc.Appearance = Appearance.Button;
        btnMonHoc.BackColor = Color.FromArgb(53, 78, 50);
        btnMonHoc.Cursor = Cursors.Hand;
        btnMonHoc.Dock = DockStyle.Top;
        btnMonHoc.FlatAppearance.BorderSize = 0;
        btnMonHoc.FlatAppearance.CheckedBackColor = Color.FromArgb(89, 107, 59);
        btnMonHoc.FlatAppearance.MouseDownBackColor = Color.FromArgb(89, 107, 59);
        btnMonHoc.FlatAppearance.MouseOverBackColor = Color.FromArgb(69, 90, 56);
        btnMonHoc.FlatStyle = FlatStyle.Flat;
        btnMonHoc.Font = new Font("Segoe UI", 9.5F);
        btnMonHoc.ForeColor = Color.White;
        btnMonHoc.Location = new Point(10, 199);
        btnMonHoc.Margin = new Padding(0, 1, 0, 0);
        btnMonHoc.Name = "btnMonHoc";
        btnMonHoc.Padding = new Padding(12, 0, 6, 0);
        btnMonHoc.Size = new Size(208, 28);
        btnMonHoc.TabIndex = 6;
        btnMonHoc.Text = "Môn học";
        btnMonHoc.UseVisualStyleBackColor = false;
        btnMonHoc.Click += MonHoc_Click;
        // 
        // btnGiaoVien
        // 
        btnGiaoVien.Appearance = Appearance.Button;
        btnGiaoVien.BackColor = Color.FromArgb(53, 78, 50);
        btnGiaoVien.Cursor = Cursors.Hand;
        btnGiaoVien.Dock = DockStyle.Top;
        btnGiaoVien.FlatAppearance.BorderSize = 0;
        btnGiaoVien.FlatAppearance.CheckedBackColor = Color.FromArgb(89, 107, 59);
        btnGiaoVien.FlatAppearance.MouseDownBackColor = Color.FromArgb(89, 107, 59);
        btnGiaoVien.FlatAppearance.MouseOverBackColor = Color.FromArgb(69, 90, 56);
        btnGiaoVien.FlatStyle = FlatStyle.Flat;
        btnGiaoVien.Font = new Font("Segoe UI", 9.5F);
        btnGiaoVien.ForeColor = Color.White;
        btnGiaoVien.Location = new Point(10, 228);
        btnGiaoVien.Margin = new Padding(0, 1, 0, 0);
        btnGiaoVien.Name = "btnGiaoVien";
        btnGiaoVien.Padding = new Padding(12, 0, 6, 0);
        btnGiaoVien.Size = new Size(208, 28);
        btnGiaoVien.TabIndex = 7;
        btnGiaoVien.Text = "Giáo viên";
        btnGiaoVien.UseVisualStyleBackColor = false;
        btnGiaoVien.Click += GiaoVien_Click;
        // 
        // btnHocKy
        // 
        btnHocKy.Appearance = Appearance.Button;
        btnHocKy.BackColor = Color.FromArgb(53, 78, 50);
        btnHocKy.Cursor = Cursors.Hand;
        btnHocKy.Dock = DockStyle.Top;
        btnHocKy.FlatAppearance.BorderSize = 0;
        btnHocKy.FlatAppearance.CheckedBackColor = Color.FromArgb(89, 107, 59);
        btnHocKy.FlatAppearance.MouseDownBackColor = Color.FromArgb(89, 107, 59);
        btnHocKy.FlatAppearance.MouseOverBackColor = Color.FromArgb(69, 90, 56);
        btnHocKy.FlatStyle = FlatStyle.Flat;
        btnHocKy.Font = new Font("Segoe UI", 9.5F);
        btnHocKy.ForeColor = Color.White;
        btnHocKy.Location = new Point(10, 257);
        btnHocKy.Margin = new Padding(0, 1, 0, 0);
        btnHocKy.Name = "btnHocKy";
        btnHocKy.Padding = new Padding(12, 0, 6, 0);
        btnHocKy.Size = new Size(208, 28);
        btnHocKy.TabIndex = 8;
        btnHocKy.Text = "Học kỳ";
        btnHocKy.UseVisualStyleBackColor = false;
        btnHocKy.Click += HocKy_Click;
        // 
        // btnPhongHoc
        // 
        btnPhongHoc.Appearance = Appearance.Button;
        btnPhongHoc.BackColor = Color.FromArgb(53, 78, 50);
        btnPhongHoc.Cursor = Cursors.Hand;
        btnPhongHoc.Dock = DockStyle.Top;
        btnPhongHoc.FlatAppearance.BorderSize = 0;
        btnPhongHoc.FlatAppearance.CheckedBackColor = Color.FromArgb(89, 107, 59);
        btnPhongHoc.FlatAppearance.MouseDownBackColor = Color.FromArgb(89, 107, 59);
        btnPhongHoc.FlatAppearance.MouseOverBackColor = Color.FromArgb(69, 90, 56);
        btnPhongHoc.FlatStyle = FlatStyle.Flat;
        btnPhongHoc.Font = new Font("Segoe UI", 9.5F);
        btnPhongHoc.ForeColor = Color.White;
        btnPhongHoc.Location = new Point(10, 286);
        btnPhongHoc.Margin = new Padding(0, 1, 0, 0);
        btnPhongHoc.Name = "btnPhongHoc";
        btnPhongHoc.Padding = new Padding(12, 0, 6, 0);
        btnPhongHoc.Size = new Size(208, 28);
        btnPhongHoc.TabIndex = 9;
        btnPhongHoc.Text = "Phòng học";
        btnPhongHoc.UseVisualStyleBackColor = false;
        btnPhongHoc.Click += PhongHoc_Click;
        // 
        // btnLopChuyenNganh
        // 
        btnLopChuyenNganh.Appearance = Appearance.Button;
        btnLopChuyenNganh.BackColor = Color.FromArgb(53, 78, 50);
        btnLopChuyenNganh.Cursor = Cursors.Hand;
        btnLopChuyenNganh.Dock = DockStyle.Top;
        btnLopChuyenNganh.FlatAppearance.BorderSize = 0;
        btnLopChuyenNganh.FlatAppearance.CheckedBackColor = Color.FromArgb(89, 107, 59);
        btnLopChuyenNganh.FlatAppearance.MouseDownBackColor = Color.FromArgb(89, 107, 59);
        btnLopChuyenNganh.FlatAppearance.MouseOverBackColor = Color.FromArgb(69, 90, 56);
        btnLopChuyenNganh.FlatStyle = FlatStyle.Flat;
        btnLopChuyenNganh.Font = new Font("Segoe UI", 9.5F);
        btnLopChuyenNganh.ForeColor = Color.White;
        btnLopChuyenNganh.Location = new Point(10, 315);
        btnLopChuyenNganh.Margin = new Padding(0, 1, 0, 0);
        btnLopChuyenNganh.Name = "btnLopChuyenNganh";
        btnLopChuyenNganh.Padding = new Padding(12, 0, 6, 0);
        btnLopChuyenNganh.Size = new Size(208, 28);
        btnLopChuyenNganh.TabIndex = 10;
        btnLopChuyenNganh.Text = "Lớp chuyên ngành";
        btnLopChuyenNganh.UseVisualStyleBackColor = false;
        btnLopChuyenNganh.Click += LopChuyenNganh_Click;
        // 
        // lblDaoTao
        // 
        lblDaoTao.Anchor = AnchorStyles.Left;
        lblDaoTao.AutoSize = true;
        lblDaoTao.Font = new Font("Segoe UI", 8F, FontStyle.Bold);
        lblDaoTao.ForeColor = Color.FromArgb(197, 163, 83);
        lblDaoTao.Location = new Point(20, 348);
        lblDaoTao.Margin = new Padding(10, 5, 0, 1);
        lblDaoTao.Name = "lblDaoTao";
        lblDaoTao.Size = new Size(151, 19);
        lblDaoTao.TabIndex = 11;
        lblDaoTao.Text = "ĐÀO TẠO - BÁO CÁO";
        // 
        // btnPhieuPhanCong
        // 
        btnPhieuPhanCong.Appearance = Appearance.Button;
        btnPhieuPhanCong.BackColor = Color.FromArgb(53, 78, 50);
        btnPhieuPhanCong.Cursor = Cursors.Hand;
        btnPhieuPhanCong.Dock = DockStyle.Top;
        btnPhieuPhanCong.FlatAppearance.BorderSize = 0;
        btnPhieuPhanCong.FlatAppearance.CheckedBackColor = Color.FromArgb(89, 107, 59);
        btnPhieuPhanCong.FlatAppearance.MouseDownBackColor = Color.FromArgb(89, 107, 59);
        btnPhieuPhanCong.FlatAppearance.MouseOverBackColor = Color.FromArgb(69, 90, 56);
        btnPhieuPhanCong.FlatStyle = FlatStyle.Flat;
        btnPhieuPhanCong.Font = new Font("Segoe UI", 9.5F);
        btnPhieuPhanCong.ForeColor = Color.White;
        btnPhieuPhanCong.Location = new Point(10, 369);
        btnPhieuPhanCong.Margin = new Padding(0, 1, 0, 0);
        btnPhieuPhanCong.Name = "btnPhieuPhanCong";
        btnPhieuPhanCong.Padding = new Padding(12, 0, 6, 0);
        btnPhieuPhanCong.Size = new Size(208, 28);
        btnPhieuPhanCong.TabIndex = 14;
        btnPhieuPhanCong.Text = "Phiếu phân công";
        btnPhieuPhanCong.UseVisualStyleBackColor = false;
        btnPhieuPhanCong.Click += PhieuPhanCong_Click;
        // 
        // btnLopHocPhan
        // 
        btnLopHocPhan.Appearance = Appearance.Button;
        btnLopHocPhan.BackColor = Color.FromArgb(53, 78, 50);
        btnLopHocPhan.Cursor = Cursors.Hand;
        btnLopHocPhan.Dock = DockStyle.Top;
        btnLopHocPhan.FlatAppearance.BorderSize = 0;
        btnLopHocPhan.FlatAppearance.CheckedBackColor = Color.FromArgb(89, 107, 59);
        btnLopHocPhan.FlatAppearance.MouseDownBackColor = Color.FromArgb(89, 107, 59);
        btnLopHocPhan.FlatAppearance.MouseOverBackColor = Color.FromArgb(69, 90, 56);
        btnLopHocPhan.FlatStyle = FlatStyle.Flat;
        btnLopHocPhan.Font = new Font("Segoe UI", 9.5F);
        btnLopHocPhan.ForeColor = Color.White;
        btnLopHocPhan.Location = new Point(10, 398);
        btnLopHocPhan.Margin = new Padding(0, 1, 0, 0);
        btnLopHocPhan.Name = "btnLopHocPhan";
        btnLopHocPhan.Padding = new Padding(12, 0, 6, 0);
        btnLopHocPhan.Size = new Size(208, 28);
        btnLopHocPhan.TabIndex = 12;
        btnLopHocPhan.Text = "Lớp học phần";
        btnLopHocPhan.UseVisualStyleBackColor = false;
        btnLopHocPhan.Click += LopHocPhan_Click;
        // 
        // btnPhanCong
        // 
        btnPhanCong.Appearance = Appearance.Button;
        btnPhanCong.BackColor = Color.FromArgb(53, 78, 50);
        btnPhanCong.Cursor = Cursors.Hand;
        btnPhanCong.Dock = DockStyle.Top;
        btnPhanCong.FlatAppearance.BorderSize = 0;
        btnPhanCong.FlatAppearance.CheckedBackColor = Color.FromArgb(89, 107, 59);
        btnPhanCong.FlatAppearance.MouseDownBackColor = Color.FromArgb(89, 107, 59);
        btnPhanCong.FlatAppearance.MouseOverBackColor = Color.FromArgb(69, 90, 56);
        btnPhanCong.FlatStyle = FlatStyle.Flat;
        btnPhanCong.Font = new Font("Segoe UI", 9.5F);
        btnPhanCong.ForeColor = Color.White;
        btnPhanCong.Location = new Point(10, 427);
        btnPhanCong.Margin = new Padding(0, 1, 0, 0);
        btnPhanCong.Name = "btnPhanCong";
        btnPhanCong.Padding = new Padding(12, 0, 6, 0);
        btnPhanCong.Size = new Size(208, 28);
        btnPhanCong.TabIndex = 13;
        btnPhanCong.Text = "Phân công giảng dạy";
        btnPhanCong.UseVisualStyleBackColor = false;
        btnPhanCong.Click += PhanCong_Click;
        // 
        // btnLapLich
        // 
        btnLapLich.Appearance = Appearance.Button;
        btnLapLich.BackColor = Color.FromArgb(53, 78, 50);
        btnLapLich.Cursor = Cursors.Hand;
        btnLapLich.Dock = DockStyle.Top;
        btnLapLich.FlatAppearance.BorderSize = 0;
        btnLapLich.FlatAppearance.CheckedBackColor = Color.FromArgb(89, 107, 59);
        btnLapLich.FlatAppearance.MouseDownBackColor = Color.FromArgb(89, 107, 59);
        btnLapLich.FlatAppearance.MouseOverBackColor = Color.FromArgb(69, 90, 56);
        btnLapLich.FlatStyle = FlatStyle.Flat;
        btnLapLich.Font = new Font("Segoe UI", 9.5F);
        btnLapLich.ForeColor = Color.White;
        btnLapLich.Location = new Point(10, 456);
        btnLapLich.Margin = new Padding(0, 1, 0, 0);
        btnLapLich.Name = "btnLapLich";
        btnLapLich.Padding = new Padding(12, 0, 6, 0);
        btnLapLich.Size = new Size(208, 28);
        btnLapLich.TabIndex = 14;
        btnLapLich.Text = "Lập lịch giảng dạy";
        btnLapLich.UseVisualStyleBackColor = false;
        btnLapLich.Click += LapLich_Click;
        // 
        // btnDashboard
        // 
        btnDashboard.Appearance = Appearance.Button;
        btnDashboard.BackColor = Color.FromArgb(53, 78, 50);
        btnDashboard.Cursor = Cursors.Hand;
        btnDashboard.Dock = DockStyle.Top;
        btnDashboard.FlatAppearance.BorderSize = 0;
        btnDashboard.FlatAppearance.CheckedBackColor = Color.FromArgb(89, 107, 59);
        btnDashboard.FlatAppearance.MouseDownBackColor = Color.FromArgb(89, 107, 59);
        btnDashboard.FlatAppearance.MouseOverBackColor = Color.FromArgb(69, 90, 56);
        btnDashboard.FlatStyle = FlatStyle.Flat;
        btnDashboard.Font = new Font("Segoe UI", 9.5F);
        btnDashboard.ForeColor = Color.White;
        btnDashboard.Location = new Point(10, 485);
        btnDashboard.Margin = new Padding(0, 1, 0, 0);
        btnDashboard.Name = "btnDashboard";
        btnDashboard.Padding = new Padding(12, 0, 6, 0);
        btnDashboard.Size = new Size(208, 28);
        btnDashboard.TabIndex = 15;
        btnDashboard.Text = "Tổng quan đào tạo";
        btnDashboard.UseVisualStyleBackColor = false;
        btnDashboard.Click += Dashboard_Click;
        // 
        // btnThongKe
        // 
        btnThongKe.Appearance = Appearance.Button;
        btnThongKe.BackColor = Color.FromArgb(53, 78, 50);
        btnThongKe.Cursor = Cursors.Hand;
        btnThongKe.Dock = DockStyle.Top;
        btnThongKe.FlatAppearance.BorderSize = 0;
        btnThongKe.FlatAppearance.CheckedBackColor = Color.FromArgb(89, 107, 59);
        btnThongKe.FlatAppearance.MouseDownBackColor = Color.FromArgb(89, 107, 59);
        btnThongKe.FlatAppearance.MouseOverBackColor = Color.FromArgb(69, 90, 56);
        btnThongKe.FlatStyle = FlatStyle.Flat;
        btnThongKe.Font = new Font("Segoe UI", 9.5F);
        btnThongKe.ForeColor = Color.White;
        btnThongKe.Location = new Point(10, 514);
        btnThongKe.Margin = new Padding(0, 1, 0, 0);
        btnThongKe.Name = "btnThongKe";
        btnThongKe.Padding = new Padding(12, 0, 6, 0);
        btnThongKe.Size = new Size(208, 28);
        btnThongKe.TabIndex = 16;
        btnThongKe.Text = "Thống kê, báo cáo";
        btnThongKe.UseVisualStyleBackColor = false;
        btnThongKe.Click += ThongKe_Click;
        // 
        // lblHeThong
        // 
        lblHeThong.Anchor = AnchorStyles.Left;
        lblHeThong.AutoSize = true;
        lblHeThong.Font = new Font("Segoe UI", 8F, FontStyle.Bold);
        lblHeThong.ForeColor = Color.FromArgb(197, 163, 83);
        lblHeThong.Location = new Point(20, 547);
        lblHeThong.Margin = new Padding(10, 5, 0, 1);
        lblHeThong.Name = "lblHeThong";
        lblHeThong.Size = new Size(82, 19);
        lblHeThong.TabIndex = 17;
        lblHeThong.Text = "HỆ THỐNG";
        // 
        // btnNguoiDung
        // 
        btnNguoiDung.Appearance = Appearance.Button;
        btnNguoiDung.BackColor = Color.FromArgb(53, 78, 50);
        btnNguoiDung.Cursor = Cursors.Hand;
        btnNguoiDung.Dock = DockStyle.Top;
        btnNguoiDung.FlatAppearance.BorderSize = 0;
        btnNguoiDung.FlatAppearance.CheckedBackColor = Color.FromArgb(89, 107, 59);
        btnNguoiDung.FlatAppearance.MouseDownBackColor = Color.FromArgb(89, 107, 59);
        btnNguoiDung.FlatAppearance.MouseOverBackColor = Color.FromArgb(69, 90, 56);
        btnNguoiDung.FlatStyle = FlatStyle.Flat;
        btnNguoiDung.Font = new Font("Segoe UI", 9.5F);
        btnNguoiDung.ForeColor = Color.White;
        btnNguoiDung.Location = new Point(10, 568);
        btnNguoiDung.Margin = new Padding(0, 1, 0, 0);
        btnNguoiDung.Name = "btnNguoiDung";
        btnNguoiDung.Padding = new Padding(12, 0, 6, 0);
        btnNguoiDung.Size = new Size(208, 28);
        btnNguoiDung.TabIndex = 18;
        btnNguoiDung.Text = "Quản lý tài khoản";
        btnNguoiDung.UseVisualStyleBackColor = false;
        btnNguoiDung.Click += NguoiDung_Click;
        // 
        // btnNhatKy
        // 
        btnNhatKy.Appearance = Appearance.Button;
        btnNhatKy.BackColor = Color.FromArgb(53, 78, 50);
        btnNhatKy.Cursor = Cursors.Hand;
        btnNhatKy.Dock = DockStyle.Top;
        btnNhatKy.FlatAppearance.BorderSize = 0;
        btnNhatKy.FlatAppearance.CheckedBackColor = Color.FromArgb(89, 107, 59);
        btnNhatKy.FlatAppearance.MouseDownBackColor = Color.FromArgb(89, 107, 59);
        btnNhatKy.FlatAppearance.MouseOverBackColor = Color.FromArgb(69, 90, 56);
        btnNhatKy.FlatStyle = FlatStyle.Flat;
        btnNhatKy.Font = new Font("Segoe UI", 9.5F);
        btnNhatKy.ForeColor = Color.White;
        btnNhatKy.Location = new Point(10, 597);
        btnNhatKy.Margin = new Padding(0, 1, 0, 0);
        btnNhatKy.Name = "btnNhatKy";
        btnNhatKy.Padding = new Padding(12, 0, 6, 0);
        btnNhatKy.Size = new Size(208, 28);
        btnNhatKy.TabIndex = 19;
        btnNhatKy.Text = "Nhật ký · Nhập liệu";
        btnNhatKy.UseVisualStyleBackColor = false;
        btnNhatKy.Click += NhatKy_Click;
        // 
        // pnlMenuBottom
        // 
        pnlMenuBottom.AutoSize = true;
        pnlMenuBottom.BackColor = Color.FromArgb(41, 63, 39);
        pnlMenuBottom.ColumnCount = 1;
        pnlMenuBottom.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        pnlMenuBottom.Controls.Add(pnlVachMenu, 0, 0);
        pnlMenuBottom.Controls.Add(btnDoiMatKhau, 0, 1);
        pnlMenuBottom.Controls.Add(thoat, 0, 2);
        pnlMenuBottom.Dock = DockStyle.Fill;
        pnlMenuBottom.Location = new Point(0, 692);
        pnlMenuBottom.Margin = new Padding(0);
        pnlMenuBottom.Name = "pnlMenuBottom";
        pnlMenuBottom.Padding = new Padding(10, 6, 10, 10);
        pnlMenuBottom.RowCount = 3;
        pnlMenuBottom.RowStyles.Add(new RowStyle());
        pnlMenuBottom.RowStyles.Add(new RowStyle());
        pnlMenuBottom.RowStyles.Add(new RowStyle());
        pnlMenuBottom.Size = new Size(228, 103);
        pnlMenuBottom.TabIndex = 1;
        // 
        // pnlVachMenu
        // 
        pnlVachMenu.BackColor = Color.FromArgb(89, 107, 59);
        pnlVachMenu.Dock = DockStyle.Top;
        pnlVachMenu.Location = new Point(12, 6);
        pnlVachMenu.Margin = new Padding(2, 0, 2, 8);
        pnlVachMenu.Name = "pnlVachMenu";
        pnlVachMenu.Size = new Size(204, 1);
        pnlVachMenu.TabIndex = 0;
        // 
        // btnDoiMatKhau
        // 
        btnDoiMatKhau.BackColor = Color.FromArgb(56, 82, 52);
        btnDoiMatKhau.Cursor = Cursors.Hand;
        btnDoiMatKhau.Dock = DockStyle.Top;
        btnDoiMatKhau.FlatAppearance.BorderSize = 0;
        btnDoiMatKhau.FlatAppearance.MouseDownBackColor = Color.FromArgb(46, 68, 43);
        btnDoiMatKhau.FlatAppearance.MouseOverBackColor = Color.FromArgb(72, 100, 62);
        btnDoiMatKhau.FlatStyle = FlatStyle.Flat;
        btnDoiMatKhau.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        btnDoiMatKhau.ForeColor = Color.White;
        btnDoiMatKhau.Location = new Point(10, 15);
        btnDoiMatKhau.Margin = new Padding(0, 0, 0, 6);
        btnDoiMatKhau.Name = "btnDoiMatKhau";
        btnDoiMatKhau.Padding = new Padding(38, 0, 8, 0);
        btnDoiMatKhau.Size = new Size(208, 36);
        btnDoiMatKhau.TabIndex = 1;
        btnDoiMatKhau.Text = "Đổi mật khẩu";
        btnDoiMatKhau.TextAlign = ContentAlignment.MiddleLeft;
        btnDoiMatKhau.UseVisualStyleBackColor = false;
        btnDoiMatKhau.Click += DoiMatKhau_Click;
        // 
        // thoat
        // 
        thoat.BackColor = Color.FromArgb(62, 47, 45);
        thoat.Cursor = Cursors.Hand;
        thoat.Dock = DockStyle.Top;
        thoat.FlatAppearance.BorderSize = 0;
        thoat.FlatAppearance.MouseDownBackColor = Color.FromArgb(132, 38, 36);
        thoat.FlatAppearance.MouseOverBackColor = Color.FromArgb(156, 48, 46);
        thoat.FlatStyle = FlatStyle.Flat;
        thoat.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        thoat.ForeColor = Color.White;
        thoat.Location = new Point(10, 57);
        thoat.Margin = new Padding(0);
        thoat.Name = "thoat";
        thoat.Padding = new Padding(38, 0, 8, 0);
        thoat.Size = new Size(208, 36);
        thoat.TabIndex = 2;
        thoat.Text = "Đăng xuất";
        thoat.TextAlign = ContentAlignment.MiddleLeft;
        thoat.UseVisualStyleBackColor = false;
        thoat.Click += DangXuat_Click;
        // 
        // pnlNoiDung
        // 
        pnlNoiDung.Controls.Add(ucNhatKyHeThong);
        pnlNoiDung.Controls.Add(ucNguoiDung);
        pnlNoiDung.Controls.Add(ucTroLyAi);
        pnlNoiDung.Controls.Add(ucDashboard);
        pnlNoiDung.Controls.Add(ucThongKe);
        pnlNoiDung.Controls.Add(ucLichGiangDay);
        pnlNoiDung.Controls.Add(ucPhanCongGiangDay);
        pnlNoiDung.Controls.Add(ucPhieuPhanCong);
        pnlNoiDung.Controls.Add(ucLopHocPhan);
        pnlNoiDung.Controls.Add(ucLopChuyenNganh);
        pnlNoiDung.Controls.Add(ucPhongHoc);
        pnlNoiDung.Controls.Add(ucHocKy);
        pnlNoiDung.Controls.Add(ucGiaoVien);
        pnlNoiDung.Controls.Add(ucMonHoc);
        pnlNoiDung.Controls.Add(ucBoMon);
        pnlNoiDung.Controls.Add(ucKhoa);
        pnlNoiDung.Controls.Add(pnlContent);
        pnlNoiDung.Dock = DockStyle.Fill;
        pnlNoiDung.Location = new Point(228, 0);
        pnlNoiDung.Margin = new Padding(0);
        pnlNoiDung.Name = "pnlNoiDung";
        pnlNoiDung.Size = new Size(1212, 795);
        pnlNoiDung.TabIndex = 1;
        // 
        // ucNhatKyHeThong
        // 
        ucNhatKyHeThong.Dock = DockStyle.Fill;
        ucNhatKyHeThong.Font = new Font("Segoe UI", 10F);
        ucNhatKyHeThong.Location = new Point(0, 0);
        ucNhatKyHeThong.Name = "ucNhatKyHeThong";
        ucNhatKyHeThong.Size = new Size(1212, 795);
        ucNhatKyHeThong.TabIndex = 0;
        ucNhatKyHeThong.Visible = false;
        // 
        // ucNguoiDung
        // 
        ucNguoiDung.Dock = DockStyle.Fill;
        ucNguoiDung.Font = new Font("Segoe UI", 10.5F);
        ucNguoiDung.Location = new Point(0, 0);
        ucNguoiDung.Name = "ucNguoiDung";
        ucNguoiDung.Size = new Size(1212, 795);
        ucNguoiDung.TabIndex = 1;
        ucNguoiDung.Visible = false;
        // 
        // ucTroLyAi
        // 
        ucTroLyAi.BackColor = Color.FromArgb(243, 245, 239);
        ucTroLyAi.Dock = DockStyle.Fill;
        ucTroLyAi.Font = new Font("Segoe UI", 10F);
        ucTroLyAi.Location = new Point(0, 0);
        ucTroLyAi.Name = "ucTroLyAi";
        ucTroLyAi.Size = new Size(1212, 795);
        ucTroLyAi.TabIndex = 15;
        ucTroLyAi.Visible = false;
        // 
        // ucDashboard
        // 
        ucDashboard.Dock = DockStyle.Fill;
        ucDashboard.Font = new Font("Segoe UI", 10.5F);
        ucDashboard.Location = new Point(0, 0);
        ucDashboard.Margin = new Padding(4, 4, 4, 4);
        ucDashboard.Name = "ucDashboard";
        ucDashboard.Size = new Size(1212, 795);
        ucDashboard.TabIndex = 2;
        ucDashboard.Visible = false;
        // 
        // ucThongKe
        // 
        ucThongKe.Dock = DockStyle.Fill;
        ucThongKe.Font = new Font("Segoe UI", 10F);
        ucThongKe.Location = new Point(0, 0);
        ucThongKe.Name = "ucThongKe";
        ucThongKe.Size = new Size(1212, 795);
        ucThongKe.TabIndex = 3;
        ucThongKe.Visible = false;
        // 
        // ucLichGiangDay
        // 
        ucLichGiangDay.Dock = DockStyle.Fill;
        ucLichGiangDay.Font = new Font("Segoe UI", 11F);
        ucLichGiangDay.Location = new Point(0, 0);
        ucLichGiangDay.Name = "ucLichGiangDay";
        ucLichGiangDay.Size = new Size(1212, 795);
        ucLichGiangDay.TabIndex = 4;
        ucLichGiangDay.Visible = false;
        // 
        // ucPhanCongGiangDay
        // 
        ucPhanCongGiangDay.Dock = DockStyle.Fill;
        ucPhanCongGiangDay.Font = new Font("Segoe UI", 11F);
        ucPhanCongGiangDay.Location = new Point(0, 0);
        ucPhanCongGiangDay.Name = "ucPhanCongGiangDay";
        ucPhanCongGiangDay.Size = new Size(1212, 795);
        ucPhanCongGiangDay.TabIndex = 5;
        ucPhanCongGiangDay.Visible = false;
        // 
        // ucPhieuPhanCong
        // 
        ucPhieuPhanCong.BackColor = Color.FromArgb(243, 245, 239);
        ucPhieuPhanCong.Dock = DockStyle.Fill;
        ucPhieuPhanCong.Font = new Font("Segoe UI", 11F);
        ucPhieuPhanCong.Location = new Point(0, 0);
        ucPhieuPhanCong.Name = "ucPhieuPhanCong";
        ucPhieuPhanCong.Size = new Size(1212, 795);
        ucPhieuPhanCong.TabIndex = 6;
        ucPhieuPhanCong.Visible = false;
        // 
        // ucLopHocPhan
        // 
        ucLopHocPhan.Dock = DockStyle.Fill;
        ucLopHocPhan.Font = new Font("Segoe UI", 11F);
        ucLopHocPhan.Location = new Point(0, 0);
        ucLopHocPhan.Name = "ucLopHocPhan";
        ucLopHocPhan.Size = new Size(1212, 795);
        ucLopHocPhan.TabIndex = 6;
        ucLopHocPhan.Visible = false;
        // 
        // ucLopChuyenNganh
        // 
        ucLopChuyenNganh.Dock = DockStyle.Fill;
        ucLopChuyenNganh.Font = new Font("Segoe UI", 11F);
        ucLopChuyenNganh.Location = new Point(0, 0);
        ucLopChuyenNganh.Name = "ucLopChuyenNganh";
        ucLopChuyenNganh.Size = new Size(1212, 795);
        ucLopChuyenNganh.TabIndex = 7;
        ucLopChuyenNganh.Visible = false;
        // 
        // ucPhongHoc
        // 
        ucPhongHoc.Dock = DockStyle.Fill;
        ucPhongHoc.Font = new Font("Segoe UI", 11F);
        ucPhongHoc.Location = new Point(0, 0);
        ucPhongHoc.Name = "ucPhongHoc";
        ucPhongHoc.Size = new Size(1212, 795);
        ucPhongHoc.TabIndex = 8;
        ucPhongHoc.Visible = false;
        // 
        // ucHocKy
        // 
        ucHocKy.Dock = DockStyle.Fill;
        ucHocKy.Font = new Font("Segoe UI", 11F);
        ucHocKy.Location = new Point(0, 0);
        ucHocKy.Name = "ucHocKy";
        ucHocKy.Size = new Size(1212, 795);
        ucHocKy.TabIndex = 9;
        ucHocKy.Visible = false;
        // 
        // ucGiaoVien
        // 
        ucGiaoVien.Dock = DockStyle.Fill;
        ucGiaoVien.Font = new Font("Segoe UI", 11F);
        ucGiaoVien.Location = new Point(0, 0);
        ucGiaoVien.Name = "ucGiaoVien";
        ucGiaoVien.Size = new Size(1212, 795);
        ucGiaoVien.TabIndex = 10;
        ucGiaoVien.Visible = false;
        // 
        // ucMonHoc
        // 
        ucMonHoc.Dock = DockStyle.Fill;
        ucMonHoc.Font = new Font("Segoe UI", 11F);
        ucMonHoc.Location = new Point(0, 0);
        ucMonHoc.Name = "ucMonHoc";
        ucMonHoc.Size = new Size(1212, 795);
        ucMonHoc.TabIndex = 11;
        ucMonHoc.Visible = false;
        // 
        // ucBoMon
        // 
        ucBoMon.Dock = DockStyle.Fill;
        ucBoMon.Font = new Font("Segoe UI", 11F);
        ucBoMon.Location = new Point(0, 0);
        ucBoMon.Name = "ucBoMon";
        ucBoMon.Size = new Size(1212, 795);
        ucBoMon.TabIndex = 12;
        ucBoMon.Visible = false;
        // 
        // ucKhoa
        // 
        ucKhoa.Dock = DockStyle.Fill;
        ucKhoa.Font = new Font("Segoe UI", 11F);
        ucKhoa.Location = new Point(0, 0);
        ucKhoa.Name = "ucKhoa";
        ucKhoa.Size = new Size(1212, 795);
        ucKhoa.TabIndex = 13;
        ucKhoa.Visible = false;
        // 
        // pnlContent
        // 
        pnlContent.Dock = DockStyle.Fill;
        pnlContent.Font = new Font("Segoe UI", 11F);
        pnlContent.Location = new Point(0, 0);
        pnlContent.Margin = new Padding(0);
        pnlContent.Name = "pnlContent";
        pnlContent.Size = new Size(1212, 795);
        pnlContent.TabIndex = 14;
        // 
        // pnlChan
        // 
        pnlChan.BackColor = Color.White;
        pnlChan.ColumnCount = 2;
        pnlChan.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        pnlChan.ColumnStyles.Add(new ColumnStyle());
        pnlChan.Controls.Add(lblKetNoi, 0, 0);
        pnlChan.Controls.Add(lblPhienBan, 1, 0);
        pnlChan.Dock = DockStyle.Fill;
        pnlChan.Location = new Point(0, 872);
        pnlChan.Margin = new Padding(0);
        pnlChan.MinimumSize = new Size(0, 28);
        pnlChan.Name = "pnlChan";
        pnlChan.Padding = new Padding(16, 4, 16, 4);
        pnlChan.RowCount = 1;
        pnlChan.RowStyles.Add(new RowStyle());
        pnlChan.Size = new Size(1440, 28);
        pnlChan.TabIndex = 3;
        // 
        // lblKetNoi
        // 
        lblKetNoi.Anchor = AnchorStyles.Left;
        lblKetNoi.AutoSize = true;
        lblKetNoi.Font = new Font("Segoe UI", 9F);
        lblKetNoi.ForeColor = Color.FromArgb(53, 78, 50);
        lblKetNoi.Location = new Point(16, 4);
        lblKetNoi.Margin = new Padding(0);
        lblKetNoi.Name = "lblKetNoi";
        lblKetNoi.Padding = new Padding(0, 0, 6, 0);
        lblKetNoi.Size = new Size(156, 20);
        lblKetNoi.TabIndex = 0;
        lblKetNoi.Text = "SQL Server · Sẵn sàng";
        // 
        // lblPhienBan
        // 
        lblPhienBan.Anchor = AnchorStyles.Right;
        lblPhienBan.AutoSize = true;
        lblPhienBan.Font = new Font("Segoe UI", 9F);
        lblPhienBan.ForeColor = Color.FromArgb(132, 142, 128);
        lblPhienBan.Location = new Point(1350, 4);
        lblPhienBan.Margin = new Padding(0);
        lblPhienBan.Name = "lblPhienBan";
        lblPhienBan.Size = new Size(74, 20);
        lblPhienBan.TabIndex = 1;
        lblPhienBan.Text = "Phiên bản";
        // 
        // FrmMain
        // 
        AutoScaleDimensions = new SizeF(120F, 120F);
        AutoScaleMode = AutoScaleMode.Dpi;
        ClientSize = new Size(1440, 900);
        Controls.Add(khung);
        Font = new Font("Segoe UI", 10.5F);
        MinimumSize = new Size(920, 600);
        Name = "FrmMain";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "MTA · Quản lý phân công giảng dạy";
        WindowState = FormWindowState.Maximized;
        FormClosed += FrmMain_FormClosed;
        Shown += FrmMain_Shown;
        khung.ResumeLayout(false);
        dau.ResumeLayout(false);
        dau.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)picMta).EndInit();
        pnlNhanDien.ResumeLayout(false);
        pnlNhanDien.PerformLayout();
        pnlThan.ResumeLayout(false);
        pnlSidebar.ResumeLayout(false);
        pnlSidebar.PerformLayout();
        pnlMenu.ResumeLayout(false);
        pnlMenu.PerformLayout();
        pnlMenuBottom.ResumeLayout(false);
        pnlNoiDung.ResumeLayout(false);
        pnlChan.ResumeLayout(false);
        pnlChan.PerformLayout();
        ResumeLayout(false);
    }
}
