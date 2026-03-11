using BatDongSan.Models.HeThong;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace BatDongSan.Models.PhieuDeNghi
{
    public class BangLuongCongNhanXayDungModel
    {
         public string MaPhieu { get; set; }

        public string MaNhanVien { get; set; }

        public string TenNhanVien { get; set; }

        public string MaCongTrinh { get; set; }

        public string TenCongTrinh { get; set; }

        public DateTime NgayLap { get; set; }

        public string GhiChu { get; set; }

        public int MaQuiTrinhDuyet { get; set; }

        public DateTime? NgayBatDauTinh { get; set; }

        public DateTime? NgayKetThucTinh { get; set; }

        public DMNguoiDuyet Duyet { get; set; }

        public int Thang { get; set; }

        public int Nam { get; set; }

        public string MaKyTinhLuong { get; set; }

        public string TenKyTinhLuong { get; set; }

        public int TuNgay { get; set; }

        public int DenNgay { get; set; }

        public BangLuongCongNhanXayDungModel()
        {
            Duyet = new DMNguoiDuyet();            
        }
    }
}