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
    public class PhieuNghiPhepController : ApplicationController
    {
        LinqPhieuDeNghiDataContext lqPhieuDN = new LinqPhieuDeNghiDataContext();
        LinqNhanSuDataContext linqNS = new LinqNhanSuDataContext();
        LinqDanhMucDataContext linqDM = new LinqDanhMucDataContext();
        tbl_NS_PhieuNghiPhep tblPhieuDeNghi;
        IList<tbl_NS_PhieuNghiPhep> tblPhieuDeNghis;
        PhieuDeNghiNghiPhep PhieuDeNghiModel;
        public const string taskIDSystem = "PhieuNghiPhep";//REQUESTLEAVE
        public const string taskIDSystemReceiver = "RECEIVERREQUESTLEAVE";
        public bool? permission;
        //
        // GET: /PhieuNghiPhep/

        public ActionResult Index(int? page, string searchString, string tuNgay, string denNgay, string trangThai, string loaiNghi)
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
                var userName = GetUser().manv;
                BindDataTrangThai(taskIDSystem);
                BindDataLeave_Index(loaiNghi);
                DateTime? fromDate = null;
                DateTime? toDate = null;
                if (!String.IsNullOrEmpty(tuNgay))
                    fromDate = DateTime.ParseExact(tuNgay, "dd/MM/yyyy", CultureInfo.InvariantCulture);
                if (!String.IsNullOrEmpty(denNgay))
                    toDate = DateTime.ParseExact(denNgay, "dd/MM/yyyy", CultureInfo.InvariantCulture);

                ViewBag.isGet = "True";

                return View("Index");
            }
            catch (Exception ex)
            {
                //write log
                Log4Net.WriteLog(log4net.Core.Level.Error, ex.Message);

                return View("error");
            }

        }


        public ActionResult ViewIndex(string searchString, string tuNgay, string denNgay, string trangThai, int? flagViPham, string loaiNghi, int _page = 0)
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
                    fromDate = DateTime.ParseExact(tuNgay, "dd/MM/yyyy", CultureInfo.InvariantCulture);
                if (!String.IsNullOrEmpty(denNgay))
                    toDate = DateTime.ParseExact(denNgay, "dd/MM/yyyy", CultureInfo.InvariantCulture);

                string maNhanVien = GetUser().manv;
                int page = _page == 0 ? 1 : _page;
                int pIndex = page;

                int total;

                var datas = lqPhieuDN.sp_NS_PhieuDangKyNghiPhep_Index(trangThai, loaiNghi, fromDate, toDate, searchString, userName, page, ConstantVariable.PAGING_ROWNUMBER_50, flagViPham).ToList();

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

                return PartialView("error");
            }

        }


        #region Binddata

        private void BindDataLeave_Index(string leaveCode)
        {

            Dictionary<string, string> dict = new Dictionary<string, string>();
            dict.Add("", "[Chọn]");

            foreach (var item in linqDM.tbl_DM_LoaiNghiPheps.ToList())
            {
                dict.Add(item.maLoaiNghiPhep, item.tenLoaiNghiPhep);
            }
            ViewBag.leaveTypes = new SelectList(dict, "Key", "Value", leaveCode);
        }

        #endregion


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

                PhieuDeNghiModel = new PhieuDeNghiNghiPhep();
                PhieuDeNghiModel.maPhieu = GenerateUtil.CheckLetter("DKNP", GetMax());
                PhieuDeNghiModel.NhanVien = new BatDongSan.Models.NhanSu.NhanVienModel
                {
                    maNhanVien = GetUser().manv,
                    hoVaTen = HoVaTen(GetUser().manv),
                    tenPhongBan = linqDM.sp_PB_DanhSachNhanVien(GetUser().manv, null).Select(d => d.phongBan).FirstOrDefault(),
                    tenChucDanh = linqDM.sp_PB_DanhSachNhanVien(GetUser().manv, null).Select(d => d.chucDanh).FirstOrDefault(),
                    tenChiNhanh = GetChiNhanh(GetUser().manv)
                };
                PhieuDeNghiModel.soNgayNghiPhep = 1;
                PhieuDeNghiModel.phanTramTinhHuong = 100;
                PhieuDeNghiModel.soNgayTangCa = 0;
                BindDataLeave(null, GetUser().manv);
                GetHaftDayStart("1");
                GetHaftDayEnd("1");
                var phieu = lqPhieuDN.tbl_NS_PhieuNghiPheps.Where(d => d.maNhanVien == GetUser().manv).OrderByDescending(x => x.maPhieu).FirstOrDefault();
                ViewBag.ngayGioiHan = phieu == null ? "" : (phieu.ngayBatDau == null ? string.Format("{0:dd/MM/yyyy}", phieu.ngayBatDau) : string.Format("{0:dd/MM/yyyy}", phieu.ngayKetThuc));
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
                        tenPhongBan = linqDM.sp_PB_DanhSachNhanVien(GetUser().manv, null).Select(d => d.phongBan).FirstOrDefault(),
                        tenChucDanh = linqDM.sp_PB_DanhSachNhanVien(GetUser().manv, null).Select(d => d.chucDanh).FirstOrDefault(),
                        tenChiNhanh = string.Empty,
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

                // Check lai loai nghi phep
                string flag = AdminNhanSu(GetUser().manv);

                tblPhieuDeNghi = new tbl_NS_PhieuNghiPhep();

                tblPhieuDeNghi.maNhanVien = coll.Get("NhanVien.maNhanVien");
                if (tblPhieuDeNghi.maNhanVien == null || tblPhieuDeNghi.maNhanVien == "")
                {
                    return View("error");
                }
                var ngayBatDau = coll.Get("ngayBatDau");
                if (coll.Get("ngayKetThuc") != "")
                {
                    ngayBatDau = coll.Get("ngayKetThuc");
                }
                int giatriCheck = CheckLoaiNghiPhep(ngayBatDau, tblPhieuDeNghi.maNhanVien, Convert.ToInt32(coll.Get("loaiNghiBatDau")), coll.Get("loaiNghiPhep"));
                int flagViPham = 0;
                if (giatriCheck == 1 && flag != "true")
                {
                    flagViPham = 1;
                }


                tblPhieuDeNghi.nguoiLap = GetUser().manv;
                tblPhieuDeNghi.soNgayNamVien = 0;
                tblPhieuDeNghi.loaiThoiGianNghi = Convert.ToBoolean(coll.Get("thoiGianNghi"));

                tblPhieuDeNghi.ngayBatDau = String.IsNullOrEmpty(coll.Get("ngayBatDau")) ? (DateTime?)null : DateTime.ParseExact(coll.Get("ngayBatDau"), "dd/MM/yyyy", CultureInfo.InvariantCulture);
                tblPhieuDeNghi.loaiNgayBatDau = Convert.ToInt32(coll.Get("loaiNghiBatDau"));

                tblPhieuDeNghi.ngayKetThuc = String.IsNullOrEmpty(coll.Get("ngayKetThuc")) ? (DateTime?)null : DateTime.ParseExact(coll.Get("ngayKetThuc"), "dd/MM/yyyy", CultureInfo.InvariantCulture);
                tblPhieuDeNghi.loaiNgayKetThuc = Convert.ToInt32(coll.Get("loaiNghiKetThuc"));

                tblPhieuDeNghi.loaiNghiPhep = coll.Get("loaiNghiPhep");
                tblPhieuDeNghi.lyDo = coll.Get("lyDo");

                tblPhieuDeNghi.phanTramHuongNamVien = 0;
                tblPhieuDeNghi.ngaylap = DateTime.Now;
                if (coll.Get("const_SoNgayNghi") != coll.Get("soNgayNghiPhep"))
                {
                    return View("error");
                }
                // Tinh lai so ngay nghi phep
                var manv = tblPhieuDeNghi.maNhanVien;
                string fromDate = coll.Get("ngayBatDau");
                string toDate = coll.Get("ngayKetThuc");

                double soNgayBatDau = !string.IsNullOrEmpty(coll.Get("loaiNghiBatDau")) ? Convert.ToDouble(coll.Get("loaiNghiBatDau")) : 0;
                double soNgayKetThuc = !String.IsNullOrEmpty(coll.Get("loaiNghiKetThuc")) ? Convert.ToDouble(coll.Get("loaiNghiKetThuc")) : 0;
                if (soNgayBatDau == 2 || soNgayBatDau == 3) { soNgayBatDau = 0.5; } else { soNgayBatDau = 1; }
                if (soNgayKetThuc == 2 || soNgayKetThuc == 3) { soNgayKetThuc = 0.5; } else { soNgayKetThuc = 1; }

                double kq = CountNgayNghiPhep(manv, fromDate, toDate, soNgayBatDau, soNgayKetThuc);
                if (kq == 0)
                {
                    return View("error");
                }
                //// Check so ngay nghi bu
                if (tblPhieuDeNghi.loaiNghiPhep == "OTHERLEAVE")
                {
                    double tongNgayDuocNghi = TinhSoNgayTangCaEdit(tblPhieuDeNghi.maNhanVien);
                    tongNgayDuocNghi = tongNgayDuocNghi + 1;
                    if (tongNgayDuocNghi < kq)
                    {
                        return View("error");
                    }

                }

                //// End check so ngay nghi bu

                tblPhieuDeNghi.soNgayNghiPhepThucTe = Convert.ToDecimal(kq);
                //// Check if nghi phep cuoi ban than
                if (tblPhieuDeNghi.loaiNghiPhep == "WEDLEAVE")
                {
                    int CheckPhepCuoi = CheckPhepCuoiBanThanCreateNew(tblPhieuDeNghi.maNhanVien, tblPhieuDeNghi.soNgayNghiPhepThucTe);
                    if (CheckPhepCuoi == 0)
                    {
                        return View("error");
                    }
                }
                //End
                // Tinh phan tram tinh luong

                tblPhieuDeNghi.phanTramHuongLuong = Convert.ToDecimal(coll.Get("phanTramTinhHuong"));
                // Check so ngay phep nam con lai
                if (tblPhieuDeNghi.loaiNghiPhep == "YEARLEAVE")
                {
                    double soNgayPhepNamCL = CountDayPhepNamControl(tblPhieuDeNghi.maNhanVien);
                    if (soNgayPhepNamCL < kq)
                    {
                        return View("error");

                    }
                }
                tblPhieuDeNghi.maPhieu = GenerateUtil.CheckLetter("DKNP", GetMax());
                lqPhieuDN.tbl_NS_PhieuNghiPheps.InsertOnSubmit(tblPhieuDeNghi);
                if (flagViPham == 1)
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


        //public ActionResult CreateTrucTiep()
        //{
        //    #region Role user
        //    permission = GetPermission(taskIDSystem, BangPhanQuyen.QuyenThemTrucTiep);
        //    if (!permission.HasValue)
        //        return View("LogIn");
        //    if (!permission.Value)
        //        return View("AccessDenied");
        //    #endregion

        //    PhieuDeNghiModel = new PhieuDeNghiNghiPhep();
        //    PhieuDeNghiModel.maPhieu = GenerateUtil.CheckLetter("DKNP", GetMax());
        //    PhieuDeNghiModel.NhanVien = new BatDongSan.Models.NhanSu.NhanVienModel
        //    {
        //        //maNhanVien = GetUser().manv,
        //        //hoVaTen = HoVaTen(GetUser().manv),
        //        //tenPhongBan = linqDM.sp_PB_DanhSachNhanVien(GetUser().manv, null).Select(d => d.phongBan).FirstOrDefault(),
        //        //tenChucDanh = linqDM.sp_PB_DanhSachNhanVien(GetUser().manv, null).Select(d => d.chucDanh).FirstOrDefault(),
        //        //tenChiNhanh = GetChiNhanh(GetUser().manv)
        //    };
        //    PhieuDeNghiModel.nguoiLap = HoVaTen(GetUser().manv);
        //    PhieuDeNghiModel.soNgayNghiPhep = 1;
        //    PhieuDeNghiModel.phanTramTinhHuong = 100;
        //    PhieuDeNghiModel.soNgayTangCa = 0;
        //    BindDataLeave(null, GetUser().manv);
        //    GetHaftDayStart("1");
        //    GetHaftDayEnd("1");
        //    var phieu = lqPhieuDN.tbl_NS_PhieuNghiPheps.Where(d => d.maNhanVien == GetUser().manv).OrderByDescending(x => x.maPhieu).FirstOrDefault();
        //    ViewBag.ngayGioiHan = phieu == null ? "" : (phieu.ngayBatDau == null ? string.Format("{0:dd/MM/yyyy}", phieu.ngayBatDau) : string.Format("{0:dd/MM/yyyy}", phieu.ngayKetThuc));

        //    return View(PhieuDeNghiModel);
        //}
        //[HttpPost]
        //[ValidateInput(false)]
        //public ActionResult CreateTrucTiep(FormCollection coll)
        //{
        //    try
        //    {
        //        tblPhieuDeNghi = new tbl_NS_PhieuNghiPhep();
        //        tblPhieuDeNghi.maPhieu = GenerateUtil.CheckLetter("DKNP", GetMax());
        //        tblPhieuDeNghi.maNhanVien = coll.Get("NhanVien.maNhanVien");
        //        tblPhieuDeNghi.nguoiLap = GetUser().manv;
        //        tblPhieuDeNghi.soNgayNamVien = 0;
        //        tblPhieuDeNghi.loaiThoiGianNghi = Convert.ToBoolean(coll.Get("thoiGianNghi"));

        //        tblPhieuDeNghi.ngayBatDau = String.IsNullOrEmpty(coll.Get("ngayBatDau")) ? (DateTime?)null : DateTime.ParseExact(coll.Get("ngayBatDau"), "dd/MM/yyyy", CultureInfo.InvariantCulture);
        //        tblPhieuDeNghi.loaiNgayBatDau = Convert.ToInt32(coll.Get("loaiNghiBatDau"));

        //        tblPhieuDeNghi.ngayKetThuc = String.IsNullOrEmpty(coll.Get("ngayKetThuc")) ? (DateTime?)null : DateTime.ParseExact(coll.Get("ngayKetThuc"), "dd/MM/yyyy", CultureInfo.InvariantCulture);
        //        tblPhieuDeNghi.loaiNgayKetThuc = Convert.ToInt32(coll.Get("loaiNghiKetThuc"));

        //        tblPhieuDeNghi.loaiNghiPhep = coll.Get("loaiNghiPhep");
        //        tblPhieuDeNghi.lyDo = coll.Get("lyDo");

        //        tblPhieuDeNghi.phanTramHuongNamVien = 0;
        //        tblPhieuDeNghi.ngaylap = DateTime.Now;
        //        tblPhieuDeNghi.soNgayNghiPhepThucTe = Convert.ToDecimal(coll.Get("soNgayNghiPhep"));
        //        tblPhieuDeNghi.phanTramHuongLuong = Convert.ToDecimal(coll.Get("phanTramTinhHuong"));

        //        lqPhieuDN.tbl_NS_PhieuNghiPheps.InsertOnSubmit(tblPhieuDeNghi);
        //        lqPhieuDN.SubmitChanges();

        //        //Insert Người duyệt

        //        //DMNguoiDuyet record = new DMNguoiDuyet();
        //        //record.maPhieu = tblPhieuDeNghi.maPhieu;
        //        //record.ngayDuyet = DateTime.Now.Date;
        //        //record.maCongViec = "RECEIVERREQUESTLEAVE";
        //        //record.trangThai = 4;//Status.DaTiepNhan;
        //        //record.nguoiDuyet = new SqlEmployeeRepository().FindAll().Where(p => p.employeeId.Equals(idDuyet)).FirstOrDefault();
        //        //new SqlDMNguoiDuyetRepository().Save(record);
        //        return RedirectToAction("Index");
        //    }
        //    catch (Exception ex)
        //    {

        //        ViewData["Message"] = ex.Message;
        //        return View("error");
        //    }
        //}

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

                var dataPhieuCongTac = lqPhieuDN.tbl_NS_PhieuNghiPheps.Where(d => d.maPhieu == id).FirstOrDefault();
                PhieuDeNghiModel = new PhieuDeNghiNghiPhep();
                PhieuDeNghiModel.maPhieu = dataPhieuCongTac.maPhieu;
                PhieuDeNghiModel.nguoiLap = dataPhieuCongTac.nguoiLap;
                PhieuDeNghiModel.NhanVien = new BatDongSan.Models.NhanSu.NhanVienModel
                {
                    maNhanVien = dataPhieuCongTac.maNhanVien,
                    hoVaTen = HoVaTen(dataPhieuCongTac.maNhanVien),
                    tenPhongBan = linqDM.sp_PB_DanhSachNhanVien(dataPhieuCongTac.maNhanVien, null).Select(d => d.phongBan).FirstOrDefault(),
                    tenChucDanh = linqDM.sp_PB_DanhSachNhanVien(dataPhieuCongTac.maNhanVien, null).Select(d => d.chucDanh).FirstOrDefault(),
                    tenChiNhanh = GetChiNhanh(dataPhieuCongTac.maNhanVien)
                };

                PhieuDeNghiModel.NhanVienLapPhieuTT = new BatDongSan.Models.NhanSu.NhanVienModel
                {
                    maNhanVien = dataPhieuCongTac.nguoiLap,
                    hoVaTen = HoVaTen(dataPhieuCongTac.nguoiLap),
                };

                PhieuDeNghiModel.thoiGianNghi = dataPhieuCongTac.loaiThoiGianNghi;
                PhieuDeNghiModel.soNgayNghiPhep = dataPhieuCongTac.soNgayNghiPhepThucTe;
                PhieuDeNghiModel.phanTramTinhHuong = dataPhieuCongTac.phanTramHuongLuong;


                PhieuDeNghiModel.ngayBatDau = dataPhieuCongTac.ngayBatDau;
                PhieuDeNghiModel.ngayKetThuc = dataPhieuCongTac.ngayKetThuc;
                PhieuDeNghiModel.lyDo = dataPhieuCongTac.lyDo;
                PhieuDeNghiModel.maQuiTrinhDuyet = dataPhieuCongTac.maQuiTrinhDuyet ?? 0;
                DMNguoiDuyetController nd = new DMNguoiDuyetController();
                PhieuDeNghiModel.Duyet = nd.GetDetailByMaPhieuTheoQuiTrinhDong(PhieuDeNghiModel.maPhieu, PhieuDeNghiModel.maQuiTrinhDuyet);
                BindDataLeave(dataPhieuCongTac.loaiNghiPhep, dataPhieuCongTac.maNhanVien);
                GetHaftDayStart(dataPhieuCongTac.loaiNgayBatDau.ToString());
                GetHaftDayEnd(dataPhieuCongTac.loaiNgayKetThuc.ToString());
                var phieu = lqPhieuDN.tbl_NS_PhieuNghiPheps.Where(d => d.maNhanVien == dataPhieuCongTac.maNhanVien).OrderByDescending(x => x.maPhieu).FirstOrDefault();
                ViewBag.ngayGioiHan = phieu == null ? "" : (phieu.ngayBatDau == null ? string.Format("{0:dd/MM/yyyy}", phieu.ngayBatDau) : string.Format("{0:dd/MM/yyyy}", phieu.ngayKetThuc));
                LinqHeThongDataContext ht = new LinqHeThongDataContext();
                string hoTen = (ht.GetTable<tbl_NS_NhanVien>().Where(d => d.maNhanVien == GetUser().manv).Select(d => d.ho).FirstOrDefault() ?? string.Empty) + " " + (ht.GetTable<tbl_NS_NhanVien>().Where(d => d.maNhanVien == GetUser().manv).Select(d => d.ten).FirstOrDefault() ?? string.Empty);
                ViewBag.HoTen = hoTen;
                int trangThaiHT = (int?)ht.tbl_HT_DMNguoiDuyets.OrderByDescending(d => d.ID).Where(d => d.maPhieu == id).Select(d => d.trangThai).FirstOrDefault() ?? 0;
                ViewBag.TenTrangThaiDuyet = ht.tbl_HT_QuiTrinhDuyet_BuocDuyets.Where(d => d.id == trangThaiHT).Select(d => d.maBuocDuyet).FirstOrDefault() ?? string.Empty;
                string appPath = string.Format("{0}://{1}{2}{3}",
               Request.Url.Scheme,
               Request.Url.Host,
                (Request.Url.Port == 80) ? string.Empty : ":" + Request.Url.Port, "");
                ViewBag.URL = appPath + "/PhieuNghiPhep/Details/" + id + "";
                //Request.Url.AbsoluteUri.ToString();
                ViewBag.LoaiBatDauNghi = dataPhieuCongTac.loaiNgayBatDau.ToString();
                ViewBag.LoaiKetThucNghi = dataPhieuCongTac.loaiNgayKetThuc.ToString();
                // Get so ngay rang buoc
                var soNgayRangBuoc = 0;
                var soNgayDuocNghiToiDa = 0;
                var dataNRB = linqDM.tbl_DM_LoaiNghiPheps.Where(d => d.maLoaiNghiPhep == dataPhieuCongTac.loaiNghiPhep).FirstOrDefault();
                if (dataNRB != null)
                {
                    soNgayRangBuoc = dataNRB.soNgayRangBuoc != null ? Convert.ToInt32(dataNRB.soNgayRangBuoc) : 0;
                    soNgayDuocNghiToiDa = dataNRB.soNgayNghiToiDa != null ? Convert.ToInt32(dataNRB.soNgayNghiToiDa) : 0;
                }

                PhieuDeNghiModel.soNgayRangBuoc = soNgayRangBuoc;
                PhieuDeNghiModel.soNgayNghiToiDa = soNgayDuocNghiToiDa;
                //Get So ngay con lai nghi bu
                double soNgayTangCa = 0;
                if (dataPhieuCongTac.loaiNghiPhep == "OTHERLEAVE")
                {
                    soNgayTangCa = TinhSoNgayTangCaEdit(dataPhieuCongTac.maNhanVien);
                }
                PhieuDeNghiModel.soNgayTangCa = Convert.ToDecimal(soNgayTangCa);
                Administrator(GetUser().manv);

                if ((string)Session["congTy"] == "TVConstruction")
                {
                    var phieuViPham = lqPhieuDN.tbl_NS_PhieuDeNghi_ViPhams.Where(d => d.maPhieu == PhieuDeNghiModel.maPhieu).FirstOrDefault();
                    if (phieuViPham != null)
                    {
                        ViewBag.ViPham = "1";
                    }
                    ViewBag.SoLanViPham = (lqPhieuDN.tbl_NS_PhieuDeNghi_ViPhams.Where(d => d.maCongViec == "PhieuNghiPhep" && d.maNhanVien == dataPhieuCongTac.maNhanVien).Count()).ToString();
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

                string flag = AdminNhanSu(GetUser().manv);
                var ngayBatDau = coll.Get("ngayBatDau");
                if (coll.Get("ngayKetThuc") != "")
                {
                    ngayBatDau = coll.Get("ngayKetThuc");
                }
                int giatriCheck = CheckLoaiNghiPhep(ngayBatDau, GetUser().manv, Convert.ToInt32(coll.Get("loaiNghiBatDau")), coll.Get("loaiNghiPhep"));
                int flagViPham = 0;
                if (giatriCheck == 1 && flag != "true")
                {
                    flagViPham = 1;
                }

                tblPhieuDeNghi = lqPhieuDN.tbl_NS_PhieuNghiPheps.Where(d => d.maPhieu == id).FirstOrDefault();

                tblPhieuDeNghi.loaiThoiGianNghi = Convert.ToBoolean(coll.Get("thoiGianNghi"));
                tblPhieuDeNghi.ngayBatDau = String.IsNullOrEmpty(coll.Get("ngayBatDau")) ? (DateTime?)null : DateTime.ParseExact(coll.Get("ngayBatDau"), "dd/MM/yyyy", CultureInfo.InvariantCulture);
                tblPhieuDeNghi.loaiNgayBatDau = Convert.ToInt32(coll.Get("loaiNghiBatDau"));

                tblPhieuDeNghi.ngayKetThuc = String.IsNullOrEmpty(coll.Get("ngayKetThuc")) ? (DateTime?)null : DateTime.ParseExact(coll.Get("ngayKetThuc"), "dd/MM/yyyy", CultureInfo.InvariantCulture);
                tblPhieuDeNghi.loaiNgayKetThuc = Convert.ToInt32(coll.Get("loaiNghiKetThuc"));

                tblPhieuDeNghi.loaiNghiPhep = coll.Get("loaiNghiPhep");
                tblPhieuDeNghi.lyDo = coll.Get("lyDo");
                if (coll.Get("const_SoNgayNghi") != coll.Get("soNgayNghiPhep"))
                {
                    return View("error");
                }
                // Tinh lai so ngay nghi phep
                var manv = tblPhieuDeNghi.maNhanVien;
                string fromDate = coll.Get("ngayBatDau");
                string toDate = coll.Get("ngayKetThuc");

                double soNgayBatDau = !string.IsNullOrEmpty(coll.Get("loaiNghiBatDau")) ? Convert.ToDouble(coll.Get("loaiNghiBatDau")) : 0;
                double soNgayKetThuc = !String.IsNullOrEmpty(coll.Get("loaiNghiKetThuc")) ? Convert.ToDouble(coll.Get("loaiNghiKetThuc")) : 0;
                if (soNgayBatDau == 2 || soNgayBatDau == 3) { soNgayBatDau = 0.5; } else { soNgayBatDau = 1; }
                if (soNgayKetThuc == 2 || soNgayKetThuc == 3) { soNgayKetThuc = 0.5; } else { soNgayKetThuc = 1; }

                double kq = CountNgayNghiPhep(manv, fromDate, toDate, soNgayBatDau, soNgayKetThuc);
                if (kq == 0)
                {
                    return View("error");
                }
                tblPhieuDeNghi.soNgayNghiPhepThucTe = Convert.ToDecimal(kq);

                //End 


                tblPhieuDeNghi.phanTramHuongLuong = Convert.ToDecimal(coll.Get("phanTramTinhHuong"));
                //// Check so ngay nghi bu
                if (tblPhieuDeNghi.loaiNghiPhep == "OTHERLEAVE")
                {
                    double tongNgayDuocNghi = TinhSoNgayTangCaEdit(tblPhieuDeNghi.maNhanVien);
                    tongNgayDuocNghi = tongNgayDuocNghi + 1;
                    if (tongNgayDuocNghi < kq)
                    {
                        return View("error");
                    }

                }
                //// End check so ngay phep nam con lai
                //// Check if nghi phep cuoi ban than
                if (tblPhieuDeNghi.loaiNghiPhep == "WEDLEAVE")
                {
                    int CheckPhepCuoi = CheckPhepCuoiBanThanEdit(tblPhieuDeNghi.maNhanVien, tblPhieuDeNghi.soNgayNghiPhepThucTe, tblPhieuDeNghi.maPhieu);
                    if (CheckPhepCuoi == 0)
                    {
                        return View("error");
                    }
                }
                //End
                if (tblPhieuDeNghi.loaiNghiPhep == "YEARLEAVE")
                {
                    double soNgayPhepNamCL = CountDayPhepNamControl(tblPhieuDeNghi.maNhanVien);
                    if (soNgayPhepNamCL < kq)
                    {
                        return View("error");

                    }
                }
                LuuLichSuCapNhatPhieu(id, taskIDSystem, 0);
                if (flagViPham == 1)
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

                var phieu = lqPhieuDN.tbl_NS_PhieuNghiPheps.Where(d => d.maPhieu == id).FirstOrDefault();
                lqPhieuDN.tbl_NS_PhieuNghiPheps.DeleteOnSubmit(phieu);
                SaveActiveHistory(id + " Người xóa: " + GetUser().manv);
                LinqHeThongDataContext lqHT = new LinqHeThongDataContext();
                var nguoiDuyet = lqHT.tbl_HT_DMNguoiDuyets.Where(d => d.maPhieu == id).ToList();
                if (nguoiDuyet != null && nguoiDuyet.Count > 0)
                {
                    lqHT.tbl_HT_DMNguoiDuyets.DeleteAllOnSubmit(nguoiDuyet);

                }
                LuuLichSuCapNhatPhieu(id, taskIDSystem, 1);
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
                var dataPhieuCongTac = lqPhieuDN.tbl_NS_PhieuNghiPheps.Where(d => d.maPhieu == id).FirstOrDefault();
                PhieuDeNghiModel = new PhieuDeNghiNghiPhep();
                PhieuDeNghiModel.maPhieu = dataPhieuCongTac.maPhieu;
                PhieuDeNghiModel.nguoiLap = dataPhieuCongTac.nguoiLap;
                PhieuDeNghiModel.NhanVien = new BatDongSan.Models.NhanSu.NhanVienModel
                {
                    maNhanVien = dataPhieuCongTac.maNhanVien,
                    hoVaTen = HoVaTen(dataPhieuCongTac.maNhanVien),
                    tenPhongBan = linqDM.sp_PB_DanhSachNhanVien(dataPhieuCongTac.maNhanVien, null).Select(d => d.phongBan).FirstOrDefault(),
                    tenChucDanh = linqDM.sp_PB_DanhSachNhanVien(dataPhieuCongTac.maNhanVien, null).Select(d => d.chucDanh).FirstOrDefault(),
                    tenChiNhanh = GetChiNhanh(dataPhieuCongTac.maNhanVien)
                };

                PhieuDeNghiModel.NhanVienLapPhieuTT = new BatDongSan.Models.NhanSu.NhanVienModel
                {
                    maNhanVien = dataPhieuCongTac.nguoiLap,
                    hoVaTen = HoVaTen(dataPhieuCongTac.nguoiLap),
                };

                PhieuDeNghiModel.thoiGianNghi = dataPhieuCongTac.loaiThoiGianNghi;
                PhieuDeNghiModel.soNgayNghiPhep = dataPhieuCongTac.soNgayNghiPhepThucTe;
                PhieuDeNghiModel.phanTramTinhHuong = dataPhieuCongTac.phanTramHuongLuong;
                PhieuDeNghiModel.soNgayTangCa = 0;

                PhieuDeNghiModel.ngayBatDau = dataPhieuCongTac.ngayBatDau;
                PhieuDeNghiModel.ngayKetThuc = dataPhieuCongTac.ngayKetThuc;
                PhieuDeNghiModel.lyDo = dataPhieuCongTac.lyDo;
                PhieuDeNghiModel.maQuiTrinhDuyet = dataPhieuCongTac.maQuiTrinhDuyet ?? 0;
                DMNguoiDuyetController nd = new DMNguoiDuyetController();
                PhieuDeNghiModel.Duyet = nd.GetDetailByMaPhieuTheoQuiTrinhDong(PhieuDeNghiModel.maPhieu, PhieuDeNghiModel.maQuiTrinhDuyet);
                BindDataLeave(dataPhieuCongTac.loaiNghiPhep, dataPhieuCongTac.maNhanVien);
                GetHaftDayStart(dataPhieuCongTac.loaiNgayBatDau.ToString());
                GetHaftDayEnd(dataPhieuCongTac.loaiNgayKetThuc.ToString());
                var phieu = lqPhieuDN.tbl_NS_PhieuNghiPheps.Where(d => d.maNhanVien == dataPhieuCongTac.maNhanVien).OrderByDescending(x => x.maPhieu).FirstOrDefault();
                ViewBag.ngayGioiHan = phieu == null ? "" : (phieu.ngayBatDau == null ? string.Format("{0:dd/MM/yyyy}", phieu.ngayBatDau) : string.Format("{0:dd/MM/yyyy}", phieu.ngayKetThuc));
                LinqHeThongDataContext ht = new LinqHeThongDataContext();
                string hoTen = (ht.GetTable<tbl_NS_NhanVien>().Where(d => d.maNhanVien == GetUser().manv).Select(d => d.ho).FirstOrDefault() ?? string.Empty) + " " + (ht.GetTable<tbl_NS_NhanVien>().Where(d => d.maNhanVien == GetUser().manv).Select(d => d.ten).FirstOrDefault() ?? string.Empty);
                ViewBag.HoTen = hoTen;
                int trangThaiHT = (int?)ht.tbl_HT_DMNguoiDuyets.OrderByDescending(d => d.ID).Where(d => d.maPhieu == id).Select(d => d.trangThai).FirstOrDefault() ?? 0;
                ViewBag.TenTrangThaiDuyet = ht.tbl_HT_QuiTrinhDuyet_BuocDuyets.Where(d => d.id == trangThaiHT).Select(d => d.maBuocDuyet).FirstOrDefault() ?? string.Empty;
                ViewBag.URL = Request.Url.AbsoluteUri.ToString();
                ViewBag.LoaiBatDauNghi = dataPhieuCongTac.loaiNgayBatDau.ToString();
                ViewBag.LoaiKetThucNghi = dataPhieuCongTac.loaiNgayKetThuc.ToString();
                //Tất cả Nhân viên phòng nhân sự duyệt
                //Get So ngay con lai nghi bu
                double soNgayTangCa = 0;
                if (dataPhieuCongTac.loaiNghiPhep == "OTHERLEAVE")
                {
                    soNgayTangCa = TinhSoNgayTangCaEdit(dataPhieuCongTac.maNhanVien);
                }
                // Get so ngay rang buoc
                var soNgayRangBuoc = 0;
                var soNgayDuocNghiToiDa = 0;
                var dataNRB = linqDM.tbl_DM_LoaiNghiPheps.Where(d => d.maLoaiNghiPhep == dataPhieuCongTac.loaiNghiPhep).FirstOrDefault();
                if (dataNRB != null)
                {
                    soNgayRangBuoc = dataNRB.soNgayRangBuoc != null ? Convert.ToInt32(dataNRB.soNgayRangBuoc) : 0;
                    soNgayDuocNghiToiDa = dataNRB.soNgayNghiToiDa != null ? Convert.ToInt32(dataNRB.soNgayNghiToiDa) : 0;
                }
                PhieuDeNghiModel.soNgayRangBuoc = soNgayRangBuoc;
                PhieuDeNghiModel.soNgayNghiToiDa = soNgayDuocNghiToiDa;
                PhieuDeNghiModel.soNgayTangCa = Convert.ToDecimal(soNgayTangCa);
                NhanVienQLNSDuyet();
                if ((string)Session["congTy"] == "TVConstruction")
                {
                    var phieuViPham = lqPhieuDN.tbl_NS_PhieuDeNghi_ViPhams.Where(d => d.maPhieu == PhieuDeNghiModel.maPhieu).FirstOrDefault();
                    if (phieuViPham != null)
                    {
                        ViewBag.ViPham = "1";
                    }
                    ViewBag.SoLanViPham = (lqPhieuDN.tbl_NS_PhieuDeNghi_ViPhams.Where(d => d.maCongViec == "PhieuNghiPhep" && d.maNhanVien == dataPhieuCongTac.maNhanVien).Count()).ToString();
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

        public JsonResult GetLoaiNghiPhep(string maLoai)
        {
            try
            {
                #region Role user
                permission = GetPermission(taskIDSystem, BangPhanQuyen.QuyenXemChiTiet);
                if (!permission.HasValue)
                    return Json(null);
                if (!permission.Value)
                    return Json(null);
                #endregion

                tbl_DM_LoaiNghiPhep hrLeave = new tbl_DM_LoaiNghiPhep();
                hrLeave = linqDM.tbl_DM_LoaiNghiPheps.Where(d => d.maLoaiNghiPhep == maLoai).FirstOrDefault();
                var result = new { phanTramLuongHuong = hrLeave.phanTramLuongHuong, soNgayRangBuoc = hrLeave.soNgayRangBuoc, soNgayNghiToiDa = hrLeave.soNgayNghiToiDa };
                return Json(result, JsonRequestBehavior.AllowGet);

            }
            catch (Exception ex)
            {
                //write log
                Log4Net.WriteLog(log4net.Core.Level.Error, ex.Message);

                return Json(null);
            }

        }
        public JsonResult GetSoNgayTangCa(string maNhanVien)
        {
            try
            {
                #region Role user
                permission = GetPermission(taskIDSystem, BangPhanQuyen.QuyenXemChiTiet);
                if (!permission.HasValue)
                    return Json(null);
                if (!permission.Value)
                    return Json(null);
                #endregion

                var maNV = maNhanVien;
                string qSearch = "";
                var dataSN = lqPhieuDN.sp_NS_TongSoGioTangCa(qSearch).Where(d => d.maNhanVien == maNhanVien).FirstOrDefault();
                if (dataSN != null)
                {
                    var result = new { soGioConLai = dataSN.soGioConLai, soNgayNghiBu = dataSN.soNgayNghiBu, soGioTangCa = dataSN.soGioTangCa };
                    return Json(result, JsonRequestBehavior.AllowGet);
                }
                else
                {
                    var result = new { soGioConLai = 0, soNgayNghiBu = 0, soGioTangCa = 0 };
                    return Json(result, JsonRequestBehavior.AllowGet);
                }
            }
            catch (Exception ex)
            {
                //write log
                Log4Net.WriteLog(log4net.Core.Level.Error, ex.Message);

                return Json(null);
            }

        }
        public JsonResult GetPhepCuoiBanThan(string maNhanVien)
        {
            try
            {
                #region Role user
                permission = GetPermission(taskIDSystem, BangPhanQuyen.QuyenXemChiTiet);
                if (!permission.HasValue)
                    return Json(null);
                if (!permission.Value)
                    return Json(null);
                #endregion


                int DuocPhepTao = 0;
                var loaiNP = linqDM.tbl_DM_LoaiNghiPheps.Where(d => d.maLoaiNghiPhep == "WEDLEAVE").FirstOrDefault();
                var soNgayNghiToiDa = loaiNP.soNgayNghiToiDa;
                var soNgayDaNghi = lqPhieuDN.tbl_NS_PhieuNghiPheps.Where(d => d.maNhanVien == maNhanVien && d.loaiNghiPhep == "WEDLEAVE").Sum(d => d.soNgayNghiPhepThucTe) ?? 0;

                if (soNgayNghiToiDa - soNgayDaNghi > 0)
                {
                    DuocPhepTao = 1;
                }

                var result = new { soNgayNghiToiDa = soNgayNghiToiDa, soNgayDaNghi = soNgayDaNghi, DuocPhepTao = DuocPhepTao };
                return Json(result, JsonRequestBehavior.AllowGet);

            }
            catch (Exception ex)
            {
                //write log
                Log4Net.WriteLog(log4net.Core.Level.Error, ex.Message);

                return Json(null);
            }

        }
        public int CheckPhepCuoiBanThanCreateNew(string maNhanVien, decimal? SoNgayNghi)
        {

            int DuocPhepTao = 0;
            var loaiNP = linqDM.tbl_DM_LoaiNghiPheps.Where(d => d.maLoaiNghiPhep == "WEDLEAVE").FirstOrDefault();
            var soNgayNghiToiDa = loaiNP.soNgayNghiToiDa;
            var soNgayDaNghi = lqPhieuDN.tbl_NS_PhieuNghiPheps.Where(d => d.maNhanVien == maNhanVien && d.loaiNghiPhep == "WEDLEAVE").Sum(d => d.soNgayNghiPhepThucTe) ?? 0;
            SoNgayNghi = soNgayDaNghi + SoNgayNghi;
            if (soNgayNghiToiDa - SoNgayNghi >= 0)
            {
                DuocPhepTao = 1;
            }
            return DuocPhepTao;
        }
        public int CheckPhepCuoiBanThanEdit(string maNhanVien, decimal? SoNgayNghi, string maPhieu)
        {
            int DuocPhepTao = 0;
            var loaiNP = linqDM.tbl_DM_LoaiNghiPheps.Where(d => d.maLoaiNghiPhep == "WEDLEAVE").FirstOrDefault();
            var soNgayNghiToiDa = loaiNP.soNgayNghiToiDa;
            var soNgayDaNghi = lqPhieuDN.tbl_NS_PhieuNghiPheps.Where(d => d.maNhanVien == maNhanVien && d.loaiNghiPhep == "WEDLEAVE" && d.maPhieu != maPhieu).Sum(d => d.soNgayNghiPhepThucTe) ?? 0;
            SoNgayNghi = soNgayDaNghi + SoNgayNghi;
            if (soNgayNghiToiDa - SoNgayNghi >= 0)
            {
                DuocPhepTao = 1;
            }
            return DuocPhepTao;
        }
        public int CheckValidNgayTangCa(double soNgayNghiPhep, string maNhanVien)
        {
            var maNV = maNhanVien;
            string qSearch = "";
            var dataSN = lqPhieuDN.sp_NS_TongSoGioTangCa(qSearch).Where(d => d.maNhanVien == maNhanVien).FirstOrDefault();
            if (dataSN != null)
            {

                if (soNgayNghiPhep > Convert.ToDouble(dataSN.soGioConLai))
                {
                    return 0;
                }
                return 1;
            }
            else
            {
                return 0;
            }
        }
        public double TinhSoNgayTangCaEdit(string maNhanVien)
        {

            string qSearch = "";
            var dataSN = lqPhieuDN.sp_NS_TongSoGioTangCa(qSearch).Where(d => d.maNhanVien == maNhanVien).FirstOrDefault();
            if (dataSN != null)
            {


                return Convert.ToDouble(dataSN.soGioConLai);

            }
            else
            {
                return 0;
            }
        }

        public decimal phanTramTL(string maLoai)
        {

            tbl_DM_LoaiNghiPhep hrLeave = new tbl_DM_LoaiNghiPhep();
            hrLeave = linqDM.tbl_DM_LoaiNghiPheps.Where(d => d.maLoaiNghiPhep == maLoai).FirstOrDefault();
            return Convert.ToDecimal(hrLeave.phanTramLuongHuong);


        }
        // Return 0 la ngay hop le
        public int CheckLoaiNghiPhep(string ngayBatDau, string maNhanVien, int? loaiNghi, string loaiNghiPhep)
        {

            DateTime fromDate = DateTime.ParseExact(ngayBatDau, "dd/MM/yyyy", null);
            DateTime ngayLap = DateTime.Now;
            var ls = lqPhieuDN.tbl_NS_PhieuNghiPheps.Where(t => t.maNhanVien.Equals(maNhanVien) && (t.ngayBatDau == fromDate ||
                (t.ngayBatDau < fromDate && t.ngayKetThuc != null && fromDate <= t.ngayKetThuc))).ToList();
            var getLoaiNghi = linqDM.tbl_DM_LoaiNghiPheps.Where(d => d.maLoaiNghiPhep == loaiNghiPhep).FirstOrDefault();
            if (getLoaiNghi == null)
            {
                return 1;
            }
            DateTime today = DateTime.Now;
            DateTime answer = today.AddDays(Convert.ToInt32(getLoaiNghi.soNgayRangBuoc));
            // ngay answer phai lon hon hoac bang ngay bat dau
            int result = DateTime.Compare(fromDate.Date, answer.Date);
            if (result < 0)
            {
                return 1;
            }
            return 0;
        }

        public ActionResult checkNgayBatDau(string ngayBatDau, string maNhanVien, int? loaiNghi, string loaiNghiPhep)
        {
            try
            {
                #region Role user
                permission = GetPermission(taskIDSystem, BangPhanQuyen.QuyenXemChiTiet);
                if (!permission.HasValue)
                    return Json(null);
                if (!permission.Value)
                    return Json(null);
                #endregion

                string[] maPhieu = lqPhieuDN.GetTable<tbl_HT_DMNguoiDuyet>().Where(d => d.maCongViec == "PhieuNghiPhep" && d.trangThai == 12).OrderByDescending(d => d.ID).Select(d => d.maPhieu).ToArray();
                DateTime fromDate = DateTime.ParseExact(ngayBatDau, "dd/MM/yyyy", null);
                DateTime ngayLap = DateTime.Now;
                //var ls = lqPhieuDN.tbl_NS_PhieuNghiPheps.Where(t => t.maNhanVien.Equals(maNhanVien) && (t.ngayBatDau == fromDate || (t.ngayBatDau < fromDate && t.ngayKetThuc != null && fromDate <= t.ngayKetThuc))).ToList();
                var ls = lqPhieuDN.tbl_NS_PhieuNghiPheps.Where(t => !maPhieu.Contains(t.maPhieu) && t.maNhanVien.Equals(maNhanVien) && (t.ngayBatDau == fromDate || (t.ngayBatDau < fromDate && t.ngayKetThuc != null && fromDate <= t.ngayKetThuc))).ToList();
                // var trangThaiDuyet = ls.
                var getLoaiNghi = linqDM.tbl_DM_LoaiNghiPheps.Where(d => d.maLoaiNghiPhep == loaiNghiPhep).FirstOrDefault();
                if (getLoaiNghi == null)
                {
                    return Json(1);
                }
                DateTime today = DateTime.Now;
                DateTime answer = today.AddDays(Convert.ToInt32(getLoaiNghi.soNgayRangBuoc));
                // ngay answer phai lon hon hoac bang ngay bat dau
                int result = DateTime.Compare(fromDate.Date, answer.Date);
                //Kiểm tra nhân viên đó có được quyền tạo phiếu trực tiếp hay không (Admin nhân sự mới được quyền tạo phiếu trực tiếp)
                string flag = AdminNhanSu(GetUser().manv);

                if (result < 0 && flag != "true")
                {
                    return Json(1);
                }
                else if (ls.Count > 0)
                {
                    //return Json(2);
                    if (loaiNghi == 1)
                    {
                        return Json(0);
                    }
                    else
                    {
                        if (ls.Select(d => d.loaiNgayBatDau).FirstOrDefault() != 1)
                        {
                            var Phieu = ls.Where(d => d.loaiNgayBatDau == loaiNghi).FirstOrDefault();
                            if (Phieu != null)
                            {
                                return Json(0);
                            }
                            else
                            {
                                return Json(0);
                            }
                        }
                    }
                }
                return Json(0);
            }
            catch (Exception ex)
            {
                //write log
                Log4Net.WriteLog(log4net.Core.Level.Error, ex.Message);

                return Json(null);
            }

        }
        public JsonResult CountDayPhepNam(string code, string ngayNghi)
        {
            try
            {
                #region Role user
                permission = GetPermission(taskIDSystem, BangPhanQuyen.QuyenXemChiTiet);
                if (!permission.HasValue)
                    return Json(null);
                if (!permission.Value)
                    return Json(null);
                #endregion

                double phepNamConLai = 0.0;
                double phepTonConLai = 0.0;

                var objNghiPhep = linqNS.sp_PhepNamNhanVien_Index(DateTime.Now.Year, null, code).FirstOrDefault();
                //lqPhieuDN.sp_DN_rptThongKePhepNam_PhieuNghiPhep(code).FirstOrDefault();
                if (objNghiPhep != null)
                {
                    phepNamConLai = (double)objNghiPhep.soNgayPhepConLaiTrongNam;
                    phepTonConLai = (double)objNghiPhep.phepTonDuocDuyet;
                }
                return Json(new { SoPhepNamCon = phepNamConLai, SoPhepTonCon = phepTonConLai });
            }
            catch (Exception ex)
            {
                //write log
                Log4Net.WriteLog(log4net.Core.Level.Error, ex.Message);

                return Json(null);
            }

        }
        public double CountDayPhepNamControl(string code)
        {
            double phepNamConLai = (double?)linqNS.sp_PhepNamNhanVien_Index(DateTime.Now.Year, null, code).Where(d => d.maNhanVien == code).Select(d => d.soNgayPhepConLaiTrongNam).FirstOrDefault() ?? 0;          
            return phepNamConLai;
        }
        // Tinh lai ngay nghi phep
        public double CountNgayNghiPhep(string code, string fromDateVDA, string toDateVDA, double? halftStartDay, double? halfEndDay)
        {
            try
            {
                toDateVDA = string.IsNullOrEmpty(toDateVDA) ? fromDateVDA : toDateVDA;
                //string[] splitFromDate = fromDateVDA.Split('/');
                //string[] splitToDate = toDateVDA.Split('/');
                DateTime? fromDate = null;
                if (!string.IsNullOrEmpty(fromDateVDA))
                {
                    fromDate = DateTime.ParseExact(fromDateVDA, "dd/MM/yyyy", null);
                }
                DateTime? toDate = null;
                if (!string.IsNullOrEmpty(toDateVDA))
                {
                    toDate = DateTime.ParseExact(toDateVDA, "dd/MM/yyyy", null);
                }
                double? count = linqDM.Fn_SoNgayThucNghiMoi(fromDate, halftStartDay, toDate, halfEndDay, code);
                if (count >= 0)
                {

                    return count ?? 0;
                }
                else
                {
                    TimeSpan timeSpan = toDate.Value.Date - fromDate.Value.Date;
                    if (timeSpan.Days > 0)
                    {
                        return 0;
                    }
                    else
                    {
                        return 0;
                    }
                }
            }
            catch
            {
                return 0;
            }

        }
        public JsonResult CountDayHoLiDay(string code, string fromDateVDA, string toDateVDA, double? halftStartDay, double? halfEndDay)
        {
            try
            {
                #region Role user
                permission = GetPermission(taskIDSystem, BangPhanQuyen.QuyenXemChiTiet);
                if (!permission.HasValue)
                    return Json(null);
                if (!permission.Value)
                    return Json(null);
                #endregion


                toDateVDA = string.IsNullOrEmpty(toDateVDA) ? fromDateVDA : toDateVDA;
                //string[] splitFromDate = fromDateVDA.Split('/');
                //string[] splitToDate = toDateVDA.Split('/');
                DateTime? fromDate = null;
                if (!string.IsNullOrEmpty(fromDateVDA))
                {
                    fromDate = DateTime.ParseExact(fromDateVDA, "dd/MM/yyyy", null);
                }
                DateTime? toDate = null;
                if (!string.IsNullOrEmpty(toDateVDA))
                {
                    toDate = DateTime.ParseExact(toDateVDA, "dd/MM/yyyy", null);
                }
                double? count = linqDM.Fn_SoNgayThucNghiMoi(fromDate, halftStartDay, toDate, halfEndDay, code);
                if (count >= 0)
                {

                    return Json(new { CountDay = count });
                }
                else
                {
                    TimeSpan timeSpan = toDate.Value.Date - fromDate.Value.Date;
                    if (timeSpan.Days > 0)
                    {
                        return Json(new { strHtml = "Bạn chưa được phân ca vui lòng liên hệ với nhân sự." });
                    }
                    else
                    {
                        return Json(new { message = false, strHtml = "Ngày kết thúc nghỉ phải lớn hơn ngày bắt đầu nghỉ." });
                    }
                }
            }
            catch (Exception ex)
            {
                //write log
                Log4Net.WriteLog(log4net.Core.Level.Error, ex.Message);

                return Json(null);
            }

        }
        private string GetChiNhanh(string maNV)
        {
            var chiNhanh = (from p in linqNS.tbl_NS_NhanVienChiNhanhs
                            join t in linqNS.GetTable<Sys_ChiNhanhVanPhong>() on p.maChiNhanh equals t.maChiNhanh
                            where p.maNhanVien == maNV
                            orderby p.ngayLap descending
                            select t).FirstOrDefault();
            return (chiNhanh == null ? string.Empty : chiNhanh.tenChiNhanh) ?? string.Empty;
        }
        public string GetMax()
        {
            return lqPhieuDN.tbl_NS_PhieuNghiPheps.OrderByDescending(d => d.ngaylap).Select(d => d.maPhieu).FirstOrDefault();
        }

        private void BindDataLeave(string maLoaiNghi, string maNhaVien)
        {
            List<tbl_DM_LoaiNghiPhep> leaves = new List<tbl_DM_LoaiNghiPhep>();
            List<tbl_DM_LoaiNghiPhep> leaves1 = linqDM.tbl_DM_LoaiNghiPheps.Where(d => d.trangThai == true).ToList();
            //linqDM.tbl_DM_LoaiNghiPheps.Where(e => e.maLoaiNghiPhep == "WEDLEAVE" || e.maLoaiNghiPhep == "YEARLEAVE" || e.maLoaiNghiPhep == "UNPAIDLEAVE" || e.maLoaiNghiPhep == "OTHERLEAVE" || e.maLoaiNghiPhep == "FUNERALLEAVE").ToList();
            tbl_DM_LoaiNghiPhep lea = new tbl_DM_LoaiNghiPhep();
            lea.id = -1;
            lea.maLoaiNghiPhep = "";
            lea.tenLoaiNghiPhep = "Chọn";
            leaves.Add(lea);
            leaves.AddRange(leaves1);

            ViewBag.LoaiNghi = new SelectList(leaves, "maLoaiNghiPhep", "tenLoaiNghiPhep", maLoaiNghi);
        }
        private void GetHaftDayStart(string selectedValue)
        {
            Dictionary<string, string> dics = new Dictionary<string, string>();
            dics["1"] = "Cả ngày";
            dics["2"] = "Nửa ngày(buổi sáng)";
            dics["3"] = "Nửa ngày(buổi chiều)";

            ViewBag.LoaiNghiBatDau = new SelectList(dics, "Key", "Value", selectedValue);
        }
        private void GetHaftDayEnd(string selectedValue)
        {
            Dictionary<string, string> dics = new Dictionary<string, string>();
            dics["1"] = "Cả ngày";
            dics["2"] = "Nửa ngày(buổi sáng)";
            dics["3"] = "Nửa ngày(buổi chiều)";
            ViewBag.LoaiNghiKetThuc = new SelectList(dics, "Key", "Value", selectedValue);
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
                    return View("Login");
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
                    return Json(null);
                if (!permission.Value)
                    return Json(null);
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

                return Json(null);
            }

        }
        #endregion

        /// <summary>
        /// Danh sách phòng ban
        /// </summary>
        /// <returns></returns>
        public ActionResult ChonNhanVien()
        {
            try
            {
                #region Role user
                permission = GetPermission(taskIDSystem, BangPhanQuyen.QuyenXemChiTiet);
                if (!permission.HasValue)
                    return PartialView("LogIn");
                if (!permission.Value)
                    return PartialView("AccessDenied");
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
        /// Danh sách nhân viên phòng ban
        /// </summary>
        /// <param name="page"></param>
        /// <param name="searchString"></param>
        /// <param name="maPhongBan"></param>
        /// <returns></returns>
        public ActionResult LoadNhanVien(int? page, string searchString, string maPhongBan)
        {
            try
            {
                #region Role user
                permission = GetPermission(taskIDSystem, BangPhanQuyen.QuyenXemChiTiet);
                if (!permission.HasValue)
                    return PartialView("LogIn");
                if (!permission.Value)
                    return PartialView("AccessDenied");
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

                return PartialView("error");
            }

        }

        #region Lưu lại vi pham vượt quá số ngày qui định
        public void LuuLaiSoNgayVuotQuaQuiDinh(tbl_NS_PhieuNghiPhep tblPhieuDeNghi)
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
                    viPham.soNgayRangBuoc = linqDM.tbl_DM_LoaiNghiPheps.Where(d => d.maLoaiNghiPhep == "YEARLEAVE" || d.maLoaiNghiPhep == "WEDLEAVE" || d.maLoaiNghiPhep == "UNPAIDLEAVE" || d.maLoaiNghiPhep == "OTHERLEAVE" || d.maLoaiNghiPhep == "FUNERALLEAVE" || d.maLoaiNghiPhep == "PhepCuoi2" || d.maLoaiNghiPhep == "BIRTHCHILLEAVE" || d.maLoaiNghiPhep == "ANTENARALLEAVE").Select(d => d.soNgayRangBuoc).FirstOrDefault() ?? 0;
                    viPham.ngayBatDau = tblPhieuDeNghi.ngayBatDau;
                    viPham.ngayLap = tblPhieuDeNghi.ngaylap;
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
