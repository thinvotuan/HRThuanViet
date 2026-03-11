using System;
using System.Collections.Generic;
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

namespace BatDongSan.Controllers.NhanSu
{
    public class PhanCaCongNhanController : ApplicationController
    { //
        // GET: /PhanCaNhanVien/
        LinqDanhMucDataContext linqDM = new LinqDanhMucDataContext();
        LinqNhanSuDataContext linqNS = new LinqNhanSuDataContext();
        public bool? permission;
        public const string taskIDSystem = "PhanCaCongNhan";
        private IList<BatDongSan.Models.DanhMuc.tbl_DM_PhongBan> phongBans;
        private StringBuilder buildTree;
        PhanCaCongNhanModel pcModel;
        tbl_NS_PhanCa_CongNhat _recordPC;
        tbl_NS_PhanCa_CongNhat_ChiTiet phanCaChiTiet;
        #region Danh sách phân ca
        public ActionResult Index(int? page, string qSearch, int? loaiPhanCa)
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
                var List = linqDM.sp_NS_PhanCa_CongNhan_Index(qSearch, loaiPhanCa ?? 1).ToList();
                int currentPageIndex = page.HasValue ? page.Value : 1;
                ViewBag.Count = List.Count();
                ViewBag.Search = qSearch;
                ViewBag.ListPC = List;
                if (Request.IsAjaxRequest())
                {
                    return PartialView("ViewIndex");
                }
                return View();
            }
            catch (Exception ex)
            {
                return View("error");
            }
        }

        public ActionResult ViewIndexBH(int? page, string qSearch, int? loaiPhanCa)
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
                var List = linqDM.sp_NS_PhanCa_CongNhan_Index(qSearch, loaiPhanCa ?? 2).ToList();
                int currentPageIndex = page.HasValue ? page.Value : 1;
                ViewBag.Count = List.Count();
                ViewBag.Search = qSearch;
                ViewBag.ListPC = List;
                return PartialView("ViewIndexBH");
            }
            catch (Exception ex)
            {
                return View("error");
            }
        }
        #endregion

        #region Thêm, xóa, sửa phân ca công nhân
        public ActionResult Create(int? loaiPC)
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
                ThongTinPhanCa(string.Empty, loaiPC);
                return View(pcModel);
            }
            catch (Exception ex)
            {
                return PartialView("error");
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
                BindDataToSaveQDGLV(_recordPC.maPhanCa, coll);
                linqDM.tbl_NS_PhanCa_CongNhats.InsertOnSubmit(_recordPC);
                linqDM.SubmitChanges();
                return RedirectToAction("Edit", new { id = _recordPC.maPhanCa });
            }
            catch (Exception ex)
            {
                return View("error");
            }
        }

        public ActionResult Edit(string id, string shiftDetailId)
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
                ThongTinPhanCa(id, null);
                ThongTinGioTrongCa(id, string.Empty, shiftDetailId);
                ThongTinGioLamViec(id);
                return View(pcModel);
            }
            catch (Exception ex)
            {
                return PartialView("error");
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
                BindDataToSave(coll, coll.Get("MaPhanCa"));
                //BindDataToSaveQDG(coll.Get("MaPhanCa"), coll);
                BindDataToSaveQDGLV(coll.Get("MaPhanCa"), coll);
                linqDM.SubmitChanges();
                return RedirectToAction("Edit", new { id = _recordPC.maPhanCa });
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
                var delPB = linqDM.tbl_NS_PhanCa_CongNhats.Where(d => d.maPhanCa == id).FirstOrDefault();
                linqDM.tbl_NS_PhanCa_CongNhats.DeleteOnSubmit(delPB);

                var delPCNV = linqDM.tbl_NS_PhanCa_CongNhat_NhanViens.Where(d => d.maPhanCa == id);
                linqDM.tbl_NS_PhanCa_CongNhat_NhanViens.DeleteAllOnSubmit(delPCNV);

                var delCT = linqDM.tbl_NS_PhanCa_CongNhat_ChiTiets.Where(d => d.maPhanCa == id);
                linqDM.tbl_NS_PhanCa_CongNhat_ChiTiets.DeleteAllOnSubmit(delCT);

                var delGL = linqDM.tbl_NS_PhanCa_CongNhat_GioLamViecs.Where(d => d.maPhanCa == id);
                linqDM.tbl_NS_PhanCa_CongNhat_GioLamViecs.DeleteAllOnSubmit(delGL);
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


        public void BindDataToSave(FormCollection col, string maPhanCa)
        {
            if (string.IsNullOrEmpty(maPhanCa))
            {
                _recordPC = new tbl_NS_PhanCa_CongNhat();
                _recordPC.maPhanCa = GenerateUtil.CheckLetter("PCCN", GetMax());
                _recordPC.tenPhanCa = col.Get("TenPhanCa");
                _recordPC.nguoiLap = GetUser().manv;
                _recordPC.ngayLap = DateTime.Now;
                _recordPC.loaiPhanCa = Convert.ToInt32(col.Get("LoaiPhanCa"));
            }
            else
            {
                _recordPC = linqDM.tbl_NS_PhanCa_CongNhats.Where(d => d.maPhanCa == maPhanCa).FirstOrDefault();
            }
            _recordPC.ngayApDung = String.IsNullOrEmpty(col.Get("NgayApDung")) ? (DateTime?)null : DateTime.ParseExact(col.Get("NgayApDung"), "dd/MM/yyyy", CultureInfo.InvariantCulture);
            _recordPC.thuHai = col.Get("monday").Contains("true");
            _recordPC.thuBa = col.Get("tuesday").Contains("true");
            _recordPC.thuTu = col.Get("wednesday").Contains("true");
            _recordPC.thuNam = col.Get("thursday").Contains("true");
            _recordPC.thuSau = col.Get("friday").Contains("true");
            _recordPC.thuBay = col.Get("sathurday").Contains("true");
            _recordPC.chuNhat = col.Get("sunday").Contains("true");
            _recordPC.ghiChu = col.Get("GhiChu");
            _recordPC.tongGioLamViec = string.IsNullOrEmpty(col.Get("TongGioLamViec")) ? 0 : Convert.ToDecimal(col.Get("TongGioLamViec"));
            ////Insert danh sách nhân viên theo ca làm việc
            //var delPCCN = linqDM.tbl_NS_PhanCa_CongNhat_NhanViens.Where(d => d.maPhanCa == _recordPC.maPhanCa);
            //linqDM.tbl_NS_PhanCa_CongNhat_NhanViens.DeleteAllOnSubmit(delPCCN);
            //List<tbl_NS_PhanCa_CongNhat_NhanVien> listCN = new List<tbl_NS_PhanCa_CongNhat_NhanVien>();
            //tbl_NS_PhanCa_CongNhat_NhanVien cn;
            //string[] maCongNhan = col.GetValues("MaCongNhat");
            //if (maCongNhan != null && maCongNhan.Count() > 0)
            //{
            //    for (int i = 0; i < maCongNhan.Count(); i++)
            //    {
            //        cn = new tbl_NS_PhanCa_CongNhat_NhanVien();
            //        cn.maPhanCa = _recordPC.maPhanCa;
            //        cn.maCongNhan = maCongNhan[i];
            //        listCN.Add(cn);
            //    }
            //    linqDM.tbl_NS_PhanCa_CongNhat_NhanViens.InsertAllOnSubmit(listCN);
            //}
        }

        public void BindDataToSaveQDGLV(string id, FormCollection colection)
        {
            var delQDGLV = linqDM.tbl_NS_PhanCa_CongNhat_GioLamViecs.Where(d => d.maPhanCa == id);
            linqDM.tbl_NS_PhanCa_CongNhat_GioLamViecs.DeleteAllOnSubmit(delQDGLV);
            string date = String.Format("{0:dd/MM/yyyy}", DateTime.Now);
            string[] MaCaLamViec = colection.GetValues("MaCaLamViec");
            List<tbl_NS_PhanCa_CongNhat_GioLamViec> listCLV = new List<tbl_NS_PhanCa_CongNhat_GioLamViec>();
            tbl_NS_PhanCa_CongNhat_GioLamViec ct;
            if (MaCaLamViec.Count() > 0)
            {
                for (int i = 0; i < MaCaLamViec.Count(); i++)
                {
                    ct = new tbl_NS_PhanCa_CongNhat_GioLamViec();
                    ct.maPhanCa = id;
                    ct.maCaLamViec = MaCaLamViec[i];
                    ct.gioBatDau = DateTime.ParseExact(date + " " + colection.GetValues("GioBDQD")[i], "dd/MM/yyyy HH:mm", CultureInfo.InvariantCulture);
                    ct.gioKetThuc = DateTime.ParseExact(date + " " + colection.GetValues("GioKTQD")[i], "dd/MM/yyyy HH:mm", CultureInfo.InvariantCulture);
                    ct.heSoT2 = string.IsNullOrEmpty(colection.GetValues("HeSoThu2")[i]) ? 1 : Convert.ToDouble(colection.GetValues("HeSoThu2")[i]);
                    ct.heSoT3 = string.IsNullOrEmpty(colection.GetValues("HeSoThu3")[i]) ? 1 : Convert.ToDouble(colection.GetValues("HeSoThu3")[i]);
                    ct.heSoT4 = string.IsNullOrEmpty(colection.GetValues("HeSoThu4")[i]) ? 1 : Convert.ToDouble(colection.GetValues("HeSoThu4")[i]);
                    ct.heSoT5 = string.IsNullOrEmpty(colection.GetValues("HeSoThu5")[i]) ? 1 : Convert.ToDouble(colection.GetValues("HeSoThu5")[i]);
                    ct.heSoT6 = string.IsNullOrEmpty(colection.GetValues("HeSoThu6")[i]) ? 1 : Convert.ToDouble(colection.GetValues("HeSoThu6")[i]);
                    ct.heSoT7 = string.IsNullOrEmpty(colection.GetValues("HeSoThu7")[i]) ? 1 : Convert.ToDouble(colection.GetValues("HeSoThu7")[i]);
                    ct.heSoCN = string.IsNullOrEmpty(colection.GetValues("HeSoCN")[i]) ? 1 : Convert.ToDouble(colection.GetValues("HeSoCN")[i]);
                    listCLV.Add(ct);
                }
                linqDM.tbl_NS_PhanCa_CongNhat_GioLamViecs.InsertAllOnSubmit(listCLV);
            }
        }

        public void BindDataToSaveQDG(string id, FormCollection colection)
        {
            var phanCa = linqDM.tbl_NS_PhanCa_CongNhats.Where(d => d.maPhanCa == id).FirstOrDefault();
            string date = String.Format("{0:dd/MM/yyyy}", DateTime.Now);
            if (String.IsNullOrEmpty(colection.Get("shiftDetailId")))
            {
                phanCaChiTiet = new tbl_NS_PhanCa_CongNhat_ChiTiet();
            }
            else
            {
                phanCaChiTiet = linqDM.tbl_NS_PhanCa_CongNhat_ChiTiets.Where(d => d.maPhanCa == id).FirstOrDefault();
            }
            phanCaChiTiet.maThu = Convert.ToByte(colection.Get("weekdayId"));
            phanCaChiTiet.maPhanCa = id;
            phanCaChiTiet.soGio = Convert.ToDecimal(colection.Get("chiTiet.soGio"));
            if (!String.IsNullOrEmpty(colection.Get("chiTiet.diTreChoPhep")))
            {
                phanCaChiTiet.diTreChoPhep = Convert.ToByte(colection.Get("chiTiet.diTreChoPhep"));
            }
            if (!String.IsNullOrEmpty(colection.Get("chiTiet.veSomChoPhep")))
            {
                phanCaChiTiet.veSomChoPhep = Convert.ToByte(colection.Get("chiTiet.veSomChoPhep"));
            }
            phanCaChiTiet.nghiGiuaCa = Convert.ToBoolean(colection.Get("chiTiet.nghiGiuaCa"));

            if (phanCaChiTiet.nghiGiuaCa ?? false)
            {
                phanCaChiTiet.thoiGianNghiGiuaCa = Convert.ToByte(colection.Get("chiTiet.thoiGianNghiGiuaCa"));

                phanCaChiTiet.batDauNghiGiuaCa = DateTime.ParseExact(date + " " + colection.Get("chiTiet.batDauNghiGiuaCa"), "dd/MM/yyyy HH:mm", CultureInfo.InvariantCulture);
                phanCaChiTiet.ketThucNghiGiuaCa = DateTime.ParseExact(date + " " + colection.Get("chiTiet.ketThucNghiGiuaCa"), "dd/MM/yyyy HH:mm", CultureInfo.InvariantCulture);
            }
            else
            {
                phanCaChiTiet.thoiGianNghiGiuaCa = null;
                phanCaChiTiet.batDauNghiGiuaCa = null;
                phanCaChiTiet.ketThucNghiGiuaCa = null;
            }
            phanCaChiTiet.ghiChu = colection.Get("chiTiet.ghiChu");
            phanCaChiTiet.gioKetThuc = DateTime.ParseExact(date + " " + colection.Get("chiTiet.gioKetThuc"), "dd/MM/yyyy HH:mm", CultureInfo.InvariantCulture);
            phanCaChiTiet.heSo = Convert.ToDecimal(colection.Get("chiTiet.heSo"));
            phanCaChiTiet.gioBatDau = DateTime.ParseExact(date + " " + colection.Get("chiTiet.gioBatDau"), "dd/MM/yyyy HH:mm", CultureInfo.InvariantCulture);

            phanCaChiTiet.userName = GetUser().userName;
            phanCaChiTiet.ngayCapNhat = DateTime.Now;

            if (String.IsNullOrEmpty(colection.Get("shiftDetailId")))
            {
                linqDM.tbl_NS_PhanCa_CongNhat_ChiTiets.InsertOnSubmit(phanCaChiTiet);
                linqDM.SubmitChanges();
            }
            else
            {
                linqDM.SubmitChanges();
            }
            if (colection.Get("autoUpdate").Contains("true"))
            {
                AutoUpdateDayOfShift(phanCaChiTiet);
            }
        }

        public ActionResult Details(string id, string weekdayId, string shiftDetailId)
        {
            try
            {
                #region Role user
                permission = GetPermission(taskIDSystem, BangPhanQuyen.QuyenXemChiTiet);
                if (!permission.HasValue)
                    return View("LogIn");
                if (!permission.Value)
                    return View("AccessDenied");
                #endregion
                var phanCa = linqDM.tbl_NS_PhanCa_CongNhats.Where(d => d.maPhanCa == id).FirstOrDefault();
                var ChiTietPhanCa = (from p in linqDM.tbl_NS_PhanCa_CongNhat_ChiTiets.Where(d => d.maPhanCa == id)
                                     select new DMPhanCaChiTiet
                                     {
                                         soGio = p.soGio,
                                         veSomChoPhep = p.veSomChoPhep ?? 0,
                                         diTreChoPhep = p.diTreChoPhep ?? 0,
                                         nghiGiuaCa = p.nghiGiuaCa ?? false,
                                         ghiChu = p.ghiChu,
                                         gioKetThuc = p.gioKetThuc,
                                         heSo = p.heSo,
                                         gioBatDau = p.gioBatDau,
                                         thoiGianNghiGiuaCa = p.thoiGianNghiGiuaCa ?? 0,
                                         ketThucNghiGiuaCa = p.ketThucNghiGiuaCa,
                                         batDauNghiGiuaCa = p.batDauNghiGiuaCa,
                                     }).FirstOrDefault();
                ViewBag.ChiTietPhanCa = ChiTietPhanCa;
                ViewData["weekdayId"] = String.IsNullOrEmpty(weekdayId) ? String.Empty : weekdayId;
                ViewData["shiftDetailId"] = String.IsNullOrEmpty(shiftDetailId) ? String.Empty : shiftDetailId;
                return View("QuyDinhGio", phanCa);
            }
            catch (Exception ex)
            {
                //write log
                Log4Net.WriteLog(log4net.Core.Level.Error, ex.Message);

                return View("Error");
            }
        }

        [HttpPost]
        public ActionResult Details(string id, FormCollection colection)
        {
            var phanCa = linqDM.tbl_NS_PhanCa_CongNhats.Where(d => d.maPhanCa == id).FirstOrDefault();
            string date = String.Format("{0:dd/MM/yyyy}", DateTime.Now);
            if (String.IsNullOrEmpty(colection.Get("shiftDetailId")))
            {
                phanCaChiTiet = new tbl_NS_PhanCa_CongNhat_ChiTiet();
            }
            else
            {
                phanCaChiTiet = linqDM.tbl_NS_PhanCa_CongNhat_ChiTiets.Where(d => d.maPhanCa == id).FirstOrDefault();
            }
            phanCaChiTiet.maThu = Convert.ToByte(colection.Get("weekdayId"));
            phanCaChiTiet.maPhanCa = id;
            phanCaChiTiet.soGio = Convert.ToDecimal(colection.Get("chiTiet.soGio"));
            if (!String.IsNullOrEmpty(colection.Get("chiTiet.diTreChoPhep")))
            {
                phanCaChiTiet.diTreChoPhep = Convert.ToByte(colection.Get("chiTiet.diTreChoPhep"));
            }
            if (!String.IsNullOrEmpty(colection.Get("chiTiet.veSomChoPhep")))
            {
                phanCaChiTiet.veSomChoPhep = Convert.ToByte(colection.Get("chiTiet.veSomChoPhep"));
            }
            phanCaChiTiet.nghiGiuaCa = Convert.ToBoolean(colection.Get("chiTiet.nghiGiuaCa"));

            if (phanCaChiTiet.nghiGiuaCa ?? false)
            {
                phanCaChiTiet.thoiGianNghiGiuaCa = Convert.ToByte(colection.Get("chiTiet.thoiGianNghiGiuaCa"));

                phanCaChiTiet.batDauNghiGiuaCa = DateTime.ParseExact(date + " " + colection.Get("chiTiet.batDauNghiGiuaCa"), "dd/MM/yyyy HH:mm", CultureInfo.InvariantCulture);
                phanCaChiTiet.ketThucNghiGiuaCa = DateTime.ParseExact(date + " " + colection.Get("chiTiet.ketThucNghiGiuaCa"), "dd/MM/yyyy HH:mm", CultureInfo.InvariantCulture);
            }
            else
            {
                phanCaChiTiet.thoiGianNghiGiuaCa = null;
                phanCaChiTiet.batDauNghiGiuaCa = null;
                phanCaChiTiet.ketThucNghiGiuaCa = null;
            }
            phanCaChiTiet.ghiChu = colection.Get("chiTiet.ghiChu");
            phanCaChiTiet.gioKetThuc = DateTime.ParseExact(date + " " + colection.Get("chiTiet.gioKetThuc"), "dd/MM/yyyy HH:mm", CultureInfo.InvariantCulture);
            //Convert.ToDateTime(date + " " + colection.Get("chiTiet.gioKetThuc"));
            phanCaChiTiet.heSo = Convert.ToDecimal(colection.Get("chiTiet.heSo"));
            phanCaChiTiet.gioBatDau = DateTime.ParseExact(date + " " + colection.Get("chiTiet.gioBatDau"), "dd/MM/yyyy HH:mm", CultureInfo.InvariantCulture);
            //Convert.ToDateTime(date + " " + colection.Get("chiTiet.gioBatDau"));

            phanCaChiTiet.userName = GetUser().userName;
            phanCaChiTiet.ngayCapNhat = DateTime.Now;

            if (String.IsNullOrEmpty(colection.Get("shiftDetailId")))
            {
                linqDM.tbl_NS_PhanCa_CongNhat_ChiTiets.InsertOnSubmit(phanCaChiTiet);
                linqDM.SubmitChanges();
            }
            else
                linqDM.SubmitChanges();

            if (colection.Get("autoUpdate").Contains("true"))
            {
                AutoUpdateDayOfShift(phanCaChiTiet);
            }
            return RedirectToAction("Details", new { id = phanCa.maPhanCa, weekdayId = colection.Get("weekdayId"), shiftDetailId = phanCaChiTiet.maPhanCaChiTiet });
        }

        public ActionResult GetShiftDetail(int dayOfWeek, string shiftId)
        {
            var phanCaChiTiet = GetShiftDetailByIdAndDayOfWeek(dayOfWeek, shiftId);
            if (phanCaChiTiet != null)
            {
                tbl_NS_PhanCa_CongNhat_ChiTiet json = new tbl_NS_PhanCa_CongNhat_ChiTiet();
                json.maThu = phanCaChiTiet.maThu;
                json.maPhanCa = phanCaChiTiet.maPhanCa;
                json.maPhanCaChiTiet = phanCaChiTiet.maPhanCaChiTiet;
                json.soGio = phanCaChiTiet.soGio;
                json.hourStartShift = String.Format("{0:HH:mm}", phanCaChiTiet.gioBatDau);
                json.hourEndShift = String.Format("{0:HH:mm}", phanCaChiTiet.gioKetThuc);
                json.heSo = phanCaChiTiet.heSo;
                json.diTreChoPhep = phanCaChiTiet.diTreChoPhep;
                json.veSomChoPhep = phanCaChiTiet.veSomChoPhep;
                json.nghiGiuaCa = phanCaChiTiet.nghiGiuaCa;
                json.thoiGianNghiGiuaCa = phanCaChiTiet.thoiGianNghiGiuaCa;
                json.hourStartBetweenShift = String.Format("{0:HH:mm}", phanCaChiTiet.batDauNghiGiuaCa);
                json.hourEndBetweenShift = String.Format("{0:HH:mm}", phanCaChiTiet.ketThucNghiGiuaCa);
                json.ghiChu = phanCaChiTiet.ghiChu;

                return Json(json);
            }
            else
                return Json(String.Empty);
        }

        public tbl_NS_PhanCa_CongNhat_ChiTiet GetShiftDetailByIdAndDayOfWeek(int dayOfWeek, string shiftId)
        {
            var shiftDetail = linqDM.tbl_NS_PhanCa_CongNhat_ChiTiets.Where(d => d.maPhanCa == shiftId && d.maThu == dayOfWeek).FirstOrDefault();

            return shiftDetail;
        }
        #endregion

        #region Cập nhật số giờ phân ca các ngày còn lại trong tuần
        public void AutoUpdateDayOfShift(tbl_NS_PhanCa_CongNhat_ChiTiet shiftDetail)
        {
            try
            {
                tbl_NS_PhanCa_CongNhat shift = linqDM.tbl_NS_PhanCa_CongNhats.Where(d => d.maPhanCa == shiftDetail.maPhanCa).FirstOrDefault();

                if (shift.thuHai ?? false)
                {
                    AutoUpdateDayOfShiftExtend(2, shiftDetail);
                }
                if (shift.thuBa ?? false)
                {
                    AutoUpdateDayOfShiftExtend(3, shiftDetail);
                }
                if (shift.thuTu ?? false)
                {
                    AutoUpdateDayOfShiftExtend(4, shiftDetail);
                }
                if (shift.thuNam ?? false)
                {
                    AutoUpdateDayOfShiftExtend(5, shiftDetail);
                }
                if (shift.thuSau ?? false)
                {
                    AutoUpdateDayOfShiftExtend(6, shiftDetail);
                }
                if (shift.thuBay ?? false)
                {
                    AutoUpdateDayOfShiftExtend(7, shiftDetail);
                }
                if (shift.chuNhat ?? false)
                {
                    AutoUpdateDayOfShiftExtend(1, shiftDetail);
                }
            }
            catch { }
        }
        private void AutoUpdateDayOfShiftExtend(int weekDayId, tbl_NS_PhanCa_CongNhat_ChiTiet shiftDetail)
        {
            var record = GetShiftDetailByIdAndDayOfWeek(weekDayId, shiftDetail.maPhanCa);
            if (record == null)
            {
                tbl_NS_PhanCa_CongNhat_ChiTiet shiftDetailNew = new tbl_NS_PhanCa_CongNhat_ChiTiet();
                shiftDetailNew.maThu = (byte)weekDayId;
                shiftDetailNew.maPhanCa = shiftDetail.maPhanCa;
                shiftDetailNew.soGio = shiftDetail.soGio;
                shiftDetailNew.gioBatDau = shiftDetail.gioBatDau;
                shiftDetailNew.gioKetThuc = shiftDetail.gioKetThuc;
                shiftDetailNew.heSo = shiftDetail.heSo;
                shiftDetailNew.diTreChoPhep = shiftDetail.diTreChoPhep;
                shiftDetailNew.veSomChoPhep = shiftDetail.veSomChoPhep;
                shiftDetailNew.nghiGiuaCa = shiftDetail.nghiGiuaCa;
                shiftDetailNew.thoiGianNghiGiuaCa = shiftDetail.thoiGianNghiGiuaCa;
                shiftDetailNew.batDauNghiGiuaCa = shiftDetail.batDauNghiGiuaCa;
                shiftDetailNew.ketThucNghiGiuaCa = shiftDetail.ketThucNghiGiuaCa;
                shiftDetailNew.ghiChu = shiftDetail.ghiChu;
                shiftDetailNew.userName = shiftDetail.userName;
                shiftDetailNew.ngayCapNhat = shiftDetail.ngayCapNhat;
                linqDM.tbl_NS_PhanCa_CongNhat_ChiTiets.InsertOnSubmit(shiftDetailNew);
                linqDM.SubmitChanges();
            }
        }
        #endregion

        #region Thông tin phân ca công nhật
        public void ThongTinPhanCa(string maPhanCa, int? loaiPC)
        {
            if (string.IsNullOrEmpty(maPhanCa))
            {
                pcModel = new PhanCaCongNhanModel();
                pcModel.MaPhanCa = GenerateUtil.CheckLetter("PCCN", GetMax());
                pcModel.NguoiLap = GetUser().manv;
                pcModel.TenNguoiLap = HoVaTen(pcModel.NguoiLap);
                pcModel.NgayLap = DateTime.Now;
                pcModel.ThuHai = true;
                pcModel.ThuBa = true;
                pcModel.ThuTu = true;
                pcModel.ThuNam = true;
                pcModel.ThuSau = true;
                pcModel.ThuBay = true;
                pcModel.ChuNhat = true;
                pcModel.TinhNgayGioCong = true;
                pcModel.LoaiPhanCa = loaiPC ?? 1;//1 là Xây dựng, 2 là Bảo Hành
            }
            else
            {
                pcModel = (from pc in linqDM.tbl_NS_PhanCa_CongNhats
                           join nv in linqDM.GetTable<tbl_NS_NhanVien>() on pc.nguoiLap equals nv.maNhanVien into dtDong
                           from nv2 in dtDong.DefaultIfEmpty()
                           where pc.maPhanCa == maPhanCa
                           select new PhanCaCongNhanModel
                           {
                               MaPhanCa = pc.maPhanCa,
                               TenPhanCa = pc.tenPhanCa,
                               NguoiLap = pc.nguoiLap,
                               TenNguoiLap = nv2.ho + " " + nv2.ten,
                               GhiChu = pc.ghiChu,
                               TongGioLamViec = pc.tongGioLamViec ?? 0,
                               ThuHai = pc.thuHai ?? true,
                               ThuBa = pc.thuBa ?? true,
                               ThuTu = pc.thuTu ?? true,
                               ThuNam = pc.thuNam ?? true,
                               ThuSau = pc.thuSau ?? true,
                               ThuBay = pc.thuBay ?? true,
                               ChuNhat = pc.chuNhat ?? true,
                               NgayLap = pc.ngayLap ?? DateTime.Now,
                               NgayApDung = pc.ngayApDung,
                               LoaiPhanCa = pc.loaiPhanCa ?? 1,
                           }).FirstOrDefault();

                ViewBag.ListNV = (from pb in linqDM.tbl_NS_PhanCa_CongNhat_NhanViens
                                  join cn in linqDM.tbl_NS_DanhSachCongNhans on pb.maCongNhan equals cn.maCongNhan into dtDong
                                  from cn2 in dtDong.DefaultIfEmpty()
                                  where pb.maPhanCa == maPhanCa
                                  select new ListPhongBanCongNhat
                                  {
                                      MaPhongBan = pb.maPhanCa,
                                      MaCongNhat = cn2.maCongNhan,
                                      TenCongNhat = cn2.ho + " " + cn2.ten,
                                      MaChamCong = cn2.maChamCong,
                                      CMND = cn2.CMNDSo
                                  }).ToList();
            }
            BindDataPhongBan(string.Empty);
        }

        public string GetMax()
        {
            return linqDM.tbl_NS_PhanCa_CongNhats.OrderByDescending(d => d.ngayLap).Select(d => d.maPhanCa).FirstOrDefault() ?? string.Empty;
        }
        #endregion

        #region Load danh mục ca làm việc
        public ActionResult LoadDanhSachCaLamViec()
        {
            try
            {
                ViewBag.ListDMCLV = linqDM.tbl_DM_CaLamViecs.OrderBy(d => d.thuTu).ToList();
                return PartialView("Partial_LoadDanhMucCLV");
            }
            catch (Exception ex)
            {
                return PartialView("error");
            }

        }
        #endregion

        #region Load danh sách công nhật
        private int defaultPageSize = 10;
        public ActionResult LoadDanhSachCongNhat(string maPhongBan, string qSearch, int? page, int? pageSize, int? loaiPhanCa)
        {
            try
            {
                if (loaiPhanCa == 1)
                {
                    //Xử lý các tham số
                    TempData["Params"] = qSearch + "," + maPhongBan + "," + loaiPhanCa;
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
                    TempData["Params"] = qSearch + "," + maPhongBan + "," + loaiPhanCa;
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

        #region Load danh sách công nhân theo phân ca
        public ActionResult LoadDanhSachCongNhatPhanCa(string maPhanCa, string qSearch, int? page, int? pageSize)
        {
            try
            {
                //Xử lý các tham số
                TempData["Params"] = qSearch + "," + maPhanCa;
                int currentPageIndex = page.HasValue ? page.Value : 1;
                defaultPageSize = pageSize ?? 10;
                int? tongSoDong = 0;
                var listNhanViens = linqDM.sp_NS_DanhSachCongNhan_PhanCa(maPhanCa, qSearch, currentPageIndex, defaultPageSize, GetUser().manv).ToList();
                try
                {
                    ViewBag.Count = listNhanViens[0].tongSoDong;
                    tongSoDong = listNhanViens[0].tongSoDong;
                }
                catch
                {
                    ViewBag.Count = 0;
                }

                return PartialView("Partial_LoadCongNhat_PhanCa", listNhanViens.ToPagedList(currentPageIndex, defaultPageSize, true, tongSoDong));
            }
            catch (Exception ex)
            {
                return PartialView("error");
            }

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

        #region Thông tin quy định giờ trong ca
        public void ThongTinGioTrongCa(string id, string weekdayId, string shiftDetailId)
        {
            var phanCa = linqDM.tbl_NS_PhanCa_CongNhats.Where(d => d.maPhanCa == id).FirstOrDefault();
            var ChiTietPhanCa = (from p in linqDM.tbl_NS_PhanCa_CongNhat_ChiTiets.Where(d => d.maPhanCa == id)
                                 select new DMPhanCaChiTiet
                                 {
                                     soGio = p.soGio,
                                     veSomChoPhep = p.veSomChoPhep ?? 0,
                                     diTreChoPhep = p.diTreChoPhep ?? 0,
                                     nghiGiuaCa = p.nghiGiuaCa ?? false,
                                     ghiChu = p.ghiChu,
                                     gioKetThuc = p.gioKetThuc,
                                     heSo = p.heSo,
                                     gioBatDau = p.gioBatDau,
                                     thoiGianNghiGiuaCa = p.thoiGianNghiGiuaCa ?? 0,
                                     ketThucNghiGiuaCa = p.ketThucNghiGiuaCa,
                                     batDauNghiGiuaCa = p.batDauNghiGiuaCa,
                                 }).FirstOrDefault();
            ViewBag.ChiTietPhanCa = ChiTietPhanCa;
            ViewData["weekdayId"] = String.IsNullOrEmpty(weekdayId) ? String.Empty : weekdayId;
            ViewData["shiftDetailId"] = String.IsNullOrEmpty(shiftDetailId) ? String.Empty : shiftDetailId;
            ViewBag.PhanCaTheoGio = phanCa;
        }

        public void ThongTinGioLamViec(string maPhanCa)
        {
            var listPhanCa = linqDM.tbl_NS_PhanCa_CongNhat_GioLamViecs.Where(d => d.maPhanCa == maPhanCa).ToList();
            if (listPhanCa != null && listPhanCa.Count > 0)
            {
                var listCT = (from p in linqDM.tbl_NS_PhanCa_CongNhat_GioLamViecs
                              join ct in linqDM.tbl_DM_CaLamViecs on p.maCaLamViec equals ct.maCaLamViec into dtDong
                              from ct2 in dtDong.DefaultIfEmpty()
                              where p.maPhanCa == maPhanCa
                              select new DMCaLamViec
                              {
                                  MaPhanCa = maPhanCa,
                                  MaCaLamViec = p.maCaLamViec,
                                  TenCaLamViec = ct2.tenCaLamViec,
                                  GioBD = p.gioBatDau,
                                  GioKT = p.gioKetThuc,
                                  HeSoThu2 = p.heSoT2 ?? 1,
                                  HeSoThu3 = p.heSoT3 ?? 1,
                                  HeSoThu4 = p.heSoT4 ?? 1,
                                  HeSoThu5 = p.heSoT5 ?? 1,
                                  HeSoThu6 = p.heSoT6 ?? 1,
                                  HeSoThu7 = p.heSoT7 ?? 1,
                                  HeSoCN = p.heSoCN ?? 1
                              }).ToList();
                ViewBag.ListQDGLV = listCT;
            }
            else
            {
                var listCT = linqDM.tbl_DM_CaLamViecs.OrderBy(d => d.thuTu).Select(d => new DMCaLamViec
                {
                    MaPhanCa = maPhanCa,
                    MaCaLamViec = d.maCaLamViec,
                    TenCaLamViec = d.tenCaLamViec,
                    HeSoThu2 = 1,
                    HeSoThu3 = 1,
                    HeSoThu4 = 1,
                    HeSoThu5 = 1,
                    HeSoThu6 = 1,
                    HeSoThu7 = 1,
                    HeSoCN = 1
                }).ToList();
                ViewBag.ListQDGLV = listCT;
            }
        }
        #endregion
    }
}
