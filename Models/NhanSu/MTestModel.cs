using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace BatDongSan.Models.NhanSu
{
    public class MTestModel
    {
        public string maNhanVien { get; set; }

        public string tenNhanVien { get; set; }

        public string chucDanh { get; set; }
        public IList<Sys_FileDinhKem> sysFiles { get; set; }
        public IList<tbl_NS_HopDongLaoDong> hopDongs { get; set; }
        public tbl_NS_HopDongLaoDong hopDong { get; set; }
        public IList<mHopDong> mhopDongs { get; set; }
        public mHopDong fistHopDong { get; set; }
        public IList<tbl_NS_NhanVien> nhanViens { get; set; }

        public IList<nhanVienUser> nhanVienUsers { get; set; }
        public IList<MTestModel> mChinhNos { get; set; }
        public string tenBien { get; set; }
    }
    public class mHopDong {

        public decimal? luongHopDong { get; set; }

        public int? maQuiTrinhDuyet { get; set; }
    }
    public class NhanVienListModel{
       
    }
    public class nhanVienUser {

        public string userName { get; set; }
    }
    
}