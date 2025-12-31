using BSPL.Common;

namespace CredaData.Common
{
    public class UserToken
    {
        public long UserId { get; set; }
        public string MobileNumber { get; set; }
        public long Role { get; set; }
        public string DeviceId { get; set; }

        public static UserToken Parse(string token)
        {
            var decodedToken = token.Base64Decode();
            var parts = decodedToken.Split(',');
            return new UserToken
            {
                UserId = int.Parse(parts[0]),
                MobileNumber = parts[3],
                Role = parts[4].Parse(0),
                DeviceId = parts[5]
            };
        }

        public override string ToString()
        {
            return $"{UserId},{MobileNumber},{Role},{DeviceId}".Base64Encode();
        }
    }

    public static class UserTokenEx
    {
        public static bool IsInRole(this UserToken token, params long[] roles)
        {
            return roles.Contains(token.Role);
        }
    }
    public class MobileLoginModel
    {
        public long Id { get; set; }
        public string DeviceUniqueKey { get; set; }
        public string MobileNumber { get; set; }
        public string Otp { get; set; }
    }

    public static class UserProfileModelEx
    {
        public const string Superadmin = "Superadmin";
        public const string Admin = "Admin";
        public const string User = "User";
        public const string DistrictPramukh = "DistrictPramukh";
        public const string MandalPramukh = "MandalPramukh";
        public const string ShaktiKendraPramukh = "ShaktiKendraPramukh";
        public const string Pramukh = "Pramukh";
        public const string Karyakarta = "Karyakarta";
        public const string TenPannaPramukh = "TenPannaPramukh";
        public const string PannaPramukh = "PannaPramukh";
        public const string Unknown = "Unknown";

        public const string Desig_Superadmin = "Superadmin";
        public const string Desig_Admin = "Admin";
        public const string Desig_User = "User";
        public const string Desig_DistrictPramukh = "District Pramukh";
        public const string Desig_MandalPramukh = "Mandal Pramukh";
        public const string Desig_ShaktiKendraPramukh = "Shakti Kendra Pramukh";
        public const string Desig_Pramukh = "Pramukh";
        public const string Desig_Karyakarta = "Karyakarta";
        public const string Desig_TenPannaPramukh = "Sah Pramukh";
        public const string Desig_PannaPramukh = "Warrior";
        public const string Desig_Unknown = "Unknown";
   
        //public static int GetRole(this UserProfileModel model)
        //{
        //    switch (model.Role)
        //    {
        //        case Superadmin:
        //            return 1;
        //        case Admin:
        //            return 2;
        //        case User:
        //            return 3;
        //        case DistrictPramukh:
        //            return 4;
        //        case MandalPramukh:
        //            return 5;
        //        case ShaktiKendraPramukh:
        //            return 6;
        //        case Pramukh:
        //        case Karyakarta:
        //            return 7;
        //        case TenPannaPramukh:
        //            return 8;
        //        case PannaPramukh:
        //            return 9;
        //    }
        //    return 0;
        //}

        //public static string GetDesignation(this UserProfileModel model)
        //{
        //    switch (model.Role)
        //    {
        //        case Superadmin:
        //            return Desig_Superadmin;
        //        case Admin:
        //            return Desig_Admin;
        //        case User:
        //            return Desig_User;
        //        case DistrictPramukh:
        //            return Desig_DistrictPramukh;
        //        case MandalPramukh:
        //            return Desig_MandalPramukh;
        //        case ShaktiKendraPramukh:
        //            return Desig_ShaktiKendraPramukh;
        //        case Pramukh:
        //        case Karyakarta:
        //            return Desig_Pramukh;
        //        case TenPannaPramukh:
        //            return Desig_TenPannaPramukh;
        //        case PannaPramukh:
        //            return Desig_PannaPramukh;
        //    }
        //    return Unknown;
        //}

        //public static void SetRole(this UserProfileModel model, int role)
        //{
        //    model.Role = model.GetRoleName(role);
        //}

        //public static string GetRoleName(this UserProfileModel model, int role)
        //{
        //    switch (role)
        //    {
        //        case 1: return Superadmin;
        //        case 2: return Admin;
        //        case 3: return User;
        //        case 4: return DistrictPramukh;
        //        case 5: return MandalPramukh;
        //        case 6: return ShaktiKendraPramukh;
        //        case 7: return Pramukh;
        //        case 8: return TenPannaPramukh;
        //        case 9: return PannaPramukh;
        //    }
        //    return Unknown;
        //}

        //public static UserProfileModel AssignDesignation(this UserProfileModel model)
        //{
        //    model.Designation = model.GetDesignation();
        //    return model;
        //}

        //public static List<UserProfileModel> AssignDesignation(this List<UserProfileModel> profiles)
        //{
        //    return profiles.Select(AssignDesignation).ToList();
        //}
    }
}
