using Microsoft.EntityFrameworkCore.Metadata;

namespace CredaData.Common.Model
{
    public class VwProjectWorkingCountModel
    {
        public long Id { get; set; }
        public long ProjectId { get; set; }
        public string ProjectName { get; set; }
        public long WorkingProjectCount { get; set; }
        public long NonWorkingProjectCount { get; set; }

    }

}
