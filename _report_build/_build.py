# -*- coding: utf-8 -*-
"""Build the BIT internship report .docx from the content modules."""

import os, sys
sys.stdout.reconfigure(encoding="utf-8")

from docx import Document
from docx.shared import Pt, Inches, RGBColor, Emu
from docx.enum.text import WD_ALIGN_PARAGRAPH, WD_LINE_SPACING
from docx.enum.section import WD_SECTION
from docx.enum.table import WD_TABLE_ALIGNMENT
from docx.oxml.ns import qn
from docx.oxml import OxmlElement
from PIL import Image

import _content1, _content2, _content3, _content4

SHOTS = r"E:\Project1\WebApplication3\_report_shots"
OUT = os.environ.get("REPORT_OUT") or r"E:\Project1\WebApplication3\DharmaPatro_BIT_Internship_Report.docx"

SERIF = "Times New Roman"
MONO = "Consolas"
HEADER_TEXT = "DharmaPatro \u2014 Internship Report | " + _content1.STUDENT
GREY = RGBColor(0x80, 0x80, 0x80)
BODY_W = 6.27  # inches of usable width

# --------------------------------------------------------------------------
# low level xml helpers
# --------------------------------------------------------------------------

def _el(tag, **attrs):
    e = OxmlElement(tag)
    for k, v in attrs.items():
        e.set(qn(k), v)
    return e


def shade(element, fill):
    """Apply shading to a paragraph or table cell properties element."""
    pr = element.get_or_add_pPr() if element.tag.endswith('}p') else element
    pr.append(_el('w:shd', **{'w:val': 'clear', 'w:color': 'auto', 'w:fill': fill}))


def shade_cell(cell, fill):
    tcPr = cell._tc.get_or_add_tcPr()
    tcPr.append(_el('w:shd', **{'w:val': 'clear', 'w:color': 'auto', 'w:fill': fill}))


def para_shade(p, fill):
    pPr = p._p.get_or_add_pPr()
    pPr.append(_el('w:shd', **{'w:val': 'clear', 'w:color': 'auto', 'w:fill': fill}))


def para_border(p, color="D0D0D0", sz="6"):
    pPr = p._p.get_or_add_pPr()
    bdr = OxmlElement('w:pBdr')
    for side in ('top', 'left', 'bottom', 'right'):
        bdr.append(_el('w:' + side, **{'w:val': 'single', 'w:sz': sz,
                                       'w:space': '6', 'w:color': color}))
    pPr.append(bdr)


def repeat_header(row):
    trPr = row._tr.get_or_add_trPr()
    trPr.append(_el('w:tblHeader', **{'w:val': 'true'}))


def field(paragraph, instr, placeholder="1"):
    r = paragraph.add_run()
    r._r.append(_el('w:fldChar', **{'w:fldCharType': 'begin'}))
    r2 = paragraph.add_run()
    it = OxmlElement('w:instrText')
    it.set(qn('xml:space'), 'preserve')
    it.text = instr
    r2._r.append(it)
    r3 = paragraph.add_run()
    r3._r.append(_el('w:fldChar', **{'w:fldCharType': 'separate'}))
    r4 = paragraph.add_run(placeholder)
    r5 = paragraph.add_run()
    r5._r.append(_el('w:fldChar', **{'w:fldCharType': 'end'}))
    return [r, r2, r3, r4, r5]


def set_pgnum(section, fmt=None, start=None):
    sectPr = section._sectPr
    existing = sectPr.find(qn('w:pgNumType'))
    if existing is not None:
        sectPr.remove(existing)
    attrs = {}
    if fmt:
        attrs['w:fmt'] = fmt
    if start is not None:
        attrs['w:start'] = str(start)
    if attrs:
        sectPr.append(_el('w:pgNumType', **attrs))


# --------------------------------------------------------------------------
# styles
# --------------------------------------------------------------------------

def style_font(style, name=SERIF, size=None, bold=None, italic=None, color=None):
    f = style.font
    f.name = name
    if size is not None:
        f.size = Pt(size)
    if bold is not None:
        f.bold = bold
    if italic is not None:
        f.italic = italic
    if color is not None:
        f.color.rgb = color
    rpr = style.element.get_or_add_rPr()
    rf = rpr.find(qn('w:rFonts'))
    if rf is None:
        rf = OxmlElement('w:rFonts')
        rpr.append(rf)
    for a in ('w:ascii', 'w:hAnsi', 'w:cs', 'w:eastAsia'):
        rf.set(qn(a), name)


def build_styles(doc):
    st = doc.styles

    n = st['Normal']
    style_font(n, SERIF, 12)
    pf = n.paragraph_format
    pf.line_spacing = 1.5
    pf.space_before = Pt(6)
    pf.space_after = Pt(6)
    pf.alignment = WD_ALIGN_PARAGRAPH.JUSTIFY

    h1 = st['Heading 1']
    style_font(h1, SERIF, 16, bold=True, color=RGBColor(0, 0, 0))
    h1.paragraph_format.alignment = WD_ALIGN_PARAGRAPH.CENTER
    h1.paragraph_format.space_before = Pt(0)
    h1.paragraph_format.space_after = Pt(18)
    h1.paragraph_format.line_spacing = 1.0
    h1.paragraph_format.keep_with_next = True

    h2 = st['Heading 2']
    style_font(h2, SERIF, 14, bold=True, color=RGBColor(0, 0, 0))
    h2.paragraph_format.alignment = WD_ALIGN_PARAGRAPH.LEFT
    h2.paragraph_format.space_before = Pt(14)
    h2.paragraph_format.space_after = Pt(6)
    h2.paragraph_format.line_spacing = 1.0
    h2.paragraph_format.keep_with_next = True

    h3 = st['Heading 3']
    style_font(h3, SERIF, 12, bold=True, italic=True, color=RGBColor(0, 0, 0))
    h3.paragraph_format.alignment = WD_ALIGN_PARAGRAPH.LEFT
    h3.paragraph_format.space_before = Pt(12)
    h3.paragraph_format.space_after = Pt(6)
    h3.paragraph_format.line_spacing = 1.0
    h3.paragraph_format.keep_with_next = True

    lb = st['List Bullet']
    style_font(lb, SERIF, 12)
    lb.paragraph_format.line_spacing = 1.5
    lb.paragraph_format.space_before = Pt(4)
    lb.paragraph_format.space_after = Pt(4)
    lb.paragraph_format.alignment = WD_ALIGN_PARAGRAPH.JUSTIFY

    def new(name, base='Normal'):
        try:
            s = st.add_style(name, 1)  # WD_STYLE_TYPE.PARAGRAPH
        except Exception:
            s = st[name]
        s.base_style = st[base]
        return s

    fc = new('Figure Caption')
    style_font(fc, SERIF, 10.5, bold=True, italic=False)
    fc.paragraph_format.alignment = WD_ALIGN_PARAGRAPH.CENTER
    fc.paragraph_format.line_spacing = 1.0
    fc.paragraph_format.space_before = Pt(4)
    fc.paragraph_format.space_after = Pt(12)
    fc.paragraph_format.keep_with_next = False

    tc = new('Table Caption')
    style_font(tc, SERIF, 10.5, bold=True)
    tc.paragraph_format.alignment = WD_ALIGN_PARAGRAPH.LEFT
    tc.paragraph_format.line_spacing = 1.0
    tc.paragraph_format.space_before = Pt(12)
    tc.paragraph_format.space_after = Pt(4)
    tc.paragraph_format.keep_with_next = True

    tb = new('TableBody')
    style_font(tb, SERIF, 10)
    tb.paragraph_format.line_spacing = 1.0
    tb.paragraph_format.space_before = Pt(2)
    tb.paragraph_format.space_after = Pt(2)
    tb.paragraph_format.alignment = WD_ALIGN_PARAGRAPH.LEFT

    th = new('TableHead')
    style_font(th, SERIF, 10, bold=True)
    th.paragraph_format.line_spacing = 1.0
    th.paragraph_format.space_before = Pt(2)
    th.paragraph_format.space_after = Pt(2)
    th.paragraph_format.alignment = WD_ALIGN_PARAGRAPH.LEFT

    cb = new('CodeBlock')
    style_font(cb, MONO, 7.5)
    cb.paragraph_format.line_spacing = 1.0
    cb.paragraph_format.space_before = Pt(0)
    cb.paragraph_format.space_after = Pt(0)
    cb.paragraph_format.alignment = WD_ALIGN_PARAGRAPH.LEFT

    rf = new('RefItem')
    style_font(rf, SERIF, 12)
    rf.paragraph_format.line_spacing = 1.5
    rf.paragraph_format.space_before = Pt(4)
    rf.paragraph_format.space_after = Pt(4)
    rf.paragraph_format.left_indent = Inches(0.5)
    rf.paragraph_format.first_line_indent = Inches(-0.5)
    rf.paragraph_format.alignment = WD_ALIGN_PARAGRAPH.LEFT

    return st


# --------------------------------------------------------------------------
# block writers
# --------------------------------------------------------------------------

class Builder:
    def __init__(self, doc):
        self.doc = doc
        self.pending_break = False
        self.fig_no = 0
        self.figures = []

    def _p(self, text, style=None, align=None, size=None, bold=None, italic=None,
           before=None, after=None, color=None, font=None):
        p = self.doc.add_paragraph(style=style) if style else self.doc.add_paragraph()
        if text:
            r = p.add_run(text)
            if font:
                r.font.name = font
            if size is not None:
                r.font.size = Pt(size)
            if bold is not None:
                r.font.bold = bold
            if italic is not None:
                r.font.italic = italic
            if color is not None:
                r.font.color.rgb = color
        if align is not None:
            p.alignment = align
        if before is not None:
            p.paragraph_format.space_before = Pt(before)
        if after is not None:
            p.paragraph_format.space_after = Pt(after)
        if self.pending_break:
            p.paragraph_format.page_break_before = True
            self.pending_break = False
        return p

    def write(self, kind, payload):
        if kind == "newpage":
            self.pending_break = True
            return

        if kind == "cover_title":
            self._p(payload, align=WD_ALIGN_PARAGRAPH.CENTER, size=28, bold=True,
                    before=150, after=6)
        elif kind == "cover_sub":
            self._p(payload, align=WD_ALIGN_PARAGRAPH.CENTER, size=12.5, bold=True,
                    before=0, after=6)
        elif kind == "cover_small":
            self._p(payload, align=WD_ALIGN_PARAGRAPH.CENTER, size=12, before=0, after=4)
        elif kind == "cover_name":
            self._p(payload, align=WD_ALIGN_PARAGRAPH.CENTER, size=16, bold=True,
                    before=12, after=4)
        elif kind == "cover_decl":
            self._p(payload, align=WD_ALIGN_PARAGRAPH.CENTER, size=11.5, bold=True,
                    before=6, after=8)
        elif kind == "cover_gap":
            self._p("", align=WD_ALIGN_PARAGRAPH.CENTER, before=24, after=24)

        elif kind == "inner_title":
            self._p(payload, align=WD_ALIGN_PARAGRAPH.CENTER, size=15, bold=True,
                    before=40, after=14)
        elif kind == "inner_center":
            self._p(payload, align=WD_ALIGN_PARAGRAPH.CENTER, size=12.5, before=0, after=4)
        elif kind == "inner_center_b":
            self._p(payload, align=WD_ALIGN_PARAGRAPH.CENTER, size=12.5, bold=True,
                    before=6, after=6)
        elif kind == "inner_gap":
            self._p("", align=WD_ALIGN_PARAGRAPH.CENTER, before=20, after=20)
        elif kind == "inner_table":
            self._plain_two_col(payload["rows"], widths=(1.9, 4.37), bordered=True,
                                size=11, first_bold=True)

        elif kind == "sig_gap":
            self._p("", before=30, after=10)
        elif kind == "sig_block":
            for i, line in enumerate(payload.split("\n")):
                self._p(line, align=WD_ALIGN_PARAGRAPH.LEFT, size=12,
                        bold=(i == 0), before=0, after=2)
        elif kind == "sig_pair":
            self._sig_pair(payload)
        elif kind == "cert_table":
            self._plain_two_col(payload["rows"], widths=(3.13, 3.14), bordered=False,
                                size=11, first_bold=False, centered=True)

        elif kind == "h1":
            self._p(payload, style="Heading 1")
        elif kind == "h1_nolist":
            self._p(payload, align=WD_ALIGN_PARAGRAPH.CENTER, size=16, bold=True,
                    before=0, after=18)
        elif kind == "h2":
            self._p(payload, style="Heading 2")
        elif kind == "h3":
            self._p(payload, style="Heading 3")
        elif kind == "p":
            self._p(payload)
        elif kind == "bullets":
            for b in payload:
                self._p(b, style="List Bullet")
        elif kind == "refs":
            for r in payload:
                self._p(r, style="RefItem")

        elif kind == "toc":
            p = self.doc.add_paragraph()
            p.paragraph_format.space_before = Pt(6)
            p.paragraph_format.space_after = Pt(6)
            field(p, ' TOC \\o "1-3" \\h \\z \\u ',
                  "Right-click and choose \u201cUpdate Field\u201d to build the table of contents.")
            for r in p.runs:
                r.font.size = Pt(11)
                r.font.name = SERIF
            if self.pending_break:
                p.paragraph_format.page_break_before = True
                self.pending_break = False
        elif kind == "toc_figures":
            p = self.doc.add_paragraph()
            field(p, ' TOC \\h \\z \\t "Figure Caption,1" ',
                  "Right-click and choose \u201cUpdate Field\u201d to build the list of figures.")
            for r in p.runs:
                r.font.size = Pt(11)
                r.font.name = SERIF
            if self.pending_break:
                p.paragraph_format.page_break_before = True
                self.pending_break = False
        elif kind == "toc_tables":
            p = self.doc.add_paragraph()
            field(p, ' TOC \\h \\z \\t "Table Caption,1" ',
                  "Right-click and choose \u201cUpdate Field\u201d to build the list of tables.")
            for r in p.runs:
                r.font.size = Pt(11)
                r.font.name = SERIF
            if self.pending_break:
                p.paragraph_format.page_break_before = True
                self.pending_break = False

        elif kind == "table":
            self._table(payload)
        elif kind == "plain_table":
            self._plain_table(payload)
        elif kind == "figure":
            # Collected and rendered as the screenshot gallery in Appendix B,
            # which is where the BIT template places system screenshots.
            self.figures.append(payload)
        elif kind == "figure_gallery":
            self._figure_grid(self.figures, cols=2)
        elif kind == "code":
            self._code(payload)
        else:
            raise ValueError("unknown block: " + kind)

    # ---------------- tables ----------------

    def _caption(self, text):
        p = self._p(text, style="Table Caption")
        if self.pending_break:
            p.paragraph_format.page_break_before = True
            self.pending_break = False

    def _table(self, d):
        self._caption(d["caption"])
        headers = d.get("headers")
        rows = d["rows"]
        ncols = len(rows[0]) if rows else (len(headers) if headers else 1)
        t = self.doc.add_table(rows=0, cols=ncols)
        t.style = self.doc.styles['Table Grid']
        t.alignment = WD_TABLE_ALIGNMENT.CENTER
        t.autofit = False

        widths = d.get("widths") or [BODY_W / ncols] * ncols
        scale = BODY_W / sum(widths)
        widths = [w * scale for w in widths]

        def add_row(vals, head=False):
            r = t.add_row()
            for i, v in enumerate(vals):
                c = r.cells[i]
                c.width = Inches(widths[i])
                c.text = ""
                para = c.paragraphs[0]
                para.style = self.doc.styles['TableHead' if head else 'TableBody']
                for j, line in enumerate(str(v).split("\n")):
                    if j:
                        para = c.add_paragraph()
                        para.style = self.doc.styles['TableHead' if head else 'TableBody']
                    para.add_run(line)
                if head:
                    shade_cell(c, "EFE7DC")
            return r

        if headers:
            hr = add_row(headers, head=True)
            repeat_header(hr)
        for row in rows:
            add_row(row)

        # spacing after table
        sp = self.doc.add_paragraph()
        sp.paragraph_format.space_before = Pt(0)
        sp.paragraph_format.space_after = Pt(0)
        sp.paragraph_format.line_spacing = 1.0
        for r in sp.runs:
            r.font.size = Pt(6)

    def _plain_table(self, d):
        headers = d.get("headers")
        rows = d["rows"]
        ncols = len(rows[0]) if rows else (len(headers) if headers else 1)
        t = self.doc.add_table(rows=0, cols=ncols)
        t.style = self.doc.styles['Table Grid']
        t.alignment = WD_TABLE_ALIGNMENT.CENTER
        t.autofit = False
        widths = d.get("widths") or [BODY_W / ncols] * ncols
        scale = BODY_W / sum(widths)
        widths = [w * scale for w in widths]

        def add_row(vals, head=False):
            r = t.add_row()
            for i, v in enumerate(vals):
                c = r.cells[i]
                c.width = Inches(widths[i])
                para = c.paragraphs[0]
                para.style = self.doc.styles['TableHead' if head else 'TableBody']
                para.add_run(str(v))
                if head:
                    shade_cell(c, "EFE7DC")
            return r
        if headers:
            hr = add_row(headers, head=True)
            repeat_header(hr)
        for row in rows:
            add_row(row)

    def _plain_two_col(self, rows, widths=(3.13, 3.14), bordered=False, size=11,
                       first_bold=False, centered=False):
        t = self.doc.add_table(rows=0, cols=2)
        if bordered:
            t.style = self.doc.styles['Table Grid']
        t.alignment = WD_TABLE_ALIGNMENT.CENTER
        t.autofit = False
        for row in rows:
            r = t.add_row()
            for i, v in enumerate(row):
                c = r.cells[i]
                c.width = Inches(widths[i])
                para = c.paragraphs[0]
                para.paragraph_format.line_spacing = 1.0
                para.paragraph_format.space_before = Pt(3)
                para.paragraph_format.space_after = Pt(3)
                if centered:
                    para.alignment = WD_ALIGN_PARAGRAPH.CENTER
                for j, line in enumerate(str(v).split("\n")):
                    if j:
                        para = c.add_paragraph()
                        para.paragraph_format.line_spacing = 1.0
                        if centered:
                            para.alignment = WD_ALIGN_PARAGRAPH.CENTER
                    run = para.add_run(line)
                    run.font.size = Pt(size)
                    run.font.name = SERIF
                    if first_bold and i == 0:
                        run.font.bold = True

    def _sig_pair(self, pair):
        t = self.doc.add_table(rows=1, cols=2)
        t.autofit = False
        for i, v in enumerate(pair):
            c = t.rows[0].cells[i]
            c.width = Inches(3.13)
            para = c.paragraphs[0]
            para.paragraph_format.line_spacing = 1.0
            for j, line in enumerate(v.split("\n")):
                if j:
                    para = c.add_paragraph()
                    para.paragraph_format.line_spacing = 1.0
                run = para.add_run(line)
                run.font.size = Pt(11.5)
                run.font.name = SERIF

    # ---------------- figures & code ----------------

    def _figure(self, d):
        path = os.path.join(SHOTS, d["name"] + ".png")
        im = Image.open(path)
        ratio = im.size[1] / im.size[0]
        w = float(d.get("w", 5.0))
        max_h = 7.4
        if w * ratio > max_h:
            w = max_h / ratio
        p = self.doc.add_paragraph()
        p.alignment = WD_ALIGN_PARAGRAPH.CENTER
        p.paragraph_format.space_before = Pt(10)
        p.paragraph_format.space_after = Pt(4)
        p.paragraph_format.line_spacing = 1.0
        p.paragraph_format.keep_with_next = True
        if self.pending_break:
            p.paragraph_format.page_break_before = True
            self.pending_break = False
        p.add_run().add_picture(path, width=Inches(w))
        cap = self._p(d["caption"], style="Figure Caption")

    def _figure_grid(self, figs, cols=2, cell_w=None):
        """Compact gallery: `cols` screenshots per row with captions beneath."""
        if not figs:
            return
        if self.pending_break:
            self.pending_break = False
        total = BODY_W
        colw = total / cols
        img_w = colw - 0.12
        import re as _re
        for i in range(0, len(figs), cols):
            chunk = figs[i:i + cols]
            t = self.doc.add_table(rows=1, cols=cols)
            t.autofit = False
            t.alignment = WD_TABLE_ALIGNMENT.CENTER
            row = t.rows[0]
            for j in range(cols):
                cell = row.cells[j]
                cell.width = Inches(colw)
                if j >= len(chunk):
                    continue
                idx = i + j + 1
                d = chunk[j]
                path = os.path.join(SHOTS, d["name"] + ".png")
                im = Image.open(path)
                # normalise very tall full-page captures so the grid stays compact
                W, H = im.size
                if H / W > 1.10:
                    im = im.crop((0, 0, W, int(W * 1.10)))
                    path = os.path.join(SHOTS, "_g_" + d["name"] + ".png")
                    im.save(path)
                ratio = im.size[1] / im.size[0]
                w = img_w
                max_h = 2.5
                if w * ratio > max_h:
                    w = max_h / ratio
                ip = cell.paragraphs[0]
                ip.alignment = WD_ALIGN_PARAGRAPH.CENTER
                ip.paragraph_format.line_spacing = 1.0
                ip.paragraph_format.space_before = Pt(2)
                ip.paragraph_format.space_after = Pt(2)
                ip.paragraph_format.keep_with_next = True
                ip.add_run().add_picture(path, width=Inches(w))
                cp = cell.add_paragraph(style="Figure Caption")
                cp.alignment = WD_ALIGN_PARAGRAPH.CENTER
                cp.paragraph_format.space_before = Pt(0)
                cp.paragraph_format.space_after = Pt(6)
                cp.paragraph_format.line_spacing = 1.0
                text = _re.sub(r'^Figure\s+\d+\.\d+\s*:\s*', '', d["caption"])
                run = cp.add_run("Figure 4.%d: %s" % (idx, text))
                run.font.size = Pt(8.5)
                run.font.bold = False
        sp = self.doc.add_paragraph()
        sp.paragraph_format.space_before = Pt(0)
        sp.paragraph_format.space_after = Pt(0)
        sp.paragraph_format.line_spacing = 1.0

    def _code(self, d):
        self._caption(d["caption"])
        lines = d["text"].split("\n")
        n = len(lines)
        for i, line in enumerate(lines):
            p = self.doc.add_paragraph(style="CodeBlock")
            p.add_run(line if line else " ")
            para_shade(p, "F4F4F4")
            para_border(p)
            p.paragraph_format.space_before = Pt(6 if i == 0 else 0)
            p.paragraph_format.space_after = Pt(6 if i == n - 1 else 0)
            p.paragraph_format.left_indent = Inches(0.12)
            p.paragraph_format.right_indent = Inches(0.12)
        sp = self.doc.add_paragraph()
        sp.paragraph_format.space_before = Pt(0)
        sp.paragraph_format.space_after = Pt(0)
        sp.paragraph_format.line_spacing = 1.0


# --------------------------------------------------------------------------
# main
# --------------------------------------------------------------------------

def main():
    doc = Document()
    build_styles(doc)

    # page setup: A4, template margins
    for s in doc.sections:
        s.page_width = Inches(8.27)
        s.page_height = Inches(11.69)
        s.left_margin = Inches(1.1)
        s.right_margin = Inches(0.9)
        s.top_margin = Inches(1.0)
        s.bottom_margin = Inches(1.0)
        s.header_distance = Inches(0.5)
        s.footer_distance = Inches(0.5)

    # ---- section 1: cover + inner title (no numbering) ----
    sec1 = doc.sections[0]
    sec1.different_first_page_header_footer = False

    b = Builder(doc)

    # front matter blocks = content1 up to and including the inner title page
    c1 = _content1.BLOCKS
    split = next(i for i, x in enumerate(c1) if x[0] == "newpage" and
                 c1[i + 1][0] == "h1" and c1[i + 1][1] == "RECOMMENDATION")
    # body starts at Chapter 1 (also inside content1)
    body_start = next(i for i, x in enumerate(c1)
                      if x[0] == "h1" and x[1].startswith("CHAPTER 1:"))
    for kind, payload in c1[:split]:
        b.write(kind, payload)

    # ---- section 2: front matter, roman numerals ----
    sec2 = doc.add_section(WD_SECTION.NEW_PAGE)
    sec2.page_width = Inches(8.27)
    sec2.page_height = Inches(11.69)
    sec2.left_margin = Inches(1.1)
    sec2.right_margin = Inches(0.9)
    sec2.top_margin = Inches(1.0)
    sec2.bottom_margin = Inches(1.0)
    sec2.header_distance = Inches(0.5)
    sec2.footer_distance = Inches(0.5)
    set_pgnum(sec2, fmt="lowerRoman", start=2)

    for kind, payload in c1[split:body_start]:
        b.write(kind, payload)

    # ---- section 3: body, arabic numerals ----
    sec3 = doc.add_section(WD_SECTION.NEW_PAGE)
    sec3.page_width = Inches(8.27)
    sec3.page_height = Inches(11.69)
    sec3.left_margin = Inches(1.1)
    sec3.right_margin = Inches(0.9)
    sec3.top_margin = Inches(1.0)
    sec3.bottom_margin = Inches(1.0)
    sec3.header_distance = Inches(0.5)
    sec3.footer_distance = Inches(0.5)
    set_pgnum(sec3, fmt="decimal", start=1)

    # the section break already starts a new page; drop any pending break
    b.pending_break = False

    for kind, payload in c1[body_start:]:
        b.write(kind, payload)

    for mod in (_content2, _content3, _content4):
        for kind, payload in mod.BLOCKS:
            b.write(kind, payload)

    # ---- headers and footers ----
    def set_header(section, on=True):
        hdr = section.header
        hdr.is_linked_to_previous = False
        p = hdr.paragraphs[0]
        p.text = ""
        p.alignment = WD_ALIGN_PARAGRAPH.RIGHT
        p.paragraph_format.space_after = Pt(0)
        if on:
            r = p.add_run(HEADER_TEXT)
            r.font.size = Pt(9)
            r.font.name = SERIF
            r.font.color.rgb = GREY

    def set_footer(section, numbered=True):
        ftr = section.footer
        ftr.is_linked_to_previous = False
        p = ftr.paragraphs[0]
        p.text = ""
        p.alignment = WD_ALIGN_PARAGRAPH.CENTER
        p.paragraph_format.space_before = Pt(0)
        p.paragraph_format.space_after = Pt(0)
        if numbered:
            runs = field(p, " PAGE ", "1")
            for r in runs:
                r.font.size = Pt(10)
                r.font.name = SERIF

    set_header(sec1, on=False)
    set_footer(sec1, numbered=False)
    set_header(sec2, on=True)
    set_footer(sec2, numbered=True)
    set_header(sec3, on=True)
    set_footer(sec3, numbered=True)

    # core properties
    cp = doc.core_properties
    cp.title = "DharmaPatro \u2014 BIT Internship Report"
    cp.author = _content1.STUDENT
    cp.subject = "Bachelor of Information Technology Internship Report"

    doc.save(OUT)
    print("saved:", OUT, os.path.getsize(OUT) // 1024, "KB")


if __name__ == "__main__":
    main()
