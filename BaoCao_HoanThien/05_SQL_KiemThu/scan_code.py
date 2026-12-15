import os, re, json

base = r"D:\QuanLiPhanCongGD\QuanLyPhanCongGiangDay\QuanLyPhanCongGiangDay"
gui_dir = os.path.join(base, "GUI")
dal_dir = os.path.join(base, "DAL")
bll_dir = os.path.join(base, "BLL")
dto_dir = os.path.join(base, "DTO")

forms_ucs = []
for fn in sorted(os.listdir(gui_dir)):
    if fn.endswith(".cs") and not fn.endswith(".Designer.cs"):
        p = os.path.join(gui_dir, fn)
        txt = open(p, encoding="utf-8", errors="ignore").read()
        m = re.search(r'class\s+(\w+)\s*:\s*(Form|UserControl)', txt)
        if m:
            forms_ucs.append({"file": fn, "class": m.group(1), "base": m.group(2)})

print(f"=== FORMS & USERCONTROLS ({len(forms_ucs)}) ===")
for x in forms_ucs:
    print(f"  {x['base']:12s} | {x['class']:30s} | {x['file']}")

dal_calls = []
for fn in sorted(os.listdir(dal_dir)):
    if fn.endswith(".cs"):
        p = os.path.join(dal_dir, fn)
        lines = open(p, encoding="utf-8", errors="ignore").readlines()
        for idx, line in enumerate(lines, 1):
            for m in re.finditer(r'"(sp_[^"]+|vw_[^"]+|fn_[^"]+)"', line):
                dal_calls.append({"file": fn, "line": idx, "sql_obj": m.group(1), "code": line.strip()})
            if re.search(r'\b(SELECT|INSERT\s+INTO|UPDATE\s+dbo|DELETE\s+FROM)\b', line, re.I) and '"' in line:
                dal_calls.append({"file": fn, "line": idx, "sql_obj": "INLINE_SQL", "code": line.strip()})

print(f"\n=== DAL SQL CALLS ({len(dal_calls)}) ===")
unique_sps = sorted(set(x["sql_obj"] for x in dal_calls))
print(f"Unique SQL objects referenced in DAL: {len(unique_sps)}")
for s in unique_sps:
    print(f"  {s}")

out = {"forms_ucs": forms_ucs, "dal_calls": dal_calls, "unique_dal_sql": unique_sps}
with open(r"D:\QuanLiPhanCongGD\QuanLyPhanCongGiangDay\BaoCao_HoanThien\05_SQL_KiemThu\code_inventory.json", "w", encoding="utf-8") as f:
    json.dump(out, f, ensure_ascii=False, indent=2)
