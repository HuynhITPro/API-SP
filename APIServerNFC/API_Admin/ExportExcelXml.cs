using ClosedXML.Excel;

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
                    return ExportexcelNangSuat(dtresult,lstmearge, 5, 2, "BÁO CÁO SỐ LIỆU NĂNG SUẤT", "", "exportnangsuat.xlsx");

                    //await  prs.exportexcel_Ver2Async(jSRuntime, dtresult, 7, 2, "", "ExportNangSuat.xlxs");
                    // var query
                    // columnnhansu = dtnhansu.AsEnumerable().GroupBy(p=>p.SafeField<string>)
                }
            }
            return null;
        }
        //xử lý excel xml
        private  byte[] ExportexcelNangSuat(DataTable dt, List<MeargeReport> lstmearge, int rowStart, int columnStart, string Title, string GhiChu, string filename = "ExportToExcelNangSuat")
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
    }
    public class MeargeReport
    {
        public string Name { get; set; }
        public int IndexBegin { get; set; }
        public int IndexEnd { get; set; }
    }
}