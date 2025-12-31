namespace CredaData.Common.Model
{
    public class VwFaultProjectModel
    {
        public long Id { get; set; }
        public DateTime ComplaintDate { get; set; }
        public string Phase { get; set; }
        public string Type { get; set; }
        public string Gram { get; set; }
        public string CapacityOrType { get; set; }
        public string RegID { get; set; }
        public string AllSI { get; set; }
        public string BeneficiaryOrSiteName { get; set; }
        public string Block { get; set; }
        public string Remark { get; set; }
    }
    public class VwFaultDetailModel
    {
        public long Id { get; set; }
        public DateTime ComplaintDate { get; set; }
        public string Phase { get; set; }
        public string Type { get; set; }
        public string Gram { get; set; }
        public string CapacityOrType { get; set; }
        public string RegID { get; set; }
        public string AllSI { get; set; }
        public string BeneficiaryOrSiteName { get; set; }
        public string Block { get; set; }
        public string Remark { get; set; }
        public string FaultImageGeoTag { get; set; }
        public string FaultImageType { get; set; }
        public string FaultImageBase64 { get; set; }
    }
}
