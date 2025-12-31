using BSPL.Domain;
using BSPL.Facades;
using CredaData.Common.Model;
using DataModel;
using LinqToDB.Common.Internal;
using Microsoft.Extensions.Options;
using System.Net;
using System.Reflection;

namespace CredaData.Common.Facade
{
    public class UserFacade
    {
        //private readonly IFacade<TblUser, UserModel> userDbFacade;
        private readonly IRepository<TblUser> writableUserRepo;

        public UserFacade(IFacade<TblUser, UserModel> userDbFacade,
            IRepository<TblUser> writableUserRepo
            )
        {
            //this.userDbFacade = userDbFacade;
            this.writableUserRepo = writableUserRepo;
        }
        public WebResponseModel<OtpRequestModel> GetOtp(OtpRequestModel model)
        {
            string otp = DateTime.Now.Ticks.ToString();
            otp = otp.Substring(otp.Length - 4);
            var users = writableUserRepo.ListAll(u => u.MobileNumber.Equals(model.MobileNumber));
            if (users.Count == 0)
            {
                return WebResponse.Error<OtpRequestModel>("Mobile number not registered");
            }

            if (users.Count > 1)
            {
                return WebResponse.Error<OtpRequestModel>("Mobile number is registered for multiple users, please contact app support team");
            }

            var user = users[0];

            user.Password = otp;
            user.UpdatedOn = DateTime.Now;
            writableUserRepo.Update(user);
            model.OtpValue = otp;
            if (true)
            {
                return WebResponse.Success(model);
            }

            return WebResponse.Error<OtpRequestModel>("Otp delaied or Could not send. Please retry if not received in 5 minutes.");
        }

        public UserToken GetUserToken(string apiKey, string deviceKey)
        {
            var decMethod = typeof(SymmetricEncryptionHelper).GetMethod("Decrypt", BindingFlags.NonPublic | BindingFlags.Static);
            var decriptedApiKey = decMethod.Invoke(null, [apiKey]).ToString();
            var userToken = UserToken.Parse(decriptedApiKey);
            if (userToken.DeviceId != deviceKey)
            {
                return null;
            }
            return userToken;
        }

        public WebResponseModel<MobileLoginModel> Activate(MobileLoginModel loginModel)
        {
            var entity = writableUserRepo.Get(u => u.MobileNumber == loginModel.MobileNumber && u.Password == loginModel.Otp);

            if (entity == null)
            {
                return WebResponse.Error<MobileLoginModel>("Invalid Mobile Or OTP");
            }

            var userToken = new UserToken
            {
                UserId = entity.Id,
                MobileNumber = entity.MobileNumber,
                Role = entity.RoleId.Value,
                DeviceId = loginModel.DeviceUniqueKey
            };

            entity.ApiKey = SymmetricEncryptionHelper.Encrypt(userToken.ToString());
            entity.UpdatedOn = DateTime.Now;
            writableUserRepo.Update(entity);
            loginModel.Id = entity.Id;
            var response = WebResponse.Success(loginModel);
            response.OtherData = entity.ApiKey;
            return response;
        }
        public bool sendOfflinePassSMS(OfflinePassModel model)
        {

            string offline_SMS_TEMPLATE_FORMAT = $"Dear User,\n{model.Password} is your offline password\nPlease save it for future use.\n\nThank you,\nCREDA";
            string OTP_WA_SEND_BASE_URL = $"https://dealsms.in/api/send?number={91 + model.MobileNumber}&type=text&message={Uri.EscapeDataString(offline_SMS_TEMPLATE_FORMAT)}&instance_id=66A364F753005&access_token=66a20cfc86422";
            using (HttpClient client = new HttpClient())
            {
                var response = client.GetStringAsync(OTP_WA_SEND_BASE_URL).Result;
                return response.StartsWith("S.");
            }

        }
        public bool sendOfflinePassSMS()
        {
            using (HttpClient client = new HttpClient())
            {
                var response = client.GetStringAsync(string.Format(AppConstants.OTP_SEND_BASE_URL + AppConstants.offline_SMS_TEMPLATE_FORMAT, "9135717859", "123456")).Result;
                return response.StartsWith("S.");
            }

        }

    }
}
