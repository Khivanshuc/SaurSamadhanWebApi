namespace CredaData.Common.Model
{
    public class LoginResponseModel
    {
        public string SucessMessage { get; set; }
        public string ErrorMessage { get; set; }
        public string Apikey { get; set; }
        public long UserId { get; set; }
        public string UserName { get; set; }
        public string Designation { get; set; }
        public int VotersCount { get; set; }
        public int SubordinatesCount { get; set; }
    }
}
