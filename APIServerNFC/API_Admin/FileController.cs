using Microsoft.AspNetCore.Hosting.Server;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.StaticFiles;
using System;
using System.IO;
using System.Linq;
using System.Net;
using System.Text.RegularExpressions;

namespace APIServerNFC.API_Admin
{
    [Route("api/[controller]")]
    [ApiController]
    public class FileController : ControllerBase
    {
        private readonly FtpService _ftpService;
        public string pathhostpublic = string.Format("ftp://{0}:220/", "123.31.41.25");//Port 220 set cho FTP
        public FileController(FtpService ftpService)
        {
            _ftpService = ftpService;
        }

        public class FtpRequest
        {
            public string FtpUrl { get; set; }
            public string Username { get; set; }
            public string Password { get; set; }
        }

        [HttpPost("download")]
        public IActionResult DownloadFile([FromBody] FtpRequest request)
        {
            request.Username = ModelAdmin.userhost ;
            request.Password = ModelAdmin.passwordhost;
            var fileStream = _ftpService.DownloadFile(request.FtpUrl, request.Username, request.Password);
            return new FileStreamResult(fileStream, "application/octet-stream")
            {
                FileDownloadName = "downloadedfile"
            };
        }

        //chỉ cho truyền vào tên file
        [HttpPost("downloadfile")]
        public IActionResult DownloadFileNew([FromBody] FtpRequest request)
        {
            // 1. Validate input cơ bản
            if (string.IsNullOrWhiteSpace(request?.FtpUrl))
            {
                return BadRequest("Đường dẫn file không hợp lệ.");
            }

            // 2. Chống path traversal (../../etc/passwd, ..\..\, v.v.)
            var relativePath = request.FtpUrl.Replace('\\', '/').TrimStart('/');

            if (relativePath.Contains(".."))
            {
                return BadRequest("Đường dẫn không hợp lệ.");
            }

            // Chỉ cho phép ký tự an toàn: chữ, số, /, _, -, .
            if (!Regex.IsMatch(relativePath, @"^[a-zA-Z0-9_\-./]+$"))
            {
                return BadRequest("Đường dẫn chứa ký tự không hợp lệ.");
            }

            // Tách và validate từng phần path (phòng trường hợp encode ẩn ../)
            var segments = relativePath.Split('/', StringSplitOptions.RemoveEmptyEntries);
            if (segments.Any(s => s == ".." || s == "."))
            {
                return BadRequest("Đường dẫn không hợp lệ.");
            }

            var fileName = segments.Last(); // tên file thật, dùng để trả về và detect content-type

            // 3. Server tự ghép host/scheme cố định — client không có quyền quyết định phần này
            //const string ftpBaseUrl = pathhostpublic;
            var fullFtpUrl = pathhostpublic + string.Join("/", segments);

            // 4. Try-catch xử lý lỗi FTP
            try
            {
                var fileStream = _ftpService.DownloadFile(fullFtpUrl, ModelAdmin.userhost, ModelAdmin.passwordhost);

                if (fileStream == null)
                {
                    return NotFound("Không tìm thấy file.");
                }

                var contentType = GetContentType(fileName);

                return new FileStreamResult(fileStream, contentType)
                {
                    FileDownloadName = fileName
                };
            }
          
            catch (FileNotFoundException)
            {
                return NotFound("File không tồn tại trên server.");
            }
            catch (TimeoutException)
            {
                return StatusCode(504, "Kết nối FTP quá thời gian chờ.");
            }
            catch (Exception ex)
            {
                // Log lỗi chi tiết ở server, nhưng không trả chi tiết nhạy cảm ra client
               // _logger.LogError(ex, "Lỗi khi tải file FTP: {Path}", relativePath);
                return StatusCode(500, "Đã có lỗi xảy ra khi tải file.");
            }
        }
        private static string GetContentType(string fileName)
        {
            var provider = new FileExtensionContentTypeProvider();
            if (!provider.TryGetContentType(fileName, out var contentType))
            {
                contentType = "application/octet-stream"; // fallback nếu không xác định được
            }
            return contentType;
        }
    }

    public class FtpService
    {
        public Stream DownloadFile(string ftpUrl, string username, string password)
        {
            FtpWebRequest request = (FtpWebRequest)WebRequest.Create(ftpUrl);
            request.Method = WebRequestMethods.Ftp.DownloadFile;
            request.Credentials = new NetworkCredential(username, password);

            FtpWebResponse response = (FtpWebResponse)request.GetResponse();
            return response.GetResponseStream();
        }
    }
}
