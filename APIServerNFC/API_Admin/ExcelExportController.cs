using DevExpress.XtraCharts.Native;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;

namespace APIServerNFC.API_Admin
{
    [Route("api/[controller]")]
    [ApiController]
    public class ExcelExportController : ControllerBase
    {
        ClassProcess prs = new ClassProcess();

        [HttpPost]
        [Route("ExportNangSuatMay")]
        public async Task<IActionResult> ExportNangSuatMay([FromBody] GetDataFromSql getDataFromSql)
        {
            ExportExcelXml exportExcelXml = new ExportExcelXml();
            var content = exportExcelXml.ExportToExcelNangSuat(getDataFromSql);

            return File(content,
                "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
               "ExportExcelNangSuatMay.xlsx");
        }

        [HttpPost("ExportLenXuongPhieu")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public IActionResult ExportLenXuongPhieuAsync([FromBody] GetDataFromSql getDataFromSql)
        {
            string sql = prs.Decrypt(getDataFromSql.sql);
            // List<SqlParameter> lst = listParameter.lstparameter;
            string json = getDataFromSql.json;
            string typeAPI= getDataFromSql.reportname;
            List<LenXuongPhieuData> lstdatakehoach = new List<LenXuongPhieuData>();
            List<LenXuongPhieuData> lstdatatonkho = new List<LenXuongPhieuData>();
            try
            {
                using (SqlConnection sqlConnection = prs.ConnectSP())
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



                    using (SqlDataReader reader = sqlCommand.ExecuteReader())
                    {
                        // =========================
                        // RESULT 1
                        // =========================
                        while (reader.Read())
                        {
                            lstdatatonkho.Add(new LenXuongPhieuData
                            {
                                He = reader["He"] as string,
                                MaCT = reader["MaCT"] as string,
                                KhachHang = reader["KhachHang"] as string,
                                TenSP = reader["TenSP"] as string,
                                TenChiTiet = reader["TenChiTiet"] as string,
                                MaSP = reader["MaSP"] as string,
                                SoLuongCT = reader["SoLuongCT"] == DBNull.Value
                                    ? null
                                    : Convert.ToDouble(reader["SoLuongCT"]),

                                ChieuDayTC = reader["ChieuDayTC"] == DBNull.Value
                                    ? null
                                    : Convert.ToDouble(reader["ChieuDayTC"]),

                                ChieuRongTC = reader["ChieuRongTC"] == DBNull.Value
                                    ? null
                                    : Convert.ToDouble(reader["ChieuRongTC"]),

                                ChieuDaiTC = reader["ChieuDaiTC"] == DBNull.Value
                                    ? null
                                    : Convert.ToDouble(reader["ChieuDaiTC"]),

                                KTG_TK = reader["KTG_TK"] == DBNull.Value
                                    ? null
                                    : Convert.ToDouble(reader["KTG_TK"]),

                                KTG_HM = reader["KTG_HM"] == DBNull.Value
                                    ? null
                                    : Convert.ToDouble(reader["KTG_HM"]),
                                TonMB = reader["TonMB"] == DBNull.Value?null:Convert.ToDouble(reader["TonMB"]),
                                    
                            });
                        }


                        // =========================
                        // RESULT 2
                        // =========================
                        if (reader.NextResult())
                        {
                            while (reader.Read())
                            {
                                lstdatakehoach.Add(new LenXuongPhieuData
                                {
                                    MaCT = reader["MaCT"] as string,
                                    TenSP = reader["TenSP"] as string,
                                    SoKH = reader["SoKH"] as string,
                                    He = reader["He"] as string,
                                    TenKeHoach = reader["TenKeHoach"] as string,
                                    MaSP = reader["MaSP"] as string,
                                    SLNgay = reader["SLNgay"] == DBNull.Value
                                        ? null
                                        : Convert.ToDouble(reader["SLNgay"]),

                                    NgayMin = reader["NgayMin"] == DBNull.Value ? null : Convert.ToDateTime(reader["NgayMin"]),

                                    SLKH = reader["SLKH"] == DBNull.Value
                                        ? null
                                        : Convert.ToDouble(reader["SLKH"]),

                                    SLLP = reader["SLLP"] == DBNull.Value
                                        ? null
                                        : Convert.ToDouble(reader["SLLP"]),

                                    SLXP = reader["SLXP"] == DBNull.Value
                                        ? null
                                        : Convert.ToDouble(reader["SLXP"]),

                                    SLCL = reader["SLCL"] == DBNull.Value
                                        ? null
                                        : Convert.ToDouble(reader["SLCL"]),

                                    MaMauKH = reader["MaMauKH"] as string
                                });
                            }
                        }
                    }

                    sqlConnection.Close();
                    sqlCommand.Parameters.Clear();
                    sqlCommand.Dispose();
                }
            }
            catch (Exception ex)
            {
                return new JsonResult(string.Format("Lỗi: {0}", ex.Message));
            }

            //getDataFromSql.jsondata
            //// List<LenXuongPhieuData> data = JsonConvert.DeserializeObject<List<LenXuongPhieuData>>(getDataFromSql.jsondata);
            if (lstdatakehoach.Count == 0)
                return BadRequest("Không có dữ liệu để xuất.");
            ExportExcelXml exportExcelXml = new ExportExcelXml();
            if(typeAPI=="export")
            {
                byte[] fileBytes = exportExcelXml.ExportLXPExcel(lstdatakehoach, lstdatatonkho, "Sheet1");

                const string contentType =
                    "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
                string fileName = $"BaoCao_LXP{DateTime.Now:yyyyMMdd_HHmmss}.xlsx";

                return File(fileBytes, contentType, fileName);
            }
            else
            {
                string jsonhtml=exportExcelXml.ExportLXPHtml(lstdatakehoach, lstdatatonkho, "Sheet1");
                return Content(jsonhtml, "text/html");
            }
            
        }

        [HttpPost("ExportKeHoachTongQuat")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public IActionResult ExportKeHoachTongQuat([FromBody] GetDataFromSql getDataFromSql)
        {
            string sql = prs.Decrypt(getDataFromSql.sql);
            // List<SqlParameter> lst = listParameter.lstparameter;
            string json = getDataFromSql.json;
            string typeAPI = getDataFromSql.reportname;
            List<KeHoachData> lstdatakehoach = new List<KeHoachData>();
            List<KeHoachData> lstdatatonkho = new List<KeHoachData>();
            List<KeHoachMaMau>lstmamau=new List<KeHoachMaMau>();
            try
            {
                using (SqlConnection sqlConnection = prs.ConnectSP())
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



                    using (SqlDataReader reader = sqlCommand.ExecuteReader())
                    {
                        // =========================
                        // RESULT 1
                        // =========================
                        while (reader.Read())
                        {
                            lstdatatonkho.Add(new KeHoachData
                            {
                                He = reader["He"] as string,
                                MaCT = reader["MaCT"] as string,
                                KhachHang = reader["KhachHang"] as string,
                                TenSP = reader["TenSP"] as string,
                                TenChiTiet = reader["TenChiTiet"] as string,
                                MaSP = reader["MaSP"] as string,
                                SoLuongCT = reader["SoLuongCT"] == DBNull.Value
                                    ? null
                                    : Convert.ToDouble(reader["SoLuongCT"]),

                                ChieuDayTC = reader["ChieuDayTC"] == DBNull.Value
                                    ? null
                                    : Convert.ToDouble(reader["ChieuDayTC"]),

                                ChieuRongTC = reader["ChieuRongTC"] == DBNull.Value
                                    ? null
                                    : Convert.ToDouble(reader["ChieuRongTC"]),

                                ChieuDaiTC = reader["ChieuDaiTC"] == DBNull.Value
                                    ? null
                                    : Convert.ToDouble(reader["ChieuDaiTC"]),

                                SLTon = reader["SLTon"] == DBNull.Value
                                    ? null
                                    : Convert.ToDouble(reader["SLTon"]),

                                TonMB = reader["TonMB"] == DBNull.Value
                                    ? null
                                    : Convert.ToDouble(reader["TonMB"])
                            });
                        }


                        // =========================
                        // RESULT 2
                        // =========================
                        if (reader.NextResult())
                        {
                            while (reader.Read())
                            {
                                lstdatakehoach.Add(new KeHoachData
                                {
                                    MaCT = reader["MaCT"] as string,
                                    TenSP = reader["TenSP"] as string,
                                    SoKH = reader["SoKH"] as string,
                                    He = reader["He"] as string,
                                    TenKeHoach = reader["TenKeHoach"] as string,
                                    MaSP = reader["MaSP"] as string,
                                    SLNgay = reader["SLNgay"] == DBNull.Value
                                        ? null
                                        : Convert.ToDouble(reader["SLNgay"]),

                                    NgayMin = reader["NgayMin"] == DBNull.Value ? null : Convert.ToDateTime(reader["NgayMin"]),

                                    SLKH = reader["SLKH"] == DBNull.Value
                                        ? null
                                        : Convert.ToDouble(reader["SLKH"]),

                                    SLDaXuat = reader["SLDaXuat"] == DBNull.Value
                                        ? null
                                        : Convert.ToDouble(reader["SLDaXuat"]),

                                    SLConLai = reader["SLConLai"] == DBNull.Value
                                        ? null
                                        : Convert.ToDouble(reader["SLConLai"]),

                                    TyLe = reader["TyLe"] == DBNull.Value
                                        ? null
                                        : Convert.ToDouble(reader["TyLe"]),

                                    MaMauKH = reader["MaMauKH"] as string
                                });
                            }
                        }

                        if (reader.NextResult())
                        {
                            while (reader.Read())
                            {
                                lstmamau.Add(new KeHoachMaMau
                                {
                                    ID = reader["ID"] as string,
                                    MaMau = reader["MaMau"] as string,
                                    TenMau = reader["TenMau"] as string,
                                    ArticleNumber = reader["ArticleNumber"] as string,
                                    Color = reader["Color"]==DBNull.Value?null: Convert.ToUInt32(reader["Color"])// as uint
                                });
                            }
                        }
                    }

                    sqlConnection.Close();
                    sqlCommand.Parameters.Clear();
                    sqlCommand.Dispose();
                }
            }
            catch (Exception ex)
            {
                return new JsonResult(string.Format("Lỗi: {0}", ex.Message));
            }

            //getDataFromSql.jsondata
            //// List<LenXuongPhieuData> data = JsonConvert.DeserializeObject<List<LenXuongPhieuData>>(getDataFromSql.jsondata);
            if (lstdatakehoach.Count == 0)
                return BadRequest("Không có dữ liệu để xuất.");
            ExportExcelXml exportExcelXml = new ExportExcelXml();
            if (typeAPI == "export")
            {
                byte[] fileBytes = exportExcelXml.ExportKHTongQuatExcel(lstdatakehoach, lstdatatonkho,lstmamau, "Sheet1");

                const string contentType =
                    "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
                string fileName = $"BaoCao_LXP{DateTime.Now:yyyyMMdd_HHmmss}.xlsx";

                return File(fileBytes, contentType, fileName);
            }
            else
            {
                string jsonhtml = exportExcelXml.ExportKeHoachTongQuatHtml(lstdatakehoach, lstdatatonkho,lstmamau, "Sheet1");
                return Content(jsonhtml, "text/html");
            }

        }

        [HttpPost("ExportNoLenChuyen")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public IActionResult ExportNoLenChuyen([FromBody] GetDataFromSql getDataFromSql)
        {
            string sql = prs.Decrypt(getDataFromSql.sql);
            // List<SqlParameter> lst = listParameter.lstparameter;
            string json = getDataFromSql.json;
            string typeAPI = getDataFromSql.reportname;
            List<KeHoachData> lstdatakehoach = new List<KeHoachData>();
            List<KeHoachData> lstdatatonkho = new List<KeHoachData>();
            List<KeHoachMaMau> lstmamau = new List<KeHoachMaMau>();
            try
            {
                using (SqlConnection sqlConnection = prs.ConnectSP())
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



                    using (SqlDataReader reader = sqlCommand.ExecuteReader())
                    {
                        // =========================
                        // RESULT 1
                        // =========================
                        while (reader.Read())
                        {
                            lstdatakehoach.Add(new KeHoachData
                            {
                                He = reader["He"] as string,
                                MaCT = reader["MaCT"] as string,
                                KhachHang = reader["KhachHang"] as string,
                                TenSP = reader["TenSP"] as string,
                                TenChiTiet = reader["TenChiTiet"] as string,
                                MaSP = reader["MaSP"] as string,
                                SoLuongCT = reader["SoLuongCT"] == DBNull.Value
                                    ? null
                                    : Convert.ToDouble(reader["SoLuongCT"]),

                             

                                SLTon = reader["SLTon"] == DBNull.Value
                                    ? null
                                    : Convert.ToDouble(reader["SLTon"]),
                                SLConLai = reader["SLConLai"] == DBNull.Value
                                    ? null
                                    : Convert.ToDouble(reader["SLConLai"]),
                                TonMB = reader["TonMB"] == DBNull.Value
                                    ? null
                                    : Convert.ToDouble(reader["TonMB"]),
                                MaMauKH = reader["MaMau"] as string
                            });
                        }


                        // =========================
                        // RESULT 2
                        // =========================
                        if (reader.NextResult())
                        {
                            while (reader.Read())
                            {
                                lstmamau.Add(new KeHoachMaMau
                                {
                                    ID= reader["ID"] == DBNull.Value?"0": reader["ID"].ToString(),
                                    MaMau = reader["MaMau"] as string,
                                    TenMau = reader["TenMau"] as string,
                                   
                                    Color = reader["Color"] == DBNull.Value ? null : Convert.ToUInt32(reader["Color"])// as uint
                                });
                            }
                        }
                    }

                    sqlConnection.Close();
                    sqlCommand.Parameters.Clear();
                    sqlCommand.Dispose();
                }
            }
            catch (Exception ex)
            {
                return new JsonResult(string.Format("Lỗi: {0}", ex.Message));
            }

            //getDataFromSql.jsondata
            //// List<LenXuongPhieuData> data = JsonConvert.DeserializeObject<List<LenXuongPhieuData>>(getDataFromSql.jsondata);
            if (lstdatakehoach.Count == 0)
                return BadRequest("Không có dữ liệu để xuất.");
            ExportExcelXml exportExcelXml = new ExportExcelXml();
            if (typeAPI == "export")
            {
                byte[] fileBytes = exportExcelXml.ExportNoLenChuyenExcel(lstdatakehoach, lstmamau, "Sheet1");

                const string contentType =
                    "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
                string fileName = $"BaoCao_LXP{DateTime.Now:yyyyMMdd_HHmmss}.xlsx";

                return File(fileBytes, contentType, fileName);
            }
            else
            {
                string jsonhtml = exportExcelXml.ExportNoLenChuyenHtml(lstdatakehoach, lstmamau, "Sheet1");
                return Content(jsonhtml, "text/html");
            }

        }
    }
}
