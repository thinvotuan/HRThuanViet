using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace BatDongSan.Models.DanhMuc
{
    public class PhanCaCongNhanModel
    {
        public string MaPhanCa { get; set; }

        public string TenPhanCa { get; set; }

        public string GhiChu { get; set; }

        public decimal TongGioLamViec { get; set; }

        public DateTime NgayLap { get; set; }

        public string NguoiLap { get; set; }

        public string TenNguoiLap { get; set; }

        public bool TinhNgayGioCong { get; set; }

        public bool ThuHai { get; set; }

        public bool ThuBa { get; set; }

        public bool ThuTu { get; set; }

        public bool ThuNam { get; set; }

        public bool ThuSau { get; set; }

        public bool ThuBay { get; set; }

        public bool ChuNhat { get; set; }

        public DateTime? NgayApDung { get; set; }

        public int LoaiPhanCa { get; set; }

    }
}