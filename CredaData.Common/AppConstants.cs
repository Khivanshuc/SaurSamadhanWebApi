namespace CredaData.Common
{
    public static class AppConstants
    {
        public const string API_BASE_URL = "https://az.binomial.in/api";
        public const string API_KEY_NAME = "X-Api-Key";
        public const string DEVICE_KEY_NAME = "X-Device-Key";
        public const string AuthStateKey = "AuthState";
        public const string OTPKey = "OTP";
        public const string OTPVerificationRequiredKey = "OTPVerificationRequired";
        public const string USER_ID = "UserId";
        public const string USER_ROLE = "UserRole";
        public const long BOOTH_INCHARGE_TAB = 7;
        public const long SAH_PRAMUKH_TAB = 8;
        public const long KARYAKARTA_TAB = 9;

        public const string OTP_SEND_BASE_URL = "https://bhashsms.com/api/sendmsg.php?user=bspl&pass=BsplSmspack@007&sender=BSPLEY&priority=ndnd&stype=normal&phone={0}&text=";
        public const string Open_SMS_TEMPLATE_FORMAT = "Your complain related to fault in system installed by CREDA vender has been registered and {1} is your tracking number. Thank you. -Team Binomial";
        public const string Close_SMS_TEMPLATE_FORMAT = "Your grievance with ticket id {1} has been successfully completed and closed. Thank you. -Team Binomial";
        public const string Assign_SMS_TEMPLATE_FORMAT = "A new complaint with ticket id {1} is assigned to you for immediate action. -Team Binomial";
        public const string OTP_SMS_TEMPLATE_FORMAT = "{1} is OTP for login and the same is valid for {2} minutes. -Team Binomial";
        public const string offline_SMS_TEMPLATE_FORMAT = "{1} is your offline password for Creda. Thank you. -Team Binomial";
    }
}
