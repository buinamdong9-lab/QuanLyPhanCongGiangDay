import re, json

# 1. Load all DB objects from 01_KiemKe_Catalog_Result.txt
cat_txt = open(r"D:\QuanLiPhanCongGD\QuanLyPhanCongGiangDay\BaoCao_HoanThien\05_SQL_KiemThu\01_KiemKe_Catalog_Result.txt", encoding="utf-8").read()
db_objs = {"V": [], "IF": [], "FN": [], "P": [], "TR": []}
in_objs = False
for line in cat_txt.splitlines():
    if line.startswith("SchemaName|ObjectName|ObjectType"):
        in_objs = True
        continue
    if in_objs and "|" in line and not line.startswith("---"):
        parts = line.split("|")
        schema, name, otype = parts[0].strip(), parts[1].strip(), parts[2].strip()
        if name.startswith("sp_") and "diagram" in name:
            continue
        if name == "fn_diagramobjects":
            continue
        if otype in db_objs:
            db_objs[otype].append(name)

print("DB Business Objects:")
for k, v in db_objs.items():
    print(f"  {k}: {len(v)}")

# 2. Load DAL called SPs
dal_txt = open(r"D:\QuanLiPhanCongGD\QuanLyPhanCongGiangDay\BaoCao_HoanThien\05_SQL_KiemThu\dal_analysis.txt", encoding="utf-8").read()
dal_sps = set()
in_total = False
for line in dal_txt.splitlines():
    if line.startswith("Total unique SPs resolved in DAL:"):
        in_total = True
        continue
    if in_total:
        s = line.strip()
        if s and not s.endswith("_"):
            dal_sps.add(s)

print(f"\nDAL called SPs: {len(dal_sps)}")

not_in_dal = sorted(set(db_objs["P"]) - dal_sps)
in_dal_not_db = sorted(dal_sps - set(db_objs["P"]))

print(f"\nSPs in DB but NOT directly called in DAL ({len(not_in_dal)}):")
for s in not_in_dal:
    print(f"  {s}")

print(f"\nSPs in DAL but NOT in DB ({len(in_dal_not_db)}):")
for s in in_dal_not_db:
    print(f"  {s}")

# 3. Parse dependencies from 02_KiemKe_Params_Deps_Result.txt
deps_txt = open(r"D:\QuanLiPhanCongGD\QuanLyPhanCongGiangDay\BaoCao_HoanThien\05_SQL_KiemThu\02_KiemKe_Params_Deps_Result.txt", encoding="utf-8").read()
in_deps = False
deps = {}
for line in deps_txt.splitlines():
    if line.startswith("ReferencingObject|ReferencingType"):
        in_deps = True
        continue
    if in_deps and "|" in line and not line.startswith("---"):
        ref_by, ref_by_t, ref_to, ref_to_t = [x.strip() for x in line.split("|")]
        deps.setdefault(ref_by, []).append((ref_to, ref_to_t))

print("\n=== VIEWS USAGE ===")
for vw in db_objs["V"]:
    users = [k for k, v in deps.items() if any(x[0] == vw for x in v)]
    print(f"  {vw} -> used by: {users}")

print("\n=== FUNCTIONS USAGE ===")
for fn in db_objs["IF"]:
    users = [k for k, v in deps.items() if any(x[0] == fn for x in v)]
    print(f"  {fn} -> used by: {users}")

print("\n=== NESTED SP CALLS (SP -> SP) ===")
for sp in db_objs["P"]:
    called = [x[0] for x in deps.get(sp, []) if x[1].strip() == "P"]
    if called:
        print(f"  {sp} -> calls SP: {called}")

print("\n=== NOT IN DAL DETAILS ===")
for s in not_in_dal:
    users = [k for k, v in deps.items() if any(x[0] == s for x in v)]
    print(f"  {s} -> called by DB objs: {users}")
