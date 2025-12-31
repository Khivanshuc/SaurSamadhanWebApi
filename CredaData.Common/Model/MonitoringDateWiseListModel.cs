namespace CredaData.Common.Model
{
    public class MonitoringDateWiseListModel
    {
        public long Id { get; set; }
        public long SNo { get; set; }
        public long ProjectId { get; set; }
        public long ProjectFormId { get; set; }
        public string ProjectName { get; set; }
        public string SIName { get; set; }
        public string InspectedBy {  get; set; }
        public DateTime? InspectionDate { get; set; }
        public string WorkingStatus { get; set; }
        public string DistrictName { get; set; }
        public string BlockName { get; set; }
        public string VillageName { get; set; }
        public string SiteName { get; set; }
        public string FaultRemark {  get; set; }
        public string AssignedTo { get; set; }
        public long DayPassed {  get; set; }
        
    }
}
