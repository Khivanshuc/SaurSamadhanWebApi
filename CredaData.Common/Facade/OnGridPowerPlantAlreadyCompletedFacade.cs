using BSPL.Domain;
using BSPL.Facades;
using CredaData.Common.Model;
using DataModel;
using ElectionData.Client;
using System.Collections.Generic;
using System.Net;
using System.Reflection;

namespace CredaData.Common
{
    public class OnGridPowerPlantAlreadyCompletedFacade : Facade<TblOnGridPowerPlantAlreadyCompleted, OnGridPowerPlantAlreadyCompletedModel>
    {
        private IReadOnlyRepository<TblOnGridPowerPlantAlreadyCompleted> onGridPowerPlantRepository;
        private IReadOnlyRepository<TblBlock> blockRepository;
        private IReadOnlyRepository<TblUser> userRepository;
        private IReadOnlyRepository<TblDistrict> distRepository;
        private IReadOnlyRepository<TblProject> projectRepository;
        private IReadOnlyRepository<TblSite> siteRepository;
        private IReadOnlyRepository<TblStage> stageRepository;
        private IReadOnlyRepository<TblDistrictandZonal> DLRepository;
        private IReadOnlyRepository<TblVillage> villageRepository;
        private IReadOnlyRepository<TblAdminPanelUser> adminPnlUserRepository;

        public OnGridPowerPlantAlreadyCompletedFacade(
            IReadOnlyRepository<TblOnGridPowerPlantAlreadyCompleted> onGridPowerPlantRepository,
            IReadOnlyRepository<TblBlock> blockRepository,
            IReadOnlyRepository<TblUser> userRepository,
            IReadOnlyRepository<TblDistrict> distRepository,
            IReadOnlyRepository<TblProject> projectRepository,
            IReadOnlyRepository<TblSite> siteRepository,
            IReadOnlyRepository<TblStage> stageRepository,
            IReadOnlyRepository<TblDistrictandZonal> dLRepository,
            IReadOnlyRepository<TblVillage> villageRepository,
            IReadOnlyRepository<TblAdminPanelUser> adminPnlUserRepository) : base(onGridPowerPlantRepository)
        {
            this.onGridPowerPlantRepository = onGridPowerPlantRepository;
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
            if (DistrictId !=0)
            {
                projects = onGridPowerPlantRepository.ListAll(d=>d.DistrictId==DistrictId).Select(d => new ProjectModel { Id = d.Id, InspectedBy = d.UpdatedBy }).ToList();
            }
            else if (BlockId != 0)
            {
                projects = onGridPowerPlantRepository.ListAll(d => d.BlockId == BlockId).Select(d => new ProjectModel { Id = d.Id, InspectedBy = d.UpdatedBy }).ToList();
            }else
            {
                projects = onGridPowerPlantRepository.ListAll().Select(d => new ProjectModel { Id = d.Id, InspectedBy = d.UpdatedBy }).ToList();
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
                    count = onGridPowerPlantRepository.Count();
                }
                else if (user.ZonalId == -1)
                {
                    count = onGridPowerPlantRepository.Count(d => d.DistrictId == user.DistrictId);
                }
                else
                {
                    var zonalList = userRepository.ListAll(d => d.MobileNumber == user.MobileNumber).Select(d => d.ZonalId).ToList();
                    var districtListbyZonalId = DLRepository.ListAll(d => zonalList.Contains(d.ZonalId)).Select(d => d.DistrictId).ToList();
                    count = onGridPowerPlantRepository.Count(d => districtListbyZonalId.Contains(d.DistrictId));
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
                    projects = onGridPowerPlantRepository.ListAll().Select(d => new ProjectModel { Id = d.Id, InspectedBy = d.UpdatedBy }).ToList();
                }
                else if (user.ZonalId == -1)
                {
                    projects = onGridPowerPlantRepository.ListAll(d => d.DistrictId == user.DistrictId).Select(d => new ProjectModel { Id = d.Id, InspectedBy = d.UpdatedBy }).ToList();
                }
                else
                {
                    var zonalList = userRepository.ListAll(d => d.MobileNumber == user.MobileNumber).Select(d => d.ZonalId).ToList();
                    var districtListbyZonalId = DLRepository.ListAll(d => zonalList.Contains(d.ZonalId)).Select(d => d.DistrictId).ToList();
                    projects = onGridPowerPlantRepository.ListAll(d => districtListbyZonalId.Contains(d.DistrictId)).Select(d => new ProjectModel { Id = d.Id, InspectedBy = d.UpdatedBy }).ToList();

                }
                return projects;
            }
            else
            {
                return projects;
            }
        }
        //Admin
        public List<VwAlreadyCompletedModel> OGPPACList(long DistrictId, long BlockId,long VillageId , long SIId, long UserId , long WorkingStatus)
        {
            List<TblOnGridPowerPlantAlreadyCompleted> OGPPACs = new();

            var districtList = GetAdminPanelDistrictList(UserId);
            var districtIds = districtList.Select(dl => dl.Id).ToList();




            if (WorkingStatus == 0 && DistrictId == 0 && SIId == 0)
            {
                OGPPACs = onGridPowerPlantRepository.ListAll(d => d.IsSystemWorking == false && districtIds.Contains((long)d.DistrictId));
            }
            else if (WorkingStatus == 1 && DistrictId == 0 && SIId == 0)
            {
                OGPPACs = onGridPowerPlantRepository.ListAll(d => d.IsSystemWorking == true && districtIds.Contains((long)d.DistrictId));
            }
            else if (SIId != 0 && WorkingStatus == -1)
            {
                OGPPACs = onGridPowerPlantRepository.ListAll(d => d.SIId == SIId && districtIds.Contains((long)d.DistrictId));
            }
            else if (SIId != 0 && WorkingStatus == 0)
            {
                OGPPACs = onGridPowerPlantRepository.ListAll(d => d.SIId == SIId && d.IsSystemWorking == false && districtIds.Contains((long)d.DistrictId));
            }
            else if (SIId != 0 && WorkingStatus == 1)
            {
                OGPPACs = onGridPowerPlantRepository.ListAll(d => d.SIId == SIId && d.IsSystemWorking == true && districtIds.Contains((long)d.DistrictId));
            }
            else if (DistrictId != 0 && BlockId == 0 && VillageId == 0 && WorkingStatus == -1)//when you select District and all Blocks
            {
                OGPPACs = onGridPowerPlantRepository.ListAll(d => d.DistrictId == DistrictId);
            }
            else if (BlockId != 0 && VillageId == 0 && WorkingStatus == -1)//when you select District and Block
            {
                OGPPACs = onGridPowerPlantRepository.ListAll(b => b.BlockId == BlockId);
            }
            else if (VillageId != 0 && WorkingStatus == -1)
            {
                OGPPACs = onGridPowerPlantRepository.ListAll(b => b.VillageId == VillageId);
            }
            else if (DistrictId != 0 && BlockId == 0 && VillageId == 0 && WorkingStatus == 0)//when you select District and all Blocks
            {
                OGPPACs = onGridPowerPlantRepository.ListAll(d => d.DistrictId == DistrictId && d.IsSystemWorking == false);
            }
            else if (DistrictId != 0 && BlockId == 0 && VillageId == 0 && WorkingStatus == 1)//when you select District and all Blocks
            {
                OGPPACs = onGridPowerPlantRepository.ListAll(d => d.DistrictId == DistrictId && d.IsSystemWorking == true);
            }
            else if (BlockId != 0 && VillageId == 0 && WorkingStatus == 0)//when you select District and Block
            {
                OGPPACs = onGridPowerPlantRepository.ListAll(b => b.BlockId == BlockId && b.IsSystemWorking == false);
            }
            else if (BlockId != 0 && VillageId == 0 && WorkingStatus == 1)//when you select District and Block
            {
                OGPPACs = onGridPowerPlantRepository.ListAll(b => b.BlockId == BlockId && b.IsSystemWorking == true);
            }
            else if (VillageId != 0 && WorkingStatus == 0)
            {
                OGPPACs = onGridPowerPlantRepository.ListAll(b => b.VillageId == VillageId && b.IsSystemWorking == false);
            }
            else if (VillageId != 0 && WorkingStatus == 1)
            {
                OGPPACs = onGridPowerPlantRepository.ListAll(b => b.VillageId == VillageId && b.IsSystemWorking == true);
            }
            else
            {
                OGPPACs = onGridPowerPlantRepository.ListAll(d => districtIds.Contains((long)d.DistrictId));
            }

            List<VwAlreadyCompletedModel> OGPPACList = new List<VwAlreadyCompletedModel>();
            if (OGPPACs != null)
            {
                var districts = distRepository.ListAll(a => OGPPACs.Select(d => d.DistrictId).ToList().Contains(a.Id)).Select(p => new { p.Id, p.DistrictName }).ToList();
                var blocks = blockRepository.ListAll(a => OGPPACs.Select(d => d.BlockId).ToList().Contains(a.Id)).Select(p => new { p.Id, p.BlockName }).ToList();
                var villages = villageRepository.ListAll(a => OGPPACs.Select(d => d.VillageId).ToList().Contains(a.Id)).Select(p => new { p.Id, p.VillageName }).ToList();
                var sites = siteRepository.ListAll(a => OGPPACs.Select(d => d.SiteId).ToList().Contains(a.Id)).Select(p => new { p.Id, p.SiteName }).ToList();
                var projects = projectRepository.ListAll(a => OGPPACs.Select(d => d.ProjectId).ToList().Contains(a.Id)).Select(p => new { p.Id, p.ProjectName }).ToList();
                foreach (var item in OGPPACs)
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
                    data.SIName = item.SIName;
                    data.IsSystemWorking = (bool)item.IsSystemWorking;
                    data.UpdatedOn = (DateTime)item.UpdatedOn;
                    OGPPACList.Add(data);
                }
            }
            return OGPPACList;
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
        public VwOGPPAlreadyCompletedDetailModel GetOGPPProject(long Id)
        {
            VwOGPPAlreadyCompletedDetailModel data = new();
            var OGPP = onGridPowerPlantRepository.Get(Id);
            if (OGPP != null)
            {
                // Define the base directory inside the "ImageFolder"
                string baseDirectory = Path.Combine("ImageFolder", "OnGridPowerPlantImages");

                // Load the byte data from the respective subfolders and populate the model
                LoadByteDataFromSubfolders(OGPP, baseDirectory, OGPP.Id);
            }
            if (OGPP == null)
            {
                return data;
            }
            var site = siteRepository.Get((long)OGPP.SiteId);
            var dist = distRepository.Get((long)OGPP.DistrictId);
            var block = blockRepository.Get((long)OGPP.BlockId);
            var village = villageRepository.Get((long)OGPP.VillageId);
            var project = projectRepository.Get((long)OGPP.ProjectId);
            data.Id = OGPP.Id;
            data.User = OGPP.UpdatedBy;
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
            data.SIName = OGPP.SIName;
            data.InspectionDate = (DateTime)OGPP.InspectionDate;
            data.IsSystemWorking = (bool)OGPP.IsSystemWorking;
            data.IsSystemWorkingRemarks=OGPP.IsSystemWorkingRemarks;
            data.MeterReading = OGPP.MeterReading;
            data.InvertorCount =(long) OGPP.InvertorCount;
            data.FaultInvertorCount = (long)OGPP.FaultInvertorCount;
            data.SolarModuleCount = (long)OGPP.SolarModuleCount;
            data.SolarmoduleCapacity = OGPP.SolarmoduleCapacity;
            data.FaultSolarModuleCount =(long) OGPP.FaultSolarModuleCount;
            data.DCCombinerBoxStatus = (bool)OGPP.DCCombinerBoxStatus;
            data.ACCombinerBoxStatus = (bool)OGPP.ACCombinerBoxStatus;
            data.EarthingStatus = (bool)OGPP.EarthingStatus;
            data.LAStatus =(bool) OGPP.LAStatus;
            data.RMSInstallationStatus = (bool)OGPP.RMSInstallationStatus;
            data.RMSWorkingStatus = (bool)OGPP.RMSWorkingStatus;
            data.RMSFaultRemark = OGPP.RMSFaultRemark;
            data.SystemWorkingImage = OGPP.SystemWorkingImage != null ? Convert.ToBase64String(OGPP.SystemWorkingImage) : null;
            data.SystemWorkingImageType = OGPP.SystemWorkingImageType;
            
            data.SystemMaintanenceImage = OGPP.SystemMaintanenceImage != null ? Convert.ToBase64String(OGPP.SystemMaintanenceImage) : null;
            data.SystemMaintanenceImageType = OGPP.SystemMaintanenceImageType;

            data.UpdatedBy = OGPP.UpdatedBy;
            data.UpdatedOn = (DateTime)OGPP.UpdatedOn;
            data.IsUploaded = (bool)OGPP.IsUploaded;
            data.Status = OGPP.Status;
            data.AssignedDate = (DateTime)OGPP.AssignedDate;
            data.AssignedTo = (long)OGPP.AssignedTo;
            data.SIId = (long)OGPP.SIId;
            return data;
        }

        public static Dictionary<string, byte[]> ExtractByteData(TblOnGridPowerPlantAlreadyCompleted powerPlant)
        {
            var byteData = new Dictionary<string, byte[]>();
            var byteProperties = typeof(TblOnGridPowerPlantAlreadyCompleted).GetProperties()
                .Where(prop => prop.PropertyType == typeof(byte[]));

            foreach (var prop in byteProperties)
            {
                var data = prop.GetValue(powerPlant) as byte[];
                if (data != null && data.Length > 0)
                {
                    byteData.Add(prop.Name, data);
                }
            }

            return byteData;
        }

        public static void ClearByteProperties(TblOnGridPowerPlantAlreadyCompleted powerPlant)
        {
            var byteProperties = typeof(TblOnGridPowerPlantAlreadyCompleted).GetProperties()
                .Where(prop => prop.PropertyType == typeof(byte[]));

            foreach (var prop in byteProperties)
            {
                prop.SetValue(powerPlant, null);
            }
        }

        public static void SaveByteColumnsToSubfolders(Dictionary<string, byte[]> byteData, string baseDirectory, long powerPlantId)
        {
            foreach (var entry in byteData)
            {
                string subfolderPath = Path.Combine(baseDirectory, entry.Key);

                if (!Directory.Exists(subfolderPath))
                {
                    Directory.CreateDirectory(subfolderPath);
                }

                string filePath = Path.Combine(subfolderPath, powerPlantId + ".jpg");
                File.WriteAllBytes(filePath, entry.Value);
            }
        }

        public static void LoadByteDataFromSubfolders(TblOnGridPowerPlantAlreadyCompleted powerPlant, string baseDirectory, long powerPlantId)
        {
            var byteProperties = typeof(TblOnGridPowerPlantAlreadyCompleted).GetProperties()
                .Where(prop => prop.PropertyType == typeof(byte[]));

            foreach (var prop in byteProperties)
            {
                string subfolderPath = Path.Combine(baseDirectory, prop.Name);
                string filePath = Path.Combine(subfolderPath, powerPlantId + ".jpg");

                if (File.Exists(filePath))
                {
                    byte[] fileData = File.ReadAllBytes(filePath);
                    prop.SetValue(powerPlant, fileData);
                }
            }
        }

        public List<DownloadOGPPACListModel> OGPPDownloadProjectList(long DistrictId, long BlockId, long VillageId, long SIId, long UserId, long WorkingStatus)
        {
            List<TblOnGridPowerPlantAlreadyCompleted> OGPPACs = new();

            var districtList = GetAdminPanelDistrictList(UserId);
            var districtIds = districtList.Select(dl => dl.Id).ToList();


            if (WorkingStatus == 0 && DistrictId == 0 && SIId == 0)
            {
                OGPPACs = onGridPowerPlantRepository.ListAll(d => d.IsSystemWorking == false && districtIds.Contains((long)d.DistrictId));
            }
            else if (WorkingStatus == 1 && DistrictId == 0 && SIId == 0)
            {
                OGPPACs = onGridPowerPlantRepository.ListAll(d => d.IsSystemWorking == true && districtIds.Contains((long)d.DistrictId));
            }
            else if (SIId != 0 && WorkingStatus == -1)
            {
                OGPPACs = onGridPowerPlantRepository.ListAll(d => d.SIId == SIId && districtIds.Contains((long)d.DistrictId));
            }
            else if (SIId != 0 && WorkingStatus == 0)
            {
                OGPPACs = onGridPowerPlantRepository.ListAll(d => d.SIId == SIId && d.IsSystemWorking == false && districtIds.Contains((long)d.DistrictId));
            }
            else if (SIId != 0 && WorkingStatus == 1)
            {
                OGPPACs = onGridPowerPlantRepository.ListAll(d => d.SIId == SIId && d.IsSystemWorking == true && districtIds.Contains((long)d.DistrictId));
            }
            else if (DistrictId != 0 && BlockId == 0 && VillageId == 0 && WorkingStatus == -1)//when you select District and all Blocks
            {
                OGPPACs = onGridPowerPlantRepository.ListAll(d => d.DistrictId == DistrictId);
            }
            else if (BlockId != 0 && VillageId == 0 && WorkingStatus == -1)//when you select District and Block
            {
                OGPPACs = onGridPowerPlantRepository.ListAll(b => b.BlockId == BlockId);
            }
            else if (VillageId != 0 && WorkingStatus == -1)
            {
                OGPPACs = onGridPowerPlantRepository.ListAll(b => b.VillageId == VillageId);
            }
            else if (DistrictId != 0 && BlockId == 0 && VillageId == 0 && WorkingStatus == 0)//when you select District and all Blocks
            {
                OGPPACs = onGridPowerPlantRepository.ListAll(d => d.DistrictId == DistrictId && d.IsSystemWorking == false);
            }
            else if (DistrictId != 0 && BlockId == 0 && VillageId == 0 && WorkingStatus == 1)//when you select District and all Blocks
            {
                OGPPACs = onGridPowerPlantRepository.ListAll(d => d.DistrictId == DistrictId && d.IsSystemWorking == true);
            }
            else if (BlockId != 0 && VillageId == 0 && WorkingStatus == 0)//when you select District and Block
            {
                OGPPACs = onGridPowerPlantRepository.ListAll(b => b.BlockId == BlockId && b.IsSystemWorking == false);
            }
            else if (BlockId != 0 && VillageId == 0 && WorkingStatus == 1)//when you select District and Block
            {
                OGPPACs = onGridPowerPlantRepository.ListAll(b => b.BlockId == BlockId && b.IsSystemWorking == true);
            }
            else if (VillageId != 0 && WorkingStatus == 0)
            {
                OGPPACs = onGridPowerPlantRepository.ListAll(b => b.VillageId == VillageId && b.IsSystemWorking == false);
            }
            else if (VillageId != 0 && WorkingStatus == 1)
            {
                OGPPACs = onGridPowerPlantRepository.ListAll(b => b.VillageId == VillageId && b.IsSystemWorking == true);
            }
            else
            {
                OGPPACs = onGridPowerPlantRepository.ListAll(d => districtIds.Contains((long)d.DistrictId));
            }

            List<DownloadOGPPACListModel> OGPPACList = new List<DownloadOGPPACListModel>();
            if (OGPPACs != null)
            {
                var districts = distRepository.ListAll(a => OGPPACs.Select(d => d.DistrictId).ToList().Contains(a.Id)).Select(p => new { p.Id, p.DistrictName }).ToList();
                var blocks = blockRepository.ListAll(a => OGPPACs.Select(d => d.BlockId).ToList().Contains(a.Id)).Select(p => new { p.Id, p.BlockName }).ToList();
                var villages = villageRepository.ListAll(a => OGPPACs.Select(d => d.VillageId).ToList().Contains(a.Id)).Select(p => new { p.Id, p.VillageName }).ToList();
                var sites = siteRepository.ListAll(a => OGPPACs.Select(d => d.SiteId).ToList().Contains(a.Id)).Select(p => new { p.Id, p.SiteName }).ToList();
                var projects = projectRepository.ListAll(a => OGPPACs.Select(d => d.ProjectId).ToList().Contains(a.Id)).Select(p => new { p.Id, p.ProjectName }).ToList();
                foreach (var item in OGPPACs)
                {
                    var DistrictName = districts.Where(a => a.Id == item.DistrictId).FirstOrDefault()?.DistrictName;
                    var BlockName = blocks.Where(a => a.Id == item.BlockId).FirstOrDefault()?.BlockName;
                    var VillageName = villages.Where(a => a.Id == item.VillageId).FirstOrDefault()?.VillageName;
                    var SiteName = sites.Where(a => a.Id == item.SiteId).FirstOrDefault()?.SiteName;
                    var ProjectName = projects.Where(a => a.Id == item.ProjectId).FirstOrDefault()?.ProjectName;
                    
                    DownloadOGPPACListModel data = new DownloadOGPPACListModel();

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
                    data.IsSystemWorking = (bool)item.IsSystemWorking ? "Working":"Not Working";
                    data.IsSystemWorkingRemarks = item.IsSystemWorkingRemarks;
                    data.MeterReading = item.MeterReading;
                    data.InvertorCount = (long)item.InvertorCount;
                    data.FaultInvertorCount = (long)item.FaultInvertorCount;
                    data.SolarModuleCount = (long)item.SolarModuleCount;
                    data.SolarmoduleCapacity = item.SolarmoduleCapacity;
                    data.FaultSolarModuleCount = (long)item.FaultSolarModuleCount;
                    data.DCCombinerBoxStatus = (bool)item.DCCombinerBoxStatus ? "Working" : "Not Working";
                    data.ACCombinerBoxStatus = (bool)item.ACCombinerBoxStatus ? "Working" : "Not Working";
                    data.EarthingStatus = (bool)item.EarthingStatus ? "Working" : "Not Working";
                    data.LAStatus = (bool)item.LAStatus ? "Working" : "Not Working";
                    data.RMSInstallationStatus = (bool)item.RMSInstallationStatus ? "Working" : "Not Working";
                    data.RMSWorkingStatus = (bool)item.RMSWorkingStatus ? "Working" : "Not Working";
                    data.RMSFaultRemark = item.RMSFaultRemark;
                    data.SystemWorkingImage = item.SystemWorkingImage != null ? Convert.ToBase64String(item.SystemWorkingImage) : null;

                    data.SystemMaintanenceImage = item.SystemMaintanenceImage != null ? Convert.ToBase64String(item.SystemMaintanenceImage) : null;

                    data.UpdatedBy = item.UpdatedBy;
                    data.UpdatedOn = (DateTime)item.UpdatedOn;
                    data.Status = item.Status;
                    data.AssignedDate = (DateTime)item.AssignedDate;
                    data.AssignedTo = (long)item.AssignedTo;
                    data.SIId = (long)item.SIId;

                    OGPPACList.Add(data);
                }
            }
            return OGPPACList;
        }

    }
}
