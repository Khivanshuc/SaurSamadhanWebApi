using BSPL.Domain;
using BSPL.Facades;
using CredaData.Common.Model;
using DataModel;
using ElectionData.Client;
using System.Net;
using System.Reflection;

namespace CredaData.Common
{
    public class BlockFacade : Facade<TblBlock, BlockModel>
    {
        IReadOnlyRepository<TblBlock> repository;
        IReadOnlyRepository<TblGrievance> grievanceRepository;
        IReadOnlyRepository<TblUser> userRepository;
        IReadOnlyRepository<TblDistrict> distRepository;
        IReadOnlyRepository<TblVillage> villageRepository;
        IReadOnlyRepository<TblProject> projectRepository;
        IReadOnlyRepository<SystemIntegrator> sIRepository;
        IReadOnlyRepository<TblSite> siteRepository;
        IReadOnlyRepository<TblDistrictandZonal> DLRepository;

        public BlockFacade(IReadOnlyRepository<TblBlock> repository,
            IReadOnlyRepository<TblUser> userRepository,
            IReadOnlyRepository<TblDistrict> distRepository,
            IReadOnlyRepository<TblProject> projectRepository,
            IReadOnlyRepository<TblVillage> villageRepository,
            IReadOnlyRepository<SystemIntegrator> sIRepository,
            IReadOnlyRepository<TblSite> siteRepository,
            IReadOnlyRepository<TblGrievance> grievanceRepository,
            IReadOnlyRepository<TblDistrictandZonal> dLRepository) : base(repository)
        {
            this.repository = repository;
            this.userRepository = userRepository;
            this.distRepository = distRepository;
            this.projectRepository = projectRepository;
            this.villageRepository = villageRepository;
            this.villageRepository = villageRepository;
            this.sIRepository = sIRepository;
            this.siteRepository = siteRepository;
            this.grievanceRepository = grievanceRepository;
            DLRepository = dLRepository;
        }
        public List<AreaBasedGrievanceCountModel> BlockWiseGrivence(long DistrictId, string StatusName)
        {
            var grievanceData = grievanceRepository.ListAll().Where(d=>d.DistrictId==DistrictId);
            var block = repository.ListAll().Where(b=>b.DistrictId==DistrictId);
            List<AreaBasedGrievanceCountModel> result = new List<AreaBasedGrievanceCountModel>();
            if (StatusName.ToLower() == "total")
            {
                result = block.Select(d => new AreaBasedGrievanceCountModel { Id = d.Id, AreaName = d.BlockName, GrievanceCount = grievanceData.Where(g => g.BlockId == d.Id && g.IsDeleted==false).Count() }).ToList();
            }
            else
            {
                result = block.Select(d => new AreaBasedGrievanceCountModel { Id = d.Id, AreaName = d.BlockName, GrievanceCount = grievanceData.Where(g => g.BlockId == d.Id && g.IsDeleted == false && g.GrievanceStatus.ToLower()==StatusName.ToLower())?.Count() }).ToList();
            }
            return result;
        }
        public List<TblBlock> ListAll(long UserId)
        {
            var user = userRepository.Get(UserId);
            List<TblBlock> blocks = new List<TblBlock>();
            if (user != null)
            {
                if (user.ZonalId == 0)
                {
                    blocks = repository.ListAll();
                }
                else if (user.ZonalId == -1)
                {
                    blocks = repository.ListAll(d => d.DistrictId == user.DistrictId);
                }
                else
                {
                    var zonalList = userRepository.ListAll(d => d.MobileNumber == user.MobileNumber).Select(d => d.ZonalId).ToList();
                    var districtListbyZonalId = DLRepository.ListAll(d => zonalList.Contains(d.ZonalId)).Select(d => d.DistrictId).ToList();
                    blocks = repository.ListAll(d => districtListbyZonalId.Contains(d.DistrictId));
                }
                return blocks.OrderBy(a=>a.BlockName).ToList();
            }
            else
            {
                return blocks;
            }
        }
    }
}
