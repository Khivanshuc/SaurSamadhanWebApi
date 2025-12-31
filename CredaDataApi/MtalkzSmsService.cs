using CredaData.Common.Model;
using DataModel;
using Microsoft.Extensions.Logging;
using System.Text.Json;
using static System.Net.WebRequestMethods;

namespace CredaDataApi
{
    public class MtalkzSmsService
    {
        private const string CountryCode = "91";
        private readonly string from;
        private readonly string type;
        private readonly HttpClient httpClient;

        public MtalkzSmsService(IConfiguration configuration, HttpClient client)
        {
            from = configuration["SmsApi:From"];
            type = configuration["SmsApi:Type"];
            httpClient = client;
        }

        private async Task<bool> SendSmsAsync(object payload)
        {
            try
            {
                var jsonPayload = System.Text.Json.JsonSerializer.Serialize(payload);
                Console.WriteLine("Payload being sent:");
                Console.WriteLine(jsonPayload);

                var response = await httpClient.PostAsJsonAsync("", payload);

                return response.IsSuccessStatusCode;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[Error] {ex.Message}");
                return false;
            }
        }

        public async Task<bool> SendLoginOtp(string to, string otp)
        {
            var payload = new
            {
                from = from,
                to = CountryCode + to,
                templateName = "login",
                otp = otp,
                type = type
            };
            return await SendSmsAsync(payload);
        }

        public async Task<bool> sendOfflinePassSMSAsync(OfflinePassModel model)
        {
            var payload = new
            {
                from = from,
                to = CountryCode + model.MobileNumber,
                templateName = "send_offline_password",
                components = new
                {
                    body = new
                    {
                        @params = new[] { model.Password }
                    }
                },
                type = type
            };
            return await SendSmsAsync(payload);
        }

        public async Task<bool> sendGrievanceOTPSMS(string mobileNumber, string otp)
        {
            var mobile = CountryCode + mobileNumber;
            var payload = new
            {
                from = from,
                to = mobile,
                templateName = "submit_grievance_otp",
                otp = otp,
                type = type
            };
            return await SendSmsAsync(payload);
        }

        public async Task<bool> sendOpenSMS(string mobileNumber, string id)
        {
            var mobile = CountryCode + mobileNumber;
            var payload = new
            {
                from = from,
                to = mobile,
                templateName = "when_grievance_is_submitted_by_user",
                components = new
                {
                    body = new
                    {
                        @params = new[] { id }
                    }
                },
                type = type
            };
            return await SendSmsAsync(payload);
        }

        public async Task<bool> sendGrievanceSMSToDI(string grievanceId, string mobileNumber, string districtName, string siteName, string projectName, TblGrievance grievance)
        {
            var mobile = CountryCode + mobileNumber;
            var payload = new
            {
                from = from,
                to = mobile,
                templateName = "send_sms_to_concerned_di",
                components = new
                {
                    body = new
                    {
                        @params = new[]
                        {
                            grievanceId,
                            grievance.ApplicantName,
                            grievance.MobileNumber,
                            districtName,
                            siteName,
                            projectName,
                            grievance.FaultRemark
                        }
                    }
                },
                type = type
            };
            return await SendSmsAsync(payload);
        }


        public async Task<bool> SendAssignedMsgToSI(string siMobileNumber, string applicantName, string mobileNumber, string faultRemark, string siteName, string districtName, string projectName, string grievanceId)
        {
            var mobile = CountryCode + siMobileNumber;
            var payload = new
            {
                from = from,
                to = mobile,
                templateName = "complaint_assign_system_integrator",
                components = new
                {
                    body = new
                    {
                        @params = new[]
                        {
                            grievanceId,
                            applicantName,
                            mobileNumber,
                            districtName,
                            siteName,
                            projectName,
                            faultRemark,
                        }
                    }
                },
                type = type
            };
            return await SendSmsAsync(payload);
        }

        public async Task<bool> SendAssignedMsgToTechnician(string siMobileNumber, string applicantName, string mobileNumber, string faultRemark, string siteName, string districtName, string projectName, string grievanceId)
        {
            var mobile = CountryCode + siMobileNumber;
            var payload = new
            {
                from = from,
                to = mobile,
                templateName = "complaint_assign_creda_technician",
                components = new
                {
                    body = new
                    {
                        @params = new[]
                        {
                            grievanceId,
                            applicantName,
                            mobileNumber,
                            districtName,
                            siteName,
                            projectName,
                            faultRemark
                        }
                    }
                },
                type = type
            };
            return await SendSmsAsync(payload);
        }

        public async Task<bool> sendCloseSMS(string mobileNumber, string id)
        {
            var mobile = CountryCode + mobileNumber;
            var payload = new
            {
                from = from,
                to = mobile,
                templateName = "when_grievance_is_closed",
                components = new
                {
                    body = new
                    {
                        @params = new[] { id }
                    }
                },
                type = type
            };
            return await SendSmsAsync(payload);
        }

        public async Task<bool> SendVerifiedMsgToDI(string id, string diMobileNumber, string siName, string technicianName)
        {
            var mobile = CountryCode + diMobileNumber;
            var payload = new
            {
                from = from,
                to = mobile,
                templateName = "when_technician_verifies_work_done_by_si",
                components = new
                {
                    body = new
                    {
                        @params = new[]
                        {
                            id,
                            technicianName,
                            siName
                        }
                    }
                },
                type = type
            };
            return await SendSmsAsync(payload);
        }

        public async Task<bool> SendSICompleteMsgToTechnician(string mobileNumber, string id, string siName)
        {
            var mobile = CountryCode + mobileNumber;
            var payload = new
            {
                from = from,
                to = mobile,
                templateName = "si_sends_complete_msg_to_technician",
                components = new
                {
                    body = new
                    {
                        @params = new[]
                        {
                            id,
                            siName
                        }
                    }
                },
                type = type
            };
            return await SendSmsAsync(payload);
        }

        public async Task<bool> SendSICompleteMsgToDI(string mobileNumber, string id, string siName)
        {
            var mobile = CountryCode + mobileNumber;
            var payload = new
            {
                from = from,
                to = mobile,
                templateName = "si_sends_complete_msg_to_dist_incharge",
                components = new
                {
                    body = new
                    {
                        @params = new[]
                        {
                            id,
                            siName
                        }
                    }
                },
                type = type
            };
            return await SendSmsAsync(payload);
        }
    }
}
