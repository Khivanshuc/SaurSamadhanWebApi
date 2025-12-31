using BSPL.Domain;
using BSPL.Facades;
using CredaData.Common.Model;
using DataModel;
using ElectionData.Client;
using System.Net;
using System.Reflection;

namespace CredaData.Common
{
    public class InspectionIPFacade : Facade<TblInspectionInProgress, InspectionModel>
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
        public InspectionIPFacade(IReadOnlyRepository<TblInspectionInProgress> inspectIPepository,
            IReadOnlyRepository<TblSSYInspectionInProgress> ssyInspectIPepository,
            IReadOnlyRepository<TblBlock> blockRepository,
            IReadOnlyRepository<TblUser> userRepository,
            IReadOnlyRepository<TblDistrict> distRepository,
            IReadOnlyRepository<TblProject> projectRepository,
            IReadOnlyRepository<TblSite> siteRepository,
            IReadOnlyRepository<TblStage> stageRepository,
            IReadOnlyRepository<TblDistrictandZonal> dLRepository,
            IReadOnlyRepository<TblAdminPanelUser> adminPnlUserRepository,
            IReadOnlyRepository<TblVillage> villageRepository) : base(inspectIPepository)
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
        public List<VWInspectionInProgressListModel> listModels()
        {
            var InspectionData = inspectIPepository.ListAll();
            List<VWInspectionInProgressListModel> InspectionList = new();

            foreach (var item in InspectionData)
            {
                var site = siteRepository.Get(item.SiteId ?? -1);
                var district = distRepository.Get(site.DistrictId ?? -1);
                var block = blockRepository.Get(site.BlockId ?? -1);
                var project = projectRepository.Get(item.ProjectId ?? -1);
                //var user = userRepository.Get(item.InspectedBy ?? -1);
                VWInspectionInProgressListModel data = new VWInspectionInProgressListModel();
                data.Id = item.Id;
                data.DistrictName = district.DistrictName;
                data.BlockName = block.BlockName;
                data.SiteName = site.SiteName;
                data.ProjectName = project.ProjectName;
                data.IsComplete = (bool)item.IsComplete;
                //data.IsFaulty = (bool)item.IsFaulty;
                //data.Remarks = item.Remarks;
                //data.GeoTag = item.GeoTag;
                //data.GeoTagImage = item.GeoTagImage;
                //data.GeoTagImageBase64 = item.GeoTag;
                //data.GeoTagImageType = item.GeoTagImageType;
                //if (user != null)
                //{
                //    data.InspectedBy = user.UserName;
                //}
                data.InspectedOn = (DateTime)item.InspectedOn;
                data.UpdatedBy = item.UpdatedBy;
                data.UpdatedOn = (DateTime)item.UpdatedOn;
                InspectionList.Add(data);
            }
            return InspectionList;
        }
        public VWInspectionInProgressModel InspectionDetailById(long Id)
        {
            var Inspection = inspectIPepository.Get(Id);

            if (Inspection != null)
            {
                // Define the base directory inside the "ImageFolder"
                string baseDirectory = Path.Combine("ImageFolder", "InspectionInProgressImages");

                // Load the byte data from the respective subfolders and populate the model
                LoadByteDataFromSubfolders(Inspection, baseDirectory,Inspection.Id);
            }

            var site = siteRepository.Get(Inspection.SiteId ?? -1);
            var district = distRepository.Get(site.DistrictId ?? -1);
            var block = blockRepository.Get(site.BlockId ?? -1);
            var project = projectRepository.Get(Inspection.ProjectId ?? -1);
            var stage = stageRepository.ListAll().Where(s => s.StageId == Inspection.StageId && s.ProjectId == Inspection.ProjectId).FirstOrDefault();
            
            VWInspectionInProgressModel data = new VWInspectionInProgressModel();
            
            data.Id = Inspection.Id;
            data.DistrictName = district.DistrictName;
            data.BlockName = block.BlockName;
            data.SiteName = site.SiteName;
            data.ProjectName = project.ProjectName;
            data.StageName = stage.StageName;
            data.IsComplete = (bool)Inspection.IsComplete;
            data.IsFaulty = (bool)Inspection.IsFaulty;
            data.Remarks = Inspection.Remarks;
            data.GeoTag = Inspection.GeoTag;
            data.GeoTagImage = Inspection.GeoTagImage;
            data.GeoTagImageBase64 = Inspection.GeoTagImage != null ? Convert.ToBase64String(Inspection.GeoTagImage) : null; ;
            data.GeoTagImageType = Inspection.GeoTagImageType;
            data.InspectedBy = Inspection.UpdatedBy;
            data.InspectedOn = (DateTime)Inspection.InspectedOn;
            data.UpdatedBy = Inspection.UpdatedBy;
            data.UpdatedOn = (DateTime)Inspection.UpdatedOn;
            
            return data;
        }

        public List<VWInspectionInProgressListModel> InProgressList(long DistrictId, long BlockId, long VillageId, long SIId, long UserId, long WorkingStatus)
        {
            List<TblInspectionInProgress> IPs = new();
            long ProjectId = SIId;

            var districtList = GetAdminPanelDistrictList(UserId);
            var districtIds = districtList.Select(dl => dl.Id).ToList();

            IPs = GetFilteredIPList(DistrictId, BlockId, VillageId, ProjectId, WorkingStatus, districtIds);

            List<VWInspectionInProgressListModel> IPList = new List<VWInspectionInProgressListModel>();
            if (IPs != null)
            {
                var districts = distRepository.ListAll(a => IPs.Select(d => d.DistrictId).ToList().Contains(a.Id)).Select(p => new { p.Id, p.DistrictName }).ToList();
                var blocks = blockRepository.ListAll(a => IPs.Select(d => d.BlockId).ToList().Contains(a.Id)).Select(p => new { p.Id, p.BlockName }).ToList();
                var villages = villageRepository.ListAll(a => IPs.Select(d => d.VillageId).ToList().Contains(a.Id)).Select(p => new { p.Id, p.VillageName }).ToList();
                var sites = siteRepository.ListAll(a => IPs.Select(d => d.SiteId).ToList().Contains(a.Id)).Select(p => new { p.Id, p.SiteName }).ToList();
                var projects = projectRepository.ListAll(a => IPs.Select(d => d.ProjectId).ToList().Contains(a.Id)).Select(p => new { p.Id, p.ProjectName }).ToList();
                var stages = stageRepository.ListAll(a => IPs.Select(d => d.StageId).ToList().Contains(a.Id)).Select(p => new { p.Id, p.StageName }).ToList();
                foreach (var item in IPs)
                {
                    var DistrictName = districts.Where(a => a.Id == item.DistrictId).FirstOrDefault()?.DistrictName;
                    var BlockName = blocks.Where(a => a.Id == item.BlockId).FirstOrDefault()?.BlockName;
                    var VillageName = villages.Where(a => a.Id == item.VillageId).FirstOrDefault()?.VillageName;
                    var SiteName = sites.Where(a => a.Id == item.SiteId).FirstOrDefault()?.SiteName;
                    var ProjectName = projects.Where(a => a.Id == item.ProjectId).FirstOrDefault()?.ProjectName;
                    var StageName = stages.Where(a => a.Id == item.StageId).FirstOrDefault()?.StageName;

                    VWInspectionInProgressListModel data = new VWInspectionInProgressListModel();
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
                    if (StageName != null)
                    {
                        data.StageName = StageName;
                    }
                    data.SiteName = SiteName;
                    data.IsFaulty = (bool)item.IsFaulty ? "Faulty" : "Working";
                    data.IsComplete = (bool)item.IsComplete;
                    data.UpdatedBy = item.UpdatedBy;
                    data.UpdatedOn = (DateTime)item.UpdatedOn;
                    IPList.Add(data);
                }
            }
            return IPList;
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

        public static Dictionary<string, byte[]> ExtractByteData(TblInspectionInProgress stage)
        {
            var byteData = new Dictionary<string, byte[]>();
            var byteProperties = typeof(TblInspectionInProgress).GetProperties()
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


        public static void ClearByteProperties(TblInspectionInProgress stage)
        {
            var byteProperties = typeof(TblInspectionInProgress).GetProperties()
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

        public static void LoadByteDataFromSubfolders(TblInspectionInProgress stage, string baseDirectory, long stageId)
        {
            var byteProperties = typeof(TblInspectionInProgress).GetProperties()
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

        public List<DownloadInspectionIPListModel> IPDownloadProjectList(long DistrictId, long BlockId, long VillageId, long SIId, long UserId, long WorkingStatus)
        {
            List<TblInspectionInProgress> IPs = new();

            long ProjectId = SIId;
            
            var districtList = GetAdminPanelDistrictList(UserId);
            var districtIds = districtList.Select(dl => dl.Id).ToList();

            IPs = GetFilteredIPList(DistrictId, BlockId, VillageId, ProjectId, WorkingStatus, districtIds);

            List<DownloadInspectionIPListModel> IPList = new List<DownloadInspectionIPListModel>();
            if (IPs != null)
            {
                var districts = distRepository.ListAll(a => IPs.Select(d => d.DistrictId).ToList().Contains(a.Id)).Select(p => new { p.Id, p.DistrictName }).ToList();
                var blocks = blockRepository.ListAll(a => IPs.Select(d => d.BlockId).ToList().Contains(a.Id)).Select(p => new { p.Id, p.BlockName }).ToList();
                var villages = villageRepository.ListAll(a => IPs.Select(d => d.VillageId).ToList().Contains(a.Id)).Select(p => new { p.Id, p.VillageName }).ToList();
                var sites = siteRepository.ListAll(a => IPs.Select(d => d.SiteId).ToList().Contains(a.Id)).Select(p => new { p.Id, p.SiteName }).ToList();
                var projects = projectRepository.ListAll(a => IPs.Select(d => d.ProjectId).ToList().Contains(a.Id)).Select(p => new { p.Id, p.ProjectName }).ToList();
                var stages = stageRepository.ListAll(a => IPs.Select(d => d.StageId).ToList().Contains(a.Id)).Select(p => new { p.Id, p.StageName }).ToList();
                foreach (var item in IPs)
                {
                    var DistrictName = districts.Where(a => a.Id == item.DistrictId).FirstOrDefault()?.DistrictName;
                    var BlockName = blocks.Where(a => a.Id == item.BlockId).FirstOrDefault()?.BlockName;
                    var VillageName = villages.Where(a => a.Id == item.VillageId).FirstOrDefault()?.VillageName;
                    var SiteName = sites.Where(a => a.Id == item.SiteId).FirstOrDefault()?.SiteName;
                    var ProjectName = projects.Where(a => a.Id == item.ProjectId).FirstOrDefault()?.ProjectName;
                    var StageName = stages.Where(a => a.Id == item.StageId).FirstOrDefault()?.StageName;

                    DownloadInspectionIPListModel data = new DownloadInspectionIPListModel();

                    data.Id = item.Id;
                    data.DistrictName = DistrictName;
                    data.BlockName = BlockName;
                    data.VillageName = VillageName;
                    data.SiteName = SiteName;
                    data.ProjectName = ProjectName;
                    data.StageName = StageName;
                    data.IsComplete = (bool)item.IsComplete ? "Working" : "Not Working";
                    data.IsFaulty = (bool)item.IsFaulty ? "Working": "Not Working";
                    data.Remarks = item.Remarks;
                    data.GeoTag = item.GeoTag;
                    data.GeoTagImage = item.GeoTagImage;
                    data.GeoTagImageBase64 = item.GeoTagImage != null ? Convert.ToBase64String(item.GeoTagImage) : null; ;
                    data.GeoTagImageType = item.GeoTagImageType;
                    data.InspectedBy = item.UpdatedBy;
                    data.InspectedOn = (DateTime)item.InspectedOn;
                    data.UpdatedBy = item.UpdatedBy;
                    data.UpdatedOn = (DateTime)item.UpdatedOn;

                    IPList.Add(data);
                }
            }
            return IPList;
        }

        private List<TblInspectionInProgress> GetFilteredIPList(long DistrictId, long BlockId, long VillageId, long ProjectId, long WorkingStatus, List<long> districtIds)
        {
            List<TblInspectionInProgress> IPs = new();

            if (WorkingStatus == 0 && DistrictId == 0 && ProjectId == 0)
            {
                IPs = inspectIPepository.ListAll(d => d.IsFaulty == false && districtIds.Contains((long)d.DistrictId));
            }
            else if (WorkingStatus == 1 && DistrictId == 0 && ProjectId == 0)
            {
                IPs = inspectIPepository.ListAll(d => d.IsFaulty == true && districtIds.Contains((long)d.DistrictId));
            }
            else if (ProjectId != 0 && WorkingStatus == -1)
            {
                IPs = inspectIPepository.ListAll(d => d.ProjectId == ProjectId && districtIds.Contains((long)d.DistrictId));
            }
            else if (ProjectId != 0 && WorkingStatus == 0)
            {
                IPs = inspectIPepository.ListAll(d => d.ProjectId == ProjectId && d.IsFaulty == false && districtIds.Contains((long)d.DistrictId));
            }
            else if (ProjectId != 0 && WorkingStatus == 1)
            {
                IPs = inspectIPepository.ListAll(d => d.ProjectId == ProjectId && d.IsFaulty == true && districtIds.Contains((long)d.DistrictId));
            }
            else if (DistrictId != 0 && BlockId == 0 && VillageId == 0 && WorkingStatus == -1)//when you select District and all Blocks
            {
                IPs = inspectIPepository.ListAll(d => d.DistrictId == DistrictId);
            }
            else if (BlockId != 0 && VillageId == 0 && WorkingStatus == -1)//when you select District and Block
            {
                IPs = inspectIPepository.ListAll(b => b.BlockId == BlockId);
            }
            else if (VillageId != 0 && WorkingStatus == -1)
            {
                IPs = inspectIPepository.ListAll(b => b.VillageId == VillageId);
            }
            else if (DistrictId != 0 && BlockId == 0 && VillageId == 0 && WorkingStatus == 0)//when you select District and all Blocks
            {
                IPs = inspectIPepository.ListAll(d => d.DistrictId == DistrictId && d.IsFaulty == false);
            }
            else if (DistrictId != 0 && BlockId == 0 && VillageId == 0 && WorkingStatus == 1)//when you select District and all Blocks
            {
                IPs = inspectIPepository.ListAll(d => d.DistrictId == DistrictId && d.IsFaulty == true);
            }
            else if (BlockId != 0 && VillageId == 0 && WorkingStatus == 0)//when you select District and Block
            {
                IPs = inspectIPepository.ListAll(b => b.BlockId == BlockId && b.IsFaulty == false);
            }
            else if (BlockId != 0 && VillageId == 0 && WorkingStatus == 1)//when you select District and Block
            {
                IPs = inspectIPepository.ListAll(b => b.BlockId == BlockId && b.IsFaulty == true);
            }
            else if (VillageId != 0 && WorkingStatus == 0)
            {
                IPs = inspectIPepository.ListAll(b => b.VillageId == VillageId && b.IsFaulty == false);
            }
            else if (VillageId != 0 && WorkingStatus == 1)
            {
                IPs = inspectIPepository.ListAll(b => b.VillageId == VillageId && b.IsFaulty == true);
            }
            else
            {
                IPs = inspectIPepository.ListAll(d => districtIds.Contains((long)d.DistrictId));
            }

            return IPs;
        }

    }
}
