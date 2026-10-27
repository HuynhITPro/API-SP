using DevExpress.XtraPrinting.Drawing;
using DevExpress.XtraReports.UI;
using System;
using System.Collections;
using System.ComponentModel;
using System.Drawing;

namespace SPWPF.App_KhoNVL.App_NhapXuatKho
{
    public partial class Xtra_InPhieuA5 : DevExpress.XtraReports.UI.XtraReport
    {
        public Xtra_InPhieuA5()
        {
            InitializeComponent();
        }
        public void setTieuDe(string TieuDe)
        {
            xrtitle.Text = TieuDe;
        }
     
        public ImageSource image;

        private void xrtitle_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            
         
        }

      
    }
}
