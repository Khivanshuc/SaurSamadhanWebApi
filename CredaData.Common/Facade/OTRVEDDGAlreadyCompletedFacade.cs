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
    public class OTRVEDDGAlreadyCompletedFacade : Facade<TblOtherThanRVEDDGMonitoringAlreadyCompleted, OTRVEDDGAlreadyCompletedModel>
    {
        private IReadOnlyRepository<TblOtherThanRVEDDGMonitoringAlreadyCompleted> otrveddgrepository;
        private IReadOnlyRepository<TblBlock> blockRepository;
        private IReadOnlyRepository<TblUser> userRepository;
        private IReadOnlyRepository<TblDistrict> distRepository;
        private IReadOnlyRepository<TblProject> projectRepository;
        private IReadOnlyRepository<TblSite> siteRepository;
        private IReadOnlyRepository<TblStage> stageRepository;
        private IReadOnlyRepository<TblDistrictandZonal> DLRepository;
        private IReadOnlyRepository<TblVillage> villageRepository;
        private IReadOnlyRepository<TblAdminPanelUser> adminPnlUserRepository;

        public OTRVEDDGAlreadyCompletedFacade(IReadOnlyRepository<TblOtherThanRVEDDGMonitoringAlreadyCompleted> rveddgrepository,
            IReadOnlyRepository<TblBlock> blockRepository,
            IReadOnlyRepository<TblUser> userRepository,
            IReadOnlyRepository<TblDistrict> distRepository,
            IReadOnlyRepository<TblProject> projectRepository,
            IReadOnlyRepository<TblSite> siteRepository,
            IReadOnlyRepository<TblStage> stageRepository,
            IReadOnlyRepository<TblDistrictandZonal> DLRepository,
            IReadOnlyRepository<TblVillage> villageRepository,
            IReadOnlyRepository<TblAdminPanelUser> adminPnlUserRepository) : base(rveddgrepository)
        {
            this.otrveddgrepository = rveddgrepository;
            this.blockRepository = blockRepository;
            this.userRepository = userRepository;
            this.distRepository = distRepository;
            this.projectRepository = projectRepository;
            this.siteRepository = siteRepository;
            this.stageRepository = stageRepository;
            this.DLRepository = DLRepository;
            this.villageRepository = villageRepository;
            this.adminPnlUserRepository = adminPnlUserRepository;
        }
        public List<ProjectModel> ListofProjects(long DistrictId, long BlockId)
        {
            List<ProjectModel> projects = new List<ProjectModel>();
            if (DistrictId !=0)
            {
                projects = otrveddgrepository.ListAll(d=>d.DistrictId==DistrictId).Select(d => new ProjectModel { Id = d.Id, InspectedBy = d.UpdatedBy }).ToList();
            }
            else if (BlockId != 0)
            {
                projects = otrveddgrepository.ListAll(d => d.BlockId == BlockId).Select(d => new ProjectModel { Id = d.Id, InspectedBy = d.UpdatedBy }).ToList();
            }else
            {
                projects = otrveddgrepository.ListAll().Select(d => new ProjectModel { Id = d.Id, InspectedBy = d.UpdatedBy }).ToList();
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
                    count = otrveddgrepository.Count();
                }
                else if (user.ZonalId == -1)
                {
                    count = otrveddgrepository.Count(d => d.DistrictId == user.DistrictId);
                }
                else
                {
                    var zonalList = userRepository.ListAll(d => d.MobileNumber == user.MobileNumber).Select(d => d.ZonalId).ToList();
                    var districtListbyZonalId = DLRepository.ListAll(d => zonalList.Contains(d.ZonalId)).Select(d => d.DistrictId).ToList();
                    count = otrveddgrepository.Count(d => districtListbyZonalId.Contains(d.DistrictId));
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
                    projects = otrveddgrepository.ListAll().Select(d => new ProjectModel { Id = d.Id, InspectedBy = d.UpdatedBy }).ToList();
                }
                else if (user.ZonalId == -1)
                {
                    projects = otrveddgrepository.ListAll(d => d.DistrictId == user.DistrictId).Select(d => new ProjectModel { Id = d.Id, InspectedBy = d.UpdatedBy }).ToList();
                }
                else
                {
                    var zonalList = userRepository.ListAll(d => d.MobileNumber == user.MobileNumber).Select(d => d.ZonalId).ToList();
                    var districtListbyZonalId = DLRepository.ListAll(d => zonalList.Contains(d.ZonalId)).Select(d => d.DistrictId).ToList();
                    projects = otrveddgrepository.ListAll(d => districtListbyZonalId.Contains(d.DistrictId)).Select(d => new ProjectModel { Id = d.Id, InspectedBy = d.UpdatedBy }).ToList();

                }
                return projects;
            }
            else
            {
                return projects;
            }
        }
        //Admin
        public List<VwAlreadyCompletedModel> OTRVEDDGACList(long DistrictId, long BlockId,long VillageId , long SIId, long UserId, long WorkingStatus)
        {
            List<TblOtherThanRVEDDGMonitoringAlreadyCompleted> OTRVEDDGACs = new();

            var districtList = GetAdminPanelDistrictList(UserId);
            var districtIds = districtList.Select(dl => dl.Id).ToList();




            if (WorkingStatus == 0 && DistrictId == 0 && SIId == 0)
            {
                OTRVEDDGACs = otrveddgrepository.ListAll(d => d.IsSystemWorking == false && districtIds.Contains((long)d.DistrictId));
            }
            else if (WorkingStatus == 1 && DistrictId == 0 && SIId == 0)
            {
                OTRVEDDGACs = otrveddgrepository.ListAll(d => d.IsSystemWorking == true && districtIds.Contains((long)d.DistrictId));
            }
            else if (SIId != 0 && WorkingStatus == -1)
            {
                OTRVEDDGACs = otrveddgrepository.ListAll(d => d.SIId == SIId && districtIds.Contains((long)d.DistrictId));
            }
            else if (SIId != 0 && WorkingStatus == 0)
            {
                OTRVEDDGACs = otrveddgrepository.ListAll(d => d.SIId == SIId && d.IsSystemWorking == false && districtIds.Contains((long)d.DistrictId));
            }
            else if (SIId != 0 && WorkingStatus == 1)
            {
                OTRVEDDGACs = otrveddgrepository.ListAll(d => d.SIId == SIId && d.IsSystemWorking == true && districtIds.Contains((long)d.DistrictId));
            }
            else if (DistrictId != 0 && BlockId == 0 && VillageId == 0 && WorkingStatus == -1)//when you select District and all Blocks
            {
                OTRVEDDGACs = otrveddgrepository.ListAll(d => d.DistrictId == DistrictId);
            }
            else if (BlockId != 0 && VillageId == 0 && WorkingStatus == -1)//when you select District and Block
            {
                OTRVEDDGACs = otrveddgrepository.ListAll(b => b.BlockId == BlockId);
            }
            else if (VillageId != 0 && WorkingStatus == -1)
            {
                OTRVEDDGACs = otrveddgrepository.ListAll(b => b.VillageId == VillageId);
            }
            else if (DistrictId != 0 && BlockId == 0 && VillageId == 0 && WorkingStatus == 0)//when you select District and all Blocks
            {
                OTRVEDDGACs = otrveddgrepository.ListAll(d => d.DistrictId == DistrictId && d.IsSystemWorking == false);
            }
            else if (DistrictId != 0 && BlockId == 0 && VillageId == 0 && WorkingStatus == 1)//when you select District and all Blocks
            {
                OTRVEDDGACs = otrveddgrepository.ListAll(d => d.DistrictId == DistrictId && d.IsSystemWorking == true);
            }
            else if (BlockId != 0 && VillageId == 0 && WorkingStatus == 0)//when you select District and Block
            {
                OTRVEDDGACs = otrveddgrepository.ListAll(b => b.BlockId == BlockId && b.IsSystemWorking == false);
            }
            else if (BlockId != 0 && VillageId == 0 && WorkingStatus == 1)//when you select District and Block
            {
                OTRVEDDGACs = otrveddgrepository.ListAll(b => b.BlockId == BlockId && b.IsSystemWorking == true);
            }
            else if (VillageId != 0 && WorkingStatus == 0)
            {
                OTRVEDDGACs = otrveddgrepository.ListAll(b => b.VillageId == VillageId && b.IsSystemWorking == false);
            }
            else if (VillageId != 0 && WorkingStatus == 1)
            {
                OTRVEDDGACs = otrveddgrepository.ListAll(b => b.VillageId == VillageId && b.IsSystemWorking == true);
            }
            else
            {
                OTRVEDDGACs = otrveddgrepository.ListAll(d => districtIds.Contains((long)d.DistrictId));
            }

            List<VwAlreadyCompletedModel> OTRVEDDGACList = new List<VwAlreadyCompletedModel>();
            if (OTRVEDDGACs != null)
            {
                var districts = distRepository.ListAll(a => OTRVEDDGACs.Select(d => d.DistrictId).ToList().Contains(a.Id)).Select(p => new { p.Id, p.DistrictName }).ToList();
                var blocks = blockRepository.ListAll(a => OTRVEDDGACs.Select(d => d.BlockId).ToList().Contains(a.Id)).Select(p => new { p.Id, p.BlockName }).ToList();
                var villages = villageRepository.ListAll(a => OTRVEDDGACs.Select(d => d.VillageId).ToList().Contains(a.Id)).Select(p => new { p.Id, p.VillageName }).ToList();
                var sites = siteRepository.ListAll(a => OTRVEDDGACs.Select(d => d.SiteId).ToList().Contains(a.Id)).Select(p => new { p.Id, p.SiteName }).ToList();
                var projects = projectRepository.ListAll(a => OTRVEDDGACs.Select(d => d.ProjectId).ToList().Contains(a.Id)).Select(p => new { p.Id, p.ProjectName }).ToList();
                foreach (var item in OTRVEDDGACs)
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
                    OTRVEDDGACList.Add(data);
                }
            }
            return OTRVEDDGACList;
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
        public VwOtherThanRVEDDGMonitoringAlreadyCompletedDetailModel GetOTRVEDDGProject(long Id)
        {
            VwOtherThanRVEDDGMonitoringAlreadyCompletedDetailModel data = new();
            var OTRVEDDG = otrveddgrepository.Get(Id);
            if (OTRVEDDG != null)
            {
                // Define the base directory inside the "ImageFolder"
                string baseDirectory = Path.Combine("ImageFolder", "OtherThanRVEDDGMonitoringImages");

                // Load the byte data from the respective subfolders and populate the model
                LoadByteDataFromSubfolders(OTRVEDDG, baseDirectory, OTRVEDDG.Id);
            }
            if (OTRVEDDG == null)
            {
                return data;
            }
            var site = siteRepository.Get((long)OTRVEDDG.SiteId);
            var dist = distRepository.Get((long)OTRVEDDG.DistrictId);
            var block = blockRepository.Get((long)OTRVEDDG.BlockId);
            var village = villageRepository.Get((long)OTRVEDDG.VillageId);
            var project = projectRepository.Get((long)OTRVEDDG.ProjectId);

            data.Id = OTRVEDDG.Id;
            data.UserName = OTRVEDDG.UpdatedBy;
            if (dist != null)
            {
                data.DistrictName = dist.DistrictName;
            }
            if (block != null)
            {
                data.BlockName = block.BlockName;
            }
            if (village != null)
            {
                data.VillageName = village.VillageName;
            }
            if (site != null)
            {
                data.SiteName = site.SiteName;
            }
            if (project != null)
            {
                data.ProjectName = project.ProjectName;
            }
            data.SIName = OTRVEDDG.SIName;
            data.InspectionDate =(DateTime) OTRVEDDG.InspectionDate;
            data.IsSystemWorking = (bool)OTRVEDDG.IsSystemWorking;
            data.IsSystemWorkingRemarks = OTRVEDDG.IsSystemWorkingRemarks;
            data.MeterReading = OTRVEDDG.MeterReading;
            data.IsInvertorWorking = (bool)OTRVEDDG.IsInvertorWorking;
            data.AHChargingMeterReading = OTRVEDDG.AHChargingMeterReading;
            data.AHDisChargingMeterReading = OTRVEDDG.AHDisChargingMeterReading;
            data.NumberOfBatteries = OTRVEDDG.NumberOfBatteries;
            data.BatteryAH = OTRVEDDG.BatteryAH;
            data.BatteryRatedVoltage = OTRVEDDG.BatteryRatedVoltage;
            data.TotalVoltage = OTRVEDDG.TotalVoltage;
            data.TotalCurrent = OTRVEDDG.TotalCurrent;
            data.NumberOfDefectiveModule = OTRVEDDG.NumberOfDefectiveModule;
            data.NumberOfDefectiveBattery = OTRVEDDG.NumberOfDefectiveBattery;
            data.SystemWorkingImageBase64 = OTRVEDDG.SystemWorkingImage != null ? Convert.ToBase64String(OTRVEDDG.SystemWorkingImage) : null;
            data.SystemWorkingImageGeoTag = OTRVEDDG.SystemWorkingImageGeoTag;
            data.SystemWorkingImageType = OTRVEDDG.SystemWorkingImageType;
            data.SystemMaintanenceImageBase64 = OTRVEDDG.SystemMaintanenceImage != null ? Convert.ToBase64String(OTRVEDDG.SystemMaintanenceImage) : null;
            data.SystemMaintanenceImageType = OTRVEDDG.SystemMaintanenceImageType;
            data.SystemMaintanenceImageGeoTag = OTRVEDDG.SystemMaintanenceImageGeoTag;
            data.UpdatedBy = OTRVEDDG.UpdatedBy;
            data.UpdatedOn = (DateTime)OTRVEDDG.UpdatedOn;
            return data;
        }

        public static Dictionary<string, byte[]> ExtractByteData(TblOtherThanRVEDDGMonitoringAlreadyCompleted stage)
        {
            var byteData = new Dictionary<string, byte[]>();
            var byteProperties = typeof(TblOtherThanRVEDDGMonitoringAlreadyCompleted).GetProperties()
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
        public static void ClearByteProperties(TblOtherThanRVEDDGMonitoringAlreadyCompleted stage)
        {
            var byteProperties = typeof(TblOtherThanRVEDDGMonitoringAlreadyCompleted).GetProperties()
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
        public static void LoadByteDataFromSubfolders(TblOtherThanRVEDDGMonitoringAlreadyCompleted stage, string baseDirectory, long stageId)
        {
            var byteProperties = typeof(TblOtherThanRVEDDGMonitoringAlreadyCompleted).GetProperties()
                .Where(prop => prop.PropertyType == typeof(byte[]));

            foreach (var prop in byteProperties)
            {
                string subfolderPath = Path.Combine(baseDirectory, prop.Name);
                string imagePath = Path.Combine(subfolderPath, stageId + ".jpg");

                if (File.Exists(imagePath))
                {
                    byte[] imageData = File.ReadAllBytes(imagePath);
                    prop.SetValue(stage, imageData);
                }
            }
        }

        public List<DownloadOTRVEDDGACListModel> OTRVEDDGDownloadProjectList(long DistrictId, long BlockId, long VillageId, long SIId, long UserId, long WorkingStatus)
        {
            List<TblOtherThanRVEDDGMonitoringAlreadyCompleted> OTRVEDDGACs = new();

            var districtList = GetAdminPanelDistrictList(UserId);
            var districtIds = districtList.Select(dl => dl.Id).ToList();

            if (WorkingStatus == 0 && DistrictId == 0 && SIId == 0)
            {
                OTRVEDDGACs = otrveddgrepository.ListAll(d => d.IsSystemWorking == false && districtIds.Contains((long)d.DistrictId));
            }
            else if (WorkingStatus == 1 && DistrictId == 0 && SIId == 0)
            {
                OTRVEDDGACs = otrveddgrepository.ListAll(d => d.IsSystemWorking == true && districtIds.Contains((long)d.DistrictId));
            }
            else if (SIId != 0 && WorkingStatus == -1)
            {
                OTRVEDDGACs = otrveddgrepository.ListAll(d => d.SIId == SIId && districtIds.Contains((long)d.DistrictId));
            }
            else if (SIId != 0 && WorkingStatus == 0)
            {
                OTRVEDDGACs = otrveddgrepository.ListAll(d => d.SIId == SIId && d.IsSystemWorking == false && districtIds.Contains((long)d.DistrictId));
            }
            else if (SIId != 0 && WorkingStatus == 1)
            {
                OTRVEDDGACs = otrveddgrepository.ListAll(d => d.SIId == SIId && d.IsSystemWorking == true && districtIds.Contains((long)d.DistrictId));
            }
            else if (DistrictId != 0 && BlockId == 0 && VillageId == 0 && WorkingStatus == -1)//when you select District and all Blocks
            {
                OTRVEDDGACs = otrveddgrepository.ListAll(d => d.DistrictId == DistrictId);
            }
            else if (BlockId != 0 && VillageId == 0 && WorkingStatus == -1)//when you select District and Block
            {
                OTRVEDDGACs = otrveddgrepository.ListAll(b => b.BlockId == BlockId);
            }
            else if (VillageId != 0 && WorkingStatus == -1)
            {
                OTRVEDDGACs = otrveddgrepository.ListAll(b => b.VillageId == VillageId);
            }
            else if (DistrictId != 0 && BlockId == 0 && VillageId == 0 && WorkingStatus == 0)//when you select District and all Blocks
            {
                OTRVEDDGACs = otrveddgrepository.ListAll(d => d.DistrictId == DistrictId && d.IsSystemWorking == false);
            }
            else if (DistrictId != 0 && BlockId == 0 && VillageId == 0 && WorkingStatus == 1)//when you select District and all Blocks
            {
                OTRVEDDGACs = otrveddgrepository.ListAll(d => d.DistrictId == DistrictId && d.IsSystemWorking == true);
            }
            else if (BlockId != 0 && VillageId == 0 && WorkingStatus == 0)//when you select District and Block
            {
                OTRVEDDGACs = otrveddgrepository.ListAll(b => b.BlockId == BlockId && b.IsSystemWorking == false);
            }
            else if (BlockId != 0 && VillageId == 0 && WorkingStatus == 1)//when you select District and Block
            {
                OTRVEDDGACs = otrveddgrepository.ListAll(b => b.BlockId == BlockId && b.IsSystemWorking == true);
            }
            else if (VillageId != 0 && WorkingStatus == 0)
            {
                OTRVEDDGACs = otrveddgrepository.ListAll(b => b.VillageId == VillageId && b.IsSystemWorking == false);
            }
            else if (VillageId != 0 && WorkingStatus == 1)
            {
                OTRVEDDGACs = otrveddgrepository.ListAll(b => b.VillageId == VillageId && b.IsSystemWorking == true);
            }
            else
            {
                OTRVEDDGACs = otrveddgrepository.ListAll(d => districtIds.Contains((long)d.DistrictId));
            }

            List<DownloadOTRVEDDGACListModel> OTRVEDDGACList = new List<DownloadOTRVEDDGACListModel>();
            if (OTRVEDDGACs != null)
            {
                var districts = distRepository.ListAll(a => OTRVEDDGACs.Select(d => d.DistrictId).ToList().Contains(a.Id)).Select(p => new { p.Id, p.DistrictName }).ToList();
                var blocks = blockRepository.ListAll(a => OTRVEDDGACs.Select(d => d.BlockId).ToList().Contains(a.Id)).Select(p => new { p.Id, p.BlockName }).ToList();
                var villages = villageRepository.ListAll(a => OTRVEDDGACs.Select(d => d.VillageId).ToList().Contains(a.Id)).Select(p => new { p.Id, p.VillageName }).ToList();
                var sites = siteRepository.ListAll(a => OTRVEDDGACs.Select(d => d.SiteId).ToList().Contains(a.Id)).Select(p => new { p.Id, p.SiteName }).ToList();
                var projects = projectRepository.ListAll(a => OTRVEDDGACs.Select(d => d.ProjectId).ToList().Contains(a.Id)).Select(p => new { p.Id, p.ProjectName }).ToList();
                foreach (var item in OTRVEDDGACs)
                {
                    var DistrictName = districts.Where(a => a.Id == item.DistrictId).FirstOrDefault()?.DistrictName;
                    var BlockName = blocks.Where(a => a.Id == item.BlockId).FirstOrDefault()?.BlockName;
                    var VillageName = villages.Where(a => a.Id == item.VillageId).FirstOrDefault()?.VillageName;
                    var SiteName = sites.Where(a => a.Id == item.SiteId).FirstOrDefault()?.SiteName;
                    var ProjectName = projects.Where(a => a.Id == item.ProjectId).FirstOrDefault()?.ProjectName;
                    DownloadOTRVEDDGACListModel data = new DownloadOTRVEDDGACListModel();

                    data.Id = item.Id;
                    data.UserName = item.UpdatedBy;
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
                    if (SiteName != null)
                    {
                        data.SiteName = SiteName;
                    }
                    if (ProjectName != null)
                    {
                        data.ProjectName = ProjectName;
                    }
                    data.SIName = item.SIName;
                    data.InspectionDate = (DateTime)item.InspectionDate;
                    data.IsSystemWorking = (bool)item.IsSystemWorking ? "Working" : "Not Working";
                    data.IsSystemWorkingRemarks = item.IsSystemWorkingRemarks;
                    data.MeterReading = item.MeterReading;
                    data.IsInvertorWorking = (bool)item.IsInvertorWorking ? "Working" : "Not Working";
                    data.AHChargingMeterReading = item.AHChargingMeterReading;
                    data.AHDisChargingMeterReading = item.AHDisChargingMeterReading;
                    data.NumberOfBatteries = item.NumberOfBatteries;
                    data.BatteryAH = item.BatteryAH;
                    data.BatteryRatedVoltage = item.BatteryRatedVoltage;
                    data.TotalVoltage = item.TotalVoltage;
                    data.TotalCurrent = item.TotalCurrent;
                    data.NumberOfDefectiveModule = item.NumberOfDefectiveModule;
                    data.NumberOfDefectiveBattery = item.NumberOfDefectiveBattery;
                    data.SystemWorkingImageBase64 = item.SystemWorkingImage != null ? Convert.ToBase64String(item.SystemWorkingImage) : null;
                    data.SystemWorkingImageGeoTag = item.SystemWorkingImageGeoTag;
                    data.SystemMaintanenceImageBase64 = item.SystemMaintanenceImage != null ? Convert.ToBase64String(item.SystemMaintanenceImage) : null;
                    data.SystemMaintanenceImageGeoTag = item.SystemMaintanenceImageGeoTag;
                    data.UpdatedBy = item.UpdatedBy;
                    data.UpdatedOn = (DateTime)item.UpdatedOn;

                    OTRVEDDGACList.Add(data);
                }
            }
            return OTRVEDDGACList;
        }


    }
}
