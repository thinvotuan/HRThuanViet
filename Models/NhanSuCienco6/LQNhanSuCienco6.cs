namespace BatDongSan.Models.NhanSuCienco6
{
    partial class LQNhanSuCienco6DataContext
    {
        public LQNhanSuCienco6DataContext()
            : base(global::System.Configuration.ConfigurationManager.ConnectionStrings["HRCienco6ConnectionString"].ToString(), mappingSource)
        {
            OnCreated();
            this.CommandTimeout = 3600;
        }
    }
}
