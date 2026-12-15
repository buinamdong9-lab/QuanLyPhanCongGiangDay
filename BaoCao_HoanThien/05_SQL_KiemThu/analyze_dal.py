import os, re, json

base = r"D:\QuanLiPhanCongGD\QuanLyPhanCongGiangDay\QuanLyPhanCongGiangDay"
dal_dir = os.path.join(base, "DAL")
bll_dir = os.path.join(base, "BLL")
gui_dir = os.path.join(base, "GUI")

# Read all DAL files and extract prefixes & SP calls
dal_info = {}
for fn in sorted(os.listdir(dal_dir)):
    if not fn.endswith(".cs"):
        continue
    p = os.path.join(dal_dir, fn)
    txt = open(p, encoding="utf-8").read()
    lines = txt.splitlines()
    
    # Find prefix helper if any: e.g. "dbo.sp_Khoa_" + ten
    prefixes = re.findall(r'"(dbo\.sp_[^"]+|sp_[^"]+)"\s*\+', txt)
    direct_sps = re.findall(r'"((?:dbo\.)?sp_[A-Za-z0-9_]+)"', txt)
    inline_sqls = []
    for i, line in enumerate(lines, 1):
        if re.search(r'"\s*(?:SELECT|INSERT|UPDATE|DELETE|WITH)\b', line, re.I):
            inline_sqls.append((i, line.strip()))
    
    # Find Lenh(conn, "Suffix", ...) calls
    lenh_calls = []
    for i, line in enumerate(lines, 1):
        for m in re.finditer(r'Lenh\([^,]+,\s*"([^"]+)"', line):
            lenh_calls.append((i, m.group(1)))
        for m in re.finditer(r'Lenh\([^,]+,\s*([^,\)]+)\s*\?', line):
            # ternary like cu == null ? "Them" : moi == null ? "Xoa" : "Sua"
            ternary_strs = re.findall(r'"([A-Za-z0-9_]+)"', line)
            for ts in ternary_strs:
                lenh_calls.append((i, ts))
        for m in re.finditer(r'TaoLenh\([^,]+,\s*"([^"]+)"', line):
            lenh_calls.append((i, m.group(1)))
        for m in re.finditer(r'new\s+SqlCommand\s*\(\s*"([^"]+)"', line):
            lenh_calls.append((i, m.group(1)))
            
    dal_info[fn] = {
        "prefixes": prefixes,
        "direct_sps": sorted(set(direct_sps)),
        "lenh_calls": lenh_calls,
        "inline_sqls": inline_sqls
    }

# Print summary
all_called_sps = set()
for fn, info in dal_info.items():
    print(f"=== {fn} ===")
    if info["prefixes"]:
        print(f"  Prefixes: {info['prefixes']}")
    for ds in info["direct_sps"]:
        sp_clean = ds.replace("dbo.", "")
        if not sp_clean.endswith("_"):
            all_called_sps.add(sp_clean)
            print(f"  Direct SP: {ds}")
    for line_no, suf in info["lenh_calls"]:
        if suf.startswith("dbo.sp_") or suf.startswith("sp_"):
            sp_clean = suf.replace("dbo.", "")
            all_called_sps.add(sp_clean)
            print(f"  L{line_no}: {suf}")
        elif suf == "SELECT 1;":
            print(f"  L{line_no}: INLINE (SELECT 1;)")
        elif info["prefixes"]:
            sp_clean = (info["prefixes"][0] + suf).replace("dbo.", "")
            all_called_sps.add(sp_clean)
            print(f"  L{line_no}: {info['prefixes'][0]}{suf}")
        else:
            print(f"  L{line_no}: ? {suf}")
    for line_no, sql in info["inline_sqls"]:
        print(f"  INLINE L{line_no}: {sql}")

print(f"\nTotal unique SPs resolved in DAL: {len(all_called_sps)}")
for sp in sorted(all_called_sps):
    print(f"  {sp}")
