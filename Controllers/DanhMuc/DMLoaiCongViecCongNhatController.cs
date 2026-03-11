using BatDongSan.Helper.Common;
using BatDongSan.Helper.Utils;
using BatDongSan.Models.DanhMuc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.Mvc;

namespace BatDongSan.Controllers.DanhMuc
{
    public class DMLoaiCongViecCongNhatController : ApplicationController
    {
        private LinqDanhMucDataContext linqDM = new LinqDanhMucDataContext();
        private bool? permission;
        public const string taskIDSystem = "DMLCCVCN";//DMLCCVCN
        private tbl_DM_LoaiCongViecCongNhat _recordLCV;
        private StringBuilder buildTree;
        //
        // GET: /DMLoaiCongViecCongNhat/

        #region Danh mục loại công việc
        public ActionResult Index()
        {
            #region Role user
            permission = GetPermission(taskIDSystem, BangPhanQuyen.QuyenXem);
            if (!permission.HasValue)
                return View("LogIn");
            if (!permission.Value)
                return RedirectToAction("AccessDenied");
            #endregion
            try
            {
                //var listCongViecCN = linqDM.tbl_DM_LoaiCongViecCongNhats.OrderBy(d => d.MaLoaiCha).ToList();
                //buildTree = new StringBuilder();
                //buildTree = TreePhongBans.BuildTreeCongViecCN(listCongViecCN);
                //ViewBag.CongViecCNs = buildTree.ToString();
                return View();
            }
            catch (Exception ex)
            {
                return View("error");
            }
        }

        public ActionResult ViewIndex(string searchString)
        {
            #region Role user
            permission = GetPermission(taskIDSystem, BangPhanQuyen.QuyenXem);
            if (!permission.HasValue)
                return View("LogIn");
            if (!permission.Value)
                return RedirectToAction("AccessDenied");
            #endregion
            try
            {
                var dataResults = linqDM.sp_HT_DanhMucLoaiCongViec(searchString).ToList();
                ViewData["lsDanhSach"] = dataResults;
                ViewBag.MaNhanVien = GetUser().manv;
                return PartialView("ViewIndex");
            }
            catch (Exception ex)
            {
                return View("error");
            }
        }
        #endregion

        #region Thêm, xóa , sửa danh mục loại công việc công nhật
        public ActionResult Create()
        {
            try
            {
                #region Role user
                permission = GetPermission(taskIDSystem, BangPhanQuyen.QuyenThem);
                if (!permission.HasValue)
                    return View("LogIn");
                if (!permission.Value)
                    return View("AccessDenied");
                #endregion
                _recordLCV = new tbl_DM_LoaiCongViecCongNhat();
                BindDataCongViec(string.Empty);
                return PartialView("Create", _recordLCV);
            }
            catch
            {
                return Json(string.Empty);
            }
        }

        [HttpPost]
        public ActionResult Create(FormCollection coll)
        {
            #region Role user
            permission = GetPermission(taskIDSystem, BangPhanQuyen.QuyenThem);
            if (!permission.HasValue)
                return View("LogIn");
            if (!permission.Value)
                return View("AccessDenied");
            #endregion
            try
            {
                _recordLCV = new tbl_DM_LoaiCongViecCongNhat();
                _recordLCV.MaLoaiCha = coll.Get("MaLoaiCha");
                _recordLCV.MaLoaiCongViec = coll.Get("MaLoaiCongViec");
                _recordLCV.TenLoaiCongViec = coll.Get("TenLoaiCongViec");
                _recordLCV.GhiChu = coll.Get("GhiChu");
                linqDM.tbl_DM_LoaiCongViecCongNhats.InsertOnSubmit(_recordLCV);
                linqDM.SubmitChanges();
                return RedirectToAction("Index");
            }
            catch
            {
                return View();
            }
        }

        public ActionResult Edit(string id)
        {
            try
            {
                #region Role user
                permission = GetPermission(taskIDSystem, BangPhanQuyen.QuyenSua);
                if (!permission.HasValue)
                    return View("LogIn");
                if (!permission.Value)
                    return View("AccessDenied");
                #endregion
                _recordLCV = linqDM.tbl_DM_LoaiCongViecCongNhats.Where(d => d.MaLoaiCongViec == id).FirstOrDefault();
                BindDataCongViec(_recordLCV.MaLoaiCha);
                return PartialView("Edit", _recordLCV);
            }
            catch
            {
                return Json(string.Empty);
            }
        }

        [HttpPost]
        public ActionResult Edit(FormCollection coll)
        {
            #region Role user
            permission = GetPermission(taskIDSystem, BangPhanQuyen.QuyenSua);
            if (!permission.HasValue)
                return View("LogIn");
            if (!permission.Value)
                return View("AccessDenied");
            #endregion
            try
            {
                _recordLCV = linqDM.tbl_DM_LoaiCongViecCongNhats.Where(d => d.MaLoaiCongViec == coll.Get("MaLoaiCongViec")).FirstOrDefault();
                _recordLCV.MaLoaiCha = coll.Get("MaLoaiCha");
                _recordLCV.TenLoaiCongViec = coll.Get("TenLoaiCongViec");
                _recordLCV.GhiChu = coll.Get("GhiChu");
                linqDM.SubmitChanges();
                return RedirectToAction("Index");
            }
            catch
            {
                return View();
            }
        }

        [HttpPost]
        public ActionResult Delete(string id)
        {
            #region Role user
            permission = GetPermission(taskIDSystem, BangPhanQuyen.QuyenXoa);
            if (!permission.HasValue)
                return View("LogIn");
            if (!permission.Value)
                return View("AccessDenied");
            #endregion
            try
            {
                DeleteRecursive(id);
                return RedirectToAction("Index");
            }
            catch
            {
                return View();
            }
        }
        #endregion

        #region Binddata Combobox
        public void BindDataCongViec(string maCha)
        {
            var congViecs = linqDM.tbl_DM_LoaiCongViecCongNhats.ToList();
            congViecs.Insert(0, new tbl_DM_LoaiCongViecCongNhat { MaLoaiCongViec = "", TenLoaiCongViec = "" });
            ViewBag.CongViecs = new SelectList(congViecs, "maLoaiCongViec", "tenLoaiCongViec", maCha);
        }
        #endregion

        #region Kiểm tra mã loại công việc công nhật đã cập nhật hay chưa
        public JsonResult CheckMaLoaiCongViec(string maCongViec)
        {
            try
            {
                var flagMM = linqDM.tbl_DM_LoaiCongViecCongNhats.Where(d => d.MaLoaiCongViec == maCongViec).FirstOrDefault();
                if (flagMM != null)
                {
                    return Json("TT");
                }
                return Json(string.Empty);
            }
            catch
            {
                return Json(string.Empty);
            }
        }
        #endregion

        #region Remove đệ quy
        public List<string> GetChildNodes(string parentID)
        {
            List<string> childNodes = new List<string>();
            var listCV = linqDM.tbl_DM_LoaiCongViecCongNhats.Where(d => d.MaLoaiCha == parentID).ToList();
            foreach (var item in listCV)
            {
                childNodes.Add(item.MaLoaiCongViec);
            }
            return childNodes;
        }

        public void DeleteRecursive(string parentId)
        {
            List<string> childNodes = GetChildNodes(parentId);

            foreach (var childId in childNodes)
            {
                DeleteRecursive(childId); // Gọi đệ quy để xóa con trước
            }
            var delCV = linqDM.tbl_DM_LoaiCongViecCongNhats.Where(d => d.MaLoaiCongViec == parentId);
            linqDM.tbl_DM_LoaiCongViecCongNhats.DeleteAllOnSubmit(delCV);
            linqDM.SubmitChanges();
        }

        #endregion

    }
}
