namespace CredaData.Common.Model
{
    public class UserActivityModel
    {
        public long Id { get; set; }
        public string ProjectName { get; set; }
        public long ActiveUserCount {  get; set; }
        public long NotActiveUserCount {  get; set; }
        public long DsitrictwiseUsercount { get; set; }
    }
}
