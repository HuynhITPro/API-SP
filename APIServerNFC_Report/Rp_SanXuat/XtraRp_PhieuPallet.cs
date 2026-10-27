using DevExpress.XtraReports.UI;
using System;
using System.Collections;
using System.ComponentModel;
using System.Drawing;

namespace APIServerNFC_Report.Rp_SanXuat
{
    public partial class XtraRp_PhieuPallet : DevExpress.XtraReports.UI.XtraReport
    {
        public XtraRp_PhieuPallet()
        {
            InitializeComponent();
            this.xrsub_PhieuPalletImg.ReportSource= new XtraRp_PhieuPalletImg();
            this.xrsub_Buoc.ReportSource=  new XtraRp_PhieuPallet_Item();
        }
    }
}
