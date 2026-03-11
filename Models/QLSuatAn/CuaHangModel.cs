using BatDongSan.Models.QLSuatAn.LuuVet;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace BatDongSan.Models.QLSuatAn
{
    public class CuaHangModel
    {
        public tbl_SA_CuaHang tblSACuaHang = new tbl_SA_CuaHang();
        
    }

    public class CuaHang_CongChuan_SoSuatAnDapUng
    {
        public string MaCuaHang { get; set; }
        public int SoCongChuan { get; set; }
        public decimal SoSuatAnDapUng { get; set; }
    }

}