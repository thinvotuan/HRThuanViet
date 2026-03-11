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

namespace BatDongSan.Controllers.PhieuDeNghi
{
    public class PhieuTangCaCongNhanController : ApplicationController
    {
        // GET: /PhanCaNhanVien/
        LinqDanhMucDataContext linqDM = new LinqDanhMucDataContext();
        LinqNhanSuDataContext linqNS = new LinqNhanSuDataContext();
        LinqHeThongDataContext linqHT = new LinqHeThongDataContext();
        public bool? permission;
        public const string taskIDSystem = "PhieuTangCaCongNhan";//PhieuTangCaCongNhan
        PhieuDeNghiTangCa phieuTangCa;
        tbl_NS_PhieuTangCa_CongNhat _recordTC;
        #region Danh sách phiếu tăng ca công nhân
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
                return View("Index");
            }
            catch (Exception ex)
            {
                return View("error");
            }
        }

        public ActionResult ViewIndex(string qSearch, string tuNgay, string denNgay, string trangThai, int _page = 0)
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
                var datas = linqDM.sp_NS_TangCa_CongNhan_Index(trangThai, fromDate, toDate, qSearch, GetUser().manv, page, ConstantVariable.PAGING_ROWNUMBER_50).ToList();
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
                ThongTinPhieuTangCa(string.Empty);
                return View(phieuTangCa);
            }
            catch (Exception ex)
            {
                return View("error");
            }
        }

        [HttpPost]
        [ValidateInput(false)]
        public ActionResult Create(FormCollection coll)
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
                linqDM.tbl_NS_PhieuTangCa_CongNhats.InsertOnSubmit(_recordTC);
                linqDM.SubmitChanges();
                return RedirectToAction("Edit", new { id = _recordTC.maPhieu });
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
                ThongTinPhieuTangCa(id);
                //Quy trình duyệt
                int trangThaiHT = (int?)linqHT.tbl_HT_DMNguoiDuyets.OrderByDescending(d => d.ID).Where(d => d.maPhieu == phieuTangCa.maPhieu).Select(d => d.trangThai).FirstOrDefault() ?? 0;
                ViewBag.TenTrangThaiDuyet = linqHT.tbl_HT_QuiTrinhDuyet_BuocDuyets.Where(d => d.id == trangThaiHT).Select(d => d.maBuocDuyet).FirstOrDefault() ?? string.Empty;
                ViewBag.URL = Request.Url.AbsoluteUri.ToString();
                var maBuocDuyet = linqHT.tbl_HT_DMNguoiDuyets.OrderByDescending(d => d.ID).Where(d => d.maPhieu == phieuTangCa.maPhieu).FirstOrDefault();
                ViewBag.TenBuocDuyet = linqHT.tbl_HT_QuiTrinhDuyet_BuocDuyets.Where(d => d.id == (maBuocDuyet == null ? 0 : maBuocDuyet.trangThai)).Select(d => d.maBuocDuyet).FirstOrDefault() ?? string.Empty;
                return View(phieuTangCa);
            }
            catch (Exception ex)
            {
                return View("error");
            }
        }

        [HttpPost]
        [ValidateInput(false)]
        public ActionResult Edit(FormCollection coll)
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
                BindDataToSave(coll, coll.Get("maPhieu"));
                linqDM.SubmitChanges();
                return RedirectToAction("Edit", new { id = _recordTC.maPhieu });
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
                var delPB = linqDM.tbl_NS_PhieuTangCa_CongNhats.Where(d => d.maPhieu == id).FirstOrDefault();
                linqDM.tbl_NS_PhieuTangCa_CongNhats.DeleteOnSubmit(delPB);

                var delCT = linqDM.tbl_NS_PhieuTangCa_CongNhat_DSNhanViens.Where(d => d.maPhieu == id);
                linqDM.tbl_NS_PhieuTangCa_CongNhat_DSNhanViens.DeleteAllOnSubmit(delCT);

                var delND = linqDM.GetTable<tbl_HT_DMNguoiDuyet>().Where(d => d.maPhieu == id);
                linqDM.GetTable<tbl_HT_DMNguoiDuyet>().DeleteAllOnSubmit(delND);
                linqDM.SubmitChanges();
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
                _recordTC = new tbl_NS_PhieuTangCa_CongNhat();
                _recordTC.maPhieu = GenerateUtil.CheckLetter("DKTCCN", GetMax());
                _recordTC.nguoiLap = GetUser().manv;
                _recordTC.ngayLap = DateTime.Now;
                _recordTC.loaiCN = Convert.ToInt32(col.Get("loaiCN"));
            }
            else
            {
                _recordTC = linqDM.tbl_NS_PhieuTangCa_CongNhats.Where(d => d.maPhieu == maPhieu).FirstOrDefault();
            }
            _recordTC.ngayTangCa = DateTime.ParseExact(col.Get("ngayTangCa"), "dd/MM/yyyy", null);
            try
            {
                string date = String.Format("{0:MM/dd/yyyy}", _recordTC.ngayTangCa);
                _recordTC.gioBatDau = Convert.ToDateTime(date + " " + col.Get("gioBatDau"));
                _recordTC.gioKetThuc = Convert.ToDateTime(date + " " + col.Get("gioKetThuc"));
            }
            catch
            {
                string date = String.Format("{0:dd/MM/yyyy}", _recordTC.ngayTangCa);
                _recordTC.gioBatDau = Convert.ToDateTime(date + " " + col.Get("gioBatDau"));
                _recordTC.gioKetThuc = Convert.ToDateTime(date + " " + col.Get("gioKetThuc"));
            }

            _recordTC.loaiTangCa = Convert.ToInt32(col.Get("maLoaiTangCa"));
            try
            {
                string date = String.Format("{0:MM/dd/yyyy}", _recordTC.ngayTangCa);
                _recordTC.soGioTangCa = Convert.ToString(col.Get("soGioTangCa"));
                _recordTC.batDauNghiGiuaCa = col.Get("thoiGianNghiGiuaCa") == string.Empty ? (DateTime?)null : Convert.ToDateTime(date + " " + col.Get("thoiGianNghiGiuaCa"));
                _recordTC.ketThucNghiGiuaCa = col.Get("thoiGianNghiKetThucGiuaCa") == string.Empty ? (DateTime?)null : Convert.ToDateTime(date + " " + col.Get("thoiGianNghiKetThucGiuaCa"));
            }
            catch
            {
                string date = String.Format("{0:dd/MM/yyyy}", _recordTC.ngayTangCa);
                _recordTC.soGioTangCa = Convert.ToString(col.Get("soGioTangCa"));
                _recordTC.batDauNghiGiuaCa = col.Get("thoiGianNghiGiuaCa") == string.Empty ? (DateTime?)null : Convert.ToDateTime(date + " " + col.Get("thoiGianNghiGiuaCa"));
                _recordTC.ketThucNghiGiuaCa = col.Get("thoiGianNghiKetThucGiuaCa") == string.Empty ? (DateTime?)null : Convert.ToDateTime(date + " " + col.Get("thoiGianNghiKetThucGiuaCa"));
            }
            _recordTC.thoiGianNghiGiuaCa = Convert.ToDouble(col.Get("soGioNghiGiuaCa"));
            _recordTC.noiDungTangCa = col.Get("ghiChu");
            _recordTC.hinhThucTangCa = "tctl";
            _recordTC.heSoTangCa = Convert.ToDouble(col.Get("heSoTangCa"));
            //Insert danh sách nhân viên tăng ca
            string[] maNhanVien = col.GetValues("maNhanVien");
            List<tbl_NS_PhieuTangCa_CongNhat_DSNhanVien> chiTiet = new List<tbl_NS_PhieuTangCa_CongNhat_DSNhanVien>();
            tbl_NS_PhieuTangCa_CongNhat_DSNhanVien ct;
            var delDSNV = linqDM.tbl_NS_PhieuTangCa_CongNhat_DSNhanViens.Where(d => d.maPhieu == _recordTC.maPhieu);
            linqDM.tbl_NS_PhieuTangCa_CongNhat_DSNhanViens.DeleteAllOnSubmit(delDSNV);
            if (maNhanVien != null && maNhanVien.Count() > 0)
            {
                for (int i = 0; i < maNhanVien.Count(); i++)
                {
                    ct = new tbl_NS_PhieuTangCa_CongNhat_DSNhanVien();
                    ct.maPhieu = _recordTC.maPhieu;
                    ct.maCongNhat = col.GetValues("maNhanVien")[i];
                    chiTiet.Add(ct);
                }
                linqDM.tbl_NS_PhieuTangCa_CongNhat_DSNhanViens.InsertAllOnSubmit(chiTiet);
            }
        }
        #endregion

        #region Thông tin phiếu tăng ca
        public void ThongTinPhieuTangCa(string maPhieu)
        {
            if (string.IsNullOrEmpty(maPhieu))
            {
                phieuTangCa = new PhieuDeNghiTangCa();
                phieuTangCa.maPhieu = GenerateUtil.CheckLetter("DKTCCN", GetMax());
                phieuTangCa.ngayLap = DateTime.Now;
                phieuTangCa.nguoiLap = GetUser().manv;
                phieuTangCa.NhanVien = new BatDongSan.Models.NhanSu.NhanVienModel
                {
                    maNhanVien = GetUser().manv,
                    hoVaTen = HoVaTen(GetUser().manv)
                };
                var tblLoaiNghiPhep = linqDM.tbl_DM_LoaiNghiPheps.Where(d => d.maLoaiNghiPhep == "PhieuTangCa").FirstOrDefault();
                if (tblLoaiNghiPhep == null) tblLoaiNghiPhep = new tbl_DM_LoaiNghiPhep();
                phieuTangCa.ngayTangCa = DateTime.Now;
                phieuTangCa.soNgayCongTac = 1;
                phieuTangCa.soNgayRangBuoc = tblLoaiNghiPhep.soNgayRangBuoc ?? 0;
                phieuTangCa.heSoTangCa = 1.3;
                BindDataLoaiTangCa(0);
            }
            else
            {
                DMNguoiDuyetController nd = new DMNguoiDuyetController();
                phieuTangCa = (from tc in linqDM.tbl_NS_PhieuTangCa_CongNhats
                               //join ltc in linqDM.tbl_DM_LoaiTangCas on tc.loaiTangCa equals ltc.id into dtDong
                               //from ltc2 in dtDong.DefaultIfEmpty()
                               where tc.maPhieu == maPhieu
                               select new PhieuDeNghiTangCa
                               {
                                   maPhieu = tc.maPhieu,
                                   ngayLap = tc.ngayLap,
                                   nguoiLap = tc.nguoiLap,
                                   NhanVien = new NhanVienModel(tc.nguoiLap, HoVaTen(tc.nguoiLap)),
                                   ngayTangCa = tc.ngayTangCa,
                                   gioBatDau = tc.gioBatDau,
                                   gioKetThuc = tc.gioKetThuc,
                                   soGioTangCa = tc.soGioTangCa,
                                   maLoaiTangCa = tc.loaiTangCa,
                                   // tenLoaiTangCa = ltc2.loaiTangCa,
                                   heSoTangCa = tc.heSoTangCa ?? 1,
                                   thoiGianNghiGiuaCa = tc.batDauNghiGiuaCa,
                                   thoiGianNghiKetThucGiuaCa = tc.ketThucNghiGiuaCa,
                                   soGioNghiGiuaCa = (int)tc.thoiGianNghiGiuaCa,
                                   ghiChu = tc.noiDungTangCa,
                                   maQuiTrinhDuyet = tc.maQuiTrinhDuyet ?? 0,
                                   hinhThucTangCa = tc.hinhThucTangCa,
                                   Duyet = nd.GetDetailByMaPhieuTheoQuiTrinhDong(tc.maPhieu, tc.maQuiTrinhDuyet ?? 0),
                                   loaiCN = tc.loaiCN ?? 1//1 là xây dựng, 2 là bảo hành,

                               }).FirstOrDefault();
                //Danh sách chi tiêt công nhân tham dự tăng ca
                var listCTCN = (from nv in linqDM.tbl_NS_PhieuTangCa_CongNhat_DSNhanViens
                                join cn in linqDM.tbl_NS_DanhSachCongNhans on nv.maCongNhat equals cn.maCongNhan into dtDong
                                from cn2 in dtDong.DefaultIfEmpty()
                                where nv.maPhieu == maPhieu
                                select new NhanVienModel
                                {
                                    maNhanVien = nv.maCongNhat,
                                    hoVaTen = cn2.ho + " " + cn2.ten,
                                    email = cn2.email,
                                    CMNDSo = cn2.CMNDSo,
                                    maChamCong = cn2.maChamCong,
                                    maPhongBan = cn2.maPhongBan
                                }).ToList();
                ViewBag.ListCN = listCTCN;
                Administrator(GetUser().manv);
                QLChamCong(GetUser().manv);
                AdminNhanSu(GetUser().manv);
                BindDataLoaiTangCa(phieuTangCa.maLoaiTangCa ?? 0);
            }
            BindDataPhongBan(string.Empty);
        }

        public string GetMax()
        {
            return linqDM.tbl_NS_PhieuTangCa_CongNhats.OrderByDescending(d => d.ngayLap).Select(d => d.maPhieu).FirstOrDefault();
        }

        public void BindDataLoaiTangCa(int loaiTangCa)
        {
            IList<tbl_DM_LoaiTangCa> loaiTangCas = linqDM.tbl_DM_LoaiTangCas.ToList();
            loaiTangCas.Insert(0, new tbl_DM_LoaiTangCa() { id = 0, loaiTangCa = "Chọn loại tăng ca" });
            ViewBag.LoaiTangCa = new SelectList(loaiTangCas, "id", "loaiTangCa", loaiTangCa);
        }
        #endregion

        #region Binddata Combobox
        private void BindDataPhongBan(string maPhongBan)
        {
            Dictionary<string, string> dict = new Dictionary<string, string>();
            dict.Add("", "Chọn bộ phận");
            var listBP = linqDM.sp_NS_DanhSachPhongBanCongNhat_Index(string.Empty, string.Empty, null).ToList();
            foreach (var item in listBP)
            {
                dict.Add(item.maPhongBan, item.tenPhongBan);
            }
            ViewBag.PhongBans = new SelectList(dict, "Key", "Value", maPhongBan);
        }

        #endregion

        #region Load danh sách công nhật
        private int defaultPageSize = 10;
        public ActionResult LoadDanhSachCongNhat(string maPhongBan, string qSearch, int? page, int? pageSize, int? loaiCN)
        {
            try
            {
                if (loaiCN == 1)//Công nhân xây dựng
                {
                    //Xử lý các tham số
                    TempData["Params"] = qSearch + "," + maPhongBan + "," + loaiCN;
                    int currentPageIndex = page.HasValue ? page.Value : 1;
                    defaultPageSize = pageSize ?? 10;
                    int? tongSoDong = 0;
                    var listNhanViens = linqDM.sp_NS_DanhSachCongNhan_Index(maPhongBan, qSearch, currentPageIndex, defaultPageSize, GetUser().manv).ToList();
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
                else
                {
                    //Xử lý các tham số
                    TempData["Params"] = qSearch + "," + maPhongBan + "," + loaiCN;
                    int currentPageIndex = page.HasValue ? page.Value : 1;
                    defaultPageSize = pageSize ?? 10;
                    int? tongSoDong = 0;
                    var listNhanViens = linqDM.sp_NS_DanhSachCongNhanBaoHanh_Index(maPhongBan, qSearch, currentPageIndex, defaultPageSize, GetUser().manv).ToList();
                    try
                    {
                        ViewBag.Count = listNhanViens[0].tongSoDong;
                        tongSoDong = listNhanViens[0].tongSoDong;
                    }
                    catch
                    {
                        ViewBag.Count = 0;
                    }

                    return PartialView("Partial_LoadCongNhat_BaoHanh", listNhanViens.ToPagedList(currentPageIndex, defaultPageSize, true, tongSoDong));
                }
            }
            catch (Exception ex)
            {
                return PartialView("error");
            }

        }
        #endregion

    }
}
