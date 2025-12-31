namespace CredaData.Common.Model
{
    public class GrievanceCountModel
    {
        public long Id { get; set; }
        public int OpenGrievanceCount { get; set; }
        public int InProgressGrievanceCount { get; set; }
        public int VerifiedGrievanceCount { get; set; }
        public int ClosedGrievanceCount { get; set; }
        public int TotalGrievanceCount { get; set; }
    }

    public class AreaBasedGrievanceCountModel
    {
        public long Id { get; set; }
        public string AreaName { get; set; }
        public int? GrievanceCount { get; set; }
    }
    public class VwVillageWiseGrievanceModel
    {
        public long Id { get; set; }
        public string FaultRemark { get; set; }
    }
    public class VwTrackingGrievanceModel
    {
        public long Id { get; set; }
        public string FaultRemark { get; set; }
    }
}
