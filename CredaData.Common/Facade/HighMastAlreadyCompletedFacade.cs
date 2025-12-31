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
    public class HighMastAlreadyCompletedFacade : Facade<TblHighMastAlreadyCompleted, HighMastAlreadyCompletedModel>
    {
        private IReadOnlyRepository<TblHighMastAlreadyCompleted> hmrepository;
        private IReadOnlyRepository<TblBlock> blockRepository;
        private IReadOnlyRepository<TblUser> userRepository;
        private IReadOnlyRepository<TblDistrict> distRepository;
        private IReadOnlyRepository<TblProject> projectRepository;
        private IReadOnlyRepository<TblSite> siteRepository;
        private IReadOnlyRepository<TblStage> stageRepository;
        private IReadOnlyRepository<TblDistrictandZonal> DLRepository;
        private IReadOnlyRepository<TblVillage> villageRepository;
        private IReadOnlyRepository<TblAdminPanelUser> adminPnlUserRepository;

        public HighMastAlreadyCompletedFacade(IReadOnlyRepository<TblHighMastAlreadyCompleted> hmrepository,
            IReadOnlyRepository<TblBlock> blockRepository,
            IReadOnlyRepository<TblUser> userRepository,
            IReadOnlyRepository<TblDistrict> distRepository,
            IReadOnlyRepository<TblProject> projectRepository,
            IReadOnlyRepository<TblSite> siteRepository,
            IReadOnlyRepository<TblStage> stageRepository,
            IReadOnlyRepository<TblDistrictandZonal> dLRepository,
            IReadOnlyRepository<TblVillage> villageRepository,
            IReadOnlyRepository<TblAdminPanelUser> adminPnlUserRepository) : base(hmrepository)
        {
            this.hmrepository = hmrepository;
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
                projects = hmrepository.ListAll(d=>d.DistrictId==DistrictId).Select(d => new ProjectModel { Id = d.Id, InspectedBy = d.UpdatedBy }).ToList();
            }
            else if (BlockId != 0)
            {
                projects = hmrepository.ListAll(d => d.BlockId == BlockId).Select(d => new ProjectModel { Id = d.Id, InspectedBy = d.UpdatedBy }).ToList();
            }else
            {
                projects = hmrepository.ListAll().Select(d => new ProjectModel { Id = d.Id, InspectedBy = d.UpdatedBy }).ToList();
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
                    count = hmrepository.Count();
                }
                else if (user.ZonalId == -1)
                {
                    count = hmrepository.Count(d => d.DistrictId == user.DistrictId);
                }
                else
                {
                    var zonalList = userRepository.ListAll(d => d.MobileNumber == user.MobileNumber).Select(d => d.ZonalId).ToList();
                    var districtListbyZonalId = DLRepository.ListAll(d => zonalList.Contains(d.ZonalId)).Select(d => d.DistrictId).ToList();
                    count = hmrepository.Count(d => districtListbyZonalId.Contains(d.DistrictId));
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
                    projects = hmrepository.ListAll().Select(d => new ProjectModel { Id = d.Id, InspectedBy = d.UpdatedBy }).ToList();
                }
                else if (user.ZonalId == -1)
                {
                    projects = hmrepository.ListAll(d => d.DistrictId == user.DistrictId).Select(d => new ProjectModel { Id = d.Id, InspectedBy = d.UpdatedBy }).ToList();
                }
                else
                {
                    var zonalList = userRepository.ListAll(d => d.MobileNumber == user.MobileNumber).Select(d => d.ZonalId).ToList();
                    var districtListbyZonalId = DLRepository.ListAll(d => zonalList.Contains(d.ZonalId)).Select(d => d.DistrictId).ToList();
                    projects = hmrepository.ListAll(d => districtListbyZonalId.Contains(d.DistrictId)).Select(d => new ProjectModel { Id = d.Id, InspectedBy = d.UpdatedBy }).ToList();

                }
                return projects;
            }
            else
            {
                return projects;
            }
        }
        //Admin
        public List<VwAlreadyCompletedModel> HighMastACList(long DistrictId, long BlockId,long VillageId , long SIId , long UserId , long WorkingStatus)
        {
            List<TblHighMastAlreadyCompleted>HMACs = new();
            var districtList = GetAdminPanelDistrictList(UserId);
            var districtIds = districtList.Select(dl => dl.Id).ToList();




            if (WorkingStatus == 0 && DistrictId == 0 && SIId == 0)
            {
                HMACs = hmrepository.ListAll(d => d.IsSystemWorking == false && districtIds.Contains((long)d.DistrictId));
            }
            else if (WorkingStatus == 1 && DistrictId == 0 && SIId == 0)
            {
                HMACs = hmrepository.ListAll(d => d.IsSystemWorking == true && districtIds.Contains((long)d.DistrictId));
            }
            else if (SIId != 0 && WorkingStatus == -1)
            {
                HMACs = hmrepository.ListAll(d => d.SIId == SIId && districtIds.Contains((long)d.DistrictId));
            }
            else if (SIId != 0 && WorkingStatus == 0)
            {
                HMACs = hmrepository.ListAll(d => d.SIId == SIId && d.IsSystemWorking == false && districtIds.Contains((long)d.DistrictId));
            }
            else if (SIId != 0 && WorkingStatus == 1)
            {
                HMACs = hmrepository.ListAll(d => d.SIId == SIId && d.IsSystemWorking == true && districtIds.Contains((long)d.DistrictId));
            }
            else if (DistrictId != 0 && BlockId == 0 && VillageId == 0 && WorkingStatus == -1)//when you select District and all Blocks
            {
                HMACs = hmrepository.ListAll(d => d.DistrictId == DistrictId);
            }
            else if (BlockId != 0 && VillageId == 0 && WorkingStatus == -1)//when you select District and Block
            {
                HMACs = hmrepository.ListAll(b => b.BlockId == BlockId);
            }
            else if (VillageId != 0 && WorkingStatus == -1)
            {
                HMACs = hmrepository.ListAll(b => b.VillageId == VillageId);
            }
            else if (DistrictId != 0 && BlockId == 0 && VillageId == 0 && WorkingStatus == 0)//when you select District and all Blocks
            {
                HMACs = hmrepository.ListAll(d => d.DistrictId == DistrictId && d.IsSystemWorking == false);
            }
            else if (DistrictId != 0 && BlockId == 0 && VillageId == 0 && WorkingStatus == 1)//when you select District and all Blocks
            {
                HMACs = hmrepository.ListAll(d => d.DistrictId == DistrictId && d.IsSystemWorking == true);
            }
            else if (BlockId != 0 && VillageId == 0 && WorkingStatus == 0)//when you select District and Block
            {
                HMACs = hmrepository.ListAll(b => b.BlockId == BlockId && b.IsSystemWorking == false);
            }
            else if (BlockId != 0 && VillageId == 0 && WorkingStatus == 1)//when you select District and Block
            {
                HMACs = hmrepository.ListAll(b => b.BlockId == BlockId && b.IsSystemWorking == true);
            }
            else if (VillageId != 0 && WorkingStatus == 0)
            {
                HMACs = hmrepository.ListAll(b => b.VillageId == VillageId && b.IsSystemWorking == false);
            }
            else if (VillageId != 0 && WorkingStatus == 1)
            {
                HMACs = hmrepository.ListAll(b => b.VillageId == VillageId && b.IsSystemWorking == true);
            }
            else
            {
                HMACs = hmrepository.ListAll(d => districtIds.Contains((long)d.DistrictId));
            }

            List<VwAlreadyCompletedModel> HighMastACList = new List<VwAlreadyCompletedModel>();
            if (HMACs != null)
            {
                var districts = distRepository.ListAll(a => HMACs.Select(d => d.DistrictId).ToList().Contains(a.Id)).Select(p => new { p.Id, p.DistrictName }).ToList();
                var blocks = blockRepository.ListAll(a => HMACs.Select(d => d.BlockId).ToList().Contains(a.Id)).Select(p => new { p.Id, p.BlockName }).ToList();
                var villages = villageRepository.ListAll(a => HMACs.Select(d => d.VillageId).ToList().Contains(a.Id)).Select(p => new { p.Id, p.VillageName }).ToList();
                var sites = siteRepository.ListAll(a => HMACs.Select(d => d.SiteId).ToList().Contains(a.Id)).Select(p => new { p.Id, p.SiteName }).ToList();
                var projects = projectRepository.ListAll(a => HMACs.Select(d => d.ProjectId).ToList().Contains(a.Id)).Select(p => new { p.Id, p.ProjectName }).ToList();
                foreach (var item in HMACs)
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
                    HighMastACList.Add(data);
                }
            }
            return HighMastACList;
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
        public VwHMAlreadyCompletedDetailModel GetHighMastProject(long Id)
        {
            VwHMAlreadyCompletedDetailModel data = new();
            var HM = hmrepository.Get(Id);
            if (HM != null)
            {
                // Define the base directory inside the "ImageFolder"
                string baseDirectory = Path.Combine("ImageFolder", "HighMastImages");

                // Load the byte data from the respective subfolders and populate the model
                LoadByteDataFromSubfolders(HM, baseDirectory, HM.Id);
            }
            if (HM == null)
            {
                return data;
            }
            var site = siteRepository.Get((long)HM.SiteId);
            var dist = distRepository.Get((long)HM.DistrictId);
            var block = blockRepository.Get((long)HM.BlockId);
            var village = villageRepository.Get((long)HM.VillageId);
            var project = projectRepository.Get((long)HM.ProjectId);
            data.Id = HM.Id;
            data.User = HM.UpdatedBy;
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
            data.SIName = HM.SIName;
            data.InspectionDate = (DateTime)HM.InspectionDate;
            data.IsSystemWorking = (bool)HM.IsSystemWorking;
            data.NumberOfWorkingLights = HM.NumberOfWorkingLights;
            data.NumberOfNotWorkingLights = HM.NumberOfNotWorkingLights;
            data.RopeWireStatus = HM.RopeWireStatus;
            data.SystemWorkingHours = HM.SystemWorkingHours;
            data.ImageWithCompleteSystem = HM.ImageWithCompleteSystem != null ? Convert.ToBase64String(HM.ImageWithCompleteSystem) : null;
            data.ImageWithCompleteSystemType = HM.ImageWithCompleteSystemType;
            data.ImageGeoTag = HM.ImageGeoTag;
            data.UpdatedBy = HM.UpdatedBy;
            data.UpdatedOn = (DateTime)HM.UpdatedOn;
            data.IsUploaded = HM.IsUploaded;
            data.Status = HM.Status;
            data.AssignedDate = (DateTime)HM.AssignedDate;
            return data;
        }

        public static Dictionary<string, byte[]> ExtractByteData(TblHighMastAlreadyCompleted stage)
        {
            var byteData = new Dictionary<string, byte[]>();
            var byteProperties = typeof(TblHighMastAlreadyCompleted).GetProperties()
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
        public static void ClearByteProperties(TblHighMastAlreadyCompleted stage)
        {
            var byteProperties = typeof(TblHighMastAlreadyCompleted).GetProperties()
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
        public static void LoadByteDataFromSubfolders(TblHighMastAlreadyCompleted stage, string baseDirectory, long stageId)
        {
            var byteProperties = typeof(TblHighMastAlreadyCompleted).GetProperties()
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

        public List<DownloadHMACListModel> HMDownloadProjectList(long DistrictId, long BlockId, long VillageId, long SIId, long UserId, long WorkingStatus)
        {
            List<TblHighMastAlreadyCompleted> HMACs = new();
            var districtList = GetAdminPanelDistrictList(UserId);
            var districtIds = districtList.Select(dl => dl.Id).ToList();

            if (WorkingStatus == 0 && DistrictId == 0 && SIId == 0)
            {
                HMACs = hmrepository.ListAll(d => d.IsSystemWorking == false && districtIds.Contains((long)d.DistrictId));
            }
            else if (WorkingStatus == 1 && DistrictId == 0 && SIId == 0)
            {
                HMACs = hmrepository.ListAll(d => d.IsSystemWorking == true && districtIds.Contains((long)d.DistrictId));
            }
            else if (SIId != 0 && WorkingStatus == -1)
            {
                HMACs = hmrepository.ListAll(d => d.SIId == SIId && districtIds.Contains((long)d.DistrictId));
            }
            else if (SIId != 0 && WorkingStatus == 0)
            {
                HMACs = hmrepository.ListAll(d => d.SIId == SIId && d.IsSystemWorking == false && districtIds.Contains((long)d.DistrictId));
            }
            else if (SIId != 0 && WorkingStatus == 1)
            {
                HMACs = hmrepository.ListAll(d => d.SIId == SIId && d.IsSystemWorking == true && districtIds.Contains((long)d.DistrictId));
            }
            else if (DistrictId != 0 && BlockId == 0 && VillageId == 0 && WorkingStatus == -1)//when you select District and all Blocks
            {
                HMACs = hmrepository.ListAll(d => d.DistrictId == DistrictId);
            }
            else if (BlockId != 0 && VillageId == 0 && WorkingStatus == -1)//when you select District and Block
            {
                HMACs = hmrepository.ListAll(b => b.BlockId == BlockId);
            }
            else if (VillageId != 0 && WorkingStatus == -1)
            {
                HMACs = hmrepository.ListAll(b => b.VillageId == VillageId);
            }
            else if (DistrictId != 0 && BlockId == 0 && VillageId == 0 && WorkingStatus == 0)//when you select District and all Blocks
            {
                HMACs = hmrepository.ListAll(d => d.DistrictId == DistrictId && d.IsSystemWorking == false);
            }
            else if (DistrictId != 0 && BlockId == 0 && VillageId == 0 && WorkingStatus == 1)//when you select District and all Blocks
            {
                HMACs = hmrepository.ListAll(d => d.DistrictId == DistrictId && d.IsSystemWorking == true);
            }
            else if (BlockId != 0 && VillageId == 0 && WorkingStatus == 0)//when you select District and Block
            {
                HMACs = hmrepository.ListAll(b => b.BlockId == BlockId && b.IsSystemWorking == false);
            }
            else if (BlockId != 0 && VillageId == 0 && WorkingStatus == 1)//when you select District and Block
            {
                HMACs = hmrepository.ListAll(b => b.BlockId == BlockId && b.IsSystemWorking == true);
            }
            else if (VillageId != 0 && WorkingStatus == 0)
            {
                HMACs = hmrepository.ListAll(b => b.VillageId == VillageId && b.IsSystemWorking == false);
            }
            else if (VillageId != 0 && WorkingStatus == 1)
            {
                HMACs = hmrepository.ListAll(b => b.VillageId == VillageId && b.IsSystemWorking == true);
            }
            else
            {
                HMACs = hmrepository.ListAll(d => districtIds.Contains((long)d.DistrictId));
            }



            List<DownloadHMACListModel> HighMastACList = new List<DownloadHMACListModel>();
            if (HMACs != null)
            {
                var districts = distRepository.ListAll(a => HMACs.Select(d => d.DistrictId).ToList().Contains(a.Id)).Select(p => new { p.Id, p.DistrictName }).ToList();
                var blocks = blockRepository.ListAll(a => HMACs.Select(d => d.BlockId).ToList().Contains(a.Id)).Select(p => new { p.Id, p.BlockName }).ToList();
                var villages = villageRepository.ListAll(a => HMACs.Select(d => d.VillageId).ToList().Contains(a.Id)).Select(p => new { p.Id, p.VillageName }).ToList();
                var sites = siteRepository.ListAll(a => HMACs.Select(d => d.SiteId).ToList().Contains(a.Id)).Select(p => new { p.Id, p.SiteName }).ToList();
                var projects = projectRepository.ListAll(a => HMACs.Select(d => d.ProjectId).ToList().Contains(a.Id)).Select(p => new { p.Id, p.ProjectName }).ToList();
                foreach (var item in HMACs)
                {
                    var DistrictName = districts.Where(a => a.Id == item.DistrictId).FirstOrDefault()?.DistrictName;
                    var BlockName = blocks.Where(a => a.Id == item.BlockId).FirstOrDefault()?.BlockName;
                    var VillageName = villages.Where(a => a.Id == item.VillageId).FirstOrDefault()?.VillageName;
                    var SiteName = sites.Where(a => a.Id == item.SiteId).FirstOrDefault()?.SiteName;
                    var ProjectName = projects.Where(a => a.Id == item.ProjectId).FirstOrDefault()?.ProjectName;
                    
                    DownloadHMACListModel data = new DownloadHMACListModel();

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
                    data.NumberOfWorkingLights = item.NumberOfWorkingLights;
                    data.NumberOfNotWorkingLights = item.NumberOfNotWorkingLights;
                    data.RopeWireStatus = item.RopeWireStatus;
                    data.SystemWorkingHours = item.SystemWorkingHours;
                    data.ImageWithCompleteSystem = item.ImageWithCompleteSystem != null ? Convert.ToBase64String(item.ImageWithCompleteSystem) : null;
                    data.ImageGeoTag = item.ImageGeoTag;
                    data.UpdatedBy = item.UpdatedBy;
                    data.UpdatedOn = (DateTime)item.UpdatedOn;
                    data.Status = item.Status;
                    data.AssignedDate = (DateTime)item.AssignedDate;


                    HighMastACList.Add(data);
                }
            }
            return HighMastACList;
        }


    }
}
