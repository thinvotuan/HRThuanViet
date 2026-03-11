namespace BatDongSan.Models.NhanSuTVC
{
    partial class NhanSuTVCDataContext
    {
        public NhanSuTVCDataContext()
            : base(global::System.Configuration.ConfigurationManager.ConnectionStrings["NhanSuTVCConnectionString"].ToString(), mappingSource)
        {
            OnCreated();
            this.CommandTimeout = 3600;
        }
    }
}
