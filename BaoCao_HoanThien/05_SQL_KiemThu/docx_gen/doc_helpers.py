import os
from docx import Document
from docx.shared import Cm, Pt, RGBColor
from docx.enum.text import WD_ALIGN_PARAGRAPH, WD_LINE_SPACING
from docx.enum.table import WD_TABLE_ALIGNMENT, WD_ALIGN_VERTICAL
from docx.oxml import parse_xml
from docx.oxml.ns import qn, nsdecls
from PIL import Image
from pygments import lex
from pygments.lexers import TransactSqlLexer
from pygments.token import Token

BLACK = RGBColor(0, 0, 0)
SSMS_BLUE = RGBColor(0, 0, 255)      # #0000FF Keywords & Types
SSMS_MAGENTA = RGBColor(255, 0, 255) # #FF00FF System Functions
SSMS_RED = RGBColor(255, 0, 0)       # #FF0000 Strings
SSMS_GREEN = RGBColor(0, 128, 0)     # #008000 Comments

TSQL_LEXER = TransactSqlLexer()
SYS_FUNCS = {
    "COUNT", "SUM", "AVG", "MAX", "MIN", "GETDATE", "SYSDATETIME", "YEAR", "MONTH", "DAY",
    "DATEDIFF", "DATEADD", "DATEPART", "ISNULL", "NULLIF", "COALESCE", "LEN", "ROUND",
    "ROW_NUMBER", "RANK", "DENSE_RANK", "LAG", "LEAD", "CAST", "CONVERT", "STRING_AGG",
    "SCOPE_IDENTITY", "OBJECT_ID", "DB_NAME", "SUSER_SNAME", "ORIGINAL_LOGIN", "NEWID",
    "LEFT", "RIGHT", "SUBSTRING", "REPLACE", "LTRIM", "RTRIM", "UPPER", "LOWER"
}

def apply_a4_margins(sec):
    sec.page_width = Cm(21.0)
    sec.page_height = Cm(29.7)
    sec.left_margin = Cm(3.0)
    sec.right_margin = Cm(1.5)
    sec.top_margin = Cm(2.0)
    sec.bottom_margin = Cm(2.0)
    sec.gutter = Cm(0.0)

def setup_document():
    doc = Document()
    for sec in doc.sections:
        apply_a4_margins(sec)

    normal = doc.styles["Normal"]
    normal.font.name = "Times New Roman"
    normal.font.size = Pt(13)
    normal.font.color.rgb = BLACK
    normal._element.rPr.rFonts.set(qn("w:eastAsia"), "Times New Roman")
    pf = normal.paragraph_format
    pf.line_spacing_rule = WD_LINE_SPACING.ONE_POINT_FIVE
    pf.space_before = Pt(0)
    pf.space_after = Pt(6)
    pf.first_line_indent = Cm(1.27)
    pf.alignment = WD_ALIGN_PARAGRAPH.JUSTIFY

    h1 = doc.styles["Heading 1"]
    h1.font.name = "Times New Roman"
    h1.font.size = Pt(13)
    h1.font.bold = True
    h1.font.all_caps = True
    h1.font.color.rgb = BLACK
    h1.paragraph_format.alignment = WD_ALIGN_PARAGRAPH.CENTER
    h1.paragraph_format.space_before = Pt(0)
    h1.paragraph_format.space_after = Pt(12)
    h1.paragraph_format.first_line_indent = Cm(0)
    h1.paragraph_format.line_spacing_rule = WD_LINE_SPACING.ONE_POINT_FIVE
    h1.paragraph_format.page_break_before = True
    h1.paragraph_format.keep_with_next = True

    h2 = doc.styles["Heading 2"]
    h2.font.name = "Times New Roman"
    h2.font.size = Pt(13)
    h2.font.bold = True
    h2.font.color.rgb = BLACK
    h2.paragraph_format.alignment = WD_ALIGN_PARAGRAPH.LEFT
    h2.paragraph_format.space_before = Pt(10)
    h2.paragraph_format.space_after = Pt(6)
    h2.paragraph_format.first_line_indent = Cm(0)
    h2.paragraph_format.line_spacing_rule = WD_LINE_SPACING.ONE_POINT_FIVE
    h2.paragraph_format.keep_with_next = True

    h3 = doc.styles["Heading 3"]
    h3.font.name = "Times New Roman"
    h3.font.size = Pt(13)
    h3.font.bold = True
    h3.font.color.rgb = BLACK
    h3.paragraph_format.alignment = WD_ALIGN_PARAGRAPH.LEFT
    h3.paragraph_format.space_before = Pt(6)
    h3.paragraph_format.space_after = Pt(4)
    h3.paragraph_format.first_line_indent = Cm(0)
    h3.paragraph_format.line_spacing_rule = WD_LINE_SPACING.ONE_POINT_FIVE
    h3.paragraph_format.keep_with_next = True

    h4 = doc.styles["Heading 4"]
    h4.font.name = "Times New Roman"
    h4.font.size = Pt(13)
    h4.font.bold = True
    h4.font.italic = True
    h4.font.color.rgb = BLACK
    h4.paragraph_format.alignment = WD_ALIGN_PARAGRAPH.LEFT
    h4.paragraph_format.space_before = Pt(4)
    h4.paragraph_format.space_after = Pt(4)
    h4.paragraph_format.first_line_indent = Cm(0)
    h4.paragraph_format.line_spacing_rule = WD_LINE_SPACING.ONE_POINT_FIVE
    h4.paragraph_format.keep_with_next = True

    return doc

def add_p(doc, text="", bold=False, italic=False, align=WD_ALIGN_PARAGRAPH.JUSTIFY, indent=1.27, space_after=6, keep_with_next=False):
    p = doc.add_paragraph()
    p.alignment = align
    p.paragraph_format.first_line_indent = Cm(indent)
    p.paragraph_format.space_before = Pt(0)
    p.paragraph_format.space_after = Pt(space_after)
    p.paragraph_format.line_spacing_rule = WD_LINE_SPACING.ONE_POINT_FIVE
    p.paragraph_format.keep_with_next = keep_with_next
    if text:
        r = p.add_run(text)
        r.font.name = "Times New Roman"
        r.font.size = Pt(13)
        r.font.bold = bold
        r.font.italic = italic
        r.font.color.rgb = BLACK
    return p

def add_bullet(doc, lead_bold, text):
    p = doc.add_paragraph(style="List Bullet")
    p.alignment = WD_ALIGN_PARAGRAPH.JUSTIFY
    p.paragraph_format.first_line_indent = Cm(0)
    p.paragraph_format.space_before = Pt(0)
    p.paragraph_format.space_after = Pt(4)
    p.paragraph_format.line_spacing_rule = WD_LINE_SPACING.ONE_POINT_FIVE
    if lead_bold:
        r1 = p.add_run(lead_bold)
        r1.font.name = "Times New Roman"
        r1.font.size = Pt(13)
        r1.font.bold = True
        r1.font.color.rgb = BLACK
    r2 = p.add_run(text)
    r2.font.name = "Times New Roman"
    r2.font.size = Pt(13)
    r2.font.color.rgb = BLACK
    return p

def _token_color(tok_type, tok_val):
    if tok_type in Token.Comment:
        return SSMS_GREEN
    if tok_type in Token.Literal.String:
        return SSMS_RED
    if tok_val.upper() in SYS_FUNCS and tok_type in (Token.Name.Builtin, Token.Keyword, Token.Name):
        return SSMS_MAGENTA
    if tok_type in Token.Name.Builtin:
        return SSMS_MAGENTA
    if tok_type in Token.Keyword:
        return SSMS_BLUE
    return BLACK

def add_sql_block(doc, sql_text):
    # Pure Word paragraphs with SSMS Light Theme syntax highlighting, NO borders, NO shading, NO table
    lines = sql_text.replace("\r\n", "\n").strip("\n").split("\n")
    total = len(lines)
    for idx, line in enumerate(lines):
        p = doc.add_paragraph()
        p.alignment = WD_ALIGN_PARAGRAPH.LEFT
        p.paragraph_format.first_line_indent = Cm(0)
        p.paragraph_format.space_before = Pt(4 if idx == 0 else 0)
        p.paragraph_format.space_after = Pt(6 if idx == total - 1 else 0)
        p.paragraph_format.line_spacing_rule = WD_LINE_SPACING.SINGLE
        if not line:
            r = p.add_run("")
            r.font.name = "Times New Roman"
            r.font.size = Pt(13)
            continue
        # Lex line-by-line or keep multi-line comments handled via full lexing?
        # Better: lex full sql_text once and split into lines!
    # Re-implement cleanly by lexing full sql_text once:
    for _ in range(total):
        el = doc.paragraphs[-1]._element
        el.getparent().remove(el)

    tokens = list(lex(sql_text.replace("\r\n", "\n").strip("\n"), TSQL_LEXER))
    line_tokens = [[]]
    for ttype, tval in tokens:
        parts = tval.split("\n")
        for p_i, part in enumerate(parts):
            if p_i > 0:
                line_tokens.append([])
            if part:
                line_tokens[-1].append((ttype, part))

    total = len(line_tokens)
    for idx, ltoks in enumerate(line_tokens):
        p = doc.add_paragraph()
        p.alignment = WD_ALIGN_PARAGRAPH.LEFT
        p.paragraph_format.first_line_indent = Cm(0)
        p.paragraph_format.space_before = Pt(4 if idx == 0 else 0)
        p.paragraph_format.space_after = Pt(6 if idx == total - 1 else 0)
        p.paragraph_format.line_spacing_rule = WD_LINE_SPACING.SINGLE
        if not ltoks:
            r = p.add_run("")
            r.font.name = "Times New Roman"
            r.font.size = Pt(13)
            continue
        for ttype, tval in ltoks:
            r = p.add_run(tval)
            r.font.name = "Times New Roman"
            r.font.size = Pt(13)
            r.font.color.rgb = _token_color(ttype, tval)

def add_plain_expr(doc, expr_text):
    # For Relational Algebra expressions (no frame, no gray background, left-aligned)
    lines = expr_text.replace("\r\n", "\n").strip("\n").split("\n")
    total = len(lines)
    for idx, line in enumerate(lines):
        p = doc.add_paragraph()
        p.alignment = WD_ALIGN_PARAGRAPH.LEFT
        p.paragraph_format.first_line_indent = Cm(0.5)
        p.paragraph_format.space_before = Pt(3 if idx == 0 else 0)
        p.paragraph_format.space_after = Pt(5 if idx == total - 1 else 0)
        p.paragraph_format.line_spacing_rule = WD_LINE_SPACING.SINGLE
        r = p.add_run(line)
        r.font.name = "Times New Roman"
        r.font.size = Pt(13)
        r.font.color.rgb = BLACK

def add_caption(doc, label_prefix, number_str, title_str, is_table=False):
    p = doc.add_paragraph()
    p.alignment = WD_ALIGN_PARAGRAPH.CENTER
    p.paragraph_format.first_line_indent = Cm(0)
    p.paragraph_format.space_before = Pt(4)
    p.paragraph_format.space_after = Pt(4 if is_table else 6)
    p.paragraph_format.line_spacing_rule = WD_LINE_SPACING.SINGLE
    if is_table:
        p.paragraph_format.keep_with_next = True
    r = p.add_run(f"{label_prefix} {number_str}. {title_str}")
    r.font.name = "Times New Roman"
    r.font.size = Pt(13)
    r.font.bold = True
    r.font.italic = (not is_table)
    r.font.color.rgb = BLACK
    return p

def _set_cell_margins(cell, top=60, bottom=60, left=90, right=90):
    tcPr = cell._tc.get_or_add_tcPr()
    tcMar = parse_xml(
        f'<w:tcMar {nsdecls("w")}>'
        f'<w:top w:w="{top}" w:type="dxa"/>'
        f'<w:bottom w:w="{bottom}" w:type="dxa"/>'
        f'<w:left w:w="{left}" w:type="dxa"/>'
        f'<w:right w:w="{right}" w:type="dxa"/>'
        f'</w:tcMar>'
    )
    tcPr.append(tcMar)

def add_styled_table(doc, headers, rows, col_widths_cm, caption_num=None, caption_title=None, col_aligns=None):
    # Ensure total width <= 16.5 cm
    total_w = sum(col_widths_cm)
    if total_w > 16.51:
        scale = 16.5 / total_w
        col_widths_cm = [round(w * scale, 2) for w in col_widths_cm]

    if caption_num and caption_title:
        add_caption(doc, "Bảng", caption_num, caption_title, is_table=True)

    tbl = doc.add_table(rows=1 + len(rows), cols=len(headers))
    tbl.alignment = WD_TABLE_ALIGNMENT.CENTER
    tbl.autofit = False

    # Set black borders: outer 0.75pt (sz=6), inner 0.5pt (sz=4), fixed layout
    tblPr = tbl._tbl.tblPr
    tblLayout = parse_xml(f'<w:tblLayout {nsdecls("w")} w:type="fixed"/>')
    tblBorders = parse_xml(
        f'<w:tblBorders {nsdecls("w")}>'
        '<w:top w:val="single" w:sz="6" w:space="0" w:color="000000"/>'
        '<w:left w:val="single" w:sz="6" w:space="0" w:color="000000"/>'
        '<w:bottom w:val="single" w:sz="6" w:space="0" w:color="000000"/>'
        '<w:right w:val="single" w:sz="6" w:space="0" w:color="000000"/>'
        '<w:insideH w:val="single" w:sz="4" w:space="0" w:color="000000"/>'
        '<w:insideV w:val="single" w:sz="4" w:space="0" w:color="000000"/>'
        '</w:tblBorders>'
    )
    tblPr.append(tblLayout)
    tblPr.append(tblBorders)

    # Header row: #E7E6E6, bold, centered H & V, repeat header
    hdr_row = tbl.rows[0]
    trPr = hdr_row._tr.get_or_add_trPr()
    trPr.append(parse_xml(f'<w:tblHeader {nsdecls("w")}/>'))
    trPr.append(parse_xml(f'<w:cantSplit {nsdecls("w")}/>'))
    for c_idx, h_text in enumerate(headers):
        cell = hdr_row.cells[c_idx]
        cell.width = Cm(col_widths_cm[c_idx])
        cell.vertical_alignment = WD_ALIGN_VERTICAL.CENTER
        cell._tc.get_or_add_tcPr().append(parse_xml(f'<w:shd {nsdecls("w")} w:fill="E7E6E6"/>'))
        _set_cell_margins(cell, 70, 70, 90, 90)
        p = cell.paragraphs[0]
        p.alignment = WD_ALIGN_PARAGRAPH.CENTER
        p.paragraph_format.first_line_indent = Cm(0)
        p.paragraph_format.space_before = Pt(0)
        p.paragraph_format.space_after = Pt(0)
        p.paragraph_format.line_spacing_rule = WD_LINE_SPACING.SINGLE
        r = p.add_run(h_text)
        r.font.name = "Times New Roman"
        r.font.size = Pt(13)
        r.font.bold = True
        r.font.color.rgb = BLACK

    for r_idx, row_data in enumerate(rows):
        row = tbl.rows[r_idx + 1]
        row._tr.get_or_add_trPr().append(parse_xml(f'<w:cantSplit {nsdecls("w")}/>'))
        for c_idx, val in enumerate(row_data):
            cell = row.cells[c_idx]
            cell.width = Cm(col_widths_cm[c_idx])
            cell.vertical_alignment = WD_ALIGN_VERTICAL.TOP
            _set_cell_margins(cell, 50, 50, 90, 90)
            p = cell.paragraphs[0]
            if col_aligns and c_idx < len(col_aligns):
                p.alignment = col_aligns[c_idx]
            elif c_idx == 0 and str(val).strip().isdigit():
                p.alignment = WD_ALIGN_PARAGRAPH.CENTER
            else:
                p.alignment = WD_ALIGN_PARAGRAPH.LEFT
            p.paragraph_format.first_line_indent = Cm(0)
            p.paragraph_format.space_before = Pt(0)
            p.paragraph_format.space_after = Pt(0)
            p.paragraph_format.line_spacing_rule = WD_LINE_SPACING.SINGLE
            r = p.add_run(str(val) if val is not None else "")
            r.font.name = "Times New Roman"
            r.font.size = Pt(13)
            r.font.color.rgb = BLACK

    sp = doc.add_paragraph()
    sp.paragraph_format.space_before = Pt(0)
    sp.paragraph_format.space_after = Pt(4)
    sp.paragraph_format.first_line_indent = Cm(0)
    sp.paragraph_format.line_spacing_rule = WD_LINE_SPACING.SINGLE
    return tbl

def add_figure(doc, img_path, fig_num, fig_title, max_width_cm=16.0):
    if not os.path.exists(img_path):
        add_p(doc, f"[Thiếu hình ảnh: {os.path.basename(img_path)}]", italic=True, align=WD_ALIGN_PARAGRAPH.CENTER, indent=0)
        return
    with Image.open(img_path) as im:
        w_px, h_px = im.size
    aspect = h_px / float(w_px)
    w_cm = max_width_cm
    h_cm = w_cm * aspect
    if h_cm > 19.0:
        h_cm = 19.0
        w_cm = h_cm / aspect
    p = doc.add_paragraph()
    p.alignment = WD_ALIGN_PARAGRAPH.CENTER
    p.paragraph_format.first_line_indent = Cm(0)
    p.paragraph_format.space_before = Pt(6)
    p.paragraph_format.space_after = Pt(2)
    p.paragraph_format.keep_with_next = True
    p.add_run().add_picture(img_path, width=Cm(w_cm))
    add_caption(doc, "Hình", fig_num, fig_title, is_table=False)

def add_field(paragraph, field_text):
    run = paragraph.add_run()
    run.font.name = "Times New Roman"
    run.font.size = Pt(13)
    fldChar1 = parse_xml(r'<w:fldChar %s w:fldCharType="begin"/>' % nsdecls('w'))
    instrText = parse_xml(r'<w:instrText %s xml:space="preserve"> %s </w:instrText>' % (nsdecls('w'), field_text))
    fldChar2 = parse_xml(r'<w:fldChar %s w:fldCharType="separate"/>' % nsdecls('w'))
    fldChar3 = parse_xml(r'<w:fldChar %s w:fldCharType="end"/>' % nsdecls('w'))
    run._r.append(fldChar1)
    run._r.append(instrText)
    run._r.append(fldChar2)
    run._r.append(fldChar3)

def add_page_number_footer(section):
    section.different_first_page_header_footer = False
    footer = section.footer
    footer.is_linked_to_previous = False
    p = footer.paragraphs[0]
    p.alignment = WD_ALIGN_PARAGRAPH.CENTER
    p.paragraph_format.first_line_indent = Cm(0)
    add_field(p, "PAGE")
