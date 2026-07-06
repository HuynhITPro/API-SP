

namespace APIServerNFC.Api_Report
{
    public partial class XtraRp_DinhMucSanPham : DevExpress.XtraReports.UI.XtraReport
    {
        public XtraRp_DinhMucSanPham()
        {
            InitializeComponent();
            this.subPhuLuc.ReportSource = new Api_Report.XtraRp_DinhMuc_PhuLuc();
            this.subSummary.ReportSource = new Api_Report.XtraRp_DinhMucSummary();
            this.subFooter.ReportSource = new Api_Report.XtraRp_DinhMucDuyetFooter();
            this.subSanPham.ReportSource = new Api_Report.XtraRp_DinhMuc_SanPhamHeader();

        }
        //bool ShowHeader = false;


        int count = 0;

        private void Detail_BeforePrint(object sender, System.ComponentModel.CancelEventArgs e)
        {
           
        }

        private void SubBand6_BeforePrint(object sender, System.ComponentModel.CancelEventArgs e)
        {
            if(count>0)
            {
                SubBand6.Visible = false;
            }
        }

        private void Detail_AfterPrint(object sender, System.EventArgs e)
        {
           
        }

        private void SubBand7_AfterPrint(object sender, System.EventArgs e)
        {
            count++;
        }
    }
}
