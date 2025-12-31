using BSPL.Domain;
using BSPL.Facades;
using CredaData.Common.Model;
using DataModel;
using ElectionData.Client;
using System.Net;
using System.Reflection;

namespace CredaData.Common
{
    public class RVEDDGAlreadyCompletedFacade : Facade<TblRVEDDGMonitoringAlreadyCompleted, RVEDDGAlreadyCompletedModel>
    {
        private IReadOnlyRepository<TblRVEDDGMonitoringAlreadyCompleted> rveddgrepository;
        private IReadOnlyRepository<TblBlock> blockRepository;
        private IReadOnlyRepository<TblUser> userRepository;
        private IReadOnlyRepository<TblDistrict> distRepository;
        private IReadOnlyRepository<TblProject> projectRepository;
        private IReadOnlyRepository<TblSite> siteRepository;
        private IReadOnlyRepository<TblStage> stageRepository;
        private IReadOnlyRepository<TblDistrictandZonal> DLRepository;
        private IReadOnlyRepository<TblVillage> villageRepository;
        private IReadOnlyRepository<TblAdminPanelUser> adminPnlUserRepository;

        public RVEDDGAlreadyCompletedFacade(IReadOnlyRepository<TblRVEDDGMonitoringAlreadyCompleted> rveddgrepository,
            IReadOnlyRepository<TblBlock> blockRepository,
            IReadOnlyRepository<TblUser> userRepository,
            IReadOnlyRepository<TblDistrict> distRepository,
            IReadOnlyRepository<TblProject> projectRepository,
            IReadOnlyRepository<TblSite> siteRepository,
            IReadOnlyRepository<TblStage> stageRepository,
            IReadOnlyRepository<TblDistrictandZonal> dLRepository,
            IReadOnlyRepository<TblVillage> villageRepository,
            IReadOnlyRepository<TblAdminPanelUser> adminPnlUserRepository) : base(rveddgrepository)
        {
            this.rveddgrepository = rveddgrepository;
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
                projects = rveddgrepository.ListAll(d=>d.DistrictId==DistrictId).Select(d => new ProjectModel { Id = d.Id, InspectedBy = d.UpdatedBy }).ToList();
            }
            else if (BlockId != 0)
            {
                projects = rveddgrepository.ListAll(d => d.BlockId == BlockId).Select(d => new ProjectModel { Id = d.Id, InspectedBy = d.UpdatedBy }).ToList();
            }else
            {
                projects = rveddgrepository.ListAll().Select(d => new ProjectModel { Id = d.Id, InspectedBy = d.UpdatedBy }).ToList();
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
                    count = rveddgrepository.Count();
                }
                else if (user.ZonalId == -1)
                {
                    count = rveddgrepository.Count(d => d.DistrictId == user.DistrictId);
                }
                else
                {
                    var zonalList = userRepository.ListAll(d => d.MobileNumber == user.MobileNumber).Select(d => d.ZonalId).ToList();
                    var districtListbyZonalId = DLRepository.ListAll(d => zonalList.Contains(d.ZonalId)).Select(d => d.DistrictId).ToList();
                    count = rveddgrepository.Count(d => districtListbyZonalId.Contains(d.DistrictId));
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
                    projects = rveddgrepository.ListAll().Select(d => new ProjectModel { Id = d.Id, InspectedBy = d.UpdatedBy }).ToList();
                }
                else if (user.ZonalId == -1)
                {
                    projects = rveddgrepository.ListAll(d => d.DistrictId == user.DistrictId).Select(d => new ProjectModel { Id = d.Id, InspectedBy = d.UpdatedBy }).ToList();
                }
                else
                {
                    var zonalList = userRepository.ListAll(d => d.MobileNumber == user.MobileNumber).Select(d => d.ZonalId).ToList();
                    var districtListbyZonalId = DLRepository.ListAll(d => zonalList.Contains(d.ZonalId)).Select(d => d.DistrictId).ToList();
                    projects = rveddgrepository.ListAll(d => districtListbyZonalId.Contains(d.DistrictId)).Select(d => new ProjectModel { Id = d.Id, InspectedBy = d.UpdatedBy }).ToList();

                }
                return projects;
            }
            else
            {
                return projects;
            }
        }
        //Admin
        public List<VwAlreadyCompletedModel> RVEDDGACList(long DistrictId, long BlockId,long VillageId , long SIId , long UserId,long WorkingStatus)
        {
            List<TblRVEDDGMonitoringAlreadyCompleted> RVEDDGACs = new();

            var districtList = GetAdminPanelDistrictList(UserId);
            var districtIds = districtList.Select(dl => dl.Id).ToList();



            if (WorkingStatus == 0 && DistrictId == 0 && SIId == 0)
            {
                RVEDDGACs = rveddgrepository.ListAll(d => d.IsSystemWorking == false && districtIds.Contains((long)d.DistrictId));
            }
            else if (WorkingStatus == 1 && DistrictId == 0 && SIId == 0)
            {
                RVEDDGACs = rveddgrepository.ListAll(d => d.IsSystemWorking == true && districtIds.Contains((long)d.DistrictId));
            }
            else if (SIId != 0 && WorkingStatus == -1)
            {
                RVEDDGACs = rveddgrepository.ListAll(d => d.SIId == SIId && districtIds.Contains((long)d.DistrictId));
            }
            else if (SIId != 0 && WorkingStatus == 0)
            {
                RVEDDGACs = rveddgrepository.ListAll(d => d.SIId == SIId && d.IsSystemWorking == false && districtIds.Contains((long)d.DistrictId));
            }
            else if (SIId != 0 && WorkingStatus == 1)
            {
                RVEDDGACs = rveddgrepository.ListAll(d => d.SIId == SIId && d.IsSystemWorking == true && districtIds.Contains((long)d.DistrictId));
            }
            else if (DistrictId != 0 && BlockId == 0 && VillageId == 0 && WorkingStatus == -1)//when you select District and all Blocks
            {
                RVEDDGACs = rveddgrepository.ListAll(d => d.DistrictId == DistrictId);
            }
            else if (BlockId != 0 && VillageId == 0 && WorkingStatus == -1)//when you select District and Block
            {
                RVEDDGACs = rveddgrepository.ListAll(b => b.BlockId == BlockId);
            }
            else if (VillageId != 0 && WorkingStatus == -1)
            {
                RVEDDGACs = rveddgrepository.ListAll(b => b.VillageId == VillageId);
            }
            else if (DistrictId != 0 && BlockId == 0 && VillageId == 0 && WorkingStatus == 0)//when you select District and all Blocks
            {
                RVEDDGACs = rveddgrepository.ListAll(d => d.DistrictId == DistrictId && d.IsSystemWorking == false);
            }
            else if (DistrictId != 0 && BlockId == 0 && VillageId == 0 && WorkingStatus == 1)//when you select District and all Blocks
            {
                RVEDDGACs = rveddgrepository.ListAll(d => d.DistrictId == DistrictId && d.IsSystemWorking == true);
            }
            else if (BlockId != 0 && VillageId == 0 && WorkingStatus == 0)//when you select District and Block
            {
                RVEDDGACs = rveddgrepository.ListAll(b => b.BlockId == BlockId && b.IsSystemWorking == false);
            }
            else if (BlockId != 0 && VillageId == 0 && WorkingStatus == 1)//when you select District and Block
            {
                RVEDDGACs = rveddgrepository.ListAll(b => b.BlockId == BlockId && b.IsSystemWorking == true);
            }
            else if (VillageId != 0 && WorkingStatus == 0)
            {
                RVEDDGACs = rveddgrepository.ListAll(b => b.VillageId == VillageId && b.IsSystemWorking == false);
            }
            else if (VillageId != 0 && WorkingStatus == 1)
            {
                RVEDDGACs = rveddgrepository.ListAll(b => b.VillageId == VillageId && b.IsSystemWorking == true);
            }
            else
            {
                RVEDDGACs = rveddgrepository.ListAll(d => districtIds.Contains((long)d.DistrictId));
            }


            List<VwAlreadyCompletedModel> RVEDDGACList = new List<VwAlreadyCompletedModel>();
            if (RVEDDGACs != null)
            {
                var districts = distRepository.ListAll(a => RVEDDGACs.Select(d => d.DistrictId).ToList().Contains(a.Id)).Select(p => new { p.Id, p.DistrictName }).ToList();
                var blocks = blockRepository.ListAll(a => RVEDDGACs.Select(d => d.BlockId).ToList().Contains(a.Id)).Select(p => new { p.Id, p.BlockName }).ToList();
                var villages = villageRepository.ListAll(a => RVEDDGACs.Select(d => d.VillageId).ToList().Contains(a.Id)).Select(p => new { p.Id, p.VillageName }).ToList();
                var sites = siteRepository.ListAll(a => RVEDDGACs.Select(d => d.SiteId).ToList().Contains(a.Id)).Select(p => new { p.Id, p.SiteName }).ToList();
                var projects = projectRepository.ListAll(a => RVEDDGACs.Select(d => d.ProjectId).ToList().Contains(a.Id)).Select(p => new { p.Id, p.ProjectName }).ToList();
                foreach (var item in RVEDDGACs)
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
                    data.SIName = item.SIName; ;
                    data.IsSystemWorking = (bool)item.IsSystemWorking;
                    data.UpdatedOn = (DateTime)item.UpdatedOn;
                    RVEDDGACList.Add(data);
                }
            }
            return RVEDDGACList;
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
        public VwRVEDDGAlreadyCompletedDetailModel GetRVEDDGProject(long Id)
        {
            VwRVEDDGAlreadyCompletedDetailModel data = new();
            var RVEDDG = rveddgrepository.Get(Id);
            if (RVEDDG != null)
            {
                // Define the base directory inside the "ImageFolder"
                string baseDirectory = Path.Combine("ImageFolder", "RVEDDGMonitoringImages");

                // Load the byte data from the respective subfolders and populate the model
                LoadByteDataFromSubfolders(RVEDDG, baseDirectory, RVEDDG.Id);
            }
            if (RVEDDG == null)
            {
                return data;
            }
            var site = siteRepository.Get((long)RVEDDG.SiteId);
            var dist = distRepository.Get((long)RVEDDG.DistrictId);
            var block = blockRepository.Get((long)RVEDDG.BlockId);
            var village = villageRepository.Get((long)RVEDDG.VillageId);
            var project = projectRepository.Get((long)RVEDDG.ProjectId);

            data.Id = RVEDDG.Id;
            data.User = RVEDDG.UpdatedBy;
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
            data.InspectionDate = (DateTime)RVEDDG.InspectionDate;
            data.SIName = RVEDDG.SIName;
            data.SystemName = RVEDDG.SystemName;
            data.IsSystemWorking = (bool)RVEDDG.IsSystemWorking;
            data.MonthlyWorkingDays = RVEDDG.MonthlyWorkingDays;
            data.NumberOfBattery= RVEDDG.NumberOfBattery;
            data.BatteryAH= RVEDDG.BatteryAH;
            data.BatteryRatedVoltage= RVEDDG.BatteryRatedVoltage;
            data.MeasuredBatteryBankVoltage= RVEDDG.MeasuredBatteryBankVoltage;
            data.LastDateSystemDistilledWater= RVEDDG.LastDateSystemDistilledWater;
            data.NumberOfEstablishedSolarPanel= RVEDDG.NumberOfEstablishedSolarPanel;
            data.SolarPanelCapacity= RVEDDG.SolarPanelCapacity;
            data.TotalArray= RVEDDG.TotalArray;
            data.VoltageArray1 = RVEDDG.VoltageArray1;
            data.VoltageArray2 = RVEDDG.VoltageArray2;
            data.VoltageArray3 = RVEDDG.VoltageArray3;
            data.VoltageArray4 = RVEDDG.VoltageArray4;
            data.VoltageArray5 = RVEDDG.VoltageArray5;
            data.VoltageArray6 = RVEDDG.VoltageArray6;
            data.VoltageArray7 = RVEDDG.VoltageArray7;
            data.VoltageArray8 = RVEDDG.VoltageArray8;
            data.VoltageArray9 = RVEDDG.VoltageArray9;
            data.VoltageArray10 = RVEDDG.VoltageArray10;
            data.CurrentArray1 = RVEDDG.CurrentArray1;
            data.CurrentArray2 = RVEDDG.CurrentArray2;
            data.CurrentArray3 = RVEDDG.CurrentArray3;
            data.CurrentArray4 = RVEDDG.CurrentArray4;
            data.CurrentArray5 = RVEDDG.CurrentArray5;
            data.CurrentArray6 = RVEDDG.CurrentArray6;
            data.CurrentArray7 = RVEDDG.CurrentArray7;
            data.CurrentArray8 = RVEDDG.CurrentArray8;
            data.CurrentArray9 = RVEDDG.CurrentArray9;
            data.CurrentArray10 = RVEDDG.CurrentArray10;
            data.TotalVoltage=RVEDDG.TotalVoltage;
            data.TotalCurrent=RVEDDG.TotalCurrent;
            data.EnergyMeterReading=RVEDDG.EnergyMeterReading;
            data.AHChargingMeterReading=RVEDDG.AHChargingMeterReading;
            data.AhDischargingMeterReading=RVEDDG.AhDischargingMeterReading;
            data.NumberOfPoles=RVEDDG.NumberOfPoles;
            data.NumberOfFamilyMembersWithSystem=RVEDDG.NumberOfFamilyMembersWithSystem;
            data.NumberOfSystemWorkingConnection=RVEDDG.NumberOfSystemWorkingConnection;
            data.NumberOfEstablishedStreetLight=RVEDDG.NumberOfEstablishedStreetLight;
            data.SystemWorkingHours=RVEDDG.SystemWorkingHours;
            data.NumberOfWorkingStreetLights=RVEDDG.NumberOfWorkingStreetLights;
            data.IsSystemWorkingRemarks=RVEDDG.IsSystemWorkingRemarks;
            data.NumberOfDefectiveBattery=RVEDDG.NumberOfDefectiveBattery;
            data.NumberOfDefectiveModule=RVEDDG.NumberOfDefectiveModule;
            data.IsInvertorWorking=RVEDDG.IsInvertorWorking;
            data.PDNStatusRemark=RVEDDG.PDNStatusRemark;
            data.AnyOtherRemark=RVEDDG.AnyOtherRemark;

            data.ImageWithPanelAndControlRoom = RVEDDG.ImageWithPanelAndControlRoom != null ? Convert.ToBase64String(RVEDDG.ImageWithPanelAndControlRoom) : null;
            data.ImageWithPanelAndControlRoomType = RVEDDG.ImageWithPanelAndControlRoomType;

            data.ImageWithPDN = RVEDDG.ImageWithPDN != null ? Convert.ToBase64String(RVEDDG.ImageWithPDN) : null;
            data.ImageWithPDNType = RVEDDG.ImageWithPDNType;

            data.ImageWithFunctionality = RVEDDG.ImageWithFunctionality != null ? Convert.ToBase64String(RVEDDG.ImageWithFunctionality) : null;
            data.ImageWithFunctionalityType = RVEDDG.ImageWithFunctionalityType;

            data.ImageWithMeterReading = RVEDDG.ImageWithMeterReading != null ? Convert.ToBase64String(RVEDDG.ImageWithMeterReading) : null;
            data.ImageWithMeterReadingType = RVEDDG.ImageWithMeterReadingType;

            data.ImageWithMangpatra = RVEDDG.ImageWithMangpatra != null ? Convert.ToBase64String(RVEDDG.ImageWithMangpatra) : null;
            data.ImageWithMangpatraType = RVEDDG.ImageWithMangpatraType;

            data.GeoTag = RVEDDG.GeoTag;
            data.UpdatedBy = RVEDDG.UpdatedBy;
            data.UpdatedOn = (DateTime)RVEDDG.UpdatedOn;
            return data;
        }

        

        public static Dictionary<string, byte[]> ExtractByteData(TblRVEDDGMonitoringAlreadyCompleted stage)
        {
            var byteData = new Dictionary<string, byte[]>();
            var byteProperties = typeof(TblRVEDDGMonitoringAlreadyCompleted).GetProperties()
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

        public static void ClearByteProperties(TblRVEDDGMonitoringAlreadyCompleted stage)
        {
            var byteProperties = typeof(TblRVEDDGMonitoringAlreadyCompleted).GetProperties()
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
        public static void LoadByteDataFromSubfolders(TblRVEDDGMonitoringAlreadyCompleted stage, string baseDirectory, long stageId)
        {
            var byteProperties = typeof(TblRVEDDGMonitoringAlreadyCompleted).GetProperties()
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

        public List<DownloadRVEDDGACListModel> RVEDDGDownloadProjectList(long DistrictId, long BlockId, long VillageId, long SIId, long UserId, long WorkingStatus)
        {
            List<TblRVEDDGMonitoringAlreadyCompleted> RVEDDGACs = new();

            var districtList = GetAdminPanelDistrictList(UserId);
            var districtIds = districtList.Select(dl => dl.Id).ToList();


            if (WorkingStatus == 0 && DistrictId == 0 && SIId == 0)
            {
                RVEDDGACs = rveddgrepository.ListAll(d => d.IsSystemWorking == false && districtIds.Contains((long)d.DistrictId));
            }
            else if (WorkingStatus == 1 && DistrictId == 0 && SIId == 0)
            {
                RVEDDGACs = rveddgrepository.ListAll(d => d.IsSystemWorking == true && districtIds.Contains((long)d.DistrictId));
            }
            else if (SIId != 0 && WorkingStatus == -1)
            {
                RVEDDGACs = rveddgrepository.ListAll(d => d.SIId == SIId && districtIds.Contains((long)d.DistrictId));
            }
            else if (SIId != 0 && WorkingStatus == 0)
            {
                RVEDDGACs = rveddgrepository.ListAll(d => d.SIId == SIId && d.IsSystemWorking == false && districtIds.Contains((long)d.DistrictId));
            }
            else if (SIId != 0 && WorkingStatus == 1)
            {
                RVEDDGACs = rveddgrepository.ListAll(d => d.SIId == SIId && d.IsSystemWorking == true && districtIds.Contains((long)d.DistrictId));
            }
            else if (DistrictId != 0 && BlockId == 0 && VillageId == 0 && WorkingStatus == -1)//when you select District and all Blocks
            {
                RVEDDGACs = rveddgrepository.ListAll(d => d.DistrictId == DistrictId);
            }
            else if (BlockId != 0 && VillageId == 0 && WorkingStatus == -1)//when you select District and Block
            {
                RVEDDGACs = rveddgrepository.ListAll(b => b.BlockId == BlockId);
            }
            else if (VillageId != 0 && WorkingStatus == -1)
            {
                RVEDDGACs = rveddgrepository.ListAll(b => b.VillageId == VillageId);
            }
            else if (DistrictId != 0 && BlockId == 0 && VillageId == 0 && WorkingStatus == 0)//when you select District and all Blocks
            {
                RVEDDGACs = rveddgrepository.ListAll(d => d.DistrictId == DistrictId && d.IsSystemWorking == false);
            }
            else if (DistrictId != 0 && BlockId == 0 && VillageId == 0 && WorkingStatus == 1)//when you select District and all Blocks
            {
                RVEDDGACs = rveddgrepository.ListAll(d => d.DistrictId == DistrictId && d.IsSystemWorking == true);
            }
            else if (BlockId != 0 && VillageId == 0 && WorkingStatus == 0)//when you select District and Block
            {
                RVEDDGACs = rveddgrepository.ListAll(b => b.BlockId == BlockId && b.IsSystemWorking == false);
            }
            else if (BlockId != 0 && VillageId == 0 && WorkingStatus == 1)//when you select District and Block
            {
                RVEDDGACs = rveddgrepository.ListAll(b => b.BlockId == BlockId && b.IsSystemWorking == true);
            }
            else if (VillageId != 0 && WorkingStatus == 0)
            {
                RVEDDGACs = rveddgrepository.ListAll(b => b.VillageId == VillageId && b.IsSystemWorking == false);
            }
            else if (VillageId != 0 && WorkingStatus == 1)
            {
                RVEDDGACs = rveddgrepository.ListAll(b => b.VillageId == VillageId && b.IsSystemWorking == true);
            }
            else
            {
                RVEDDGACs = rveddgrepository.ListAll(d => districtIds.Contains((long)d.DistrictId));
            }

            List<DownloadRVEDDGACListModel> RVEDDGACList = new List<DownloadRVEDDGACListModel>();
            if (RVEDDGACs != null)
            {
                var districts = distRepository.ListAll(a => RVEDDGACs.Select(d => d.DistrictId).ToList().Contains(a.Id)).Select(p => new { p.Id, p.DistrictName }).ToList();
                var blocks = blockRepository.ListAll(a => RVEDDGACs.Select(d => d.BlockId).ToList().Contains(a.Id)).Select(p => new { p.Id, p.BlockName }).ToList();
                var villages = villageRepository.ListAll(a => RVEDDGACs.Select(d => d.VillageId).ToList().Contains(a.Id)).Select(p => new { p.Id, p.VillageName }).ToList();
                var sites = siteRepository.ListAll(a => RVEDDGACs.Select(d => d.SiteId).ToList().Contains(a.Id)).Select(p => new { p.Id, p.SiteName }).ToList();
                var projects = projectRepository.ListAll(a => RVEDDGACs.Select(d => d.ProjectId).ToList().Contains(a.Id)).Select(p => new { p.Id, p.ProjectName }).ToList();
                foreach (var item in RVEDDGACs)
                {
                    var DistrictName = districts.Where(a => a.Id == item.DistrictId).FirstOrDefault()?.DistrictName;
                    var BlockName = blocks.Where(a => a.Id == item.BlockId).FirstOrDefault()?.BlockName;
                    var VillageName = villages.Where(a => a.Id == item.VillageId).FirstOrDefault()?.VillageName;
                    var SiteName = sites.Where(a => a.Id == item.SiteId).FirstOrDefault()?.SiteName;
                    var ProjectName = projects.Where(a => a.Id == item.ProjectId).FirstOrDefault()?.ProjectName;
                    DownloadRVEDDGACListModel data = new DownloadRVEDDGACListModel();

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
                    data.InspectionDate = (DateTime)item.InspectionDate;
                    data.SIName = item.SIName;
                    data.SystemName = item.SystemName;
                    data.IsSystemWorking = (bool)item.IsSystemWorking ? "Working" : "Not Working";
                    data.MonthlyWorkingDays = item.MonthlyWorkingDays;
                    data.NumberOfBattery = item.NumberOfBattery;
                    data.BatteryAH = item.BatteryAH;
                    data.BatteryRatedVoltage = item.BatteryRatedVoltage;
                    data.MeasuredBatteryBankVoltage = item.MeasuredBatteryBankVoltage;
                    data.LastDateSystemDistilledWater = item.LastDateSystemDistilledWater;
                    data.NumberOfEstablishedSolarPanel = item.NumberOfEstablishedSolarPanel;
                    data.SolarPanelCapacity = item.SolarPanelCapacity;
                    data.TotalArray = item.TotalArray;
                    data.VoltageArray1 = item.VoltageArray1;
                    data.VoltageArray2 = item.VoltageArray2;
                    data.VoltageArray3 = item.VoltageArray3;
                    data.VoltageArray4 = item.VoltageArray4;
                    data.VoltageArray5 = item.VoltageArray5;
                    data.VoltageArray6 = item.VoltageArray6;
                    data.VoltageArray7 = item.VoltageArray7;
                    data.VoltageArray8 = item.VoltageArray8;
                    data.VoltageArray9 = item.VoltageArray9;
                    data.VoltageArray10 = item.VoltageArray10;
                    data.CurrentArray1 = item.CurrentArray1;
                    data.CurrentArray2 = item.CurrentArray2;
                    data.CurrentArray3 = item.CurrentArray3;
                    data.CurrentArray4 = item.CurrentArray4;
                    data.CurrentArray5 = item.CurrentArray5;
                    data.CurrentArray6 = item.CurrentArray6;
                    data.CurrentArray7 = item.CurrentArray7;
                    data.CurrentArray8 = item.CurrentArray8;
                    data.CurrentArray9 = item.CurrentArray9;
                    data.CurrentArray10 = item.CurrentArray10;
                    data.TotalVoltage = item.TotalVoltage;
                    data.TotalCurrent = item.TotalCurrent;
                    data.EnergyMeterReading = item.EnergyMeterReading;
                    data.AHChargingMeterReading = item.AHChargingMeterReading;
                    data.AhDischargingMeterReading = item.AhDischargingMeterReading;
                    data.NumberOfPoles = item.NumberOfPoles;
                    data.NumberOfFamilyMembersWithSystem = item.NumberOfFamilyMembersWithSystem;
                    data.NumberOfSystemWorkingConnection = item.NumberOfSystemWorkingConnection;
                    data.NumberOfEstablishedStreetLight = item.NumberOfEstablishedStreetLight;
                    data.SystemWorkingHours = item.SystemWorkingHours;
                    data.NumberOfWorkingStreetLights = item.NumberOfWorkingStreetLights;
                    data.IsSystemWorkingRemarks = item.IsSystemWorkingRemarks;
                    data.NumberOfDefectiveBattery = item.NumberOfDefectiveBattery;
                    data.NumberOfDefectiveModule = item.NumberOfDefectiveModule;
                    data.IsInvertorWorking = item.IsInvertorWorking;
                    data.PDNStatusRemark = item.PDNStatusRemark;
                    data.AnyOtherRemark = item.AnyOtherRemark;

                    data.ImageWithPanelAndControlRoom = item.ImageWithPanelAndControlRoom != null ? Convert.ToBase64String(item.ImageWithPanelAndControlRoom) : null;

                    data.ImageWithPDN = item.ImageWithPDN != null ? Convert.ToBase64String(item.ImageWithPDN) : null;

                    data.ImageWithFunctionality = item.ImageWithFunctionality != null ? Convert.ToBase64String(item.ImageWithFunctionality) : null;

                    data.ImageWithMeterReading = item.ImageWithMeterReading != null ? Convert.ToBase64String(item.ImageWithMeterReading) : null;

                    data.ImageWithMangpatra = item.ImageWithMangpatra != null ? Convert.ToBase64String(item.ImageWithMangpatra) : null;

                    data.GeoTag = item.GeoTag;
                    data.UpdatedBy = item.UpdatedBy;
                    data.UpdatedOn = (DateTime)item.UpdatedOn;


                    RVEDDGACList.Add(data);
                }
            }
            return RVEDDGACList;
        }

    }
}
