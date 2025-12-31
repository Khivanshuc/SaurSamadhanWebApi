using BSPL.Domain;
using BSPL.Facades;
using CredaData.Common.Model;
using DataModel;
using ElectionData.Client;
using LinqToDB.Linq;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Net;
using System.Reflection;
using System.Runtime.Intrinsics.X86;
using System.Security.Cryptography;
using System.Text.RegularExpressions;

namespace CredaData.Common
{
    public class SSYAlreadyCompletedFacade : Facade<TblSSYalreadyCompleted, SSYAlreadyCompletedModel>
    {
        private IReadOnlyRepository<TblSSYalreadyCompleted> ssyrepository;
        private IReadOnlyRepository<TblBlock> blockRepository;
        private IReadOnlyRepository<TblUser> userRepository;
        private IReadOnlyRepository<TblDistrict> distRepository;
        private IReadOnlyRepository<TblProject> projectRepository;
        private IReadOnlyRepository<TblSite> siteRepository;
        private IReadOnlyRepository<TblDistrictandZonal> DLRepository;
        private IReadOnlyRepository<TblStage> stageRepository;
        private IReadOnlyRepository<TblVillage> villageRepository;
        private IReadOnlyRepository<TblAdminPanelUser> adminPnlUserRepository;
        public SSYAlreadyCompletedFacade(IReadOnlyRepository<TblSSYalreadyCompleted> ssyrepository,
            IReadOnlyRepository<TblBlock> blockRepository,
            IReadOnlyRepository<TblUser> userRepository,
            IReadOnlyRepository<TblDistrict> distRepository,
            IReadOnlyRepository<TblProject> projectRepository,
            IReadOnlyRepository<TblSite> siteRepository,
            IReadOnlyRepository<TblStage> stageRepository,
            IReadOnlyRepository<TblDistrictandZonal> dLRepository,
            IReadOnlyRepository<TblVillage> villageRepository,
            IReadOnlyRepository<TblAdminPanelUser> adminPnlUserRepository) : base(ssyrepository)
        {
            this.ssyrepository = ssyrepository;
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
                projects = ssyrepository.ListAll(d => d.DistrictId == DistrictId).Select(d => new ProjectModel { Id = d.Id, InspectedBy = d.UpdatedBy }).ToList();
            }
            else if (BlockId != 0)
            {
                projects = ssyrepository.ListAll(d => d.BlockId == BlockId).Select(d => new ProjectModel { Id = d.Id, InspectedBy = d.UpdatedBy }).ToList();
            }
            else
            {
                projects = ssyrepository.ListAll().Select(d => new ProjectModel { Id = d.Id, InspectedBy = d.UpdatedBy }).ToList();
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
                    count = ssyrepository.Count();
                }
                else if (user.ZonalId == -1)
                {
                    count = ssyrepository.Count(d => d.DistrictId == user.DistrictId);
                }
                else
                {
                    var zonalList = userRepository.ListAll(d => d.MobileNumber == user.MobileNumber).Select(d => d.ZonalId).ToList();
                    var districtListbyZonalId = DLRepository.ListAll(d => zonalList.Contains(d.ZonalId)).Select(d => d.DistrictId).ToList();
                    count = ssyrepository.Count(d => districtListbyZonalId.Contains(d.DistrictId));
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
                    projects = ssyrepository.ListAll().Select(d => new ProjectModel { Id = d.Id, InspectedBy = d.UpdatedBy }).ToList();
                }
                else if (user.ZonalId == -1)
                {
                    projects = ssyrepository.ListAll(d => d.DistrictId == user.DistrictId).Select(d => new ProjectModel { Id = d.Id, InspectedBy = d.UpdatedBy }).ToList();
                }
                else
                {
                    var zonalList = userRepository.ListAll(d => d.MobileNumber == user.MobileNumber).Select(d => d.ZonalId).ToList();
                    var districtListbyZonalId = DLRepository.ListAll(d => zonalList.Contains(d.ZonalId)).Select(d => d.DistrictId).ToList();
                    projects = ssyrepository.ListAll(d => districtListbyZonalId.Contains(d.DistrictId)).Select(d => new ProjectModel { Id = d.Id, InspectedBy = d.UpdatedBy }).ToList();

                }
                return projects;
            }
            else
            {
                return projects;
            }
        }

        public List<VwFaultProjectModel> GetFaultProjects(long RegId, long PhaseId, string VillageName, DateTime InspectionDate)
        {
            List<VwFaultProjectModel> FaultProjectList = new List<VwFaultProjectModel>();

            var res = ssyrepository.ListAll();

            if (RegId != 0)
            {
                res = res.Where(item => item.Id == RegId).ToList();
            }
            if (PhaseId != 0)
            {
                res = res.Where(item => item.PhaseId == PhaseId).ToList();
            }
            if (VillageName != null && VillageName !="")
            {
                var VillageIds = villageRepository.ListAll(a => a.VillageName.Contains(VillageName)).Select(a => a.Id).ToList();
                res = res.Where(item => item.VillageId.HasValue && VillageIds.Contains(item.VillageId.Value)).ToList();
            }
            if (InspectionDate != DateTime.MinValue)
            {
                res = res.Where(item => item.InspectionDate == InspectionDate).ToList();
            }
            var Villages = villageRepository.ListAll(a => res.Select(a => a.VillageId).ToList().Contains(a.Id));
            var Blocks = blockRepository.ListAll(a => res.Select(a => a.BlockId).ToList().Contains(a.Id));
            var ProjectIds = res.Select(a => a.ProjectId).ToList();
            var Projects = projectRepository.ListAll(a => ProjectIds.Contains(a.Id));
            foreach (var item in res)
            {
                VwFaultProjectModel data = new();
                data.Id = item.Id;
                data.RegID = "Reg" + item.Id;
                data.ComplaintDate = (DateTime)item.InspectionDate;
                data.Phase = "Phase" + item.PhaseId;
                data.Type = Projects.Where(a => a.Id == item.ProjectId).FirstOrDefault().ProjectName;
                data.Gram = Villages.Where(v => v.Id == item.VillageId).FirstOrDefault().VillageName;
                data.CapacityOrType = item.ModuleCapacity;
                data.BeneficiaryOrSiteName = item.PlaceorBeneficiaryName;
                data.Block = Blocks.Where(v => v.Id == item.BlockId).FirstOrDefault().BlockName;
                data.Remark = item.IsSystemWorkingRemarks;
                FaultProjectList.Add(data);
            }
            return FaultProjectList;
        }
        public VwFaultDetailModel GetFaultProjects(long RegId)
        {
            VwFaultDetailModel FaultDetail = new();

            var res = ssyrepository.Get(a => a.Id == RegId);
            var Village = villageRepository.Get(a => a.Id == res.VillageId);
            var Block = blockRepository.Get(a => a.Id == res.BlockId);
            var Project = projectRepository.Get(a => a.Id == res.ProjectId);

            VwFaultDetailModel data = new();
            data.Id = res.Id;
            data.RegID = "Reg" + res.Id;
            data.ComplaintDate = (DateTime)res.InspectionDate;
            data.Phase = "Phase" + res.PhaseId;
            data.Type = Project.ProjectName;
            data.Gram = Village.VillageName;
            data.CapacityOrType = res.ModuleCapacity;
            data.BeneficiaryOrSiteName = res.PlaceorBeneficiaryName;
            data.Block = Block.BlockName;
            data.Remark = res.IsSystemWorkingRemarks;
            data.FaultImageBase64 = res.SystemWorkingImage != null ? Convert.ToBase64String(res.SystemWorkingImage) : null;
            data.FaultImageGeoTag = res.GeoTag;
            data.FaultImageType=res.SystemWorkingImageType;
            return data;
        }
        public List<VwAlreadyCompletedModel> SSYACList(long DistrictId, long BlockId, long VillageId, long SIId, long UserId, long WorkingStatus)
        {
            List<TblSSYalreadyCompleted> SSYACs = new();

            var districtList = GetAdminPanelDistrictList(UserId);
            var districtIds = districtList.Select(dl => dl.Id).ToList();



            if (WorkingStatus == 0 && DistrictId == 0 && SIId == 0)
            {
                SSYACs = ssyrepository.ListAll(d => d.IsSystemWorking == false && districtIds.Contains((long)d.DistrictId));
            }
            else if (WorkingStatus == 1 && DistrictId == 0 && SIId == 0)
            {
                SSYACs = ssyrepository.ListAll(d => d.IsSystemWorking == true && districtIds.Contains((long)d.DistrictId));
            }
            else if (SIId != 0 && WorkingStatus == -1)
            {
                SSYACs = ssyrepository.ListAll(d => d.SIId == SIId && districtIds.Contains((long)d.DistrictId));
            }
            else if (SIId != 0 && WorkingStatus == 0)
            {
                SSYACs = ssyrepository.ListAll(d => d.SIId == SIId && d.IsSystemWorking == false && districtIds.Contains((long)d.DistrictId));
            }
            else if (SIId != 0 && WorkingStatus == 1)
            {
                SSYACs = ssyrepository.ListAll(d => d.SIId == SIId && d.IsSystemWorking == true && districtIds.Contains((long)d.DistrictId));
            }
            else if (DistrictId != 0 && BlockId == 0 && VillageId == 0 && WorkingStatus == -1)//when you select District and all Blocks
            {
                SSYACs = ssyrepository.ListAll(d => d.DistrictId == DistrictId);
            }
            else if (BlockId != 0 && VillageId == 0 && WorkingStatus == -1)//when you select District and Block
            {
                SSYACs = ssyrepository.ListAll(b => b.BlockId == BlockId);
            }
            else if (VillageId != 0 && WorkingStatus == -1)
            {
                SSYACs = ssyrepository.ListAll(b => b.VillageId == VillageId);
            }
            else if (DistrictId != 0 && BlockId == 0 && VillageId == 0 && WorkingStatus == 0)//when you select District and all Blocks
            {
                SSYACs = ssyrepository.ListAll(d => d.DistrictId == DistrictId && d.IsSystemWorking == false);
            }
            else if (DistrictId != 0 && BlockId == 0 && VillageId == 0 && WorkingStatus == 1)//when you select District and all Blocks
            {
                SSYACs = ssyrepository.ListAll(d => d.DistrictId == DistrictId && d.IsSystemWorking == true);
            }
            else if (BlockId != 0 && VillageId == 0 && WorkingStatus == 0)//when you select District and Block
            {
                SSYACs = ssyrepository.ListAll(b => b.BlockId == BlockId && b.IsSystemWorking == false);
            }
            else if (BlockId != 0 && VillageId == 0 && WorkingStatus == 1)//when you select District and Block
            {
                SSYACs = ssyrepository.ListAll(b => b.BlockId == BlockId && b.IsSystemWorking == true);
            }
            else if (VillageId != 0 && WorkingStatus == 0)
            {
                SSYACs = ssyrepository.ListAll(b => b.VillageId == VillageId && b.IsSystemWorking == false);
            }
            else if (VillageId != 0 && WorkingStatus == 1)
            {
                SSYACs = ssyrepository.ListAll(b => b.VillageId == VillageId && b.IsSystemWorking == true);
            }
            else
            {
                SSYACs = ssyrepository.ListAll(d => districtIds.Contains((long)d.DistrictId));
            }

            List<VwAlreadyCompletedModel> SSYACList = new List<VwAlreadyCompletedModel>();
            if (SSYACs != null)
            {
                var districts = distRepository.ListAll(a => SSYACs.Select(d => d.DistrictId).ToList().Contains(a.Id)).Select(p => new { p.Id, p.DistrictName }).ToList();
                var blocks = blockRepository.ListAll(a => SSYACs.Select(d => d.BlockId).ToList().Contains(a.Id)).Select(p => new { p.Id, p.BlockName }).ToList();
                var villages = villageRepository.ListAll(a => SSYACs.Select(d => d.VillageId).ToList().Contains(a.Id)).Select(p => new { p.Id, p.VillageName }).ToList();
                var sites = siteRepository.ListAll(a => SSYACs.Select(d => d.SiteId).ToList().Contains(a.Id)).Select(p => new { p.Id, p.SiteName }).ToList();
                var projects = projectRepository.ListAll(a => SSYACs.Select(d => d.ProjectId).ToList().Contains(a.Id)).Select(p => new { p.Id, p.ProjectName }).ToList();
                foreach (var item in SSYACs)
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
                    data.PlaceOrBeneficiaryId = item.PlaceorBeneficiaryId;
                    data.PlaceOrBeneficiaryName = item.PlaceorBeneficiaryName;
                    data.IsSystemWorking = (bool)item.IsSystemWorking;
                    data.UpdatedOn = (DateTime)item.UpdatedOn;
                    SSYACList.Add(data);
                }
            }
            return SSYACList;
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
        public VwSSYalreadyCompletedDetailModel GetSSYProject(long Id)
        {
            VwSSYalreadyCompletedDetailModel data = new();
            var SSY = ssyrepository.Get(Id);

            if (SSY != null)
            {
                // Define the base directory inside the "ImageFolder"
                string baseDirectory = Path.Combine("ImageFolder", "SSYImages");

                // Load the byte[] data from subfolders back into the object
                LoadByteDataFromSubfolders(SSY, baseDirectory, SSY.Id);
            }

            if (SSY == null)
            {
                return data;
            }
            var site = siteRepository.Get((long)SSY.SiteId);
            var dist = distRepository.Get((long)SSY.DistrictId);
            var block = blockRepository.Get((long)SSY.BlockId);
            var village = villageRepository.Get((long)SSY.VillageId);
            var project = projectRepository.Get((long)SSY.ProjectId);

            data.Id = SSY.Id;
            data.UserName = SSY.UpdatedBy;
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
            
            if (project != null)
            {
                data.ProjectName = project.ProjectName;
            }
            data.SIName= SSY.SIName;
            data.PlaceOrBeneficiaryId = SSY.PlaceorBeneficiaryId;
            data.PlaceOrBeneficiaryName = SSY.PlaceorBeneficiaryName;
            data.InspectionDate = (DateTime)SSY.InspectionDate;
            data.IsSystemWorking = (bool)SSY.IsSystemWorking;
            data.PumpStatus = (bool)SSY.PumpStatus;
            data.ControllerStatus = (bool)SSY.ControllerStatus;
            data.SystemLayout = SSY.SystemLayout;
            data.IsModuleWorking = (bool)SSY.IsModuleWorking;
            data.NumberOfModules = SSY.NumberOfModules;
            data.ModuleCapacity = SSY.ModuleCapacity;
            data.StructureStatus = (bool)SSY.StructureStatus;
            data.ControllerMake = SSY.ControllerMake;
            data.PipelineStatus = (bool)SSY.PipelineStatus;
            data.LightingArrester = (bool)SSY.LightingArrester;
            data.IsWaterLeaking = (bool)SSY.IsWaterLeaking;
            data.TankLidStatus = (bool)SSY.TankLidStatus;
            data.IsSensorWorking = (bool)SSY.IsSensorWorking;
            data.IsUnionWorking = (bool)SSY.IsUnionWorking;
            data.IsNippleWorking = (bool)SSY.IsNippleWorking;
            data.IsSocketWorking = (bool)SSY.IsSocketWorking;
            data.IsGateValveWorking = (bool)SSY.IsGateValveWorking;
            data.IsCableWorking = (bool)SSY.IsCableWorking;
            data.IsRopeWireWorking = (bool)SSY.IsRopeWireWorking;
            data.IsStandPostCorrectionNeeded = (bool)SSY.IsStandPostCorrectionNeeded;
            data.IsSystemClean = (bool)SSY.IsSystemClean;
            data.LastWaterTankCleanDate = (DateTime)SSY.LastWaterTankCleanDate;
            data.SystemWorkingImage = SSY.SystemWorkingImage != null ? Convert.ToBase64String(SSY.SystemWorkingImage) : null;
            data.SystemWorkingImageType = SSY.SystemWorkingImageType;
            data.GeoTag = SSY.GeoTag;
            data.UpdatedBy = SSY.UpdatedBy;
            data.UpdatedOn = (DateTime)SSY.UpdatedOn;
            return data;
        }

        public static Dictionary<string, byte[]> ExtractByteData(TblSSYalreadyCompleted stage)
        {
            var byteData = new Dictionary<string, byte[]>();
            var byteProperties = typeof(TblSSYalreadyCompleted).GetProperties()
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
        public static void ClearByteProperties(TblSSYalreadyCompleted stage)
        {
            var byteProperties = typeof(TblSSYalreadyCompleted).GetProperties()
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
        public static void LoadByteDataFromSubfolders(TblSSYalreadyCompleted stage, string baseDirectory, long stageId)
        {
            var byteProperties = typeof(TblSSYalreadyCompleted).GetProperties()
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

        public List<DownloadSSYACListModel> SSYDownloadProjectList(long DistrictId, long BlockId, long VillageId, long SIId, long UserId, long WorkingStatus)
        {
            List<TblSSYalreadyCompleted> SSYACs = new();

            var districtList = GetAdminPanelDistrictList(UserId);
            var districtIds = districtList.Select(dl => dl.Id).ToList();



            if (WorkingStatus == 0 && DistrictId == 0 && SIId == 0)
            {
                SSYACs = ssyrepository.ListAll(d => d.IsSystemWorking == false && districtIds.Contains((long)d.DistrictId));
            }
            else if (WorkingStatus == 1 && DistrictId == 0 && SIId == 0)
            {
                SSYACs = ssyrepository.ListAll(d => d.IsSystemWorking == true && districtIds.Contains((long)d.DistrictId));
            }
            else if (SIId != 0 && WorkingStatus == -1)
            {
                SSYACs = ssyrepository.ListAll(d => d.SIId == SIId && districtIds.Contains((long)d.DistrictId));
            }
            else if (SIId != 0 && WorkingStatus == 0)
            {
                SSYACs = ssyrepository.ListAll(d => d.SIId == SIId && d.IsSystemWorking == false && districtIds.Contains((long)d.DistrictId));
            }
            else if (SIId != 0 && WorkingStatus == 1)
            {
                SSYACs = ssyrepository.ListAll(d => d.SIId == SIId && d.IsSystemWorking == true && districtIds.Contains((long)d.DistrictId));
            }
            else if (DistrictId != 0 && BlockId == 0 && VillageId == 0 && WorkingStatus == -1)//when you select District and all Blocks
            {
                SSYACs = ssyrepository.ListAll(d => d.DistrictId == DistrictId);
            }
            else if (BlockId != 0 && VillageId == 0 && WorkingStatus == -1)//when you select District and Block
            {
                SSYACs = ssyrepository.ListAll(b => b.BlockId == BlockId);
            }
            else if (VillageId != 0 && WorkingStatus == -1)
            {
                SSYACs = ssyrepository.ListAll(b => b.VillageId == VillageId);
            }
            else if (DistrictId != 0 && BlockId == 0 && VillageId == 0 && WorkingStatus == 0)//when you select District and all Blocks
            {
                SSYACs = ssyrepository.ListAll(d => d.DistrictId == DistrictId && d.IsSystemWorking == false);
            }
            else if (DistrictId != 0 && BlockId == 0 && VillageId == 0 && WorkingStatus == 1)//when you select District and all Blocks
            {
                SSYACs = ssyrepository.ListAll(d => d.DistrictId == DistrictId && d.IsSystemWorking == true);
            }
            else if (BlockId != 0 && VillageId == 0 && WorkingStatus == 0)//when you select District and Block
            {
                SSYACs = ssyrepository.ListAll(b => b.BlockId == BlockId && b.IsSystemWorking == false);
            }
            else if (BlockId != 0 && VillageId == 0 && WorkingStatus == 1)//when you select District and Block
            {
                SSYACs = ssyrepository.ListAll(b => b.BlockId == BlockId && b.IsSystemWorking == true);
            }
            else if (VillageId != 0 && WorkingStatus == 0)
            {
                SSYACs = ssyrepository.ListAll(b => b.VillageId == VillageId && b.IsSystemWorking == false);
            }
            else if (VillageId != 0 && WorkingStatus == 1)
            {
                SSYACs = ssyrepository.ListAll(b => b.VillageId == VillageId && b.IsSystemWorking == true);
            }
            else
            {
                SSYACs = ssyrepository.ListAll(d => districtIds.Contains((long)d.DistrictId));
            }

            List<DownloadSSYACListModel> SSYACList = new List<DownloadSSYACListModel>();
            if (SSYACs != null)
            {
                var districts = distRepository.ListAll(a => SSYACs.Select(d => d.DistrictId).ToList().Contains(a.Id)).Select(p => new { p.Id, p.DistrictName }).ToList();
                var blocks = blockRepository.ListAll(a => SSYACs.Select(d => d.BlockId).ToList().Contains(a.Id)).Select(p => new { p.Id, p.BlockName }).ToList();
                var villages = villageRepository.ListAll(a => SSYACs.Select(d => d.VillageId).ToList().Contains(a.Id)).Select(p => new { p.Id, p.VillageName }).ToList();
                var sites = siteRepository.ListAll(a => SSYACs.Select(d => d.SiteId).ToList().Contains(a.Id)).Select(p => new { p.Id, p.SiteName }).ToList();
                var projects = projectRepository.ListAll(a => SSYACs.Select(d => d.ProjectId).ToList().Contains(a.Id)).Select(p => new { p.Id, p.ProjectName }).ToList();
                foreach (var item in SSYACs)
                {
                    var DistrictName = districts.Where(a => a.Id == item.DistrictId).FirstOrDefault()?.DistrictName;
                    var BlockName = blocks.Where(a => a.Id == item.BlockId).FirstOrDefault()?.BlockName;
                    var VillageName = villages.Where(a => a.Id == item.VillageId).FirstOrDefault()?.VillageName;
                    var SiteName = sites.Where(a => a.Id == item.SiteId).FirstOrDefault()?.SiteName;
                    var ProjectName = projects.Where(a => a.Id == item.ProjectId).FirstOrDefault()?.ProjectName;
                    DownloadSSYACListModel data = new DownloadSSYACListModel();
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
                    data.PlaceOrBeneficiaryId = item.PlaceorBeneficiaryId;
                    data.PlaceOrBeneficiaryName = item.PlaceorBeneficiaryName;
                    data.InspectionDate = (DateTime)item.InspectionDate;
                    data.IsSystemWorking = (bool)item.IsSystemWorking ? "Working" : "Not Working";
                    data.PumpStatus = (bool)item.PumpStatus ? "Working" : "Not Working";
                    data.ControllerStatus = (bool)item.ControllerStatus ? "Working" : "Not Working";
                    data.SystemLayout = item.SystemLayout;
                    data.IsModuleWorking = (bool)item.IsModuleWorking ? "Working" : "Not Working";
                    data.NumberOfModules = item.NumberOfModules;
                    data.ModuleCapacity = item.ModuleCapacity;
                    data.StructureStatus = (bool)item.StructureStatus ? "Working" : "Not Working";
                    data.ControllerMake = item.ControllerMake;
                    data.PipelineStatus = (bool)item.PipelineStatus ? "Working" : "Not Working";
                    data.LightingArrester = (bool)item.LightingArrester ? "Working" : "Not Working";
                    data.IsWaterLeaking = (bool)item.IsWaterLeaking ? "Working" : "Not Working";
                    data.TankLidStatus = (bool)item.TankLidStatus ? "Working" : "Not Working";
                    data.IsSensorWorking = (bool)item.IsSensorWorking ? "Working" : "Not Working";
                    data.IsUnionWorking = (bool)item.IsUnionWorking ? "Working" : "Not Working";
                    data.IsNippleWorking = (bool)item.IsNippleWorking ? "Working" : "Not Working";
                    data.IsSocketWorking = (bool)item.IsSocketWorking ? "Working" : "Not Working";
                    data.IsGateValveWorking = (bool)item.IsGateValveWorking ? "Working" : "Not Working";
                    data.IsCableWorking = (bool)item.IsCableWorking ? "Working" : "Not Working";
                    data.IsRopeWireWorking = (bool)item.IsRopeWireWorking ? "Working" : "Not Working";
                    data.IsStandPostCorrectionNeeded = (bool)item.IsStandPostCorrectionNeeded ? "Working" : "Not Working";
                    data.IsSystemClean = (bool)item.IsSystemClean ? "Working" : "Not Working";
                    data.LastWaterTankCleanDate = (DateTime)item.LastWaterTankCleanDate;
                    data.SystemWorkingImage = item.SystemWorkingImage != null ? Convert.ToBase64String(item.SystemWorkingImage) : null;
                    data.GeoTag = item.GeoTag;
                    data.UpdatedBy = item.UpdatedBy;
                    data.UpdatedOn = (DateTime)item.UpdatedOn;
                    SSYACList.Add(data);
                }
            }
            return SSYACList;
        }
    }
}
