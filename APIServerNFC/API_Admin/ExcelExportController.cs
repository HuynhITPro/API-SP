using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace APIServerNFC.API_Admin
{
    [Route("api/[controller]")]
    [ApiController]
    public class ExcelExportController : ControllerBase
    {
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

    }
}
