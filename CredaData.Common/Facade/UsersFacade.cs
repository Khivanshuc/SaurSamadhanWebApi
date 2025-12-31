using BSPL.Domain;
using BSPL.Facades;
using CredaData.Common.Facade;
using CredaData.Common.Model;
using DataModel;
using ElectionData.Client;
using System.Net;
using System.Reflection;

namespace CredaData.Common
{
    public class UsersFacade : Facade<TblUser, UserModel>
    {
        private readonly IReadOnlyRepository<TblUser> repository;
        private readonly IReadOnlyRepository<TblGrievance> grievanceRepository;
        private readonly IReadOnlyRepository<TblRole> roleRepository;
        private readonly IReadOnlyRepository<TblBlock> blockRepository;
        private readonly IReadOnlyRepository<TblDistrict> distRepository;
        private readonly IReadOnlyRepository<TblVillage> villageRepository;
        private readonly IReadOnlyRepository<TblProject> projectRepository;
        private readonly IReadOnlyRepository<SystemIntegrator> sIRepository;
        private readonly IReadOnlyRepository<TblSite> siteRepository;
        private readonly IReadOnlyRepository<TblZonal> zonalRepository;
        private IReadOnlyRepository<TblAdminPanelUser> adminPnlUserRepository;
        private IReadOnlyRepository<TblDistrictandZonal> DLRepository;
        public UsersFacade(IReadOnlyRepository<TblUser> repository,
            IReadOnlyRepository<TblBlock> blockRepository,
            IReadOnlyRepository<TblDistrict> distRepository,
            IReadOnlyRepository<TblProject> projectRepository,
            IReadOnlyRepository<TblVillage> villageRepository,
            IReadOnlyRepository<SystemIntegrator> sIRepository,
            IReadOnlyRepository<TblSite> siteRepository,
            IReadOnlyRepository<TblGrievance> grievanceRepository,
            IReadOnlyRepository<TblRole> roleRepository,
            IReadOnlyRepository<TblZonal> zonalRepository,
            IReadOnlyRepository<TblAdminPanelUser> adminPnlUserRepository,
            IReadOnlyRepository<TblDistrictandZonal> dLRepository) : base(repository)
        {
            this.repository = repository;
            this.blockRepository = blockRepository;
            this.distRepository = distRepository;
            this.projectRepository = projectRepository;
            this.villageRepository = villageRepository;
            this.villageRepository = villageRepository;
            this.sIRepository = sIRepository;
            this.siteRepository = siteRepository;
            this.grievanceRepository = grievanceRepository;
            this.roleRepository = roleRepository;
            this.zonalRepository = zonalRepository;
            this.adminPnlUserRepository = adminPnlUserRepository;
            DLRepository = dLRepository;
        }
        public List<VwUserModel> ListofUsers(string UserName, long DistrictId, long UserId)
        {
            List<TblUser> users = new();

            var districtList = GetAdminPanelDistrictList(UserId);
            var districtIds = districtList.Select(dl => dl.Id).ToList();

            if (DistrictId != 0)
            {
                users = repository.ListAll(d => d.DistrictId == DistrictId).ToList();
            }
            else if (UserName != "")
            {
                users = repository.ListAll(a => a.UserName.Contains(UserName)).ToList();
            }
            else
            {
                users = repository.ListAll(d => districtIds.Contains((long)d.DistrictId)).ToList();
            }
            List<VwUserModel> userModel = new List<VwUserModel>();
            foreach (var user in users)
            {
                var officeLevel = "";
                var role = roleRepository.Get(user.RoleId ?? -1);
                var dist = distRepository.Get(user.DistrictId ?? -1);
                var block = blockRepository.Get(user.BlockId ?? -1);
                var zonal = zonalRepository.Get(user.ZonalId ?? -2);
                if (user.ZonalId == -1)
                {
                    officeLevel = "District Office";
                }
                else if (user.ZonalId == 0)
                {
                    officeLevel = "Head Office";
                }
                else
                {
                    officeLevel = "Zonal Office: " + zonal.ZonalOffices;
                }

                VwUserModel vwUserModel = new VwUserModel();
                vwUserModel.Id = user.Id;
                vwUserModel.UserId = user.UserId;
                vwUserModel.UserName = user.UserName;
                vwUserModel.Email = user.Email;
                vwUserModel.MobileNumber = user.MobileNumber;
                vwUserModel.OfficeLevel = officeLevel;
                vwUserModel.RoleName = role?.RoleName ?? "Unknown Role";
                vwUserModel.DistrictName = dist?.DistrictName ?? "Unknown District";
                vwUserModel.BlockName = block?.BlockName ?? "Unknown Block";
                vwUserModel.CreatedBy = user.CreatedBy;
                if (user.IsActive == true)
                {
                    userModel.Add(vwUserModel);
                }

            }
            return userModel;
        }

        public List<TblDistrict> GetAdminPanelDistrictList(long UserId)
        {
            var districts = new List<TblDistrict>();
            var districtList = new List<DistrictModel>();
            var user = adminPnlUserRepository.Get(UserId);
            if (user.ZonalId == -1)
            {
                districts = distRepository.ListAll(d => d.Id == user.DistrictId);
            }
            else if (user.ZonalId == 0)
            {
                districts = distRepository.ListAll();
            }
            else
            {
                var districtListbyZonalId = DLRepository.ListAll(d => d.ZonalId == user.ZonalId)
                                                            .Select(d => d.DistrictId)
                                                            .ToList();

                districts = distRepository.ListAll(d => districtListbyZonalId.Contains(d.Id));
            }

            return districts;
        }

        public List<UserListByZonalModel> GetUserListByZonal(long UserId)
        {

            List<TblUser> Users = new();
            List<UserListByZonalModel> UsersList = new();
            var districtList = GetAdminPanelDistrictList(UserId);
            var districtIds = districtList.Select(dl => dl.Id).ToList();

            Users = repository.ListAll(d => d.IsActive == true && districtIds.Contains((long)d.DistrictId));

            if (Users.Count != 0)
            {

                foreach (var item in Users)
                {
                    UserListByZonalModel data = new();
                    data.Id = item.Id;
                    data.UserId = item.UserId;
                    data.UserName = item.UserName;
                    data.DistrictId = (long)item.DistrictId;
                    data.BlockId = (long)item.BlockId;

                    UsersList.Add(data);
                }
            }
            return UsersList;
        }
        public UserProfileModel GetUserProfile(long UserId)
        {
            UserProfileModel user = new UserProfileModel();
            var userDetail = repository.Get(UserId);


            if (userDetail != null)
            {
                var District = distRepository.Get(userDetail.DistrictId ?? -1);
                var Block = blockRepository.Get(userDetail.BlockId ?? -1);
                var Role = roleRepository.Get(userDetail.RoleId ?? -1);

                user.Id = userDetail.Id;
                user.UserName = userDetail.UserName;
                user.Email = userDetail.Email;
                user.MobileNumber = userDetail.MobileNumber;
                user.DistrictName = District.DistrictName;
                user.BlockName = Block.BlockName;
                user.RoleName = Role.RoleName;
            }


            return user;
        }
    }
}
