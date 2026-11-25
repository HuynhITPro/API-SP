using APIServerNFC.Api_Report;
using APIServerNFC_Report;

using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using Microsoft.Data.SqlClient;
using Newtonsoft.Json;

using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace APIServerNFC.API_Admin
{
    [Route("api/[controller]")]
    [ApiController]
    public class AdminSPController : ControllerBase
    {
        ClassProcess prs = new ClassProcess();
        private readonly IHubContext<ChatHub> _hubContext;//ChatHub dùng để gửi tin nhắn

        public AdminSPController(IHubContext<ChatHub> hubContext)
        {
            _hubContext = hubContext;
        }

        [HttpPost]
        [Route("ExcuteQuery")]
        public async Task<IActionResult> JsonFromSql([FromBody] GetDataFromSql lstParameter)
        {
            string sql = lstParameter.sql;
            // List<SqlParameter> lst = listParameter.lstparameter;
            string json = lstParameter.json;
            try
            {
                await using (SqlConnection sqlConnection = prs.ConnectSP())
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

                    sqlConnection.Close();
                    sqlCommand.Parameters.Clear();
                    sqlCommand.Dispose();
                    string jsonoutput = JsonConvert.SerializeObject(dt);
                    if (lstParameter.topic != null && lstParameter.id != null)//Có gửi message để in
                    {
                        _ = SendMsgPrintAsync(lstParameter.id, lstParameter.topic, dt);

                    }
                    dt.Dispose();
                    return Content(jsonoutput);
                }
            }
            catch (Exception ex)
            {
                return new JsonResult(string.Format("Lỗi: {0}", ex.Message));
            }
            //object ob = new JsonResult(lstsp);
        }

        [HttpPost]
        [Route("ExcuteQueryEncrypt")]
        public async Task<IActionResult> JsonFromSqlEncrypt([FromBody] GetDataFromSql lstParameter)
        {
            string sql = prs.Decrypt(lstParameter.sql);
            // List<SqlParameter> lst = listParameter.lstparameter;
            string json = lstParameter.json;
            try
            {
                await using (SqlConnection sqlConnection = prs.ConnectSP())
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

                    sqlConnection.Close();
                    sqlCommand.Parameters.Clear();
                    sqlCommand.Dispose();
                    string jsonoutput = JsonConvert.SerializeObject(dt);
                    if (lstParameter.topic != null && lstParameter.id != null)//Có gửi message để in
                    {
                        _ = SendMsgPrintAsync(lstParameter.id, lstParameter.topic, dt);

                    }
                    dt.Dispose();
                    return Content(jsonoutput);
                }
            }
            catch (Exception ex)
            {
                return new JsonResult(string.Format("Lỗi: {0}", ex.Message));
            }
            //object ob = new JsonResult(lstsp);
        }

        [HttpPost]
        [Route("JsonFromSqlProcedureWithException")]
        public async Task<IActionResult> JsonFromSqlProcedureWithException([FromBody] GetDataFromSql lstParameter)
        {
            string sql = lstParameter.sql;
            // List<SqlParameter> lst = listParameter.lstparameter;
            string json = lstParameter.json;
            string jsonoutput = "";
            await using (SqlConnection sqlConnection = prs.ConnectSP())
            {
                sqlConnection.Open();
                SqlCommand sqlCommand = new SqlCommand();
                sqlCommand.Connection = sqlConnection;
                try
                {
                    List<ParameterDefine> lstpara = JsonConvert.DeserializeObject<List<ParameterDefine>>(json);

                    foreach (var it in lstpara)
                    {
                        if (it.ParameterValue != null)
                        {
                            if (it.Type == "DataTable")
                            {

                                DataTable dttmp = JsonConvert.DeserializeObject<DataTable>(it.ParameterValue.ToString());
                                sqlCommand.Parameters.Add(new SqlParameter(it.ParameterName, dttmp));
                                dttmp.Clear();

                            }
                            else
                            {
                                sqlCommand.Parameters.Add(new SqlParameter(it.ParameterName, it.ParameterValue));
                            }
                        }
                        else
                            sqlCommand.Parameters.Add(new SqlParameter(it.ParameterName, DBNull.Value));

                        //sqlCommand.Parameters.Add(new SqlParameter(it.ParameterName, it.ParameterValue));
                    }
                    sqlCommand.CommandText = sql;
                    sqlCommand.CommandType = CommandType.StoredProcedure;
                    DataTable dt = prs.dt_sqlcmd(sqlCommand, sqlConnection);
                    sqlConnection.Close();
                    sqlCommand.Parameters.Clear();
                    sqlCommand.Dispose();
                    jsonoutput = JsonConvert.SerializeObject(dt);
                    if (lstParameter.topic != null && lstParameter.id != null)//Có gửi message để in
                    {
                        _ = SendMsgPrintAsync(lstParameter.id, lstParameter.topic, dt);

                    }

                    dt.Dispose();

                }
                catch (Exception ex)
                {
                    DataTable dtex = new DataTable();
                    dtex.Columns.Add("ketquaexception", typeof(string));
                    DataRow dataRow = dtex.NewRow();
                    dataRow["ketquaexception"] = ex.Message;
                    dtex.Rows.Add(dataRow);
                    jsonoutput = JsonConvert.SerializeObject(dtex);
                }
                //object ob = new JsonResult(lstsp);
                return Content(jsonoutput);

            }
        }

        [HttpPost]
        [Route("JsonFromSqlProcedureWithExceptionEncrypt")]
        public async Task<IActionResult> JsonFromSqlProcedureWithExceptionEncrypt([FromBody] GetDataFromSql lstParameter)
        {
            string sql = prs.Decrypt(lstParameter.sql);
            //string sql = lstParameter.sql;
            // List<SqlParameter> lst = listParameter.lstparameter;
            string json = lstParameter.json;
            string jsonoutput = "";
            await using (SqlConnection sqlConnection = prs.ConnectSP())
            {
                sqlConnection.Open();
                SqlCommand sqlCommand = new SqlCommand();
                sqlCommand.Connection = sqlConnection;
                try
                {
                    List<ParameterDefine> lstpara = JsonConvert.DeserializeObject<List<ParameterDefine>>(json);

                    foreach (var it in lstpara)
                    {
                        if (it.ParameterValue != null)
                        {
                            if (it.Type == "DataTable")
                            {

                                DataTable dttmp = JsonConvert.DeserializeObject<DataTable>(it.ParameterValue.ToString());
                                sqlCommand.Parameters.Add(new SqlParameter(it.ParameterName, dttmp));
                                //dttmp.Clear();

                            }
                            else
                            {
                                sqlCommand.Parameters.Add(new SqlParameter(it.ParameterName, it.ParameterValue));
                            }
                        }
                        else
                            sqlCommand.Parameters.Add(new SqlParameter(it.ParameterName, DBNull.Value));

                        //sqlCommand.Parameters.Add(new SqlParameter(it.ParameterName, it.ParameterValue));
                    }
                    sqlCommand.CommandText = sql;
                    sqlCommand.CommandType = CommandType.StoredProcedure;
                    DataTable dt = prs.dt_sqlcmd(sqlCommand, sqlConnection);
                    sqlConnection.Close();
                    sqlCommand.Parameters.Clear();
                    sqlCommand.Dispose();
                    jsonoutput = JsonConvert.SerializeObject(dt);
                    if (lstParameter.topic != null && lstParameter.id != null)//Có gửi message để in
                    {
                        _ = SendMsgPrintAsync(lstParameter.id, lstParameter.topic, dt);

                    }

                    dt.Dispose();

                }
                catch (Exception ex)
                {
                    DataTable dtex = new DataTable();
                    dtex.Columns.Add("ketquaexception", typeof(string));
                    DataRow dataRow = dtex.NewRow();
                    dataRow["ketquaexception"] = ex.Message;
                    dtex.Rows.Add(dataRow);
                    jsonoutput = JsonConvert.SerializeObject(dtex);
                }
                //object ob = new JsonResult(lstsp);
                return Content(jsonoutput);

            }
        }



        [HttpPost]
        [Route("ExcuteQueryDatasetEncrypt")]
        public async Task<IActionResult> JsonFromSqlDatasetEncrypt([FromBody] GetDataFromSql lstParameter)
        {
            string sql = prs.Decrypt(lstParameter.sql);
            // List<SqlParameter> lst = listParameter.lstparameter;
            string json = lstParameter.json;
            try
            {
                await using (SqlConnection sqlConnection = prs.ConnectSP())
                {
                    sqlConnection.Open();
                    SqlCommand sqlCommand = new SqlCommand();
                    sqlCommand.Connection = sqlConnection;

                    List<ParameterDefine> lstpara = JsonConvert.DeserializeObject<List<ParameterDefine>>(json);
                    foreach (var it in lstpara)
                    {
                        if (it.ParameterValue != null)
                        {
                            if (it.Type == "DataTable")
                            {

                                DataTable dttmp = JsonConvert.DeserializeObject<DataTable>(it.ParameterValue.ToString());
                                sqlCommand.Parameters.Add(new SqlParameter(it.ParameterName, dttmp));
                                //dttmp.Clear();

                            }
                            else
                            {
                                sqlCommand.Parameters.Add(new SqlParameter(it.ParameterName, it.ParameterValue));
                            }
                        }
                        else
                            sqlCommand.Parameters.Add(new SqlParameter(it.ParameterName, DBNull.Value));

                        //sqlCommand.Parameters.Add(new SqlParameter(it.ParameterName, it.ParameterValue));
                    }
                    //foreach (var it in lstpara)
                    //{

                    //    if (it.ParameterValue != null)
                    //        sqlCommand.Parameters.Add(new SqlParameter(it.ParameterName, it.ParameterValue));
                    //    else
                    //        sqlCommand.Parameters.Add(new SqlParameter(it.ParameterName, DBNull.Value));

                    //}
                    sqlCommand.CommandText = sql;

                    SqlDataAdapter da = new SqlDataAdapter(sqlCommand);
                    DataSet ds = new DataSet();
                    da.Fill(ds);
                    sqlConnection.Close();
                    sqlCommand.Parameters.Clear();
                    sqlCommand.Dispose();
                    string jsonoutput = JsonConvert.SerializeObject(ds);
                    if (lstParameter.topic != null && lstParameter.id != null)//Có gửi message để in
                    {
                        _ = SendMsgPrintDatasetAsync(lstParameter.id, lstParameter.topic, ds);

                    }
                    da.Dispose();
                    return Content(jsonoutput);
                }
            }
            catch (Exception ex)
            {
                return new JsonResult(string.Format("Lỗi: {0}", ex.Message));
            }
            //object ob = new JsonResult(lstsp);
        }

        [HttpPost]
        [Route("JsonFromSqlProcedureDatasetEncrypt")]
        public async Task<IActionResult> JsonFromSqlProcedureDatasetEncrypt([FromBody] GetDataFromSql lstParameter)
        {
            string sql = prs.Decrypt(lstParameter.sql);
            //string sql = lstParameter.sql;
            // List<SqlParameter> lst = listParameter.lstparameter;
            string json = lstParameter.json;
            string jsonoutput = "";
            await using (SqlConnection sqlConnection = prs.ConnectSP())
            {
                sqlConnection.Open();
                SqlCommand sqlCommand = new SqlCommand();
                sqlCommand.Connection = sqlConnection;
                try
                {
                    List<ParameterDefine> lstpara = JsonConvert.DeserializeObject<List<ParameterDefine>>(json);

                    foreach (var it in lstpara)
                    {
                        if (it.ParameterValue != null)
                        {
                            if (it.Type == "DataTable")
                            {

                                DataTable dttmp = JsonConvert.DeserializeObject<DataTable>(it.ParameterValue.ToString());
                                sqlCommand.Parameters.Add(new SqlParameter(it.ParameterName, dttmp));
                                //dttmp.Clear();

                            }
                            else
                            {
                                sqlCommand.Parameters.Add(new SqlParameter(it.ParameterName, it.ParameterValue));
                            }
                        }
                        else
                            sqlCommand.Parameters.Add(new SqlParameter(it.ParameterName, DBNull.Value));

                        //sqlCommand.Parameters.Add(new SqlParameter(it.ParameterName, it.ParameterValue));
                    }
                    sqlCommand.CommandText = sql;
                    sqlCommand.CommandType = CommandType.StoredProcedure;
                    SqlDataAdapter da = new SqlDataAdapter(sqlCommand);
                    DataSet ds = new DataSet();
                    da.Fill(ds);
                    sqlConnection.Close();
                    sqlCommand.Parameters.Clear();
                    sqlCommand.Dispose();


                    jsonoutput = JsonConvert.SerializeObject(ds);


                    ds.Dispose();

                }
                catch (Exception ex)
                {
                    DataTable dtex = new DataTable();
                    dtex.Columns.Add("ketquaexception", typeof(string));
                    DataRow dataRow = dtex.NewRow();
                    dataRow["ketquaexception"] = ex.Message;
                    dtex.Rows.Add(dataRow);
                    jsonoutput = JsonConvert.SerializeObject(dtex);
                }
                //object ob = new JsonResult(lstsp);
                return Content(jsonoutput);

            }
        }

        [HttpPost]
        [Route("ProcedureWithExceptionEncryptKyDuyet")]
        public async Task<IActionResult> ProcedureWithExceptionEncryptKyDuyet([FromBody] GetDataFromSql lstParameter)
        {
            string sql = prs.Decrypt(lstParameter.sql);
            //string sql = lstParameter.sql;
            // List<SqlParameter> lst = listParameter.lstparameter;
            string json = lstParameter.json;
            string jsonoutput = "";
            await using (SqlConnection sqlConnection = prs.ConnectSP())
            {
                sqlConnection.Open();
                SqlCommand sqlCommand = new SqlCommand();
                sqlCommand.Connection = sqlConnection;
                try
                {
                    List<ParameterDefine> lstpara = JsonConvert.DeserializeObject<List<ParameterDefine>>(json);

                    foreach (var it in lstpara)
                    {
                        if (it.ParameterValue != null)
                        {
                            if (it.Type == "DataTable")
                            {

                                DataTable dttmp = JsonConvert.DeserializeObject<DataTable>(it.ParameterValue.ToString());
                                sqlCommand.Parameters.Add(new SqlParameter(it.ParameterName, dttmp));
                                //dttmp.Clear();

                            }
                            else
                            {
                                sqlCommand.Parameters.Add(new SqlParameter(it.ParameterName, it.ParameterValue));
                            }
                        }
                        else
                            sqlCommand.Parameters.Add(new SqlParameter(it.ParameterName, DBNull.Value));

                        //sqlCommand.Parameters.Add(new SqlParameter(it.ParameterName, it.ParameterValue));
                    }
                    sqlCommand.CommandText = sql;
                    sqlCommand.CommandType = CommandType.StoredProcedure;
                    DataTable dt = prs.dt_sqlcmd(sqlCommand, sqlConnection);
                    sqlConnection.Close();
                    sqlCommand.Parameters.Clear();
                    sqlCommand.Dispose();
                    jsonoutput = JsonConvert.SerializeObject(dt);

                    if (lstParameter.topic != null && lstParameter.id != null)//Có gửi message để in
                    {
                        _ = SendMsgKyDuyetAsync(lstParameter, dt);

                    }

                    dt.Dispose();

                }
                catch (Exception ex)
                {
                    DataTable dtex = new DataTable();
                    dtex.Columns.Add("ketquaexception", typeof(string));
                    DataRow dataRow = dtex.NewRow();
                    dataRow["ketquaexception"] = ex.Message;
                    dtex.Rows.Add(dataRow);
                    jsonoutput = JsonConvert.SerializeObject(dtex);
                }
                //object ob = new JsonResult(lstsp);
                return Content(jsonoutput);

            }
        }

        [HttpPost]
        [Route("ExcuteProcedure")]
        public async Task<IActionResult> ExcuteProcedure(GetDataFromSql lstParameter)
        {
            string sql = lstParameter.sql;
            string json = lstParameter.json;
            try
            {
                await using (SqlConnection sqlConnection = prs.ConnectSP())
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
                    sqlCommand.CommandType = CommandType.StoredProcedure;
                    sqlCommand.ExecuteNonQuery();
                    sqlConnection.Close();
                    sqlCommand.Parameters.Clear();
                    sqlCommand.Dispose();
                    //object ob = new JsonResult(lstsp);
                    return new JsonResult("OK");
                }
            }
            catch (Exception ex)
            {
                return new JsonResult(string.Format("Lỗi: {0}", ex.Message));
            }
        }

        [HttpPost]
        [Route("JsonFromSqlProcedure")]
        public async Task<IActionResult> JsonFromSqlProcedure([FromBody] GetDataFromSql lstParameter)
        {
            string sql = lstParameter.sql;
            // List<SqlParameter> lst = listParameter.lstparameter;
            string json = lstParameter.json;
            string jsonoutput = "";
            await using (SqlConnection sqlConnection = prs.ConnectSP())
            {
                sqlConnection.Open();
                SqlCommand sqlCommand = new SqlCommand();
                sqlCommand.Connection = sqlConnection;
                try
                {
                    List<ParameterDefine> lstpara = JsonConvert.DeserializeObject<List<ParameterDefine>>(json);

                    foreach (var it in lstpara)
                    {
                        if (it.ParameterValue != null)
                            sqlCommand.Parameters.Add(new SqlParameter(it.ParameterName, it.ParameterValue));
                        else
                            sqlCommand.Parameters.Add(new SqlParameter(it.ParameterName, DBNull.Value));


                    }
                    sqlCommand.CommandText = sql;
                    sqlCommand.CommandType = CommandType.StoredProcedure;
                    DataTable dt = prs.dt_sqlcmd(sqlCommand, sqlConnection);
                    sqlConnection.Close();
                    sqlCommand.Parameters.Clear();
                    sqlCommand.Dispose();
                    jsonoutput = JsonConvert.SerializeObject(dt);
                    dt.Dispose();
                }
                catch (Exception ex)
                {
                    return new JsonResult("Lỗi: " + ex.Message); //string s = ex.Message;
                }
                //object ob = new JsonResult(lstsp);
                return Content(jsonoutput);

            }
        }

        [Route("Upload")]
        [HttpPost]
        public async Task<IActionResult> UploadProfilePicture(List<IFormFile> files)
        {
            long size = files.Sum(f => f.Length);

            var pathBuilt = Path.Combine(Directory.GetCurrentDirectory(), "Upload");
            if (!Directory.Exists(pathBuilt))
            {
                Directory.CreateDirectory(pathBuilt);
            }
            foreach (var formFile in files)
            {
                if (formFile.Length > 0)
                {
                    var filePath = Path.Combine(pathBuilt, formFile.FileName);// Path.GetTempFileName();

                    using (var stream = System.IO.File.Create(filePath))
                    {
                        await formFile.CopyToAsync(stream);
                    }
                }
            }

            // Process uploaded files
            // Don't rely on or trust the FileName property without validation.

            return Ok(new { count = files.Count, size });
        }

        [Route("UploadFileImg")]
        [HttpPost]
        public async Task<IActionResult> UploadProfileAndName([FromForm] FileViewModel fileviewmodel)
        {
            try
            {
                var pathBuilt = Path.Combine(Directory.GetCurrentDirectory(), "SupplierPublic", "NFC/Document/ImgFile");
                DateTime now = DateTime.Now;
                Model.FileHoSo fileHoSo = JsonConvert.DeserializeObject<Model.FileHoSo>(fileviewmodel.name);
                using (Model.NFCDBContext nFCDBContext = new Model.NFCDBContext())
                {
                    string pathngay = Path.Combine(pathBuilt, now.ToString("yyyy.MM.dd"));
                    if (!Directory.Exists(pathngay))
                    {
                        Directory.CreateDirectory(pathngay);
                    }
                    string pathitem = Path.Combine(pathngay, fileHoSo.SerialLink.Value.ToString());
                    if (!Directory.Exists(pathitem))
                    {
                        Directory.CreateDirectory(pathitem);
                    }

                    string pathsave = "Document/ImgFile/" + now.ToString("yyyy.MM.dd") + "/" + fileHoSo.SerialLink.Value.ToString();

                    fileHoSo.UrlFile = pathsave + '/' + fileviewmodel.file.FileName;
                    var filePath = Path.Combine(pathitem, fileviewmodel.file.FileName);// Path.GetTempFileName();
                    fileHoSo.Dvt = "MB";

                    var stream = new FileStream(filePath, FileMode.Create);
                    await fileviewmodel.file.CopyToAsync(stream);
                    nFCDBContext.FileHoSo.Add(fileHoSo);
                    nFCDBContext.SaveChanges();

                    // Process uploaded files
                    // Don't rely on or trust the FileName property without validation.
                    return new JsonResult("done");
                }
            }
            catch (Exception ex)
            {
                return new JsonResult("Lỗi lưu ảnh " + ex.Message);
            }
        }




        [Route("DeleteFileHoSo")]
        [HttpPost]
        public async Task<IActionResult> DeleteFileHoSo([FromBody] string filehoso)
        {
            try
            {


                //var pathBuilt = Path.Combine(Directory.GetCurrentDirectory(), "SupplierPublic", "NFC/Document/ImgFile");
                DateTime now = DateTime.Now;
                Model.FileHoSo fileHoSo = JsonConvert.DeserializeObject<Model.FileHoSo>(filehoso);
                SqlConnection sqlConnection = prs.Connect();
                sqlConnection.Open();
                string ketqua = "lỗi xóa ảnh";
                ketqua = StaticClassMethod.DeleteFile(fileHoSo, sqlConnection);

                sqlConnection.Close();


                // Process uploaded files
                // Don't rely on or trust the FileName property without validation.
                return new JsonResult(ketqua);

            }
            catch (Exception ex)
            {
                return new JsonResult("Lỗi xóa ảnh " + ex.Message);
            }
        }

        [Route("DeleteFileHoSoEncrypt")]
        [HttpPost]
        public async Task<IActionResult> DeleteFileHoSoEncrypt([FromBody] GetDataFromSql lstParameter)
        {
            try
            {
                string json = prs.Decrypt(lstParameter.sql);

                //var pathBuilt = Path.Combine(Directory.GetCurrentDirectory(), "SupplierPublic", "NFC/Document/ImgFile");
                DateTime now = DateTime.Now;
                Model.FileHoSo fileHoSo = JsonConvert.DeserializeObject<Model.FileHoSo>(json);
                SqlConnection sqlConnection = prs.ConnectSP();
                sqlConnection.Open();
                string ketqua = "lỗi xóa file";
                //ketqua = StaticClassMethod.DeleteFile(fileHoSo, sqlConnection);
                SqlCommand sqlCommand = new SqlCommand("DBMaster.dbo.FileHoSo_Delete", sqlConnection);
                sqlCommand.CommandType = System.Data.CommandType.StoredProcedure;
                SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
                sqlCommand.Transaction = sqlTransaction;
                try
                {
                    sqlCommand.Parameters.AddWithValue("@Serial", fileHoSo.Serial);
                    sqlCommand.ExecuteNonQuery();
                    var pathBuilt = Path.Combine(Directory.GetCurrentDirectory(), "SupplierPublic/", fileHoSo.UrlFile);
                    FileInfo file = new FileInfo(pathBuilt);
                    if (file.Exists)//check file exsit or not  
                    {
                        file.Delete();

                    }
                    //App_ClassDefine.ClassProcess.DeleteFileishost(Path.Combine(Model.ModelAdmin.pathhostfile, fileHoSo.UrlFile));
                    sqlTransaction.Commit();
                    sqlCommand.Dispose();
                    sqlTransaction.Dispose();
                    return new JsonResult("OK");
                }
                catch (Exception ex)
                {
                    sqlTransaction.Rollback();
                    sqlTransaction.Dispose();
                    return new JsonResult(ex.Message);
                }
                sqlConnection.Close();


                // Process uploaded files
                // Don't rely on or trust the FileName property without validation.
                return new JsonResult(ketqua);

            }
            catch (Exception ex)
            {
                return new JsonResult("Lỗi xóa ảnh " + ex.Message);
            }
        }

        [HttpPost("Uploadfilewithgroup")]
        public async Task<IActionResult> UploadFileWithGroup(IFormFile file, [FromForm] string foldername, [FromForm] string filehosojson)
        {
            try
            {
                if (file == null || file.Length == 0)
                {
                    return new JsonResult("No file uploaded");
                }
                var pathforlder = Path.Combine("SupplierPublic/document/", foldername);
                if (!Directory.Exists(pathforlder))
                {
                    Directory.CreateDirectory(pathforlder);
                }
                Model.FileHoSoAPI fileHoSo = JsonConvert.DeserializeObject<Model.FileHoSoAPI>(filehosojson);
                //Tạo tên file riêng để tránh bị trùng
                if (fileHoSo == null)
                {
                    return new JsonResult("Class File API bị NULL ");
                }
                if (fileHoSo.TableNameRoot == null || fileHoSo.NoiDungRoot == null || fileHoSo.SerialRoot == null)
                {
                    return new JsonResult("TableNameRoot hoặc  NoiDungRoot  hoặc SerialRoot không được NULL");
                }
                string filenamehost = prs.RandomString(20) + Path.GetExtension(file.FileName);
                fileHoSo.UrlFile = "document/" + foldername + "/" + filenamehost;

                string filepath = fileHoSo.UrlFile;

                var path = Path.Combine(Directory.GetCurrentDirectory(), "SupplierPublic/" + fileHoSo.UrlFile);

                SqlConnection sqlConnection = prs.ConnectSP();
                sqlConnection.Open();
                using (var stream = new FileStream(path, FileMode.Create))
                {
                    await file.CopyToAsync(stream);
                }
                SqlCommand sqlCommand = new SqlCommand("DBMaster.dbo.FileHoSoAPI_Insert", sqlConnection);
                sqlCommand.CommandType = System.Data.CommandType.StoredProcedure;

                sqlCommand.Parameters.AddWithValue("@TableName", fileHoSo.TableName);
                sqlCommand.Parameters.AddWithValue("@TenFile", fileHoSo.TenFile);
                sqlCommand.Parameters.AddWithValue("@UrlFile", fileHoSo.UrlFile);
                sqlCommand.Parameters.AddWithValue("@DienGiai", fileHoSo.DienGiai);
                sqlCommand.Parameters.AddWithValue("@DungLuong", (fileHoSo.DungLuong == null) ? 0 : Math.Round(fileHoSo.DungLuong.Value, 4));
                sqlCommand.Parameters.AddWithValue("@DVT", "MB");
                sqlCommand.Parameters.AddWithValue("@UserInsert", fileHoSo.UserInsert);
                sqlCommand.Parameters.AddWithValue("@SerialLink", fileHoSo.SerialLink);

                sqlCommand.Parameters.AddWithValue("@SerialRoot", fileHoSo.SerialRoot);
                sqlCommand.Parameters.AddWithValue("@TableNameRoot", fileHoSo.TableNameRoot);
                sqlCommand.Parameters.AddWithValue("@NoiDungRoot", fileHoSo.NoiDungRoot);

                sqlCommand.ExecuteNonQuery();
                sqlCommand.Parameters.Clear();
                sqlCommand.Dispose();
                //StaticClassMethod.SaveFileHoSo(fileHoSo, sqlConnection);
                sqlConnection.Close();
                return new JsonResult("done");
            }
            catch (Exception ex)
            {
                return new JsonResult("Lỗi lưu file " + ex.Message);
            }
        }

        [HttpPost("Uploadfilewithreturn")]
        public async Task<IActionResult> Uploadfilewithreturnlist(IFormFile file, [FromForm] string foldername, [FromForm] string filehosojson)
        {
            Model.FileHoSoAPI fileHoSo = JsonConvert.DeserializeObject<Model.FileHoSoAPI>(filehosojson);
            try
            {
                if (file == null || file.Length == 0)
                {
                    return new JsonResult("No file uploaded");
                }
                var pathforlder = Path.Combine("SupplierPublic/document/", foldername);
                if (!Directory.Exists(pathforlder))
                {
                    Directory.CreateDirectory(pathforlder);
                }
               
                //Tạo tên file riêng để tránh bị trùng
                if (fileHoSo == null)
                {
                    return new JsonResult("Class File API bị NULL ");
                }
                if (fileHoSo.TableNameRoot == null || fileHoSo.NoiDungRoot == null || fileHoSo.SerialRoot == null)
                {
                    return new JsonResult("TableNameRoot hoặc  NoiDungRoot  hoặc SerialRoot không được NULL");
                }
                string filenamehost = prs.RandomString(20) + Path.GetExtension(file.FileName);
                fileHoSo.UrlFile = "document/" + foldername + "/" + filenamehost;

                string filepath = fileHoSo.UrlFile;

                var path = Path.Combine(Directory.GetCurrentDirectory(), "SupplierPublic/" + fileHoSo.UrlFile);

                SqlConnection sqlConnection = prs.ConnectSP();
                sqlConnection.Open();
                using (var stream = new FileStream(path, FileMode.Create))
                {
                    await file.CopyToAsync(stream);
                }
                SqlCommand sqlCommand = new SqlCommand("DBMaster.dbo.FileHoSoAPI_Insert", sqlConnection);
                sqlCommand.CommandType = System.Data.CommandType.StoredProcedure;

                sqlCommand.Parameters.AddWithValue("@TableName", fileHoSo.TableName);
                sqlCommand.Parameters.AddWithValue("@TenFile", fileHoSo.TenFile);
                sqlCommand.Parameters.AddWithValue("@UrlFile", fileHoSo.UrlFile);
                sqlCommand.Parameters.AddWithValue("@DienGiai", fileHoSo.DienGiai);
                sqlCommand.Parameters.AddWithValue("@DungLuong", (fileHoSo.DungLuong == null) ? 0 : Math.Round(fileHoSo.DungLuong.Value, 4));
                sqlCommand.Parameters.AddWithValue("@DVT", "MB");
                sqlCommand.Parameters.AddWithValue("@UserInsert", fileHoSo.UserInsert);
                sqlCommand.Parameters.AddWithValue("@SerialLink", fileHoSo.SerialLink);

                sqlCommand.Parameters.AddWithValue("@SerialRoot", fileHoSo.SerialRoot);
                sqlCommand.Parameters.AddWithValue("@TableNameRoot", fileHoSo.TableNameRoot);
                sqlCommand.Parameters.AddWithValue("@NoiDungRoot", fileHoSo.NoiDungRoot);

                DataTable dt = prs.dt_sqlcmd(sqlCommand, sqlConnection);// sqlCommand.ExecuteNonQuery();
                sqlCommand.Parameters.Clear();
                sqlCommand.Dispose();
                //StaticClassMethod.SaveFileHoSo(fileHoSo, sqlConnection);
                sqlConnection.Close();
                if(dt.Rows.Count>0)
                {
                    fileHoSo.ketqua = "OK";
                    fileHoSo.Serial =dt.Rows[0].SafeField<int>("Serial");
                }
                else
                {
                    fileHoSo.ketqua = "Lỗi lưu file ";

                }
                
                return new JsonResult(fileHoSo);
            }
            catch (Exception ex)
            {
                fileHoSo.ketqua = ex.Message;
                return new JsonResult(fileHoSo);
            }
        }
        [HttpPost("GetBase64Image")]
        public async Task<IActionResult> GetBase64Image(string pathimg)
        {
            // Đường dẫn tới ảnh (ví dụ: wwwroot/images/checkicon.png)
            // var imagePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/images/checkicon.png");
            var path = Path.Combine(Directory.GetCurrentDirectory(), "SupplierPublic/" + pathimg);
            if (!System.IO.File.Exists(pathimg))
            {
                return new JsonResult("Image not found.");
            }

            // Đọc ảnh và chuyển đổi sang base64
            byte[] imageBytes = System.IO.File.ReadAllBytes(pathimg);
            string base64String = Convert.ToBase64String(imageBytes);

            return new JsonResult(base64String);
        }




        [HttpPost]
        [Route("ExportToPdf")]
        public async Task<IActionResult> ExportToPdf([FromBody] GetDataFromSql input)
        {
            try
            {
                string sql = prs.Decrypt(input.sql);
                string jsonParams = input.json;
                // Chuẩn bị MemoryStream để chứa PDF
                using var pdfStream = new MemoryStream();

                // Kết nối SQL
                using (SqlConnection sqlConnection = prs.ConnectSP())
                {
                    await sqlConnection.OpenAsync();

                    using (SqlCommand sqlCommand = new SqlCommand(sql, sqlConnection))
                    {
                        sqlCommand.CommandType =
                            input.typequery == "procedure" ? CommandType.StoredProcedure : CommandType.Text;

                        // ----------- Gán tham số ----------
                        if (!string.IsNullOrEmpty(jsonParams))
                        {
                            var parameters = JsonConvert.DeserializeObject<List<ParameterDefine>>(jsonParams);

                            foreach (var p in parameters)
                            {
                                object value = p.ParameterValue ?? DBNull.Value;

                                if (p.Type == "DataTable" && p.ParameterValue != null)
                                {
                                    value = JsonConvert.DeserializeObject<DataTable>(p.ParameterValue.ToString());
                                }

                                sqlCommand.Parameters.Add(new SqlParameter(p.ParameterName, value));
                            }
                        }
                        XuLyReport xuLyReport = new XuLyReport();
                        DataTable dt = new DataTable();
                        // ---------- Lấy dữ liệu ----------
                        if (input.IsDataSet)
                        {
                            DataSet ds = prs.dts_sqlcmd(sqlCommand, sqlConnection);
                            xuLyReport.GetReport(input, ds, pdfStream);
                        }
                        else
                        {
                            dt = prs.dt_sqlcmd(sqlCommand, sqlConnection);
                            xuLyReport.GetReport(input, dt, pdfStream);
                        }


                        // ---------- Xuất PDF ----------


                        byte[] pdfBytes = pdfStream.ToArray();

                        // ---------- Gửi message nếu cần ----------
                        if (input.topic != null && input.id != null)
                        {
                            if (input.IsPDFDirect)
                            {
                                // Gửi byte[] PDF
                                DataTable dtpdf = new DataTable();
                                dtpdf.Columns.Add("filepdf", typeof(byte[]));

                                DataRow row = dtpdf.NewRow();
                                row["filepdf"] = pdfBytes;
                                dtpdf.Rows.Add(row);
                               
                                _ = SendMsgPrintAsync(input.id, input.topic, dtpdf, input.printid);
                            }
                            else
                            {
                                // Gửi bảng để client tự tạo report
                                _ = SendMsgPrintAsync(input.id, input.topic, dt, input.printid);
                            }
                        }

                        if (pdfBytes.Length == 0)
                            return Content("File PDF trống.");

                        return File(pdfBytes, "application/pdf");
                    }
                }
            }
            catch (Exception ex)
            {
                return BadRequest("Không tạo được file PDF "+ex.Message);
                //return Content("Lỗi tạo PDF: " + ex.Message);
            }
        }

        [HttpPost]
        [Route("ExportToPdfNotEncrypt")]
        public async Task<IActionResult> ExportToPdfNotEncrypt([FromBody] GetDataFromSql input)
        {
            try
            {
                string sql = input.sql;
                string jsonParams = input.json;

                // Chuẩn bị MemoryStream để chứa PDF
                using var pdfStream = new MemoryStream();

                // Kết nối SQL
                using (SqlConnection sqlConnection = prs.ConnectSP())
                {
                    await sqlConnection.OpenAsync();

                    using (SqlCommand sqlCommand = new SqlCommand(sql, sqlConnection))
                    {
                        sqlCommand.CommandType =
                            input.typequery == "procedure" ? CommandType.StoredProcedure : CommandType.Text;

                        // ----------- Gán tham số ----------
                        if (!string.IsNullOrEmpty(jsonParams))
                        {
                            var parameters = JsonConvert.DeserializeObject<List<ParameterDefine>>(jsonParams);

                            foreach (var p in parameters)
                            {
                                object value = p.ParameterValue ?? DBNull.Value;

                                if (p.Type == "DataTable" && p.ParameterValue != null)
                                {
                                    value = JsonConvert.DeserializeObject<DataTable>(p.ParameterValue.ToString());
                                }

                                sqlCommand.Parameters.Add(new SqlParameter(p.ParameterName, value));
                            }
                        }
                        XuLyReport xuLyReport = new XuLyReport();
                        DataTable dt = new DataTable();
                        // ---------- Lấy dữ liệu ----------
                        if (input.IsDataSet)
                        {
                            DataSet ds = prs.dts_sqlcmd(sqlCommand, sqlConnection);
                            xuLyReport.GetReport(input, ds, pdfStream);
                        }
                        else
                        {
                            dt = prs.dt_sqlcmd(sqlCommand, sqlConnection);
                            xuLyReport.GetReport(input, dt, pdfStream);
                        }


                        // ---------- Xuất PDF ----------


                        byte[] pdfBytes = pdfStream.ToArray();

                        // ---------- Gửi message nếu cần ----------
                        if (input.topic != null && input.id != null)
                        {
                            if (input.IsPDFDirect)
                            {
                                // Gửi byte[] PDF
                                DataTable dtpdf = new DataTable();
                                dtpdf.Columns.Add("filepdf", typeof(byte[]));

                                DataRow row = dtpdf.NewRow();
                                row["filepdf"] = pdfBytes;
                                dtpdf.Rows.Add(row);

                                _ = SendMsgPrintAsync(input.id, input.topic, dtpdf);
                            }
                            else
                            {
                                // Gửi bảng để client tự tạo report
                                _ = SendMsgPrintAsync(input.id, input.topic, dt);
                            }
                        }

                        if (pdfBytes.Length == 0)
                            return Content("File PDF trống.");

                        return File(pdfBytes, "application/pdf");
                    }
                }
            }
            catch (Exception ex)
            {
                return Content("Lỗi tạo PDF: " + ex.Message);
            }
        }

        [HttpPost]
        [Route("exportpdf")]
        public async Task<IActionResult> exportpdf([FromBody] GetDataFromSql lstParameter)
        {
            string sql = prs.Decrypt(lstParameter.sql);
            // List<SqlParameter> lst = listParameter.lstparameter;
            string json = lstParameter.json;
            string jsonoutput = "";
            await using (SqlConnection sqlConnection = prs.Connect())
            {
                sqlConnection.Open();
                SqlCommand sqlCommand = new SqlCommand();
                sqlCommand.Connection = sqlConnection;
                try
                {
                    List<ParameterDefine> lstpara = JsonConvert.DeserializeObject<List<ParameterDefine>>(json);

                    foreach (var it in lstpara)
                    {
                        if (it.ParameterValue != null)
                            sqlCommand.Parameters.Add(new SqlParameter(it.ParameterName, it.ParameterValue));
                        else
                            sqlCommand.Parameters.Add(new SqlParameter(it.ParameterName, DBNull.Value));


                    }
                    sqlCommand.CommandText = sql;
                    if (lstParameter.typequery == "procedure")
                    {
                        sqlCommand.CommandType = CommandType.StoredProcedure;
                    }
                    else
                    {
                        sqlCommand.CommandType = CommandType.Text;
                    }
                    DataTable dt = prs.dt_sqlcmd(sqlCommand, sqlConnection);
                    sqlConnection.Close();
                    sqlCommand.Parameters.Clear();
                    sqlCommand.Dispose();
                    jsonoutput = JsonConvert.SerializeObject(dt);
                    dt.Dispose();
                }
                catch (Exception ex)
                {
                    return new JsonResult("Lỗi: " + ex.Message); //string s = ex.Message;
                }
                //object ob = new JsonResult(lstsp);
                return Content(jsonoutput);

            }
        }

        [Route("getchart")]
        [HttpPost]
        public async Task<IActionResult> getchart([FromBody] GetDataFromSql lstParameter)
        {
            string s = prs.Decrypt(lstParameter.sql);

            ClassDieuKien classDieuKien = JsonConvert.DeserializeObject<ClassDieuKien>(s);
            try
            {

                List<string> lstsp = new List<string>();
                if (classDieuKien.MaSP != "")
                {
                    lstsp.Add(classDieuKien.MaSP);
                }
                VeBieuDoFunc veBieuDoFunc = new VeBieuDoFunc();
                string jsonoutput = await veBieuDoFunc.Vebieudo(lstsp, classDieuKien.KhachHang, classDieuKien.NhaMay);
                // string jsonoutput = JsonConvert.SerializeObject(lstimg);

                return new JsonResult(jsonoutput);

            }
            catch (Exception ex)
            {
                return new JsonResult(string.Format("Lỗi: {0}", ex.Message));
            }
            //object ob = new JsonResult(lstsp);
        }

        [Route("exportexcel")]
        [HttpPost]
        public async Task<IActionResult> ExportExcelAsync([FromBody] GetDataFromSql lstParameter)
        {

            string sql = prs.Decrypt(lstParameter.sql);
            // List<SqlParameter> lst = listParameter.lstparameter;
            string json = lstParameter.json;
            try
            {
                await using (SqlConnection sqlConnection = prs.Connect())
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
                    DataSet ds = prs.dts_sqlcmd(sqlCommand, sqlConnection);//Sửa về chữ đầu tiên trong biến là viết thường cho trùng với kiểu Parse của retrofit2

                    sqlConnection.Close();
                    sqlCommand.Parameters.Clear();
                    sqlCommand.Dispose();


                    var exporter = new ExportExcelXml();
                    var content = exporter.ExportToExcel(null);
                    ds.Dispose();
                    return File(content,
                        "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                        "bangke_hoadon.xlsx");


                }
            }
            catch (Exception ex)
            {
                return new JsonResult(string.Format("Lỗi: {0}", ex.Message));
            }

        }



    
        public class FileViewModel
        {
            public string name { get; set; }
            public IFormFile file { get; set; }
        }

        class ClassDieuKien
        {
            public string MaSP { get; set; }
            public string NhaMay { get; set; }
            public string KhachHang { get; set; }
        }
        private async Task SendMsgPrintAsync(string id, string topic, DataTable dt,string printid=null)
        {
            InPhieuJson inPhieuJson = new InPhieuJson();
            try
            {
                inPhieuJson.ketqua = "OK";
                inPhieuJson.dtsource = dt;
                inPhieuJson.id = id;
                if (printid != null)
                {
                    inPhieuJson.printid = printid;
                }
                if(topic.StartsWith("printserver/"))
                {
                    inPhieuJson.topic = "printserver";
                    inPhieuJson.printid = topic.Replace("printserver/", "");
                }
                else
                {
                    inPhieuJson.topic = topic;
                }
                    
                string jsonoutputprint = JsonConvert.SerializeObject(inPhieuJson);
                JsonMsgAndroid jsonMsgAndroid = new JsonMsgAndroid();
                jsonMsgAndroid.typemsg = "print";
                jsonMsgAndroid.message = inPhieuJson.ToJson();

                if (inPhieuJson.topic != null)
                {
                    await _hubContext.Clients.Group(inPhieuJson.topic).SendAsync("ReceiveMessage", jsonMsgAndroid.ToJson());
                }
            }
            catch (Exception ex)
            {
                inPhieuJson.msg = "Lưu thành công nhưng không in được :" + ex.Message;
            }

        }

        private async Task SendMsgKyDuyetAsync(GetDataFromSql getDataFromSql, DataTable dt)
        {
            JsonMsgAndroid jsonMsgAndroid = new JsonMsgAndroid();
            try
            {
                InPhieuJson inPhieuJson = new InPhieuJson();
                inPhieuJson.ketqua = "OK";
                inPhieuJson.dtsource = dt;
                inPhieuJson.id = getDataFromSql.id;
                inPhieuJson.topic = getDataFromSql.topic;
                inPhieuJson.jsondata = getDataFromSql.jsondata;
                inPhieuJson.typename = getDataFromSql.jsondataclassname;

                jsonMsgAndroid.typemsg = getDataFromSql.id;
                jsonMsgAndroid.message = inPhieuJson.ToJson();
                jsonMsgAndroid.topic = getDataFromSql.topic;

                await _hubContext.Clients.Group(jsonMsgAndroid.topic).SendAsync("ReceiveMessage", jsonMsgAndroid.ToJson());

            }
            catch (Exception ex)
            {
                jsonMsgAndroid.message = "Lưu thành công nhưng lỗi gửi tin nhắn :" + ex.Message;
            }

        }
        [Route("sendMsgdataset")]
        [HttpPost]
        public async Task SendMsgPrintDatasetAsync(string id, string topic, DataSet ds)
        {
            InPhieuJson inPhieuJson = new InPhieuJson();
            try
            {
                inPhieuJson.ketqua = "OK";
                inPhieuJson.dataset = JsonConvert.SerializeObject(ds);
                inPhieuJson.id = id;
                inPhieuJson.topic = topic;
                string jsonoutputprint = JsonConvert.SerializeObject(inPhieuJson);
                JsonMsgAndroid jsonMsgAndroid = new JsonMsgAndroid();
                jsonMsgAndroid.typemsg = "print";
                jsonMsgAndroid.message = inPhieuJson.ToJson();

                if (inPhieuJson.topic != null)
                {
                    await _hubContext.Clients.Group(topic).SendAsync("ReceiveMessage", jsonMsgAndroid.ToJson());
                }
            }
            catch (Exception ex)
            {
                inPhieuJson.msg = "Lưu thành công nhưng không in được :" + ex.Message;
            }

        }

        
      
        
    }
}
