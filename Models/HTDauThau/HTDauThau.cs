namespace BatDongSan.Models.HTDauThau
{
    partial class HTDauThauDataContext
    {
        public HTDauThauDataContext()
            : base(global::System.Configuration.ConfigurationManager.ConnectionStrings["HT_DauThauConnectionString"].ToString(), mappingSource)
        {
            OnCreated();
            this.CommandTimeout = 3600;
        }
    }
}
