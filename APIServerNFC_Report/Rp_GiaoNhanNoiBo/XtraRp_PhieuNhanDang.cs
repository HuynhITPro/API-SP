using DevExpress.CodeParser;
using DevExpress.XtraReports.UI;
using System;
using System.Collections;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;

namespace APIServerNFC.Api_Report
{
    public partial class XtraRp_PhieuNhanDang : DevExpress.XtraReports.UI.XtraReport
    {
        public XtraRp_PhieuNhanDang()
        {
            InitializeComponent();
           
        }
        string Barcode = "0";
        string MaCT = "";
        DataTable dtcongdoan=new DataTable();
        private void subbeforeprint(object sender, CancelEventArgs e)
        {
            XRSubreport sub = (XRSubreport)sender;
            // Lấy data source của subreport
            var dt = ((XtraReport)sub.ReportSource).DataSource as DataTable;
            if (dt != null)
            {
                if (dt.Select(string.Format("MaCT='{0}'", MaCT)).FirstOrDefault() != null)
                {
                    sub.Visible = true;
                }
                else
                {
                    sub.Visible = false;
                }
            }
            else
            {
                sub.Visible = false;
            }
        }
        private void xrSubreport1_BeforePrint(object sender, CancelEventArgs e)
        {
            subbeforeprint(sender, e);

        }
        public void setdtcongdoan(DataTable _dtcongdoan)
        {
            dtcongdoan = _dtcongdoan;
        }
        public void setHeightImg(float height)
        {
            this.xrPictureBox1.SizeF = new System.Drawing.SizeF(1411.777F, height);
        }
        public void setHeightImg()
        {
            if (int.TryParse(Barcode, out int serial) && dtcongdoan.Rows.Count > 0)
            {
                var row = dtcongdoan.Select(string.Format("Barcode={0}", serial));
                if (row != null && row.Count() > 0)
                {
                    if (row.Count() > 4)
                    {
                        this.xrPictureBox1.SizeF = new System.Drawing.SizeF(1411.777F, 550F);
                        this.SubBand2.HeightF = 920F;
                      
                    }    
                    else
                    {

                        this.SubBand2.HeightF = 1080F;
                        this.xrPictureBox1.SizeF = new System.Drawing.SizeF(1411.777F, 730F);

                    }
                       
                }
            }


        }

        private void xrSubreport2_BeforePrint(object sender, CancelEventArgs e)
        {
            subbeforeprint(sender, e);
        }
        private void xrTableCell20_BeforePrint(object sender, CancelEventArgs e)
        {
            XRTableCell xRTableCell = (XRTableCell)sender;
           MaCT= xRTableCell.Text;
        }

        private void xrLabel2_BeforePrint(object sender, CancelEventArgs e)
        {
            //XRLabel xRLabel = (XRLabel)sender;
            //Barcode = xRLabel.Text;
            //setHeightImg();
        }

        private void SubBand2_BeforePrint(object sender, CancelEventArgs e)
        {
            Barcode = this.GetCurrentColumnValue("Serial")?.ToString(); // lấy trực tiếp từ field, không qua control
            setHeightImg();
        }
    }
}
