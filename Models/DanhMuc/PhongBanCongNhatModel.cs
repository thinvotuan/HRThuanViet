using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace BatDongSan.Models.DanhMuc
{
    public class PhongBanCongNhatModel
    {
        public string MaPhongBan { get; set; }
        public string TenPhongBan { get; set; }
        public string MaNhanVien { get; set; }
        public string TenNhanVien { get; set; }
        public DateTime NgayLap { get; set; }
        public bool IsSuDung { get; set; }
        public bool IsDell { get; set; }
    }

    public class ListPhongBanCongNhat
    {
        public string MaPhongBan { get; set; }

        public string TenPhongBan { get; set; }

        public string MaCongNhat { get; set; }

        public string TenCongNhat { get; set; }

        public string MaChamCong { get; set; }

        public string CMND { get; set; }
    }

    public class ListPhongBanCongNhatTinhCong
    {
        public string MaPhongBan { get; set; }

        public string TenPhongBan { get; set; }

        public string MaNhanVien { get; set; }

        public string TenNhanVien { get; set; }

        public bool IsTinhCong { get; set; }

        public bool IsTinhLuong { get; set; }
    }

    public class ListPhongBanMayChamCong
    {
        public string MaPhongBan { get; set; }

        public string TenPhongBan { get; set; }

        public string MaMayChamCong { get; set; }

        public string TenMayChamCong { get; set; }

        public string GhiChu { get; set; }

        public string MaLoaiMay { get; set; }

        public string TenLoaiMay { get; set; }
    }

    public class ListPhongBanPhanCa
    {

        public string MaPhongBan { get; set; }

        public string MaPhanCa { get; set; }

        public string TenPhanCa { get; set; }

        public DateTime? NgayApDung { get; set; }

        public bool? IsActive { get; set; }
    }
}