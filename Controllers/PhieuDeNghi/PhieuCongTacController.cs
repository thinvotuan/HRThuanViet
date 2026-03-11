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

namespace BatDongSan.Controllers.PhieuDeNghi
{
    public class PhieuCongTacController : ApplicationController
    {
        LinqPhieuDeNghiDataContext lqPhieuDN = new LinqPhieuDeNghiDataContext();
        LinqNhanSuDataContext linqNS = new LinqNhanSuDataContext();
        LinqDanhMucDataContext linqDM = new LinqDanhMucDataContext();
        tbl_NS_PhieuCongTac tblPhieuDeNghi;
        IList<tbl_NS_PhieuCongTac> tblPhieuDeNghis;
        PhieuDeNghiCongTac PhieuDeNghiModel;
        public const string taskIDSystem = "PhieuCongTac";//REGWORKVOTE
        public bool? permission;
        //
        // GET: /PhieuCongTac/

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

                Administrator(GetUser().manv);
                BindDataTrangThai(taskIDSystem);
                var userName = GetUser().manv;
                DateTime? fromDate = null;
                DateTime? toDate = null;
                if (!String.IsNullOrEmpty(tuNgay))
                    fromDate = DateTime.ParseExact(tuNgay, "dd/MM/yyyy", CultureInfo.InvariantCulture);
                if (!String.IsNullOrEmpty(denNgay))
                    toDate = DateTime.ParseExact(denNgay, "dd/MM/yyyy", CultureInfo.InvariantCulture);

                ViewBag.isGet = "True";
                //var tblPhieuDeNghis = lqPhieuDN.sp_NS_PhieuDangKyCongTac_Index(fromDate, toDate, userName, trangThai, searchString).ToList();
                //int currentPageIndex = page.HasValue ? page.Value : 1;
                //ViewBag.Count = tblPhieuDeNghis.Count();
                //ViewBag.Search = searchString;
                //ViewBag.tuNgay = tuNgay;
                //ViewBag.denNgay = tuNgay;
                //ViewBag.trangThai = trangThai;
                return View("Index");
            }
            catch (Exception ex)
            {
                //write log
                Log4Net.WriteLog(log4net.Core.Level.Error, ex.Message);

                return View("error");
            }


        }
        public ActionResult ViewIndex(string qSearch, string tuNgay, string denNgay, string trangThai, int? flagViPham, int _page = 0)
        {


            try
            {
                #region Role user
                permission = GetPermission(taskIDSystem, BangPhanQuyen.QuyenXem);
                if (!permission.HasValue)
                    return PartialView("LogIn");
                if (!permission.Value)
                    return PartialView("AccessDenied");
                #endregion

                if ((string)Session["congTy"] == "ThuanViet")
                {
                    flagViPham = 0;
                }

                Administrator(GetUser().manv);

                var userName = GetUser().manv;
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

                ViewBag.isGet = "True";


                string maNhanVien = GetUser().manv;
                int page = _page == 0 ? 1 : _page;
                int pIndex = page;

                int total;

                var datas = lqPhieuDN.sp_NS_PhieuDangKyCongTac_Index(fromDate, toDate, userName, trangThai, qSearch, page, ConstantVariable.PAGING_ROWNUMBER_50, flagViPham).ToList();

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
                //write log
                Log4Net.WriteLog(log4net.Core.Level.Error, ex.Message);

                return View("error");
            }


        }
        public ActionResult checkSoNgayLamPhieuPhaiNhoHonQD(string ngayBatDau, string maNhanVien)
        {
            return Json(ChecNgayLamPhieuTrongNgay(ngayBatDau));
        }

        public int ChecNgayLamPhieuTrongNgay(string ngayBatDau)
        {
            //Kiểm tra nhân viên đó có được quyền tạo phiếu trực tiếp hay không (Admin nhân sự mới được quyền tạo phiếu trực tiếp)
            string flag = AdminNhanSu(GetUser().manv);
            if (flag == "true")// Admin nhân sự thì không kiểm tra điều kiện số ngày quy định
            {
                return 0;
            }
            var getLoaiNghi = linqDM.tbl_DM_LoaiNghiPheps.Where(d => d.maLoaiNghiPhep == "PhieuCongTac").FirstOrDefault();
            if (getLoaiNghi == null) return 0;
            if ((string)Session["congTy"] == "ThuanViet")
            {
                return 0;
            }
            //ngày đi công tác
            DateTime fromDate = DateTime.ParseExact(ngayBatDau, "dd/MM/yyyy", null);
            //ngày hiện tại
            DateTime today = DateTime.Now;
            //ngày hiện tại cộng cho số ngày không được vượt quá ngày đi công tác
            //DateTime answer = fromDate.AddDays(getLoaiNghi.soNgayRangBuoc ?? 0);
            DateTime answer = fromDate.AddDays(getLoaiNghi.soNgayRangBuoc ?? 0);
            // ngay answer phai lon hon hoac bang ngay bat dau

            int result = DateTime.Compare(answer.Date, today.Date);

            if (result == -1)
            {
                return 1;//lỗi
            }
            return 0;
        }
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
                var tblLoaiNghiPhep = linqDM.tbl_DM_LoaiNghiPheps.Where(d => d.maLoaiNghiPhep == "PhieuCongTac").FirstOrDefault();
                if (tblLoaiNghiPhep == null) tblLoaiNghiPhep = new tbl_DM_LoaiNghiPhep();
                PhieuDeNghiModel = new PhieuDeNghiCongTac();
                PhieuDeNghiModel.maPhieu = GenerateUtil.CheckLetter("DKCT", GetMax());
                PhieuDeNghiModel.ngayLap = DateTime.Now;
                PhieuDeNghiModel.NhanVien = new BatDongSan.Models.NhanSu.NhanVienModel
                {
                    maNhanVien = GetUser().manv,
                    hoVaTen = HoVaTen(GetUser().manv)
                };
                PhieuDeNghiModel.ngayBatDau = DateTime.Now;
                PhieuDeNghiModel.ngayKetThuc = DateTime.Now;
                PhieuDeNghiModel.soNgayCongTac = 1;
                PhieuDeNghiModel.phuCap = 0;
                PhieuDeNghiModel.congTacNgoai = false;
                buitlTinhThanh(string.Empty);
                buitlQuocGia(string.Empty);
                PhieuDeNghiModel.soNgayRangBuoc = tblLoaiNghiPhep.soNgayRangBuoc ?? 0;
                //Kiểm tra nhân viên đó có được quyền tạo phiếu trực tiếp hay không (Admin nhân sự mới được quyền tạo phiếu trực tiếp)
                string flag = AdminNhanSu(GetUser().manv);
                if (flag == "true")
                {
                    PhieuDeNghiModel.NhanVienLapPhieuTT = new NhanVienModel
                    {
                        maNhanVien = GetUser().manv,
                        hoVaTen = HoVaTen(GetUser().manv)
                    };

                    PhieuDeNghiModel.NhanVien = new BatDongSan.Models.NhanSu.NhanVienModel
                    {
                        maNhanVien = GetUser().manv,
                        hoVaTen = HoVaTen(GetUser().manv),
                    };
                }
                return View(PhieuDeNghiModel);
            }
            catch (Exception ex)
            {
                //write log
                Log4Net.WriteLog(log4net.Core.Level.Error, ex.Message);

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

                tblPhieuDeNghi = new tbl_NS_PhieuCongTac();
                tblPhieuDeNghi.ngayLap = DateTime.Now;
                tblPhieuDeNghi.maNhanVien = coll.Get("NhanVien.maNhanVien");
                tblPhieuDeNghi.nguoiLap = GetUser().manv;
                tblPhieuDeNghi.ngayBatDau = String.IsNullOrEmpty(coll.Get("ngayBatDau")) ? (DateTime?)null : DateTime.ParseExact(coll.Get("ngayBatDau"), "dd/MM/yyyy", CultureInfo.InvariantCulture);

                tblPhieuDeNghi.ngayKetThuc = String.IsNullOrEmpty(coll.Get("ngayKetThuc")) ? (DateTime?)null : DateTime.ParseExact(coll.Get("ngayKetThuc"), "dd/MM/yyyy", CultureInfo.InvariantCulture);

                tblPhieuDeNghi.soNgayCongTac = Convert.ToInt32(coll.Get("soNgayCongTac"));
                tblPhieuDeNghi.phuCap = Convert.ToDecimal(coll.Get("phuCap"));
                try
                {
                    string date = String.Format("{0:dd/MM/yyyy}", DateTime.Now);
                    tblPhieuDeNghi.gioBatDau = Convert.ToDateTime(date + " " + coll.Get("gioBatDau"));
                    tblPhieuDeNghi.gioKetThuc = Convert.ToDateTime(date + " " + coll.Get("gioKetThuc"));
                }
                catch
                {
                    string date = String.Format("{0:MM/dd/yyyy}", DateTime.Now);
                    tblPhieuDeNghi.gioBatDau = Convert.ToDateTime(date + " " + coll.Get("gioBatDau"));
                    tblPhieuDeNghi.gioKetThuc = Convert.ToDateTime(date + " " + coll.Get("gioKetThuc"));
                }

                tblPhieuDeNghi.lyDo = coll.Get("lyDo");
                tblPhieuDeNghi.phuongTien = coll.Get("phuongTien");
                tblPhieuDeNghi.trangThai = 0;
                tblPhieuDeNghi.ghiChu = coll.Get("ghiChu");
                tblPhieuDeNghi.congTacNgoai = coll.Get("congTacNgoai").Contains("true") ? true : false;
                tblPhieuDeNghi.noiDenCongTacNgoai = coll.Get("noiDenCongTacNgoai");
                tblPhieuDeNghi.phongBanCongTac = coll.Get("phongBanCongTac");

                tblPhieuDeNghi.maPhieu = GenerateUtil.CheckLetter("DKCT", GetMax());
                lqPhieuDN.tbl_NS_PhieuCongTacs.InsertOnSubmit(tblPhieuDeNghi);

                int checkSoNgayRangBuoc = ChecNgayLamPhieuTrongNgay(coll.Get("ngayKetThuc"));
                if (checkSoNgayRangBuoc == 1)// Vi phạm số ngày làm phiếu vượt quá số ngày quy định
                {
                    LuuLaiSoNgayVuotQuaQuiDinh(tblPhieuDeNghi);
                }
                lqPhieuDN.SubmitChanges();

                return RedirectToAction("Edit", new { id = tblPhieuDeNghi.maPhieu });
            }
            catch (Exception ex)
            {
                //write log
                Log4Net.WriteLog(log4net.Core.Level.Error, ex.Message);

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

                var phieu = lqPhieuDN.tbl_NS_PhieuCongTacs.Where(d => d.maPhieu == id).FirstOrDefault();
                lqPhieuDN.tbl_NS_PhieuCongTacs.DeleteOnSubmit(phieu);

                LinqHeThongDataContext lqHT = new LinqHeThongDataContext();
                var nguoiDuyet = lqHT.tbl_HT_DMNguoiDuyets.Where(d => d.maPhieu == id).ToList();
                if (nguoiDuyet != null && nguoiDuyet.Count > 0)
                {
                    lqHT.tbl_HT_DMNguoiDuyets.DeleteAllOnSubmit(nguoiDuyet);
                }
                LuuLichSuCapNhatPhieu(id, taskIDSystem, 1);
                if ((string)Session["congTy"] == "TVConstruction")
                {
                    var delPhieuViPham = lqPhieuDN.tbl_NS_PhieuDeNghi_ViPhams.Where(d => d.maPhieu == id);
                    lqPhieuDN.tbl_NS_PhieuDeNghi_ViPhams.DeleteAllOnSubmit(delPhieuViPham);
                }

                lqPhieuDN.SubmitChanges();
                lqHT.SubmitChanges();
                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                //write log
                Log4Net.WriteLog(log4net.Core.Level.Error, ex.Message);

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
                ViewBag.ViPham = "0";
                ViewBag.SoLanViPham = "0";
                var tblLoaiNghiPhep = linqDM.tbl_DM_LoaiNghiPheps.Where(d => d.maLoaiNghiPhep == "PhieuCongTac").FirstOrDefault();
                if (tblLoaiNghiPhep == null) tblLoaiNghiPhep = new tbl_DM_LoaiNghiPhep();
                var dataPhieuCongTac = lqPhieuDN.tbl_NS_PhieuCongTacs.Where(d => d.maPhieu == id).FirstOrDefault();
                PhieuDeNghiModel = new PhieuDeNghiCongTac();
                PhieuDeNghiModel.maPhieu = dataPhieuCongTac.maPhieu;
                PhieuDeNghiModel.ngayLap = dataPhieuCongTac.ngayLap;
                PhieuDeNghiModel.nguoiLap = dataPhieuCongTac.nguoiLap;
                PhieuDeNghiModel.NhanVien = new BatDongSan.Models.NhanSu.NhanVienModel
                {
                    maNhanVien = dataPhieuCongTac.maNhanVien,
                    hoVaTen = HoVaTen(dataPhieuCongTac.maNhanVien)
                };

                PhieuDeNghiModel.NhanVienLapPhieuTT = new NhanVienModel
                {
                    maNhanVien = dataPhieuCongTac.nguoiLap,
                    hoVaTen = HoVaTen(dataPhieuCongTac.nguoiLap),
                };
                PhieuDeNghiModel.ngayBatDau = dataPhieuCongTac.ngayBatDau;
                PhieuDeNghiModel.ngayKetThuc = dataPhieuCongTac.ngayKetThuc;
                PhieuDeNghiModel.soNgayCongTac = dataPhieuCongTac.soNgayCongTac;
                PhieuDeNghiModel.phuCap = dataPhieuCongTac.phuCap;
                PhieuDeNghiModel.loaiCongTac = dataPhieuCongTac.loaiCongTac;
                PhieuDeNghiModel.gioBatDau = dataPhieuCongTac.gioBatDau;
                PhieuDeNghiModel.gioKetThuc = dataPhieuCongTac.gioKetThuc;
                PhieuDeNghiModel.congTacNgoai = dataPhieuCongTac.congTacNgoai ?? false;
                PhieuDeNghiModel.noiDenCongTacNgoai = dataPhieuCongTac.noiDenCongTacNgoai;
                PhieuDeNghiModel.maTinh = dataPhieuCongTac.noiCongTac;
                PhieuDeNghiModel.maQuocGia = dataPhieuCongTac.quocGiaCongTac;
                PhieuDeNghiModel.soNgayRangBuoc = tblLoaiNghiPhep.soNgayRangBuoc ?? 0;
                PhieuDeNghiModel.phongBanCongTac = dataPhieuCongTac.phongBanCongTac;
                PhieuDeNghiModel.tenPhongBan = linqDM.tbl_DM_PhongBans.Where(d => d.maPhongBan == dataPhieuCongTac.phongBanCongTac).Select(d => d.tenPhongBan).FirstOrDefault();
                PhieuDeNghiModel.phuongTien = dataPhieuCongTac.phuongTien;
                PhieuDeNghiModel.lyDo = dataPhieuCongTac.lyDo;
                PhieuDeNghiModel.ghiChu = dataPhieuCongTac.ghiChu;
                PhieuDeNghiModel.maQuiTrinhDuyet = dataPhieuCongTac.maQuiTrinhDuyet ?? 0;
                buitlTinhThanh(dataPhieuCongTac.noiCongTac);
                buitlQuocGia(dataPhieuCongTac.quocGiaCongTac);

                DMNguoiDuyetController nd = new DMNguoiDuyetController();
                PhieuDeNghiModel.Duyet = nd.GetDetailByMaPhieuTheoQuiTrinhDong(PhieuDeNghiModel.maPhieu, PhieuDeNghiModel.maQuiTrinhDuyet);
                LinqHeThongDataContext ht = new LinqHeThongDataContext();
                string hoTen = (ht.GetTable<tbl_NS_NhanVien>().Where(d => d.maNhanVien == GetUser().manv).Select(d => d.ho).FirstOrDefault() ?? string.Empty) + " " + (ht.GetTable<tbl_NS_NhanVien>().Where(d => d.maNhanVien == GetUser().manv).Select(d => d.ten).FirstOrDefault() ?? string.Empty);
                ViewBag.HoTen = hoTen;
                int trangThaiHT = (int?)ht.tbl_HT_DMNguoiDuyets.OrderByDescending(d => d.ID).Where(d => d.maPhieu == id).Select(d => d.trangThai).FirstOrDefault() ?? 0;
                ViewBag.TenTrangThaiDuyet = ht.tbl_HT_QuiTrinhDuyet_BuocDuyets.Where(d => d.id == trangThaiHT).Select(d => d.maBuocDuyet).FirstOrDefault() ?? string.Empty;
                string appPath = string.Format("{0}://{1}{2}{3}",
                 Request.Url.Scheme,
                 Request.Url.Host,
                  (Request.Url.Port == 80) ? string.Empty : ":" + Request.Url.Port, "");
                ViewBag.URL = appPath + "/PhieuCongTac/Details/" + id + "";
                Administrator(GetUser().manv);

                if ((string)Session["congTy"] == "TVConstruction")
                {
                    var phieuViPham = lqPhieuDN.tbl_NS_PhieuDeNghi_ViPhams.Where(d => d.maPhieu == PhieuDeNghiModel.maPhieu).FirstOrDefault();
                    if (phieuViPham != null)
                    {
                        ViewBag.ViPham = "1";
                    }
                    ViewBag.SoLanViPham = (lqPhieuDN.tbl_NS_PhieuDeNghi_ViPhams.Where(d => d.maCongViec == "PhieuCongTac" && d.maNhanVien == dataPhieuCongTac.maNhanVien).Count()).ToString();
                }
                return View(PhieuDeNghiModel);
            }
            catch (Exception ex)
            {
                //write log
                Log4Net.WriteLog(log4net.Core.Level.Error, ex.Message);

                return View("error");
            }

        }

        [HttpPost]
        [ValidateInput(false)]
        public ActionResult Edit(string id, FormCollection coll)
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

                tblPhieuDeNghi = lqPhieuDN.tbl_NS_PhieuCongTacs.Where(d => d.maPhieu == id).FirstOrDefault();

                tblPhieuDeNghi.ngayBatDau = String.IsNullOrEmpty(coll.Get("ngayBatDau")) ? (DateTime?)null : DateTime.ParseExact(coll.Get("ngayBatDau"), "dd/MM/yyyy", CultureInfo.InvariantCulture);
                tblPhieuDeNghi.ngayKetThuc = String.IsNullOrEmpty(coll.Get("ngayKetThuc")) ? (DateTime?)null : DateTime.ParseExact(coll.Get("ngayKetThuc"), "dd/MM/yyyy", CultureInfo.InvariantCulture);

                tblPhieuDeNghi.soNgayCongTac = Convert.ToInt32(coll.Get("soNgayCongTac"));
                tblPhieuDeNghi.phuCap = Convert.ToDecimal(coll.Get("phuCap"));

                try
                {
                    string date = String.Format("{0:dd/MM/yyyy}", DateTime.Now);
                    tblPhieuDeNghi.gioBatDau = Convert.ToDateTime(date + " " + coll.Get("gioBatDau"));
                    tblPhieuDeNghi.gioKetThuc = Convert.ToDateTime(date + " " + coll.Get("gioKetThuc"));
                }
                catch
                {
                    string date = String.Format("{0:MM/dd/yyyy}", DateTime.Now);
                    tblPhieuDeNghi.gioBatDau = Convert.ToDateTime(date + " " + coll.Get("gioBatDau"));
                    tblPhieuDeNghi.gioKetThuc = Convert.ToDateTime(date + " " + coll.Get("gioKetThuc"));
                }

                tblPhieuDeNghi.lyDo = coll.Get("lyDo");
                tblPhieuDeNghi.phuongTien = coll.Get("phuongTien");
                tblPhieuDeNghi.trangThai = 0;
                tblPhieuDeNghi.ghiChu = coll.Get("ghiChu");
                tblPhieuDeNghi.congTacNgoai = coll.Get("congTacNgoai").Contains("true") ? true : false;
                tblPhieuDeNghi.noiDenCongTacNgoai = coll.Get("noiDenCongTacNgoai");
                tblPhieuDeNghi.phongBanCongTac = coll.Get("phongBanCongTac");
                LuuLichSuCapNhatPhieu(id, taskIDSystem, 0);

                int checkSoNgayRangBuoc = ChecNgayLamPhieuTrongNgay(coll.Get("ngayKetThuc"));
                if (checkSoNgayRangBuoc == 1)// Vi phạm số ngày làm phiếu vượt quá số ngày quy định
                {
                    LuuLaiSoNgayVuotQuaQuiDinh(tblPhieuDeNghi);
                }
                else
                {
                    if ((string)Session["congTy"] == "TVConstruction")
                    {
                        var phieuViPham = lqPhieuDN.tbl_NS_PhieuDeNghi_ViPhams.Where(d => d.maPhieu == tblPhieuDeNghi.maPhieu).ToList();
                        if (phieuViPham != null && phieuViPham.Count > 0)
                        {
                            lqPhieuDN.tbl_NS_PhieuDeNghi_ViPhams.DeleteAllOnSubmit(phieuViPham);
                        }
                    }
                }
                lqPhieuDN.SubmitChanges();

                return RedirectToAction("Edit", new { id = tblPhieuDeNghi.maPhieu });
            }
            catch (Exception ex)
            {
                //write log
                Log4Net.WriteLog(log4net.Core.Level.Error, ex.Message);

                return View("error");
            }

        }


        public ActionResult checkNgayBatDau(string ngayBatDau, string maNhanVien)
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

                DateTime fromDate = DateTime.ParseExact(ngayBatDau, "dd/MM/yyyy", null);
                DateTime ngayLap = DateTime.Now;
                var ls = lqPhieuDN.tbl_NS_PhieuCongTacs.Where(t => t.maNhanVien.Equals(maNhanVien) && (t.ngayBatDau == fromDate ||
                    (t.ngayBatDau < fromDate && t.ngayKetThuc != null && fromDate <= t.ngayKetThuc))).ToList();

                //Kiểm tra nhân viên đó có được quyền tạo phiếu trực tiếp hay không (Admin nhân sự mới được quyền tạo phiếu trực tiếp)
                string flag = AdminNhanSu(GetUser().manv);
                if (flag != "true")
                {
                    if ((ngayLap - fromDate).Days > 2)
                        return Json(1);
                }
                else if (ls.Count() > 0)
                    return Json(2);
                return Json(0);

            }
            catch (Exception ex)
            {
                //write log
                Log4Net.WriteLog(log4net.Core.Level.Error, ex.Message);

                return Json(null);
            }

        }

        public JsonResult Generate(string dateOne, string dateTwo)
        {
            try
            {
                #region Role user
                permission = GetPermission(taskIDSystem, BangPhanQuyen.QuyenSua);
                if (!permission.HasValue)
                    return Json("LogIn");
                if (!permission.Value)
                    return Json("AccessDenied");
                #endregion

                DateTime? startDate = DateTime.ParseExact(dateOne, "dd/MM/yyyy", null);
                DateTime? endDate = DateTime.ParseExact(dateTwo, "dd/MM/yyyy", null);

                TimeSpan timeSpan = endDate.Value.Date - startDate.Value.Date;

                return Json(new { soNgay = timeSpan.Days + 1 });
            }
            catch (Exception ex)
            {
                //write log
                Log4Net.WriteLog(log4net.Core.Level.Error, ex.Message);

                return Json(null);
            }

        }

        public ActionResult Details(string id)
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
                ViewBag.ViPham = "0";
                ViewBag.SoLanViPham = "0";
                var dataPhieuCongTac = lqPhieuDN.tbl_NS_PhieuCongTacs.Where(d => d.maPhieu == id).FirstOrDefault();
                PhieuDeNghiModel = new PhieuDeNghiCongTac();
                PhieuDeNghiModel.maPhieu = dataPhieuCongTac.maPhieu;
                PhieuDeNghiModel.ngayLap = dataPhieuCongTac.ngayLap;
                PhieuDeNghiModel.nguoiLap = dataPhieuCongTac.nguoiLap;
                PhieuDeNghiModel.NhanVien = new BatDongSan.Models.NhanSu.NhanVienModel
                {
                    maNhanVien = dataPhieuCongTac.maNhanVien,
                    hoVaTen = HoVaTen(dataPhieuCongTac.maNhanVien)
                };
                PhieuDeNghiModel.NhanVienLapPhieuTT = new NhanVienModel
                {
                    maNhanVien = dataPhieuCongTac.nguoiLap,
                    hoVaTen = HoVaTen(dataPhieuCongTac.nguoiLap),
                };
                PhieuDeNghiModel.ngayBatDau = dataPhieuCongTac.ngayBatDau;
                PhieuDeNghiModel.ngayKetThuc = dataPhieuCongTac.ngayKetThuc;
                PhieuDeNghiModel.soNgayCongTac = dataPhieuCongTac.soNgayCongTac;
                PhieuDeNghiModel.phuCap = dataPhieuCongTac.phuCap;
                PhieuDeNghiModel.loaiCongTac = dataPhieuCongTac.loaiCongTac;
                PhieuDeNghiModel.gioBatDau = dataPhieuCongTac.gioBatDau;
                PhieuDeNghiModel.gioKetThuc = dataPhieuCongTac.gioKetThuc;
                PhieuDeNghiModel.congTacNgoai = dataPhieuCongTac.congTacNgoai ?? false;
                PhieuDeNghiModel.noiDenCongTacNgoai = dataPhieuCongTac.noiDenCongTacNgoai;
                PhieuDeNghiModel.maTinh = dataPhieuCongTac.noiCongTac;
                PhieuDeNghiModel.tenTinh = linqNS.Sys_TinhThanhs.Where(d => d.maTinhThanh == dataPhieuCongTac.noiCongTac).Select(d => d.tenTinhThanh).FirstOrDefault();
                PhieuDeNghiModel.maQuocGia = dataPhieuCongTac.quocGiaCongTac;
                PhieuDeNghiModel.tenQuocGia = linqNS.Sys_QuocTiches.Where(d => d.maQuocTich == dataPhieuCongTac.quocGiaCongTac).Select(d => d.tenQuocTich).FirstOrDefault();

                PhieuDeNghiModel.phongBanCongTac = dataPhieuCongTac.phongBanCongTac;
                PhieuDeNghiModel.tenPhongBan = linqDM.tbl_DM_PhongBans.Where(d => d.maPhongBan == dataPhieuCongTac.phongBanCongTac).Select(d => d.tenPhongBan).FirstOrDefault();
                PhieuDeNghiModel.phuongTien = dataPhieuCongTac.phuongTien;
                PhieuDeNghiModel.lyDo = dataPhieuCongTac.lyDo;
                PhieuDeNghiModel.ghiChu = dataPhieuCongTac.ghiChu;
                PhieuDeNghiModel.maQuiTrinhDuyet = dataPhieuCongTac.maQuiTrinhDuyet ?? 0;
                buitlTinhThanh(dataPhieuCongTac.noiCongTac);
                buitlQuocGia(dataPhieuCongTac.quocGiaCongTac);

                DMNguoiDuyetController nd = new DMNguoiDuyetController();
                PhieuDeNghiModel.Duyet = nd.GetDetailByMaPhieuTheoQuiTrinhDong(PhieuDeNghiModel.maPhieu, PhieuDeNghiModel.maQuiTrinhDuyet);
                LinqHeThongDataContext ht = new LinqHeThongDataContext();
                string hoTen = (ht.GetTable<tbl_NS_NhanVien>().Where(d => d.maNhanVien == GetUser().manv).Select(d => d.ho).FirstOrDefault() ?? string.Empty) + " " + (ht.GetTable<tbl_NS_NhanVien>().Where(d => d.maNhanVien == GetUser().manv).Select(d => d.ten).FirstOrDefault() ?? string.Empty);
                ViewBag.HoTen = hoTen;
                int trangThaiHT = (int?)ht.tbl_HT_DMNguoiDuyets.OrderByDescending(d => d.ID).Where(d => d.maPhieu == id).Select(d => d.trangThai).FirstOrDefault() ?? 0;
                ViewBag.TenTrangThaiDuyet = ht.tbl_HT_QuiTrinhDuyet_BuocDuyets.Where(d => d.id == trangThaiHT).Select(d => d.maBuocDuyet).FirstOrDefault() ?? string.Empty;
                ViewBag.URL = Request.Url.AbsoluteUri.ToString();
                //Tất cả Nhân viên phòng nhân sự duyệt
                NhanVienQLNSDuyet();
                if ((string)Session["congTy"] == "TVConstruction")
                {
                    var phieuViPham = lqPhieuDN.tbl_NS_PhieuDeNghi_ViPhams.Where(d => d.maPhieu == PhieuDeNghiModel.maPhieu).FirstOrDefault();
                    if (phieuViPham != null)
                    {
                        ViewBag.ViPham = "1";
                    }
                    ViewBag.SoLanViPham = (lqPhieuDN.tbl_NS_PhieuDeNghi_ViPhams.Where(d => d.maCongViec == "PhieuCongTac" && d.maNhanVien == dataPhieuCongTac.maNhanVien).Count()).ToString();
                }
                return View(PhieuDeNghiModel);
            }
            catch (Exception ex)
            {
                //write log
                Log4Net.WriteLog(log4net.Core.Level.Error, ex.Message);

                return View("error");
            }

        }

        public ActionResult CreateTrucTiep()
        {

            try
            {
                #region Role user
                permission = GetPermission(taskIDSystem, BangPhanQuyen.QuyenThemTrucTiep);
                if (!permission.HasValue)
                    return View("LogIn");
                if (!permission.Value)
                    return View("AccessDenied");
                #endregion

                PhieuDeNghiModel = new PhieuDeNghiCongTac();
                PhieuDeNghiModel.maPhieu = GenerateUtil.CheckLetter("DKCT", GetMax());
                PhieuDeNghiModel.ngayLap = DateTime.Now;
                PhieuDeNghiModel.NhanVien = new BatDongSan.Models.NhanSu.NhanVienModel
                {
                    //maNhanVien = GetUser().manv,
                    //hoVaTen = HoVaTen(GetUser().manv)
                };
                PhieuDeNghiModel.ngayBatDau = DateTime.Now;
                PhieuDeNghiModel.ngayKetThuc = DateTime.Now;
                PhieuDeNghiModel.soNgayCongTac = 1;
                PhieuDeNghiModel.phuCap = 0;

                buitlTinhThanh(string.Empty);
                buitlQuocGia(string.Empty);

                return View(PhieuDeNghiModel);
            }
            catch (Exception ex)
            {
                //write log
                Log4Net.WriteLog(log4net.Core.Level.Error, ex.Message);

                return View("error");
            }

        }


        [HttpPost]
        [ValidateInput(false)]
        public ActionResult CreateTrucTiep(FormCollection coll)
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

                tblPhieuDeNghi = new tbl_NS_PhieuCongTac();
                tblPhieuDeNghi.maPhieu = GenerateUtil.CheckLetter("DKCT", GetMax());
                tblPhieuDeNghi.ngayLap = DateTime.Now;
                tblPhieuDeNghi.maNhanVien = coll.Get("NhanVien.maNhanVien");
                tblPhieuDeNghi.nguoiLap = GetUser().manv;
                tblPhieuDeNghi.ngayBatDau = String.IsNullOrEmpty(coll.Get("ngayBatDau")) ? (DateTime?)null : DateTime.ParseExact(coll.Get("ngayBatDau"), "dd/MM/yyyy", CultureInfo.InvariantCulture);

                tblPhieuDeNghi.ngayKetThuc = String.IsNullOrEmpty(coll.Get("ngayKetThuc")) ? (DateTime?)null : DateTime.ParseExact(coll.Get("ngayKetThuc"), "dd/MM/yyyy", CultureInfo.InvariantCulture);


                tblPhieuDeNghi.soNgayCongTac = Convert.ToInt32(coll.Get("soNgayCongTac"));
                tblPhieuDeNghi.phuCap = Convert.ToDecimal(coll.Get("phuCap"));
                try
                {
                    string date = String.Format("{0:dd/MM/yyyy}", DateTime.Now);
                    tblPhieuDeNghi.gioBatDau = Convert.ToDateTime(date + " " + coll.Get("gioBatDau"));
                    tblPhieuDeNghi.gioKetThuc = Convert.ToDateTime(date + " " + coll.Get("gioKetThuc"));
                }
                catch
                {
                    string date = String.Format("{0:MM/dd/yyyy}", DateTime.Now);
                    tblPhieuDeNghi.gioBatDau = Convert.ToDateTime(date + " " + coll.Get("gioBatDau"));
                    tblPhieuDeNghi.gioKetThuc = Convert.ToDateTime(date + " " + coll.Get("gioKetThuc"));
                }

                //tblPhieuDeNghi.loaiCongTac = Convert.ToBoolean(coll.Get("loaiCongTac"));

                //if (!string.IsNullOrEmpty(coll.Get("maTinh")))
                //{
                //    tblPhieuDeNghi.noiCongTac = coll.Get("maTinh");
                //}
                //if (!string.IsNullOrEmpty(coll.Get("maQuocGia")))
                //{
                //    tblPhieuDeNghi.quocGiaCongTac = coll.Get("maQuocGia");
                //}
                tblPhieuDeNghi.lyDo = coll.Get("lyDo");
                tblPhieuDeNghi.phuongTien = coll.Get("phuongTien");
                tblPhieuDeNghi.trangThai = 1;
                tblPhieuDeNghi.ghiChu = coll.Get("ghiChu");

                tblPhieuDeNghi.phongBanCongTac = coll.Get("phongBanCongTac");

                lqPhieuDN.tbl_NS_PhieuCongTacs.InsertOnSubmit(tblPhieuDeNghi);
                lqPhieuDN.SubmitChanges();



                //DMNguoiDuyet record = new DMNguoiDuyet();
                //record.maPhieu = tblPhieuDeNghi.maPhieu;
                //record.ngayDuyet = DateTime.Now.Date;
                //record.maCongViec = "RECEIVEREGWORK";
                //record.trangThai = 4;
                //record.nguoiDuyet = new Models.NhanSu.NhanVienModel{maNhanVien=GetUser().manv,hoVaTen = hovatn}
                //new SqlDMNguoiDuyetRepository().Save(record);

                return RedirectToAction("Edit", new { id = tblPhieuDeNghi.maPhieu });
            }
            catch (Exception ex)
            {
                //write log
                Log4Net.WriteLog(log4net.Core.Level.Error, ex.Message);

                return View("error");
            }

        }

        public ActionResult ChonNhanVien()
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

                StringBuilder buildTree = new StringBuilder();
                var phongBans = linqDM.tbl_DM_PhongBans.Where(d => d.soThuTu > 0).OrderBy(d => d.soThuTu).OrderBy(d => d.tenPhongBan).ToList();
                buildTree = TreePhongBans.BuildTreeDepartment(phongBans);
                ViewBag.NVPB = buildTree.ToString();
                return PartialView("_ChonNhanVien");
            }
            catch (Exception ex)
            {
                //write log
                Log4Net.WriteLog(log4net.Core.Level.Error, ex.Message);

                return PartialView("error");
            }

        }

        /// <summary>
        /// Danh sách nhân viên theo phòng ban
        /// </summary>
        /// <returns></returns>
        public ActionResult DanhSachNVPB()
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

                StringBuilder buildTree = new StringBuilder();
                var phongBans = linqDM.tbl_DM_PhongBans.Where(d => d.soThuTu > 0).OrderBy(d => d.soThuTu).OrderBy(d => d.tenPhongBan).ToList();
                buildTree = TreePhongBans.BuildTreeDepartment(phongBans);
                ViewBag.NVPB = buildTree.ToString();
                return View();
            }
            catch (Exception ex)
            {
                //write log
                Log4Net.WriteLog(log4net.Core.Level.Error, ex.Message);

                return View("error");
            }

        }

        public ActionResult LoadNhanVien(int? page, string searchString, string maPhongBan)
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

                IList<sp_PB_DanhSachNhanVienResult> phongBan1s;
                phongBan1s = linqDM.sp_PB_DanhSachNhanVien(searchString, maPhongBan).ToList();
                ViewBag.isGet = "True";
                int currentPageIndex = page.HasValue ? page.Value : 1;
                ViewBag.Count = phongBan1s.Count();
                ViewBag.Search = searchString;
                ViewBag.MaPhongBan = maPhongBan;
                return PartialView("_LoadNhanVien", phongBan1s.ToPagedList(currentPageIndex, 10));
            }
            catch (Exception ex)
            {
                //write log
                Log4Net.WriteLog(log4net.Core.Level.Error, ex.Message);

                return View("error");
            }

        }


        #region Bindata

        public void buitlTinhThanh(string select)
        {
            IList<Sys_TinhThanh> tinhThanh = linqNS.Sys_TinhThanhs.ToList();

            tinhThanh.Insert(0, new Sys_TinhThanh() { maTinhThanh = "", tenTinhThanh = "[Chọn]" });
            ViewBag.TinhThanh = new SelectList(tinhThanh, "maTinhThanh", "tenTinhThanh", select);
        }
        public void buitlQuocGia(string select)
        {
            IList<Sys_QuocTich> quocGia = linqNS.Sys_QuocTiches.ToList();
            quocGia.Insert(0, new Sys_QuocTich() { maQuocTich = "", tenQuocTich = "[Chọn]" });
            ViewBag.QuocGia = new SelectList(quocGia, "maQuocTich", "tenQuocTich", select);
        }



        #endregion


        public string GetMax()
        {
            return lqPhieuDN.tbl_NS_PhieuCongTacs.OrderByDescending(d => d.ngayLap).Select(d => d.maPhieu).FirstOrDefault();
        }

        public ActionResult ChonPhongBan()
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

                StringBuilder buildTree = new StringBuilder();
                IList<tbl_DM_PhongBan> phongBans = linqDM.tbl_DM_PhongBans.Where(d => d.soThuTu > 0).OrderBy(d => d.soThuTu).OrderBy(d => d.tenPhongBan).ToList();
                buildTree = TreePhongBans.BuildTreeDepartment(phongBans);
                ViewBag.PhongBan = buildTree.ToString();
                return PartialView("_ChonPhongBan");
            }
            catch (Exception ex)
            {
                //write log
                Log4Net.WriteLog(log4net.Core.Level.Error, ex.Message);

                return PartialView("error");
            }

        }
        public ActionResult LoadXemTinhHinhRaVao(string qSearch, int thang, int nam, int _page = 0)
        {


            try
            {
                LinqNhanSuDataContext nhanSuContext = new LinqNhanSuDataContext();

                string maNhanVien = GetUser().manv;
                int page = _page == 0 ? 1 : _page;
                int pIndex = page;

                int total;

                var datas = nhanSuContext.sp_NS_XemTinhHinhRaVao(maNhanVien, thang, nam, qSearch, page, ConstantVariable.PAGING_ROWNUMBER_100).ToList();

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
        public ActionResult DanhSachPhongBan()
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

                StringBuilder buildTree = new StringBuilder();
                IList<tbl_DM_PhongBan> phongBans = linqDM.tbl_DM_PhongBans.Where(d => d.soThuTu > 0).OrderBy(d => d.soThuTu).OrderBy(d => d.tenPhongBan).ToList();
                buildTree = TreePhongBans.BuildTreeDepartment(phongBans);
                ViewBag.PhongBan = buildTree.ToString();
                return View();
            }
            catch (Exception ex)
            {
                //write log
                Log4Net.WriteLog(log4net.Core.Level.Error, ex.Message);

                return View("error");
            }

        }

        #region Duyệt qui trình động
        [AcceptVerbs(HttpVerbs.Get)]
        public ActionResult ViewsApproval(string id)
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

                return RedirectToAction("Details", new { id = id });// detail de duyet
            }
            catch (Exception ex)
            {
                //write log
                Log4Net.WriteLog(log4net.Core.Level.Error, ex.Message);

                return View("error");
            }

        }


        /// <summary>
        /// Duyệt theo qui trình động phiếu nghỉ phép
        /// </summary>
        /// <param name="maPhieu"></param>
        /// <param name="maQuiTrinh"></param>
        /// <param name="sendMail"></param>
        /// <param name="sendSMS"></param>
        /// <returns></returns>
        public ActionResult DuyetTheoQuiTrinhDong(string maPhieu, string maCongViec, bool sendMail, bool sendSMS, string maNhanVien, int soNgayNghiPhep, string lyDo, int idQuiTrinh)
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

                LinqHeThongDataContext ht = new LinqHeThongDataContext();
                string hoTen = (ht.GetTable<tbl_NS_NhanVien>().Where(d => d.maNhanVien == GetUser().manv).Select(d => d.ho).FirstOrDefault() ?? string.Empty) + " " + (ht.GetTable<tbl_NS_NhanVien>().Where(d => d.maNhanVien == GetUser().manv).Select(d => d.ten).FirstOrDefault() ?? string.Empty);
                DMNguoiDuyetController _nguoiDuyet = new DMNguoiDuyetController();
                var kq = _nguoiDuyet.DuyeTheoQuiTrinhDong(maPhieu, maCongViec, sendMail, sendSMS, GetUser().manv, hoTen, soNgayNghiPhep, lyDo, idQuiTrinh, string.Empty);
                return kq;
            }
            catch (Exception ex)
            {
                //write log
                Log4Net.WriteLog(log4net.Core.Level.Error, ex.Message);

                return null;
            }

        }
        #endregion

        #region Lưu lại vi pham vượt quá số ngày qui định
        public void LuuLaiSoNgayVuotQuaQuiDinh(tbl_NS_PhieuCongTac tblPhieuDeNghi)
        {
            try
            {
                var phieuViPham = lqPhieuDN.tbl_NS_PhieuDeNghi_ViPhams.Where(d => d.maPhieu == tblPhieuDeNghi.maPhieu).FirstOrDefault();
                if (phieuViPham == null)
                {
                    tbl_NS_PhieuDeNghi_ViPham viPham = new tbl_NS_PhieuDeNghi_ViPham();
                    viPham.maPhieu = tblPhieuDeNghi.maPhieu;
                    viPham.maNhanVien = tblPhieuDeNghi.maNhanVien;
                    viPham.maCongViec = taskIDSystem;
                    viPham.soNgayRangBuoc = linqDM.tbl_DM_LoaiNghiPheps.Where(d => d.maLoaiNghiPhep == "PhieuCongTac").Select(d => d.soNgayRangBuoc).FirstOrDefault() ?? 0;
                    viPham.ngayBatDau = tblPhieuDeNghi.ngayBatDau;
                    viPham.ngayLap = tblPhieuDeNghi.ngayLap;
                    viPham.nguoiLap = GetUser().manv;
                    lqPhieuDN.tbl_NS_PhieuDeNghi_ViPhams.InsertOnSubmit(viPham);
                }
            }
            catch
            {
            }
        }
        #endregion

    }
}
