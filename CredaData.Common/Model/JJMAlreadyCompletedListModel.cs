namespace CredaData.Common.Model
{
    public class JJMAlreadyCompletedListModel
    {
        public long Id { get; set; }
        public long? UserId { get; set; }
        public long? DistrictId { get; set; }
        public long? BlockId { get; set; }
        public long? VillageId { get; set; }
        public long? SiteId { get; set; }
        public long? ProjectId { get; set; }
        public DateTime? InspectionDate { get; set; }
        public string SystemName { get; set; }
        public string SIName { get; set; }
        public bool? IsSystemWorking { get; set; }
        public string IsSystemWorkingRemark { get; set; }
        public bool? IsPumpWorking { get; set; }
        public bool? IsControllerWorking { get; set; }
        public string SystemLayout { get; set; }
        public string PanelMake { get; set; }
        public bool? IsPipelineWorking { get; set; }
        public bool? IsOHTWorking { get; set; }
        public string TotalDepth { get; set; }
        public string SystemWorkingDuration { get; set; }
        public string TechnicalFaultRemark { get; set; }
        public string AnyOtherRemarks { get; set; }
        public byte[] ImageWithFunctionality { get; set; }
        public string ImageWithFunctionalityType { get; set; }
        public byte[] ImageWithCompleteSystem { get; set; }
        public string ImageWithCompleteSystemType { get; set; }
        public byte[] ImageMangpatra { get; set; }
        public string ImageMangpatraType { get; set; }
        public string GeoTag { get; set; }
        public string UpdatedBy { get; set; }
        public DateTime? UpdatedOn { get; set; }
        public bool? IsUploaded { get; set; }


    }
}
