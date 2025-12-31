using BSPL.Domain;
using BSPL.Facades;
using CredaData.Common.Model;
using DataModel;
using ElectionData.Client;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Reflection;
using static System.Reflection.Metadata.BlobBuilder;
using System.IO;
using ImageMagick;

namespace CredaData.Common
{
    public class JJMAlreadyCompletedFacade : Facade<TblJJMalreadyCompleted, JJMAlreadyCompletedListModel>
    {
        private IReadOnlyRepository<TblJJMalreadyCompleted> jjmrepository;
        private IReadOnlyRepository<TblBlock> blockRepository;
        private IReadOnlyRepository<TblUser> userRepository;
        private IReadOnlyRepository<TblDistrict> distRepository;
        private IReadOnlyRepository<TblProject> projectRepository;
        private IReadOnlyRepository<TblSite> siteRepository;
        private IReadOnlyRepository<TblStage> stageRepository;
        private IReadOnlyRepository<TblDistrictandZonal> DLRepository;
        private IReadOnlyRepository<TblVillage> villageRepository;
        private IReadOnlyRepository<TblAdminPanelUser> adminPnlUserRepository;

        public JJMAlreadyCompletedFacade(IReadOnlyRepository<TblJJMalreadyCompleted> jjmrepository,
            IReadOnlyRepository<TblBlock> blockRepository,
            IReadOnlyRepository<TblUser> userRepository,
            IReadOnlyRepository<TblDistrict> distRepository,
            IReadOnlyRepository<TblProject> projectRepository,
            IReadOnlyRepository<TblSite> siteRepository,
            IReadOnlyRepository<TblStage> stageRepository,
            IReadOnlyRepository<TblDistrictandZonal> dLRepository,
            IReadOnlyRepository<TblVillage> villageRepository,
            IReadOnlyRepository<TblAdminPanelUser> adminPnlUserRepository) : base(jjmrepository)
        {
            this.jjmrepository = jjmrepository;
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
                projects = jjmrepository.ListAll(d => d.DistrictId == DistrictId).Select(d => new ProjectModel { Id = d.Id, InspectedBy = d.UpdatedBy }).ToList();
            }
            else if (BlockId != 0)
            {
                projects = jjmrepository.ListAll(d => d.BlockId == BlockId).Select(d => new ProjectModel { Id = d.Id, InspectedBy = d.UpdatedBy }).ToList();
            }
            else
            {
                projects = jjmrepository.ListAll().Select(d => new ProjectModel { Id = d.Id, InspectedBy = d.UpdatedBy }).ToList();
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
                    count = jjmrepository.Count();
                }
                else if (user.ZonalId == -1)
                {
                    count = jjmrepository.Count(d => d.DistrictId == user.DistrictId);
                }
                else
                {
                    var zonalList = userRepository.ListAll(d => d.MobileNumber == user.MobileNumber).Select(d => d.ZonalId).ToList();
                    var districtListbyZonalId = DLRepository.ListAll(d => zonalList.Contains(d.ZonalId)).Select(d => d.DistrictId).ToList();
                    count = jjmrepository.Count(d => districtListbyZonalId.Contains(d.DistrictId));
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
                    projects = jjmrepository.ListAll().Select(d => new ProjectModel { Id = d.Id, InspectedBy = d.UpdatedBy }).ToList();
                }
                else if (user.ZonalId == -1)
                {
                    projects = jjmrepository.ListAll(d => d.DistrictId == user.DistrictId).Select(d => new ProjectModel { Id = d.Id, InspectedBy = d.UpdatedBy }).ToList();
                }
                else
                {
                    var zonalList = userRepository.ListAll(d => d.MobileNumber == user.MobileNumber).Select(d => d.ZonalId).ToList();
                    var districtListbyZonalId = DLRepository.ListAll(d => zonalList.Contains(d.ZonalId)).Select(d => d.DistrictId).ToList();
                    projects = jjmrepository.ListAll(d => districtListbyZonalId.Contains(d.DistrictId)).Select(d => new ProjectModel { Id = d.Id, InspectedBy = d.UpdatedBy }).ToList();

                }
                return projects;
            }
            else
            {
                return projects;
            }
        }

        public List<VwAlreadyCompletedModel> JJMACList(long DistrictId, long BlockId, long VillageId, long SIId, long UserId, long WorkingStatus)
        {
            List<TblJJMalreadyCompleted> JJMACs = new();
            var districtList = GetAdminPanelDistrictList(UserId);
            var districtIds = districtList.Select(dl => dl.Id).ToList();

            JJMACs = GetFilteredJJMACList(DistrictId, BlockId, VillageId, SIId, WorkingStatus, districtIds);

            List<VwAlreadyCompletedModel> JJMACList = new List<VwAlreadyCompletedModel>();
            if (JJMACs != null)
            {
                var districts = distRepository.ListAll(a => JJMACs.Select(d => d.DistrictId).ToList().Contains(a.Id)).Select(p => new { p.Id, p.DistrictName }).ToList();
                var blocks = blockRepository.ListAll(a => JJMACs.Select(d => d.BlockId).ToList().Contains(a.Id)).Select(p => new { p.Id, p.BlockName }).ToList();
                var villages = villageRepository.ListAll(a => JJMACs.Select(d => d.VillageId).ToList().Contains(a.Id)).Select(p => new { p.Id, p.VillageName }).ToList();
                var sites = siteRepository.ListAll(a => JJMACs.Select(d => d.SiteId).ToList().Contains(a.Id)).Select(p => new { p.Id, p.SiteName }).ToList();
                var projects = projectRepository.ListAll(a => JJMACs.Select(d => d.ProjectId).ToList().Contains(a.Id)).Select(p => new { p.Id, p.ProjectName }).ToList();
                foreach (var item in JJMACs)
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
                    JJMACList.Add(data);
                }
            }
            return JJMACList;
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

        public VwJJMAlreadyCompletedDetailModel GetJJMProject(long Id)
        {
            VwJJMAlreadyCompletedDetailModel data = new();
            var JJM = jjmrepository.Get(Id);
            if (JJM != null)
            {
                // Define the base directory inside the "ImageFolder"
                string baseDirectory = Path.Combine("ImageFolder", "JJMImages");

                // Load the byte data from the respective subfolders and populate the model
                LoadByteDataFromSubfolders(JJM, baseDirectory);
            }
            if (JJM == null)
            {
                return data;
            }
            var site = siteRepository.Get((long)JJM.SiteId);
            var dist = distRepository.Get((long)JJM.DistrictId);
            var block = blockRepository.Get((long)JJM.BlockId);
            var village = villageRepository.Get((long)JJM.VillageId);
            var project = projectRepository.Get((long)JJM.ProjectId);
            data.Id = JJM.Id;
            data.UserName = JJM.UpdatedBy;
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
            data.InspectionDate = (DateTime)JJM.InspectionDate;
            data.SystemName = JJM.SystemName;
            data.SIName = JJM.SIName;
            data.IsSystemWorking = (bool)JJM.IsSystemWorking;
            data.IsSystemWorkingRemark = JJM.IsSystemWorkingRemark;
            data.IsPumpWorking = (bool)JJM.IsPumpWorking;
            data.IsControllerWorking = (bool)JJM.IsControllerWorking;
            data.SystemLayout = JJM.SystemLayout;
            data.PanelMake = JJM.PanelMake;
            data.IsPipelineWorking = (bool)JJM.IsPipelineWorking;
            data.IsOHTWorking = (bool)JJM.IsOHTWorking;
            data.TotalDepth = JJM.TotalDepth;
            data.SystemWorkingDuration = JJM.SystemWorkingDuration;
            data.TechnicalFaultRemark = JJM.TechnicalFaultRemark;
            data.AnyOtherRemarks = JJM.AnyOtherRemarks;
            data.ImageWithFunctionality = JJM.ImageWithFunctionality != null ? Convert.ToBase64String(JJM.ImageWithFunctionality) : null;
            data.ImageWithFunctionalityType = JJM.ImageWithFunctionalityType;
            data.ImageWithCompleteSystem = JJM.ImageWithCompleteSystem != null ? Convert.ToBase64String(JJM.ImageWithCompleteSystem) : null;
            data.ImageWithCompleteSystemType = JJM.ImageWithCompleteSystemType;
            data.ImageMangpatra = JJM.ImageMangpatra != null ? Convert.ToBase64String(JJM.ImageMangpatra) : null;
            data.ImageMangpatraType = JJM.ImageMangpatraType;
            data.GeoTag = JJM.GeoTag;
            data.UpdatedBy = JJM.UpdatedBy;
            data.UpdatedOn = (DateTime)JJM.UpdatedOn;
            return data;
        }

        public static Dictionary<string, byte[]> ExtractByteData(TblJJMalreadyCompleted stage)
        {
            var byteData = new Dictionary<string, byte[]>();

            var byteProperties = typeof(TblJJMalreadyCompleted).GetProperties()
                .Where(prop => prop.PropertyType == typeof(byte[]));

            foreach (var prop in byteProperties)
            {
                var value = prop.GetValue(stage) as byte[];
                if (value != null)
                {
                    byteData.Add(prop.Name, value);
                }
            }

            return byteData;
        }

        public static void ClearByteProperties(TblJJMalreadyCompleted stage)
        {
            var byteProperties = typeof(TblJJMalreadyCompleted).GetProperties()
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
                var propName = entry.Key;
                var imageData = entry.Value;

                if (imageData != null && imageData.Length > 0)
                {
                    string subfolderPath = Path.Combine(baseDirectory, propName);

                    if (!Directory.Exists(subfolderPath))
                    {
                        Directory.CreateDirectory(subfolderPath);
                    }

                    string imagePath = Path.Combine(subfolderPath, stageId + ".jpg");
                    File.WriteAllBytes(imagePath, imageData);
                }
            }
        }
        public static void LoadByteDataFromSubfolders(TblJJMalreadyCompleted stage, string baseDirectory)
        {
            var byteProperties = typeof(TblJJMalreadyCompleted).GetProperties()
                .Where(prop => prop.PropertyType == typeof(byte[]));

            foreach (var prop in byteProperties)
            {
                string subfolderPath = Path.Combine(baseDirectory, prop.Name);
                string imagePath = Path.Combine(subfolderPath, stage.Id + ".jpg");

                if (File.Exists(imagePath))
                {
                    byte[] imageData = File.ReadAllBytes(imagePath);
                    prop.SetValue(stage, imageData);
                }
            }
        }

        public List<DownloadJJMACListModel> JJMDownloadProjectList(long DistrictId, long BlockId, long VillageId, long SIId, long UserId, long WorkingStatus)
        {
            List<TblJJMalreadyCompleted> JJMACs = new();
            var districtList = GetAdminPanelDistrictList(UserId);
            var districtIds = districtList.Select(dl => dl.Id).ToList();

            JJMACs = GetFilteredJJMACList(DistrictId, BlockId, VillageId, SIId, WorkingStatus, districtIds);

            List<DownloadJJMACListModel> JJMACList = new List<DownloadJJMACListModel>();
            if (JJMACs != null)
            {
                var districts = distRepository.ListAll(a => JJMACs.Select(d => d.DistrictId).ToList().Contains(a.Id)).Select(p => new { p.Id, p.DistrictName }).ToList();
                var blocks = blockRepository.ListAll(a => JJMACs.Select(d => d.BlockId).ToList().Contains(a.Id)).Select(p => new { p.Id, p.BlockName }).ToList();
                var villages = villageRepository.ListAll(a => JJMACs.Select(d => d.VillageId).ToList().Contains(a.Id)).Select(p => new { p.Id, p.VillageName }).ToList();
                var sites = siteRepository.ListAll(a => JJMACs.Select(d => d.SiteId).ToList().Contains(a.Id)).Select(p => new { p.Id, p.SiteName }).ToList();
                var projects = projectRepository.ListAll(a => JJMACs.Select(d => d.ProjectId).ToList().Contains(a.Id)).Select(p => new { p.Id, p.ProjectName }).ToList();
                foreach (var item in JJMACs)
                {
                    var DistrictName = districts.Where(a => a.Id == item.DistrictId).FirstOrDefault()?.DistrictName;
                    var BlockName = blocks.Where(a => a.Id == item.BlockId).FirstOrDefault()?.BlockName;
                    var VillageName = villages.Where(a => a.Id == item.VillageId).FirstOrDefault()?.VillageName;
                    var SiteName = sites.Where(a => a.Id == item.SiteId).FirstOrDefault()?.SiteName;
                    var ProjectName = projects.Where(a => a.Id == item.ProjectId).FirstOrDefault()?.ProjectName;
                    DownloadJJMACListModel data = new DownloadJJMACListModel();

                    data.Id = item.Id;
                    data.UserName = item.UpdatedBy;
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
                    data.SystemName = item.SystemName;
                    data.SIName = item.SIName;
                    data.IsSystemWorking = (bool)item.IsSystemWorking ? "Working" : "Not Working";
                    data.IsSystemWorkingRemark = item.IsSystemWorkingRemark;
                    data.IsPumpWorking = (bool)item.IsPumpWorking ? "Working" : "Not Working";
                    data.IsControllerWorking = (bool)item.IsControllerWorking ? "Working" : "Not Working";
                    data.SystemLayout = item.SystemLayout;
                    data.PanelMake = item.PanelMake;
                    data.IsPipelineWorking = (bool)item.IsPipelineWorking ? "Working" : "Not Working";
                    data.IsOHTWorking = (bool)item.IsOHTWorking ? "Working" : "Not Working";
                    data.TotalDepth = item.TotalDepth;
                    data.SystemWorkingDuration = item.SystemWorkingDuration;
                    data.TechnicalFaultRemark = item.TechnicalFaultRemark;
                    data.AnyOtherRemarks = item.AnyOtherRemarks;
                    data.ImageWithFunctionality = item.ImageWithFunctionality != null ? Convert.ToBase64String(item.ImageWithFunctionality) : null;
                    data.ImageWithCompleteSystem = item.ImageWithCompleteSystem != null ? Convert.ToBase64String(item.ImageWithCompleteSystem) : null;
                    data.ImageMangpatra = item.ImageMangpatra != null ? Convert.ToBase64String(item.ImageMangpatra) : null;
                    data.GeoTag = item.GeoTag;
                    data.UpdatedBy = item.UpdatedBy;
                    data.UpdatedOn = (DateTime)item.UpdatedOn;

                    JJMACList.Add(data);
                }
            }
            return JJMACList;
        }

        //Image Compression
        public static void CompressImagesInSubfolders()
        {
            string baseDirectory = @"F:\DeployedSites\CredaWebApi\ImageFolder";
            //string baseDirectory = @"F:\DeployedSites\TestApi\ImageFolder";
            //string baseDirectory = @"C:\Work\DevTeamCWP\CredaAPI\CredaDataApi\ImageFolder";

            // Start the recursive compression
            CompressImagesRecursively(baseDirectory);
        }

        private static void CompressImagesRecursively(string directory)
        {
            // Get all image files in the current directory
            var imageFiles = Directory.GetFiles(directory, "*.jpg", SearchOption.TopDirectoryOnly);
            foreach (var imagePath in imageFiles)
            {
                CompressAndSaveImage(imagePath); // Compress each image found
            }

            // Get all subdirectories in the current directory
            var subfolders = Directory.GetDirectories(directory);
            foreach (var subfolder in subfolders)
            {
                // Recursively call this method for each subfolder
                CompressImagesRecursively(subfolder);
            }
        }

        private static void CompressAndSaveImage(string imagePath)
        {
            const long maxFileSize = 200 * 1024; // 450 KB in bytes

            using (var image = new MagickImage(imagePath))
            {
                int quality = 50; // Initial quality level

                do
                {
                    image.Quality = (uint)quality; // Quality expects an int
                    image.Write(imagePath);  // Save the image with the current quality

                    FileInfo fileInfo = new FileInfo(imagePath);
                    if (fileInfo.Length < maxFileSize) // Ensure type matches
                        break; // Exit if the size is less than 450 KB

                    quality -= 10; // Decrease quality by 10 for further compression
                }
                while (quality > 10); // Ensure the quality doesn't drop too low
            }
        }




        private List<TblJJMalreadyCompleted> GetFilteredJJMACList(long DistrictId, long BlockId, long VillageId, long SIId, long WorkingStatus, List<long> districtIds)
        {
            List<TblJJMalreadyCompleted> JJMACs = new();

            if (WorkingStatus == 0 && DistrictId == 0 && SIId == 0)
            {
                JJMACs = jjmrepository.ListAll(d => d.IsSystemWorking == false && districtIds.Contains((long)d.DistrictId));
            }
            else if (WorkingStatus == 1 && DistrictId == 0 && SIId == 0)
            {
                JJMACs = jjmrepository.ListAll(d => d.IsSystemWorking == true && districtIds.Contains((long)d.DistrictId));
            }
            else if (SIId != 0 && WorkingStatus == -1)
            {
                JJMACs = jjmrepository.ListAll(d => d.SIId == SIId && districtIds.Contains((long)d.DistrictId));
            }
            else if (SIId != 0 && WorkingStatus == 0)
            {
                JJMACs = jjmrepository.ListAll(d => d.SIId == SIId && d.IsSystemWorking == false && districtIds.Contains((long)d.DistrictId));
            }
            else if (SIId != 0 && WorkingStatus == 1)
            {
                JJMACs = jjmrepository.ListAll(d => d.SIId == SIId && d.IsSystemWorking == true && districtIds.Contains((long)d.DistrictId));
            }
            else if (DistrictId != 0 && BlockId == 0 && VillageId == 0 && WorkingStatus == -1)//when you select District and all Blocks
            {
                JJMACs = jjmrepository.ListAll(d => d.DistrictId == DistrictId);
            }
            else if (BlockId != 0 && VillageId == 0 && WorkingStatus == -1)//when you select District and Block
            {
                JJMACs = jjmrepository.ListAll(b => b.BlockId == BlockId);
            }
            else if (VillageId != 0 && WorkingStatus == -1)
            {
                JJMACs = jjmrepository.ListAll(b => b.VillageId == VillageId);
            }
            else if (DistrictId != 0 && BlockId == 0 && VillageId == 0 && WorkingStatus == 0)//when you select District and all Blocks
            {
                JJMACs = jjmrepository.ListAll(d => d.DistrictId == DistrictId && d.IsSystemWorking == false);
            }
            else if (DistrictId != 0 && BlockId == 0 && VillageId == 0 && WorkingStatus == 1)//when you select District and all Blocks
            {
                JJMACs = jjmrepository.ListAll(d => d.DistrictId == DistrictId && d.IsSystemWorking == true);
            }
            else if (BlockId != 0 && VillageId == 0 && WorkingStatus == 0)//when you select District and Block
            {
                JJMACs = jjmrepository.ListAll(b => b.BlockId == BlockId && b.IsSystemWorking == false);
            }
            else if (BlockId != 0 && VillageId == 0 && WorkingStatus == 1)//when you select District and Block
            {
                JJMACs = jjmrepository.ListAll(b => b.BlockId == BlockId && b.IsSystemWorking == true);
            }
            else if (VillageId != 0 && WorkingStatus == 0)
            {
                JJMACs = jjmrepository.ListAll(b => b.VillageId == VillageId && b.IsSystemWorking == false);
            }
            else if (VillageId != 0 && WorkingStatus == 1)
            {
                JJMACs = jjmrepository.ListAll(b => b.VillageId == VillageId && b.IsSystemWorking == true);
            }
            else
            {
                JJMACs = jjmrepository.ListAll(d => districtIds.Contains((long)d.DistrictId));
            }

            return JJMACs;
        }

    }
}
