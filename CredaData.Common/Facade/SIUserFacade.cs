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
    public class SIUserFacade
    {
        private readonly IRepository<TblSIUser> writableSIUserRepo;
        private readonly IReadOnlyRepository<TblBlock> blockRepository;
        private readonly IReadOnlyRepository<TblDistrict> distRepository;

        public SIUserFacade(
            IRepository<TblSIUser> writableSIUserRepo,
            IReadOnlyRepository<TblBlock> blockRepository,
            IReadOnlyRepository<TblDistrict> distRepository
            )
        {
            this.writableSIUserRepo = writableSIUserRepo;
            this.blockRepository = blockRepository;
            this.distRepository = distRepository;
        }
        public WebResponseModel<SILoginOTPModel> GetOtp(SILoginOTPModel model)
        {
            string otp = DateTime.Now.Ticks.ToString();
            otp = otp.Substring(otp.Length - 4);
            var data = writableSIUserRepo.ListAll(u => u.MobileNumber.Equals(model.MobileNumber));
            if (data.Count == 0)
            {
                return WebResponse.Error<SILoginOTPModel>("Mobile number not registered");
            }

            if (data.Count > 1)
            {
                return WebResponse.Error<SILoginOTPModel>("Mobile number is registered for multiple users, please contact app support team");
            }

            var user = data[0];

            user.OTP = long.Parse(otp);
            user.UpdatedOn = DateTime.Now;
            writableSIUserRepo.Update(user);
            model.OtpValue = otp;
            if (true)
            {
                return WebResponse.Success(model);
            }

            return WebResponse.Error<SILoginOTPModel>("Otp delaied or Could not send. Please retry if not received in 5 minutes.");
        }
        public SIUserProfileModel GetUserProfile(long UserId)
        {
            SIUserProfileModel user = new SIUserProfileModel();
            var userDetail = writableSIUserRepo.Get(UserId);


            if (userDetail != null)
            {
                user.Id = userDetail.Id;
                user.SIName = userDetail.SIName;
                user.SIContactPersonName = userDetail.SIContactPerson;
                user.MobileNumber = userDetail.MobileNumber;
                user.Email = userDetail.Email;
                user.RegistrationDate =userDetail.CreatedOn?.ToString("dd/MM/yyyy");
            }

            return user;
        }
    }
}
