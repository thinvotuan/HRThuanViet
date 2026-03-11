using BatDongSan.Helper.Common;
using BatDongSan.Helper.Utils;
using BatDongSan.Models.DanhMuc;
using BatDongSan.Models.PhieuDeNghi;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Web;
using BatDongSan.Utils.Paging;
using System.Web.Mvc;
using System.IO;
using NPOI.HSSF.UserModel;
using NPOI.HSSF.Util;
using NPOI.SS.UserModel;
using NPOI.HSSF.UserModel.Contrib;
using Worldsoft.Mvc.Web.Util;
using System.Data;

namespace BatDongSan.Controllers.PhieuDeNghi
{
    public class ThongKeTiemChungVacXinController : ApplicationController
    {
        LinqPhieuDeNghiDataContext linqPDN = new LinqPhieuDeNghiDataContext();
        public bool? permission;
        public const string taskIDSystem = "ThongKeTiemChungVacX";//REQUESTLEAVE

        private tbl_NS_ThongKeTiemVacXin thongKe;
        private PhieuTiemVacVacXinModel modelTVX;

        //
        // GET: /PhieuKeKhaiYTe/

        #region Danh sách phiếu thống kê tiêm vắc xin

        public ActionResult Index()
        {

            try
            {
                #region Role user
                permission = GetPermission(taskIDSystem, BangPhanQuyen.QuyenXem);
                if (!permission.HasValue)
                    return View("LogIn");
                if (!permission.Value)
                    return View("AccessDenied");
                #endregion
                return View("Index");
            }
            catch (Exception ex)
            {
                return View("error");
            }

        }


        public ActionResult ViewIndex(string searchString, string tuNgay, string denNgay, string trangThaiTiem, string trangThaiNhiemCovid, int _page = 0)
        {
            try
            {

                #region Role user
                permission = GetPermission(taskIDSystem, BangPhanQuyen.QuyenXem);
                if (!permission.HasValue)
                    return PartialView("LogIn");
                if (!permission.Value)
                    return PartialView("AccessDenied");
                #endregion
                AdminNhanSu(GetUser().manv);
                DateTime? fromDate = null;
                DateTime? toDate = null;
                if (!String.IsNullOrEmpty(tuNgay))
                {
                    fromDate = DateTime.ParseExact(tuNgay, "dd/MM/yyyy", CultureInfo.InvariantCulture);
                }
                if (!String.IsNullOrEmpty(denNgay))
                {
                    toDate = DateTime.ParseExact(denNgay, "dd/MM/yyyy", CultureInfo.InvariantCulture);
                }
                string trangThaiTiemMui2 = string.Empty;
                if (trangThaiTiem == "2")
                {
                    trangThaiTiemMui2 = "0";
                }
                else if (trangThaiTiem == "3")
                {
                    trangThaiTiemMui2 = "1";
                }

                var datas = linqPDN.NS_ThongKeTiemVacXin_Index(fromDate, toDate, GetUser().manv, searchString, trangThaiTiem, trangThaiTiemMui2, trangThaiNhiemCovid).ToList();
                ViewData["lsDanhSach"] = datas;
                return PartialView("ViewIndex");
            }
            catch (Exception ex)
            {

                return PartialView("error");
            }

        }
        #endregion

        #region Thêm xóa sửa thông kê tiêm vắc xin
        public ActionResult Create()
        {

            try
            {
                #region Role user
                permission = GetPermission(taskIDSystem, BangPhanQuyen.QuyenThem);
                if (!permission.HasValue)
                    return PartialView("LogIn");
                if (!permission.Value)
                    return PartialView("AccessDenied");
                #endregion
                string flagNS = AdminNhanSu(GetUser().manv);
                string flagQLCH = QLChamCong(GetUser().manv);
                if (flagNS == "true" || flagQLCH == "true")//Thuộc nhóm quản lý
                {
                }
                else//Kiểm tra nhân viên đó đã lập phiếu thông kê tiêm vắc xin hay chưa
                {
                    var flagThongKe = linqPDN.tbl_NS_ThongKeTiemVacXins.Where(d => d.MaNhanVien == GetUser().manv).FirstOrDefault();
                    if (flagThongKe != null)
                    {
                        return RedirectToAction("Edit", new { id = flagThongKe.MaPhieu });
                    }
                }
                ThongTinPhieuThongKe(string.Empty);
                return View(thongKe);
            }
            catch (Exception ex)
            {
                return View("error");
            }
        }

        [HttpPost]
        [ValidateInput(false)]
        public ActionResult Create(FormCollection coll)
        {
            try
            {
                #region Role user
                permission = GetPermission(taskIDSystem, BangPhanQuyen.QuyenThem);
                if (!permission.HasValue)
                    return PartialView("LogIn");
                if (!permission.Value)
                    return PartialView("AccessDenied");
                #endregion
                BindDataToSave(coll, string.Empty);
                linqPDN.tbl_NS_ThongKeTiemVacXins.InsertOnSubmit(thongKe);
                linqPDN.SubmitChanges();
                return RedirectToAction("Edit", new { id = thongKe.MaPhieu });
            }
            catch (Exception ex)
            {
                return View("error");
            }
        }

        public ActionResult Edit(string id)
        {

            try
            {
                #region Role user
                permission = GetPermission(taskIDSystem, BangPhanQuyen.QuyenSua);
                if (!permission.HasValue)
                    return PartialView("LogIn");
                if (!permission.Value)
                    return PartialView("AccessDenied");
                #endregion
                string flagNS = AdminNhanSu(GetUser().manv);
                string flagQLCH = QLChamCong(GetUser().manv);
                if (flagNS == "true" || flagQLCH == "true")//Thuộc nhóm quản lý
                {
                }
                else//Kiểm tra nhân viên đó đã lập phiếu thông kê tiêm vắc xin hay chưa
                {
                    var flagThongKe = linqPDN.tbl_NS_ThongKeTiemVacXins.Where(d => d.MaNhanVien == id).FirstOrDefault();
                    if (flagThongKe == null)
                    {
                        return RedirectToAction("Index");
                    }
                }

                ThongTinPhieuThongKe(id);
                return View(thongKe);
            }
            catch (Exception ex)
            {
                return View("error");
            }

        }

        [HttpPost]
        [ValidateInput(false)]
        public ActionResult Edit(FormCollection coll)
        {
            try
            {
                #region Role user
                permission = GetPermission(taskIDSystem, BangPhanQuyen.QuyenSua);
                if (!permission.HasValue)
                    return PartialView("LogIn");
                if (!permission.Value)
                    return PartialView("AccessDenied");
                #endregion
                BindDataToSave(coll, coll.Get("MaNhanVien"));
                linqPDN.SubmitChanges();
                return RedirectToAction("Edit", new { id = thongKe.MaNhanVien });
            }
            catch (Exception ex)
            {
                return View("error");
            }
        }

        [HttpPost]
        public ActionResult Delete(string id)
        {

            try
            {
                #region Role user
                permission = GetPermission(taskIDSystem, BangPhanQuyen.QuyenXoa);
                if (!permission.HasValue)
                    return View("LogIn");
                if (!permission.Value)
                    return View("AccessDenied");
                #endregion

                var delPhieu = linqPDN.tbl_NS_ThongKeTiemVacXins.Where(d => d.MaPhieu == id).FirstOrDefault();
                linqPDN.tbl_NS_ThongKeTiemVacXins.DeleteOnSubmit(delPhieu);
                linqPDN.SubmitChanges();
                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                //write log
                Log4Net.WriteLog(log4net.Core.Level.Error, ex.Message);

                return View("error");
            }

        }
        #endregion

        #region Thông tin phiếu thông kế tiêm vắc xin
        public void ThongTinPhieuThongKe(string maPhieu)
        {
            if (string.IsNullOrEmpty(maPhieu))
            {
                thongKe = new tbl_NS_ThongKeTiemVacXin();
                thongKe.NgayLap = DateTime.Now;
                thongKe.MaPhieu = GenerateUtil.CheckLetter("TKTVX", GetMax());
                thongKe.NguoiLap = GetUser().manv;
                thongKe.MaNhanVien = GetUser().manv;
                modelTVX = new PhieuTiemVacVacXinModel();
                modelTVX.TenNhanVienKK = HoVaTen(GetUser().manv);

            }
            else
            {
                thongKe = linqPDN.tbl_NS_ThongKeTiemVacXins.Where(d => d.MaNhanVien == maPhieu).FirstOrDefault();
                modelTVX = new PhieuTiemVacVacXinModel();
                modelTVX.TenNhanVienKK = HoVaTen(thongKe.MaNhanVien);
            }
            ViewBag.TiemVacXin = modelTVX;
        }

        public void BindDataToSave(FormCollection col, string maPhieu)
        {
            if (string.IsNullOrEmpty(maPhieu))
            {
                thongKe = new tbl_NS_ThongKeTiemVacXin();
                thongKe.MaPhieu = GenerateUtil.CheckLetter("TKTVX", GetMax());
                thongKe.NgayLap = DateTime.Now;
                thongKe.NguoiLap = GetUser().manv;
                thongKe.MaNhanVien = col.Get("MaNhanVien");
                thongKe.LanCapNhat = 0;
            }
            else
            {
                thongKe = linqPDN.tbl_NS_ThongKeTiemVacXins.Where(d => d.MaNhanVien == maPhieu).FirstOrDefault();
                thongKe.LanCapNhat = (thongKe.LanCapNhat ?? 0) + 1;
            }
            thongKe.GhiChu = col.Get("GhiChu");
            thongKe.TrangThaiTiemMui1 = col.Get("TrangThaiTiemMui1") == "True" ? true : false;
            if (thongKe.TrangThaiTiemMui1 == true)//Đã tiêm mũi 1
            {
                thongKe.LoaiVacXinMui1 = col.Get("LoaiVacXinMui1");
                thongKe.NgayTiemMui1 = col.Get("NgayTiemMui1");
                //String.IsNullOrEmpty(col.Get("NgayTiemMui1")) ? (DateTime?)null : DateTime.ParseExact(col.Get("NgayTiemMui1"), "dd/MM/yyyy", CultureInfo.InvariantCulture);
                thongKe.DaCoThongTinTrenSSKDTMui1 = col.Get("DaCoThongTinTrenSSKDTMui1") == "True" ? true : false;
                thongKe.CoGiayXacNhanMui1NhungChuaCoSSKDT = col.Get("CoGiayXacNhanMui1NhungChuaCoSSKDT") == "True" ? true : false;
                thongKe.KhongCoGiayXacNhanTiemChungVaKhongCoSSKDT1 = col.Get("KhongCoGiayXacNhanTiemChungVaKhongCoSSKDT1") == "True" ? true : false;
                thongKe.TrangThaiTiemMui2 = col.Get("TrangThaiTiemMui2") == "True" ? true : false;
                if (thongKe.TrangThaiTiemMui2 == true)//Đã tiêm mũi 2
                {
                    thongKe.LoaiVacXinMui2 = col.Get("LoaiVacXinMui2");
                    thongKe.NgayTiemMui2 = col.Get("NgayTiemMui2");
                    //String.IsNullOrEmpty(col.Get("NgayTiemMui2")) ? (DateTime?)null : DateTime.ParseExact(col.Get("NgayTiemMui2"), "dd/MM/yyyy", CultureInfo.InvariantCulture);
                    thongKe.DaCoThongTinTrenSSKDTMui2 = col.Get("DaCoThongTinTrenSSKDTMui2") == "True" ? true : false;
                    thongKe.CoGiayXacNhanMui1NhungChuaCoSSKDT2 = col.Get("CoGiayXacNhanMui1NhungChuaCoSSKDT2") == "True" ? true : false;
                    thongKe.KhongCoGiayXacNhanTiemChungVaKhongCoSSKDT2 = col.Get("KhongCoGiayXacNhanTiemChungVaKhongCoSSKDT2") == "True" ? true : false;
                }
                else//Chưa tiêm mũi 2
                {
                    thongKe.LoaiVacXinMui2 = null;
                    thongKe.NgayTiemMui2 = null;
                    thongKe.DaCoThongTinTrenSSKDTMui2 = null;
                    thongKe.CoGiayXacNhanMui1NhungChuaCoSSKDT2 = null;
                    thongKe.KhongCoGiayXacNhanTiemChungVaKhongCoSSKDT2 = null;
                }
            }
            else//Chưa tiêm mũi 1
            {
                thongKe.LoaiVacXinMui1 = null;
                thongKe.NgayTiemMui1 = null;
                thongKe.DaCoThongTinTrenSSKDTMui1 = null;
                thongKe.CoGiayXacNhanMui1NhungChuaCoSSKDT = null;
                thongKe.KhongCoGiayXacNhanTiemChungVaKhongCoSSKDT1 = null;

                thongKe.LoaiVacXinMui2 = null;
                thongKe.NgayTiemMui2 = null;
                thongKe.DaCoThongTinTrenSSKDTMui2 = null;
                thongKe.CoGiayXacNhanMui1NhungChuaCoSSKDT2 = null;
                thongKe.KhongCoGiayXacNhanTiemChungVaKhongCoSSKDT2 = null;
            }
            thongKe.TrangThaiChuaNhiemCovid = col.Get("TrangThaiChuaNhiemCovid") == "True" ? true : false;
            if (thongKe.TrangThaiChuaNhiemCovid == false)
            {
                thongKe.TrangThaiDangDieuTri = col.Get("TrangThaiDangDieuTri") == "True" ? true : false;
                thongKe.TrangThaiDaKhoiBenhCoGiayXacNhanCQYT = col.Get("TrangThaiDaKhoiBenhCoGiayXacNhanCQYT") == "True" ? true : false;

            }
            else
            {
                thongKe.TrangThaiDangDieuTri = null;
                thongKe.TrangThaiDaKhoiBenhCoGiayXacNhanCQYT = null;
            }
            thongKe.DaGuiCapNhatThongTin = col.Get("DaGuiCapNhatThongTin") == "True" ? true : false;
            thongKe.KhongBitCachCapNhatThongTin = col.Get("KhongBitCachCapNhatThongTin") == "True" ? true : false;
        }

        public string GetMax()
        {
            return linqPDN.tbl_NS_ThongKeTiemVacXins.OrderByDescending(d => d.NguoiLap).Select(d => d.MaPhieu).FirstOrDefault();
        }
        #endregion


        #region Xuất excel
        public void XuatFileThongKeCovid(string searchString, string tuNgay, string denNgay, string trangThaiTiem, string trangThaiNhiemCovid)
        {
            var filename = "";
            var virtualPath = HttpRuntime.AppDomainAppVirtualPath;
            var fileStream = new FileStream(System.Web.HttpContext.Current.Server.MapPath(virtualPath + @"\Content\Report\ReportTemplate.xls"), FileMode.Open, FileAccess.Read);

            var workbook = new HSSFWorkbook(fileStream, true);
            filename += "KhaoSatThongKeTiemChungCovid.xls";

            DateTime? fromDate = null;
            DateTime? toDate = null;
            if (!String.IsNullOrEmpty(tuNgay))
            {
                fromDate = DateTime.ParseExact(tuNgay, "dd/MM/yyyy", CultureInfo.InvariantCulture);
            }
            if (!String.IsNullOrEmpty(denNgay))
            {
                toDate = DateTime.ParseExact(denNgay, "dd/MM/yyyy", CultureInfo.InvariantCulture);
            }

            var sheet = workbook.GetSheet("danhsachnhanvien");

            /*style title start*/
            //tạo font cho các title
            //font tiêu đề 
            HSSFFont hFontTieuDe = (HSSFFont)workbook.CreateFont();
            hFontTieuDe.FontHeightInPoints = 18;
            hFontTieuDe.Boldweight = 100 * 10;
            hFontTieuDe.FontName = "Times New Roman";
            hFontTieuDe.Color = HSSFColor.BLUE.index;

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


            Row rowC = null;
            //Khai báo row đầu tiên
            int firstRowNumber = 1;

            string rowtitle = "KHẢO SÁT THÔNG KÊ TIÊM CHỦNG COVID-19";
            var titleCell = HSSFCellUtil.CreateCell(sheet.CreateRow(firstRowNumber), 6, rowtitle.ToUpper());
            titleCell.CellStyle = styleTitle;

            ++firstRowNumber;

            var list1 = new List<string>();
            list1.Add("STT");
            list1.Add("Mã nhân viên");
            list1.Add("Tên nhân viên");
            list1.Add("Phòng ban / Công trình");
            list1.Add("Chưa tiêm vắc xin mũi 1");
            list1.Add("Loại tiêm mũi 1");
            list1.Add("Đã có thông tin tiêm chủng trên Cổng thông tin tiêm chủng covid-19/ Sổ sức khỏe điện tử Mũi 1");
            list1.Add("Có giấy xác nhận tiêm chủng (bản cứng/ảnh chụp) nhưng chưa được cập nhật thông tin trên hệ thống tiêm chủng Mũi 1");
            list1.Add("Không có giấy xác nhận tiêm chủng và không có thông tin trên hệ thống tiêm chủng Mũi 1");
            list1.Add("Chưa tiêm vắc xin mũi 2");
            list1.Add("Loại tiêm mũi 2");
            list1.Add("Đã có thông tin tiêm chủng trên Cổng thông tin tiêm chủng covid-19/ Sổ sức khỏe điện tử Mũi 2");
            list1.Add("Có giấy xác nhận tiêm chủng (bản cứng/ảnh chụp) nhưng chưa được cập nhật thông tin trên hệ thống tiêm chủng Mũi 2");
            list1.Add("Không có giấy xác nhận tiêm chủng và không có thông tin trên hệ thống tiêm chủng Mũi 2");
            list1.Add("Chưa nhiễm Covid-19");
            list1.Add("Đang điều trị");
            list1.Add("Đã khỏi bệnh và có giấy xác nhận của cơ quan y tế");
            list1.Add("Đã gởi thông tin cập nhật");
            list1.Add("Không biết cách cập nhật thông tin");
            //Start row 13
            var headerRow = sheet.CreateRow(2);
            ReportHelperExcel.CreateHeaderRow(headerRow, 0, styleheadedColumnTable, list1);


            var idRowStart = 3;
            string trangThaiTiemMui2 = string.Empty;
            if (trangThaiTiem == "2")
            {
                trangThaiTiemMui2 = "0";
            }
            else if (trangThaiTiem == "3")
            {
                trangThaiTiemMui2 = "1";
            }

            var datas = linqPDN.NS_ThongKeTiemVacXin_Index(fromDate, toDate, GetUser().manv, searchString, trangThaiTiem, trangThaiTiemMui2, trangThaiNhiemCovid).ToList();
            //#region
            if (datas != null && datas.Count > 0)
            {
                var stt = 0;
                int dem = 0;
                foreach (var item in datas)
                {
                    string tenPhongBa = linqPDN.GetTable<BatDongSan.Models.NhanSu.vw_NS_DanhSachNhanVienTheoPhongBan>().Where(d => d.maNhanVien == item.MaNhanVien).Select(d => d.tenPhongBan).FirstOrDefault() ?? string.Empty;
                    dem = 0;

                    idRowStart++;
                    rowC = sheet.CreateRow(idRowStart);
                    ReportHelperExcel.SetAlignment(rowC, dem++, (++stt).ToString(), hStyleConCenter);
                    ReportHelperExcel.SetAlignment(rowC, dem++, item.MaNhanVien, hStyleConLeft);
                    ReportHelperExcel.SetAlignment(rowC, dem++, (item.tenNhanVien), hStyleConLeft);
                    ReportHelperExcel.SetAlignment(rowC, dem++, (tenPhongBa), hStyleConLeft);
                    ReportHelperExcel.SetAlignment(rowC, dem++, item.TrangThaiTiemMui1 == true ? string.Empty : "X", hStyleConCenter);
                    ReportHelperExcel.SetAlignment(rowC, dem++, item.LoaiVacXinMui1, hStyleConLeft);
                    ReportHelperExcel.SetAlignment(rowC, dem++, item.DaCoThongTinTrenSSKDTMui1 == true ? "X" : string.Empty, hStyleConCenter);
                    ReportHelperExcel.SetAlignment(rowC, dem++, item.CoGiayXacNhanMui1NhungChuaCoSSKDT == true ? "X" : string.Empty, hStyleConCenter);
                    ReportHelperExcel.SetAlignment(rowC, dem++, item.KhongCoGiayXacNhanTiemChungVaKhongCoSSKDT1 == true ? "X" : string.Empty, hStyleConCenter);

                    ReportHelperExcel.SetAlignment(rowC, dem++, item.TrangThaiTiemMui2 == true ? string.Empty : "X", hStyleConCenter);
                    ReportHelperExcel.SetAlignment(rowC, dem++, item.LoaiVacXinMui2, hStyleConLeft);
                    ReportHelperExcel.SetAlignment(rowC, dem++, item.DaCoThongTinTrenSSKDTMui2 == true ? "X" : string.Empty, hStyleConCenter);
                    ReportHelperExcel.SetAlignment(rowC, dem++, item.CoGiayXacNhanMui1NhungChuaCoSSKDT2 == true ? "X" : string.Empty, hStyleConCenter);
                    ReportHelperExcel.SetAlignment(rowC, dem++, item.KhongCoGiayXacNhanTiemChungVaKhongCoSSKDT2 == true ? "X" : string.Empty, hStyleConCenter);

                    ReportHelperExcel.SetAlignment(rowC, dem++, item.TrangThaiChuaNhiemCovid == true ? string.Empty : "X", hStyleConCenter);
                    ReportHelperExcel.SetAlignment(rowC, dem++, item.TrangThaiDangDieuTri == true ? string.Empty : "X", hStyleConCenter);
                    ReportHelperExcel.SetAlignment(rowC, dem++, item.TrangThaiDaKhoiBenhCoGiayXacNhanCQYT == true ? "X" : string.Empty, hStyleConCenter);
                    ReportHelperExcel.SetAlignment(rowC, dem++, item.DaGuiCapNhatThongTin == true ? "X" : string.Empty, hStyleConCenter);
                    ReportHelperExcel.SetAlignment(rowC, dem++, item.KhongBitCachCapNhatThongTin == true ? "X" : string.Empty, hStyleConCenter);

                }

                sheet.SetColumnWidth(0, 5 * 250);
                sheet.SetColumnWidth(1, 15 * 270);
                sheet.SetColumnWidth(2, 20 * 250);
                sheet.SetColumnWidth(3, 25 * 210);
                sheet.SetColumnWidth(4, 30 * 210);
                sheet.SetColumnWidth(5, 30 * 210);
                sheet.SetColumnWidth(6, 30 * 210);
                sheet.SetColumnWidth(7, 30 * 210);
                sheet.SetColumnWidth(8, 30 * 210);
                sheet.SetColumnWidth(9, 30 * 210);
                sheet.SetColumnWidth(10, 30 * 210);
                sheet.SetColumnWidth(11, 30 * 210);
                sheet.SetColumnWidth(12, 30 * 210);
                sheet.SetColumnWidth(13, 30 * 210);
                sheet.SetColumnWidth(14, 30 * 210);
                sheet.SetColumnWidth(15, 30 * 210);
                sheet.SetColumnWidth(16, 30 * 210);
                sheet.SetColumnWidth(17, 30 * 210);
                sheet.SetColumnWidth(18, 30 * 210);

            }
            else
            {

                sheet.SetColumnWidth(0, 5 * 250);
                sheet.SetColumnWidth(1, 15 * 270);
                sheet.SetColumnWidth(2, 20 * 250);
                sheet.SetColumnWidth(3, 25 * 210);
                sheet.SetColumnWidth(4, 30 * 210);
                sheet.SetColumnWidth(5, 30 * 210);
                sheet.SetColumnWidth(6, 30 * 210);
                sheet.SetColumnWidth(7, 30 * 210);
                sheet.SetColumnWidth(8, 30 * 210);
                sheet.SetColumnWidth(9, 30 * 210);
                sheet.SetColumnWidth(10, 20 * 210);
                sheet.SetColumnWidth(11, 15 * 210);
                sheet.SetColumnWidth(12, 15 * 210);
                sheet.SetColumnWidth(13, 15 * 210);
                sheet.SetColumnWidth(14, 15 * 210);
                sheet.SetColumnWidth(15, 30 * 210);
                sheet.SetColumnWidth(16, 15 * 210);
                sheet.SetColumnWidth(17, 15 * 210);
                sheet.SetColumnWidth(18, 15 * 210);


            }

            var stream = new MemoryStream();
            workbook.Write(stream);

            Response.ContentType = "application/vnd.ms-excel";
            Response.AddHeader("Content-Disposition", string.Format("attachment;filename={0}", filename));
            Response.Clear();

            Response.BinaryWrite(stream.GetBuffer());
            Response.End();

        }
        #endregion

        #region Import file excel danh sách tiêm chủng vắc xin

        public FileResult DownloadImportFile()
        {
            string savedFileName = Path.Combine("/UploadFiles/Template/", "KhaoSatThongKeTiemChungCovid.xlsx");
            return File(savedFileName, "multipart/form-data", "KhaoSatThongKeTiemChungCovid.xlsx");
        }

        public ActionResult ImportExcelData(string excelPath)
        {
            int i = 1;
            try
            {

                string[] supportedFiles = { ".xlsx", ".xls" };
                HttpPostedFileBase File;
                File = Request.Files[0];
                if (File.ContentLength > 0)
                {
                    string extension = Path.GetExtension(File.FileName);
                    bool exist = Array.Exists(supportedFiles, element => element == extension);
                    if (exist == false)
                    {
                        return Json(new { success = false });
                    }
                    else
                    {
                        var date = DateTime.Now.ToString("yyyyMMdd-HHMMss");
                        string savedLocation = "/UploadFiles/NhanVien/";
                        Directory.CreateDirectory(savedLocation);
                        var filePath = Server.MapPath(savedLocation);
                        string fileName = date.ToString() + File.FileName;
                        string savedFileName = Path.Combine(filePath, fileName);
                        File.SaveAs(savedFileName);

                        ExcelDataProcessing excelDataProcessor = new ExcelDataProcessing(savedFileName);
                        DataTable dt = excelDataProcessor.GetDataTableWorkSheet("Sheet1");
                        List<tbl_NS_ThongKeTiemVacXin> listTK = new List<tbl_NS_ThongKeTiemVacXin>();
                        tbl_NS_ThongKeTiemVacXin cc;

                        foreach (DataRow row in dt.Rows)
                        {
                            if (!String.IsNullOrEmpty(row["MaNhanVien"].ToString()))
                            {

                                CultureInfo culture = new CultureInfo("en-US");
                                var thongTin = linqPDN.tbl_NS_ThongKeTiemVacXins.Where(d => d.MaNhanVien.Trim().ToLower() == row["MaNhanVien"].ToString().Trim().ToLower()).FirstOrDefault();

                                if (thongTin == null)
                                {
                                    var nhanVien = linqPDN.GetTable<BatDongSan.Models.NhanSu.tbl_NS_NhanVien>().Where(d => d.maNhanVien.Trim().ToLower() == row["MaNhanVien"].ToString().Trim().ToLower() && (d.trangThai ?? 0) == 0).FirstOrDefault();
                                    if (nhanVien != null)
                                    {
                                        cc = new tbl_NS_ThongKeTiemVacXin();
                                        cc.TrangThaiTiemMui1 = row["ChuaTiemVacXinMui1"].ToString().ToLower() == "X".ToLower() ? false : true;
                                        cc.MaNhanVien = nhanVien.maNhanVien;
                                        cc.NgayLap = DateTime.Now;
                                        cc.NguoiLap = GetUser().manv;
                                        if (cc.TrangThaiTiemMui1 == true)
                                        {
                                            string AstrZeneca = row["AstrZeneca1"].ToString().ToLower();
                                            string Moderna = row["Moderna1"].ToString().ToLower();
                                            string Pfizer = row["Pfizer1"].ToString().ToLower();
                                            string VeroCell = row["VeroCell1"].ToString().ToLower();
                                            if (AstrZeneca == "X".ToLower())
                                            {
                                                cc.LoaiVacXinMui1 = "AstraZeneca";
                                            }
                                            else if (Moderna == "X".ToLower())
                                            {
                                                cc.LoaiVacXinMui1 = "Moderna";
                                            }
                                            else if (Pfizer == "X".ToLower())
                                            {
                                                cc.LoaiVacXinMui1 = "Pfizer";
                                            }
                                            else if (VeroCell == "X".ToLower())
                                            {
                                                cc.LoaiVacXinMui1 = "VeroCell";
                                            }
                                            string thoiGianChamCong1 = row["NgayTiemMui1"].ToString().Trim();
                                            cc.NgayTiemMui1 = thoiGianChamCong1;
                                            //if (!string.IsNullOrEmpty(thoiGianChamCong1))
                                            //{
                                            //    try
                                            //    {
                                            //        System.Globalization.CultureInfo cti = new System.Globalization.CultureInfo("vi-VN");
                                            //        DateTime date1 = DateTime.Parse(thoiGianChamCong1, cti, DateTimeStyles.None);
                                            //        cc.NgayTiemMui1 = date1;
                                            //    }
                                            //    catch
                                            //    {
                                            //        cc.NgayTiemMui1 = ConvertDatetimeApp(thoiGianChamCong1);
                                            //    }
                                            //}
                                            //else
                                            //{
                                            //    cc.NgayTiemMui1 = null;
                                            //}

                                            cc.DaCoThongTinTrenSSKDTMui1 = row["DaCoThongTinMui1"].ToString().ToLower() == "X".ToLower() ? true : false;
                                            cc.CoGiayXacNhanMui1NhungChuaCoSSKDT = row["CoGiayXacNhanMui1"].ToString().ToLower() == "X".ToLower() ? true : false;
                                            cc.KhongCoGiayXacNhanTiemChungVaKhongCoSSKDT1 = row["KhongCoGiayXacNhanMui1"].ToString().ToLower() == "X" ? true : false;
                                            cc.TrangThaiTiemMui2 = row["ChuaTiemVacXinMui2"].ToString().ToLower() == "X".ToLower() ? false : true;
                                            if (cc.TrangThaiTiemMui2 == true)
                                            {
                                                AstrZeneca = row["AstraZeneca2"].ToString().ToLower();
                                                Moderna = row["Moderna2"].ToString().ToLower();
                                                Pfizer = row["Pfizer2"].ToString().ToLower();
                                                VeroCell = row["VeroCell2"].ToString().ToLower();
                                                if (AstrZeneca == "X".ToLower())
                                                {
                                                    cc.LoaiVacXinMui2 = "AstraZeneca";
                                                }
                                                else if (Moderna == "X".ToLower())
                                                {
                                                    cc.LoaiVacXinMui2 = "Moderna";
                                                }
                                                else if (Pfizer == "X".ToLower())
                                                {
                                                    cc.LoaiVacXinMui2 = "Pfizer";
                                                }
                                                else if (VeroCell == "X".ToLower())
                                                {
                                                    cc.LoaiVacXinMui2 = "VeroCell";
                                                }
                                                string thoiGianChamCong2 = row["NgayTiemMui2"].ToString().Trim();
                                                cc.NgayTiemMui2 = thoiGianChamCong2;
                                                //if (!string.IsNullOrEmpty(thoiGianChamCong2))
                                                //{
                                                //    try
                                                //    {
                                                //        System.Globalization.CultureInfo cti = new System.Globalization.CultureInfo("vi-VN");
                                                //        DateTime date1 = DateTime.Parse(thoiGianChamCong1, cti, DateTimeStyles.None);
                                                //        cc.NgayTiemMui2 = date1;
                                                //    }
                                                //    catch
                                                //    {
                                                //        cc.NgayTiemMui2 = ConvertDatetimeApp(thoiGianChamCong1);
                                                //    }
                                                //}
                                                //else
                                                //{
                                                //    cc.NgayTiemMui2 = null;
                                                //}
                                                cc.DaCoThongTinTrenSSKDTMui2 = row["DaCoThongTinMui2"].ToString().ToLower() == "X".ToLower() ? true : false;
                                                cc.CoGiayXacNhanMui1NhungChuaCoSSKDT2 = row["CoGiayXacNhanMui2"].ToString().ToLower() == "X".ToLower() ? true : false;
                                                cc.KhongCoGiayXacNhanTiemChungVaKhongCoSSKDT2 = row["KhongCoGiayXacNhanMui2"].ToString().ToLower() == "X".ToLower() ? true : false;
                                            }
                                            else
                                            {
                                                cc.LoaiVacXinMui2 = null;
                                                cc.NgayTiemMui2 = null;
                                                cc.DaCoThongTinTrenSSKDTMui2 = null;
                                                cc.CoGiayXacNhanMui1NhungChuaCoSSKDT2 = null;
                                                cc.KhongCoGiayXacNhanTiemChungVaKhongCoSSKDT2 = null;
                                            }
                                        }
                                        else
                                        {
                                            cc.LoaiVacXinMui1 = null;
                                            cc.NgayTiemMui1 = null;
                                            cc.DaCoThongTinTrenSSKDTMui1 = null;
                                            cc.CoGiayXacNhanMui1NhungChuaCoSSKDT = null;
                                            cc.KhongCoGiayXacNhanTiemChungVaKhongCoSSKDT1 = null;

                                            cc.LoaiVacXinMui2 = null;
                                            cc.NgayTiemMui2 = null;
                                            cc.DaCoThongTinTrenSSKDTMui2 = null;
                                            cc.CoGiayXacNhanMui1NhungChuaCoSSKDT2 = null;
                                            cc.KhongCoGiayXacNhanTiemChungVaKhongCoSSKDT2 = null;
                                        }
                                        cc.TrangThaiChuaNhiemCovid = row["ChuaNhiemCovid"].ToString().ToLower() == "X".ToLower() ? true : false;
                                        if (cc.TrangThaiChuaNhiemCovid == false)
                                        {
                                            cc.TrangThaiDangDieuTri = row["DangDieuTri"].ToString().ToLower() == "X".ToLower() ? true : false;
                                            cc.TrangThaiDaKhoiBenhCoGiayXacNhanCQYT = row["DaKhoiBenh"].ToString().ToLower() == "X".ToLower() ? true : false;
                                        }
                                        else
                                        {
                                            cc.TrangThaiDangDieuTri = null;
                                            cc.TrangThaiDaKhoiBenhCoGiayXacNhanCQYT = null;
                                        }
                                        cc.DaGuiCapNhatThongTin = row["DaGuiThongTinCapNhat"].ToString().ToLower() == "X".ToLower() ? true : false;
                                        cc.KhongBitCachCapNhatThongTin = row["ChuaCapNhat"].ToString().ToLower() == "X".ToLower() ? true : false;
                                        cc.GhiChu = row["GhiChu"].ToString();
                                        listTK.Add(cc);
                                    }
                                }

                            }
                            i++;
                        }
                        linqPDN.tbl_NS_ThongKeTiemVacXins.InsertAllOnSubmit(listTK);
                        linqPDN.SubmitChanges();
                        System.IO.File.Delete(Server.MapPath("/UploadFiles/NhanVien/" + fileName));
                    }
                }
                SaveActiveHistory("Import danh sách nhân viên");
                return Json(new { success = true });
            }
            catch (Exception ex)
            {
                int error = i;
                return View();
            }
        }

        #region Hàm convert datetime
        public DateTime ConvertDatetimeApp(string giaTri)
        {
            string[] formats = {
                                   
                         //ngày tháng năm
                         "d/M/yyyy h:mm:ss tt", "d/M/yyyy h:mm tt", 
                         "dd/MM/yyyy hh:mm:ss","dd/MM/yyyy hh:mm:ss tt",
                         "d/M/yyyy h:mm:ss", "dd/MM/yyyy h:mm:ss tt","dd/MM/yyyy h:mm:ss",
                         "d/M/yyyy hh:mm tt", "d/M/yyyy hh tt", 
                         "d/M/yyyy h:mm", "d/M/yyyy h:mm", 
                         "dd/MM/yyyy hh:mm", "dd/M/yyyy hh:mm",

                         "d-M-yyyy h:mm:ss tt", "d-M-yyyy h:mm tt", 
                         "dd-MM-yyyy hh:mm:ss","dd-MM-yyyy hh:mm:ss tt",
                         "d-M-yyyy h:mm:ss", "dd-MM/yyyy h:mm:ss tt","dd-MM-yyyy h:mm:ss",
                         "d-M-yyyy hh:mm tt", "d-M-yyyy hh tt", 
                         "d-M-yyyy h:mm", "d-M-yyyy h:mm", 
                         "dd-MM-yyyy hh:mm", "dd-MM-yyyy hh:mm",
                                   //tháng ngày năm
                         "M/d/yyyy h:mm:ss tt", "M/d/yyyy h:mm tt", 
                         "MM/dd/yyyy hh:mm:ss","MM/dd/yyyy hh:mm:ss tt",
                         "M/d/yyyy h:mm:ss", "MM/dd/yyyy h:mm:ss tt","MM/dd/yyyy h:mm:ss",
                         "M/d/yyyy hh:mm tt", "M/d/yyyy hh tt", 
                         "M/d/yyyy h:mm", "M/d/yyyy h:mm", 
                         "MM/dd/yyyy hh:mm", "M/dd/yyyy hh:mm",

                         "M-d-yyyy h:mm:ss tt", "M-d-yyyy h:mm tt", 
                         "MM-dd-yyyy hh:mm:ss","MM-dd-yyyy hh:mm:ss tt",
                         "M-d-yyyy h:mm:ss", "MM-dd/yyyy h:mm:ss tt","MM-dd-yyyy h:mm:ss",
                         "M-d-yyyy hh:mm tt", "M-d-yyyy hh tt", 
                         "M-d-yyyy h:mm", "M-d-yyyy h:mm", 
                         "MM-dd-yyyy hh:mm", "M-dd-yyyy hh:mm"
                          };
            return DateTime.ParseExact(giaTri, formats, CultureInfo.InvariantCulture, DateTimeStyles.AssumeLocal);
        }
        #endregion
        #endregion

        //#region Đổ dữ liệu vào thống kê tiêm vắn xin
        //public void InsertThongKeTimVacXin()
        //{
        //    try
        //    {
        //        var lisTK = linqPDN.ThongKeTiemVacXins.ToList();
        //        List<tbl_NS_ThongKeTiemVacXin> insertList = new List<tbl_NS_ThongKeTiemVacXin>();
        //        tbl_NS_ThongKeTiemVacXin cc;
        //        foreach (var itemm in lisTK)
        //        {
        //            var thongKe = linqPDN.tbl_NS_ThongKeTiemVacXins.Where(d => d.MaNhanVien.Trim().ToLower() == itemm.MaNhanVien.Trim().ToLower()).FirstOrDefault();
        //            var nhanVien = linqPDN.GetTable<BatDongSan.Models.NhanSu.tbl_NS_NhanVien>().Where(d => d.maNhanVien.Trim().ToLower() == itemm.MaNhanVien.Trim().ToLower() && (d.trangThai ?? 0) == 0).FirstOrDefault();
        //            if (nhanVien != null && thongKe == null)
        //            {
        //                cc = new tbl_NS_ThongKeTiemVacXin();
        //                cc.NgayLap = DateTime.Now;
        //                cc.NguoiLap = GetUser().manv;
        //                cc.NgayLap = DateTime.Now;
        //                cc.TrangThaiTiemMui1=itemm.ChuaTiemVacXinMui1______
        //                insertList.Add(cc);
        //            }
        //        }
        //        linqPDN.tbl_NS_ThongKeTiemVacXins.InsertAllOnSubmit(insertList);
        //        linqPDN.SubmitChanges();
        //    }
        //    catch
        //    {
        //    }
        //}
        //#endregion
    }
}
