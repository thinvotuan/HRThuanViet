using BatDongSan.Helper.Common;
using BatDongSan.Models.DanhMuc;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace BatDongSan.Controllers.DanhMuc
{
    public class CauHinhCungController : ApplicationController
    {
        private LinqDanhMucDataContext context = new LinqDanhMucDataContext();
        private readonly string MCV = "CauHinhChung";
        private bool? permission;
        private tbl_NS_CauHinhChung cauHinh;
        //
        // GET: /CauHinhCung/

        #region Danh sách cấu hình chung
        public ActionResult Index()
        {
            //#region Role user
            //permission = GetPermission(MCV, BangPhanQuyen.QuyenXem);
            //if (!permission.HasValue)
            //    return View("LogIn");
            //if (!permission.Value)
            //  return View("AccessDenied");
            //#endregion
            try
            {
                var cauHinhChung = context.tbl_NS_CauHinhChungs.OrderByDescending(d => d.ID).ToList();
                return View(cauHinhChung);
            }
            catch
            {
                return View("Error");
            }
        }
        #endregion

        #region Thêm xóa xửa cấu hình chung
        public ActionResult Create()
        {
            //#region Role user
            //permission = GetPermission(MCV, BangPhanQuyen.QuyenThem);
            //if (!permission.HasValue)
            //    return View("LogIn");
            //if (!permission.Value)
            //    return View("AccessDenied");
            //#endregion
            try
            {
                ThongTinCauHinhChung(string.Empty);
                return PartialView("Create", cauHinh);
            }
            catch
            {
                return View("Error");
            }
        }

        [HttpPost]
        public ActionResult Create(FormCollection collection)
        {
            //#region Role user
            //permission = GetPermission(MCV, BangPhanQuyen.QuyenThem);
            //if (!permission.HasValue)
            //    return View("LogIn");
            //if (!permission.Value)
            //    return View("AccessDenied");
            //#endregion

            try
            {
                BindDataTosave(collection, string.Empty);
                context.tbl_NS_CauHinhChungs.InsertOnSubmit(cauHinh);
                context.SubmitChanges();
                return RedirectToAction("Index");
            }
            catch
            {
                return View("Error");
            }
        }

        public ActionResult Edit(string id)
        {
            //#region Role user
            //permission = GetPermission(MCV, BangPhanQuyen.QuyenThem);
            //if (!permission.HasValue)
            //    return View("LogIn");
            //if (!permission.Value)
            //    return View("AccessDenied");
            //#endregion
            try
            {
                ThongTinCauHinhChung(id);
                return PartialView("Edit", cauHinh);
            }
            catch
            {
                return View("Error");
            }
        }

        [HttpPost]
        public ActionResult Edit(FormCollection collection)
        {
            //#region Role user
            //permission = GetPermission(MCV, BangPhanQuyen.QuyenThem);
            //if (!permission.HasValue)
            //    return View("LogIn");
            //if (!permission.Value)
            //    return View("AccessDenied");
            //#endregion

            try
            {
                BindDataTosave(collection, collection.Get("ID"));
                context.SubmitChanges();
                return RedirectToAction("Index");
            }
            catch
            {
                return View("Error");
            }
        }

        [HttpPost]
        public ActionResult Delete(int id)
        {
            //#region Role user
            //permission = GetPermission(MCV, BangPhanQuyen.QuyenXoa);
            //if (!permission.HasValue)
            //    return View("LogIn");
            //if (!permission.Value)
            //    return View("AccessDenied");
            //#endregion

            try
            {
                var delCH = context.tbl_NS_CauHinhChungs.Where(d => d.ID == id);
                context.tbl_NS_CauHinhChungs.DeleteAllOnSubmit(delCH);
                context.SubmitChanges();
                return RedirectToAction("Index");
            }
            catch
            {
                return View();
            }
        }

        public void BindDataTosave(FormCollection col, string id)
        {
            if (string.IsNullOrEmpty(id))
            {
                cauHinh = new tbl_NS_CauHinhChung();
                cauHinh.NgayLap = DateTime.Now;
                cauHinh.MaNhanVien = GetUser().manv;
            }
            else
            {
                cauHinh = context.tbl_NS_CauHinhChungs.Where(d => d.ID == Convert.ToInt32(id)).FirstOrDefault();
            }
            cauHinh.LinkCauHinh = col.Get("LinkCauHinh");
            cauHinh.NgayApDung = string.IsNullOrEmpty(col.Get("NgayApDung")) ? DateTime.Now : DateTime.ParseExact(col["NgayApDung"], "dd/MM/yyyy", CultureInfo.InvariantCulture);
            cauHinh.GhiChu = col.Get("GhiChu");
            cauHinh.TrangThaiXacNhan = col.Get("XacNhan") == "true" ? true : false;
        }
        #endregion

        #region Thông tin cấu hình chung
        public void ThongTinCauHinhChung(string id)
        {
            if (string.IsNullOrEmpty(id))
            {
                cauHinh = new tbl_NS_CauHinhChung();
                cauHinh.TrangThaiXacNhan = false;
            }
            else
            {
                cauHinh = context.tbl_NS_CauHinhChungs.Where(d => d.ID == Convert.ToInt32(id)).FirstOrDefault();
            }
        }
        #endregion
    }
}
