using BatDongSan.Helper.Common;
using BatDongSan.Models.DanhMuc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace BatDongSan.Controllers.DanhMuc
{
    public class KyTinhLuongController : ApplicationController
    {
        private LinqDanhMucDataContext context;
        private IList<HT_KyTinhLuong> kyTinhLuongs;
        private HT_KyTinhLuong kyTinhLuong;
        private readonly string MCV = "KTL";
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
                kyTinhLuongs = context.HT_KyTinhLuongs.ToList();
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

            kyTinhLuong = new HT_KyTinhLuong();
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
                    kyTinhLuong = new HT_KyTinhLuong();
                    kyTinhLuong.maKyTinhLuong = collection["maKyTinhLuong"];
                    kyTinhLuong.tenKyTinhLuong = collection["tenKyTinhLuong"];
                    kyTinhLuong.tuNgay = Convert.ToInt32(collection["tuNgay"]);
                    kyTinhLuong.denNgay = Convert.ToInt32(collection["denNgay"]);
                    if (context.HT_KyTinhLuongs.Where(s => s.maKyTinhLuong == kyTinhLuong.maKyTinhLuong).FirstOrDefault() != null)
                    {
                        TempData["TonTai"] = "Lưu không thành công - kỳ tính lương đã tồn tại";
                        return RedirectToAction("Index");
                    }
                    context.HT_KyTinhLuongs.InsertOnSubmit(kyTinhLuong);
                    context.SubmitChanges();
                }
                return RedirectToAction("Index");
            }
            catch
            {
                return View();
            }
        }

        public ActionResult Edit(string id)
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
                kyTinhLuong = context.HT_KyTinhLuongs.Where(s => s.maKyTinhLuong == id).FirstOrDefault();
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
                    kyTinhLuong = context.HT_KyTinhLuongs.Where(d => d.maKyTinhLuong == collection["maKyTinhLuong"]).FirstOrDefault();
                    kyTinhLuong.tenKyTinhLuong = collection["tenKyTinhLuong"];
                    kyTinhLuong.tuNgay = Convert.ToInt32(collection["tuNgay"]);
                    kyTinhLuong.denNgay = Convert.ToInt32(collection["denNgay"]);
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
        public ActionResult Delete(string id, FormCollection collection)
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
                    kyTinhLuong = context.HT_KyTinhLuongs.Where(s => s.maKyTinhLuong == id).FirstOrDefault();
                    context.HT_KyTinhLuongs.DeleteOnSubmit(kyTinhLuong);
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
