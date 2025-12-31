namespace CredaData.Common.Model
{
    public class WorkingProjectModel
    {
        public long Id { get; set; }
        public long SNO { get; set; }
        public long SIId { get; set; }
        public string SIName { get; set; }
        public string ProjectName { get; set; }
        public long IsWorkingCount { get; set; }
        public long IsNotWorkingCount { get; set; }
    }
    public class SIWiseProject
    {
        public long Id { get; set; }
        public long SNO { get; set; }
        public long ProjectId {  get; set; }
        public long ProjectFormId {  get; set; }
        public string ProjectName { get; set; }
        public DateTime? InspectionDate { get; set; }
        public DateTime? DueDate { get; set; }
        public string DuedateStatus {  get; set; }
        public string WorkingStatus { get; set; }

    }
    public class ProjectsModel
    {
        public long Id { get; set; }
        public long ProjectId { get; set; }
        public string ProjectName { get; set; }
        public long? ParentId { get; set; }
        public string CreatedBy { get; set; }
        public DateTime CreatedOn { get; set; }
        public string UpdatedBy { get; set; }
        public DateTime UpdatedOn { get; set; }
    }
    public class UnifiedProjectModel
    {
        public long SIId { get; set; }
        public string SIName { get; set; }
        public int DistrictId { get; set; }
        public string ProjectName { get; set; }
        public bool IsSystemWorking { get; set; }
    }
}
