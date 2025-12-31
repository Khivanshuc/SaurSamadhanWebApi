namespace CredaData.Common.Model
{
    public class InspectionInProgessModel
    {
        public long Id { get; set; }
        public long? SiteId { get; set; }
        public long? ProjectId { get; set; }
        public long? StageId { get; set; }
        public bool? IsComplete { get; set; }
        public bool? IsFaulty { get; set; }
        public string Remarks { get; set; }
        public string GeoTag { get; set; }
        public byte[] GeoTagImage { get; set; }
        public string GeoTagImageType { get; set; }
        public bool? IsUploaded { get; set; }
        public long? InspectedBy { get; set; }
        public DateTime? InspectedOn { get; set; }
        public string UpdatedBy { get; set; }
        public DateTime? UpdatedOn { get; set; }
        public long? DistrictId { get; set; }
        public long? BlockId { get; set; }
        public long? VillageId { get; set; }

    }
    public class VwInspectionInProgessModel
    {
        public long Id { get; set; }
        public string DistrictName { get; set; }
        public string BlockName { get; set; }
        public string VillageName { get; set; }
        public string SiteName { get; set; }
        public string ProjectName { get; set; }
        public string StageName { get; set; }
        public bool IsComplete { get; set; }
        public bool IsFaulty { get; set; }
        public string Remarks { get; set; }
        public string GeoTag { get; set; }
        public byte[] GeoTagImage { get; set; }
        public string GeoTagImageType { get; set; }
        public DateTime InspectedOn { get; set; }
        public string UpdatedBy { get; set; }
        public DateTime UpdatedOn { get; set; }
       
    }

}
