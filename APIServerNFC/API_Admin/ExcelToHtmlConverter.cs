using ClosedXML.Excel;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
namespace APIServerNFC.API_Admin
{


    public  class ExcelToHtmlConverter
    {
        /// <summary>
        /// Convert workbook sang HTML.
        /// </summary>
        /// <param name="headerRowCount">
        /// Số dòng đầu tiên (tính từ dòng bắt đầu render, KHÔNG tính dòng đang bị ẩn) sẽ được
        /// ghim (sticky) khi cuộn. Truyền 0 nếu không cần ghim header.
        /// </param>
        /// <param name="startRow">
        /// Số thứ tự dòng (1-based) muốn bắt đầu render, dùng để bỏ qua các dòng tiêu đề/title
        /// nằm phía trên bảng dữ liệu thực sự. Mặc định null = lấy từ RangeUsed().FirstRow()
        /// (tức render từ dòng đầu tiên có dữ liệu trong sheet).
        /// </param>

        /*
        public string ConvertToHtml(XLWorkbook workbook, string sheetName = null, int headerRowCount = 1, int? startRow = null)
        {
            var ws = sheetName != null
                ? workbook.Worksheet(sheetName)
                : workbook.Worksheets.First();

            var usedRange = ws.RangeUsed();
            if (usedRange == null)
                return "<p>Không có dữ liệu</p>";

            int firstRow = startRow ?? usedRange.FirstRow().RowNumber();
            int lastRow = usedRange.LastRow().RowNumber();
            int firstCol = usedRange.FirstColumn().ColumnNumber();
            int lastCol = usedRange.LastColumn().ColumnNumber();

            if (firstRow > lastRow)
                return "<p>Không có dữ liệu</p>"; // startRow vượt quá vùng dữ liệu thực tế

            var hiddenCols = new HashSet<int>();
            for (int c = firstCol; c <= lastCol; c++)
                if (ws.Column(c).IsHidden)
                    hiddenCols.Add(c);

            // ===== XỬ LÝ ROW GROUPING (OUTLINE) =====
            var renderRows = new List<int>();
            for (int r = firstRow; r <= lastRow; r++)
            {
                var row = ws.Row(r);
                bool manuallyHidden = row.OutlineLevel == 0 && row.IsHidden;
                if (!manuallyHidden)
                    renderRows.Add(r);
            }

            var groupStartRow = new Dictionary<int, int>();
            var groupEndRow = new Dictionary<int, int>();
            var groupLevel = new Dictionary<int, int>();
            var rowGroupIds = new Dictionary<int, List<int>>();
            var openGroups = new List<(int id, int level, int startRow)>();
            int nextGroupId = 1;
            int? lastRenderedRow = null;

            foreach (var r in renderRows)
            {
                int level = ws.Row(r).OutlineLevel;

                while (openGroups.Count > 0 && openGroups[^1].level > level)
                {
                    var g = openGroups[^1];
                    openGroups.RemoveAt(openGroups.Count - 1);
                    groupEndRow[g.id] = lastRenderedRow ?? g.startRow;
                }

                while (openGroups.Count < level)
                {
                    int newLevel = openGroups.Count + 1;
                    int id = nextGroupId++;
                    openGroups.Add((id, newLevel, r));
                    groupStartRow[id] = r;
                    groupLevel[id] = newLevel;
                }

                if (level > 0)
                    rowGroupIds[r] = openGroups.Select(g => g.id).ToList();

                lastRenderedRow = r;
            }
            while (openGroups.Count > 0)
            {
                var g = openGroups[^1];
                openGroups.RemoveAt(openGroups.Count - 1);
                groupEndRow[g.id] = lastRenderedRow ?? g.startRow;
            }

            int maxOutlineLevel = groupLevel.Count > 0 ? groupLevel.Values.Max() : 0;

            bool summaryAbove = ws.Outline.SummaryVLocation == XLOutlineSummaryVLocation.Top;
            var summaryForRow = new Dictionary<int, List<(int groupId, int level)>>();
            foreach (var id in groupStartRow.Keys)
            {
                int level = groupLevel[id];
                int start = groupStartRow[id];
                int end = groupEndRow[id];
                int summaryRow = summaryAbove ? start - 1 : end + 1;

                if (!summaryForRow.TryGetValue(summaryRow, out var list))
                {
                    list = new List<(int, int)>();
                    summaryForRow[summaryRow] = list;
                }
                list.Add((id, level));
            }
            // ===== HẾT PHẦN XỬ LÝ GROUPING =====

            // ===== XỬ LÝ FREEZE COLUMNS =====
            int frozenColCount = ws.SheetView.SplitColumn;
            double gutterWidthPx = maxOutlineLevel * 26;

            var colWidthPx = new Dictionary<int, double>();
            var colLeftPx = new Dictionary<int, double>();

            double runningLeft = gutterWidthPx;
            for (int c = firstCol; c <= lastCol; c++)
            {
                if (hiddenCols.Contains(c))
                    continue;

                double widthPx = Math.Max(ws.Column(c).Width, 0) * 7 + 5;
                colWidthPx[c] = widthPx;

                bool isFrozen = c <= frozenColCount;
                if (!isFrozen)
                    break;

                colLeftPx[c] = runningLeft;
                runningLeft += widthPx;
            }
            // ===== HẾT PHẦN XỬ LÝ FREEZE COLUMNS =====

            var sb = new StringBuilder();
            sb.Append("<table style='border-collapse:collapse;font-family:Calibri,Arial,sans-serif;'>");

            var mergedSkip = new HashSet<(int row, int col)>();

            int visibleRowIndex = 0;
            bool theadOpen = false;
            bool theadClosed = false;

            foreach (var row in renderRows)
            {
                bool isHeaderRow = headerRowCount > 0 && visibleRowIndex < headerRowCount;
                visibleRowIndex++;

                if (isHeaderRow && !theadOpen)
                {
                    sb.Append("<thead style='position:sticky;top:0;z-index:2;'>");
                    theadOpen = true;
                }
                else if (!isHeaderRow && theadOpen && !theadClosed)
                {
                    sb.Append("</thead><tbody>");
                    theadClosed = true;
                }

                bool isGroupDetailRow = rowGroupIds.TryGetValue(row, out var thisRowGroupIds);
                bool startsHidden = isGroupDetailRow;

                var trAttr = new StringBuilder();
                if (isGroupDetailRow)
                    trAttr.Append($" data-groups='{string.Join(" ", thisRowGroupIds)}'");
                if (startsHidden)
                    trAttr.Append(" style='display:none;'");

                sb.Append($"<tr{trAttr}>");

                // Gutter cột outline (+/-)
                for (int level = 1; level <= maxOutlineLevel; level++)
                {
                    int gutterLeftPx = (int)Math.Round((level - 1) * 26.0);
                    string gutterCss =
                        "box-sizing:border-box;" +
                        "padding:2px;border:1px solid #ccc;width:26px;text-align:center;vertical-align:middle;" +
                        $"position:sticky;left:{gutterLeftPx}px;z-index:{(isHeaderRow ? 4 : 2)};" +
                        "background-color:#ffffff;";

                    if (summaryForRow.TryGetValue(row, out var hosted) &&
                        hosted.FirstOrDefault(h => h.level == level) is var match && match.groupId != 0)
                    {
                        string symbol = "+";

                        sb.Append(
                            $"<td style='{gutterCss}'>" +
                            $"<button type='button' onclick=\"toggleExcelGroup(this,'{match.groupId}')\" " +
                            "style='cursor:pointer;display:inline-flex;align-items:center;justify-content:center;" +
                            "width:20px;height:20px;line-height:1;border-radius:4px;" +
                            "border:1px solid #8a8a8a;background:linear-gradient(#ffffff,#e9e9e9);" +
                            "color:#333;font-size:13px;font-weight:700;font-family:Arial,sans-serif;" +
                            "box-shadow:0 1px 1px rgba(0,0,0,0.15);user-select:none;padding:0;' " +
                            "onmouseover=\"this.style.background='linear-gradient(#ffffff,#d8d8d8)'\" " +
                            "onmouseout=\"this.style.background='linear-gradient(#ffffff,#e9e9e9)'\">" +
                            $"{symbol}</button></td>");
                    }
                    else
                    {
                        sb.Append($"<td style='{gutterCss}'></td>");
                    }
                }

                for (int col = firstCol; col <= lastCol; col++)
                {
                    if (hiddenCols.Contains(col))
                        continue;

                    if (mergedSkip.Contains((row, col)))
                        continue;

                    var cell = ws.Cell(row, col);
                    int colSpan = 1, rowSpan = 1;
                    IXLCell styleCell = cell; // Ô dùng để lấy Style (màu sắc, font)

                    if (cell.IsMerged())
                    {
                        var mergedRange = cell.MergedRange();
                        var firstCell = mergedRange.FirstCell();

                        // Luôn luôn lấy Style từ ô đại diện góc trên-trái của Merged Range
                        styleCell = firstCell;

                        if (firstCell.Address.ToString() != cell.Address.ToString())
                            continue;

                        int mFirstRow = mergedRange.FirstRow().RowNumber();
                        int mLastRow = mergedRange.LastRow().RowNumber();
                        int mFirstCol = mergedRange.FirstColumn().ColumnNumber();
                        int mLastCol = mergedRange.LastColumn().ColumnNumber();

                        var renderRowSet = renderRows;
                        colSpan = Enumerable.Range(mFirstCol, mLastCol - mFirstCol + 1).Count(c => !hiddenCols.Contains(c));
                        rowSpan = Enumerable.Range(mFirstRow, mLastRow - mFirstRow + 1).Count(r => renderRowSet.Contains(r));
                        if (colSpan == 0) colSpan = 1;
                        if (rowSpan == 0) rowSpan = 1;

                        for (int r = mFirstRow; r <= mLastRow; r++)
                            for (int c = mFirstCol; c <= mLastCol; c++)
                                if (r != row || c != col)
                                    mergedSkip.Add((r, c));
                    }

                    // Freeze columns
                    double? freezeLeftPx = colLeftPx.TryGetValue(col, out var lp) ? lp : (double?)null;
                    double? freezeWidthPx = null;
                    if (freezeLeftPx.HasValue)
                    {
                        freezeWidthPx = 0;
                        for (int cc = col; cc < col + colSpan; cc++)
                            if (colWidthPx.TryGetValue(cc, out var wpx))
                                freezeWidthPx += wpx;
                    }

                    sb.Append(BuildCellHtml(cell, styleCell, colSpan, rowSpan, isHeaderRow, freezeLeftPx, freezeWidthPx));
                }
                sb.Append("</tr>");
            }

            if (theadOpen && !theadClosed)
                sb.Append("</thead><tbody>");
            if (theadOpen)
                sb.Append("</tbody>");

            sb.Append("</table>");
            return sb.ToString();
        }
        */

    

public string ConvertToHtml(XLWorkbook workbook, string sheetName = null, int headerRowCount = 1, int? startRow = null)
    {
        var ws = sheetName != null
            ? workbook.Worksheet(sheetName)
            : workbook.Worksheets.First();

        var usedRange = ws.RangeUsed();
        if (usedRange == null)
            return "<p>Không có dữ liệu</p>";

        int firstRow = startRow ?? usedRange.FirstRow().RowNumber();
        int lastRow = usedRange.LastRow().RowNumber();
        int firstCol = usedRange.FirstColumn().ColumnNumber();
        int lastCol = usedRange.LastColumn().ColumnNumber();

        if (firstRow > lastRow)
            return "<p>Không có dữ liệu</p>";

        var hiddenCols = new HashSet<int>();
        for (int c = firstCol; c <= lastCol; c++)
            if (ws.Column(c).IsHidden)
                hiddenCols.Add(c);

        // Cột đầu tiên thực sự hiển thị (bỏ qua cột ẩn)
        int firstVisibleCol = Enumerable.Range(firstCol, lastCol - firstCol + 1)
                                        .First(c => !hiddenCols.Contains(c));

        // ===== XỬ LÝ ROW GROUPING (OUTLINE) =====
        var renderRows = new List<int>();
        for (int r = firstRow; r <= lastRow; r++)
        {
            var row = ws.Row(r);
            bool manuallyHidden = row.OutlineLevel == 0 && row.IsHidden;
            if (!manuallyHidden)
                renderRows.Add(r);
        }

        var groupStartRow = new Dictionary<int, int>();
        var groupEndRow = new Dictionary<int, int>();
        var groupLevel = new Dictionary<int, int>();
        var rowGroupIds = new Dictionary<int, List<int>>();
        var openGroups = new List<(int id, int level, int startRow)>();
        int nextGroupId = 1;
        int? lastRenderedRow = null;

        foreach (var r in renderRows)
        {
            int level = ws.Row(r).OutlineLevel;

            while (openGroups.Count > 0 && openGroups[^1].level > level)
            {
                var g = openGroups[^1];
                openGroups.RemoveAt(openGroups.Count - 1);
                groupEndRow[g.id] = lastRenderedRow ?? g.startRow;
            }

            while (openGroups.Count < level)
            {
                int newLevel = openGroups.Count + 1;
                int id = nextGroupId++;
                openGroups.Add((id, newLevel, r));
                groupStartRow[id] = r;
                groupLevel[id] = newLevel;
            }

            if (level > 0)
                rowGroupIds[r] = openGroups.Select(g => g.id).ToList();

            lastRenderedRow = r;
        }
        while (openGroups.Count > 0)
        {
            var g = openGroups[^1];
            openGroups.RemoveAt(openGroups.Count - 1);
            groupEndRow[g.id] = lastRenderedRow ?? g.startRow;
        }

        int maxOutlineLevel = groupLevel.Count > 0 ? groupLevel.Values.Max() : 0;

        bool summaryAbove = ws.Outline.SummaryVLocation == XLOutlineSummaryVLocation.Top;
        var summaryForRow = new Dictionary<int, List<(int groupId, int level)>>();
        foreach (var id in groupStartRow.Keys)
        {
            int level = groupLevel[id];
            int start = groupStartRow[id];
            int end = groupEndRow[id];
            int summaryRow = summaryAbove ? start - 1 : end + 1;

            if (!summaryForRow.TryGetValue(summaryRow, out var list))
            {
                list = new List<(int, int)>();
                summaryForRow[summaryRow] = list;
            }
            list.Add((id, level));
        }
        // ===== HẾT PHẦN XỬ LÝ GROUPING =====

        // ===== XỬ LÝ FREEZE COLUMNS =====
        int frozenColCount = ws.SheetView.SplitColumn;
        double gutterWidthPx = maxOutlineLevel * 26;

        var colWidthPx = new Dictionary<int, double>();
        var colLeftPx = new Dictionary<int, double>();

        double runningLeft = gutterWidthPx;
        for (int c = firstCol; c <= lastCol; c++)
        {
            if (hiddenCols.Contains(c))
                continue;

            double widthPx = Math.Max(ws.Column(c).Width, 0) * 7 + 5;
            colWidthPx[c] = widthPx;

            bool isFrozen = c <= frozenColCount;
            if (!isFrozen)
                break;

            colLeftPx[c] = runningLeft;
            runningLeft += widthPx;
        }
        // ===== HẾT PHẦN XỬ LÝ FREEZE COLUMNS =====

        var sb = new StringBuilder();

        // ===== CSS: hover/selected + responsive cột đầu trên mobile =====
        sb.Append(
            "<style>" +
            "tr.xl-row{cursor:pointer;}" +
            "tr.xl-row:hover td{background-color:#eef4ff !important;}" +
            "tr.xl-row.selected td{background-color:#cfe2ff !important;}" +
            "@media (max-width:768px){" +
                // Cột đầu tiên: 200px, cho phép xuống dòng
                "table.xl-table td.xl-col1,table.xl-table th.xl-col1{" +
                    "width:160px !important;min-width:160px !important;max-width:160px !important;" +
                    "white-space:normal !important;word-break:break-word;overflow-wrap:anywhere;" +
                "}" +
                // Trên mobile chỉ giữ freeze cột đầu + gutter +/- (tránh lệch left của các cột freeze sau)
                "table.xl-table td:not(.xl-col1):not([style*='width:26px'])[style*='position:sticky']," +
                "table.xl-table th:not(.xl-col1):not([style*='width:26px'])[style*='position:sticky']{" +
                    "position:static !important;" +
                "}" +
            "}" +
            "</style>");

        sb.Append("<table class='xl-table' style='border-collapse:collapse;font-family:Calibri,Arial,sans-serif;'>");

        var mergedSkip = new HashSet<(int row, int col)>();

        int visibleRowIndex = 0;
        bool theadOpen = false;
        bool theadClosed = false;

        foreach (var row in renderRows)
        {
            bool isHeaderRow = headerRowCount > 0 && visibleRowIndex < headerRowCount;
            visibleRowIndex++;

            if (isHeaderRow && !theadOpen)
            {
                sb.Append("<thead style='position:sticky;top:0;z-index:2;'>");
                theadOpen = true;
            }
            else if (!isHeaderRow && theadOpen && !theadClosed)
            {
                sb.Append("</thead><tbody>");
                theadClosed = true;
            }

            bool isGroupDetailRow = rowGroupIds.TryGetValue(row, out var thisRowGroupIds);
            bool startsHidden = isGroupDetailRow;

            var trAttr = new StringBuilder();

            // ===== Dòng dữ liệu: class + data-row + onclick inline để highlight =====
            if (!isHeaderRow)
            {
                trAttr.Append($" class='xl-row' data-row='{row}'");
                trAttr.Append(
                    " onclick=\"" +
                    "if(event.target.closest('button'))return;" +
                    "var t=this.closest('table').querySelector('tr.xl-row.selected');" +
                    "if(t&&t!==this)t.classList.remove('selected');" +
                    "this.classList.toggle('selected');" +
                    "\"");
            }

            if (isGroupDetailRow)
                trAttr.Append($" data-groups='{string.Join(" ", thisRowGroupIds)}'");
            if (startsHidden)
                trAttr.Append(" style='display:none;'");

            sb.Append($"<tr{trAttr}>");

            // Gutter cột outline (+/-)
            for (int level = 1; level <= maxOutlineLevel; level++)
            {
                int gutterLeftPx = (int)Math.Round((level - 1) * 26.0);
                string gutterCss =
                    "box-sizing:border-box;" +
                    "padding:2px;border:1px solid #ccc;width:26px;text-align:center;vertical-align:middle;" +
                    $"position:sticky;left:{gutterLeftPx}px;z-index:{(isHeaderRow ? 4 : 2)};" +
                    "background-color:#ffffff;";

                if (summaryForRow.TryGetValue(row, out var hosted) &&
                    hosted.FirstOrDefault(h => h.level == level) is var match && match.groupId != 0)
                {
                    string symbol = "+";

                    sb.Append(
                        $"<td style='{gutterCss}'>" +
                        $"<button type='button' onclick=\"toggleExcelGroup(this,'{match.groupId}')\" " +
                        "style='cursor:pointer;display:inline-flex;align-items:center;justify-content:center;" +
                        "width:20px;height:20px;line-height:1;border-radius:4px;" +
                        "border:1px solid #8a8a8a;background:linear-gradient(#ffffff,#e9e9e9);" +
                        "color:#333;font-size:13px;font-weight:700;font-family:Arial,sans-serif;" +
                        "box-shadow:0 1px 1px rgba(0,0,0,0.15);user-select:none;padding:0;' " +
                        "onmouseover=\"this.style.background='linear-gradient(#ffffff,#d8d8d8)'\" " +
                        "onmouseout=\"this.style.background='linear-gradient(#ffffff,#e9e9e9)'\">" +
                        $"{symbol}</button></td>");
                }
                else
                {
                    sb.Append($"<td style='{gutterCss}'></td>");
                }
            }

            for (int col = firstCol; col <= lastCol; col++)
            {
                if (hiddenCols.Contains(col))
                    continue;

                if (mergedSkip.Contains((row, col)))
                    continue;

                var cell = ws.Cell(row, col);
                int colSpan = 1, rowSpan = 1;
                IXLCell styleCell = cell;

                if (cell.IsMerged())
                {
                    var mergedRange = cell.MergedRange();
                    var firstCell = mergedRange.FirstCell();

                    styleCell = firstCell;

                    if (firstCell.Address.ToString() != cell.Address.ToString())
                        continue;

                    int mFirstRow = mergedRange.FirstRow().RowNumber();
                    int mLastRow = mergedRange.LastRow().RowNumber();
                    int mFirstCol = mergedRange.FirstColumn().ColumnNumber();
                    int mLastCol = mergedRange.LastColumn().ColumnNumber();

                    var renderRowSet = renderRows;
                    colSpan = Enumerable.Range(mFirstCol, mLastCol - mFirstCol + 1).Count(c => !hiddenCols.Contains(c));
                    rowSpan = Enumerable.Range(mFirstRow, mLastRow - mFirstRow + 1).Count(r => renderRowSet.Contains(r));
                    if (colSpan == 0) colSpan = 1;
                    if (rowSpan == 0) rowSpan = 1;

                    for (int r = mFirstRow; r <= mLastRow; r++)
                        for (int c = mFirstCol; c <= mLastCol; c++)
                            if (r != row || c != col)
                                mergedSkip.Add((r, c));
                }

                // Freeze columns
                double? freezeLeftPx = colLeftPx.TryGetValue(col, out var lp) ? lp : (double?)null;
                double? freezeWidthPx = null;
                if (freezeLeftPx.HasValue)
                {
                    freezeWidthPx = 0;
                    for (int cc = col; cc < col + colSpan; cc++)
                        if (colWidthPx.TryGetValue(cc, out var wpx))
                            freezeWidthPx += wpx;
                }

                string cellHtml = BuildCellHtml(cell, styleCell, colSpan, rowSpan, isHeaderRow, freezeLeftPx, freezeWidthPx);

                // Gắn class cho ô cột đầu tiên để CSS mobile bắt được
                if (col == firstVisibleCol)
                    cellHtml = Regex.Replace(cellHtml, @"^<(td|th)\b", "<$1 class='xl-col1'");

                sb.Append(cellHtml);
            }
            sb.Append("</tr>");
        }

        if (theadOpen && !theadClosed)
            sb.Append("</thead><tbody>");
        if (theadOpen)
            sb.Append("</tbody>");

        sb.Append("</table>");
        return sb.ToString();
    }
    private string BuildCellHtml(
            IXLCell contentCell, IXLCell styleCell, int colSpan, int rowSpan, bool isHeaderRow = false,
            double? freezeLeftPx = null, double? freezeWidthPx = null)
        {
            var style = styleCell.Style;
            var css = new StringBuilder();
            bool isFrozenCol = freezeLeftPx.HasValue;

            css.Append("box-sizing:border-box;");
            css.Append("padding:4px 8px;");
            css.Append("border:1px solid #999;");
            css.Append("white-space:nowrap;");

            // 1. Xác định màu nền chính xác (hỗ trợ Theme Color, PatternColor và BackgroundColor)
            // 1. Đọc màu từ BackgroundColor hoặc PatternColor của ô
            string bgColorHex = GetColorHex(style.Fill.BackgroundColor);
            if (string.IsNullOrEmpty(bgColorHex))
                bgColorHex = GetColorHex(style.Fill.PatternColor);

            // 2. Nếu ô thuộc Merged Range mà chưa lấy được màu, lấy trực tiếp style từ range đại diện
            if (string.IsNullOrEmpty(bgColorHex) && contentCell.IsMerged())
            {
                var range = contentCell.MergedRange();
                bgColorHex = GetColorHex(range.Style.Fill.BackgroundColor);
                if (string.IsNullOrEmpty(bgColorHex))
                    bgColorHex = GetColorHex(range.Style.Fill.PatternColor);
            }

            // 3. Nếu vẫn rỗng, kiểm tra thêm Conditional Formatting
            if (string.IsNullOrEmpty(bgColorHex))
                bgColorHex = GetConditionalFormatBgColor(styleCell);
            // ==========================================================

            // Tô màu nền ưu tiên: Màu ô > Default Header > Default Freeze
            if (!string.IsNullOrEmpty(bgColorHex))
            {
                css.Append($"background-color:{bgColorHex};");
            }
            else if (isHeaderRow)
            {
                css.Append("border-top:none;background-color:#0074bd;");
            }
            else if (isFrozenCol)
            {
                css.Append("background-color:#ffffff;");
            }

            // Freeze columns
            if (isFrozenCol)
            {
                int leftPxInt = (int)Math.Round(freezeLeftPx!.Value);
                int widthPxInt = (int)Math.Round(freezeWidthPx!.Value);
                css.Append($"position:sticky;left:{leftPxInt}px;");
                css.Append($"width:{widthPxInt}px;");
                css.Append($"z-index:{(isHeaderRow ? 3 : 1)};");
            }

            // Font
            var font = style.Font;
            string fgColorHex = GetColorHex(font.FontColor);
            if (!string.IsNullOrEmpty(fgColorHex))
            {
                css.Append($"color:{fgColorHex};");
            }
            else if (isHeaderRow && string.IsNullOrEmpty(bgColorHex))
            {
                css.Append("color:#ffffff;");
            }

            if (font.Bold) css.Append("font-weight:bold;");
            if (font.Italic) css.Append("font-style:italic;");
            if (font.FontSize > 0) css.Append($"font-size:{font.FontSize}pt;");

            // Alignment
            string textAlign = style.Alignment.Horizontal switch
            {
                XLAlignmentHorizontalValues.Center => "center",
                XLAlignmentHorizontalValues.Right => "right",
                XLAlignmentHorizontalValues.Left => "left",
                XLAlignmentHorizontalValues.General => contentCell.DataType switch
                {
                    XLDataType.Number => "right",
                    XLDataType.DateTime => "right",
                    XLDataType.TimeSpan => "right",
                    XLDataType.Boolean => "center",
                    _ => "left"
                },
                _ => "left"
            };
            css.Append($"text-align:{textAlign};");

            css.Append(style.Alignment.Vertical switch
            {
                XLAlignmentVerticalValues.Center => "vertical-align:middle;",
                _ => "vertical-align:bottom;"
            });

            string cellText = System.Net.WebUtility.HtmlEncode(contentCell.GetFormattedString());

            // Conditional Formatting: Icon Set
            var icon = IconSetEvaluator.Evaluate(contentCell);
            string content = icon != null
                ? $"<span style='color:{icon.Value.Color};font-weight:bold;margin-right:4px;'>{icon.Value.Glyph}</span>{cellText}"
                : cellText;

            // Conditional Formatting: Data Bar
            var bar = DataBarEvaluator.Evaluate(contentCell);
            if (bar != null)
            {
                bool isFullValue = contentCell.TryGetValue<double>(out double cellNumValue) &&(cellNumValue >=1);

                if (isFullValue)
                {
                    css.Append("background-color:#198C19;");
                }
                else
                {
                    css.Append($"background-image:linear-gradient(to right,{bar.Value.Color} {bar.Value.Percent:0.##}%,transparent {bar.Value.Percent:0.##}%);");
                    if (!isFrozenCol)
                        css.Append("position:relative;");
                }
            }

            var spanAttr = new StringBuilder();
            if (colSpan > 1) spanAttr.Append($" colspan='{colSpan}'");
            if (rowSpan > 1) spanAttr.Append($" rowspan='{rowSpan}'");

            return $"<td style='{css}'{spanAttr}>{content}</td>";
        }

        /// <summary>
        /// Helper giải mã XLColor an toàn (hỗ trợ RGB, Theme Color & Indexed Color).
        /// </summary>
        private string GetColorHex(XLColor xlColor)
        {
            if (xlColor == null || xlColor.ColorType == XLColorType.Color && xlColor.Color.IsEmpty)
                return null;

            try
            {
                // 1. Nếu là màu gộp/Color thông thường (ARGB)
                if (xlColor.ColorType == XLColorType.Color)
                {
                    var c = xlColor.Color;
                    if (c == System.Drawing.Color.Empty || (c.R == 0 && c.G == 0 && c.B == 0 && c.A == 0))
                        return null;

                    return $"#{c.R:X2}{c.G:X2}{c.B:X2}";
                }

                // 2. Nếu màu được gán theo Theme Color hoặc Indexed Color trong Excel
                var themeColor = xlColor.Color;
                return $"#{themeColor.R:X2}{themeColor.G:X2}{themeColor.B:X2}";
            }
            catch
            {
                return null;
            }
        }
        private string GetConditionalFormatBgColor(IXLCell cell)
        {
            var ws = cell.Worksheet;

            // Tìm quy tắc định dạng có điều kiện chứa ô hiện tại
            var cf = ws.ConditionalFormats.FirstOrDefault(c => c.Ranges.Any(r => r.Contains(cell)));
            if (cf == null || cf.Style == null)
                return null;

            // Ưu tiên lấy màu từ Fill của Conditional Format
            string color = GetColorHex(cf.Style.Fill.BackgroundColor);
            if (string.IsNullOrEmpty(color))
                color = GetColorHex(cf.Style.Fill.PatternColor);

            return color;
        }

        private  string ToHex(System.Drawing.Color color)
            => $"#{color.R:X2}{color.G:X2}{color.B:X2}";
    }

    /// <summary>
    /// <summary>
    /// Đọc conditional format kiểu DataBar và tính ra (màu, % độ dài bar) cho từng cell,
    /// để converter tự vẽ thanh bar SOLID bằng CSS thay vì phụ thuộc cách Excel render
    /// (Excel bản dataBar cũ luôn ra gradient, không có cách nào set solid qua ClosedXML
    /// ở thời điểm hiện tại).
    /// </summary>
    public static class DataBarEvaluator
    {
        public static (string Color, double Percent)? Evaluate(IXLCell cell)
        {
            var ws = cell.Worksheet;

            var cf = ws.ConditionalFormats.FirstOrDefault(c =>
                c.ConditionalFormatType == XLConditionalFormatType.DataBar &&
                c.Ranges.Any(r => r.Contains(cell)));

            if (cf == null)
                return null;

            if (!cell.TryGetValue<double>(out double cellValue))
                return null;

            var range = cf.Ranges.First(r => r.Contains(cell));

            double min = ResolveThreshold(cf, 1, range, isMin: true);
            double max = ResolveThreshold(cf, 2, range, isMin: false);

            if (max <= min)
                return null; // tránh chia cho 0 / dữ liệu không hợp lệ

            double percent = (cellValue - min) / (max - min) * 100.0;
            percent = Math.Clamp(percent, 0, 100);

            // Colors[1] = màu cho giá trị dương, Colors[2] = màu cho giá trị âm (nếu có khai báo)
            XLColor xlColor = cellValue < 0 && cf.Colors.TryGetValue(2, out var negColor)
                ? negColor
                : cf.Colors.TryGetValue(1, out var posColor) ? posColor : XLColor.FromHtml("#FFFF00");

            string colorHex = $"#{xlColor.Color.R:X2}{xlColor.Color.G:X2}{xlColor.Color.B:X2}";

            return (colorHex, percent);
        }

        /// <summary>
        /// Lấy giá trị threshold (min hoặc max) tại vị trí index trong cf.Values.
        ///
        /// QUAN TRỌNG: không được thử parse Values[index] trước rồi mới fallback, vì khi dùng
        /// .LowestValue()/.HighestValue() (tương ứng ContentType = Minimum/Maximum), ClosedXML
        /// vẫn lưu Values[index] là chuỗi placeholder "0" — parse vẫn THÀNH CÔNG nhưng ra sai số
        /// (luôn = 0), khiến min/max bị tính sai (ví dụ min=max=0). Phải kiểm tra ContentType
        /// trước: chỉ tin số trong Values khi ContentType thực sự là Number/Percent/Percentile/
        /// Formula; còn Minimum/Maximum thì luôn quét range để lấy giá trị thật.
        /// </summary>
        private static double ResolveThreshold(IXLConditionalFormat cf, int index, IXLRange range, bool isMin)
        {
            bool hasContentType = cf.ContentTypes.TryGetValue(index, out var contentType);

            bool isFixedNumericType = hasContentType &&
                (contentType == XLCFContentType.Number ||
                 contentType == XLCFContentType.Percent ||
                 contentType == XLCFContentType.Percentile ||
                 contentType == XLCFContentType.Formula);

            if (isFixedNumericType &&
                cf.Values.TryGetValue(index, out var formula) &&
                double.TryParse(formula.Value, NumberStyles.Any, CultureInfo.InvariantCulture, out double v))
            {
                return v;
            }

            // ContentType là Minimum/Maximum (hoặc không xác định) -> quét range lấy giá trị thật
            var numbers = range.CellsUsed(c => c.TryGetValue<double>(out _))
                .Select(c => c.GetValue<double>())
                .ToList();

            if (numbers.Count == 0)
                return 0;

            return isMin ? numbers.Min() : numbers.Max();
        }
    }

    /// <summary>
    /// Đọc và "diễn giải lại" conditional format kiểu IconSet của ClosedXML
    /// (vì ClosedXML không có sẵn chức năng render icon set ra HTML/ảnh).
    ///
    /// Logic mô phỏng theo cách Excel đánh giá icon set:
    /// - Duyệt các threshold từ cao xuống thấp, threshold nào thoả điều kiện trước thì nhận icon đó.
    /// - Nếu ReverseIconOrder = true thì đảo ngược thứ tự icon (áp dụng khi "giá trị thấp = tốt").
    ///
    /// Giới hạn: chỉ hỗ trợ threshold kiểu Number (XLCFContentType.Number).
    /// Nếu bạn dùng Percent/Percentile/Formula cho IconSet, cần bổ sung thêm nhánh xử lý.
    /// </summary>
    public  class IconSetEvaluator
    {
        // Bảng glyph mặc định: thứ tự chuẩn Excel index 0 = xấu nhất -> index cuối = tốt nhất
        private static readonly Dictionary<XLIconSetStyle, (string Glyph, string Color)[]> GlyphMap = new()
        {
            [XLIconSetStyle.ThreeSymbols] = new[]
            {
                ("✗", "#C00000"), ("!", "#FFC000"), ("✓", "#00B050")
            },
            [XLIconSetStyle.ThreeSymbols2] = new[]
            {
                ("✗", "#C00000"), ("!", "#FFC000"), ("✓", "#00B050")
            },
            [XLIconSetStyle.ThreeTrafficLights1] = new[]
            {
                ("●", "#C00000"), ("●", "#FFC000"), ("●", "#00B050")
            },
            [XLIconSetStyle.ThreeTrafficLights2] = new[]
            {
                ("●", "#C00000"), ("●", "#FFC000"), ("●", "#00B050")
            },
            [XLIconSetStyle.ThreeArrows] = new[]
            {
                ("↓", "#C00000"), ("→", "#FFC000"), ("↑", "#00B050")
            },
            [XLIconSetStyle.ThreeArrowsGray] = new[]
            {
                ("↓", "#808080"), ("→", "#808080"), ("↑", "#808080")
            },
            [XLIconSetStyle.ThreeFlags] = new[]
            {
                ("⚑", "#C00000"), ("⚑", "#FFC000"), ("⚑", "#00B050")
            },
            [XLIconSetStyle.FourArrows] = new[]
            {
                ("↓", "#C00000"), ("↘", "#FFC000"), ("↗", "#92D050"), ("↑", "#00B050")
            },
            [XLIconSetStyle.FourTrafficLights] = new[]
            {
                ("●", "#C00000"), ("●", "#FFC000"), ("●", "#92D050"), ("●", "#00B050")
            },
            [XLIconSetStyle.FiveArrows] = new[]
            {
                ("↓", "#C00000"), ("↘", "#FF8C00"), ("→", "#FFC000"), ("↗", "#92D050"), ("↑", "#00B050")
            },
        };

        /// <summary>
        /// Trả về (glyph, colorHex) cho 1 cell nếu nó thuộc vùng có IconSet conditional format,
        /// ngược lại trả về null.
        /// </summary>
        public static (string Glyph, string Color)? Evaluate(IXLCell cell)
        {
            var ws = cell.Worksheet;

            var cf = ws.ConditionalFormats.FirstOrDefault(c =>
                c.ConditionalFormatType == XLConditionalFormatType.IconSet &&
                c.Ranges.Any(r => r.Contains(cell)));

            if (cf == null)
                return null;

            if (!cell.TryGetValue<double>(out double cellValue))
                return null;

            int count = cf.Values.Count; // số threshold (thường = số icon trong set)
            if (count == 0)
                return null;

            // Duyệt từ threshold cao nhất xuống, thoả điều kiện đầu tiên -> nhận icon đó
            int rawIndex = 0; // mặc định: icon thấp nhất (catch-all)
            for (int i = count; i >= 2; i--)
            {
                if (!cf.ContentTypes.TryGetValue(i, out var contentType) || contentType != XLCFContentType.Number)
                    continue; // chỉ hỗ trợ Number, bỏ qua Percent/Formula/Percentile

                if (!cf.Values.TryGetValue(i, out var formula))
                    continue;

                if (!double.TryParse(formula.Value, NumberStyles.Any, CultureInfo.InvariantCulture, out double threshold))
                    continue;

                if (!cf.IconSetOperators.TryGetValue(i, out var op))
                    continue;

                bool match = op == XLCFIconSetOperator.EqualOrGreaterThan
                    ? cellValue >= threshold
                    : cellValue > threshold;

                if (match)
                {
                    rawIndex = i - 1; // chuyển sang 0-based
                    break;
                }
            }

            int finalIndex = cf.ReverseIconOrder ? (count - 1 - rawIndex) : rawIndex;

            if (!GlyphMap.TryGetValue(cf.IconSetStyle, out var glyphs))
                return null; // style chưa được khai báo trong GlyphMap, tự bổ sung nếu cần

            finalIndex = Math.Clamp(finalIndex, 0, glyphs.Length - 1);
            return glyphs[finalIndex];
        }
    }
}
