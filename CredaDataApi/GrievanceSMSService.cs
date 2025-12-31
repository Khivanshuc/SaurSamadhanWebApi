using CredaData.Common;

namespace CredaDataApi
{
    public class GrievanceSMSService
    {
        public static bool sendOpenSMS(string mobileNumber, string Id)
        {
            using (HttpClient client = new HttpClient())
            {
                var response = client.GetStringAsync(string.Format(AppConstants.OTP_SEND_BASE_URL + AppConstants.Open_SMS_TEMPLATE_FORMAT, mobileNumber, Id)).Result;
                return response.StartsWith("S.");
            }
        }
        public static bool sendCloseSMS(string mobileNumber, string Id)
        {
            using (HttpClient client = new HttpClient())
            {
                var response = client.GetStringAsync(string.Format(AppConstants.OTP_SEND_BASE_URL + AppConstants.Close_SMS_TEMPLATE_FORMAT, mobileNumber, Id)).Result;
                return response.StartsWith("S.");
            }
        }
        public static bool sendAssignSMS(string mobileNumber, string Id)
        {
            using (HttpClient client = new HttpClient())
            {
                var response = client.GetStringAsync(string.Format(AppConstants.OTP_SEND_BASE_URL + AppConstants.Assign_SMS_TEMPLATE_FORMAT, mobileNumber, Id)).Result;
                return response.StartsWith("S.");
            }
        }
    }
}