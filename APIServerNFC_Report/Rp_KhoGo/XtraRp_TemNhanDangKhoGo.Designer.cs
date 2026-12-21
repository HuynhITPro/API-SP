namespace APIServerNFC.Api_Report
{
    partial class XtraRp_TemNhanDangKhoGo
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(XtraRp_TemNhanDangKhoGo));
            this.Detail = new DevExpress.XtraReports.UI.DetailBand();
            this.panelKhung = new DevExpress.XtraReports.UI.XRPanel();
            this.tblHeader = new DevExpress.XtraReports.UI.XRTable();
            this.rowHeader = new DevExpress.XtraReports.UI.XRTableRow();
            this.cellMauSo = new DevExpress.XtraReports.UI.XRTableCell();
            this.cellLanSoatXet = new DevExpress.XtraReports.UI.XRTableCell();
            this.cellNgayHieuLuc = new DevExpress.XtraReports.UI.XRTableCell();
            this.lblCongTy = new DevExpress.XtraReports.UI.XRLabel();
            this.lblHT = new DevExpress.XtraReports.UI.XRLabel();
            this.lblTT = new DevExpress.XtraReports.UI.XRLabel();
            this.lblSoLuong = new DevExpress.XtraReports.UI.XRLabel();
            this.lblSoKhoi = new DevExpress.XtraReports.UI.XRLabel();
            this.lblKhoangAm = new DevExpress.XtraReports.UI.XRLabel();
            this.lblSoPhieuX1 = new DevExpress.XtraReports.UI.XRLabel();
            this.lblSoPhieuAm = new DevExpress.XtraReports.UI.XRLabel();
            this.lblFscGo = new DevExpress.XtraReports.UI.XRLabel();
            this.lblChatLuongGo = new DevExpress.XtraReports.UI.XRLabel();
            this.lblChatLuong = new DevExpress.XtraReports.UI.XRLabel();
            this.lblNgayNhap = new DevExpress.XtraReports.UI.XRLabel();
            this.lblTenSPCap = new DevExpress.XtraReports.UI.XRLabel();
            this.lblTenSPX1 = new DevExpress.XtraReports.UI.XRLabel();
            this.lblMaKienX1 = new DevExpress.XtraReports.UI.XRLabel();
            this.lblTenSPAm = new DevExpress.XtraReports.UI.XRLabel();
            this.lblTenCTCap = new DevExpress.XtraReports.UI.XRLabel();
            this.lblTenCTX1 = new DevExpress.XtraReports.UI.XRLabel();
            this.lblTenCTAm = new DevExpress.XtraReports.UI.XRLabel();
            this.lblMaKienAm = new DevExpress.XtraReports.UI.XRLabel();
            this.lblNguonGo = new DevExpress.XtraReports.UI.XRLabel();
            this.lblSerial = new DevExpress.XtraReports.UI.XRLabel();
            this.barSerial = new DevExpress.XtraReports.UI.XRBarCode();
            this.TopMargin = new DevExpress.XtraReports.UI.TopMarginBand();
            this.BottomMargin = new DevExpress.XtraReports.UI.BottomMarginBand();
            this.cfTemAm = new DevExpress.XtraReports.UI.CalculatedField();
            this.cfKhongKichThuoc = new DevExpress.XtraReports.UI.CalculatedField();
            this.cfQCHeThong = new DevExpress.XtraReports.UI.CalculatedField();
            this.cfGo = new DevExpress.XtraReports.UI.CalculatedField();
            this.cfFsc100 = new DevExpress.XtraReports.UI.CalculatedField();
            ((System.ComponentModel.ISupportInitialize)(this.tblHeader)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this)).BeginInit();
            // 
            // Detail
            // 
            this.Detail.Controls.AddRange(new DevExpress.XtraReports.UI.XRControl[] {
            this.panelKhung});
            this.Detail.Dpi = 254F;
            this.Detail.HeightF = 500F;
            this.Detail.Name = "Detail";
            // 
            // panelKhung
            // 
            this.panelKhung.Borders = ((DevExpress.XtraPrinting.BorderSide)((((DevExpress.XtraPrinting.BorderSide.Left | DevExpress.XtraPrinting.BorderSide.Top) 
            | DevExpress.XtraPrinting.BorderSide.Right) 
            | DevExpress.XtraPrinting.BorderSide.Bottom)));
            this.panelKhung.BorderWidth = 1F;
            this.panelKhung.Controls.AddRange(new DevExpress.XtraReports.UI.XRControl[] {
            this.tblHeader,
            this.lblCongTy,
            this.lblHT,
            this.lblTT,
            this.lblSoLuong,
            this.lblSoKhoi,
            this.lblKhoangAm,
            this.lblSoPhieuX1,
            this.lblSoPhieuAm,
            this.lblFscGo,
            this.lblChatLuongGo,
            this.lblChatLuong,
            this.lblNgayNhap,
            this.lblTenSPCap,
            this.lblTenSPX1,
            this.lblMaKienX1,
            this.lblTenSPAm,
            this.lblTenCTCap,
            this.lblTenCTX1,
            this.lblTenCTAm,
            this.lblMaKienAm,
            this.lblNguonGo,
            this.lblSerial,
            this.barSerial});
            this.panelKhung.Dpi = 254F;
            this.panelKhung.LocationFloat = new DevExpress.Utils.PointFloat(0F, 0F);
            this.panelKhung.Name = "panelKhung";
            this.panelKhung.SizeF = new System.Drawing.SizeF(998F, 496F);
            this.panelKhung.StylePriority.UseBorders = false;
            this.panelKhung.StylePriority.UseBorderWidth = false;
            // 
            // tblHeader
            // 
            this.tblHeader.Borders = DevExpress.XtraPrinting.BorderSide.Bottom;
            this.tblHeader.Dpi = 254F;
            this.tblHeader.Font = new DevExpress.Drawing.DXFont("Times New Roman", 7F);
            this.tblHeader.LocationFloat = new DevExpress.Utils.PointFloat(0F, 0F);
            this.tblHeader.Name = "tblHeader";
            this.tblHeader.Padding = new DevExpress.XtraPrinting.PaddingInfo(0, 0, 0, 0, 254F);
            this.tblHeader.Rows.AddRange(new DevExpress.XtraReports.UI.XRTableRow[] {
            this.rowHeader});
            this.tblHeader.SizeF = new System.Drawing.SizeF(998F, 40.5F);
            this.tblHeader.StylePriority.UseBorders = false;
            this.tblHeader.StylePriority.UseFont = false;
            this.tblHeader.StylePriority.UsePadding = false;
            this.tblHeader.StylePriority.UseTextAlignment = false;
            this.tblHeader.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter;
            // 
            // rowHeader
            // 
            this.rowHeader.Cells.AddRange(new DevExpress.XtraReports.UI.XRTableCell[] {
            this.cellMauSo,
            this.cellLanSoatXet,
            this.cellNgayHieuLuc});
            this.rowHeader.Dpi = 254F;
            this.rowHeader.Name = "rowHeader";
            this.rowHeader.Weight = 1D;
            // 
            // cellMauSo
            // 
            this.cellMauSo.Borders = ((DevExpress.XtraPrinting.BorderSide)((DevExpress.XtraPrinting.BorderSide.Right | DevExpress.XtraPrinting.BorderSide.Bottom)));
            this.cellMauSo.Dpi = 254F;
            this.cellMauSo.Name = "cellMauSo";
            this.cellMauSo.StylePriority.UseBorders = false;
            this.cellMauSo.Text = "Mẫu số: 001/BM/QĐNDSP";
            this.cellMauSo.Weight = 383D;
            // 
            // cellLanSoatXet
            // 
            this.cellLanSoatXet.Borders = ((DevExpress.XtraPrinting.BorderSide)((DevExpress.XtraPrinting.BorderSide.Right | DevExpress.XtraPrinting.BorderSide.Bottom)));
            this.cellLanSoatXet.Dpi = 254F;
            this.cellLanSoatXet.Name = "cellLanSoatXet";
            this.cellLanSoatXet.StylePriority.UseBorders = false;
            this.cellLanSoatXet.Text = "Lần soát xét: 03";
            this.cellLanSoatXet.Weight = 272.5D;
            // 
            // cellNgayHieuLuc
            // 
            this.cellNgayHieuLuc.Dpi = 254F;
            this.cellNgayHieuLuc.Name = "cellNgayHieuLuc";
            this.cellNgayHieuLuc.Text = "Ngày hiệu lực: 13/08/2019";
            this.cellNgayHieuLuc.Weight = 342.5D;
            // 
            // lblCongTy
            // 
            this.lblCongTy.Angle = 90F;
            this.lblCongTy.Borders = DevExpress.XtraPrinting.BorderSide.None;
            this.lblCongTy.CanGrow = false;
            this.lblCongTy.Dpi = 254F;
            this.lblCongTy.ExpressionBindings.AddRange(new DevExpress.XtraReports.UI.ExpressionBinding[] {
            new DevExpress.XtraReports.UI.ExpressionBinding("BeforePrint", "Text", "\'CTY TNHH SCANSIA PACIFIC\' + Iif(IsNullOrEmpty(Trim([DienThoai])), \'\', \'   \' + [D" +
                    "ienThoai])")});
            this.lblCongTy.Font = new DevExpress.Drawing.DXFont("Times New Roman", 6F);
            this.lblCongTy.LocationFloat = new DevExpress.Utils.PointFloat(4F, 46F);
            this.lblCongTy.Name = "lblCongTy";
            this.lblCongTy.Padding = new DevExpress.XtraPrinting.PaddingInfo(0, 0, 0, 0, 254F);
            this.lblCongTy.SizeF = new System.Drawing.SizeF(26F, 440F);
            this.lblCongTy.StylePriority.UseBorders = false;
            this.lblCongTy.StylePriority.UseFont = false;
            this.lblCongTy.StylePriority.UsePadding = false;
            this.lblCongTy.StylePriority.UseTextAlignment = false;
            this.lblCongTy.Text = "CTY TNHH SCANSIA PACIFIC";
            this.lblCongTy.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter;
            this.lblCongTy.WordWrap = false;
            // 
            // lblHT
            // 
            this.lblHT.Borders = DevExpress.XtraPrinting.BorderSide.None;
            this.lblHT.CanGrow = false;
            this.lblHT.Dpi = 254F;
            this.lblHT.ExpressionBindings.AddRange(new DevExpress.XtraReports.UI.ExpressionBinding[] {
            new DevExpress.XtraReports.UI.ExpressionBinding("BeforePrint", "Text", "Iif(IsNullOrEmpty([cfQCHeThong]), \'\', \'HT: \' + [cfQCHeThong])")});
            this.lblHT.Font = new DevExpress.Drawing.DXFont("Times New Roman", 18F, DevExpress.Drawing.DXFontStyle.Bold);
            this.lblHT.LocationFloat = new DevExpress.Utils.PointFloat(40F, 44F);
            this.lblHT.Name = "lblHT";
            this.lblHT.Padding = new DevExpress.XtraPrinting.PaddingInfo(0, 0, 0, 0, 254F);
            this.lblHT.SizeF = new System.Drawing.SizeF(685F, 73F);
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
            new DevExpress.XtraReports.UI.ExpressionBinding("BeforePrint", "Text", "Iif([cfTemAm], \'TT:\', \'TT: \') + [QuyCach]"),
            new DevExpress.XtraReports.UI.ExpressionBinding("BeforePrint", "Visible", "Not (IsNullOrEmpty([QuyCach]) Or [cfQCHeThong] = [QuyCach] Or [cfKhongKichThuoc])" +
                    "")});
            this.lblTT.Font = new DevExpress.Drawing.DXFont("Times New Roman", 18F, DevExpress.Drawing.DXFontStyle.Bold);
            this.lblTT.LocationFloat = new DevExpress.Utils.PointFloat(40F, 117F);
            this.lblTT.Name = "lblTT";
            this.lblTT.Padding = new DevExpress.XtraPrinting.PaddingInfo(0, 0, 0, 0, 254F);
            this.lblTT.SizeF = new System.Drawing.SizeF(685F, 73F);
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
            this.lblSoLuong.AllowMarkupText = true;
            this.lblSoLuong.Borders = DevExpress.XtraPrinting.BorderSide.None;
            this.lblSoLuong.CanGrow = false;
            this.lblSoLuong.Dpi = 254F;
            this.lblSoLuong.ExpressionBindings.AddRange(new DevExpress.XtraReports.UI.ExpressionBinding[] {
            new DevExpress.XtraReports.UI.ExpressionBinding("BeforePrint", "Text", "\'Số lượng: <size=12><b>\' + FormatString(\'{0:#,##0.##}\', [SoLuong]) + \'</b></size>" +
                    "\'")});
            this.lblSoLuong.Font = new DevExpress.Drawing.DXFont("Times New Roman", 10F);
            this.lblSoLuong.LocationFloat = new DevExpress.Utils.PointFloat(728F, 48F);
            this.lblSoLuong.Name = "lblSoLuong";
            this.lblSoLuong.Padding = new DevExpress.XtraPrinting.PaddingInfo(0, 0, 0, 0, 254F);
            this.lblSoLuong.SizeF = new System.Drawing.SizeF(262F, 48F);
            this.lblSoLuong.StylePriority.UseBorders = false;
            this.lblSoLuong.StylePriority.UseFont = false;
            this.lblSoLuong.StylePriority.UsePadding = false;
            this.lblSoLuong.StylePriority.UseTextAlignment = false;
            this.lblSoLuong.Text = "Số lượng:";
            this.lblSoLuong.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft;
            this.lblSoLuong.WordWrap = false;
            // 
            // lblSoKhoi
            // 
            this.lblSoKhoi.AllowMarkupText = true;
            this.lblSoKhoi.Borders = DevExpress.XtraPrinting.BorderSide.None;
            this.lblSoKhoi.CanGrow = false;
            this.lblSoKhoi.Dpi = 254F;
            this.lblSoKhoi.ExpressionBindings.AddRange(new DevExpress.XtraReports.UI.ExpressionBinding[] {
            new DevExpress.XtraReports.UI.ExpressionBinding("BeforePrint", "Text", "\'Số khối: <size=12><b>\' + FormatString(\'{0:#,##0.00}\', [SoKhoi]) + \'</b></size>\'")});
            this.lblSoKhoi.Font = new DevExpress.Drawing.DXFont("Times New Roman", 10F);
            this.lblSoKhoi.LocationFloat = new DevExpress.Utils.PointFloat(728F, 96F);
            this.lblSoKhoi.Name = "lblSoKhoi";
            this.lblSoKhoi.Padding = new DevExpress.XtraPrinting.PaddingInfo(0, 0, 0, 0, 254F);
            this.lblSoKhoi.SizeF = new System.Drawing.SizeF(262F, 48F);
            this.lblSoKhoi.StylePriority.UseBorders = false;
            this.lblSoKhoi.StylePriority.UseFont = false;
            this.lblSoKhoi.StylePriority.UsePadding = false;
            this.lblSoKhoi.StylePriority.UseTextAlignment = false;
            this.lblSoKhoi.Text = "Số khối:";
            this.lblSoKhoi.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft;
            this.lblSoKhoi.WordWrap = false;
            // 
            // lblKhoangAm
            // 
            this.lblKhoangAm.Borders = DevExpress.XtraPrinting.BorderSide.None;
            this.lblKhoangAm.CanGrow = false;
            this.lblKhoangAm.Dpi = 254F;
            this.lblKhoangAm.ExpressionBindings.AddRange(new DevExpress.XtraReports.UI.ExpressionBinding[] {
            new DevExpress.XtraReports.UI.ExpressionBinding("BeforePrint", "Text", "[KhoangAm]"),
            new DevExpress.XtraReports.UI.ExpressionBinding("BeforePrint", "Visible", "[cfTemAm]")});
            this.lblKhoangAm.Font = new DevExpress.Drawing.DXFont("Arial", 20F, DevExpress.Drawing.DXFontStyle.Bold);
            this.lblKhoangAm.LocationFloat = new DevExpress.Utils.PointFloat(700F, 145F);
            this.lblKhoangAm.Name = "lblKhoangAm";
            this.lblKhoangAm.Padding = new DevExpress.XtraPrinting.PaddingInfo(0, 0, 0, 0, 254F);
            this.lblKhoangAm.SizeF = new System.Drawing.SizeF(290F, 76F);
            this.lblKhoangAm.StylePriority.UseBorders = false;
            this.lblKhoangAm.StylePriority.UseFont = false;
            this.lblKhoangAm.StylePriority.UsePadding = false;
            this.lblKhoangAm.StylePriority.UseTextAlignment = false;
            this.lblKhoangAm.Text = "11 - 13";
            this.lblKhoangAm.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight;
            this.lblKhoangAm.TextFitMode = DevExpress.XtraReports.UI.TextFitMode.ShrinkOnly;
            this.lblKhoangAm.WordWrap = false;
            // 
            // lblSoPhieuX1
            // 
            this.lblSoPhieuX1.Borders = DevExpress.XtraPrinting.BorderSide.None;
            this.lblSoPhieuX1.CanGrow = false;
            this.lblSoPhieuX1.Dpi = 254F;
            this.lblSoPhieuX1.ExpressionBindings.AddRange(new DevExpress.XtraReports.UI.ExpressionBinding[] {
            new DevExpress.XtraReports.UI.ExpressionBinding("BeforePrint", "Text", "FormatString(\'Số phiếu: {0} - {1} - {2}{3}\', [SoPhieu], [cfGo], [FSC], [cfFsc100]" +
                    ")"),
            new DevExpress.XtraReports.UI.ExpressionBinding("BeforePrint", "Visible", "Not [cfTemAm]")});
            this.lblSoPhieuX1.Font = new DevExpress.Drawing.DXFont("Times New Roman", 10F);
            this.lblSoPhieuX1.LocationFloat = new DevExpress.Utils.PointFloat(36F, 192F);
            this.lblSoPhieuX1.Name = "lblSoPhieuX1";
            this.lblSoPhieuX1.Padding = new DevExpress.XtraPrinting.PaddingInfo(0, 0, 0, 0, 254F);
            this.lblSoPhieuX1.SizeF = new System.Drawing.SizeF(650F, 42F);
            this.lblSoPhieuX1.StylePriority.UseBorders = false;
            this.lblSoPhieuX1.StylePriority.UseFont = false;
            this.lblSoPhieuX1.StylePriority.UsePadding = false;
            this.lblSoPhieuX1.StylePriority.UseTextAlignment = false;
            this.lblSoPhieuX1.Text = "Số phiếu:";
            this.lblSoPhieuX1.TextAlignment = DevExpress.XtraPrinting.TextAlignment.BottomLeft;
            this.lblSoPhieuX1.TextFitMode = DevExpress.XtraReports.UI.TextFitMode.ShrinkOnly;
            this.lblSoPhieuX1.WordWrap = false;
            // 
            // lblSoPhieuAm
            // 
            this.lblSoPhieuAm.Borders = DevExpress.XtraPrinting.BorderSide.None;
            this.lblSoPhieuAm.CanGrow = false;
            this.lblSoPhieuAm.Dpi = 254F;
            this.lblSoPhieuAm.ExpressionBindings.AddRange(new DevExpress.XtraReports.UI.ExpressionBinding[] {
            new DevExpress.XtraReports.UI.ExpressionBinding("BeforePrint", "Text", "[SoPhieu]"),
            new DevExpress.XtraReports.UI.ExpressionBinding("BeforePrint", "Visible", "[cfTemAm]")});
            this.lblSoPhieuAm.Font = new DevExpress.Drawing.DXFont("Times New Roman", 10F);
            this.lblSoPhieuAm.LocationFloat = new DevExpress.Utils.PointFloat(36F, 192F);
            this.lblSoPhieuAm.Name = "lblSoPhieuAm";
            this.lblSoPhieuAm.Padding = new DevExpress.XtraPrinting.PaddingInfo(0, 0, 0, 0, 254F);
            this.lblSoPhieuAm.SizeF = new System.Drawing.SizeF(360F, 42F);
            this.lblSoPhieuAm.StylePriority.UseBorders = false;
            this.lblSoPhieuAm.StylePriority.UseFont = false;
            this.lblSoPhieuAm.StylePriority.UsePadding = false;
            this.lblSoPhieuAm.StylePriority.UseTextAlignment = false;
            this.lblSoPhieuAm.Text = "Số phiếu:";
            this.lblSoPhieuAm.TextAlignment = DevExpress.XtraPrinting.TextAlignment.BottomLeft;
            this.lblSoPhieuAm.TextFitMode = DevExpress.XtraReports.UI.TextFitMode.ShrinkOnly;
            this.lblSoPhieuAm.TextFormatString = "Số phiếu: {0}";
            this.lblSoPhieuAm.WordWrap = false;
            // 
            // lblFscGo
            // 
            this.lblFscGo.Borders = DevExpress.XtraPrinting.BorderSide.None;
            this.lblFscGo.CanGrow = false;
            this.lblFscGo.Dpi = 254F;
            this.lblFscGo.ExpressionBindings.AddRange(new DevExpress.XtraReports.UI.ExpressionBinding[] {
            new DevExpress.XtraReports.UI.ExpressionBinding("BeforePrint", "Text", "FormatString(\'{0}{1} - {2}\', [FSC], [cfFsc100], [cfGo])"),
            new DevExpress.XtraReports.UI.ExpressionBinding("BeforePrint", "Visible", "[cfTemAm]")});
            this.lblFscGo.Font = new DevExpress.Drawing.DXFont("Times New Roman", 9F);
            this.lblFscGo.LocationFloat = new DevExpress.Utils.PointFloat(400F, 192F);
            this.lblFscGo.Name = "lblFscGo";
            this.lblFscGo.Padding = new DevExpress.XtraPrinting.PaddingInfo(0, 0, 0, 0, 254F);
            this.lblFscGo.SizeF = new System.Drawing.SizeF(300F, 42F);
            this.lblFscGo.StylePriority.UseBorders = false;
            this.lblFscGo.StylePriority.UseFont = false;
            this.lblFscGo.StylePriority.UsePadding = false;
            this.lblFscGo.StylePriority.UseTextAlignment = false;
            this.lblFscGo.Text = "FSC 100% - Gỗ khô";
            this.lblFscGo.TextAlignment = DevExpress.XtraPrinting.TextAlignment.BottomLeft;
            this.lblFscGo.TextFitMode = DevExpress.XtraReports.UI.TextFitMode.ShrinkOnly;
            this.lblFscGo.WordWrap = false;
            // 
            // lblChatLuongGo
            // 
            this.lblChatLuongGo.Borders = DevExpress.XtraPrinting.BorderSide.None;
            this.lblChatLuongGo.CanGrow = false;
            this.lblChatLuongGo.Dpi = 254F;
            this.lblChatLuongGo.ExpressionBindings.AddRange(new DevExpress.XtraReports.UI.ExpressionBinding[] {
            new DevExpress.XtraReports.UI.ExpressionBinding("BeforePrint", "Text", "[DiaChi]"),
            new DevExpress.XtraReports.UI.ExpressionBinding("BeforePrint", "Visible", "Not [cfTemAm]")});
            this.lblChatLuongGo.Font = new DevExpress.Drawing.DXFont("Times New Roman", 10F);
            this.lblChatLuongGo.LocationFloat = new DevExpress.Utils.PointFloat(694F, 192F);
            this.lblChatLuongGo.Name = "lblChatLuongGo";
            this.lblChatLuongGo.Padding = new DevExpress.XtraPrinting.PaddingInfo(0, 0, 0, 0, 254F);
            this.lblChatLuongGo.SizeF = new System.Drawing.SizeF(298F, 42F);
            this.lblChatLuongGo.StylePriority.UseBorders = false;
            this.lblChatLuongGo.StylePriority.UseFont = false;
            this.lblChatLuongGo.StylePriority.UsePadding = false;
            this.lblChatLuongGo.StylePriority.UseTextAlignment = false;
            this.lblChatLuongGo.Text = "Chất lượng gỗ:";
            this.lblChatLuongGo.TextAlignment = DevExpress.XtraPrinting.TextAlignment.BottomLeft;
            this.lblChatLuongGo.TextFitMode = DevExpress.XtraReports.UI.TextFitMode.ShrinkOnly;
            this.lblChatLuongGo.TextFormatString = "Chất lượng gỗ: {0}";
            this.lblChatLuongGo.WordWrap = false;
            // 
            // lblChatLuong
            // 
            this.lblChatLuong.Borders = DevExpress.XtraPrinting.BorderSide.None;
            this.lblChatLuong.CanGrow = false;
            this.lblChatLuong.Dpi = 254F;
            this.lblChatLuong.ExpressionBindings.AddRange(new DevExpress.XtraReports.UI.ExpressionBinding[] {
            new DevExpress.XtraReports.UI.ExpressionBinding("BeforePrint", "Text", "FormatString(\'Chất lượng: {0}, Phân loại: {1}, Loại gỗ: {2}\', [ChatLuong], [PhanL" +
                    "oai], [LoaiGo])")});
            this.lblChatLuong.Font = new DevExpress.Drawing.DXFont("Times New Roman", 9F);
            this.lblChatLuong.LocationFloat = new DevExpress.Utils.PointFloat(36F, 236F);
            this.lblChatLuong.Name = "lblChatLuong";
            this.lblChatLuong.Padding = new DevExpress.XtraPrinting.PaddingInfo(0, 0, 0, 0, 254F);
            this.lblChatLuong.SizeF = new System.Drawing.SizeF(645F, 38F);
            this.lblChatLuong.StylePriority.UseBorders = false;
            this.lblChatLuong.StylePriority.UseFont = false;
            this.lblChatLuong.StylePriority.UsePadding = false;
            this.lblChatLuong.StylePriority.UseTextAlignment = false;
            this.lblChatLuong.Text = "Chất lượng:";
            this.lblChatLuong.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft;
            this.lblChatLuong.TextFitMode = DevExpress.XtraReports.UI.TextFitMode.ShrinkOnly;
            this.lblChatLuong.WordWrap = false;
            // 
            // lblNgayNhap
            // 
            this.lblNgayNhap.Borders = DevExpress.XtraPrinting.BorderSide.None;
            this.lblNgayNhap.CanGrow = false;
            this.lblNgayNhap.Dpi = 254F;
            this.lblNgayNhap.ExpressionBindings.AddRange(new DevExpress.XtraReports.UI.ExpressionBinding[] {
            new DevExpress.XtraReports.UI.ExpressionBinding("BeforePrint", "Text", "[Ngay]")});
            this.lblNgayNhap.Font = new DevExpress.Drawing.DXFont("Times New Roman", 8.5F);
            this.lblNgayNhap.LocationFloat = new DevExpress.Utils.PointFloat(694F, 236F);
            this.lblNgayNhap.Name = "lblNgayNhap";
            this.lblNgayNhap.Padding = new DevExpress.XtraPrinting.PaddingInfo(0, 0, 0, 0, 254F);
            this.lblNgayNhap.SizeF = new System.Drawing.SizeF(298F, 38F);
            this.lblNgayNhap.StylePriority.UseBorders = false;
            this.lblNgayNhap.StylePriority.UseFont = false;
            this.lblNgayNhap.StylePriority.UsePadding = false;
            this.lblNgayNhap.StylePriority.UseTextAlignment = false;
            this.lblNgayNhap.Text = "Ngày nhập:";
            this.lblNgayNhap.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft;
            this.lblNgayNhap.TextFitMode = DevExpress.XtraReports.UI.TextFitMode.ShrinkOnly;
            this.lblNgayNhap.TextFormatString = "Ngày nhập: {0:dd/MM/yyyy}";
            this.lblNgayNhap.WordWrap = false;
            // 
            // lblTenSPCap
            // 
            this.lblTenSPCap.Borders = DevExpress.XtraPrinting.BorderSide.None;
            this.lblTenSPCap.CanGrow = false;
            this.lblTenSPCap.Dpi = 254F;
            this.lblTenSPCap.Font = new DevExpress.Drawing.DXFont("Times New Roman", 10F);
            this.lblTenSPCap.LocationFloat = new DevExpress.Utils.PointFloat(36F, 276F);
            this.lblTenSPCap.Name = "lblTenSPCap";
            this.lblTenSPCap.Padding = new DevExpress.XtraPrinting.PaddingInfo(0, 0, 0, 0, 254F);
            this.lblTenSPCap.SizeF = new System.Drawing.SizeF(114F, 40F);
            this.lblTenSPCap.StylePriority.UseBorders = false;
            this.lblTenSPCap.StylePriority.UseFont = false;
            this.lblTenSPCap.StylePriority.UsePadding = false;
            this.lblTenSPCap.StylePriority.UseTextAlignment = false;
            this.lblTenSPCap.Text = "Tên SP:";
            this.lblTenSPCap.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft;
            this.lblTenSPCap.WordWrap = false;
            // 
            // lblTenSPX1
            // 
            this.lblTenSPX1.Borders = DevExpress.XtraPrinting.BorderSide.None;
            this.lblTenSPX1.CanGrow = false;
            this.lblTenSPX1.Dpi = 254F;
            this.lblTenSPX1.ExpressionBindings.AddRange(new DevExpress.XtraReports.UI.ExpressionBinding[] {
            new DevExpress.XtraReports.UI.ExpressionBinding("BeforePrint", "Text", "Iif(IsNullOrEmpty([TenSP]), [MaSP], IsNullOrEmpty([MaSP]), [TenSP], [TenSP] + \' -" +
                    " \' + [MaSP])"),
            new DevExpress.XtraReports.UI.ExpressionBinding("BeforePrint", "Visible", "Not [cfTemAm]")});
            this.lblTenSPX1.Font = new DevExpress.Drawing.DXFont("Times New Roman", 8F);
            this.lblTenSPX1.LocationFloat = new DevExpress.Utils.PointFloat(150F, 276F);
            this.lblTenSPX1.Name = "lblTenSPX1";
            this.lblTenSPX1.Padding = new DevExpress.XtraPrinting.PaddingInfo(0, 0, 0, 0, 254F);
            this.lblTenSPX1.SizeF = new System.Drawing.SizeF(554F, 40F);
            this.lblTenSPX1.StylePriority.UseBorders = false;
            this.lblTenSPX1.StylePriority.UseFont = false;
            this.lblTenSPX1.StylePriority.UsePadding = false;
            this.lblTenSPX1.StylePriority.UseTextAlignment = false;
            this.lblTenSPX1.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft;
            this.lblTenSPX1.TextFitMode = DevExpress.XtraReports.UI.TextFitMode.ShrinkOnly;
            this.lblTenSPX1.WordWrap = false;
            // 
            // lblMaKienX1
            // 
            this.lblMaKienX1.Borders = DevExpress.XtraPrinting.BorderSide.None;
            this.lblMaKienX1.CanGrow = false;
            this.lblMaKienX1.Dpi = 254F;
            this.lblMaKienX1.ExpressionBindings.AddRange(new DevExpress.XtraReports.UI.ExpressionBinding[] {
            new DevExpress.XtraReports.UI.ExpressionBinding("BeforePrint", "Text", "[MaKien]"),
            new DevExpress.XtraReports.UI.ExpressionBinding("BeforePrint", "Visible", "Not [cfTemAm]")});
            this.lblMaKienX1.Font = new DevExpress.Drawing.DXFont("Times New Roman", 10F);
            this.lblMaKienX1.LocationFloat = new DevExpress.Utils.PointFloat(712F, 276F);
            this.lblMaKienX1.Name = "lblMaKienX1";
            this.lblMaKienX1.Padding = new DevExpress.XtraPrinting.PaddingInfo(0, 0, 0, 0, 254F);
            this.lblMaKienX1.SizeF = new System.Drawing.SizeF(278F, 40F);
            this.lblMaKienX1.StylePriority.UseBorders = false;
            this.lblMaKienX1.StylePriority.UseFont = false;
            this.lblMaKienX1.StylePriority.UsePadding = false;
            this.lblMaKienX1.StylePriority.UseTextAlignment = false;
            this.lblMaKienX1.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft;
            this.lblMaKienX1.TextFitMode = DevExpress.XtraReports.UI.TextFitMode.ShrinkOnly;
            this.lblMaKienX1.WordWrap = false;
            // 
            // lblTenSPAm
            // 
            this.lblTenSPAm.Borders = DevExpress.XtraPrinting.BorderSide.None;
            this.lblTenSPAm.CanGrow = false;
            this.lblTenSPAm.Dpi = 254F;
            this.lblTenSPAm.ExpressionBindings.AddRange(new DevExpress.XtraReports.UI.ExpressionBinding[] {
            new DevExpress.XtraReports.UI.ExpressionBinding("BeforePrint", "Text", "Iif(IsNullOrEmpty([MaSP]), [TenSP], IsNullOrEmpty([TenSP]), [MaSP], [MaSP] + \' - " +
                    "\' + [TenSP])"),
            new DevExpress.XtraReports.UI.ExpressionBinding("BeforePrint", "Visible", "[cfTemAm]")});
            this.lblTenSPAm.Font = new DevExpress.Drawing.DXFont("Times New Roman", 8F);
            this.lblTenSPAm.LocationFloat = new DevExpress.Utils.PointFloat(150F, 276F);
            this.lblTenSPAm.Name = "lblTenSPAm";
            this.lblTenSPAm.Padding = new DevExpress.XtraPrinting.PaddingInfo(0, 0, 0, 0, 254F);
            this.lblTenSPAm.SizeF = new System.Drawing.SizeF(840F, 40F);
            this.lblTenSPAm.StylePriority.UseBorders = false;
            this.lblTenSPAm.StylePriority.UseFont = false;
            this.lblTenSPAm.StylePriority.UsePadding = false;
            this.lblTenSPAm.StylePriority.UseTextAlignment = false;
            this.lblTenSPAm.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft;
            this.lblTenSPAm.TextFitMode = DevExpress.XtraReports.UI.TextFitMode.ShrinkOnly;
            this.lblTenSPAm.WordWrap = false;
            // 
            // lblTenCTCap
            // 
            this.lblTenCTCap.Borders = DevExpress.XtraPrinting.BorderSide.None;
            this.lblTenCTCap.CanGrow = false;
            this.lblTenCTCap.Dpi = 254F;
            this.lblTenCTCap.Font = new DevExpress.Drawing.DXFont("Times New Roman", 10F);
            this.lblTenCTCap.LocationFloat = new DevExpress.Utils.PointFloat(36F, 318F);
            this.lblTenCTCap.Name = "lblTenCTCap";
            this.lblTenCTCap.Padding = new DevExpress.XtraPrinting.PaddingInfo(0, 0, 0, 0, 254F);
            this.lblTenCTCap.SizeF = new System.Drawing.SizeF(128F, 40F);
            this.lblTenCTCap.StylePriority.UseBorders = false;
            this.lblTenCTCap.StylePriority.UseFont = false;
            this.lblTenCTCap.StylePriority.UsePadding = false;
            this.lblTenCTCap.StylePriority.UseTextAlignment = false;
            this.lblTenCTCap.Text = "Tên CT:";
            this.lblTenCTCap.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft;
            this.lblTenCTCap.WordWrap = false;
            // 
            // lblTenCTX1
            // 
            this.lblTenCTX1.Borders = DevExpress.XtraPrinting.BorderSide.None;
            this.lblTenCTX1.CanGrow = false;
            this.lblTenCTX1.Dpi = 254F;
            this.lblTenCTX1.ExpressionBindings.AddRange(new DevExpress.XtraReports.UI.ExpressionBinding[] {
            new DevExpress.XtraReports.UI.ExpressionBinding("BeforePrint", "Text", "[TenChiTiet]"),
            new DevExpress.XtraReports.UI.ExpressionBinding("BeforePrint", "Visible", "Not [cfTemAm]")});
            this.lblTenCTX1.Font = new DevExpress.Drawing.DXFont("Times New Roman", 8F);
            this.lblTenCTX1.LocationFloat = new DevExpress.Utils.PointFloat(164F, 318F);
            this.lblTenCTX1.Name = "lblTenCTX1";
            this.lblTenCTX1.Padding = new DevExpress.XtraPrinting.PaddingInfo(0, 0, 0, 0, 254F);
            this.lblTenCTX1.SizeF = new System.Drawing.SizeF(826F, 40F);
            this.lblTenCTX1.StylePriority.UseBorders = false;
            this.lblTenCTX1.StylePriority.UseFont = false;
            this.lblTenCTX1.StylePriority.UsePadding = false;
            this.lblTenCTX1.StylePriority.UseTextAlignment = false;
            this.lblTenCTX1.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft;
            this.lblTenCTX1.TextFitMode = DevExpress.XtraReports.UI.TextFitMode.ShrinkOnly;
            this.lblTenCTX1.WordWrap = false;
            // 
            // lblTenCTAm
            // 
            this.lblTenCTAm.Borders = DevExpress.XtraPrinting.BorderSide.None;
            this.lblTenCTAm.CanGrow = false;
            this.lblTenCTAm.Dpi = 254F;
            this.lblTenCTAm.ExpressionBindings.AddRange(new DevExpress.XtraReports.UI.ExpressionBinding[] {
            new DevExpress.XtraReports.UI.ExpressionBinding("BeforePrint", "Text", "[TenChiTiet]"),
            new DevExpress.XtraReports.UI.ExpressionBinding("BeforePrint", "Visible", "[cfTemAm]")});
            this.lblTenCTAm.Font = new DevExpress.Drawing.DXFont("Times New Roman", 8F);
            this.lblTenCTAm.LocationFloat = new DevExpress.Utils.PointFloat(164F, 318F);
            this.lblTenCTAm.Name = "lblTenCTAm";
            this.lblTenCTAm.Padding = new DevExpress.XtraPrinting.PaddingInfo(0, 0, 0, 0, 254F);
            this.lblTenCTAm.SizeF = new System.Drawing.SizeF(590F, 40F);
            this.lblTenCTAm.StylePriority.UseBorders = false;
            this.lblTenCTAm.StylePriority.UseFont = false;
            this.lblTenCTAm.StylePriority.UsePadding = false;
            this.lblTenCTAm.StylePriority.UseTextAlignment = false;
            this.lblTenCTAm.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft;
            this.lblTenCTAm.TextFitMode = DevExpress.XtraReports.UI.TextFitMode.ShrinkOnly;
            this.lblTenCTAm.WordWrap = false;
            // 
            // lblMaKienAm
            // 
            this.lblMaKienAm.Borders = DevExpress.XtraPrinting.BorderSide.None;
            this.lblMaKienAm.CanGrow = false;
            this.lblMaKienAm.Dpi = 254F;
            this.lblMaKienAm.ExpressionBindings.AddRange(new DevExpress.XtraReports.UI.ExpressionBinding[] {
            new DevExpress.XtraReports.UI.ExpressionBinding("BeforePrint", "Text", "Iif(IsNullOrEmpty(Trim([SoKeHoach])), [MaKien], IsNullOrEmpty(Trim([MaKien])), \'K" +
                    "H: \' + [SoKeHoach], [MaKien] + \' - KH: \' + [SoKeHoach])"),
            new DevExpress.XtraReports.UI.ExpressionBinding("BeforePrint", "Visible", "[cfTemAm]")});
            this.lblMaKienAm.Font = new DevExpress.Drawing.DXFont("Arial", 11F);
            this.lblMaKienAm.LocationFloat = new DevExpress.Utils.PointFloat(758F, 318F);
            this.lblMaKienAm.Name = "lblMaKienAm";
            this.lblMaKienAm.Padding = new DevExpress.XtraPrinting.PaddingInfo(0, 0, 0, 0, 254F);
            this.lblMaKienAm.SizeF = new System.Drawing.SizeF(232F, 40F);
            this.lblMaKienAm.StylePriority.UseBorders = false;
            this.lblMaKienAm.StylePriority.UseFont = false;
            this.lblMaKienAm.StylePriority.UsePadding = false;
            this.lblMaKienAm.StylePriority.UseTextAlignment = false;
            this.lblMaKienAm.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter;
            this.lblMaKienAm.TextFitMode = DevExpress.XtraReports.UI.TextFitMode.ShrinkOnly;
            this.lblMaKienAm.WordWrap = false;
            // 
            // lblNguonGo
            // 
            this.lblNguonGo.Borders = DevExpress.XtraPrinting.BorderSide.None;
            this.lblNguonGo.CanGrow = false;
            this.lblNguonGo.Dpi = 254F;
            this.lblNguonGo.ExpressionBindings.AddRange(new DevExpress.XtraReports.UI.ExpressionBinding[] {
            new DevExpress.XtraReports.UI.ExpressionBinding("BeforePrint", "Text", "[NguonGoc]")});
            this.lblNguonGo.Font = new DevExpress.Drawing.DXFont("Times New Roman", 9F);
            this.lblNguonGo.LocationFloat = new DevExpress.Utils.PointFloat(36F, 358F);
            this.lblNguonGo.Name = "lblNguonGo";
            this.lblNguonGo.Padding = new DevExpress.XtraPrinting.PaddingInfo(0, 0, 0, 0, 254F);
            this.lblNguonGo.SizeF = new System.Drawing.SizeF(458F, 38F);
            this.lblNguonGo.StylePriority.UseBorders = false;
            this.lblNguonGo.StylePriority.UseFont = false;
            this.lblNguonGo.StylePriority.UsePadding = false;
            this.lblNguonGo.StylePriority.UseTextAlignment = false;
            this.lblNguonGo.Text = "Nguồn gỗ:";
            this.lblNguonGo.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft;
            this.lblNguonGo.TextFitMode = DevExpress.XtraReports.UI.TextFitMode.ShrinkOnly;
            this.lblNguonGo.TextFormatString = "Nguồn gỗ:{0}";
            this.lblNguonGo.WordWrap = false;
            // 
            // lblSerial
            // 
            this.lblSerial.AllowMarkupText = true;
            this.lblSerial.Borders = DevExpress.XtraPrinting.BorderSide.None;
            this.lblSerial.CanGrow = false;
            this.lblSerial.Dpi = 254F;
            this.lblSerial.ExpressionBindings.AddRange(new DevExpress.XtraReports.UI.ExpressionBinding[] {
            new DevExpress.XtraReports.UI.ExpressionBinding("BeforePrint", "Text", "\'<size=20>\' + [MaKH] + \'</size> \' + [TenKH]")});
            this.lblSerial.Font = new DevExpress.Drawing.DXFont("Arial", 30F, DevExpress.Drawing.DXFontStyle.Bold);
            this.lblSerial.LocationFloat = new DevExpress.Utils.PointFloat(499F, 358F);
            this.lblSerial.Name = "lblSerial";
            this.lblSerial.Padding = new DevExpress.XtraPrinting.PaddingInfo(0, 6, 0, 0, 254F);
            this.lblSerial.SizeF = new System.Drawing.SizeF(495F, 132F);
            this.lblSerial.StylePriority.UseBorders = false;
            this.lblSerial.StylePriority.UseFont = false;
            this.lblSerial.StylePriority.UsePadding = false;
            this.lblSerial.StylePriority.UseTextAlignment = false;
            this.lblSerial.TextAlignment = DevExpress.XtraPrinting.TextAlignment.BottomRight;
            this.lblSerial.WordWrap = false;
            // 
            // barSerial
            // 
            this.barSerial.Borders = DevExpress.XtraPrinting.BorderSide.None;
            this.barSerial.Dpi = 254F;
            this.barSerial.ExpressionBindings.AddRange(new DevExpress.XtraReports.UI.ExpressionBinding[] {
            new DevExpress.XtraReports.UI.ExpressionBinding("BeforePrint", "Text", "[Serial_NK]")});
            this.barSerial.LocationFloat = new DevExpress.Utils.PointFloat(42F, 398F);
            this.barSerial.Module = 4.1F;
            this.barSerial.Name = "barSerial";
            this.barSerial.Padding = new DevExpress.XtraPrinting.PaddingInfo(0, 0, 0, 0, 254F);
            this.barSerial.ShowText = false;
            this.barSerial.SizeF = new System.Drawing.SizeF(453F, 78F);
            this.barSerial.StylePriority.UseBorders = false;
            this.barSerial.StylePriority.UsePadding = false;
            code128Generator1.CharacterSet = DevExpress.XtraPrinting.BarCode.Code128Charset.CharsetAuto;
            this.barSerial.Symbology = code128Generator1;
            // 
            // TopMargin
            // 
            this.TopMargin.Dpi = 254F;
            this.TopMargin.HeightF = 0F;
            this.TopMargin.Name = "TopMargin";
            // 
            // BottomMargin
            // 
            this.BottomMargin.Dpi = 254F;
            this.BottomMargin.HeightF = 0F;
            this.BottomMargin.Name = "BottomMargin";
            // 
            // cfTemAm
            // 
            this.cfTemAm.Expression = "Not IsNullOrEmpty(Trim([KhoangAm]))";
            this.cfTemAm.FieldType = DevExpress.XtraReports.UI.FieldType.Boolean;
            this.cfTemAm.Name = "cfTemAm";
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
            // cfGo
            // 
            this.cfGo.Expression = "Iif([ADorKD] = \'AD\', \'Gỗ tươi\', [ADorKD] = \'KD\', \'Gỗ khô\', [ADorKD])";
            this.cfGo.FieldType = DevExpress.XtraReports.UI.FieldType.String;
            this.cfGo.Name = "cfGo";
            // 
            // cfFsc100
            // 
            this.cfFsc100.Expression = "Iif([FSC] = \'FSC\', \' 100%\', \'\')";
            this.cfFsc100.FieldType = DevExpress.XtraReports.UI.FieldType.String;
            this.cfFsc100.Name = "cfFsc100";
            // 
            // XtraRp_TemNhanDangKhoGo
            // 
            this.Bands.AddRange(new DevExpress.XtraReports.UI.Band[] {
            this.Detail,
            this.TopMargin,
            this.BottomMargin});
            this.CalculatedFields.AddRange(new DevExpress.XtraReports.UI.CalculatedField[] {
            this.cfTemAm,
            this.cfKhongKichThuoc,
            this.cfQCHeThong,
            this.cfGo,
            this.cfFsc100});
            this.Dpi = 254F;
            this.Font = new DevExpress.Drawing.DXFont("Times New Roman", 9F);
            this.Margins = new DevExpress.Drawing.DXMargins(0F, 0F, 0F, 0F);
            this.PageHeight = 500;
            this.PageWidth = 1001;
            this.PaperKind = DevExpress.Drawing.Printing.DXPaperKind.Custom;
            this.ReportUnit = DevExpress.XtraReports.UI.ReportUnit.TenthsOfAMillimeter;
            this.SnapGridSize = 2F;
            this.Version = "24.2";
            ((System.ComponentModel.ISupportInitialize)(this.tblHeader)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this)).EndInit();

        }

        #endregion

        private DevExpress.XtraReports.UI.DetailBand Detail;
        private DevExpress.XtraReports.UI.TopMarginBand TopMargin;
        private DevExpress.XtraReports.UI.BottomMarginBand BottomMargin;
        private DevExpress.XtraReports.UI.XRPanel panelKhung;
        private DevExpress.XtraReports.UI.XRTable tblHeader;
        private DevExpress.XtraReports.UI.XRTableRow rowHeader;
        private DevExpress.XtraReports.UI.XRTableCell cellMauSo;
        private DevExpress.XtraReports.UI.XRTableCell cellLanSoatXet;
        private DevExpress.XtraReports.UI.XRTableCell cellNgayHieuLuc;
        private DevExpress.XtraReports.UI.XRLabel lblCongTy;
        private DevExpress.XtraReports.UI.XRLabel lblHT;
        private DevExpress.XtraReports.UI.XRLabel lblTT;
        private DevExpress.XtraReports.UI.XRLabel lblSoLuong;
        private DevExpress.XtraReports.UI.XRLabel lblSoKhoi;
        private DevExpress.XtraReports.UI.XRLabel lblKhoangAm;
        private DevExpress.XtraReports.UI.XRLabel lblSoPhieuX1;
        private DevExpress.XtraReports.UI.XRLabel lblSoPhieuAm;
        private DevExpress.XtraReports.UI.XRLabel lblFscGo;
        private DevExpress.XtraReports.UI.XRLabel lblChatLuongGo;
        private DevExpress.XtraReports.UI.XRLabel lblChatLuong;
        private DevExpress.XtraReports.UI.XRLabel lblNgayNhap;
        private DevExpress.XtraReports.UI.XRLabel lblTenSPCap;
        private DevExpress.XtraReports.UI.XRLabel lblTenSPX1;
        private DevExpress.XtraReports.UI.XRLabel lblMaKienX1;
        private DevExpress.XtraReports.UI.XRLabel lblTenSPAm;
        private DevExpress.XtraReports.UI.XRLabel lblTenCTCap;
        private DevExpress.XtraReports.UI.XRLabel lblTenCTX1;
        private DevExpress.XtraReports.UI.XRLabel lblTenCTAm;
        private DevExpress.XtraReports.UI.XRLabel lblMaKienAm;
        private DevExpress.XtraReports.UI.XRLabel lblNguonGo;
        private DevExpress.XtraReports.UI.XRLabel lblSerial;
        private DevExpress.XtraReports.UI.XRBarCode barSerial;
        private DevExpress.XtraReports.UI.CalculatedField cfTemAm;
        private DevExpress.XtraReports.UI.CalculatedField cfKhongKichThuoc;
        private DevExpress.XtraReports.UI.CalculatedField cfQCHeThong;
        private DevExpress.XtraReports.UI.CalculatedField cfGo;
        private DevExpress.XtraReports.UI.CalculatedField cfFsc100;
    }
}
