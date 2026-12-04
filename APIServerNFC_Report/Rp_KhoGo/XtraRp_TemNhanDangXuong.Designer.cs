namespace APIServerNFC.Api_Report
{
    partial class XtraRp_TemNhanDangXuong1Mau2
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            DevExpress.XtraPrinting.BarCode.Code128Generator code128Generator1 = new DevExpress.XtraPrinting.BarCode.Code128Generator();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(XtraRp_TemNhanDangXuong1Mau2));
            this.Detail = new DevExpress.XtraReports.UI.DetailBand();
            this.lblSerial = new DevExpress.XtraReports.UI.XRLabel();
            this.barSerial = new DevExpress.XtraReports.UI.XRBarCode();
            this.lblTieuDe = new DevExpress.XtraReports.UI.XRLabel();
            this.lblHT = new DevExpress.XtraReports.UI.XRLabel();
            this.lblTT = new DevExpress.XtraReports.UI.XRLabel();
            this.lblSoLuong = new DevExpress.XtraReports.UI.XRLabel();
            this.lblSoKhoi = new DevExpress.XtraReports.UI.XRLabel();
            this.lblPhanLoai = new DevExpress.XtraReports.UI.XRLabel();
            this.lblGhiChu = new DevExpress.XtraReports.UI.XRLabel();
            this.lblSanPham = new DevExpress.XtraReports.UI.XRLabel();
            this.lblChiTiet = new DevExpress.XtraReports.UI.XRLabel();
            this.TopMargin = new DevExpress.XtraReports.UI.TopMarginBand();
            this.BottomMargin = new DevExpress.XtraReports.UI.BottomMarginBand();
            this.cfSerial = new DevExpress.XtraReports.UI.CalculatedField();
            this.cfKhongKichThuoc = new DevExpress.XtraReports.UI.CalculatedField();
            this.cfQCHeThong = new DevExpress.XtraReports.UI.CalculatedField();
            ((System.ComponentModel.ISupportInitialize)(this)).BeginInit();
            // 
            // Detail
            // 
            this.Detail.Controls.AddRange(new DevExpress.XtraReports.UI.XRControl[] {
            this.lblSerial,
            this.barSerial,
            this.lblTieuDe,
            this.lblHT,
            this.lblTT,
            this.lblSoLuong,
            this.lblSoKhoi,
            this.lblPhanLoai,
            this.lblGhiChu,
            this.lblSanPham,
            this.lblChiTiet});
            this.Detail.Dpi = 254F;
            this.Detail.HeightF = 413F;
            this.Detail.Name = "Detail";
            // 
            // lblSerial
            // 
            this.lblSerial.Borders = DevExpress.XtraPrinting.BorderSide.None;
            this.lblSerial.CanGrow = false;
            this.lblSerial.Dpi = 254F;
            this.lblSerial.ExpressionBindings.AddRange(new DevExpress.XtraReports.UI.ExpressionBinding[] {
            new DevExpress.XtraReports.UI.ExpressionBinding("BeforePrint", "Text", "[cfSerial]")});
            this.lblSerial.Font = new DevExpress.Drawing.DXFont("Times New Roman", 16F, DevExpress.Drawing.DXFontStyle.Bold);
            this.lblSerial.LocationFloat = new DevExpress.Utils.PointFloat(21F, 0F);
            this.lblSerial.Name = "lblSerial";
            this.lblSerial.Padding = new DevExpress.XtraPrinting.PaddingInfo(0, 0, 0, 0, 254F);
            this.lblSerial.SizeF = new System.Drawing.SizeF(362F, 80F);
            this.lblSerial.StylePriority.UseBorders = false;
            this.lblSerial.StylePriority.UseFont = false;
            this.lblSerial.StylePriority.UsePadding = false;
            this.lblSerial.StylePriority.UseTextAlignment = false;
            this.lblSerial.Text = "P0";
            this.lblSerial.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter;
            this.lblSerial.TextFitMode = DevExpress.XtraReports.UI.TextFitMode.ShrinkOnly;
            this.lblSerial.WordWrap = false;
            // 
            // barSerial
            // 
            this.barSerial.AutoModule = true;
            this.barSerial.Borders = DevExpress.XtraPrinting.BorderSide.None;
            this.barSerial.Dpi = 254F;
            this.barSerial.ExpressionBindings.AddRange(new DevExpress.XtraReports.UI.ExpressionBinding[] {
            new DevExpress.XtraReports.UI.ExpressionBinding("BeforePrint", "Text", "[cfSerial]")});
            this.barSerial.LocationFloat = new DevExpress.Utils.PointFloat(402F, 0F);
            this.barSerial.Name = "barSerial";
            this.barSerial.Padding = new DevExpress.XtraPrinting.PaddingInfo(0, 0, 0, 0, 254F);
            this.barSerial.ShowText = false;
            this.barSerial.SizeF = new System.Drawing.SizeF(466F, 85F);
            this.barSerial.StylePriority.UseBorders = false;
            this.barSerial.StylePriority.UsePadding = false;
            code128Generator1.CharacterSet = DevExpress.XtraPrinting.BarCode.Code128Charset.CharsetAuto;
            this.barSerial.Symbology = code128Generator1;
            // 
            // lblTieuDe
            // 
            this.lblTieuDe.Angle = 90F;
            this.lblTieuDe.Borders = DevExpress.XtraPrinting.BorderSide.None;
            this.lblTieuDe.CanGrow = false;
            this.lblTieuDe.Dpi = 254F;
            this.lblTieuDe.Font = new DevExpress.Drawing.DXFont("Arial", 10F);
            this.lblTieuDe.LocationFloat = new DevExpress.Utils.PointFloat(889F, 0F);
            this.lblTieuDe.Name = "lblTieuDe";
            this.lblTieuDe.Padding = new DevExpress.XtraPrinting.PaddingInfo(0, 0, 0, 0, 254F);
            this.lblTieuDe.SizeF = new System.Drawing.SizeF(51F, 413F);
            this.lblTieuDe.StylePriority.UseBorders = false;
            this.lblTieuDe.StylePriority.UseFont = false;
            this.lblTieuDe.StylePriority.UsePadding = false;
            this.lblTieuDe.StylePriority.UseTextAlignment = false;
            this.lblTieuDe.Text = "Tem nhận dạng";
            this.lblTieuDe.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter;
            this.lblTieuDe.WordWrap = false;
            // 
            // lblHT
            // 
            this.lblHT.Borders = DevExpress.XtraPrinting.BorderSide.None;
            this.lblHT.CanGrow = false;
            this.lblHT.Dpi = 254F;
            this.lblHT.ExpressionBindings.AddRange(new DevExpress.XtraReports.UI.ExpressionBinding[] {
            new DevExpress.XtraReports.UI.ExpressionBinding("BeforePrint", "Text", "Iif(IsNullOrEmpty([cfQCHeThong]), \'\', \'HT: \' + [cfQCHeThong])")});
            this.lblHT.Font = new DevExpress.Drawing.DXFont("Times New Roman", 15F, DevExpress.Drawing.DXFontStyle.Bold);
            this.lblHT.LocationFloat = new DevExpress.Utils.PointFloat(21F, 85F);
            this.lblHT.Name = "lblHT";
            this.lblHT.Padding = new DevExpress.XtraPrinting.PaddingInfo(0, 0, 0, 0, 254F);
            this.lblHT.SizeF = new System.Drawing.SizeF(826F, 72F);
            this.lblHT.StylePriority.UseBorders = false;
            this.lblHT.StylePriority.UseFont = false;
            this.lblHT.StylePriority.UsePadding = false;
            this.lblHT.StylePriority.UseTextAlignment = false;
            this.lblHT.Text = "HT:";
            this.lblHT.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopLeft;
            this.lblHT.TextFitMode = DevExpress.XtraReports.UI.TextFitMode.ShrinkOnly;
            this.lblHT.WordWrap = false;
            // 
            // lblTT
            // 
            this.lblTT.Borders = DevExpress.XtraPrinting.BorderSide.None;
            this.lblTT.CanGrow = false;
            this.lblTT.Dpi = 254F;
            this.lblTT.ExpressionBindings.AddRange(new DevExpress.XtraReports.UI.ExpressionBinding[] {
            new DevExpress.XtraReports.UI.ExpressionBinding("BeforePrint", "Text", "\'TT:\' + [QuyCach]"),
            new DevExpress.XtraReports.UI.ExpressionBinding("BeforePrint", "Visible", "Not (IsNullOrEmpty([QuyCach]) Or [cfQCHeThong] = [QuyCach] Or [cfKhongKichThuoc])" +
                    "")});
            this.lblTT.Font = new DevExpress.Drawing.DXFont("Times New Roman", 15F, DevExpress.Drawing.DXFontStyle.Bold);
            this.lblTT.LocationFloat = new DevExpress.Utils.PointFloat(21F, 157F);
            this.lblTT.Name = "lblTT";
            this.lblTT.Padding = new DevExpress.XtraPrinting.PaddingInfo(0, 0, 0, 0, 254F);
            this.lblTT.SizeF = new System.Drawing.SizeF(826F, 72F);
            this.lblTT.StylePriority.UseBorders = false;
            this.lblTT.StylePriority.UseFont = false;
            this.lblTT.StylePriority.UsePadding = false;
            this.lblTT.StylePriority.UseTextAlignment = false;
            this.lblTT.Text = "TT:";
            this.lblTT.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopLeft;
            this.lblTT.TextFitMode = DevExpress.XtraReports.UI.TextFitMode.ShrinkOnly;
            this.lblTT.WordWrap = false;
            // 
            // lblSoLuong
            // 
            this.lblSoLuong.Borders = DevExpress.XtraPrinting.BorderSide.None;
            this.lblSoLuong.CanGrow = false;
            this.lblSoLuong.Dpi = 254F;
            this.lblSoLuong.ExpressionBindings.AddRange(new DevExpress.XtraReports.UI.ExpressionBinding[] {
            new DevExpress.XtraReports.UI.ExpressionBinding("BeforePrint", "Text", "FormatString(\'Số lượng: {0:#,##0.##}\', [SoLuong])")});
            this.lblSoLuong.Font = new DevExpress.Drawing.DXFont("Times New Roman", 9F);
            this.lblSoLuong.LocationFloat = new DevExpress.Utils.PointFloat(21F, 233F);
            this.lblSoLuong.Name = "lblSoLuong";
            this.lblSoLuong.Padding = new DevExpress.XtraPrinting.PaddingInfo(0, 0, 0, 0, 254F);
            this.lblSoLuong.SizeF = new System.Drawing.SizeF(356F, 42F);
            this.lblSoLuong.StylePriority.UseBorders = false;
            this.lblSoLuong.StylePriority.UseFont = false;
            this.lblSoLuong.StylePriority.UsePadding = false;
            this.lblSoLuong.StylePriority.UseTextAlignment = false;
            this.lblSoLuong.Text = "Số lượng:";
            this.lblSoLuong.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft;
            this.lblSoLuong.TextFitMode = DevExpress.XtraReports.UI.TextFitMode.ShrinkOnly;
            this.lblSoLuong.WordWrap = false;
            // 
            // lblSoKhoi
            // 
            this.lblSoKhoi.Borders = DevExpress.XtraPrinting.BorderSide.None;
            this.lblSoKhoi.CanGrow = false;
            this.lblSoKhoi.Dpi = 254F;
            this.lblSoKhoi.ExpressionBindings.AddRange(new DevExpress.XtraReports.UI.ExpressionBinding[] {
            new DevExpress.XtraReports.UI.ExpressionBinding("BeforePrint", "Text", "FormatString(\'Số khối: {0:#,##0.00}\', [SoKhoi])")});
            this.lblSoKhoi.Font = new DevExpress.Drawing.DXFont("Times New Roman", 9F);
            this.lblSoKhoi.LocationFloat = new DevExpress.Utils.PointFloat(381F, 233F);
            this.lblSoKhoi.Name = "lblSoKhoi";
            this.lblSoKhoi.Padding = new DevExpress.XtraPrinting.PaddingInfo(0, 0, 0, 0, 254F);
            this.lblSoKhoi.SizeF = new System.Drawing.SizeF(402F, 42F);
            this.lblSoKhoi.StylePriority.UseBorders = false;
            this.lblSoKhoi.StylePriority.UseFont = false;
            this.lblSoKhoi.StylePriority.UsePadding = false;
            this.lblSoKhoi.StylePriority.UseTextAlignment = false;
            this.lblSoKhoi.Text = "Số khối:";
            this.lblSoKhoi.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft;
            this.lblSoKhoi.TextFitMode = DevExpress.XtraReports.UI.TextFitMode.ShrinkOnly;
            this.lblSoKhoi.WordWrap = false;
            // 
            // lblPhanLoai
            // 
            this.lblPhanLoai.Borders = DevExpress.XtraPrinting.BorderSide.None;
            this.lblPhanLoai.CanGrow = false;
            this.lblPhanLoai.Dpi = 254F;
            this.lblPhanLoai.ExpressionBindings.AddRange(new DevExpress.XtraReports.UI.ExpressionBinding[] {
            new DevExpress.XtraReports.UI.ExpressionBinding("BeforePrint", "Text", "FormatString(\'Phân loại: {0} , Loại gỗ: {1}\', [PhanLoai], [LoaiGo])")});
            this.lblPhanLoai.Font = new DevExpress.Drawing.DXFont("Times New Roman", 9F);
            this.lblPhanLoai.LocationFloat = new DevExpress.Utils.PointFloat(21F, 275F);
            this.lblPhanLoai.Name = "lblPhanLoai";
            this.lblPhanLoai.Padding = new DevExpress.XtraPrinting.PaddingInfo(0, 0, 0, 0, 254F);
            this.lblPhanLoai.SizeF = new System.Drawing.SizeF(508F, 42F);
            this.lblPhanLoai.StylePriority.UseBorders = false;
            this.lblPhanLoai.StylePriority.UseFont = false;
            this.lblPhanLoai.StylePriority.UsePadding = false;
            this.lblPhanLoai.StylePriority.UseTextAlignment = false;
            this.lblPhanLoai.Text = "Phân loại:";
            this.lblPhanLoai.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft;
            this.lblPhanLoai.TextFitMode = DevExpress.XtraReports.UI.TextFitMode.ShrinkOnly;
            this.lblPhanLoai.WordWrap = false;
            // 
            // lblGhiChu
            // 
            this.lblGhiChu.Borders = DevExpress.XtraPrinting.BorderSide.None;
            this.lblGhiChu.CanGrow = false;
            this.lblGhiChu.Dpi = 254F;
            this.lblGhiChu.ExpressionBindings.AddRange(new DevExpress.XtraReports.UI.ExpressionBinding[] {
            new DevExpress.XtraReports.UI.ExpressionBinding("BeforePrint", "Text", "FormatString(\'Ghi chú: {0}\', [GhiChu])")});
            this.lblGhiChu.Font = new DevExpress.Drawing.DXFont("Times New Roman", 9F);
            this.lblGhiChu.LocationFloat = new DevExpress.Utils.PointFloat(529F, 275F);
            this.lblGhiChu.Name = "lblGhiChu";
            this.lblGhiChu.Padding = new DevExpress.XtraPrinting.PaddingInfo(0, 0, 0, 0, 254F);
            this.lblGhiChu.SizeF = new System.Drawing.SizeF(318F, 42F);
            this.lblGhiChu.StylePriority.UseBorders = false;
            this.lblGhiChu.StylePriority.UseFont = false;
            this.lblGhiChu.StylePriority.UsePadding = false;
            this.lblGhiChu.StylePriority.UseTextAlignment = false;
            this.lblGhiChu.Text = "Ghi chú:";
            this.lblGhiChu.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft;
            this.lblGhiChu.TextFitMode = DevExpress.XtraReports.UI.TextFitMode.ShrinkOnly;
            this.lblGhiChu.WordWrap = false;
            // 
            // lblSanPham
            // 
            this.lblSanPham.Borders = DevExpress.XtraPrinting.BorderSide.None;
            this.lblSanPham.CanGrow = false;
            this.lblSanPham.Dpi = 254F;
            this.lblSanPham.ExpressionBindings.AddRange(new DevExpress.XtraReports.UI.ExpressionBinding[] {
            new DevExpress.XtraReports.UI.ExpressionBinding("BeforePrint", "Text", "FormatString(\'Sản phẩm: {0}\', [TenSP])")});
            this.lblSanPham.Font = new DevExpress.Drawing.DXFont("Times New Roman", 9F);
            this.lblSanPham.LocationFloat = new DevExpress.Utils.PointFloat(21F, 318F);
            this.lblSanPham.Name = "lblSanPham";
            this.lblSanPham.Padding = new DevExpress.XtraPrinting.PaddingInfo(0, 0, 0, 0, 254F);
            this.lblSanPham.SizeF = new System.Drawing.SizeF(847F, 42F);
            this.lblSanPham.StylePriority.UseBorders = false;
            this.lblSanPham.StylePriority.UseFont = false;
            this.lblSanPham.StylePriority.UsePadding = false;
            this.lblSanPham.StylePriority.UseTextAlignment = false;
            this.lblSanPham.Text = "Sản phẩm:";
            this.lblSanPham.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft;
            this.lblSanPham.TextFitMode = DevExpress.XtraReports.UI.TextFitMode.ShrinkOnly;
            this.lblSanPham.WordWrap = false;
            // 
            // lblChiTiet
            // 
            this.lblChiTiet.Borders = DevExpress.XtraPrinting.BorderSide.None;
            this.lblChiTiet.CanGrow = false;
            this.lblChiTiet.Dpi = 254F;
            this.lblChiTiet.ExpressionBindings.AddRange(new DevExpress.XtraReports.UI.ExpressionBinding[] {
            new DevExpress.XtraReports.UI.ExpressionBinding("BeforePrint", "Text", "FormatString(\'Chi tiết: {0}\', [TenChiTiet])")});
            this.lblChiTiet.Font = new DevExpress.Drawing.DXFont("Times New Roman", 9F);
            this.lblChiTiet.LocationFloat = new DevExpress.Utils.PointFloat(21F, 360F);
            this.lblChiTiet.Name = "lblChiTiet";
            this.lblChiTiet.Padding = new DevExpress.XtraPrinting.PaddingInfo(0, 0, 0, 0, 254F);
            this.lblChiTiet.SizeF = new System.Drawing.SizeF(847F, 42F);
            this.lblChiTiet.StylePriority.UseBorders = false;
            this.lblChiTiet.StylePriority.UseFont = false;
            this.lblChiTiet.StylePriority.UsePadding = false;
            this.lblChiTiet.StylePriority.UseTextAlignment = false;
            this.lblChiTiet.Text = "Chi tiết:";
            this.lblChiTiet.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft;
            this.lblChiTiet.TextFitMode = DevExpress.XtraReports.UI.TextFitMode.ShrinkOnly;
            this.lblChiTiet.WordWrap = false;
            // 
            // TopMargin
            // 
            this.TopMargin.Dpi = 254F;
            this.TopMargin.HeightF = 25F;
            this.TopMargin.Name = "TopMargin";
            // 
            // BottomMargin
            // 
            this.BottomMargin.Dpi = 254F;
            this.BottomMargin.HeightF = 25F;
            this.BottomMargin.Name = "BottomMargin";
            // 
            // cfSerial
            // 
            this.cfSerial.Expression = "Iif(IsNullOrEmpty(ToStr([Serial_NK])), \'\', StartsWith(ToStr([Serial_NK]), \'P\'), T" +
    "oStr([Serial_NK]), \'P\' + ToStr([Serial_NK]))";
            this.cfSerial.FieldType = DevExpress.XtraReports.UI.FieldType.String;
            this.cfSerial.Name = "cfSerial";
            // 
            // cfKhongKichThuoc
            // 
            this.cfKhongKichThuoc.Expression = "IsNull([ChieuDay], 0) = 0 And IsNull([ChieuRong], 0) = 0 And IsNull([ChieuDai], 0" +
    ") = 0";
            this.cfKhongKichThuoc.FieldType = DevExpress.XtraReports.UI.FieldType.Boolean;
            this.cfKhongKichThuoc.Name = "cfKhongKichThuoc";
            // 
            // cfQCHeThong
            // 
            this.cfQCHeThong.Expression = resources.GetString("cfQCHeThong.Expression");
            this.cfQCHeThong.FieldType = DevExpress.XtraReports.UI.FieldType.String;
            this.cfQCHeThong.Name = "cfQCHeThong";
            // 
            // XtraRp_TemNhanDangXuong1Mau2
            // 
            this.Bands.AddRange(new DevExpress.XtraReports.UI.Band[] {
            this.Detail,
            this.TopMargin,
            this.BottomMargin});
            this.CalculatedFields.AddRange(new DevExpress.XtraReports.UI.CalculatedField[] {
            this.cfSerial,
            this.cfKhongKichThuoc,
            this.cfQCHeThong});
            this.Dpi = 254F;
            this.Font = new DevExpress.Drawing.DXFont("Times New Roman", 9F);
            this.Margins = new DevExpress.Drawing.DXMargins(25F, 25F, 25F, 25F);
            this.PageHeight = 500;
            this.PageWidth = 1001;
            this.PaperKind = DevExpress.Drawing.Printing.DXPaperKind.Custom;
            this.ReportUnit = DevExpress.XtraReports.UI.ReportUnit.TenthsOfAMillimeter;
            this.SnapGridSize = 2F;
            this.Version = "24.2";
            ((System.ComponentModel.ISupportInitialize)(this)).EndInit();

        }

        #endregion

        private DevExpress.XtraReports.UI.DetailBand Detail;
        private DevExpress.XtraReports.UI.TopMarginBand TopMargin;
        private DevExpress.XtraReports.UI.BottomMarginBand BottomMargin;
        private DevExpress.XtraReports.UI.XRLabel lblSerial;
        private DevExpress.XtraReports.UI.XRBarCode barSerial;
        private DevExpress.XtraReports.UI.XRLabel lblTieuDe;
        private DevExpress.XtraReports.UI.XRLabel lblHT;
        private DevExpress.XtraReports.UI.XRLabel lblTT;
        private DevExpress.XtraReports.UI.XRLabel lblSoLuong;
        private DevExpress.XtraReports.UI.XRLabel lblSoKhoi;
        private DevExpress.XtraReports.UI.XRLabel lblPhanLoai;
        private DevExpress.XtraReports.UI.XRLabel lblGhiChu;
        private DevExpress.XtraReports.UI.XRLabel lblSanPham;
        private DevExpress.XtraReports.UI.XRLabel lblChiTiet;
        private DevExpress.XtraReports.UI.CalculatedField cfSerial;
        private DevExpress.XtraReports.UI.CalculatedField cfKhongKichThuoc;
        private DevExpress.XtraReports.UI.CalculatedField cfQCHeThong;
    }
}
