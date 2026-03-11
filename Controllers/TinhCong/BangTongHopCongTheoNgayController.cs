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
namespace BatDongSan.Controllers.TinhCong
{
    public class BangTongHopCongTheoNgayController : ApplicationController
    {
        // GET: /PhanCaNhanVien/
        LinqDanhMucDataContext linqDM = new LinqDanhMucDataContext();
        LinqNhanSuDataContext linqNS = new LinqNhanSuDataContext();
        LinqHeThongDataContext linqHT = new LinqHeThongDataContext();
        PhieuTongHopCongTheoNgayModel _recordTHC;
        tbl_NS_BangTongHopCongTheoNgay tongHopCong;
        public bool? permission;
        public const string taskIDSystem = "BangTongHopCongTN";//BangTongHopCongTN      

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
                bool? quyenTL = GetPermission(taskIDSystem, BangPhanQuyen.QuyenDieuChinh);
                ViewBag.QuyetTL = quyenTL == true ? "true" : "false";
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
                var datas = linqNS.sp_NS_BangTongHopCongTheoNgay_Index(maCongTrinh, trangThai, fromDate, toDate, qSearch, GetUser().manv, page, ConstantVariable.PAGING_ROWNUMBER_50).ToList();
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
                // NgayChamCongDisabledDate();
                return View(_recordTHC);
            }
            catch (Exception ex)
            {
                return View("error");
            }
        }

        public ActionResult CreateTL()
        {
            try
            {
                #region Role user
                permission = GetPermission(taskIDSystem, BangPhanQuyen.QuyenDieuChinh);
                if (!permission.HasValue)
                    return View("LogIn");
                if (!permission.Value)
                    return View("AccessDenied");
                #endregion
                ThongTinPhieuTongHopCongTheoNgay(string.Empty);
                _recordTHC.IsTinhLai = true;
                return View("Create", _recordTHC);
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
                FileUploading(coll, fileDinhKems);
                linqNS.tbl_NS_BangTongHopCongTheoNgays.InsertOnSubmit(tongHopCong);
                linqNS.SubmitChanges();
                return RedirectToAction("Edit", new { id = tongHopCong.maPhieu });
            }
            catch (Exception ex)
            {
                return View("error");
            }
        }

        [HttpPost]
        [ValidateInput(false)]
        public ActionResult CreateTL(FormCollection coll, IEnumerable<HttpPostedFileBase> fileDinhKems)
        {
            try
            {
                #region Role user
                permission = GetPermission(taskIDSystem, BangPhanQuyen.QuyenDieuChinh);
                if (!permission.HasValue)
                    return View("LogIn");
                if (!permission.Value)
                    return View("AccessDenied");
                #endregion
                BindDataToSave(coll, string.Empty);
                FileUploading(coll, fileDinhKems);
                linqNS.tbl_NS_BangTongHopCongTheoNgays.InsertOnSubmit(tongHopCong);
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
                FileUploading(coll, fileDinhKems);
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
                var delPB = linqNS.tbl_NS_BangTongHopCongTheoNgays.Where(d => d.maPhieu == id).FirstOrDefault();
                linqNS.tbl_NS_BangTongHopCongTheoNgays.DeleteOnSubmit(delPB);

                var delCT = linqNS.tbl_NS_BangTongHopCongTheoNgay_ChiTiets.Where(d => d.maPhieu == id);
                linqNS.tbl_NS_BangTongHopCongTheoNgay_ChiTiets.DeleteAllOnSubmit(delCT);

                var delND = linqNS.GetTable<tbl_HT_DMNguoiDuyet>().Where(d => d.maPhieu == id);
                linqNS.GetTable<tbl_HT_DMNguoiDuyet>().DeleteAllOnSubmit(delND);

                var delFile = linqNS.tbl_FileDinhKems.Where(d => d.identification == id);
                linqNS.tbl_FileDinhKems.DeleteAllOnSubmit(delFile);
                linqNS.SubmitChanges();
                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                //write log
                Log4Net.WriteLog(log4net.Core.Level.Error, ex.Message);

                return View("error");
            }

        }
        public void BindDataToSave(FormCollection col, string maPhieu)
        {
            if (string.IsNullOrEmpty(maPhieu))
            {
                tongHopCong = new tbl_NS_BangTongHopCongTheoNgay();
                tongHopCong.maPhieu = GenerateUtil.CheckLetter("DKTHC", GetMax());
                tongHopCong.nguoiLap = GetUser().manv;
                tongHopCong.ngayLap = DateTime.Now;
                tongHopCong.maCongTrinh = col.Get("maCongTrinh");
                tongHopCong.ngayChamCong = DateTime.ParseExact(col.Get("NgayChamCong"), "dd/MM/yyyy", null);
                tongHopCong.isTinhLai = Convert.ToBoolean(col.Get("IsTinhLai"));
            }
            else
            {
                tongHopCong = linqNS.tbl_NS_BangTongHopCongTheoNgays.Where(d => d.maPhieu == maPhieu).FirstOrDefault();
            }
            tongHopCong.noiDung = col.Get("GhiChu");
            //Insert danh sách công nhật tính công
            string[] maCongNhan = col.GetValues("MaCongNhan");
            var delCN = linqNS.tbl_NS_BangTongHopCongTheoNgay_ChiTiets.Where(d => d.maPhieu == maPhieu);
            linqNS.tbl_NS_BangTongHopCongTheoNgay_ChiTiets.DeleteAllOnSubmit(delCN);
            if (maCongNhan != null && maCongNhan.Count() > 0)
            {
                List<tbl_NS_BangTongHopCongTheoNgay_ChiTiet> listCT = new List<tbl_NS_BangTongHopCongTheoNgay_ChiTiet>();
                tbl_NS_BangTongHopCongTheoNgay_ChiTiet ct;
                for (int i = 0; i < maCongNhan.Count(); i++)
                {
                    ct = new tbl_NS_BangTongHopCongTheoNgay_ChiTiet();
                    ct.maPhieu = tongHopCong.maPhieu;
                    ct.maCongNhat = maCongNhan[i];
                    string date = String.Format("{0:MM/dd/yyyy}", tongHopCong.ngayChamCong);
                    ct.gioBatDau = Convert.ToDateTime(date + " " + col.GetValues("GioBatDau")[i]);
                    ct.gioKetThuc = Convert.ToDateTime(date + " " + col.GetValues("GioKetThuc")[i]);
                    ct.soGioChamCongTinh = string.IsNullOrEmpty(col.GetValues("SoGioChamCongTinh")[i]) ? 0 : Convert.ToDouble(col.GetValues("SoGioChamCongTinh")[i]);
                    ct.soGioTangCaTinh = string.IsNullOrEmpty(col.GetValues("SoGioTangCaTinh")[i]) ? 0 : Convert.ToDouble(col.GetValues("SoGioTangCaTinh")[i]);
                    ct.soGioChamCongTT = string.IsNullOrEmpty(col.GetValues("SoGioChamCongTT")[i]) ? 0 : Convert.ToDouble(col.GetValues("SoGioChamCongTT")[i]);
                    // ct.soGioTangCaThucTe = string.IsNullOrEmpty(col.GetValues("SoGioTangCaThucTe")[i]) ? 0 : Convert.ToDouble(col.GetValues("SoGioTangCaThucTe")[i]);
                    ct.ghiChu = col.GetValues("ghiChuCT")[i];
                    ct.soGioCongChuan = string.IsNullOrEmpty(col.GetValues("SoGioCongChuan")[i]) ? 0 : Convert.ToDouble(col.GetValues("SoGioCongChuan")[i]);
                    ct.soNgayCongTT = ct.soGioCongChuan == 0 ? 0 : (Math.Round(((ct.soGioChamCongTT ?? 0) / (ct.soGioCongChuan ?? 0)), 2, MidpointRounding.ToEven));
                    ct.maPhanCa = col.GetValues("MaPhanCa")[i];
                    ct.maCaLamViec = col.GetValues("MaCaLamViec")[i];
                    ct.heSoTangCa = string.IsNullOrEmpty(col.GetValues("HeSoTangCa")[i]) ? 0 : Convert.ToDouble(col.GetValues("HeSoTangCa")[i]);
                    ct.nhomCongViec = col.GetValues("MaLoaiCongViec")[i];
                    listCT.Add(ct);
                }
                linqNS.tbl_NS_BangTongHopCongTheoNgay_ChiTiets.InsertAllOnSubmit(listCT);
            }
        }
        #endregion

        #region Thông tin phiếu tổng hợp công theo ngày
        public void ThongTinPhieuTongHopCongTheoNgay(string maPhieu)
        {
            if (string.IsNullOrEmpty(maPhieu))
            {
                _recordTHC = new PhieuTongHopCongTheoNgayModel();
                _recordTHC.MaPhieu = GenerateUtil.CheckLetter("DKTHC", GetMax());
                _recordTHC.NgayLap = DateTime.Now;
                _recordTHC.MaNhanVien = GetUser().manv;
                _recordTHC.TenNhanVien = HoVaTen(_recordTHC.MaNhanVien);
                _recordTHC.NgayLap = DateTime.Now;
                _recordTHC.NgayChamCong = DateTime.Now;
                _recordTHC.IsTinhLai = false;
                BindDataPhongBan(string.Empty);
            }
            else
            {
                DMNguoiDuyetController nd = new DMNguoiDuyetController();
                _recordTHC = (from tc in linqNS.tbl_NS_BangTongHopCongTheoNgays
                              join ltc in linqNS.GetTable<tbl_DM_PhongBanCongNhat>() on tc.maCongTrinh equals ltc.maPhongBan into dtDong
                              from ltc2 in dtDong.DefaultIfEmpty()
                              where tc.maPhieu == maPhieu
                              select new PhieuTongHopCongTheoNgayModel
                               {
                                   MaPhieu = tc.maPhieu,
                                   NgayLap = tc.ngayLap ?? DateTime.Now,
                                   MaNhanVien = tc.nguoiLap,
                                   TenNhanVien = HoVaTen(tc.nguoiLap),
                                   NgayChamCong = tc.ngayChamCong ?? DateTime.Now,
                                   GhiChu = tc.noiDung,
                                   MaQuiTrinhDuyet = tc.maQuiTrinhDuyet ?? 0,
                                   Duyet = nd.GetDetailByMaPhieuTheoQuiTrinhDong(tc.maPhieu, tc.maQuiTrinhDuyet ?? 0),
                                   MaCongTrinh = tc.maCongTrinh,
                                   TenCongTrinh = ltc2.tenPhongBan,
                                   IsTinhLai = tc.isTinhLai ?? false
                               }).FirstOrDefault();
                _recordTHC.fileDinhKems = linqNS.tbl_FileDinhKems.Where(d => d.identification == maPhieu).ToList();
                if (_recordTHC.IsTinhLai == true)
                {
                    ViewBag.ListChiTiet = linqNS.sp_NS_BangTongHopCongTheoNgay_TinhLai(_recordTHC.MaCongTrinh, _recordTHC.NgayChamCong, string.Empty, null, null, GetUser().manv, _recordTHC.MaPhieu).ToList();
                }
                else
                {
                    ViewBag.ListChiTiet = linqNS.sp_NS_BangTongHopCongTheoNgay_TinhToan(_recordTHC.MaCongTrinh, _recordTHC.NgayChamCong.Value.Month, _recordTHC.NgayChamCong.Value.Year, _recordTHC.NgayChamCong, string.Empty, null, null, GetUser().manv, _recordTHC.MaPhieu).ToList();
                }
            }
            BindDataLoaiCongViec();
        }

        public string GetMax()
        {
            return linqNS.tbl_NS_BangTongHopCongTheoNgays.OrderByDescending(d => d.ngayLap).Select(d => d.maPhieu).FirstOrDefault();
        }
        #endregion

        #region Load danh sách công nhật
        private int defaultPageSize = 10;
        public ActionResult LoadDanhSachCongNhatXD(string maPhongBan, string qSearch, string ngayChamCongCT, int? page, int? pageSize)
        {
            try
            {
                //Xử lý các tham số
                DateTime? fromDate = null;
                if (!String.IsNullOrEmpty(ngayChamCongCT))
                {
                    fromDate = String.IsNullOrEmpty(ngayChamCongCT) ? (DateTime?)null : DateTime.ParseExact(ngayChamCongCT, "dd/MM/yyyy", CultureInfo.InvariantCulture);
                }
                TempData["Params"] = qSearch + "," + maPhongBan + "," + ngayChamCongCT;
                int currentPageIndex = page.HasValue ? page.Value : 1;
                defaultPageSize = pageSize ?? 10;
                int? tongSoDong = 0;
                var listNhanViens = linqNS.sp_NS_BangTongHopCongTheoNgay_TinhToan(maPhongBan, fromDate.Value.Month, fromDate.Value.Year, fromDate, qSearch, currentPageIndex, defaultPageSize, GetUser().manv, string.Empty).ToList();
                try
                {
                    ViewBag.Count = listNhanViens[0].tongSoDong;
                    tongSoDong = listNhanViens[0].tongSoDong;
                }
                catch
                {
                    ViewBag.Count = 0;
                }

                return PartialView("Partial_LoadCongNhat", listNhanViens.ToPagedList(currentPageIndex, defaultPageSize, true, tongSoDong));
            }
            catch (Exception ex)
            {
                return PartialView("error");
            }
        }

        public ActionResult LoadDanhSachCongNhatXDTL(string maPhongBan, string qSearch, string ngayChamCongCT, int? page, int? pageSize)
        {
            try
            {
                //Xử lý các tham số
                DateTime? fromDate = null;
                if (!String.IsNullOrEmpty(ngayChamCongCT))
                {
                    fromDate = String.IsNullOrEmpty(ngayChamCongCT) ? (DateTime?)null : DateTime.ParseExact(ngayChamCongCT, "dd/MM/yyyy", CultureInfo.InvariantCulture);
                }
                TempData["Params"] = qSearch + "," + maPhongBan + "," + ngayChamCongCT;
                int currentPageIndex = page.HasValue ? page.Value : 1;
                defaultPageSize = pageSize ?? 10;
                int? tongSoDong = 0;
                var listNhanViens = linqNS.sp_NS_BangTongHopCongTheoNgay_TinhLai(maPhongBan, fromDate, qSearch, currentPageIndex, defaultPageSize, GetUser().manv, string.Empty).ToList();
                try
                {
                    ViewBag.Count = listNhanViens[0].tongSoDong;
                    tongSoDong = listNhanViens[0].tongSoDong;
                }
                catch
                {
                    ViewBag.Count = 0;
                }

                return PartialView("Partial_LoadCongNhat_TinhLai", listNhanViens.ToPagedList(currentPageIndex, defaultPageSize, true, tongSoDong));
            }
            catch (Exception ex)
            {
                return PartialView("error");
            }
        }

        public ActionResult LoadPartialChiTietCongNhat(string ngayChamCong, string maCongTrinh)
        {
            try
            {
                DateTime? fromDate = null;
                if (!String.IsNullOrEmpty(ngayChamCong))
                {
                    fromDate = String.IsNullOrEmpty(ngayChamCong) ? (DateTime?)null : DateTime.ParseExact(ngayChamCong, "dd/MM/yyyy", CultureInfo.InvariantCulture);
                }
                ViewBag.ListChiTiet = linqNS.sp_NS_BangTongHopCongTheoNgay_TinhToan(maCongTrinh, null, null, fromDate, string.Empty, null, null, string.Empty, null).ToList();
                BindDataLoaiCongViec();
                return PartialView("Partial_CongNhat");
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
            dict.Add("", "Chọn công trình");
            var listBP = linqDM.sp_NS_DanhSachPhongBanCongNhat_Index(string.Empty, GetUser().manv, null).ToList();
            foreach (var item in listBP)
            {
                dict.Add(item.maPhongBan, item.tenPhongBan);
            }
            ViewBag.PhongBans = new SelectList(dict, "Key", "Value", maPhongBan);
        }

        private void BindDataLoaiCongViec()
        {
            var listCV = linqNS.sp_NS_DanhMucLoaiCongViec(string.Empty).ToList();
            List<GroupCongTrinh> listCT = new List<GroupCongTrinh>();
            GroupCongTrinh ct = new GroupCongTrinh();
            ct.MaCongTrinh = "";
            ct.TenCongTrinh = "-- Chọn loại công việc --";
            listCT.Add(ct);
            foreach (var item in listCV)
            {
                ct = new GroupCongTrinh();
                ct.MaCongTrinh = item.MaLoaiCongViec;
                ct.TenCongTrinh = item.TenLoaiCongViec;
                ct.LV = item.LV ?? 1;
                ct.TrangThai = item.TrangThaiNew;
                ct.MaLoaiCha = item.MaLoaiCha;
                listCT.Add(ct);
            }
            ViewBag.DSCongViec = listCT;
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

        #region Danh sách những ngày đã tính công
        public ActionResult NgayChamCongDisabledDate()
        {

            DateTime ngayDT = DateTime.Now;
            var cauHinhChung = linqDM.HT_CauHinhChungs.OrderByDescending(d => d.ID).FirstOrDefault();
            int soNgayCH = cauHinhChung == null ? 2 : (cauHinhChung.SoNgayTinhCongToiDa ?? 2);
            string[] listCHC = new string[soNgayCH + 1];
            listCHC[0] = string.Format("{0:yyyy-MM-dd}", ngayDT);
            for (int k = 1; k <= soNgayCH; k++)
            {
                ngayDT = ngayDT.AddDays(-1);
                listCHC[k] = string.Format("{0:yyyy-MM-dd}", ngayDT);
            }

            ngayDT = DateTime.Now;
            DateTime ngayCT = ngayDT;
            ngayDT = ngayDT.AddDays((-ngayDT.Day) + 1);


            ngayCT = ngayCT.AddMonths(1);
            ngayCT = ngayCT.AddDays(-(ngayCT.Day));
            int khoangCach = ngayCT.Day - 1;
            string[] listThang = new string[ngayCT.Day];
            listThang[0] = string.Format("{0:yyyy-MM-dd}", ngayDT);
            for (int j = 1; j < ngayCT.Day; j++)
            {
                ngayDT = ngayDT.AddDays(1);
                string flag = "0";
                foreach (var lt in listCHC)
                {
                    if (string.Format("{0:yyyy-MM-dd}", ngayDT) == string.Format("{0:yyyy-MM-dd}", lt))
                    {
                        flag = "1";
                    }
                }
                listThang[j] = flag == "1" ? string.Empty : string.Format("{0:yyyy-MM-dd}", ngayDT);
            }

            var listNGC = linqNS.tbl_NS_BangTongHopCongTheoNgays.ToList();
            string[] balance = new string[listNGC.Count];
            int i = 0;
            foreach (var item in listNGC)
            {
                balance[i] = string.Format("{0:yyyy-MM-dd}", item.ngayChamCong);
                i++;
            }
            string[] restult = new string[listThang.Length + balance.Length];
            System.Array.Copy(listThang, 0, restult, 0, listThang.Length);
            System.Array.Copy(balance, 0, restult, listThang.Length, balance.Length);
            return Json(restult);
        }

        public ActionResult NgayChamCongDisabledDateTinhLai()
        {
            DateTime ngayDT = DateTime.Now;
            var cauHinhChung = linqDM.HT_CauHinhChungs.OrderByDescending(d => d.ID).FirstOrDefault();
            int soNgayCH = cauHinhChung == null ? 7 : (cauHinhChung.SoNgayTinhCongTinhLaiToiDa ?? 7);
            string[] listCHC = new string[soNgayCH];
            listCHC[0] = string.Format("{0:yyyy-MM-dd}", ngayDT);
            for (int k = 1; k < soNgayCH; k++)
            {
                ngayDT = ngayDT.AddDays(-1);
                listCHC[k] = string.Format("{0:yyyy-MM-dd}", ngayDT);
            }

            ngayDT = DateTime.Now;
            DateTime ngayCT = ngayDT;
            ngayDT = ngayDT.AddDays((-ngayDT.Day) + 1);


            ngayCT = ngayCT.AddMonths(1);
            ngayCT = ngayCT.AddDays(-(ngayCT.Day));
            int khoangCach = ngayCT.Day - 1;
            string[] listThang = new string[ngayCT.Day];
            listThang[0] = string.Format("{0:yyyy-MM-dd}", ngayDT);
            for (int j = 1; j < ngayCT.Day; j++)
            {
                ngayDT = ngayDT.AddDays(1);
                string flag = "0";
                foreach (var lt in listCHC)
                {
                    if (string.Format("{0:yyyy-MM-dd}", ngayDT) == string.Format("{0:yyyy-MM-dd}", lt))
                    {
                        flag = "1";
                    }
                }
                listThang[j] = flag == "1" ? string.Empty : string.Format("{0:yyyy-MM-dd}", ngayDT);
            }
            return Json(listThang);
        }
        #endregion
    }
}
