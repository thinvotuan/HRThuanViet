using BatDongSan.Models.HeThong;
using BatDongSan.Models.NhanSu;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace BatDongSan.Controllers.HeThong
{
    public class TestConController : ApplicationController
    {
        //
        // GET: /TestCon/
        IList<tbl_NS_NhanVien> nhanviens;
        tbl_NS_NhanVien nhanvien;
        LinqNhanSuDataContext linqNS = new LinqNhanSuDataContext();
        public ActionResult Index()
        {
            nhanviens = linqNS.tbl_NS_NhanViens.ToList();

            return View(nhanviens);
        }

        //
        // GET: /TestCon/Details/5

        public ActionResult Details(string maNhanVien)
        {
            nhanvien = new tbl_NS_NhanVien();
            nhanvien = linqNS.tbl_NS_NhanViens.Where(d => d.maNhanVien == maNhanVien).FirstOrDefault();
            return View(nhanvien);
        }
        public ActionResult GetDetails(string maNhanVien)
        {
            MTestModel Mtest = new MTestModel();
            Mtest = (from p in linqNS.tbl_NS_NhanViens
                     join q in linqNS.tbl_NS_NhanVienChucDanhs on p.maNhanVien equals q.maNhanVien
                     join pb in linqNS.GetTable<BatDongSan.Models.HeThong.Sys_ChucDanh>() on q.maChucDanh equals pb.MaChucDanh
                     where p.maNhanVien == maNhanVien
                     select new MTestModel
                     {
                         maNhanVien = p.maNhanVien,
                         tenNhanVien = p.ho + " " + p.ten,
                         chucDanh = pb.TenChucDanh
                     }).FirstOrDefault();


            Mtest.sysFiles = linqNS.Sys_FileDinhKems.Where(d => d.identification == maNhanVien).ToList();

            Mtest.mhopDongs = linqNS.tbl_NS_HopDongLaoDongs.Where(d => d.maNhanVien == maNhanVien)
                .Select(d => new mHopDong
                {
                    maQuiTrinhDuyet = d.maQuiTrinhDuyet
                }).ToList();
            Mtest.fistHopDong = linqNS.tbl_NS_HopDongLaoDongs.Where(d => d.maNhanVien == maNhanVien)
                .Select(d => new mHopDong
                {   maQuiTrinhDuyet = d.maQuiTrinhDuyet
                }).FirstOrDefault();
            //Mtest.maNhanVien = namNV.maNhanVien;
            //Mtest.tenNhanVien = namNV.tenNhanVien;
            //Mtest.chucDanh = namNV.chucDanh;
            return View(Mtest);
        }
        public ActionResult NhanVienPhongBan() {
            MTestModel Mtest = new MTestModel();
            var maPhongBans = linqNS.tbl_NS_NhanVienPhongBans.Select(d => d.maNhanVien).Distinct().ToList();
            Mtest.nhanViens = (from p in linqNS.tbl_NS_NhanViens
                               where maPhongBans.Contains(p.maNhanVien)
                               select p).ToList();
            return View(Mtest);
        
        }
        public ActionResult GetNVPB() {

            MTestModel mtest = new MTestModel();
            mtest.nhanVienUsers = (from p in linqNS.tbl_NS_NhanViens
                                   join q in linqNS.GetTable<Sys_User>() on p.maNhanVien equals q.manv into userNhanSu
                                   from un in userNhanSu.DefaultIfEmpty()
                                   
                                   select new nhanVienUser
                                   {
                                       userName = un.userName
                                   }
                                   ).ToList();
           
            return View(mtest);

        }

        //
        // GET: /TestCon/Create

        public ActionResult Create()
        {
            return View();
        }

        //
        // POST: /TestCon/Create

        [HttpPost]
        public ActionResult Create(FormCollection collection)
        {
            try
            {
                // TODO: Add insert logic here

                return RedirectToAction("Index");
            }
            catch
            {
                return View();
            }
        }

        //
        // GET: /TestCon/Edit/5

        public ActionResult Edit(int id)
        {
            return View();
        }

        //
        // POST: /TestCon/Edit/5

        [HttpPost]
        public ActionResult Edit(int id, FormCollection collection)
        {
            try
            {
                // TODO: Add update logic here

                return RedirectToAction("Index");
            }
            catch
            {
                return View();
            }
        }

        //
        // GET: /TestCon/Delete/5

        public ActionResult Delete(int id)
        {
            return View();
        }

        //
        // POST: /TestCon/Delete/5

        [HttpPost]
        public ActionResult Delete(int id, FormCollection collection)
        {
            try
            {
                // TODO: Add delete logic here

                return RedirectToAction("Index");
            }
            catch
            {
                return View();
            }
        }
    }
}
