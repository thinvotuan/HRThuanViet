using System.Linq;
using System.Web;
using System.Web.Mvc;
using BatDongSan.Helper.Utils;
using BatDongSan.Models.NhanSu;
using BatDongSan.Models.PhieuDeNghi;
using BatDongSan.Models.HeThong;
using BatDongSan.Models.DanhMuc;
using System.Text;
using BatDongSan.Utils.Paging;
using BatDongSan.Helper.Common;
using System.Globalization;
using System;
using System.Collections.Generic;
using System.IO;
using System.Text.RegularExpressions;
using BatDongSan.Helper;
using NPOI.HSSF.UserModel;
using NPOI.SS.UserModel;
using NPOI.HSSF.Util;
using NPOI.HSSF.UserModel.Contrib;
using Worldsoft.Mvc.Web.Util;
using NPOI.SS.Util;

namespace BatDongSan.Controllers.TinhCong
{
    public class BangLuongCongNhanXayDungController : ApplicationController
    {
        // GET: /PhanCaNhanVien/
        LinqDanhMucDataContext linqDM = new LinqDanhMucDataContext();
        LinqNhanSuDataContext linqNS = new LinqNhanSuDataContext();
        LinqHeThongDataContext linqHT = new LinqHeThongDataContext();
        BangLuongCongNhanXayDungModel _recordTHC;
        tbl_NS_BangLuongCongNhanXayDung tongHopCong;
        public bool? permission;
        public const string taskIDSystem = "BangLuongCNXD";

        #region Danh sách phiếu tổng hợp công theo ngày
        public ActionResult Index(int? page, string searchString, string tuNgay, string denNgay, string trangThai)
        {
            try
            {
                #region Role user
                permission = GetPermission(taskIDSystem, BangPhanQuyen.QuyenXem);
                if (!permission.HasValue)
                    return View("LogIn");
                if (!permission.Value)
                    return View("AccessDenied");
                #endregion
                BindDataTrangThai(taskIDSystem);
                BindDataPhongBan(string.Empty);
                return View("Index");
            }
            catch (Exception ex)
            {
                return View("error");
            }
        }

        public ActionResult ViewIndex(string maCongTrinh, string qSearch, string tuNgay, string denNgay, string trangThai, int _page = 0)
        {
            try
            {
                #region Role user
                permission = GetPermission(taskIDSystem, BangPhanQuyen.QuyenXem);
                if (!permission.HasValue)
                    return View("LogIn");
                if (!permission.Value)
                    return View("AccessDenied");
                #endregion
                DateTime? fromDate = null;
                DateTime? toDate = null;
                if (!String.IsNullOrEmpty(tuNgay))
                {
                    fromDate = String.IsNullOrEmpty(tuNgay) ? (DateTime?)null : DateTime.ParseExact(tuNgay, "dd/MM/yyyy", CultureInfo.InvariantCulture);
                }
                if (!String.IsNullOrEmpty(denNgay))
                {
                    toDate = String.IsNullOrEmpty(denNgay) ? (DateTime?)null : DateTime.ParseExact(denNgay, "dd/MM/yyyy", CultureInfo.InvariantCulture);
                }

                int page = _page == 0 ? 1 : _page;
                int pIndex = page;
                int total;
                var datas = linqNS.sp_NS_BangLuongCongNhanXayDungTheoNgay_Index(maCongTrinh, trangThai, fromDate, toDate, qSearch, GetUser().manv, page, ConstantVariable.PAGING_ROWNUMBER_50).ToList();
                if (datas != null && datas.Count() > 0)
                {
                    total = (datas[0].tongSoDong ?? 0);
                }
                else
                {
                    total = 0;
                }
                PagingLoaderController(string.Empty, total, page, string.Empty);
                ViewData["lsDanhSach"] = datas;
                return PartialView("ViewIndex");
            }
            catch (Exception ex)
            {
                return View("error");
            }
        }
        #endregion

        #region Thêm, xóa, sửa phiếu tăng ca công nhân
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
                ThongTinPhieuTongHopCongTheoNgay(string.Empty);
                return View(_recordTHC);
            }
            catch (Exception ex)
            {
                return View("error");
            }
        }

        [HttpPost]
        [ValidateInput(false)]
        public ActionResult Create(FormCollection coll, IEnumerable<HttpPostedFileBase> fileDinhKems)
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
                BindDataToSave(coll, string.Empty);
                //FileUploading(coll, fileDinhKems);
                linqNS.tbl_NS_BangLuongCongNhanXayDungs.InsertOnSubmit(tongHopCong);
                linqNS.SubmitChanges();
                return RedirectToAction("Edit", new { id = tongHopCong.maPhieu });
            }
            catch (Exception ex)
            {
                return View("error");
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
                ThongTinPhieuTongHopCongTheoNgay(id);
                //Quy trình duyệt
                int trangThaiHT = (int?)linqHT.tbl_HT_DMNguoiDuyets.OrderByDescending(d => d.ID).Where(d => d.maPhieu == _recordTHC.MaPhieu).Select(d => d.trangThai).FirstOrDefault() ?? 0;
                ViewBag.TenTrangThaiDuyet = linqHT.tbl_HT_QuiTrinhDuyet_BuocDuyets.Where(d => d.id == trangThaiHT).Select(d => d.maBuocDuyet).FirstOrDefault() ?? string.Empty;
                ViewBag.URL = Request.Url.AbsoluteUri.ToString();
                var maBuocDuyet = linqHT.tbl_HT_DMNguoiDuyets.OrderByDescending(d => d.ID).Where(d => d.maPhieu == _recordTHC.MaPhieu).FirstOrDefault();
                ViewBag.TenBuocDuyet = linqHT.tbl_HT_QuiTrinhDuyet_BuocDuyets.Where(d => d.id == (maBuocDuyet == null ? 0 : maBuocDuyet.trangThai)).Select(d => d.maBuocDuyet).FirstOrDefault() ?? string.Empty;
                return View(_recordTHC);
            }
            catch (Exception ex)
            {
                return View("error");
            }
        }

        [HttpPost]
        [ValidateInput(false)]
        public ActionResult Edit(FormCollection coll, IEnumerable<HttpPostedFileBase> fileDinhKems)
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
                BindDataToSave(coll, coll.Get("MaPhieu"));
                //   FileUploading(coll, fileDinhKems);
                linqNS.SubmitChanges();
                return RedirectToAction("Edit", new { id = tongHopCong.maPhieu });
            }
            catch (Exception ex)
            {
                return View("error");
            }
        }

        [HttpPost]
        public ActionResult Delete(string id)
        {

            try
            {
                #region Role user
                permission = GetPermission(taskIDSystem, BangPhanQuyen.QuyenXoa);
                if (!permission.HasValue)
                    return View("LogIn");
                if (!permission.Value)
                    return View("AccessDenied");
                #endregion
                var delPB = linqNS.tbl_NS_BangLuongCongNhanXayDungs.Where(d => d.maPhieu == id).FirstOrDefault();
                linqNS.tbl_NS_BangLuongCongNhanXayDungs.DeleteOnSubmit(delPB);

                var delCT = linqNS.tbl_NS_BangLuongCongNhanXayDung_ChiTiets.Where(d => d.maPhieu == id);
                linqNS.tbl_NS_BangLuongCongNhanXayDung_ChiTiets.DeleteAllOnSubmit(delCT);

                var delND = linqNS.GetTable<tbl_HT_DMNguoiDuyet>().Where(d => d.maPhieu == id);
                linqNS.GetTable<tbl_HT_DMNguoiDuyet>().DeleteAllOnSubmit(delND);

                linqNS.SubmitChanges();
                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                return View("error");
            }

        }
        public void BindDataToSave(FormCollection col, string maPhieu)
        {
            if (string.IsNullOrEmpty(maPhieu))
            {
                tongHopCong = new tbl_NS_BangLuongCongNhanXayDung();
                tongHopCong.maPhieu = GenerateUtil.CheckLetter("BLCNXD", GetMax());
                tongHopCong.nguoiLap = GetUser().manv;
                tongHopCong.ngayLap = DateTime.Now;
                tongHopCong.maCongTrinh = col.Get("maCongTrinh");
                tongHopCong.maKyTinhLuong = col.Get("kyTinhLuong");
            }
            else
            {
                tongHopCong = linqNS.tbl_NS_BangLuongCongNhanXayDungs.Where(d => d.maPhieu == maPhieu).FirstOrDefault();
            }
            tongHopCong.thang = Convert.ToInt32(col.Get("thangTinhLuong"));
            tongHopCong.nam = Convert.ToInt32(col.Get("namTinhLuong"));
            var kyTLS = linqDM.HT_KyTinhLuongs.Where(d => d.maKyTinhLuong == tongHopCong.maKyTinhLuong).FirstOrDefault();
            string ngayBatDauTinh = (kyTLS.tuNgay < 10 ? ("0" + kyTLS.tuNgay.ToString()) : kyTLS.tuNgay.ToString()) + "/" + (tongHopCong.thang < 10 ? ("0" + tongHopCong.thang.ToString()) : tongHopCong.thang.ToString()) + "/" + tongHopCong.nam.ToString();
            string ngayKetThucTinh = string.Empty;
            if (kyTLS.denNgay > 27)
            {
                int year = tongHopCong.nam ?? DateTime.Now.Year;
                int month = tongHopCong.thang ?? DateTime.Now.Month;

                // Lấy ngày cuối cùng trong tháng
                int lastDay = DateTime.DaysInMonth(year, month);
                DateTime lastDate = new DateTime(year, month, lastDay);
                ngayKetThucTinh = lastDate.ToString("dd/MM/yyyy");
            }
            else
            {
                ngayKetThucTinh = (kyTLS.denNgay < 10 ? ("0" + kyTLS.denNgay.ToString()) : kyTLS.denNgay.ToString()) + "/" + (tongHopCong.thang < 10 ? ("0" + tongHopCong.thang.ToString()) : tongHopCong.thang.ToString()) + "/" + tongHopCong.nam.ToString();
            }
            tongHopCong.ngayBatDauTinh = DateTime.ParseExact(ngayBatDauTinh, "dd/MM/yyyy", null);
            tongHopCong.ngayKetThucTinh = DateTime.ParseExact(ngayKetThucTinh, "dd/MM/yyyy", null);
            tongHopCong.ghiChu = col.Get("GhiChu");
            //Insert danh sách công nhật tính công
            string[] maCongNhan = col.GetValues("maCongNhan");
            var delCN = linqNS.tbl_NS_BangLuongCongNhanXayDung_ChiTiets.Where(d => d.maPhieu == maPhieu);
            linqNS.tbl_NS_BangLuongCongNhanXayDung_ChiTiets.DeleteAllOnSubmit(delCN);
            if (maCongNhan != null && maCongNhan.Count() > 0)
            {
                List<tbl_NS_BangLuongCongNhanXayDung_ChiTiet> listCT = new List<tbl_NS_BangLuongCongNhanXayDung_ChiTiet>();
                tbl_NS_BangLuongCongNhanXayDung_ChiTiet ct;
                for (int i = 0; i < maCongNhan.Count(); i++)
                {
                    ct = new tbl_NS_BangLuongCongNhanXayDung_ChiTiet();
                    ct.maPhieu = tongHopCong.maPhieu;
                    ct.maCongNhan = maCongNhan[i];
                    ct.thang = Convert.ToInt32(col.GetValues("thang")[i]);
                    ct.nam = Convert.ToInt32(col.GetValues("nam")[i]);
                    ct.hoVaTenCN = col.GetValues("tenCongNhan")[i];
                    ct.tongNgayCong = string.IsNullOrEmpty(col.GetValues("tongNgayCong")[i]) ? 0 : Convert.ToDouble(col.GetValues("tongNgayCong")[i]);
                    ct.tongNgayTangCa = string.IsNullOrEmpty(col.GetValues("tongNgayTangCa")[i]) ? 0 : Convert.ToDouble(col.GetValues("tongNgayTangCa")[i]);
                    ct.heSoTangCa = string.IsNullOrEmpty(col.GetValues("heSoTangCa")[i]) ? 0 : Convert.ToDouble(col.GetValues("heSoTangCa")[i]);
                    ct.luongNgayCong = string.IsNullOrEmpty(col.GetValues("lươngNgayCong")[i]) ? 0 : Convert.ToDouble(col.GetValues("lươngNgayCong")[i]);
                    ct.luongTangCa = string.IsNullOrEmpty(col.GetValues("luongTangCa")[i]) ? 0 : Convert.ToDouble(col.GetValues("luongTangCa")[i]);
                    ct.luongThucNhan = string.IsNullOrEmpty(col.GetValues("luongThucNhan")[i]) ? 0 : Convert.ToDouble(col.GetValues("luongThucNhan")[i]);
                    ct.tienLuong = string.IsNullOrEmpty(col.GetValues("tienLuong")[i]) ? 0 : Convert.ToDouble(col.GetValues("tienLuong")[i]);
                    ct.tienTangCa = string.IsNullOrEmpty(col.GetValues("tienTangCa")[i]) ? 0 : Convert.ToDouble(col.GetValues("tienTangCa")[i]);
                    ct.ngayTinhCong = DateTime.ParseExact(col.GetValues("ngayTinhCong")[i], "dd/MM/yyyy", null);
                    ct.isGioHC = Convert.ToBoolean(col.GetValues("isHanhChinh")[i]);
                    ct.soGioCongChuan = string.IsNullOrEmpty(col.GetValues("gioCongChuanHC")[i]) ? 0 : Convert.ToDouble(col.GetValues("gioCongChuanHC")[i]);
                    listCT.Add(ct);
                }
                linqNS.tbl_NS_BangLuongCongNhanXayDung_ChiTiets.InsertAllOnSubmit(listCT);
            }
        }
        #endregion

        #region Thông tin bảng lương nhân viên xây dựng
        public void ThongTinPhieuTongHopCongTheoNgay(string maPhieu)
        {
            if (string.IsNullOrEmpty(maPhieu))
            {
                _recordTHC = new BangLuongCongNhanXayDungModel();
                _recordTHC.MaPhieu = GenerateUtil.CheckLetter("BLCNXD", GetMax());
                _recordTHC.NgayLap = DateTime.Now;
                _recordTHC.MaNhanVien = GetUser().manv;
                _recordTHC.TenNhanVien = HoVaTen(_recordTHC.MaNhanVien);
                _recordTHC.NgayLap = DateTime.Now;
                BindDataPhongBan(string.Empty);
                BindDataKyTinhLuong(string.Empty);
                Thang(DateTime.Now.Month);
                Nam(DateTime.Now.Year);
                ViewBag.Thang = DateTime.Now.Month;
                ViewBag.Nam = DateTime.Now.Year;
            }
            else
            {
                DMNguoiDuyetController nd = new DMNguoiDuyetController();
                _recordTHC = (from tc in linqNS.tbl_NS_BangLuongCongNhanXayDungs
                              join ltc in linqNS.GetTable<tbl_DM_PhongBanCongNhat>() on tc.maCongTrinh equals ltc.maPhongBan into dtDong
                              from ltc2 in dtDong.DefaultIfEmpty()

                              join ktl in linqNS.GetTable<HT_KyTinhLuong>() on tc.maKyTinhLuong equals ktl.maKyTinhLuong into dtDong2
                              from ktl2 in dtDong2.DefaultIfEmpty()
                              where tc.maPhieu == maPhieu
                              select new BangLuongCongNhanXayDungModel
                              {
                                  MaPhieu = tc.maPhieu,
                                  NgayLap = tc.ngayLap ?? DateTime.Now,
                                  MaNhanVien = tc.nguoiLap,
                                  TenNhanVien = HoVaTen(tc.nguoiLap),
                                  NgayBatDauTinh = tc.ngayBatDauTinh ?? DateTime.Now,
                                  NgayKetThucTinh = tc.ngayKetThucTinh ?? DateTime.Now,
                                  GhiChu = tc.ghiChu,
                                  MaQuiTrinhDuyet = tc.maQuiTrinhDuyet ?? 0,
                                  Duyet = nd.GetDetailByMaPhieuTheoQuiTrinhDong(tc.maPhieu, tc.maQuiTrinhDuyet ?? 0),
                                  MaCongTrinh = tc.maCongTrinh,
                                  TenCongTrinh = ltc2.tenPhongBan,
                                  Thang = tc.thang ?? DateTime.Now.Month,
                                  Nam = tc.nam ?? DateTime.Now.Year,
                                  MaKyTinhLuong = tc.maKyTinhLuong,
                                  TenKyTinhLuong = ktl2.tenKyTinhLuong,
                              }).FirstOrDefault();
                HienThiChiTietCongNhat(_recordTHC.MaCongTrinh, string.Format("{0:dd/MM/yyyy}", _recordTHC.NgayBatDauTinh), string.Format("{0:dd/MM/yyyy}", _recordTHC.NgayKetThucTinh), maPhieu);
                BindDataPhongBan(_recordTHC.MaCongTrinh);
                Thang(_recordTHC.Thang);
                Nam(_recordTHC.Nam);
            }
        }

        public string GetMax()
        {
            return linqNS.tbl_NS_BangLuongCongNhanXayDungs.OrderByDescending(d => d.ngayLap).Select(d => d.maPhieu).FirstOrDefault();
        }
        #endregion

        #region Load danh sách công nhật
        public ActionResult LoadPartialChiTietCongNhat(string maCongTrinh, string ngayBatDauTinh, string ngayKetThucTinh, string maKyTinhLuong, int thangTinhLuong, int namTinhLuong)
        {
            try
            {
                var kyTLS = linqDM.HT_KyTinhLuongs.Where(d => d.maKyTinhLuong == maKyTinhLuong).FirstOrDefault();
                ngayBatDauTinh = (kyTLS.tuNgay < 10 ? ("0" + kyTLS.tuNgay.ToString()) : kyTLS.tuNgay.ToString()) + "/" + (thangTinhLuong < 10 ? ("0" + thangTinhLuong.ToString()) : thangTinhLuong.ToString()) + "/" + namTinhLuong.ToString();
                if (kyTLS.denNgay > 27)
                {
                    int year = namTinhLuong;
                    int month = thangTinhLuong;

                    // Lấy ngày cuối cùng trong tháng
                    int lastDay = DateTime.DaysInMonth(year, month);
                    DateTime lastDate = new DateTime(year, month, lastDay);
                    ngayKetThucTinh = lastDate.ToString("dd/MM/yyyy");
                }
                else
                {
                    ngayKetThucTinh = (kyTLS.denNgay < 10 ? ("0" + kyTLS.denNgay.ToString()) : kyTLS.denNgay.ToString()) + "/" + (thangTinhLuong < 10 ? ("0" + thangTinhLuong.ToString()) : thangTinhLuong.ToString()) + "/" + namTinhLuong.ToString();
                }
                HienThiChiTietCongNhat(maCongTrinh, ngayBatDauTinh, ngayKetThucTinh, string.Empty);
                return PartialView("Partial_CongNhat");
            }
            catch (Exception ex)
            {
                return Json(ex.Message.ToString());
            }
        }

        public void HienThiChiTietCongNhat(string maCongTrinh, string ngayBatDauTinh, string ngayKetThucTinh, string maPhieu)
        {
            DateTime? fromDate = null;
            DateTime? toDate = null;
            if (!String.IsNullOrEmpty(ngayBatDauTinh))
            {
                fromDate = String.IsNullOrEmpty(ngayBatDauTinh) ? (DateTime?)null : DateTime.ParseExact(ngayBatDauTinh, "dd/MM/yyyy", CultureInfo.InvariantCulture);
            }
            if (!String.IsNullOrEmpty(ngayKetThucTinh))
            {
                toDate = String.IsNullOrEmpty(ngayKetThucTinh) ? (DateTime?)null : DateTime.ParseExact(ngayKetThucTinh, "dd/MM/yyyy", CultureInfo.InvariantCulture);
            }
            var listChiTiet = linqNS.sp_NS_BangLuongCongNhanXayDung_TinhToan(maCongTrinh, fromDate.Value.Month, fromDate.Value.Year, fromDate, toDate, maPhieu).ToList();
            ViewBag.ListChiTiet = listChiTiet;
            ViewBag.NgayBatDau = fromDate.Value.Day;
            ViewBag.NgayKetThuc = toDate.Value.Day;
            ViewBag.Thang = fromDate.Value.Month;
            var listCNGroup = listChiTiet.GroupBy(d => new { d.maCongNhan, d.tenCongNhan }).Select(g => new GroupCongNhanChiTiet
            {
                MaCongNhan = g.Key.maCongNhan,
                TenCongNhan = g.Key.tenCongNhan,
                SoLuongGroup = 2
            }).ToList();
            ViewBag.ListGroupCN = listCNGroup;
            ViewBag.NgayBatDauTinh = fromDate;
            ViewBag.NgayKetThucTinh = toDate;
        }
        #endregion

        #region Binddata Combobox
        private void BindDataPhongBan(string maPhongBan)
        {

            Dictionary<string, string> dict = new Dictionary<string, string>();
            dict.Add("", "Chọn công trình");
            var listBP = linqDM.sp_NS_DanhSachPhongBanCongNhat_Index(string.Empty, GetUser().manv, null).ToList();
            foreach (var item in listBP)
            {
                dict.Add(item.maPhongBan, item.tenPhongBan);
            }
            ViewBag.PhongBans = new SelectList(dict, "Key", "Value", maPhongBan);
        }

        private void BindDataKyTinhLuong(string maKyTL)
        {

            Dictionary<string, string> dict = new Dictionary<string, string>();
            dict.Add("", "Chọn kỳ tính lương");
            var listBP = linqDM.HT_KyTinhLuongs.ToList();
            foreach (var item in listBP)
            {
                dict.Add(item.maKyTinhLuong, item.tenKyTinhLuong);
            }
            ViewBag.KyTinhLuong = new SelectList(dict, "Key", "Value", maKyTL);
        }


        public void Thang(int value)
        {
            Dictionary<int, string> dics = new Dictionary<int, string>();
            for (int i = 1; i < 13; i++)
            {
                dics[i] = i.ToString();
            }
            ViewData["lstThang"] = new SelectList(dics, "Key", "Value", value);
        }

        public void Nam(int value)
        {
            Dictionary<int, string> dics = new Dictionary<int, string>();
            for (int i = (DateTime.Now.Year - 1); i < (DateTime.Now.Year + 2); i++)
            {
                dics[i] = i.ToString();
            }
            ViewData["lstNam"] = new SelectList(dics, "Key", "Value", value);
        }

        #endregion

        #region Đính kèm file
        private bool FileUploading(FormCollection collection, IEnumerable<HttpPostedFileBase> files)
        {
            try
            {
                files = files.Where(s => s != null).OrderBy(o => o.FileName);
                string[] nameacceptable = collection.GetValues("nameaccept");
                string[] thumbnails = collection.GetValues("thumbnail");
                List<tbl_FileDinhKem> taiLieus = new List<tbl_FileDinhKem>();
                foreach (var file in files)
                {
                    if (file != null)
                    {
                        tbl_FileDinhKem taiLieu = new tbl_FileDinhKem();
                        var date = DateTime.Now.ToString("yyyyMMdd-HHMMss");
                        string filePath = "/FileUploads/BangTHCTN/";

                        //Tạo tên mới cho file upload
                        string Generatedname = date.ToString() + file.FileName;
                        Directory.CreateDirectory(filePath);
                        var filePathOriginal = Server.MapPath(filePath);
                        if (nameacceptable.Contains(file.FileName))
                        {
                            string savedFileName = Path.Combine(filePathOriginal, Generatedname);
                            taiLieu.controller = GenerateUtil.GetRouteData().Controller;// Get Tên controller
                            taiLieu.Action = GenerateUtil.GetRouteData().Action; //Get Tên Action
                            taiLieu.savedFileName = date.ToString() + file.FileName;
                            taiLieu.maNguoiUpLoad = GetUser().manv;
                            taiLieu.ngayLap = DateTime.Now;
                            taiLieu.tenNguoiUpLoad = (string)Session["TenNhanVien"];
                            taiLieu.originalFileName = file.FileName;
                            taiLieu.savedFileName = Generatedname;
                            taiLieu.taiLieuURL = filePath + Generatedname;
                            taiLieu.identification = tongHopCong.maPhieu;
                            if (Array.Exists(thumbnails, s => s.Contains(file.FileName)) && file.ContentType.Contains("image") == false)
                            {
                                string thumbnail = thumbnails.Where(s => s.Contains(file.FileName)).First();
                                //Tách giá trị value thumbnail thành 2 phần 1-Tên file, 2-Tên đường dẫn thumbnail
                                taiLieu.thumbnailURL = Regex.Split(thumbnail, "-SplitPoint-").Last();
                            }
                            else
                            {
                                if (file.ContentType.Contains("image"))
                                {
                                    taiLieu.thumbnailURL = "/FileUploads/BangTHCTN/" + Generatedname;
                                }
                            }
                            file.SaveAs(savedFileName);
                            taiLieus.Add(taiLieu);
                            int Index = Array.IndexOf(nameacceptable, file.FileName);
                            Array.Clear(nameacceptable, Index, 1);
                        }
                    }
                }
                linqNS.tbl_FileDinhKems.InsertAllOnSubmit(taiLieus);
                return true;
            }
            catch (Exception ex)
            {
                SaveActiveHistory(ex.Message);
                return false;
            }

        }

        public ActionResult Download(int id)
        {
            try
            {
                var taiLieu = linqNS.tbl_FileDinhKems.Where(s => s.id == id).FirstOrDefault();
                string savedFileName = Path.Combine("/FileUploads/BangTHCTN/", taiLieu.savedFileName);
                return new DownloadResult { VirtualPath = savedFileName, FileDownloadName = taiLieu.originalFileName };
            }
            catch
            {
                return Json("");
            }
        }

        [HttpPost]
        public ActionResult DeleteFile(int id)
        {
            try
            {
                var fileDinhkem = linqNS.tbl_FileDinhKems.Where(s => s.id == id).FirstOrDefault();
                linqNS.tbl_FileDinhKems.DeleteOnSubmit(fileDinhkem);
                linqNS.SubmitChanges();
                System.IO.File.Delete(Server.MapPath(fileDinhkem.taiLieuURL));
                return Json(String.Empty);
            }
            catch
            {
                return View();
            }
        }
        #endregion

        #region  Xuất file bảng lương nhân viên theo bộ phận
        public void XuatFileBLNVXayDung(string maPhieu)
        {
            try
            {
                #region Role user
                permission = GetPermission(taskIDSystem, BangPhanQuyen.QuyenXem);
                if (!permission.HasValue)
                    return;
                if (!permission.Value)
                    return;
                #endregion
                ThongTinPhieuTongHopCongTheoNgay(maPhieu);
                var filename = "";
                var virtualPath = HttpRuntime.AppDomainAppVirtualPath;
                var fileStream = new FileStream(System.Web.HttpContext.Current.Server.MapPath(virtualPath + @"\Content\Report\ReportTemplateBLCN.xls"), FileMode.Open, FileAccess.Read);
                var workbook = new HSSFWorkbook(fileStream, true);
                filename += "BangLuongNhanVienXayDung_" + _recordTHC.NgayBatDauTinh.Value.Month + "_" + _recordTHC.NgayBatDauTinh.Value.Year + ".xls";

                #region format style excel cell
                /*style title start*/
                //tạo font cho các title
                //font tiêu đề 
                HSSFFont hFontTieuDe = (HSSFFont)workbook.CreateFont();
                hFontTieuDe.FontHeightInPoints = 11;
                hFontTieuDe.Boldweight = 100 * 10;
                hFontTieuDe.FontName = "Times New Roman";
                //hFontTieuDe.Color = HSSFColor.BLUE.index;

                //font tiêu đề 
                HSSFFont hFontTieuDeUnderline = (HSSFFont)workbook.CreateFont();
                hFontTieuDeUnderline.FontHeightInPoints = 11;
                hFontTieuDeUnderline.Boldweight = 100 * 10;
                hFontTieuDeUnderline.FontName = "Times New Roman";
                hFontTieuDeUnderline.Underline = 1;
                //hFontTieuDe.Color = HSSFColor.BLUE.index;


                HSSFFont hFontTieuDeItalic = (HSSFFont)workbook.CreateFont();
                hFontTieuDeItalic.FontHeightInPoints = 11;
                //hFontTieuDeItalic.Boldweight = 100 * 10;
                hFontTieuDeItalic.FontName = "Times New Roman";
                hFontTieuDeItalic.IsItalic = true;
                //hFontTieuDe.Color = HSSFColor.BLUE.index;


                HSSFFont hFontTieuDeLarge = (HSSFFont)workbook.CreateFont();
                hFontTieuDeLarge.FontHeightInPoints = 16;
                hFontTieuDeLarge.Boldweight = 100 * 10;
                hFontTieuDeLarge.FontName = "Times New Roman";
                //hFontTieuDeLarge.Color = HSSFColor.BLUE.index;

                //font tiêu đề 
                HSSFFont hFontTongGiaTriHT = (HSSFFont)workbook.CreateFont();
                hFontTongGiaTriHT.FontHeightInPoints = 11;
                hFontTongGiaTriHT.Boldweight = (short)FontBoldWeight.BOLD;
                hFontTongGiaTriHT.FontName = "Times New Roman";
                hFontTongGiaTriHT.Color = HSSFColor.BLACK.index;

                //font thông tin bảng tính
                HSSFFont hFontTT = (HSSFFont)workbook.CreateFont();
                hFontTT.IsItalic = true;
                hFontTT.Boldweight = (short)FontBoldWeight.BOLD;
                hFontTT.Color = HSSFColor.BLACK.index;
                hFontTT.FontName = "Times New Roman";
                hFontTieuDe.FontHeightInPoints = 11;

                //font chứ hoa đậm
                HSSFFont hFontNommalUpper = (HSSFFont)workbook.CreateFont();
                hFontNommalUpper.Boldweight = (short)FontBoldWeight.BOLD;
                hFontNommalUpper.Color = HSSFColor.BLACK.index;
                hFontNommalUpper.FontName = "Times New Roman";

                //font chữ bình thường
                HSSFFont hFontNommal = (HSSFFont)workbook.CreateFont();
                hFontNommal.Color = HSSFColor.BLACK.index;
                hFontNommal.FontName = "Times New Roman";

                //font chữ bình thường đậm
                HSSFFont hFontNommalBold = (HSSFFont)workbook.CreateFont();
                hFontNommalBold.Color = HSSFColor.BLACK.index;
                hFontNommalBold.Boldweight = (short)FontBoldWeight.BOLD;
                hFontNommalBold.FontName = "Times New Roman";

                //tạo font cho các title end

                //Set style
                var styleTitle = workbook.CreateCellStyle();
                styleTitle.SetFont(hFontTieuDe);
                styleTitle.Alignment = HorizontalAlignment.LEFT;

                //Set styleUnderline
                var styleTitleUnderline = workbook.CreateCellStyle();
                styleTitleUnderline.SetFont(hFontTieuDeUnderline);
                styleTitleUnderline.Alignment = HorizontalAlignment.LEFT;

                //Set style In nghiêng
                var styleTitleItalic = workbook.CreateCellStyle();
                styleTitleItalic.SetFont(hFontTieuDeItalic);
                styleTitleItalic.Alignment = HorizontalAlignment.LEFT;

                //Set style Large font
                var styleTitleLarge = workbook.CreateCellStyle();
                styleTitleLarge.SetFont(hFontTieuDeLarge);
                styleTitleLarge.Alignment = HorizontalAlignment.LEFT;

                //style infomation
                var styleInfomation = workbook.CreateCellStyle();
                styleInfomation.SetFont(hFontTT);
                styleInfomation.Alignment = HorizontalAlignment.LEFT;

                //style header
                var styleheadedColumnTable = workbook.CreateCellStyle();
                styleheadedColumnTable.SetFont(hFontNommalUpper);
                styleheadedColumnTable.WrapText = true;
                styleheadedColumnTable.BorderBottom = CellBorderType.THIN;
                styleheadedColumnTable.BorderLeft = CellBorderType.THIN;
                styleheadedColumnTable.BorderRight = CellBorderType.THIN;
                styleheadedColumnTable.BorderTop = CellBorderType.THIN;
                styleheadedColumnTable.VerticalAlignment = VerticalAlignment.CENTER;
                styleheadedColumnTable.Alignment = HorizontalAlignment.CENTER;

                //style sum cell
                var styleCellSumary = workbook.CreateCellStyle();
                styleCellSumary.SetFont(hFontNommalUpper);
                styleCellSumary.WrapText = true;
                styleCellSumary.BorderBottom = CellBorderType.THIN;
                styleCellSumary.BorderLeft = CellBorderType.THIN;
                styleCellSumary.BorderRight = CellBorderType.THIN;
                styleCellSumary.BorderTop = CellBorderType.THIN;
                styleCellSumary.VerticalAlignment = VerticalAlignment.CENTER;
                styleCellSumary.Alignment = HorizontalAlignment.RIGHT;

                var styleHeading1 = workbook.CreateCellStyle();
                styleHeading1.SetFont(hFontNommalBold);
                styleHeading1.WrapText = true;
                styleHeading1.BorderBottom = CellBorderType.THIN;
                styleHeading1.BorderLeft = CellBorderType.THIN;
                styleHeading1.BorderRight = CellBorderType.THIN;
                styleHeading1.BorderTop = CellBorderType.THIN;
                styleHeading1.VerticalAlignment = VerticalAlignment.CENTER;
                styleHeading1.Alignment = HorizontalAlignment.LEFT;

                var hStyleConLeft = (HSSFCellStyle)workbook.CreateCellStyle();
                hStyleConLeft.SetFont(hFontNommal);
                hStyleConLeft.VerticalAlignment = VerticalAlignment.TOP;
                hStyleConLeft.Alignment = HorizontalAlignment.LEFT;
                hStyleConLeft.WrapText = true;
                hStyleConLeft.BorderBottom = CellBorderType.THIN;
                hStyleConLeft.BorderLeft = CellBorderType.THIN;
                hStyleConLeft.BorderRight = CellBorderType.THIN;
                hStyleConLeft.BorderTop = CellBorderType.THIN;

                var hStyleConRight = (HSSFCellStyle)workbook.CreateCellStyle();
                hStyleConRight.SetFont(hFontNommal);
                hStyleConRight.VerticalAlignment = VerticalAlignment.TOP;
                hStyleConRight.Alignment = HorizontalAlignment.RIGHT;
                hStyleConRight.BorderBottom = CellBorderType.THIN;
                hStyleConRight.BorderLeft = CellBorderType.THIN;
                hStyleConRight.BorderRight = CellBorderType.THIN;
                hStyleConRight.BorderTop = CellBorderType.THIN;


                var hStyleConCenter = (HSSFCellStyle)workbook.CreateCellStyle();
                hStyleConCenter.SetFont(hFontNommal);
                hStyleConCenter.VerticalAlignment = VerticalAlignment.TOP;
                hStyleConCenter.Alignment = HorizontalAlignment.CENTER;
                hStyleConCenter.BorderBottom = CellBorderType.THIN;
                hStyleConCenter.BorderLeft = CellBorderType.THIN;
                hStyleConCenter.BorderRight = CellBorderType.THIN;
                hStyleConCenter.BorderTop = CellBorderType.THIN;
                //set style end
                #endregion

                //Khai báo row            
                var sheet = workbook.CreateSheet("BangLuongNhanVienXayDung");

                //Khai báo row đầu tiên
                int firstRowNumber = 4;

                string cellTitleMain = "BẢNG TỔNG HỢP LƯƠNG CÔNG NHÂN THÁNG " + _recordTHC.NgayBatDauTinh.Value.Month + "/" + _recordTHC.NgayBatDauTinh.Value.Year;
                var titleCellTitleMain = HSSFCellUtil.CreateCell(sheet.CreateRow(1), 3, cellTitleMain.ToUpper());
                titleCellTitleMain.CellStyle = styleTitle;
                titleCellTitleMain.Row.Height = 300;
                firstRowNumber++;

                string cellTenCty = "Công trình: " + _recordTHC.TenCongTrinh + "";
                var titleCellCty = HSSFCellUtil.CreateCell(sheet.CreateRow(2), 0, cellTenCty.ToUpper());
                titleCellCty.CellStyle = styleTitle;

                string cellTuNgay = "Từ ngày: " + string.Format("{0:dd/MM/yyyy}", _recordTHC.NgayBatDauTinh) + "";
                var titleTuNgay = HSSFCellUtil.CreateCell(sheet.CreateRow(3), 0, cellTuNgay.ToUpper());
                titleTuNgay.CellStyle = styleTitle;

                string cellDenNgay = "Đến ngày: " + string.Format("{0:dd/MM/yyyy}", _recordTHC.NgayKetThucTinh) + "";
                var titleDenNgay = HSSFCellUtil.CreateCell(sheet.CreateRow(4), 0, cellDenNgay.ToUpper());
                titleDenNgay.CellStyle = styleTitle;

                DateTime? ngayBatDau = _recordTHC.NgayBatDauTinh;
                DateTime? ngayKetThuc = _recordTHC.NgayKetThucTinh;
                int? thang = ngayBatDau == null ? (int?)null : ngayBatDau.Value.Month;
                string chuoiThang = "0";
                if (thang < 10)
                {
                    chuoiThang = chuoiThang + thang.ToString();
                }
                else
                {
                    chuoiThang = thang.ToString();
                }
                var list1 = new List<string>();
                list1.Add("STT");
                list1.Add("Họ tên");
                list1.Add("Đơn giá lương/Đơn giá TC");
                if (ngayBatDau != null)
                {
                    for (int ngay = ngayBatDau.Value.Day; ngay <= (ngayKetThuc.Value.Day); ngay++)
                    {
                        string chuoiHT = ngay.ToString();
                        if (ngay < 10)
                        {
                            chuoiHT = "0" + ngay.ToString();
                        }
                        string chuoiKQ = chuoiHT + "/" + chuoiThang;
                        list1.Add("" + chuoiKQ + "");
                    }
                }
                list1.Add("Ngày công/Giờ TC");
                list1.Add("Lương/Lương TC");
                list1.Add("Thực nhận");
                // list1.Add("Thực nhận");

                //list1.Add("Tổng ngày công");
                //list1.Add("Tổng giờ tăng ca");
                //list1.Add("Hệ số tăng ca");
                //list1.Add("Đơn giá lương");
                //list1.Add("Đơn giá tăng ca");
                //list1.Add("Lương ngày công");
                //list1.Add("Lương tăng ca");
                //list1.Add("Lương thực nhận");

                var idRowStart = firstRowNumber; // bat dau o dong thu 4
                var headerRow = sheet.CreateRow(idRowStart);
                int rowend = idRowStart;
                ReportHelperExcel.CreateHeaderRow(headerRow, 0, styleheadedColumnTable, list1);

                sheet.SetColumnWidth(0, 5 * 210);
                sheet.SetColumnWidth(1, 20 * 210);
                sheet.SetColumnWidth(2, 20 * 210);
                int j = 3;
                int bienLuongTN = 1;
                if (ngayBatDau != null)
                {
                    for (int ngay = ngayBatDau.Value.Day; ngay <= (ngayKetThuc.Value.Day); ngay++)
                    {
                        sheet.SetColumnWidth(j, 10 * 210);
                        j++;
                        bienLuongTN++;
                    }
                }
                sheet.SetColumnWidth(j++, 20 * 210);
                sheet.SetColumnWidth(j++, 20 * 210);
                sheet.SetColumnWidth(j++, 20 * 210);

                idRowStart++;
                var listCT = ViewBag.ListChiTiet as List<BatDongSan.Models.NhanSu.sp_NS_BangLuongCongNhanXayDung_TinhToanResult>;
                int i = 1;
                var listGroupCN = ViewBag.ListGroupCN as List<BatDongSan.Models.PhieuDeNghi.GroupCongNhanChiTiet>;
                var bienMerce = 0;
                Row rowC = null;
                Row rowTN = null;
                int idRowStartTN = 0;
                int dem = 0;
                foreach (var item in listGroupCN)
                {
                    DateTime? ngayBatDauXuLy = ngayBatDau;
                    var luongCN = listCT.Where(d => d.maCongNhan == item.MaCongNhan).ToList();

                    dem = 0;
                    // idRowStart++;
                    bienMerce = 2;
                    rowC = sheet.CreateRow(idRowStart);
                    sheet.AddMergedRegion(new CellRangeAddress(idRowStart, idRowStart + 1, 0, 0));
                    if (dem == 0)
                    {
                        rowTN = sheet.CreateRow(idRowStart);
                        idRowStartTN = idRowStart;
                    }

                    var headerRow_ABC = sheet.CreateRow(idRowStart);
                    string bienKQ = i.ToString();
                    ReportHelperExcel.SetAlignment(rowC, dem++, bienKQ, hStyleConCenter);

                    sheet.AddMergedRegion(new CellRangeAddress(idRowStart, idRowStart + 1, 1, 1));
                    ReportHelperExcel.SetAlignment(rowC, dem++, item.TenCongNhan, hStyleConLeft);
                    for (int k = 1; k <= bienMerce; k++)
                    {
                        if (k == 1)
                        {
                            ReportHelperExcel.SetAlignment(rowC, dem++, luongCN == null ? 0 : (luongCN.Where(d => d.isGioHC == true).Select(d => d.lươngNgayCong).FirstOrDefault() ?? 0), hStyleConRight);
                            if (ngayBatDau != null)
                            {
                                for (int ngay = ngayBatDau.Value.Day; ngay <= (ngayKetThuc.Value.Day); ngay++)
                                {
                                    var giaTriTN = listCT.Where(d => d.maCongNhan == item.MaCongNhan && d.isGioHC == true && d.ngayTinhCong.Value.Day == ngayBatDauXuLy.Value.Day && d.ngayTinhCong.Value.Month == ngayBatDauXuLy.Value.Month && d.ngayTinhCong.Value.Year == ngayBatDauXuLy.Value.Year).FirstOrDefault();
                                    ReportHelperExcel.SetAlignment(rowC, dem++, giaTriTN == null ? 0 : giaTriTN.tongNgayCong, hStyleConRight);
                                    ngayBatDauXuLy = ngayBatDauXuLy.Value.AddDays(1);
                                }
                                double tongNgayCong = listCT.Where(d => d.maCongNhan == item.MaCongNhan && d.isGioHC == true).Sum(d => d.tongNgayCong) ?? 0;
                                double lươngNgayCong = listCT.Where(d => d.maCongNhan == item.MaCongNhan && d.isGioHC == true).Sum(d => d.tienLuong) ?? 0;
                                ReportHelperExcel.SetAlignment(rowC, dem++, tongNgayCong, hStyleConRight);
                                ReportHelperExcel.SetAlignment(rowC, dem++, lươngNgayCong, hStyleConRight);
                                dem = 2;
                                idRowStart++;
                                rowC = sheet.CreateRow(idRowStart);
                            }
                        }
                        if (k == 2)
                        {
                            ReportHelperExcel.SetAlignment(rowC, dem++, luongCN == null ? 0 : (luongCN.Where(d => d.isGioHC == false).Select(d => d.lươngNgayCong).FirstOrDefault() ?? 0), hStyleConRight);
                            if (ngayBatDau != null)
                            {
                                for (int ngay = ngayBatDau.Value.Day; ngay <= (ngayKetThuc.Value.Day); ngay++)
                                {
                                    var giaTriTN = listCT.Where(d => d.maCongNhan == item.MaCongNhan && d.isGioHC == false && d.ngayTinhCong.Value.Day == ngayBatDauXuLy.Value.Day && d.ngayTinhCong.Value.Month == ngayBatDauXuLy.Value.Month && d.ngayTinhCong.Value.Year == ngayBatDauXuLy.Value.Year).FirstOrDefault();
                                    ReportHelperExcel.SetAlignment(rowC, dem++, giaTriTN == null ? 0 : giaTriTN.tongNgayCong, hStyleConRight);
                                    ngayBatDauXuLy = ngayBatDauXuLy.Value.AddDays(ngay);
                                }
                                double tongNgayTangCa = listCT.Where(d => d.maCongNhan == item.MaCongNhan && d.isGioHC == false).Sum(d => d.tongNgayCong) ?? 0;
                                double luongTangCa = listCT.Where(d => d.maCongNhan == item.MaCongNhan && d.isGioHC == false).Sum(d => d.tienLuong) ?? 0;
                                ReportHelperExcel.SetAlignment(rowC, dem++, tongNgayTangCa, hStyleConRight);
                                ReportHelperExcel.SetAlignment(rowC, dem++, luongTangCa, hStyleConRight);
                                dem = 2;
                                idRowStart++;
                                rowC = sheet.CreateRow(idRowStart);
                            }
                        }
                    }
                    if (dem == 0)
                    {
                    }
                    double luongTN = (listCT == null ? 0 : listCT.Where(d => d.maCongNhan == item.MaCongNhan).Sum(d => d.tienLuong) ?? 0);
                    sheet.AddMergedRegion(new CellRangeAddress(idRowStartTN, idRowStartTN + 1, bienLuongTN + 4, bienLuongTN + 4));
                    ReportHelperExcel.SetAlignment(rowTN, 20, luongTN, hStyleConRight);
                    i++;
                }

                int demT = 0;
                // idRowStart++;
                Row rowT = sheet.CreateRow(idRowStart);

                CellRangeAddress cellRangeAddressT = new CellRangeAddress(idRowStart, idRowStart, demT, demT + 2);
                sheet.AddMergedRegion(cellRangeAddressT);
                ReportHelperExcel.SetAlignment(rowT, demT++, "TỔNG CỘNG", styleCellSumary);
                for (int ngay = ngayBatDau.Value.Day; ngay <= (ngayKetThuc.Value.Day); ngay++)
                {
                    ReportHelperExcel.SetAlignment(rowT, demT++, "", styleCellSumary);
                }
                ReportHelperExcel.SetAlignment(rowT, demT++, "", styleCellSumary);
                ReportHelperExcel.SetAlignment(rowT, demT++, "", styleCellSumary);
                ReportHelperExcel.SetAlignment(rowT, demT++, "", styleCellSumary);
                ReportHelperExcel.SetAlignment(rowT, demT++, "", styleCellSumary);
                ReportHelperExcel.SetAlignment(rowT, demT++, String.Format("{0:#,##0}", listCT.Sum(d => d.tienLuong)), styleCellSumary);

                //idRowStart = idRowStart + 2;
                //string cellFooterSoTien = "(" + CharacterHelper.DocTienBangChu((decimal)TongThuclanh, string.Empty) + ")";
                //var titleCellFooterSoTien = HSSFCellUtil.CreateCell(sheet.CreateRow(idRowStart), 5, cellFooterSoTien);
                //titleCellFooterSoTien.CellStyle = styleTitleItalic;

                idRowStart = idRowStart + 2;
                string cellFooterNgayLap = "Tp.Hồ Chí Minh, ngày   tháng  năm " + DateTime.Now.Year;
                var titleCellFooterNgayLap = HSSFCellUtil.CreateCell(sheet.CreateRow(idRowStart), 6, cellFooterNgayLap);
                titleCellFooterNgayLap.CellStyle = styleTitleItalic;

                //idRowStart = idRowStart + 2;
                //string cellFooterPTC = "PHÒNG TỔ CHỨC CB-LĐ";
                //var titleCellFooterPTC = HSSFCellUtil.CreateCell(sheet.CreateRow(idRowStart), 1, cellFooterPTC);
                //titleCellFooterPTC.CellStyle = styleTitle;

                //string cellFooterKT = "PHÒNG TÀI CHÍNH KẾ TOÁN";
                //var titleCellFooterKT = HSSFCellUtil.CreateCell(sheet.GetRow(idRowStart), 3, cellFooterKT);
                //titleCellFooterKT.CellStyle = styleTitle;

                //string cellFooterTGD = "TỔNG GIÁM ĐỐC";
                //var titleCellFooterTGD = HSSFCellUtil.CreateCell(sheet.GetRow(idRowStart), 7, cellFooterTGD);
                //titleCellFooterTGD.CellStyle = styleTitle;


                var stream = new MemoryStream();
                workbook.Write(stream);

                Response.ContentType = "application/vnd.ms-excel";
                Response.AddHeader("Content-Disposition", string.Format("attachment;filename={0}", filename));
                Response.Clear();

                Response.BinaryWrite(stream.GetBuffer());
                Response.End();
            }
            catch (Exception ex)
            {
                return;
            }
        }
        #endregion

        #region Xuất file chấm công xây dựng
        public void XuatFileCCXayDung(string maPhieu)
        {
            try
            {
                #region Role user
                permission = GetPermission(taskIDSystem, BangPhanQuyen.QuyenXem);
                if (!permission.HasValue)
                    return;
                if (!permission.Value)
                    return;
                #endregion
                ThongTinPhieuTongHopCongTheoNgay(maPhieu);
                var filename = "";
                var virtualPath = HttpRuntime.AppDomainAppVirtualPath;
                var fileStream = new FileStream(System.Web.HttpContext.Current.Server.MapPath(virtualPath + @"\Content\Report\ReportTemplateBLCN.xls"), FileMode.Open, FileAccess.Read);
                var workbook = new HSSFWorkbook(fileStream, true);
                filename += "BangTongHopCongXayDung_" + _recordTHC.NgayBatDauTinh.Value.Month + "_" + _recordTHC.NgayBatDauTinh.Value.Year + ".xls";

                #region format style excel cell
                /*style title start*/
                //tạo font cho các title
                //font tiêu đề 
                HSSFFont hFontTieuDe = (HSSFFont)workbook.CreateFont();
                hFontTieuDe.FontHeightInPoints = 11;
                hFontTieuDe.Boldweight = 100 * 10;
                hFontTieuDe.FontName = "Times New Roman";
                //hFontTieuDe.Color = HSSFColor.BLUE.index;

                //font tiêu đề 
                HSSFFont hFontTieuDeUnderline = (HSSFFont)workbook.CreateFont();
                hFontTieuDeUnderline.FontHeightInPoints = 11;
                hFontTieuDeUnderline.Boldweight = 100 * 10;
                hFontTieuDeUnderline.FontName = "Times New Roman";
                hFontTieuDeUnderline.Underline = 1;
                //hFontTieuDe.Color = HSSFColor.BLUE.index;


                HSSFFont hFontTieuDeItalic = (HSSFFont)workbook.CreateFont();
                hFontTieuDeItalic.FontHeightInPoints = 11;
                //hFontTieuDeItalic.Boldweight = 100 * 10;
                hFontTieuDeItalic.FontName = "Times New Roman";
                hFontTieuDeItalic.IsItalic = true;
                //hFontTieuDe.Color = HSSFColor.BLUE.index;


                HSSFFont hFontTieuDeLarge = (HSSFFont)workbook.CreateFont();
                hFontTieuDeLarge.FontHeightInPoints = 16;
                hFontTieuDeLarge.Boldweight = 100 * 10;
                hFontTieuDeLarge.FontName = "Times New Roman";
                //hFontTieuDeLarge.Color = HSSFColor.BLUE.index;

                //font tiêu đề 
                HSSFFont hFontTongGiaTriHT = (HSSFFont)workbook.CreateFont();
                hFontTongGiaTriHT.FontHeightInPoints = 11;
                hFontTongGiaTriHT.Boldweight = (short)FontBoldWeight.BOLD;
                hFontTongGiaTriHT.FontName = "Times New Roman";
                hFontTongGiaTriHT.Color = HSSFColor.BLACK.index;

                //font thông tin bảng tính
                HSSFFont hFontTT = (HSSFFont)workbook.CreateFont();
                hFontTT.IsItalic = true;
                hFontTT.Boldweight = (short)FontBoldWeight.BOLD;
                hFontTT.Color = HSSFColor.BLACK.index;
                hFontTT.FontName = "Times New Roman";
                hFontTieuDe.FontHeightInPoints = 11;

                //font chứ hoa đậm
                HSSFFont hFontNommalUpper = (HSSFFont)workbook.CreateFont();
                hFontNommalUpper.Boldweight = (short)FontBoldWeight.BOLD;
                hFontNommalUpper.Color = HSSFColor.BLACK.index;
                hFontNommalUpper.FontName = "Times New Roman";

                //font chữ bình thường
                HSSFFont hFontNommal = (HSSFFont)workbook.CreateFont();
                hFontNommal.Color = HSSFColor.BLACK.index;
                hFontNommal.FontName = "Times New Roman";

                //font chữ bình thường đậm
                HSSFFont hFontNommalBold = (HSSFFont)workbook.CreateFont();
                hFontNommalBold.Color = HSSFColor.BLACK.index;
                hFontNommalBold.Boldweight = (short)FontBoldWeight.BOLD;
                hFontNommalBold.FontName = "Times New Roman";

                //tạo font cho các title end

                //Set style
                var styleTitle = workbook.CreateCellStyle();
                styleTitle.SetFont(hFontTieuDe);
                styleTitle.Alignment = HorizontalAlignment.LEFT;

                //Set styleUnderline
                var styleTitleUnderline = workbook.CreateCellStyle();
                styleTitleUnderline.SetFont(hFontTieuDeUnderline);
                styleTitleUnderline.Alignment = HorizontalAlignment.LEFT;

                //Set style In nghiêng
                var styleTitleItalic = workbook.CreateCellStyle();
                styleTitleItalic.SetFont(hFontTieuDeItalic);
                styleTitleItalic.Alignment = HorizontalAlignment.LEFT;

                //Set style Large font
                var styleTitleLarge = workbook.CreateCellStyle();
                styleTitleLarge.SetFont(hFontTieuDeLarge);
                styleTitleLarge.Alignment = HorizontalAlignment.LEFT;

                //style infomation
                var styleInfomation = workbook.CreateCellStyle();
                styleInfomation.SetFont(hFontTT);
                styleInfomation.Alignment = HorizontalAlignment.LEFT;

                //style header
                var styleheadedColumnTable = workbook.CreateCellStyle();
                styleheadedColumnTable.SetFont(hFontNommalUpper);
                styleheadedColumnTable.WrapText = true;
                styleheadedColumnTable.BorderBottom = CellBorderType.THIN;
                styleheadedColumnTable.BorderLeft = CellBorderType.THIN;
                styleheadedColumnTable.BorderRight = CellBorderType.THIN;
                styleheadedColumnTable.BorderTop = CellBorderType.THIN;
                styleheadedColumnTable.VerticalAlignment = VerticalAlignment.CENTER;
                styleheadedColumnTable.Alignment = HorizontalAlignment.CENTER;

                //style sum cell
                var styleCellSumary = workbook.CreateCellStyle();
                styleCellSumary.SetFont(hFontNommalUpper);
                styleCellSumary.WrapText = true;
                styleCellSumary.BorderBottom = CellBorderType.THIN;
                styleCellSumary.BorderLeft = CellBorderType.THIN;
                styleCellSumary.BorderRight = CellBorderType.THIN;
                styleCellSumary.BorderTop = CellBorderType.THIN;
                styleCellSumary.VerticalAlignment = VerticalAlignment.CENTER;
                styleCellSumary.Alignment = HorizontalAlignment.RIGHT;

                var styleHeading1 = workbook.CreateCellStyle();
                styleHeading1.SetFont(hFontNommalBold);
                styleHeading1.WrapText = true;
                styleHeading1.BorderBottom = CellBorderType.THIN;
                styleHeading1.BorderLeft = CellBorderType.THIN;
                styleHeading1.BorderRight = CellBorderType.THIN;
                styleHeading1.BorderTop = CellBorderType.THIN;
                styleHeading1.VerticalAlignment = VerticalAlignment.CENTER;
                styleHeading1.Alignment = HorizontalAlignment.LEFT;

                var hStyleConLeft = (HSSFCellStyle)workbook.CreateCellStyle();
                hStyleConLeft.SetFont(hFontNommal);
                hStyleConLeft.VerticalAlignment = VerticalAlignment.TOP;
                hStyleConLeft.Alignment = HorizontalAlignment.LEFT;
                hStyleConLeft.WrapText = true;
                hStyleConLeft.BorderBottom = CellBorderType.THIN;
                hStyleConLeft.BorderLeft = CellBorderType.THIN;
                hStyleConLeft.BorderRight = CellBorderType.THIN;
                hStyleConLeft.BorderTop = CellBorderType.THIN;

                var hStyleConRight = (HSSFCellStyle)workbook.CreateCellStyle();
                hStyleConRight.SetFont(hFontNommal);
                hStyleConRight.VerticalAlignment = VerticalAlignment.TOP;
                hStyleConRight.Alignment = HorizontalAlignment.RIGHT;
                hStyleConRight.BorderBottom = CellBorderType.THIN;
                hStyleConRight.BorderLeft = CellBorderType.THIN;
                hStyleConRight.BorderRight = CellBorderType.THIN;
                hStyleConRight.BorderTop = CellBorderType.THIN;


                var hStyleConCenter = (HSSFCellStyle)workbook.CreateCellStyle();
                hStyleConCenter.SetFont(hFontNommal);
                hStyleConCenter.VerticalAlignment = VerticalAlignment.TOP;
                hStyleConCenter.Alignment = HorizontalAlignment.CENTER;
                hStyleConCenter.BorderBottom = CellBorderType.THIN;
                hStyleConCenter.BorderLeft = CellBorderType.THIN;
                hStyleConCenter.BorderRight = CellBorderType.THIN;
                hStyleConCenter.BorderTop = CellBorderType.THIN;
                //set style end
                #endregion

                //Khai báo row
                Row rowC = null;
                //Khai báo row đầu tiên
                int firstRowNumber = 4;
                var sheet = workbook.CreateSheet("BangTongHopCong_" + _recordTHC.NgayBatDauTinh.Value.Year + "_thang_" + _recordTHC.NgayBatDauTinh.Value.Month + _recordTHC.TenKyTinhLuong);
                workbook.ActiveSheetIndex = 1;
                int count = 1;
                //string cellTenCty = "Công trình: " + _recordTHC.TenCongTrinh + "";
                //string cellTitleMain = "Từ ngày: " + string.Format("{0:dd/MM/yyyy}", _recordTHC.NgayBatDauTinh) + "";
                //string cellTitleMainTH = "Đến ngày: " + string.Format("{0:dd/MM/yyyy}", _recordTHC.NgayKetThucTinh) + "";

                string cellTitleMain = "BẢNG TỔNG HỢP CHẤM CÔNG CÔNG NHÂN XÂY DỰNG THÁNG " + _recordTHC.NgayBatDauTinh.Value.Month + "/" + _recordTHC.NgayBatDauTinh.Value.Year;
                var titleCellTitleMain = HSSFCellUtil.CreateCell(sheet.CreateRow(1), 3, cellTitleMain.ToUpper());
                titleCellTitleMain.CellStyle = styleTitle;
                titleCellTitleMain.Row.Height = 300;
                firstRowNumber++;

                string cellCongTrinh = "Công trình: " + _recordTHC.TenCongTrinh + "";
                var titleCellCty = HSSFCellUtil.CreateCell(sheet.CreateRow(2), 0, cellCongTrinh.ToUpper());
                titleCellCty.CellStyle = styleTitle;

                string cellTuNgay = "Từ ngày: " + string.Format("{0:dd/MM/yyyy}", _recordTHC.NgayBatDauTinh) + "";
                var titleTuNgay = HSSFCellUtil.CreateCell(sheet.CreateRow(3), 0, cellTuNgay.ToUpper());
                titleTuNgay.CellStyle = styleTitle;

                string cellDenNgay = "Đến ngày: " + string.Format("{0:dd/MM/yyyy}", _recordTHC.NgayKetThucTinh) + "";
                var titleDenNgay = HSSFCellUtil.CreateCell(sheet.CreateRow(4), 0, cellDenNgay.ToUpper());
                titleDenNgay.CellStyle = styleTitle;

                //Group lại theo công nhật, mỗi công nhật là một sheet
                var listCN = linqNS.sp_NS_BangLuongCongNhatXD_InChamCong(_recordTHC.MaCongTrinh, maPhieu, null, null).ToList();
                var danhSachBLGroupBys = listCN.GroupBy(s => new { s.maCongNhan, s.tenCongNhan });
                var idRowStart = firstRowNumber;
                int dem = 0;
                idRowStart++;
                idRowStart++;
                foreach (var item in danhSachBLGroupBys.OrderBy(d => d.Key.tenCongNhan))
                {
                    int stt = 0;
                    string cellTitleTenCN = "Họ và tên: " + item.Key.tenCongNhan;
                    var titleCellTitlePhongBan = HSSFCellUtil.CreateCell(sheet.CreateRow(idRowStart), 0, cellTitleTenCN);
                    titleCellTitlePhongBan.CellStyle = styleTitleUnderline;

                    count++;
                    idRowStart++;

                    var list1 = new List<string>();
                    list1.Add("STT");
                    list1.Add("Ngày làm");
                    list1.Add("Ca làm việc");
                    list1.Add("Thời gian làm việc trong ngày");// trường này sẽ colspan = 3                  
                    list1.Add("Giờ kết thúc");
                    list1.Add("Số giờ chấm công");
                    list1.Add("Ghi chú");

                    var list2 = new List<string>();
                    list2.Add("STT");
                    list2.Add("Ngày làm");
                    list2.Add("Ca làm việc");
                    list2.Add("Giờ bắt đầu");// trường này sẽ colspan =3       
                    list2.Add("Giờ kết thúc");
                    list2.Add("Số giờ chấm công");
                    list2.Add("Ghi chú");

                    var headerRow = sheet.CreateRow(idRowStart);
                    int rowend = idRowStart;
                    ReportHelperExcel.CreateHeaderRow(headerRow, 0, styleheadedColumnTable, list1);
                    idRowStart++;
                    var headerRow1 = sheet.CreateRow(idRowStart);
                    ReportHelperExcel.CreateHeaderRow(headerRow1, 0, styleheadedColumnTable, list2);
                    //idRowStart++;

                    sheet.AddMergedRegion(new CellRangeAddress(headerRow.RowNum, headerRow1.RowNum, 6, 6));
                    sheet.AddMergedRegion(new CellRangeAddress(headerRow.RowNum, headerRow.RowNum, 3, 5));
                    sheet.AddMergedRegion(new CellRangeAddress(headerRow.RowNum, headerRow1.RowNum, 2, 2));
                    sheet.AddMergedRegion(new CellRangeAddress(headerRow.RowNum, headerRow1.RowNum, 1, 1));
                    sheet.AddMergedRegion(new CellRangeAddress(headerRow.RowNum, headerRow1.RowNum, 0, 0));

                    sheet.SetColumnWidth(0, 8 * 210);
                    sheet.SetColumnWidth(1, 20 * 210);
                    sheet.SetColumnWidth(2, 20 * 210);
                    sheet.SetColumnWidth(3, 20 * 210);
                    sheet.SetColumnWidth(4, 20 * 210);
                    sheet.SetColumnWidth(5, 20 * 210);
                    sheet.SetColumnWidth(6, 30 * 210);

                    var listItem = listCN.Where(d => d.maCongNhan == item.Key.maCongNhan);
                    foreach (var itemCN in listItem)
                    {
                        idRowStart++;
                        dem = 0;
                        stt++;
                        rowC = sheet.CreateRow(idRowStart);
                        ReportHelperExcel.SetAlignment(rowC, dem++, stt.ToString(), hStyleConCenter);
                        ReportHelperExcel.SetAlignment(rowC, dem++, string.Format("{0:dd/MM/yyyy}", itemCN.ngayTinhCong), hStyleConCenter);
                        ReportHelperExcel.SetAlignment(rowC, dem++, itemCN.maCaLamViec, hStyleConCenter);
                        ReportHelperExcel.SetAlignment(rowC, dem++, itemCN.gioBatDau.Value.ToString(), hStyleConCenter);
                        ReportHelperExcel.SetAlignment(rowC, dem++, itemCN.gioKetThuc.Value.ToString(), hStyleConCenter);
                        ReportHelperExcel.SetAlignment(rowC, dem++, itemCN.soGioChamCongTT, hStyleConRight);
                        //   ReportHelperExcel.SetAlignment(rowC, dem++, itemCN.soGioTangCaThucTe, hStyleConRight);
                        ReportHelperExcel.SetAlignment(rowC, dem++, itemCN.ghiChu, hStyleConLeft);
                    }
                    int demT = 0;
                    idRowStart++;
                    Row rowT = sheet.CreateRow(idRowStart);
                    ReportHelperExcel.SetAlignment(rowT, demT++, string.Empty, styleheadedColumnTable);
                    ReportHelperExcel.SetAlignment(rowT, demT++, "Tổng cộng", styleCellSumary);
                    ReportHelperExcel.SetAlignment(rowT, demT++, string.Empty, styleheadedColumnTable);
                    ReportHelperExcel.SetAlignment(rowT, demT++, string.Empty, styleheadedColumnTable);
                    ReportHelperExcel.SetAlignment(rowT, demT++, string.Empty, styleheadedColumnTable);
                    ReportHelperExcel.SetAlignment(rowT, demT++, listItem.Sum(s => s.soGioChamCongTT), styleCellSumary);
                    //ReportHelperExcel.SetAlignment(rowT, demT++, listItem.Sum(s => s.soGioTangCaThucTe), styleCellSumary);
                    ReportHelperExcel.SetAlignment(rowT, demT++, string.Empty, styleheadedColumnTable);
                    idRowStart++;
                    idRowStart++;
                    idRowStart++;
                    idRowStart++;

                }
                var stream = new MemoryStream();
                workbook.Write(stream);

                Response.ContentType = "application/vnd.ms-excel";
                Response.AddHeader("Content-Disposition", string.Format("attachment;filename={0}", filename));
                Response.Clear();

                Response.BinaryWrite(stream.GetBuffer());
                Response.End();
            }
            catch (Exception ex)
            {
                return;
            }
        }
        #endregion

        #region Điều hướng đến form duyệt phiếu
        [AcceptVerbs(HttpVerbs.Get)]
        public ActionResult ViewsApproval(string id)
        {
            try
            {
                return RedirectToAction("Edit", new { id = id });// detail de duyet
            }
            catch
            {
                return View("Error");
            }
        }
        #endregion

        #region Kiểm tra kỳ tính lương
        public JsonResult KiemTraKyTinhLuong(string maCongTrinh, string ngayBatDauTinh, string ngayKetThucTinh, string maKyTinhLuong, int thangTinhLuong, int namTinhLuong, string maPhieu)
        {
            try
            {
                var flagKTL = linqNS.tbl_NS_BangLuongCongNhanXayDungs.Where(d => d.maPhieu != (maPhieu ?? string.Empty) && d.maCongTrinh == maCongTrinh && d.maKyTinhLuong == maKyTinhLuong && d.thang == thangTinhLuong && d.nam == namTinhLuong).FirstOrDefault();
                if (flagKTL == null)
                {
                    return Json(string.Empty);
                }
                else
                {
                    return Json("TT");
                }
            }
            catch (Exception ex)
            {

            }
            return Json(string.Empty);
        }
        #endregion

        #region In công nhật nhân viên
        public ActionResult PrintHTML(string id)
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
                ThongTinPhieuTongHopCongTheoNgay(id);
                var listCN = linqNS.sp_NS_BangLuongCongNhatXD_InChamCong(_recordTHC.MaCongTrinh, id, null, null).ToList();
                var danhSachBLGroupBys = listCN.GroupBy(s => new { s.maCongNhan, s.tenCongNhan }).Select(d => new sp_NS_BangLuongCongNhatXD_InChamCongResult
                    {
                        maCongNhan = d.Key.maCongNhan,
                        tenCongNhan = d.Key.tenCongNhan
                    }).ToList();
                ViewBag.GroupCN = danhSachBLGroupBys;
                ViewBag.ListCN = listCN;
                return View(_recordTHC);
            }
            catch (Exception ex)
            {
                ViewBag.Message = ex.ToString();
                return View("Failed");
            }
        }
        #endregion

        #region In bảng lương công nhân
        public ActionResult PrintHTMLBL(string id)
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
                ThongTinPhieuTongHopCongTheoNgay(id);
                return View(_recordTHC);
            }
            catch (Exception ex)
            {
                ViewBag.Message = ex.ToString();
                return View("Failed");
            }
        }
        #endregion
    }
}
