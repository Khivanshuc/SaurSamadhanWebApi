namespace CredaData.Common.Model
{
    public class UserModel
    {
        public long Id { get; set; }
        public int UserId { get; set; }
        public string UserName { get; set; }
        public string Email { get; set; }
        public string MobileNumber { get; set; }
        public long? RoleId { get; set; }
        public long? DistrictId { get; set; }
        public string DistrictName { get; set; }
        public long? BlockId { get; set; }
        public string BlockName { get; set; }
    }
}
