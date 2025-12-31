using BSPL.Domain;
using BSPL.Facades;
using CredaData.Common.Model;
using DataModel;
using ElectionData.Client;
using System.Collections.Generic;
using System.Net;
using System.Reflection;
using System.Security.Cryptography;

namespace CredaData.Common
{
    public class BiogasAlreadyCompletedFacade : Facade<TblBiogasAlreadyCompleted, BiogasAlreadyCompletedModel>
    {
        private IReadOnlyRepository<TblBiogasAlreadyCompleted> bgrepository;
        private IReadOnlyRepository<TblBlock> blockRepository;
        private IReadOnlyRepository<TblUser> userRepository;
        private IReadOnlyRepository<TblDistrict> distRepository;
        private IReadOnlyRepository<TblProject> projectRepository;
        private IReadOnlyRepository<TblSite> siteRepository;
        private IReadOnlyRepository<TblStage> stageRepository;
        private IReadOnlyRepository<TblDistrictandZonal> DLRepository;
        private IReadOnlyRepository<TblVillage> villageRepository;
        private IReadOnlyRepository<TblAdminPanelUser> adminPnlUserRepository;

        public BiogasAlreadyCompletedFacade(IReadOnlyRepository<TblBiogasAlreadyCompleted> bgrepository,
            IReadOnlyRepository<TblBlock> blockRepository,
            IReadOnlyRepository<TblUser> userRepository,
            IReadOnlyRepository<TblDistrict> distRepository,
            IReadOnlyRepository<TblProject> projectRepository,
            IReadOnlyRepository<TblSite> siteRepository,
            IReadOnlyRepository<TblStage> stageRepository,
            IReadOnlyRepository<TblDistrictandZonal> dLRepository,
            IReadOnlyRepository<TblVillage> villageRepository,
            IReadOnlyRepository<TblAdminPanelUser> adminPnlUserRepository) : base(bgrepository)
        {
            this.bgrepository = bgrepository;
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
                projects = bgrepository.ListAll(d => d.DistrictId == DistrictId).Select(d => new ProjectModel { Id = d.Id, InspectedBy = d.UpdatedBy }).ToList();
            }
            else if (BlockId != 0)
            {
                projects = bgrepository.ListAll(d => d.BlockId == BlockId).Select(d => new ProjectModel { Id = d.Id, InspectedBy = d.UpdatedBy }).ToList();
            }
            else
            {
                projects = bgrepository.ListAll().Select(d => new ProjectModel { Id = d.Id, InspectedBy = d.UpdatedBy }).ToList();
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
                    count = bgrepository.Count();
                }
                else if (user.ZonalId == -1)
                {
                    count = bgrepository.Count(d => d.DistrictId == user.DistrictId);
                }
                else
                {
                    var zonalList = userRepository.ListAll(d => d.MobileNumber == user.MobileNumber).Select(d => d.ZonalId).ToList();
                    var districtListbyZonalId = DLRepository.ListAll(d => zonalList.Contains(d.ZonalId)).Select(d => d.DistrictId).ToList();
                    count = bgrepository.Count(d => districtListbyZonalId.Contains(d.DistrictId));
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
                    projects = bgrepository.ListAll().Select(d => new ProjectModel { Id = d.Id, InspectedBy = d.UpdatedBy }).ToList();
                }
                else if (user.ZonalId == -1)
                {
                    projects = bgrepository.ListAll(d => d.DistrictId == user.DistrictId).Select(d => new ProjectModel { Id = d.Id, InspectedBy = d.UpdatedBy }).ToList();
                }
                else
                {
                    var zonalList = userRepository.ListAll(d => d.MobileNumber == user.MobileNumber).Select(d => d.ZonalId).ToList();
                    var districtListbyZonalId = DLRepository.ListAll(d => zonalList.Contains(d.ZonalId)).Select(d => d.DistrictId).ToList();
                    projects = bgrepository.ListAll(d => districtListbyZonalId.Contains(d.DistrictId)).Select(d => new ProjectModel { Id = d.Id, InspectedBy = d.UpdatedBy }).ToList();

                }
                return projects;
            }
            else
            {
                return projects;
            }
        }
        //Admin
        public List<VwAlreadyCompletedModel> BiogasACList(long DistrictId, long BlockId, long VillageId, long SIId, long UserId, long WorkingStatus)
        {
            List<TblBiogasAlreadyCompleted> BiogasACs = new();

            var districtList = GetAdminPanelDistrictList(UserId);
            var districtIds = districtList.Select(dl => dl.Id).ToList();

            BiogasACs = GetFilteredBiogasACList(DistrictId, BlockId, VillageId, SIId, WorkingStatus, districtIds);

            List<VwAlreadyCompletedModel> BiogasACList = new List<VwAlreadyCompletedModel>();
            if (BiogasACs != null)
            {
                var districts = distRepository.ListAll(a => BiogasACs.Select(d => d.DistrictId).ToList().Contains(a.Id)).Select(p => new { p.Id, p.DistrictName }).ToList();
                var blocks = blockRepository.ListAll(a => BiogasACs.Select(d => d.BlockId).ToList().Contains(a.Id)).Select(p => new { p.Id, p.BlockName }).ToList();
                var villages = villageRepository.ListAll(a => BiogasACs.Select(d => d.VillageId).ToList().Contains(a.Id)).Select(p => new { p.Id, p.VillageName }).ToList();
                var sites = siteRepository.ListAll(a => BiogasACs.Select(d => d.SiteId).ToList().Contains(a.Id)).Select(p => new { p.Id, p.SiteName }).ToList();
                var projects = projectRepository.ListAll(a => BiogasACs.Select(d => d.ProjectId).ToList().Contains(a.Id)).Select(p => new { p.Id, p.ProjectName }).ToList();
                foreach (var item in BiogasACs)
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
                    BiogasACList.Add(data);
                }
            }
            return BiogasACList;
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
        public VwBiogasAlreadyCompletedDetailModel GetBiogasProject(long Id)
        {
            VwBiogasAlreadyCompletedDetailModel data = new();
            var BioGas = bgrepository.Get(Id);
            if (BioGas != null)
            {
                // Define the base directory inside the "ImageFolder"
                string baseDirectory = Path.Combine("ImageFolder", "BiogasImages");

                // Load the byte data from the respective subfolders and populate the model
                LoadByteDataFromSubfolders(BioGas, baseDirectory, BioGas.Id);
            }

            if (BioGas == null)
            {
                return data;
            }
            var site = siteRepository.Get((long)BioGas.SiteId);
            var dist = distRepository.Get((long)BioGas.DistrictId);
            var block = blockRepository.Get((long)BioGas.BlockId);
            var village = villageRepository.Get((long)BioGas.VillageId);
            var project = projectRepository.Get((long)BioGas.ProjectId);
            data.Id = BioGas.Id;
            data.User = BioGas.UpdatedBy;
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
            data.InspectionDate = (DateTime)BioGas.InspectionDate;
            data.InspectorDesignation = BioGas.InspectorDesignation;
            data.GramName = BioGas.GramName;
            data.GramPanchayatName = BioGas.GramPanchayatName;
            data.BeneficiaryName = BioGas.BeneficiaryName;
            data.BiogasInstallationYear = BioGas.BiogasInstallationYear;
            data.BiogasMeshanName = BioGas.BiogasMeshanName;
            data.BiogasSEWName = BioGas.BiogasSEWName;
            data.BeneficiaryClass = BioGas.BeneficiaryClass;
            data.DinbandhuBiogasCapacity = BioGas.DinbandhuBiogasCapacity;
            data.ConstructionMaterial = BioGas.ConstructionMaterial;
            data.SystemConstructionStatus = BioGas.SystemConstructionStatus;
            data.ExtraConstructionMaterial = BioGas.ExtraConstructionMaterial;
            data.IsSystemWorking = (bool)BioGas.IsSystemWorking;
            data.UploadPhoto = BioGas.UploadPhoto != null ? Convert.ToBase64String(BioGas.UploadPhoto) : null;
            data.UploadPhotoType = BioGas.UploadPhotoType;
            data.GeoTag = BioGas.GeoTag;
            data.UpdatedBy = BioGas.UpdatedBy;
            data.UpdatedOn = (DateTime)BioGas.UpdatedOn;
            data.IsUploaded = (bool)BioGas.IsUploaded;
            data.Status = BioGas.Status;
            data.AssignedDate = (DateTime)BioGas.AssignedDate;
            return data;
        }

        public static Dictionary<string, byte[]> ExtractByteData(TblBiogasAlreadyCompleted stage)
        {
            var byteData = new Dictionary<string, byte[]>();
            var byteProperties = typeof(TblBiogasAlreadyCompleted).GetProperties()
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
        public static void ClearByteProperties(TblBiogasAlreadyCompleted stage)
        {
            var byteProperties = typeof(TblBiogasAlreadyCompleted).GetProperties()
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

        public static void LoadByteDataFromSubfolders(TblBiogasAlreadyCompleted stage, string baseDirectory, long stageId)
        {
            var byteProperties = typeof(TblBiogasAlreadyCompleted).GetProperties()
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

        public List<DownloadBioGasListModel> BioGasDownloadProjectList(long DistrictId, long BlockId, long VillageId, long SIId, long UserId, long WorkingStatus)
        {
            List<TblBiogasAlreadyCompleted> BiogasACs = new();

            var districtList = GetAdminPanelDistrictList(UserId);
            var districtIds = districtList.Select(dl => dl.Id).ToList();

            BiogasACs = GetFilteredBiogasACList(DistrictId, BlockId, VillageId, SIId, WorkingStatus, districtIds);

            List<DownloadBioGasListModel> BiogasACList = new List<DownloadBioGasListModel>();
            if (BiogasACs != null)
            {
                var districts = distRepository.ListAll(a => BiogasACs.Select(d => d.DistrictId).ToList().Contains(a.Id)).Select(p => new { p.Id, p.DistrictName }).ToList();
                var blocks = blockRepository.ListAll(a => BiogasACs.Select(d => d.BlockId).ToList().Contains(a.Id)).Select(p => new { p.Id, p.BlockName }).ToList();
                var villages = villageRepository.ListAll(a => BiogasACs.Select(d => d.VillageId).ToList().Contains(a.Id)).Select(p => new { p.Id, p.VillageName }).ToList();
                var sites = siteRepository.ListAll(a => BiogasACs.Select(d => d.SiteId).ToList().Contains(a.Id)).Select(p => new { p.Id, p.SiteName }).ToList();
                var projects = projectRepository.ListAll(a => BiogasACs.Select(d => d.ProjectId).ToList().Contains(a.Id)).Select(p => new { p.Id, p.ProjectName }).ToList();
                foreach (var item in BiogasACs)
                {
                    var DistrictName = districts.Where(a => a.Id == item.DistrictId).FirstOrDefault()?.DistrictName;
                    var BlockName = blocks.Where(a => a.Id == item.BlockId).FirstOrDefault()?.BlockName;
                    var VillageName = villages.Where(a => a.Id == item.VillageId).FirstOrDefault()?.VillageName;
                    var SiteName = sites.Where(a => a.Id == item.SiteId).FirstOrDefault()?.SiteName;
                    var ProjectName = projects.Where(a => a.Id == item.ProjectId).FirstOrDefault()?.ProjectName;
                    DownloadBioGasListModel data = new DownloadBioGasListModel();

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
                    data.InspectorDesignation = item.InspectorDesignation;
                    data.GramName = item.GramName;
                    data.GramPanchayatName = item.GramPanchayatName;
                    data.BeneficiaryName = item.BeneficiaryName;
                    data.BiogasInstallationYear = item.BiogasInstallationYear;
                    data.BiogasMeshanName = item.BiogasMeshanName;
                    data.BiogasSEWName = item.BiogasSEWName;
                    data.BeneficiaryClass = item.BeneficiaryClass;
                    data.DinbandhuBiogasCapacity = item.DinbandhuBiogasCapacity;
                    data.ConstructionMaterial = item.ConstructionMaterial;
                    data.SystemConstructionStatus = item.SystemConstructionStatus;
                    data.ExtraConstructionMaterial = item.ExtraConstructionMaterial;
                    data.IsSystemWorking = (bool)item.IsSystemWorking ? "Working" : "Not Working";
                    data.UploadPhoto = item.UploadPhoto != null ? Convert.ToBase64String(item.UploadPhoto) : null;
                    data.GeoTag = item.GeoTag;
                    data.UpdatedBy = item.UpdatedBy;
                    data.UpdatedOn = (DateTime)item.UpdatedOn;
                    data.Status = item.Status;
                    data.AssignedDate = (DateTime)item.AssignedDate;

                    BiogasACList.Add(data);
                }
            }
            return BiogasACList;
        }

        private List<TblBiogasAlreadyCompleted> GetFilteredBiogasACList(long DistrictId, long BlockId, long VillageId, long SIId, long WorkingStatus, List<long> districtIds)
        {
            List<TblBiogasAlreadyCompleted> BiogasACs = new();

            if (WorkingStatus == 0 && DistrictId == 0 && SIId == 0)
            {
                BiogasACs = bgrepository.ListAll(d => d.IsSystemWorking == false && districtIds.Contains((long)d.DistrictId));
            }
            else if (WorkingStatus == 1 && DistrictId == 0 && SIId == 0)
            {
                BiogasACs = bgrepository.ListAll(d => d.IsSystemWorking == true && districtIds.Contains((long)d.DistrictId));
            }
            else if (SIId != 0 && WorkingStatus == -1)
            {
                BiogasACs = bgrepository.ListAll(d => d.SIId == SIId && districtIds.Contains((long)d.DistrictId));
            }
            else if (SIId != 0 && WorkingStatus == 0)
            {
                BiogasACs = bgrepository.ListAll(d => d.SIId == SIId && d.IsSystemWorking == false && districtIds.Contains((long)d.DistrictId));
            }
            else if (SIId != 0 && WorkingStatus == 1)
            {
                BiogasACs = bgrepository.ListAll(d => d.SIId == SIId && d.IsSystemWorking == true && districtIds.Contains((long)d.DistrictId));
            }
            else if (DistrictId != 0 && BlockId == 0 && VillageId == 0 && WorkingStatus == -1)//when you select District and all Blocks
            {
                BiogasACs = bgrepository.ListAll(d => d.DistrictId == DistrictId);
            }
            else if (BlockId != 0 && VillageId == 0 && WorkingStatus == -1)//when you select District and Block
            {
                BiogasACs = bgrepository.ListAll(b => b.BlockId == BlockId);
            }
            else if (VillageId != 0 && WorkingStatus == -1)
            {
                BiogasACs = bgrepository.ListAll(b => b.VillageId == VillageId);
            }
            else if (DistrictId != 0 && BlockId == 0 && VillageId == 0 && WorkingStatus == 0)//when you select District and all Blocks
            {
                BiogasACs = bgrepository.ListAll(d => d.DistrictId == DistrictId && d.IsSystemWorking == false);
            }
            else if (DistrictId != 0 && BlockId == 0 && VillageId == 0 && WorkingStatus == 1)//when you select District and all Blocks
            {
                BiogasACs = bgrepository.ListAll(d => d.DistrictId == DistrictId && d.IsSystemWorking == true);
            }
            else if (BlockId != 0 && VillageId == 0 && WorkingStatus == 0)//when you select District and Block
            {
                BiogasACs = bgrepository.ListAll(b => b.BlockId == BlockId && b.IsSystemWorking == false);
            }
            else if (BlockId != 0 && VillageId == 0 && WorkingStatus == 1)//when you select District and Block
            {
                BiogasACs = bgrepository.ListAll(b => b.BlockId == BlockId && b.IsSystemWorking == true);
            }
            else if (VillageId != 0 && WorkingStatus == 0)
            {
                BiogasACs = bgrepository.ListAll(b => b.VillageId == VillageId && b.IsSystemWorking == false);
            }
            else if (VillageId != 0 && WorkingStatus == 1)
            {
                BiogasACs = bgrepository.ListAll(b => b.VillageId == VillageId && b.IsSystemWorking == true);
            }
            else
            {
                BiogasACs = bgrepository.ListAll(d => districtIds.Contains((long)d.DistrictId));
            }

            return BiogasACs;
        }
    }
}
