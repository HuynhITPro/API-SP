using APIServerNFC_Report.Rp_SanXuat;
using DevExpress.XtraReports.UI;
using System;
using System.Collections;
using System.ComponentModel;
using System.Drawing;

namespace APIServerNFC_Report.Rp_KhoNVL
{
    public partial class XtraRp_TongHopSuaChua : DevExpress.XtraReports.UI.XtraReport
    {
        public XtraRp_TongHopSuaChua()
        {
            InitializeComponent();
            this.xrSubreport2.ReportSource = new XtraRp_ViewChiTietMayHu();
            this.xrSubreport1.ReportSource = new XtraRP_ViewTongHopUser();
            this.xrSubreport2.ParameterBindings.Add(new DevExpress.XtraReports.UI.ParameterBinding("MM", null, "MaMay"));
        }
        public void setGhiChu(string GhiChu)
        {
            lbGhiChu.Text = GhiChu;
        }
    }
}
