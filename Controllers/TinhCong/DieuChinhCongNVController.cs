using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using BatDongSan.Helper.Common;
using BatDongSan.Utils.Paging;
using BatDongSan.Helper.Utils;
using System.Data;
using System.Globalization;
using System.Text;
using System.IO;
using BatDongSan.Models.NhanSu;
using Worldsoft.Mvc.Web.Util;
using NPOI.HSSF.UserModel.Contrib;
using NPOI.SS.UserModel;
using NPOI.HSSF.UserModel;
using NPOI.HSSF.Util;
using NPOI.SS.Util;
using BatDongSan.Models.DBChamCong;
namespace BatDongSan.Controllers.TinhCong
{
    public class DieuChinhCongNVController : ApplicationController
    {

        private LinqNhanSuDataContext nhanSuContext = new LinqNhanSuDataContext();
        private IList<BatDongSan.Models.DanhMuc.tbl_DM_PhongBan> phongBans;
        private StringBuilder buildTree;
        private readonly string MCV = "DieuChinhCongNV";
        private bool? permission;
        


        public ActionResult CapQuanLy()
        {
            #region Role user
            permission = GetPermission("CapQuanLy", BangPhanQuyen.QuyenXem);
            if (!permission.HasValue)
                return View("LogIn");
            if (!permission.Value)
                return View("AccessDenied");
            #endregion
            buildTree = new StringBuilder();
            phongBans = nhanSuContext.GetTable<BatDongSan.Models.DanhMuc.tbl_DM_PhongBan>().ToList();
            buildTree = TreePhongBanAjax.BuildTreeDepartment(phongBans);
            ViewBag.PhongBans = buildTree.ToString();
            thang(DateTime.Now.Month);
            nam(DateTime.Now.Year);
            TuNgay(1);
            DenNgay(10);
            DBChamCongDataContext linqChamCong = new DBChamCongDataContext();
            var listSite = linqChamCong.Sys_SiteConections.ToList();
            //listSite.Insert(0, new Sys_SiteConection { siteId = "", siteName = "[Chọn công trình / VP]" });
            ViewBag.listSite = new SelectList(listSite, "siteId", "siteName");
            return View("");
        }


        public ActionResult LoadCapQuanLy(string qSearch, int thang, int nam, int _page = 0)
        {
            #region Role user
            permission = GetPermission("CapQuanLy", BangPhanQuyen.QuyenXem);
            if (!permission.HasValue)
                return View("LogIn");
            if (!permission.Value)
                return View("AccessDenied");
            #endregion

            int page = _page == 0 ? 1 : _page;
            int pIndex = page;

            int total;

            var datas = nhanSuContext.sp_NS_BangChamCongChiTiet(thang, nam, qSearch, "", null, page, ConstantVariable.PAGING_ROWNUMBER_100).ToList();

            if (datas != null && datas.Count() > 0)
            {
                total = (datas[0].tongSoDong ?? 0);
            }
            else
            {
                total = 0;
            }

            PagingLoaderFullController(string.Empty, total, page, string.Empty);

            ViewData["lsDanhSach"] = datas;
            
            ViewData["qSearch"] = qSearch;

            return PartialView("_LoadBangChamCongChiTiet");
        }


        public ActionResult BoPhanNhanSu()
        {
            #region Role user
            permission = GetPermission("BoPhanNhanSu", BangPhanQuyen.QuyenXem);
            if (!permission.HasValue)
                return View("LogIn");
            if (!permission.Value)
                return View("AccessDenied");
            #endregion
            
            buildTree = new StringBuilder();
            phongBans = nhanSuContext.GetTable<BatDongSan.Models.DanhMuc.tbl_DM_PhongBan>().ToList();
            buildTree = TreePhongBanAjax.BuildTreeDepartment(phongBans);
            ViewBag.PhongBans = buildTree.ToString();
            thang(DateTime.Now.Month);
            nam(DateTime.Now.Year);
            TuNgay(1);
            DenNgay(10);
            var tblCauHinh = nhanSuContext.tbl_NS_BangTongHopCongThang_CauHinhs.FirstOrDefault();
            return View("BoPhanNhanSu", tblCauHinh);
        }
        public ActionResult LoadBoPhanNhanSu(string qSearch, string maPhongBan,int? trangThai, int thang, int nam, int _page = 0)
        {
            #region Role user
            permission = GetPermission("BoPhanNhanSu", BangPhanQuyen.QuyenXem);
            if (!permission.HasValue)
                return View("LogIn");
            if (!permission.Value)
                return View("AccessDenied");
            #endregion

            int page = _page == 0 ? 1 : _page;
            int pIndex = page;
            int total = nhanSuContext.sp_NS_BangDieuChinhCong_NhanSu(thang, nam, qSearch, "", maPhongBan, trangThai).Count();
            PagingLoaderFullController("/DieuChinhCongNV/LoadBoPhanNhanSu/", total, page, "?qsearch=" + qSearch);
            ViewData["lsDanhSach"] = nhanSuContext.sp_NS_BangDieuChinhCong_NhanSu(thang, nam, qSearch, "", maPhongBan, trangThai).Skip(start).Take(1000).ToList();
            
            ViewData["qSearch"] = qSearch;
           
            return PartialView("_LoadBoPhanNhanSu");
        }
        public ActionResult BoPhanQuanLy()
        {
            #region Role user
            permission = GetPermission("BoPhanQuanLy", BangPhanQuyen.QuyenXem);
            if (!permission.HasValue)
                return View("LogIn");
            if (!permission.Value)
                return View("AccessDenied");
            #endregion
            var lstmaPhongBan = nhanSuContext.GetTable<BatDongSan.Models.DanhMuc.tbl_DM_PhongBan>().Where(d => d.maNhanVienDuyet == GetUser().manv).OrderBy(d=>d.tenPhongBan).ToList();

            ViewBag.PhongBans = lstmaPhongBan;
            thang(DateTime.Now.Month);
            nam(DateTime.Now.Year);
            TuNgay(1);
            DenNgay(10);
            tbl_NS_BangTongHopCongThang_CauHinh tblCauHinh = new tbl_NS_BangTongHopCongThang_CauHinh();
            tblCauHinh = nhanSuContext.tbl_NS_BangTongHopCongThang_CauHinhs.FirstOrDefault();
            return View("", tblCauHinh);
        }
        public ActionResult LoadBoPhanQuanLy(string qSearch, int? trangThai, int thang, int nam, string maPhongBan, int _page = 0)
        {
            #region Role user
            permission = GetPermission("BoPhanQuanLy", BangPhanQuyen.QuyenXem);
            if (!permission.HasValue)
                return View("LogIn");
            if (!permission.Value)
                return View("AccessDenied");
            #endregion
            
            if (maPhongBan == null) { maPhongBan = "NoThingPB"; }
                int page = _page == 0 ? 1 : _page;
                int pIndex = page;
                int total = nhanSuContext.sp_NS_BangDieuChinhCong_BoPhan(thang, nam, qSearch, "", maPhongBan, trangThai).Count();
                PagingLoaderFullController("/DieuChinhCongNV/LoadBoPhanQuanLy/", total, page, "?qsearch=" + qSearch);
                ViewData["lsDanhSach"] = nhanSuContext.sp_NS_BangDieuChinhCong_BoPhan(thang, nam, qSearch, "", maPhongBan, trangThai).Skip(start).Take(1000).ToList();

                ViewData["qSearch"] = qSearch;
                var tblCauHinh = nhanSuContext.tbl_NS_BangTongHopCongThang_CauHinhs.Where(d => d.capQLTuNgay <= DateTime.Now && DateTime.Now <= d.capQLDenNgay).FirstOrDefault();
                string flash = "flase";
                if (tblCauHinh != null)
                {
                    flash = "true";
                }
                ViewBag.flash = flash;
                return PartialView("_LoadBoPhanQuanLy",tblCauHinh);
            
        }
        public JsonResult GetTongCongDieuChinh(int nam, int thang, double congDieuChinh, string maNhanVien, int change = 0)
        {
            try
            {
                var tblCongNhanVien = nhanSuContext.tbl_NS_BangTongHopCongThang_NhanViens.Where(d => d.thang == thang && d.nam == nam && d.maNhanVien == maNhanVien).FirstOrDefault();
                 var result = new { kq = true };
                 if (tblCongNhanVien != null)
                 {
                     tblCongNhanVien.tongcongDCQuanLy = congDieuChinh;
                     tblCongNhanVien.maNVQuanLy = GetUser().manv;
                     nhanSuContext.SubmitChanges();
                 }
                return Json(result, JsonRequestBehavior.AllowGet);
            }
            catch
            {

                var result = new { kq = false };

                return Json(result, JsonRequestBehavior.AllowGet);
            }
        }
        public JsonResult CapNhatDieuChinh(int thang, int nam, string textLyDo, double congDieuChinh, string maNhanVien)
        {
            try
            {
                int chapNhan = 0;
                var tblCongNhanVien = nhanSuContext.tbl_NS_BangTongHopCongThang_NhanViens.Where(d => d.thang == thang && d.nam == nam && d.maNhanVien == maNhanVien).FirstOrDefault();

                if (tblCongNhanVien != null)
                {
                    tblCongNhanVien.lyDoQuanLy = textLyDo;
                    tblCongNhanVien.tongcongDCQuanLy = congDieuChinh;
                    tblCongNhanVien.maNVQuanLy = GetUser().manv;
                    chapNhan = 1;
                    nhanSuContext.SubmitChanges();

                }
                var result = new { chapNhan = chapNhan };
                return Json(result, JsonRequestBehavior.AllowGet);
            }
            catch
            {
                var result = new { chapNhan = 0 };
                return Json(result, JsonRequestBehavior.AllowGet);
            }
        }
        public JsonResult XacNhanDuyetNS(int thang, int nam,string maNhanViens)
        {
            
            try
            {
                int chapNhan = 0;
                var result = new { chapNhan = chapNhan };
                #region Role user
                permission = GetPermission("BoPhanNhanSu", BangPhanQuyen.QuyenXem);
                if (!permission.HasValue)
                    return Json(result, JsonRequestBehavior.AllowGet);
                if (!permission.Value)
                    return Json(result, JsonRequestBehavior.AllowGet);
                #endregion
                string[] listmaNhanViens = maNhanViens.Split(',');
                if (listmaNhanViens != null)
                {
                    for (int i = 0; i < listmaNhanViens.Length; i++)
                    {
                        var tblCongNhanVien = nhanSuContext.tbl_NS_BangTongHopCongThang_NhanViens.Where(d => d.thang == thang && d.nam == nam && d.maNhanVien == listmaNhanViens[i]).FirstOrDefault();

                        if (tblCongNhanVien != null)
                        {
                            tblCongNhanVien.xacNhanNhanSu = 1;
                            chapNhan = 1;
                            nhanSuContext.SubmitChanges();

                        }
                        SaveActiveHistory("Nhân sự, duyệt công điều chỉnh cho nhân viên: " + tblCongNhanVien.maNhanVien + " tháng: " + thang + " năm: " + nam);
                    }
                }
                result = new { chapNhan = chapNhan };
                return Json(result, JsonRequestBehavior.AllowGet);
            }
            catch
            {
                var result = new { chapNhan = 0 };
                return Json(result, JsonRequestBehavior.AllowGet);
            }
        }
        public JsonResult XacNhanDuyetQL(int thang, int nam, string maNhanViens)
        {
            
            try
            {
                int chapNhan = 0;
                var result = new { chapNhan = chapNhan };
                #region Role user
                permission = GetPermission("BoPhanQuanLy", BangPhanQuyen.QuyenXem);
                if (!permission.HasValue)
                    return Json(result, JsonRequestBehavior.AllowGet);
                if (!permission.Value)
                    return Json(result, JsonRequestBehavior.AllowGet);
                #endregion
                string[] listmaNhanViens = maNhanViens.Split(',');
                if (listmaNhanViens != null)
                {
                    for (int i = 0; i < listmaNhanViens.Length; i++)
                    {
                        var tblCongNhanVien = nhanSuContext.tbl_NS_BangTongHopCongThang_NhanViens.Where(d => d.thang == thang && d.nam == nam && d.maNhanVien == listmaNhanViens[i]).FirstOrDefault();

                        if (tblCongNhanVien != null && tblCongNhanVien.lyDoQuanLy.Length >5)
                        {
                            tblCongNhanVien.xacNhanQuanLy = 1;
                            tblCongNhanVien.maNVQuanLy = GetUser().manv;
                            chapNhan = 1;
                            nhanSuContext.SubmitChanges();

                        }
                        SaveActiveHistory("Trưởng bộ phận xét duyệt công cho nhân viên: " + tblCongNhanVien.maNhanVien + " tháng: " + thang + " năm: " + nam);
                    }
                }
                result = new { chapNhan = chapNhan };
                return Json(result, JsonRequestBehavior.AllowGet);
            }
            catch
            {
                var result = new { chapNhan = 0 };
                return Json(result, JsonRequestBehavior.AllowGet);
            }
        }
        
        private void thang(int value)
        {
            Dictionary<int, string> dics = new Dictionary<int, string>();
            for (int i = 0; i < 13; i++)
            {
                dics[i] = i.ToString();
            }
            ViewData["thang"] = new SelectList(dics, "Key", "Value", value);
            ViewData["thangtc"] = new SelectList(dics, "Key", "Value", value);
            ViewData["thangImport"] = new SelectList(dics, "Key", "Value", value);
        }
        private void TuNgay(int value)
        {
            Dictionary<int, string> dics = new Dictionary<int, string>();
            for (int i = 1; i <= 31; i++)
            {
                dics[i] = i.ToString();
            }
            ViewData["TuNgay"] = new SelectList(dics, "Key", "Value", value);
        }
        private void DenNgay(int value)
        {
            Dictionary<int, string> dics = new Dictionary<int, string>();
            for (int i = 1; i <= 31; i++)
            {
                dics[i] = i.ToString();
            }
            ViewData["DenNgay"] = new SelectList(dics, "Key", "Value", value);
        }
        private void nam(int value)
        {
            Dictionary<int, string> dics = new Dictionary<int, string>();
            for (int i = 2015; i < 2031; i++)
            {
                dics[i] = i.ToString();
            }
            ViewData["nam"] = new SelectList(dics, "Key", "Value", value);
            ViewData["namtc"] = new SelectList(dics, "Key", "Value", value);
            ViewData["namImport"] = new SelectList(dics, "Key", "Value", value);
        }


    }
}
