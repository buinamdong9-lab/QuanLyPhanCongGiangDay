using System.Globalization;
using System.IO.Compression;
using System.Text;
using System.Xml;
using System.Xml.Linq;

namespace QuanLyPhanCongGiangDay.GUI;

internal static class XuatBaoCaoExcel
{
    private static readonly XNamespace NsMain = "http://schemas.openxmlformats.org/spreadsheetml/2006/main";
    private static readonly XNamespace NsRel = "http://schemas.openxmlformats.org/officeDocument/2006/relationships";
    private static readonly XNamespace NsPkgRel = "http://schemas.openxmlformats.org/package/2006/relationships";
    private static readonly XNamespace NsCt = "http://schemas.openxmlformats.org/package/2006/content-types";

    public static void XuatBang(
        string duongDan, string tenSheet, string tieuDe, string phuDe,
        IReadOnlyList<string> cot, IReadOnlyList<IReadOnlyList<object?>> dong)
    {
        if (cot.Count == 0) throw new ArgumentException("Bảng xuất phải có ít nhất một cột.");
        string sheetHopLe = ChuanHoaTenSheet(tenSheet);
        string? thuMuc = Path.GetDirectoryName(duongDan);
        if (!string.IsNullOrEmpty(thuMuc)) Directory.CreateDirectory(thuMuc);

        using var fs = new FileStream(duongDan, FileMode.Create, FileAccess.Write, FileShare.None);
        using var zip = new ZipArchive(fs, ZipArchiveMode.Create);
        GhiXml(zip, "[Content_Types].xml", TaoContentTypes());
        GhiXml(zip, "_rels/.rels", TaoRootRels());
        GhiXml(zip, "xl/workbook.xml", TaoWorkbook(sheetHopLe));
        GhiXml(zip, "xl/_rels/workbook.xml.rels", TaoWorkbookRels());
        GhiXml(zip, "xl/styles.xml", TaoStyles());
        GhiXml(zip, "xl/worksheets/sheet1.xml", TaoWorksheet(tieuDe, phuDe, cot, dong));
    }

    private static string ChuanHoaTenSheet(string ten)
    {
        var sb = new StringBuilder(31);
        foreach (char c in ten)
        {
            if (c is ':' or '\\' or '/' or '?' or '*' or '[' or ']') continue;
            sb.Append(c);
            if (sb.Length == 31) break;
        }
        return sb.Length == 0 ? "BaoCao" : sb.ToString();
    }

    private static string LocXml(string? s)
    {
        if (string.IsNullOrEmpty(s)) return "";
        var sb = new StringBuilder(s.Length);
        foreach (char c in s)
            if (XmlConvert.IsXmlChar(c)) sb.Append(c);
        return sb.ToString();
    }

    private static string TenCot(int chiSo)
    {
        var sb = new StringBuilder();
        int n = chiSo + 1;
        while (n > 0)
        {
            n--;
            sb.Insert(0, (char)('A' + (n % 26)));
            n /= 26;
        }
        return sb.ToString();
    }

    private static bool LaSo(object? v, out string giaTri)
    {
        switch (v)
        {
            case byte b: giaTri = b.ToString(CultureInfo.InvariantCulture); return true;
            case short s: giaTri = s.ToString(CultureInfo.InvariantCulture); return true;
            case int i: giaTri = i.ToString(CultureInfo.InvariantCulture); return true;
            case long l: giaTri = l.ToString(CultureInfo.InvariantCulture); return true;
            case float f when float.IsFinite(f): giaTri = f.ToString(CultureInfo.InvariantCulture); return true;
            case double d when double.IsFinite(d): giaTri = d.ToString(CultureInfo.InvariantCulture); return true;
            case decimal m: giaTri = m.ToString(CultureInfo.InvariantCulture); return true;
            default: giaTri = ""; return false;
        }
    }

    private static string DinhDangChuoi(object? v) => v switch
    {
        null => "",
        DateTime dt => dt.TimeOfDay == TimeSpan.Zero ? dt.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture) : dt.ToString("dd/MM/yyyy HH:mm", CultureInfo.InvariantCulture),
        _ => Convert.ToString(v, CultureInfo.CurrentCulture) ?? ""
    };

    private static void GhiXml(ZipArchive zip, string entryName, XDocument doc)
    {
        var entry = zip.CreateEntry(entryName, CompressionLevel.Optimal);
        using var stream = entry.Open();
        using var writer = new XmlTextWriter(stream, new UTF8Encoding(false)) { Formatting = Formatting.None };
        doc.Save(writer);
    }

    private static XDocument TaoContentTypes() => new(
        new XDeclaration("1.0", "UTF-8", "yes"),
        new XElement(NsCt + "Types",
            new XElement(NsCt + "Default", new XAttribute("Extension", "rels"), new XAttribute("ContentType", "application/vnd.openxmlformats-package.relationships+xml")),
            new XElement(NsCt + "Default", new XAttribute("Extension", "xml"), new XAttribute("ContentType", "application/xml")),
            new XElement(NsCt + "Override", new XAttribute("PartName", "/xl/workbook.xml"), new XAttribute("ContentType", "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet.main+xml")),
            new XElement(NsCt + "Override", new XAttribute("PartName", "/xl/worksheets/sheet1.xml"), new XAttribute("ContentType", "application/vnd.openxmlformats-officedocument.spreadsheetml.worksheet+xml")),
            new XElement(NsCt + "Override", new XAttribute("PartName", "/xl/styles.xml"), new XAttribute("ContentType", "application/vnd.openxmlformats-officedocument.spreadsheetml.styles+xml"))));

    private static XDocument TaoRootRels() => new(
        new XDeclaration("1.0", "UTF-8", "yes"),
        new XElement(NsPkgRel + "Relationships",
            new XElement(NsPkgRel + "Relationship", new XAttribute("Id", "rId1"),
                new XAttribute("Type", "http://schemas.openxmlformats.org/officeDocument/2006/relationships/officeDocument"),
                new XAttribute("Target", "xl/workbook.xml"))));

    private static XDocument TaoWorkbook(string sheet) => new(
        new XDeclaration("1.0", "UTF-8", "yes"),
        new XElement(NsMain + "workbook", new XAttribute(XNamespace.Xmlns + "r", NsRel.NamespaceName),
            new XElement(NsMain + "sheets",
                new XElement(NsMain + "sheet", new XAttribute("name", LocXml(sheet)), new XAttribute("sheetId", "1"), new XAttribute(NsRel + "id", "rId1")))));

    private static XDocument TaoWorkbookRels() => new(
        new XDeclaration("1.0", "UTF-8", "yes"),
        new XElement(NsPkgRel + "Relationships",
            new XElement(NsPkgRel + "Relationship", new XAttribute("Id", "rId1"),
                new XAttribute("Type", "http://schemas.openxmlformats.org/officeDocument/2006/relationships/worksheet"),
                new XAttribute("Target", "worksheets/sheet1.xml")),
            new XElement(NsPkgRel + "Relationship", new XAttribute("Id", "rId2"),
                new XAttribute("Type", "http://schemas.openxmlformats.org/officeDocument/2006/relationships/styles"),
                new XAttribute("Target", "styles.xml"))));

    private static XDocument TaoStyles() => new(
        new XDeclaration("1.0", "UTF-8", "yes"),
        new XElement(NsMain + "styleSheet",
            new XElement(NsMain + "fonts",
                new XElement(NsMain + "font", new XElement(NsMain + "sz", new XAttribute("val", "11")), new XElement(NsMain + "name", new XAttribute("val", "Segoe UI"))),
                new XElement(NsMain + "font", new XElement(NsMain + "b"), new XElement(NsMain + "sz", new XAttribute("val", "14")), new XElement(NsMain + "color", new XAttribute("rgb", "FF233D24")), new XElement(NsMain + "name", new XAttribute("val", "Segoe UI"))),
                new XElement(NsMain + "font", new XElement(NsMain + "b"), new XElement(NsMain + "sz", new XAttribute("val", "11")), new XElement(NsMain + "color", new XAttribute("rgb", "FFFFFFFF")), new XElement(NsMain + "name", new XAttribute("val", "Segoe UI"))),
                new XElement(NsMain + "font", new XElement(NsMain + "i"), new XElement(NsMain + "sz", new XAttribute("val", "10")), new XElement(NsMain + "color", new XAttribute("rgb", "FF4A5568")), new XElement(NsMain + "name", new XAttribute("val", "Segoe UI")))),
            new XElement(NsMain + "fills",
                new XElement(NsMain + "fill", new XElement(NsMain + "patternFill", new XAttribute("patternType", "none"))),
                new XElement(NsMain + "fill", new XElement(NsMain + "patternFill", new XAttribute("patternType", "gray125"))),
                new XElement(NsMain + "fill", new XElement(NsMain + "patternFill", new XAttribute("patternType", "solid"), new XElement(NsMain + "fgColor", new XAttribute("rgb", "FF354E32")))),
                new XElement(NsMain + "fill", new XElement(NsMain + "patternFill", new XAttribute("patternType", "solid"), new XElement(NsMain + "fgColor", new XAttribute("rgb", "FFF3F5EF"))))),
            new XElement(NsMain + "borders",
                new XElement(NsMain + "border", new XElement(NsMain + "left"), new XElement(NsMain + "right"), new XElement(NsMain + "top"), new XElement(NsMain + "bottom"), new XElement(NsMain + "diagonal")),
                new XElement(NsMain + "border",
                    new XElement(NsMain + "left", new XAttribute("style", "thin"), new XElement(NsMain + "color", new XAttribute("rgb", "FFCDD5C7"))),
                    new XElement(NsMain + "right", new XAttribute("style", "thin"), new XElement(NsMain + "color", new XAttribute("rgb", "FFCDD5C7"))),
                    new XElement(NsMain + "top", new XAttribute("style", "thin"), new XElement(NsMain + "color", new XAttribute("rgb", "FFCDD5C7"))),
                    new XElement(NsMain + "bottom", new XAttribute("style", "thin"), new XElement(NsMain + "color", new XAttribute("rgb", "FFCDD5C7"))),
                    new XElement(NsMain + "diagonal"))),
            new XElement(NsMain + "cellXfs",
                Xf(0, 0, 0, null),
                Xf(1, 0, 0, "left"),
                Xf(3, 0, 0, "left"),
                Xf(2, 2, 1, "center", wrap: true),
                Xf(0, 0, 1, "left", wrap: true),
                Xf(0, 0, 1, "right"),
                Xf(0, 3, 1, "left", wrap: true),
                Xf(0, 3, 1, "right"))));

    private static XElement Xf(int fontId, int fillId, int borderId, string? align, bool wrap = false)
    {
        var el = new XElement(NsMain + "xf",
            new XAttribute("fontId", fontId), new XAttribute("fillId", fillId), new XAttribute("borderId", borderId),
            new XAttribute("applyFont", 1), new XAttribute("applyFill", 1), new XAttribute("applyBorder", 1));
        if (align != null)
        {
            el.Add(new XAttribute("applyAlignment", 1));
            var al = new XElement(NsMain + "alignment", new XAttribute("horizontal", align), new XAttribute("vertical", "center"));
            if (wrap) al.Add(new XAttribute("wrapText", 1));
            el.Add(al);
        }
        return el;
    }

    private static XDocument TaoWorksheet(string tieuDe, string phuDe, IReadOnlyList<string> cot, IReadOnlyList<IReadOnlyList<object?>> dong)
    {
        var widths = new int[cot.Count];
        for (int c = 0; c < cot.Count; c++) widths[c] = Math.Max(8, cot[c].Length + 3);
        foreach (var r in dong)
            for (int c = 0; c < cot.Count && c < r.Count; c++)
                widths[c] = Math.Max(widths[c], DinhDangChuoi(r[c]).Length + 3);

        var colsEl = new XElement(NsMain + "cols",
            widths.Select((w, idx) => new XElement(NsMain + "col",
                new XAttribute("min", idx + 1), new XAttribute("max", idx + 1),
                new XAttribute("width", Math.Clamp(w, 10, 46).ToString(CultureInfo.InvariantCulture)),
                new XAttribute("customWidth", "1"))));

        var sheetData = new XElement(NsMain + "sheetData",
            new XElement(NsMain + "row", new XAttribute("r", 1), new XAttribute("ht", "24"), new XAttribute("customHeight", "1"), CellChuoi("A1", 1, tieuDe)),
            new XElement(NsMain + "row", new XAttribute("r", 2), CellChuoi("A2", 2, phuDe)),
            new XElement(NsMain + "row", new XAttribute("r", 4), new XAttribute("ht", "22"), new XAttribute("customHeight", "1"),
                cot.Select((ten, c) => CellChuoi($"{TenCot(c)}4", 3, ten))));

        for (int i = 0; i < dong.Count; i++)
        {
            int rowNum = i + 5;
            bool odd = (i & 1) == 1;
            var r = dong[i];
            var rowEl = new XElement(NsMain + "row", new XAttribute("r", rowNum));
            for (int c = 0; c < cot.Count; c++)
            {
                object? val = c < r.Count ? r[c] : null;
                string addr = $"{TenCot(c)}{rowNum}";
                if (LaSo(val, out string so))
                    rowEl.Add(new XElement(NsMain + "c", new XAttribute("r", addr), new XAttribute("s", odd ? 7 : 5), new XAttribute("t", "n"), new XElement(NsMain + "v", so)));
                else
                    rowEl.Add(CellChuoi(addr, odd ? 6 : 4, DinhDangChuoi(val)));
            }
            sheetData.Add(rowEl);
        }

        string cuoiCot = TenCot(cot.Count - 1);
        var mergeCells = new XElement(NsMain + "mergeCells", new XAttribute("count", "2"),
            new XElement(NsMain + "mergeCell", new XAttribute("ref", $"A1:{cuoiCot}1")),
            new XElement(NsMain + "mergeCell", new XAttribute("ref", $"A2:{cuoiCot}2")));

        return new(new XDeclaration("1.0", "UTF-8", "yes"),
            new XElement(NsMain + "worksheet",
                new XElement(NsMain + "sheetViews",
                    new XElement(NsMain + "sheetView", new XAttribute("workbookViewId", "0"),
                        new XElement(NsMain + "pane", new XAttribute("ySplit", "4"), new XAttribute("topLeftCell", "A5"), new XAttribute("activePane", "bottomLeft"), new XAttribute("state", "frozen")))),
                colsEl, sheetData, mergeCells));
    }

    private static XElement CellChuoi(string addr, int style, string value) =>
        new(NsMain + "c", new XAttribute("r", addr), new XAttribute("s", style), new XAttribute("t", "inlineStr"),
            new XElement(NsMain + "is", new XElement(NsMain + "t", new XAttribute(XNamespace.Xml + "space", "preserve"), LocXml(value))));
}
