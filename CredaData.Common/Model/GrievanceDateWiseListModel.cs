namespace CredaData.Common.Model
{
    public class GrievanceDateWiseListModel
    {
        public long Id { get; set; }
        public long SNo { get; set; }
        public string ProjectName { get; set; }
        public string ApplicantNameandPlace {  get; set; }
        public string MobileNumber { get; set; }
        public DateTime? ComplaintDate { get; set; }
        public string FaultRemark {  get; set; }
        public string GrievanceStatus { get; set; }
        public string AssignedTo { get; set; }

        public long DayPassed {  get; set; }

        public string DistrictName { get; set; }
        public string BlockName { get; set; }
        public string VillageName { get; set; }
        public string SiteName { get; set; }
        
    }
}
