using APIServerNFC.Model;
using ClosedXML.Excel;
using DevExpress.Charts.Native;
using DevExpress.XtraExport.Helpers;
using DocumentFormat.OpenXml.Drawing;
using Microsoft.Data.SqlClient;
using Microsoft.JSInterop;
using Newtonsoft.Json;

using System;
using System.Collections.Generic;
using System.Data;

using System.IO;
using System.Linq;

namespace APIServerNFC.API_Admin
{
    public class ExportExcelXml
    {

        ClassProcess prs = new ClassProcess();
        public byte[] ExportToExcel(ExcelExportDefine excelExportDefine)
        {
            using (var stream = new MemoryStream())
            {

                string sql = prs.Decrypt(excelExportDefine.getDataFromSql.sql);
                // List<SqlParameter> lst = listParameter.lstparameter;
                string json = excelExportDefine.getDataFromSql.json;

                using (SqlConnection sqlConnection = prs.Connect())
                {
                    sqlConnection.Open();
                    SqlCommand sqlCommand = new SqlCommand();
                    sqlCommand.Connection = sqlConnection;

                    List<ParameterDefine> lstpara = JsonConvert.DeserializeObject<List<ParameterDefine>>(json);

                    foreach (var it in lstpara)
                    {

                        if (it.ParameterValue != null)
                            sqlCommand.Parameters.Add(new SqlParameter(it.ParameterName, it.ParameterValue));
                        else
                            sqlCommand.Parameters.Add(new SqlParameter(it.ParameterName, DBNull.Value));

                    }
                    sqlCommand.CommandText = sql;
                    DataTable dt = prs.dt_sqlcmd(sqlCommand, sqlConnection);//Sửa về chữ đầu tiên trong biến là viết thường cho trùng với kiểu Parse của retrofit2

                    if (excelExportDefine.lstheader != null)
                    {
                        bool check = false;
                        foreach (var it in excelExportDefine.lstheader)
                        {

                            if (dt.Columns.Contains(it.HeaderName))
                            {
                                dt.Columns[it.HeaderName].Caption = it.HeaderCaption;
                            }

                        }

                    }
                    sqlConnection.Close();
                    sqlCommand.Parameters.Clear();
                    sqlCommand.Dispose();
                    if (excelExportDefine.RowBegin < 3)
                        excelExportDefine.RowBegin = 3;
                    int rowEnd = excelExportDefine.RowBegin + dt.Rows.Count;
                    //int rowEnd = rowStart + dt.Columns.Count - 1;
                    var workbook = new XLWorkbook();
                    int columnEnd = excelExportDefine.ColumnBegin + dt.Columns.Count - 1;
                    var worksheet = workbook.AddWorksheet("Export");

                    worksheet.Outline.SummaryVLocation = XLOutlineSummaryVLocation.Top;


                    List<string> lst_rowgroup = new List<string>();
                    int countrowrangebegin = excelExportDefine.RowBegin + 1;//Vùng dữ liệu bắt đầu
                    int countrowrangeend = excelExportDefine.RowBegin;
                    object[,] arr = new object[dt.Rows.Count + 1, dt.Columns.Count];//Tính luôn dòng Header
                                                                                    //Chuyển dữ liệu từ DataTable vào mảng đối tượng
                                                                                    //MessageBox.Show("test");
                                                                                    //for (int c = 0; c < dt.Columns.Count; c++)
                                                                                    //{

                    //    //arr[0, c] = dt.Columns[c].ColumnName;
                    //    var rowtieude = worksheet.Row(excelExportDefine.RowBegin);
                    //    rowtieude.Cell(excelExportDefine.ColumnBegin + c).Value = dt.Columns[c].ColumnName;

                    //}
                    int rowbegindata = excelExportDefine.RowBegin + 1;

                    //double d = 0;


                    worksheet.Cell(rowbegindata, excelExportDefine.ColumnBegin).InsertTable(dt, false); // false = không tạo tên bảng Excel


                    var rangeborder = worksheet.RangeUsed();
                    rangeborder.Style.Border.InsideBorder = XLBorderStyleValues.Thin;
                    rangeborder.Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                    IXLCell xLCelltittle = worksheet.Row(excelExportDefine.RowBegin - 1).Cell(excelExportDefine.ColumnBegin);
                    xLCelltittle.Value = string.Format("{0}", excelExportDefine.GhiChu);
                    xLCelltittle.Style.Font.Bold = true;
                    xLCelltittle.Style.Font.FontSize = 20;

                    IXLCell c1 = worksheet.Row(excelExportDefine.RowBegin).Cell(excelExportDefine.ColumnBegin);
                    IXLCell c2 = worksheet.Row(excelExportDefine.RowBegin).Cell(excelExportDefine.ColumnBegin);

                    IXLRange range = worksheet.Range(excelExportDefine.RowBegin, excelExportDefine.ColumnBegin, rowbegindata + dt.Rows.Count, columnEnd);

                    //range.Borders.LineStyle = Microsoft.Office.Interop.Excel.Constants.xlSolid;
                    foreach (var column in worksheet.ColumnsUsed())
                    {
                        column.AdjustToContents();
                    }
                    IXLRow row0 = worksheet.Row(excelExportDefine.RowBegin);
                    row0.Style.Font.Bold = true;

                    workbook.SaveAs(stream);
                    return stream.ToArray();


                }


            }
        }

        public byte[] ExportToExcelNangSuat(GetDataFromSql getDataFromSql)
        {
            using (var stream = new MemoryStream())
            {
                string sql = prs.Decrypt(getDataFromSql.sql);
                // List<SqlParameter> lst = listParameter.lstparameter;
                string json = getDataFromSql.json;

                SqlConnection sqlConnection = prs.ConnectSP();
                sqlConnection.Open();
                SqlCommand sqlCommand = new SqlCommand();
                sqlCommand.CommandText = sql;
                sqlCommand.Connection = sqlConnection;
                List<ParameterDefine> lstpara = JsonConvert.DeserializeObject<List<ParameterDefine>>(json);

                foreach (var it in lstpara)
                {

                    if (it.ParameterValue != null)
                        sqlCommand.Parameters.Add(new SqlParameter(it.ParameterName, it.ParameterValue));
                    else
                        sqlCommand.Parameters.Add(new SqlParameter(it.ParameterName, DBNull.Value));

                }
                sqlCommand.CommandText = sql;
                DataSet query = prs.dts_sqlcmd(sqlCommand, sqlConnection);//Sửa về chữ đầu tiên trong biến là viết thường cho trùng với kiểu Parse của retrofit2


                sqlConnection.Close();
                sqlCommand.Parameters.Clear();
                sqlCommand.Dispose();
                DataTable dtresult = new DataTable();
                if (query.Tables.Count > 0)
                {
                    dtresult = query.Tables[0];
                    dtresult.Columns["MaNhom"].Caption = "Mã nhóm";
                    dtresult.Columns["TenNhom"].Caption = "Tên nhóm";

                    dtresult.Columns["MaMay"].Caption = "Mã máy";
                    dtresult.Columns["TenMay"].Caption = "Tên máy";

                    dtresult.Columns["NamSX"].Caption = "Năm SX";
                    dtresult.Columns["XuatXu"].Caption = "Xuất xứ";

                    dtresult.Columns["NhaCungCap"].Caption = "Nhà cung cấp";
                    dtresult.Columns["NhaMay"].Caption = "Nhà máy";

                    dtresult.Columns["PhanXuong"].Caption = "Phân xưởng";
                    dtresult.Columns["KhuVucSanXuat"].Caption = "Khu vực";

                    dtresult.Columns["GhiChu"].Caption = "Ghi chú";

                    dtresult.Columns["SLTheoThietKe"].Caption = "SL theo thiết kế";
                    dtresult.Columns["TongSoLuong"].Caption = "Tổng số lượng";

                    dtresult.Columns["TongThoiGian"].Caption = "Tổng thời gian bấm giờ";
                    dtresult.Columns["NangSuat"].Caption = "Năng suất trung bình";

                    dtresult.Columns["SLNhanSu"].Caption = "SL nhân sự";
                    dtresult.Columns["DVTNangSuat"].Caption = "ĐVT năng suất";

                    dtresult.Columns["MaChiTiet"].Caption = "Mã chi tiết";
                    dtresult.Columns["TenSP"].Caption = "Tên SP";
                    dtresult.Columns["TenChiTiet"].Caption = "Tên chi tiết";

                    DataTable dtnhansu = query.Tables[1];
                    DataTable dtchitiet = query.Tables[2];

                    var querycolumnnangsuat = dtchitiet.AsEnumerable().Max(p => Convert.ToInt32(p["ColumnName"]));
                    List<MeargeReport> lstmearge = new List<MeargeReport>();


                    for (int i = 1; i <= querycolumnnangsuat; i++)
                    {
                        MeargeReport meargeReport = new MeargeReport();
                        meargeReport.Name = string.Format("Năng suất lần {0}", i);




                        dtresult.Columns.Add(i.ToString() + "_SL", typeof(double));
                        meargeReport.IndexBegin = dtresult.Columns.Count - 1;

                        dtresult.Columns.Add(i.ToString() + "_TG", typeof(double));
                        meargeReport.IndexEnd = dtresult.Columns.Count - 1;

                        lstmearge.Add(meargeReport);

                        dtresult.Columns[i.ToString() + "_SL"].Caption = "Số lượng";
                        dtresult.Columns[i.ToString() + "_TG"].Caption = "Thời gian";


                    }

                    var querycolumnnhansu = dtnhansu.AsEnumerable().GroupBy(p => p.SafeField<string>("ColumnName"))
                            .Select(p => new { ColumnName = p.Key.ToString() }).OrderBy(p => p.ColumnName).ToList();


                    foreach (var it in querycolumnnhansu)
                    {
                        string[] arr = it.ColumnName.Split('-');
                        var querycheck = lstmearge.Where(p => p.Name == arr[0].Trim()).FirstOrDefault();
                        if (querycheck == null)
                        {
                            MeargeReport meargeReport = new MeargeReport();
                            meargeReport.Name = arr[0].Trim();
                            meargeReport.IndexBegin = dtresult.Columns.Count;
                            meargeReport.IndexEnd = meargeReport.IndexBegin;
                            lstmearge.Add(meargeReport);
                        }
                        else
                        {
                            querycheck.IndexEnd = dtresult.Columns.Count;
                        }
                        dtresult.Columns.Add(it.ColumnName, typeof(double));
                        dtresult.Columns[it.ColumnName].Caption = arr[1].Trim();


                    }
                    string MaMay = "";
                    foreach (DataRow rowct in dtchitiet.Rows)
                    {
                        MaMay = rowct.SafeField<string>("MaMay");

                        foreach (DataRow row in dtresult.Rows)
                        {
                            if (row.SafeField<string>("MaMay") == MaMay && object.Equals(row["MaChiTiet"], rowct["MaChiTiet"]))
                            {
                                row[rowct["ColumnName"].ToString() + "_SL"] = rowct["SoLuong"];
                                row[rowct["ColumnName"].ToString() + "_TG"] = rowct["ThoiGianBamGio"];
                                break;
                            }

                        }
                    }
                    foreach (DataRow rowct in dtnhansu.Rows)
                    {
                        MaMay = rowct.SafeField<string>("MaMay");
                        foreach (DataRow row in dtresult.Rows)
                        {
                            if (row.SafeField<string>("MaMay").ToString() == MaMay)
                            {
                                row[rowct.SafeField<string>("ColumnName")] = rowct["SLNhanSu"];

                                break;
                            }

                        }
                    }
                    return ExportexcelNangSuat(dtresult, lstmearge, 5, 2, "BÁO CÁO SỐ LIỆU NĂNG SUẤT", "", "exportnangsuat.xlsx");

                    //await  prs.exportexcel_Ver2Async(jSRuntime, dtresult, 7, 2, "", "ExportNangSuat.xlxs");
                    // var query
                    // columnnhansu = dtnhansu.AsEnumerable().GroupBy(p=>p.SafeField<string>)
                }
            }
            return null;
        }
        //xử lý excel xml
        private byte[] ExportexcelNangSuat(DataTable dt, List<MeargeReport> lstmearge, int rowStart, int columnStart, string Title, string GhiChu, string filename = "ExportToExcelNangSuat")
        {
            //for (int j = dt.Columns.Count - 1; j >= 0; j--)
            //{
            //    if (dt.Columns[j].ColumnName.Contains("STT") || dt.Columns[j].ColumnName.Contains("MaKhuVuc"))
            //    {
            //        dt.Columns.RemoveAt(j);
            //        dt.AcceptChanges();
            //    }
            //}

            if (rowStart < 3)
                rowStart = 3;
            using (var workbook = new XLWorkbook())
            {
                int rowEnd = rowStart + dt.Rows.Count;
                //int rowEnd = rowStart + dt.Columns.Count - 1;

                int columnEnd = columnStart + dt.Columns.Count - 1;



                var worksheet = workbook.AddWorksheet("Export");

                worksheet.Outline.SummaryVLocation = XLOutlineSummaryVLocation.Top;


                List<string> lst_rowgroup = new List<string>();
                int countrowrangebegin = rowStart + 1;//Vùng dữ liệu bắt đầu
                int countrowrangeend = rowStart;
                object[,] arr = new object[dt.Rows.Count + 1, dt.Columns.Count];//Tính luôn dòng Header
                                                                                //Chuyển dữ liệu từ DataTable vào mảng đối tượng
                                                                                //MessageBox.Show("test");
                                                                                //for (int c = 0; c < dt.Columns.Count; c++)
                                                                                //{

                //    //arr[0, c] = dt.Columns[c].ColumnName;
                //    var rowtieude = worksheet.Row(rowStart);
                //    rowtieude.Cell(columnStart + c).Value = dt.Columns[c].ColumnName;

                //}
                int rowbegindata = rowStart + 1;

                //double d = 0;


                worksheet.Cell(rowbegindata, columnStart).InsertTable(dt, false); // false = không tạo tên bảng Excel


                var rangeborder = worksheet.RangeUsed();
                rangeborder.Style.Border.InsideBorder = XLBorderStyleValues.Thin;
                rangeborder.Style.Border.OutsideBorder = XLBorderStyleValues.Thin;


                worksheet.Range(rowStart - 2, columnStart, rowStart - 2, columnEnd).Merge().FirstCell().SetValue(Title);
                worksheet.Range(rowStart - 2, columnStart, rowStart - 2, columnEnd).Merge().FirstCell()
               .SetValue(Title)
               .Style.Font.SetFontSize(16)
               .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);
                for (int i = 15 + columnStart; i <= columnEnd; i++)
                {
                    worksheet.Column(i).Style.Alignment.SetHorizontal(XLAlignmentHorizontalValues.Right);
                    worksheet.Column(i).Style.NumberFormat.Format = "#,##0.##;-#,##0.##;#";
                    worksheet.Column(i).AdjustToContents();


                }
                foreach (var it in lstmearge)
                {
                    worksheet.Range(rowStart, columnStart + it.IndexBegin, rowStart, columnStart + it.IndexEnd).Merge().FirstCell()
                   .SetValue(it.Name)
                   .Style.Font.SetFontSize(12)
                   .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                   ;
                }
                IXLRange rangemearge = worksheet.Range(rowStart, columnStart, rowStart, columnEnd);
                rangemearge.Style.Border.InsideBorder = XLBorderStyleValues.Thin;
                rangemearge.Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                rangemearge.Style.Fill.BackgroundColor = XLColor.LightGray;
                //worksheet.Range(rowStart - 1, columnStart, rowStart - 1, columnEnd).Merge().FirstCell()
                //.SetValue(GhiChu)
                //.Style.Font.SetFontSize(12)
                //.Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);



                IXLCell xLCellGhiChu = worksheet.Row(rowStart - 1).Cell(columnStart);
                xLCellGhiChu.Value = string.Format("{0}", GhiChu);
                xLCellGhiChu.Style.Font.Bold = true;
                xLCellGhiChu.Style.Font.FontSize = 12;
                worksheet.Range(rowStart + 1, columnStart, rowStart + 1, columnEnd).Style.Font.Bold = true;

                //DateTime now = DateTime.Now;
                //worksheet.Row(1).Cell(7).Value = now.Hour.ToString() + " giờ, " + now.Minute.ToString() + " phút, " + "Ngày " + now.Day.ToString() + " tháng " + now.Month.ToString() + " năm " + now.Year.ToString(); ;
                ////worksheet.Cells[1, 6] = now.Hour.ToString() + " giờ, " + now.Minute.ToString() + " phút, " + "Ngày " + now.Day.ToString() + " tháng " + now.Month.ToString() + " năm " + now.Year.ToString();
                ////Điền dữ liệu vào vùng đã thiết lập
                //worksheet.Row(5).Cell(7).Value = GhiChu;
                //Thiết lập vùng điền dữ liệu

                IXLRange range = worksheet.Range(rowStart, columnStart, rowbegindata + dt.Rows.Count, columnEnd);

                //range.Borders.LineStyle = Microsoft.Office.Interop.Excel.Constants.xlSolid;
                foreach (var column in worksheet.ColumnsUsed())
                {
                    column.AdjustToContents();
                }
                IXLRow row0 = worksheet.Row(rowStart);
                row0.Style.Font.Bold = true;
                using (var outputStream = new MemoryStream())
                {
                    workbook.SaveAs(outputStream);
                    outputStream.Position = 0; // Đặt lại vị trí của stream để đọc từ đầu

                    // Trả về tệp Excel để người dùng tải xuống
                    var fileContent = outputStream.ToArray();


                    return fileContent;


                }

            }


        }
        public byte[] ExportLXPExcelTest(List<LenXuongPhieuData> lstkehoach, List<LenXuongPhieuData> lsttonkho, string sheetTitle = "Sheet1")
        {
            using var workbook = new XLWorkbook();
            var ws = workbook.Worksheets.Add(sheetTitle);

            // ---------- Header ----------
            var headers = new[] { "", "Số KH", "TGLP", "SL LP", "SL XP", "TLCL" };
            for (int col = 0; col < headers.Length; col++)
            {
                ws.Cell(1, col + 1).Value = headers[col];
            }

            var headerRow = ws.Range(1, 1, 1, headers.Length);
            headerRow.Style.Font.Bold = true;
            headerRow.Style.Fill.BackgroundColor = XLColor.LightGray;
            headerRow.Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
            headerRow.Style.Border.InsideBorder = XLBorderStyleValues.Thin;

            // ---------- Data ----------
            int row = 2;
            foreach (var item in lstkehoach)
            {
                ws.Cell(row, 1).Value = item.TenChiTiet;
                ws.Cell(row, 2).Value = item.SoKH;
                if (item.SLCL.HasValue)
                    ws.Cell(row, 3).Value = item.SLCL.Value;
                else
                    ws.Cell(row, 3).Value = Blank.Value; // cell sẽ trống, không phải "0"
                if (item.SLLP.HasValue)
                    ws.Cell(row, 4).Value = item.SLLP.Value;
                else
                    ws.Cell(row, 4).Value = Blank.Value; // cell sẽ trống, không phải "0"
                if (item.SLXP.HasValue)
                    ws.Cell(row, 5).Value = item.SLLP.Value;
                else
                    ws.Cell(row, 5).Value = Blank.Value; // cell sẽ trống, không phải "0"
                //ws.Cell(row, 3).Value = item.TGLP.HasValue ? item.TGLP.Value : 0;
                //ws.Cell(row, 4).Value = item.SLLP.HasValue ? item.SLLP.Value : 0;
                //ws.Cell(row, 5).Value = item.SLXP.HasValue ? item.SLXP.Value : 0;

                if (item.SLCL.HasValue)
                {
                    var cell = ws.Cell(row, 6);
                    cell.Value = item.SLCL.Value;
                    cell.Style.NumberFormat.Format = "0%";
                }

                row++;
            }

            int lastRow = row - 1;

            // Border cho toàn bộ vùng dữ liệu
            if (lastRow >= 2)
            {
                var dataRange = ws.Range(1, 1, lastRow, headers.Length);
                dataRange.Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                dataRange.Style.Border.InsideBorder = XLBorderStyleValues.Thin;

                // ---------- Icon Set cho cột TLCL (cột 6) ----------
                var tlclRange = ws.Range(2, 6, lastRow, 6);

                tlclRange.AddConditionalFormat()
      .IconSet(XLIconSetStyle.ThreeSymbols2, true, false)
      .AddValue(XLCFIconSetOperator.EqualOrGreaterThan, 0, XLCFContentType.Number)
      .AddValue(XLCFIconSetOperator.GreaterThan, 0.03, XLCFContentType.Number)
      .AddValue(XLCFIconSetOperator.GreaterThan, 0.03, XLCFContentType.Number);
                // Nếu icon bị SAI MÀU (giá trị cao lại xanh) -> đổi reverse thành false.
                // Nếu icon bị SAI HÌNH (có viền tròn) -> đổi ThreeSymbols2 thành ThreeSymbols.
            }

            ws.Columns().AdjustToContents();

            using var ms = new MemoryStream();
            workbook.SaveAs(ms);
            return ms.ToArray();
        }
        public XLWorkbook LXPExportXLWorkbook(List<LenXuongPhieuData> lstkehoach, List<LenXuongPhieuData> lsttonkho, string sheetTitle = "Sheet1")
        {
            DataTable dt = LXP_XuLyListToDataTalePivot(lstkehoach, lsttonkho);
            int rowStart = 4;
            int columnStart = 2;
            string Title = "BÁO CÁO THỐNG KÊ";
            var workbook = new XLWorkbook();


            int rowEnd = rowStart + dt.Rows.Count;
            //int rowEnd = rowStart + dt.Columns.Count - 1;
            int columnEnd = columnStart + dt.Columns.Count - 1;
            var worksheet = workbook.AddWorksheet("Export");
            worksheet.Style.Font.FontName = "Times New Roman";
            worksheet.Style.Font.FontSize = 12;
            worksheet.Outline.SummaryVLocation = XLOutlineSummaryVLocation.Top;
            List<string> lst_rowgroup = new List<string>();
            int countrowrangebegin = rowStart + 1;//Vùng dữ liệu bắt đầu
            int countrowrangeend = rowStart;
            object[,] arr = new object[dt.Rows.Count + 1, dt.Columns.Count];//Tính luôn dòng Header
                                                                            //Chuyển dữ liệu từ DataTable vào mảng đối tượng
                                                                            //MessageBox.Show("test");
                                                                            //for (int c = 0; c < dt.Columns.Count; c++)
                                                                            //{

            //int rowbegindata = rowStart + 1;

            worksheet.Cell(rowStart, columnStart).InsertTable(dt, false); // false = không tạo tên bảng Excel


            var rangeborder = worksheet.RangeUsed();
            rangeborder.Style.Border.InsideBorder = XLBorderStyleValues.Thin;
            rangeborder.Style.Border.OutsideBorder = XLBorderStyleValues.Thin;


            worksheet.Range(rowStart - 2, columnStart, rowStart - 2, columnEnd).Merge().FirstCell().SetValue(Title);
            worksheet.Range(rowStart - 2, columnStart, rowStart - 2, columnEnd).Merge().FirstCell()
           .SetValue(Title)
           .Style.Font.SetFontSize(16)
           .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);

            string GhiChu = string.Format("(Theo dõi đồng bộ chi tiết theo kế hoạch ngày {0})", DateTime.Now.ToString("dd/MM/yy HH:mm"));
            worksheet.Range(rowStart - 1, columnStart, rowStart - 1, columnEnd).Merge().FirstCell().SetValue(GhiChu);
            worksheet.Range(rowStart - 1, columnStart, rowStart - 1, columnEnd).Merge().FirstCell()
           .SetValue(GhiChu)
            .Style.Font.SetFontSize(12)
           .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);


            //IXLRange rangemearge = worksheet.Range(rowStart, columnStart, rowStart, columnEnd);
            //rangemearge.Style.Border.InsideBorder = XLBorderStyleValues.Thin;
            //rangemearge.Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
            //rangemearge.Style.Fill.BackgroundColor = XLColor.LightGray;


            IXLCell xLCellGhiChu = worksheet.Row(rowStart - 1).Cell(columnStart);
            xLCellGhiChu.Value = string.Format("{0}", "");
            xLCellGhiChu.Style.Font.Bold = true;
            xLCellGhiChu.Style.Font.FontSize = 12;
            worksheet.Range(rowStart, columnStart, rowStart, columnEnd).Style.Font.Bold = true;

            //DateTime now = DateTime.Now;
            //worksheet.Row(1).Cell(7).Value = now.Hour.ToString() + " giờ, " + now.Minute.ToString() + " phút, " + "Ngày " + now.Day.ToString() + " tháng " + now.Month.ToString() + " năm " + now.Year.ToString(); ;
            ////worksheet.Cells[1, 6] = now.Hour.ToString() + " giờ, " + now.Minute.ToString() + " phút, " + "Ngày " + now.Day.ToString() + " tháng " + now.Month.ToString() + " năm " + now.Year.ToString();
            ////Điền dữ liệu vào vùng đã thiết lập
            //worksheet.Row(5).Cell(7).Value = GhiChu;
            //Thiết lập vùng điền dữ liệu

            IXLRange range = worksheet.Range(rowStart, columnStart, rowStart + dt.Rows.Count, columnEnd);
            worksheet.Columns(columnStart, columnStart + 4).Hide();
            //Tô màu
            List<int> lstcolumnicon = new List<int>();
            for (int i = 0; i < dt.Columns.Count; i++)
            {
                if (dt.Columns[i].ColumnName.Contains("SoKH"))
                {
                    IXLRange xLRange = worksheet.Range(
                        rowStart + 1,
                        columnStart + i,
                        rowEnd,
                        columnStart + i
                    );
                    xLRange.Style.Fill.BackgroundColor = XLColor.LightGray;
                    //worksheet.Column(columnStart+ i + 1).Style.Fill.BackgroundColor = XLColor.Gray;
                    xLRange.Style.Font.Bold = true;
                    IXLRange xLRangeformat = worksheet.Range(
                       rowStart + 1,
                       columnStart + i + 1,
                       rowEnd,
                       columnStart + i + 5
                   );

                    xLRangeformat.Style.NumberFormat.Format = "_-* #,##0_-;-* #,##0_-;_-* \"-\"??_-;_-@_-";
                    xLRangeformat.Style.Alignment.SetHorizontal(XLAlignmentHorizontalValues.Right);
                }
                //Format number

                //Set icon cho từng cột
                if (dt.Columns[i].ColumnName.Contains("TLCL"))
                {

                    IXLRange xLRange = worksheet.Range(
                        rowStart + 1,
                        columnStart + i,
                        rowEnd + 1,
                        columnStart + i
                    );
                    xLRange.AddConditionalFormat()
                   .IconSet(XLIconSetStyle.ThreeSymbols2, true, false)
                   .AddValue(XLCFIconSetOperator.EqualOrGreaterThan, 0, XLCFContentType.Number)
                   .AddValue(XLCFIconSetOperator.GreaterThan, 0.03, XLCFContentType.Number)
                   .AddValue(XLCFIconSetOperator.GreaterThan, 0.03, XLCFContentType.Number);
                    xLRange.Style.NumberFormat.Format = "0%";
                    //worksheet.Column(columnStart + i).Width = 20;
                    lstcolumnicon.Add(columnStart + i);
                }
            }
            //worksheet.Range(rowStart + 1, 8, rowEnd, 10).Style.Fill.BackgroundColor = XLColor.Red;
            worksheet.Range(rowStart + 1, 8, rowEnd, 11).Style.NumberFormat.Format = "_-* #,##0_-;-* #,##0_-;_-* \"-\"??_-;_-@_-";
            worksheet.Range(rowStart + 1, 8, rowEnd, 11).Style.Alignment.SetHorizontal(XLAlignmentHorizontalValues.Right);
            //Lấy dòng đầu tiên của từng sản phẩm
            List<int> indexes = dt.AsEnumerable()
            .Select((row, index) => new { row, index })
            .Where(x => x.row.Field<int>("STT") == 0)
            .Select(x => x.index)
            .ToList();
            foreach (var index in indexes)
            {
                IXLRange xLRange = worksheet.Range(
                        rowStart + index + 1,
                        columnStart,
                        rowStart + index + 1,
                        columnEnd
                    );
                xLRange.Style.Fill.BackgroundColor = XLColor.LightGray;

                xLRange.Style.Font.Bold = true;
            }
            //Tạo group level
            int totalRows = dt.Rows.Count;
            for (int i = 0; i < indexes.Count; i++)
            {
                int startIndex = indexes[i];
                int endIndex = (i < indexes.Count - 1) ? indexes[i + 1] - 1 : totalRows - 1;

                int excelStartRow = startIndex + rowStart + 2;//do dòng đầu là tieu đề, và excel lệch 1 đơn vị so với bảng
                int excelEndRow = endIndex + rowStart + 1;

                if (excelEndRow >= excelStartRow) // chỉ group khi có từ 2 dòng trở lên
                {
                    worksheet.Rows(excelStartRow, excelEndRow).Group();
                    worksheet.Rows(excelStartRow, excelEndRow).Collapse();
                }
            }

            //Xử lý format Icon theo điều kiện
            //range.Borders.LineStyle = Microsoft.Office.Interop.Excel.Constants.xlSolid;
            foreach (var column in worksheet.ColumnsUsed())
            {
                column.AdjustToContents();
            }
            worksheet.Column(1).Width = 3;
            worksheet.Column(7).Width = 30;
            foreach (var column in lstcolumnicon)
            {
                worksheet.Column(column).Width = 8;
            }
            worksheet.SheetView.FreezeColumns(7);
            worksheet.SheetView.FreezeRows(rowStart);
            IXLRow row0 = worksheet.Row(rowStart);
            row0.Style.Font.Bold = true;
            return workbook;


        }
        public byte[] ExportLXPExcel(List<LenXuongPhieuData> lstkehoach, List<LenXuongPhieuData> lsttonkho, string sheetTitle = "Sheet1")
        {
            var workbook = LXPExportXLWorkbook(lstkehoach, lsttonkho, sheetTitle);
            using (var outputStream = new MemoryStream())
            {
                workbook.SaveAs(outputStream);
                outputStream.Position = 0; // Đặt lại vị trí của stream để đọc từ đầu

                // Trả về tệp Excel để người dùng tải xuống
                var fileContent = outputStream.ToArray();
                return fileContent;
            }
        }
        public string ExportLXPHtml(List<LenXuongPhieuData> lstkehoach, List<LenXuongPhieuData> lsttonkho, string sheetTitle = "Sheet1")
        {
            var workbook = LXPExportXLWorkbook(lstkehoach, lsttonkho, sheetTitle);
            ExcelToHtmlConverter excelToHtmlConverter = new ExcelToHtmlConverter();
            return excelToHtmlConverter.ConvertToHtml(workbook, null, 1, 4);
        }
        public DataTable LXP_XuLyListToDataTalePivot(List<LenXuongPhieuData> lstkehoach, List<LenXuongPhieuData> lsttonkho)
        {
            // 1. Gom nhóm theo MaCT + TenChiTiet


            // 2. Xác định số cột SoKH tối đa để tạo đủ cột
            // int maxCount = groups.Count > 0 ? groups.Max(g => g.Details.Count) : 0;

            // 3. Tạo cấu trúc bảng
            //tính số chu kỳ tối đa
            var querychuky = lstkehoach.GroupBy(p => new { MaSP = p.MaSP, SoKH = p.SoKH })
                .GroupBy(p => new { MaSPGr = p.Key.MaSP })
                .Select(p => new { MaSP = p.Key.MaSPGr, SoKeHoachMax = p.Count() }).ToList();

            int maxChuKy = querychuky.Max(p => p.SoKeHoachMax);
            var table = new DataTable();

            table.Columns.Add("STT", typeof(int));
            table.Columns.Add("He", typeof(string));
            table.Columns.Add("MaCT", typeof(string));
            table.Columns.Add("MaSP", typeof(string));
            table.Columns.Add("TenSP", typeof(string));
            table.Columns.Add("TenChiTiet", typeof(string));
            table.Columns.Add("SoLuongCT", typeof(decimal));
            table.Columns.Add("KTG_TK", typeof(decimal));
            table.Columns.Add("KTG_HM", typeof(decimal));
            table.Columns.Add("TonMB", typeof(decimal));
            table.Columns["MaCT"].Caption = "Mã chi tiết";
            table.Columns["TenSP"].Caption = "Tên SP";
            table.Columns["TenChiTiet"].Caption = "Tên chi tiết";
            table.Columns["SoLuongCT"].Caption = "SLCT";
            table.Columns["KTG_TK"].Caption = "Tồn KTG";
            table.Columns["KTG_HM"].Caption = "Hàng mượn";
            table.Columns["TonMB"].Caption = "Tồn ĐV";
            int beginchuky = table.Columns.Count;
            int OneChuKy = 6;
            for (int i = 1; i <= maxChuKy; i++)
            {
                table.Columns.Add($"SoKH{i}", typeof(string));
                table.Columns[$"SoKH{i}"].Caption = "Số KH";
                table.Columns.Add($"TGLP{i}", typeof(decimal));
                table.Columns[$"TGLP{i}"].Caption = "TGLP";

                table.Columns.Add($"SLKH{i}", typeof(string));
                table.Columns[$"SLKH{i}"].Caption = "SL KH";

                table.Columns.Add($"SLLP{i}", typeof(decimal));
                table.Columns[$"SLLP{i}"].Caption = "SL LP";
                table.Columns.Add($"SLXP{i}", typeof(decimal));
                table.Columns[$"SLXP{i}"].Caption = "SL XP";
                table.Columns.Add($"TLCL{i}", typeof(decimal));
                table.Columns[$"TLCL{i}"].Caption = "TLCL";
            }
            int totalcolumn = table.Columns.Count;
            // 4. Đổ dữ liệu tồn kho vào bảng
            int k = 1;
            foreach (var it in lsttonkho)
            {
                var row = table.NewRow();
                row["STT"] = k;
                row["He"] = it.He;
                row["MaCT"] = it.MaCT;
                row["MaSP"] = it.MaSP;
                row["TenSP"] = it.TenSP;
                row["TenChiTiet"] = it.TenChiTiet;
                row["SoLuongCT"] = it.SoLuongCT;
                row["KTG_TK"] = it.KTG_TK;
                row["KTG_HM"] = it.KTG_HM;
                row["TonMB"] = it.TonMB;
                table.Rows.Add(row);
                k++;
            }
            Dictionary<string, List<LenXuongPhieuData>> dict = lstkehoach
              .GroupBy(x => x.MaSP)
              .ToDictionary(
                  g => g.Key,
                  g => g.OrderBy(x => x.SoKH).ToList()
              );
            //chuyển thành tổng
            foreach (var item in dict)
            {
                //Tạo dòng đầu tiên
                if (dict.TryGetValue(item.Key, out List<LenXuongPhieuData> lst))
                {
                    List<KeHoachIndex> lstkhindex = new List<KeHoachIndex>();

                    var rowfirst = table.NewRow();
                    rowfirst["STT"] = 0;
                    rowfirst["He"] = lst[0].He;
                    rowfirst["MaSP"] = item.Key;
                    rowfirst["TenSP"] = lst[0].TenSP;
                    rowfirst["TenChiTiet"] = lst[0].TenSP;//Ghi  tên SP lên tên chi tiết để lát đổ vào excel tên sp nó nằm trên
                    var querysokh = lst.GroupBy(p => new { SoKH = p.SoKH })
                        .Select(p => new { SoKH = p.Key.SoKH, NgayMin = p.Min(n => n.NgayMin) })
                        .OrderBy(p => p.NgayMin)
                        .ToList();
                    //Xử lý chuyển thành bảng
                    int countchuky = beginchuky;

                    foreach (var it in querysokh)
                    {
                        //Tạo 1 dòng để map data
                        KeHoachIndex keHoachIndex = new KeHoachIndex();
                        keHoachIndex.SoKH = it.SoKH;
                        keHoachIndex.Indexbegin = countchuky;
                        lstkhindex.Add(keHoachIndex);

                        rowfirst[countchuky] = it.NgayMin.Value.ToString("dd/MM");
                        rowfirst[countchuky + 1] = Math.Round((DateTime.Now - it.NgayMin.Value).TotalDays, 0);
                        //rowfirst[countchuky + 2] = lst[0].MaMauKH;

                        countchuky = countchuky + OneChuKy;

                    }

                    foreach (var it in lst)
                    {
                        int indexbegin = lstkhindex.FirstOrDefault(p => p.SoKH == it.SoKH).Indexbegin;
                        DataRow row = table.Select("MaCT='" + it.MaCT + "'").FirstOrDefault();
                        if (row != null)
                        {
                            row[indexbegin] = it.SoKH;
                            row[indexbegin + 1] = it.SLNgay == null ? DBNull.Value : it.SLNgay.Value;
                            row[indexbegin + 2] = it.SLKH == null ? DBNull.Value : (it.SLKH - it.SLLP <= 0 ? string.Format("✔️ {0}", string.Format("{0:#,#}",Math.Round(it.SLKH.Value,0))) : string.Format("{0:#,#}", Math.Round(it.SLKH.Value, 0)));
                            row[indexbegin + 3] = it.SLLP == null ? DBNull.Value : it.SLLP.Value;
                            row[indexbegin + 4] = it.SLXP == null ? DBNull.Value : it.SLXP.Value;
                            row[indexbegin + 5] = it.SLCL == null ? DBNull.Value : it.SLCL.Value;
                        }
                        //table.Rows.Add(row);
                    }
                    table.Rows.Add(rowfirst);
                    lstkhindex.Clear();
                }
            }
            table.DefaultView.Sort = "He asc,MaSP asc,STT ASC";
            DataTable dtSorted = table.DefaultView.ToTable();
            return dtSorted;
        }



        public byte[] ExportKHTongQuatExcel(List<KeHoachData> lstkehoach, List<KeHoachData> lsttonkho, List<KeHoachMaMau> lstmamau, string sheetTitle = "Sheet1")
        {
            var workbook = KHTongQuatExportXLWorkbook(lstkehoach, lsttonkho, lstmamau, sheetTitle);
            using (var outputStream = new MemoryStream())
            {
                workbook.SaveAs(outputStream);
                outputStream.Position = 0; // Đặt lại vị trí của stream để đọc từ đầu

                // Trả về tệp Excel để người dùng tải xuống
                var fileContent = outputStream.ToArray();
                return fileContent;
            }
        }
        public string ExportKeHoachTongQuatHtml(List<KeHoachData> lstkehoach, List<KeHoachData> lsttonkho, List<KeHoachMaMau> lstmamau, string sheetTitle = "Sheet1")
        {
            var workbook = KHTongQuatExportXLWorkbook(lstkehoach, lsttonkho, lstmamau, sheetTitle);
            ExcelToHtmlConverter excelToHtmlConverter = new ExcelToHtmlConverter();
            return excelToHtmlConverter.ConvertToHtml(workbook, null, 1, 4);
        }
      
        public XLWorkbook KHTongQuatExportXLWorkbook(List<KeHoachData> lstkehoach, List<KeHoachData> lsttonkho, List<KeHoachMaMau> lstmamau, string sheetTitle = "Sheet1")
        {
            DataTable dt = KHTongQuat_XuLyListToDataTalePivot(lstkehoach, lsttonkho, lstmamau);
            int rowStart = 4;
            int columnStart = 2;
            int ChuKyOne = 6;
            string Title = "BÁO CÁO THỐNG KÊ";
            var workbook = new XLWorkbook();


            int rowEnd = rowStart + dt.Rows.Count;
            //int rowEnd = rowStart + dt.Columns.Count - 1;
            int columnEnd = columnStart + dt.Columns.Count - 1;
            var worksheet = workbook.AddWorksheet("Export");
            worksheet.Style.Font.FontName = "Times New Roman";
            worksheet.Style.Font.FontSize = 12;
            worksheet.Outline.SummaryVLocation = XLOutlineSummaryVLocation.Top;
            List<string> lst_rowgroup = new List<string>();
            int countrowrangebegin = rowStart + 1;//Vùng dữ liệu bắt đầu
            int countrowrangeend = rowStart;
            object[,] arr = new object[dt.Rows.Count + 1, dt.Columns.Count];//Tính luôn dòng Header
                                                                            //Chuyển dữ liệu từ DataTable vào mảng đối tượng
                                                                            //MessageBox.Show("test");
                                                                            //for (int c = 0; c < dt.Columns.Count; c++)
                                                                            //{

            //int rowbegindata = rowStart + 1;

            worksheet.Cell(rowStart, columnStart).InsertTable(dt, false); // false = không tạo tên bảng Excel


            var rangeborder = worksheet.RangeUsed();
            rangeborder.Style.Border.InsideBorder = XLBorderStyleValues.Thin;
            rangeborder.Style.Border.OutsideBorder = XLBorderStyleValues.Thin;


            //worksheet.Range(rowStart - 2, columnStart, rowStart - 2, columnEnd).Merge().FirstCell().SetValue(Title);
            
            worksheet.Range(rowStart - 2, columnStart + 5, rowStart - 2, columnStart + 5)
           .SetValue(Title)
           .Style.Font.SetFontSize(16)

           .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left);
            worksheet.Range(rowStart - 2, columnStart + 5, rowStart - 2, columnStart + 5).Style.Font.Bold = true;
            string GhiChu = string.Format("(Ngày {0},Lưu ý: số lượng trong báo cáo được tính theo bộ)", DateTime.Now.ToString("dd/MM/yy HH:mm"));
            worksheet.Range(rowStart - 1, columnStart+5, rowStart - 1, columnStart + 5).SetValue(GhiChu);

            worksheet.Style.Font.SetFontSize(12);
          


            //IXLRange rangemearge = worksheet.Range(rowStart, columnStart, rowStart, columnEnd);
            //rangemearge.Style.Border.InsideBorder = XLBorderStyleValues.Thin;
            //rangemearge.Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
            //rangemearge.Style.Fill.BackgroundColor = XLColor.LightGray;


            IXLCell xLCellGhiChu = worksheet.Row(rowStart - 1).Cell(columnStart);
            xLCellGhiChu.Value = string.Format("{0}", "");
            xLCellGhiChu.Style.Font.Bold = true;
            xLCellGhiChu.Style.Font.Italic = true;
            xLCellGhiChu.Style.Font.FontSize = 12;
            worksheet.Range(rowStart, columnStart, rowStart, columnEnd).Style.Font.Bold = true;

            //DateTime now = DateTime.Now;
            //worksheet.Row(1).Cell(7).Value = now.Hour.ToString() + " giờ, " + now.Minute.ToString() + " phút, " + "Ngày " + now.Day.ToString() + " tháng " + now.Month.ToString() + " năm " + now.Year.ToString(); ;
            ////worksheet.Cells[1, 6] = now.Hour.ToString() + " giờ, " + now.Minute.ToString() + " phút, " + "Ngày " + now.Day.ToString() + " tháng " + now.Month.ToString() + " năm " + now.Year.ToString();
            ////Điền dữ liệu vào vùng đã thiết lập
            //worksheet.Row(5).Cell(7).Value = GhiChu;
            //Thiết lập vùng điền dữ liệu

            IXLRange range = worksheet.Range(rowStart, columnStart, rowStart + dt.Rows.Count, columnEnd);
            worksheet.Columns(columnStart, columnStart + 4).Hide();
            //Tô màu
            List<int> lstcolumnicon = new List<int>();
            for (int i = 0; i < dt.Columns.Count; i++)
            {
                if (dt.Columns[i].ColumnName.Contains("SoKH"))
                {
                    IXLRange xLRange = worksheet.Range(
                        rowStart + 1,
                        columnStart + i,
                        rowEnd,
                        columnStart + i
                    );
                    xLRange.Style.Fill.BackgroundColor = XLColor.LightGray;
                    //worksheet.Column(columnStart+ i + 1).Style.Fill.BackgroundColor = XLColor.Gray;
                    xLRange.Style.Font.Bold = true;
                    IXLRange xLRangeformat = worksheet.Range(
                       rowStart + 1,
                       columnStart + i + 1,
                       rowEnd,
                       columnStart + i + 4
                   );

                    xLRangeformat.Style.NumberFormat.Format = "_-* #,##0_-;-* #,##0_-;_-* \"-\"??_-;_-@_-";
                    xLRangeformat.Style.Alignment.SetHorizontal(XLAlignmentHorizontalValues.Right);
                }
                //Format number

                //Set icon cho từng cột
                if (dt.Columns[i].ColumnName.Contains("TyLe"))
                {

                    IXLRange xLRange = worksheet.Range(
                        rowStart + 1,
                        columnStart + i,
                        rowEnd + 1,
                        columnStart + i
                    );
                    var barColor = XLColor.FromHtml("#FFFF00");

                    xLRange.AddConditionalFormat()
                        .DataBar(barColor, barColor, showBarOnly: false) // 2 màu giống nhau -> ép solid fill
                        .LowestValue()   // Min = Automatic
                        .HighestValue(); // Max = Automatic



                    // xLRange.AddConditionalFormat()
                    //.IconSet(XLIconSetStyle.ThreeSymbols2, true, false)
                    //.AddValue(XLCFIconSetOperator.EqualOrGreaterThan, 0, XLCFContentType.Number)
                    //.AddValue(XLCFIconSetOperator.GreaterThan, 0.03, XLCFContentType.Number)
                    //.AddValue(XLCFIconSetOperator.GreaterThan, 0.03, XLCFContentType.Number);
                    xLRange.Style.NumberFormat.Format = "0%";
                    //worksheet.Column(columnStart + i).Width = 20;
                    lstcolumnicon.Add(columnStart + i);
                }
            }
            //worksheet.Range(rowStart + 1, 8, rowEnd, 10).Style.Fill.BackgroundColor = XLColor.Red;
            worksheet.Range(rowStart + 1, 8, rowEnd, 10).Style.NumberFormat.Format = "_-* #,##0_-;-* #,##0_-;_-* \"-\"??_-;_-@_-";
            worksheet.Range(rowStart + 1, 8, rowEnd, 10).Style.Alignment.SetHorizontal(XLAlignmentHorizontalValues.Right);
            //Lấy dòng đầu tiên của từng sản phẩm
            List<int> indexes = dt.AsEnumerable()
            .Select((row, index) => new { row, index })
            .Where(x => x.row.Field<int>("STT") == 0)
            .Select(x => x.index)
            .ToList();
            bool IsKeHoachMau = lstmamau.Any();

            //Xử lý màu
            if (IsKeHoachMau)
            {
                foreach (var index in indexes)
                {

                    for (int j = 0; j < dt.Columns.Count; j++)
                    {
                        if (dt.Columns[j].ColumnName.Contains("SoKH"))
                        {
                            bool ismau = false;
                            string SoKH = dt.Rows[index][j].ToString();
                            if (!string.IsNullOrEmpty(SoKH))
                            {
                                var querymau = lstmamau.Where(x => x.ID.StartsWith(SoKH)).FirstOrDefault();
                                if (querymau != null)
                                {
                                    ismau = true;
                                    string Colorhex = querymau.ColorHex;
                                    if (string.IsNullOrEmpty(Colorhex))
                                        Colorhex = "#BFBFBF";
                                    IXLRange xLRange = worksheet.Range(
                                       rowStart + index + 1,
                                       columnStart + j,
                                       rowStart + index + 1,
                                       columnStart + j + 5);
                                    xLRange.Merge().FirstCell().SetValue(querymau.TenMau?.ToUpper());
                                    xLRange.Style.Fill.SetBackgroundColor(XLColor.FromHtml(Colorhex));
                                    //xLRange.Style.Fill.BackgroundColor = XLColor.FromHtml(Colorhex);
                                    xLRange.Style.Font.FontColor = XLColor.FromHtml(querymau.ColorText);
                                    xLRange.Style.Font.Bold = true;

                                }
                            }
                            if (!ismau)
                            {
                                if (!string.IsNullOrEmpty(SoKH))
                                {
                                    IXLRange xLRange = worksheet.Range(
                                       rowStart + index + 1,
                                       columnStart + j,
                                       rowStart + index + 1,
                                       columnStart + j + 5);
                                    xLRange.Style.Fill.BackgroundColor = XLColor.LightGray;
                                }
                            }
                        }
                    }
                }


            }
            else
            {
                foreach (var index in indexes)
                {
                    IXLRange xLRange = worksheet.Range(
                    rowStart + index + 1,
                    columnStart,
                    rowStart + index + 1,
                    columnEnd
                );
                    xLRange.Style.Fill.BackgroundColor = XLColor.LightGray;

                    xLRange.Style.Font.Bold = true;
                }
            }
            foreach (var index in indexes)
            {
                worksheet.Row(rowStart + index + 1).Style.Font.Bold = true;
            }
            //Tạo group level
            int totalRows = dt.Rows.Count;
            for (int i = 0; i < indexes.Count; i++)
            {
              
                int startIndex = indexes[i];
                int endIndex = (i < indexes.Count - 1) ? indexes[i + 1] - 1 : totalRows - 1;

                int excelStartRow = startIndex + rowStart + 2;//do dòng đầu là tieu đề, và excel lệch 1 đơn vị so với bảng
                int excelEndRow = endIndex + rowStart + 1;

                if (excelEndRow >= excelStartRow) // chỉ group khi có từ 2 dòng trở lên
                {
                    worksheet.Rows(excelStartRow, excelEndRow).Group();
                    worksheet.Rows(excelStartRow, excelEndRow).Collapse();
                }
            }

            //Xử lý format Icon theo điều kiện
            //range.Borders.LineStyle = Microsoft.Office.Interop.Excel.Constants.xlSolid;
            foreach (var column in worksheet.ColumnsUsed())
            {
                column.AdjustToContents();
            }
            worksheet.Column(1).Width = 3;
            worksheet.Column(7).Width = 30;
            foreach (var column in lstcolumnicon)
            {
                worksheet.Column(column).Width = 8;
            }
            worksheet.SheetView.FreezeColumns(7);
            worksheet.SheetView.FreezeRows(rowStart);
            IXLRow row0 = worksheet.Row(rowStart);
            row0.Style.Font.Bold = true;
            return workbook;


        }

        public XLWorkbook NoLenChuyenExportXLWorkbook(List<KeHoachData> lstkehoach,  List<KeHoachMaMau> lstmamau, string sheetTitle = "Sheet1")
        {
            DataTable dt = NoLenChuyen_XuLyListToDataTalePivot(lstkehoach, lstmamau);
            int rowStart = 4;
            int columnStart = 2;
            int ChuKyOne = 6;
            string Title = "BÁO CÁO THỐNG KÊ";
            var workbook = new XLWorkbook();


            int rowEnd = rowStart + dt.Rows.Count;
            //int rowEnd = rowStart + dt.Columns.Count - 1;
            int columnEnd = columnStart + dt.Columns.Count - 1;
            var worksheet = workbook.AddWorksheet("Export");
            worksheet.Style.Font.FontName = "Times New Roman";
            worksheet.Style.Font.FontSize = 12;
            worksheet.Outline.SummaryVLocation = XLOutlineSummaryVLocation.Top;
            List<string> lst_rowgroup = new List<string>();
            int countrowrangebegin = rowStart + 1;//Vùng dữ liệu bắt đầu
            int countrowrangeend = rowStart;
            object[,] arr = new object[dt.Rows.Count + 1, dt.Columns.Count];//Tính luôn dòng Header
                                                                            //Chuyển dữ liệu từ DataTable vào mảng đối tượng
                                                                            //MessageBox.Show("test");
                                                                            //for (int c = 0; c < dt.Columns.Count; c++)
                                                                            //{

            //int rowbegindata = rowStart + 1;

            worksheet.Cell(rowStart, columnStart).InsertTable(dt, false); // false = không tạo tên bảng Excel


            var rangeborder = worksheet.RangeUsed();
            rangeborder.Style.Border.InsideBorder = XLBorderStyleValues.Thin;
            rangeborder.Style.Border.OutsideBorder = XLBorderStyleValues.Thin;


            worksheet.Range(rowStart - 2, columnStart+5, rowStart - 2, columnStart + 5).SetValue(Title);
            worksheet.Range(rowStart - 2, columnStart + 5, rowStart - 2, columnStart + 5)
           .Style.Font.SetFontSize(16)
           .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);
            worksheet.Style.Font.Bold = true;
            string GhiChu = string.Format("(Ngày: {0}, Lưu ý báo cáo được tính theo số lượng)", DateTime.Now.ToString("dd/MM/yy HH:mm"));
            worksheet.Range(rowStart - 1, 7, rowStart - 1, 7).SetValue(GhiChu);
            //IXLRange rangemearge = worksheet.Range(rowStart, columnStart, rowStart, columnEnd);
            //rangemearge.Style.Border.InsideBorder = XLBorderStyleValues.Thin;
            //rangemearge.Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
            //rangemearge.Style.Fill.BackgroundColor = XLColor.LightGray;
            IXLCell xLCellGhiChu = worksheet.Row(rowStart - 1).Cell(columnStart);
            xLCellGhiChu.Value = string.Format("{0}", "");
            xLCellGhiChu.Style.Font.Bold = true;
            xLCellGhiChu.Style.Font.FontSize = 12;
            xLCellGhiChu.Style.Font.Italic = true;
            worksheet.Range(rowStart, columnStart, rowStart, columnEnd).Style.Font.Bold = true;

            //DateTime now = DateTime.Now;
            //worksheet.Row(1).Cell(7).Value = now.Hour.ToString() + " giờ, " + now.Minute.ToString() + " phút, " + "Ngày " + now.Day.ToString() + " tháng " + now.Month.ToString() + " năm " + now.Year.ToString(); ;
            ////worksheet.Cells[1, 6] = now.Hour.ToString() + " giờ, " + now.Minute.ToString() + " phút, " + "Ngày " + now.Day.ToString() + " tháng " + now.Month.ToString() + " năm " + now.Year.ToString();
            ////Điền dữ liệu vào vùng đã thiết lập
            //worksheet.Row(5).Cell(7).Value = GhiChu;
            //Thiết lập vùng điền dữ liệu

            IXLRange range = worksheet.Range(rowStart, columnStart, rowStart + dt.Rows.Count, columnEnd);
            worksheet.Columns(columnStart, columnStart + 4).Hide();
            //Tô màu
            //List<int> lstcolumnicon = new List<int>();
            #region
            for (int i = 0; i < dt.Columns.Count; i++)
            {
                if (dt.Columns[i].ColumnName.Contains("SLTon"))
                {
                    IXLRange xLRange = worksheet.Range(
                        rowStart + 1,
                        columnStart + i,
                        rowEnd,
                        columnStart + i
                    );
                   // xLRange.Style.Fill.BackgroundColor = XLColor.LightGray;
                    //worksheet.Column(columnStart+ i + 1).Style.Fill.BackgroundColor = XLColor.Gray;
                    xLRange.Style.Font.Bold = true;
                    xLRange.Style.Font.FontColor = XLColor.FromHtml("#0000FF");
                }
                //Format number

                //Set icon cho từng cột

            }
            #endregion
            //worksheet.Range(rowStart + 1, 8, rowEnd, 10).Style.Fill.BackgroundColor = XLColor.Red;
            worksheet.Range(rowStart + 1, 8, rowEnd, columnEnd).Style.NumberFormat.Format = "_-* #,##0_-;-* #,##0_-;_-* \"-\"??_-;_-@_-";
            worksheet.Range(rowStart + 1, 8, rowEnd, columnEnd).Style.Alignment.SetHorizontal(XLAlignmentHorizontalValues.Right);
            //Lấy dòng đầu tiên của từng sản phẩm
            List<int> indexes = dt.AsEnumerable()
            .Select((row, index) => new { row, index })
            .Where(x => x.row.Field<int>("STT") == 0)
            .Select(x => x.index)
            .ToList();
            bool IsKeHoachMau = lstmamau.Any();

            //Xử lý màu
            if (IsKeHoachMau)
            {
                foreach (var index in indexes)
                {

                    for (int j = 0; j < dt.Columns.Count; j++)
                    {
                        if (dt.Columns[j].ColumnName.Contains("SLTon"))
                        {
                            bool ismau = false;

                            string ID = dt.Rows[index][j].ToString();//Do mã màu đã truyền vào ID để cùng dạng số với cột này
                            if (!string.IsNullOrEmpty(ID))
                            {
                                var querymau = lstmamau.Where(x => x.ID==ID).FirstOrDefault();
                                if (querymau != null)
                                {
                                    ismau = true;
                                    string Colorhex = querymau.ColorHex;
                                    if (string.IsNullOrEmpty(Colorhex))
                                        Colorhex = "#BFBFBF";
                                    IXLRange xLRange = worksheet.Range(
                                       rowStart + index + 1,
                                       columnStart + j,
                                       rowStart + index + 1,
                                       columnStart + j + 2);
                                    xLRange.Merge().FirstCell().SetValue(querymau.TenMau?.ToUpper());
                                    xLRange.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                                    xLRange.Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                                    xLRange.Style.Fill.SetBackgroundColor(XLColor.FromHtml(Colorhex));
                                    //xLRange.Style.Fill.BackgroundColor = XLColor.FromHtml(Colorhex);
                                    xLRange.Style.Font.FontColor = XLColor.FromHtml(querymau.ColorText);
                                    xLRange.Style.Font.Bold = true;

                                }
                            }
                            if (!ismau)
                            {
                                if (!string.IsNullOrEmpty(ID))
                                {
                                    IXLRange xLRange = worksheet.Range(
                                       rowStart + index + 1,
                                       columnStart + j,
                                       rowStart + index + 1,
                                       columnStart + j + 2);
                                    xLRange.Style.Fill.BackgroundColor = XLColor.LightGray;
                                    xLRange.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                                    xLRange.Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                                }
                            }
                        }
                    }
                }


            }
            else
            {
                foreach (var index in indexes)
                {
                    IXLRange xLRange = worksheet.Range(
                    rowStart + index + 1,
                    columnStart,
                    rowStart + index + 1,
                    columnEnd
                );
                    xLRange.Style.Fill.BackgroundColor = XLColor.LightGray;

                    xLRange.Style.Font.Bold = true;
                }
            }
            foreach (var index in indexes)
            {
                worksheet.Row(rowStart + index + 1).Style.Font.Bold = true;
            }
            //Tạo group level
            int totalRows = dt.Rows.Count;
            for (int i = 0; i < indexes.Count; i++)
            {

                int startIndex = indexes[i];
                int endIndex = (i < indexes.Count - 1) ? indexes[i + 1] - 1 : totalRows - 1;

                int excelStartRow = startIndex + rowStart + 2;//do dòng đầu là tieu đề, và excel lệch 1 đơn vị so với bảng
                int excelEndRow = endIndex + rowStart + 1;

                if (excelEndRow >= excelStartRow) // chỉ group khi có từ 2 dòng trở lên
                {
                    worksheet.Rows(excelStartRow, excelEndRow).Group();
                    worksheet.Rows(excelStartRow, excelEndRow).Collapse();
                }
            }

            //Xử lý format Icon theo điều kiện
            //range.Borders.LineStyle = Microsoft.Office.Interop.Excel.Constants.xlSolid;
            foreach (var column in worksheet.ColumnsUsed())
            {
                column.AdjustToContents();
            }
            worksheet.Column(1).Width = 3;
            worksheet.Column(7).Width = 30;
            //foreach (var column in lstcolumnicon)
            //{
            //    worksheet.Column(column).Width = 8;
            //}
            worksheet.SheetView.FreezeColumns(7);
            worksheet.SheetView.FreezeRows(rowStart);
            IXLRow row0 = worksheet.Row(rowStart);
            row0.Style.Font.Bold = true;
            return workbook;


        }


        public DataTable KHTongQuat_XuLyListToDataTalePivot(List<KeHoachData> lstkehoach, List<KeHoachData> lsttonkho, List<KeHoachMaMau> lstmamau)
        {
            // 1. Gom nhóm theo MaCT + TenChiTiet


            // 2. Xác định số cột SoKH tối đa để tạo đủ cột
            // int maxCount = groups.Count > 0 ? groups.Max(g => g.Details.Count) : 0;

            // 3. Tạo cấu trúc bảng
            //tính số chu kỳ tối đa
            var querychuky = lstkehoach.GroupBy(p => new { MaSP = p.MaSP, SoKH = p.SoKH })
                .GroupBy(p => new { MaSPGr = p.Key.MaSP })
                .Select(p => new { MaSP = p.Key.MaSPGr, SoKeHoachMax = p.Count() }).ToList();

            int maxChuKy = querychuky.Max(p => p.SoKeHoachMax);
            var table = new DataTable();

            table.Columns.Add("STT", typeof(int));
            table.Columns.Add("He", typeof(string));
            table.Columns.Add("MaCT", typeof(string));
            table.Columns.Add("MaSP", typeof(string));
            table.Columns.Add("TenSP", typeof(string));
            table.Columns.Add("TenChiTiet", typeof(string));
            table.Columns.Add("SoLuongCT", typeof(decimal));
            table.Columns.Add("SLTon", typeof(decimal));
            table.Columns.Add("TonMB", typeof(decimal));
            table.Columns["MaCT"].Caption = "Mã chi tiết";
            table.Columns["TenSP"].Caption = "Tên SP";
            table.Columns["TenChiTiet"].Caption = "Tên chi tiết";
            table.Columns["SoLuongCT"].Caption = "SLCT";
            table.Columns["SLTon"].Caption = "Tồn kho";
            table.Columns["TonMB"].Caption = "Tồn MB";
            //Xử lý SL Còn lại theo màu
            
            int beginchuky = table.Columns.Count;
            int OneChuKy = 6;
            for (int i = 1; i <= maxChuKy; i++)
            {
                table.Columns.Add($"SoKH{i}", typeof(string));
                table.Columns[$"SoKH{i}"].Caption = "Số KH";
                table.Columns.Add($"TGLP{i}", typeof(string));
                table.Columns[$"TGLP{i}"].Caption = "TGLP";

                table.Columns.Add($"SLKH{i}", typeof(decimal));
                table.Columns[$"SLKH{i}"].Caption = "SL KH";

                table.Columns.Add($"SLDaXuat{i}", typeof(decimal));
                table.Columns[$"SLDaXuat{i}"].Caption = "SL Đã xuất";

                table.Columns.Add($"SLConLai{i}", typeof(decimal));
                table.Columns[$"SLConLai{i}"].Caption = "SL Còn lại";

                table.Columns.Add($"TyLe{i}", typeof(decimal));
                table.Columns[$"TyLe{i}"].Caption = "% Hoàn thành";
            }
            int totalcolumn = table.Columns.Count;
            // 4. Đổ dữ liệu tồn kho vào bảng
            int k = 1;
            foreach (var it in lsttonkho)
            {
                var row = table.NewRow();
                row["STT"] = k;
                row["He"] = it.He;
                row["MaCT"] = it.MaCT;
                row["MaSP"] = it.MaSP;
                row["TenSP"] = it.TenSP;
                row["TenChiTiet"] = it.TenChiTiet;
                row["SoLuongCT"] = it.SoLuongCT;
                row["SLTon"] = it.SLTon;
                row["TonMB"] = it.TonMB;
                table.Rows.Add(row);
                k++;
            }
         

            Dictionary<string, List<KeHoachData>> dict = lstkehoach
              .GroupBy(x => x.MaSP)
              .ToDictionary(
                  g => g.Key,
                  g => g.OrderBy(x => x.SoKH).ToList()
              );
            //chuyển thành tổng
            foreach (var item in dict)
            {
                //Tạo dòng đầu tiên
                if (dict.TryGetValue(item.Key, out List<KeHoachData> lst))
                {
                    List<KeHoachIndex> lstkhindex = new List<KeHoachIndex>();

                    var rowfirst = table.NewRow();
                    rowfirst["STT"] = 0;
                    rowfirst["He"] = lst[0].He;
                    rowfirst["MaSP"] = item.Key;
                    rowfirst["TenSP"] = lst[0].TenSP;
                    rowfirst["TenChiTiet"] = lst[0].TenSP;//Ghi  tên SP lên tên chi tiết để lát đổ vào excel tên sp nó nằm trên
                    var querysokh = lst.GroupBy(p => new { SoKH = p.SoKH })
                        .Select(p => new { SoKH = p.Key.SoKH, NgayMin = p.Min(n => n.NgayMin) })
                        .OrderBy(p => p.NgayMin)
                        .ToList();
                    //Xử lý chuyển thành bảng
                    int countchuky = beginchuky;

                    foreach (var it in querysokh)
                    {
                        //Tạo 1 dòng để map data
                        KeHoachIndex keHoachIndex = new KeHoachIndex();
                        keHoachIndex.SoKH = it.SoKH;
                        keHoachIndex.Indexbegin = countchuky;
                        lstkhindex.Add(keHoachIndex);
                        rowfirst[countchuky] = it.SoKH;
                        rowfirst[countchuky + 1] = it.NgayMin.Value.ToString("dd/MM");
                        //rowfirst[countchuky + 1] = Math.Round((DateTime.Now - it.NgayMin.Value).TotalDays, 0);
                        //rowfirst[countchuky + 2] = lst[0].MaMauKH;

                        countchuky = countchuky + OneChuKy;

                    }

                    foreach (var it in lst)
                    {
                        int indexbegin = lstkhindex.FirstOrDefault(p => p.SoKH == it.SoKH).Indexbegin;
                        DataRow row = table.Select("MaCT='" + it.MaCT + "'").FirstOrDefault();
                        if (row != null)
                        {
                            row[indexbegin] = it.SoKH;
                            row[indexbegin + 1] = it.SLNgay == null ? DBNull.Value : it.SLNgay.Value;
                            row[indexbegin + 2] = it.SLKH == null ? DBNull.Value : it.SLKH.Value;
                            row[indexbegin + 3] = it.SLDaXuat == null ? DBNull.Value : it.SLDaXuat.Value;
                            row[indexbegin + 4] = it.SLConLai == null ? DBNull.Value : it.SLConLai.Value;
                            row[indexbegin + 5] = it.TyLe == null ? DBNull.Value : it.TyLe.Value;
                        }
                        //table.Rows.Add(row);
                    }
                    table.Rows.Add(rowfirst);
                    lstkhindex.Clear();
                }
            }
            table.DefaultView.Sort = "He asc,MaSP asc,STT ASC";
            DataTable dtSorted = table.DefaultView.ToTable();
            return dtSorted;
        }
        public DataTable NoLenChuyen_XuLyListToDataTalePivot(List<KeHoachData> lstkehoach,  List<KeHoachMaMau> lstmamau)
        {
            // 1. Gom nhóm theo MaCT + TenChiTiet
            // 2. Xác định số cột SoKH tối đa để tạo đủ cột
            // int maxCount = groups.Count > 0 ? groups.Max(g => g.Details.Count) : 0;

            // 3. Tạo cấu trúc bảng
            //tính số chu kỳ tối đa
            var querychuky = lstkehoach
              .GroupBy(p => p.MaSP)
              .Select(g => new
              {
                  MaSP = g.Key,
                  MaMauMax = g.Select(x => x.MaMauKH)
                               .Distinct()
                               .Count()
              })
              .ToList();

            int maxChuKy = querychuky.Max(p => p.MaMauMax);
            var table = new DataTable();

            table.Columns.Add("STT", typeof(int));
            table.Columns.Add("He", typeof(string));
            table.Columns.Add("MaCT", typeof(string));
            table.Columns.Add("MaSP", typeof(string));
            table.Columns.Add("TenSP", typeof(string));
            table.Columns.Add("TenChiTiet", typeof(string));
            table.Columns.Add("SoLuongCT", typeof(decimal));
            //table.Columns.Add("SLTon", typeof(decimal));
            //table.Columns.Add("TonMB", typeof(decimal));
            table.Columns["MaCT"].Caption = "Mã chi tiết";
            table.Columns["TenSP"].Caption = "Tên SP";
            table.Columns["TenChiTiet"].Caption = "Tên chi tiết";
            table.Columns["SoLuongCT"].Caption = "SLCT";
            //table.Columns["SLTon"].Caption = "Tồn kho";
            //table.Columns["TonMB"].Caption = "Tồn MB";
            //Xử lý SL Còn lại theo màu

            int beginchuky = table.Columns.Count;
            int OneChuKy = 3;
            for (int i = 1; i <= maxChuKy; i++)
            {
                table.Columns.Add($"SLTon{i}", typeof(decimal));//Cột này dùng để đánh dấu MaMau
                table.Columns[$"SLTon{i}"].Caption = "Tồn kho";
                table.Columns.Add($"SLConLai{i}", typeof(decimal));
                table.Columns[$"SLConLai{i}"].Caption = "Nợ xuất";

                table.Columns.Add($"TonMB{i}", typeof(decimal));
                table.Columns[$"TonMB{i}"].Caption = "Tồn MB";
            }
            int totalcolumn = table.Columns.Count;
            // 4. Đổ dữ liệu tồn kho vào bảng
            
            var querygroupct = lstkehoach
             .GroupBy(p => p.MaCT)
             .Select(g => new KeHoachData
             {
                 MaCT = g.Key,
                 KhachHang = g.First().KhachHang,
                 He = g.First().He,
                 MaSP = g.First().MaSP,
                 TenSP = g.First().TenSP,
                 TenChiTiet = g.First().TenChiTiet,
                 SoLuongCT = g.First().SoLuongCT,

             }).ToList();
            int k = 1;
            foreach (var it in querygroupct)
            {
                var row = table.NewRow();
                row["STT"] = k;
                row["He"] = it.He;
                row["MaCT"] = it.MaCT;
                row["MaSP"] = it.MaSP;
                row["TenSP"] = it.TenSP;
                row["TenChiTiet"] = it.TenChiTiet;
                row["SoLuongCT"] = it.SoLuongCT;
              
                table.Rows.Add(row);
                k++;
            }


            Dictionary<string, List<KeHoachData>> dict = lstkehoach
              .GroupBy(x => x.MaSP)
              .ToDictionary(
                  g => g.Key,
                  g => g.OrderBy(x => x.MaMauKH).ToList()
              );
            //chuyển thành tổng
            foreach (var item in dict)
            {
                //Tạo dòng đầu tiên
                if (dict.TryGetValue(item.Key, out List<KeHoachData> lst))
                {
                    List<MaMauIndex> lstkhindex = new List<MaMauIndex>();

                    var rowfirst = table.NewRow();
                    rowfirst["STT"] = 0;
                    rowfirst["He"] = lst[0].He;
                    rowfirst["MaSP"] = item.Key;
                    rowfirst["TenSP"] = lst[0].TenSP;
                    rowfirst["TenChiTiet"] = lst[0].TenSP;//Ghi  tên SP lên tên chi tiết để lát đổ vào excel tên sp nó nằm trên
                    var querymamau = lst.GroupBy(p => new { MaMau = p.MaMauKH })
                        .Select(p => new { MaMau = p.Key.MaMau})
                        .OrderBy(p => p.MaMau)
                        .ToList();
                    //Xử lý chuyển thành bảng
                    int countchuky = beginchuky;

                    foreach (var it in querymamau)
                    {
                        //Tạo 1 dòng để map data
                        MaMauIndex keHoachIndex = new MaMauIndex();
                        keHoachIndex.MaMau = it.MaMau;
                        keHoachIndex.Indexbegin = countchuky;
                        lstkhindex.Add(keHoachIndex);
                        var queryidmamau=lstmamau.Where(p=>p.MaMau==it.MaMau).FirstOrDefault()?.ID;
                        rowfirst[countchuky] = queryidmamau??"0";//Chuyển về ID, do cột này là decimal, và bảng MaMau truyền lên đã lấy Serial để gắn vào cho nó đúng dạng số rồi
                        //rowfirst[countchuky + 1] = Math.Round((DateTime.Now - it.NgayMin.Value).TotalDays, 0);
                        //rowfirst[countchuky + 2] = lst[0].MaMauKH;
                        countchuky = countchuky + OneChuKy;

                    }

                    foreach (var it in lst)
                    {
                        int indexbegin = lstkhindex.FirstOrDefault(p => p.MaMau == it.MaMauKH).Indexbegin;
                        DataRow row = table.Select("MaCT='" + it.MaCT + "'").FirstOrDefault();
                        if (row != null)
                        {
                            row[indexbegin] = it.SLTon;
                            row[indexbegin + 1] = it.SLConLai;
                            row[indexbegin + 2] = it.TonMB;
                            //row[indexbegin + 3] = it.SLDaXuat == null ? DBNull.Value : it.SLDaXuat.Value;
                            //row[indexbegin + 4] = it.SLConLai == null ? DBNull.Value : it.SLConLai.Value;
                            //row[indexbegin + 5] = it.TyLe == null ? DBNull.Value : it.TyLe.Value;
                        }
                        //table.Rows.Add(row);
                    }
                    table.Rows.Add(rowfirst);
                    lstkhindex.Clear();
                }
            }
            table.DefaultView.Sort = "He asc,MaSP asc,STT ASC";
            DataTable dtSorted = table.DefaultView.ToTable();
            return dtSorted;
        }

        public string ExportNoLenChuyenHtml(List<KeHoachData> lstkehoach, List<KeHoachMaMau> lstmamau, string sheetTitle = "Sheet1")
        {
            var workbook = NoLenChuyenExportXLWorkbook(lstkehoach, lstmamau, sheetTitle);
            ExcelToHtmlConverter excelToHtmlConverter = new ExcelToHtmlConverter();
            return excelToHtmlConverter.ConvertToHtml(workbook, null, 1, 4);
        }
        public byte[] ExportNoLenChuyenExcel(List<KeHoachData> lstkehoach, List<KeHoachMaMau> lstmamau, string sheetTitle = "Sheet1")
        {
            var workbook = NoLenChuyenExportXLWorkbook(lstkehoach, lstmamau, sheetTitle);
            using (var outputStream = new MemoryStream())
            {
                workbook.SaveAs(outputStream);
                outputStream.Position = 0; // Đặt lại vị trí của stream để đọc từ đầu

                // Trả về tệp Excel để người dùng tải xuống
                var fileContent = outputStream.ToArray();
                return fileContent;
            }
        }
    }
    public class MeargeReport
    {
        public string Name { get; set; }
        public int IndexBegin { get; set; }
        public int IndexEnd { get; set; }
    }
    public class LenXuongPhieuData
    {
        public string He { get; set; }
        public string MaCT { get; set; }
        public string MaSP { get; set; }
        public string KhachHang { get; set; }
        public string TenSP { get; set; }
        public string TenChiTiet { get; set; }

        public double? SoLuongCT { get; set; }
        public double? ChieuDayTC { get; set; }
        public double? ChieuRongTC { get; set; }
        public double? ChieuDaiTC { get; set; }

        public double? KTG_TK { get; set; }
        public double? KTG_HM { get; set; }

        public string SoKH { get; set; }
        public string TenKeHoach { get; set; }

        public double? SLNgay { get; set; }
        public double? TonMB { get; set; }

        public DateTime? NgayMin { get; set; }

        public double? SLKH { get; set; }
        public double? SLLP { get; set; }
        public double? SLXP { get; set; }
        public double? SLCL { get; set; }

        public string MaMauKH { get; set; }
    }

    public class KeHoachData
    {
        public string He { get; set; }
        public string MaCT { get; set; }
        public string MaSP { get; set; }
        public string KhachHang { get; set; }
        public string TenSP { get; set; }
        public string TenChiTiet { get; set; }
        public double? TonMB { get; set; }
        public double? SoLuongCT { get; set; }
        public double? ChieuDayTC { get; set; }
        public double? ChieuRongTC { get; set; }
        public double? ChieuDaiTC { get; set; }

        public double? SLTon { get; set; }
        public double? SLMuon { get; set; }

        public string SoKH { get; set; }
        public string TenKeHoach { get; set; }

        public double? SLNgay { get; set; }

        public DateTime? NgayMin { get; set; }

        public double? SLKH { get; set; }
        public double? SLDaXuat { get; set; }
        public double? SLConLai { get; set; }
        public double? TyLe { get; set; }

        public string MaMauKH { get; set; }
    }
    public class KeHoachMaMau
    {
        public string ID { get; set; }
        public string MaMau { get; set; }
        public string TenMau { get; set; }
        public string ArticleNumber { get; set; }
        private uint? _color { get; set; }
        public uint? Color
        {
            get => _color;
            set
            {
                _color = value;
                ColorHex = UIntToHtmlColor(value);
                ColorText = GetContrastColor(ColorHex);
            }
        }
        public string ColorHex { get; set; }
        public string ColorText { get; set; }

        public string UIntToHtmlColor(uint? argb)
        {
            if (argb == null)
                return "#FFFFFF";
            // Tách các thành phần Alpha, Red, Green, Blue
            byte alpha = (byte)(argb >> 24);
            byte red = (byte)(argb >> 16);
            byte green = (byte)(argb >> 8);
            byte blue = (byte)(argb);

            // Chỉ cần Red, Green, Blue để tạo mã màu hex HTML
            string htmlColor = $"#{red:X2}{green:X2}{blue:X2}";

            return htmlColor;
        }
        public string GetContrastColor(string hexColor)
        {
            if (hexColor == null)
                return "#000000";
            // Loại bỏ ký tự "#" nếu có
            hexColor = hexColor.Replace("#", "");

            // Chuyển đổi từ hex sang RGB
            int r = int.Parse(hexColor.Substring(0, 2), System.Globalization.NumberStyles.HexNumber);

            int g = int.Parse(hexColor.Substring(2, 2), System.Globalization.NumberStyles.HexNumber);
            int b = int.Parse(hexColor.Substring(4, 2), System.Globalization.NumberStyles.HexNumber);

            // Tính độ sáng (luminance)
            double luminance = 0.299 * r + 0.587 * g + 0.114 * b;

            // Nếu độ sáng lớn hơn 128, trả về màu đen; ngược lại, trả về màu trắng
            return luminance > 128 ? "#000000" : "#FFFFFF";
        }
    }
    public class KeHoachIndex
    {

        public string SoKH { get; set; }
        public int Indexbegin { get; set; }
    }
    public class MaMauIndex
    {

        public string MaMau { get; set; }
        public int Indexbegin { get; set; }
    }

}