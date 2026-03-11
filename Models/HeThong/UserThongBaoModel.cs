using BatDongSan.Models.HeThong;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace BatDongSan.Models.HeThong
{

    public class UserThongBaoModel
    {


        public int id { get; set; }

        public string tenThongBao { get; set; }

        public int? trangThaiXem { get; set; }

        public bool hienThongBao { get; set; }

        public DateTime ngayHienThongBao { get; set; }

        public string maPhongBan { get; set; }

        public DateTime ngayAnThongBao { get; set; }
    }
}