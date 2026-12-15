import os, re, json, csv

BASE = r"D:\QuanLiPhanCongGD\QuanLyPhanCongGiangDay\BaoCao_HoanThien\05_SQL_KiemThu"

# 1. Parse 01_KiemKe_Catalog_Result.txt
cat_lines = open(os.path.join(BASE, "01_KiemKe_Catalog_Result.txt"), encoding="utf-8-sig").read().splitlines()

tables = {}
columns = {}
fks = []
checks = []
indexes = []
db_objs = {"V": [], "IF": [], "P": [], "TR": []}

section = None
for line in cat_lines:
    if line.startswith("SchemaName|TableName|RowCountActual"):
        section = "TABLES"; continue
    elif line.startswith("TableName|ColumnOrder|ColumnName"):
        section = "COLS"; continue
    elif line.startswith("TableName|ConstraintName|ConstraintType"):
        section = "KC"; continue
    elif line.startswith("ForeignKeyName|ParentTable|ParentColumn"):
        section = "FK"; continue
    elif line.startswith("TableName|CheckName|CheckDefinition"):
        section = "CHK"; continue
    elif line.startswith("TableName|IndexName|IndexType"):
        section = "IDX"; continue
    elif line.startswith("SchemaName|ObjectName|ObjectType"):
        section = "OBJ"; continue
    if not line.strip() or line.startswith("---"): continue
    parts = line.split("|")
    if section == "TABLES":
        tname = parts[1].strip()
        if tname == "sysdiagrams": continue
        tables[tname] = {"schema": parts[0].strip(), "name": tname, "rows_part": int(parts[2].strip())}
    elif section == "COLS":
        tname = parts[0].strip()
        if tname == "sysdiagrams": continue
        columns.setdefault(tname, []).append({
            "order": int(parts[1]), "name": parts[2], "dtype": parts[3],
            "len": parts[4], "raw_len": parts[5], "prec": parts[6], "scale": parts[7],
            "nullable": parts[8] == "1", "identity": parts[9] == "1",
            "computed": parts[10] == "1", "comp_def": parts[11],
            "def_name": parts[12], "def_val": parts[13], "is_pk": parts[14] == "1"
        })
    elif section == "FK":
        fks.append({
            "name": parts[0], "parent_tbl": parts[1], "parent_col": parts[2],
            "ref_tbl": parts[3], "ref_col": parts[4], "on_del": parts[5], "on_upd": parts[6]
        })
    elif section == "CHK":
        checks.append({"tbl": parts[0], "name": parts[1], "def": parts[2], "disabled": parts[3] == "1"})
    elif section == "IDX":
        if parts[0] == "sysdiagrams": continue
        indexes.append({
            "tbl": parts[0], "name": parts[1], "type": parts[2],
            "unique": parts[3] == "1", "pk": parts[4] == "1", "uq_const": parts[5] == "1",
            "filter": parts[6], "keys": parts[7], "incl": parts[8]
        })
    elif section == "OBJ":
        oname, otype = parts[1].strip(), parts[2].strip()
        if oname == "fn_diagramobjects" or "diagram" in oname: continue
        if otype in db_objs:
            db_objs[otype].append({
                "schema": parts[0].strip(), "name": oname, "type": otype,
                "desc": parts[3].strip(), "parent": parts[4].strip(),
                "status": parts[5].strip(), "timing": parts[6].strip()
            })

# Exact row counts from SELECT COUNT(*)
exact_counts = {
    "KHOA": 7, "BOMON": 17, "GIAOVIEN": 184, "NGUOIDUNG": 29,
    "MONHOC": 93, "HOCKY": 3, "PHONGHOC": 54, "LOPCHUYENNGANH": 33,
    "LOPHOCPHAN": 170, "LHP_LCN": 371, "PHANCONGGIANGDAY": 312,
    "LICHGIANGDAY": 2450, "NHATKY_HETHONG": 144,
    "PHIEUPHANCONG": 18, "CHITIET_PHIEUPHANCONG": 313
}
for k, v in exact_counts.items():
    if k in tables:
        tables[k]["rows_actual"] = v

# 2. Parse 02_KiemKe_Params_Deps_Result.txt
p_lines = open(os.path.join(BASE, "02_KiemKe_Params_Deps_Result.txt"), encoding="utf-8").read().splitlines()
params = {}
trg_events = {}
deps = {}
sec = None
for line in p_lines:
    if line.startswith("ObjType|ObjectName|parameter_id"): sec = "PARAMS"; continue
    elif line.startswith("TriggerName|TableName|is_disabled"): sec = "TRG"; continue
    elif line.startswith("ReferencingObject|ReferencingType"): sec = "DEPS"; continue
    if not line.strip() or line.startswith("---"): continue
    parts = line.split("|")
    if sec == "PARAMS":
        oname = parts[1].strip()
        if parts[3].strip():
            params.setdefault(oname, []).append({
                "id": int(parts[2]), "name": parts[3].strip(), "dtype": parts[4].strip(),
                "len": parts[5].strip(), "is_out": parts[6].strip() == "1",
                "has_def": parts[7].strip() == "1", "def_val": parts[8].strip()
            })
    elif sec == "TRG":
        trg_events[parts[0].strip()] = {"table": parts[1].strip(), "events": parts[4].strip()}
    elif sec == "DEPS":
        deps.setdefault(parts[0].strip(), []).append({"obj": parts[2].strip(), "type": parts[3].strip()})

# 3. Parse 03_All_Object_Definitions.sql
defs_txt = open(os.path.join(BASE, "03_All_Object_Definitions.sql"), encoding="utf-8").read()
definitions = {}
blocks = re.split(r'-- === ([A-Z_]+): dbo\.([A-Za-z0-9_]+) ===\r?\n', defs_txt)
for i in range(1, len(blocks), 3):
    otype_desc, oname, body = blocks[i], blocks[i+1], blocks[i+2]
    body = re.sub(r'\r?\nGO\r?\n*$', '', body.strip())
    definitions[oname] = body

# 4. Assign unique IDs: FN-001..003, SP-001..093, TRG-001..008, VW-001..003
fn_list = sorted(db_objs["IF"], key=lambda x: x["name"])
sp_list = sorted(db_objs["P"], key=lambda x: x["name"])
tr_list = sorted(db_objs["TR"], key=lambda x: x["name"])
vw_list = sorted(db_objs["V"], key=lambda x: x["name"])

id_map = {}
for idx, x in enumerate(fn_list, 1):
    x["code"] = f"FN-{idx:03d}"
    id_map[x["name"]] = x["code"]
for idx, x in enumerate(sp_list, 1):
    x["code"] = f"SP-{idx:03d}"
    id_map[x["name"]] = x["code"]
for idx, x in enumerate(tr_list, 1):
    x["code"] = f"TRG-{idx:03d}"
    id_map[x["name"]] = x["code"]
for idx, x in enumerate(vw_list, 1):
    x["code"] = f"VW-{idx:03d}"
    id_map[x["name"]] = x["code"]

# 5. Load call_graph.json
cg = json.load(open(os.path.join(BASE, "call_graph.json"), encoding="utf-8"))

# Build reverse map SP -> GUI files
sp_to_gui = {}
for gui_file, info in cg["gui_usage"].items():
    for sp in info["sps"]:
        sp_to_gui.setdefault(sp, []).append(gui_file)
# Add XuatMauTkbHocVien.cs -> sp_ThoiKhoaBieu_MauHocVien explicitly verified
sp_to_gui.setdefault("sp_ThoiKhoaBieu_MauHocVien", []).append("XuatMauTkbHocVien.cs")

master = {
    "tables": tables,
    "columns": columns,
    "fks": fks,
    "checks": checks,
    "indexes": indexes,
    "functions": fn_list,
    "procedures": sp_list,
    "triggers": tr_list,
    "views": vw_list,
    "id_map": id_map,
    "params": params,
    "trg_events": trg_events,
    "deps": deps,
    "definitions": definitions,
    "call_graph": cg,
    "sp_to_gui": {k: sorted(set(v)) for k, v in sp_to_gui.items()}
}

with open(os.path.join(BASE, "master_inventory.json"), "w", encoding="utf-8") as f:
    json.dump(master, f, ensure_ascii=False, indent=2)

print(f"Master inventory built: {len(tables)} tables, {len(fn_list)} FNs, {len(sp_list)} SPs, {len(tr_list)} TRGs, {len(vw_list)} VWs.")
