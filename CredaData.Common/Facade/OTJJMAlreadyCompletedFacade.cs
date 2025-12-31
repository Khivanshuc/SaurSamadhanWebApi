using BSPL.Domain;
using BSPL.Facades;
using CredaData.Common.Model;
using DataModel;
using ElectionData.Client;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Reflection;

namespace CredaData.Common
{
    public class OTJJMAlreadyCompletedFacade : Facade<TblOtherThanJJMalreadyCompleted, OTJJMAlreadyCompletedModel>
    {
        private IReadOnlyRepository<TblOtherThanJJMalreadyCompleted> otjjmrepository;
        private IReadOnlyRepository<TblBlock> blockRepository;
        private IReadOnlyRepository<TblUser> userRepository;
        private IReadOnlyRepository<TblDistrict> distRepository;
        private IReadOnlyRepository<TblProject> projectRepository;
        private IReadOnlyRepository<TblSite> siteRepository;
        private IReadOnlyRepository<TblStage> stageRepository;
        private IReadOnlyRepository<TblDistrictandZonal> DLRepository;
        private IReadOnlyRepository<TblVillage> villageRepository;
        private IReadOnlyRepository<TblAdminPanelUser> adminPnlUserRepository;

        public OTJJMAlreadyCompletedFacade(IReadOnlyRepository<TblOtherThanJJMalreadyCompleted> otjjmrepository,
            IReadOnlyRepository<TblBlock> blockRepository,
            IReadOnlyRepository<TblUser> userRepository,
            IReadOnlyRepository<TblDistrict> distRepository,
            IReadOnlyRepository<TblProject> projectRepository,
            IReadOnlyRepository<TblSite> siteRepository,
            IReadOnlyRepository<TblStage> stageRepository,
            IReadOnlyRepository<TblDistrictandZonal> dLRepository,
            IReadOnlyRepository<TblVillage> villageRepository,
            IReadOnlyRepository<TblAdminPanelUser> adminPnlUserRepository) : base(otjjmrepository)
        {
            this.otjjmrepository = otjjmrepository;
            this.blockRepository = blockRepository;
            this.userRepository = userRepository;
            this.distRepository = distRepository;
            this.projectRepository = projectRepository;
            this.siteRepository = siteRepository;
            this.stageRepository = stageRepository;
            DLRepository = dLRepository;
            this.villageRepository = villageRepository;
            this.adminPnlUserRepository = adminPnlUserRepository;
        }
        public List<ProjectModel> ListofProjects(long DistrictId, long BlockId)
        {
            List<ProjectModel> projects = new List<ProjectModel>();
            if (DistrictId != 0)
            {
                projects = otjjmrepository.ListAll(d => d.DistrictId == DistrictId).Select(d => new ProjectModel { Id = d.Id, InspectedBy = d.UpdatedBy }).ToList();
            }
            else if (BlockId != 0)
            {
                projects = otjjmrepository.ListAll(d => d.BlockId == BlockId).Select(d => new ProjectModel { Id = d.Id, InspectedBy = d.UpdatedBy }).ToList();
            }
            else
            {
                projects = otjjmrepository.ListAll().Select(d => new ProjectModel { Id = d.Id, InspectedBy = d.UpdatedBy }).ToList();
            }
            return projects;
        }
        public int ListAll(long UserId)
        {
            var user = userRepository.Get(UserId);
            if (user != null)
            {
                int count = 0;
                if (user.ZonalId == 0)
                {
                    count = otjjmrepository.Count();
                }
                else if (user.ZonalId == -1)
                {
                    count = otjjmrepository.Count(d => d.DistrictId == user.DistrictId);
                }
                else
                {
                    var zonalList = userRepository.ListAll(d => d.MobileNumber == user.MobileNumber).Select(d => d.ZonalId).ToList();
                    var districtListbyZonalId = DLRepository.ListAll(d => zonalList.Contains(d.ZonalId)).Select(d => d.DistrictId).ToList();
                    count = otjjmrepository.Count(d => districtListbyZonalId.Contains(d.DistrictId));
                }
                return count;
            }
            else
            {
                int count = 0;
                return count;
            }
        }
        public List<ProjectModel> ListofProjects(long DistrictId, long BlockId, long UserId)
        {
            List<ProjectModel> projects = new List<ProjectModel>();
            var user = userRepository.Get(UserId);
            if (user != null)
            {
                if (user.ZonalId == 0)
                {
                    projects = otjjmrepository.ListAll().Select(d => new ProjectModel { Id = d.Id, InspectedBy = d.UpdatedBy }).ToList();
                }
                else if (user.ZonalId == -1)
                {
                    projects = otjjmrepository.ListAll(d => d.DistrictId == user.DistrictId).Select(d => new ProjectModel { Id = d.Id, InspectedBy = d.UpdatedBy }).ToList();
                }
                else
                {
                    var zonalList = userRepository.ListAll(d => d.MobileNumber == user.MobileNumber).Select(d => d.ZonalId).ToList();
                    var districtListbyZonalId = DLRepository.ListAll(d => zonalList.Contains(d.ZonalId)).Select(d => d.DistrictId).ToList();
                    projects = otjjmrepository.ListAll(d => districtListbyZonalId.Contains(d.DistrictId)).Select(d => new ProjectModel { Id = d.Id, InspectedBy = d.UpdatedBy }).ToList();

                }
                return projects;
            }
            else
            {
                return projects;
            }
        }
        //Admin
        public List<VwAlreadyCompletedModel> OTJJMACList(long DistrictId, long BlockId, long VillageId, long SIId, long UserId, long WorkingStatus)
        {
            List<TblOtherThanJJMalreadyCompleted> OTJJMACs = new();

            var districtList = GetAdminPanelDistrictList(UserId);
            var districtIds = districtList.Select(dl => dl.Id).ToList();


            if (WorkingStatus == 0 && DistrictId == 0 && SIId == 0)
            {
                OTJJMACs = otjjmrepository.ListAll(d => d.IsSystemWorking == false && districtIds.Contains((long)d.DistrictId));
            }
            else if (WorkingStatus == 1 && DistrictId == 0 && SIId == 0)
            {
                OTJJMACs = otjjmrepository.ListAll(d => d.IsSystemWorking == true && districtIds.Contains((long)d.DistrictId));
            }
            else if (SIId != 0 && WorkingStatus == -1)
            {
                OTJJMACs = otjjmrepository.ListAll(d => d.SIId == SIId && districtIds.Contains((long)d.DistrictId));
            }
            else if (SIId != 0 && WorkingStatus == 0)
            {
                OTJJMACs = otjjmrepository.ListAll(d => d.SIId == SIId && d.IsSystemWorking == false && districtIds.Contains((long)d.DistrictId));
            }
            else if (SIId != 0 && WorkingStatus == 1)
            {
                OTJJMACs = otjjmrepository.ListAll(d => d.SIId == SIId && d.IsSystemWorking == true && districtIds.Contains((long)d.DistrictId));
            }
            else if (DistrictId != 0 && BlockId == 0 && VillageId == 0 && WorkingStatus == -1)//when you select District and all Blocks
            {
                OTJJMACs = otjjmrepository.ListAll(d => d.DistrictId == DistrictId);
            }
            else if (BlockId != 0 && VillageId == 0 && WorkingStatus == -1)//when you select District and Block
            {
                OTJJMACs = otjjmrepository.ListAll(b => b.BlockId == BlockId);
            }
            else if (VillageId != 0 && WorkingStatus == -1)
            {
                OTJJMACs = otjjmrepository.ListAll(b => b.VillageId == VillageId);
            }
            else if (DistrictId != 0 && BlockId == 0 && VillageId == 0 && WorkingStatus == 0)//when you select District and all Blocks
            {
                OTJJMACs = otjjmrepository.ListAll(d => d.DistrictId == DistrictId && d.IsSystemWorking == false);
            }
            else if (DistrictId != 0 && BlockId == 0 && VillageId == 0 && WorkingStatus == 1)//when you select District and all Blocks
            {
                OTJJMACs = otjjmrepository.ListAll(d => d.DistrictId == DistrictId && d.IsSystemWorking == true);
            }
            else if (BlockId != 0 && VillageId == 0 && WorkingStatus == 0)//when you select District and Block
            {
                OTJJMACs = otjjmrepository.ListAll(b => b.BlockId == BlockId && b.IsSystemWorking == false);
            }
            else if (BlockId != 0 && VillageId == 0 && WorkingStatus == 1)//when you select District and Block
            {
                OTJJMACs = otjjmrepository.ListAll(b => b.BlockId == BlockId && b.IsSystemWorking == true);
            }
            else if (VillageId != 0 && WorkingStatus == 0)
            {
                OTJJMACs = otjjmrepository.ListAll(b => b.VillageId == VillageId && b.IsSystemWorking == false);
            }
            else if (VillageId != 0 && WorkingStatus == 1)
            {
                OTJJMACs = otjjmrepository.ListAll(b => b.VillageId == VillageId && b.IsSystemWorking == true);
            }
            else
            {
                OTJJMACs = otjjmrepository.ListAll(d => districtIds.Contains((long)d.DistrictId));
            }

            List<VwAlreadyCompletedModel> OTJJMACList = new List<VwAlreadyCompletedModel>();
            if (OTJJMACs != null)
            {
                var districts = distRepository.ListAll(a => OTJJMACs.Select(d => d.DistrictId).ToList().Contains(a.Id)).Select(p => new { p.Id, p.DistrictName }).ToList();
                var blocks = blockRepository.ListAll(a => OTJJMACs.Select(d => d.BlockId).ToList().Contains(a.Id)).Select(p => new { p.Id, p.BlockName }).ToList();
                var villages = villageRepository.ListAll(a => OTJJMACs.Select(d => d.VillageId).ToList().Contains(a.Id)).Select(p => new { p.Id, p.VillageName }).ToList();
                var sites = siteRepository.ListAll(a => OTJJMACs.Select(d => d.SiteId).ToList().Contains(a.Id)).Select(p => new { p.Id, p.SiteName }).ToList();
                var projects = projectRepository.ListAll(a => OTJJMACs.Select(d => d.ProjectId).ToList().Contains(a.Id)).Select(p => new { p.Id, p.ProjectName }).ToList();

                foreach (var item in OTJJMACs)
                {
                    var DistrictName = districts.Where(a => a.Id == item.DistrictId).FirstOrDefault()?.DistrictName;
                    var BlockName = blocks.Where(a => a.Id == item.BlockId).FirstOrDefault()?.BlockName;
                    var VillageName = villages.Where(a => a.Id == item.VillageId).FirstOrDefault()?.VillageName;
                    var SiteName = sites.Where(a => a.Id == item.SiteId).FirstOrDefault()?.SiteName;
                    var ProjectName = projects.Where(a => a.Id == item.ProjectId).FirstOrDefault()?.ProjectName;
                    VwAlreadyCompletedModel data = new VwAlreadyCompletedModel();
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
                    data.Site = SiteName;
                    data.UpdatedBy = item.UpdatedBy;
                    data.SIName = data.SIName;
                    data.IsSystemWorking = (bool)item.IsSystemWorking;
                    data.UpdatedOn = (DateTime)item.UpdatedOn;
                    OTJJMACList.Add(data);
                }
            }
            return OTJJMACList;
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
        public VwOTJJMAlreadyCompletedDetailModel GetOTJJMProject(long Id)
        {
            VwOTJJMAlreadyCompletedDetailModel data = new();
            var OTJJM = otjjmrepository.Get(Id);
            if (OTJJM != null)
            {
                // Define the base directory inside the "ImageFolder"
                string baseDirectory = Path.Combine("ImageFolder", "OtherThanJJMImages");

                // Load the byte data from the respective subfolders and populate the model
                LoadByteDataFromSubfolders(OTJJM, baseDirectory, OTJJM.Id);
            }
            if (OTJJM == null)
            {
                return data;
            }
            var site = siteRepository.Get((long)OTJJM.SiteId);
            var dist = distRepository.Get((long)OTJJM.DistrictId);
            var block = blockRepository.Get((long)OTJJM.BlockId);
            var village = villageRepository.Get((long)OTJJM.VillageId);
            var project = projectRepository.Get((long)OTJJM.ProjectId);
            data.Id = OTJJM.Id;
            data.User = OTJJM.UpdatedBy;
            if (dist != null)
            {
                data.District = dist.DistrictName;
            }
            if (block != null)
            {
                data.Block = block.BlockName;
            }
            if (village != null)
            {
                data.Village = village.VillageName;
            }
            if (site != null)
            {
                data.Site = site.SiteName;
            }
            if (project != null)
            {
                data.Project = project.ProjectName;
            }
            data.SIName = OTJJM.SIName;
            data.InspectionDate = (DateTime)OTJJM.InspectionDate;
            data.IsSystemWorking = (bool)OTJJM.IsSystemWorking;
            data.IsSystemWorkingRemark = OTJJM.IsSystemWorkingRemark;
            data.IsPumpWorking = (bool)OTJJM.IsPumpWorking;
            data.IsControllerWorking = (bool)OTJJM.IsControllerWorking;
            data.SystemLayout = OTJJM.SystemLayout;
            data.PanelMake = OTJJM.PanelMake;
            data.PanelVolt = (bool)OTJJM.PanelVolt;
            data.PanelCapacity = OTJJM.PanelCapacity;
            data.NumberOfPanel = OTJJM.NumberOfPanel;
            data.ControllerMake = OTJJM.ControllerMake;

            data.PanelVolt = (bool)OTJJM.PanelVolt;
            data.PanelCapacity = OTJJM.PanelCapacity;
            data.NumberOfPanel = OTJJM.NumberOfPanel;
            data.ControllerMake = OTJJM.ControllerMake;
            data.PumpMake = OTJJM.PumpMake;
            data.IsHandpumpWorking = (bool)OTJJM.IsHandpumpWorking;
            data.StandpostCondition = (bool)OTJJM.StandpostCondition;
            data.IsSystemWorking = (bool)OTJJM.IsSystemWorking;
            data.DefectiveNumberOfModules = OTJJM.DefectiveNumberOfModules;
            data.IsSystemClean = (bool)OTJJM.IsSystemClean;
            data.IsTapWorking = (bool)OTJJM.IsTapWorking;
            data.IsWaterTankLeaking = (bool)OTJJM.IsWaterTankLeaking;
            data.IsTankLidPresent = (bool)OTJJM.IsTankLidPresent;
            data.IsSensorWorking = (bool)OTJJM.IsSensorWorking;
            data.IsUnionWorking = (bool)OTJJM.IsUnionWorking;
            data.IsNippleWorking = (bool)OTJJM.IsNippleWorking;
            data.IsSocketWorking = (bool)OTJJM.IsSocketWorking;
            data.IsGateValveWorking = (bool)OTJJM.IsGateValveWorking;
            data.IsCableWorking = (bool)OTJJM.IsCableWorking;
            data.IsRopeWireWorking = (bool)OTJJM.IsRopeWireWorking;
            data.IsStandPostCorrectionNeeded = (bool)OTJJM.IsStandPostCorrectionNeeded;
            data.LastWaterTankCleanDate = (DateTime)OTJJM.LastWaterTankCleanDate;
            data.GeoTag = OTJJM.GeoTag;

            data.ImageWithFunctionality = OTJJM.ImageWithFunctionality != null ? Convert.ToBase64String(OTJJM.ImageWithFunctionality) : null;
            data.ImageWithFunctionalityType = OTJJM.ImageWithFunctionalityType;

            data.UpdatedBy = OTJJM.UpdatedBy;
            data.UpdatedOn = (DateTime)OTJJM.UpdatedOn;
            data.IsUploaded = (bool)OTJJM.IsUploaded;
            data.Status = OTJJM.Status;
            data.AssignedDate = (DateTime)OTJJM.AssignedDate;
            data.AssignedTo = (long)OTJJM.AssignedTo;
            data.SIId = (long)OTJJM.SIId;
            return data;
        }

        public static Dictionary<string, byte[]> ExtractByteData(TblOtherThanJJMalreadyCompleted stage)
        {
            var byteData = new Dictionary<string, byte[]>();
            var byteProperties = typeof(TblOtherThanJJMalreadyCompleted).GetProperties()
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

        public static void ClearByteProperties(TblOtherThanJJMalreadyCompleted stage)
        {
            var byteProperties = typeof(TblOtherThanJJMalreadyCompleted).GetProperties()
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

                string imagePath = Path.Combine(subfolderPath, stageId + ".jpg");
                File.WriteAllBytes(imagePath, entry.Value);
            }
        }

        public static void LoadByteDataFromSubfolders(TblOtherThanJJMalreadyCompleted stage, string baseDirectory, long stageId)
        {
            var byteProperties = typeof(TblOtherThanJJMalreadyCompleted).GetProperties()
                .Where(prop => prop.PropertyType == typeof(byte[]));

            foreach (var prop in byteProperties)
            {
                string subfolderPath = Path.Combine(baseDirectory, prop.Name);
                string imagePath = Path.Combine(subfolderPath, stageId + ".jpg");

                if (File.Exists(imagePath))
                {
                    prop.SetValue(stage, File.ReadAllBytes(imagePath));
                }
            }
        }

        public List<DownloadOTJJMACListModel> OTJJMDownloadProjectList(long DistrictId, long BlockId, long VillageId, long SIId, long UserId, long WorkingStatus)
        {
            List<TblOtherThanJJMalreadyCompleted> OTJJMACs = new();

            var districtList = GetAdminPanelDistrictList(UserId);
            var districtIds = districtList.Select(dl => dl.Id).ToList();


            if (WorkingStatus == 0 && DistrictId == 0 && SIId == 0)
            {
                OTJJMACs = otjjmrepository.ListAll(d => d.IsSystemWorking == false && districtIds.Contains((long)d.DistrictId));
            }
            else if (WorkingStatus == 1 && DistrictId == 0 && SIId == 0)
            {
                OTJJMACs = otjjmrepository.ListAll(d => d.IsSystemWorking == true && districtIds.Contains((long)d.DistrictId));
            }
            else if (SIId != 0 && WorkingStatus == -1)
            {
                OTJJMACs = otjjmrepository.ListAll(d => d.SIId == SIId && districtIds.Contains((long)d.DistrictId));
            }
            else if (SIId != 0 && WorkingStatus == 0)
            {
                OTJJMACs = otjjmrepository.ListAll(d => d.SIId == SIId && d.IsSystemWorking == false && districtIds.Contains((long)d.DistrictId));
            }
            else if (SIId != 0 && WorkingStatus == 1)
            {
                OTJJMACs = otjjmrepository.ListAll(d => d.SIId == SIId && d.IsSystemWorking == true && districtIds.Contains((long)d.DistrictId));
            }
            else if (DistrictId != 0 && BlockId == 0 && VillageId == 0 && WorkingStatus == -1)//when you select District and all Blocks
            {
                OTJJMACs = otjjmrepository.ListAll(d => d.DistrictId == DistrictId);
            }
            else if (BlockId != 0 && VillageId == 0 && WorkingStatus == -1)//when you select District and Block
            {
                OTJJMACs = otjjmrepository.ListAll(b => b.BlockId == BlockId);
            }
            else if (VillageId != 0 && WorkingStatus == -1)
            {
                OTJJMACs = otjjmrepository.ListAll(b => b.VillageId == VillageId);
            }
            else if (DistrictId != 0 && BlockId == 0 && VillageId == 0 && WorkingStatus == 0)//when you select District and all Blocks
            {
                OTJJMACs = otjjmrepository.ListAll(d => d.DistrictId == DistrictId && d.IsSystemWorking == false);
            }
            else if (DistrictId != 0 && BlockId == 0 && VillageId == 0 && WorkingStatus == 1)//when you select District and all Blocks
            {
                OTJJMACs = otjjmrepository.ListAll(d => d.DistrictId == DistrictId && d.IsSystemWorking == true);
            }
            else if (BlockId != 0 && VillageId == 0 && WorkingStatus == 0)//when you select District and Block
            {
                OTJJMACs = otjjmrepository.ListAll(b => b.BlockId == BlockId && b.IsSystemWorking == false);
            }
            else if (BlockId != 0 && VillageId == 0 && WorkingStatus == 1)//when you select District and Block
            {
                OTJJMACs = otjjmrepository.ListAll(b => b.BlockId == BlockId && b.IsSystemWorking == true);
            }
            else if (VillageId != 0 && WorkingStatus == 0)
            {
                OTJJMACs = otjjmrepository.ListAll(b => b.VillageId == VillageId && b.IsSystemWorking == false);
            }
            else if (VillageId != 0 && WorkingStatus == 1)
            {
                OTJJMACs = otjjmrepository.ListAll(b => b.VillageId == VillageId && b.IsSystemWorking == true);
            }
            else
            {
                OTJJMACs = otjjmrepository.ListAll(d => districtIds.Contains((long)d.DistrictId));
            }

            List<DownloadOTJJMACListModel> OTJJMACList = new List<DownloadOTJJMACListModel>();
            if (OTJJMACs != null)
            {
                var districts = distRepository.ListAll(a => OTJJMACs.Select(d => d.DistrictId).ToList().Contains(a.Id)).Select(p => new { p.Id, p.DistrictName }).ToList();
                var blocks = blockRepository.ListAll(a => OTJJMACs.Select(d => d.BlockId).ToList().Contains(a.Id)).Select(p => new { p.Id, p.BlockName }).ToList();
                var villages = villageRepository.ListAll(a => OTJJMACs.Select(d => d.VillageId).ToList().Contains(a.Id)).Select(p => new { p.Id, p.VillageName }).ToList();
                var sites = siteRepository.ListAll(a => OTJJMACs.Select(d => d.SiteId).ToList().Contains(a.Id)).Select(p => new { p.Id, p.SiteName }).ToList();
                var projects = projectRepository.ListAll(a => OTJJMACs.Select(d => d.ProjectId).ToList().Contains(a.Id)).Select(p => new { p.Id, p.ProjectName }).ToList();

                foreach (var item in OTJJMACs)
                {
                    var DistrictName = districts.Where(a => a.Id == item.DistrictId).FirstOrDefault()?.DistrictName;
                    var BlockName = blocks.Where(a => a.Id == item.BlockId).FirstOrDefault()?.BlockName;
                    var VillageName = villages.Where(a => a.Id == item.VillageId).FirstOrDefault()?.VillageName;
                    var SiteName = sites.Where(a => a.Id == item.SiteId).FirstOrDefault()?.SiteName;
                    var ProjectName = projects.Where(a => a.Id == item.ProjectId).FirstOrDefault()?.ProjectName;
                    DownloadOTJJMACListModel data = new DownloadOTJJMACListModel();

                    data.Id = item.Id;
                    data.User = item.UpdatedBy;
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
                    if (SiteName != null)
                    {
                        data.Site = SiteName;
                    }
                    if (ProjectName != null)
                    {
                        data.Project = ProjectName;
                    }
                    data.SIName = item.SIName;
                    data.InspectionDate = (DateTime)item.InspectionDate;
                    data.IsSystemWorking = (bool)item.IsSystemWorking ? "Working" : "Not Working";
                    data.IsSystemWorkingRemark = item.IsSystemWorkingRemark;
                    data.IsPumpWorking = (bool)item.IsPumpWorking ? "Working" : "Not Working";
                    data.IsControllerWorking = (bool)item.IsControllerWorking ? "Working" : "Not Working";
                    data.SystemLayout = item.SystemLayout;
                    data.PanelMake = item.PanelMake;
                    data.PanelVolt = (bool)item.PanelVolt ? "Working" : "Not Working";
                    data.PanelCapacity = item.PanelCapacity;
                    data.NumberOfPanel = item.NumberOfPanel;
                    data.ControllerMake = item.ControllerMake;

                    data.PanelVolt = (bool)item.PanelVolt ? "Working" : "Not Working";
                    data.PanelCapacity = item.PanelCapacity;
                    data.NumberOfPanel = item.NumberOfPanel;
                    data.ControllerMake = item.ControllerMake;
                    data.PumpMake = item.PumpMake;
                    data.IsHandpumpWorking = (bool)item.IsHandpumpWorking ? "Working" : "Not Working";
                    data.StandpostCondition = (bool)item.StandpostCondition ? "Working" : "Not Working";
                    data.IsSystemWorking = (bool)item.IsSystemWorking ? "Working" : "Not Working";
                    data.DefectiveNumberOfModules = item.DefectiveNumberOfModules;
                    data.IsSystemClean = (bool)item.IsSystemClean ? "Working" : "Not Working";
                    data.IsTapWorking = (bool)item.IsTapWorking ? "Working" : "Not Working";
                    data.IsWaterTankLeaking = (bool)item.IsWaterTankLeaking ? "Working" : "Not Working";
                    data.IsTankLidPresent = (bool)item.IsTankLidPresent ? "Working" : "Not Working";
                    data.IsSensorWorking = (bool)item.IsSensorWorking ? "Working" : "Not Working";
                    data.IsUnionWorking = (bool)item.IsUnionWorking ? "Working" : "Not Working";
                    data.IsNippleWorking = (bool)item.IsNippleWorking ? "Working" : "Not Working";
                    data.IsSocketWorking = (bool)item.IsSocketWorking ? "Working" : "Not Working";
                    data.IsGateValveWorking = (bool)item.IsGateValveWorking ? "Working" : "Not Working";
                    data.IsCableWorking = (bool)item.IsCableWorking ? "Working" : "Not Working";
                    data.IsRopeWireWorking = (bool)item.IsRopeWireWorking ? "Working" : "Not Working";
                    data.IsStandPostCorrectionNeeded = (bool)item.IsStandPostCorrectionNeeded ? "Working" : "Not Working";
                    data.LastWaterTankCleanDate = (DateTime)item.LastWaterTankCleanDate;
                    data.GeoTag = item.GeoTag;

                    data.ImageWithFunctionality = item.ImageWithFunctionality != null ? Convert.ToBase64String(item.ImageWithFunctionality) : null;

                    data.UpdatedBy = item.UpdatedBy;
                    data.UpdatedOn = (DateTime)item.UpdatedOn;
                    data.Status = item.Status;
                    data.AssignedDate = (DateTime)item.AssignedDate;
                    data.AssignedTo = (long)item.AssignedTo;
                    data.SIId = (long)item.SIId;

                    OTJJMACList.Add(data);
                }
            }
            return OTJJMACList;
        }


    }
}
