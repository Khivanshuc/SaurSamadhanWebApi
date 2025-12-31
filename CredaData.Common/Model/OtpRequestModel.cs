namespace CredaData.Common.Model
{
    public class OtpRequestModel
    {
        public long Id { get; set; }
        public string MobileNumber { get; set; }
        public string OtpValue { get; set; }
    }
    public class OfflinePassModel
    {
        public long Id { get; set; }
        public string Password { get; set; }
        public string MobileNumber { get; set; }
    }
    public class SILoginOTPModel
    {
        public long Id { get; set; }
        public string MobileNumber { get; set; }
        public string OtpValue { get; set; }
    }
}
