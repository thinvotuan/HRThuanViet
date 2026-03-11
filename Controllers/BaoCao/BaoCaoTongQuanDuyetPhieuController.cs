using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using BatDongSan.Models.HeThong;
using BatDongSan.Utils;
using BatDongSan.Helper.Common;
using BatDongSan.Utils.Paging;
using BatDongSan.Helper.Utils;
using System.Configuration;
using System.Net.Mail;
using BatDongSan.Models.NhanSu;
using System.Text;
using BatDongSan.Models.DanhMuc;

namespace BatDongSan.Controllers.HeThong
{
    public class BaoCaoTongQuanDuyetPhieuController : ApplicationController
    {
        private LinqHeThongDataContext context = new LinqHeThongDataContext();
        private readonly string MCV = "BaoCaoTongQuanDuyet";
        private bool? permission;

        #region Danh sách nhắc việc duyệt phiếu
        public ActionResult Index(int? page, int? pageSize, string searchString, string maCongViec, int? thang, int? nam, string maBuocDuyet)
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
                BindDataCongViec(maCongViec);
                searchString = searchString ?? "";
                pageSize = pageSize ?? 30;
                int currentPageIndex = page.HasValue ? page.Value : 1;
                int offset = page * (page - 1) ?? 0;
                int fetchNext = pageSize ?? 30;
                if (thang == 0) { thang = null; }
                FunThang(0);
                FunNam(DateTime.Now.Year);
                var listBuocDuyets = context.tbl_HT_QuiTrinhDuyet_BuocDuyets.ToList();
                listBuocDuyets.Insert(0, new BatDongSan.Models.HeThong.tbl_HT_QuiTrinhDuyet_BuocDuyet { maBuocDuyet = "", tenBuocDuyet = "Chọn bước duyệt" });
                ViewBag.listBuocDuyets = new SelectList(listBuocDuyets, "maBuocDuyet", "tenBuocDuyet", maBuocDuyet);
                var nhacViecs = context.sp_HT_NhacViec(string.Empty, maCongViec, searchString, thang, nam, maBuocDuyet).Skip(offset).Take(fetchNext).ToList();
                ViewBag.Count = context.sp_HT_NhacViec(string.Empty, maCongViec, searchString, thang, nam, maBuocDuyet).Count();
                TempData["Params"] = searchString + "," + (maCongViec ?? string.Empty) + "," + thang + "," + nam + "," + maBuocDuyet;
                if (Request.IsAjaxRequest())
                {
                    return PartialView("PartialIndex", nhacViecs.ToPagedList(currentPageIndex, fetchNext, true, (int)ViewBag.Count));
                }
                return View(nhacViecs.ToPagedList(currentPageIndex, fetchNext, true, (int)ViewBag.Count));
            }
            catch
            {
                return View("Error");
            }
        }

        private void FunThang(int value)
        {
            Dictionary<int, string> dics = new Dictionary<int, string>();
            for (int i = 1; i <= 12; i++)
            {
                dics[i] = i.ToString();
            }
            ViewData["lstThang"] = new SelectList(dics, "Key", "Value", value);
        }

        private void FunNam(int value)
        {
            Dictionary<int, string> dics = new Dictionary<int, string>();
            for (int i = (DateTime.Now.Year - 5); i < (DateTime.Now.Year + 5); i++)
            {
                dics[i] = i.ToString();
            }
            ViewData["lstNam"] = new SelectList(dics, "Key", "Value", value);
        }

        #region Binddata

        private void BindDataCongViec(string maCongViec)
        {
            var dsCongViec = (from cd in context.tbl_HT_CongViecCanDuyets
                              join cv in context.Sys_CongViecs on cd.maCongViec equals cv.maCongViec
                              select new
                              {
                                  maCongViec = cv.maCongViec,
                                  tenCongViec = cv.tenCongViec,
                              }).Distinct().ToList();

            Dictionary<string, string> dict = new Dictionary<string, string>();
            dict.Add("", "[Chọn]");

            foreach (var item in dsCongViec)
            {
                dict.Add(item.maCongViec, item.tenCongViec);
            }
            ViewBag.CongViec = new SelectList(dict, "Key", "Value", maCongViec);

        }

        #endregion

        #endregion
    }
}
