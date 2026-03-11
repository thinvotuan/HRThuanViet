using BatDongSan.Helper.Common;
using BatDongSan.Models.DanhMuc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;


namespace BatDongSan.Controllers.DanhMuc
{
    public class CauHinhChungController : ApplicationController
    {
        private LinqDanhMucDataContext context;
        private IList<HT_CauHinhChung> kyTinhLuongs;
        private HT_CauHinhChung kyTinhLuong;
        private readonly string MCV = "CHCTC";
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

            using (context = new LinqDanhMucDataContext())
            {
                kyTinhLuongs = context.HT_CauHinhChungs.ToList();
            }
            return View(kyTinhLuongs);
        }

        public ActionResult Create()
        {
            #region Role user
            permission = GetPermission(MCV, BangPhanQuyen.QuyenThem);
            if (!permission.HasValue)
                return View("LogIn");
            if (!permission.Value)
                return View("AccessDenied");
            #endregion

            kyTinhLuong = new HT_CauHinhChung();
            return PartialView("Create", kyTinhLuong);
        }

        [HttpPost]
        public ActionResult Create(FormCollection collection)
        {
            #region Role user
            permission = GetPermission(MCV, BangPhanQuyen.QuyenThem);
            if (!permission.HasValue)
                return View("LogIn");
            if (!permission.Value)
                return View("AccessDenied");
            #endregion

            try
            {
                using (context = new LinqDanhMucDataContext())
                {
                    kyTinhLuong = new HT_CauHinhChung();
                    kyTinhLuong.SoNgayTinhCongToiDa = Convert.ToInt32(collection["SoNgayTinhCongToiDa"]);
                    kyTinhLuong.SoNgayTinhCongTinhLaiToiDa = Convert.ToInt32(collection["SoNgayTinhCongTinhLaiToiDa"]);
                    context.HT_CauHinhChungs.InsertOnSubmit(kyTinhLuong);
                    context.SubmitChanges();
                }
                return RedirectToAction("Index");
            }
            catch
            {
                return View();
            }
        }

        public ActionResult Edit(int? id)
        {
            #region Role user
            permission = GetPermission(MCV, BangPhanQuyen.QuyenSua);
            if (!permission.HasValue)
                return View("LogIn");
            if (!permission.Value)
                return View("AccessDenied");
            #endregion

            using (context = new LinqDanhMucDataContext())
            {
                kyTinhLuong = context.HT_CauHinhChungs.Where(s => s.ID == id).FirstOrDefault();
            }
            return PartialView("Edit", kyTinhLuong);
        }

        [HttpPost]
        public ActionResult Edit(FormCollection collection)
        {
            #region Role user
            permission = GetPermission(MCV, BangPhanQuyen.QuyenSua);
            if (!permission.HasValue)
                return View("LogIn");
            if (!permission.Value)
                return View("AccessDenied");
            #endregion

            try
            {
                using (context = new LinqDanhMucDataContext())
                {
                    kyTinhLuong = context.HT_CauHinhChungs.Where(d => d.ID == Convert.ToInt32(collection["ID"])).FirstOrDefault();
                    kyTinhLuong.SoNgayTinhCongToiDa = Convert.ToInt32(collection["SoNgayTinhCongToiDa"]);
                    kyTinhLuong.SoNgayTinhCongTinhLaiToiDa = Convert.ToInt32(collection["SoNgayTinhCongTinhLaiToiDa"]);
                    context.SubmitChanges();
                }
                return RedirectToAction("Index");
            }
            catch
            {
                return View();
            }
        }

        [HttpPost]
        public ActionResult Delete(int? id, FormCollection collection)
        {
            #region Role user
            permission = GetPermission(MCV, BangPhanQuyen.QuyenXoa);
            if (!permission.HasValue)
                return View("LogIn");
            if (!permission.Value)
                return View("AccessDenied");
            #endregion

            try
            {
                using (context = new LinqDanhMucDataContext())
                {
                    kyTinhLuong = context.HT_CauHinhChungs.Where(s => s.ID == id).FirstOrDefault();
                    context.HT_CauHinhChungs.DeleteOnSubmit(kyTinhLuong);
                    context.SubmitChanges();
                }
                return RedirectToAction("Index");
            }
            catch
            {
                return View();
            }
        }

    }
}
