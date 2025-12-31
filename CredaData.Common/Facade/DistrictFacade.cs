using BSPL.Domain;
using BSPL.Facades;
using CredaData.Common.Model;
using DataModel;
using ElectionData.Client;
using System.Net;
using System.Reflection;

namespace CredaData.Common
{
    public class DistrictFacade : Facade<TblDistrict, DistrictModel>
    {
        IReadOnlyRepository<TblDistrict> repository;
        IReadOnlyRepository<TblGrievance> grievanceRepository;
        IReadOnlyRepository<TblUser> userRepository;
        IReadOnlyRepository<TblBlock> blockRepository;
        IReadOnlyRepository<TblVillage> villageRepository;
        IReadOnlyRepository<TblProject> projectRepository;
        IReadOnlyRepository<SystemIntegrator> sIRepository;
        IReadOnlyRepository<TblSite> siteRepository;
        IReadOnlyRepository<TblDistrictandZonal> DLRepository;
        IReadOnlyRepository<TblAdminPanelUser> adminPnlUserRepository;
        public DistrictFacade(IReadOnlyRepository<TblDistrict> repository,
            IReadOnlyRepository<TblUser> userRepository,
            IReadOnlyRepository<TblBlock> blockRepository,
            IReadOnlyRepository<TblProject> projectRepository,
            IReadOnlyRepository<TblVillage> villageRepository,
            IReadOnlyRepository<SystemIntegrator> sIRepository,
            IReadOnlyRepository<TblSite> siteRepository,
            IReadOnlyRepository<TblGrievance> grievanceRepository,
            IReadOnlyRepository<TblDistrictandZonal> DLRepository,
            IReadOnlyRepository<TblAdminPanelUser> adminPnlUserRepository) : base(repository)
        {
            this.repository = repository;
            this.userRepository = userRepository;
            this.blockRepository = blockRepository;
            this.projectRepository = projectRepository;
            this.villageRepository = villageRepository;
            this.villageRepository = villageRepository;
            this.sIRepository = sIRepository;
            this.siteRepository = siteRepository;
            this.grievanceRepository = grievanceRepository;
            this.DLRepository = DLRepository;
            this.adminPnlUserRepository = adminPnlUserRepository;
        }
        public List<TblDistrict> ListAll(long UserId)
        {
            List<TblDistrict> districts = new List<TblDistrict>();
            var user = userRepository.Get(UserId);
            if (user != null)
            {
                if (user.ZonalId == 0)
                {
                    districts = repository.ListAll();
                }
                else if (user.ZonalId == -1)
                {
                    districts = repository.ListAll(d => d.Id == user.DistrictId);
                }
                else
                {
                    var zonalList = userRepository.ListAll(d => d.MobileNumber == user.MobileNumber).Select(d => d.ZonalId).ToList();
                    var districtListbyZonalId = DLRepository.ListAll(d => zonalList.Contains(d.ZonalId)).Select(d => d.DistrictId).ToList();
                    districts = repository.ListAll(d => districtListbyZonalId.Contains(d.Id));
                }
                return districts;
            }
            else
            {
                return districts.OrderBy(d=>d.DistrictName).ToList();
            }
        }

        public List<TblDistrict> AdminPanelDistrictList(long UserId)
        {
            var districts = new List<TblDistrict>();
            var districtList = new List<DistrictModel>();
            var user = adminPnlUserRepository.Get(UserId);
            if (user.ZonalId == -1)
            {
                districts = repository.ListAll(d => d.Id == user.DistrictId);
            }
            else if (user.ZonalId == 0)
            {
                districts = repository.ListAll();
            }
            else
            {
                var districtListbyZonalId = DLRepository.ListAll(d => d.ZonalId == user.ZonalId)
                                                            .Select(d => d.DistrictId)
                                                            .ToList();

                districts = repository.ListAll(d => districtListbyZonalId.Contains(d.Id));
            }

            return districts;
        }
    }
}
