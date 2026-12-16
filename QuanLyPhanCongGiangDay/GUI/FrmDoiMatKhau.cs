using QuanLyPhanCongGiangDay.BLL;
using QuanLyPhanCongGiangDay.DTO;

namespace QuanLyPhanCongGiangDay.GUI;

public partial class FrmDoiMatKhau : Form
{
    private readonly Phien _phien;
    private bool _ban;

    public FrmDoiMatKhau()
    {
        InitializeComponent();
        ApDungGiaoDien();
        _phien = new Phien("", "", "");
    }

    internal FrmDoiMatKhau(Phien phien)
    {
        InitializeComponent();
        ApDungGiaoDien();
        _phien = phien;
        lblTaiKhoan.Text = $"Tài khoản: {phien.TenDangNhap} ({phien.VaiTro})";
        chkHien.CheckedChanged += (_, _) =>
        {
            bool an = !chkHien.Checked;
            txtMatKhauCu.UseSystemPasswordChar = an;
            txtMatKhauMoi.UseSystemPasswordChar = an;
            txtXacNhan.UseSystemPasswordChar = an;
        };
        btnLuu.Click += Luu_Click;
    }

    private async void Luu_Click(object? sender, EventArgs e)
    {
        if (_ban) return;
        _ban = true;
        btnLuu.Enabled = btnHuy.Enabled = false;
        lblBao.ForeColor = MilitaryTheme.Secondary;
        lblBao.Text = "Đang xác minh và cập nhật mật khẩu...";
        try
        {
            await NguoiDungBLL.DoiMatKhauAsync(_phien, txtMatKhauCu.Text, txtMatKhauMoi.Text, txtXacNhan.Text);
            if (IsDisposed) return;
            txtMatKhauCu.Clear();
            txtMatKhauMoi.Clear();
            txtXacNhan.Clear();
            lblBao.ForeColor = MilitaryTheme.Primary;
            lblBao.Text = "Đổi mật khẩu thành công.";
            DialogResult = DialogResult.OK;
        }
        catch (DinhDangMatKhauException)
        {
            if (!IsDisposed)
            {
                lblBao.ForeColor = MilitaryTheme.Danger;
                lblBao.Text = "Tài khoản đang dùng định dạng mật khẩu cũ; hãy liên hệ Admin đặt lại mật khẩu.";
            }
        }
        catch (Exception ex) when (ex is ArgumentException or InvalidOperationException or UnauthorizedAccessException)
        {
            if (!IsDisposed)
            {
                lblBao.ForeColor = MilitaryTheme.Danger;
                lblBao.Text = ex.Message;
            }
        }
        catch (Exception)
        {
            if (!IsDisposed)
            {
                lblBao.ForeColor = MilitaryTheme.Danger;
                lblBao.Text = "Không thể cập nhật mật khẩu trên SQL Server. Hãy kiểm tra kết nối và thử lại.";
            }
        }
        finally
        {
            _ban = false;
            if (!IsDisposed) btnLuu.Enabled = btnHuy.Enabled = true;
        }
    }

    private void ApDungGiaoDien()
    {
        AntdMilitaryDesignSystem.NangCapManHinh(this);
        MilitaryTheme.GanTrangThaiNut(btnHuy, Color.White, MilitaryTheme.Primary);
        MilitaryTheme.GanTrangThaiNut(btnLuu, MilitaryTheme.Secondary, Color.White);
    }
}
