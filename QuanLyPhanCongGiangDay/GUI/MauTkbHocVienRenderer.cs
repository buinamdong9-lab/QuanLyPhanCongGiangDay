using System.Drawing.Drawing2D;
using QuanLyPhanCongGiangDay.DTO;

namespace QuanLyPhanCongGiangDay.GUI;

internal static class MauTkbHocVienRenderer
{
    public static void VeTrang(
        Graphics g, Rectangle v, DuLieuMauTkbHocVien dl, TrangInMauTkb trang, int soTrang, int tongTrang, string nguoiLap)
    {
        g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;
        using var fNho = new Font("Times New Roman", 7.2F);
        using var fNhoDam = new Font("Times New Roman", 7.2F, FontStyle.Bold);
        using var fTieuDe = new Font("Times New Roman", 12.5F, FontStyle.Bold);
        using var fMeta = new Font("Times New Roman", 8.8F);
        using var fMetaNghieng = new Font("Times New Roman", 8.2F, FontStyle.Italic);
        using var fO = new Font("Times New Roman", 5.8F);
        using var fODam = new Font("Times New Roman", 6.0F, FontStyle.Bold);
        using var pDen = new Pen(Color.Black, 0.7F);
        using var pDam = new Pen(Color.Black, 1.35F);
        using var pLuoi = new Pen(Color.FromArgb(85, 85, 85), 0.55F);

        float y = VeDauTrang(g, v, dl, trang, fMeta, fTieuDe, fNho, pDen);
        float yFooter = v.Bottom - 16F;
        g.DrawLine(pLuoi, v.Left, yFooter, v.Right, yFooter);
        using var sfRight = new StringFormat { Alignment = StringAlignment.Far, LineAlignment = StringAlignment.Near };
        g.DrawString("University Timetable System · MTA-TMS", fNho, Brushes.DimGray, v.Left, yFooter + 2F);
        g.DrawString($"Trang {soTrang}/{tongTrang}", fNho, Brushes.DimGray, new RectangleF(v.Left, yFooter + 2F, v.Width, 14F), sfRight);

        float hKyBox = 92F;
        float hNgayKy = 15F;
        float yKy = yFooter - 4F - hKyBox;
        float yNgayKy = yKy - hNgayKy;

        (float[] cotW, List<float> dongH, float hHdrBang) = DoBangMonHoc(g, v.Width, trang.MonHocTrenTrang, fNho, fNhoDam);
        float hBang = hHdrBang + dongH.Sum();
        float maxBang = Math.Max(60F, (yNgayKy - y) * 0.44F);
        float scaleBang = hBang > maxBang ? maxBang / hBang : 1F;
        float hBangThuc = hBang * scaleBang;
        float yBang = yNgayKy - 6F - hBangThuc;

        float gridH = Math.Max(180F, yBang - 6F - y);
        VeLuoiHocKy(g, new RectangleF(v.Left, y, v.Width, gridH), dl, trang, fNho, fNhoDam, fO, fODam, pDen, pDam, pLuoi);
        VeBangMonHoc(g, new RectangleF(v.Left, yBang, v.Width, hBangThuc), cotW, dongH, hHdrBang, scaleBang, trang.MonHocTrenTrang, fNho, fNhoDam, pDen, pLuoi);
        VeKhoiGhiChuVaKy(g, new RectangleF(v.Left, yNgayKy, v.Width, hNgayKy + hKyBox), dl, trang, nguoiLap, fNho, fNhoDam, fMetaNghieng, pDen);
    }

    private static float VeDauTrang(
        Graphics g, Rectangle v, DuLieuMauTkbHocVien dl, TrangInMauTkb trang, Font fMeta, Font fTieuDe, Font fNho, Pen pDen)
    {
        TrangTkbLop lop = trang.Lop;
        using var sfCenter = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
        using var sfRight = new StringFormat { Alignment = StringAlignment.Far, LineAlignment = StringAlignment.Near };
        using var sfRightCenter = new StringFormat { Alignment = StringAlignment.Far, LineAlignment = StringAlignment.Center };
        float y = v.Top;
        g.DrawString("BỘ QUỐC PHÒNG", fMeta, Brushes.Black, v.Left, y);
        g.DrawString("HỌC VIỆN KỸ THUẬT QUÂN SỰ", fMeta, Brushes.Black, new RectangleF(v.Left, y, v.Width, 16F), sfRight);
        y += 16F;
        g.DrawLine(pDen, v.Left, y, v.Right, y);
        y += 4F;
        g.DrawString("THỜI KHÓA BIỂU", fTieuDe, Brushes.Black, new RectangleF(v.Left, y, v.Width, 20F), sfCenter);
        string kyHieuKip = trang.LaDungKip ? "(ĐK)" : "(TK)";
        g.DrawString(kyHieuKip, fNho, Brushes.DimGray, new RectangleF(v.Left, y, v.Width, 20F), sfRightCenter);
        y += 22F;

        string nhanCa = trang.LaBuoiSang ? "Buổi sáng (Tiết 1–6)" : "Buổi chiều (Tiết 7–12)";
        g.DrawString($"Học kỳ: {dl.TenHK} - {nhanCa}", fMeta, Brushes.Black, v.Left, y);
        g.DrawString($"Lớp: {lop.MaLCN} - {lop.TenLCN}", fMeta, Brushes.Black, new RectangleF(v.Left, y, v.Width, 15F), sfRight);
        y += 14F;
        g.DrawString($"Năm học: {dl.NamHoc}", fMeta, Brushes.Black, v.Left, y);
        g.DrawString($"Khóa: {lop.KhoaHoc} · Sĩ số: {lop.SiSo}", fMeta, Brushes.Black, new RectangleF(v.Left, y, v.Width, 15F), sfRight);
        return y + 17F;
    }

    private static void VeLuoiHocKy(
        Graphics g, RectangleF khung, DuLieuMauTkbHocVien dl, TrangInMauTkb trang,
        Font fNho, Font fNhoDam, Font fO, Font fODam, Pen pDen, Pen pDam, Pen pLuoi)
    {
        List<DateTime> tuan = TinhDanhSachTuan(dl.NgayBatDau, dl.NgayKetThuc);
        List<int> thuDs = [2, 3, 4, 5, 6];
        if (trang.BuoiTrenTrang.Any(b => b.Thu == 7)) thuDs.Add(7);
        if (trang.BuoiTrenTrang.Any(b => b.Thu == 8)) thuDs.Add(8);
        int tietMin = trang.LaBuoiSang ? 1 : 7, tietMax = tietMin + 5;
        const int soTietNgay = 6;

        float wLeft = 34F, wThu = 17F, wTiet = wLeft - wThu, hHdr = 39F, hSub = hHdr / 3F;
        float wTuan = (khung.Width - wLeft) / tuan.Count;
        float hTiet = Math.Max(6F, (khung.Height - hHdr) / (thuDs.Count * soTietNgay));
        float gridBottom = khung.Top + hHdr + thuDs.Count * soTietNgay * hTiet;

        using var sfCenter = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center, Trimming = StringTrimming.EllipsisCharacter };
        using var brNenTieuDe = new SolidBrush(Color.FromArgb(245, 245, 245));
        g.FillRectangle(brNenTieuDe, khung.Left, khung.Top, khung.Width, hHdr);

        string[] nhanHdr = ["Th", "Tu", "Ng"];
        for (int r = 0; r < 3; r++)
        {
            var rLeft = new RectangleF(khung.Left, khung.Top + r * hSub, wLeft, hSub);
            g.DrawRectangle(pDen, rLeft.X, rLeft.Y, rLeft.Width, rLeft.Height);
            g.DrawString(nhanHdr[r], fNhoDam, Brushes.Black, rLeft, sfCenter);
        }

        int i = 0;
        while (i < tuan.Count)
        {
            int m = tuan[i].Month, j = i;
            while (j < tuan.Count && tuan[j].Month == m) j++;
            var rTh = new RectangleF(khung.Left + wLeft + i * wTuan, khung.Top, (j - i) * wTuan, hSub);
            g.DrawRectangle(pDen, rTh.X, rTh.Y, rTh.Width, rTh.Height);
            g.DrawString(m.ToString(), fNhoDam, Brushes.Black, rTh, sfCenter);
            i = j;
        }
        for (int w = 0; w < tuan.Count; w++)
        {
            float x = khung.Left + wLeft + w * wTuan;
            g.DrawRectangle(pDen, x, khung.Top + hSub, wTuan, hSub);
            g.DrawString((w + 1).ToString(), fNho, Brushes.Black, new RectangleF(x, khung.Top + hSub, wTuan, hSub), sfCenter);
            g.DrawRectangle(pDen, x, khung.Top + 2 * hSub, wTuan, hSub);
            g.DrawString(tuan[w].Day.ToString(), fNho, Brushes.Black, new RectangleF(x, khung.Top + 2 * hSub, wTuan, hSub), sfCenter);
        }

        for (int d = 0; d < thuDs.Count; d++)
        {
            float yNgay = khung.Top + hHdr + d * soTietNgay * hTiet;
            var rThu = new RectangleF(khung.Left, yNgay, wThu, soTietNgay * hTiet);
            g.DrawRectangle(pDen, rThu.X, rThu.Y, rThu.Width, rThu.Height);
            string nhanThu = thuDs[d] == 8 ? "C\nN" : $"T\nh\nứ\n{thuDs[d]}";
            g.DrawString(nhanThu, fNhoDam, Brushes.Black, rThu, sfCenter);

            for (int t = 0; t < soTietNgay; t++)
            {
                float yTiet = yNgay + t * hTiet;
                var rTiet = new RectangleF(khung.Left + wThu, yTiet, wTiet, hTiet);
                g.DrawRectangle(pLuoi, rTiet.X, rTiet.Y, rTiet.Width, rTiet.Height);
                g.DrawString((tietMin + t).ToString(), fO, Brushes.Black, rTiet, sfCenter);
                for (int w = 0; w < tuan.Count; w++)
                    g.DrawRectangle(pLuoi, khung.Left + wLeft + w * wTuan, yTiet, wTuan, hTiet);
            }
            g.DrawLine(pDam, khung.Left, yNgay, khung.Right, yNgay);
        }

        VeBuoiTrenLuoi(g, khung.Left + wLeft, khung.Top + hHdr, wTuan, hTiet, tuan, thuDs, tietMin, tietMax, trang.BuoiTrenTrang, fO, fODam, pDen);
        g.DrawRectangle(pDam, khung.Left, khung.Top, khung.Width, gridBottom - khung.Top);
    }

    private static void VeBuoiTrenLuoi(
        Graphics g, float xStart, float yStart, float wTuan, float hTiet, List<DateTime> tuan, List<int> thuDs,
        int tietMin, int tietMax, List<BuoiMauTkb> buoiHoc, Font fO, Font fODam, Pen pDen)
    {
        int soTietNgay = tietMax - tietMin + 1;
        DateTime ngayDau = tuan[0];
        using var sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center, Trimming = StringTrimming.EllipsisCharacter };
        using var brNghi = new HatchBrush(HatchStyle.LightUpwardDiagonal, Color.DimGray, Color.FromArgb(245, 245, 245));
        using var brThi = new SolidBrush(Color.FromArgb(248, 192, 148));

        var nhomTheoO = buoiHoc
            .Select(b => new { Buoi = b, Tuan = (b.NgayHoc.Date - ngayDau).Days / 7, ThuIdx = thuDs.IndexOf(b.Thu), BD = Math.Max(tietMin, (int)b.TietBatDau), KT = Math.Min(tietMax, (int)b.TietKetThuc) })
            .Where(x => x.Tuan >= 0 && x.Tuan < tuan.Count && x.ThuIdx >= 0 && x.BD <= x.KT)
            .GroupBy(x => (x.Tuan, x.ThuIdx, x.BD, x.KT));

        foreach (var nhom in nhomTheoO)
        {
            float x = xStart + nhom.Key.Tuan * wTuan, y = yStart + (nhom.Key.ThuIdx * soTietNgay + (nhom.Key.BD - tietMin)) * hTiet;
            float h = (nhom.Key.KT - nhom.Key.BD + 1) * hTiet;
            var rect = new RectangleF(x + 0.5F, y + 0.5F, Math.Max(4F, wTuan - 1F), Math.Max(6F, h - 1F));
            bool tatCaNghi = nhom.All(k => k.Buoi.TrangThai == "Nghỉ"), laThi = nhom.Any(k => k.Buoi.TrangThai == "Thi");
            g.FillRectangle(tatCaNghi ? (Brush)brNghi : laThi ? brThi : Brushes.White, rect);
            g.DrawRectangle(pDen, rect.X, rect.Y, rect.Width, rect.Height);

            var first = nhom.First().Buoi;
            string loai = tatCaNghi ? "NGHỈ" : laThi ? "**" : VietTatLoaiPhong(first.LoaiPhong);
            string phong = string.Join("/", nhom.Select(k => k.Buoi.MaPhong).Distinct());
            if (h >= 24F)
            {
                float r3 = rect.Height / 3F;
                g.DrawString(first.MaMH, fODam, Brushes.Black, new RectangleF(rect.X, rect.Y, rect.Width, r3), sf);
                g.DrawString(loai, fO, Brushes.Black, new RectangleF(rect.X, rect.Y + r3, rect.Width, r3), sf);
                g.DrawString(phong, fO, Brushes.Black, new RectangleF(rect.X, rect.Y + 2 * r3, rect.Width, r3), sf);
            }
            else
            {
                g.DrawString($"{first.MaMH}\n{phong}", fO, Brushes.Black, rect, sf);
            }
        }
    }

    private static (float[], List<float>, float) DoBangMonHoc(Graphics g, float tongRong, List<MonHocMauTkb> monHoc, Font fNho, Font fNhoDam)
    {
        float[] tile = [24F, 175F, 52F, 30F, 70F, 26F, 44F, 158F, 196F];
        float sum = tile.Sum();
        float[] w = tile.Select(t => t * tongRong / sum).ToArray();
        var heights = new List<float>(monHoc.Count);
        foreach (var m in monHoc)
        {
            float h = 15F;
            h = Math.Max(h, g.MeasureString(m.TenMH, fNho, (int)Math.Max(20F, w[1] - 4F)).Height + 4F);
            h = Math.Max(h, g.MeasureString(m.Phong, fNho, (int)Math.Max(20F, w[4] - 4F)).Height + 4F);
            string ghep = string.IsNullOrEmpty(m.LopGhep) ? m.MaLHP : m.LopGhep;
            h = Math.Max(h, g.MeasureString(ghep, fNho, (int)Math.Max(20F, w[7] - 4F)).Height + 4F);
            h = Math.Max(h, g.MeasureString(m.GiaoVien, fNho, (int)Math.Max(20F, w[8] - 4F)).Height + 4F);
            heights.Add(h);
        }
        return (w, heights, 17F);
    }

    private static void VeBangMonHoc(
        Graphics g, RectangleF khung, float[] w, List<float> dongH, float hHdr, float scale, List<MonHocMauTkb> monHoc,
        Font fNho, Font fNhoDam, Pen pDen, Pen pLuoi)
    {
        string[] hdr = ["TT", "Tên môn học", "MM", "ST", "Phòng", "TC", "LT/TH", "Lớp ghép / Lớp HP", "Giáo viên"];
        using var brHdr = new SolidBrush(Color.FromArgb(228, 228, 228));
        using var sfC = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center, Trimming = StringTrimming.EllipsisCharacter };
        using var sfL = new StringFormat { Alignment = StringAlignment.Near, LineAlignment = StringAlignment.Center, Trimming = StringTrimming.EllipsisCharacter };

        float y = khung.Top, hh = hHdr * scale, x = khung.Left;
        for (int c = 0; c < hdr.Length; c++)
        {
            var r = new RectangleF(x, y, w[c], hh);
            g.FillRectangle(brHdr, r);
            g.DrawRectangle(pDen, r.X, r.Y, r.Width, r.Height);
            g.DrawString(hdr[c], fNhoDam, Brushes.Black, r, sfC);
            x += w[c];
        }
        y += hh;

        for (int i = 0; i < monHoc.Count; i++)
        {
            var m = monHoc[i];
            float rh = dongH[i] * scale;
            string ghep = string.IsNullOrEmpty(m.LopGhep) ? m.MaLHP : m.LopGhep;
            string[] giaTri = [(i + 1).ToString(), m.TenMH, m.MaMH, m.TongSoTiet.ToString(), string.IsNullOrEmpty(m.Phong) ? "-" : m.Phong, m.SoTinChi.ToString(), $"{m.SoTietLT}/{m.SoTietTH}", ghep, m.GiaoVien];
            x = khung.Left;
            for (int c = 0; c < giaTri.Length; c++)
            {
                var r = new RectangleF(x, y, w[c], rh);
                g.DrawRectangle(pLuoi, r.X, r.Y, r.Width, r.Height);
                bool canGiua = c is 0 or 2 or 3 or 5 or 6;
                g.DrawString(giaTri[c], fNho, Brushes.Black, RectangleF.Inflate(r, -2F, -1F), canGiua ? sfC : sfL);
                x += w[c];
            }
            y += rh;
        }
        g.DrawRectangle(pDen, khung.Left, khung.Top, khung.Width, y - khung.Top);
    }

    private static void VeKhoiGhiChuVaKy(
        Graphics g, RectangleF khung, DuLieuMauTkbHocVien dl, TrangInMauTkb trang, string nguoiLap,
        Font fNho, Font fNhoDam, Font fNghieng, Pen pDen)
    {
        using var sfR = new StringFormat { Alignment = StringAlignment.Far, LineAlignment = StringAlignment.Near };
        using var sfC = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Near };
        g.DrawString($"Hà Nội, ngày     tháng     năm {DateTime.Today.Year}", fNghieng, Brushes.Black, new RectangleF(khung.Left, khung.Top, khung.Width, 14F), sfR);

        float yBox = khung.Top + 15F, hBox = Math.Max(70F, khung.Bottom - yBox);
        float wGhiChu = khung.Width * 0.40F, wKy0 = khung.Width * 0.18F, wKy1 = khung.Width * 0.24F;
        float[] xKy = [khung.Left + wGhiChu, khung.Left + wGhiChu + wKy0, khung.Left + wGhiChu + wKy0 + wKy1];
        float[] wKy = [wKy0, wKy1, khung.Width - wGhiChu - wKy0 - wKy1];
        g.DrawRectangle(pDen, khung.Left, yBox, khung.Width, hBox);
        g.DrawLine(pDen, xKy[0], yBox, xKy[0], yBox + hBox);
        g.DrawLine(pDen, xKy[1], yBox, xKy[1], yBox + hBox);
        g.DrawLine(pDen, xKy[2], yBox, xKy[2], yBox + hBox);

        int tongTc = trang.MonHocTrenTrang.Sum(m => m.SoTinChi);
        int soThi = trang.BuoiTrenTrang.Count(b => b.TrangThai == "Thi"), soHoc = trang.BuoiTrenTrang.Count - soThi;
        string ghiChu;
        if (trang.LaDungKip)
        {
            var chuaXep = trang.MonHocTrenTrang.Where(m => string.IsNullOrEmpty(m.Phong)).Select(m => m.MaMH).Distinct().ToList();
            string dongTrai = trang.MonTraiKip.Count > 0 ? $"\n- Môn {string.Join(", ", trang.MonTraiKip)} học trái kíp theo TKB riêng." : "";
            string dongChuaXep = chuaXep.Count > 0 ? $"\n- Chưa xếp lịch trên lưới: {string.Join(", ", chuaXep)}." : "";
            ghiChu = $"Ghi chú:\n- Thời gian HK: {dl.NgayBatDau:dd/MM/yyyy} – {dl.NgayKetThuc:dd/MM/yyyy}.\n- Tổng môn: {trang.MonHocTrenTrang.Count} ({tongTc} TC) · Buổi học: {soHoc} · Thi: {soThi}.{dongTrai}{dongChuaXep}\n- Ký hiệu: LT = Lý thuyết; TH = Thực hành; ** = Thi kết thúc HP; (TG) = Trợ giảng.";
        }
        else
        {
            string tenCa = trang.LaBuoiSang ? "Buổi sáng 1–6" : "Buổi chiều 7–12";
            ghiChu = $"Ghi chú:\n- TKB học trái kíp ({tenCa}) của khóa {trang.Lop.KhoaHoc}.\n- Thời gian HK: {dl.NgayBatDau:dd/MM/yyyy} – {dl.NgayKetThuc:dd/MM/yyyy}.\n- Môn trái kíp: {trang.MonHocTrenTrang.Count} ({tongTc} TC) · Học: {soHoc} · Thi: {soThi}.\n- Ký hiệu: LT = Lý thuyết; TH = Thực hành; ** = Thi kết thúc HP; (TG) = Trợ giảng.";
        }
        g.DrawString(ghiChu, fNho, Brushes.Black, RectangleF.Inflate(new RectangleF(khung.Left, yBox, wGhiChu, hBox), -4F, -4F));

        using var fKyDam = new Font("Times New Roman", 6.8F, FontStyle.Bold);
        string[] chucDanh = ["NGƯỜI LẬP TKB", "KT. TRƯỞNG PHÒNG ĐÀO TẠO\nPHÓ TRƯỞNG PHÒNG", "KT. GIÁM ĐỐC\nPHÓ GIÁM ĐỐC"];
        for (int c = 0; c < 3; c++)
            g.DrawString(chucDanh[c], fKyDam, Brushes.Black, new RectangleF(xKy[c] + 2F, yBox + 5F, wKy[c] - 4F, Math.Max(36F, hBox - 22F)), sfC);
        if (!string.IsNullOrWhiteSpace(nguoiLap))
            g.DrawString(nguoiLap, fNhoDam, Brushes.Black, new RectangleF(xKy[0] + 2F, yBox + hBox - 18F, wKy[0] - 4F, 15F), sfC);
    }

    private static List<DateTime> TinhDanhSachTuan(DateTime ngayBatDau, DateTime ngayKetThuc)
    {
        static DateTime DauTuan(DateTime d) => d.Date.AddDays(-(((int)d.DayOfWeek + 6) % 7));
        DateTime bd = DauTuan(ngayBatDau), kt = DauTuan(ngayKetThuc);
        var ds = new List<DateTime>();
        for (DateTime t = bd; t <= kt && ds.Count < 28; t = t.AddDays(7)) ds.Add(t);
        while (ds.Count < 16) ds.Add(ds[^1].AddDays(7));
        return ds;
    }

    private static string VietTatLoaiPhong(string loai) =>
        loai.Contains("Thực hành", StringComparison.OrdinalIgnoreCase) ? "TH"
        : loai.Contains("Hội trường", StringComparison.OrdinalIgnoreCase) ? "HT" : "LT";
}
