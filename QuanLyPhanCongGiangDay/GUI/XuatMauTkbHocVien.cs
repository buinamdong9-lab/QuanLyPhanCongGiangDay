using System.Collections;
using System.Drawing.Printing;
using QuanLyPhanCongGiangDay.BLL;
using QuanLyPhanCongGiangDay.DTO;

namespace QuanLyPhanCongGiangDay.GUI;

internal static class XuatMauTkbHocVien
{
    private const string MayInPdf = "Microsoft Print to PDF";

    public static int DemTrangIn(DuLieuMauTkbHocVien dl, CaMauTkb ca) => MauTkbBLL.TaoDanhSachTrangIn(dl, ca).Count;

    public static PrintDocument TaoTaiLieuIn(DuLieuMauTkbHocVien dl, CaMauTkb ca, string nguoiLap)
    {
        if (dl.DanhSachLop.Count == 0)
            throw new InvalidOperationException("Không có lớp chuyên ngành nào có dữ liệu trong học kỳ để kết xuất.");

        List<TrangInMauTkb> trangDs = MauTkbBLL.TaoDanhSachTrangIn(dl, ca);
        if (trangDs.Count == 0)
            throw new InvalidOperationException(ca == CaMauTkb.TraiKip
                ? "Không có buổi học trái kíp nào khớp bộ lọc để kết xuất."
                : "Không có trang thời khóa biểu nào khớp chế độ đã chọn.");

        var doc = new PrintDocument { DocumentName = $"TKB_HocVien_{dl.MaHK}" };
        doc.DefaultPageSettings.Landscape = false;
        doc.DefaultPageSettings.Margins = new Margins(26, 26, 20, 20);
        foreach (PaperSize ps in doc.PrinterSettings.PaperSizes)
        {
            if (ps.Kind == PaperKind.A4)
            {
                doc.DefaultPageSettings.PaperSize = ps;
                break;
            }
        }

        int chiSoTrang = 0;
        doc.BeginPrint += (_, _) => chiSoTrang = 0;
        doc.PrintPage += (_, e) =>
        {
            if (e.Graphics == null || chiSoTrang >= trangDs.Count)
            {
                e.HasMorePages = false;
                return;
            }

            MauTkbHocVienRenderer.VeTrang(
                e.Graphics, e.MarginBounds, dl, trangDs[chiSoTrang],
                chiSoTrang + 1, trangDs.Count, nguoiLap);
            chiSoTrang++;
            e.HasMorePages = chiSoTrang < trangDs.Count;
        };
        return doc;
    }

    public static void XemTruocVaIn(IWin32Window? owner, DuLieuMauTkbHocVien dl, CaMauTkb ca, string nguoiLap)
    {
        using var doc = TaoTaiLieuIn(dl, ca, nguoiLap);
        using var dlg = new PrintPreviewDialog
        {
            Document = doc,
            Width = 1120,
            Height = 820,
            StartPosition = FormStartPosition.CenterParent
        };
        dlg.ShowDialog(owner);
    }

    public static bool CoMayInPdf()
    {
        foreach (string p in PrinterSettings.InstalledPrinters)
            if (string.Equals(p, MayInPdf, StringComparison.OrdinalIgnoreCase)) return true;
        return false;
    }

    public static void XuatPdf(string duongDanPdf, DuLieuMauTkbHocVien dl, CaMauTkb ca, string nguoiLap)
    {
        if (!CoMayInPdf())
            throw new InvalidOperationException("Máy chưa cài máy in \"Microsoft Print to PDF\". Hãy dùng \"Xem mẫu HV\" rồi chọn máy in PDF.");

        string? thuMuc = Path.GetDirectoryName(duongDanPdf);
        if (!string.IsNullOrEmpty(thuMuc)) Directory.CreateDirectory(thuMuc);
        if (File.Exists(duongDanPdf)) File.Delete(duongDanPdf);

        using var doc = TaoTaiLieuIn(dl, ca, nguoiLap);
        doc.PrinterSettings.PrinterName = MayInPdf;
        doc.PrinterSettings.PrintToFile = true;
        doc.PrinterSettings.PrintFileName = duongDanPdf;
        doc.PrintController = new StandardPrintController();
        doc.Print();

        if (!File.Exists(duongDanPdf) || new FileInfo(duongDanPdf).Length == 0)
            throw new IOException("Không tạo được tệp PDF thời khóa biểu.");
    }

    public static string? ChonVaXuatPdf(IWin32Window owner, DuLieuMauTkbHocVien dl, CaMauTkb ca, string nguoiLap, string? locKhoaHoc = null)
    {
        string phamVi = dl.DanhSachLop.Count == 1
            ? dl.DanhSachLop[0].MaLCN
            : !string.IsNullOrWhiteSpace(locKhoaHoc) ? locKhoaHoc : "TatCaKhoa";
        string hauToKip = ca switch
        {
            CaMauTkb.DungKip => "DungKip",
            CaMauTkb.TraiKip => "TraiKip",
            CaMauTkb.BuoiSang => "BuoiSang",
            CaMauTkb.BuoiChieu => "BuoiChieu",
            _ => "DungVaTraiKip"
        };
        using var dlg = new SaveFileDialog
        {
            Filter = "PDF Document (*.pdf)|*.pdf",
            FileName = $"TKB_HocVien_{dl.MaHK}_{phamVi}_{hauToKip}.pdf",
            Title = "Xuất thời khóa biểu mẫu Học viện ra PDF"
        };
        if (dlg.ShowDialog(owner) != DialogResult.OK) return null;
        XuatPdf(dlg.FileName, dl, ca, nguoiLap);
        return dlg.FileName;
    }

    public static string TimMaHocKy(string? maDangChon, object? nguon, DateTime ngayChon)
    {
        if (!string.IsNullOrWhiteSpace(maDangChon)) return maDangChon;
        if (nguon is IEnumerable ds)
        {
            LuaChonHocKyLich? dauTien = null;
            foreach (object? item in ds)
            {
                if (item is not LuaChonHocKyLich hk || string.IsNullOrWhiteSpace(hk.MaHK)) continue;
                dauTien ??= hk;
                if (ngayChon.Date >= hk.NgayBatDau.Date && ngayChon.Date <= hk.NgayKetThuc.Date) return hk.MaHK;
            }
            if (dauTien != null) return dauTien.MaHK;
        }
        throw new InvalidOperationException("Chưa có học kỳ hợp lệ để xuất mẫu Học viện.");
    }

    public static void NapCheDoKip(ComboBox cbo)
    {
        cbo.DataSource = new[]
        {
            "Tách 2 kíp (Đúng & Trái)",
            "Chỉ Đúng kíp (6 tiết)",
            "Chỉ Trái kíp (6 tiết)",
            "Chỉ Buổi sáng (1–6)",
            "Chỉ Buổi chiều (7–12)"
        };
        cbo.SelectedIndex = 0;
    }

    public static CaMauTkb DocCaMau(ComboBox cbo) => cbo.SelectedIndex switch
    {
        1 => CaMauTkb.DungKip,
        2 => CaMauTkb.TraiKip,
        3 => CaMauTkb.BuoiSang,
        4 => CaMauTkb.BuoiChieu,
        _ => CaMauTkb.TachHaiKip
    };

    public static List<BuoiThoiKhoaBieu> LocBuoiTuanTheoKip(
        List<BuoiThoiKhoaBieu> ds, CaMauTkb ca, string? khoaHoc, string? maHk)
    {
        if (ca == CaMauTkb.TachHaiKip) return ds;
        if (ca == CaMauTkb.BuoiSang) return ds.Where(b => b.TietBatDau <= 6).ToList();
        if (ca == CaMauTkb.BuoiChieu) return ds.Where(b => b.TietKetThuc >= 7).ToList();
        bool chonDung = ca == CaMauTkb.DungKip;
        return ds.Where(b =>
        {
            string k = !string.IsNullOrWhiteSpace(khoaHoc) ? khoaHoc : TachKhoaDauTien(b.LopChuyenNganh);
            if (string.IsNullOrEmpty(k)) return true;
            bool dungSang = MauTkbBLL.DungKipLaBuoiSang(k, maHk);
            bool buoiDung = dungSang ? b.TietBatDau <= 6 : b.TietKetThuc >= 7;
            return chonDung ? buoiDung : !buoiDung;
        }).ToList();
    }

    private static string TachKhoaDauTien(string lopChuyenNganh)
    {
        if (string.IsNullOrWhiteSpace(lopChuyenNganh)) return "";
        int comma = lopChuyenNganh.IndexOf(',');
        return (comma >= 0 ? lopChuyenNganh[..comma] : lopChuyenNganh).Trim();
    }

    public static void GanLoc(ComboBox cbo, string macDinh, List<LuaChonTkb> nguon)
    {
        var ds = new List<LuaChonTkb> { new("", macDinh) };
        ds.AddRange(nguon);
        cbo.DataSource = ds;
        cbo.SelectedIndex = 0;
    }

    public static void NapLcnTheoKhoa(ComboBox cboLcn, List<LuaChonTkb> tatCaLcn, string? khoaHoc)
    {
        var nguon = string.IsNullOrWhiteSpace(khoaHoc)
            ? tatCaLcn
            : tatCaLcn.Where(l => string.Equals(l.KhoaHoc, khoaHoc, StringComparison.OrdinalIgnoreCase)).ToList();
        GanLoc(cboLcn, "Tất cả lớp CN", nguon);
    }

    public static string ThongBaoChiTiet(List<BuoiThoiKhoaBieu> hienThi, string? khoaHoc, string? maHk)
    {
        string moTa = string.IsNullOrWhiteSpace(khoaHoc) ? "" : MauTkbBLL.MoTaQuyTacKip(khoaHoc, maHk) + " · ";
        return hienThi.Count == 0
            ? $"{moTa}Tuần này chưa có buổi học khớp bộ lọc."
            : $"{moTa}Chọn một buổi học trên lưới hoặc danh sách để xem chi tiết.";
    }

    public static void HienLuoiTuan(
        DataGridView dgvTuan, Dictionary<(int, int), List<BuoiThoiKhoaBieu>> oTuan, DateTime dau, List<BuoiThoiKhoaBieu> ds)
    {
        string[] thu = ["Thứ hai", "Thứ ba", "Thứ tư", "Thứ năm", "Thứ sáu", "Thứ bảy", "Chủ nhật"];
        for (int i = 0; i < thu.Length; i++)
            dgvTuan.Columns[i + 1].HeaderText = $"{thu[i]}\n{dau.AddDays(i):dd/MM}";
        for (int tiet = 1; tiet <= 12; tiet++)
            dgvTuan.Rows.Add(tiet.ToString());
        foreach (var buoi in ds)
        {
            int cot = (buoi.NgayHoc.Date - dau.Date).Days + 1;
            if (cot is < 1 or > 7) continue;
            string gv = string.IsNullOrEmpty(buoi.GiaoVien) ? "Chưa phân công" : buoi.GiaoVien;
            string nhanThi = buoi.TrangThai == "Thi" ? "[THI] " : "";
            string noiDung = $"{nhanThi}{buoi.TenMH} · {buoi.MaPhong}\n{buoi.MaLHP} · {buoi.TrangThai}\n{gv}";
            for (int tiet = buoi.TietBatDau; tiet <= buoi.TietKetThuc; tiet++)
            {
                var khoa = (tiet - 1, cot);
                if (!oTuan.TryGetValue(khoa, out var muc)) oTuan[khoa] = muc = [];
                muc.Add(buoi);
                var o = dgvTuan.Rows[tiet - 1].Cells[cot];
                o.Value = o.Value == null ? noiDung : $"{o.Value}\n\n{noiDung}";
                if (buoi.TrangThai == "Thi") o.Style.BackColor = Color.FromArgb(255, 236, 217);
            }
        }
        dgvTuan.ClearSelection();
    }
}
