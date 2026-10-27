using DevExpress.XtraPrinting.BarCode;
using DevExpress.XtraPrinting.Drawing;
using DevExpress.XtraReports.UI;
using System;
using System.Collections;
using System.ComponentModel;
using System.Drawing;

namespace SPWPF.App_KhoNVL.App_NhapXuatKho
{
    public partial class Xtra_PhieuDauMau : DevExpress.XtraReports.UI.XtraReport
    {
        public Xtra_PhieuDauMau()
        {
           
            InitializeComponent();
        }
       
     
        public ImageSource image;
        string EncodeToUtf8(string text)
        {
            byte[] bytes = System.Text.Encoding.UTF8.GetBytes(text);
            return System.Text.Encoding.UTF8.GetString(bytes);
        }
        private void xrtitle_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            
         
        }
        public XRBarCode CreateQRCodeBarCode(string BarCodeText)
        {
            // Create a barcode control.
            XRBarCode barCode = new XRBarCode();

            // Set the barcode's type to QRCode.
            barCode.Symbology = new QRCodeGenerator();

            // Adjust the barcode's main properties.
            barCode.Text = BarCodeText;
            barCode.Width =350;
            barCode.Height = 150;

            // If the AutoModule property is set to false, uncomment the next line.
            barCode.AutoModule = true;
            // barcode.Module = 3;

            // Adjust the properties specific to the barcode type.
            ((QRCodeGenerator)barCode.Symbology).CompactionMode = QRCodeCompactionMode.Byte;
            ((QRCodeGenerator)barCode.Symbology).ErrorCorrectionLevel = QRCodeErrorCorrectionLevel.H;
            ((QRCodeGenerator)barCode.Symbology).Version = QRCodeVersion.AutoVersion;

            return barCode;
        }
      
        private void xrBarCode1_BeforePrint(object sender, CancelEventArgs e)
        {
            string barcodeText = xrBarCode1.Text; // Ví dụ chuỗi chứa Unicode
            xrBarCode1 = CreateQRCodeBarCode(barcodeText);
            //xrBarCode1.Text = barcodeText;
        }
    }
}
