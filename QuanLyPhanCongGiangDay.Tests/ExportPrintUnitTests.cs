using System.Drawing.Printing;
using System.IO.Compression;
using System.Text;
using System.Xml.Linq;
using QuanLyPhanCongGiangDay.BLL;
using QuanLyPhanCongGiangDay.DTO;
using QuanLyPhanCongGiangDay.GUI;
using Xunit;

namespace QuanLyPhanCongGiangDay.Tests;

public sealed class ExportPrintUnitTests
{
    [Fact]
    public void XuatBaoCaoExcel_XuatBang_TaoTepXlsxHopLeVaGiuNguyenTiengVietVaSo()
    {
        string path = Path.Combine(Path.GetTempPath(), $"MTA_TMS_Test_{Guid.NewGuid():N}.xlsx");
        try
        {
            string[] cot = ["Mã GV", "Họ tên", "Ghi chú <đặc biệt>", "Tổng tiết"];
            var dong = new List<IReadOnlyList<object?>>
            {
                new object?[] { "GV001", "Nguyễn Văn Hùng", "KTPM & AI > \"A1\"\0", 120 },
                new object?[] { "GV002", "Trần Thị Lan", new DateTime(2027, 1, 11), 90.5m }
            };

            XuatBaoCaoExcel.XuatBang(path, "KhoiLuong/GV:1", "BÁO CÁO KHỐI LƯỢNG", "HK 2026-2027", cot, dong);

            Assert.True(File.Exists(path));
            using var zip = ZipFile.OpenRead(path);
            string[] expectedEntries =
            [
                "[Content_Types].xml", "_rels/.rels", "xl/workbook.xml",
                "xl/_rels/workbook.xml.rels", "xl/styles.xml", "xl/worksheets/sheet1.xml"
            ];
            foreach (string entryName in expectedEntries)
            {
                var entry = zip.GetEntry(entryName);
                Assert.NotNull(entry);
                using var s = entry!.Open();
                XDocument.Load(s);
            }

            using var wsStream = zip.GetEntry("xl/worksheets/sheet1.xml")!.Open();
            string xml = new StreamReader(wsStream).ReadToEnd();
            Assert.Contains("Nguyễn Văn Hùng", xml);
            Assert.Contains("t=\"n\"", xml);
            Assert.Contains(">120<", xml);
            Assert.Contains("11/01/2027", xml);

            using var wbStream = zip.GetEntry("xl/workbook.xml")!.Open();
            string wbXml = new StreamReader(wbStream).ReadToEnd();
            Assert.Contains("KhoiLuongGV1", wbXml);
        }
        finally
        {
            if (File.Exists(path)) File.Delete(path);
        }
    }

    [Fact]
    public void InBaoCaoHelper_TaoTaiLieuIn_ThietLapKhoGiayVaKetXuatKhongLoi()
    {
        string[] cot = ["Ngày học", "Mã LHP", "Môn học", "Tiết"];
        var dong = new List<IReadOnlyList<object?>>
        {
            new object?[] { new DateTime(2027, 1, 11), "LHP01", "Công nghệ phần mềm", 3 },
            new object?[] { new DateTime(2027, 1, 12), "LHP02", "Cơ sở dữ liệu phân tán", 4 }
        };

        using var doc = InBaoCaoHelper.TaoTaiLieuIn("THỜI KHÓA BIỂU", "Tuần 11/01/2027", cot, dong, ngang: true);
        Assert.True(doc.DefaultPageSettings.Landscape);
        Assert.Equal("THỜI KHÓA BIỂU", doc.DocumentName);
        doc.PrintController = new PreviewPrintController();
        try { doc.Print(); }
        catch (InvalidPrinterException) { }
    }

    private static DuLieuMauTkbHocVien TaoDuLieuMauGiaLap(string maHk = "HK2627_1", string tenHk = "Học kỳ 1")
    {
        var mon = new List<MonHocMauTkb>
        {
            new("HV261.001", "MH001", "Cơ sở dữ liệu", 3, 30, 30, 60, "A105, B101", "HTTT-K66", "Nguyễn Văn An, Trần Thị Bình(TG)"),
            new("HV261.018", "MH020", "Cơ sở Hệ thống thông tin 1", 3, 30, 15, 45, "A204", "HTTT-K64", "Lý Kim Quỳnh"),
            new("HV261.152", "MH002", "Phân tích thiết kế HTTT", 3, 30, 30, 60, "", "", "")
        };
        var buoi = new List<BuoiMauTkb>
        {
            new(1, new DateTime(2026, 9, 14), 1, 3, 2, "HV261.001", "MH001", "A105", "Lý thuyết", "Đã học"),
            new(2, new DateTime(2026, 9, 15), 4, 6, 3, "HV261.001", "MH001", "B101", "Thực hành", "Nghỉ"),
            new(3, new DateTime(2026, 9, 19), 7, 9, 7, "HV261.018", "MH020", "A204", "Hội trường", "Bình thường"),
            new(4, new DateTime(2026, 12, 21), 7, 9, 2, "HV261.018", "MH020", "A204", "Lý thuyết", "Thi"),
            new(5, new DateTime(2026, 12, 21), 10, 12, 2, "HV261.018", "MH020", "A204", "Lý thuyết", "Thi")
        };
        return new DuLieuMauTkbHocVien(
            maHk, tenHk, "2026-2027",
            new DateTime(2026, 9, 7), new DateTime(2027, 1, 17),
            [
                new TrangTkbLop("HTTT-K62", "Hệ thống thông tin - Khóa 62", "K62", 37, mon, buoi),
                new TrangTkbLop("HTTT-K65", "Hệ thống thông tin - Khóa 65", "K65", 40, mon.Take(2).ToList(), buoi.Take(2).ToList()),
                new TrangTkbLop("HTTT-K66", "Hệ thống thông tin - Khóa 66", "K66", 42, mon.Take(2).ToList(), buoi)
            ]);
    }

    [Theory]
    [InlineData("K60", "HK2627_1", false)]
    [InlineData("K62", "HK2627_1", false)]
    [InlineData("K66", "HK2627_1", false)]
    [InlineData("K61", "HK2627_1", true)]
    [InlineData("K65", "HK2627_1", true)]
    [InlineData("K60", "HK2627_2", true)]
    [InlineData("K65", "HK2627_2", false)]
    public void MauTkbBLL_QuyTacKipTheoKhoaVaHocKy_ChinhXac(string khoa, string maHk, bool dungKipLaSang)
    {
        Assert.Equal(dungKipLaSang, MauTkbBLL.DungKipLaBuoiSang(khoa, maHk));
    }

    [Fact]
    public void MauTkbBLL_TaoDanhSachTrangIn_TachHaiKipTheoTungKhoa_KhongGop12Tiet()
    {
        var dl = TaoDuLieuMauGiaLap();
        List<TrangInMauTkb> trangTach = MauTkbBLL.TaoDanhSachTrangIn(dl, CaMauTkb.TachHaiKip);

        // K62 (chẵn HK1): Đúng kíp chiều (1 trang) + Trái kíp sáng (1 trang)
        // K65 (lẻ HK1): Đúng kíp sáng (1 trang), không có buổi chiều -> 0 trang trái kíp
        // K66 (chẵn HK1): Đúng kíp chiều (1 trang) + Trái kíp sáng (1 trang)
        Assert.Equal(5, trangTach.Count);
        Assert.Equal(new[] { "HTTT-K62", "HTTT-K62", "HTTT-K65", "HTTT-K66", "HTTT-K66" }, trangTach.Select(t => t.Lop.MaLCN).ToArray());
        Assert.True(trangTach[0].LaDungKip && !trangTach[0].LaBuoiSang);
        Assert.False(trangTach[1].LaDungKip);
        Assert.True(trangTach[1].LaBuoiSang);
        Assert.Equal(new[] { "MH001" }, trangTach[0].MonTraiKip.ToArray());
        Assert.Single(trangTach[1].MonHocTrenTrang);
        Assert.True(trangTach[2].LaDungKip && trangTach[2].LaBuoiSang);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(1)]
    [InlineData(2)]
    [InlineData(3)]
    [InlineData(4)]
    public void XuatMauTkbHocVien_TaoTaiLieuIn_KetXuatNhieuTrangA4DocKhongLoi(int caValue)
    {
        var dl = TaoDuLieuMauGiaLap();
        using var doc = XuatMauTkbHocVien.TaoTaiLieuIn(dl, (CaMauTkb)caValue, "admin");
        Assert.False(doc.DefaultPageSettings.Landscape);
        Assert.Equal("TKB_HocVien_HK2627_1", doc.DocumentName);
        doc.PrintController = new PreviewPrintController();
        try { doc.Print(); }
        catch (InvalidPrinterException) { }
    }

    [Fact]
    public async Task MauTkbBLL_KiemTraThamSoVaQuyen()
    {
        var phienSai = new Phien("ND999", "guest", "Khách");
        await Assert.ThrowsAsync<UnauthorizedAccessException>(() => MauTkbBLL.LayDuLieuAsync(phienSai, "HK2627_1"));

        var phienAdmin = new Phien("ND001", "admin", "Admin");
        await Assert.ThrowsAsync<ArgumentException>(() => MauTkbBLL.LayDuLieuAsync(phienAdmin, ""));
        await Assert.ThrowsAsync<ArgumentException>(() => MauTkbBLL.LayDuLieuAsync(phienAdmin, "HK_QUA_DAI_123"));
        await Assert.ThrowsAsync<ArgumentException>(() => MauTkbBLL.LayDuLieuAsync(phienAdmin, "HK2627_1", locLcn: new string('A', 16)));
        await Assert.ThrowsAsync<ArgumentException>(() => MauTkbBLL.LayDuLieuAsync(phienAdmin, "HK2627_1", locKhoaHoc: new string('K', 11)));
    }

    [Fact]
    public void XuatMauTkbHocVien_XuatPdf_TaoTepPdfHopLeKhiCoMayInPdf()
    {
        if (!XuatMauTkbHocVien.CoMayInPdf()) return;
        string path = Path.Combine(Path.GetTempPath(), $"MTA_TKB_Test_{Guid.NewGuid():N}.pdf");
        try
        {
            var dl = TaoDuLieuMauGiaLap();
            XuatMauTkbHocVien.XuatPdf(path, dl, CaMauTkb.TachHaiKip, "admin");
            Assert.True(File.Exists(path));
            byte[] bytes = File.ReadAllBytes(path);
            Assert.True(bytes.Length > 512);
            Assert.Equal("%PDF-", Encoding.ASCII.GetString(bytes, 0, 5));
        }
        finally
        {
            if (File.Exists(path)) File.Delete(path);
        }
    }
}
