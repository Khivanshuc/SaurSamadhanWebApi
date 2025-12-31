namespace CredaData.Common.Model
{
    public class VwAlreadyCompletedModel
    {
        public long Id { get; set; } // bigint
        public string District { get; set; }
        public string Block { get; set; }
        public string Village { get; set; }
        public string Site { get; set; } // bigint
        public string PlaceOrBeneficiaryId { get; set; } // string
        public string PlaceOrBeneficiaryName { get; set; } // string
        public string Project { get; set; } // bigint
        public string SIName { get; set; } // varchar(max)
        public bool IsSystemWorking { get; set; } // bit
        public string UpdatedBy { get; set; } // varchar(max)
        public DateTime UpdatedOn { get; set; } // datetime
    }
}
