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
    public class CMGaonGangaYojnaAlreadyCompletedFacade : Facade<TblCMGaonGangaYojnaAlreadyCompleted, CMGaonGangaYojnaAlreadyCompletedModel>
    {
        private IReadOnlyRepository<TblCMGaonGangaYojnaAlreadyCompleted> cMGGYRepository;
        private IReadOnlyRepository<TblBlock> blockRepository;
        private IReadOnlyRepository<TblUser> userRepository;
        private IReadOnlyRepository<TblDistrict> distRepository;
        private IReadOnlyRepository<TblProject> projectRepository;
        private IReadOnlyRepository<TblSite> siteRepository;
        private IReadOnlyRepository<TblStage> stageRepository;
        private IReadOnlyRepository<TblDistrictandZonal> DLRepository;
        private IReadOnlyRepository<TblVillage> villageRepository;
        private IReadOnlyRepository<TblAdminPanelUser> adminPnlUserRepository;

        public CMGaonGangaYojnaAlreadyCompletedFacade(IReadOnlyRepository<TblCMGaonGangaYojnaAlreadyCompleted> cMGGYRepository,
            IReadOnlyRepository<TblBlock> blockRepository,
            IReadOnlyRepository<TblUser> userRepository,
            IReadOnlyRepository<TblDistrict> distRepository,
            IReadOnlyRepository<TblProject> projectRepository,
            IReadOnlyRepository<TblSite> siteRepository,
            IReadOnlyRepository<TblStage> stageRepository,
            IReadOnlyRepository<TblDistrictandZonal> dLRepository,
            IReadOnlyRepository<TblVillage> villageRepository,
            IReadOnlyRepository<TblAdminPanelUser> adminPnlUserRepository) : base(cMGGYRepository)
        {
            this.cMGGYRepository = cMGGYRepository;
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
                projects = cMGGYRepository.ListAll(d => d.DistrictId == DistrictId).Select(d => new ProjectModel { Id = d.Id, InspectedBy = d.UpdatedBy }).ToList();
            }
            else if (BlockId != 0)
            {
                projects = cMGGYRepository.ListAll(d => d.BlockId == BlockId).Select(d => new ProjectModel { Id = d.Id, InspectedBy = d.UpdatedBy }).ToList();
            }
            else
            {
                projects = cMGGYRepository.ListAll().Select(d => new ProjectModel { Id = d.Id, InspectedBy = d.UpdatedBy }).ToList();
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
                    count = cMGGYRepository.Count();
                }
                else if (user.ZonalId == -1)
                {
                    count = cMGGYRepository.Count(d => d.DistrictId == user.DistrictId);
                }
                else
                {
                    var zonalList = userRepository.ListAll(d => d.MobileNumber == user.MobileNumber).Select(d => d.ZonalId).ToList();
                    var districtListbyZonalId = DLRepository.ListAll(d => zonalList.Contains(d.ZonalId)).Select(d => d.DistrictId).ToList();
                    count = cMGGYRepository.Count(d => districtListbyZonalId.Contains(d.DistrictId));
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
                    projects = cMGGYRepository.ListAll().Select(d => new ProjectModel { Id = d.Id, InspectedBy = d.UpdatedBy }).ToList();
                }
                else if (user.ZonalId == -1)
                {
                    projects = cMGGYRepository.ListAll(d => d.DistrictId == user.DistrictId).Select(d => new ProjectModel { Id = d.Id, InspectedBy = d.UpdatedBy }).ToList();
                }
                else
                {
                    var zonalList = userRepository.ListAll(d => d.MobileNumber == user.MobileNumber).Select(d => d.ZonalId).ToList();
                    var districtListbyZonalId = DLRepository.ListAll(d => zonalList.Contains(d.ZonalId)).Select(d => d.DistrictId).ToList();
                    projects = cMGGYRepository.ListAll(d => districtListbyZonalId.Contains(d.DistrictId)).Select(d => new ProjectModel { Id = d.Id, InspectedBy = d.UpdatedBy }).ToList();

                }
                return projects;
            }
            else
            {
                return projects;
            }
        }
        //Admin
        public List<VwAlreadyCompletedModel> CMGGYACList(long DistrictId, long BlockId, long VillageId, long SIId, long UserId, long WorkingStatus)
        {
            List<TblCMGaonGangaYojnaAlreadyCompleted> CMGGYACs = new();
            var districtList = GetAdminPanelDistrictList(UserId);
            var districtIds = districtList.Select(dl => dl.Id).ToList();



            if (WorkingStatus == 0 && DistrictId == 0 && SIId == 0)
            {
                CMGGYACs = cMGGYRepository.ListAll(d => d.IsSystemWorking == false && districtIds.Contains((long)d.DistrictId));
            }
            else if (WorkingStatus == 1 && DistrictId == 0 && SIId == 0)
            {
                CMGGYACs = cMGGYRepository.ListAll(d => d.IsSystemWorking == true && districtIds.Contains((long)d.DistrictId));
            }
            else if (SIId != 0 && WorkingStatus == -1)
            {
                CMGGYACs = cMGGYRepository.ListAll(d => d.SIId == SIId && districtIds.Contains((long)d.DistrictId));
            }
            else if (SIId != 0 && WorkingStatus == 0)
            {
                CMGGYACs = cMGGYRepository.ListAll(d => d.SIId == SIId && d.IsSystemWorking == false && districtIds.Contains((long)d.DistrictId));
            }
            else if (SIId != 0 && WorkingStatus == 1)
            {
                CMGGYACs = cMGGYRepository.ListAll(d => d.SIId == SIId && d.IsSystemWorking == true && districtIds.Contains((long)d.DistrictId));
            }
            else if (DistrictId != 0 && BlockId == 0 && VillageId == 0 && WorkingStatus == -1)//when you select District and all Blocks
            {
                CMGGYACs = cMGGYRepository.ListAll(d => d.DistrictId == DistrictId);
            }
            else if (BlockId != 0 && VillageId == 0 && WorkingStatus == -1)//when you select District and Block
            {
                CMGGYACs = cMGGYRepository.ListAll(b => b.BlockId == BlockId);
            }
            else if (VillageId != 0 && WorkingStatus == -1)
            {
                CMGGYACs = cMGGYRepository.ListAll(b => b.VillageId == VillageId);
            }
            else if (DistrictId != 0 && BlockId == 0 && VillageId == 0 && WorkingStatus == 0)//when you select District and all Blocks
            {
                CMGGYACs = cMGGYRepository.ListAll(d => d.DistrictId == DistrictId && d.IsSystemWorking == false);
            }
            else if (DistrictId != 0 && BlockId == 0 && VillageId == 0 && WorkingStatus == 1)//when you select District and all Blocks
            {
                CMGGYACs = cMGGYRepository.ListAll(d => d.DistrictId == DistrictId && d.IsSystemWorking == true);
            }
            else if (BlockId != 0 && VillageId == 0 && WorkingStatus == 0)//when you select District and Block
            {
                CMGGYACs = cMGGYRepository.ListAll(b => b.BlockId == BlockId && b.IsSystemWorking == false);
            }
            else if (BlockId != 0 && VillageId == 0 && WorkingStatus == 1)//when you select District and Block
            {
                CMGGYACs = cMGGYRepository.ListAll(b => b.BlockId == BlockId && b.IsSystemWorking == true);
            }
            else if (VillageId != 0 && WorkingStatus == 0)
            {
                CMGGYACs = cMGGYRepository.ListAll(b => b.VillageId == VillageId && b.IsSystemWorking == false);
            }
            else if (VillageId != 0 && WorkingStatus == 1)
            {
                CMGGYACs = cMGGYRepository.ListAll(b => b.VillageId == VillageId && b.IsSystemWorking == true);
            }
            else
            {
                CMGGYACs = cMGGYRepository.ListAll(d => districtIds.Contains((long)d.DistrictId));
            }

            List<VwAlreadyCompletedModel> CMGGYACList = new List<VwAlreadyCompletedModel>();
            if (CMGGYACs != null)
            {
                var districts = distRepository.ListAll(a => CMGGYACs.Select(d => d.DistrictId).ToList().Contains(a.Id)).Select(p => new { p.Id, p.DistrictName }).ToList();
                var blocks = blockRepository.ListAll(a => CMGGYACs.Select(d => d.BlockId).ToList().Contains(a.Id)).Select(p => new { p.Id, p.BlockName }).ToList();
                var villages = villageRepository.ListAll(a => CMGGYACs.Select(d => d.VillageId).ToList().Contains(a.Id)).Select(p => new { p.Id, p.VillageName }).ToList();
                var sites = siteRepository.ListAll(a => CMGGYACs.Select(d => d.SiteId).ToList().Contains(a.Id)).Select(p => new { p.Id, p.SiteName }).ToList();
                var projects = projectRepository.ListAll(a => CMGGYACs.Select(d => d.ProjectId).ToList().Contains(a.Id)).Select(p => new { p.Id, p.ProjectName }).ToList();
                foreach (var item in CMGGYACs)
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
                    data.SIName = "SI Not Exist";
                    data.IsSystemWorking = (bool)item.IsSystemWorking;
                    data.UpdatedOn = (DateTime)item.UpdatedOn;
                    CMGGYACList.Add(data);
                }
            }
            return CMGGYACList;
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
        public VwCMGGYAlreadyCompletedDetailModel GetCMGGYProject(long Id)
        {
            VwCMGGYAlreadyCompletedDetailModel data = new();
            var CMGGY = cMGGYRepository.Get(Id);

            if (CMGGY != null)
            {
                // Define the base directory inside the "ImageFolder"
                string baseDirectory = Path.Combine("ImageFolder", "CMGaonGangaYojnaImages");

                // Load the byte data from the respective subfolders and populate the model
                LoadByteDataFromSubfolders(CMGGY, baseDirectory, CMGGY.Id);
            }

            if (CMGGY == null)
            {
                return data;
            }
            var site = siteRepository.Get((long)CMGGY.SiteId);
            var dist = distRepository.Get((long)CMGGY.DistrictId);
            var block = blockRepository.Get((long)CMGGY.BlockId);
            var village = villageRepository.Get((long)CMGGY.VillageId);
            var project = projectRepository.Get((long)CMGGY.ProjectId);
            data.Id = CMGGY.Id;
            data.User = CMGGY.UpdatedBy;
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
            data.InspectionDate = (DateTime)CMGGY.InspectionDate;
            data.GramPanchayatName = CMGGY.GramPanchayatName;
            data.WaterSourceName = CMGGY.WaterSourceName;
            data.PondCount = (int)CMGGY.PondCount;
            data.SurfaceCapacityinHP = (int)CMGGY.SurfaceCapacityinHP;
            data.SurfaceCapacityCount = (int)CMGGY.SurfaceCapacityCount;
            data.PumpStatus = (bool)CMGGY.PumpStatus;
            data.WorkingPumpCount = (float)CMGGY.WorkingPumpCount;
            data.NonWorkingPumpCount = (float)CMGGY.NonWorkingPumpCount;
            data.ControllerStatus = (bool)CMGGY.ControllerStatus;
            data.WorkingControllerCount = (float)CMGGY.WorkingControllerCount;
            data.NonWorkingControllerCount = (float)CMGGY.NonWorkingControllerCount;
            data.SolarModule = CMGGY.SolarModule;
            data.LightningArresterStatus = CMGGY.LightningArresterStatus;
            data.PipelineLength = CMGGY.PipelineLength;
            data.PipeLineStatusRemark = CMGGY.PipeLineStatusRemark;
            data.SafetyFencingLength = (int)CMGGY.SafetyFencingLength;
            data.FencingAndGateStatusRemark = CMGGY.FencingAndGateStatusRemark;
            data.ControlRoomandPumpStatusComment = CMGGY.ControlRoomandPumpStatusComment;
            data.IsSystemWorking = (bool)CMGGY.IsSystemWorking;
            data.OtherRemark = CMGGY.OtherRemark;
            data.GeoTag = CMGGY.GeoTag;

            data.SolarPumpImage = CMGGY.SolarPumpImage != null ? Convert.ToBase64String(CMGGY.SolarPumpImage) : null;
            data.SolarPumpImageType = CMGGY.SolarPumpImageType;

            data.ControlRoomImage = CMGGY.ControlRoomImage != null ? Convert.ToBase64String(CMGGY.ControlRoomImage) : null;
            data.ControlRoomImageType = CMGGY.ControlRoomImageType;

            data.SolarPanelImage = CMGGY.SolarPanelImage != null ? Convert.ToBase64String(CMGGY.SolarPanelImage) : null;
            data.SolarPanelImageType = CMGGY.SolarPanelImageType;

            data.FencingImage = CMGGY.FencingImage != null ? Convert.ToBase64String(CMGGY.FencingImage) : null;
            data.FencingImageType = CMGGY.FencingImageType;

            data.PipeOutletImage = CMGGY.PipeOutletImage != null ? Convert.ToBase64String(CMGGY.PipeOutletImage) : null;
            data.PipeOutletImageType = CMGGY.PipeOutletImageType;
            data.CreatedBy = CMGGY.CreatedBy;
            data.CreatedOn = (DateTime)CMGGY.CreatedOn;
            data.UpdatedBy = CMGGY.UpdatedBy;
            data.UpdatedOn = (DateTime)CMGGY.UpdatedOn;
            data.IsUploaded = (bool)CMGGY.IsUploaded;
            data.Status = CMGGY.Status;
            data.AssignedDate = (DateTime)CMGGY.AssignedDate;
            data.AssignedTo = (long)CMGGY.AssignedTo;
            data.SIId = (long)CMGGY.SIId;
            return data;
        }

        public static Dictionary<string, byte[]> ExtractByteData(TblCMGaonGangaYojnaAlreadyCompleted stage)
        {
            var byteData = new Dictionary<string, byte[]>();
            var byteProperties = typeof(TblCMGaonGangaYojnaAlreadyCompleted).GetProperties()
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

        public static void ClearByteProperties(TblCMGaonGangaYojnaAlreadyCompleted stage)
        {
            var byteProperties = typeof(TblCMGaonGangaYojnaAlreadyCompleted).GetProperties()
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

        public static void LoadByteDataFromSubfolders(TblCMGaonGangaYojnaAlreadyCompleted stage, string baseDirectory, long stageId)
        {
            var byteProperties = typeof(TblCMGaonGangaYojnaAlreadyCompleted).GetProperties()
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

        public List<DownloadCMGGYACListModel> CMGGYDownloadProjectList(long DistrictId, long BlockId, long VillageId, long SIId, long UserId, long WorkingStatus)
        {
            List<TblCMGaonGangaYojnaAlreadyCompleted> CMGGYACs = new();
            var districtList = GetAdminPanelDistrictList(UserId);
            var districtIds = districtList.Select(dl => dl.Id).ToList();



            if (WorkingStatus == 0 && DistrictId == 0 && SIId == 0)
            {
                CMGGYACs = cMGGYRepository.ListAll(d => d.IsSystemWorking == false && districtIds.Contains((long)d.DistrictId));
            }
            else if (WorkingStatus == 1 && DistrictId == 0 && SIId == 0)
            {
                CMGGYACs = cMGGYRepository.ListAll(d => d.IsSystemWorking == true && districtIds.Contains((long)d.DistrictId));
            }
            else if (SIId != 0 && WorkingStatus == -1)
            {
                CMGGYACs = cMGGYRepository.ListAll(d => d.SIId == SIId && districtIds.Contains((long)d.DistrictId));
            }
            else if (SIId != 0 && WorkingStatus == 0)
            {
                CMGGYACs = cMGGYRepository.ListAll(d => d.SIId == SIId && d.IsSystemWorking == false && districtIds.Contains((long)d.DistrictId));
            }
            else if (SIId != 0 && WorkingStatus == 1)
            {
                CMGGYACs = cMGGYRepository.ListAll(d => d.SIId == SIId && d.IsSystemWorking == true && districtIds.Contains((long)d.DistrictId));
            }
            else if (DistrictId != 0 && BlockId == 0 && VillageId == 0 && WorkingStatus == -1)//when you select District and all Blocks
            {
                CMGGYACs = cMGGYRepository.ListAll(d => d.DistrictId == DistrictId);
            }
            else if (BlockId != 0 && VillageId == 0 && WorkingStatus == -1)//when you select District and Block
            {
                CMGGYACs = cMGGYRepository.ListAll(b => b.BlockId == BlockId);
            }
            else if (VillageId != 0 && WorkingStatus == -1)
            {
                CMGGYACs = cMGGYRepository.ListAll(b => b.VillageId == VillageId);
            }
            else if (DistrictId != 0 && BlockId == 0 && VillageId == 0 && WorkingStatus == 0)//when you select District and all Blocks
            {
                CMGGYACs = cMGGYRepository.ListAll(d => d.DistrictId == DistrictId && d.IsSystemWorking == false);
            }
            else if (DistrictId != 0 && BlockId == 0 && VillageId == 0 && WorkingStatus == 1)//when you select District and all Blocks
            {
                CMGGYACs = cMGGYRepository.ListAll(d => d.DistrictId == DistrictId && d.IsSystemWorking == true);
            }
            else if (BlockId != 0 && VillageId == 0 && WorkingStatus == 0)//when you select District and Block
            {
                CMGGYACs = cMGGYRepository.ListAll(b => b.BlockId == BlockId && b.IsSystemWorking == false);
            }
            else if (BlockId != 0 && VillageId == 0 && WorkingStatus == 1)//when you select District and Block
            {
                CMGGYACs = cMGGYRepository.ListAll(b => b.BlockId == BlockId && b.IsSystemWorking == true);
            }
            else if (VillageId != 0 && WorkingStatus == 0)
            {
                CMGGYACs = cMGGYRepository.ListAll(b => b.VillageId == VillageId && b.IsSystemWorking == false);
            }
            else if (VillageId != 0 && WorkingStatus == 1)
            {
                CMGGYACs = cMGGYRepository.ListAll(b => b.VillageId == VillageId && b.IsSystemWorking == true);
            }
            else
            {
                CMGGYACs = cMGGYRepository.ListAll(d => districtIds.Contains((long)d.DistrictId));
            }


            List<DownloadCMGGYACListModel> CMGGYACList = new List<DownloadCMGGYACListModel>();
            if (CMGGYACs != null)
            {
                var districts = distRepository.ListAll(a => CMGGYACs.Select(d => d.DistrictId).ToList().Contains(a.Id)).Select(p => new { p.Id, p.DistrictName }).ToList();
                var blocks = blockRepository.ListAll(a => CMGGYACs.Select(d => d.BlockId).ToList().Contains(a.Id)).Select(p => new { p.Id, p.BlockName }).ToList();
                var villages = villageRepository.ListAll(a => CMGGYACs.Select(d => d.VillageId).ToList().Contains(a.Id)).Select(p => new { p.Id, p.VillageName }).ToList();
                var sites = siteRepository.ListAll(a => CMGGYACs.Select(d => d.SiteId).ToList().Contains(a.Id)).Select(p => new { p.Id, p.SiteName }).ToList();
                var projects = projectRepository.ListAll(a => CMGGYACs.Select(d => d.ProjectId).ToList().Contains(a.Id)).Select(p => new { p.Id, p.ProjectName }).ToList();
                foreach (var item in CMGGYACs)
                {
                    var DistrictName = districts.Where(a => a.Id == item.DistrictId).FirstOrDefault()?.DistrictName;
                    var BlockName = blocks.Where(a => a.Id == item.BlockId).FirstOrDefault()?.BlockName;
                    var VillageName = villages.Where(a => a.Id == item.VillageId).FirstOrDefault()?.VillageName;
                    var SiteName = sites.Where(a => a.Id == item.SiteId).FirstOrDefault()?.SiteName;
                    var ProjectName = projects.Where(a => a.Id == item.ProjectId).FirstOrDefault()?.ProjectName;
                    DownloadCMGGYACListModel data = new DownloadCMGGYACListModel();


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
                    data.GramPanchayatName = item.GramPanchayatName;
                    data.WaterSourceName = item.WaterSourceName;
                    data.PondCount = (int)item.PondCount;
                    data.SurfaceCapacityinHP = (int)item.SurfaceCapacityinHP;
                    data.SurfaceCapacityCount = (int)item.SurfaceCapacityCount;
                    data.PumpStatus = (bool)item.PumpStatus ? "Working" : "Not Working";
                    data.WorkingPumpCount = (float)item.WorkingPumpCount;
                    data.NonWorkingPumpCount = (float)item.NonWorkingPumpCount;
                    data.ControllerStatus = (bool)item.ControllerStatus ? "Working" : "Not Working";
                    data.WorkingControllerCount = (float)item.WorkingControllerCount;
                    data.NonWorkingControllerCount = (float)item.NonWorkingControllerCount;
                    data.SolarModule = item.SolarModule;
                    data.LightningArresterStatus = item.LightningArresterStatus;
                    data.PipelineLength = item.PipelineLength;
                    data.PipeLineStatusRemark = item.PipeLineStatusRemark;
                    data.SafetyFencingLength = (int)item.SafetyFencingLength;
                    data.FencingAndGateStatusRemark = item.FencingAndGateStatusRemark;
                    data.ControlRoomandPumpStatusComment = item.ControlRoomandPumpStatusComment;
                    data.IsSystemWorking = (bool)item.IsSystemWorking ? "Working" : "Not Working";
                    data.OtherRemark = item.OtherRemark;
                    data.GeoTag = item.GeoTag;

                    data.SolarPumpImage = item.SolarPumpImage != null ? Convert.ToBase64String(item.SolarPumpImage) : null;

                    data.ControlRoomImage = item.ControlRoomImage != null ? Convert.ToBase64String(item.ControlRoomImage) : null;

                    data.SolarPanelImage = item.SolarPanelImage != null ? Convert.ToBase64String(item.SolarPanelImage) : null;

                    data.FencingImage = item.FencingImage != null ? Convert.ToBase64String(item.FencingImage) : null;

                    data.PipeOutletImage = item.PipeOutletImage != null ? Convert.ToBase64String(item.PipeOutletImage) : null;
                    data.CreatedBy = item.CreatedBy;
                    data.CreatedOn = (DateTime)item.CreatedOn;
                    data.UpdatedBy = item.UpdatedBy;
                    data.UpdatedOn = (DateTime)item.UpdatedOn;
                    data.Status = item.Status;
                    data.AssignedDate = (DateTime)item.AssignedDate;
                    data.AssignedTo = (long)item.AssignedTo;
                    data.SIId = (long)item.SIId;

                    CMGGYACList.Add(data);
                }
            }
            return CMGGYACList;
        }



    }
}
