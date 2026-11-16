using APIServerNFC.API_Admin;
using APIServerNFC_Report;
using APIServerNFC_Report.Api_Report;
using APIServerNFC_Report.Rp_KhoNVL;
using APIServerNFC_Report.Rp_SanXuat;
using DevExpress.XtraReports.UI;
using Newtonsoft.Json;
using SPWPF.App_KhoNVL.App_NhapXuatKho;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;


namespace APIServerNFC.Api_Report
{
    public class XuLyReport
    {
        ClassProcess prs = new ClassProcess();
        public bool GetReport(GetDataFromSql getDataFromSql, DataTable dtsource, MemoryStream stream)
        {
            
            XtraReport report = new XtraReport();
            object reportobj = CreateReportWithName.CreateReportInstance(getDataFromSql.reportname);
            if (reportobj is XtraReport)
            {
                report = (XtraReport)reportobj;
            }
            //if (report == null)
            //    return false;
            //XtraReport report = new XtraReport();
            switch (getDataFromSql.reportname)
            {
                case "XtraRp_InPhieu":
                    report = new XtraRp_InPhieu();
                    XtraRp_InPhieu(report, getDataFromSql, dtsource, stream);
                    break;
                case "Xtra_PhieuDauMau":
                    report = new Xtra_PhieuDauMau();
                    Xtra_PhieuDauMau(report, getDataFromSql, dtsource, stream);
                    break;
                case "XtraRp_InPhieu2x5_ThietBiVP":
                    report = new XtraRp_InPhieu2x5_ThietBiVP();
                    XtraRp_InPhieu2x5_ThietBiVP(report, getDataFromSql, dtsource, stream);
                    break;

                case "XtraRp_BaoCaoTonKho":
                    report = new XtraRp_BaoCaoTonKho();
                    XtraRp_BaoCaoTonKho(report, getDataFromSql, dtsource, stream);
                    break;
                case "XtraRp_PhieuNhapKho":
                    report = new XtraRp_PhieuNhapKho();
                    XtraRp_PhieuNhapKho(report, getDataFromSql, dtsource, stream);
                    break;
             
                case "Xtra_TheKhoHoaChatTheoMaHang":
                    report = new Xtra_TheKhoHoaChatTheoMaHang();
                    Xtra_TheKhoHoaChatTheoMaHang(report, getDataFromSql, dtsource, stream);
                    break;
                case "Xtra_TheKhoTheoMaHang":
                    report = new Xtra_TheKhoTheoMaHang();
                    Xtra_TheKhoTheoMaHang(report, getDataFromSql, dtsource, stream);
                    break;
                case "XtraRp_BangKeTongHop":
                    report = new XtraRp_BangKeTongHop();
                    XtraRp_BangKeTongHop(report, getDataFromSql, dtsource, stream);
                    break;
                case "XtraRp_BangKeTongHop_NCC":
                    report = new XtraRp_BangKeTongHop_NCC();
                    XtraRp_BangKeTongHop_NCC(report, getDataFromSql, dtsource, stream);
                    break;
                case "XtraRp_PhieuXuatKho_KhongGia":
                    report = new XtraRp_PhieuXuatKho_KhongGia();
                    XtraRp_PhieuXuatKho_KhongGia(report, getDataFromSql, dtsource, stream);
                    break;
                case "XtraRp_PhieuXuatKho_KhongGiaIway":
                    report = new XtraRp_PhieuXuatKho_KhongGiaIway();
                    XtraRp_PhieuXuatKho_KhongGiaIway(report, getDataFromSql, dtsource, stream);
                    break;
                case "XRp_UNC":
                    XRp_UNC(report, getDataFromSql, dtsource, stream);
                    break;
                case "XtraRp_BienBanGiaoNhanMaster":
                    report = new XtraRp_BienBanGiaoNhanMaster();
                    XtraRp_BienBanGiaoNhanMaster(report, getDataFromSql, dtsource, stream);
                    break;
                case "XtraRp_BienBanGiaoNhanMaster_NotPrice":
                    report = new XtraRp_BienBanGiaoNhanMaster_NotPrice();
                    XtraRp_BienBanGiaoNhanMaster_NotPrice(report, getDataFromSql, dtsource, stream);
                    break;
                case "XtraRp_PhieuGiaoNhanNoiBo":
                    //report = new Xtra_InTemMayMoc();
                    XtraRp_PhieuGiaoNhanNoiBo(report, getDataFromSql, dtsource, stream);
                    break;
                case "XtraRp_CongDoanChiTiet":
                    //report = new Xtra_InTemMayMoc();
                    XtraRp_CongDoanChiTiet(report, getDataFromSql, dtsource, stream);
                    break;
                case "XtraRp_GiaoNhanNoiBo_BangKe":
                    //report = new Xtra_InTemMayMoc();
                    XtraRp_GiaoNhanNoiBo_BangKe(report, getDataFromSql, dtsource, stream);
                    break;

                case "Xtra_TheKhoHoaChatFIFO":
                    Xtra_TheKhoHoaChatTheoFIFO(report, getDataFromSql, dtsource, stream);
                    break;
                case "XtraRp_UNCNgoaiTe":
                    report = new XtraRp_UNCNgoaiTe();
                    XtraRp_UNCNgoaiTe(report, getDataFromSql, dtsource, stream);
                    break;
                case "XtraRp_PhieuNhanDang":
                    report = new XtraRp_PhieuNhanDang();
                    XtraRp_PhieuNhanDang(report, getDataFromSql, dtsource, stream);
                    break;
                case "XtraRp_PhieuGiaoHang":
                    report = new XtraRp_PhieuGiaoHang();
                    XtraRp_PhieuGiaoHang(report, getDataFromSql, dtsource, stream);
                    break;
                case "XtraRp_DinhMucSanPham":
                    report = new XtraRp_DinhMucSanPham();
                    XtraRp_DinhMucSanPham(report, getDataFromSql, dtsource, stream);
                    break;

                default:

                    var objxtrareport = CreateReportWithName.CreateReportInstance(getDataFromSql.reportname);
                    if (objxtrareport is XtraReport)
                    {
                        report = (XtraReport)objxtrareport;
                        report.DataSource = dtsource;
                        report.ExportToPdf(stream);
                    }

                    else
                    {
                        XtraRp_Err reporterr = new XtraRp_Err();
                        reporterr.setErr("Lỗi không tìm thấy báo cáo");
                        report = reporterr;
                        report.ExportToPdf(stream);

                    }


                    break;
            }
            return true;
        }
        public bool GetReport(GetDataFromSql getDataFromSql, DataSet dtsource, MemoryStream stream)
        {


            XtraReport report = new XtraReport();
            //if (report == null)
            //    return false;
            //XtraReport report = new XtraReport();
            switch (getDataFromSql.reportname)
            {
                case "XtraRp_DeNghiXuatKho":
                    XtraRp_DeNghiXuatKho(report, getDataFromSql, dtsource, stream);
                    break;
                case "XtraRp_BaoTriReportMayHu":
                    XtraRp_BaoTriReportMayHu(report, getDataFromSql, dtsource, stream);
                    break;
                case "XtraRp_PhieuGiaoNhanNoiBo_TonKho":
                    report = new XtraRp_PhieuGiaoNhanNoiBo_TonKho();
                    XtraRp_PhieuGiaoNhanNoiBo_TonKho(report, getDataFromSql, dtsource, stream);
                    break;
                case "XtraRp_PhieuPallet_MainPage":
                    report = new XtraRp_PhieuPallet_MainPage();
                    XtraRp_PhieuPallet_MainPage(report, getDataFromSql, dtsource, stream);
                    break;
                case "XtraRp_PhieuPallet":
                    report = new XtraRp_PhieuPallet();
                    XtraRp_PhieuPallet(report, getDataFromSql, dtsource, stream);
                    break;
                case "XtraRp_TongHopSuaChua":
                    report = new XtraRp_TongHopSuaChua();
                    XtraRp_TongHopSuaChua(report, getDataFromSql, dtsource, stream);
                    break;
                default:
                    var objxtrareport = CreateReportWithName.CreateReportInstance(getDataFromSql.reportname);
                    if (objxtrareport is XtraReport)
                    {
                        report = (XtraReport)objxtrareport;
                        report.DataSource = dtsource;
                        report.ExportToPdf(stream);
                    }

                    else
                    {
                        XtraRp_Err reporterr = new XtraRp_Err();
                        reporterr.setErr("Lỗi không tìm thấy báo cáo");
                        report = reporterr;
                        report.ExportToPdf(stream);

                    }
                    break;
            }
            return true;
        }

        public void XtraRp_InPhieu(XtraReport report, GetDataFromSql classReport, DataTable dtsource, MemoryStream stream)
        {
            XtraRp_InPhieu xtra_InPhieu = (XtraRp_InPhieu)report;
            if (dtsource != null)
            {
                dtsource.Columns.Add("NoiDungDetail", typeof(string));
                string text = "";
                foreach (DataRow it in dtsource.Rows)
                {
                    text = "";
                    if (it["DauTuan"] != DBNull.Value)
                    {
                        if (!string.IsNullOrEmpty(it["DauTuan"].ToString()))
                        {
                            text = string.Format("Dấu tuần: {0}", it["DauTuan"].ToString());
                        }
                    }
                    if (it["NgaySanXuat"] != DBNull.Value)
                    {
                        if (text != "")
                            text += string.Format(", Ngày SX: {0}", it.Field<DateTime>("NgaySanXuat").ToString("dd/MM/yy"));
                        else
                            text = string.Format("Ngày SX: {0}", it.Field<DateTime>("NgaySanXuat").ToString("dd/MM/yy"));
                    }
                    if (it["NgayHetHan"] != DBNull.Value)
                    {

                        if (text != "")
                            text += string.Format(", Ngày HH: {0}", it.Field<DateTime>("NgayHetHan").ToString("dd/MM/yy"));
                        else
                            text = string.Format("Ngày HH: {0}", it.Field<DateTime>("NgayHetHan").ToString("dd/MM/yy"));
                    }
                    it["NoiDungDetail"] = text;
                }
                xtra_InPhieu.DataSource = dtsource;

                // 1. Set PaperKind = Custom TRƯỚC
                //xtra_InPhieu.PaperKind = DevExpress.Drawing.Printing.DXPaperKind.Custom;
                //xtra_InPhieu.ReportUnit = DevExpress.XtraReports.UI.ReportUnit.TenthsOfAMillimeter;

                //// 2. Set Width/Height SAU
                //xtra_InPhieu.PageWidth = 1000;
                //xtra_InPhieu.PageHeight = 500;
               

                //// 3. Debug log để xác nhận giá trị thật trước khi export
                //Console.WriteLine($"Before CreateDocument: {xtra_InPhieu.PageWidth} x {xtra_InPhieu.PageHeight}, Kind={xtra_InPhieu.PaperKind}");

                //xtra_InPhieu.CreateDocument();

                //Console.WriteLine($"After CreateDocument: {xtra_InPhieu.PageWidth} x {xtra_InPhieu.PageHeight}");

                xtra_InPhieu.ExportToPdf(stream);
                dtsource.Dispose();
            }
        }
        public void Xtra_PhieuDauMau(XtraReport report, GetDataFromSql classReport, DataTable dtsource, MemoryStream stream)
        {
            if (dtsource.Rows.Count > 0)
            {
                if (dtsource.Rows[0]["MaNhom"] != DBNull.Value)
                {
                    if (dtsource.Rows[0]["MaNhom"].ToString() == "NVLP_KEO")
                    {
                        Xtra_PhieuDauMau xtra_PhieuDauMau = new Xtra_PhieuDauMau();
                        xtra_PhieuDauMau.DataSource = dtsource;
                        // xtra_InPhieuA5.setTieuDe("PHIẾU NHẬN DẠNG HÀNG HÓA");
                        //PrintHelper.PrintDirect(xtra_InPhieu, Model.ModelAdmin.printerName);
                        //prs.showreport(xtra_InPhieu);
                        xtra_PhieuDauMau.ExportToPdf(stream);
                        dtsource.Dispose();
                        return;
                    }
                }
            }
            Xtra_InPhieuA5 xtra_InPhieuA5 = new Xtra_InPhieuA5();
            xtra_InPhieuA5.DataSource = dtsource;
            xtra_InPhieuA5.setTieuDe("PHIẾU NHẬN DẠNG HÀNG HÓA");
            xtra_InPhieuA5.ExportToPdf(stream);
            dtsource.Dispose();
        }
        public void XtraRp_InPhieu2x5_ThietBiVP(XtraReport report, GetDataFromSql classReport, DataTable dtsource, MemoryStream stream)
        {
            if (dtsource.Rows[0]["PhanLoai"] != DBNull.Value)
            {
                if (dtsource.Rows[0]["PhanLoai"].ToString() == "KHO THIẾT BỊ VĂN PHÒNG")
                {
                    XtraRp_InPhieu2x5_ThietBiVP rp_InPhieu2X5 = new XtraRp_InPhieu2x5_ThietBiVP();
                    rp_InPhieu2X5.DataSource = dtsource;
                    //PrintHelper.PrintDirect(xtra_InPhieu, Model.ModelAdmin.printerName);
                    //prs.showreport(xtra_InPhieu);
                    rp_InPhieu2X5.ExportToPdf(stream);
                    dtsource.Dispose();
                    return;
                }
                else
                {
                    XtraRp_InPhieu2x5 rp_InPhieu2X5 = new XtraRp_InPhieu2x5();
                    rp_InPhieu2X5.DataSource = dtsource;
                    //PrintHelper.PrintDirect(xtra_InPhieu, Model.ModelAdmin.printerName);
                    //prs.showreport(xtra_InPhieu);
                    rp_InPhieu2X5.ExportToPdf(stream);
                    dtsource.Dispose();
                    return;

                }
            }
        }
        public void XtraRp_BaoCaoTonKho(XtraReport report, GetDataFromSql classReport, DataTable dtsource, MemoryStream stream)
        {
            XtraRp_BaoCaoTonKho xtraRp_Bao = (XtraRp_BaoCaoTonKho)report;
            if (!string.IsNullOrEmpty(classReport.dtparameter))
            {
                DataTable dttmp = JsonConvert.DeserializeObject<DataTable>(classReport.dtparameter);
                if (dttmp.Rows.Count > 0)
                {
                    xtraRp_Bao.setGhiChu(dttmp.Rows[0]["GhiChu"].ToString());
                }
            }
            xtraRp_Bao.DataSource = dtsource;
            xtraRp_Bao.ExportToPdf(stream);
        }
        public void XtraRp_PhieuNhapKho(XtraReport report, GetDataFromSql classReport, DataTable dtsource, MemoryStream stream)
        {
            XtraRp_PhieuNhapKho xtraRp_PhieuNhapKho = (XtraRp_PhieuNhapKho)report;

            var querytotal = dtsource.Compute("sum(ThanhTien)", string.Empty);
            string bangchu = "";
            if (querytotal != null)
            {
                double d = double.Parse(querytotal.ToString());
                bangchu = string.Format("{0} đồng", prs.docsothapphan(d));
            }
            dtsource.Columns.Add("BangChu", typeof(string));
            dtsource.Rows[dtsource.Rows.Count - 1]["BangChu"] = bangchu;
            xtraRp_PhieuNhapKho.DataSource = dtsource;
            xtraRp_PhieuNhapKho.ExportToPdf(stream);
        }
        public void XtraRp_PhieuGiaoHang(XtraReport report, GetDataFromSql classReport, DataTable dtsource, MemoryStream stream)
        {
            XtraRp_PhieuGiaoHang xtraRp_PhieuNhapKho = (XtraRp_PhieuGiaoHang)report;

            var querytotal = dtsource.Compute("sum(ThanhTien)", string.Empty);
            string bangchu = "";
            if (querytotal != null)
            {
                double d = double.Parse(querytotal.ToString());
                bangchu = string.Format("{0} đồng", prs.docsothapphan(d));
            }
            dtsource.Columns.Add("BangChu", typeof(string));
            dtsource.Rows[dtsource.Rows.Count - 1]["BangChu"] = bangchu;
            xtraRp_PhieuNhapKho.DataSource = dtsource;
            xtraRp_PhieuNhapKho.ExportToPdf(stream);
        }
        public void XtraRp_PhieuXuatKho_KhongGia(XtraReport report, GetDataFromSql classReport, DataTable dtsource, MemoryStream stream)
        {
            XtraRp_PhieuXuatKho_KhongGia xtraRp_PhieuNhapKho = (XtraRp_PhieuXuatKho_KhongGia)report;


            if (dtsource.Rows.Count > 0)
            {
                //CheckTrung mã hàng để in subtong
                var query = dtsource.AsEnumerable().GroupBy(p => new { MaHang = p.Field<string>("MaHang"), TenHang = p.Field<string>("TenHang") })
                   .Select(g => new
                   {
                       MaHang = g.Key.MaHang,
                       TenHang = g.Key.TenHang,
                       SLNhap = g.Sum(p => p.Field<decimal>("SLNhap")),
                       Count = g.Count()

                   }).OrderBy(p => p.MaHang).ToList();
                var checkduplicate = query.Where(p => p.Count > 1).FirstOrDefault();
                XRSubreport xrqtitem = xtraRp_PhieuNhapKho.FindControl("xrSubreport1", true) as XRSubreport;
                if (checkduplicate != null)
                {

                    Xtra_PhieuXuatKho_Total xtraRp_DonDatHangItem = (Xtra_PhieuXuatKho_Total)xrqtitem.ReportSource;
                    xtraRp_DonDatHangItem.DataSource = query;
                }
                else
                    xrqtitem.Visible = false;
                //xtraRp_DonDatHangItem.setGhiChu(dtmaster.Rows[0]["GhiChu"].ToString(), "");



            }

            xtraRp_PhieuNhapKho.DataSource = dtsource;
            xtraRp_PhieuNhapKho.ExportToPdf(stream);
        }
        public void XtraRp_PhieuXuatKho_KhongGiaIway(XtraReport report, GetDataFromSql classReport, DataTable dtsource, MemoryStream stream)
        {
            XtraRp_PhieuXuatKho_KhongGiaIway xtraRp_PhieuNhapKho = (XtraRp_PhieuXuatKho_KhongGiaIway)report;


            if (dtsource.Rows.Count > 0)
            {
                //CheckTrung mã hàng để in subtong
                var query = dtsource.AsEnumerable().GroupBy(p => new { MaHang = p.Field<string>("MaHang"), TenHang = p.Field<string>("TenHang") })
                   .Select(g => new
                   {
                       MaHang = g.Key.MaHang,
                       TenHang = g.Key.TenHang,
                       SLNhap = g.Sum(p => p.Field<decimal>("SLNhap")),
                       Count = g.Count()

                   }).OrderBy(p => p.MaHang).ToList();
                var checkduplicate = query.Where(p => p.Count > 1).FirstOrDefault();
                XRSubreport xrqtitem = xtraRp_PhieuNhapKho.FindControl("xrSubreport1", true) as XRSubreport;
                if (checkduplicate != null)
                {

                    Xtra_PhieuXuatKho_Total xtraRp_DonDatHangItem = (Xtra_PhieuXuatKho_Total)xrqtitem.ReportSource;
                    xtraRp_DonDatHangItem.DataSource = query;
                }
                else
                    xrqtitem.Visible = false;
                //xtraRp_DonDatHangItem.setGhiChu(dtmaster.Rows[0]["GhiChu"].ToString(), "");



            }

            xtraRp_PhieuNhapKho.DataSource = dtsource;
            xtraRp_PhieuNhapKho.ExportToPdf(stream);
        }

        public void Xtra_TheKhoHoaChatTheoMaHang(XtraReport report, GetDataFromSql classReport, DataTable dtsource, MemoryStream stream)
        {
            string ghichu = "";
            Xtra_TheKhoHoaChatTheoMaHang xtra_TheKhoHoaChatTheoMaHang = (Xtra_TheKhoHoaChatTheoMaHang)report;
            if (!string.IsNullOrEmpty(classReport.dtparameter))
            {
                DataTable dttmp = JsonConvert.DeserializeObject<DataTable>(classReport.dtparameter);

                if (dttmp.Rows.Count > 0)
                {
                    ghichu += string.Format("{0}", dttmp.Rows[0]["TenHang"].ToString());
                    ghichu += Environment.NewLine + string.Format("{0}", dttmp.Rows[0]["TenKho"].ToString());
                    ghichu += Environment.NewLine + string.Format("{0}", dttmp.Rows[0]["Ngay"].ToString());
                    xtra_TheKhoHoaChatTheoMaHang.setGhiChu(ghichu);
                }


            }
            xtra_TheKhoHoaChatTheoMaHang.DataSource = dtsource;
            xtra_TheKhoHoaChatTheoMaHang.ExportToPdf(stream);

        }
        public void Xtra_TheKhoHoaChatTheoFIFO(XtraReport report, GetDataFromSql classReport, DataTable dtsource, MemoryStream stream)
        {
            string ghichu = "";
            Xtra_TheKhoHoaChatFIFO xtra_TheKhoHoaChatTheoMaHang = (Xtra_TheKhoHoaChatFIFO)report;
            if (!string.IsNullOrEmpty(classReport.dtparameter))
            {
                DataTable dttmp = JsonConvert.DeserializeObject<DataTable>(classReport.dtparameter);

                if (dttmp.Rows.Count > 0)
                {
                    ghichu = string.Format("{0}", dttmp.Rows[0]["Ngay"].ToString());

                    //ghichu += Environment.NewLine + string.Format("{0}", dttmp.Rows[0]["Ngay"].ToString());
                    xtra_TheKhoHoaChatTheoMaHang.setGhiChu(ghichu, dttmp.Rows[0]["TenHang"].ToString(), dttmp.Rows[0]["DVT"].ToString());
                }


            }
            xtra_TheKhoHoaChatTheoMaHang.DataSource = dtsource;
            xtra_TheKhoHoaChatTheoMaHang.ExportToPdf(stream);

        }
        public void Xtra_TheKhoTheoMaHang(XtraReport report, GetDataFromSql classReport, DataTable dtsource, MemoryStream stream)
        {
            string ghichu = "";
            Xtra_TheKhoTheoMaHang xtra_TheKhoHoaChatTheoMaHang = (Xtra_TheKhoTheoMaHang)report;
            if (!string.IsNullOrEmpty(classReport.dtparameter))
            {
                DataTable dttmp = JsonConvert.DeserializeObject<DataTable>(classReport.dtparameter);

                if (dttmp.Rows.Count > 0)
                {
                    ghichu += string.Format("{0}", dttmp.Rows[0]["GhiChu"].ToString());

                    xtra_TheKhoHoaChatTheoMaHang.setGhiChu(ghichu);
                }


            }
            if (dtsource.Rows.Count > 0)
            {

                xtra_TheKhoHoaChatTheoMaHang.setTonKho((decimal)(dtsource.Rows[dtsource.Rows.Count - 1]["SLTon"]), (decimal?)dtsource.Rows[dtsource.Rows.Count - 1]["TTTonKho"]);
            }
            xtra_TheKhoHoaChatTheoMaHang.DataSource = dtsource;
            xtra_TheKhoHoaChatTheoMaHang.ExportToPdf(stream);

        }

        public void XtraRp_BangKeTongHop(XtraReport report, GetDataFromSql classReport, DataTable dtsource, MemoryStream stream)
        {
            string ghichu = "";
            XtraRp_BangKeTongHop xtra_TheKhoHoaChatTheoMaHang = (XtraRp_BangKeTongHop)report;
            if (!string.IsNullOrEmpty(classReport.dtparameter))
            {
                DataTable dttmp = JsonConvert.DeserializeObject<DataTable>(classReport.dtparameter);

                if (dttmp.Rows.Count > 0)
                {
                    ghichu += string.Format("{0}", dttmp.Rows[0]["GhiChu"].ToString());

                    xtra_TheKhoHoaChatTheoMaHang.setGhiChu(ghichu);
                }
            }
            xtra_TheKhoHoaChatTheoMaHang.DataSource = dtsource;
            xtra_TheKhoHoaChatTheoMaHang.ExportToPdf(stream);

        }
        public void XtraRp_BangKeTongHop_NCC(XtraReport report, GetDataFromSql classReport, DataTable dtsource, MemoryStream stream)
        {
            string ghichu = "";
            XtraRp_BangKeTongHop_NCC xtra_TheKhoHoaChatTheoMaHang = (XtraRp_BangKeTongHop_NCC)report;
            if (!string.IsNullOrEmpty(classReport.dtparameter))
            {
                DataTable dttmp = JsonConvert.DeserializeObject<DataTable>(classReport.dtparameter);

                if (dttmp.Rows.Count > 0)
                {
                    ghichu += string.Format("{0}", dttmp.Rows[0]["GhiChu"].ToString());

                    xtra_TheKhoHoaChatTheoMaHang.setGhiChu(ghichu);
                }
            }
            xtra_TheKhoHoaChatTheoMaHang.DataSource = dtsource;
            xtra_TheKhoHoaChatTheoMaHang.ExportToPdf(stream);

        }
        public void XtraRp_PhieuGiaoNhanNoiBo(XtraReport report, GetDataFromSql classReport, DataTable dtsource, MemoryStream stream)
        {
            string ghichu = "";
            XtraRp_PhieuGiaoNhanNoiBo xtra_TheKhoHoaChatTheoMaHang = (XtraRp_PhieuGiaoNhanNoiBo)report;
            if (!string.IsNullOrEmpty(classReport.dtparameter))
            {
                DataTable dttmp = JsonConvert.DeserializeObject<DataTable>(classReport.dtparameter);

                if (dttmp.Rows.Count > 0)
                {
                    ghichu += string.Format("{0}", dttmp.Rows[0]["GhiChu"].ToString());

                    xtra_TheKhoHoaChatTheoMaHang.setGhiChu(ghichu);
                }
            }
            xtra_TheKhoHoaChatTheoMaHang.DataSource = dtsource;
            xtra_TheKhoHoaChatTheoMaHang.ExportToPdf(stream);

        }
        public void XtraRp_GiaoNhanNoiBo_BangKe(XtraReport report, GetDataFromSql classReport, DataTable dtsource, MemoryStream stream)
        {
            string ghichu = "";
            XtraRp_GiaoNhanNoiBo_BangKe xtra_TheKhoHoaChatTheoMaHang = (XtraRp_GiaoNhanNoiBo_BangKe)report;
            if (!string.IsNullOrEmpty(classReport.dtparameter))
            {
                DataTable dttmp = JsonConvert.DeserializeObject<DataTable>(classReport.dtparameter);

                if (dttmp.Rows.Count > 0)
                {
                    ghichu += string.Format("{0}", dttmp.Rows[0]["GhiChu"].ToString());

                    xtra_TheKhoHoaChatTheoMaHang.setGhiChu(ghichu);
                }
            }
            xtra_TheKhoHoaChatTheoMaHang.DataSource = dtsource;
            xtra_TheKhoHoaChatTheoMaHang.ExportToPdf(stream);

        }
        public void XtraRp_CongDoanChiTiet(XtraReport report, GetDataFromSql classReport, DataTable dtsource, MemoryStream stream)
        {
            string ghichu = "";
            XtraRp_CongDoanChiTiet xtra_TheKhoHoaChatTheoMaHang = (XtraRp_CongDoanChiTiet)report;
            if (!string.IsNullOrEmpty(classReport.dtparameter))
            {
                DataTable dttmp = JsonConvert.DeserializeObject<DataTable>(classReport.dtparameter);

                if (dttmp.Rows.Count > 0)
                {
                    ghichu += string.Format("{0}", dttmp.Rows[0]["GhiChu"].ToString());

                    xtra_TheKhoHoaChatTheoMaHang.setGhiChu(ghichu);
                }
            }
            xtra_TheKhoHoaChatTheoMaHang.DataSource = dtsource;
            xtra_TheKhoHoaChatTheoMaHang.ExportToPdf(stream);

        }
        public void XtraRp_PhieuGiaoNhanNoiBo_TonKho(XtraReport report, GetDataFromSql classReport, DataSet dtsource, MemoryStream stream)
        {
            string ghichu = "";

            int countcolumn = dtsource.Tables[0].Columns.Count;

            //Xử lý gán dữ liệu mã màu vào từng cột 
            XuLyTonKhoGiaoNhan xuLyTonKhoGiaoNhan = new XuLyTonKhoGiaoNhan();
            xuLyTonKhoGiaoNhan.XuLyBang(dtsource);
            //List<string> lstaddfield = new List<string>();
            //for(int i=countcolumn;i< dtsource.Tables[0].Columns.Count; i++)
            //{
            //    string columnname = dtsource.Tables[0].Columns[i].ColumnName;
            //    lstaddfield.Add(columnname);

            //}
            //xtraRp_PhieuGiaoNhanNoiBo_TonKho.InitColumn(lstaddfield);
            var maxmau = xuLyTonKhoGiaoNhan.querymau
                    .Select(p => p.Index)
                    .DefaultIfEmpty(0)
                    .Max();//Lấy số lượng màu của sản phẩm có nhiều màu nhất để tạo cột
            if (maxmau == 0)
            {
                XtraRp_PhieuGiaoNhanNoiBo_TonKho_OneColor xtraRp_PhieuGiaoNhanNoiBo_TonKho = new XtraRp_PhieuGiaoNhanNoiBo_TonKho_OneColor();
                if (!string.IsNullOrEmpty(classReport.dtparameter))
                {
                    DataTable dttmp = JsonConvert.DeserializeObject<DataTable>(classReport.dtparameter);

                    if (dttmp.Rows.Count > 0)
                    {
                        ghichu += string.Format("{0}", dttmp.Rows[0]["GhiChu"].ToString());

                        xtraRp_PhieuGiaoNhanNoiBo_TonKho.setGhiChu(ghichu);
                    }
                }
                //xtraRp_PhieuGiaoNhanNoiBo_TonKho.InitDynamicColors(xuLyTonKhoGiaoNhan.querymau);

                xtraRp_PhieuGiaoNhanNoiBo_TonKho.DataSource = dtsource.Tables[0];
                //Xử lý màu
                //XuLyTonKhoGiaoNhan.querymau.Clear();
                xtraRp_PhieuGiaoNhanNoiBo_TonKho.ExportToPdf(stream);
            }
            else
            {
                XtraRp_PhieuGiaoNhanNoiBo_TonKho xtraRp_PhieuGiaoNhanNoiBo_TonKho = new XtraRp_PhieuGiaoNhanNoiBo_TonKho();
                if (!string.IsNullOrEmpty(classReport.dtparameter))
                {
                    DataTable dttmp = JsonConvert.DeserializeObject<DataTable>(classReport.dtparameter);

                    if (dttmp.Rows.Count > 0)
                    {
                        ghichu += string.Format("{0}", dttmp.Rows[0]["GhiChu"].ToString());

                        xtraRp_PhieuGiaoNhanNoiBo_TonKho.setGhiChu(ghichu);
                    }
                }
                xtraRp_PhieuGiaoNhanNoiBo_TonKho.InitDynamicColors(xuLyTonKhoGiaoNhan.querymau);

                xtraRp_PhieuGiaoNhanNoiBo_TonKho.DataSource = dtsource.Tables[0];
                //Xử lý màu
                //XuLyTonKhoGiaoNhan.querymau.Clear();
                xtraRp_PhieuGiaoNhanNoiBo_TonKho.ExportToPdf(stream);

            }
            xuLyTonKhoGiaoNhan.querymau.Clear();

        }
        public void XRp_UNC(XtraReport report, GetDataFromSql classReport, DataTable dtsource, MemoryStream stream)
        {
            if (dtsource.Rows.Count > 0)
            {
                DataRow row0 = dtsource.Rows[0];
                string nganhang = row0["NganHangTKNo"].ToString().ToLower();
                row0["BangChu"] = prs.FirstCharToUpper(prs.docsothapphan(double.Parse(row0["ThanhTien"].ToString())) + ((row0["DVT"].ToString() == "VND" || row0["DVT"].ToString() == "VNĐ") ? " đồng" : " ") + "./.");
                if (nganhang.Contains("vietcom"))
                {

                    XRp_UNCVietComBank xRp_UNCVietComBank = new XRp_UNCVietComBank();
                    xRp_UNCVietComBank.DataSource = dtsource;
                    xRp_UNCVietComBank.ExportToPdf(stream);
                    //prs.Showreport(xRp_UNCVietComBank);

                }
                if (nganhang.Contains("vietin"))
                {

                    XRp_UNCVietinBank xRp_UNCVietComBank = new XRp_UNCVietinBank();
                    xRp_UNCVietComBank.DataSource = dtsource;
                    xRp_UNCVietComBank.ExportToPdf(stream);
                    //prs.Showreport(xRp_UNCVietComBank);

                }
                if (nganhang.Contains("bidv"))
                {

                    XRp_UNCBIDVBank xRp_UNCVietComBank = new XRp_UNCBIDVBank();
                    xRp_UNCVietComBank.DataSource = dtsource;
                    xRp_UNCVietComBank.ExportToPdf(stream);
                    //prs.Showreport(xRp_UNCVietComBank);

                }

                //CheckTrung mã hàng để in subtong
            }


        }
        
        public void XtraRp_TongHopSuaChua(XtraReport report, GetDataFromSql classReport, DataSet dtsource, MemoryStream stream)
        {
            string ghichu = "";
            XtraRp_TongHopSuaChua xtraRp_TongHopSuaChua = new XtraRp_TongHopSuaChua();
            if (dtsource.Tables.Count > 1)
            {
                
                XRSubreport xrqtitem = xtraRp_TongHopSuaChua.FindControl("xrSubreport1", true) as XRSubreport;


                XtraRP_ViewTongHopUser xtraRP_ViewTongHopUser = (XtraRP_ViewTongHopUser)xrqtitem.ReportSource;
                xtraRP_ViewTongHopUser.DataSource = dtsource.Tables[2];

                XRSubreport xrqtitem2 = xtraRp_TongHopSuaChua.FindControl("xrSubreport2", true) as XRSubreport;


                XtraRp_ViewChiTietMayHu xtraRp_ViewChiTietMayHu = (XtraRp_ViewChiTietMayHu)xrqtitem2.ReportSource;
                xtraRp_ViewChiTietMayHu.DataSource = dtsource.Tables[0];
                xtraRp_TongHopSuaChua.DataSource = dtsource.Tables[1];

                xtraRp_TongHopSuaChua.setGhiChu(ghichu);
            }
            xtraRp_TongHopSuaChua.ExportToPdf(stream);

        }
        private void XtraRp_BaoTriReportMayHu(XtraReport report, GetDataFromSql classReport, DataSet dtsource, MemoryStream stream)
        {
            XtraRp_BaoTriReportMayHu xtraRp_PhieuNhapKho = (XtraRp_BaoTriReportMayHu)report;


            if (dtsource.Tables.Count > 0)
            {
                //CheckTrung mã hàng để in subtong

                XRSubreport xrqtitem = xtraRp_PhieuNhapKho.FindControl("xrSubreport1", true) as XRSubreport;


                XtraRp_BaoTri_ItemHeader xtraRp_BaoTri_ItemHeader = (XtraRp_BaoTri_ItemHeader)xrqtitem.ReportSource;
                xtraRp_BaoTri_ItemHeader.DataSource = dtsource.Tables[0];

                XRSubreport xrqtitem2 = xtraRp_PhieuNhapKho.FindControl("xrSubreport2", true) as XRSubreport;


                XtraRp_BaoTri_ItemHeader_ConTrong xtraRp_BaoTri_ItemHeader_ConTrong = (XtraRp_BaoTri_ItemHeader_ConTrong)xrqtitem2.ReportSource;
                xtraRp_BaoTri_ItemHeader_ConTrong.DataSource = dtsource.Tables[2];

                //xtraRp_DonDatHangItem.setGhiChu(dtmaster.Rows[0]["GhiChu"].ToString(), "");
            }
            xtraRp_PhieuNhapKho.DataSource = dtsource.Tables[1];
            xtraRp_PhieuNhapKho.ExportToPdf(stream);

        }
        private void XtraRp_UNCNgoaiTe(XtraReport report, GetDataFromSql classReport, DataTable dtsource, MemoryStream stream)
        {
            XtraRp_UNCNgoaiTe xtraRp_PhieuNhapKho = (XtraRp_UNCNgoaiTe)report;
            if (dtsource.Rows.Count > 0)
            {
                //var queryUNCJson = JsonConvert.DeserializeObject<List<UyNhiemChi_NgoaiTeShow>>(json);
                string jsonUNC = dtsource.Rows[0]["JsonUNC"].ToString();

                RemittanceRequest remittanceRequest = JsonConvert.DeserializeObject<RemittanceRequest>(jsonUNC);
                //Chỉnh lại thành tiền theo ủy nhiệm chi gốc
                //it.Amount.AmountInFigures = Convert.ToDecimal(uyNhiemChiShowcrr.ThanhTien);
                //remittanceRequest.CopyFrom(it);
                List<RemittanceRequest> lst = new List<RemittanceRequest>();
                lst.Add(remittanceRequest);
                XtraRp_UNCNgoaiTe xtraRp_UNCNgoaiTe = new XtraRp_UNCNgoaiTe();

                xtraRp_UNCNgoaiTe.SelectedDocumnet = remittanceRequest.SelectedDocumnet;
                xtraRp_UNCNgoaiTe.DataSource = lst;
                xtraRp_UNCNgoaiTe.ExportToPdf(stream);
                lst.Clear();
                //remittanceRequest = JsonConvert.DeserializeObject<RemittanceRequest>(queryUNCJson.FirstOrDefault().JsonUNC);
            }


        }
        private void XtraRp_PhieuNhanDang(XtraReport report, GetDataFromSql classReport, DataTable dtsource, MemoryStream stream)
        {
            XtraRp_PhieuNhanDang xtraRp_PhieuNhapKho = (XtraRp_PhieuNhanDang)report;
            if (dtsource.Rows.Count > 0)
            {

                //CheckTrung mã hàng để in subtong
                string json = "";
                var queryJson = dtsource.AsEnumerable().Where(p => p["Json"] != DBNull.Value).FirstOrDefault();
                if (queryJson != null)
                {
                    json = queryJson["Json"].ToString();
                }



                XRSubreport xrqtitem = xtraRp_PhieuNhapKho.FindControl("xrSubreport1", true) as XRSubreport;
                //Tạo 1 Parameter MaChiTietInput để trong XtraRp_ChiTietItem để binding MaChiTiet vào
                xrqtitem.ParameterBindings.Add(new DevExpress.XtraReports.UI.ParameterBinding("MaChiTietInput", null, "MaChiTiet"));
                if (!string.IsNullOrEmpty(json))
                {

                    DataTable dtitem = JsonConvert.DeserializeObject<DataTable>(json);

                    XtraRp_ChiTietItem xtraRp_BaoTri_ItemHeader = (XtraRp_ChiTietItem)xrqtitem.ReportSource;
                    xtraRp_BaoTri_ItemHeader.FilterString = "[MaCT] = ?MaChiTietInput";//Binding vào subreport
                    xtraRp_BaoTri_ItemHeader.DataSource = dtitem;

                }
                else
                {
                    xrqtitem.Visible = false;
                }

                XRSubreport xrqtitemcongdoan = xtraRp_PhieuNhapKho.FindControl("xrSubreport2", true) as XRSubreport;
                //Tạo 1 Parameter MaChiTietInput để trong XtraRp_ChiTietItem để binding MaChiTiet vào
                xrqtitemcongdoan.ParameterBindings.Add(new DevExpress.XtraReports.UI.ParameterBinding("Barcode", null, "Serial"));

                string jsoncongdoan = "";
                var queryJsoncongdoan = dtsource.AsEnumerable().Where(p => p["JsonCongDoan"] != DBNull.Value).FirstOrDefault();
                if (queryJsoncongdoan != null)
                {
                    jsoncongdoan = queryJsoncongdoan["JsonCongDoan"].ToString();
                }
                if (!string.IsNullOrEmpty(jsoncongdoan))
                {

                    DataTable dtitemcongdoan = JsonConvert.DeserializeObject<DataTable>(jsoncongdoan);
                    XtraRp_CongDoanItem xtraRp_BaoTri_ItemHeader = (XtraRp_CongDoanItem)xrqtitemcongdoan.ReportSource;
                    xrqtitemcongdoan.ParameterBindings.Add(new DevExpress.XtraReports.UI.ParameterBinding("Barcode", null, "Serial"));
                    //xtraRp_BaoTri_ItemHeader.FilterString = "[MaCT] = ?MaChiTietInput";//Binding vào subreport
                    xtraRp_BaoTri_ItemHeader.FilterString = "[Barcode] = ?Barcode";
                    xtraRp_BaoTri_ItemHeader.DataSource = dtitemcongdoan;
                    xtraRp_PhieuNhapKho.setdtcongdoan(dtitemcongdoan);
                    //if (dtitemcongdoan.Rows.Count > 4)
                    //{
                    //    xtraRp_PhieuNhapKho.setHeightImg(560);
                    //}
                    //else
                    //{
                    //    xtraRp_PhieuNhapKho.setHeightImg(650);
                    //}
                    //xtraRp_PhieuNhapKho.setHeightImg(900);

                }
                else
                {
                    xrqtitemcongdoan.Visible = false;
                }

                var queryImg = dtsource.AsEnumerable().Where(p => p["ImageChiTiet"] != DBNull.Value).ToList();

                foreach (var it in queryImg)
                {
                    var queryMaCT = dtsource.Select(string.Format("MaChiTiet='{0}'", it.Field<string>("MaChiTiet")));
                    foreach (DataRow row2 in queryMaCT)
                    {
                        if (row2["ImageChiTiet"] == DBNull.Value)
                            row2["ImageChiTiet"] = it["ImageChiTiet"];
                    }


                }
                //xtraRp_DonDatHangItem.setGhiChu(dtmaster.Rows[0]["GhiChu"].ToString(), "");
            }

            xtraRp_PhieuNhapKho.DataSource = dtsource;
            xtraRp_PhieuNhapKho.ExportToPdf(stream);
            xtraRp_PhieuNhapKho.Dispose();
        }
        public void XtraRp_BienBanGiaoNhanMaster(XtraReport report, GetDataFromSql classReport, DataTable dtsource, MemoryStream stream)
        {
            using (XtraRp_BienBanGiaoNhanMaster xtraRp_PhieuNhapKho = (XtraRp_BienBanGiaoNhanMaster)report)
            {
                try
                {

                    string json = "";
                    if (dtsource.Rows.Count > 0)
                    {
                        json = dtsource.Rows[0]["JsonDescription"].ToString();
                    }
                    if (!string.IsNullOrEmpty(json))
                    {

                        ModelBienBan modelBienBan = JsonConvert.DeserializeObject<ModelBienBan>(json);
                        XRSubreport xrqtitembengiao = xtraRp_PhieuNhapKho.FindControl("xrSubreport1", true) as XRSubreport;


                        XtraRp_BienBanGiaoNhan_BenGiao rp_BienBanGiaoNhan_BenGiao = (XtraRp_BienBanGiaoNhan_BenGiao)xrqtitembengiao.ReportSource;
                        rp_BienBanGiaoNhan_BenGiao.DataSource = modelBienBan.ListBenGiao;

                        XRSubreport xrqtitembennhan = xtraRp_PhieuNhapKho.FindControl("xrSubreport2", true) as XRSubreport;


                        XtraRp_BienBanGiaoNhan_BenNhan rp_BienBanGiaoNhan_BenNhan = (XtraRp_BienBanGiaoNhan_BenNhan)xrqtitembennhan.ReportSource;
                        rp_BienBanGiaoNhan_BenNhan.DataSource = modelBienBan.ListBenNhan;


                        XRSubreport xrqtitemthongtinchung = xtraRp_PhieuNhapKho.FindControl("xrSubreport3", true) as XRSubreport;
                        XtraRp_NvlNhapXuat_ChiPhiKhac rp_NvlNhapXuat_ChiPhiKhac = (XtraRp_NvlNhapXuat_ChiPhiKhac)xrqtitemthongtinchung.ReportSource;
                        List<NvlNhapXuat_PhatSinhKhacShow> lstchiphikhac = new List<NvlNhapXuat_PhatSinhKhacShow>();
                        lstchiphikhac.AddRange(modelBienBan.LstChiPhiKhac);
                        var querysource = lstchiphikhac
                   .Where(x => x.TypeName != "ThanhTienHoaDon");

                        if (querysource != null)
                        {
                            rp_NvlNhapXuat_ChiPhiKhac.DataSource = querysource;
                        }
                        else
                            rp_NvlNhapXuat_ChiPhiKhac.DataSource = lstchiphikhac;
                        var querythanhtien = lstchiphikhac.Where(p => p.TypeName == "ThanhTienHoaDon").FirstOrDefault();

                        decimal? thanhtien = 0;
                        string bangchu = "";
                        if (querythanhtien != null)
                        {
                            if (querythanhtien.ThanhTien != null)
                            {
                                thanhtien = querythanhtien.ThanhTien;
                                bangchu = string.Format("{0} đồng", prs.docsothapphan(Convert.ToDouble(thanhtien)));
                            }

                        }
                        //if (dtnoidung.Rows.Count > 0)
                        //{
                        //    var querytotal = dtnoidung.Compute("sum(ThanhTien)", string.Empty);

                        //    if (querytotal != null)
                        //    {
                        //        double d = double.Parse(querytotal.ToString());
                        //        bangchu = string.Format("{0} đồng", prs.docsothapphan(d));
                        //    }
                        //}

                        rp_NvlNhapXuat_ChiPhiKhac.setSoTien(thanhtien, bangchu);

                        // rp_NvlNhapXuat_ChiPhiKhac.DataSource = lstchiphikhac;

                        // XtraRp_BienBanGiaoNhan_BenNhan rp_BienBanGiaoNhan_BenNhan = (XtraRp_BienBanGiaoNhan_BenNhan)xrqtitembennhan.ReportSource;

                        if (!string.IsNullOrEmpty(classReport.dtparameter))
                        {
                            DataTable dttmp = JsonConvert.DeserializeObject<DataTable>(classReport.dtparameter);

                            if (dttmp.Rows.Count > 0)
                            {
                                string JsonFooter = "";
                                string JsonHeader = "";
                                if (dttmp.Columns.Contains("JsonFooter"))
                                {
                                    if (dttmp.Rows[0]["JsonFooter"] != DBNull.Value && dttmp.Rows[0]["JsonFooter"] != null)
                                    {
                                        JsonFooter = dttmp.Rows[0]["JsonFooter"].ToString();
                                    }
                                }
                                if (dttmp.Columns.Contains("JsonHeader"))
                                {
                                    if (dttmp.Rows[0]["JsonHeader"] != DBNull.Value && dttmp.Rows[0]["JsonHeader"] != null)
                                    {
                                        JsonHeader = dttmp.Rows[0]["JsonHeader"].ToString();
                                    }
                                }
                                xtraRp_PhieuNhapKho.setGhiChu(modelBienBan.ThongTinChung.GhiChu, modelBienBan.ThongTinChung.NgayGioBienBan);


                                xtraRp_PhieuNhapKho.XuLyHeader(JsonHeader);
                                if (modelBienBan.ListNguoiKy != null)
                                {
                                    if (modelBienBan.ListNguoiKy.Count > 0)
                                    {
                                        List<JsonFooter> lst = modelBienBan.ListNguoiKy.Select(p => new JsonFooter { HoVaTen = p.HoTen, TenBoPhan = p.TieuDe }).ToList();
                                        JsonFooter = JsonConvert.SerializeObject(lst);
                                    }
                                }
                                xtraRp_PhieuNhapKho.XuLyFooter(JsonFooter);
                            }
                        }

                        //dtsource.Columns.Add("BangChu", typeof(string));
                        //dtsource.Rows[dtsource.Rows.Count - 1]["BangChu"] = bangchu;
                        xtraRp_PhieuNhapKho.DataSource = modelBienBan.ListHangHoa;
                        xtraRp_PhieuNhapKho.ExportToPdf(stream);
                        dtsource.Dispose();

                    }
                    else
                    {
                        Err("Không có dữ liệu để in", stream);
                    }
                }
                catch (Exception ex)
                {
                    Err("Lỗi:" + ex.Message, stream);
                }


            }
        }
        public void XtraRp_BienBanGiaoNhanMaster_NotPrice(XtraReport report, GetDataFromSql classReport, DataTable dtsource, MemoryStream stream)
        {
            using (XtraRp_BienBanGiaoNhanMaster_NotPrice xtraRp_PhieuNhapKho = (XtraRp_BienBanGiaoNhanMaster_NotPrice)report)
            {
                try
                {

                    string json = "";
                    if (dtsource.Rows.Count > 0)
                    {
                        json = dtsource.Rows[0]["JsonDescription"].ToString();
                    }
                    if (!string.IsNullOrEmpty(json))
                    {

                        ModelBienBan modelBienBan = JsonConvert.DeserializeObject<ModelBienBan>(json);
                        XRSubreport xrqtitembengiao = xtraRp_PhieuNhapKho.FindControl("xrSubreport1", true) as XRSubreport;


                        XtraRp_BienBanGiaoNhan_BenGiao rp_BienBanGiaoNhan_BenGiao = (XtraRp_BienBanGiaoNhan_BenGiao)xrqtitembengiao.ReportSource;
                        rp_BienBanGiaoNhan_BenGiao.DataSource = modelBienBan.ListBenGiao;

                        XRSubreport xrqtitembennhan = xtraRp_PhieuNhapKho.FindControl("xrSubreport2", true) as XRSubreport;


                        XtraRp_BienBanGiaoNhan_BenNhan rp_BienBanGiaoNhan_BenNhan = (XtraRp_BienBanGiaoNhan_BenNhan)xrqtitembennhan.ReportSource;
                        rp_BienBanGiaoNhan_BenNhan.DataSource = modelBienBan.ListBenNhan;


                        XRSubreport xrqtitemthongtinchung = xtraRp_PhieuNhapKho.FindControl("xrSubreport3", true) as XRSubreport;
                        XtraRp_NvlNhapXuat_ChiPhiKhac rp_NvlNhapXuat_ChiPhiKhac = (XtraRp_NvlNhapXuat_ChiPhiKhac)xrqtitemthongtinchung.ReportSource;
                        List<NvlNhapXuat_PhatSinhKhacShow> lstchiphikhac = new List<NvlNhapXuat_PhatSinhKhacShow>();
                        lstchiphikhac.AddRange(modelBienBan.LstChiPhiKhac);
                        var querysource = lstchiphikhac
                   .Where(x => x.TypeName != "ThanhTienHoaDon");

                        if (querysource != null)
                        {
                            rp_NvlNhapXuat_ChiPhiKhac.DataSource = querysource;
                        }
                        else
                            rp_NvlNhapXuat_ChiPhiKhac.DataSource = lstchiphikhac;
                        var querythanhtien = lstchiphikhac.Where(p => p.TypeName == "ThanhTienHoaDon").FirstOrDefault();

                        decimal? thanhtien = 0;
                        string bangchu = "";
                        if (querythanhtien != null)
                        {
                            if (querythanhtien.ThanhTien != null)
                            {
                                thanhtien = querythanhtien.ThanhTien;
                                bangchu = string.Format("{0} đồng", prs.docsothapphan(Convert.ToDouble(thanhtien)));
                            }

                        }
                        //if (dtnoidung.Rows.Count > 0)
                        //{
                        //    var querytotal = dtnoidung.Compute("sum(ThanhTien)", string.Empty);

                        //    if (querytotal != null)
                        //    {
                        //        double d = double.Parse(querytotal.ToString());
                        //        bangchu = string.Format("{0} đồng", prs.docsothapphan(d));
                        //    }
                        //}

                        rp_NvlNhapXuat_ChiPhiKhac.setSoTien(thanhtien, bangchu);

                        // rp_NvlNhapXuat_ChiPhiKhac.DataSource = lstchiphikhac;

                        // XtraRp_BienBanGiaoNhan_BenNhan rp_BienBanGiaoNhan_BenNhan = (XtraRp_BienBanGiaoNhan_BenNhan)xrqtitembennhan.ReportSource;

                        if (!string.IsNullOrEmpty(classReport.dtparameter))
                        {
                            DataTable dttmp = JsonConvert.DeserializeObject<DataTable>(classReport.dtparameter);

                            if (dttmp.Rows.Count > 0)
                            {
                                string JsonFooter = "";
                                string JsonHeader = "";
                                if (dttmp.Columns.Contains("JsonFooter"))
                                {
                                    if (dttmp.Rows[0]["JsonFooter"] != DBNull.Value && dttmp.Rows[0]["JsonFooter"] != null)
                                    {
                                        JsonFooter = dttmp.Rows[0]["JsonFooter"].ToString();
                                    }
                                }
                                if (dttmp.Columns.Contains("JsonHeader"))
                                {
                                    if (dttmp.Rows[0]["JsonHeader"] != DBNull.Value && dttmp.Rows[0]["JsonHeader"] != null)
                                    {
                                        JsonHeader = dttmp.Rows[0]["JsonHeader"].ToString();
                                    }
                                }
                                xtraRp_PhieuNhapKho.setGhiChu(modelBienBan.ThongTinChung.GhiChu, modelBienBan.ThongTinChung.NgayGioBienBan);


                                xtraRp_PhieuNhapKho.XuLyHeader(JsonHeader);
                                if (modelBienBan.ListNguoiKy != null)
                                {
                                    if (modelBienBan.ListNguoiKy.Count > 0)
                                    {
                                        List<JsonFooter> lst = modelBienBan.ListNguoiKy.Select(p => new JsonFooter { HoVaTen = p.HoTen, TenBoPhan = p.TieuDe }).ToList();
                                        JsonFooter = JsonConvert.SerializeObject(lst);
                                    }
                                }
                                xtraRp_PhieuNhapKho.XuLyFooter(JsonFooter);
                            }
                        }

                        //dtsource.Columns.Add("BangChu", typeof(string));
                        //dtsource.Rows[dtsource.Rows.Count - 1]["BangChu"] = bangchu;
                        xtraRp_PhieuNhapKho.DataSource = modelBienBan.ListHangHoa;
                        xtraRp_PhieuNhapKho.ExportToPdf(stream);
                        dtsource.Dispose();

                    }
                    else
                    {
                        Err("Không có dữ liệu để in", stream);
                    }
                }
                catch (Exception ex)
                {
                    Err("Lỗi:" + ex.Message, stream);
                }


            }
        }
        public void XtraRp_PhieuPallet_MainPage(XtraReport report, GetDataFromSql classReport, DataSet dssource, MemoryStream stream)
        {
            using (XtraRp_PhieuPallet_MainPage xtraRp_PhieuPallet_MainPage = (XtraRp_PhieuPallet_MainPage)report)
            {
                try
                {
                    DataTable dttrangbia = dssource.Tables[0];
                    DataTable dttheodoithaydoi = dssource.Tables[1];
                    DataTable dtmucluc = dssource.Tables[2];
                    DataTable dtnoidung = dssource.Tables[3];

                    XRSubreport xrtrangbia = xtraRp_PhieuPallet_MainPage.FindControl("xrSubreport_TrangBia", true) as XRSubreport;
                    XtraRp_PhieuPallet_TrangBia rp_trangbia = (XtraRp_PhieuPallet_TrangBia)xrtrangbia.ReportSource;

                    XRSubreport xrbangtheodoi = xtraRp_PhieuPallet_MainPage.FindControl("xrSubreport_TheoDoiThayDoi", true) as XRSubreport;
                    XtraRp_PhieuPallet_BangTheoDoi rp_bangtheodoi = (XtraRp_PhieuPallet_BangTheoDoi)xrbangtheodoi.ReportSource;

                    XRSubreport xrmucluc = xtraRp_PhieuPallet_MainPage.FindControl("xrSubreport_MucLuc", true) as XRSubreport;
                    XtraRp_PhieuPallet_MucLuc rp_mucluc = (XtraRp_PhieuPallet_MucLuc)xrmucluc.ReportSource;


                    XRSubreport xrdetail = xtraRp_PhieuPallet_MainPage.FindControl("xrSubreport_DetailNoiDung", true) as XRSubreport;
                    XtraRp_PhieuPallet_DetailNoiDung rp_detailmoidung = (XtraRp_PhieuPallet_DetailNoiDung)xrdetail.ReportSource;

                    xrdetail.ParameterBindings.Add(new DevExpress.XtraReports.UI.ParameterBinding("MaCTInput", null, "MaCT"));
                    rp_detailmoidung.FilterString = "[MaCT] = ?MaCTInput";//Binding vào subreport




                    //Tạo 1 Parameter MaChiTietInput để trong XtraRp_ChiTietItem để binding MaChiTiet vào
                    if (!string.IsNullOrEmpty(classReport.jsondata))
                    {
                        PrintOptions printOptions = JsonConvert.DeserializeObject<PrintOptions>(classReport.jsondata);
                        xtraRp_PhieuPallet_MainPage.setPrintOptions(printOptions);
                        //Xử lý để ẩn ưu tiên theo option này, vì bên trong data cũng có 2 biến để visible ảnh và quy trình
                        //Ẩn bản vẽ tổng thể
                        if (printOptions.BanVeTongThe == false)
                        {
                            foreach (DataRow row in dtmucluc.Rows)
                            {
                                if (row["MaCT"] == DBNull.Value)
                                {
                                    row["Visible"] = false;
                                }
                                if (row["TenFile"]!=DBNull.Value)
                                {
                                    if(!string.IsNullOrEmpty(row.SafeField<string>("TenFile")))
                                    {
                                        row["TenFile"] = row.SafeField<string>("TenFile").Split(';').LastOrDefault();
                                    }
                                       
                                }
                            }
                        }
                        if (printOptions.BanVeChiTiet == false)
                        {
                            foreach (DataRow row in dtmucluc.Rows)
                            {
                                if (row["MaCT"] != DBNull.Value)
                                {
                                    row["Visible"] = 0;
                                }
                            }
                        }
                        if (printOptions.DienGiaiQuyTrinh == false)
                        {
                            foreach (DataRow row in dtmucluc.Rows)
                            {
                                if (row["MaCT"] != DBNull.Value)
                                {
                                    row["VisibleQuyTrinh"] = 0;
                                }
                            }
                        }
                    }


                    rp_trangbia.DataSource = dttrangbia;
                    rp_bangtheodoi.DataSource = dttheodoithaydoi;
                    rp_mucluc.DataSource = dtmucluc;
                    rp_detailmoidung.DataSource = dtnoidung;

                    xtraRp_PhieuPallet_MainPage.DataSource = dtmucluc;
                    xtraRp_PhieuPallet_MainPage.ExportToPdf(stream);
                    dtmucluc.Dispose();
                    dtnoidung.Dispose();
                    dttrangbia.Dispose();
                    dttheodoithaydoi.Dispose();
                    dssource.Dispose();


                }
                catch (Exception ex)
                {
                    Err("Lỗi:" + ex.Message, stream);
                }


            }
        }

        public void XtraRp_PhieuPallet(XtraReport report, GetDataFromSql classReport, DataSet dssource, MemoryStream stream)
        {
            using (XtraRp_PhieuPallet xtraRp_PhieuPallet_MainPage = (XtraRp_PhieuPallet)report)
            {
                try
                {
                   
                    DataTable dtsource = dssource.Tables[0];
                    DataTable dtquytrinh = dssource.Tables[1];
                    DataTable dtimg = dssource.Tables[2];
                    XRSubreport xrsubimg = xtraRp_PhieuPallet_MainPage.FindControl("xrsub_PhieuPalletImg", true) as XRSubreport;
                    xrsubimg.ParameterBindings.Add(new DevExpress.XtraReports.UI.ParameterBinding("MaCTInput", null, "MaCT"));

                    XtraRp_PhieuPalletImg xrimg = (XtraRp_PhieuPalletImg)xrsubimg.ReportSource;
                    DevExpress.XtraReports.Parameters.Parameter MaCTInput = new DevExpress.XtraReports.Parameters.Parameter();
                    MaCTInput.Name= "MaCTInput";
                    xrimg.Parameters.Add(MaCTInput);
                  
                    xrimg.FilterString = "[MaCT] = ?MaCTInput";//Binding vào subreport

                    XRSubreport xrsubquytrinh = xtraRp_PhieuPallet_MainPage.FindControl("xrsub_Buoc", true) as XRSubreport;
                    xrsubquytrinh.ParameterBindings.Add(new DevExpress.XtraReports.UI.ParameterBinding("SerialInput", null, "Serial"));

                    XtraRp_PhieuPallet_Item xtraphieupalletitem = (XtraRp_PhieuPallet_Item)xrsubquytrinh.ReportSource;
                    DevExpress.XtraReports.Parameters.Parameter SerialInputQT = new DevExpress.XtraReports.Parameters.Parameter();
                    SerialInputQT.Name = "SerialInput";
                    xtraphieupalletitem.Parameters.Add(SerialInputQT);
                   
                    xtraphieupalletitem.FilterString = "[Serial] = ?SerialInput";//Binding vào subreport

                    xtraphieupalletitem.DataSource = dtquytrinh;
                    xrimg.DataSource = dtimg;
                    xtraRp_PhieuPallet_MainPage.DataSource = dtsource;

                    xtraRp_PhieuPallet_MainPage.ExportToPdf(stream);
                    dtsource.Dispose();
                    dtquytrinh.Dispose();
                    dtimg.Dispose();
                    dssource.Dispose();
                }
                catch (Exception ex)
                {
                    Err("Lỗi:" + ex.Message, stream);
                }


            }
        }

        public void XtraRp_DinhMucSanPham(XtraReport report, GetDataFromSql classReport, DataTable dtsource, MemoryStream stream)
        {
            XtraRp_DinhMucSanPham xtraRp_DinhMucSanPham = (XtraRp_DinhMucSanPham)report;
            string json = dtsource.Rows[0]["jsonout"].ToString();

            CustomRootDinhMuc customRootDinhMuc = JsonConvert.DeserializeObject<CustomRootDinhMuc>(json);


            XRSubreport subtrangbia = xtraRp_DinhMucSanPham.FindControl("subtrangbia", true) as XRSubreport;
            XtraRp_DinhMucTrangBia rptrangbia = (XtraRp_DinhMucTrangBia)subtrangbia.ReportSource;
            rptrangbia.DataSource = customRootDinhMuc.lstsanpham;

            XRSubreport subphuluc = xtraRp_DinhMucSanPham.FindControl("subPhuLuc", true) as XRSubreport;
            XtraRp_DinhMuc_PhuLuc rp_DinhMuc_PhuLuc = (XtraRp_DinhMuc_PhuLuc)subphuluc.ReportSource;
            rp_DinhMuc_PhuLuc.DataSource = customRootDinhMuc.lstphuluc;
            xtraRp_DinhMucSanPham.ShowPhuPhuc(customRootDinhMuc.lstphuluc.Any());
            XRSubreport subSanPham = xtraRp_DinhMucSanPham.FindControl("subSanPham", true) as XRSubreport;
            XtraRp_DinhMuc_SanPhamHeader xtraRp_DinhMuc_SanPhamHeader = (XtraRp_DinhMuc_SanPhamHeader)subSanPham.ReportSource;
            xtraRp_DinhMuc_SanPhamHeader.DataSource = customRootDinhMuc.lstsanpham;
            //subSummary

            XRSubreport subSummary = xtraRp_DinhMucSanPham.FindControl("subSummary", true) as XRSubreport;
            XtraRp_DinhMucSummary xtraRp_DinhMucSummary = (XtraRp_DinhMucSummary)subSummary.ReportSource;
            xtraRp_DinhMucSummary.DataSource = customRootDinhMuc.lstTongHopLoaiGo;

            XRSubreport subfooter = xtraRp_DinhMucSanPham.FindControl("subFooter", true) as XRSubreport;
            XtraRp_DinhMucDuyetFooter xtraRp_DinhMucDuyetFooter = (XtraRp_DinhMucDuyetFooter)subfooter.ReportSource;
            xtraRp_DinhMucDuyetFooter.DataSource = customRootDinhMuc.lstsanpham;

            xtraRp_DinhMucSanPham.DataSource = customRootDinhMuc.lstdata;
            xtraRp_DinhMucSanPham.ExportToPdf(stream);
        }
        public void XtraRp_DeNghiXuatKho(XtraReport report, GetDataFromSql classReport, DataSet dtsource, MemoryStream stream)
        {
            if (dtsource == null)
                return ;
            DataTable dtmuahang = dtsource.Tables[0];
            DataRow querycheckform = dtmuahang.AsEnumerable()
             .Where(x => !string.IsNullOrEmpty(x.SafeField<string>("CongDoan")))
             .FirstOrDefault();
            //var querycheckform = lstmuahang.Where(x => !string.IsNullOrEmpty(x.CongDoan)).FirstOrDefault();
            foreach (DataRow it in dtmuahang.Rows)
            {
                //Xử lý định mức
                if (!string.IsNullOrEmpty(it.SafeField<string>("DVTDinhMuc")))
                {
                    it["GhiChu"] = string.Format("Đ.Mức: {0} {1}", (it["SLTheoDinhMuc"] == DBNull.Value) ? "" : it.SafeField<double?>("SLTheoDinhMuc")?.ToString("0.#"), it.SafeField<string>("DVTDinhMuc"));
                    if (string.IsNullOrEmpty(it.SafeField<string>("TenLienKet")))
                        it["TenLienKet"] = it["GhiChu"];
                    it["TenHang"] = $"{it["TenHang"]} (1 {it["DVT"]}= {it.SafeField<double?>("TyLeQuyDoi")?.ToString("#,0.####")} {it["DVTDinhMuc"]})";
                    //it.TenHang = $"{it.TenHang} (1 {it.DVTDinhMuc}= {it.TyLeQuyDoi.Value.ToString("#,0.####")} {it.DVT})";
                }
            }
            DataTable dtkhmaster= dtsource.Tables[3];
            if (dtkhmaster.Rows.Count==0)
                return ;
            DataRow kehoachshowcrr=dtkhmaster.Rows[0];
            if (querycheckform == null)
            {

                //Đề nghị có chứa định mức
                XtraRp_DeNghiCapVatTu xtraRp_DeNghiCapVatTu = new XtraRp_DeNghiCapVatTu();
                XRSubreport xrqtitem1 = xtraRp_DeNghiCapVatTu.FindControl("xrSubreport1", true) as XRSubreport;
                //  XtraRp_DonDatHangItem xtraRp_DonDatHangItem = (XtraRp_DonDatHangItem)xrqtitem.ReportSource;
                XtraRp_DeNghiXuatKho_Total xtra_KTGTonKhotoatl1 = (XtraRp_DeNghiXuatKho_Total)xrqtitem1.ReportSource;
                xtra_KTGTonKhotoatl1.setdiengiai(string.Format("(Số lượng nợ cũ trước Đề nghị số {0})", kehoachshowcrr["Serial"]));
                DataTable dttotal = dtsource.Tables[2];
                xtra_KTGTonKhotoatl1.DataSource = dttotal;
                
                xtraRp_DeNghiCapVatTu.DataSource = dtmuahang;
                //xtraRp_DeNghiCapVatTu.setNoidung((kehoachshowcrr.NoiDung == null) ? "" : kehoachshowcrr.NoiDung.TrimEnd(Environment.NewLine.ToCharArray()));
                xtraRp_DeNghiCapVatTu.setMaDeNghi(kehoachshowcrr.SafeField<string>("Serial"));
                xtraRp_DeNghiCapVatTu.setNguoiDuyet(kehoachshowcrr.SafeField<string>("PhongBan"), "DeNghiXuatHang", kehoachshowcrr.SafeField<string>("NguoiDN"), kehoachshowcrr.SafeField<string>("NguoiKiem"), kehoachshowcrr.SafeField<string>("NguoiDuyet"), kehoachshowcrr.SafeField<string>("DaDuyet"), string.Format("Lý do cấp vật tư: {0}", kehoachshowcrr.SafeField<string>("LyDo")) + Environment.NewLine + string.Format("{0}", kehoachshowcrr.SafeField<string>("NoiDungDeNghi")), kehoachshowcrr.SafeField<DateTime?>("NgayDN"));
                xtraRp_DeNghiCapVatTu.ExportToPdf(stream);
                dtsource.Dispose();

            }
            else
            {
                XtraRp_DeNghiXuatKho rp_DeNghiXuatKhoDinhMuc = new XtraRp_DeNghiXuatKho();
                XRSubreport xrqtitem1 = rp_DeNghiXuatKhoDinhMuc.FindControl("xrSubreport1", true) as XRSubreport;
                //  XtraRp_DonDatHangItem xtraRp_DonDatHangItem = (XtraRp_DonDatHangItem)xrqtitem.ReportSource;
                XtraRp_DeNghiXuatKho_Total xtra_KTGTonKhotoatl1 = (XtraRp_DeNghiXuatKho_Total)xrqtitem1.ReportSource;
                //var querytotal1 = lstprint.GroupBy(p => new { MaHang = p.MaHang, TenHang = p.TenHang, DVT = p.DVT })
                //   .Select(p => new { MaHang = p.Key.MaHang, TenHang = p.Key.TenHang, DVT = p.Key.DVT, SoLuong = p.Sum(n => n.SoLuong) }).OrderBy(p => p.MaHang).ToList();
                DataTable dttotal = dtsource.Tables[2];
                xtra_KTGTonKhotoatl1.DataSource = dttotal;
                xtra_KTGTonKhotoatl1.setdiengiai(string.Format("(Số lượng nợ cũ trước Đề nghị số {0})", kehoachshowcrr.SafeField<int>("Serial")));
               
                rp_DeNghiXuatKhoDinhMuc.DataSource = dtmuahang;
                //rp_DeNghiXuatKhoDinhMuc.setNoidung((kehoachshowcrr.NoiDung == null) ? "" : kehoachshowcrr.NoiDung.TrimEnd(Environment.NewLine.ToCharArray()));
                rp_DeNghiXuatKhoDinhMuc.setMaDeNghi(kehoachshowcrr.SafeField<int>("Serial").ToString());
                rp_DeNghiXuatKhoDinhMuc.setNguoiDuyet(kehoachshowcrr.SafeField<string>("PhongBan"), "DeNghiXuatHang", kehoachshowcrr.SafeField<string>("NguoiDN"), kehoachshowcrr.SafeField<string>("NguoiKiem"), kehoachshowcrr.SafeField<string>("NguoiDuyet"), kehoachshowcrr.SafeField<string>("DaDuyet"), kehoachshowcrr.SafeField<string>("NoiDungDeNghi"), kehoachshowcrr.SafeField<DateTime>("NgayDN"));
                rp_DeNghiXuatKhoDinhMuc.ExportToPdf(stream);
                dtsource.Dispose();
            }
           
        }
        public void Err(string Err, MemoryStream stream)
        {
            using (XtraRp_Err xtraRp_Bao = new XtraRp_Err())
            {
                xtraRp_Bao.setErr(Err);
                xtraRp_Bao.ExportToPdf(stream);
                //dtsource.Dispose();
            }
        }
    }
}
