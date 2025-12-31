using BSPL.Domain;
using BSPL.Facades;
using CredaData.Common.Model;
using DataModel;
using ElectionData.Client;
using System.Linq;
using System.Net;
using System.Reflection;

namespace CredaData.Common
{
    public class SiteFacade : Facade<TblSite, SiteModel>
    {
        IReadOnlyRepository<TblUser> userRepository;
        IReadOnlyRepository<TblBlock> blockRepository;
        IReadOnlyRepository<TblDistrict> distRepository;
        IReadOnlyRepository<TblVillage> villageRepository;
        IReadOnlyRepository<TblSite> siteRepository;
        IReadOnlyRepository<TblDistrictandZonal> DLRepository;
        public SiteFacade(IReadOnlyRepository<TblDistrictandZonal> DLRepository,
            IReadOnlyRepository<TblUser> userRepository,
            IReadOnlyRepository<TblBlock> blockRepository,
            IReadOnlyRepository<TblDistrict> distRepository,
            IReadOnlyRepository<TblVillage> villageRepository,
            IReadOnlyRepository<TblSite> siteRepository) : base(siteRepository)
        {
            this.userRepository = userRepository;
            this.blockRepository = blockRepository;
            this.distRepository = distRepository;
            this.villageRepository = villageRepository;
            this.villageRepository = villageRepository;
            this.siteRepository = siteRepository;
            this.DLRepository = DLRepository;
        }
        public List<VwSiteModel> ListofSites(long DistrictId, long BlockId, long VillageId)
        {
            List<TblSite> sites = new();
            List<VwSiteModel> sitesModel = new List<VwSiteModel>();
            if (DistrictId != 0)
            {
                sites = siteRepository.ListAll(a => a.DistrictId == DistrictId).ToList();
            }
            else if (BlockId != 0)
            {
                sites = siteRepository.ListAll(a => a.BlockId == BlockId).ToList();
            }
            else if (VillageId != 0)
            {
                sites = siteRepository.ListAll(a => a.VillageId == VillageId).ToList();
            }
            else
            {
                sites = siteRepository.ListAll().ToList();
            }
            foreach (var site in sites)
            {
                try
                {
                    var dist = distRepository.Get(site.DistrictId ?? -1);
                    var block = blockRepository.Get(site.BlockId ?? -1);
                    var village = villageRepository.Get(site.VillageId ?? -1);

                    VwSiteModel vwSiteModel = new VwSiteModel
                    {
                        SiteId = site.Id,
                        SiteName = site.SiteName,
                        DistrictName = dist?.DistrictName ?? "Unknown District",
                        BlockName = block.BlockName,
                        VillageName = village?.VillageName ?? "Unknown Village"
                    };
                    sitesModel.Add(vwSiteModel);
                }
                catch (Exception ex)
                {
                    // Log the exception or handle it as needed
                    throw new Exception(ex.Message);
                }
            }
            return sitesModel.OrderBy(a => a.SiteName).ToList();
        }
        public List<TblSite> ListAll(long UserId)
        {
            var user = userRepository.Get(UserId);
            List<TblSite> sites = new List<TblSite>();
            if (user != null)
            {
                if (user.ZonalId == 0)
                {
                    sites = siteRepository.ListAll();
                }
                else if (user.ZonalId == -1)
                {
                    sites = siteRepository.ListAll(d => d.DistrictId == user.DistrictId);
                }
                else
                {
                    var zonalList = userRepository.ListAll(d => d.MobileNumber == user.MobileNumber).Select(d => d.ZonalId).ToList();
                    var districtListbyZonalId = DLRepository.ListAll(d => zonalList.Contains(d.ZonalId)).Select(d => d.DistrictId).ToList();
                    sites = siteRepository.ListAll(d => districtListbyZonalId.Contains(d.DistrictId));
                }
                return sites.OrderBy(a => a.SiteName).ToList();
            }
            else
            {
                return sites;
            }
        }
        public List<TblSite> VillageSiteList(long VillageId)
        {
            List<TblSite> sites = new List<TblSite>();

            var siteList = siteRepository.ListAll(a => a.VillageId == VillageId);

            return siteList;
        }
    }
}
