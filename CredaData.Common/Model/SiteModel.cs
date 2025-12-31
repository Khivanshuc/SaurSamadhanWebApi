namespace CredaData.Common.Model
{
    public class SiteModel
    {
        public long Id { get; set; }
        public long? SiteId { get; set; }
        public string SiteName { get; set; }
        public long? DistrictId { get; set; }
        public long? BlockId { get; set; }
        public long? VillageId { get; set; }
        public string CreatedBy { get; set; }
        public DateTime? CreatedOn { get; set; }
        public string UpdatedBy { get; set; }
        public DateTime? UpdatedOn { get; set; }


    }
    public class VwSiteModel
    {
        public long Id { get; set; }
        public long SiteId { get; set; }
        public string SiteName { get; set; }
        public string BlockName { get; set; }
        public string DistrictName { get; set; }
        public string VillageName { get; set; }


    }
}
