using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using BatDongSan.Models.DanhMuc;

namespace BatDongSan.Helper.Utils
{
    public static class TreePhongBans
    {
        private static StringBuilder buildTree = null;
        private static IList<tbl_DM_PhongBan> _departments = null;

        private static List<tbl_DM_LoaiCongViecCongNhat> _ytChiPhiss = null;
        private static List<string> listChiPhiAdd = new List<string>();
        private static LinqDanhMucDataContext linqDM = new LinqDanhMucDataContext();
        #region Build tree department
        public static StringBuilder BuildTreeDepartment(IList<tbl_DM_PhongBan> departments)
        {
            _departments = departments;
            var parent = _departments.Where(d => string.IsNullOrEmpty(d.maCha)).OrderBy(d => d.soThuTu).ToList();
            buildTree = new StringBuilder();
            buildTree.Append("<ul class=\"navigation1\"  id='navigation1'>");
            // lay con cap 1                
            foreach (var item in parent)
            {
                //lay all con cua cha dau tien
                var child = _departments.Where(k => k.maCha == item.maPhongBan).OrderBy(d => d.soThuTu);

                if (child.Count() > 0)
                {
                    //buildTree.Append("<li><a style=\"font-weight:bold\" alt=\"" + item.departmentId + "\" href=\"javascript:void(0);\">" + item.departmentName + "</a>");
                    buildTree.Append("<li><a class=\"hvr-underline-from-center\" style=\"font-weight:bold\" flag=\"false\" alt=\"" + item.maPhongBan + "\" href=\"javascript:void(0);\">" + item.tenPhongBan + "</a>");

                    GetChildRecursive(child.ToList(), item.maPhongBan);
                }
                else
                {
                    buildTree.Append("<li><a class=\"hvr-underline-from-center\" style=\"font-weight:bold\" flag=\"true\" alt=\"" + item.maPhongBan + "\" href=\"javascript:void(0);\">" + item.tenPhongBan + "</a>");
                }

                buildTree.Append("</li>");
            }
            buildTree.Append("</ul>");
            return buildTree;
        }

        private static void GetChildRecursive(IList<tbl_DM_PhongBan> child, string p)
        {
            buildTree.Append("<ul>");
            foreach (var item in child)
            {
                var child1 = _departments.Where(d => d.maCha == item.maPhongBan).OrderBy(d => d.soThuTu);
                if (child1.Count() > 0)
                {
                    buildTree.Append("<li><a class=\"hvr-underline-from-center\" style=\"font-weight:bold\" href=\"javascript:void(0);\" flag=\"false\" alt=\"" + item.maPhongBan + "\">" + item.tenPhongBan + "</a>");
                    GetChildRecursive(child1.ToList(), item.maPhongBan);
                }
                else
                {
                    buildTree.Append("<li><a class=\"hvr-underline-from-center\" href=\"javascript:void(0);\" flag=\"true\" alt=\"" + item.maPhongBan + "\">" + item.tenPhongBan + "</a>");
                }

                buildTree.Append("</li>");

            }
            buildTree.Append("</ul>");
        }
        #endregion

        #region Cây danh sách công việc công nhật
        public static StringBuilder BuildTreeCongViecCN(List<tbl_DM_LoaiCongViecCongNhat> ytChiPhis)
        {
            _ytChiPhiss = ytChiPhis;
            var parent = _ytChiPhiss.ToList();

            buildTree = new StringBuilder();
            // lay con cap 1                
            foreach (var item in parent)
            {
                if (!listChiPhiAdd.Contains(item.MaLoaiCongViec))
                {
                    listChiPhiAdd.Add(item.MaLoaiCongViec);
                    var child = linqDM.tbl_DM_LoaiCongViecCongNhats.Where(k => k.MaLoaiCha.Replace(".", "_") == item.MaLoaiCongViec.Replace(".", "_")).ToList();
                    if (child.Count() > 0)
                    {
                        int padding = 0;
                        int cap = 1;
                        buildTree.Append("<tr class='cap1' id='node-" + item.MaLoaiCongViec.Replace(".", "_") + "'>");
                        buildTree.Append("<td>" + item.MaLoaiCongViec + "</td>");
                        buildTree.Append("<td>" + item.TenLoaiCongViec + "</td>");
                        buildTree.Append("<td>" + item.GhiChu + "</td>");
                        buildTree.Append("<td><div class='btn-button'><a class='btn-edit' alt='" + item.MaLoaiCongViec.Replace(".", "_") + "'><i class='fa fa-pencil'></i></a></div></td>");
                        buildTree.Append("</tr>");
                        GetChildYeuToChiPhi(child.ToList(), padding, cap);
                    }
                    else
                    {
                        buildTree.Append("<tr class='cap1' id='node-" + item.MaLoaiCongViec.Replace(".", "_") + "'>");
                        buildTree.Append("<td>" + item.MaLoaiCongViec + "</td>");
                        buildTree.Append("<td>" + item.TenLoaiCongViec + "</td>");
                        buildTree.Append("<td>" + item.GhiChu + "</td>");
                        buildTree.Append("<td><div class='btn-button'><a class='btn-edit' alt='" + item.MaLoaiCongViec.Replace(".", "_") + "'><i class='fa fa-pencil'></i></a><a class='btn-delete' alt='" + item.MaLoaiCongViec.Replace(".", "_") + "'><i class='fa fa-trash'></i></a></div></td>");
                        buildTree.Append("</tr>");
                    }
                }
            }
            listChiPhiAdd = new List<string>();
            return buildTree;
        }

        private static void GetChildYeuToChiPhi(List<tbl_DM_LoaiCongViecCongNhat> child, int padding, int cap)
        {

            padding += 15;
            cap += 1;
            foreach (var item in child)
            {
                if (!listChiPhiAdd.Contains(item.MaLoaiCongViec))
                {
                    listChiPhiAdd.Add(item.MaLoaiCongViec);
                    var child1 = linqDM.tbl_DM_LoaiCongViecCongNhats.Where(k => k.MaLoaiCha.Replace(".", "_") == item.MaLoaiCongViec.Replace(".", "_")).ToList();
                    //_ytChiPhis.Where(d => d.maChiPhiCha == item.maChiPhi);
                    if (child1.Count() > 0)
                    {
                        buildTree.Append("<tr class='cap" + cap + " child-of-node-" + item.MaLoaiCha.Replace(".", "_") + "' id='node-" + item.MaLoaiCongViec.Replace(".", "_") + "'>");
                        buildTree.Append("<td style='padding-left:" + padding + "px'>" + item.MaLoaiCongViec + "</td>");
                        buildTree.Append("<td style='padding-left:" + padding + "px'>" + item.TenLoaiCongViec + "</td>");
                        buildTree.Append("<td>" + item.GhiChu + "</td>");
                        buildTree.Append("<td><div class='btn-button'><a class='btn-edit' alt='" + item.MaLoaiCongViec.Replace(".", "_") + "'><i class='fa fa-pencil'></i></a></div></td>");
                        buildTree.Append("</tr>");
                        GetChildYeuToChiPhi(child1.ToList(), padding, cap);
                    }
                    else
                    {
                        buildTree.Append("<tr class='cap" + cap + " child-of-node-" + item.MaLoaiCha.Replace(".", "_") + "' id='node-" + item.MaLoaiCongViec.Replace(".", "_") + "'>");
                        buildTree.Append("<td style='padding-left:" + padding + "px'>" + item.MaLoaiCongViec + "</td>");
                        buildTree.Append("<td style='padding-left:" + padding + "px'>" + item.TenLoaiCongViec + "</td>");
                        buildTree.Append("<td>" + item.GhiChu + "</td>");
                        buildTree.Append("<td><div class='btn-button'><a class='btn-edit' alt='" + item.MaLoaiCongViec.Replace(".", "_") + "'><i class='fa fa-pencil'></i></a><a class='btn-delete' alt='" + item.MaLoaiCongViec.Replace(".", "_") + "'><i class='fa fa-trash'></i></a></div></td>");
                        buildTree.Append("</tr>");
                    }
                }
            }
        }
        #endregion
    }


    public static class TreePhongBanAjax
    {
        private static StringBuilder buildTree = null;
        private static IList<tbl_DM_PhongBan> _departments = null;

        #region Build tree department
        public static StringBuilder BuildTreeDepartment(IList<tbl_DM_PhongBan> departments)
        {
            _departments = departments;
            var parent = _departments.Where(d => string.IsNullOrEmpty(d.maCha)).ToList();
            buildTree = new StringBuilder();
            buildTree.Append("<ul class='navigation1' id='navigation1' style='width: 100%; min-width: 500px; display: block'>");
            // lay con cap 1                
            foreach (var item in parent)
            {
                //lay all con cua cha dau tien
                var child = _departments.Where(k => k.maCha == item.maPhongBan);

                if (child.Count() > 0)
                {
                    //buildTree.Append("<li><a style=\"font-weight:bold\" alt=\"" + item.departmentId + "\" href=\"javascript:void(0);\">" + item.departmentName + "</a>");
                    buildTree.Append("<li role='presentation'><a  class=\"hvr-underline-from-center\"  data-ajax='true' data-ajax-begin='beginPaging' data-ajax-failure='failurePaging' data-ajax-mode='replace' data-ajax-success='successPaging' data-ajax-update='#content' style='font-weight:bold' id='" + item.maPhongBan + "' href='/NhanVien?maPhongBan=" + item.maPhongBan + "'>" + item.tenPhongBan + "</a>");

                    GetChildRecursive(child.ToList(), item.maPhongBan);
                }
                else
                {
                    buildTree.Append("<li role='presentation'><a  class=\"hvr-underline-from-center\" data-ajax='true' data-ajax-begin='beginPaging' data-ajax-failure='failurePaging' data-ajax-mode='replace' data-ajax-success='successPaging' data-ajax-update='#content' style='font-weight:bold' id='" + item.maPhongBan + "' href='/NhanVien?maPhongBan=" + item.maPhongBan + "'>" + item.tenPhongBan + "</a>");
                }

                buildTree.Append("</li>");
            }
            buildTree.Append("</ul>");
            return buildTree;
        }

        private static void GetChildRecursive(IList<tbl_DM_PhongBan> child, string p)
        {
            buildTree.Append("<ul>");
            foreach (var item in child)
            {
                var child1 = _departments.Where(d => d.maCha == item.maPhongBan);
                if (child1.Count() > 0)
                {
                    buildTree.Append("<li role='presentation'><a  class=\"hvr-underline-from-center\" data-ajax='true' data-ajax-begin='beginPaging' data-ajax-failure='failurePaging' data-ajax-mode='replace' data-ajax-success='successPaging' data-ajax-update='#content' style='font-weight:bold' id='" + item.maPhongBan + "' href='/NhanVien?maPhongBan=" + item.maPhongBan + "'>" + item.tenPhongBan + "</a>");
                    GetChildRecursive(child1.ToList(), item.maPhongBan);
                }
                else
                {
                    buildTree.Append("<li role='presentation'><a  class=\"hvr-underline-from-center\" data-ajax='true' data-ajax-begin='beginPaging' data-ajax-failure='failurePaging' data-ajax-mode='replace' data-ajax-success='successPaging' data-ajax-update='#content' id='" + item.maPhongBan + "' href='/NhanVien?maPhongBan=" + item.maPhongBan + "'>" + item.tenPhongBan + "</a>");
                }

                buildTree.Append("</li>");

            }
            buildTree.Append("</ul>");
        }
        #endregion
    }

    public static class TreePhongBanStyle
    {
        private static StringBuilder buildTree = null;
        private static IList<tbl_DM_PhongBan> _departments = null;

        #region Build tree department
        public static StringBuilder BuildTreeDepartment(IList<tbl_DM_PhongBan> departments)
        {
            _departments = departments;
            var parent = _departments.Where(d => string.IsNullOrEmpty(d.maCha)).ToList();
            buildTree = new StringBuilder();
            buildTree.Append("<ul class='navigation1' id='navigation1' style='width: 100%; min-width: 500px; display: block'>");
            // lay con cap 1                
            foreach (var item in parent)
            {
                //lay all con cua cha dau tien
                var child = _departments.Where(k => k.maCha == item.maPhongBan);

                if (child.Count() > 0)
                {
                    //buildTree.Append("<li><a style=\"font-weight:bold\" alt=\"" + item.departmentId + "\" href=\"javascript:void(0);\">" + item.departmentName + "</a>");
                    buildTree.Append("<li role='presentation'><a  class=\"hvr-underline-from-center\" style='font-weight:bold' id='" + item.maPhongBan + "' href='javascript:void(0)'>" + item.tenPhongBan + "</a>");

                    GetChildRecursive(child.ToList(), item.maPhongBan);
                }
                else
                {
                    buildTree.Append("<li role='presentation'><a  class=\"hvr-underline-from-center\" style='font-weight:bold' id='" + item.maPhongBan + "' href='javascript:void(0)'>" + item.tenPhongBan + "</a>");
                }

                buildTree.Append("</li>");
            }
            buildTree.Append("</ul>");
            return buildTree;
        }

        private static void GetChildRecursive(IList<tbl_DM_PhongBan> child, string p)
        {
            buildTree.Append("<ul>");
            foreach (var item in child)
            {
                var child1 = _departments.Where(d => d.maCha == item.maPhongBan);
                if (child1.Count() > 0)
                {
                    buildTree.Append("<li role='presentation'><a  class=\"hvr-underline-from-center\" style='font-weight:bold' id='" + item.maPhongBan + "' href='javascript:void(0)'>" + item.tenPhongBan + "</a>");
                    GetChildRecursive(child1.ToList(), item.maPhongBan);
                }
                else
                {
                    buildTree.Append("<li role='presentation'><a  class=\"hvr-underline-from-center\" id='" + item.maPhongBan + "' href='javascript:void(0)'>" + item.tenPhongBan + "</a>");
                }

                buildTree.Append("</li>");

            }
            buildTree.Append("</ul>");
        }
        #endregion
    }

    #region Hiện thị cây đệ quy cha con nhân sự tính khối lượng

    public static class TreeNhanSuTinhKhoiLuong
    {
        private static StringBuilder buildTree = null;
        private static IList<tbl_NS_KhoiTinhLuong> _departments = null;

        #region Build tree department
        public static StringBuilder BuildTreeDepartment(IList<tbl_NS_KhoiTinhLuong> departments)
        {
            _departments = departments;
            var parent = _departments.Where(d => string.IsNullOrEmpty(d.maCha)).ToList();
            buildTree = new StringBuilder();
            buildTree.Append("<ul class='navigation1KTL' id='navigation1KTL' style='width: 100%; min-width: 500px; display: block'>");
            // lay con cap 1                
            foreach (var item in parent)
            {
                //lay all con cua cha dau tien
                var child = _departments.Where(k => k.maCha == item.maKhoiTinhLuong);

                if (child.Count() > 0)
                {
                    //buildTree.Append("<li><a style=\"font-weight:bold\" alt=\"" + item.departmentId + "\" href=\"javascript:void(0);\">" + item.departmentName + "</a>");
                    buildTree.Append("<li role='presentation'><a  class=\"hvr-underline-from-center\" style='font-weight:bold' id='" + item.maKhoiTinhLuong + "' href='javascript:void(0)'>" + item.tenKhoiTinhLuong + "</a>");

                    GetChildRecursive(child.ToList(), item.maKhoiTinhLuong);
                }
                else
                {
                    buildTree.Append("<li role='presentation'><a  class=\"hvr-underline-from-center\" style='font-weight:bold' id='" + item.maKhoiTinhLuong + "' href='javascript:void(0)'>" + item.tenKhoiTinhLuong + "</a>");
                }

                buildTree.Append("</li>");
            }
            buildTree.Append("</ul>");
            return buildTree;
        }

        private static void GetChildRecursive(IList<tbl_NS_KhoiTinhLuong> child, string p)
        {
            buildTree.Append("<ul>");
            foreach (var item in child)
            {
                var child1 = _departments.Where(d => d.maCha == item.maKhoiTinhLuong);
                if (child1.Count() > 0)
                {
                    buildTree.Append("<li role='presentation'><a  class=\"hvr-underline-from-center\" style='font-weight:bold' id='" + item.maKhoiTinhLuong + "' href='javascript:void(0)'>" + item.tenKhoiTinhLuong + "</a>");
                    GetChildRecursive(child1.ToList(), item.maKhoiTinhLuong);
                }
                else
                {
                    buildTree.Append("<li role='presentation'><a  class=\"hvr-underline-from-center\" id='" + item.maKhoiTinhLuong + "' href='javascript:void(0)'>" + item.tenKhoiTinhLuong + "</a>");
                }

                buildTree.Append("</li>");

            }
            buildTree.Append("</ul>");
        }

        public static StringBuilder BuildCbbDepartment(IList<tbl_NS_KhoiTinhLuong> departments, string selected)
        {
            _departments = departments;
            var parent = _departments.Where(d => string.IsNullOrEmpty(d.maCha)).ToList();
            buildTree = new StringBuilder();
            string line = "";
            buildTree.Append("<select class='form-control' id='maBoPhanTinhLuong' name='maBoPhanTinhLuong' required='required'>");
            // lay con cap 1                
            foreach (var item in parent)
            {
                //lay all con cua cha dau tien
                var child = _departments.Where(k => k.maCha == item.maKhoiTinhLuong);

                if (child.Count() > 0)
                {
                    //buildTree.Append("<li><a style=\"font-weight:bold\" alt=\"" + item.departmentId + "\" href=\"javascript:void(0);\">" + item.departmentName + "</a>");
                    buildTree.Append("<option " + (selected == item.maKhoiTinhLuong ? "selected" : "") + " value='" + item.maKhoiTinhLuong + "'>" + item.tenKhoiTinhLuong + "</option>");

                    GetChildCBBRecursive(child.ToList(), item.maKhoiTinhLuong, line, selected);
                }
                else
                {
                    buildTree.Append("<option " + (selected == item.maKhoiTinhLuong ? "selected" : "") + " value='" + item.maKhoiTinhLuong + "'>" + item.tenKhoiTinhLuong + "</option>");
                }
            }
            buildTree.Append("</select>");
            return buildTree;
        }

        private static void GetChildCBBRecursive(IList<tbl_NS_KhoiTinhLuong> child, string p, string line, string selected)
        {
            line += "-- ";
            foreach (var item in child)
            {
                var child1 = _departments.Where(d => d.maCha == item.maKhoiTinhLuong);
                if (child1.Count() > 0)
                {
                    buildTree.Append("<option  " + (selected == item.maKhoiTinhLuong ? "selected" : "") + " value='" + item.maKhoiTinhLuong + "'>" + line + item.tenKhoiTinhLuong + "</option>");
                    GetChildCBBRecursive(child1.ToList(), item.maKhoiTinhLuong, line, selected);
                }
                else
                {
                    buildTree.Append("<option " + (selected == item.maKhoiTinhLuong ? "selected" : "") + "  value='" + item.maKhoiTinhLuong + "'>" + line + item.tenKhoiTinhLuong + "</option>");
                }
            }
        }

        #endregion

    }

    #endregion
}