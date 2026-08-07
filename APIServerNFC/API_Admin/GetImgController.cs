using DevExpress.XtraCharts.Native;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Primitives;
using Newtonsoft.Json;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
namespace APIServerNFC.API_Admin
{
    //ví dụ: http://localhost:5001/api/GetImg/B01210014/SanPham
    [Route("api/[controller]")]
    [ApiController]
    public class GetImgController : ControllerBase
    {
        private readonly ClassProcess prs;
        private readonly IMemoryCache _cache;
        private static readonly ConcurrentDictionary<string, CancellationTokenSource> _groupTokens = new();
        // Thêm field này ở đầu class (cùng chỗ khai báo _cache)
        private CancellationTokenSource GetOrCreateGroupToken(string groupKey)
        {
            return _groupTokens.GetOrAdd(groupKey, _ => new CancellationTokenSource());
        }
      
        // Thêm constructor này để DI tự động truyền IMemoryCache vào
        public GetImgController(IMemoryCache cache)
        {
            _cache = cache;
            prs = new ClassProcess();
        }

        [HttpGet("{id}/{type}")]
        public async Task<IActionResult> GetImageSP(string id, string type)
        {
            var cacheKey = $"img_{id}_{type}";

            // Khai báo img với giá trị mặc định để tránh lỗi unassigned
            (byte[] Data, string ContentType) img = default;
            if (!_cache.TryGetValue(cacheKey, out img))
            {
                using (var sqlConnection = prs.ConnectSP())
                {
                    await sqlConnection.OpenAsync();
                    SqlCommand cmd = new SqlCommand();
                    cmd.Connection = sqlConnection;
                    SqlDataReader sqlDataReader = null;

                    byte[]? data = null;
                    string? contentType = null;
                    switch (type)
                    {
                        case "SanPham":
                            cmd.CommandText = "SELECT TOP 1 ImageSanPham FROM [PhieuPallet_TrangBia] WHERE MaSP = @Id and KhuVuc='KV1X;'";
                            cmd.Parameters.AddWithValue("@Id", id);
                            sqlDataReader = await cmd.ExecuteReaderAsync(System.Data.CommandBehavior.SequentialAccess);
                            if (await sqlDataReader.ReadAsync())
                            {
                                var ordinal = sqlDataReader.GetOrdinal("ImageSanPham");

                                if (!await sqlDataReader.IsDBNullAsync(ordinal))
                                {
                                    data = (byte[])sqlDataReader[ordinal];
                                    contentType = GetContentType(data);
                                }
                            }
                            cmd.Dispose();
                            sqlDataReader.Dispose();
                            break;
                        case "ChiTiet":
                            cmd.CommandText =
                           @"use [DataBase_ScansiaPacific2014]
                                SELECT top 1 [ImageChiTiet]
                                FROM [dbo].[ChiTietSP_ImgNhanDang]
                                where MaCT=@Id order by Serial desc";

                            cmd.Parameters.AddWithValue("@Id", id);

                            sqlDataReader = await cmd.ExecuteReaderAsync(System.Data.CommandBehavior.SequentialAccess);

                            if (await sqlDataReader.ReadAsync())
                            {
                                var ordinal = sqlDataReader.GetOrdinal("ImageChiTiet");

                                if (!await sqlDataReader.IsDBNullAsync(ordinal))
                                {
                                    data = (byte[])sqlDataReader[ordinal];
                                    contentType = GetContentType(data);
                                }
                            }
                            break;
                        case "PhieuPallet":
                            cmd.CommandText =
                           @"use [DataBase_ScansiaPacific2014]
                                SELECT top 1 [ImageChiTiet]
                                FROM [dbo].[PhieuPallet_Image]
                                where MaCT=@Id order by Serial desc";

                            cmd.Parameters.AddWithValue("@Id", id);

                            sqlDataReader = await cmd.ExecuteReaderAsync(System.Data.CommandBehavior.SequentialAccess);

                            if (await sqlDataReader.ReadAsync())
                            {
                                var ordinal = sqlDataReader.GetOrdinal("ImageChiTiet");

                                if (!await sqlDataReader.IsDBNullAsync(ordinal))
                                {
                                    data = (byte[])sqlDataReader[ordinal];
                                    contentType = GetContentType(data);
                                }
                            }
                            break;
                        default:
                            NotFound();
                            break;

                    }
                    sqlConnection.Close();
                    cmd.Dispose();
                    // Kiểm tra data null TRƯỚC khi gán vào img
                    if (data == null)
                        return NotFound();

                    img = (data, contentType!); // gán lại img sau khi chắc chắn data hợp lệ

                    _cache.Set(cacheKey, img, new MemoryCacheEntryOptions
                    {
                        SlidingExpiration = TimeSpan.FromMinutes(30),
                        Size = img.Data.Length
                    });
                }
            }

            // Tới đây, img CHẮC CHẮN đã có giá trị hợp lệ
            if (img.Data == null)
                return NotFound();
            Response.Headers.CacheControl = "public,max-age=604800";
            return File(img.Data, img.ContentType);
        }

        [HttpGet("{MaCT}/{PhienBan}/{type}")]
        public async Task<IActionResult> GetImagePhieuPallet(string MaCT, string PhienBan, string type)
        {
            var cacheKey = $"img_{MaCT}_{PhienBan}_{type}";
            (byte[] Data, string ContentType) img = default;
            if (!_cache.TryGetValue(cacheKey, out img))
            {
                using (var sqlConnection = prs.ConnectSP())
                {
                    await sqlConnection.OpenAsync();
                    SqlCommand cmd = new SqlCommand();
                    cmd.Connection = sqlConnection;
                    SqlDataReader sqlDataReader = null;
                    byte[]? data = null;
                    string? contentType = null;
                    switch (type)
                    {
                        case "PhieuPallet":
                            cmd.CommandText =
                           @"use [DataBase_ScansiaPacific2014]
                        SELECT top 1 [ImageChiTiet] as Img
                        FROM [dbo].[PhieuPallet_Image]
                        where MaCT=@MaCT and LanSuaDoi=isnull(@LanSuaDoi,0)";
                            cmd.Parameters.AddWithValue("@MaCT", MaCT);
                            cmd.Parameters.AddWithValue("@LanSuaDoi", PhienBan);
                            
                            break;
                        case "ImageSanPham":
                            cmd.CommandText = @"use [DataBase_ScansiaPacific2014]
                            SELECT [ImageSanPham] as Img
                            FROM [PhieuPallet_TrangBia]
                            where MaSP=@MaSP and KhuVuc=@KhuVuc";
                            cmd.Parameters.AddWithValue("@MaSP", MaCT);
                            cmd.Parameters.AddWithValue("@KhuVuc", "KV1X;");
                            break;
                        case "ImageTongThe":
                            cmd.CommandText = @"use [DataBase_ScansiaPacific2014]
                            SELECT [ImageTongThe] as Img
                            FROM [PhieuPallet_TrangBia]
                            where MaSP=@MaSP and KhuVuc=@KhuVuc";
                            cmd.Parameters.AddWithValue("@MaSP", MaCT);
                            cmd.Parameters.AddWithValue("@KhuVuc", "KV1X;");
                            break;
                        case "Image3View":
                            cmd.CommandText = @"use [DataBase_ScansiaPacific2014]
                            SELECT [Image3View] as Img
                            FROM [PhieuPallet_TrangBia]
                            where MaSP=@MaSP and KhuVuc=@KhuVuc";
                            cmd.Parameters.AddWithValue("@MaSP", MaCT);
                            cmd.Parameters.AddWithValue("@KhuVuc", "KV1X;");
                            break;
                        case "Image3Viewcut":
                            cmd.CommandText = @"use [DataBase_ScansiaPacific2014]
                            SELECT [Image3Viewcut] as Img
                            FROM [PhieuPallet_TrangBia]
                            where MaSP=@MaSP and KhuVuc=@KhuVuc";
                            cmd.Parameters.AddWithValue("@MaSP", MaCT);
                            cmd.Parameters.AddWithValue("@KhuVuc", "KV1X;");
                            break;
                        default:
                            NotFound();
                            break;
                    }
                    sqlDataReader = await cmd.ExecuteReaderAsync(System.Data.CommandBehavior.SequentialAccess);
                    if (await sqlDataReader.ReadAsync())
                    {
                        var ordinal = sqlDataReader.GetOrdinal("Img");
                        if (!await sqlDataReader.IsDBNullAsync(ordinal))
                        {
                            data = (byte[])sqlDataReader[ordinal];
                            contentType = GetContentType(data);
                        }
                    }
                    sqlConnection.Close();
                    cmd.Dispose();

                    if (data == null)
                        return NotFound();

                    img = (data, contentType!);

                    // ----- PHẦN THÊM MỚI: gắn expiration token theo nhóm MaCT + type -----
                    var groupKey = $"img_{MaCT}_{type}";
                    var groupToken = GetOrCreateGroupToken(groupKey);

                    var cacheOptions = new MemoryCacheEntryOptions
                    {
                        SlidingExpiration = TimeSpan.FromMinutes(30),
                        Size = img.Data.Length
                    };
                    cacheOptions.AddExpirationToken(new CancellationChangeToken(groupToken.Token));

                    _cache.Set(cacheKey, img, cacheOptions);
                    // ------------------------------------------------------------------
                }
            }

            if (img.Data == null)
                return NotFound();

            Response.Headers.CacheControl = "public,max-age=604800";
            return File(img.Data, img.ContentType);
        }
        [HttpGet("{MaCT}/{PhienBan}/{KhuVuc}/{type}")]
        public async Task<IActionResult> GetImagePhieuPalletKhuVuc(string MaCT, string PhienBan,string KhuVuc, string type)
        {
            var cacheKey = $"img_{MaCT}_{PhienBan}_{KhuVuc}_{type}";
            (byte[] Data, string ContentType) img = default;
            if (!_cache.TryGetValue(cacheKey, out img))
            {
                using (var sqlConnection = prs.ConnectSP())
                {
                    await sqlConnection.OpenAsync();
                    SqlCommand cmd = new SqlCommand();
                    cmd.Connection = sqlConnection;
                    SqlDataReader sqlDataReader = null;
                    byte[]? data = null;
                    string? contentType = null;
                    switch (type)
                    {
                        case "PhieuPallet":
                            cmd.CommandText =
                           @"use [DataBase_ScansiaPacific2014]
                        SELECT top 1 [ImageChiTiet] as Img
                        FROM [dbo].[PhieuPallet_Image]
                        where MaCT=@MaCT and LanSuaDoi=isnull(@LanSuaDoi,0) and KhuVuc in (@KhuVuc,@KhuVuc+';')";
                            cmd.Parameters.AddWithValue("@MaCT", MaCT);
                            cmd.Parameters.AddWithValue("@LanSuaDoi", PhienBan);
                            cmd.Parameters.AddWithValue("@KhuVuc", KhuVuc);
                            break;
                        case "ImageSanPham":
                            cmd.CommandText = @"use [DataBase_ScansiaPacific2014]
                            SELECT [ImageSanPham] as Img
                            FROM [PhieuPallet_TrangBia]
                            where MaSP=@MaSP and KhuVuc=@KhuVuc";
                            cmd.Parameters.AddWithValue("@MaSP", MaCT);
                            cmd.Parameters.AddWithValue("@KhuVuc", "KV1X;");
                            break;
                        case "ImageTongThe":
                            cmd.CommandText = @"use [DataBase_ScansiaPacific2014]
                            SELECT [ImageTongThe] as Img
                            FROM [PhieuPallet_TrangBia]
                            where MaSP=@MaSP and KhuVuc=@KhuVuc";
                            cmd.Parameters.AddWithValue("@MaSP", MaCT);
                            cmd.Parameters.AddWithValue("@KhuVuc", "KV1X;");
                            break;
                        case "Image3View":
                            cmd.CommandText = @"use [DataBase_ScansiaPacific2014]
                            SELECT [Image3View] as Img
                            FROM [PhieuPallet_TrangBia]
                            where MaSP=@MaSP and KhuVuc=@KhuVuc";
                            cmd.Parameters.AddWithValue("@MaSP", MaCT);
                            cmd.Parameters.AddWithValue("@KhuVuc", "KV1X;");
                            break;
                        case "Image3Viewcut":
                            cmd.CommandText = @"use [DataBase_ScansiaPacific2014]
                            SELECT [Image3Viewcut] as Img
                            FROM [PhieuPallet_TrangBia]
                            where MaSP=@MaSP and KhuVuc=@KhuVuc";
                            cmd.Parameters.AddWithValue("@MaSP", MaCT);
                            cmd.Parameters.AddWithValue("@KhuVuc", "KV1X;");
                            break;
                        default:
                            NotFound();
                            break;
                    }
                    sqlDataReader = await cmd.ExecuteReaderAsync(System.Data.CommandBehavior.SequentialAccess);
                    if (await sqlDataReader.ReadAsync())
                    {
                        var ordinal = sqlDataReader.GetOrdinal("Img");
                        if (!await sqlDataReader.IsDBNullAsync(ordinal))
                        {
                            data = (byte[])sqlDataReader[ordinal];
                            contentType = GetContentType(data);
                        }
                    }
                    sqlConnection.Close();
                    cmd.Dispose();

                    if (data == null)
                        return NotFound();

                    img = (data, contentType!);

                    // ----- PHẦN THÊM MỚI: gắn expiration token theo nhóm MaCT + type -----
                    var groupKey = $"img_{MaCT}_{type}";
                    var groupToken = GetOrCreateGroupToken(groupKey);

                    var cacheOptions = new MemoryCacheEntryOptions
                    {
                        SlidingExpiration = TimeSpan.FromMinutes(30),
                        Size = img.Data.Length
                    };
                    cacheOptions.AddExpirationToken(new CancellationChangeToken(groupToken.Token));

                    _cache.Set(cacheKey, img, cacheOptions);
                    // ------------------------------------------------------------------
                }
            }

            if (img.Data == null)
                return NotFound();

            Response.Headers.CacheControl = "public,max-age=604800";
            return File(img.Data, img.ContentType);
        }
        private string GetContentType(byte[] data)
        {
            if (data.Length >= 4)
            {
                // PNG: 89 50 4E 47
                if (data[0] == 0x89 && data[1] == 0x50 && data[2] == 0x4E && data[3] == 0x47)
                    return "image/png";

                // JPEG: FF D8 FF
                if (data[0] == 0xFF && data[1] == 0xD8 && data[2] == 0xFF)
                    return "image/jpeg";

                // GIF: 47 49 46 38
                if (data[0] == 0x47 && data[1] == 0x49 && data[2] == 0x46 && data[3] == 0x38)
                    return "image/gif";

                // BMP: 42 4D
                if (data[0] == 0x42 && data[1] == 0x4D)
                    return "image/bmp";

                // WebP: RIFF....WEBP
                if (data.Length >= 12 && data[0] == 0x52 && data[1] == 0x49 && data[2] == 0x46 && data[3] == 0x46
                    && data[8] == 0x57 && data[9] == 0x45 && data[10] == 0x42 && data[11] == 0x50)
                    return "image/webp";
            }

            return "image/jpeg"; // fallback mặc định nếu không nhận diện được
        }

        [HttpPost("ClearImgCache/{id}/{type}")]
        public IActionResult ClearImgCache(string id, string type)
        {
            var cacheKey = $"img_{id}_{type}";
            bool existed = _cache.TryGetValue(cacheKey, out _);
            _cache.Remove(cacheKey);

            return Ok(new
            {
                ketqua = "OK",
                cacheKey = cacheKey,
                daXoa = existed
            });
        }

        [HttpPost("ClearImgPhieuPalletCache/{MaCT}/{type}/{PhienBan?}")]
        public IActionResult ClearImgPhieuPalletCache(string MaCT, string type, string? PhienBan = null)
        {
            // Trường hợp có PhienBan cụ thể -> xóa đúng 1 key như cũ
            if (!string.IsNullOrEmpty(PhienBan))
            {
                var cacheKey = $"img_{MaCT}_{PhienBan}_{type}";
                bool existed = _cache.TryGetValue(cacheKey, out _);
                _cache.Remove(cacheKey);

                return Ok(new
                {
                    ketqua = "OK",
                    cacheKey,
                    daXoa = existed
                });
            }

            // Trường hợp PhienBan null -> xóa toàn bộ cache thuộc nhóm MaCT + type
            var groupKey = $"img_{MaCT}_{type}";
            bool groupExisted = false;

            if (_groupTokens.TryRemove(groupKey, out var token))
            {
                groupExisted = true;
                token.Cancel();
                token.Dispose();
            }

            return Ok(new
            {
                ketqua = "OK",
                groupKey,
                daXoaCaNhom = groupExisted
            });
        }
    }
}
