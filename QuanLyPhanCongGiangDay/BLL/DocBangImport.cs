using System.IO.Compression;
using System.Text;
using System.Xml.Linq;

namespace QuanLyPhanCongGiangDay.BLL;

internal static class DocBangImport
{
    public static (List<string> Header, List<List<string>> Rows) DocTep(string duongDan)
    {
        if (string.IsNullOrWhiteSpace(duongDan) || !File.Exists(duongDan))
            throw new ArgumentException("Không tìm thấy tệp nhập dữ liệu.");
        string ext = Path.GetExtension(duongDan).ToLowerInvariant();
        return ext switch
        {
            ".csv" => DocCsv(duongDan),
            ".xlsx" => DocXlsx(duongDan),
            _ => throw new ArgumentException("Chỉ hỗ trợ tệp định dạng .csv hoặc .xlsx.")
        };
    }

    private static (List<string>, List<List<string>>) DocCsv(string duongDan)
    {
        var all = new List<List<string>>();
        string noiDung = File.ReadAllText(duongDan, Encoding.UTF8);
        var dong = new List<string>();
        var o = new StringBuilder();
        bool trongNgoac = false;

        for (int i = 0; i < noiDung.Length; i++)
        {
            char c = noiDung[i];
            if (trongNgoac)
            {
                if (c == '"')
                {
                    if (i + 1 < noiDung.Length && noiDung[i + 1] == '"') { o.Append('"'); i++; }
                    else trongNgoac = false;
                }
                else o.Append(c);
            }
            else if (c == '"') trongNgoac = true;
            else if (c == ',') { dong.Add(o.ToString().Trim()); o.Clear(); }
            else if (c is '\r' or '\n')
            {
                if (c == '\r' && i + 1 < noiDung.Length && noiDung[i + 1] == '\n') i++;
                dong.Add(o.ToString().Trim());
                o.Clear();
                if (dong.Any(x => x.Length > 0)) all.Add(dong);
                dong = [];
            }
            else o.Append(c);
        }
        dong.Add(o.ToString().Trim());
        if (dong.Any(x => x.Length > 0)) all.Add(dong);
        if (all.Count == 0) throw new ArgumentException("Tệp CSV không có dữ liệu.");
        return (all[0], all.Skip(1).ToList());
    }

    private static (List<string>, List<List<string>>) DocXlsx(string duongDan)
    {
        using var zip = ZipFile.OpenRead(duongDan);
        var sst = DocSharedStrings(zip);
        var wsEntry = zip.Entries
            .Where(e => e.FullName.StartsWith("xl/worksheets/sheet", StringComparison.OrdinalIgnoreCase) && e.FullName.EndsWith(".xml", StringComparison.OrdinalIgnoreCase))
            .OrderBy(e => e.FullName, StringComparer.OrdinalIgnoreCase)
            .FirstOrDefault() ?? throw new ArgumentException("Tệp Excel không hợp lệ (thiếu sheet dữ liệu).");

        using var s = wsEntry.Open();
        var doc = XDocument.Load(s);
        var ns = doc.Root!.GetDefaultNamespace();
        var rows = new List<List<string>>();

        foreach (var r in doc.Descendants(ns + "row"))
        {
            var dict = new SortedDictionary<int, string>();
            int autoIdx = 0;
            foreach (var c in r.Elements(ns + "c"))
            {
                int col = ChiSoCot((string?)c.Attribute("r")) ?? autoIdx;
                autoIdx = col + 1;
                dict[col] = DocGiaTriO(c, ns, sst);
            }
            if (dict.Count == 0) continue;
            int maxCol = dict.Keys.Max();
            var list = Enumerable.Repeat("", maxCol + 1).ToList();
            foreach (var kv in dict) list[kv.Key] = kv.Value;
            if (list.Any(x => x.Length > 0)) rows.Add(list);
        }

        if (rows.Count == 0) throw new ArgumentException("Tệp Excel không có dữ liệu.");
        int headerIdx = rows.FindIndex(r => r.Count >= 2 && !string.IsNullOrWhiteSpace(r[1]));
        if (headerIdx < 0) headerIdx = 0;
        return (rows[headerIdx], rows.Skip(headerIdx + 1).ToList());
    }

    private static List<string> DocSharedStrings(ZipArchive zip)
    {
        var list = new List<string>();
        var entry = zip.GetEntry("xl/sharedStrings.xml");
        if (entry == null) return list;
        using var s = entry.Open();
        var doc = XDocument.Load(s);
        var ns = doc.Root!.GetDefaultNamespace();
        foreach (var si in doc.Descendants(ns + "si"))
            list.Add(string.Concat(si.Descendants(ns + "t").Select(t => t.Value)));
        return list;
    }

    private static string DocGiaTriO(XElement c, XNamespace ns, List<string> sst)
    {
        string? kieu = (string?)c.Attribute("t");
        if (kieu == "inlineStr")
            return string.Concat(c.Descendants(ns + "t").Select(t => t.Value)).Trim();
        string? raw = c.Element(ns + "v")?.Value;
        if (raw == null) return "";
        if (kieu == "s" && int.TryParse(raw, out int idx) && idx >= 0 && idx < sst.Count)
            return sst[idx].Trim();
        return raw.Trim();
    }

    private static int? ChiSoCot(string? cellRef)
    {
        if (string.IsNullOrEmpty(cellRef)) return null;
        int col = 0;
        bool coChu = false;
        foreach (char ch in cellRef)
        {
            if (ch is >= 'A' and <= 'Z') { col = col * 26 + (ch - 'A' + 1); coChu = true; }
            else if (ch is >= 'a' and <= 'z') { col = col * 26 + (ch - 'a' + 1); coChu = true; }
            else break;
        }
        return coChu ? col - 1 : null;
    }
}
