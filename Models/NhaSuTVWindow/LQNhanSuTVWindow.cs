namespace BatDongSan.Models.NhaSuTVWindow
{
    partial class LQNhanSuTVWindowDataContext
    {
        public LQNhanSuTVWindowDataContext()
            : base(global::System.Configuration.ConfigurationManager.ConnectionStrings["HRTVWindowConnectionString"].ToString(), mappingSource)
        {
            OnCreated();
            this.CommandTimeout = 3600;
        }
    }
}
