namespace CredaData.Common.Model
{
    public class ComplaintRegistrationModel
    {
        public long Id { get; set; }
        public string ComplaintNumber { get; set; }
        public long? UserId { get; set; }
        public long? DistrictId { get; set; }
        public long? BlockId { get; set; }
        public long? VillageId { get; set; }
        public long? SiteId { get; set; }
        public bool? ComplaintStatus { get; set; }
        public DateTime? ComplaintDate { get; set; }
        public string ComplaintRemark { get; set; }
        public string CreatedBy { get; set; }
        public DateTime? CreatedOn { get; set; }
        public string UpdatedBy { get; set; }
        public DateTime? UpdatedOn { get; set; }
    }
}








        