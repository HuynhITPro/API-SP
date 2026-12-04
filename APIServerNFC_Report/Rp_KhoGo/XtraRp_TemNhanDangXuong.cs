using DevExpress.XtraReports.UI;
using System;
using System.Collections;
using System.ComponentModel;
using System.Drawing;

namespace APIServerNFC.Api_Report
{
    /// <summary>
    /// Tem nhận dạng xưởng I (mẫu 2) 100x50mm, chuyển từ Crystal rp_TemNhanDangXuong1_Mau2 (WinForms App_KhoGo, Fr_InTemTemp).
    /// Nguồn dữ liệu: mỗi dòng = 1 tem, gán DataSource = DataTable (các cột như dt_printer của Fr_InTemTemp).
    /// Toàn bộ binding nằm trong Designer (ExpressionBindings + CalculatedFields), không xử lý trong code:
    ///  - cfSerial: 'P' + Serial_NK (WinForms tự thêm tiền tố P trước khi in; nếu dữ liệu đã có P thì giữ nguyên).
    ///    Mã vạch Code128 và số serial in to đều lấy từ cfSerial (thay cho cột ảnh [image] của Crystal).
    ///  - cfQCHeThong: công thức @QCHeThong (Khác dài/Khác rộng/Khác dài_rộng/Dote/Ván -> QuyCach, còn lại Dày x Rộng x Dài làm tròn 0 số lẻ).
    ///  - lblHT = @ShowQCHT, lblTT = @QCThucTe (ẩn khi QC hệ thống = QuyCach hoặc không có kích thước).
    /// </summary>
    public partial class XtraRp_TemNhanDangXuong1Mau2 : DevExpress.XtraReports.UI.XtraReport
    {
        public XtraRp_TemNhanDangXuong1Mau2()
        {
            InitializeComponent();
        }
    }
}
