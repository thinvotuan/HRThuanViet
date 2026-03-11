using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using BatDongSan.Models.DanhMuc;
using BatDongSan.Controllers;
using BatDongSan.Utils.Paging;
using BatDongSan.Helper.Common;
using BatDongSan.Models.HeThong;
using BatDongSan.Models.NhanSu;
using System.Text;
using BatDongSan.Helper.Utils;
using BatDongSan.Models.DBChamCong;
using System.Configuration;
namespace BatDongSan.Controllers.DanhMuc
{
    public class QuanLyMayChamCongController : ApplicationController
    {
        private LinqDanhMucDataContext linqDM = new LinqDanhMucDataContext();
        private bool? permission;
        public const string taskIDSystem = "QuanLyMayChamCong";
        private HT_MayChamCong _recordMCC;
        //
        // GET: /QuanLyMayChamCong/

        #region Danh sách máy chấm công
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
                string flagCN = ConfigurationManager.AppSettings["FlagCongNhat"];//=1 là quản lý công nhật còn ngược lại là nhân sự TV hoặc TVC
                flagCN = string.IsNullOrEmpty(flagCN) ? "1" : flagCN;
                if (flagCN == "1")
                {
                    BindDataPhongBan(string.Empty);
                }
                ViewBag.FlagCN = flagCN;
                return View();
            }
            catch (Exception ex)
            {
                return View("error");
            }
        }

        public ActionResult ViewIndex(int? pageSize, string searchString, string maCongTrinh, bool? trangThaiOnline, int _page = 0)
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
                var dataResults = linqDM.sp_DanhSachMayChamCong_Index(maCongTrinh, searchString, trangThaiOnline).ToList();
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

        #region Thêm, xóa , sửa máy chấm cong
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
                _recordMCC = new HT_MayChamCong();
                _recordMCC.trangThai = true;
                BindDataPhongBan(string.Empty);
                return PartialView("Create", _recordMCC);
            }
            catch
            {
                return Json(string.Empty);
            }
        }

        [HttpPost]
        public ActionResult Create(FormCollection collection)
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
                var checkList = linqDM.HT_MayChamCongs.Where(d => d.maMay == collection.Get("maMay")).FirstOrDefault();
                if (checkList != null)
                {
                    return View("error");
                }
                _recordMCC = new HT_MayChamCong();
                _recordMCC.maMay = collection.Get("maMay");
                _recordMCC.tenMay = collection.Get("tenMay");
                _recordMCC.tenCongTrinh = collection["tenCongTrinh"];
                _recordMCC.trangThai = collection["trangThai"].Contains("true");
                _recordMCC.ghiChu = collection.Get("ghiChu");
                _recordMCC.ngayLap = DateTime.Now;
                _recordMCC.nguoiLap = GetUser().manv;
                linqDM.HT_MayChamCongs.InsertOnSubmit(_recordMCC);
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
                permission = GetPermission(taskIDSystem, BangPhanQuyen.QuyenThem);
                if (!permission.HasValue)
                    return View("LogIn");
                if (!permission.Value)
                    return View("AccessDenied");
                #endregion
                _recordMCC = linqDM.HT_MayChamCongs.Where(d => d.maMay == id).FirstOrDefault();
                return PartialView("Edit", _recordMCC);
            }
            catch
            {
                return Json(string.Empty);
            }
        }

        [HttpPost]
        public ActionResult Edit(FormCollection collection)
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
                var _recordMCC = linqDM.HT_MayChamCongs.Where(d => d.maMay == collection.Get("maMay")).FirstOrDefault();
                _recordMCC.tenMay = collection.Get("tenMay");
                _recordMCC.ghiChu = collection.Get("ghiChu");
                _recordMCC.tenCongTrinh = collection["tenCongTrinh"];
                _recordMCC.trangThai = collection["trangThai"].Contains("true");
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
                _recordMCC = linqDM.HT_MayChamCongs.Where(s => s.maMay == id).FirstOrDefault();
                linqDM.HT_MayChamCongs.DeleteOnSubmit(_recordMCC);
                linqDM.SubmitChanges();
                return RedirectToAction("Index");
            }
            catch
            {
                return View();
            }
        }

        #endregion

        #region Kiểm tra máy chấm công và tên máy đã tồn tại hay chưa
        public JsonResult CheckMaMayChamCong(string maMay)
        {
            try
            {
                var flagMM = linqDM.HT_MayChamCongs.Where(d => d.maMay == maMay).FirstOrDefault();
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

        public JsonResult CheckTeMayChamCong(string tenMay, string maMay)
        {
            try
            {
                var flagMM = linqDM.HT_MayChamCongs.Where(d => d.tenMay.ToUpper() == tenMay.ToUpper() && d.maMay != maMay).FirstOrDefault();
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

        #region Binddata Combobox
        private void BindDataPhongBan(string maPhongBan)
        {

            Dictionary<string, string> dict = new Dictionary<string, string>();
            dict.Add("", "Chọn bộ phận");
            var listBP = linqDM.sp_NS_DanhSachPhongBanCongNhat_Index(string.Empty, GetUser().manv, null).ToList();
            foreach (var item in listBP)
            {
                dict.Add(item.maPhongBan, item.tenPhongBan);
            }
            ViewBag.PhongBans = new SelectList(dict, "Key", "Value", maPhongBan);
        }

        #endregion

        #region Cập nhật trạng thái sử dụng
        public JsonResult CapNhatTrangThaiSuDng(string maMay, string isPublic)
        {
            try
            {
                var updateTTSD = linqDM.HT_MayChamCongs.Where(d => d.maMay == maMay).FirstOrDefault();
                updateTTSD.trangThai = isPublic == "1" ? true : false;
                linqDM.SubmitChanges();
            }
            catch
            {
            }
            return Json(string.Empty);
        }
        #endregion

    }
}
