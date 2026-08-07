

using DevExpress.XtraReports.UI;
using DevExpress.XtraRichEdit;
using System;
using System.Collections.Generic;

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
            this.subtrangbia.ReportSource = new Api_Report.XtraRp_DinhMucTrangBia();

        }
        //bool ShowHeader = false;


        int count = 0;

        int counttrangbia = 0;
        public void ShowPhuPhuc(bool bl)
        {
            SubBand4.Visible = bl;
        }
        private void SubBand6_BeforePrint(object sender, System.ComponentModel.CancelEventArgs e)
        {
            if(count>0)
            {
                SubBand6.Visible = false;
            }
            counttrangbia++;
        }

        //private int customPageNumber = 0;

        private void PageHeader_BeforePrint(object sender, System.ComponentModel.CancelEventArgs e)
        {
            //customPageNumber++;
            //xrTrangNumber.Text=string.Format("{0}|{1}", customPageNumber)
            //xrLabelPageNum.Text = customPageNumber.ToString();
        }

        private void SubBand7_AfterPrint(object sender, System.EventArgs e)
        {
            count++;
        }
        private int rowCounter = 0;

       
      
        private void Detail_AfterPrint(object sender, System.EventArgs e)
        {
            rowCounter++;
           
        }

        private void SubBand7_BeforePrint(object sender, System.ComponentModel.CancelEventArgs e)
        {
            if (rowCounter >= this.RowCount)
                e.Cancel = true;
        }

        private void PageFooter_BeforePrint(object sender, System.ComponentModel.CancelEventArgs e)
        {
            //if (counttrangbia <1)
            //    PageFooter.Visible = false;
            //else
            //    PageFooter.Visible = true;
           
        }

     

        private void SubBand4_BeforePrint(object sender, System.ComponentModel.CancelEventArgs e)
        {
           // counttrangbia++;
        }

        private void subPhuLuc_AfterPrint(object sender, EventArgs e)
        {
            
        }

        private void subtrangbia_AfterPrint(object sender, EventArgs e)
        {
            
            //PageFooter.Visible = false;
        }
        
        private void xrTrangNumber_PrintOnPage(object sender, DevExpress.XtraReports.UI.PrintOnPageEventArgs e)
        {

            // e.PageIndex là chỉ số trang hiện tại (bắt đầu từ 0)
            // e.PageCount là tổng số trang của toàn bộ báo cáo

            // Vì trang đầu tiên (ReportHeader) có e.PageIndex = 0 không hiển thị,
            // Chúng ta sẽ bắt đầu tính từ trang hiển thị đầu tiên (chỉ số 1)
            int indexpage  = e.PageIndex;
            if (e.PageIndex == 0)
            {
                // Nếu vẫn là trang đầu thì ẩn luôn label này đi cho chắc chắn
                ((XRLabel)sender).Text = string.Empty;
            }
            else
            {
                // Trang hiển thị đầu tiên (PageIndex = 1) sẽ được tính là 1
                int currentPage = e.PageIndex;

                // Tổng số trang hiển thị thực tế sẽ trừ đi trang đầu tiên
                int totalPages = e.PageCount - 1;

                // Gán lại chuỗi hiển thị theo ý bạn
                ((XRLabel)sender).Text = string.Format("Trang {0}|{1}", currentPage, totalPages);
            }
        }

        private void lbTailieukythuat_PrintOnPage(object sender, PrintOnPageEventArgs e)
        {
            int indexpage = e.PageIndex;
            lbTailieukythuat.Visible = !(indexpage == 0);
          
          
        }
        

        private void lbdiengiaiphienban_PrintOnPage(object sender, PrintOnPageEventArgs e)
        {
            int indexpage = e.PageIndex;
            lbdiengiaiphienban.Visible = !(indexpage == 0);
        }

        private void xrImgMoc_PrintOnPage(object sender, PrintOnPageEventArgs e)
        {
            int indexpage = e.PageIndex;
            xrImgMoc.Visible = !(indexpage == 0);
        }
    }
}
