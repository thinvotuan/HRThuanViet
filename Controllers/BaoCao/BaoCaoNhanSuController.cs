using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using BatDongSan.Helper.Utils;
using BatDongSan.Models.NhanSu;
using System.Text;
using BatDongSan.Utils.Paging;
using BatDongSan.Helper.Common;
using System.Globalization;
using System.Configuration;
using System.Net.Mail;
using BatDongSan.Models.PhieuDeNghi;
using BatDongSan.Models.DanhMuc;
using System.IO;
using NPOI.HSSF.UserModel;
using NPOI.SS.UserModel;
using NPOI.HSSF.Util;
using NPOI.HSSF.UserModel.Contrib;
using Worldsoft.Mvc.Web.Util;

namespace BatDongSan.Controllers.BaoCao
{
    public class BaoCaoNhanSuController : ApplicationController
    {
        private LinqNhanSuDataContext context = new LinqNhanSuDataContext();
        LinqPhieuDeNghiDataContext lqPhieuDN = new LinqPhieuDeNghiDataContext();
        private LinqDanhMucDataContext linqDanhMuc = new LinqDanhMucDataContext();

        private IList<BatDongSan.Models.DanhMuc.tbl_DM_PhongBan> phongBans;

        private StringBuilder buildTree;
        private readonly string MCV = "BaoCaoNhanSu";
        private bool? permission;
        //
        // GET: /BaoCaoNhanSu/

        public ActionResult Index()
        {
            return View();
        }


        /// <summary>
        /// BCSinhNhatNV
        /// </summary>
        /// <param name="page"></param>
        /// <param name="pageSize"></param>
        /// <param name="searchString"></param>
        /// <param name="thang"></param>
        /// <param name="day"></param>
        /// <returns></returns>
        public ActionResult BCSinhNhatNV(int? page, int? pageSize, string searchString, int? thang, int? day)
        {
            try
            {
                #region Role user
                permission = GetPermission("BCSinhNhatNV", BangPhanQuyen.QuyenXem);
                if (!permission.HasValue)
                    return View("LogIn");
                if (!permission.Value)
                    return View("AccessDenied");
                #endregion

                BuilThang(DateTime.Now.Month);
                thang = thang.HasValue ? thang : DateTime.Now.Month;

                return View("");
            }
            catch (Exception ex)
            {
                //write log
                Log4Net.WriteLog(log4net.Core.Level.Error, ex.Message);
                return View("Error");
            }
        }


        /// <summary>
        /// BCSinhNhatNVViewIndex
        /// </summary>
        /// <param name="thang"></param>
        /// <param name="day"></param>
        /// <param name="pageSize"></param>
        /// <param name="searchString"></param>
        /// <param name="_page"></param>
        /// <returns></returns>
        public ActionResult BCSinhNhatNVViewIndex(int? thang, int? day, int? pageSize, string searchString, int _page = 0)
        {
            try
            {
                #region Role user
                permission = GetPermission("BCSinhNhatNV", BangPhanQuyen.QuyenXem);
                if (!permission.HasValue)
                    return View("LogIn");
                if (!permission.Value)
                    return View("AccessDenied");
                #endregion


                context = new LinqNhanSuDataContext();
                ViewBag.isGet = "True";

                string maNhanVien = GetUser().manv;
                int page = _page == 0 ? 1 : _page;
                int pIndex = page;

                var datas = context.sp_BC_NS_SinhNhatNhanVien(thang, day, searchString).ToList();

                int total = datas.Count();

                PagingLoaderController("/BaoCaoNhanSu/BCSinhNhatNV/", total, page, "?searchString=" + searchString + "&thang=" + thang + "&day=" + day);

                ViewData["lsDanhSach"] = datas.Skip(start).Take(offset).ToList();

                return PartialView("ViewIndexSN");
            }
            catch (Exception ex)
            {
                //write log
                Log4Net.WriteLog(log4net.Core.Level.Error, ex.Message);
                return View("error");
            }
        }


        private void BuilThang(int thang)
        {
            Dictionary<int, int> dict = new Dictionary<int, int>();
            for (var i = 1; i <= 12; i++)
            {
                dict.Add(i, i);
            }
            ViewBag.Thangs = new SelectList(dict, "Key", "Value", thang);
        }


        public ActionResult BCDiTreVeSom(int? page, int? pageSize, string searchString, string tuNgay, string denNgay)
        {
            try
            {
                #region Role user
                permission = GetPermission("BCDiTreVeSom", BangPhanQuyen.QuyenXem);
                if (!permission.HasValue)
                    return View("LogIn");
                if (!permission.Value)
                    return View("AccessDenied");
                #endregion

                return View("");
            }
            catch (Exception ex)
            {
                //write log
                Log4Net.WriteLog(log4net.Core.Level.Error, ex.Message);
                return View("error");
            }
        }


        public ActionResult BCDiTreVeSomViewIndex(int? pageSize, string searchString, string tuNgay, string denNgay, int _page = 0)
        {
            try
            {
                #region Role user
                permission = GetPermission("BCDiTreVeSom", BangPhanQuyen.QuyenXem);
                if (!permission.HasValue)
                    return View("LogIn");
                if (!permission.Value)
                    return View("AccessDenied");
                #endregion

                DateTime? fromDate = null;
                DateTime? toDate = null;
                if (!String.IsNullOrEmpty(tuNgay))
                    fromDate = DateTime.ParseExact(tuNgay, "dd/MM/yyyy", CultureInfo.InvariantCulture);
                if (!String.IsNullOrEmpty(denNgay))
                    toDate = DateTime.ParseExact(denNgay, "dd/MM/yyyy", CultureInfo.InvariantCulture);
                context = new LinqNhanSuDataContext();
                ViewBag.isGet = "True";

                string maNhanVien = GetUser().manv;
                int page = _page == 0 ? 1 : _page;
                int pIndex = page;

                var datas = context.sp_BC_NS_NhanVienDiTreVeSom(fromDate, toDate, searchString).ToList();

                int total = datas.Count();

                PagingLoaderController("/BaoCaoNhanSu/BCDiTreVeSom/", total, page, "?searchString=" + searchString + "&tuNgay=" + tuNgay + "&denNgay=" + denNgay);

                ViewData["lsDanhSach"] = datas.Skip(start).Take(offset).ToList();

                return PartialView("ViewIndexDTVS");
            }
            catch (Exception ex)
            {
                //write log
                Log4Net.WriteLog(log4net.Core.Level.Error, ex.Message);
                return View("error");
            }

        }


        public ActionResult BCNhanVienNghiPhep(int? page, int? pageSize, string searchString, string tuNgay, string denNgay)
        {
            try
            {
                #region Role user
                permission = GetPermission("BCNhanVienNghiPhep", BangPhanQuyen.QuyenXem);
                if (!permission.HasValue)
                    return View("LogIn");
                if (!permission.Value)
                    return View("AccessDenied");
                #endregion

                return View("BCNhanVienNghiPhep");
            }
            catch (Exception ex)
            {
                //write log
                Log4Net.WriteLog(log4net.Core.Level.Error, ex.Message);
                return View("error");
            }
        }


        public ActionResult BCNhanVienNghiPhepViewIndex(int? pageSize, string searchString, string tuNgay, string denNgay, int _page = 0)
        {
            try
            {
                #region Role user
                permission = GetPermission("BCNhanVienNghiPhep", BangPhanQuyen.QuyenXem);
                if (!permission.HasValue)
                    return View("LogIn");
                if (!permission.Value)
                    return View("AccessDenied");
                #endregion

                DateTime? fromDate = null;
                DateTime? toDate = null;
                if (!String.IsNullOrEmpty(tuNgay))
                    fromDate = DateTime.ParseExact(tuNgay, "dd/MM/yyyy", CultureInfo.InvariantCulture);
                if (!String.IsNullOrEmpty(denNgay))
                    toDate = DateTime.ParseExact(denNgay, "dd/MM/yyyy", CultureInfo.InvariantCulture);
                context = new LinqNhanSuDataContext();
                ViewBag.isGet = "True";

                string maNhanVien = GetUser().manv;
                int page = _page == 0 ? 1 : _page;
                int pIndex = page;

                var datas = context.sp_BC_NS_NhanVienNghiPhep(fromDate, toDate, searchString).ToList();

                int total = datas.Count();

                PagingLoaderController("/BaoCaoNhanSu/BCNhanVienNghiPhep/", total, page, "?searchString=" + searchString + "&tuNgay=" + tuNgay + "&denNgay=" + denNgay);

                ViewData["lsDanhSach"] = datas.ToList();

                return PartialView("ViewIndexNP");
            }
            catch (Exception ex)
            {
                //write log
                Log4Net.WriteLog(log4net.Core.Level.Error, ex.Message);
                return View("error");
            }

        }


        public ActionResult BCTQNghiPhep()
        {
            try
            {
                #region Role user
                permission = GetPermission("BCTQNghiPhep", BangPhanQuyen.QuyenXem);
                if (!permission.HasValue)
                    return View("LogIn");
                if (!permission.Value)
                    return View("AccessDenied");
                #endregion

                buildTree = new StringBuilder();
                phongBans = context.GetTable<BatDongSan.Models.DanhMuc.tbl_DM_PhongBan>().Where(d => d.soThuTu > 0).OrderBy(d => d.soThuTu).OrderBy(d => d.tenPhongBan).ToList();
                buildTree = TreePhongBanStyle.BuildTreeDepartment(phongBans);
                ViewBag.PhongBans = buildTree.ToString();
                nam(DateTime.Now.Year);

                return View("BCTQNghiPhep");
            }
            catch (Exception ex)
            {
                //write log
                Log4Net.WriteLog(log4net.Core.Level.Error, ex.Message);
                return View("error");
            }
        }


        public ActionResult BCTQNghiPhepViewIndex(int? pageSize, string searchString, string maPhongBan, int nam, int _page = 0)
        {
            try
            {
                #region Role user
                permission = GetPermission("BCTQNghiPhep", BangPhanQuyen.QuyenXem);
                if (!permission.HasValue)
                    return View("LogIn");
                if (!permission.Value)
                    return View("AccessDenied");
                #endregion

                context = new LinqNhanSuDataContext();
                ViewBag.isGet = "True";

                string maNhanVien = GetUser().manv;
                int page = _page == 0 ? 1 : _page;
                int pIndex = page;

                var datas = context.sp_BC_NghiPhep_Index(maPhongBan, searchString, nam).ToList();

                int total = datas.Count();

                PagingLoaderController("/BaoCaoNhanSu/BCTQNghiPhep/", total, page, "?searchString=" + searchString + "&maPhongBan=" + maPhongBan + "&nam=" + nam);
                ViewData["lsDanhSach"] = datas.Skip(start).Take(offset).ToList();

                return PartialView("ViewIndexNPTQ");
            }
            catch (Exception ex)
            {
                //write log
                Log4Net.WriteLog(log4net.Core.Level.Error, ex.Message);
                return View("error");
            }

        }


        public ActionResult BCHopDongSapHetHan(int? page, int? pageSize, string searchString, int? soNgayHetHan)
        {
            try
            {
                #region Role user
                permission = GetPermission("BCHopDongSapHetHan", BangPhanQuyen.QuyenXem);
                if (!permission.HasValue)
                    return View("LogIn");
                if (!permission.Value)
                    return View("AccessDenied");
                #endregion

                return View("");
            }
            catch (Exception ex)
            {
                //write log
                Log4Net.WriteLog(log4net.Core.Level.Error, ex.Message);
                return View("error");
            }
        }


        public ActionResult BCHopDongSapHetHanViewIndex(int? soNgayHetHan, string searchString, int _page = 0)
        {
            try
            {
                #region Role user
                permission = GetPermission("BCHopDongSapHetHan", BangPhanQuyen.QuyenXem);
                if (!permission.HasValue)
                    return View("LogIn");
                if (!permission.Value)
                    return View("AccessDenied");
                #endregion


                context = new LinqNhanSuDataContext();
                ViewBag.isGet = "True";

                string maNhanVien = GetUser().manv;
                int page = _page == 0 ? 1 : _page;
                int pIndex = page;

                var datas = context.sp_BC_NS_HopDongSapHetHan(soNgayHetHan, searchString).ToList();

                int total = datas.Count();

                PagingLoaderController("/BaoCaoNhanSu/BCHopDongSapHetHan/", total, page, "?searchString=" + searchString + "&soNgayHetHan=" + soNgayHetHan);

                ViewData["lsDanhSach"] = datas.Skip(start).Take(offset).ToList();

                return PartialView("ViewIndexHDHH");
            }
            catch (Exception ex)
            {
                //write log
                Log4Net.WriteLog(log4net.Core.Level.Error, ex.Message);
                return View("error");
            }

        }


        public ActionResult BCTangCaTrongNam(int? page, int? pageSize, string searchString)
        {
            try
            {
                #region Role user
                permission = GetPermission("BCTangCaTrongNam", BangPhanQuyen.QuyenXem);
                if (!permission.HasValue)
                    return View("LogIn");
                if (!permission.Value)
                    return View("AccessDenied");
                #endregion

                return View("");
            }
            catch (Exception ex)
            {
                //write log
                Log4Net.WriteLog(log4net.Core.Level.Error, ex.Message);
                return View("error");
            }

        }


        public ActionResult BCTangCaTrongNamViewIndex(string searchString, int _page = 0)
        {
            try
            {
                #region Role user
                permission = GetPermission("BCTangCaTrongNam", BangPhanQuyen.QuyenXem);
                if (!permission.HasValue)
                    return View("LogIn");
                if (!permission.Value)
                    return View("AccessDenied");
                #endregion

                context = new LinqNhanSuDataContext();
                ViewBag.isGet = "True";

                string maNhanVien = GetUser().manv;
                int page = _page == 0 ? 1 : _page;
                int pIndex = page;

                var datas = lqPhieuDN.sp_NS_TongSoGioTangCa(searchString).ToList();

                int total = datas.Count();

                PagingLoaderController("/BaoCaoNhanSu/BCTangCaTrongNam/", total, page, "?searchString=" + searchString);

                ViewData["lsDanhSach"] = datas.Skip(start).Take(offset).ToList();

                return PartialView("ViewIndexTangCaTrongNam");
            }
            catch (Exception ex)
            {
                //write log
                Log4Net.WriteLog(log4net.Core.Level.Error, ex.Message);
                return View("error");
            }

        }


        #region Xuat File XuatFileBaoCaoTangCaTrongNam


        public void XuatFileBaoCaoTangCaTrongNam(string searchString)
        {
            try
            {
                #region Role user
                permission = GetPermission("BCTangCaTrongNam", BangPhanQuyen.QuyenXem);
                if (!permission.HasValue)
                    return;
                if (!permission.Value)
                    return;
                #endregion

                var filename = "";
                var virtualPath = HttpRuntime.AppDomainAppVirtualPath;

                var fileStream = new FileStream(System.Web.HttpContext.Current.Server.MapPath(virtualPath + @"\Content\Report\ReportTemplateTangCa.xls"), FileMode.Open, FileAccess.Read);

                var workbook = new HSSFWorkbook(fileStream, true);

                filename += "BaoCaoTangCaTrongNam_" + DateTime.Now.Year + ".xls";

                #region format style excel cell
                /*style title start*/
                //tạo font cho các title
                //font tiêu đề 
                HSSFFont hFontTieuDe = (HSSFFont)workbook.CreateFont();
                hFontTieuDe.FontHeightInPoints = 11;
                hFontTieuDe.Boldweight = 100 * 10;
                hFontTieuDe.FontName = "Times New Roman";
                //hFontTieuDe.Color = HSSFColor.BLUE.index;

                //font tiêu đề 
                HSSFFont hFontTieuDeUnderline = (HSSFFont)workbook.CreateFont();
                hFontTieuDeUnderline.FontHeightInPoints = 11;
                hFontTieuDeUnderline.Boldweight = 100 * 10;
                hFontTieuDeUnderline.FontName = "Times New Roman";
                hFontTieuDeUnderline.Underline = 1;
                //hFontTieuDe.Color = HSSFColor.BLUE.index;


                HSSFFont hFontTieuDeItalic = (HSSFFont)workbook.CreateFont();
                hFontTieuDeItalic.FontHeightInPoints = 11;
                //hFontTieuDeItalic.Boldweight = 100 * 10;
                hFontTieuDeItalic.FontName = "Times New Roman";
                hFontTieuDeItalic.IsItalic = true;
                //hFontTieuDe.Color = HSSFColor.BLUE.index;


                HSSFFont hFontTieuDeLarge = (HSSFFont)workbook.CreateFont();
                hFontTieuDeLarge.FontHeightInPoints = 16;
                hFontTieuDeLarge.Boldweight = 100 * 10;
                hFontTieuDeLarge.FontName = "Times New Roman";
                //hFontTieuDeLarge.Color = HSSFColor.BLUE.index;

                //font tiêu đề 
                HSSFFont hFontTongGiaTriHT = (HSSFFont)workbook.CreateFont();
                hFontTongGiaTriHT.FontHeightInPoints = 11;
                hFontTongGiaTriHT.Boldweight = (short)FontBoldWeight.BOLD;
                hFontTongGiaTriHT.FontName = "Times New Roman";
                hFontTongGiaTriHT.Color = HSSFColor.BLACK.index;

                //font thông tin bảng tính
                HSSFFont hFontTT = (HSSFFont)workbook.CreateFont();
                hFontTT.IsItalic = true;
                hFontTT.Boldweight = (short)FontBoldWeight.BOLD;
                hFontTT.Color = HSSFColor.BLACK.index;
                hFontTT.FontName = "Times New Roman";
                hFontTieuDe.FontHeightInPoints = 11;

                //font chứ hoa đậm
                HSSFFont hFontNommalUpper = (HSSFFont)workbook.CreateFont();
                hFontNommalUpper.Boldweight = (short)FontBoldWeight.BOLD;
                hFontNommalUpper.Color = HSSFColor.BLACK.index;
                hFontNommalUpper.FontName = "Times New Roman";

                //font chữ bình thường
                HSSFFont hFontNommal = (HSSFFont)workbook.CreateFont();
                hFontNommal.Color = HSSFColor.BLACK.index;
                hFontNommal.FontName = "Times New Roman";

                //font chữ bình thường đậm
                HSSFFont hFontNommalBold = (HSSFFont)workbook.CreateFont();
                hFontNommalBold.Color = HSSFColor.BLACK.index;
                hFontNommalBold.Boldweight = (short)FontBoldWeight.BOLD;
                hFontNommalBold.FontName = "Times New Roman";

                //tạo font cho các title end

                //Set style
                var styleTitle = workbook.CreateCellStyle();
                styleTitle.SetFont(hFontTieuDe);
                styleTitle.Alignment = HorizontalAlignment.LEFT;

                //Set styleUnderline
                var styleTitleUnderline = workbook.CreateCellStyle();
                styleTitleUnderline.SetFont(hFontTieuDeUnderline);
                styleTitleUnderline.Alignment = HorizontalAlignment.LEFT;

                //Set style In nghiêng
                var styleTitleItalic = workbook.CreateCellStyle();
                styleTitleItalic.SetFont(hFontTieuDeItalic);
                styleTitleItalic.Alignment = HorizontalAlignment.LEFT;

                //Set style Large font
                var styleTitleLarge = workbook.CreateCellStyle();
                styleTitleLarge.SetFont(hFontTieuDeLarge);
                styleTitleLarge.Alignment = HorizontalAlignment.LEFT;

                //style infomation
                var styleInfomation = workbook.CreateCellStyle();
                styleInfomation.SetFont(hFontTT);
                styleInfomation.Alignment = HorizontalAlignment.LEFT;

                //style header
                var styleheadedColumnTable = workbook.CreateCellStyle();
                styleheadedColumnTable.SetFont(hFontNommalUpper);
                styleheadedColumnTable.WrapText = true;
                styleheadedColumnTable.BorderBottom = CellBorderType.THIN;
                styleheadedColumnTable.BorderLeft = CellBorderType.THIN;
                styleheadedColumnTable.BorderRight = CellBorderType.THIN;
                styleheadedColumnTable.BorderTop = CellBorderType.THIN;
                styleheadedColumnTable.VerticalAlignment = VerticalAlignment.CENTER;
                styleheadedColumnTable.Alignment = HorizontalAlignment.CENTER;

                //style sum cell
                var styleCellSumary = workbook.CreateCellStyle();
                styleCellSumary.SetFont(hFontNommalUpper);
                styleCellSumary.WrapText = true;
                styleCellSumary.BorderBottom = CellBorderType.THIN;
                styleCellSumary.BorderLeft = CellBorderType.THIN;
                styleCellSumary.BorderRight = CellBorderType.THIN;
                styleCellSumary.BorderTop = CellBorderType.THIN;
                styleCellSumary.VerticalAlignment = VerticalAlignment.CENTER;
                styleCellSumary.Alignment = HorizontalAlignment.RIGHT;

                var styleHeading1 = workbook.CreateCellStyle();
                styleHeading1.SetFont(hFontNommalBold);
                styleHeading1.WrapText = true;
                styleHeading1.BorderBottom = CellBorderType.THIN;
                styleHeading1.BorderLeft = CellBorderType.THIN;
                styleHeading1.BorderRight = CellBorderType.THIN;
                styleHeading1.BorderTop = CellBorderType.THIN;
                styleHeading1.VerticalAlignment = VerticalAlignment.CENTER;
                styleHeading1.Alignment = HorizontalAlignment.LEFT;

                var hStyleConLeft = (HSSFCellStyle)workbook.CreateCellStyle();
                hStyleConLeft.SetFont(hFontNommal);
                hStyleConLeft.VerticalAlignment = VerticalAlignment.TOP;
                hStyleConLeft.Alignment = HorizontalAlignment.LEFT;
                hStyleConLeft.WrapText = true;
                hStyleConLeft.BorderBottom = CellBorderType.THIN;
                hStyleConLeft.BorderLeft = CellBorderType.THIN;
                hStyleConLeft.BorderRight = CellBorderType.THIN;
                hStyleConLeft.BorderTop = CellBorderType.THIN;

                var hStyleConRight = (HSSFCellStyle)workbook.CreateCellStyle();
                hStyleConRight.SetFont(hFontNommal);
                hStyleConRight.VerticalAlignment = VerticalAlignment.TOP;
                hStyleConRight.Alignment = HorizontalAlignment.RIGHT;
                hStyleConRight.BorderBottom = CellBorderType.THIN;
                hStyleConRight.BorderLeft = CellBorderType.THIN;
                hStyleConRight.BorderRight = CellBorderType.THIN;
                hStyleConRight.BorderTop = CellBorderType.THIN;


                var hStyleConCenter = (HSSFCellStyle)workbook.CreateCellStyle();
                hStyleConCenter.SetFont(hFontNommal);
                hStyleConCenter.VerticalAlignment = VerticalAlignment.TOP;
                hStyleConCenter.Alignment = HorizontalAlignment.CENTER;
                hStyleConCenter.BorderBottom = CellBorderType.THIN;
                hStyleConCenter.BorderLeft = CellBorderType.THIN;
                hStyleConCenter.BorderRight = CellBorderType.THIN;
                hStyleConCenter.BorderTop = CellBorderType.THIN;
                //set style end
                #endregion

                //Khai báo row
                Row rowC = null;



                var sheet = workbook.CreateSheet("BaoCaoTangCaTrongNam");

                //Khai báo row đầu tiên
                int firstRowNumber = 3;

                string cellTenCty = "TỔNG CÔNG TY TNHH - Thuận Viêt";
                var titleCellCty = HSSFCellUtil.CreateCell(sheet.CreateRow(0), 0, cellTenCty.ToUpper());
                titleCellCty.CellStyle = styleTitle;

                string cellTenCacBanDH = "CÁC BAN ĐIỀU HÀNH DỰ ÁN";
                var titleCellTenCacBanDH = HSSFCellUtil.CreateCell(sheet.CreateRow(1), 1, cellTenCacBanDH.ToUpper());
                titleCellTenCacBanDH.CellStyle = styleTitle;

                string cellTitleMain = "BÁO CÁO TĂNG CA TRONG NĂM";
                var titleCellTitleMain = HSSFCellUtil.CreateCell(sheet.CreateRow(2), 2, cellTitleMain.ToUpper());
                titleCellTitleMain.CellStyle = styleTitle;

                firstRowNumber++;

                var list1 = new List<string>();
                list1.Add("STT");
                list1.Add("Họ tên");
                list1.Add("Mã nhân viên");
                list1.Add("Phòng ban");
                list1.Add("Chức vụ");
                list1.Add("Số ngày tăng ca");
                list1.Add("Số ngày đã nghỉ bù");
                list1.Add("Số ngày còn lại");

                var idRowStart = firstRowNumber; // bat dau o dong thu 4
                var headerRow = sheet.CreateRow(idRowStart);
                int rowend = idRowStart;
                ReportHelperExcel.CreateHeaderRow(headerRow, 0, styleheadedColumnTable, list1);
                idRowStart++;
                sheet.SetColumnWidth(0, 5 * 210);
                sheet.SetColumnWidth(1, 30 * 210);
                sheet.SetColumnWidth(2, 15 * 210);
                sheet.SetColumnWidth(3, 15 * 210);
                sheet.SetColumnWidth(4, 30 * 210);
                sheet.SetColumnWidth(5, 15 * 210);
                sheet.SetColumnWidth(6, 15 * 210);
                sheet.SetColumnWidth(7, 15 * 210);
                sheet.SetColumnWidth(8, 15 * 210);
                sheet.SetColumnWidth(9, 15 * 210);
                sheet.SetColumnWidth(10, 15 * 210);
                sheet.SetColumnWidth(11, 15 * 210);


                var data = lqPhieuDN.sp_NS_TongSoGioTangCa(searchString).OrderBy(d => d.tenPhongBan).ToList();
                var stt = 0;
                int dem = 0;

                foreach (var item1 in data)
                {
                    dem = 0;

                    stt++;
                    idRowStart++;

                    rowC = sheet.CreateRow(idRowStart);
                    ReportHelperExcel.SetAlignment(rowC, dem++, stt.ToString(), hStyleConCenter);
                    ReportHelperExcel.SetAlignment(rowC, dem++, item1.hoTen, hStyleConLeft);
                    ReportHelperExcel.SetAlignment(rowC, dem++, item1.maNhanVien, hStyleConLeft);
                    ReportHelperExcel.SetAlignment(rowC, dem++, item1.tenPhongBan, hStyleConLeft);
                    ReportHelperExcel.SetAlignment(rowC, dem++, item1.TenChucDanh, hStyleConLeft);
                    ReportHelperExcel.SetAlignment(rowC, dem++, item1.soGioTangCa, hStyleConRight);
                    ReportHelperExcel.SetAlignment(rowC, dem++, item1.soNgayNghiBu, hStyleConRight);
                    ReportHelperExcel.SetAlignment(rowC, dem++, item1.soGioConLai, hStyleConRight);
                }


                idRowStart = idRowStart + 2;
                var date = DateTime.Now.Day;
                string cellFooterNgayLap = "Tp.Hồ Chí Minh, ngày " + date + " tháng " + DateTime.Now.Month + " năm " + DateTime.Now.Year;
                var titleCellFooterNgayLap = HSSFCellUtil.CreateCell(sheet.CreateRow(idRowStart), 2, cellFooterNgayLap);
                titleCellFooterNgayLap.CellStyle = styleTitleItalic;
                var stream = new MemoryStream();
                workbook.Write(stream);

                Response.ContentType = "application/vnd.ms-excel";
                Response.AddHeader("Content-Disposition", string.Format("attachment;filename={0}", filename));
                Response.Clear();

                Response.BinaryWrite(stream.GetBuffer());
                Response.End();
            }
            catch (Exception ex)
            {
                //write log
                Log4Net.WriteLog(log4net.Core.Level.Error, ex.Message);
            }
        }
        #endregion


        public ActionResult BieuDoLuong()
        {
            thang(DateTime.Now.Month);
            nam(DateTime.Now.Year);
            return View();
        }


        public ActionResult GetListBieuDoLuong(int? thangFrom, int? thangTo, int? namFrom, int? namTo)
        {
            try
            {
                #region Role user
                permission = GetPermission("BieuDoLuong", BangPhanQuyen.QuyenXem);
                if (!permission.HasValue)
                    return View("LogIn");
                if (!permission.Value)
                    return View("AccessDenied");
                #endregion

                var list = context.sp_BC_NS_BieuDoLuongThang(thangFrom, namFrom, thangTo, namTo).ToList();
                var result = new { kq = list };
                return Json(result, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                //write log
                Log4Net.WriteLog(log4net.Core.Level.Error, ex.Message);

                var result = new { kq = false };
                return Json(result, JsonRequestBehavior.AllowGet);
            }

        }


        private void thang(int value)
        {
            Dictionary<int, string> dics = new Dictionary<int, string>();
            for (int i = 0; i < 13; i++)
            {
                dics[i] = i.ToString();
            }
            ViewData["lstThangFrom"] = new SelectList(dics, "Key", "Value", value);
            ViewData["lstThangTo"] = new SelectList(dics, "Key", "Value", value);

        }


        private void nam(int value)
        {
            Dictionary<int, string> dics = new Dictionary<int, string>();
            for (int i = 2015; i < 2031; i++)
            {
                dics[i] = i.ToString();
            }
            ViewData["lstNamFrom"] = new SelectList(dics, "Key", "Value", value);
            ViewData["lstNamTo"] = new SelectList(dics, "Key", "Value", value);
            ViewData["lstNam"] = new SelectList(dics, "Key", "Value", value);

        }


        public ActionResult ListNhomDanhGia(int? nam)
        {
            var listNhomDanhGiaNew = linqDanhMuc.sp_NS_BaoCaoDanhGiaXepLoai_PhongBan(nam).ToList();
            if (listNhomDanhGiaNew.Count == 0)
            {
                listNhomDanhGiaNew = null;
            }

            return Json(new { lists = listNhomDanhGiaNew });
        }


        public ActionResult BaoCaoXepLoaiNam(int? nam)
        {
            try
            {
                #region Role user
                permission = GetPermission("BCNhanSuXepLoaiNam", BangPhanQuyen.QuyenXem);
                if (!permission.HasValue)
                    return View("LogIn");
                if (!permission.Value)
                    return View("AccessDenied");
                #endregion

                int? NewNam = nam == null ? DateTime.Now.Year : Convert.ToInt32(nam);

                ViewData["yearWorkings"] = new SelectList(GetYearLimits((int)NewNam, 5), NewNam);
                var listLoaiDGs = linqDanhMuc.tbl_DM_XepLoaiDGs.OrderBy(d => d.thuTu).ToList();
                ViewBag.ListLoaiDGs = listLoaiDGs;
                // Select ma nhom danh gia
                var listNhomDanhGiaNew = linqDanhMuc.sp_DG_XepLoaiHang(NewNam).ToList();
                ViewBag.ListNhomDanhGiasNews = listNhomDanhGiaNew;
                // End select ma nhom danh gia
                // Get tong so nhan vien

                return View("");
            }
            catch (Exception ex)
            {
                Log4Net.WriteLog(log4net.Core.Level.Error, ex.Message);
                return View("error");
            }
        }


        public ActionResult LoadBaoCaoChiTietNhanVienPB(int? nam, string maNhomPhongBan, string maNhomDanhGia, string qSearch, int? soCapBac, int pageIndex, int pageSize)
        {
            // Check voi nam nay da tao bao cao xep loai nam chua
            try
            {
                #region Role user
                permission = GetPermission("BCNhanSuXepLoaiNam", BangPhanQuyen.QuyenXem);
                if (!permission.HasValue)
                    return View("LogIn");
                if (!permission.Value)
                    return View("AccessDenied");
                #endregion

                var checkEx = context.tbl_DuyetXepLoaiNVs.Where(t => t.nam == nam).FirstOrDefault();
                if (checkEx != null)
                {
                    var list = linqDanhMuc.sp_NS_BaoCaoDanhGiaXepLoai_Index(nam, maNhomPhongBan, maNhomDanhGia, soCapBac, qSearch, pageIndex, pageSize).ToList();


                    if (list.Count == 0)
                    {
                        list = null;
                    }

                    return Json(new { count = list.Count(), lists = list });
                }

                return Json(new { count = 0, lists = "" });


            }
            catch (Exception ex)
            {
                Log4Net.WriteLog(log4net.Core.Level.Error, ex.Message);
                return Json(string.Empty);
            }
        }


        public static List<int> GetYearLimits(int currentYear, int limmit)
        {
            List<int> years = new List<int>();
            for (int i = currentYear - limmit; i <= currentYear + limmit; i++)
            {
                years.Add(i);
            }

            return years;
        }


        // check mail trong thang da send
        public ActionResult CheckUpdateMailSN(int thang, string type)
        {


            try
            {
                #region Role user
                permission = GetPermission("BCSinhNhatNV", BangPhanQuyen.QuyenXem);
                if (!permission.HasValue)
                    return View("LogIn");
                if (!permission.Value)
                    return View("AccessDenied");
                #endregion
                //Check 
                var result = new { kq = false };


                if (type == "month")
                {
                    var checkEx = context.tbl_TrangThaiSinhNhats.Where(t => t.nam == DateTime.Now.Year && t.thang == thang && t.day == null).FirstOrDefault();
                    if (checkEx != null)
                    {
                        return Json(result, JsonRequestBehavior.AllowGet);
                    }
                }
                else
                {
                    var checkEx = context.tbl_TrangThaiSinhNhats.Where(t => t.nam == DateTime.Now.Year && t.thang == thang && t.day == DateTime.Now.Day).FirstOrDefault();
                    if (checkEx != null)
                    {
                        return Json(result, JsonRequestBehavior.AllowGet);
                    }
                }

                //End check
                // Insert Row 
                tbl_TrangThaiSinhNhat tblDuyetBL = new tbl_TrangThaiSinhNhat();
                tblDuyetBL.nam = DateTime.Now.Year;
                tblDuyetBL.thang = thang;
                if (type == "month")
                {
                    tblDuyetBL.day = null;
                }
                else
                {
                    tblDuyetBL.day = DateTime.Now.Day;
                }
                tblDuyetBL.ngayDuyet = DateTime.Now;
                tblDuyetBL.nguoiDuyet = GetUser().manv;
                context.tbl_TrangThaiSinhNhats.InsertOnSubmit(tblDuyetBL);
                context.SubmitChanges();
                // End Insert Row
                // Check Exist


                result = new { kq = true };

                return Json(result, JsonRequestBehavior.AllowGet);

            }
            catch (Exception ex)
            {
                Log4Net.WriteLog(log4net.Core.Level.Error, ex.Message);
                var result = new { kq = false };
                return Json(result, JsonRequestBehavior.AllowGet);
            }

        }


        // end check mail
        public ActionResult SendMailSNThang(int? thang)
        {
            try
            {

                #region Role user
                permission = GetPermission("BCSinhNhatNV", BangPhanQuyen.QuyenXem);
                if (!permission.HasValue)
                    return View("LogIn");
                if (!permission.Value)
                    return View("AccessDenied");
                #endregion
                string qSearch = "";

                var listSendMails = context.sp_BC_NS_SinhNhatNhanVien(thang, null, qSearch).ToList();
                foreach (var item in listSendMails)
                {
                    // Code send mail
                    MailHelper mailInit = new MailHelper(); // lay cac tham so trong webconfig
                    System.Text.StringBuilder content = new System.Text.StringBuilder();


                    //Content 
                    content.Append("<div style=\"width: 493px; margin: 16px auto; line-height: 1.7; font-size: 16px; box-shadow: -3px -3px  #4b6580; padding: 10px; color: green; border: 3px dotted #0c7932; border-radius: 7px;\">");
                    content.Append("<p>Xin chào: <span style=\"font-size: 25px; color: #fb4d0b;\">" + item.hoTen + "</span>");
                    content.Append("</p>");
                    content.Append("<p style=\"font-style: italic; font-size: 30px; color: #3eaf3e; text-align: center;\">Chúc mừng <span style=\"font-size: 30px; text-transform: uppercase; color: #fb4d0b;\">Sinh nhật </span><span style=\"font-size: 37px; color: #d21839; display:block; clear:both; float:none;\">" + thang + "/" + DateTime.Now.Year + "</span>");
                    content.Append("</p>");
                    content.Append("<p style=\"font-style: italic;\">Thanks and Regards!</p>");
                    content.Append("<p style=\"font-style: italic;\">Email từ hệ thống nhân sự</p>");
                    content.Append("</div>");
                    //End content
                    //Send only email is @thuanviet.com.vn
                    string[] array01 = item.email.ToLower().Split('@');
                    string string2 = ConfigurationManager.AppSettings["OnlySend"]; //get domain from config files
                    string[] array1 = string2.Split(',');
                    // bool EmailofThuanViet;
                    //EmailofThuanViet = array1.Contains(array01[1]);
                    // if (emailNV == "" || emailNV == null || EmailofThuanViet == false)
                    // {
                    //    return false;
                    // }
                    MailAddress toMail = new MailAddress(item.email, item.hoTen); // goi den mail
                    mailInit.ToMail = toMail;
                    mailInit.Body = content.ToString();
                    mailInit.SendMail();
                    // End code send mail
                }
                var result = new { kq = true };
                return Json(result, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                //write log
                Log4Net.WriteLog(log4net.Core.Level.Error, ex.Message);
                return Json(new { kq = false }, JsonRequestBehavior.AllowGet);
            }
        }


        public ActionResult SendMailSNNgay(int? thang)
        {
            try
            {
                #region Role user
                permission = GetPermission("BCSinhNhatNV", BangPhanQuyen.QuyenXem);
                if (!permission.HasValue)
                    return View("LogIn");
                if (!permission.Value)
                    return View("AccessDenied");
                #endregion
                string qSearch = "";

                var listSendMails = context.sp_BC_NS_SinhNhatNhanVien(thang, DateTime.Now.Day, qSearch).ToList();
                foreach (var item in listSendMails)
                {
                    // Code send mail
                    MailHelper mailInit = new MailHelper(); // lay cac tham so trong webconfig
                    System.Text.StringBuilder content = new System.Text.StringBuilder();


                    //Content 
                    content.Append("<div style=\"width: 493px; margin: 16px auto; line-height: 1.7; font-size: 16px; box-shadow: -3px -3px  #4b6580; padding: 10px; color: green; border: 3px dotted #0c7932; border-radius: 7px;\">");
                    content.Append("<p>Xin chào: <span style=\"font-size: 25px; color: #fb4d0b;\">" + item.hoTen + "</span>");
                    content.Append("</p>");
                    content.Append("<p style=\"font-style: italic; font-size: 30px; color: #3eaf3e; text-align: center;\">Chúc mừng <span style=\"font-size: 30px; text-transform: uppercase; color: #fb4d0b;\">Sinh nhật </span><span style=\"font-size: 37px; color: #d21839; display:block; clear:both; float:none;\">" + DateTime.Now.Day + "/" + thang + "</span>");
                    content.Append("</p>");
                    content.Append("<p style=\"font-style: italic;\">Thanks and Regards!</p>");
                    content.Append("<p style=\"font-style: italic;\">Email từ hệ thống nhân sự</p>");
                    content.Append("</div>");
                    //End content
                    //Send only email is @thuanviet.com.vn
                    //string[] array01 = item.email.ToLower().Split('@');
                    //string string2 = ConfigurationManager.AppSettings["OnlySend"]; //get domain from config files
                    //string[] array1 = string2.Split(',');
                    // bool EmailofThuanViet;
                    //EmailofThuanViet = array1.Contains(array01[1]);
                    // if (emailNV == "" || emailNV == null || EmailofThuanViet == false)
                    // {
                    //    return false;
                    // }
                    MailAddress toMail = new MailAddress(item.email, item.hoTen); // goi den mail
                    mailInit.ToMail = toMail;
                    mailInit.Body = content.ToString();
                    mailInit.SendMail();
                    // End code send mail
                }

                var result = new { kq = true, day = DateTime.Now.Day };
                return Json(result, JsonRequestBehavior.AllowGet);

            }
            catch (Exception ex)
            {
                Log4Net.WriteLog(log4net.Core.Level.Error, ex.Message);
                var result = new { kq = false, day = DateTime.Now.Day };
                return Json(result, JsonRequestBehavior.AllowGet);
            }
        }

    }
}
