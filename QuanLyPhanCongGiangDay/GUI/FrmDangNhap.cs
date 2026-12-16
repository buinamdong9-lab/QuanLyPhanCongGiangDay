using QuanLyPhanCongGiangDay.BLL;
using QuanLyPhanCongGiangDay.DTO;

namespace QuanLyPhanCongGiangDay.GUI;

public partial class FrmDangNhap : Form
{
    private bool _ban;
    internal Phien? Phien { get; private set; }

    public FrmDangNhap()
    {
        InitializeComponent();
        AntdMilitaryDesignSystem.NangCapManHinh(this);
        txtTen.TextChanged += XoaThongBao;
        txtMatKhau.TextChanged += XoaThongBao;
    }

    private void XoaThongBao(object? sender, EventArgs e)
    {
        if (!_ban && !string.IsNullOrEmpty(lblTrangThai.Text))
            lblTrangThai.Text = "";
    }

    private void HienMatKhau_CheckedChanged(object? sender, EventArgs e)
    {
        txtMatKhau.UseSystemPasswordChar = !hienMatKhau.Checked;
    }

    private void DatTrangThaiDangNhap(bool dangTai)
    {
        _ban = dangTai;
        txtTen.Enabled = txtMatKhau.Enabled = hienMatKhau.Enabled = btnDangNhap.Enabled = btnThoat.Enabled = !dangTai;
        Cursor = dangTai ? Cursors.WaitCursor : Cursors.Default;
    }

    private async void DangNhap_Click(object? sender, EventArgs e)
    {
        if (_ban) return;
        string ten = txtTen.Text.Trim();
        if (ten.Length == 0)
        {
            lblTrangThai.ForeColor = MilitaryTheme.Danger;
            lblTrangThai.Text = "Vui lòng nhập tên đăng nhập.";
            txtTen.Focus();
            return;
        }
        if (txtMatKhau.Text.Length == 0)
        {
            lblTrangThai.ForeColor = MilitaryTheme.Danger;
            lblTrangThai.Text = "Vui lòng nhập mật khẩu.";
            txtMatKhau.Focus();
            return;
        }

        DatTrangThaiDangNhap(true);
        lblTrangThai.ForeColor = MilitaryTheme.Secondary;
        lblTrangThai.Text = "Đang xác thực tài khoản...";
        try
        {
            var phien = await NguoiDungBLL.DangNhapAsync(ten, txtMatKhau.Text);
            if (IsDisposed) return;
            txtMatKhau.Clear();
            if (phien == null)
            {
                lblTrangThai.ForeColor = MilitaryTheme.Danger;
                lblTrangThai.Text = "Tên đăng nhập hoặc mật khẩu không đúng, hoặc tài khoản đang bị khóa.";
                txtMatKhau.Focus();
                return;
            }
            Phien = phien;
            DialogResult = DialogResult.OK;
        }
        catch (DinhDangMatKhauException)
        {
            if (!IsDisposed)
            {
                txtMatKhau.Clear();
                lblTrangThai.ForeColor = MilitaryTheme.Danger;
                lblTrangThai.Text = "Tài khoản dùng định dạng mật khẩu cũ chưa được hỗ trợ. Hãy liên hệ Admin đặt lại mật khẩu.";
                txtMatKhau.Focus();
            }
        }
        catch (InvalidOperationException ex)
        {
            if (!IsDisposed)
            {
                lblTrangThai.ForeColor = MilitaryTheme.Danger;
                lblTrangThai.Text = ex.Message;
            }
        }
        catch (Exception)
        {
            if (!IsDisposed)
            {
                lblTrangThai.ForeColor = MilitaryTheme.Danger;
                lblTrangThai.Text = "Không thể kết nối SQL Server để xác thực. Hãy kiểm tra dịch vụ SQL và cấu hình kết nối.";
            }
        }
        finally
        {
            if (!IsDisposed) DatTrangThaiDangNhap(false);
        }
    }
    private void Thoat_Click(object? sender, EventArgs e)
    {
        DialogResult = DialogResult.Cancel;
        Close();
    }

    private void DangNhap_Shown(object? sender, EventArgs e) => txtTen.Focus();
}
