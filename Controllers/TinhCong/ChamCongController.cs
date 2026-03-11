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
using BatDongSan.Models.DanhMuc;
using NPOI.HSSF.UserModel;
using NPOI.HSSF.Util;
using NPOI.SS.UserModel;
using NPOI.HSSF.UserModel.Contrib;
using Worldsoft.Mvc.Web.Util;
namespace BatDongSan.Controllers.TinhCong
{
    public class ChamCongController : ApplicationController
    {

        private LinqNhanSuDataContext nhanSuContext = new LinqNhanSuDataContext();
        private IList<BatDongSan.Models.DanhMuc.tbl_DM_PhongBan> phongBans;
        private StringBuilder buildTree;
        private readonly string MCV = "ChamCongAdmin";
        private bool? permission;

        public ActionResult XemTinhHinhRaVao()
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
                AdminNhanSu(GetUser().manv);
                var CongTy = System.Configuration.ConfigurationManager.AppSettings["CongTy"].ToString();
                if (CongTy == "ThuanViet")
                {
                    //Insert cham cong
                    BatDongSan.Models.NhanSuTVC.NhanSuTVCDataContext HRTVC = new BatDongSan.Models.NhanSuTVC.NhanSuTVCDataContext();
                    var idQuet = HRTVC.tbl_NS_ChamCongs.OrderByDescending(d => d.idQuet).Select(d => d.idQuet ?? 0).FirstOrDefault();
                    var arrChamCong = (from p in HRTVC.tbl_DM_PhongBans
                                       join q in HRTVC.tbl_PhongBan_MayChamCongs on p.maPhongBan equals q.maPhongBan
                                       select q.maMayChamCong).Distinct().ToList();
                    var listAddChamCong = nhanSuContext.tbl_NS_ChamCongs.Where(d => d.id > idQuet
                        && arrChamCong.Contains(d.maMayChamCong) && d.checkTime.Value.Year >= 2019).ToList();
                    BatDongSan.Models.NhanSuTVC.tbl_NS_ChamCong tblChamCongTVC = null;
                    List<BatDongSan.Models.NhanSuTVC.tbl_NS_ChamCong> lstTblChamCongTVC = new List<BatDongSan.Models.NhanSuTVC.tbl_NS_ChamCong>();
                    foreach (var item in listAddChamCong)
                    {
                        tblChamCongTVC = new BatDongSan.Models.NhanSuTVC.tbl_NS_ChamCong();
                        tblChamCongTVC.checkTime = item.checkTime;
                        tblChamCongTVC.maMayChamCong = item.maMayChamCong;
                        tblChamCongTVC.maChamCong = item.maChamCong;
                        tblChamCongTVC.idQuet = item.id;
                        lstTblChamCongTVC.Add(tblChamCongTVC);

                    }
                    HRTVC.tbl_NS_ChamCongs.InsertAllOnSubmit(lstTblChamCongTVC);
                    HRTVC.SubmitChanges();
                    //Insert cham cong TVAsset
                    BatDongSan.Models.NhanSuTVA.NhanSuTVADataContext HRTVA = new BatDongSan.Models.NhanSuTVA.NhanSuTVADataContext();
                    var idQuetHRTVA = HRTVA.tbl_NS_ChamCongs.OrderByDescending(d => d.idQuet).Select(d => d.idQuet ?? 0).FirstOrDefault();

                    var listAddChamCongHRTVA = nhanSuContext.tbl_NS_ChamCongs.Where(d => d.id > idQuetHRTVA && d.checkTime.Value.Year >= 2019 && d.checkTime.Value.Month >= 7).ToList();
                    BatDongSan.Models.NhanSuTVA.tbl_NS_ChamCong tblChamCongTVA = null;
                    List<BatDongSan.Models.NhanSuTVA.tbl_NS_ChamCong> lstTblChamCongTVA = new List<BatDongSan.Models.NhanSuTVA.tbl_NS_ChamCong>();
                    foreach (var item in listAddChamCongHRTVA)
                    {
                        tblChamCongTVA = new BatDongSan.Models.NhanSuTVA.tbl_NS_ChamCong();
                        tblChamCongTVA.checkTime = item.checkTime;
                        tblChamCongTVA.maMayChamCong = item.maMayChamCong;
                        tblChamCongTVA.maChamCong = item.maChamCong;
                        tblChamCongTVA.idQuet = item.id;
                        lstTblChamCongTVA.Add(tblChamCongTVA);

                    }
                    HRTVA.tbl_NS_ChamCongs.InsertAllOnSubmit(lstTblChamCongTVA);
                    HRTVA.SubmitChanges();


                    //Insert cham cong
                    BatDongSan.Models.NhanSuNewCity.HRNewCityDataContext HRNewCity = new BatDongSan.Models.NhanSuNewCity.HRNewCityDataContext();
                    idQuet = HRNewCity.tbl_NS_ChamCongs.OrderByDescending(d => d.idQuet).Select(d => d.idQuet ?? 0).FirstOrDefault();
                    arrChamCong = (from p in HRNewCity.tbl_DM_PhongBans
                                   join q in HRNewCity.tbl_PhongBan_MayChamCongs on p.maPhongBan equals q.maPhongBan
                                   select q.maMayChamCong).Distinct().ToList();
                    listAddChamCong = nhanSuContext.tbl_NS_ChamCongs.Where(d => d.id > idQuet && arrChamCong.Contains(d.maMayChamCong) && d.checkTime.Value.Year >= 2018).ToList();
                    BatDongSan.Models.NhanSuNewCity.tbl_NS_ChamCong tblChamCong = null;
                    List<BatDongSan.Models.NhanSuNewCity.tbl_NS_ChamCong> lstTblChamCong = new List<BatDongSan.Models.NhanSuNewCity.tbl_NS_ChamCong>();
                    foreach (var item in listAddChamCong)
                    {
                        tblChamCong = new BatDongSan.Models.NhanSuNewCity.tbl_NS_ChamCong();
                        tblChamCong.checkTime = item.checkTime;
                        tblChamCong.maMayChamCong = item.maMayChamCong;
                        tblChamCong.maChamCong = item.maChamCong;
                        tblChamCong.idQuet = item.id;
                        lstTblChamCong.Add(tblChamCong);

                    }
                    HRNewCity.tbl_NS_ChamCongs.InsertAllOnSubmit(lstTblChamCong);
                    HRNewCity.SubmitChanges();
                }
                //thang(DateTime.Now.Month);
                //nam(DateTime.Now.Year);
                DateTime date = DateTime.Now;
                var firstDayOfMonth = new DateTime(date.Year, date.Month, 1);
                //s var lastDayOfMonth = firstDayOfMonth.AddMonths(1).AddDays(-1);
                ViewBag.TuNgay = string.Format("{0:dd/MM/yyyy}", firstDayOfMonth);
                ViewBag.DenNgay = string.Format("{0:dd/MM/yyyy}", DateTime.Now);
                return View("");
            }
            catch (Exception ex)
            {
                //write log
                Log4Net.WriteLog(log4net.Core.Level.Error, ex.Message);

                return View("error");
            }

        }


        public ActionResult LoadXemTinhHinhRaVao(string tuNgay, string denNgay, string qSearch, int? thang, int? nam, int _page = 0)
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

                string maNhanVien = GetUser().manv;
                int page = _page == 0 ? 1 : _page;
                int pIndex = page;

                int total;

                var datas = nhanSuContext.sp_NS_XemTinhHinhRaVao_New(fromDate, toDate, maNhanVien, thang, nam, qSearch, page, ConstantVariable.PAGING_ROWNUMBER_100).ToList();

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

                return PartialView("_LoadXemTinhHinhRaVao");
            }
            catch (Exception ex)
            {
                //write log
                Log4Net.WriteLog(log4net.Core.Level.Error, ex.Message);

                return PartialView("error");
            }

        }
        public ActionResult LoadXemLichSuRaVao(string maPhieu)
        {
            ViewData["lsDanhSach"] = nhanSuContext.sp_NS_XemLichSuRaVao(maPhieu).ToList();
            return PartialView("_LoadXemLichSuRaVao");
        }


        public ActionResult XemBangLuong()
        {
            try
            {

                #region Role user
                permission = GetPermission("XemBangLuong", BangPhanQuyen.QuyenXem);
                if (!permission.HasValue)
                    return View("LogIn");
                if (!permission.Value)
                    return View("AccessDenied");
                #endregion

                nam(DateTime.Now.Year);
                return View("");
            }
            catch (Exception ex)
            {
                //write log
                Log4Net.WriteLog(log4net.Core.Level.Error, ex.Message);

                return View("error");
            }

        }


        public ActionResult ViewChiTietLuong(string thang, string nam)
        {
            try
            {

                #region Role user
                permission = GetPermission("XemBangLuong", BangPhanQuyen.QuyenXem);
                if (!permission.HasValue)
                    return View("LogIn");
                if (!permission.Value)
                    return View("AccessDenied");
                #endregion
                var dsMauIn = nhanSuContext.GetTable<BatDongSan.Models.HeThong.Sys_PrintTemplate>().Where(d => d.maMauIn == "MIBLNV").FirstOrDefault();
                string noiDung = string.Empty;
                var ds = nhanSuContext.tbl_NS_BangLuongNhanViens
                                   .Where(t => t.maNhanVien == GetUser().manv && t.thang.ToString() == thang && nam == t.nam.ToString()).FirstOrDefault();
                ViewData["chiTiet"] = dsMauIn;
                if (dsMauIn != null)
                {
                    double tienTTTLThue = ds.TTTLThue ?? 0;
                    if (Convert.ToInt32(thang) == 7 && nam == "2017")
                    {
                        tienTTTLThue = 0;
                    }
                    double TTTLTamUng = ds.TTTLTamUng ?? 0;
                    if (Convert.ToInt32(thang) == 7 && nam == "2017")
                    {
                        TTTLTamUng = 0;
                    }
                    double tongBaoHiem = (ds.baoHiem ?? 0);
                    double tongPhuCapTruyLanh = (ds.congTacPhi ?? 0) + (ds.TTTLBaoHiem ?? 0) + (ds.TTTLThue ?? 0) + (ds.TTTLTamUng ?? 0) + (ds.phuCapKhac ?? 0) + (ds.TTTLLuong ?? 0);
                    noiDung = dsMauIn.html.Replace("{$thang}", Convert.ToString(thang))
                        .Replace("{$nam}", Convert.ToString(nam))
                        .Replace("{$hoVaTen}", ds.hoTen)
                        .Replace("{$tongLuong}", String.Format("{0:###,##0}", ds.tongLuong ?? 0))
                        .Replace("{$luongDongBaoHiem}", String.Format("{0:###,##0}", ds.luongDongBaoHiem ?? 0))
                        .Replace("{$khoanBoSungLuong}", String.Format("{0:###,##0}", ds.khoanBoSungLuong ?? 0))
                        .Replace("{$phuCapCongTrinh}", String.Format("{0:###,##0}", ds.phuCapCongTrinh ?? 0))
                        .Replace("{$ngayCongChuan}", Convert.ToString(ds.ngayCongChuan ?? 0))
                        .Replace("{$ngayCongTinhLuong}", Convert.ToString(ds.tongNgayCong ?? 0))
                        .Replace("{$ngayCong}", Convert.ToString((ds.soNgayQuet ?? 0) + (ds.soNgayCongTac ?? 0)))
                        .Replace("{$nghiBu}", Convert.ToString(ds.soNgayNghiBu ?? 0))
                        .Replace("{$nghiPhep}", Convert.ToString(ds.soNgayNghiPhep ?? 0))
                        .Replace("{$nghiLeTet}", Convert.ToString(ds.soNgayNghiLe ?? 0))
                        .Replace("{$luyKeThangTruoc}", Convert.ToString(ds.soNgayPhepLuyKeThangTruoc ?? 0))
                        .Replace("{$nghiKhongLuong}", Convert.ToString(ds.soNgayNghiKhongLuong ?? 0))
                        //Lương Theo Ngày Công
                        .Replace("{$luongTheoNgayCong}", String.Format("{0:###,##0}", ds.luongThang ?? 0))
                        //Phụ Cấp Khác Và Truy Lãnh

                        .Replace("{$tongPhuCapTruyLanh}", String.Format("{0:###,##0}", tongPhuCapTruyLanh))
                        .Replace("{$tienPhuCapCongTacTD}", String.Format("{0:###,##0}", ds.congTacPhi ?? 0))
                        .Replace("{$tienTTTLBaoHiem}", String.Format("{0:###,##0}", ds.TTTLBaoHiem ?? 0))
                        .Replace("{$tienTTTLThue}", String.Format("{0:###,##0}", tienTTTLThue))
                        .Replace("{$tienTTTLTamUng}", String.Format("{0:###,##0}", TTTLTamUng))
                        .Replace("{$tienTTTLLuong}", String.Format("{0:###,##0}", ds.TTTLLuong ?? 0))
                        .Replace("{$TienPhuCapKhac}", String.Format("{0:###,##0}", ds.phuCapKhac ?? 0))
                        //Các Khoản Khấu Trừ
                        .Replace("{$tongKhauTru}", String.Format("{0:###,##0}", tongBaoHiem + (ds.thue ?? 0)))
                        .Replace("{$tongBaoHiem}", String.Format("{0:###,##0}", tongBaoHiem))
                        .Replace("{$tienThueTNCC}", String.Format("{0:###,##0}", ds.thue ?? 0))
                        .Replace("{$tienGiamTruGC}", String.Format("{0:###,##0}", (ds.giamTruBanThan ?? 0) + (ds.giamTruNguoiPhuThuoc ?? 0)))
                        .Replace("{$tongThucNhanLuong}", String.Format("{0:###,##0}", ds.thucLanh ?? 0));

                }
                ViewBag.NoiDung = noiDung;
                // return PartialView("_ViewChiTietLuong");
                return PartialView("_ViewChiTietLuongTemplate");
            }
            catch (Exception ex)
            {
                //write log
                Log4Net.WriteLog(log4net.Core.Level.Error, ex.Message);

                return PartialView("error");
            }

        }


        public ActionResult LoadXemBangLuong(int nam, int _page = 0)
        {
            try
            {

                #region Role user
                permission = GetPermission("XemBangLuong", BangPhanQuyen.QuyenXem);
                if (!permission.HasValue)
                    return View("LogIn");
                if (!permission.Value)
                    return View("AccessDenied");
                #endregion
                string maNhanVien = GetUser().manv;
                int page = _page == 0 ? 1 : _page;
                int pIndex = page;
                int total = nhanSuContext.sp_NS_BangLuongDanhChoNhanVien(maNhanVien, nam).Count();
                PagingLoaderFullController("/ChamCong/XemBangLuong/", total, page, "?maNhanVien=" + maNhanVien);
                ViewData["lsDanhSach"] = nhanSuContext.sp_NS_BangLuongDanhChoNhanVien(maNhanVien, nam).Skip(start).Take(offset).ToList();

                return PartialView("_LoadXemBangLuong");
            }
            catch (Exception ex)
            {
                //write log
                Log4Net.WriteLog(log4net.Core.Level.Error, ex.Message);

                return PartialView("error");
            }

        }


        public ActionResult XemBangLuongThuongTet()
        {
            try
            {

                #region Role user
                permission = GetPermission("XemBangLuongTT", BangPhanQuyen.QuyenXem);
                if (!permission.HasValue)
                    return View("LogIn");
                if (!permission.Value)
                    return View("AccessDenied");
                #endregion

                nam(DateTime.Now.Year);
                return View("");
            }
            catch (Exception ex)
            {
                //write log
                Log4Net.WriteLog(log4net.Core.Level.Error, ex.Message);

                return View("error");
            }

        }


        public ActionResult LoadXemBangLuongThuongTet(int nam)
        {
            try
            {

                #region Role user
                permission = GetPermission("XemBangLuongTT", BangPhanQuyen.QuyenXem);
                if (!permission.HasValue)
                    return View("LogIn");
                if (!permission.Value)
                    return View("AccessDenied");
                #endregion
                string maNhanVien = GetUser().manv;
                string ckDuyet = "khong";
                var checkDuyet = nhanSuContext.tbl_DuyetBangLuongThuongTets.Where(d => d.nam == nam).FirstOrDefault();
                if (checkDuyet != null)
                {
                    ckDuyet = "duyet";
                }
                ViewBag.ckDuyet = ckDuyet;
                ViewData["lsDanhSach"] = nhanSuContext.sp_NS_BangLuongThuongTet(nam, "", "", "").Where(d => d.maNhanVien == maNhanVien).ToList();

                return PartialView("_LoadXemBangLuongThuongTet");
            }
            catch (Exception ex)
            {
                //write log
                Log4Net.WriteLog(log4net.Core.Level.Error, ex.Message);

                return PartialView("error");
            }

        }


        public ActionResult XemBangLuongNam2017()
        {
            try
            {

                #region Role user
                permission = GetPermission("XemBangLuongNam2017", BangPhanQuyen.QuyenXem);
                if (!permission.HasValue)
                    return View("LogIn");
                if (!permission.Value)
                    return View("AccessDenied");
                #endregion


                return View("");
            }
            catch (Exception ex)
            {
                //write log
                Log4Net.WriteLog(log4net.Core.Level.Error, ex.Message);

                return View("error");
            }

        }


        public ActionResult LoadXemBangLuong2017()
        {
            try
            {

                #region Role user
                permission = GetPermission("XemBangLuongNam2017", BangPhanQuyen.QuyenXem);
                if (!permission.HasValue)
                    return View("LogIn");
                if (!permission.Value)
                    return View("AccessDenied");
                #endregion
                string maNhanVien = GetUser().manv;
                ViewBag.lsDanhSach = nhanSuContext.tbl_NS_DieuChinhLuongs.Where(d => d.maNhanVien == maNhanVien && d.nam == 2017).ToList();

                return PartialView("LoadXemBangLuong2017");
            }
            catch (Exception ex)
            {
                //write log
                Log4Net.WriteLog(log4net.Core.Level.Error, ex.Message);

                return PartialView("error");
            }

        }


        public ActionResult XemBangChamCongChiTiet()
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
                phongBans = nhanSuContext.GetTable<BatDongSan.Models.DanhMuc.tbl_DM_PhongBan>().Where(d => d.soThuTu > 0).OrderBy(d => d.soThuTu).OrderBy(d => d.tenPhongBan).ToList();
                buildTree = TreePhongBanAjax.BuildTreeDepartment(phongBans);
                ViewBag.PhongBans = buildTree.ToString();
                thang(DateTime.Now.Month);
                nam(DateTime.Now.Year);
                tbl_NS_BangTongHopCongThang_CauHinh tblCauHinh = new tbl_NS_BangTongHopCongThang_CauHinh();
                tblCauHinh = nhanSuContext.tbl_NS_BangTongHopCongThang_CauHinhs.FirstOrDefault();

                return View("", tblCauHinh);
            }
            catch (Exception ex)
            {
                //write log
                Log4Net.WriteLog(log4net.Core.Level.Error, ex.Message);

                return View("error");
            }

        }


        public ActionResult LoadBangChamCongChiTiet(string qSearch, int thang, int nam, int _page = 0)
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

                string maNhanVien = GetUser().manv;
                int page = _page == 0 ? 1 : _page;
                int pIndex = page;
                int total;

                var datas = nhanSuContext.sp_NS_BangChamCongChiTiet(thang, nam, qSearch, maNhanVien, null, page, ConstantVariable.PAGING_ROWNUMBER_100).ToList();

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
                //write log
                Log4Net.WriteLog(log4net.Core.Level.Error, ex.Message);

                return PartialView("error");
            }

        }


        public ActionResult XemTinhHinhRaVaoCongNhan()
        {
            try
            {

                #region Role user
                permission = GetPermission("ChamCongAdminCN", BangPhanQuyen.QuyenXem);
                if (!permission.HasValue)
                    return View("LogIn");
                if (!permission.Value)
                    return View("AccessDenied");
                #endregion

                ViewBag.lstBoPhan = nhanSuContext.GetTable<tbl_NS_DanhSachCongNhan>().ToList();
                thang(DateTime.Now.Month);
                nam(DateTime.Now.Year);
                return View("XemTinhHinhRaVaoCongNhan");
            }
            catch (Exception ex)
            {
                //write log
                Log4Net.WriteLog(log4net.Core.Level.Error, ex.Message);

                return View("error");
            }

        }
        public ActionResult LoadXemTinhHinhRaVaoCongNhan(string qSearch, string tuNgay, string denNgay, string boPhan, int _page = 0)
        {
            try
            {

                #region Role user
                permission = GetPermission("ChamCongAdminCN", BangPhanQuyen.QuyenXem);
                if (!permission.HasValue)
                    return View("LogIn");
                if (!permission.Value)
                    return View("AccessDenied");
                #endregion

                DateTime? fromDate = null;
                DateTime? toDate = null;
                if (!String.IsNullOrEmpty(tuNgay))
                    fromDate = DateTime.ParseExact(tuNgay, "dd/MM/yyyy", CultureInfo.InvariantCulture);
                if (!String.IsNullOrEmpty(denNgay))
                    toDate = DateTime.ParseExact(denNgay, "dd/MM/yyyy", CultureInfo.InvariantCulture);

                string maNhanVien = GetUser().manv;
                int page = _page == 0 ? 1 : _page;
                int pIndex = page;

                int total = nhanSuContext.sp_NS_XemTinhHinhRaVaoCongNhan(fromDate, toDate, boPhan, qSearch).Count();
                PagingLoaderFullController("/ChamCong/XemTinhHinhRaVaoCongNhan/", total, page, "?qsearch=" + qSearch + "&boPhan=" + boPhan);
                ViewData["lsDanhSach"] = nhanSuContext.sp_NS_XemTinhHinhRaVaoCongNhan(fromDate, toDate, boPhan, qSearch).Skip(start).Take(offset).ToList();

                ViewData["qSearch"] = qSearch;
                ViewBag.tuNgay = tuNgay;
                ViewBag.denNgay = tuNgay;
                return PartialView("_LoadXemTinhHinhRaVaoCongNhan");
            }
            catch (Exception ex)
            {
                //write log
                Log4Net.WriteLog(log4net.Core.Level.Error, ex.Message);

                return PartialView("error");
            }


        }

        public ActionResult LoadXemTinhHinhRaVaoCongNhanChiTiet_TinhToan(string qSearch, int thang, int nam, string boPhan, int _page = 0)
        {
            try
            {

                #region Role user
                permission = GetPermission("ChamCongAdminCN", BangPhanQuyen.QuyenXem);
                if (!permission.HasValue)
                    return View("LogIn");
                if (!permission.Value)
                    return View("AccessDenied");
                #endregion


                string maNhanVien = GetUser().manv;
                int page = _page == 0 ? 1 : _page;
                int pIndex = page;

                var dataResults = nhanSuContext.sp_NS_XemTinhHinhRaVaoCongNhan_TinhToan(thang, nam, boPhan, qSearch).ToList();

                PagingLoaderFullController(string.Empty, dataResults.Count(), page, string.Empty);
                ViewData["lsDanhSach"] = dataResults.Skip(start).Take(offset).ToList();

                ViewData["qSearch"] = qSearch;

                return PartialView("_LoadXemTinhHinhRaVaoCongNhanChiTiet_TinhToan");
            }
            catch (Exception ex)
            {
                //write log
                Log4Net.WriteLog(log4net.Core.Level.Error, ex.Message);

                return PartialView("error");
            }

        }


        public ActionResult LoadXemTinhHinhRaVaoCongNhanTongHop_TinhToan(string qSearch, int thang, int nam, string boPhan, int _page = 0)
        {
            try
            {

                #region Role user
                permission = GetPermission("ChamCongAdminCN", BangPhanQuyen.QuyenXem);
                if (!permission.HasValue)
                    return View("LogIn");
                if (!permission.Value)
                    return View("AccessDenied");
                #endregion


                string maNhanVien = GetUser().manv;
                int page = _page == 0 ? 1 : _page;
                int pIndex = page;

                var dataResults = nhanSuContext.sp_NS_XemTinhHinhRaVaoCongNhanTongHop_TinhToan(thang, nam, boPhan, qSearch).ToList();

                PagingLoaderFullController(string.Empty, dataResults.Count(), page, string.Empty);
                ViewData["lsDanhSach"] = dataResults.Skip(start).Take(offset).ToList();

                ViewData["qSearch"] = qSearch;

                return PartialView("_LoadXemTinhHinhRaVaoCongNhanTongHop_TinhToan");
            }
            catch (Exception ex)
            {
                //write log
                Log4Net.WriteLog(log4net.Core.Level.Error, ex.Message);

                return PartialView("error");
            }

        }

        public ActionResult LoadXemTinhHinhRaVaoCongNhanTheoThang(string qSearch, int thang, int nam, string boPhan, int _page = 0)
        {
            try
            {

                #region Role user
                permission = GetPermission("ChamCongAdminCN", BangPhanQuyen.QuyenXem);
                if (!permission.HasValue)
                    return View("LogIn");
                if (!permission.Value)
                    return View("AccessDenied");
                #endregion


                string maNhanVien = GetUser().manv;
                int page = _page == 0 ? 1 : _page;
                int pIndex = page;

                int total = nhanSuContext.sp_NS_XemTinhHinhRaVaoCongNhan_TinhToan(thang, nam, boPhan, qSearch).Count();
                PagingLoaderFullController("/ChamCong/XemTinhHinhRaVaoCongNhanTheoThang/", total, page, "?qsearch=" + qSearch + "&boPhan=" + boPhan);
                ViewData["lsDanhSach"] = nhanSuContext.sp_NS_XemTinhHinhRaVaoCongNhan_TinhToan(thang, nam, boPhan, qSearch).Skip(start).Take(offset).ToList();

                ViewData["qSearch"] = qSearch;

                return PartialView("_LoadXemTinhHinhRaVaoCongNhanTheoThang");
            }
            catch (Exception ex)
            {
                //write log
                Log4Net.WriteLog(log4net.Core.Level.Error, ex.Message);

                return PartialView("error");
            }

        }
        public void XuatFileChiTietCongNhan(string qSearch, int thang, int nam, string boPhan, int _page = 0)
        {
            try
            {
                #region Role user
                permission = GetPermission(MCV, BangPhanQuyen.QuyenXemChiTiet);
                if (!permission.HasValue)
                    return;
                if (!permission.Value)
                    return;
                #endregion

                var filename = "";
                var virtualPath = HttpRuntime.AppDomainAppVirtualPath;

                var fileStream = new FileStream(System.Web.HttpContext.Current.Server.MapPath(virtualPath + @"\Content\Report\ReportTemplateTHCT.xls"), FileMode.Open, FileAccess.Read);

                var workbook = new HSSFWorkbook(fileStream, true);

                filename += "ChiTietGioQuetCongNhan" + ".xls";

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



                var sheet = workbook.CreateSheet("BangChiTietCongNhan");

                //Khai báo row đầu tiên
                int firstRowNumber = 3;

                string cellTenCty = "CÔNG TY TNHH XÂY DỰNG – THƯƠNG MẠI THUẬN VIỆT";
                var titleCellCty = HSSFCellUtil.CreateCell(sheet.CreateRow(0), 0, cellTenCty.ToUpper());
                titleCellCty.CellStyle = styleTitle;

                string cellTenCacBanDH = "CÁC BAN ĐIỀU HÀNH DỰ ÁN";
                var titleCellTenCacBanDH = HSSFCellUtil.CreateCell(sheet.CreateRow(1), 1, cellTenCacBanDH.ToUpper());
                titleCellTenCacBanDH.CellStyle = styleTitle;

                string cellTitleMain = "BẢNG CHẤM CÔNG CHI TIẾT GIỜ QUÉT " + thang + " năm " + nam;
                var titleCellTitleMain = HSSFCellUtil.CreateCell(sheet.CreateRow(2), 3, cellTitleMain.ToUpper());
                titleCellTitleMain.CellStyle = styleTitle;

                firstRowNumber++;

                var list1 = new List<string>();
                list1.Add("STT");
                list1.Add("Họ tên");
                list1.Add("Mã vân tay");
                list1.Add("Mã máy chấm công");
                list1.Add("Bộ phận");
                list1.Add("Ngày quét");
                list1.Add("Quét vào");
                list1.Add("Quét ra");
                list1.Add("Tên ngày");

                var idRowStart = firstRowNumber; // bat dau o dong thu 4
                var headerRow = sheet.CreateRow(idRowStart);
                int rowend = idRowStart;
                ReportHelperExcel.CreateHeaderRow(headerRow, 0, styleheadedColumnTable, list1);
                idRowStart++;
                sheet.SetColumnWidth(0, 5 * 210);
                sheet.SetColumnWidth(1, 30 * 210);
                sheet.SetColumnWidth(2, 15 * 210);
                sheet.SetColumnWidth(3, 15 * 210);
                sheet.SetColumnWidth(4, 30 * 210);
                sheet.SetColumnWidth(5, 15 * 210);
                sheet.SetColumnWidth(6, 15 * 210);
                sheet.SetColumnWidth(7, 15 * 210);
                sheet.SetColumnWidth(8, 15 * 210);
                sheet.SetColumnWidth(9, 15 * 210);
                sheet.SetColumnWidth(10, 15 * 210);




                string maNhanVien = GetUser().manv;
                int page = _page == 0 ? 1 : _page;
                int pIndex = page;

                var data = nhanSuContext.sp_NS_XemTinhHinhRaVaoCongNhan_TinhToan(thang, nam, boPhan, qSearch).ToList();
                var stt = 0;
                int dem = 0;

                foreach (var item1 in data)
                {
                    dem = 0;

                    stt++;
                    idRowStart++;

                    rowC = sheet.CreateRow(idRowStart);
                    ReportHelperExcel.SetAlignment(rowC, dem++, stt.ToString(), hStyleConCenter);
                    ReportHelperExcel.SetAlignment(rowC, dem++, item1.hoTen, hStyleConLeft);
                    ReportHelperExcel.SetAlignment(rowC, dem++, item1.maChamCong, hStyleConLeft);
                    ReportHelperExcel.SetAlignment(rowC, dem++, item1.maMayChamCong, hStyleConLeft);

                    ReportHelperExcel.SetAlignment(rowC, dem++, item1.boPhan, hStyleConLeft);
                    ReportHelperExcel.SetAlignment(rowC, dem++, String.Format("{0: dd/MM/yyyy}", item1.gioVao), hStyleConCenter);
                    ReportHelperExcel.SetAlignment(rowC, dem++, item1.gioVao.Value.ToString("HH:mm:ss"), hStyleConCenter);
                    ReportHelperExcel.SetAlignment(rowC, dem++, item1.gioRa.Value.ToString("HH:mm:ss"), hStyleConCenter);
                    ReportHelperExcel.SetAlignment(rowC, dem++, item1.gioVao.Value.DayOfWeek.ToString(), hStyleConCenter);



                }


                idRowStart = idRowStart + 2;
                var date = DateTime.Now.Day;
                string cellFooterNgayLap = "Tp.Hồ Chí Minh, ngày " + " tháng " + " năm ";
                var titleCellFooterNgayLap = HSSFCellUtil.CreateCell(sheet.CreateRow(idRowStart), 8, cellFooterNgayLap);
                titleCellFooterNgayLap.CellStyle = styleTitleItalic;

                //idRowStart = idRowStart + 2;
                //string cellFooterPTC = "PHÒNG TỔ CHỨC CB-LĐ";
                //var titleCellFooterPTC = HSSFCellUtil.CreateCell(sheet.CreateRow(idRowStart), 1, cellFooterPTC);
                //titleCellFooterPTC.CellStyle = styleTitle;

                //string cellFooterKT = "PHÒNG TÀI CHÍNH KẾ TOÁN";
                //var titleCellFooterKT = HSSFCellUtil.CreateCell(sheet.GetRow(idRowStart), 7, cellFooterKT);
                //titleCellFooterKT.CellStyle = styleTitle;

                //string cellFooterTGD = "TỔNG GIÁM ĐỐC";
                //var titleCellFooterTGD = HSSFCellUtil.CreateCell(sheet.GetRow(idRowStart), 14, cellFooterTGD);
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
                //write log
                Log4Net.WriteLog(log4net.Core.Level.Error, ex.Message);

                return;
            }

        }


        public JsonResult GetTongCongDieuChinh(int nam, int thang, double congDieuChinh)
        {
            try
            {
                #region Role user
                permission = GetPermission(MCV, BangPhanQuyen.QuyenXemChiTiet);
                if (!permission.HasValue)
                    return Json(null);
                if (!permission.Value)
                    return Json(null);
                #endregion

                var tblCongNhanVien = nhanSuContext.tbl_NS_BangTongHopCongThang_NhanViens.Where(d => d.thang == thang && d.nam == nam && d.maNhanVien == GetUser().manv).FirstOrDefault();
                double tongCongSauDC = tblCongNhanVien.tongCong + congDieuChinh ?? 0;
                tongCongSauDC = Math.Round(tongCongSauDC, 2);
                var clsClass = "";
                if (tongCongSauDC > tblCongNhanVien.congChuan)
                {
                    clsClass = "clsWarning";
                }
                var result = new { kq = true, tongCongSauDC = tongCongSauDC, clsClass = clsClass };

                return Json(result, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                //write log
                Log4Net.WriteLog(log4net.Core.Level.Error, ex.Message);

                return Json(null);
            }

        }


        public JsonResult CapNhatDieuChinh(int thang, int nam, string textLyDo, double congDieuChinh)
        {

            int chapNhan = 0;
            try
            {
                #region Role user
                permission = GetPermission(MCV, BangPhanQuyen.QuyenXemChiTiet);
                if (!permission.HasValue)
                    return Json(null);
                if (!permission.Value)
                    return Json(null);
                #endregion

                var tblCongNhanVien = nhanSuContext.tbl_NS_BangTongHopCongThang_NhanViens.Where(d => d.thang == thang && d.nam == nam && d.maNhanVien == GetUser().manv).FirstOrDefault();
                double tongCongSauDC = 0;
                if (tblCongNhanVien != null)
                {
                    if (congDieuChinh > tblCongNhanVien.congChuan)
                    {

                        return Json(chapNhan = 0, JsonRequestBehavior.AllowGet);
                    }
                    else
                    {
                        tblCongNhanVien.lyDoNhanVien = textLyDo;
                        tblCongNhanVien.tongcongDCNhanVien = Math.Round(congDieuChinh, 2);
                        nhanSuContext.SubmitChanges();
                    }
                }
                var result = new { chapNhan = 1, tongCongSauDC = tongCongSauDC };
                return Json(result, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                //write log
                Log4Net.WriteLog(log4net.Core.Level.Error, ex.Message);

                return Json(null);
            }

        }


        public JsonResult GuiDuyet(int thang, int nam)
        {
            try
            {
                #region Role user
                permission = GetPermission(MCV, BangPhanQuyen.QuyenXemChiTiet);
                if (!permission.HasValue)
                    return Json(null);
                if (!permission.Value)
                    return Json(null);
                #endregion

                int chapNhan = 0;
                var tblCongNhanVien = nhanSuContext.tbl_NS_BangTongHopCongThang_NhanViens.Where(d => d.thang == thang && d.nam == nam && d.maNhanVien == GetUser().manv).FirstOrDefault();

                if (tblCongNhanVien != null && tblCongNhanVien.lyDoNhanVien.Length > 5)
                {
                    tblCongNhanVien.xacNhanNhanVien = 1;
                    chapNhan = 1;
                    nhanSuContext.SubmitChanges();

                }

                var result = new { chapNhan = chapNhan };

                return Json(result, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                //write log
                Log4Net.WriteLog(log4net.Core.Level.Error, ex.Message);

                return Json(null);
            }

        }


        public ActionResult LoadBangChamCongTongHop(string qSearch, int nam, int _page = 0)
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

                int page = _page == 0 ? 1 : _page;
                int pIndex = page;
                string maNhanVien = GetUser().manv;
                var lstDuyetCong = nhanSuContext.tbl_NS_BangTongHopCongThang_Duyets.Where(d => d.nam == nam).Select(d => d.thang).Distinct().ToList();
                //int total = nhanSuContext.tbl_NS_BangTongHopCongThangs.Where(d => d.maNhanVien == GetUser().manv && d.nam == nam && ((d.thang <=10 && d.nam <=2019) || lstDuyetCong.Contains(d.thang))).Count();
                int total = nhanSuContext.tbl_NS_BangTongHopCongThangs.Where(d => d.maNhanVien == GetUser().manv && d.nam == nam).Count();
                PagingLoaderFullController("/BangChamCongTongHop/LoadBangChamCongTongHop/", total, page, "?qsearch=" + qSearch);
                ViewData["lsDanhSach"] = nhanSuContext.tbl_NS_BangTongHopCongThangs.Where(d => d.maNhanVien == GetUser().manv && d.nam == nam).ToList();

                ViewData["qSearch"] = qSearch;

                return PartialView("_LoadBangChamCongTongHop");
            }
            catch (Exception ex)
            {
                //write log
                Log4Net.WriteLog(log4net.Core.Level.Error, ex.Message);

                return PartialView("error");
            }

        }


        public ActionResult LoadBangChamCongDieuChinh(int nam)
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
                ViewData["lsDanhSach"] = nhanSuContext.sp_NS_BangDieuChinhCong_NV(nam, GetUser().manv).ToList();
                var tblCauHinh = nhanSuContext.tbl_NS_BangTongHopCongThang_CauHinhs.Where(d => d.nhanVienTuNgay <= DateTime.Now && DateTime.Now <= d.nhanVienDenNgay).FirstOrDefault();
                string flash = "flase";
                if (tblCauHinh != null)
                {
                    flash = "true";
                }
                ViewBag.flash = flash;
                return PartialView("_LoadBangChamCongDieuChinh", tblCauHinh);
            }
            catch (Exception ex)
            {
                //write log
                Log4Net.WriteLog(log4net.Core.Level.Error, ex.Message);

                return PartialView("error");
            }

        }


        public ActionResult XemChiTietCongKiemDuyet(int thang, int nam, string maNV)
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

                ViewData["lsDanhSach"] = nhanSuContext.sp_NS_BangChamCongChiTiet(thang, nam, null, maNV, null, null, null).ToList();
                ViewData["lsDanhSach2"] = nhanSuContext.tbl_NS_BangTongHopCongThangs.Where(d => d.maNhanVien == maNV && d.nam == nam && d.thang == thang).ToList();

                return PartialView("XemChiTietCongKiemDuyet");
            }
            catch (Exception ex)
            {
                //write log
                Log4Net.WriteLog(log4net.Core.Level.Error, ex.Message);

                return PartialView("error");
            }

        }


        private void thang(int value)
        {
            Dictionary<int, string> dics = new Dictionary<int, string>();
            for (int i = 1; i < 13; i++)
            {
                dics[i] = i.ToString();
            }
            ViewData["thang"] = new SelectList(dics, "Key", "Value", value);
            ViewData["thangtc"] = new SelectList(dics, "Key", "Value", value);
        }


        private void nam(int value)
        {
            Dictionary<int, string> dics = new Dictionary<int, string>();
            for (int i = (DateTime.Now.Year - 5); i < (DateTime.Now.Year + 5); i++)
            {
                dics[i] = i.ToString();
            }
            ViewData["nam"] = new SelectList(dics, "Key", "Value", value);
            ViewData["namtc"] = new SelectList(dics, "Key", "Value", value);
            ViewData["namdc"] = new SelectList(dics, "Key", "Value", value);
        }



        #region trưởng phòng nhìn thấy chấm công

        public ActionResult TPXemChamCongNV()
        {
            try
            {

                #region Role user
                permission = GetPermission("TPXemChamCongNV", BangPhanQuyen.QuyenXem);
                if (!permission.HasValue)
                    return View("LogIn");
                if (!permission.Value)
                    return View("AccessDenied");

                #endregion


                thang(DateTime.Now.Month);
                nam(DateTime.Now.Year);

                return View("TPXemChamCongNV");
            }
            catch (Exception ex)
            {
                //write log
                Log4Net.WriteLog(log4net.Core.Level.Error, ex.Message);

                return View("error");
            }

        }


        public ActionResult LoadTPXemChamCongNV(string qSearch, int thang, int nam, int _page = 0)
        {
            try
            {

                #region Role user
                permission = GetPermission("TPXemChamCongNV", BangPhanQuyen.QuyenXem);
                if (!permission.HasValue)
                    return View("LogIn");
                if (!permission.Value)
                    return View("AccessDenied");
                #endregion

                int page = _page == 0 ? 1 : _page;
                int pIndex = page;

                //check lương đã được duyệt chưa?
                if (nhanSuContext.tbl_DuyetBangLuongNVs.Where(d => d.thang == thang && d.nam == nam).Count() == 0)
                {
                    return PartialView("_LoadTPXemChamCongNV");
                }

                string maPhongBan = nhanSuContext.vw_NS_DanhSachNhanVienTheoPhongBans.Where(d => d.maNhanVien == GetUser().manv).Select(d => d.maPhongBan).FirstOrDefault() ?? string.Empty;

                var datas = nhanSuContext.sp_NS_BangTongHopCongThang(thang, nam, qSearch, "", 0, maPhongBan, null, null, page, ConstantVariable.PAGING_ROWNUMBER_100).ToList();

                int total;

                if (datas != null && datas.Count() > 0)
                {
                    total = (datas[0].tongSoDong ?? 0);
                }
                else
                {
                    total = 0;
                }

                PagingLoaderFullController(string.Empty, total, page, string.Empty);

                ViewData["lsDanhSach"] = datas.Skip(start).Take(1000).ToList();

                ViewData["qSearch"] = qSearch;

                return PartialView("_LoadTPXemChamCongNV");
            }
            catch (Exception ex)
            {
                //write log
                Log4Net.WriteLog(log4net.Core.Level.Error, ex.Message);

                return PartialView("error");
            }

        }


        public ActionResult TPXemChamCongNVChiTiet()
        {
            try
            {


                #region Role user
                permission = GetPermission("TPXemChamCongNV", BangPhanQuyen.QuyenXem);
                if (!permission.HasValue)
                    return View("LogIn");
                if (!permission.Value)
                    return View("AccessDenied");
                #endregion

                thang(DateTime.Now.Month);
                nam(DateTime.Now.Year);

                return View("");
            }
            catch (Exception ex)
            {
                //write log
                Log4Net.WriteLog(log4net.Core.Level.Error, ex.Message);

                return View("error");
            }

        }


        public ActionResult LoadTPXemChamCongNVChiTiet(string qSearch, int thang, int nam, int _page = 0)
        {
            try
            {

                #region Role user
                permission = GetPermission("TPXemChamCongNV", BangPhanQuyen.QuyenXem);
                if (!permission.HasValue)
                    return View("LogIn");
                if (!permission.Value)
                    return View("AccessDenied");
                #endregion

                int page = _page == 0 ? 1 : _page;
                int pIndex = page;

                //check lương đã được duyệt chưa?
                if (nhanSuContext.tbl_DuyetBangLuongNVs.Where(d => d.thang == thang && d.nam == nam).Count() == 0)
                {
                    return PartialView("_LoadTPXemChamCongNV");
                }

                string maPhongBan = nhanSuContext.vw_NS_DanhSachNhanVienTheoPhongBans.Where(d => d.maNhanVien == GetUser().manv).Select(d => d.maPhongBan).FirstOrDefault() ?? string.Empty;
                int total;

                var datas = nhanSuContext.sp_NS_BangChamCongChiTiet(thang, nam, qSearch, "", maPhongBan, page, ConstantVariable.PAGING_ROWNUMBER_100).ToList();

                if (datas != null && datas.Count() > 0)
                {
                    total = (datas[0].tongSoDong ?? 0);
                }
                else
                {
                    total = 0;
                }

                PagingLoaderFullController(string.Empty, total, page, string.Empty);

                ViewData["lsDanhSach"] = datas.Skip(start).Take(1000).ToList();

                ViewData["qSearch"] = qSearch;

                return PartialView("_LoadBangChamCongChiTiet");
            }
            catch (Exception ex)
            {
                //write log
                Log4Net.WriteLog(log4net.Core.Level.Error, ex.Message);

                return View("error");
            }

        }


        public ActionResult XacNhanYKienTruongBoPhan(string maNhanVien, int thangtc, int namtc, string yKien)
        {


            try
            {
                #region Role user
                permission = GetPermission("TPXemChamCongNV", BangPhanQuyen.QuyenXem);

                if (!permission.HasValue)
                    return Json("LogIn");
                if (!permission.Value)
                    return Json("AccessDenied");

                #endregion

                tbl_NS_BangTongHopCongThang_YKienTruongBoPhan yKienObj = new tbl_NS_BangTongHopCongThang_YKienTruongBoPhan();

                yKienObj.maNhanVien = maNhanVien;
                yKienObj.nam = namtc;
                yKienObj.thang = thangtc;
                yKienObj.nguoiLap = GetUser().manv;
                yKienObj.ngayLap = DateTime.Now;
                yKienObj.yKien = yKien;

                nhanSuContext.tbl_NS_BangTongHopCongThang_YKienTruongBoPhans.InsertOnSubmit(yKienObj);
                nhanSuContext.SubmitChanges();

                return Json(string.Empty);
            }
            catch (Exception ex)
            {
                //write log
                Log4Net.WriteLog(log4net.Core.Level.Error, ex.Message);

                return Json(null);
            }

        }

        #endregion

        #region Xuất excel
        public void XuatFile(string searchString, string tuNgay, string denNgay)
        {
            var filename = "";
            var virtualPath = HttpRuntime.AppDomainAppVirtualPath;
            var fileStream = new FileStream(System.Web.HttpContext.Current.Server.MapPath(virtualPath + @"\Content\Report\ReportTemplate.xls"), FileMode.Open, FileAccess.Read);

            var workbook = new HSSFWorkbook(fileStream, true);
            filename += "DanhSachKeKhaiYTe.xls";

            DateTime? fromDate = null;
            DateTime? toDate = null;
            if (!String.IsNullOrEmpty(tuNgay))
            {
                fromDate = DateTime.ParseExact(tuNgay, "dd/MM/yyyy", CultureInfo.InvariantCulture);
            }
            if (!String.IsNullOrEmpty(denNgay))
            {
                toDate = DateTime.ParseExact(denNgay, "dd/MM/yyyy", CultureInfo.InvariantCulture);
            }

            var sheet = workbook.GetSheet("danhsachnhanvien");

            /*style title start*/
            //tạo font cho các title
            //font tiêu đề 
            HSSFFont hFontTieuDe = (HSSFFont)workbook.CreateFont();
            hFontTieuDe.FontHeightInPoints = 18;
            hFontTieuDe.Boldweight = 100 * 10;
            hFontTieuDe.FontName = "Times New Roman";
            hFontTieuDe.Color = HSSFColor.BLUE.index;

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


            Row rowC = null;
            //Khai báo row đầu tiên
            int firstRowNumber = 1;

            string rowtitle = "DANH SÁCH NHÂN VIÊN CHẤM CÔNG";
            var titleCell = HSSFCellUtil.CreateCell(sheet.CreateRow(firstRowNumber), 6, rowtitle.ToUpper());
            titleCell.CellStyle = styleTitle;

            ++firstRowNumber;

            var list1 = new List<string>();
            list1.Add("STT");
            list1.Add("Mã nhân viên");
            list1.Add("Tên nhân viên");
            list1.Add("Mã vân tay");
            list1.Add("Mã chấm công");
            list1.Add("Phòng ban");
            list1.Add("Ngày quét");
            list1.Add("Tên máy chấm công");

            //Start row 13
            var headerRow = sheet.CreateRow(2);
            ReportHelperExcel.CreateHeaderRow(headerRow, 0, styleheadedColumnTable, list1);


            var idRowStart = 3;
            var datas = nhanSuContext.sp_NS_XemTinhHinhRaVao_New(fromDate, toDate, GetUser().manv, null, null, searchString, null, null).ToList();
            //#region
            if (datas != null && datas.Count > 0)
            {
                var stt = 0;
                int dem = 0;
                foreach (var item in datas)
                {
                    dem = 0;

                    idRowStart++;
                    rowC = sheet.CreateRow(idRowStart);
                    ReportHelperExcel.SetAlignment(rowC, dem++, (++stt).ToString(), hStyleConCenter);
                    ReportHelperExcel.SetAlignment(rowC, dem++, item.maNhanVien, hStyleConLeft);
                    ReportHelperExcel.SetAlignment(rowC, dem++, (item.hoTen), hStyleConLeft);
                    ReportHelperExcel.SetAlignment(rowC, dem++, (item.maChamCong), hStyleConLeft);
                    ReportHelperExcel.SetAlignment(rowC, dem++, (item.maVanTay), hStyleConLeft);
                    ReportHelperExcel.SetAlignment(rowC, dem++, (item.tenPhongBan), hStyleConLeft);
                    ReportHelperExcel.SetAlignment(rowC, dem++, String.Format("{0:dd/MM/yyyy HH:mm:ss}", item.checktime), hStyleConLeft);
                    ReportHelperExcel.SetAlignment(rowC, dem++, item.MachineName, hStyleConLeft);
                }

                sheet.SetColumnWidth(0, 5 * 250);
                sheet.SetColumnWidth(1, 15 * 270);
                sheet.SetColumnWidth(2, 20 * 250);
                sheet.SetColumnWidth(3, 25 * 210);
                sheet.SetColumnWidth(4, 30 * 210);
                sheet.SetColumnWidth(5, 30 * 210);
                sheet.SetColumnWidth(6, 30 * 210);
                sheet.SetColumnWidth(7, 30 * 210);

            }
            else
            {

                sheet.SetColumnWidth(0, 5 * 250);
                sheet.SetColumnWidth(1, 15 * 270);
                sheet.SetColumnWidth(2, 20 * 250);
                sheet.SetColumnWidth(3, 25 * 210);
                sheet.SetColumnWidth(4, 30 * 210);
                sheet.SetColumnWidth(5, 30 * 210);
                sheet.SetColumnWidth(6, 30 * 210);
                sheet.SetColumnWidth(7, 30 * 210);

            }

            var stream = new MemoryStream();
            workbook.Write(stream);

            Response.ContentType = "application/vnd.ms-excel";
            Response.AddHeader("Content-Disposition", string.Format("attachment;filename={0}", filename));
            Response.Clear();

            Response.BinaryWrite(stream.GetBuffer());
            Response.End();

        }
        #endregion


        #region Import file excel từ Zoom vào dữ liệu chấm công

        public FileResult DownloadImportFile()
        {
            string savedFileName = Path.Combine("/UploadFiles/Template/", "ImportDuLieuChamCongZoom.xlsx");
            return File(savedFileName, "multipart/form-data", "ImportDuLieuChamCongZoom.xlsx");
        }

        public ActionResult ImportExcelData(string excelPath)
        {
            int i = 1;
            try
            {

                string[] supportedFiles = { ".xlsx", ".xls" };
                HttpPostedFileBase File;
                File = Request.Files[0];
                if (File.ContentLength > 0)
                {
                    string extension = Path.GetExtension(File.FileName);
                    bool exist = Array.Exists(supportedFiles, element => element == extension);
                    if (exist == false)
                    {
                        return Json(new { success = false });
                    }
                    else
                    {
                        var date = DateTime.Now.ToString("yyyyMMdd-HHMMss");
                        string savedLocation = "/UploadFiles/NhanVien/";
                        Directory.CreateDirectory(savedLocation);
                        var filePath = Server.MapPath(savedLocation);
                        string fileName = date.ToString() + File.FileName;
                        string savedFileName = Path.Combine(filePath, fileName);
                        File.SaveAs(savedFileName);

                        ExcelDataProcessing excelDataProcessor = new ExcelDataProcessing(savedFileName);
                        DataTable dt = excelDataProcessor.GetDataTableWorkSheet("Sheet1");
                        List<tbl_NS_ChamCong> chamCong = new List<tbl_NS_ChamCong>();
                        tbl_NS_ChamCong cc;

                        foreach (DataRow row in dt.Rows)
                        {
                            if (!String.IsNullOrEmpty(row["Mã nhân viên"].ToString()) && !String.IsNullOrEmpty(row["Email"].ToString()))
                            {

                                CultureInfo culture = new CultureInfo("en-US");
                                //Convert.ToDateTime(desiredValue);

                                string maChamCong = nhanSuContext.tbl_NS_NhanViens.Where(d => d.email.Trim().ToLower() == row["Email"].ToString().Trim().ToLower() && d.maNhanVien.Trim().ToLower() == row["Mã nhân viên"].ToString().Trim().ToLower() && ((d.trangThai ?? 0) == 0)).Select(d => d.maChamCong).FirstOrDefault() ?? string.Empty;
                                if (!string.IsNullOrEmpty(maChamCong))
                                {
                                    if (!String.IsNullOrEmpty(row["Thời gian chấm công 1"].ToString()))
                                    {
                                        cc = new tbl_NS_ChamCong();
                                        cc.maChamCong = maChamCong;
                                        cc.maMayChamCong = row["Mã máy chấm công"].ToString().Trim().ToUpper();
                                        string thoiGianChamCong1 = row["Thời gian chấm công 1"].ToString();
                                        try
                                        {
                                            System.Globalization.CultureInfo cti = new System.Globalization.CultureInfo("vi-VN");
                                            DateTime date1 = DateTime.Parse(thoiGianChamCong1, cti, DateTimeStyles.None);
                                            cc.checkTime = date1;
                                        }
                                        catch
                                        {
                                            cc.checkTime = ConvertDatetimeApp(thoiGianChamCong1);
                                        }
                                        chamCong.Add(cc);

                                    }
                                    if (!String.IsNullOrEmpty(row["Thời gian chấm công 2"].ToString()))
                                    {
                                        cc = new tbl_NS_ChamCong();
                                        cc.maChamCong = maChamCong;
                                        cc.maMayChamCong = row["Mã máy chấm công"].ToString().Trim().ToUpper();
                                        string thoiGianChamCong2 = row["Thời gian chấm công 2"].ToString();
                                        try
                                        {
                                            System.Globalization.CultureInfo cti = new System.Globalization.CultureInfo("vi-VN");
                                            DateTime date1 = DateTime.Parse(thoiGianChamCong2, cti, DateTimeStyles.None);
                                            cc.checkTime = date1;

                                        }
                                        catch
                                        {
                                            cc.checkTime = ConvertDatetimeApp(thoiGianChamCong2);
                                        }
                                        chamCong.Add(cc);

                                    }
                                }
                                i++;
                            }

                        }
                        nhanSuContext.tbl_NS_ChamCongs.InsertAllOnSubmit(chamCong);
                        nhanSuContext.SubmitChanges();
                        System.IO.File.Delete(Server.MapPath("/UploadFiles/NhanVien/" + fileName));
                    }
                }
                SaveActiveHistory("Import danh sách nhân viên");
                return Json(new { success = true });
            }
            catch (Exception ex)
            {
                int error = i;
                return View();
            }
        }
        #endregion

        #region Hàm convert datetime
        public DateTime ConvertDatetimeApp(string giaTri)
        {
            string[] formats = {
                                   
                         //ngày tháng năm
                         "d/M/yyyy h:mm:ss tt", "d/M/yyyy h:mm tt", 
                         "dd/MM/yyyy hh:mm:ss","dd/MM/yyyy hh:mm:ss tt",
                         "d/M/yyyy h:mm:ss", "dd/MM/yyyy h:mm:ss tt","dd/MM/yyyy h:mm:ss",
                         "d/M/yyyy hh:mm tt", "d/M/yyyy hh tt", 
                         "d/M/yyyy h:mm", "d/M/yyyy h:mm", 
                         "dd/MM/yyyy hh:mm", "dd/M/yyyy hh:mm",

                         "d-M-yyyy h:mm:ss tt", "d-M-yyyy h:mm tt", 
                         "dd-MM-yyyy hh:mm:ss","dd-MM-yyyy hh:mm:ss tt",
                         "d-M-yyyy h:mm:ss", "dd-MM/yyyy h:mm:ss tt","dd-MM-yyyy h:mm:ss",
                         "d-M-yyyy hh:mm tt", "d-M-yyyy hh tt", 
                         "d-M-yyyy h:mm", "d-M-yyyy h:mm", 
                         "dd-MM-yyyy hh:mm", "dd-MM-yyyy hh:mm",
                                   //tháng ngày năm
                         "M/d/yyyy h:mm:ss tt", "M/d/yyyy h:mm tt", 
                         "MM/dd/yyyy hh:mm:ss","MM/dd/yyyy hh:mm:ss tt",
                         "M/d/yyyy h:mm:ss", "MM/dd/yyyy h:mm:ss tt","MM/dd/yyyy h:mm:ss",
                         "M/d/yyyy hh:mm tt", "M/d/yyyy hh tt", 
                         "M/d/yyyy h:mm", "M/d/yyyy h:mm", 
                         "MM/dd/yyyy hh:mm", "M/dd/yyyy hh:mm",

                         "M-d-yyyy h:mm:ss tt", "M-d-yyyy h:mm tt", 
                         "MM-dd-yyyy hh:mm:ss","MM-dd-yyyy hh:mm:ss tt",
                         "M-d-yyyy h:mm:ss", "MM-dd/yyyy h:mm:ss tt","MM-dd-yyyy h:mm:ss",
                         "M-d-yyyy hh:mm tt", "M-d-yyyy hh tt", 
                         "M-d-yyyy h:mm", "M-d-yyyy h:mm", 
                         "MM-dd-yyyy hh:mm", "M-dd-yyyy hh:mm"
                          };
            return DateTime.ParseExact(giaTri, formats, CultureInfo.InvariantCulture, DateTimeStyles.AssumeLocal);
        }
        #endregion
    }
}
