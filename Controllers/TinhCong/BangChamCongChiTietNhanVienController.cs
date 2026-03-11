using BatDongSan.Helper.Common;
using BatDongSan.Helper.Utils;
using BatDongSan.Models.NhanSu;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.Mvc;

namespace BatDongSan.Controllers.TinhCong
{
    public class BangChamCongChiTietNhanVienController : ApplicationController
    {
        private LinqNhanSuDataContext nhanSuContext = new LinqNhanSuDataContext();
        private IList<BatDongSan.Models.DanhMuc.tbl_DM_PhongBan> phongBans;
        private StringBuilder buildTree;
        private readonly string MCV = "ChamCongNV";
        private bool? permission;
        //
        // GET: /BangChamCongChiTietNhanVien/
        #region Xem tình hình ra vào từng ngày của từng nhân viên
        public ActionResult Index()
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

                buildTree = new StringBuilder();
                phongBans = nhanSuContext.GetTable<BatDongSan.Models.DanhMuc.tbl_DM_PhongBan>().ToList();
                buildTree = TreePhongBanAjax.BuildTreeDepartment(phongBans);
                ViewBag.PhongBans = buildTree.ToString();
                Thang(DateTime.Now.Month);
                Nam(DateTime.Now.Year);
                TuNgay(1);
                DenNgay(10);


                ViewBag.listSite = new SelectList(new List<string>(), string.Empty, string.Empty);
                ViewBag.DanhSachMayChamCong = new SelectList(new List<string>(), string.Empty, string.Empty);
                ViewBag.QuyenSuaBaoHiem = QuyenSuaBaoHiem(GetUser().manv);
                ViewBag.MaNhanVien = GetUser().manv;
                AdminNhanSu(GetUser().manv);
                return View("");
            }
            catch (Exception ex)
            {
                //write log
                Log4Net.WriteLog(log4net.Core.Level.Error, ex.Message);

                return View("error");
            }
        }

        public ActionResult ViewIndex(string qSearch, string maPhongBan, int? thang, int? nam, int _page = 0)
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
                int page = _page == 0 ? 1 : _page;
                int pIndex = page;
                int total;
                var datas = nhanSuContext.sp_NS_BangChamCongChiTietTheoNgay(thang, nam, qSearch, string.Empty, maPhongBan, page, ConstantVariable.PAGING_ROWNUMBER_100).ToList();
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

                ViewBag.MaNhanVien = GetUser().manv;
                return PartialView("_PartialIndex");
            }
            catch (Exception ex)
            {

                ViewData["Message"] = ex.Message;
                return View("error");
            }
        }
        #endregion

        #region Load combobx
        private void Thang(int value)
        {
            Dictionary<int, string> dics = new Dictionary<int, string>();
            for (int i = 0; i < 13; i++)
            {
                dics[i] = i.ToString();
            }
            ViewData["thang"] = new SelectList(dics, "Key", "Value", value);
            ViewData["thangtc"] = new SelectList(dics, "Key", "Value", value);
            ViewData["thangtl"] = new SelectList(dics, "Key", "Value", value);
            ViewData["thangch"] = new SelectList(dics, "Key", "Value", value);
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
        private void Nam(int value)
        {
            Dictionary<int, string> dics = new Dictionary<int, string>();
            for (int i = 2015; i < 2031; i++)
            {
                dics[i] = i.ToString();
            }
            ViewData["nam"] = new SelectList(dics, "Key", "Value", value);
            ViewData["namtc"] = new SelectList(dics, "Key", "Value", value);
            ViewData["namtl"] = new SelectList(dics, "Key", "Value", value);
            ViewData["namch"] = new SelectList(dics, "Key", "Value", value);
            ViewData["namImport"] = new SelectList(dics, "Key", "Value", value);
        }
        #endregion

    }
}
