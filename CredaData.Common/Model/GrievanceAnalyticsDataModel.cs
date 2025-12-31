namespace CredaData.Common.Model
{
    public class GrievanceAnalyticsDataModel
    {
        public long Id {  get; set; }
        public long DistrictId { get; set; }
        public string DistrictName { get; set; }
        public int TotalGrievances { get; set; }
        public int Pending { get; set; }
        public int Resolved { get; set; }
    }
}
