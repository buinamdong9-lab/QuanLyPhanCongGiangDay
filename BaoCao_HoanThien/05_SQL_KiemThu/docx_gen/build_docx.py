import os, sys, json

# Ensure parent package import works
sys.path.insert(0, os.path.dirname(os.path.dirname(os.path.abspath(__file__))))

from docx_gen.doc_helpers import setup_document
from docx_gen.sec_front import build_front_matter
from docx_gen.sec_ch1 import build_chapter1
from docx_gen.sec_ch2 import build_chapter2
from docx_gen.sec_ch3 import build_chapter3
from docx_gen.sec_ch4 import build_chapter4
from docx_gen.sec_back import build_back_matter

BASE = r"D:\QuanLiPhanCongGD\QuanLyPhanCongGiangDay\BaoCao_HoanThien"
MASTER_PATH = os.path.join(BASE, "05_SQL_KiemThu", "master_inventory.json")
OUT_DOCX = os.path.join(BASE, "Nhom8_BaoCaoCSDL_HoanChinh.docx")

def main():
    master = json.load(open(MASTER_PATH, encoding="utf-8"))
    doc = setup_document()
    build_front_matter(doc)
    build_chapter1(doc, master)
    build_chapter2(doc)
    build_chapter3(doc, master)
    build_chapter4(doc, master)
    build_back_matter(doc, master)
    doc.save(OUT_DOCX)
    print(f"Saved DOCX: {OUT_DOCX} ({os.path.getsize(OUT_DOCX)} bytes)")

if __name__ == "__main__":
    main()
