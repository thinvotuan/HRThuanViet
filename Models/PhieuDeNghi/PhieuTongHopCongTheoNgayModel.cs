using BatDongSan.Models.HeThong;
using BatDongSan.Models.NhanSu;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace BatDongSan.Models.PhieuDeNghi
{
    public class PhieuTongHopCongTheoNgayModel
    {
        public string MaPhieu { get; set; }

        public string MaNhanVien { get; set; }

        public string MaCongNhan { get; set; }

        public string TenCongNhan { get; set; }

        public string TenNhanVien { get; set; }

        public string MaCongTrinh { get; set; }

        public string TenCongTrinh { get; set; }

        public DateTime NgayLap { get; set; }

        public string GhiChu { get; set; }

        public int MaQuiTrinhDuyet { get; set; }

        public DateTime? NgayChamCong { get; set; }

        public DMNguoiDuyet Duyet { get; set; }

        public List<tbl_FileDinhKem> fileDinhKems { get; set; }

        public List<string> ChuoiNCC = new List<string>();

        public bool IsTinhLai { get; set; }

        public PhieuTongHopCongTheoNgayModel()
        {
            Duyet = new DMNguoiDuyet();
            fileDinhKems = new List<tbl_FileDinhKem>();
        }

    }

    public class GroupCongTrinh
    {
        public string MaCongTrinh { get; set; }

        public string TenCongTrinh { get; set; }

        public int LV { get; set; }

        public int TrangThai { get; set; }

        public string MaLoaiCha { get; set; }
    }

    public class GroupCongNhanChiTiet
    {
        public string MaCongNhan { get; set; }

        public string MaChamCong { get; set; }

        public string TenCongNhan { get; set; }

        public int SoLuongGroup { get; set; }

        public int SoLuongCongTrinh { get; set; }

        public bool BuCongDoDiChuyen { get; set; }

        public bool IsChamCongSai { get; set; }
    }

    public class GroupCongTrinhBL
    {
        public string MaCongNhan { get; set; }

        public string TenCongNhan { get; set; }

        public string MaCongTrinh { get; set; }

        public string TenCongTrinh { get; set; }

        public int SoLuongCongTrinh { get; set; }
    }

}