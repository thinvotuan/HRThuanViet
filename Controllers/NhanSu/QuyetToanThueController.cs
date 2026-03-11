using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.Mvc;
using BatDongSan.Helper.Common;
using BatDongSan.Models.DanhMuc;
using BatDongSan.Models.NhanSu;
namespace BatDongSan.Controllers.NhanSu
{
    public class QuyetToanThueController : ApplicationController
    {
        //
        // GET: /DanhGiaXepLoaiTheoBPCon/
        private LinqNhanSuDataContext hr = new LinqNhanSuDataContext();
        private readonly string MCV = "QuyetToanThue";
        private bool? permission;
        public ActionResult Index()
        {
            #region Role user
            permission = GetPermission(MCV, BangPhanQuyen.QuyenXem);
            if (!permission.HasValue)
                return View("LogIn");
            if (!permission.Value)
                return View("AccessDenied");
            #endregion
            try
            {

                int? NewNam = (DateTime.Now.Year - 1);

                ViewData["yearWorkings"] = new SelectList(GetYearLimits((int)NewNam, 5), NewNam);
                return View();
            }
            catch
            {
                return View("Error");
            }
        }
        public ActionResult LoadIndex(int? nam)
        {
            #region Role user
            permission = GetPermission(MCV, BangPhanQuyen.QuyenXem);
            if (!permission.HasValue)
                return View("LogIn");
            if (!permission.Value)
                return View("AccessDenied");
            #endregion

            try
            {
                var list = hr.sp_NS_QuyetToanThueChiTiet(GetUser().manv, nam).ToList();

                ViewBag.List = list;

                return PartialView("_LoadIndex");
            }
            catch
            {
                return PartialView("Error");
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
    }
}
