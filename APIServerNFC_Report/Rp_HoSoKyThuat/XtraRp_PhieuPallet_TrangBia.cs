using DevExpress.XtraReports.UI;
using System;
using System.Collections;
using System.ComponentModel;
using System.Drawing;

namespace APIServerNFC.Api_Report
{
    public partial class XtraRp_PhieuPallet_TrangBia : DevExpress.XtraReports.UI.XtraReport
    {
        public XtraRp_PhieuPallet_TrangBia()
        {
            InitializeComponent();
        }
        public void showMoc(bool bl)
        {
            xrPictureBox_Moc.Visible=bl;
        }
    }
}
