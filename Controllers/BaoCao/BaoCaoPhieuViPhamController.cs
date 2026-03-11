using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using BatDongSan.Helper.Utils;
using BatDongSan.Models.NhanSu;
using BatDongSan.Models.PhieuDeNghi;
using BatDongSan.Models.HeThong;
using BatDongSan.Models.DanhMuc;
using System.Text;
using BatDongSan.Utils.Paging;
using BatDongSan.Helper.Common;
using System.Globalization;

namespace BatDongSan.Controllers.PhieuDeNghi
{
    public class BaoCaoPhieuViPhamController : ApplicationController
    {
        LinqPhieuDeNghiDataContext lqPhieuDN = new LinqPhieuDeNghiDataContext();               
        public const string taskIDSystem = "BaoCaoPhieuViPham";//REGWORKVOTE
        public bool? permission;
        //
        // GET: /PhieuCongTac/

        #region Danh sách phiếu vi phạm công tác

        public ActionResult Index(int? page, string searchString, string tuNgay, string denNgay, string trangThai)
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

                Administrator(GetUser().manv);
                BindDataTrangThai(taskIDSystem);
                var userName = GetUser().manv;
                DateTime? fromDate = null;
                DateTime? toDate = null;
                if (!String.IsNullOrEmpty(tuNgay))
                    fromDate = DateTime.ParseExact(tuNgay, "dd/MM/yyyy", CultureInfo.InvariantCulture);
                if (!String.IsNullOrEmpty(denNgay))
                    toDate = DateTime.ParseExact(denNgay, "dd/MM/yyyy", CultureInfo.InvariantCulture);

                ViewBag.isGet = "True";
                return View("Index");
            }
            catch (Exception ex)
            {
                //write log
                Log4Net.WriteLog(log4net.Core.Level.Error, ex.Message);

                return View("error");
            }


        }
        public ActionResult ViewIndex(string qSearch, string tuNgay, string denNgay, string trangThai, int? flagViPham, int _page = 0)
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

                if ((string)Session["congTy"] == "ThuanViet")
                {
                    flagViPham = 0;
                }              

                Administrator(GetUser().manv);
                var userName = GetUser().manv;
                DateTime? fromDate = null;
                DateTime? toDate = null;

                if (!String.IsNullOrEmpty(tuNgay))
                {
                    fromDate = String.IsNullOrEmpty(tuNgay) ? (DateTime?)null : DateTime.ParseExact(tuNgay, "dd/MM/yyyy", CultureInfo.InvariantCulture);
                }
                if (!String.IsNullOrEmpty(denNgay))
                {
                    toDate = String.IsNullOrEmpty(denNgay) ? (DateTime?)null : DateTime.ParseExact(denNgay, "dd/MM/yyyy", CultureInfo.InvariantCulture);
                }

                ViewBag.isGet = "True";


                string maNhanVien = GetUser().manv;
                int page = _page == 0 ? 1 : _page;
                int pIndex = page;

                int total;

                var datas = lqPhieuDN.sp_NS_PhieuDangKyCongTac_Index(fromDate, toDate, userName, null, qSearch, page, ConstantVariable.PAGING_ROWNUMBER_50, flagViPham).ToList();

                if (datas != null && datas.Count() > 0)
                {
                    total = (datas[0].tongSoDong ?? 0);
                }
                else
                {
                    total = 0;
                }

                PagingLoaderController(string.Empty, total, page, string.Empty);

                ViewData["lsDanhSach"] = datas;

                return PartialView("ViewIndex");
            }
            catch (Exception ex)
            {
                //write log
                Log4Net.WriteLog(log4net.Core.Level.Error, ex.Message);

                return View("error");
            }
        }
        #endregion
    }
}
