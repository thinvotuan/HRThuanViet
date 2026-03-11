using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using BatDongSan.Helper.Common;
using BatDongSan.Models.HeThong;

namespace BatDongSan.Controllers.TinhCong
{
    public class XoaPhieuController : ApplicationController
    {
        public const string taskIDSystem = "XoaPhieu";
        public bool? permission;
        LinqHeThongDataContext heThong = new LinqHeThongDataContext();
        //
        // GET: /XoaPhieu/

        public ActionResult Index()
        {
            #region Role user
            permission = GetPermission(taskIDSystem, BangPhanQuyen.QuyenXem);
            if (!permission.HasValue)
                return View("LogIn");
            if (!permission.Value)
                return View("AccessDenied");
            #endregion
            return View();
        }
        public ActionResult ViewIndex(string maPhieu) {
            #region Role user
            permission = GetPermission(taskIDSystem, BangPhanQuyen.QuyenXem);
            if (!permission.HasValue)
                return View("LogIn");
            if (!permission.Value)
                return View("AccessDenied");
            #endregion
            List<DMNguoiDuyet> lst = new List<DMNguoiDuyet>();
            lst = (from p in heThong.tbl_HT_DMNguoiDuyets
                   where p.maPhieu == maPhieu
                   select new DMNguoiDuyet { 
                   
                   }).ToList();
            return View();
            //
            
            //
        }

        //
        // GET: /XoaPhieu/Details/5

        public ActionResult Details(int id)
        {
            return View();
        }

        //
        // GET: /XoaPhieu/Create

        public ActionResult Create()
        {
            return View();
        }

        //
        // POST: /XoaPhieu/Create

        [HttpPost]
        public ActionResult Create(FormCollection collection)
        {
            try
            {
                // TODO: Add insert logic here

                return RedirectToAction("Index");
            }
            catch
            {
                return View();
            }
        }

        //
        // GET: /XoaPhieu/Edit/5

        public ActionResult Edit(int id)
        {
            return View();
        }

        //
        // POST: /XoaPhieu/Edit/5

        [HttpPost]
        public ActionResult Edit(int id, FormCollection collection)
        {
            try
            {
                // TODO: Add update logic here

                return RedirectToAction("Index");
            }
            catch
            {
                return View();
            }
        }

        //
        // GET: /XoaPhieu/Delete/5

        public ActionResult Delete(int id)
        {
            return View();
        }

        //
        // POST: /XoaPhieu/Delete/5

        [HttpPost]
        public ActionResult Delete(int id, FormCollection collection)
        {
            try
            {
                // TODO: Add delete logic here

                return RedirectToAction("Index");
            }
            catch
            {
                return View();
            }
        }
    }
}
