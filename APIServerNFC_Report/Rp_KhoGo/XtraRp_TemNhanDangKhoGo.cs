using DevExpress.XtraReports.UI;
using System;
using System.Collections;
using System.ComponentModel;
using System.Drawing;

namespace APIServerNFC.Api_Report
{
    /// <summary>
    /// Tem nhận dạng kho gỗ 100x50mm, chuyển từ Crystal rp_BarCodeNhanDangX1 + rp_BarCodeNhanDangDoAm (WinForms App_KhoGo).
    /// Nguồn dữ liệu: kết quả SP_InTemBarcodeKG (mỗi dòng = 1 tem), gán DataSource = DataTable.
    /// Toàn bộ binding nằm trong Designer (ExpressionBindings + CalculatedFields), không xử lý trong code:
    ///  - cfTemAm: KhoangAm khác rỗng -> các ô kiểu tem độ ẩm (…Am) hiện, ô kiểu X1 (…X1) ẩn.
    ///  - cfQCHeThong / cfGo / cfFsc100 / cfKhongKichThuoc: tương ứng công thức @QCHeThong, @go, @fsc100 của Crystal.
    ///  - Mã vạch Code128 bind [Serial_NK].
    /// </summary>
    public partial class XtraRp_TemNhanDangKhoGo : DevExpress.XtraReports.UI.XtraReport
    {
        public XtraRp_TemNhanDangKhoGo()
        {
            InitializeComponent();
        }
    }
}
