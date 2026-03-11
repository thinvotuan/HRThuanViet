using BatDongSan.Helper.Common;
using BatDongSan.Models.NhanSu;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace BatDongSan.Controllers.DanhMuc
{
    public class QLCongRaVaoController : Controller
    {
        public int start;
        public int offset;
        private LinqNhanSuDataContext nhanSuContext = new LinqNhanSuDataContext();
        //
        // GET: /QLCongRaVao/

        public ActionResult Index()
        {
            Session["countNhacViec"] = 0;
            try
            {
                thang(DateTime.Now.Month);
                nam(DateTime.Now.Year);
                TuNgay(1);
                DenNgay(10);

                ViewBag.listSite = new SelectList(new List<string>(), string.Empty, string.Empty);
                ViewBag.DanhSachMayChamCong = new SelectList(new List<string>(), string.Empty, string.Empty);
                return View("");
            }
            catch (Exception ex)
            {
                return View("error");
            }
        }

        public ActionResult LoadBangChamCongChiTiet(string qSearch, int thang, int nam, int _page = 0)
        {
            try
            {

            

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
            catch (Exception ex)
            {             
                return PartialView("error");
            }
        }

        public void PagingLoaderFullController(string url, int total, int page, string param)
        {
            var TotalRow = total;
            var currentPage = page;
            var PerPage = 100;
            var Params = param;
            var totalPage = (TotalRow / PerPage) + (TotalRow % PerPage > 0 ? 1 : 0);
            start = (page - 1) * PerPage;
            offset = PerPage;
            ViewData["page"] = page;
            ViewData["total"] = totalPage;
            ViewData["totalRow"] = TotalRow;
            ViewData["startIndex"] = start;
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
        private void nam(int value)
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

    }
}
