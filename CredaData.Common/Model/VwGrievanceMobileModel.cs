using Microsoft.EntityFrameworkCore.Metadata;

namespace CredaData.Common.Model
{
    public class VwGrievanceMobileModel
    {
        public long Id { get; set; }
        public long DistrictId { get; set; }
        public string DistrictName { get; set; }
        public long BlockId { get; set; }
        public string BlockName { get; set; }
        public string VillageName { get; set; }
        public string Region { get; set; }
        public string Area { get; set; }
        public string SiteName { get; set; }
        public string UserName { get; set; }
        public string ProjectName { get; set; }
        public string FaultRemark { get; set; }
        public byte[] FaultImage { get; set; }
        public string FaultImageGeoTag { get; set; }
        public string MobileNumber { get; set; }
        public DateTime? CreatedOn { get; set; }
        public string GrievanceStatus { get; set; }
        public string Severity { get; set; }
        public string? SIName { get; set; }
        public string? AssignTo { get; set; }
        public string AdminComment { get; set; }
        public DateTime? OpenDate { get; set; }
        public byte[] MobilePhoto { get; set; }
        public string MobilePhotoGeoTag { get; set; }
        public string VerifyComment { get; set; }
        public DateTime? VerifyDate { get; set; }
        public byte[] CertificatePhoto { get; set; }
        public DateTime? CloseDate { get; set; }
        public bool? IsActive { get; set; }
        public string IsSystemWorking { get; set; }
        public string NotWorkingStatus { get; set; }
        public long DaysForResolve { get; set; }
        public bool IsClosedByDO { get; set; }
        public string DORemark { get; set; }
        public bool IsClosedByZO { get; set; }
        public string ZORemark { get; set; }
        public bool IsClosedByHO { get; set; }
        public string HORemark { get; set; }
        public bool IsAssign { get; set; }
        public string ApplicantName { get; set; }
        public string SIWorkingStatus { get; set; }
        public string RemarkDuringInspection { get; set; }

    }
}
