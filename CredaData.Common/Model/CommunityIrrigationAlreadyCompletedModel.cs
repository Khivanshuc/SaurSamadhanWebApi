namespace CredaData.Common.Model
{
    public class CommunityIrrigationAlreadyCompletedModel
    {
        public long Id { get; set; }
        public long? UserId { get; set; }
        public long? DistrictId { get; set; }
        public long? BlockId { get; set; }
        public long? VillageId { get; set; }
        public long? SiteId { get; set; }
        public long? ProjectId { get; set; }
        public string GramPanchayat { get; set; }
        public string WaterSourceName { get; set; }
        public string ProjectArea { get; set; }
        public long? FarmerCount { get; set; }
        public int? SolarPumpCapacityinHP { get; set; }
        public int? SolarPumpCount { get; set; }
        public bool? PumpStatus { get; set; }
        public bool? ControllerStatus { get; set; }
        public string SolarModule { get; set; }
        public string LightningArresterStatus { get; set; }
        public string PipelineLength { get; set; }
        public string PipeLineStatusRemark { get; set; }
        public int? SafetyFencingLength { get; set; }
        public string FencingAndGateStatusRemark { get; set; }
        public string ControlRoomRemark { get; set; }
        public bool? IsSystemWorking { get; set; }
        public string OtherRemark { get; set; }
        public string GeoTag { get; set; }
        public byte[] SolarPumpImage { get; set; }
        public string SolarPumpImageType { get; set; }
        public byte[] ControlRoomImage { get; set; }
        public string ControlRoomImageType { get; set; }
        public byte[] SolarPanelImage { get; set; }
        public string SolarPanelImageType { get; set; }
        public byte[] FencingImage { get; set; }
        public string FencingImageType { get; set; }
        public byte[] PipeOutletImage { get; set; }
        public string PipeOutletImageType { get; set; }
        public string CreatedBy { get; set; }
        public DateTime? CreatedOn { get; set; }
        public string UpdatedBy { get; set; }
        public DateTime? UpdatedOn { get; set; }
        public bool? IsUploaded { get; set; }

    }
}
