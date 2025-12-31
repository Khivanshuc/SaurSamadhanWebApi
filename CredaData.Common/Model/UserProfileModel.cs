namespace CredaData.Common.Model
{
    public class UserProfileModel
    {
        public long Id { get; set; } // bigint
        public string UserName { get; set; } // varchar(100)
        public string Email { get; set; } // varchar(100)
        public string MobileNumber { get; set; } // varchar(100)
        public string Gender { get; set; } // varchar(45)
        public string RoleName { get; set; } // varchar(255)
        public string DistrictName { get; set; } // varchar(100)
        public string BlockName { get; set; } // bigint
    }
}
