import os
from pypdf import PdfReader

PDF_PATH = r"D:\QuanLiPhanCongGD\QuanLyPhanCongGiangDay\BaoCao_HoanThien\Nhom8_BaoCaoCSDL_HoanChinh.pdf"
reader = PdfReader(PDF_PATH)
num_pages = len(reader.pages)
print(f"Total PDF pages: {num_pages}")

# Check page size of page 1 & page 2
for p_idx in [0, 1]:
    box = reader.pages[p_idx].mediabox
    print(f"Page {p_idx+1} size (pt): {float(box.width):.1f} x {float(box.height):.1f} (A4 is 595.3 x 841.9)")

blank_pages = []
error_pages = []
for i, page in enumerate(reader.pages, 1):
    txt = (page.extract_text() or "").strip()
    if len(txt) < 5:
        blank_pages.append(i)
    for err in ["Error!", "No table of contents", "No table of figures", "Bookmark not defined", "Reference source not found"]:
        if err.lower() in txt.lower():
            error_pages.append((i, err))

print(f"Blank pages (<5 chars): {blank_pages}")
print(f"Field/TOC/Ref errors: {error_pages}")

# Sample TOC, TOF, TOT text
for i in range(1, min(12, num_pages)):
    txt = (reader.pages[i].extract_text() or "").strip()
    first_line = txt.splitlines()[0] if txt else ""
    print(f"P{i+1:02d}: {first_line[:90]}")
