using System.Collections;
using System.Drawing.Printing;
using QuanLyPhanCongGiangDay.BLL;
using QuanLyPhanCongGiangDay.DTO;

namespace QuanLyPhanCongGiangDay.GUI;

internal static class XuatMauTkbHocVien
{
    private const string MayInPdf = "Microsoft Print to PDF";

    public static int DemTrangIn(DuLieuMauTkbHocVien dl, CaMauTkb ca) => MauTkbBLL.TaoDanhSachTrangIn(dl, ca).Count;

    public static PrintDocument TaoTaiLieuIn(DuLieuMauTkbHocVien dl, CaMauTkb ca, string nguoiLap, string? tenMayIn = null)
    {
        if (dl.DanhSachLop.Count == 0)
            throw new InvalidOperationException("Không có lớp chuyên ngành nào có dữ liệu trong học kỳ để kết xuất.");

        List<TrangInMauTkb> trangDs = MauTkbBLL.TaoDanhSachTrangIn(dl, ca);
        if (trangDs.Count == 0)
            throw new InvalidOperationException(ca == CaMauTkb.TraiKip
                ? "Không có buổi học trái kíp nào khớp bộ lọc để kết xuất."
                : "Không có trang thời khóa biểu nào khớp chế độ đã chọn.");

        var doc = new PrintDocument { DocumentName = $"TKB_HocVien_{dl.MaHK}" };
        if (!string.IsNullOrWhiteSpace(tenMayIn))
            doc.PrinterSettings.PrinterName = tenMayIn;
        doc.DefaultPageSettings.Landscape = false;
        doc.DefaultPageSettings.Margins = new Margins(26, 26, 20, 20);
        if (doc.PrinterSettings.IsValid)
        {
            foreach (PaperSize ps in doc.PrinterSettings.PaperSizes)
            {
                if (ps.Kind == PaperKind.A4)
                {
                    doc.DefaultPageSettings.PaperSize = ps;
                    break;
                }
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

        using var doc = TaoTaiLieuIn(dl, ca, nguoiLap, MayInPdf);
        doc.PrinterSettings.PrintToFile = true;
        doc.PrinterSettings.PrintFileName = duongDanPdf;
        doc.PrintController = new StandardPrintController();
        doc.Print();

        for (int i = 0; i < 25; i++)
        {
            if (File.Exists(duongDanPdf) && new FileInfo(duongDanPdf).Length > 0)
                return;
            Thread.Sleep(100);
        }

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
        var ds = new List<LuaChonTkb>(nguon.Count + 1) { new("", macDinh) };
        ds.AddRange(nguon);
        ComboBoxTimKiemHelper.GanNguonNhanh(cbo, ds, chonIndex: 0, hoanNapWin32: true);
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
        var laThiO = new bool[12, 7];

        foreach (var buoi in ds)
        {
            int cot = (buoi.NgayHoc.Date - dau.Date).Days + 1;
            if (cot is < 1 or > 7) continue;
            bool laThi = buoi.TrangThai == "Thi";

            int tuTiet = Math.Max(1, (int)buoi.TietBatDau);
            int denTiet = Math.Min(12, (int)buoi.TietKetThuc);
            for (int tiet = tuTiet; tiet <= denTiet; tiet++)
            {
                int r = tiet - 1;
                int c = cot - 1;
                var khoa = (r, cot);
                if (!oTuan.TryGetValue(khoa, out var muc)) oTuan[khoa] = muc = [];
                muc.Add(buoi);

                if (laThi) laThiO[r, c] = true;
            }
        }

        string[] thu = ["Thứ hai", "Thứ ba", "Thứ tư", "Thứ năm", "Thứ sáu", "Thứ bảy", "Chủ nhật"];
        var cheDoCaoCu = dgvTuan.AutoSizeRowsMode;
        dgvTuan.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.None;
        dgvTuan.ShowCellToolTips = true;
        try
        {
            dgvTuan.Rows.Clear();
            for (int i = 0; i < thu.Length; i++)
                dgvTuan.Columns[i + 1].HeaderText = $"{thu[i]}\n{dau.AddDays(i):dd/MM}";

            var dong = new object[8];
            for (int r = 0; r < 12; r++)
            {
                dong[0] = $"Tiết {r + 1}";
                for (int c = 0; c < 7; c++)
                    dong[c + 1] = TaoNhanO(oTuan.GetValueOrDefault((r, c + 1)));

                int rowIdx = dgvTuan.Rows.Add(dong);
                var row = dgvTuan.Rows[rowIdx];
                row.Cells[0].Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
                row.Cells[0].Style.ForeColor = Color.FromArgb(35, 61, 36);
                for (int c = 0; c < 7; c++)
                {
                    if (!oTuan.TryGetValue((r, c + 1), out var muc)) continue;

                    var cell = row.Cells[c + 1];
                    cell.ToolTipText = TaoChuThichO(muc);
                    cell.Style.BackColor = laThiO[r, c]
                        ? Color.FromArgb(255, 236, 217)
                        : Color.FromArgb(244, 248, 241);
                }
            }
            dgvTuan.ClearSelection();
        }
        finally
        {
            dgvTuan.AutoSizeRowsMode = cheDoCaoCu;
        }
    }

    private static string RutGonMaLhpHienThi(string maLhp)
    {
        if (string.IsNullOrWhiteSpace(maLhp)) return "";
        int idx = maLhp.IndexOf('_');
        if (idx > 0)
        {
            string hauTo = maLhp[(idx + 1)..];
            // Ẩn hậu tố học kỳ/khóa (VD: _271, _2728, _HK1, _K60) trên lưới tuần cho gọn, giữ nguyên hậu tố nhóm (_N02)
            if (!hauTo.StartsWith("N", StringComparison.OrdinalIgnoreCase))
                return maLhp[..idx];
        }
        return maLhp;
    }

    private static string TaoNhanO(List<BuoiThoiKhoaBieu>? muc)
    {
        if (muc == null || muc.Count == 0) return "";
        if (muc.Count == 1)
        {
            var b = muc[0];
            string nhan = b.TrangThai == "Thi" ? "[THI] " : b.TrangThai == "Nghỉ" ? "[NGHỈ] " : "";
            string tenMon = RutGon(b.TenMH, 22);
            string maGoiNho = RutGonMaLhpHienThi(b.MaLHP);
            string dong2 = string.Equals(b.TrangThai, "Bình thường", StringComparison.OrdinalIgnoreCase)
                ? $"{b.MaPhong} · {maGoiNho}"
                : $"{b.MaPhong} · {b.TrangThai}";
            return $"{nhan}{tenMon}\n{dong2}";
        }

        const int toiDa = 3;
        var sb = new System.Text.StringBuilder();
        int hien = Math.Min(toiDa, muc.Count);
        for (int i = 0; i < hien; i++)
        {
            var b = muc[i];
            if (i > 0) sb.Append('\n');
            string nhan = b.TrangThai == "Thi" ? "[THI] " : "";
            sb.Append($"{nhan}{RutGon(b.TenMH, 18)} ({b.MaPhong})");
        }
        if (muc.Count > toiDa)
            sb.Append($"\n+{muc.Count - toiDa} lớp khác…");
        return sb.ToString();
    }

    private static string TaoChuThichO(List<BuoiThoiKhoaBieu> muc)
    {
        const int toiDa = 8;
        var sb = new System.Text.StringBuilder();
        int hien = Math.Min(toiDa, muc.Count);
        for (int i = 0; i < hien; i++)
        {
            var b = muc[i];
            if (i > 0) sb.AppendLine();
            string gv = string.IsNullOrEmpty(b.GiaoVien) ? "Chưa phân công" : b.GiaoVien;
            sb.Append($"{b.MaLHP} · {b.TenMH} · Phòng {b.MaPhong} · GV: {gv} ({b.TrangThai})");
        }
        if (muc.Count > toiDa)
            sb.Append($"\n… và {muc.Count - toiDa} buổi khác.");
        return sb.ToString();
    }

    private static string RutGon(string text, int maxLen) =>
        string.IsNullOrEmpty(text) || text.Length <= maxLen
            ? text
            : text[..(maxLen - 1)] + "…";
}
