using DevExpress.XtraReports.UI;
using System;
using System.Collections;
using System.ComponentModel;
using System.Drawing;

namespace SPWPF.App_KhoNVL.App_NhapXuatKho
{
    public partial class XtraRp_DeNghiXuatKho : DevExpress.XtraReports.UI.XtraReport
    {
        public XtraRp_DeNghiXuatKho()
        {
            InitializeComponent();
            this.RequestParameters = false;
            this.xrSubreport1.ReportSource = new SPWPF.App_KhoNVL.App_NhapXuatKho.XtraRp_DeNghiXuatKho_Total();
        }
        public void setMaDeNghi(string MaDN)
        {
            lbMaDeNghi.Text = string.Format("Đề nghị số: {0}", MaDN);
        }
        public bool checkHideHeader = true;


        int rowcount = 0;
        public void setNoidung(string noidung)
        {

            //DateTime dti = DateTime.Now;
            //string text = "";
            //text = string.Format("Đồng Nai, ngày {0} tháng {1} năm {2}", dti.Day, dti.Month, dti.Year);
            //this.Parameters["NgayThangNam"].Value = text;
        }
        public void setTotal(double SoLuong, double ThanhTien)
        {
            //xrTotalSL.Value = SoLuong;
            //xrToTalTT.Value = ThanhTien;
        }

        public void setNguoiDuyet(string phongban, string LoaiKeHoach, string nguoilap, string nguoikiem, string nguoiduyet, string DaDuyet, string NoiDungDeNghi, DateTime? Ngay)
        {
            if (string.IsNullOrEmpty(NoiDungDeNghi))
            {
                if (LoaiKeHoach.Contains("Mua"))
                    this.Parameters["NoiDungDeNghi"].Value = string.Format("{0} đề nghị BGĐ duyệt cho mua vật tư phục vụ cho sản xuất như sau:", phongban);
                //if (LoaiKeHoach.Contains("Xuat"))
                //    this.Parameters["NoiDungDeNghi"].Value = string.Format("{0} đề nghị P. Cung Tiêu xuất kho vật tư phục vụ cho sản xuất như sau:", phongban);

            }
            else
                this.Parameters["NoiDungDeNghi"].Value = NoiDungDeNghi;
            this.Parameters["NguoiKiemTra2"].Value = "BỘ PHẬN CHUYÊN TRÁCH";
            xrPhongBanDeNghi.Text = string.Format("Bộ phận/ khu vực sản xuất: {0}", phongban);
            xrNguoiLap.Text = nguoilap;
            xrNguoiDuyet.Text = nguoiduyet;
            DateTime dti = DateTime.Now;
            if (Ngay != null)
                dti = Ngay.Value;
            string text = "";
            text = string.Format("Đồng Nai, ngày {0} tháng {1} năm {2}", dti.Day, dti.Month, dti.Year);
            this.Parameters["NgayThangNam"].Value = text;

            if (!string.IsNullOrEmpty(nguoiduyet))
            {
                xrPictureBox1.Visible = true;
            }
            else
                xrPictureBox1.Visible = false;

        }
        private void Detail_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {


            // this.Detail.HeightF = Heightdetail;
        }




      

        private void PageHeader_BeforePrint_1(object sender, CancelEventArgs e)
        {
            if ((rowcount >= this.RowCount && this.RowCount > 1))
            {
                e.Cancel = checkHideHeader;

            }
        }

       
        bool showheadergroup = false;
        private void GroupHeader1_BeforePrint(object sender, CancelEventArgs e)
        {
            showheadergroup = false;
        }

        private void SubBand3_BeforePrint(object sender, CancelEventArgs e)
        {
            SubBand subBand = (SubBand)sender;
            if (!showheadergroup)
            {
                showheadergroup = true;
                return;
            }
            else
            {
                subBand.Visible = false;
            }
        }

        private void xrTableCell1_BeforePrint(object sender, CancelEventArgs e)
        {
            
        }

       

        private void Detail_AfterPrint_1(object sender, EventArgs e)
        {
            rowcount++;
        }

     
        private void xrTableCell1_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            XRTableCell richText = sender as XRTableCell;
            if (richText.Text.Contains("ngoài kế hoạch"))
            {
                xrSoKH.Text = string.Format("Số KH: Đề nghị ngoài kế hoạch");
            }
            else
                xrSoKH.Text = richText.Text;
        }

        private void ReportHeader_BeforePrint(object sender, CancelEventArgs e)
        {
            rowcount = 0;
        }
    }
}
