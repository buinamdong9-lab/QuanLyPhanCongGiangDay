#pragma warning disable CS8600
namespace QuanLyPhanCongGiangDay.GUI;

partial class FrmMain
{
    private TableLayoutPanel khung = null!;
    private TableLayoutPanel dau = null!;
    private PictureBox picMta = null!;
    private TableLayoutPanel pnlNhanDien = null!;
    private Label lblBo = null!;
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
    private RadioButton btnLapLich = null!;
    private RadioButton btnDashboard = null!;
    private RadioButton btnThongKe = null!;
    private RadioButton btnNguoiDung = null!;
    private RadioButton btnNhatKy = null!;
    private Button btnDoiMatKhau = null!;
    private Button thoat = null!;
    private UcNhatKyHeThong ucNhatKyHeThong = null!;
    private UcNguoiDung ucNguoiDung = null!;
    private UcDashboard ucDashboard = null!;
    private UcThongKe ucThongKe = null!;
    private UcLichGiangDay ucLichGiangDay = null!;
    private UcPhanCongGiangDay ucPhanCongGiangDay = null!;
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
        lblBo = new Label();
        lblHocVien = new Label();
        lblUngDung = new Label();
        lblTaiKhoan = new Label();
        pnlKeVang = new Panel();
        pnlThan = new TableLayoutPanel();
        pnlSidebar = new TableLayoutPanel();
        pnlMenu = new TableLayoutPanel();
        pnlMenuBottom = new TableLayoutPanel();
        pnlVachMenu = new Panel();
        lblTraCuu = new Label();
        lblDanhMuc = new Label();
        lblDaoTao = new Label();
        lblHeThong = new Label();
        btnLich = new RadioButton();
        btnDanhSach = new RadioButton();
        btnKhoa = new RadioButton();
        btnBoMon = new RadioButton();
        btnMonHoc = new RadioButton();
        btnGiaoVien = new RadioButton();
        btnHocKy = new RadioButton();
        btnPhongHoc = new RadioButton();
        btnLopChuyenNganh = new RadioButton();
        btnLopHocPhan = new RadioButton();
        btnPhanCong = new RadioButton();
        btnLapLich = new RadioButton();
        btnDashboard = new RadioButton();
        btnThongKe = new RadioButton();
        btnNguoiDung = new RadioButton();
        btnNhatKy = new RadioButton();
        btnDoiMatKhau = new Button();
        thoat = new Button();
        pnlNoiDung = new Panel();
        ucNhatKyHeThong = new UcNhatKyHeThong();
        ucNguoiDung = new UcNguoiDung();
        ucDashboard = new UcDashboard();
        ucThongKe = new UcThongKe();
        ucLichGiangDay = new UcLichGiangDay();
        ucPhanCongGiangDay = new UcPhanCongGiangDay();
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
        khung.Margin = new Padding(0);
        khung.Name = "khung";
        khung.RowCount = 4;
        khung.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        khung.RowStyles.Add(new RowStyle(SizeType.Absolute, 3F));
        khung.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        khung.RowStyles.Add(new RowStyle(SizeType.Absolute, 28F));
        // 
        // dau
        // 
        dau.BackColor = Color.FromArgb(35, 61, 36);
        dau.ColumnCount = 3;
        dau.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 68F));
        dau.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        dau.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        dau.Controls.Add(picMta, 0, 0);
        dau.Controls.Add(pnlNhanDien, 1, 0);
        dau.Controls.Add(lblTaiKhoan, 2, 0);
        dau.Dock = DockStyle.Fill;
        dau.Margin = new Padding(0);
        dau.MinimumSize = new Size(0, 72);
        dau.Name = "dau";
        dau.Padding = new Padding(16, 8, 20, 8);
        dau.RowCount = 1;
        dau.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        // 
        // pnlKeVang
        // 
        pnlKeVang.BackColor = Color.FromArgb(197, 163, 83);
        pnlKeVang.Dock = DockStyle.Fill;
        pnlKeVang.Margin = new Padding(0);
        pnlKeVang.Name = "pnlKeVang";
        // 
        // picMta
        // 
        picMta.AccessibleName = "Logo Học viện Kỹ thuật Quân sự";
        picMta.Anchor = AnchorStyles.Left;
        picMta.Image = (Image)resources.GetObject("picMta.Image");
        picMta.Margin = new Padding(0);
        picMta.Name = "picMta";
        picMta.Size = new Size(54, 54);
        picMta.SizeMode = PictureBoxSizeMode.Zoom;
        picMta.TabStop = false;
        // 
        // pnlNhanDien
        // 
        pnlNhanDien.AutoSize = true;
        pnlNhanDien.ColumnCount = 1;
        pnlNhanDien.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        pnlNhanDien.Controls.Add(lblBo, 0, 0);
        pnlNhanDien.Controls.Add(lblHocVien, 0, 1);
        pnlNhanDien.Controls.Add(lblUngDung, 0, 2);
        pnlNhanDien.Dock = DockStyle.Fill;
        pnlNhanDien.Margin = new Padding(0);
        pnlNhanDien.Name = "pnlNhanDien";
        pnlNhanDien.RowCount = 3;
        pnlNhanDien.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        pnlNhanDien.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        pnlNhanDien.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        // 
        // lblBo
        // 
        lblBo.Anchor = AnchorStyles.Left;
        lblBo.AutoSize = true;
        lblBo.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
        lblBo.ForeColor = Color.FromArgb(197, 163, 83);
        lblBo.Margin = new Padding(0);
        lblBo.Name = "lblBo";
        lblBo.Text = "BỘ QUỐC PHÒNG";
        // 
        // lblHocVien
        // 
        lblHocVien.Anchor = AnchorStyles.Left;
        lblHocVien.AutoSize = true;
        lblHocVien.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
        lblHocVien.ForeColor = Color.White;
        lblHocVien.Margin = new Padding(0);
        lblHocVien.Name = "lblHocVien";
        lblHocVien.Text = "HỌC VIỆN KỸ THUẬT QUÂN SỰ";
        // 
        // lblUngDung
        // 
        lblUngDung.Anchor = AnchorStyles.Left;
        lblUngDung.AutoSize = true;
        lblUngDung.Font = new Font("Segoe UI", 9.5F);
        lblUngDung.ForeColor = Color.FromArgb(228, 234, 224);
        lblUngDung.Margin = new Padding(0);
        lblUngDung.Name = "lblUngDung";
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
        lblTaiKhoan.Margin = new Padding(12, 0, 0, 0);
        lblTaiKhoan.MaximumSize = new Size(320, 48);
        lblTaiKhoan.Name = "lblTaiKhoan";
        lblTaiKhoan.Padding = new Padding(12, 6, 12, 6);
        lblTaiKhoan.Text = "Tài khoản";
        lblTaiKhoan.TextAlign = ContentAlignment.MiddleCenter;
        // 
        // pnlThan
        // 
        pnlThan.ColumnCount = 2;
        pnlThan.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 228F));
        pnlThan.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        pnlThan.Controls.Add(pnlSidebar, 0, 0);
        pnlThan.Controls.Add(pnlNoiDung, 1, 0);
        pnlThan.Dock = DockStyle.Fill;
        pnlThan.Margin = new Padding(0);
        pnlThan.Name = "pnlThan";
        pnlThan.RowCount = 1;
        pnlThan.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        // 
        // pnlSidebar
        // 
        pnlSidebar.BackColor = Color.FromArgb(53, 78, 50);
        pnlSidebar.ColumnCount = 1;
        pnlSidebar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        pnlSidebar.Controls.Add(pnlMenu, 0, 0);
        pnlSidebar.Controls.Add(pnlMenuBottom, 0, 1);
        pnlSidebar.Dock = DockStyle.Fill;
        pnlSidebar.Margin = new Padding(0);
        pnlSidebar.Name = "pnlSidebar";
        pnlSidebar.RowCount = 2;
        pnlSidebar.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        pnlSidebar.RowStyles.Add(new RowStyle(SizeType.AutoSize));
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
        pnlMenu.Controls.Add(lblDanhMuc, 0, 3);
        pnlMenu.Controls.Add(btnKhoa, 0, 4);
        pnlMenu.Controls.Add(btnBoMon, 0, 5);
        pnlMenu.Controls.Add(btnMonHoc, 0, 6);
        pnlMenu.Controls.Add(btnGiaoVien, 0, 7);
        pnlMenu.Controls.Add(btnHocKy, 0, 8);
        pnlMenu.Controls.Add(btnPhongHoc, 0, 9);
        pnlMenu.Controls.Add(btnLopChuyenNganh, 0, 10);
        pnlMenu.Controls.Add(lblDaoTao, 0, 11);
        pnlMenu.Controls.Add(btnLopHocPhan, 0, 12);
        pnlMenu.Controls.Add(btnPhanCong, 0, 13);
        pnlMenu.Controls.Add(btnLapLich, 0, 14);
        pnlMenu.Controls.Add(btnDashboard, 0, 15);
        pnlMenu.Controls.Add(btnThongKe, 0, 16);
        pnlMenu.Controls.Add(lblHeThong, 0, 17);
        pnlMenu.Controls.Add(btnNguoiDung, 0, 18);
        pnlMenu.Controls.Add(btnNhatKy, 0, 19);
        pnlMenu.Dock = DockStyle.Fill;
        pnlMenu.Margin = new Padding(0);
        pnlMenu.Name = "pnlMenu";
        pnlMenu.Padding = new Padding(10, 6, 10, 4);
        pnlMenu.RowCount = 20;
        pnlMenu.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        pnlMenu.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        pnlMenu.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        pnlMenu.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        pnlMenu.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        pnlMenu.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        pnlMenu.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        pnlMenu.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        pnlMenu.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        pnlMenu.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        pnlMenu.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        pnlMenu.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        pnlMenu.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        pnlMenu.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        pnlMenu.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        pnlMenu.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        pnlMenu.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        pnlMenu.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        pnlMenu.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        pnlMenu.RowStyles.Add(new RowStyle(SizeType.AutoSize));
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
        pnlMenuBottom.Margin = new Padding(0);
        pnlMenuBottom.Name = "pnlMenuBottom";
        pnlMenuBottom.Padding = new Padding(10, 6, 10, 10);
        pnlMenuBottom.RowCount = 3;
        pnlMenuBottom.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        pnlMenuBottom.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        pnlMenuBottom.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        // 
        // pnlVachMenu
        // 
        pnlVachMenu.BackColor = Color.FromArgb(89, 107, 59);
        pnlVachMenu.Dock = DockStyle.Top;
        pnlVachMenu.Height = 1;
        pnlVachMenu.Margin = new Padding(2, 0, 2, 8);
        pnlVachMenu.Name = "pnlVachMenu";
        // 
        // lblTraCuu
        // 
        lblTraCuu.Anchor = AnchorStyles.Left;
        lblTraCuu.AutoSize = true;
        lblTraCuu.Font = new Font("Segoe UI", 8F, FontStyle.Bold);
        lblTraCuu.ForeColor = Color.FromArgb(197, 163, 83);
        lblTraCuu.Margin = new Padding(10, 2, 0, 1);
        lblTraCuu.Name = "lblTraCuu";
        lblTraCuu.Text = "TRA CỨU";
        // 
        // lblDanhMuc
        // 
        lblDanhMuc.Anchor = AnchorStyles.Left;
        lblDanhMuc.AutoSize = true;
        lblDanhMuc.Font = new Font("Segoe UI", 8F, FontStyle.Bold);
        lblDanhMuc.ForeColor = Color.FromArgb(197, 163, 83);
        lblDanhMuc.Margin = new Padding(10, 5, 0, 1);
        lblDanhMuc.Name = "lblDanhMuc";
        lblDanhMuc.Text = "DANH MỤC";
        // 
        // lblDaoTao
        // 
        lblDaoTao.Anchor = AnchorStyles.Left;
        lblDaoTao.AutoSize = true;
        lblDaoTao.Font = new Font("Segoe UI", 8F, FontStyle.Bold);
        lblDaoTao.ForeColor = Color.FromArgb(197, 163, 83);
        lblDaoTao.Margin = new Padding(10, 5, 0, 1);
        lblDaoTao.Name = "lblDaoTao";
        lblDaoTao.Text = "ĐÀO TẠO & BÁO CÁO";
        // 
        // lblHeThong
        // 
        lblHeThong.Anchor = AnchorStyles.Left;
        lblHeThong.AutoSize = true;
        lblHeThong.Font = new Font("Segoe UI", 8F, FontStyle.Bold);
        lblHeThong.ForeColor = Color.FromArgb(197, 163, 83);
        lblHeThong.Margin = new Padding(10, 5, 0, 1);
        lblHeThong.Name = "lblHeThong";
        lblHeThong.Text = "HỆ THỐNG";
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
        btnLich.Height = 28;
        btnLich.Margin = new Padding(0, 1, 0, 0);
        btnLich.Name = "btnLich";
        btnLich.Padding = new Padding(12, 0, 6, 0);
        btnLich.Text = "Thời khóa biểu";
        btnLich.TextAlign = ContentAlignment.MiddleLeft;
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
        btnDanhSach.Height = 28;
        btnDanhSach.Margin = new Padding(0, 1, 0, 0);
        btnDanhSach.Name = "btnDanhSach";
        btnDanhSach.Padding = new Padding(12, 0, 6, 0);
        btnDanhSach.Text = "Danh sách buổi học";
        btnDanhSach.TextAlign = ContentAlignment.MiddleLeft;
        btnDanhSach.UseVisualStyleBackColor = false;
        btnDanhSach.Click += DanhSach_Click;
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
        btnKhoa.Height = 28;
        btnKhoa.Margin = new Padding(0, 1, 0, 0);
        btnKhoa.Name = "btnKhoa";
        btnKhoa.Padding = new Padding(12, 0, 6, 0);
        btnKhoa.Text = "Khoa";
        btnKhoa.TextAlign = ContentAlignment.MiddleLeft;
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
        btnBoMon.Height = 28;
        btnBoMon.Margin = new Padding(0, 1, 0, 0);
        btnBoMon.Name = "btnBoMon";
        btnBoMon.Padding = new Padding(12, 0, 6, 0);
        btnBoMon.Text = "Bộ môn";
        btnBoMon.TextAlign = ContentAlignment.MiddleLeft;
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
        btnMonHoc.Height = 28;
        btnMonHoc.Margin = new Padding(0, 1, 0, 0);
        btnMonHoc.Name = "btnMonHoc";
        btnMonHoc.Padding = new Padding(12, 0, 6, 0);
        btnMonHoc.Text = "Môn học";
        btnMonHoc.TextAlign = ContentAlignment.MiddleLeft;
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
        btnGiaoVien.Height = 28;
        btnGiaoVien.Margin = new Padding(0, 1, 0, 0);
        btnGiaoVien.Name = "btnGiaoVien";
        btnGiaoVien.Padding = new Padding(12, 0, 6, 0);
        btnGiaoVien.Text = "Giáo viên";
        btnGiaoVien.TextAlign = ContentAlignment.MiddleLeft;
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
        btnHocKy.Height = 28;
        btnHocKy.Margin = new Padding(0, 1, 0, 0);
        btnHocKy.Name = "btnHocKy";
        btnHocKy.Padding = new Padding(12, 0, 6, 0);
        btnHocKy.Text = "Học kỳ";
        btnHocKy.TextAlign = ContentAlignment.MiddleLeft;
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
        btnPhongHoc.Height = 28;
        btnPhongHoc.Margin = new Padding(0, 1, 0, 0);
        btnPhongHoc.Name = "btnPhongHoc";
        btnPhongHoc.Padding = new Padding(12, 0, 6, 0);
        btnPhongHoc.Text = "Phòng học";
        btnPhongHoc.TextAlign = ContentAlignment.MiddleLeft;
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
        btnLopChuyenNganh.Height = 28;
        btnLopChuyenNganh.Margin = new Padding(0, 1, 0, 0);
        btnLopChuyenNganh.Name = "btnLopChuyenNganh";
        btnLopChuyenNganh.Padding = new Padding(12, 0, 6, 0);
        btnLopChuyenNganh.Text = "Lớp chuyên ngành";
        btnLopChuyenNganh.TextAlign = ContentAlignment.MiddleLeft;
        btnLopChuyenNganh.UseVisualStyleBackColor = false;
        btnLopChuyenNganh.Click += LopChuyenNganh_Click;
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
        btnLopHocPhan.Height = 28;
        btnLopHocPhan.Margin = new Padding(0, 1, 0, 0);
        btnLopHocPhan.Name = "btnLopHocPhan";
        btnLopHocPhan.Padding = new Padding(12, 0, 6, 0);
        btnLopHocPhan.Text = "Lớp học phần";
        btnLopHocPhan.TextAlign = ContentAlignment.MiddleLeft;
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
        btnPhanCong.Height = 28;
        btnPhanCong.Margin = new Padding(0, 1, 0, 0);
        btnPhanCong.Name = "btnPhanCong";
        btnPhanCong.Padding = new Padding(12, 0, 6, 0);
        btnPhanCong.Text = "Phân công giảng dạy";
        btnPhanCong.TextAlign = ContentAlignment.MiddleLeft;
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
        btnLapLich.Height = 28;
        btnLapLich.Margin = new Padding(0, 1, 0, 0);
        btnLapLich.Name = "btnLapLich";
        btnLapLich.Padding = new Padding(12, 0, 6, 0);
        btnLapLich.Text = "Lập lịch giảng dạy";
        btnLapLich.TextAlign = ContentAlignment.MiddleLeft;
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
        btnDashboard.Height = 28;
        btnDashboard.Margin = new Padding(0, 1, 0, 0);
        btnDashboard.Name = "btnDashboard";
        btnDashboard.Padding = new Padding(12, 0, 6, 0);
        btnDashboard.Text = "Tổng quan đào tạo";
        btnDashboard.TextAlign = ContentAlignment.MiddleLeft;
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
        btnThongKe.Height = 28;
        btnThongKe.Margin = new Padding(0, 1, 0, 0);
        btnThongKe.Name = "btnThongKe";
        btnThongKe.Padding = new Padding(12, 0, 6, 0);
        btnThongKe.Text = "Thống kê, báo cáo";
        btnThongKe.TextAlign = ContentAlignment.MiddleLeft;
        btnThongKe.UseVisualStyleBackColor = false;
        btnThongKe.Click += ThongKe_Click;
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
        btnNguoiDung.Height = 28;
        btnNguoiDung.Margin = new Padding(0, 1, 0, 0);
        btnNguoiDung.Name = "btnNguoiDung";
        btnNguoiDung.Padding = new Padding(12, 0, 6, 0);
        btnNguoiDung.Text = "Quản lý tài khoản";
        btnNguoiDung.TextAlign = ContentAlignment.MiddleLeft;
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
        btnNhatKy.Height = 28;
        btnNhatKy.Margin = new Padding(0, 1, 0, 0);
        btnNhatKy.Name = "btnNhatKy";
        btnNhatKy.Padding = new Padding(12, 0, 6, 0);
        btnNhatKy.Text = "Nhật ký · Nhập liệu";
        btnNhatKy.TextAlign = ContentAlignment.MiddleLeft;
        btnNhatKy.UseVisualStyleBackColor = false;
        btnNhatKy.Click += NhatKy_Click;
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
        btnDoiMatKhau.Height = 36;
        btnDoiMatKhau.Margin = new Padding(0, 0, 0, 6);
        btnDoiMatKhau.Name = "btnDoiMatKhau";
        btnDoiMatKhau.Padding = new Padding(38, 0, 8, 0);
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
        thoat.Height = 36;
        thoat.Margin = new Padding(0);
        thoat.Name = "thoat";
        thoat.Padding = new Padding(38, 0, 8, 0);
        thoat.Text = "Đăng xuất";
        thoat.TextAlign = ContentAlignment.MiddleLeft;
        thoat.UseVisualStyleBackColor = false;
        thoat.Click += DangXuat_Click;
        // 
        // pnlNoiDung
        // 
        pnlNoiDung.Controls.Add(ucNhatKyHeThong);
        pnlNoiDung.Controls.Add(ucNguoiDung);
        pnlNoiDung.Controls.Add(ucDashboard);
        pnlNoiDung.Controls.Add(ucThongKe);
        pnlNoiDung.Controls.Add(ucLichGiangDay);
        pnlNoiDung.Controls.Add(ucPhanCongGiangDay);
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
        pnlNoiDung.Margin = new Padding(0);
        pnlNoiDung.Name = "pnlNoiDung";
        // 
        // pnlContent & UserControls
        // 
        pnlContent.Dock = DockStyle.Fill;
        pnlContent.Margin = new Padding(0);
        pnlContent.Name = "pnlContent";
        ucNhatKyHeThong.Dock = DockStyle.Fill;
        ucNhatKyHeThong.Name = "ucNhatKyHeThong";
        ucNhatKyHeThong.Visible = false;
        ucNguoiDung.Dock = DockStyle.Fill;
        ucNguoiDung.Name = "ucNguoiDung";
        ucNguoiDung.Visible = false;
        ucDashboard.Dock = DockStyle.Fill;
        ucDashboard.Name = "ucDashboard";
        ucDashboard.Visible = false;
        ucThongKe.Dock = DockStyle.Fill;
        ucThongKe.Name = "ucThongKe";
        ucThongKe.Visible = false;
        ucLichGiangDay.Dock = DockStyle.Fill;
        ucLichGiangDay.Name = "ucLichGiangDay";
        ucLichGiangDay.Visible = false;
        ucPhanCongGiangDay.Dock = DockStyle.Fill;
        ucPhanCongGiangDay.Name = "ucPhanCongGiangDay";
        ucPhanCongGiangDay.Visible = false;
        ucLopHocPhan.Dock = DockStyle.Fill;
        ucLopHocPhan.Name = "ucLopHocPhan";
        ucLopHocPhan.Visible = false;
        ucLopChuyenNganh.Dock = DockStyle.Fill;
        ucLopChuyenNganh.Name = "ucLopChuyenNganh";
        ucLopChuyenNganh.Visible = false;
        ucPhongHoc.Dock = DockStyle.Fill;
        ucPhongHoc.Name = "ucPhongHoc";
        ucPhongHoc.Visible = false;
        ucHocKy.Dock = DockStyle.Fill;
        ucHocKy.Name = "ucHocKy";
        ucHocKy.Visible = false;
        ucGiaoVien.Dock = DockStyle.Fill;
        ucGiaoVien.Name = "ucGiaoVien";
        ucGiaoVien.Visible = false;
        ucMonHoc.Dock = DockStyle.Fill;
        ucMonHoc.Name = "ucMonHoc";
        ucMonHoc.Visible = false;
        ucBoMon.Dock = DockStyle.Fill;
        ucBoMon.Name = "ucBoMon";
        ucBoMon.Visible = false;
        ucKhoa.Dock = DockStyle.Fill;
        ucKhoa.Name = "ucKhoa";
        ucKhoa.Visible = false;
        // 
        // pnlChan
        // 
        pnlChan.BackColor = Color.White;
        pnlChan.ColumnCount = 2;
        pnlChan.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        pnlChan.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        pnlChan.Controls.Add(lblKetNoi, 0, 0);
        pnlChan.Controls.Add(lblPhienBan, 1, 0);
        pnlChan.Dock = DockStyle.Fill;
        pnlChan.Margin = new Padding(0);
        pnlChan.MinimumSize = new Size(0, 28);
        pnlChan.Name = "pnlChan";
        pnlChan.Padding = new Padding(16, 4, 16, 4);
        pnlChan.RowCount = 1;
        pnlChan.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        // 
        // lblKetNoi
        // 
        lblKetNoi.Anchor = AnchorStyles.Left;
        lblKetNoi.AutoSize = true;
        lblKetNoi.Font = new Font("Segoe UI", 9F);
        lblKetNoi.ForeColor = Color.FromArgb(53, 78, 50);
        lblKetNoi.Margin = new Padding(0);
        lblKetNoi.Name = "lblKetNoi";
        lblKetNoi.Padding = new Padding(0, 0, 6, 0);
        lblKetNoi.Text = "SQL Server · Sẵn sàng";
        // 
        // lblPhienBan
        // 
        lblPhienBan.Anchor = AnchorStyles.Right;
        lblPhienBan.AutoSize = true;
        lblPhienBan.Font = new Font("Segoe UI", 9F);
        lblPhienBan.ForeColor = Color.FromArgb(132, 142, 128);
        lblPhienBan.Margin = new Padding(0);
        lblPhienBan.Name = "lblPhienBan";
        lblPhienBan.Text = "Phiên bản";
        // 
        // FrmMain
        // 
        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        ClientSize = new Size(1440, 900);
        Controls.Add(khung);
        Font = new Font("Segoe UI", 10.5F);
        MinimumSize = new Size(920, 600);
        Name = "FrmMain";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "MTA · Quản lý phân công giảng dạy";
        WindowState = FormWindowState.Maximized;
        Shown += FrmMain_Shown;
        FormClosed += FrmMain_FormClosed;
        pnlChan.ResumeLayout(false);
        pnlChan.PerformLayout();
        pnlNoiDung.ResumeLayout(false);
        pnlMenuBottom.ResumeLayout(false);
        pnlMenuBottom.PerformLayout();
        pnlMenu.ResumeLayout(false);
        pnlMenu.PerformLayout();
        pnlSidebar.ResumeLayout(false);
        pnlThan.ResumeLayout(false);
        pnlNhanDien.ResumeLayout(false);
        pnlNhanDien.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)picMta).EndInit();
        dau.ResumeLayout(false);
        dau.PerformLayout();
        khung.ResumeLayout(false);
        khung.PerformLayout();
        ResumeLayout(false);
    }
}
