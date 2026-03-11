using BatDongSan.Helper.Common;
using BatDongSan.Models.DanhMuc;
using BatDongSan.Models.NhanSu;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using BatDongSan.Utils.Paging;
using BatDongSan.Helper.Utils;
using System.Globalization;

namespace BatDongSan.Controllers.DanhMuc
{
    public class PhongBanCongNhatController : ApplicationController
    {
        private LinqDanhMucDataContext linqDM = new LinqDanhMucDataContext();
        private PhongBanCongNhatModel pbModel;
        private readonly string MCV = "BoPhanCongNhat";
        private tbl_DM_PhongBanCongNhat _recordPB;
        private bool? permission;
        //
        // GET: /PhongBanCongNhat/
        #region Danh sách phòng ban công nhật
        public ActionResult Index()
        {
            #region Role user
            permission = GetPermission(MCV, BangPhanQuyen.QuyenXem);
            if (!permission.HasValue)
                return View("LogIn");
            if (!permission.Value)
                return View("AccessDenied");
            #endregion
            return View();
        }

        public ActionResult ViewIndex(int? pageSize, string searchString, int? loai, bool? isSuDung, int _page = 0)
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
                ViewBag.isGet = "True";
                string maNhanVien = GetUser().manv;
                int page = _page == 0 ? 1 : _page;
                int pIndex = page;
                var datas = linqDM.sp_NS_DanhSachPhongBanCongNhat_Index(searchString, GetUser().manv, isSuDung).ToList();
                int total = datas.Count();
                PagingLoaderController("/PhongBanCongNhat/Index/", total, page, "?searchString=" + searchString + "&loai=" + loai);
                ViewData["lsDanhSach"] = datas.Skip(start).Take(offset).ToList();

                return PartialView("ViewIndex");
            }
            catch (Exception ex)
            {
                return View("error");
            }
        }
        #endregion

        #region Thêm, xóa, sửa phòng ban công nhật

        public ActionResult Create()
        {
            try
            {
                #region Role user
                permission = GetPermission(MCV, BangPhanQuyen.QuyenThem);
                if (!permission.HasValue)
                    return View("LogIn");
                if (!permission.Value)
                    return View("AccessDenied");
                #endregion
                ThongTinCongNhat(string.Empty);
                return View(pbModel);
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
                permission = GetPermission(MCV, BangPhanQuyen.QuyenThem);
                if (!permission.HasValue)
                    return View("LogIn");
                if (!permission.Value)
                    return View("AccessDenied");
                #endregion
                BindDataToSave(coll, string.Empty);
                linqDM.tbl_DM_PhongBanCongNhats.InsertOnSubmit(_recordPB);
                linqDM.SubmitChanges();
                return RedirectToAction("Edit", new { id = _recordPB.maPhongBan });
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
                permission = GetPermission(MCV, BangPhanQuyen.QuyenSua);
                if (!permission.HasValue)
                    return View("LogIn");
                if (!permission.Value)
                    return View("AccessDenied");
                #endregion
                ThongTinCongNhat(id);
                return View(pbModel);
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
                permission = GetPermission(MCV, BangPhanQuyen.QuyenSua);
                if (!permission.HasValue)
                    return View("LogIn");
                if (!permission.Value)
                    return View("AccessDenied");
                #endregion
                BindDataToSave(coll, coll.Get("MaPhongBan"));
                linqDM.SubmitChanges();
                return RedirectToAction("Edit", new { id = _recordPB.maPhongBan });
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
                permission = GetPermission(MCV, BangPhanQuyen.QuyenXoa);
                if (!permission.HasValue)
                    return View("LogIn");
                if (!permission.Value)
                    return View("AccessDenied");
                #endregion

                var delPB = linqDM.tbl_DM_PhongBanCongNhats.Where(d => d.maPhongBan == id).FirstOrDefault();
                delPB.isDell = true;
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

        public void BindDataToSave(FormCollection col, string maPhongBan)
        {
            if (string.IsNullOrEmpty(maPhongBan))
            {
                _recordPB = new tbl_DM_PhongBanCongNhat();
                _recordPB.maPhongBan = col.Get("MaPhongBan");
                _recordPB.maNhanVien = GetUser().manv;
                _recordPB.ngayLap = DateTime.Now;
                _recordPB.isSuDung = true;
            }
            else
            {
                _recordPB = linqDM.tbl_DM_PhongBanCongNhats.Where(d => d.maPhongBan == maPhongBan).FirstOrDefault();
            }
            _recordPB.tenPhongBan = col.Get("TenPhongBan");
            ////Insert danh sách công nhật theo phòng ban
            //var delCN = linqDM.tbl_DM_PhongBanCongNhat_NhanViens.Where(d => d.maPhongBan == _recordPB.maPhongBan);
            //linqDM.tbl_DM_PhongBanCongNhat_NhanViens.DeleteAllOnSubmit(delCN);
            //string[] maCongNhat = col.GetValues("MaCongNhat");
            //if (maCongNhat != null && maCongNhat.Count() > 0)
            //{
            //    List<tbl_DM_PhongBanCongNhat_NhanVien> listCN = new List<tbl_DM_PhongBanCongNhat_NhanVien>();
            //    tbl_DM_PhongBanCongNhat_NhanVien cn;
            //    for (int i = 0; i < maCongNhat.Count(); i++)
            //    {
            //        cn = new tbl_DM_PhongBanCongNhat_NhanVien();
            //        cn.maPhongBan = _recordPB.maPhongBan;
            //        cn.maCongNhat = maCongNhat[i];
            //        listCN.Add(cn);
            //    }
            //    linqDM.tbl_DM_PhongBanCongNhat_NhanViens.InsertAllOnSubmit(listCN);
            //}
            ////Inset danh sách nhân viên tính công và tính lương
            //var delNV = linqDM.tbl_DM_PhongBanCongNhat_TinhCongs.Where(d => d.maPhongBan == _recordPB.maPhongBan);
            //linqDM.tbl_DM_PhongBanCongNhat_TinhCongs.DeleteAllOnSubmit(delNV);
            //string[] maNhanVien = col.GetValues("MaNhanVien");
            //if (maNhanVien != null && maNhanVien.Count() > 0)
            //{
            //    List<tbl_DM_PhongBanCongNhat_TinhCong> listNV = new List<tbl_DM_PhongBanCongNhat_TinhCong>();
            //    tbl_DM_PhongBanCongNhat_TinhCong nv;
            //    for (int i = 0; i < maNhanVien.Count(); i++)
            //    {
            //        nv = new tbl_DM_PhongBanCongNhat_TinhCong();
            //        nv.maPhongBan = _recordPB.maPhongBan;
            //        nv.maNhanVien = maNhanVien[i];
            //        nv.isTinhCong = col.GetValues("flagIsTinhCong")[i] == "1" ? true : false;
            //        nv.isTinhLuong = col.GetValues("flagIsTinhLuong")[i] == "1" ? true : false;
            //        listNV.Add(nv);
            //    }
            //    linqDM.tbl_DM_PhongBanCongNhat_TinhCongs.InsertAllOnSubmit(listNV);
            //}
            //Insert máy chấm công phòng ban
            var delMCC = linqDM.tbl_DM_PhongBanCongNhat_MayChamCongs.Where(d => d.maPhongBan == _recordPB.maPhongBan);
            linqDM.tbl_DM_PhongBanCongNhat_MayChamCongs.DeleteAllOnSubmit(delMCC);
            string[] maMayCC = col.GetValues("MaMayChamCong");
            if (maMayCC != null && maMayCC.Count() > 0)
            {
                List<tbl_DM_PhongBanCongNhat_MayChamCong> listMCC = new List<tbl_DM_PhongBanCongNhat_MayChamCong>();
                tbl_DM_PhongBanCongNhat_MayChamCong mcc;
                for (int i = 0; i < maMayCC.Count(); i++)
                {
                    mcc = new tbl_DM_PhongBanCongNhat_MayChamCong();
                    mcc.maPhongBan = _recordPB.maPhongBan;
                    mcc.maMayChamCong = maMayCC[i];
                    mcc.loaiVaoRa = char.Parse(col.GetValues("loaiMayChamCong")[i]);
                    listMCC.Add(mcc);
                }
                linqDM.tbl_DM_PhongBanCongNhat_MayChamCongs.InsertAllOnSubmit(listMCC);
            }
            //Insert phân ca phòng ban
            var delC = linqDM.tbl_DM_PhongBanCongNhat_PhanCas.Where(d => d.maPhongBan == _recordPB.maPhongBan);
            linqDM.tbl_DM_PhongBanCongNhat_PhanCas.DeleteAllOnSubmit(delC);
            string[] maCa = col.GetValues("MaPhanCaLV");
            if (maCa != null && maCa.Count() > 0)
            {
                List<tbl_DM_PhongBanCongNhat_PhanCa> listPC = new List<tbl_DM_PhongBanCongNhat_PhanCa>();
                tbl_DM_PhongBanCongNhat_PhanCa ct;
                for (int i = 0; i < maCa.Count(); i++)
                {
                    ct = new tbl_DM_PhongBanCongNhat_PhanCa();
                    ct.maPhongBan = _recordPB.maPhongBan;
                    ct.maPhanCa = maCa[i];
                    ct.ngayApDung = String.IsNullOrEmpty(col.GetValues("NgayApDung")[i]) ? (DateTime?)null : DateTime.ParseExact(col.GetValues("NgayApDung")[i], "dd/MM/yyyy", CultureInfo.InvariantCulture);
                    ct.isApDung = col.GetValues("IsActive")[i] == "1" ? true : false;
                    //   string abc = col.GetValues("isApDung")[i];
                    listPC.Add(ct);
                }
                linqDM.tbl_DM_PhongBanCongNhat_PhanCas.InsertAllOnSubmit(listPC);
            }
        }
        #endregion

        #region Thông tin phòng ban công nhật
        public void ThongTinCongNhat(string maPhongBan)
        {
            if (string.IsNullOrEmpty(maPhongBan))
            {
                pbModel = new PhongBanCongNhatModel();
                pbModel.MaNhanVien = GetUser().manv;
                pbModel.TenNhanVien = HoVaTen(pbModel.MaNhanVien);
                pbModel.NgayLap = DateTime.Now;
            }
            else
            {
                pbModel = (from pb in linqDM.tbl_DM_PhongBanCongNhats
                           join nv in linqDM.GetTable<tbl_NS_NhanVien>() on pb.maNhanVien equals nv.maNhanVien into dtDong
                           from nv2 in dtDong.DefaultIfEmpty()
                           where pb.maPhongBan == maPhongBan
                           select new PhongBanCongNhatModel
                           {
                               MaPhongBan = pb.maPhongBan,
                               TenPhongBan = pb.tenPhongBan,
                               MaNhanVien = pb.maNhanVien,
                               TenNhanVien = nv2.ho + " " + nv2.ten,
                               IsDell = pb.isDell ?? false,
                               IsSuDung = pb.isSuDung ?? true
                           }).FirstOrDefault();
                //ViewBag.ListNV = (from pb in linqDM.tbl_DM_PhongBanCongNhat_NhanViens
                //                  join cn in linqDM.tbl_NS_DanhSachCongNhans on pb.maCongNhat equals cn.maCongNhan into dtDong
                //                  from cn2 in dtDong.DefaultIfEmpty()
                //                  where pb.maPhongBan == maPhongBan
                //                  select new ListPhongBanCongNhat
                //                  {
                //                      MaPhongBan = pb.maPhongBan,
                //                      MaCongNhat = cn2.maCongNhan,
                //                      TenCongNhat = cn2.ho + " " + cn2.ten,
                //                      MaChamCong = cn2.maChamCong,
                //                      CMND = cn2.CMNDSo
                //                  }).ToList();

                //ViewBag.ListNVTC = (from pb in linqDM.tbl_DM_PhongBanCongNhat_TinhCongs
                //                    join cn in linqDM.tbl_DM_PhongBanCongNhats on pb.maPhongBan equals cn.maPhongBan into dtDong
                //                    from cn2 in dtDong.DefaultIfEmpty()
                //                    join nv in linqDM.GetTable<tbl_NS_NhanVien>() on pb.maNhanVien equals nv.maNhanVien into dtDong2
                //                    from nv2 in dtDong2.DefaultIfEmpty()
                //                    where pb.maPhongBan == maPhongBan
                //                    select new ListPhongBanCongNhatTinhCong
                //                    {
                //                        MaPhongBan = pb.maPhongBan,
                //                        TenPhongBan = cn2.tenPhongBan,
                //                        MaNhanVien = pb.maNhanVien,
                //                        TenNhanVien = nv2.ho + " " + nv2.ten,
                //                        IsTinhCong = pb.isTinhCong ?? true,
                //                        IsTinhLuong = pb.isTinhLuong ?? true
                //                    }).ToList();
                ViewBag.ListMCC = (from pb in linqDM.tbl_DM_PhongBanCongNhat_MayChamCongs
                                   join mcc in linqDM.HT_MayChamCongs on pb.maMayChamCong equals mcc.maMay into dtDong
                                   from mcc2 in dtDong.DefaultIfEmpty()
                                   where (pb.maPhongBan == maPhongBan) && ((mcc2.trangThai ?? true) == true)
                                   select new ListPhongBanMayChamCong
                                   {
                                       MaMayChamCong = pb.maMayChamCong,
                                       TenMayChamCong = mcc2.tenMay,
                                       GhiChu = mcc2.ghiChu,
                                       MaLoaiMay = pb.loaiVaoRa.ToString()
                                   }).ToList();
                ViewBag.ListPhanCaPB = (from pb in linqDM.tbl_DM_PhongBanCongNhat_PhanCas
                                        join mcc in linqDM.tbl_NS_PhanCa_CongNhats on pb.maPhanCa equals mcc.maPhanCa into dtDong
                                        from mcc2 in dtDong.DefaultIfEmpty()
                                        where (pb.maPhongBan == maPhongBan) //&& ((mcc2.loaiPhanCa ?? 1) == 1)
                                        select new ListPhongBanPhanCa
                                        {
                                            MaPhongBan = pb.maPhongBan,
                                            MaPhanCa = pb.maPhanCa,
                                            TenPhanCa = mcc2.tenPhanCa,
                                            NgayApDung = pb.ngayApDung,
                                            IsActive = pb.isApDung
                                        }).ToList();
                //ViewBag.ListPC = linqDM.tbl_NS_PhanCa_CongNhats.OrderByDescending(d => d.maPhanCa).Where(d => (d.loaiPhanCa ?? 1) == 1 && (d.isDell ?? false) == false).ToList();
                ViewBag.ListPC = linqDM.tbl_NS_PhanCa_CongNhats.OrderByDescending(d => d.maPhanCa).Where(d => (d.isDell ?? false) == false).ToList();
            }
            ViewBag.PhongBan = pbModel;
        }
        #endregion

        #region Load danh sách nhân viên
        private int defaultPageSize = 10;
        public ActionResult LoadNhanVien(string qSearch, int? page, int? pageSize)
        {
            try
            {
                //Xử lý các tham số
                TempData["Params"] = qSearch + ",";
                int currentPageIndex = page.HasValue ? page.Value : 1;
                defaultPageSize = pageSize ?? 10;
                int? tongSoDong = 0;
                var listNhanViens = linqDM.sp_PB_DanhSachNhanVien_CongNhat(qSearch, currentPageIndex, defaultPageSize).ToList();
                try
                {
                    ViewBag.Count = listNhanViens[0].tongSoDong;
                    tongSoDong = listNhanViens[0].tongSoDong;
                }
                catch
                {
                    ViewBag.Count = 0;
                }

                return PartialView("Partial_LoadNhanVien", listNhanViens.ToPagedList(currentPageIndex, defaultPageSize, true, tongSoDong));
            }
            catch (Exception ex)
            {
                return PartialView("error");
            }

        }
        #endregion

        #region Load danh sách công nhật
        public ActionResult LoadDanhSachCongNhat(string maPhongBan, string qSearch, int? page, int? pageSize)
        {
            try
            {
                //Xử lý các tham số
                TempData["Params"] = qSearch + "," + maPhongBan;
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
            catch (Exception ex)
            {
                return PartialView("error");
            }

        }
        #endregion

        #region Load danh sách phân ca công nhân
        public ActionResult LoadDanhSachPhanCa()
        {
            try
            {
                //var listPC = linqDM.tbl_NS_PhanCa_CongNhats.OrderByDescending(d => d.maPhanCa).Where(d => (d.loaiPhanCa ?? 1) == 1 && (d.isDell ?? false) == false).ToList();
                var listPC = linqDM.tbl_NS_PhanCa_CongNhats.OrderByDescending(d => d.maPhanCa).Where(d => (d.isDell ?? false) == false).ToList();
                ViewBag.ListPC = listPC;
                return PartialView("Partial_LoadPhanCa");
            }
            catch (Exception ex)
            {
                return PartialView("error");
            }
        }
        #endregion

        #region Load danh sách máy chấm công
        public ActionResult LoadMayChamCong(string qSearch, int? page, int? pageSize)
        {
            try
            {
                //Xử lý các tham số
                TempData["Params"] = qSearch + ",";
                int currentPageIndex = page.HasValue ? page.Value : 1;
                defaultPageSize = pageSize ?? 20;
                int? tongSoDong = 0;
                var listNhanViens = linqDM.sp_DanhSachMayChamCong_PhongBan(qSearch, currentPageIndex, 20).ToList();
                try
                {
                    ViewBag.Count = listNhanViens[0].tongSoDong;
                    tongSoDong = listNhanViens[0].tongSoDong;
                }
                catch
                {
                    ViewBag.Count = 0;
                }

                return PartialView("Partial_LoadMayChamCong", listNhanViens.ToPagedList(currentPageIndex, 20, true, tongSoDong));
            }
            catch (Exception ex)
            {
                return PartialView("error");
            }

        }
        #endregion

        #region Remove Unicode
        public JsonResult RemoveUnicodeMaBoPhan(string maPhongBan)
        {
            string chuoiKQ = maPhongBan.ToUpper();
            try
            {
                chuoiKQ = CharacterHelper.RemoveUnicode(maPhongBan).ToUpper();
                chuoiKQ = chuoiKQ.Replace(" ", string.Empty);
                var flagMBP = linqDM.tbl_DM_PhongBanCongNhats.Where(d => d.maPhongBan.ToUpper() == chuoiKQ).FirstOrDefault();
                if (flagMBP != null)
                {
                    chuoiKQ = "Error";
                }
            }
            catch
            {
            }
            return Json(chuoiKQ);
        }

        public JsonResult RemoveUnicodeTenBoPhan(string tenPhongBan, string maPhongBan)
        {
            try
            {
                var flagMBP = linqDM.tbl_DM_PhongBanCongNhats.Where(d => d.tenPhongBan.ToUpper() == tenPhongBan.ToUpper() && d.maPhongBan != maPhongBan).FirstOrDefault();
                if (flagMBP != null)
                {
                    return Json("Error");
                }
            }
            catch
            {
            }
            return Json(string.Empty);
        }
        #endregion

        #region Cập nhật trạng thái sử dụng
        public JsonResult CapNhatTrangThaiSuDng(string maPhongBan, string isPublic)
        {
            try
            {
                var updateTTSD = linqDM.tbl_DM_PhongBanCongNhats.Where(d => d.maPhongBan == maPhongBan).FirstOrDefault();
                updateTTSD.isSuDung = isPublic == "1" ? true : false;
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
