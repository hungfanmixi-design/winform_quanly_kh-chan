from pathlib import Path

from docx import Document
from docx.enum.section import WD_SECTION_START
from docx.enum.table import WD_CELL_VERTICAL_ALIGNMENT, WD_TABLE_ALIGNMENT
from docx.enum.text import WD_ALIGN_PARAGRAPH, WD_BREAK, WD_TAB_ALIGNMENT, WD_TAB_LEADER
from docx.oxml import OxmlElement
from docx.oxml.ns import qn
from docx.shared import Cm, Pt, RGBColor


OUT = Path(__file__).resolve().parents[1] / "BaoCao_LapTrinhWindows_QuanLyKhachSan.docx"

FONT = "Times New Roman"
BLUE = RGBColor(31, 78, 121)
GRAY = RGBColor(89, 89, 89)
LIGHT_BLUE = "D9EAF7"
LIGHT_GRAY = "F2F2F2"
CONTENT_WIDTH_CM = 16.0


def set_run(run, size=13, bold=None, italic=None, color=None):
    run.font.name = FONT
    run._element.rPr.rFonts.set(qn("w:ascii"), FONT)
    run._element.rPr.rFonts.set(qn("w:hAnsi"), FONT)
    run._element.rPr.rFonts.set(qn("w:cs"), FONT)
    run.font.size = Pt(size)
    if bold is not None:
        run.bold = bold
    if italic is not None:
        run.italic = italic
    if color is not None:
        run.font.color.rgb = color


def style_paragraph(paragraph, size=13, bold=None, italic=None, align=None, first_line=False, after=6, before=0):
    paragraph.paragraph_format.space_before = Pt(before)
    paragraph.paragraph_format.space_after = Pt(after)
    paragraph.paragraph_format.line_spacing = 1.3
    if first_line:
        paragraph.paragraph_format.first_line_indent = Cm(1)
    if align is not None:
        paragraph.alignment = align
    for run in paragraph.runs:
        set_run(run, size=size, bold=bold, italic=italic)


def add_para(doc, text="", size=13, bold=None, italic=None, align=None, first_line=True, after=6, before=0):
    p = doc.add_paragraph()
    if text:
        r = p.add_run(text)
        set_run(r, size=size, bold=bold, italic=italic)
    style_paragraph(p, size=size, bold=bold, italic=italic, align=align, first_line=first_line, after=after, before=before)
    return p


def add_center(doc, text, size=13, bold=False, after=6, before=0):
    return add_para(doc, text, size=size, bold=bold, align=WD_ALIGN_PARAGRAPH.CENTER, first_line=False, after=after, before=before)


def add_heading(doc, text, level=1):
    style = f"Heading {level}"
    p = doc.add_paragraph(style=style)
    r = p.add_run(text)
    if level == 1:
        set_run(r, 16, bold=True, color=BLUE)
        p.paragraph_format.space_before = Pt(12)
        p.paragraph_format.space_after = Pt(8)
    elif level == 2:
        set_run(r, 14, bold=True, color=BLUE)
        p.paragraph_format.space_before = Pt(10)
        p.paragraph_format.space_after = Pt(6)
    else:
        set_run(r, 13, bold=True, italic=True, color=RGBColor(31, 78, 121))
        p.paragraph_format.space_before = Pt(8)
        p.paragraph_format.space_after = Pt(4)
    p.paragraph_format.line_spacing = 1.2
    return p


def add_page_number(paragraph):
    paragraph.alignment = WD_ALIGN_PARAGRAPH.CENTER
    paragraph.add_run("Trang ")
    for run in paragraph.runs:
        set_run(run, size=11)
    run = paragraph.add_run()
    fld_begin = OxmlElement("w:fldChar")
    fld_begin.set(qn("w:fldCharType"), "begin")
    instr = OxmlElement("w:instrText")
    instr.set(qn("xml:space"), "preserve")
    instr.text = "PAGE"
    fld_end = OxmlElement("w:fldChar")
    fld_end.set(qn("w:fldCharType"), "end")
    run._r.append(fld_begin)
    run._r.append(instr)
    run._r.append(fld_end)
    set_run(run, size=11)


def set_cell_shading(cell, fill):
    tc_pr = cell._tc.get_or_add_tcPr()
    shd = tc_pr.find(qn("w:shd"))
    if shd is None:
        shd = OxmlElement("w:shd")
        tc_pr.append(shd)
    shd.set(qn("w:fill"), fill)


def set_cell_margins(cell, top=100, start=120, bottom=100, end=120):
    tc_pr = cell._tc.get_or_add_tcPr()
    tc_mar = tc_pr.find(qn("w:tcMar"))
    if tc_mar is None:
        tc_mar = OxmlElement("w:tcMar")
        tc_pr.append(tc_mar)
    for m, w in [("top", top), ("start", start), ("bottom", bottom), ("end", end)]:
        node = tc_mar.find(qn(f"w:{m}"))
        if node is None:
            node = OxmlElement(f"w:{m}")
            tc_mar.append(node)
        node.set(qn("w:w"), str(w))
        node.set(qn("w:type"), "dxa")


def cm_to_dxa(value):
    return int(value / 2.54 * 1440)


def set_table_geometry(table, widths_cm):
    widths = [cm_to_dxa(w) for w in widths_cm]
    table.alignment = WD_TABLE_ALIGNMENT.CENTER
    tbl = table._tbl
    tbl_pr = tbl.tblPr
    tbl_w = tbl_pr.find(qn("w:tblW"))
    if tbl_w is None:
        tbl_w = OxmlElement("w:tblW")
        tbl_pr.append(tbl_w)
    tbl_w.set(qn("w:type"), "dxa")
    tbl_w.set(qn("w:w"), str(sum(widths)))

    tbl_layout = tbl_pr.find(qn("w:tblLayout"))
    if tbl_layout is None:
        tbl_layout = OxmlElement("w:tblLayout")
        tbl_pr.append(tbl_layout)
    tbl_layout.set(qn("w:type"), "fixed")

    existing_grid = tbl.find(qn("w:tblGrid"))
    if existing_grid is not None:
        tbl.remove(existing_grid)
    grid = OxmlElement("w:tblGrid")
    for width in widths:
        col = OxmlElement("w:gridCol")
        col.set(qn("w:w"), str(width))
        grid.append(col)
    tbl.insert(1, grid)

    for row in table.rows:
        for idx, cell in enumerate(row.cells):
            cell.width = Cm(widths_cm[idx])
            tc_pr = cell._tc.get_or_add_tcPr()
            tc_w = tc_pr.find(qn("w:tcW"))
            if tc_w is None:
                tc_w = OxmlElement("w:tcW")
                tc_pr.append(tc_w)
            tc_w.set(qn("w:type"), "dxa")
            tc_w.set(qn("w:w"), str(widths[idx]))
            set_cell_margins(cell)
            cell.vertical_alignment = WD_CELL_VERTICAL_ALIGNMENT.CENTER


def set_table_borders(table, color="7F7F7F"):
    tbl_pr = table._tbl.tblPr
    borders = tbl_pr.find(qn("w:tblBorders"))
    if borders is None:
        borders = OxmlElement("w:tblBorders")
        tbl_pr.append(borders)
    for edge in ["top", "left", "bottom", "right", "insideH", "insideV"]:
        tag = f"w:{edge}"
        node = borders.find(qn(tag))
        if node is None:
            node = OxmlElement(tag)
            borders.append(node)
        node.set(qn("w:val"), "single")
        node.set(qn("w:sz"), "6")
        node.set(qn("w:space"), "0")
        node.set(qn("w:color"), color)


def format_cell(cell, text=None, bold=False, italic=False, size=12, align=WD_ALIGN_PARAGRAPH.LEFT, fill=None):
    if text is not None:
        cell.text = text
    if fill:
        set_cell_shading(cell, fill)
    for p in cell.paragraphs:
        p.alignment = align
        p.paragraph_format.space_after = Pt(0)
        p.paragraph_format.line_spacing = 1.15
        for run in p.runs:
            set_run(run, size=size, bold=bold, italic=italic)


def add_table(doc, headers, rows, widths_cm, font_size=11):
    table = doc.add_table(rows=1, cols=len(headers))
    set_table_geometry(table, widths_cm)
    set_table_borders(table)
    for i, header in enumerate(headers):
        format_cell(table.rows[0].cells[i], header, bold=True, size=font_size, align=WD_ALIGN_PARAGRAPH.CENTER, fill=LIGHT_BLUE)
    for row_data in rows:
        cells = table.add_row().cells
        for i, value in enumerate(row_data):
            align = WD_ALIGN_PARAGRAPH.CENTER if i == 0 or len(str(value)) <= 14 else WD_ALIGN_PARAGRAPH.LEFT
            format_cell(cells[i], str(value), size=font_size, align=align)
    add_para(doc, "", after=4, first_line=False)
    return table


def add_toc_line(doc, title, page, level=0):
    p = doc.add_paragraph()
    p.paragraph_format.left_indent = Cm(level * 0.7)
    p.paragraph_format.tab_stops.add_tab_stop(Cm(15.8), WD_TAB_ALIGNMENT.RIGHT, WD_TAB_LEADER.DOTS)
    r = p.add_run(title)
    set_run(r, size=12, bold=(level == 0))
    r2 = p.add_run(f"\t{page}")
    set_run(r2, size=12)
    p.paragraph_format.space_after = Pt(2)
    p.paragraph_format.line_spacing = 1.15


def add_caption(doc, text):
    p = add_para(doc, text, size=12, italic=True, align=WD_ALIGN_PARAGRAPH.CENTER, first_line=False, after=8, before=2)
    return p


def add_figure_placeholder(doc, caption, height_lines=8):
    table = doc.add_table(rows=1, cols=1)
    set_table_geometry(table, [CONTENT_WIDTH_CM])
    set_table_borders(table, color="A6A6A6")
    cell = table.cell(0, 0)
    set_cell_shading(cell, "F7F9FB")
    cell.vertical_alignment = WD_CELL_VERTICAL_ALIGNMENT.CENTER
    cell.text = ""
    for _ in range(max(1, height_lines // 2)):
        p = cell.add_paragraph()
        p.paragraph_format.space_after = Pt(0)
    p = cell.add_paragraph()
    p.alignment = WD_ALIGN_PARAGRAPH.CENTER
    r = p.add_run("VỊ TRÍ CHÈN ẢNH MINH HỌA\n")
    set_run(r, size=12, bold=True, color=GRAY)
    r2 = p.add_run(caption)
    set_run(r2, size=11, italic=True, color=GRAY)
    for _ in range(max(1, height_lines // 2)):
        p2 = cell.add_paragraph()
        p2.paragraph_format.space_after = Pt(0)
    add_caption(doc, caption)


def add_bullets(doc, items):
    for item in items:
        p = doc.add_paragraph(style="List Bullet")
        r = p.add_run(item)
        set_run(r, size=13)
        p.paragraph_format.space_after = Pt(3)
        p.paragraph_format.line_spacing = 1.25


def add_numbers(doc, items):
    for item in items:
        p = doc.add_paragraph(style="List Number")
        r = p.add_run(item)
        set_run(r, size=13)
        p.paragraph_format.space_after = Pt(3)
        p.paragraph_format.line_spacing = 1.25


def configure_doc(doc):
    section = doc.sections[0]
    section.page_width = Cm(21)
    section.page_height = Cm(29.7)
    section.top_margin = Cm(2)
    section.bottom_margin = Cm(2)
    section.left_margin = Cm(3)
    section.right_margin = Cm(2)
    section.header_distance = Cm(1.2)
    section.footer_distance = Cm(1.2)
    section.different_first_page_header_footer = True

    styles = doc.styles
    normal = styles["Normal"]
    normal.font.name = FONT
    normal._element.rPr.rFonts.set(qn("w:ascii"), FONT)
    normal._element.rPr.rFonts.set(qn("w:hAnsi"), FONT)
    normal._element.rPr.rFonts.set(qn("w:cs"), FONT)
    normal.font.size = Pt(13)
    normal.paragraph_format.line_spacing = 1.3
    normal.paragraph_format.space_after = Pt(6)

    footer = section.footer.paragraphs[0]
    add_page_number(footer)


def build_cover(doc):
    add_center(doc, "TRƯỜNG ĐẠI HỌC THỦ DẦU MỘT", size=14, bold=True, after=2)
    add_center(doc, "VIỆN CÔNG NGHỆ SỐ", size=14, bold=True, after=28)
    add_center(doc, "BÁO CÁO ĐỒ ÁN MÔN HỌC", size=17, bold=True, after=6)
    add_center(doc, "LẬP TRÌNH WINDOWS", size=17, bold=True, after=34)
    add_center(doc, "Đề tài", size=14, bold=True, after=4)
    add_center(doc, "XÂY DỰNG PHẦN MỀM QUẢN LÝ KHÁCH SẠN", size=18, bold=True, after=4)
    add_center(doc, "ARULA HOTEL", size=18, bold=True, after=34)
    add_center(doc, "Giảng viên hướng dẫn: ThS. Nguyễn Hữu Vĩnh", size=13, bold=False, after=22)
    add_center(doc, "Sinh viên thực hiện", size=13, bold=True, after=6)
    rows = [
        ["1", "Nguyễn Văn Hùng", "2324802010234"],
        ["2", "Phan Anh Khoa", "2324802010260"],
        ["3", "Lâm Hoàng Đông", "2324802010018"],
    ]
    table = add_table(doc, ["STT", "Họ và tên", "Mã sinh viên"], rows, [1.5, 9.0, 5.5], font_size=12)
    for row in table.rows:
        for cell in row.cells:
            for p in cell.paragraphs:
                p.alignment = WD_ALIGN_PARAGRAPH.CENTER
    add_center(doc, "Nhóm lớp: D23CNTT02", size=13, after=42)
    add_center(doc, "Thành phố Hồ Chí Minh, 05/2026", size=13, after=0)
    doc.add_page_break()


def build_front_matter(doc):
    add_heading(doc, "LỜI CẢM ƠN", 1)
    add_para(
        doc,
        "Nhóm chúng em xin chân thành cảm ơn giảng viên hướng dẫn đã định hướng, góp ý và hỗ trợ trong quá trình thực hiện đồ án môn Lập trình Windows. "
        "Nhờ quá trình phân tích yêu cầu, thiết kế giao diện và cài đặt chức năng trên nền tảng Windows Forms, nhóm có cơ hội củng cố kiến thức lập trình C#, làm việc với cơ sở dữ liệu SQL Server và hoàn thiện quy trình xây dựng phần mềm quản lý trong thực tế.",
    )
    add_para(
        doc,
        "Báo cáo này được thực hiện dựa trên project WinForms quản lý khách sạn đang có trong thư mục làm việc. Các hình minh họa giao diện sẽ được bổ sung sau bằng ảnh chụp màn hình thực tế của ứng dụng.",
    )
    doc.add_page_break()

    add_heading(doc, "MỤC LỤC", 1)
    toc = [
        ("MỞ ĐẦU", "1", 0),
        ("CHƯƠNG 1. TỔNG QUAN", "3", 0),
        ("Khảo sát hiện trạng", "3", 1),
        ("Mô tả bài toán", "4", 1),
        ("Xác định yêu cầu", "5", 1),
        ("Yêu cầu phi chức năng", "7", 1),
        ("CHƯƠNG 2. CƠ SỞ LÝ THUYẾT", "8", 0),
        ("Công nghệ sử dụng", "8", 1),
        ("CHƯƠNG 3. PHÂN TÍCH VÀ THIẾT KẾ HỆ THỐNG", "12", 0),
        ("Tác nhân và Use Case", "12", 1),
        ("Thiết kế kiến trúc", "16", 1),
        ("Thiết kế cơ sở dữ liệu", "18", 1),
        ("CHƯƠNG 4. CÀI ĐẶT VÀ KIỂM THỬ", "23", 0),
        ("Cài đặt chương trình", "23", 1),
        ("Giao diện chương trình", "25", 1),
        ("Kiểm thử", "30", 1),
        ("KẾT LUẬN", "33", 0),
        ("TÀI LIỆU THAM KHẢO", "34", 0),
    ]
    for title, page, level in toc:
        add_toc_line(doc, title, page, level)
    add_para(doc, "Ghi chú: số trang trong mục lục có thể cập nhật lại sau khi chèn đầy đủ ảnh giao diện.", size=11, italic=True, first_line=False)
    doc.add_page_break()

    add_heading(doc, "DANH MỤC HÌNH", 1)
    figures = [
        "Hình 2.1. Logo/công nghệ Windows Forms",
        "Hình 2.2. Logo/công nghệ SQL Server",
        "Hình 3.1. Use Case tổng quát của hệ thống",
        "Hình 3.2. Sơ đồ kiến trúc phần mềm",
        "Hình 3.3. Sơ đồ quan hệ cơ sở dữ liệu",
        "Hình 4.1. Giao diện đăng nhập",
        "Hình 4.2. Giao diện dashboard hóa đơn",
        "Hình 4.3. Giao diện quản lý phòng",
        "Hình 4.4. Giao diện quản lý khách hàng",
        "Hình 4.5. Giao diện quản lý dịch vụ",
        "Hình 4.6. Giao diện báo cáo thống kê",
        "Hình 4.7. Giao diện cài đặt thông tin khách sạn",
    ]
    for i, title in enumerate(figures, start=1):
        add_toc_line(doc, title, str(i + 7), 0)
    doc.add_page_break()

    add_heading(doc, "DANH MỤC BẢNG", 1)
    tables = [
        "Bảng 1.1. Danh sách yêu cầu chức năng",
        "Bảng 1.2. Đối tượng sử dụng hệ thống",
        "Bảng 2.1. Công nghệ sử dụng trong project",
        "Bảng 3.1. Danh sách Use Case chính",
        "Bảng 3.2. Mô tả các bảng trong cơ sở dữ liệu",
        "Bảng 3.3. Mô tả các thành phần chương trình",
        "Bảng 4.1. Kịch bản kiểm thử chức năng",
    ]
    for i, title in enumerate(tables, start=1):
        add_toc_line(doc, title, str(i + 5), 0)
    doc.add_page_break()


def build_intro(doc):
    add_heading(doc, "MỞ ĐẦU", 1)
    add_para(
        doc,
        "Trong hoạt động kinh doanh khách sạn, việc quản lý thông tin phòng, khách hàng, dịch vụ phát sinh, hóa đơn và thanh toán là các nghiệp vụ diễn ra thường xuyên. "
        "Nếu các thông tin này chỉ được ghi chép thủ công bằng sổ hoặc bảng tính rời rạc, nhân viên dễ gặp sai sót khi cập nhật trạng thái phòng, tính tiền phòng, cộng dịch vụ, kiểm tra hóa đơn chưa thanh toán hoặc tổng hợp doanh thu theo thời gian.",
    )
    add_para(
        doc,
        "Đề tài “Xây dựng phần mềm quản lý khách sạn ARULA Hotel” được thực hiện trong môn Lập trình Windows nhằm xây dựng một ứng dụng desktop chạy trên Windows, sử dụng C# Windows Forms làm giao diện và SQL Server làm nơi lưu trữ dữ liệu. "
        "Ứng dụng tập trung vào các nghiệp vụ vận hành cơ bản của lễ tân và quản lý như đăng nhập, lập hóa đơn thuê phòng, thêm dịch vụ, tính tổng tiền, thanh toán, in hoặc xuất PDF hóa đơn, quản lý phòng, quản lý khách hàng, quản lý dịch vụ, báo cáo doanh thu và cấu hình thông tin khách sạn.",
    )
    add_para(
        doc,
        "Mục tiêu của đồ án là tạo ra một phần mềm có giao diện trực quan, dữ liệu được lưu trữ tập trung, có cơ chế kiểm tra nghiệp vụ và hỗ trợ bảo vệ các trường dữ liệu nhạy cảm. "
        "Thông qua project này, nhóm vận dụng kiến thức về thiết kế giao diện Windows Forms, lập trình hướng đối tượng, thao tác dữ liệu bằng ADO.NET, tổ chức repository, xử lý giao dịch và kiểm thử các luồng chức năng chính.",
    )
    add_heading(doc, "Phạm vi thực hiện", 2)
    add_bullets(
        doc,
        [
            "Phát triển ứng dụng desktop phục vụ nội bộ khách sạn, chủ yếu cho quản lý và nhân viên lễ tân.",
            "Quản lý danh mục phòng, loại phòng, khách hàng, dịch vụ, hóa đơn và thanh toán.",
            "Tự động khởi tạo cơ sở dữ liệu mẫu khi chưa tồn tại và cho phép cấu hình chuỗi kết nối bằng biến môi trường.",
            "Chưa triển khai đặt phòng trực tuyến cho khách hàng cuối, phân quyền chi tiết theo từng màn hình và đồng bộ nhiều chi nhánh.",
        ],
    )
    add_heading(doc, "Cấu trúc báo cáo", 2)
    add_numbers(
        doc,
        [
            "Chương 1 trình bày tổng quan, hiện trạng quản lý khách sạn và yêu cầu của hệ thống.",
            "Chương 2 trình bày cơ sở lý thuyết và các công nghệ được sử dụng.",
            "Chương 3 phân tích Use Case, kiến trúc chương trình và thiết kế cơ sở dữ liệu.",
            "Chương 4 trình bày phần cài đặt, các giao diện chính và kịch bản kiểm thử.",
        ],
    )
    doc.add_page_break()


def build_chapter_1(doc):
    add_heading(doc, "CHƯƠNG 1. TỔNG QUAN", 1)
    add_heading(doc, "1.1. Khảo sát hiện trạng", 2)
    add_para(
        doc,
        "Nhiều khách sạn quy mô nhỏ và vừa vẫn xử lý các nghiệp vụ vận hành bằng cách ghi chú thủ công, gọi điện xác nhận, dùng file Excel hoặc phần mềm không đồng bộ. "
        "Các phương thức này có ưu điểm là dễ bắt đầu nhưng không phù hợp khi số lượng phòng, khách hàng và hóa đơn tăng lên. Dữ liệu phân tán làm cho việc kiểm tra phòng trống, tra cứu lịch sử khách, tổng hợp dịch vụ phát sinh và đối soát thanh toán mất nhiều thời gian.",
    )
    add_para(
        doc,
        "Trong bối cảnh đó, một ứng dụng Windows Forms chạy cục bộ tại máy lễ tân là lựa chọn phù hợp cho mô hình triển khai đơn giản: cài đặt nhanh, thao tác bằng chuột và bàn phím quen thuộc, không phụ thuộc trình duyệt, đồng thời kết nối trực tiếp tới SQL Server để đảm bảo dữ liệu được quản lý tập trung.",
    )
    add_heading(doc, "1.2. Mô tả bài toán", 2)
    add_para(
        doc,
        "Bài toán đặt ra là xây dựng phần mềm giúp khách sạn ARULA quản lý phòng và hóa đơn thuê phòng. Nhân viên đăng nhập vào hệ thống, chọn khách hàng, chọn phòng, nhập ngày nhận/trả phòng, thêm các dịch vụ phát sinh, nhập phụ thu/giảm giá/VAT và thực hiện thanh toán. "
        "Khi hóa đơn được lưu hoặc thanh toán, hệ thống phải tự động cập nhật trạng thái phòng để tránh sử dụng trùng phòng, đồng thời lưu lịch sử thanh toán phục vụ báo cáo doanh thu.",
    )
    add_para(
        doc,
        "Dữ liệu chính của hệ thống gồm nhân viên, khách hàng, loại phòng, phòng, dịch vụ, hóa đơn, chi tiết hóa đơn, thanh toán và cài đặt khách sạn. "
        "Các thông tin nhạy cảm như số điện thoại, CCCD và địa chỉ khách hàng được mã hóa khi lưu xuống cơ sở dữ liệu, trong khi mật khẩu nhân viên được kiểm tra bằng mã băm SHA-256.",
    )
    add_heading(doc, "1.3. Đối tượng sử dụng", 2)
    rows = [
        ["Quản lý", "Theo dõi doanh thu, cấu hình thông tin khách sạn, quản lý danh mục phòng, khách hàng và dịch vụ."],
        ["Nhân viên/lễ tân", "Lập hóa đơn, thêm dịch vụ, thanh toán, in hoặc xuất PDF hóa đơn cho khách."],
        ["Khách hàng", "Không đăng nhập trực tiếp vào phần mềm; thông tin được nhân viên nhập và quản lý trong cơ sở dữ liệu."],
    ]
    add_table(doc, ["Tác nhân", "Vai trò trong hệ thống"], rows, [4.0, 12.0])
    add_caption(doc, "Bảng 1.2. Đối tượng sử dụng hệ thống")

    add_heading(doc, "1.4. Xác định yêu cầu", 2)
    rows = [
        ["F01", "Đăng nhập", "Nhân viên nhập tài khoản, mật khẩu; hệ thống kiểm tra trạng thái hoạt động và mở dashboard nếu hợp lệ."],
        ["F02", "Quản lý phòng", "Thêm, sửa, xóa, tìm kiếm và lọc phòng theo trạng thái; liên kết phòng với loại phòng và giá phòng."],
        ["F03", "Quản lý khách hàng", "Lưu thông tin họ tên, số điện thoại, CCCD, địa chỉ và loại khách; kiểm tra trùng dữ liệu quan trọng."],
        ["F04", "Quản lý dịch vụ", "Thêm, sửa, xóa dịch vụ kèm đơn giá; dùng dữ liệu này để tính chi tiết hóa đơn."],
        ["F05", "Lập hóa đơn", "Tạo mã hóa đơn, chọn khách, phòng, ngày nhận/trả, số đêm, phụ thu, giảm giá và VAT."],
        ["F06", "Chi tiết dịch vụ", "Thêm hoặc xóa dịch vụ trong hóa đơn, nhập số lượng và tự động tính thành tiền."],
        ["F07", "Thanh toán", "Kiểm tra tiền khách đưa, tính tiền thừa, ghi nhận phương thức thanh toán và khóa hóa đơn đã thanh toán."],
        ["F08", "In/xuất hóa đơn", "Xem trước bản in hóa đơn và xuất hóa đơn thành file PDF."],
        ["F09", "Báo cáo", "Tổng hợp doanh thu, số hóa đơn đã/chưa thanh toán, dịch vụ dùng nhiều và phòng có doanh thu cao."],
        ["F10", "Cài đặt", "Cập nhật tên khách sạn, địa chỉ, số điện thoại, logo và VAT mặc định."],
    ]
    add_table(doc, ["Mã", "Chức năng", "Mô tả"], rows, [1.5, 4.0, 10.5], font_size=10)
    add_caption(doc, "Bảng 1.1. Danh sách yêu cầu chức năng")

    add_heading(doc, "1.5. Yêu cầu phi chức năng", 2)
    add_bullets(
        doc,
        [
            "Tính ổn định: thao tác lưu, xóa và thanh toán hóa đơn được xử lý trong transaction để giảm rủi ro sai lệch dữ liệu.",
            "Tính bảo mật: mật khẩu lưu theo dạng băm; thông tin nhạy cảm của khách hàng được mã hóa bằng DPAPI theo tài khoản Windows.",
            "Tính dễ dùng: giao diện sử dụng bố cục dashboard, card, DataGridView, ComboBox và các nút thao tác rõ ràng.",
            "Tính mở rộng: lớp HotelRepository gom các thao tác dữ liệu, giúp giao diện không phụ thuộc trực tiếp vào câu lệnh SQL.",
            "Tính bảo trì: các model dữ liệu được tách riêng trong HotelModels.cs, theme giao diện được gom trong UITheme.cs và Controls.cs.",
        ],
    )
    doc.add_page_break()


def build_chapter_2(doc):
    add_heading(doc, "CHƯƠNG 2. CƠ SỞ LÝ THUYẾT", 1)
    add_heading(doc, "2.1. Công nghệ sử dụng", 2)
    rows = [
        ["C#/.NET 9", "Ngôn ngữ và nền tảng chạy ứng dụng Windows desktop.", "TargetFramework: net9.0-windows"],
        ["Windows Forms", "Xây dựng giao diện người dùng dạng form, control, panel, grid, dialog và print preview.", "UseWindowsForms=true"],
        ["SQL Server", "Lưu trữ dữ liệu nghiệp vụ tập trung cho khách sạn.", "Database: HotelInvoiceDb"],
        ["Microsoft.Data.SqlClient", "Kết nối và thực thi câu lệnh SQL từ C#.", "Package version 6.0.2"],
        ["ProtectedData/DPAPI", "Mã hóa dữ liệu nhạy cảm theo tài khoản Windows hiện tại.", "System.Security.Cryptography.ProtectedData"],
        ["GDI+/Printing", "Vẽ giao diện tùy biến, in hóa đơn và render nội dung hóa đơn.", "System.Drawing, PrintDocument"],
    ]
    add_table(doc, ["Công nghệ", "Vai trò", "Ghi chú trong project"], rows, [4.0, 7.5, 4.5], font_size=10)
    add_caption(doc, "Bảng 2.1. Công nghệ sử dụng trong project")
    add_figure_placeholder(doc, "Hình 2.1. Logo/công nghệ Windows Forms", height_lines=6)
    add_figure_placeholder(doc, "Hình 2.2. Logo/công nghệ SQL Server", height_lines=6)

    add_heading(doc, "2.2. Windows Forms và lập trình sự kiện", 2)
    add_para(
        doc,
        "Windows Forms là thư viện giao diện desktop của .NET, trong đó mỗi màn hình được xây dựng từ Form hoặc UserControl. "
        "Các thao tác của người dùng như nhập liệu, chọn dòng dữ liệu, bấm nút, thay đổi ngày hoặc thay đổi số lượng được xử lý qua sự kiện. "
        "Trong project, LoginForm xử lý đăng nhập, InvoiceDashboardForm xử lý nghiệp vụ hóa đơn, còn các form trong ManagementForms.cs xử lý quản lý phòng, khách hàng, dịch vụ, báo cáo và cài đặt.",
    )
    add_para(
        doc,
        "Điểm đáng chú ý là giao diện không chỉ dùng control mặc định mà còn có các control tự vẽ như RoundedPanel, RoundButton, DashboardCard và RoundedImageView. "
        "Các thành phần này giúp giao diện hiện đại hơn, thống nhất màu sắc, bo góc, trạng thái nút và vùng hiển thị thông tin.",
    )
    add_heading(doc, "2.3. SQL Server và truy cập dữ liệu", 2)
    add_para(
        doc,
        "Ứng dụng dùng SQL Server để lưu dữ liệu. Lớp HotelDatabase có nhiệm vụ khởi tạo database nếu chưa tồn tại, tạo các bảng cần thiết, seed dữ liệu mẫu và mở kết nối. "
        "Lớp HotelRepository cung cấp các phương thức như GetCustomers, SaveCustomer, GetRooms, SaveRoom, SaveInvoice, PayInvoice và GetReport. Cách tổ chức này giúp tách phần giao diện khỏi phần truy cập dữ liệu.",
    )
    add_para(
        doc,
        "Khi thực hiện các nghiệp vụ có nhiều bước như lưu hóa đơn, xóa hóa đơn hoặc thanh toán, repository dùng transaction. Nếu một bước bị lỗi, toàn bộ thay đổi được rollback để giữ tính toàn vẹn dữ liệu.",
    )
    add_heading(doc, "2.4. Bảo mật dữ liệu", 2)
    add_para(
        doc,
        "Dữ liệu khách hàng có thể chứa thông tin nhạy cảm như số điện thoại, CCCD và địa chỉ. Project sử dụng lớp SensitiveDataProtector để mã hóa các chuỗi này bằng ProtectedData.Protect và giải mã bằng ProtectedData.Unprotect. "
        "Cơ chế này gắn với tài khoản Windows hiện tại, phù hợp với ứng dụng nội bộ chạy tại máy cố định của khách sạn.",
    )
    add_para(
        doc,
        "Mật khẩu nhân viên được lưu với tiền tố sha256. Khi người dùng đăng nhập, hệ thống so sánh mật khẩu nhập vào với giá trị băm trong cơ sở dữ liệu. "
        "Các tài khoản mẫu ban đầu gồm admin và nv, cùng dùng mật khẩu mặc định 123456 để phục vụ kiểm thử.",
    )
    doc.add_page_break()


def build_chapter_3(doc):
    add_heading(doc, "CHƯƠNG 3. PHÂN TÍCH VÀ THIẾT KẾ HỆ THỐNG", 1)
    add_heading(doc, "3.1. Tác nhân và Use Case", 2)
    add_para(
        doc,
        "Hệ thống tập trung vào hai nhóm người dùng nội bộ: quản lý và nhân viên/lễ tân. Quản lý có nhu cầu xem báo cáo, cấu hình thông tin khách sạn và kiểm soát danh mục dữ liệu. "
        "Nhân viên/lễ tân là người thao tác thường xuyên với hóa đơn, dịch vụ, thanh toán và in chứng từ cho khách.",
    )
    rows = [
        ["UC01", "Đăng nhập", "Quản lý, nhân viên", "Xác thực tài khoản, mật khẩu và trạng thái hoạt động."],
        ["UC02", "Quản lý phòng", "Quản lý", "Thêm/sửa/xóa phòng, cập nhật loại phòng và trạng thái."],
        ["UC03", "Quản lý khách hàng", "Quản lý, nhân viên", "Lưu thông tin khách và tra cứu khi lập hóa đơn."],
        ["UC04", "Quản lý dịch vụ", "Quản lý", "Cập nhật danh mục dịch vụ và đơn giá."],
        ["UC05", "Lập hóa đơn thuê phòng", "Nhân viên", "Tạo hóa đơn, chọn phòng, khách, ngày nhận/trả và tính tiền phòng."],
        ["UC06", "Thêm dịch vụ vào hóa đơn", "Nhân viên", "Chọn dịch vụ, nhập số lượng, tính thành tiền dịch vụ."],
        ["UC07", "Thanh toán hóa đơn", "Nhân viên", "Ghi nhận tiền khách đưa, tiền thừa, phương thức thanh toán và khóa hóa đơn."],
        ["UC08", "In/xuất PDF hóa đơn", "Nhân viên", "Tạo bản in hoặc file PDF phục vụ giao dịch với khách."],
        ["UC09", "Xem báo cáo", "Quản lý", "Tổng hợp doanh thu, số hóa đơn và chỉ số nghiệp vụ theo khoảng ngày."],
        ["UC10", "Cấu hình khách sạn", "Quản lý", "Cập nhật tên, địa chỉ, số điện thoại, logo và VAT mặc định."],
    ]
    add_table(doc, ["Mã", "Use Case", "Tác nhân", "Mục tiêu"], rows, [1.5, 4.2, 3.5, 6.8], font_size=10)
    add_caption(doc, "Bảng 3.1. Danh sách Use Case chính")
    add_figure_placeholder(doc, "Hình 3.1. Use Case tổng quát của hệ thống", height_lines=10)

    add_heading(doc, "3.2. Luồng nghiệp vụ chính", 2)
    add_heading(doc, "3.2.1. Luồng lập và thanh toán hóa đơn", 3)
    add_numbers(
        doc,
        [
            "Nhân viên đăng nhập vào hệ thống bằng tài khoản được cấp.",
            "Hệ thống tải danh sách khách hàng, phòng, dịch vụ và cấu hình khách sạn.",
            "Nhân viên tạo hóa đơn mới, chọn khách hàng, chọn phòng và nhập ngày nhận/trả phòng.",
            "Hệ thống tính số đêm, tiền phòng và trạng thái phòng liên quan.",
            "Nhân viên thêm dịch vụ phát sinh, nhập phụ thu, giảm giá và VAT.",
            "Hệ thống tính tổng thanh toán, kiểm tra dữ liệu và lưu hóa đơn.",
            "Khi khách thanh toán, hệ thống kiểm tra tiền khách đưa, ghi nhận thanh toán, cập nhật hóa đơn sang đã thanh toán và giải phóng/cập nhật trạng thái phòng.",
            "Nhân viên in hóa đơn hoặc xuất PDF để lưu trữ.",
        ],
    )
    add_heading(doc, "3.2.2. Các ràng buộc nghiệp vụ", 3)
    add_bullets(
        doc,
        [
            "Không cho sửa hoặc xóa hóa đơn đã thanh toán.",
            "Không cho thanh toán nếu tiền khách đưa nhỏ hơn tổng tiền cần trả.",
            "Không cho xóa phòng đang có hóa đơn chưa thanh toán.",
            "Không cho trùng số điện thoại hoặc CCCD khách hàng sau khi giải mã dữ liệu.",
            "Không cho trùng tên dịch vụ trong danh mục dịch vụ.",
            "Trạng thái phòng được tính lại sau khi lưu, xóa hoặc thanh toán hóa đơn.",
        ],
    )

    add_heading(doc, "3.3. Thiết kế kiến trúc", 2)
    add_para(
        doc,
        "Project được tổ chức theo hướng tách các nhóm trách nhiệm chính: giao diện, model dữ liệu, repository truy cập dữ liệu, bảo mật và tiện ích giao diện. "
        "Cách tổ chức này chưa phải kiến trúc nhiều tầng hoàn chỉnh như ứng dụng enterprise, nhưng đủ rõ để giảm phụ thuộc giữa form và câu lệnh SQL.",
    )
    add_figure_placeholder(doc, "Hình 3.2. Sơ đồ kiến trúc phần mềm", height_lines=9)
    rows = [
        ["Program.cs", "Điểm khởi động ứng dụng, cấu hình xử lý lỗi toàn cục và gọi HotelDatabase.EnsureCreated()."],
        ["LoginForm.cs", "Màn hình đăng nhập, kiểm tra tài khoản và mở InvoiceDashboardForm sau khi xác thực thành công."],
        ["InvoiceDashboardForm.cs", "Màn hình nghiệp vụ chính: lập hóa đơn, thêm dịch vụ, thanh toán, in và xuất PDF."],
        ["ManagementForms.cs", "Các form quản lý phòng, khách hàng, dịch vụ, báo cáo và cài đặt."],
        ["HotelRepository.cs", "Lớp truy cập dữ liệu, tạo schema, seed dữ liệu, CRUD, transaction, báo cáo và kiểm tra nghiệp vụ."],
        ["HotelModels.cs", "Các lớp dữ liệu như NhanVienInfo, KhachHangInfo, RoomInfo, DichVuInfo, InvoiceInfo, ReportSummaryInfo."],
        ["SensitiveDataProtector.cs", "Mã hóa và giải mã thông tin nhạy cảm bằng DPAPI."],
        ["UITheme.cs, Controls.cs", "Định nghĩa màu sắc, font, button, card, panel và control tự vẽ."],
    ]
    add_table(doc, ["Thành phần", "Vai trò"], rows, [4.8, 11.2], font_size=10)
    add_caption(doc, "Bảng 3.3. Mô tả các thành phần chương trình")

    add_heading(doc, "3.4. Thiết kế cơ sở dữ liệu", 2)
    add_para(
        doc,
        "Cơ sở dữ liệu của hệ thống là HotelInvoiceDb. Khi không có biến môi trường HOTEL_DB_CONNECTION, ứng dụng dùng SQL Server Express tại .\\SQLEXPRESS. "
        "Khi khởi động, chương trình tự tạo database và các bảng nếu chưa tồn tại, sau đó thêm dữ liệu mẫu cho nhân viên, loại phòng, phòng, khách hàng, dịch vụ và cấu hình khách sạn.",
    )
    add_figure_placeholder(doc, "Hình 3.3. Sơ đồ quan hệ cơ sở dữ liệu", height_lines=10)
    rows = [
        ["NhanVien", "MaNhanVien, TaiKhoan, MatKhau, HoTen, VaiTro, SoDienThoai, IsActive", "Lưu tài khoản đăng nhập và vai trò nhân viên."],
        ["KhachHang", "MaKhachHang, HoTen, SoDienThoai, CCCD, DiaChi, LoaiKhach", "Lưu hồ sơ khách hàng; các trường nhạy cảm được mã hóa."],
        ["LoaiPhong", "MaLoaiPhong, TenLoaiPhong, GiaPhong", "Phân loại phòng và giá cơ bản theo đêm."],
        ["Phong", "MaPhong, SoPhong, MaLoaiPhong, TrangThai", "Quản lý phòng, liên kết với LoaiPhong."],
        ["DichVu", "MaDichVu, TenDichVu, DonGia", "Danh mục dịch vụ phát sinh trong hóa đơn."],
        ["HoaDon", "MaHoaDon, MaKhachHang, MaPhong, MaNhanVien, NgayLap, NgayNhanPhong, NgayTraPhong, SoDem, các trường tiền, TrangThai", "Lưu thông tin thuê phòng và tổng thanh toán."],
        ["ChiTietHoaDon", "MaChiTiet, MaHoaDon, MaDichVu, TenDichVu, SoLuong, DonGia, ThanhTien", "Lưu các dịch vụ được dùng trong từng hóa đơn."],
        ["ThanhToan", "MaThanhToan, MaHoaDon, NgayThanhToan, SoTien, TienKhachDua, TienThua, PhuongThuc", "Lưu thông tin thanh toán sau khi hóa đơn được trả tiền."],
        ["CaiDat", "Id, TenKhachSan, DiaChi, SoDienThoai, LogoPath, VATMacDinh", "Lưu cấu hình chung của khách sạn."],
    ]
    add_table(doc, ["Bảng", "Thuộc tính chính", "Ý nghĩa"], rows, [3.0, 7.3, 5.7], font_size=9)
    add_caption(doc, "Bảng 3.2. Mô tả các bảng trong cơ sở dữ liệu")

    add_heading(doc, "3.5. Công thức tính tiền", 2)
    add_para(
        doc,
        "Số đêm được xác định dựa trên ngày nhận phòng và ngày trả phòng. Tiền phòng bằng số đêm nhân với giá phòng theo loại phòng. "
        "Tiền dịch vụ bằng tổng số lượng nhân đơn giá của từng dòng chi tiết. Tổng trước VAT bằng tiền phòng cộng tiền dịch vụ và phụ thu, sau đó trừ giảm giá. Tiền VAT bằng tổng trước VAT nhân phần trăm VAT. Tổng thanh toán bằng tổng trước VAT cộng tiền VAT.",
    )
    add_para(
        doc,
        "Khi khách thanh toán, hệ thống yêu cầu tiền khách đưa phải lớn hơn hoặc bằng tổng thanh toán. Tiền thừa được tính bằng tiền khách đưa trừ tổng thanh toán. Sau khi thanh toán thành công, hóa đơn được chuyển sang trạng thái Đã thanh toán và một bản ghi tương ứng được thêm vào bảng ThanhToan.",
    )
    doc.add_page_break()


def build_chapter_4(doc):
    add_heading(doc, "CHƯƠNG 4. CÀI ĐẶT VÀ KIỂM THỬ", 1)
    add_heading(doc, "4.1. Môi trường cài đặt", 2)
    add_bullets(
        doc,
        [
            "Hệ điều hành: Windows 10/11.",
            "IDE khuyến nghị: Visual Studio 2022 hoặc phiên bản hỗ trợ .NET 9.",
            "Framework: .NET 9.0 Windows, Windows Forms.",
            "Hệ quản trị cơ sở dữ liệu: SQL Server Express hoặc SQL Server tương thích.",
            "Package NuGet: Microsoft.Data.SqlClient 6.0.2 và System.Security.Cryptography.ProtectedData 9.0.4.",
        ],
    )
    add_heading(doc, "4.2. Cài đặt chương trình", 2)
    add_numbers(
        doc,
        [
            "Mở project HotelManager.csproj trong Visual Studio.",
            "Khôi phục các package NuGet được khai báo trong project.",
            "Đảm bảo SQL Server Express đang chạy tại .\\SQLEXPRESS hoặc cấu hình biến môi trường HOTEL_DB_CONNECTION.",
            "Chạy ứng dụng; chương trình tự gọi HotelDatabase.EnsureCreated() để tạo database HotelInvoiceDb nếu chưa tồn tại.",
            "Đăng nhập bằng tài khoản mẫu admin/123456 hoặc nv/123456 để kiểm thử.",
        ],
    )
    add_heading(doc, "4.3. Các giao diện chính", 2)
    add_para(
        doc,
        "Các ảnh bên dưới đang được để sẵn vị trí. Sau khi chạy project và chụp màn hình, chỉ cần thay từng khung bằng ảnh giao diện tương ứng để hoàn thiện báo cáo.",
    )
    add_figure_placeholder(doc, "Hình 4.1. Giao diện đăng nhập", height_lines=9)
    add_para(
        doc,
        "Màn hình đăng nhập sử dụng logo, ảnh nền khách sạn và thẻ đăng nhập đặt bên phải. Người dùng nhập tài khoản và mật khẩu; nếu đúng, hệ thống lưu phiên đăng nhập vào AppSession và mở dashboard hóa đơn.",
    )
    add_figure_placeholder(doc, "Hình 4.2. Giao diện dashboard hóa đơn", height_lines=9)
    add_para(
        doc,
        "Dashboard hóa đơn là màn hình nghiệp vụ trung tâm. Màn hình gồm danh sách hóa đơn, vùng nhập thông tin hóa đơn, vùng chọn dịch vụ, khối tổng hợp tiền và thanh công cụ thao tác như tạo mới, lưu, sửa, xóa, thanh toán, in, xuất PDF và làm mới.",
    )
    add_figure_placeholder(doc, "Hình 4.3. Giao diện quản lý phòng", height_lines=8)
    add_para(
        doc,
        "Giao diện quản lý phòng cho phép tìm kiếm, lọc theo trạng thái, hiển thị danh sách phòng dạng card và cập nhật số phòng, loại phòng, giá phòng, trạng thái phòng.",
    )
    add_figure_placeholder(doc, "Hình 4.4. Giao diện quản lý khách hàng", height_lines=8)
    add_para(
        doc,
        "Giao diện quản lý khách hàng cho phép lưu hồ sơ khách, tìm kiếm và cập nhật thông tin liên hệ. Các trường nhạy cảm được mã hóa trước khi lưu xuống database.",
    )
    add_figure_placeholder(doc, "Hình 4.5. Giao diện quản lý dịch vụ", height_lines=8)
    add_para(
        doc,
        "Giao diện quản lý dịch vụ dùng để cập nhật danh mục dịch vụ phát sinh như minibar, giặt ủi, ăn sáng hoặc phụ thu trả phòng muộn. Các dịch vụ này được dùng trực tiếp khi lập chi tiết hóa đơn.",
    )
    add_figure_placeholder(doc, "Hình 4.6. Giao diện báo cáo thống kê", height_lines=8)
    add_para(
        doc,
        "Báo cáo thống kê nhận khoảng ngày và truy vấn dữ liệu hóa đơn để hiển thị doanh thu, số hóa đơn đã thanh toán, số hóa đơn chưa thanh toán, dịch vụ dùng nhiều nhất và phòng có doanh thu cao nhất.",
    )
    add_figure_placeholder(doc, "Hình 4.7. Giao diện cài đặt thông tin khách sạn", height_lines=8)
    add_para(
        doc,
        "Giao diện cài đặt cho phép cập nhật tên khách sạn, địa chỉ, số điện thoại, đường dẫn logo và VAT mặc định. Các thông tin này được dùng khi lập hóa đơn và xuất chứng từ.",
    )

    add_heading(doc, "4.4. Kiểm thử chức năng", 2)
    rows = [
        ["TC01", "Đăng nhập đúng tài khoản admin/123456", "Mở dashboard hóa đơn", "Đạt"],
        ["TC02", "Đăng nhập sai mật khẩu", "Hiển thị thông báo không hợp lệ", "Đạt"],
        ["TC03", "Tạo hóa đơn mới, chọn khách và phòng", "Sinh mã hóa đơn và tính tiền phòng", "Đạt"],
        ["TC04", "Thêm dịch vụ minibar số lượng 2", "Dòng chi tiết có thành tiền bằng 2 x đơn giá", "Đạt"],
        ["TC05", "Thanh toán khi tiền khách đưa nhỏ hơn tổng tiền", "Không cho thanh toán và báo lỗi", "Đạt"],
        ["TC06", "Thanh toán hợp lệ", "Cập nhật hóa đơn đã thanh toán, tạo bản ghi ThanhToan", "Đạt"],
        ["TC07", "Xóa hóa đơn đã thanh toán", "Không cho xóa", "Đạt"],
        ["TC08", "Lưu khách hàng trùng số điện thoại", "Cảnh báo dữ liệu đã tồn tại", "Đạt"],
        ["TC09", "Xem báo cáo theo khoảng ngày", "Hiển thị doanh thu và chỉ số thống kê", "Đạt"],
        ["TC10", "Xuất PDF hóa đơn", "Tạo file PDF theo mã hóa đơn", "Đạt"],
    ]
    add_table(doc, ["Mã", "Kịch bản", "Kết quả mong đợi", "Kết quả"], rows, [1.5, 6.3, 6.7, 1.5], font_size=10)
    add_caption(doc, "Bảng 4.1. Kịch bản kiểm thử chức năng")

    add_heading(doc, "4.5. Đánh giá kết quả", 2)
    add_para(
        doc,
        "Project đã cài đặt được các chức năng chính của phần mềm quản lý khách sạn: đăng nhập, quản lý danh mục, lập hóa đơn, thêm dịch vụ, tính tổng thanh toán, thanh toán, in/xuất hóa đơn, báo cáo và cài đặt thông tin khách sạn. "
        "Ứng dụng có giao diện desktop tương đối hoàn chỉnh, dữ liệu được lưu trong SQL Server và các thao tác quan trọng được kiểm tra nghiệp vụ trước khi ghi dữ liệu.",
    )
    add_para(
        doc,
        "Một số điểm có thể tiếp tục cải tiến là chuẩn hóa mã nguồn theo mô hình nhiều tầng rõ hơn, bổ sung phân quyền chi tiết theo vai trò, thêm chức năng đặt phòng trước, thêm biểu đồ doanh thu, sao lưu/khôi phục database và đóng gói bộ cài đặt cho người dùng cuối.",
    )
    doc.add_page_break()


def build_conclusion(doc):
    add_heading(doc, "KẾT LUẬN", 1)
    add_para(
        doc,
        "Thông qua đồ án môn Lập trình Windows, nhóm đã xây dựng được một ứng dụng WinForms quản lý khách sạn dựa trên C#, .NET 9 và SQL Server. "
        "Phần mềm đáp ứng các nghiệp vụ cốt lõi như quản lý phòng, khách hàng, dịch vụ, hóa đơn, thanh toán, báo cáo và cấu hình thông tin khách sạn.",
    )
    add_para(
        doc,
        "Về mặt kỹ thuật, project giúp nhóm thực hành thiết kế giao diện desktop, lập trình sự kiện, tổ chức model dữ liệu, truy cập SQL Server bằng Microsoft.Data.SqlClient, xử lý transaction, mã hóa dữ liệu nhạy cảm và tạo chứng từ in/PDF. "
        "Kết quả đạt được cho thấy ứng dụng có thể dùng làm nền tảng để phát triển thành phần mềm quản lý khách sạn hoàn chỉnh hơn trong tương lai.",
    )
    add_heading(doc, "Hướng phát triển", 2)
    add_bullets(
        doc,
        [
            "Bổ sung module đặt phòng trước và lịch phòng theo ngày.",
            "Xây dựng phân quyền chi tiết giữa quản lý, lễ tân và nhân viên dịch vụ.",
            "Thêm biểu đồ doanh thu, xuất báo cáo Excel và lọc theo loại phòng/dịch vụ.",
            "Tối ưu bảo mật mật khẩu bằng thuật toán có salt như PBKDF2/BCrypt thay cho SHA-256 đơn thuần.",
            "Đóng gói ứng dụng, tạo quy trình backup/restore database và tài liệu hướng dẫn sử dụng.",
        ],
    )
    doc.add_page_break()

    add_heading(doc, "TÀI LIỆU THAM KHẢO", 1)
    refs = [
        "Microsoft Learn, Windows Forms documentation.",
        "Microsoft Learn, .NET 9 documentation.",
        "Microsoft Learn, Microsoft.Data.SqlClient documentation.",
        "Microsoft Learn, SQL Server documentation.",
        "Tài liệu môn học Lập trình Windows.",
        "Mã nguồn project HotelManager trong thư mục D:\\windowform\\winform_quanly_kháchan.",
    ]
    add_numbers(doc, refs)


def main():
    doc = Document()
    configure_doc(doc)
    build_cover(doc)
    build_front_matter(doc)
    build_intro(doc)
    build_chapter_1(doc)
    build_chapter_2(doc)
    build_chapter_3(doc)
    build_chapter_4(doc)
    build_conclusion(doc)
    doc.save(OUT)
    print(OUT)


if __name__ == "__main__":
    main()
