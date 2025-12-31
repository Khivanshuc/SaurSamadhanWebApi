using BSPL.Domain;
using BSPL.Facades;
using CredaData.Common.Model;
using DataModel;
using ElectionData.Client;
using System.Net;
using System.Reflection;

namespace CredaData.Common
{
    public class SSYInspectionIPFacade : Facade<TblSSYInspectionInProgress, SSYInspectionModel>
    {
        private IReadOnlyRepository<TblInspectionInProgress> inspectIPepository;
        private IReadOnlyRepository<TblSSYInspectionInProgress> ssyInspectIPepository;
        private IReadOnlyRepository<TblBlock> blockRepository;
        private IReadOnlyRepository<TblUser> userRepository;
        private IReadOnlyRepository<TblDistrict> distRepository;
        private IReadOnlyRepository<TblProject> projectRepository;
        private IReadOnlyRepository<TblSite> siteRepository;
        private IReadOnlyRepository<TblStage> stageRepository;
        private IReadOnlyRepository<TblDistrictandZonal> DLRepository;
        private IReadOnlyRepository<TblAdminPanelUser> adminPnlUserRepository;
        private IReadOnlyRepository<TblVillage> villageRepository;
        public SSYInspectionIPFacade(
            IReadOnlyRepository<TblInspectionInProgress> inspectIPepository,
            IReadOnlyRepository<TblSSYInspectionInProgress> ssyInspectIPepository,
            IReadOnlyRepository<TblBlock> blockRepository,
            IReadOnlyRepository<TblUser> userRepository,
            IReadOnlyRepository<TblDistrict> distRepository,
            IReadOnlyRepository<TblProject> projectRepository,
            IReadOnlyRepository<TblSite> siteRepository,
            IReadOnlyRepository<TblStage> stageRepository,
            IReadOnlyRepository<TblDistrictandZonal> dLRepository,
            IReadOnlyRepository<TblAdminPanelUser> adminPnlUserRepository,
            IReadOnlyRepository<TblVillage> villageRepository) : base(ssyInspectIPepository)
        {
            this.inspectIPepository = inspectIPepository;
            this.ssyInspectIPepository = ssyInspectIPepository;
            this.blockRepository = blockRepository;
            this.userRepository = userRepository;
            this.distRepository = distRepository;
            this.projectRepository = projectRepository;
            this.siteRepository = siteRepository;
            this.stageRepository = stageRepository;
            DLRepository = dLRepository;
            this.adminPnlUserRepository = adminPnlUserRepository;
            this.villageRepository = villageRepository;
        }


        public List<VwSSYInspectionIPModel> SSYInProgressList(long DistrictId, long BlockId, long VillageId, long SIId, long UserId, long WorkingStatus)
        {
            List<TblSSYInspectionInProgress> SSYIPs = new();

            var districtList = GetAdminPanelDistrictList(UserId);
            var districtIds = districtList.Select(dl => dl.Id).ToList();


            if (WorkingStatus == 0 && DistrictId == 0 && SIId == 0)
            {
                SSYIPs = ssyInspectIPepository.ListAll(d => d.IsFaulty == false && districtIds.Contains((long)d.DistrictId));
            }
            else if (WorkingStatus == 1 && DistrictId == 0 && SIId == 0)
            {
                SSYIPs = ssyInspectIPepository.ListAll(d => d.IsFaulty == true && districtIds.Contains((long)d.DistrictId));
            }

            else if (DistrictId != 0 && BlockId == 0 && VillageId == 0 && WorkingStatus == -1)//when you select District and all Blocks
            {
                SSYIPs = ssyInspectIPepository.ListAll(d => d.DistrictId == DistrictId);
            }
            else if (BlockId != 0 && VillageId == 0 && WorkingStatus == -1)//when you select District and Block
            {
                SSYIPs = ssyInspectIPepository.ListAll(b => b.BlockId == BlockId);
            }
            else if (VillageId != 0 && WorkingStatus == -1)
            {
                SSYIPs = ssyInspectIPepository.ListAll(b => b.VillageId == VillageId);
            }
            else if (DistrictId != 0 && BlockId == 0 && VillageId == 0 && WorkingStatus == 0)//when you select District and all Blocks
            {
                SSYIPs = ssyInspectIPepository.ListAll(d => d.DistrictId == DistrictId && d.IsFaulty == false);
            }
            else if (DistrictId != 0 && BlockId == 0 && VillageId == 0 && WorkingStatus == 1)//when you select District and all Blocks
            {
                SSYIPs = ssyInspectIPepository.ListAll(d => d.DistrictId == DistrictId && d.IsFaulty == true);
            }
            else if (BlockId != 0 && VillageId == 0 && WorkingStatus == 0)//when you select District and Block
            {
                SSYIPs = ssyInspectIPepository.ListAll(b => b.BlockId == BlockId && b.IsFaulty == false);
            }
            else if (BlockId != 0 && VillageId == 0 && WorkingStatus == 1)//when you select District and Block
            {
                SSYIPs = ssyInspectIPepository.ListAll(b => b.BlockId == BlockId && b.IsFaulty == true);
            }
            else if (VillageId != 0 && WorkingStatus == 0)
            {
                SSYIPs = ssyInspectIPepository.ListAll(b => b.VillageId == VillageId && b.IsFaulty == false);
            }
            else if (VillageId != 0 && WorkingStatus == 1)
            {
                SSYIPs = ssyInspectIPepository.ListAll(b => b.VillageId == VillageId && b.IsFaulty == true);
            }
            else
            {
                SSYIPs = ssyInspectIPepository.ListAll(d => districtIds.Contains((long)d.DistrictId));
            }

            List<VwSSYInspectionIPModel> SSYIPList = new List<VwSSYInspectionIPModel>();
            if (SSYIPs != null)
            {
                var districts = distRepository.ListAll(a => SSYIPs.Select(d => d.DistrictId).ToList().Contains(a.Id)).Select(p => new { p.Id, p.DistrictName }).ToList();
                var blocks = blockRepository.ListAll(a => SSYIPs.Select(d => d.BlockId).ToList().Contains(a.Id)).Select(p => new { p.Id, p.BlockName }).ToList();
                var villages = villageRepository.ListAll(a => SSYIPs.Select(d => d.VillageId).ToList().Contains(a.Id)).Select(p => new { p.Id, p.VillageName }).ToList();
                //var sites = siteRepository.ListAll(a => SSYIPs.Select(d => d.SiteId).ToList().Contains(a.Id)).Select(p => new { p.Id, p.SiteName }).ToList();
                var projects = projectRepository.ListAll(a => SSYIPs.Select(d => d.ProjectId).ToList().Contains(a.Id)).Select(p => new { p.Id, p.ProjectName }).ToList();
                foreach (var item in SSYIPs)
                {
                    var DistrictName = districts.Where(a => a.Id == item.DistrictId).FirstOrDefault()?.DistrictName;
                    var BlockName = blocks.Where(a => a.Id == item.BlockId).FirstOrDefault()?.BlockName;
                    var VillageName = villages.Where(a => a.Id == item.VillageId).FirstOrDefault()?.VillageName;
                    //var SiteName = sites.Where(a => a.Id == item.SiteId).FirstOrDefault()?.SiteName;
                    var ProjectName = projects.Where(a => a.Id == item.ProjectId).FirstOrDefault()?.ProjectName;
                    VwSSYInspectionIPModel data = new VwSSYInspectionIPModel();
                    data.Id = item.Id;
                    if (DistrictName != null)
                    {
                        data.District = DistrictName;
                    }
                    if (BlockName != null)
                    {
                        data.Block = BlockName;
                    }
                    if (VillageName != null)
                    {
                        data.Village = VillageName;
                    }
                    if (ProjectName != null)
                    {
                        data.Project = ProjectName;
                    }
                    data.PlaceorBeneficiaryName = item.PlaceorBeneficiaryName;
                    data.UpdatedBy = item.UpdatedBy;
                    data.SIName = "Not Exist";
                    data.UpdatedOn = (DateTime)item.UpdatedOn;
                    SSYIPList.Add(data);
                }
            }
            return SSYIPList;
        }

        public int GetProjectCount(long UserId, long ProjecId)
        {
            var user = userRepository.Get(UserId);
            int count = 0;
            if (user != null)
            {
                if (user.ZonalId == 0)
                {
                    count = inspectIPepository.Count(d => d.ProjectId == ProjecId);
                    if (ProjecId != 10)
                    {
                        count = inspectIPepository.Count(d => d.ProjectId == ProjecId);
                    }
                    else
                    {
                        count = ssyInspectIPepository.Count();
                    }
                }
                else if (user.ZonalId == -1)
                {
                    if (ProjecId != 10)
                    {
                        count = inspectIPepository.Count(d => d.DistrictId == user.DistrictId && d.ProjectId == ProjecId);
                    }
                    else
                    {
                        count = ssyInspectIPepository.Count(d => d.DistrictId == user.DistrictId);
                    }
                }
                else
                {
                    var zonalList = userRepository.ListAll(d => d.MobileNumber == user.MobileNumber).Select(d => d.ZonalId).ToList();
                    var districtListbyZonalId = DLRepository.ListAll(d => zonalList.Contains(d.ZonalId)).Select(d => d.DistrictId).ToList();
                    if (ProjecId != 10)
                    {
                        count = inspectIPepository.Count(d => districtListbyZonalId.Contains(d.DistrictId) && d.ProjectId == ProjecId);
                    }
                    else
                    {
                        count = ssyInspectIPepository.Count(d => districtListbyZonalId.Contains(d.DistrictId));
                    }
                }
                return count;
            }
            else
            {
                return count;
            }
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

        public static Dictionary<string, byte[]> ExtractByteData(TblSSYInspectionInProgress stage)
        {
            var byteData = new Dictionary<string, byte[]>();
            var byteProperties = typeof(TblSSYInspectionInProgress).GetProperties()
                .Where(prop => prop.PropertyType == typeof(byte[]));

            foreach (var prop in byteProperties)
            {
                var data = prop.GetValue(stage) as byte[];
                if (data != null && data.Length > 0)
                {
                    byteData.Add(prop.Name, data);
                }
            }

            return byteData;
        }


        public static void ClearByteProperties(TblSSYInspectionInProgress stage)
        {
            var byteProperties = typeof(TblSSYInspectionInProgress).GetProperties()
                .Where(prop => prop.PropertyType == typeof(byte[]));

            foreach (var prop in byteProperties)
            {
                prop.SetValue(stage, null);
            }
        }
        public static void SaveByteColumnsToSubfolders(Dictionary<string, byte[]> byteData, string baseDirectory, long stageId)
        {
            foreach (var entry in byteData)
            {
                string subfolderPath = Path.Combine(baseDirectory, entry.Key);

                if (!Directory.Exists(subfolderPath))
                {
                    Directory.CreateDirectory(subfolderPath);
                }

                string filePath = Path.Combine(subfolderPath, stageId + ".jpg");
                File.WriteAllBytes(filePath, entry.Value);
            }
        }

        public static void LoadByteDataFromSubfolders(TblSSYInspectionInProgress stage, string baseDirectory, long stageId)
        {
            var byteProperties = typeof(TblSSYInspectionInProgress).GetProperties()
                .Where(prop => prop.PropertyType == typeof(byte[]));

            foreach (var prop in byteProperties)
            {
                string subfolderPath = Path.Combine(baseDirectory, prop.Name);
                string filePath = Path.Combine(subfolderPath, stageId + ".jpg");

                if (File.Exists(filePath))
                {
                    byte[] imageData = File.ReadAllBytes(filePath);
                    prop.SetValue(stage, imageData);
                }
            }
        }
        public List<DownloadSSYInspectionIPListModel> SSYInProgressDownloadProjectList(long DistrictId, long BlockId, long VillageId, long SIId, long UserId, long WorkingStatus)
        {
            List<TblSSYInspectionInProgress> SSYIPs = new();

            var districtList = GetAdminPanelDistrictList(UserId);
            var districtIds = districtList.Select(dl => dl.Id).ToList();


            if (WorkingStatus == 0 && DistrictId == 0 && SIId == 0)
            {
                SSYIPs = ssyInspectIPepository.ListAll(d => d.IsFaulty == false && districtIds.Contains((long)d.DistrictId));
            }
            else if (WorkingStatus == 1 && DistrictId == 0 && SIId == 0)
            {
                SSYIPs = ssyInspectIPepository.ListAll(d => d.IsFaulty == true && districtIds.Contains((long)d.DistrictId));
            }

            else if (DistrictId != 0 && BlockId == 0 && VillageId == 0 && WorkingStatus == -1)//when you select District and all Blocks
            {
                SSYIPs = ssyInspectIPepository.ListAll(d => d.DistrictId == DistrictId);
            }
            else if (BlockId != 0 && VillageId == 0 && WorkingStatus == -1)//when you select District and Block
            {
                SSYIPs = ssyInspectIPepository.ListAll(b => b.BlockId == BlockId);
            }
            else if (VillageId != 0 && WorkingStatus == -1)
            {
                SSYIPs = ssyInspectIPepository.ListAll(b => b.VillageId == VillageId);
            }
            else if (DistrictId != 0 && BlockId == 0 && VillageId == 0 && WorkingStatus == 0)//when you select District and all Blocks
            {
                SSYIPs = ssyInspectIPepository.ListAll(d => d.DistrictId == DistrictId && d.IsFaulty == false);
            }
            else if (DistrictId != 0 && BlockId == 0 && VillageId == 0 && WorkingStatus == 1)//when you select District and all Blocks
            {
                SSYIPs = ssyInspectIPepository.ListAll(d => d.DistrictId == DistrictId && d.IsFaulty == true);
            }
            else if (BlockId != 0 && VillageId == 0 && WorkingStatus == 0)//when you select District and Block
            {
                SSYIPs = ssyInspectIPepository.ListAll(b => b.BlockId == BlockId && b.IsFaulty == false);
            }
            else if (BlockId != 0 && VillageId == 0 && WorkingStatus == 1)//when you select District and Block
            {
                SSYIPs = ssyInspectIPepository.ListAll(b => b.BlockId == BlockId && b.IsFaulty == true);
            }
            else if (VillageId != 0 && WorkingStatus == 0)
            {
                SSYIPs = ssyInspectIPepository.ListAll(b => b.VillageId == VillageId && b.IsFaulty == false);
            }
            else if (VillageId != 0 && WorkingStatus == 1)
            {
                SSYIPs = ssyInspectIPepository.ListAll(b => b.VillageId == VillageId && b.IsFaulty == true);
            }
            else
            {
                SSYIPs = ssyInspectIPepository.ListAll(d => districtIds.Contains((long)d.DistrictId));
            }

            List<DownloadSSYInspectionIPListModel> SSYIPList = new List<DownloadSSYInspectionIPListModel>();
            if (SSYIPs != null)
            {
                var districts = distRepository.ListAll(a => SSYIPs.Select(d => d.DistrictId).ToList().Contains(a.Id)).Select(p => new { p.Id, p.DistrictName }).ToList();
                var blocks = blockRepository.ListAll(a => SSYIPs.Select(d => d.BlockId).ToList().Contains(a.Id)).Select(p => new { p.Id, p.BlockName }).ToList();
                var villages = villageRepository.ListAll(a => SSYIPs.Select(d => d.VillageId).ToList().Contains(a.Id)).Select(p => new { p.Id, p.VillageName }).ToList();
                //var sites = siteRepository.ListAll(a => SSYIPs.Select(d => d.SiteId).ToList().Contains(a.Id)).Select(p => new { p.Id, p.SiteName }).ToList();
                var projects = projectRepository.ListAll(a => SSYIPs.Select(d => d.ProjectId).ToList().Contains(a.Id)).Select(p => new { p.Id, p.ProjectName }).ToList();
                var stages = stageRepository.ListAll(a => SSYIPs.Select(d => d.StageId).ToList().Contains(a.Id)).Select(p => new { p.Id, p.StageName }).ToList();

                foreach (var item in SSYIPs)
                {
                    var DistrictName = districts.Where(a => a.Id == item.DistrictId).FirstOrDefault()?.DistrictName;
                    var BlockName = blocks.Where(a => a.Id == item.BlockId).FirstOrDefault()?.BlockName;
                    var VillageName = villages.Where(a => a.Id == item.VillageId).FirstOrDefault()?.VillageName;
                    //var SiteName = sites.Where(a => a.Id == item.SiteId).FirstOrDefault()?.SiteName;
                    var ProjectName = projects.Where(a => a.Id == item.ProjectId).FirstOrDefault()?.ProjectName;
                    var StageName = stages.Where(a => a.Id == item.StageId).FirstOrDefault()?.StageName;
                    var PhaseName = "";
                    if (item.PhaseId == 1)
                    {
                        PhaseName = "Phase 4";
                    }
                    else if (item.PhaseId == 2)
                    {
                        PhaseName = "Phase 5";
                    }
                    else if (item.PhaseId == 3)
                    {
                        PhaseName = "Phase 6";
                    }
                    else if (item.PhaseId == 4)
                    {
                        PhaseName = "Phase 7";
                    }
                    else if (item.PhaseId == 5)
                    {
                        PhaseName = "Phase 8";
                    }
                    DownloadSSYInspectionIPListModel data = new DownloadSSYInspectionIPListModel();

                    data.Id = item.Id;
                    if (DistrictName != null)
                    {
                        data.DistrictName = DistrictName;
                    }
                    if (BlockName != null)
                    {
                        data.BlockName = BlockName;
                    }
                    if (VillageName != null)
                    {
                        data.VillageName = VillageName;
                    }
                    if (ProjectName != null)
                    {
                        data.ProjectName = ProjectName;
                    }
                    data.StageName = StageName;
                    data.PlaceorBeneficiaryName = item.PlaceorBeneficiaryName;
                    data.PlaceorBeneficiaryId = item.PlaceorBeneficiaryId;
                    data.PhaseName = PhaseName;
                    data.IsComplete = (bool)item.IsComplete ? "Working" : "Not Working";
                    data.IsFaulty = (bool)item.IsFaulty ? "Working" : "Not Working";
                    data.Remarks = item.Remarks;
                    data.GeoTag = item.GeoTag;
                    data.GeoTagImage = item.GeoTagImage != null ? Convert.ToBase64String(item.GeoTagImage) : null;
                    data.UpdatedBy = item.UpdatedBy;
                    data.UpdatedOn = (DateTime)item.UpdatedOn;


                    SSYIPList.Add(data);
                }
            }
            return SSYIPList;
        }

    }
}
