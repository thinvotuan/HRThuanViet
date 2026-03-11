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

namespace BatDongSan.Controllers.BaoCao
{
    public class BaoCaoTongHopController : ApplicationController
    {
        private LinqNhanSuDataContext context = new LinqNhanSuDataContext();
        private readonly string MCV = "BaoCaoTongHop";
        private bool? permission;
        //
        // GET: /BaoCaoNhanSu/

        public ActionResult Index()
        {
            return View();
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

        }


        public ActionResult BieuDoTongSoNV()
        {
            try
            {
                #region Role user
                permission = GetPermission("BaoCaoTongHop", BangPhanQuyen.QuyenXem);
                if (!permission.HasValue)
                    return View("LogIn");
                if (!permission.Value)
                    return View("AccessDenied");
                #endregion

                return PartialView("_BieuDoTongSoNV");
            }
            catch (Exception ex)
            {
                //write log
                Log4Net.WriteLog(log4net.Core.Level.Error, ex.Message);
                return PartialView("error");
            }
        }


        public ActionResult GetListBieuDoTongSoNV()
        {
            try
            {
                #region Role user
                permission = GetPermission("BaoCaoTongHop", BangPhanQuyen.QuyenXem);
                if (!permission.HasValue)
                    return View("LogIn");
                if (!permission.Value)
                    return View("AccessDenied");
                #endregion

                var list = context.sp_BC_NS_TongHop_TongSoNhanVien().ToList();
                var listThang = context.sp_BC_NS_TongHop_TuyenMoiNghiViec(1).ToList();
                var listNam = context.sp_BC_NS_TongHop_TuyenMoiNghiViec(0).ToList();

                if (list.Count == 0)
                {
                    list = null;
                }
                var result = new { list = list, listThang = listThang, listNam = listNam };
                return Json(result, JsonRequestBehavior.AllowGet);

            }
            catch (Exception ex)
            {
                //write log
                Log4Net.WriteLog(log4net.Core.Level.Error, ex.Message);
                return Json(null);
            }
        }


        public ActionResult BieuDoTuyenMoiNghiViec()
        {
            try
            {
                #region Role user
                permission = GetPermission("BaoCaoTongHop", BangPhanQuyen.QuyenXem);
                if (!permission.HasValue)
                    return View("LogIn");
                if (!permission.Value)
                    return View("AccessDenied");
                #endregion

                return PartialView("_BieuDoTuyenMoiNghiViec");
            }
            catch (Exception ex)
            {
                //write log
                Log4Net.WriteLog(log4net.Core.Level.Error, ex.Message);
                return PartialView("error");
            }
        }
        public ActionResult GetListBieuDoTuyenMoiNghiViec(int? thang)
        {
            try
            {
                #region Role user
                permission = GetPermission("BaoCaoTongHop", BangPhanQuyen.QuyenXem);
                if (!permission.HasValue)
                    return View("LogIn");
                if (!permission.Value)
                    return View("AccessDenied");
                #endregion

                var list = context.sp_BC_NS_TongHop_TuyenMoiNghiViec(thang).ToList();

                if (list.Count == 0)
                {
                    list = null;
                }
                var result = new { list = list };
                return Json(result, JsonRequestBehavior.AllowGet);

            }
            catch (Exception ex)
            {
                //write log
                Log4Net.WriteLog(log4net.Core.Level.Error, ex.Message);
                return Json(null);
            }
        }
        public ActionResult BieuDoLuong()
        {
            try
            {
                #region Role user
                permission = GetPermission("BaoCaoTongHop", BangPhanQuyen.QuyenXem);
                if (!permission.HasValue)
                    return View("LogIn");
                if (!permission.Value)
                    return View("AccessDenied");
                #endregion

                return PartialView("_BieuDoLuong");
            }
            catch (Exception ex)
            {
                //write log
                Log4Net.WriteLog(log4net.Core.Level.Error, ex.Message);
                return PartialView("error");
            }
        }
        public ActionResult GetListBieuDoLuong()
        {
            try
            {
                #region Role user
                permission = GetPermission("BaoCaoTongHop", BangPhanQuyen.QuyenXem);
                if (!permission.HasValue)
                    return View("LogIn");
                if (!permission.Value)
                    return View("AccessDenied");
                #endregion

                var list = context.sp_BC_NS_TongHop_BieuDoLuong().ToList();

                if (list.Count == 0)
                {
                    list = null;
                }
                var result = new { list = list };
                return Json(result, JsonRequestBehavior.AllowGet);

            }
            catch (Exception ex)
            {
                //write log
                Log4Net.WriteLog(log4net.Core.Level.Error, ex.Message);
                return Json(null);
            }

        }
        public ActionResult BieuDoTuoi()
        {
            try
            {
                #region Role user
                permission = GetPermission("BaoCaoTongHop", BangPhanQuyen.QuyenXem);
                if (!permission.HasValue)
                    return View("LogIn");
                if (!permission.Value)
                    return View("AccessDenied");
                #endregion

                return PartialView("_BieuDoTuoi");
            }
            catch (Exception ex)
            {
                //write log
                Log4Net.WriteLog(log4net.Core.Level.Error, ex.Message);
                return PartialView("error");
            }
        }
        public ActionResult GetListBieuDoTuoi()
        {
            try
            {
                #region Role user
                permission = GetPermission("BaoCaoTongHop", BangPhanQuyen.QuyenXem);
                if (!permission.HasValue)
                    return View("LogIn");
                if (!permission.Value)
                    return View("AccessDenied");
                #endregion

                var list = context.sp_BC_NS_TongHop_DoTuoi().ToList();

                if (list.Count == 0)
                {
                    list = null;
                }
                var result = new { list = list };
                return Json(result, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                Log4Net.WriteLog(log4net.Core.Level.Error, ex.Message);
                return Json(null);
            }

        }
        public ActionResult BieuDoTrinhDo()
        {
            try
            {
                #region Role user
                permission = GetPermission("BaoCaoTongHop", BangPhanQuyen.QuyenXem);
                if (!permission.HasValue)
                    return View("LogIn");
                if (!permission.Value)
                    return View("AccessDenied");
                #endregion

                return PartialView("_BieuDoTrinhDo");
            }
            catch (Exception ex)
            {
                Log4Net.WriteLog(log4net.Core.Level.Error, ex.Message);
                return PartialView("error");
            }
        }
        public ActionResult GetListBieuDoTrinhDo()
        {
            try
            {
                #region Role user
                permission = GetPermission("BaoCaoTongHop", BangPhanQuyen.QuyenXem);
                if (!permission.HasValue)
                    return View("LogIn");
                if (!permission.Value)
                    return View("AccessDenied");
                #endregion

                var list = context.sp_BC_NS_TongHop_TrinhDo().ToList();

                if (list.Count == 0)
                {
                    list = null;
                }

                var result = new { list = list };
                return Json(result, JsonRequestBehavior.AllowGet);

            }
            catch (Exception ex)
            {
                Log4Net.WriteLog(log4net.Core.Level.Error, ex.Message);
                return Json(null);
            }
        }


        public ActionResult BieuDoHopDongSapHetHan()
        {
            try
            {
                #region Role user
                permission = GetPermission("BaoCaoTongHop", BangPhanQuyen.QuyenXem);
                if (!permission.HasValue)
                    return View("LogIn");
                if (!permission.Value)
                    return View("AccessDenied");
                #endregion

                return PartialView("_BieuDoHopDongSapHetHan");
            }
            catch (Exception ex)
            {
                Log4Net.WriteLog(log4net.Core.Level.Error, ex.Message);
                return PartialView("error");
            }
        }
        public ActionResult LoadBieuDoHopDongSapHetHan()
        {
            try
            {
                #region Role user
                permission = GetPermission(MCV, BangPhanQuyen.QuyenXem);
                if (!permission.HasValue)
                    return View("LogIn");
                if (!permission.Value)
                    return View("AccessDenied");
                #endregion

                int total = context.sp_BC_NS_TongHop_HopDongSapDenHan().Count();

                ViewData["lsDanhSach"] = context.sp_BC_NS_TongHop_HopDongSapDenHan().ToList();
                return PartialView("_LoadBieuDoHopDongSapHetHan");
            }
            catch (Exception ex)
            {
                Log4Net.WriteLog(log4net.Core.Level.Error, ex.Message);
                return PartialView("error");
            }
        }
        public ActionResult BieuDoBienDongNVThang()
        {
            try
            {
                #region Role user
                permission = GetPermission("BaoCaoTongHop", BangPhanQuyen.QuyenXem);
                if (!permission.HasValue)
                    return View("LogIn");
                if (!permission.Value)
                    return View("AccessDenied");
                #endregion

                return PartialView("_BieuDoBienDongNVThang");
            }
            catch (Exception ex)
            {
                Log4Net.WriteLog(log4net.Core.Level.Error, ex.Message);
                return PartialView("error");
            }
        }
        public ActionResult GetBieuDoBienDongNVThang()
        {
            try
            {
                #region Role user
                permission = GetPermission("BaoCaoTongHop", BangPhanQuyen.QuyenXem);
                if (!permission.HasValue)
                    return View("LogIn");
                if (!permission.Value)
                    return View("AccessDenied");
                #endregion

                var list = context.sp_BC_NS_TongHop_TrinhDo().ToList();

                if (list.Count == 0)
                {
                    list = null;
                }
                var result = new { list = list };
                return Json(result, JsonRequestBehavior.AllowGet);

            }
            catch (Exception ex)
            {
                Log4Net.WriteLog(log4net.Core.Level.Error, ex.Message);
                return Json(null);
            }
        }


    }
}
