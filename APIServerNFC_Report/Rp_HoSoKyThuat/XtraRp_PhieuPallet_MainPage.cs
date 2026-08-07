using APIServerNFC_Report;
using DevExpress.XtraReports.UI;
using System;
using System.Collections;
using System.ComponentModel;
using System.Drawing;


namespace APIServerNFC.Api_Report
{
    public partial class XtraRp_PhieuPallet_MainPage : DevExpress.XtraReports.UI.XtraReport
    {
        public XtraRp_PhieuPallet_MainPage()
        {
            InitializeComponent();
            this.xrSubreport_TrangBia.ReportSource= new Api_Report.XtraRp_PhieuPallet_TrangBia();
            this.xrSubreport_TheoDoiThayDoi.ReportSource = new Api_Report.XtraRp_PhieuPallet_BangTheoDoi();
            this.xrSubreport_MucLuc.ReportSource= new Api_Report.XtraRp_PhieuPallet_MucLuc();
            this.xrSubreport_DetailNoiDung.ReportSource=new Api_Report.XtraRp_PhieuPallet_DetailNoiDung();
       
        
        }
        PrintOptions printOptions { get; set; }
        public void setPrintOptions(PrintOptions printOptions)
        {
            this.printOptions = printOptions;
            SubBand_TrangBia.Visible=printOptions.TrangBia;
            SubBand_NoiDungThayDoi.Visible = printOptions.CapNhatThayDoi ;
            SubBand_MucLuc.Visible = printOptions.MucLuc;
            SubBand_NoiDung.Visible = printOptions.DienGiaiQuyTrinh;
            SubBand_BanVe.Visible = printOptions.BanVeChiTiet;

        }

    }
}
