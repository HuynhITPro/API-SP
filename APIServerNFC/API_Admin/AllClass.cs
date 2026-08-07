using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;

namespace APIServerNFC
{
    public class AllClass
    {
    }
    public class ExcelExportDefine
    {
        public GetDataFromSql getDataFromSql { get; set; }
        //public string SqlQuery { get; set; }
        public string FileName { get; set; } = "ExportExcel";
        public string SheetName { get; set; } = "Sheet1";
        public string TieuDe { get; set; } = "";
        public string GhiChu { get; set; } = "";
        public int ColumnBegin { get; set; } = 1;
        public int RowBegin { get; set; } = 3;
        public List<HeaderExcel> lstheader { get; set; }

    }
    public class HeaderExcel
    {
        public string HeaderName { get; set; }
        public string HeaderCaption { get; set; }
        //public int RowSpan { get; set; }
    }
    public class JsonFooter
    {
        public string TenBoPhan { get; set; }
        public string HoVaTen { get; set; }
        //public int RowSpan { get; set; }
    }
    public class JsonHeader
    {
        public string MaNCC { get; set; }
        public string TenNCC { get; set; }
        public string DiaChi { get; set; }
        public string? MauSo { get; set; }
        public string? LanSoatXet { get; set; }
        public DateTime? NgayHieuLuc { get; set; }
    }
    public class ChiTietDinhMucRowModel
    {
        // ----- Khóa cây (không có trong grid gốc, cần bổ sung để dùng DxGrid TreeView) -----
        public Guid Id { get; set; } = Guid.NewGuid();


        public string STTIndex { get; set; } = ""; // STT phân cấp (STT1.1, STT1.2, STT1.2.1, ...)
        public string MaCT { get; set; } = "";
        public string MaSP { get; set; } = "";     // ẩn (Visible=false trong bản gốc)
        public string TenSP { get; set; } = "";    // ẩn
        public string TenCT { get; set; } = "";
        public bool ChkGhep { get; set; } = false;         // gridColumn44 / "chkghep"
        public double? SoLuongCTTG { get; set; }
        public double? SoLuongCT { get; set; }
        public double? SoLuongCTMax { get; set; }
        public string LoaiGo { get; set; } = "";
        public string UserDuyet { get; set; } = "";
        public int? LanSuaDoi { get; set; }
        private string _nhom { get; set; }


        public string Nhom
        {
            get
            {

                return _nhom;
            }
            set
            {
                _nhom = value;

                NhomCssClass = _nhom switch
                {
                    "Vế hoàn chỉnh" => "classstylevehoanchinh",
                    "Vế" => "classstyleve",
                    "Cụm" => "classstylecum",
                    "Thanh ghép" => "classstylethanhghep",
                    _ => ""
                };
                InitCellGrid();

            }
        }// gridColumn4 - EditorType = GridComboxNhom (Phase 2)
        public bool? AnDinhMuc { get; set; }

        public string LoaiChiTiet { get; set; } = "";
        public double? Level { get; set; }         // ẩn - giữ lại để tương thích dữ liệu cũ (STT phân cấp)
        public string Parent { get; set; }
        public double? CDayTCShow { get; set; }
        public double? CRongTCShow { get; set; }
        public double? CDaiTCShow { get; set; }
        public double? CDaySCShow { get; set; }
        public double? CRongSCShow { get; set; }
        public double? CDaiSCShow { get; set; }
        public double? SoKhoiTC { get; set; }
        public double? SoKhoiSC { get; set; }      // readonly, tính từ SC
        public double? SXquanhTC { get; set; }     // readonly
        public double? _straikeo { get; set; }
        public double? Straikeo
        {
            get
            {
                return _straikeo;
            }
            set
            {
                _straikeo = value;
                if (_straikeo > 0)
                {
                    ChkGhep = true;
                }

            }

        }
        public string ChatLuong { get; set; } = "";
        public string? CongDoan { get; set; }
        public double? CDaySC { get; set; }
        public double? CRongSC { get; set; }
        public double? CDaiSC { get; set; }
        public double? CDayTC { get; set; }
        public double? CRongTC { get; set; }
        public double? CDaiTC { get; set; }
        public string CongDoanSanXuat { get; set; } = "";
        private string _loaiGhep { get; set; }
        public int Paddingleft { get; set; } = 0;
        public string LoaiGhep
        {
            get
            {
                return _loaiGhep;
            }
            set
            {
                _loaiGhep = value;
                //ChkGhep = !string.IsNullOrWhiteSpace(_loaiGhep);
            }
        }// EditorType = GridComboBoxEx (Phase 2: nạp danh sách loại ghép)
        public string SoMoiGhep { get; set; }
        public string SoThanhGhep { get; set; }
        public string LoaiKeoGhep { get; set; } = "";
        public string ChieuDaiFingerGhep { get; set; }
        public string YeuCauGhep { get; set; } = "";
        public string GhiChu { get; set; } = "";
        public int STT { get; set; }
        public bool? Mua { get; set; } = false;

        public string NhomCssClass { get; set; }
        public bool SoKhoiSC_Visible { get; set; } = true;
        public bool SoKhoiTC_Visible { get; set; } = true;
        public bool SXquanhTC_Visible { get; set; } = true;
        public bool Straikeo_Visible { get; set; } = true;

        public bool CDaySCShow_Visible { get; set; } = true;
        public bool CRongSCShow_Visible { get; set; } = true;
        public bool CDaiSCShow_Visible { get; set; } = true;

        public bool CDayTCShow_Visible { get; set; } = true;
        public bool CRongTCShow_Visible { get; set; } = true;
        public bool CDaiTCShow_Visible { get; set; } = true;

        public bool CDaySC_Visible { get; set; } = true;
        public bool CRongSC_Visible { get; set; } = true;
        public bool CDaiTC_Visible { get; set; } = true;
        public bool? ThanhGhep_Visible { get; set; } = false;
        public bool hasChildren { get; set; } = false;
        public string KichThuoc { get; set; }
        private string[] arrthanhghep = new string[] { "T/G", "TG", "Thanh ghép", "Thanh ghep" };
        private string[] arrtchitiet = new string[] { "Khung", "Nan", "Vai", "Chốt gỗ", "Xà", "Bánh xe", "Bổ" };
        private string[] arrve = new string[] { "Vế", "Cụm" };
        public bool HasError { get; set; } = false;
        public string? ErrorMessage { get; set; } = "";
        public string XacDinhNhom(string? nhomchitiet)
        {

            if (!string.IsNullOrEmpty(nhomchitiet))
                return nhomchitiet;
            if (string.IsNullOrEmpty(TenCT))
                return "";
            bool exists = arrthanhghep.Any(x => TenCT.Contains(x, StringComparison.OrdinalIgnoreCase));
            if (exists)
            {
                return "Thanh ghép";
            }
            exists = arrtchitiet.Any(x => TenCT.Contains(x, StringComparison.OrdinalIgnoreCase));
            if (exists)
            {
                return "Chi tiết";
            }
            exists = arrve.Any(x => TenCT.Contains(x, StringComparison.OrdinalIgnoreCase));
            if (exists)
            {
                return "Vế";
            }
            return "";



        }
        /// <summary>
        /// Xử lý tính diện tích trải keo dựa vào loại ghép.
        /// Tương đương xulystraikeo(GridRow row) cũ.
        /// </summary>
        public void XuLyTraiKeo()
        {
            if (string.IsNullOrEmpty(LoaiGhep))
                return;

            double slcttgTemp = SoLuongCTTG ?? 1;
            if (!ChkGhep)
                return;
            switch (LoaiGhep)
            {
                case "GC":

                    if ((SoLuongCTTG ?? 0) == 0)
                    {
                        SoLuongCTTG = SoLuongCT;
                        SoLuongCT = 0;
                    }
                    SXquanhTC = 0; // Diện tích xung quanh không tính cho thanh ghép

                    if (slcttgTemp >= 2)
                    {
                        Straikeo = 1D / (1000 * 1000) * (slcttgTemp - 1)
                                   * (CRongTC ?? 0) * (CDaiTC ?? 0);
                    }
                    else
                    {
                        Straikeo = (ChkGhep == true)
                            ? 1D / (1000 * 1000) * slcttgTemp * (CRongTC ?? 0) * (CDaiTC ?? 0)
                            : 0;
                    }
                    break;

                case "GN":

                    if ((SoLuongCTTG ?? 0) == 0)
                    {
                        SoLuongCTTG = SoLuongCT;
                        SoLuongCT = 0;
                    }
                    SXquanhTC = 0; // Sơn không tính cho thanh ghép

                    if (slcttgTemp >= 2)
                    {
                        Straikeo = 1D / (1000 * 1000) * (slcttgTemp - 1)
                                   * (CDayTC ?? 0) * (CDaiTC ?? 0);
                    }
                    else
                    {
                        Straikeo = (ChkGhep == true)
                            ? 1D / (1000 * 1000) * slcttgTemp * (CDayTC ?? 0) * (CDaiTC ?? 0)
                            : 0;
                    }
                    break;
                case "GF":
                    if ((SoLuongCTTG ?? 0) == 0)
                    {
                        SoLuongCTTG = SoLuongCT;
                        SoLuongCT = 0;
                    }
                    SXquanhTC = 0; // Sơn không tính cho thanh ghép

                    if (slcttgTemp >= 2)
                    {
                        Straikeo = 1D / (1000 * 1000) * 2 * ((SoLuongCTTG ?? 0) - 1)
                                   * (CDayTC ?? 0) * (CRongTC ?? 0);
                    }
                    else
                    {
                        Straikeo = (ChkGhep == true)
                            ? 1D / (1000 * 1000) * slcttgTemp * 2 * (CDayTC ?? 0) * (CRongTC ?? 0)
                            : 0;
                    }
                    break;
                case "GL":
                    if ((SoLuongCTTG ?? 0) == 0)
                    {
                        SoLuongCTTG = SoLuongCT;
                        SoLuongCT = 0;
                    }
                    SXquanhTC = 0; // Sơn không tính cho thanh ghép

                    Straikeo = (ChkGhep == true)
                        ? 1D / (1000 * 1000) * 1 * (CDayTC ?? 0) * (CDaiTC ?? 0)
                        : 0;
                    break;
                default:

                    break;
            }

        }
        /// <summary>
        /// Xử lý ẩn/hiện các cột Số khối, Diện tích xung quanh, Trải keo
        /// dựa vào việc row có con hay không và giá trị Nhom.
        /// Tương đương xulysokhoivason(GridRow row) cũ.
        /// Quy ước: Diện tích xung quanh và thanh ghép không tính trên cụm hoặc vế,
        ///          Diện tích xung quanh không tính trên thanh ghép.
        /// </summary>
        /// <param name="hasChildren">
        /// True nếu row này có node con trong cây 
        /// (tương đương row.Rows.Count > 0 trong GridRow cũ).
        /// Tính bằng: list.Any(x => x.ParentId == this.Id)
        /// </param>
        public void XuLySoKhoiVaSon()
        {
            if (hasChildren)
            {
                // Dấu số khối của chi tiết gộp các chi tiết con đi
                SoKhoiSC_Visible = false; // Số khối sơ chế dùng để tính định mức
                                          // SoKhoiTC_Visible = false; // Số khối tinh chế tính trên thanh cuối cùng - giữ nguyên comment gốc
            }
            else
            {
                SoKhoiSC_Visible = true;
                SoKhoiTC_Visible = true;
            }

            if (string.IsNullOrEmpty(Nhom))
                return;

            if (Nhom == "Vế" || Nhom == "Cụm" || Nhom == "Vế hoàn chỉnh")
            {
                SXquanhTC_Visible = false; // Diện tích sơn không tính trên cụm hoặc vế
                Straikeo_Visible = true;   // Không tính trên cụm/vế, cho nhập tay (trải keo tính ở ráp)
                SoKhoiSC_Visible = false;
                SoKhoiTC_Visible = false;
            }
            else
            {
                if ((SoLuongCTTG ?? 0) != 0) // Diện tích xung quanh không tính trên thanh ghép
                {
                    SXquanhTC_Visible = false;
                    SoKhoiTC_Visible = false;
                }
                else
                {
                    SXquanhTC_Visible = true;
                    SoKhoiTC_Visible = true; // Số khối tinh chế tính trên chi tiết, hoặc thanh ghép cuối cùng
                }
                Straikeo_Visible = true;
            }
        }
        public void XuLyNhom()
        {
            switch (Nhom)
            {
                case "Vế hoàn chỉnh":
                case "Vế":
                case "Cụm":
                case "Chi tiết":
                    SoLuongCTTG = 0;
                    SoLuongCT = (SoLuongCT ?? 0) + (SoLuongCTTG ?? 0);
                    break;

                case "Thanh ghép":
                    SoLuongCT = 0;
                    SoLuongCTTG = (SoLuongCTTG ?? 0) + (SoLuongCT ?? 0);

                    break;

                default:
                    break;
            }
        }



        public void InitCellGrid()
        {
            // Tất cả chi tiết/vế có chi tiết con thì ẩn số khối
            // vì được tính dựa trên các chi tiết con
            if (hasChildren)
            {
                SoKhoiSC_Visible = false;
                //SoKhoiTC_Visible = false;
            }
            else
            {
                SoKhoiSC_Visible = true;
                SoKhoiTC_Visible = true;
            }
            if (string.IsNullOrEmpty(Nhom))
                return;
            if (Nhom == "Vế" || Nhom == "Cụm" || Nhom == "Vế hoàn chỉnh")
            {
                CDaySCShow_Visible = false;
                CRongSCShow_Visible = false;
                CDaiSCShow_Visible = false;
                SXquanhTC_Visible = false;
                CDayTCShow_Visible = false;
                CRongTCShow_Visible = false;
                CDaiTCShow_Visible = false;
                ThanhGhep_Visible = false;
                Straikeo_Visible = true; // cho phép nhập tay S trải keo
            }
            else
            {
                CDaySCShow_Visible = true;
                CRongSCShow_Visible = true;
                CDaiSCShow_Visible = true;

                CDayTCShow_Visible = true;
                CRongTCShow_Visible = true;
                CDaiTCShow_Visible = true;

                if (Nhom == "Chi tiết")
                {
                    SoLuongCTTG = 0;
                    SoLuongCT = (SoLuongCT ?? 0) + (SoLuongCTTG ?? 0);
                }

                ThanhGhep_Visible = false;

                if ((SoLuongCTTG ?? 0) != 0)
                {
                    SXquanhTC_Visible = false; // Diện tích xung quanh không tính trên thanh ghép
                    SoKhoiTC_Visible = false;  // Số khối tinh chế không tính trên thanh ghép
                }
                else
                {
                    SXquanhTC_Visible = true;
                    SoKhoiTC_Visible = true;
                }
                if (Nhom == "Thanh ghép")
                {
                    ThanhGhep_Visible = true;
                    SoLuongCT = 0;
                    SoLuongCTTG = (SoLuongCTTG ?? 0) + (SoLuongCT ?? 0);
                }

                Straikeo_Visible = true;
            }
        }
    }
    public class TongHopLoaiGo
    {
        public string LoaiGo { get; set; }
        public double? SoKhoiSC { get; set; }
        public double? SoKhoiTC { get; set; }
        public double? SXquanhTC { get; set; }
        public double? Straikeo { get; set; }
        public double? TLSD { get; set; } // Tỷ lệ sử dụng = SoKhoiTC / SoKhoiSC
    }

    public class TongHopChatLuong
    {
        public string? ChatLuong { get; set; }
        public double? SoKhoiSC { get; set; }
        public double? TyLe { get; set; }
    }

    public class PhuLucDinhMuc
    {
        public DateTime? NgayNhan { get; set; }

        public string? TenChiTiet { get; set; }

        public string? Truoc { get; set; }

        public string? Sau { get; set; }

        public string? NguyenNhan { get; set; }

        public int LanSuaDoi { get; set; }

        public string? DienGiai { get; set; }
    }
    public class SanPhamDinhMucModel
    {
        public string MaSP { get; set; }

        public string TenSP { get; set; }

        public string MaKH { get; set; }

        public string KichThuoc { get; set; }

        public int Version { get; set; }

        public DateTime? NgayBanHanh { get; set; }

        public DateTime? NgayApDung { get; set; }

        public string UserLap { get; set; }
        public string TenNguoiLap { get; set; }

        public string UserKiemTra { get; set; }
        public string TenNguoiKiemTra { get; set; }

        public string UserDuyet { get; set; }
        public string TenNguoiDuyet { get; set; }

        public string KhuVuc { get; set; }

        public DateTime NgayInsert { get; set; }

        public DateTime NgayDeXuatApDung { get; set; }

        public byte[] ImageProduct { get; set; }

        public string ArticleNumber { get; set; }
    }
    public class CustomRootDinhMuc
    {
        // Bind "Table" in JSON to "RequestList"

        public List<ChiTietDinhMucRowModel> lstdata { get; set; }

        // Bind "Table1" in JSON to "SimpleRequestList"

        public List<PhuLucDinhMuc> lstphuluc { get; set; }

        public List<SanPhamDinhMucModel> lstsanpham { get; set; }

        public List<TongHopLoaiGo> lstTongHopLoaiGo { get; set; }
    }

}
    
