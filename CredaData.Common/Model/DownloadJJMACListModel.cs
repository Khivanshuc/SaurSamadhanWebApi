using Microsoft.EntityFrameworkCore.Metadata;

namespace CredaData.Common.Model
{
    public class DownloadJJMACListModel
    {
        public long Id { get; set; } 
        public string UserName { get; set; } 
        public string District { get; set; }
        public string Block { get; set; }
        public string Village { get; set; }
        public string Site { get; set; }
        public string Project { get; set; } 
        public DateTime InspectionDate { get; set; } 
        public string SystemName { get; set; } 
        public string SIName { get; set; } 
        public string IsSystemWorking { get; set; } //--> Need to change it in String
        public string IsSystemWorkingRemark { get; set; } 
        public string IsPumpWorking { get; set; } //--> Need to change it in String
        public string IsControllerWorking { get; set; } //--> Need to change it in String
        public string SystemLayout { get; set; } 
        public string PanelMake { get; set; }
        public string IsPipelineWorking { get; set; } //--> Need to change it in String
        public string IsOHTWorking { get; set; } //--> Need to change it in String
        public string TotalDepth { get; set; } 
        public string SystemWorkingDuration { get; set; } 
        public string TechnicalFaultRemark { get; set; } 
        public string AnyOtherRemarks { get; set; } 
        public string ImageWithFunctionality { get; set; } 
        public string ImageWithCompleteSystem { get; set; } 
        public string ImageMangpatra { get; set; } 
        public string GeoTag { get; set; } 
        public string UpdatedBy { get; set; } 
        public DateTime UpdatedOn { get; set; } 
    }
}
