import os, re, xml.etree.ElementTree as ET

GUI = r"D:\QuanLiPhanCongGD\QuanLyPhanCongGiangDay\QuanLyPhanCongGiangDay\GUI"

# 1. Merge UcPhanCongGiangDay.BoMon.cs into UcPhanCongGiangDay.cs
bm_path = os.path.join(GUI, "UcPhanCongGiangDay.BoMon.cs")
pc_path = os.path.join(GUI, "UcPhanCongGiangDay.cs")
if os.path.exists(bm_path):
    bm_txt = open(bm_path, encoding="utf-8").read()
    # Extract body inside class { ... }
    m = re.search(r'public partial class UcPhanCongGiangDay\s*\{(.*)\}\s*$', bm_txt, re.S)
    body = m.group(1)
    # Replace dialog 1 (BmPhanCongGv_Click)
    body = re.sub(
        r'using var dlg = new Form\s*\{.*?if \(dlg\.ShowDialog\(this\) != DialogResult\.OK\) return;\s*string maGv = cboGv\.SelectedValue as string \?\? "";\s*string vaiTro = cboVt\.Text;\s*int soTiet = \(int\)nudTiet\.Value;\s*string hanhDong = chkThemMoi\.Checked \? "ThemDong" : "CapNhat";',
        'using var dlg = new FrmBoMonPhanCongPhieu(ct, dsGv);\n        if (dlg.ShowDialog(this) != DialogResult.OK) return;\n\n        string maGv = dlg.MaGv;\n        string vaiTro = dlg.VaiTro;\n        int soTiet = dlg.SoTiet;\n        string ghiChu = dlg.GhiChu;\n        string hanhDong = dlg.ThemDongMoi ? "ThemDong" : "CapNhat";',
        body, flags=re.S
    )
    body = body.replace("txtGc.Text, hanhDong", "ghiChu, hanhDong")
    # Replace dialog 2 (BmNopKhoa_Click)
    body = re.sub(
        r'using var dlg = new Form\s*\{.*?if \(dlg\.ShowDialog\(this\) != DialogResult\.OK\) return;',
        'using var dlg = new FrmNhapNoiDung("Nộp phiếu lên Khoa", "Ghi chú gửi Khoa (không bắt buộc):", p.GhiChu, "Nộp Khoa");\n        if (dlg.ShowDialog(this) != DialogResult.OK) return;',
        body, flags=re.S
    )
    body = body.replace("txt.Text.Trim()", "dlg.NoiDung")

    pc_txt = open(pc_path, encoding="utf-8").read().rstrip()
    assert pc_txt.endswith("}")
    pc_txt = pc_txt[:-1] + "\n    #region Chế độ Phiếu Bộ môn\n" + body + "\n    #endregion\n}\n"
    open(pc_path, "w", encoding="utf-8").write(pc_txt)
    os.remove(bm_path)
    print("Merged UcPhanCongGiangDay.BoMon.cs into UcPhanCongGiangDay.cs and removed BoMon.cs")

# 2. Add UserAddedColumn metadata to resx files
targets = {
    "FrmChiTietBuoiHoc": ["colMaLich", "colMaLhp", "colMonHoc", "colTiet", "colPhong", "colGiaoVien", "colLopCn", "colTrangThai"],
    "UcPhanCongGiangDay": [
        "colBmMaPhieu", "colBmHocKy", "colBmBoMon", "colBmTienDoGv", "colBmTienDoTiet", "colBmHanNop", "colBmTrangThai", "colBmLyDo",
        "colBmCtMaMon", "colBmCtTenMon", "colBmCtSoTinChi", "colBmCtTietLt", "colBmCtTietTh", "colBmCtSoTietMon", "colBmCtGiaoVien", "colBmCtVaiTro", "colBmCtSoTietPc", "colBmCtGhiChu"
    ],
    "UcPhieuPhanCong": [
        "colPhieuMa", "colPhieuHocKy", "colPhieuKhoa", "colPhieuBoMon", "colPhieuTienDoGv", "colPhieuTienDoTiet", "colPhieuHanNop", "colPhieuTrangThai", "colPhieuLyDo",
        "colCtMaMon", "colCtTenMon", "colCtSoTinChi", "colCtTietLyThuyet", "colCtTietThucHanh", "colCtSoTietMon", "colCtGiaoVien", "colCtVaiTro", "colCtSoTietPhanCong", "colCtGhiChu"
    ]
}

for scr, cols in targets.items():
    resx_path = os.path.join(GUI, f"{scr}.resx")
    txt = open(resx_path, encoding="utf-8").read()
    added = 0
    snippets = []
    for col in cols:
        needle = f'name="{col}.UserAddedColumn"'
        if needle not in txt:
            snippets.append(f'  <metadata name="{col}.UserAddedColumn" type="System.Boolean, mscorlib, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b77a5c561934e089">\n    <value>True</value>\n  </metadata>')
            added += 1
    if snippets:
        txt = txt.replace("</root>", "\n".join(snippets) + "\n</root>")
        open(resx_path, "w", encoding="utf-8").write(txt)
    print(f"{scr}.resx: added {added} UserAddedColumn metadata entries.")
