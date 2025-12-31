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
    public class AdminPanelUserFacade : Facade<TblAdminPanelUser, AdminPanelUserModel>
    {
        private readonly IReadOnlyRepository<TblAdminPanelUser> repository;
        private readonly IReadOnlyRepository<TblUser> userrepository;
        private readonly IReadOnlyRepository<TblGrievance> grievanceRepository;
        private readonly IReadOnlyRepository<TblRole> roleRepository;
        private readonly IReadOnlyRepository<TblBlock> blockRepository;
        private readonly IReadOnlyRepository<TblDistrict> distRepository;
        private readonly IReadOnlyRepository<TblVillage> villageRepository;
        private readonly IReadOnlyRepository<TblProject> projectRepository;
        private readonly IReadOnlyRepository<SystemIntegrator> sIRepository;
        private readonly IReadOnlyRepository<TblSite> siteRepository;
        private readonly IReadOnlyRepository<TblZonal> zonalRepository;
        private readonly IReadOnlyRepository<TblDistrictandZonal> DZonalRepository;
        public AdminPanelUserFacade(
            IReadOnlyRepository<TblAdminPanelUser> repository,
            IReadOnlyRepository<TblUser> userrepository,
            IReadOnlyRepository<TblBlock> blockRepository,
            IReadOnlyRepository<TblDistrict> distRepository,
            IReadOnlyRepository<TblProject> projectRepository,
            IReadOnlyRepository<TblVillage> villageRepository,
            IReadOnlyRepository<SystemIntegrator> sIRepository,
            IReadOnlyRepository<TblSite> siteRepository,
            IReadOnlyRepository<TblGrievance> grievanceRepository,
            IReadOnlyRepository<TblRole> roleRepository,
            IReadOnlyRepository<TblZonal> zonalRepository,
            IReadOnlyRepository<TblDistrictandZonal> DZonalRepository) : base(repository)
        {
            this.repository = repository;
            this.userrepository = userrepository;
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
            this.DZonalRepository = DZonalRepository;
        }
        public List<TblDistrict> AdminPanelDistrictList(long UserId)
        {
            var districts = new List<TblDistrict>();
            var districtList = new List<DistrictModel>();
            var user = repository.Get(UserId);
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
                var districtListbyZonalId = DZonalRepository.ListAll(d => d.ZonalId == user.ZonalId)
                                                            .Select(d => d.DistrictId)
                                                            .ToList();

                districts = distRepository.ListAll(d => districtListbyZonalId.Contains(d.Id));
            }

            return districts;
        }

        public VwAdminPanelUserModel AdminPanelUserDetail(long Id)
        {
            VwAdminPanelUserModel detail = new();

            var data = repository.Get(Id);

            if (data != null)
            {
                var DistrictName = "";
                if (data.DistrictId != 0)
                {
                    DistrictName = distRepository.Get((long)data.DistrictId).DistrictName;
                }

                var OfficeLevel = "";
                if (data.ZonalId == 0)
                {
                    OfficeLevel = "Head Office";
                }
                else if (data.ZonalId == -1)
                {
                    OfficeLevel = "District Office";
                }
                else
                {
                    OfficeLevel = "Zonal Office";
                }

                detail.Id = data.Id;
                detail.UserId = data.UserId;
                detail.UserName = data.UserName;
                detail.Password = data.Password;
                detail.District = DistrictName;
                detail.IsActive = data.IsActive;
                detail.OfficeLevel = OfficeLevel;
                detail.IsActive = data.IsActive;
                detail.CreatedBy = data.CreatedBy;
                detail.CreatedOn = data.CreatedOn;
                detail.UpdatedBy = data.UpdatedBy;
                detail.UpdatedOn = data.UpdatedOn;

            }

            return detail;
        }

        public List<VwAdminPanelUserModel> AdminPanelUserList()
        {
            var datas = repository.ListAll();

            List<VwAdminPanelUserModel> userList = new List<VwAdminPanelUserModel>();

            if (datas != null && datas.Any())
            {
                var districts = distRepository.ListAll(a => datas.Select(d => d.DistrictId).Contains(a.Id))
                                               .Select(p => new { p.Id, p.DistrictName })
                                               .ToList();

                var zonals = zonalRepository.ListAll(a => datas.Select(d => d.ZonalId).Contains(a.Id))
                                             .Select(p => new { p.Id, p.ZonalOffices })
                                             .ToList();

                foreach (var item in datas)
                {
                    var districtName = districts.FirstOrDefault(a => a.Id == item.DistrictId)?.DistrictName;
                    var ZoneName = "";
                    if (item.ZonalId == 0 || item.ZonalId == -1)
                    {
                        if (item.ZonalId == 0)
                        {
                            ZoneName = "Head Office";
                        }
                        else
                        {
                            ZoneName = "District Office " + districtName;
                        }
                    }
                    else
                    {
                        ZoneName = "Zonal Office " + zonals.FirstOrDefault(a => a.Id == item.DistrictId)?.ZonalOffices; ;
                    }
                    VwAdminPanelUserModel userModel = new VwAdminPanelUserModel
                    {
                        Id = item.Id,
                        UserName = item.UserName,
                        Password = item.Password,
                        District = districtName,
                        IsActive = item.IsActive,
                        OfficeLevel = ZoneName,
                        CreatedOn = item.CreatedOn
                    };

                    userList.Add(userModel);
                }
            }

            return userList;
        }


    }
}
