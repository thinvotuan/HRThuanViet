namespace BatDongSan.Models.NhanSuTVA
{
    partial class NhanSuTVADataContext
    {
        public NhanSuTVADataContext()
            : base(global::System.Configuration.ConfigurationManager.ConnectionStrings["NhanSuTVAConnectionString"].ToString(), mappingSource)
        {
            OnCreated();
            this.CommandTimeout = 3600;
        }
    }
}
