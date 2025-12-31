using Microsoft.EntityFrameworkCore.Metadata.Internal;

namespace CredaData.Common.Model
{
    public class VwGrievanceListModel
    {
        public long Id { get; set; }
        public string GrievanceStatus { get; set; }
        public string DistrictName { get; set; }
        public string BlockName { get; set; }
        public string ProjectName { get; set; }
        public string FaultRemark { get; set; }
        public string? AssignTo { get; set; }
        public bool? IsActive { get; set; }
        public string EntryType { get; set; }

    }
}
