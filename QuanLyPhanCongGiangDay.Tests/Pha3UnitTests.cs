using System.Text;
using QuanLyPhanCongGiangDay.BLL;
using QuanLyPhanCongGiangDay.DTO;
using QuanLyPhanCongGiangDay.GUI;
using Xunit;

namespace QuanLyPhanCongGiangDay.Tests;

public sealed class Pha3UnitTests
{
    private static readonly Phien Admin = new("ND001", "admin", "Admin");
    private static readonly Phien TruongKhoa = new("ND003", "tk", "Trưởng khoa");
    private static readonly Phien ChuNhiemBoMon = new("CBM001", "cnbm", "Chủ nhiệm bộ môn");

    [Fact]
    public void DocBangImport_DocCsvCoDauNgoacKepVaDauPhayTrongChuoi()
    {
        string path = Path.Combine(Path.GetTempPath(), $"MTA_Csv_{Guid.NewGuid():N}.csv");
        try
        {
            File.WriteAllText(path, "MaKhoa,TenKhoa,DienThoai,Email\nKH01,\"Khoa CNTT, Học viện\",0243111222,cntt@mta.edu.vn\n", Encoding.UTF8);
            var (header, rows) = DocBangImport.DocTep(path);
            Assert.Equal(["MaKhoa", "TenKhoa", "DienThoai", "Email"], header);
            Assert.Single(rows);
            Assert.Equal("Khoa CNTT, Học viện", rows[0][1]);
        }
        finally { if (File.Exists(path)) File.Delete(path); }
    }

    [Fact]
    public void DocBangImport_DocLaiDuocTepXlsxTuXuatBaoCaoExcel()
    {
        string path = Path.Combine(Path.GetTempPath(), $"MTA_Xlsx_{Guid.NewGuid():N}.xlsx");
        try
        {
            string[] cot = ["MaKhoa", "TenKhoa", "DienThoai", "Email"];
            var dong = new List<IReadOnlyList<object?>>
            {
                new object?[] { "KH91", "Khoa Cơ khí", "0243999888", "cokhi@mta.edu.vn" },
                new object?[] { "KH92", "Khoa Hàng không", null, "hangkhong@mta.edu.vn" }
            };
            XuatBaoCaoExcel.XuatBang(path, "Khoa", "MẪU NHẬP KHOA", "Ghi chú", cot, dong);
            var (header, rows) = DocBangImport.DocTep(path);
            Assert.Equal(cot, header);
            Assert.Equal(2, rows.Count);
            Assert.Equal("KH91", rows[0][0]);
            Assert.Equal("Khoa Cơ khí", rows[0][1]);
            Assert.Equal("KH92", rows[1][0]);
            Assert.Equal("hangkhong@mta.edu.vn", rows[1][3]);
        }
        finally { if (File.Exists(path)) File.Delete(path); }
    }

    [Fact]
    public async Task NhatKyBLL_GoiYDaoTaoBLL_ImportDanhMucBLL_KiemTraQuyenVaDauVao()
    {
        await Assert.ThrowsAsync<UnauthorizedAccessException>(() => NhatKyBLL.LayTrangAsync(TruongKhoa, "", null, null, null, 1, 50));
        await Assert.ThrowsAsync<ArgumentException>(() => NhatKyBLL.LayTrangAsync(Admin, "", null, new DateTime(2027, 2, 1), new DateTime(2027, 1, 1), 1, 50));
        await Assert.ThrowsAsync<ArgumentException>(() => NhatKyBLL.LayTrangAsync(Admin, "", null, null, null, 1, 15));

        var giangVien = new Phien("ND004", "gv", "Giảng viên");
        await Assert.ThrowsAsync<UnauthorizedAccessException>(() => GoiYDaoTaoBLL.LayGoiYGiaoVien(giangVien, "LHP01"));
        await Assert.ThrowsAsync<UnauthorizedAccessException>(() => GoiYDaoTaoBLL.LayGoiYGiaoVien(TruongKhoa, ""));
        await Assert.ThrowsAsync<UnauthorizedAccessException>(() => GoiYDaoTaoBLL.LayGoiYGiaoVien(ChuNhiemBoMon, ""));
        await Assert.ThrowsAsync<UnauthorizedAccessException>(() => GoiYDaoTaoBLL.LayGoiYKhungLich(ChuNhiemBoMon, "LHP01", DateTime.Today, 3));
        await Assert.ThrowsAsync<ArgumentException>(() => GoiYDaoTaoBLL.LayGoiYKhungLich(TruongKhoa, "LHP01", DateTime.Today, 0));
        await Assert.ThrowsAsync<ArgumentException>(() => GoiYDaoTaoBLL.LayGoiYGiaoVien(Admin, ""));
        await Assert.ThrowsAsync<ArgumentException>(() => GoiYDaoTaoBLL.LayGoiYKhungLich(Admin, "LHP01", DateTime.Today, 0));
        await Assert.ThrowsAsync<ArgumentException>(() => GoiYDaoTaoBLL.LayGoiYKhungLich(Admin, "LHP01", DateTime.Today, 3, 0));

        await Assert.ThrowsAsync<UnauthorizedAccessException>(() => ImportDanhMucBLL.NhapTuTepAsync(TruongKhoa, "Khoa", "khongtontai.csv"));
        await Assert.ThrowsAsync<ArgumentException>(() => ImportDanhMucBLL.NhapTuTepAsync(Admin, "SaiLoai", "khongtontai.csv"));
        Assert.Equal(new[] { "MaKhoa", "TenKhoa", "DienThoai", "Email" }, ImportDanhMucBLL.LayCotMau("Khoa"));
    }

    [Fact]
    public void UxHelpers_BieuDoVaCanLeBang_HoatDongChinhXac()
    {
        var nhom = new List<KhoiLuongNhom> { new("BM1", "Bộ môn A", 2, 60, 15, 75), new("BM2", "Bộ môn B", 1, 45, 0, 45) };
        Assert.Equal("Bộ môn A", ThongKeBieuDoRenderer.TimMucTaiViTri(new Size(600, 200), nhom, new Point(100, 40))?.Ten);
        Assert.Equal("Bộ môn B", ThongKeBieuDoRenderer.TimMucTaiViTri(new Size(600, 200), nhom, new Point(100, 68))?.Ten);
        Assert.Null(ThongKeBieuDoRenderer.TimMucTaiViTri(new Size(600, 200), nhom, new Point(100, 10)));

        GuiTestPaths.RunOnStaThread(() =>
        {
            using var dgv = new DataGridView();
            dgv.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "HoTen", Name = "c1" });
            dgv.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "SoTietPhanCong", Name = "c2" });
            UxDesktopHelper.ApDungSapXepVaCanLeBang(dgv);
            Assert.Equal(DataGridViewContentAlignment.MiddleRight, dgv.Columns["c2"]!.DefaultCellStyle.Alignment);
            Assert.Equal(DataGridViewColumnSortMode.Programmatic, dgv.Columns["c1"]!.SortMode);
        });
    }
}