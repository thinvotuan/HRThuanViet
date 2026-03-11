namespace BatDongSan.Models.NhanSuNewCity
{
    partial class HRNewCityDataContext
    {
        public HRNewCityDataContext()
            : base(global::System.Configuration.ConfigurationManager.ConnectionStrings["HRNewCityConnectionString"].ToString(), mappingSource)
        {
            OnCreated();
            this.CommandTimeout = 3600;
        }
    }
}
