using Azure;
using CredaData.Common;
using CredaData.Common.Model;
using Microsoft.AspNetCore.Http;
using static System.Net.WebRequestMethods;

namespace CredaDataApi
{
    public class GrievanceWAService
    {
        private readonly string companyName;
        private readonly string instanceId;
        private readonly string accessToken;

        private readonly IConfiguration configuration;
        public GrievanceWAService(IConfiguration configuration)
        {
            this.configuration = configuration;
            companyName = configuration["WhatsAppAPITokens:CompanyName"];
            instanceId = configuration["WhatsAppAPITokens:InstanceId"];
            accessToken = configuration["WhatsAppAPITokens:AccessToken"];
            //sendLoginOtp("9135717859", "4444");
        }
        public bool sendOpenSMS(string mobileNumber, string Id)
        {
            string Open_WA_TEMPLATE_FORMAT = $"प्रिय सौर समाधान उपयोगकर्ता,\n\nआपकी शिकायत, जो क्रेडा द्वारा स्थापित सिस्टम से संबंधित है, वह दर्ज कर ली गई है और {Id} आपका ट्रैकिंग नंबर है, कृपया अधिक जानकारी के लिए सौर समाधान एप्प पर जायें ।\n\nधन्यवाद,\n{companyName}";
            string OTP_WA_SEND_BASE_URL = $"https://dealsms.in/api/send?number={91 + mobileNumber}&type=text&message={Uri.EscapeDataString(Open_WA_TEMPLATE_FORMAT)}&instance_id={instanceId}&access_token={accessToken}";
            using (HttpClientHandler handler = new HttpClientHandler())
            {
                handler.ServerCertificateCustomValidationCallback = (sender, cert, chain, sslPolicyErrors) => true;
                using (HttpClient client = new HttpClient(handler))
                {
                    var response = client.GetStringAsync(OTP_WA_SEND_BASE_URL).Result;
                    return response.StartsWith("S.");
                }
            }
        }

        public bool sendCloseSMS(string mobileNumber, string Id)
        {
            string Close_SMS_TEMPLATE_FORMAT = $"प्रिय सौर समाधान उपयोगकर्ता,\n\nआपकी शिकायत, जिसकी टिकट आईडी {Id} है, सफलतापूर्वक निराकृत कर दी गई है, कृपया अधिक जानकारी के लिए सौर समाधान एप्प पर जायें ।\n\n धन्यवाद,\n{companyName}";
            //string Close_SMS_TEMPLATE_FORMAT = $"Dear User,\nYour grievance with ticket id {Id} has been successfully completed and closed.\n\nThank you,\n{companyName}";
            string OTP_WA_SEND_BASE_URL = $"https://dealsms.in/api/send?number={91 + mobileNumber}&type=text&message={Uri.EscapeDataString(Close_SMS_TEMPLATE_FORMAT)}&instance_id={instanceId}&access_token={accessToken}";
            using (HttpClientHandler handler = new HttpClientHandler())
            {
                handler.ServerCertificateCustomValidationCallback = (sender, cert, chain, sslPolicyErrors) => true;
                using (HttpClient client = new HttpClient(handler))
                {
                    var response = client.GetStringAsync(OTP_WA_SEND_BASE_URL).Result;
                    return response.StartsWith("S.");
                }
            }
        }
        public bool sendRejectSMS(string mobileNumber, string Id , string rejectionReason)
        {
            string Close_SMS_TEMPLATE_FORMAT = $"प्रिय सौर समाधान उपयोगकर्ता,\n\nआपकी शिकायत, जिसकी टिकट आईडी {Id} है, सफलतापूर्वक निराकृत कर दी गई है, कृपया अधिक जानकारी के लिए सौर समाधान एप्प पर जायें ।\n\n धन्यवाद,\n{companyName}";
            //string Close_SMS_TEMPLATE_FORMAT = $"Dear User,\nYour grievance with ticket id {Id} has been successfully completed and closed.\n\nThank you,\n{companyName}";
            string OTP_WA_SEND_BASE_URL = $"https://dealsms.in/api/send?number={91 + mobileNumber}&type=text&message={Uri.EscapeDataString(Close_SMS_TEMPLATE_FORMAT)}&instance_id={instanceId}&access_token={accessToken}";
            using (HttpClientHandler handler = new HttpClientHandler())
            {
                handler.ServerCertificateCustomValidationCallback = (sender, cert, chain, sslPolicyErrors) => true;
                using (HttpClient client = new HttpClient(handler))
                {
                    var response = client.GetStringAsync(OTP_WA_SEND_BASE_URL).Result;
                    return response.StartsWith("S.");
                }
            }
        }
        public bool sendAssignSMS(string mobileNumber, string Id)
        {
            string Assign_SMS_TEMPLATE_FORMAT = $"प्रिय सौर समाधान उपयोगकर्ता,\n\nएक नई शिकायत, जिसकी टिकट आईडी {Id}  है, वह तत्काल कार्रवाई के लिए आपको सौंपी गई है, कृपया अधिक जानकारी के लिए सौर समाधान एप्प पर जायें ।\n\nधन्यवाद,\n{companyName}";
            //string Assign_SMS_TEMPLATE_FORMAT = $"Dear User,\nA new complaint with ticket id {Id} is assigned to you for immediate action.\n\nThank you,\n{companyName}";
            string OTP_WA_SEND_BASE_URL = $"https://dealsms.in/api/send?number={91 + mobileNumber}&type=text&message={Uri.EscapeDataString(Assign_SMS_TEMPLATE_FORMAT)}&instance_id={instanceId}&access_token={accessToken}";
            using (HttpClientHandler handler = new HttpClientHandler())
            {
                handler.ServerCertificateCustomValidationCallback = (sender, cert, chain, sslPolicyErrors) => true;
                using (HttpClient client = new HttpClient(handler))
                {
                    var response = client.GetStringAsync(OTP_WA_SEND_BASE_URL).Result;
                    return response.StartsWith("S.");
                }
            }
        }
        public bool SendAssignedMsgToSI(string mobileNumber, string Id)
        {
            string Assign_SMS_TEMPLATE_FORMAT = $"प्रिय सौर समाधान इकाई,\n\nएक नई शिकायत, जिसकी टिकट आईडी {Id} है, वह तत्काल कार्रवाई के लिए आपको सौंपी गई है, कृपया अधिक जानकारी के लिए सौर समाधान एप्प पर जायें ।\n\nधन्यवाद,\n{companyName}";
            //string Assign_SMS_TEMPLATE_FORMAT = $"Dear User,\nA new complaint with ticket id {Id} is assigned to you for immediate action.\n\nThank you,\n{companyName}";
            string OTP_WA_SEND_BASE_URL = $"https://dealsms.in/api/send?number={91 + mobileNumber}&type=text&message={Uri.EscapeDataString(Assign_SMS_TEMPLATE_FORMAT)}&instance_id={instanceId}&access_token={accessToken}";
            using (HttpClientHandler handler = new HttpClientHandler())
            {
                handler.ServerCertificateCustomValidationCallback = (sender, cert, chain, sslPolicyErrors) => true;
                using (HttpClient client = new HttpClient(handler))
                {
                    var response = client.GetStringAsync(OTP_WA_SEND_BASE_URL).Result;
                    return response.StartsWith("S.");
                }
            }
        }
        public bool SendSICompleteMsgToTechnician(string mobileNumber, string Id)
        {
            string Assign_SMS_TEMPLATE_FORMAT = $"प्रिय सौर समाधान उपयोगकर्ता,\n\nसौर समाधान मोबाइल एप्प के माध्यम से दर्ज की गयी शिकायत, जिसकी टिकट आईडी {Id} है, वह इकाई द्वारा सफलतापूर्वक ठीक कर दी गयी है, कृपया अधिक जानकारी के लिए सौर समाधान एप्प पर जायें ।\n\nधन्यवाद,\n{companyName}";
            //string Assign_SMS_TEMPLATE_FORMAT = $"Dear User,\nA new complaint with ticket id {Id} is assigned to you for immediate action.\n\nThank you,\n{companyName}";
            string OTP_WA_SEND_BASE_URL = $"https://dealsms.in/api/send?number={91 + mobileNumber}&type=text&message={Uri.EscapeDataString(Assign_SMS_TEMPLATE_FORMAT)}&instance_id={instanceId}&access_token={accessToken}";
            using (HttpClientHandler handler = new HttpClientHandler())
            {
                handler.ServerCertificateCustomValidationCallback = (sender, cert, chain, sslPolicyErrors) => true;
                using (HttpClient client = new HttpClient(handler))
                {
                    var response = client.GetStringAsync(OTP_WA_SEND_BASE_URL).Result;
                    return response.StartsWith("S.");
                }
            }
        }

        public bool sendGrievanceOTPSMS(string MobileNumber, string Otp)
        {
            string OTP_SMS_TEMPLATE_FORMAT = $"प्रिय सौर समाधान उपयोगकर्ता,\n\nसौर समाधान एप्प के माध्यम से शिकायत दर्ज करने के लिए {Otp} आपका ओटीपी है और यह केवल 10 मिनट के लिए वैध है।\n\nधन्यवाद,\n{companyName}";
            //string OTP_SMS_TEMPLATE_FORMAT = $"Dear User,\nYour OTP for submitting a new grievance is: {Otp}\n\nPlease do not share this OTP with anyone.\n\nThank you,\n{companyName}";
            string OTP_WA_SEND_BASE_URL = $"https://dealsms.in/api/send?number={91 + MobileNumber}&type=text&message={Uri.EscapeDataString(OTP_SMS_TEMPLATE_FORMAT)}&instance_id={instanceId}&access_token={accessToken}";

            using (HttpClientHandler handler = new HttpClientHandler())
            {
                handler.ServerCertificateCustomValidationCallback = (sender, cert, chain, sslPolicyErrors) => true;
                using (HttpClient client = new HttpClient(handler))
                {
                    var response = client.GetStringAsync(OTP_WA_SEND_BASE_URL).Result;
                    return response.StartsWith("S.");
                }
            }
        }
        public bool sendLoginOtp(string mobileNumber, string otp)
        {
            // Construct the message template for WhatsApp
            string OTP_WASMS_TEMPLATE_FORMAT = $"प्रिय सौर समाधान उपयोगकर्ता,\n\nसौर समाधान में लॉगिन के लिए आपका ओटीपी है {otp}, यह केवल 10 मिनट के लिए वैध रहेगी।\n\nधन्यवाद,\n{companyName}";
            string OTP_WA_SEND_BASE_URL = $"https://dealsms.in/api/send?number={91 + mobileNumber}&type=text&message={Uri.EscapeDataString(OTP_WASMS_TEMPLATE_FORMAT)}&instance_id={instanceId}&access_token={accessToken}";

            using (HttpClientHandler handler = new HttpClientHandler())
            {
                // Bypass SSL certificate validation (for testing only, not recommended for production)
                handler.ServerCertificateCustomValidationCallback = (sender, cert, chain, sslPolicyErrors) => true;

                using (HttpClient client = new HttpClient(handler))
                {
                    try
                    {
                        var Wtspresponse = client.GetStringAsync(OTP_WA_SEND_BASE_URL).Result;

                        if (Wtspresponse.Contains("success"))
                        {
                            return Wtspresponse.StartsWith("S.");
                        }
                        else
                        {
                            // Fallback to SMS if WhatsApp message is not successful
                            client.DefaultRequestHeaders.Add("Get", "application/json");
                            string SMS_SEND_URL = string.Format(AppConstants.OTP_SEND_BASE_URL + AppConstants.OTP_SMS_TEMPLATE_FORMAT, mobileNumber, otp, "10");
                            var SMSresponse = client.GetStringAsync(SMS_SEND_URL).Result;
                            return SMSresponse.StartsWith("S.");
                        }
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Request failed: {ex.Message}");
                        if (ex.InnerException != null)
                        {
                            Console.WriteLine($"Inner exception: {ex.InnerException.Message}");
                        }
                        return false;
                    }
                }
            }
        }

        public bool sendLoginOtp1(string mobileNumber, string otp)
        {
            string OTP_WASMS_TEMPLATE_FORMAT = $"प्रिय सौर समाधान उपयोगकर्ता,\n\nसौर समाधान में लॉगिन के लिए आपका ओटीपी है {otp}, यह केवल 10 मिनट के लिए वैध रहेगी।\n\nधन्यवाद,\n{companyName}";
            string OTP_WA_SEND_BASE_URL = $"https://dealsms.in/api/send?number={91 + mobileNumber}&type=text&message={Uri.EscapeDataString(OTP_WASMS_TEMPLATE_FORMAT)}&instance_id={instanceId}&access_token={accessToken}";

            using (HttpClient client = new HttpClient())
            {
                var Wtspresponse = client.GetStringAsync(OTP_WA_SEND_BASE_URL).Result;

                if (Wtspresponse.Contains("success"))
                {
                    return Wtspresponse.StartsWith("S.");
                }
                else
                {
                    client.DefaultRequestHeaders.Add("Get", "application/json");
                    var SMSresponse = client.GetStringAsync(string.Format(AppConstants.OTP_SEND_BASE_URL + AppConstants.OTP_SMS_TEMPLATE_FORMAT, mobileNumber, otp, "10")).Result;
                    return SMSresponse.StartsWith("S.");
                }

            }
        }
        public bool sendOfflinePassSMS(OfflinePassModel model)
        {
            // Construct the message template for WhatsApp
            string offline_WASMS_TEMPLATE_FORMAT = $"प्रिय सौर समाधान उपयोगकर्ता,\n\nसौर समाधान में ऑफलाइन लॉगिन के लिए आपका पासवर्ड है {model.Password} \n\nधन्यवाद,\n{companyName}";
            string OTP_WA_SEND_BASE_URL = $"https://dealsms.in/api/send?number={91 + model.MobileNumber}&type=text&message={Uri.EscapeDataString(offline_WASMS_TEMPLATE_FORMAT)}&instance_id={instanceId}&access_token={accessToken}";

            using (HttpClientHandler handler = new HttpClientHandler())
            {
                // Bypass SSL certificate validation (for testing only, not recommended for production)
                handler.ServerCertificateCustomValidationCallback = (sender, cert, chain, sslPolicyErrors) => true;

                using (HttpClient client = new HttpClient(handler))
                {
                    try
                    {
                        var Wtspresponse = client.GetStringAsync(OTP_WA_SEND_BASE_URL).Result;

                        if (Wtspresponse.Contains("success"))
                        {
                            return Wtspresponse.StartsWith("S.");
                        }
                        else
                        {
                            // Fallback to SMS if WhatsApp message is not successful
                            string SMS_SEND_URL = string.Format(AppConstants.OTP_SEND_BASE_URL + AppConstants.offline_SMS_TEMPLATE_FORMAT, model.MobileNumber, model.Password);
                            var SMSresponse = client.GetStringAsync(SMS_SEND_URL).Result;
                            return SMSresponse.StartsWith("S.");
                        }
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Request failed: {ex.Message}");
                        if (ex.InnerException != null)
                        {
                            Console.WriteLine($"Inner exception: {ex.InnerException.Message}");
                        }
                        return false;
                    }
                }
            }
        }

        public bool sendOfflinePassSMS1(OfflinePassModel model)
        {
            string offline_WASMS_TEMPLATE_FORMAT = $"प्रिय सौर समाधान उपयोगकर्ता,\n\nसौर समाधान में ऑफलाइन लॉगिन के लिए आपका पासवर्ड है {model.Password} \n\nधन्यवाद,\n{companyName}";
            //string offline_WASMS_TEMPLATE_FORMAT = $"Dear User,\n{model.Password} is your offline password\nPlease save it for future use.\n\nThank you,\n{companyName}";
            string OTP_WA_SEND_BASE_URL = $"https://dealsms.in/api/send?number={91 + model.MobileNumber}&type=text&message={Uri.EscapeDataString(offline_WASMS_TEMPLATE_FORMAT)}&instance_id={instanceId}&access_token={accessToken}";
            using (HttpClient client = new HttpClient())
            {
                var Wtspresponse = client.GetStringAsync(OTP_WA_SEND_BASE_URL).Result;
                if (Wtspresponse.Contains("success"))
                {
                    return Wtspresponse.StartsWith("S.");
                }
                else
                {
                    var SMSresponse = client.GetStringAsync(string.Format(AppConstants.OTP_SEND_BASE_URL + AppConstants.offline_SMS_TEMPLATE_FORMAT, model.MobileNumber, model.Password)).Result;
                    return SMSresponse.StartsWith("S.");
                }
            }
        }

        public bool sendGrievanceSMSToDI(string MobileNumber, string tokenId)
        {
            string Open_WA_TEMPLATE_FORMAT = $"प्रिय जिला प्रभारी क्रेडा,\n\nसौर समाधान मोबाइल एप्प के माध्यम से एक नई शिकायत, जिसकी टिकट आईडी {tokenId} है, वह तत्काल कार्रवाई के लिए आपको सौंपी गई है, कृपया अधिक जानकारी के लिए सौर समाधान एप्प पर जायें ।\n\nधन्यवाद,\n{companyName}";
            string OTP_WA_SEND_BASE_URL = $"https://dealsms.in/api/send?number={91 + MobileNumber}&type=text&message={Uri.EscapeDataString(Open_WA_TEMPLATE_FORMAT)}&instance_id={instanceId}&access_token={accessToken}";

            using (HttpClientHandler handler = new HttpClientHandler())
            {
                handler.ServerCertificateCustomValidationCallback = (sender, cert, chain, sslPolicyErrors) => true;
                using (HttpClient client = new HttpClient(handler))
                {
                    var response = client.GetStringAsync(OTP_WA_SEND_BASE_URL).Result;
                    return response.StartsWith("S.");
                }
            }
        }

        public bool sendSILoginOtp(string mobileNumber, string otp)
        {
            // Construct the message template for WhatsApp
            string OTP_WASMS_TEMPLATE_FORMAT = $"प्रिय सौर समाधान उपयोगकर्ता,\n\nसौर समाधान में लॉगिन के लिए आपका ओटीपी है {otp}, यह केवल 10 मिनट के लिए वैध रहेगी।\n\nधन्यवाद,\n{companyName}";
            string OTP_WA_SEND_BASE_URL = $"https://dealsms.in/api/send?number={91 + mobileNumber}&type=text&message={Uri.EscapeDataString(OTP_WASMS_TEMPLATE_FORMAT)}&instance_id={instanceId}&access_token={accessToken}";

            using (HttpClientHandler handler = new HttpClientHandler())
            {
                // Bypass SSL certificate validation (for testing only, not recommended for production)
                handler.ServerCertificateCustomValidationCallback = (sender, cert, chain, sslPolicyErrors) => true;

                using (HttpClient client = new HttpClient(handler))
                {
                    try
                    {
                        var Wtspresponse = client.GetStringAsync(OTP_WA_SEND_BASE_URL).Result;

                        if (Wtspresponse.Contains("success"))
                        {
                            return Wtspresponse.StartsWith("S.");
                        }
                        else
                        {
                            // Fallback to SMS if WhatsApp message is not successful
                            client.DefaultRequestHeaders.Add("Get", "application/json");
                            string SMS_SEND_URL = string.Format(AppConstants.OTP_SEND_BASE_URL + AppConstants.OTP_SMS_TEMPLATE_FORMAT, mobileNumber, otp, "10");
                            var SMSresponse = client.GetStringAsync(SMS_SEND_URL).Result;
                            return SMSresponse.StartsWith("S.");
                        }
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Request failed: {ex.Message}");
                        if (ex.InnerException != null)
                        {
                            Console.WriteLine($"Inner exception: {ex.InnerException.Message}");
                        }
                        return false;
                    }
                }
            }
        }
    }
}
