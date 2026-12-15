import os, re, json

base = r"D:\QuanLiPhanCongGD\QuanLyPhanCongGiangDay\QuanLyPhanCongGiangDay"

# 1. Scan BLL classes and their public/internal methods -> DAL calls
bll_map = {}
bll_dir = os.path.join(base, "BLL")
for fn in sorted(os.listdir(bll_dir)):
    if not fn.endswith(".cs"): continue
    txt = open(os.path.join(bll_dir, fn), encoding="utf-8").read()
    # Find class name(s)
    classes = re.findall(r'class\s+(\w+)', txt)
    # Find DAL calls per method (simple line-based)
    lines = txt.splitlines()
    cur_method = None
    for i, line in enumerate(lines, 1):
        m_meth = re.search(r'(?:public|internal|private)\s+(?:static\s+)?(?:async\s+)?[\w<>\[\]\?,\s]+\s+(\w+)\s*\(', line)
        if m_meth and not re.search(r'\b(if|for|while|switch|catch|using|new|return)\b', m_meth.group(1)):
            cur_method = m_meth.group(1)
        for m_dal in re.finditer(r'([A-Z]\w*DAL)\.(\w+)\s*\(', line):
            cls_name = classes[0] if classes else fn[:-3]
            key = f"{cls_name}.{cur_method}" if cur_method else f"{cls_name}.?"
            bll_map.setdefault(key, set()).add(f"{m_dal.group(1)}.{m_dal.group(2)}")

# 2. Scan DAL methods -> SP calls
dal_dir = os.path.join(base, "DAL")
dal_method_sp = {}
for fn in sorted(os.listdir(dal_dir)):
    if not fn.endswith(".cs"): continue
    txt = open(os.path.join(dal_dir, fn), encoding="utf-8").read()
    cls_m = re.search(r'class\s+(\w+)', txt)
    cls_name = cls_m.group(1) if cls_m else fn[:-3]
    prefixes = re.findall(r'"(dbo\.sp_[^"]+|sp_[^"]+)"\s*\+', txt)
    prefix = prefixes[0].replace("dbo.", "") if prefixes else ""
    lines = txt.splitlines()
    cur_method = None
    for i, line in enumerate(lines, 1):
        m_meth = re.search(r'(?:public|internal|private)\s+(?:static\s+)?(?:async\s+)?[\w<>\[\]\?,\s]+\s+(\w+)\s*\(', line)
        if m_meth and not re.search(r'\b(if|for|while|switch|catch|using|new|return)\b', m_meth.group(1)):
            cur_method = m_meth.group(1)
        if not cur_method: continue
        key = f"{cls_name}.{cur_method}"
        for m in re.finditer(r'"((?:dbo\.)?sp_[A-Za-z0-9_]+)"', line):
            sp = m.group(1).replace("dbo.", "")
            if not sp.endswith("_"):
                dal_method_sp.setdefault(key, set()).add(sp)
        for m in re.finditer(r'Lenh\([^,]+,\s*"([^"]+)"', line):
            dal_method_sp.setdefault(key, set()).add(prefix + m.group(1))
        if "Lenh(" in line and "?" in line:
            for ts in re.findall(r'"([A-Za-z0-9_]+)"', line):
                dal_method_sp.setdefault(key, set()).add(prefix + ts)

# 3. Scan GUI files -> BLL calls and DAL calls
gui_dir = os.path.join(base, "GUI")
gui_usage = {}
for fn in sorted(os.listdir(gui_dir)):
    if not fn.endswith(".cs") or fn.endswith(".Designer.cs"): continue
    txt = open(os.path.join(gui_dir, fn), encoding="utf-8").read()
    bll_calls = sorted(set(re.findall(r'([A-Z]\w*BLL)\.(\w+)', txt)))
    daotao_calls = sorted(set(re.findall(r'\b(DaoTao)\.(\w+)', txt)))
    dal_calls = sorted(set(re.findall(r'([A-Z]\w*DAL)\.(\w+)', txt)))
    
    sps = set()
    for b_cls, b_meth in bll_calls + daotao_calls:
        b_key = f"{b_cls}.{b_meth}"
        for d_key in bll_map.get(b_key, []):
            sps.update(dal_method_sp.get(d_key, []))
    for d_cls, d_meth in dal_calls:
        sps.update(dal_method_sp.get(f"{d_cls}.{d_meth}", []))
        
    gui_usage[fn] = {
        "bll_calls": [f"{c}.{m}" for c, m in bll_calls + daotao_calls],
        "dal_calls": [f"{c}.{m}" for c, m in dal_calls],
        "sps": sorted(sps)
    }

out = {
    "bll_to_dal": {k: sorted(v) for k, v in bll_map.items()},
    "dal_to_sp": {k: sorted(v) for k, v in dal_method_sp.items()},
    "gui_usage": gui_usage
}
with open(r"D:\QuanLiPhanCongGD\QuanLyPhanCongGiangDay\BaoCao_HoanThien\05_SQL_KiemThu\call_graph.json", "w", encoding="utf-8") as f:
    json.dump(out, f, ensure_ascii=False, indent=2)

for fn, info in gui_usage.items():
    if info["bll_calls"] or info["dal_calls"] or info["sps"]:
        print(f"{fn:32s} -> {len(info['sps']):2d} SPs | BLL: {len(info['bll_calls'])}")
