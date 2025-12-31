using BSPL.Domain;
using BSPL.Facades;
using CredaData.Common.Model;
using DataModel;
using ElectionData.Client;
using ImageMagick;
using Microsoft.EntityFrameworkCore.Metadata;
using System.Linq;
using System.Linq.Expressions;
using System.Net;
using System.Reflection;
using static LinqToDB.Common.Configuration;

namespace CredaData.Common
{
    public class ProjectFacade : Facade<TblProject, ProjectsModel>
    {

        private readonly IReadOnlyRepository<TblProject> projectRepository;
        private readonly IReadOnlyRepository<SystemIntegrator> sIRepository;
        private readonly IReadOnlyRepository<TblJJMalreadyCompleted> JJMalreadyCompletedRepository;
        private readonly IReadOnlyRepository<TblOtherThanJJMalreadyCompleted> OTJJMalreadyCompletedRepository;
        private readonly IReadOnlyRepository<TblSSYalreadyCompleted> SSYalreadyCompletedRepository;
        private readonly IReadOnlyRepository<TblRVEDDGMonitoringAlreadyCompleted> RVEDDGalreadyCompletedRepository;
        private readonly IReadOnlyRepository<TblOtherThanRVEDDGMonitoringAlreadyCompleted> OTRVEDDGalreadyCompletedRepository;
        private readonly IReadOnlyRepository<TblHighMastAlreadyCompleted> HMalreadyCompletedRepository;
        private readonly IReadOnlyRepository<TblMiniMastAlreadyCompleted> MMalreadyCompletedRepository;
        private readonly IReadOnlyRepository<TblCMGaonGangaYojnaAlreadyCompleted> CMalreadyCompletedRepository;
        private readonly IReadOnlyRepository<TblCommunityIrrigationAlreadyCompleted> CIalreadyCompletedRepository;
        private readonly IReadOnlyRepository<TblBiogasAlreadyCompleted> bioGasalreadyCompletedRepository;
        private readonly IReadOnlyRepository<TblOnGridPowerPlantAlreadyCompleted> OGPPalreadyCompletedRepository;

        private readonly IReadOnlyRepository<TblUser> userRepository;
        private readonly IReadOnlyRepository<TblDistrict> distRepository;
        private readonly IReadOnlyRepository<TblDistrictandZonal> DLRepository;
        private readonly IReadOnlyRepository<TblBlock> blockRepository;
        private readonly IReadOnlyRepository<TblVillage> villageRepository;
        private readonly IReadOnlyRepository<TblSite> siteRepository;
        private readonly IReadOnlyRepository<TblInspectionInProgress> inspectIPepository;
        private readonly IReadOnlyRepository<TblSSYInspectionInProgress> ssyInspectIPepository;
        private IReadOnlyRepository<TblAdminPanelUser> adminPnlUserRepository;


        public ProjectFacade(IReadOnlyRepository<TblProject> projectRepository,
            IReadOnlyRepository<SystemIntegrator> sIRepository,
            IReadOnlyRepository<TblJJMalreadyCompleted> JJMalreadyCompletedRepository,
            IReadOnlyRepository<TblOtherThanJJMalreadyCompleted> oTJJMalreadyCompletedRepository,
            IReadOnlyRepository<TblSSYalreadyCompleted> sSYalreadyCompletedRepository,
            IReadOnlyRepository<TblRVEDDGMonitoringAlreadyCompleted> RVEDDGalreadyCompletedRepository,
            IReadOnlyRepository<TblOtherThanRVEDDGMonitoringAlreadyCompleted> oTRVEDDGalreadyCompletedRepository,
            IReadOnlyRepository<TblHighMastAlreadyCompleted> hMalreadyCompletedRepository,
            IReadOnlyRepository<TblMiniMastAlreadyCompleted> mMalreadyCompletedRepository,
            IReadOnlyRepository<TblUser> userRepository,
            IReadOnlyRepository<TblDistrict> distRepository,
            IReadOnlyRepository<TblDistrictandZonal> DLRepository,
            IReadOnlyRepository<TblCMGaonGangaYojnaAlreadyCompleted> CMalreadyCompletedRepository,
            IReadOnlyRepository<TblCommunityIrrigationAlreadyCompleted> CIalreadyCompletedRepository,
            IReadOnlyRepository<TblBiogasAlreadyCompleted> bioGasalreadyCompletedRepository,
            IReadOnlyRepository<TblBlock> blockRepository,
            IReadOnlyRepository<TblVillage> villageRepository,
            IReadOnlyRepository<TblSite> siteRepository,
             IReadOnlyRepository<TblOnGridPowerPlantAlreadyCompleted> OnGridPowerPlantalreadyCompletedRepository,
             IReadOnlyRepository<TblInspectionInProgress> inspectIPepository,
             IReadOnlyRepository<TblSSYInspectionInProgress> ssyInspectIPepository,
             IReadOnlyRepository<TblAdminPanelUser> adminPnlUserRepository
            ) : base(projectRepository)
        {
            this.projectRepository = projectRepository;
            this.sIRepository = sIRepository;
            this.JJMalreadyCompletedRepository = JJMalreadyCompletedRepository;
            this.OTJJMalreadyCompletedRepository = oTJJMalreadyCompletedRepository;
            this.SSYalreadyCompletedRepository = sSYalreadyCompletedRepository;
            this.RVEDDGalreadyCompletedRepository = RVEDDGalreadyCompletedRepository;
            this.OTRVEDDGalreadyCompletedRepository = oTRVEDDGalreadyCompletedRepository;
            this.HMalreadyCompletedRepository = hMalreadyCompletedRepository;
            this.MMalreadyCompletedRepository = mMalreadyCompletedRepository;
            this.userRepository = userRepository;
            this.distRepository = distRepository;
            this.DLRepository = DLRepository;
            this.CMalreadyCompletedRepository = CMalreadyCompletedRepository;
            this.CIalreadyCompletedRepository = CIalreadyCompletedRepository;
            this.bioGasalreadyCompletedRepository = bioGasalreadyCompletedRepository;
            this.blockRepository = blockRepository;
            this.villageRepository = villageRepository;
            this.siteRepository = siteRepository;
            this.OGPPalreadyCompletedRepository = OnGridPowerPlantalreadyCompletedRepository;
            this.inspectIPepository = inspectIPepository;
            this.ssyInspectIPepository = ssyInspectIPepository;
            this.adminPnlUserRepository = adminPnlUserRepository;
        }

        public List<WorkingProjectModel> workingProjectList(long DistrictId, long ProjectId)
        {
            List<WorkingProjectModel> projects = new();
            var projectList = projectRepository.ListAll();
            //JJM
            if (ProjectId == 7)
            {
                List<TblJJMalreadyCompleted> data = new();
                if (DistrictId != 0)
                {
                    data = JJMalreadyCompletedRepository.ListAll(d => d.DistrictId == DistrictId);
                }
                else
                {
                    data = JJMalreadyCompletedRepository.ListAll();
                }
                int serialNumber = 1;
                if (data.Count > 0)
                {
                    projects = data
                                 .GroupBy(d => new { d.SIId, d.SIName }) // Group by both SIId and SIName
                                 .Select(g => new WorkingProjectModel
                                 {
                                     Id = 0,
                                     SNO = serialNumber++,
                                     SIId = (long)g.Key.SIId,
                                     SIName = g.Key.SIName,
                                     ProjectName = projectList.Where(s => s.Id == ProjectId).FirstOrDefault().ProjectName,
                                     IsWorkingCount = g.Count(d => (bool)d.IsSystemWorking),
                                     IsNotWorkingCount = g.Count(d => (bool)!d.IsSystemWorking)
                                 })
                                 .ToList();

                }
            }
            //Other Than JJM
            else if (ProjectId == 8)
            {
                List<TblOtherThanJJMalreadyCompleted> data = new();
                if (DistrictId != 0)
                {
                    data = OTJJMalreadyCompletedRepository.ListAll(d => d.DistrictId == DistrictId);
                }
                else
                {
                    data = OTJJMalreadyCompletedRepository.ListAll();
                }
                int serialNumber = 1;
                if (data.Count > 0)
                {
                    projects = data
                                .GroupBy(d => new { d.SIId, d.SIName })
                                .Select(g => new WorkingProjectModel
                                {
                                    Id = 0,
                                    SNO = serialNumber++,
                                    SIId = (long)g.Key.SIId,
                                    ProjectName = projectList.Where(s => s.Id == ProjectId).FirstOrDefault().ProjectName,
                                    SIName = g.Key.SIName,
                                    IsWorkingCount = g.Count(d => (bool)d.IsSystemWorking),
                                    IsNotWorkingCount = g.Count(d => (bool)!d.IsSystemWorking)
                                })
                                .ToList();
                }
            }
            else if (ProjectId == 9)
            {
                //Solar RO
            }
            //SSY
            else if (ProjectId == 10)
            {
                List<TblSSYalreadyCompleted> data = new();
                if (DistrictId != 0)
                {
                    data = SSYalreadyCompletedRepository.ListAll(d => d.DistrictId == DistrictId);
                }
                else
                {
                    data = SSYalreadyCompletedRepository.ListAll();
                }
                int serialNumber = 1;
                if (data.Count > 0)
                {
                    projects = data
                                 .GroupBy(d => new { d.SIId, d.SIName })
                                 .Select(g => new WorkingProjectModel
                                 {
                                     Id = 0,
                                     SNO = serialNumber++,
                                     SIId = (long)g.Key.SIId,
                                     SIName = g.Key.SIName,
                                     ProjectName = projectList.Where(s => s.Id == ProjectId).FirstOrDefault().ProjectName,
                                     IsWorkingCount = g.Count(d => (bool)d.IsSystemWorking),
                                     IsNotWorkingCount = g.Count(d => (bool)!d.IsSystemWorking)
                                 })
                                 .ToList();
                }
            }

            else if (ProjectId == 11)
            {
                //Other solar Pump
            }
            //CM Gaon Ganga Yojna
            else if (ProjectId == 12)
            {
                //CM GGY
                //List<TblCMGaonGangaYojnaAlreadyCompleted> data = new();
                //if (DistrictId != 0)
                //{
                //    data = CMalreadyCompletedRepository.ListAll(d => d.DistrictId == DistrictId);
                //}
                //else
                //{
                //    data = CMalreadyCompletedRepository.ListAll();
                //}
                //int serialNumber = 1;
                //if (data.Count > 0)
                //{
                //    projects = data
                //                 .GroupBy(d => new { d.SIId, d.SIName })
                //                 .Select(g => new WorkingProjectModel
                //                 {
                //                     Id = 0,
                //                     SNO = serialNumber++,
                //                     SIId = (long)g.Key.SIId,
                //                     SIName = g.Key.SIName,
                //                     ProjectName = projectList.Where(s => s.Id == ProjectId).FirstOrDefault().ProjectName,
                //                     IsWorkingCount = g.Count(d => (bool)d.IsSystemWorking),
                //                     IsNotWorkingCount = g.Count(d => (bool)!d.IsSystemWorking)
                //                 })
                //                 .ToList();
                //}
            }
            //Community Irrigation
            else if (ProjectId == 13)
            {
                //Community II
            }
            //RVE DDG Monitoring
            else if (ProjectId == 14)
            {
                List<TblRVEDDGMonitoringAlreadyCompleted> data = new();
                if (DistrictId != 0)
                {
                    data = RVEDDGalreadyCompletedRepository.ListAll(d => d.DistrictId == DistrictId);
                }
                else
                {
                    data = RVEDDGalreadyCompletedRepository.ListAll();
                }
                int serialNumber = 1;
                if (data.Count > 0)
                {
                    projects = data
                                 .GroupBy(d => new { d.SIId, d.SIName })
                                 .Select(g => new WorkingProjectModel
                                 {
                                     Id = 0,
                                     SNO = serialNumber++,
                                     SIId = (long)g.Key.SIId,
                                     SIName = g.Key.SIName,
                                     ProjectName = projectList.Where(s => s.Id == ProjectId).FirstOrDefault().ProjectName,
                                     IsWorkingCount = g.Count(d => (bool)d.IsSystemWorking),
                                     IsNotWorkingCount = g.Count(d => (bool)!d.IsSystemWorking)
                                 })
                                 .ToList();
                }
            }
            //Other Than RVE DDG
            else if (ProjectId == 15)
            {
                List<TblOtherThanRVEDDGMonitoringAlreadyCompleted> data = new();
                if (DistrictId != 0)
                {
                    data = OTRVEDDGalreadyCompletedRepository.ListAll(d => d.DistrictId == DistrictId);
                }
                else
                {
                    data = OTRVEDDGalreadyCompletedRepository.ListAll();
                }
                int serialNumber = 1;
                if (data.Count > 0)
                {
                    projects = data
                                 .GroupBy(d => new { d.SIId, d.SIName })
                                 .Select(g => new WorkingProjectModel
                                 {
                                     Id = 0,
                                     SNO = serialNumber++,
                                     SIId = (long)g.Key.SIId,
                                     SIName = g.Key.SIName,
                                     ProjectName = projectList.Where(s => s.Id == ProjectId).FirstOrDefault().ProjectName,
                                     IsWorkingCount = g.Count(d => (bool)d.IsSystemWorking),
                                     IsNotWorkingCount = g.Count(d => (bool)!d.IsSystemWorking)
                                 })
                                 .ToList();
                }
            }
            //On Grid Power Plant
            else if (ProjectId == 16)
            {
                List<TblOnGridPowerPlantAlreadyCompleted> data = new();
                if (DistrictId != 0)
                {
                    data = OGPPalreadyCompletedRepository.ListAll(d => d.DistrictId == DistrictId);
                }
                else
                {
                    data = OGPPalreadyCompletedRepository.ListAll();
                }
                int serialNumber = 1;
                if (data.Count > 0)
                {
                    projects = data
                                 .GroupBy(d => new { d.SIId, d.SIName })
                                 .Select(g => new WorkingProjectModel
                                 {
                                     Id = 0,
                                     SNO = serialNumber++,
                                     SIId = (long)g.Key.SIId,
                                     SIName = g.Key.SIName,
                                     ProjectName = projectList.Where(s => s.Id == ProjectId).FirstOrDefault().ProjectName,
                                     IsWorkingCount = g.Count(d => (bool)d.IsSystemWorking),
                                     IsNotWorkingCount = g.Count(d => (bool)!d.IsSystemWorking)
                                 })
                                 .ToList();
                }
            }
            //High Mast
            else if (ProjectId == 17)
            {
                List<TblHighMastAlreadyCompleted> data = new();
                if (DistrictId != 0)
                {
                    data = HMalreadyCompletedRepository.ListAll(d => d.DistrictId == DistrictId);
                }
                else
                {
                    data = HMalreadyCompletedRepository.ListAll();
                }
                int serialNumber = 1;
                if (data.Count > 0)
                {
                    projects = data
                                 .GroupBy(d => new { d.SIId, d.SIName }) // Group by both SIId and SIName
                                 .Select(g => new WorkingProjectModel
                                 {
                                     Id = 0,
                                     SNO = serialNumber++,
                                     SIId = (long)g.Key.SIId,
                                     SIName = g.Key.SIName,
                                     ProjectName = projectList.Where(s => s.Id == ProjectId).FirstOrDefault().ProjectName,
                                     IsWorkingCount = g.Count(d => (bool)d.IsSystemWorking),
                                     IsNotWorkingCount = g.Count(d => (bool)!d.IsSystemWorking)
                                 })
                                 .ToList();
                }
            }
            //Solar Mini Mast
            else if (ProjectId == 18)
            {
                List<TblMiniMastAlreadyCompleted> data = new();
                if (DistrictId != 0)
                {
                    data = MMalreadyCompletedRepository.ListAll(d => d.DistrictId == DistrictId);
                }
                else
                {
                    data = MMalreadyCompletedRepository.ListAll();
                }
                int serialNumber = 1;
                if (data.Count > 0)
                {
                    projects = data
                                 .GroupBy(d => new { d.SIId, d.SIName }) // Group by both SIId and SIName
                                 .Select(g => new WorkingProjectModel
                                 {
                                     Id = 0,
                                     SNO = serialNumber++,
                                     SIId = (long)g.Key.SIId,
                                     SIName = g.Key.SIName,
                                     ProjectName = projectList.Where(s => s.Id == ProjectId).FirstOrDefault().ProjectName,
                                     IsWorkingCount = g.Count(d => (bool)d.IsSystemWorking),
                                     IsNotWorkingCount = g.Count(d => (bool)!d.IsSystemWorking)
                                 })
                                 .ToList();
                }
            }
            else if (ProjectId == 19)
            {
                //Street Light
            }
            else if (ProjectId == 20)
            {
                //
            }
            else if (ProjectId == 21)
            {
                List<TblSSYalreadyCompleted> data = new();
                if (DistrictId != 0)
                {
                    data = SSYalreadyCompletedRepository.ListAll(d => d.DistrictId == DistrictId && d.ProjectId == ProjectId);
                }
                else
                {
                    data = SSYalreadyCompletedRepository.ListAll(d => d.ProjectId == ProjectId);
                }
                int serialNumber = 1;
                if (data.Count > 0)
                {
                    projects = data
                                 .GroupBy(d => new { d.SIId, d.SIName })
                                 .Select(g => new WorkingProjectModel
                                 {
                                     Id = 0,
                                     SNO = serialNumber++,
                                     SIId = (long)g.Key.SIId,
                                     SIName = g.Key.SIName,
                                     ProjectName = projectList.Where(s => s.Id == ProjectId).FirstOrDefault().ProjectName,
                                     IsWorkingCount = g.Count(d => (bool)d.IsSystemWorking),
                                     IsNotWorkingCount = g.Count(d => (bool)!d.IsSystemWorking)
                                 })
                                 .ToList();
                }
            }
            else if (ProjectId == 22)
            {
                List<TblSSYalreadyCompleted> data = new();
                if (DistrictId != 0)
                {
                    data = SSYalreadyCompletedRepository.ListAll(d => d.DistrictId == DistrictId && d.ProjectId == ProjectId);
                }
                else
                {
                    data = SSYalreadyCompletedRepository.ListAll(d => d.ProjectId == ProjectId);
                }
                int serialNumber = 1;
                if (data.Count > 0)
                {
                    projects = data
                                 .GroupBy(d => new { d.SIId, d.SIName })
                                 .Select(g => new WorkingProjectModel
                                 {
                                     Id = 0,
                                     SNO = serialNumber++,
                                     SIId = (long)g.Key.SIId,
                                     SIName = g.Key.SIName,
                                     ProjectName = projectList.Where(s => s.Id == ProjectId).FirstOrDefault().ProjectName,
                                     IsWorkingCount = g.Count(d => (bool)d.IsSystemWorking),
                                     IsNotWorkingCount = g.Count(d => (bool)!d.IsSystemWorking)
                                 })
                                 .ToList();
                }
            }
            else if (ProjectId == 23)
            {
                List<TblSSYalreadyCompleted> data = new();
                if (DistrictId != 0)
                {
                    data = SSYalreadyCompletedRepository.ListAll(d => d.DistrictId == DistrictId && d.ProjectId == ProjectId);
                }
                else
                {
                    data = SSYalreadyCompletedRepository.ListAll(d => d.ProjectId == ProjectId);
                }
                int serialNumber = 1;
                if (data.Count > 0)
                {
                    projects = data
                                 .GroupBy(d => new { d.SIId, d.SIName })
                                 .Select(g => new WorkingProjectModel
                                 {
                                     Id = 0,
                                     SNO = serialNumber++,
                                     SIId = (long)g.Key.SIId,
                                     SIName = g.Key.SIName,
                                     ProjectName = projectList.Where(s => s.Id == ProjectId).FirstOrDefault().ProjectName,
                                     IsWorkingCount = g.Count(d => (bool)d.IsSystemWorking),
                                     IsNotWorkingCount = g.Count(d => (bool)!d.IsSystemWorking)
                                 })
                                 .ToList();
                }
            }
            else if (ProjectId == 0)
            {
                if (DistrictId != 0)
                {
                    var jjmData = JJMalreadyCompletedRepository
                    .ListAll(d => d.DistrictId == DistrictId)
                    .Select(d => new UnifiedProjectModel
                    {
                        SIId = (long)d.SIId,
                        SIName = d.SIName,
                        DistrictId = (int)d.DistrictId,
                        IsSystemWorking = (bool)d.IsSystemWorking
                    })
                    .ToList();

                    var otjjmData = OTJJMalreadyCompletedRepository
                        .ListAll(d => d.DistrictId == DistrictId)
                        .Select(d => new UnifiedProjectModel
                        {
                            SIId = (long)d.SIId,
                            SIName = d.SIName,
                            DistrictId = (int)d.DistrictId,
                            IsSystemWorking = (bool)d.IsSystemWorking
                        })
                        .ToList();

                    var ssyData = SSYalreadyCompletedRepository
                        .ListAll(d => d.DistrictId == DistrictId)
                        .Select(d => new UnifiedProjectModel
                        {
                            SIId = (long)d.SIId,
                            SIName = d.SIName,
                            DistrictId = (int)d.DistrictId,
                            IsSystemWorking = (bool)d.IsSystemWorking
                        })
                        .ToList();

                    var rvddgData = RVEDDGalreadyCompletedRepository
                        .ListAll(d => d.DistrictId == DistrictId)
                        .Select(d => new UnifiedProjectModel
                        {
                            SIId = (long)d.SIId,
                            SIName = d.SIName,
                            DistrictId = (int)d.DistrictId,
                            IsSystemWorking = (bool)d.IsSystemWorking
                        })
                        .ToList();
                    var otrvddgData = OTRVEDDGalreadyCompletedRepository
                       .ListAll(d => d.DistrictId == DistrictId)
                       .Select(d => new UnifiedProjectModel
                       {
                           SIId = (long)d.SIId,
                           SIName = d.SIName,
                           DistrictId = (int)d.DistrictId,
                           IsSystemWorking = (bool)d.IsSystemWorking
                       })
                       .ToList();

                    var onGridPowerPlantData = OGPPalreadyCompletedRepository
                       .ListAll(d => d.DistrictId == DistrictId)
                       .Select(d => new UnifiedProjectModel
                       {
                           SIId = (long)d.SIId,
                           SIName = d.SIName,
                           DistrictId = (int)d.DistrictId,
                           IsSystemWorking = (bool)d.IsSystemWorking
                       })
                       .ToList();

                    var hmData = HMalreadyCompletedRepository
                      .ListAll(d => d.DistrictId == DistrictId)
                      .Select(d => new UnifiedProjectModel
                      {
                          SIId = (long)d.SIId,
                          SIName = d.SIName,
                          DistrictId = (int)d.DistrictId,
                          IsSystemWorking = (bool)d.IsSystemWorking
                      })
                      .ToList();
                    var mmData = MMalreadyCompletedRepository
                     .ListAll(d => d.DistrictId == DistrictId)
                     .Select(d => new UnifiedProjectModel
                     {
                         SIId = (long)d.SIId,
                         SIName = d.SIName,
                         DistrictId = (int)d.DistrictId,
                         IsSystemWorking = (bool)d.IsSystemWorking
                     })
                     .ToList();

                    var combinedData = jjmData
                                        .Concat(otjjmData)
                                        .Concat(ssyData)
                                        .Concat(rvddgData)
                                        .Concat(otrvddgData)
                                        .Concat(onGridPowerPlantData)
                                        .Concat(hmData)
                                        .Concat(mmData)
                                        .ToList();
                    var groupedProjects = combinedData
                    .GroupBy(d => new { d.SIId, d.SIName })
                    .Select(g => new WorkingProjectModel
                    {
                        Id = 0,
                        SNO = 0, // Initial SNO
                        SIId = g.Key.SIId,
                        SIName = g.Key.SIName,
                        IsWorkingCount = g.Count(d => d.IsSystemWorking),
                        IsNotWorkingCount = g.Count(d => !d.IsSystemWorking)
                    })
                    .ToList();

                    // Assign serial numbers
                    int serialNumber = 1;
                    foreach (var project in groupedProjects)
                    {
                        project.SNO = serialNumber++;
                    }

                    projects = groupedProjects;
                }
                else
                {
                    var jjmData = JJMalreadyCompletedRepository
                    .ListAll()
                    .Select(d => new UnifiedProjectModel
                    {
                        SIId = (long)d.SIId,
                        SIName = d.SIName,
                        DistrictId = (int)d.DistrictId,
                        ProjectName = projectList.Where(s => s.Id == d.ProjectId).FirstOrDefault().ProjectName,
                        IsSystemWorking = (bool)d.IsSystemWorking
                    })
                    .ToList();

                    var otjjmData = OTJJMalreadyCompletedRepository
                        .ListAll()
                        .Select(d => new UnifiedProjectModel
                        {
                            SIId = (long)d.SIId,
                            SIName = d.SIName,
                            DistrictId = (int)d.DistrictId,
                            ProjectName = projectList.Where(s => s.Id == d.ProjectId).FirstOrDefault().ProjectName,
                            IsSystemWorking = (bool)d.IsSystemWorking
                        })
                        .ToList();

                    var ssyData = SSYalreadyCompletedRepository
                        .ListAll()
                        .Select(d => new UnifiedProjectModel
                        {
                            SIId = (long)d.SIId,
                            SIName = d.SIName,
                            DistrictId = (int)d.DistrictId,
                            ProjectName = projectList.Where(s => s.Id == d.ProjectId).FirstOrDefault().ProjectName,
                            IsSystemWorking = (bool)d.IsSystemWorking
                        })
                        .ToList();

                    var rvddgData = RVEDDGalreadyCompletedRepository
                        .ListAll()
                        .Select(d => new UnifiedProjectModel
                        {
                            SIId = (long)d.SIId,
                            SIName = d.SIName,
                            DistrictId = (int)d.DistrictId,
                            ProjectName = projectList.Where(s => s.Id == d.ProjectId).FirstOrDefault().ProjectName,
                            IsSystemWorking = (bool)d.IsSystemWorking
                        })
                        .ToList();
                    var otrvddgData = OTRVEDDGalreadyCompletedRepository
                       .ListAll()
                       .Select(d => new UnifiedProjectModel
                       {
                           SIId = (long)d.SIId,
                           SIName = d.SIName,
                           DistrictId = (int)d.DistrictId,
                           ProjectName = projectList.Where(s => s.Id == d.ProjectId).FirstOrDefault().ProjectName,
                           IsSystemWorking = (bool)d.IsSystemWorking
                       })
                       .ToList();

                    var onGridData = OGPPalreadyCompletedRepository
                       .ListAll()
                       .Select(d => new UnifiedProjectModel
                       {
                           SIId = (long)d.SIId,
                           SIName = d.SIName,
                           DistrictId = (int)d.DistrictId,
                           ProjectName = projectList.Where(s => s.Id == d.ProjectId).FirstOrDefault().ProjectName,
                           IsSystemWorking = (bool)d.IsSystemWorking
                       })
                       .ToList();



                    var hmData = HMalreadyCompletedRepository
                      .ListAll()
                      .Select(d => new UnifiedProjectModel
                      {
                          SIId = (long)d.SIId,
                          SIName = d.SIName,
                          DistrictId = (int)d.DistrictId,
                          ProjectName = projectList.Where(s => s.Id == d.ProjectId).FirstOrDefault().ProjectName,
                          IsSystemWorking = (bool)d.IsSystemWorking
                      })
                      .ToList();
                    var mmData = MMalreadyCompletedRepository
                     .ListAll()
                     .Select(d => new UnifiedProjectModel
                     {
                         SIId = (long)d.SIId,
                         SIName = d.SIName,
                         DistrictId = (int)d.DistrictId,
                         ProjectName = projectList.Where(s => s.Id == d.ProjectId).FirstOrDefault().ProjectName,
                         IsSystemWorking = (bool)d.IsSystemWorking
                     })
                     .ToList();

                    var combinedData = jjmData
                                        .Concat(otjjmData)
                                        .Concat(ssyData)
                                        .Concat(rvddgData)
                                        .Concat(otrvddgData)
                                        .Concat(onGridData)
                                        .Concat(hmData)
                                        .Concat(mmData)
                                        .ToList();
                    var groupedProjects = combinedData
                    .GroupBy(d => new { d.SIId, d.SIName })
                    .Select(g => new WorkingProjectModel
                    {
                        Id = 0,
                        SNO = 0, // Initial SNO
                        SIId = g.Key.SIId,
                        SIName = g.Key.SIName,
                        ProjectName = g.FirstOrDefault().ProjectName,
                        IsWorkingCount = g.Count(d => d.IsSystemWorking),
                        IsNotWorkingCount = g.Count(d => !d.IsSystemWorking)
                    })
                    .ToList();

                    // Assign serial numbers
                    int serialNumber = 1;
                    foreach (var project in groupedProjects)
                    {
                        project.SNO = serialNumber++;
                    }

                    projects = groupedProjects;
                }
            }

            return projects;
        }
        public List<SIWiseProject> SIWiseProjectList(long DistrictId, long ProjectId, long SIId, bool IsSystemWorking)
        {
            List<SIWiseProject> projects = new();
            var projectList = projectRepository.ListAll();
            if (ProjectId == 7)
            {
                List<TblJJMalreadyCompleted> data = new();
                if (DistrictId != 0)
                {
                    data = JJMalreadyCompletedRepository.ListAll(d => d.DistrictId == DistrictId && d.SIId == SIId && d.IsSystemWorking == IsSystemWorking);
                }
                else
                {
                    data = JJMalreadyCompletedRepository.ListAll(d => d.SIId == SIId && d.IsSystemWorking == IsSystemWorking);
                }
                int serialNumber = 1;
                if (data.Count > 0)
                {
                    //projects = data.Select(d => new SIWiseProject { Id = d.Id, }).ToList();
                    projects = data.Select(g => new SIWiseProject
                    {
                        Id = 0,
                        SNO = serialNumber++,
                        ProjectId = (long)g.ProjectId,
                        ProjectFormId = g.Id,
                        ProjectName = projectList.Where(s => s.Id == ProjectId).FirstOrDefault().ProjectName,
                        InspectionDate = (DateTime)g.InspectionDate,
                        DueDate = g.InspectionDate.Value.AddDays(+15), // Handle nullable DateTime
                        DuedateStatus = g.InspectionDate.HasValue ? CalculateDueDateStatus(g.InspectionDate.Value) : "Unknown",
                        WorkingStatus = g.Status
                    }).ToList();

                }
            }
            else if (ProjectId == 8)
            {
                List<TblOtherThanJJMalreadyCompleted> data = new();
                if (DistrictId != 0)
                {
                    data = OTJJMalreadyCompletedRepository.ListAll(d => d.DistrictId == DistrictId && d.SIId == SIId && d.IsSystemWorking == IsSystemWorking);
                }
                else
                {
                    data = OTJJMalreadyCompletedRepository.ListAll(d => d.SIId == SIId && d.IsSystemWorking == IsSystemWorking);
                }
                int serialNumber = 1;
                if (data.Count > 0)
                {
                    projects = data.Select(g => new SIWiseProject
                    {
                        Id = 0,
                        SNO = serialNumber++,
                        ProjectId = (long)g.ProjectId,
                        ProjectFormId = g.Id,
                        ProjectName = projectList.Where(s => s.Id == ProjectId).FirstOrDefault().ProjectName,
                        InspectionDate = (DateTime)g.InspectionDate,
                        DueDate = g.InspectionDate.Value.AddDays(+15), // Handle nullable DateTime
                        DuedateStatus = g.InspectionDate.HasValue ? CalculateDueDateStatus(g.InspectionDate.Value) : "Unknown",
                        WorkingStatus = g.Status
                    }).ToList();
                }
            }
            else if (ProjectId == 9)
            {
                //Solar RO
            }
            else if (ProjectId == 10)
            {
                List<TblSSYalreadyCompleted> data = new();
                if (DistrictId != 0)
                {
                    data = SSYalreadyCompletedRepository.ListAll(d => d.DistrictId == DistrictId && d.SIId == SIId && d.IsSystemWorking == IsSystemWorking);
                }
                else
                {
                    data = SSYalreadyCompletedRepository.ListAll(d => d.SIId == SIId && d.IsSystemWorking == IsSystemWorking);
                }
                int serialNumber = 1;
                if (data.Count > 0)
                {
                    projects = data.Select(g => new SIWiseProject
                    {
                        Id = 0,
                        SNO = serialNumber++,
                        ProjectId = (long)g.ProjectId,
                        ProjectFormId = g.Id,
                        ProjectName = projectList.Where(s => s.Id == ProjectId).FirstOrDefault().ProjectName,
                        InspectionDate = (DateTime)g.InspectionDate,
                        DueDate = g.InspectionDate.Value.AddDays(+15), // Handle nullable DateTime
                        DuedateStatus = g.InspectionDate.HasValue ? CalculateDueDateStatus(g.InspectionDate.Value) : "Unknown",
                        WorkingStatus = g.Status
                    }).ToList();
                }
            }
            else if (ProjectId == 11)
            {
                //Other solar Pump
            }
            else if (ProjectId == 12)
            {
                //CM GGY
            }
            else if (ProjectId == 13)
            {
                //Community II
            }
            else if (ProjectId == 14)
            {
                List<TblRVEDDGMonitoringAlreadyCompleted> data = new();
                if (DistrictId != 0)
                {
                    data = RVEDDGalreadyCompletedRepository.ListAll(d => d.DistrictId == DistrictId && d.SIId == SIId && d.IsSystemWorking == IsSystemWorking);
                }
                else
                {
                    data = RVEDDGalreadyCompletedRepository.ListAll(d => d.SIId == SIId && d.IsSystemWorking == IsSystemWorking);
                }
                int serialNumber = 1;
                if (data.Count > 0)
                {
                    projects = data.Select(g => new SIWiseProject
                    {
                        Id = 0,
                        SNO = serialNumber++,
                        ProjectId = (long)g.ProjectId,
                        ProjectFormId = g.Id,
                        ProjectName = projectList.Where(s => s.Id == ProjectId).FirstOrDefault().ProjectName,
                        InspectionDate = (DateTime)g.InspectionDate,
                        DueDate = g.InspectionDate.Value.AddDays(+15), // Handle nullable DateTime
                        DuedateStatus = g.InspectionDate.HasValue ? CalculateDueDateStatus(g.InspectionDate.Value) : "Unknown",
                        WorkingStatus = g.Status
                    }).ToList();
                }
            }
            //Other Than RVE-DDG
            else if (ProjectId == 15)
            {
                List<TblOtherThanRVEDDGMonitoringAlreadyCompleted> data = new();
                if (DistrictId != 0)
                {
                    data = OTRVEDDGalreadyCompletedRepository.ListAll(d => d.DistrictId == DistrictId && d.SIId == SIId && d.IsSystemWorking == IsSystemWorking);
                }
                else
                {
                    data = OTRVEDDGalreadyCompletedRepository.ListAll(d => d.SIId == SIId && d.IsSystemWorking == IsSystemWorking);
                }
                int serialNumber = 1;
                if (data.Count > 0)
                {
                    projects = data.Select(g => new SIWiseProject
                    {
                        Id = 0,
                        SNO = serialNumber++,
                        ProjectId = (long)g.ProjectId,
                        ProjectFormId = g.Id,
                        ProjectName = projectList.Where(s => s.Id == ProjectId).FirstOrDefault().ProjectName,
                        InspectionDate = (DateTime)g.InspectionDate,
                        DueDate = g.InspectionDate.Value.AddDays(+15), // Handle nullable DateTime
                        DuedateStatus = g.InspectionDate.HasValue ? CalculateDueDateStatus(g.InspectionDate.Value) : "Unknown",
                        WorkingStatus = g.Status
                    }).ToList();
                }
            }
            //On Grid Power Plant
            else if (ProjectId == 16)
            {
                List<TblOnGridPowerPlantAlreadyCompleted> data = new();
                if (DistrictId != 0)
                {
                    data = OGPPalreadyCompletedRepository.ListAll(d => d.DistrictId == DistrictId && d.SIId == SIId && d.IsSystemWorking == IsSystemWorking);
                }
                else
                {
                    data = OGPPalreadyCompletedRepository.ListAll(d => d.SIId == SIId && d.IsSystemWorking == IsSystemWorking);
                }
                int serialNumber = 1;
                if (data.Count > 0)
                {
                    projects = data.Select(g => new SIWiseProject
                    {
                        Id = 0,
                        SNO = serialNumber++,
                        ProjectId = (long)g.ProjectId,
                        ProjectFormId = g.Id,
                        ProjectName = projectList.Where(s => s.Id == ProjectId).FirstOrDefault().ProjectName,
                        InspectionDate = (DateTime)g.InspectionDate,
                        DueDate = g.InspectionDate.Value.AddDays(+15), // Handle nullable DateTime
                        DuedateStatus = g.InspectionDate.HasValue ? CalculateDueDateStatus(g.InspectionDate.Value) : "Unknown",
                        WorkingStatus = g.Status
                    }).ToList();
                }
            }
            else if (ProjectId == 17)
            {
                List<TblHighMastAlreadyCompleted> data = new();
                if (DistrictId != 0)
                {
                    data = HMalreadyCompletedRepository.ListAll(d => d.DistrictId == DistrictId && d.SIId == SIId && d.IsSystemWorking == IsSystemWorking);
                }
                else
                {
                    data = HMalreadyCompletedRepository.ListAll(d => d.SIId == SIId && d.IsSystemWorking == IsSystemWorking);
                }
                int serialNumber = 1;
                if (data.Count > 0)
                {
                    projects = data.Select(g => new SIWiseProject
                    {
                        Id = 0,
                        SNO = serialNumber++,
                        ProjectId = (long)g.ProjectId,
                        ProjectFormId = g.Id,
                        ProjectName = projectList.Where(s => s.Id == ProjectId).FirstOrDefault().ProjectName,
                        InspectionDate = (DateTime)g.InspectionDate,
                        DueDate = g.InspectionDate.Value.AddDays(+15), // Handle nullable DateTime
                        DuedateStatus = g.InspectionDate.HasValue ? CalculateDueDateStatus(g.InspectionDate.Value) : "Unknown",
                        WorkingStatus = g.Status
                    }).ToList();
                }
            }
            else if (ProjectId == 18)
            {
                List<TblMiniMastAlreadyCompleted> data = new();
                if (DistrictId != 0)
                {
                    data = MMalreadyCompletedRepository.ListAll(d => d.DistrictId == DistrictId && d.SIId == SIId && d.IsSystemWorking == IsSystemWorking);
                }
                else
                {
                    data = MMalreadyCompletedRepository.ListAll(d => d.SIId == SIId && d.IsSystemWorking == IsSystemWorking);
                }
                int serialNumber = 1;
                if (data.Count > 0)
                {
                    projects = data.Select(g => new SIWiseProject
                    {
                        Id = 0,
                        SNO = serialNumber++,
                        ProjectId = (long)g.ProjectId,
                        ProjectFormId = g.Id,
                        ProjectName = projectList.Where(s => s.Id == ProjectId).FirstOrDefault().ProjectName,
                        InspectionDate = (DateTime)g.InspectionDate,
                        DueDate = g.InspectionDate.Value.AddDays(+15), // Handle nullable DateTime
                        DuedateStatus = g.InspectionDate.HasValue ? CalculateDueDateStatus(g.InspectionDate.Value) : "Unknown",
                        WorkingStatus = g.Status
                    }).ToList();
                }
            }
            else if (ProjectId == 19)
            {
                //Street Light
            }
            else if (ProjectId == 20)
            {
                //
            }
            else if (ProjectId == 21)
            {
                List<TblSSYalreadyCompleted> data = new();
                if (DistrictId != 0)
                {
                    data = SSYalreadyCompletedRepository.ListAll(d => d.DistrictId == DistrictId && d.SIId == SIId && d.IsSystemWorking == IsSystemWorking && d.ProjectId == ProjectId);
                }
                else
                {
                    data = SSYalreadyCompletedRepository.ListAll(d => d.SIId == SIId && d.IsSystemWorking == IsSystemWorking && d.ProjectId == ProjectId);
                }
                int serialNumber = 1;
                if (data.Count > 0)
                {
                    projects = data.Select(g => new SIWiseProject
                    {
                        Id = 0,
                        SNO = serialNumber++,
                        ProjectId = (long)g.ProjectId,
                        ProjectFormId = g.Id,
                        ProjectName = projectList.Where(s => s.Id == ProjectId).FirstOrDefault().ProjectName,
                        InspectionDate = (DateTime)g.InspectionDate,
                        DueDate = g.InspectionDate.Value.AddDays(+15), // Handle nullable DateTime
                        DuedateStatus = g.InspectionDate.HasValue ? CalculateDueDateStatus(g.InspectionDate.Value) : "Unknown",
                        WorkingStatus = g.Status
                    }).ToList();
                }
            }
            else if (ProjectId == 22)
            {
                List<TblSSYalreadyCompleted> data = new();
                if (DistrictId != 0)
                {
                    data = SSYalreadyCompletedRepository.ListAll(d => d.DistrictId == DistrictId && d.SIId == SIId && d.IsSystemWorking == IsSystemWorking && d.ProjectId == ProjectId);
                }
                else
                {
                    data = SSYalreadyCompletedRepository.ListAll(d => d.SIId == SIId && d.IsSystemWorking == IsSystemWorking && d.ProjectId == ProjectId);
                }
                int serialNumber = 1;
                if (data.Count > 0)
                {
                    projects = data.Select(g => new SIWiseProject
                    {
                        Id = 0,
                        SNO = serialNumber++,
                        ProjectId = (long)g.ProjectId,
                        ProjectFormId = g.Id,
                        ProjectName = projectList.Where(s => s.Id == ProjectId).FirstOrDefault().ProjectName,
                        InspectionDate = (DateTime)g.InspectionDate,
                        DueDate = g.InspectionDate.Value.AddDays(+15), // Handle nullable DateTime
                        DuedateStatus = g.InspectionDate.HasValue ? CalculateDueDateStatus(g.InspectionDate.Value) : "Unknown",
                        WorkingStatus = g.Status
                    }).ToList();
                }
            }
            else if (ProjectId == 23)
            {
                List<TblSSYalreadyCompleted> data = new();
                if (DistrictId != 0)
                {
                    data = SSYalreadyCompletedRepository.ListAll(d => d.DistrictId == DistrictId && d.SIId == SIId && d.IsSystemWorking == IsSystemWorking && d.ProjectId == ProjectId);
                }
                else
                {
                    data = SSYalreadyCompletedRepository.ListAll(d => d.SIId == SIId && d.IsSystemWorking == IsSystemWorking && d.ProjectId == ProjectId);
                }
                int serialNumber = 1;
                if (data.Count > 0)
                {
                    projects = data.Select(g => new SIWiseProject
                    {
                        Id = 0,
                        SNO = serialNumber++,
                        ProjectId = (long)g.ProjectId,
                        ProjectFormId = g.Id,
                        ProjectName = projectList.Where(s => s.Id == ProjectId).FirstOrDefault().ProjectName,
                        InspectionDate = (DateTime)g.InspectionDate,
                        DueDate = g.InspectionDate.Value.AddDays(+15), // Handle nullable DateTime
                        DuedateStatus = g.InspectionDate.HasValue ? CalculateDueDateStatus(g.InspectionDate.Value) : "Unknown",
                        WorkingStatus = g.Status
                    }).ToList();
                }
            }
            else if (ProjectId == 0)
            {

                int serialNumber = 0;
                List<SIWiseProject> combinedList = new List<SIWiseProject>();
                //-------------------JJM------------------------------------
                List<TblJJMalreadyCompleted> jjmDataList = new();
                if (DistrictId != 0)
                {
                    jjmDataList = JJMalreadyCompletedRepository.ListAll(d => d.DistrictId == DistrictId && d.SIId == SIId && d.IsSystemWorking == IsSystemWorking);
                }
                else
                {
                    jjmDataList = JJMalreadyCompletedRepository.ListAll(d => d.SIId == SIId && d.IsSystemWorking == IsSystemWorking);
                }
                serialNumber = 1;
                if (jjmDataList.Count > 0)
                {
                    projects = jjmDataList.Select(g => new SIWiseProject
                    {
                        Id = 0,
                        SNO = serialNumber++,
                        ProjectId = (long)g.ProjectId,
                        ProjectFormId = g.Id,
                        ProjectName = projectList.Where(s => s.Id == g.ProjectId).FirstOrDefault().ProjectName,
                        InspectionDate = (DateTime)g.InspectionDate,
                        DueDate = g.InspectionDate.Value.AddDays(+15), // Handle nullable DateTime
                        DuedateStatus = g.InspectionDate.HasValue ? CalculateDueDateStatus(g.InspectionDate.Value) : "Unknown",
                        WorkingStatus = g.Status
                    }).ToList();
                    combinedList = combinedList.Concat(projects).ToList();
                }
                //------------------------OTJJM---------------------
                List<TblOtherThanJJMalreadyCompleted> otjjmData = new();
                if (DistrictId != 0)
                {
                    otjjmData = OTJJMalreadyCompletedRepository.ListAll(d => d.DistrictId == DistrictId && d.SIId == SIId && d.IsSystemWorking == IsSystemWorking);
                }
                else
                {
                    otjjmData = OTJJMalreadyCompletedRepository.ListAll(d => d.SIId == SIId && d.IsSystemWorking == IsSystemWorking);
                }
                serialNumber = 1;
                if (otjjmData.Count > 0)
                {
                    projects = (otjjmData.Select(g => new SIWiseProject
                    {
                        Id = 0,
                        SNO = serialNumber++,
                        ProjectId = (long)g.ProjectId,
                        ProjectFormId = g.Id,
                        ProjectName = projectList.Where(s => s.Id == g.ProjectId).FirstOrDefault().ProjectName,
                        InspectionDate = (DateTime)g.InspectionDate,
                        DueDate = g.InspectionDate.Value.AddDays(+15), // Handle nullable DateTime
                        DuedateStatus = g.InspectionDate.HasValue ? CalculateDueDateStatus(g.InspectionDate.Value) : "Unknown",
                        WorkingStatus = g.Status
                    }).ToList());
                    combinedList = combinedList.Concat(projects).ToList();
                }
                //---------------------SSY--------------------------
                List<TblSSYalreadyCompleted> ssyData = new();
                if (DistrictId != 0)
                {
                    ssyData = SSYalreadyCompletedRepository.ListAll(d => d.DistrictId == DistrictId && d.SIId == SIId && d.IsSystemWorking == IsSystemWorking);
                }
                else
                {
                    ssyData = SSYalreadyCompletedRepository.ListAll(d => d.SIId == SIId && d.IsSystemWorking == IsSystemWorking);
                }
                serialNumber = 1;
                if (ssyData.Count > 0)
                {
                    projects = ssyData.Select(g => new SIWiseProject
                    {
                        Id = 0,
                        SNO = serialNumber++,
                        ProjectId = (long)g.ProjectId,
                        ProjectFormId = g.Id,
                        ProjectName = projectList.Where(s => s.Id == g.ProjectId).FirstOrDefault().ProjectName,
                        InspectionDate = (DateTime)g.InspectionDate,
                        DueDate = g.InspectionDate.Value.AddDays(+15), // Handle nullable DateTime
                        DuedateStatus = g.InspectionDate.HasValue ? CalculateDueDateStatus(g.InspectionDate.Value) : "Unknown",
                        WorkingStatus = g.Status
                    }).ToList();
                    combinedList = combinedList.Concat(projects).ToList();
                }
                //-----------------------RVEDDG---------------------------
                List<TblRVEDDGMonitoringAlreadyCompleted> rvddgData = new();
                if (DistrictId != 0)
                {
                    rvddgData = RVEDDGalreadyCompletedRepository.ListAll(d => d.DistrictId == DistrictId && d.SIId == SIId && d.IsSystemWorking == IsSystemWorking);
                }
                else
                {
                    rvddgData = RVEDDGalreadyCompletedRepository.ListAll(d => d.SIId == SIId && d.IsSystemWorking == IsSystemWorking);
                }
                serialNumber = 1;
                if (rvddgData.Count > 0)
                {
                    projects = rvddgData.Select(g => new SIWiseProject
                    {
                        Id = 0,
                        SNO = serialNumber++,
                        ProjectId = (long)g.ProjectId,
                        ProjectFormId = g.Id,
                        ProjectName = projectList.Where(s => s.Id == g.ProjectId).FirstOrDefault().ProjectName,
                        InspectionDate = (DateTime)g.InspectionDate,
                        DueDate = g.InspectionDate.Value.AddDays(+15), // Handle nullable DateTime
                        DuedateStatus = g.InspectionDate.HasValue ? CalculateDueDateStatus(g.InspectionDate.Value) : "Unknown",
                        WorkingStatus = g.Status
                    }).ToList();
                    combinedList = combinedList.Concat(projects).ToList();
                }
                //------------------OTRVEDDG-------------------------------
                List<TblOtherThanRVEDDGMonitoringAlreadyCompleted> otrvddgDataList = new();
                if (DistrictId != 0)
                {
                    otrvddgDataList = OTRVEDDGalreadyCompletedRepository.ListAll(d => d.DistrictId == DistrictId && d.SIId == SIId && d.IsSystemWorking == IsSystemWorking);
                }
                else
                {
                    otrvddgDataList = OTRVEDDGalreadyCompletedRepository.ListAll(d => d.SIId == SIId && d.IsSystemWorking == IsSystemWorking);
                }
                serialNumber = 1;
                if (otrvddgDataList.Count > 0)
                {
                    projects = otrvddgDataList.Select(g => new SIWiseProject
                    {
                        Id = 0,
                        SNO = serialNumber++,
                        ProjectId = (long)g.ProjectId,
                        ProjectFormId = g.Id,
                        ProjectName = projectList.Where(s => s.Id == g.ProjectId).FirstOrDefault().ProjectName,
                        InspectionDate = (DateTime)g.InspectionDate,
                        DueDate = g.InspectionDate.Value.AddDays(+15), // Handle nullable DateTime
                        DuedateStatus = g.InspectionDate.HasValue ? CalculateDueDateStatus(g.InspectionDate.Value) : "Unknown",
                        WorkingStatus = g.Status
                    }).ToList();
                    combinedList = combinedList.Concat(projects).ToList();
                }
                //------------------On Grid Power Plant-------------------------------
                List<TblOnGridPowerPlantAlreadyCompleted> onGridDataList = new();
                if (DistrictId != 0)
                {
                    onGridDataList = OGPPalreadyCompletedRepository.ListAll(d => d.DistrictId == DistrictId && d.SIId == SIId && d.IsSystemWorking == IsSystemWorking);
                }
                else
                {
                    onGridDataList = OGPPalreadyCompletedRepository.ListAll(d => d.SIId == SIId && d.IsSystemWorking == IsSystemWorking);
                }
                serialNumber = 1;
                if (onGridDataList.Count > 0)
                {
                    projects = onGridDataList.Select(g => new SIWiseProject
                    {
                        Id = 0,
                        SNO = serialNumber++,
                        ProjectId = (long)g.ProjectId,
                        ProjectFormId = g.Id,
                        ProjectName = projectList.Where(s => s.Id == g.ProjectId).FirstOrDefault().ProjectName,
                        InspectionDate = (DateTime)g.InspectionDate,
                        DueDate = g.InspectionDate.Value.AddDays(+15), // Handle nullable DateTime
                        DuedateStatus = g.InspectionDate.HasValue ? CalculateDueDateStatus(g.InspectionDate.Value) : "Unknown",
                        WorkingStatus = g.Status
                    }).ToList();
                    combinedList = combinedList.Concat(projects).ToList();
                }

                //-------------------------HighMast-------------------
                List<TblHighMastAlreadyCompleted> hmData = new();
                if (DistrictId != 0)
                {
                    hmData = HMalreadyCompletedRepository.ListAll(d => d.DistrictId == DistrictId && d.SIId == SIId && d.IsSystemWorking == IsSystemWorking);
                }
                else
                {
                    hmData = HMalreadyCompletedRepository.ListAll(d => d.SIId == SIId && d.IsSystemWorking == IsSystemWorking);
                }
                serialNumber = 1;
                if (hmData.Count > 0)
                {
                    projects = hmData.Select(g => new SIWiseProject
                    {
                        Id = 0,
                        SNO = serialNumber++,
                        ProjectId = (long)g.ProjectId,
                        ProjectFormId = g.Id,
                        ProjectName = projectList.Where(s => s.Id == g.ProjectId).FirstOrDefault().ProjectName,
                        InspectionDate = (DateTime)g.InspectionDate,
                        DueDate = g.InspectionDate.Value.AddDays(+15), // Handle nullable DateTime
                        DuedateStatus = g.InspectionDate.HasValue ? CalculateDueDateStatus(g.InspectionDate.Value) : "Unknown",
                        WorkingStatus = g.Status
                    }).ToList();
                    combinedList = combinedList.Concat(projects).ToList();
                }
                //--------------------MiniMast-------------------------
                List<TblMiniMastAlreadyCompleted> mmData = new();
                if (DistrictId != 0)
                {
                    mmData = MMalreadyCompletedRepository.ListAll(d => d.DistrictId == DistrictId && d.SIId == SIId && d.IsSystemWorking == IsSystemWorking);
                }
                else
                {
                    mmData = MMalreadyCompletedRepository.ListAll(d => d.SIId == SIId && d.IsSystemWorking == IsSystemWorking);
                }
                serialNumber = 1;
                if (mmData.Count > 0)
                {
                    projects = mmData.Select(g => new SIWiseProject
                    {
                        Id = 0,
                        SNO = serialNumber++,
                        ProjectId = (long)g.ProjectId,
                        ProjectFormId = g.Id,
                        ProjectName = projectList.Where(s => s.Id == g.ProjectId).FirstOrDefault().ProjectName,
                        InspectionDate = (DateTime)g.InspectionDate,
                        DueDate = g.InspectionDate.Value.AddDays(+15), // Handle nullable DateTime
                        DuedateStatus = g.InspectionDate.HasValue ? CalculateDueDateStatus(g.InspectionDate.Value) : "Unknown",
                        WorkingStatus = g.Status
                    }).ToList();
                    combinedList = combinedList.Concat(projects).ToList();
                }
                // Assign serial numbers
                serialNumber = 1;
                foreach (var project in combinedList)
                {
                    project.SNO = serialNumber++;
                }

                projects = combinedList;
            }

            return projects;
        }
        private static string CalculateDueDateStatus(DateTime InspectionDate)
        {
            TimeSpan difference = DateTime.Today - InspectionDate.Date;
            int daysDifference = difference.Days;

            if (daysDifference < 7)
            {
                return "Blue";
            }
            else if (daysDifference >= 7 && daysDifference <= 15)
            {
                return "Orange";
            }
            else
            {
                return "Red";
            }
        }

        public List<DistrictWiseProjectModel> DistrictWiseFilteredProjectList(long DistrictId, long ProjectId, DateTime startDate, DateTime endDate, string ReportType)
        {
            List<DistrictWiseProjectModel> projects = new();
            var projectList = projectRepository.ListAll();

            if (ReportType == "InProgress")
            {
                if (ProjectId != 10)
                {
                    List<TblInspectionInProgress> data = new();
                    if (DistrictId != 0)
                    {
                        data = inspectIPepository.ListAll(d => d.DistrictId == DistrictId && d.ProjectId == ProjectId && d.InspectedOn >= startDate && d.InspectedOn <= endDate);
                    }
                    else
                    {
                        data = inspectIPepository.ListAll(d => d.ProjectId == ProjectId && d.InspectedOn >= startDate && d.InspectedOn <= endDate);
                    }
                    int serialNumber = 1;
                    if (data.Count > 0)
                    {
                        //projects = data.Select(d => new SIWiseProject { Id = d.Id, }).ToList();
                        projects = data.Select(p => new DistrictWiseProjectModel
                        {
                            Id = p.Id,
                            SNO = serialNumber++,
                            ProjectId = (long)p.ProjectId,
                            ProjectName = projectList.Where(p => p.Id == ProjectId).FirstOrDefault().ProjectName,
                            InspectedBy = p.UpdatedBy,
                            InspectionDate = p.UpdatedOn
                        }).ToList();

                    }
                }
                else
                {
                    List<TblSSYInspectionInProgress> data = new();
                    if (DistrictId != 0)
                    {
                        data = ssyInspectIPepository.ListAll(d => d.DistrictId == DistrictId && d.InspectedOn >= startDate && d.InspectedOn <= endDate);
                    }
                    else
                    {
                        data = ssyInspectIPepository.ListAll(d => d.InspectedOn >= startDate && d.InspectedOn <= endDate);
                    }
                    int serialNumber = 1;
                    if (data.Count > 0)
                    {
                        //projects = data.Select(d => new SIWiseProject { Id = d.Id, }).ToList();
                        projects = data.Select(p => new DistrictWiseProjectModel
                        {
                            Id = p.Id,
                            SNO = serialNumber++,
                            ProjectId = (long)p.ProjectId,
                            ProjectName = projectList.Where(p => p.Id == ProjectId).FirstOrDefault().ProjectName,
                            InspectedBy = p.UpdatedBy,
                            InspectionDate = p.UpdatedOn
                        }).ToList();

                    }
                }
            }
            else
            {

                //Bio Gas
                if (ProjectId == 5 || ProjectId == 24)
                {
                    List<TblBiogasAlreadyCompleted> data = new();
                    if (DistrictId != 0)
                    {
                        data = bioGasalreadyCompletedRepository.ListAll(d => d.DistrictId == DistrictId && d.InspectionDate >= startDate && d.InspectionDate <= endDate);
                    }
                    else
                    {
                        data = bioGasalreadyCompletedRepository.ListAll(d => d.InspectionDate >= startDate && d.InspectionDate <= endDate);
                    }
                    int serialNumber = 1;
                    if (data.Count > 0)
                    {
                        //projects = data.Select(d => new SIWiseProject { Id = d.Id, }).ToList();
                        projects = data.Select(p => new DistrictWiseProjectModel
                        {
                            Id = p.Id,
                            SNO = serialNumber++,
                            ProjectId = (long)p.ProjectId,
                            ProjectName = projectList.Where(p => p.Id == ProjectId).FirstOrDefault().ProjectName,
                            InspectedBy = p.UpdatedBy,
                            InspectionDate = p.InspectionDate
                        }).ToList();

                    }
                }
                //JJM
                else if (ProjectId == 7)
                {
                    List<TblJJMalreadyCompleted> data = new();
                    if (DistrictId != 0)
                    {
                        data = JJMalreadyCompletedRepository.ListAll(d => d.DistrictId == DistrictId && d.InspectionDate >= startDate && d.InspectionDate <= endDate);
                    }
                    else
                    {
                        data = JJMalreadyCompletedRepository.ListAll(d => d.InspectionDate >= startDate && d.InspectionDate <= endDate);
                    }
                    int serialNumber = 1;
                    if (data.Count > 0)
                    {
                        //projects = data.Select(d => new SIWiseProject { Id = d.Id, }).ToList();
                        projects = data.Select(p => new DistrictWiseProjectModel
                        {
                            Id = p.Id,
                            SNO = serialNumber++,
                            ProjectId = (long)p.ProjectId,
                            ProjectName = projectList.Where(p => p.Id == ProjectId).FirstOrDefault().ProjectName,
                            InspectedBy = p.UpdatedBy,
                            InspectionDate = p.InspectionDate
                        }).ToList();

                    }
                }
                //OTher Than JJM
                else if (ProjectId == 8)
                {
                    List<TblOtherThanJJMalreadyCompleted> data = new();
                    if (DistrictId != 0)
                    {
                        data = OTJJMalreadyCompletedRepository.ListAll(d => d.DistrictId == DistrictId && d.InspectionDate >= startDate && d.InspectionDate <= endDate);
                    }
                    else
                    {
                        data = OTJJMalreadyCompletedRepository.ListAll(d => d.InspectionDate >= startDate && d.InspectionDate <= endDate);
                    }
                    int serialNumber = 1;
                    if (data.Count > 0)
                    {
                        projects = data.Select(p => new DistrictWiseProjectModel
                        {
                            Id = p.Id,
                            SNO = serialNumber++,
                            ProjectId = (long)p.ProjectId,
                            ProjectName = projectList.Where(p => p.Id == ProjectId).FirstOrDefault().ProjectName,
                            InspectedBy = p.UpdatedBy,
                            InspectionDate = p.InspectionDate
                        }).ToList();
                    }
                }
                //Solar RO
                else if (ProjectId == 9)
                {
                    //Solar RO
                }
                //SSY
                else if (ProjectId == 10)
                {
                    List<TblSSYalreadyCompleted> data = new();
                    if (DistrictId != 0)
                    {
                        data = SSYalreadyCompletedRepository.ListAll(d => d.DistrictId == DistrictId && d.InspectionDate >= startDate && d.InspectionDate <= endDate);
                    }
                    else
                    {
                        data = SSYalreadyCompletedRepository.ListAll(d => d.InspectionDate >= startDate && d.InspectionDate <= endDate);
                    }
                    int serialNumber = 1;
                    if (data.Count > 0)
                    {
                        projects = data.Select(p => new DistrictWiseProjectModel
                        {
                            Id = p.Id,
                            SNO = serialNumber++,
                            ProjectId = (long)p.ProjectId,
                            ProjectName = projectList.Where(p => p.Id == ProjectId).FirstOrDefault().ProjectName,
                            InspectedBy = p.UpdatedBy,
                            InspectionDate = p.InspectionDate
                        }).ToList();
                    }
                }
                //Other Solar Pump
                else if (ProjectId == 11)
                {
                    //Other solar Pump
                }
                //CM Gaon Ganga Yojna
                else if (ProjectId == 12)
                {
                    //CM GGY
                    List<TblCMGaonGangaYojnaAlreadyCompleted> data = new();
                    if (DistrictId != 0)
                    {
                        data = CMalreadyCompletedRepository.ListAll(d => d.DistrictId == DistrictId && d.InspectionDate >= startDate && d.InspectionDate <= endDate);
                    }
                    else
                    {
                        data = CMalreadyCompletedRepository.ListAll(d => d.InspectionDate >= startDate && d.InspectionDate <= endDate);
                    }
                    int serialNumber = 1;
                    if (data.Count > 0)
                    {
                        projects = data.Select(p => new DistrictWiseProjectModel
                        {
                            Id = p.Id,
                            SNO = serialNumber++,
                            ProjectId = (long)p.ProjectId,
                            ProjectName = projectList.Where(p => p.Id == ProjectId).FirstOrDefault().ProjectName,
                            InspectedBy = p.UpdatedBy,
                            InspectionDate = p.InspectionDate
                        }).ToList();
                    }
                }
                //Community Irrigation
                else if (ProjectId == 13)
                {
                    //Community II
                    List<TblCommunityIrrigationAlreadyCompleted> data = new();
                    if (DistrictId != 0)
                    {
                        data = CIalreadyCompletedRepository.ListAll(d => d.DistrictId == DistrictId && d.InspectionDate >= startDate && d.InspectionDate <= endDate);
                    }
                    else
                    {
                        data = CIalreadyCompletedRepository.ListAll(d => d.InspectionDate >= startDate && d.InspectionDate <= endDate);
                    }
                    int serialNumber = 1;
                    if (data.Count > 0)
                    {
                        projects = data.Select(p => new DistrictWiseProjectModel
                        {
                            Id = p.Id,
                            SNO = serialNumber++,
                            ProjectId = (long)p.ProjectId,
                            ProjectName = projectList.Where(p => p.Id == ProjectId).FirstOrDefault().ProjectName,
                            InspectedBy = p.UpdatedBy,
                            InspectionDate = p.InspectionDate
                        }).ToList();
                    }
                }
                //RVE DDG Monitoring
                else if (ProjectId == 14)
                {
                    List<TblRVEDDGMonitoringAlreadyCompleted> data = new();
                    if (DistrictId != 0)
                    {
                        data = RVEDDGalreadyCompletedRepository.ListAll(d => d.DistrictId == DistrictId && d.InspectionDate >= startDate && d.InspectionDate <= endDate);
                    }
                    else
                    {
                        data = RVEDDGalreadyCompletedRepository.ListAll(d => d.InspectionDate >= startDate && d.InspectionDate <= endDate);
                    }
                    int serialNumber = 1;
                    if (data.Count > 0)
                    {
                        projects = data.Select(p => new DistrictWiseProjectModel
                        {
                            Id = p.Id,
                            SNO = serialNumber++,
                            ProjectId = (long)p.ProjectId,
                            ProjectName = projectList.Where(p => p.Id == ProjectId).FirstOrDefault().ProjectName,
                            InspectedBy = p.UpdatedBy
                        }).ToList();
                    }
                }
                //Other Than RVE DDG Monitoring
                else if (ProjectId == 15)
                {
                    List<TblOtherThanRVEDDGMonitoringAlreadyCompleted> data = new();
                    if (DistrictId != 0)
                    {
                        data = OTRVEDDGalreadyCompletedRepository.ListAll(d => d.DistrictId == DistrictId && d.InspectionDate >= startDate && d.InspectionDate <= endDate);
                    }
                    else
                    {
                        data = OTRVEDDGalreadyCompletedRepository.ListAll(d => d.InspectionDate >= startDate && d.InspectionDate <= endDate);
                    }
                    int serialNumber = 1;
                    if (data.Count > 0)
                    {
                        projects = data.Select(p => new DistrictWiseProjectModel
                        {
                            Id = p.Id,
                            SNO = serialNumber++,
                            ProjectId = (long)p.ProjectId,
                            ProjectName = projectList.Where(p => p.Id == ProjectId).FirstOrDefault().ProjectName,
                            InspectedBy = p.UpdatedBy
                        }).ToList();
                    }
                }
                //On grid Power Plant
                else if (ProjectId == 16)
                {
                    List<TblOnGridPowerPlantAlreadyCompleted> data = new();
                    if (DistrictId != 0)
                    {
                        data = OGPPalreadyCompletedRepository.ListAll(d => d.DistrictId == DistrictId && d.InspectionDate >= startDate && d.InspectionDate <= endDate);
                    }
                    else
                    {
                        data = OGPPalreadyCompletedRepository.ListAll(d => d.InspectionDate >= startDate && d.InspectionDate <= endDate);
                    }
                    int serialNumber = 1;
                    if (data.Count > 0)
                    {
                        projects = data.Select(p => new DistrictWiseProjectModel
                        {
                            Id = p.Id,
                            SNO = serialNumber++,
                            ProjectId = (long)p.ProjectId,
                            ProjectName = projectList.Where(p => p.Id == ProjectId).FirstOrDefault().ProjectName,
                            InspectedBy = p.UpdatedBy
                        }).ToList();
                    }
                }
                //High Mast
                else if (ProjectId == 17)
                {
                    List<TblHighMastAlreadyCompleted> data = new();
                    if (DistrictId != 0)
                    {
                        data = HMalreadyCompletedRepository.ListAll(d => d.DistrictId == DistrictId && d.InspectionDate >= startDate && d.InspectionDate <= endDate);
                    }
                    else
                    {
                        data = HMalreadyCompletedRepository.ListAll(d => d.InspectionDate >= startDate && d.InspectionDate <= endDate);
                    }
                    int serialNumber = 1;
                    if (data.Count > 0)
                    {
                        projects = data.Select(p => new DistrictWiseProjectModel
                        {
                            Id = p.Id,
                            SNO = serialNumber++,
                            ProjectId = (long)p.ProjectId,
                            ProjectName = projectList.Where(p => p.Id == ProjectId).FirstOrDefault().ProjectName,
                            InspectedBy = p.UpdatedBy
                        }).ToList();
                    }
                }
                //Solar Mini Mast
                else if (ProjectId == 18)
                {
                    List<TblMiniMastAlreadyCompleted> data = new();
                    if (DistrictId != 0)
                    {
                        data = MMalreadyCompletedRepository.ListAll(d => d.DistrictId == DistrictId && d.InspectionDate >= startDate && d.InspectionDate <= endDate);
                    }
                    else
                    {
                        data = MMalreadyCompletedRepository.ListAll(d => d.InspectionDate >= startDate && d.InspectionDate <= endDate);
                    }
                    int serialNumber = 1;
                    if (data.Count > 0)
                    {
                        projects = data.Select(p => new DistrictWiseProjectModel
                        {
                            Id = p.Id,
                            SNO = serialNumber++,
                            ProjectId = (long)p.ProjectId,
                            ProjectName = projectList.Where(p => p.Id == ProjectId).FirstOrDefault().ProjectName,
                            InspectedBy = p.UpdatedBy
                        }).ToList();
                    }
                }
                //Street Light
                else if (ProjectId == 19)
                {
                    //Street Light
                }

                else if (ProjectId == 20)
                {
                    //
                }
                else if (ProjectId == 21)
                {
                    List<TblSSYalreadyCompleted> data = new();
                    if (DistrictId != 0)
                    {
                        data = SSYalreadyCompletedRepository.ListAll(d => d.DistrictId == DistrictId && d.InspectionDate >= startDate && d.InspectionDate <= endDate);
                    }
                    else
                    {
                        data = SSYalreadyCompletedRepository.ListAll(d => d.InspectionDate >= startDate && d.InspectionDate <= endDate);
                    }
                    int serialNumber = 1;
                    if (data.Count > 0)
                    {
                        projects = data.Select(p => new DistrictWiseProjectModel
                        {
                            Id = p.Id,
                            SNO = serialNumber++,
                            ProjectId = (long)p.ProjectId,
                            ProjectName = projectList.Where(p => p.Id == ProjectId).FirstOrDefault().ProjectName,
                            InspectedBy = p.UpdatedBy
                        }).ToList();
                    }
                }
                else if (ProjectId == 22)
                {
                    List<TblSSYalreadyCompleted> data = new();
                    if (DistrictId != 0)
                    {
                        data = SSYalreadyCompletedRepository.ListAll(d => d.DistrictId == DistrictId && d.InspectionDate >= startDate && d.InspectionDate <= endDate);
                    }
                    else
                    {
                        data = SSYalreadyCompletedRepository.ListAll(d => d.InspectionDate >= startDate && d.InspectionDate <= endDate);
                    }
                    int serialNumber = 1;
                    if (data.Count > 0)
                    {
                        projects = data.Select(p => new DistrictWiseProjectModel
                        {
                            Id = p.Id,
                            SNO = serialNumber++,
                            ProjectId = (long)p.ProjectId,
                            ProjectName = projectList.Where(p => p.Id == ProjectId).FirstOrDefault().ProjectName,
                            InspectedBy = p.UpdatedBy
                        }).ToList();
                    }
                }
                else if (ProjectId == 23)
                {
                    List<TblSSYalreadyCompleted> data = new();
                    if (DistrictId != 0)
                    {
                        data = SSYalreadyCompletedRepository.ListAll(d => d.DistrictId == DistrictId && d.InspectionDate >= startDate && d.InspectionDate <= endDate);
                    }
                    else
                    {
                        data = SSYalreadyCompletedRepository.ListAll(d => d.InspectionDate >= startDate && d.InspectionDate <= endDate);
                    }
                    int serialNumber = 1;
                    if (data.Count > 0)
                    {
                        projects = data.Select(p => new DistrictWiseProjectModel
                        {
                            Id = p.Id,
                            SNO = serialNumber++,
                            ProjectId = (long)p.ProjectId,
                            ProjectName = projectList.Where(p => p.Id == ProjectId).FirstOrDefault().ProjectName,
                            InspectedBy = p.UpdatedBy
                        }).ToList();
                    }
                }
            }

            return projects;
        }

        public List<DistrictWiseProjectModel> DistrictWiseProjectList(long DistrictId, long ProjectId, string ReportType)
        {
            List<DistrictWiseProjectModel> projects = new();
            var projectList = projectRepository.ListAll();
            if (ReportType == "InProgress")
            {
                if (ProjectId != 10)
                {
                    List<TblInspectionInProgress> data = new();
                    if (DistrictId != 0)
                    {
                        data = inspectIPepository.ListAll(d => d.DistrictId == DistrictId && d.ProjectId == ProjectId);
                    }
                    else
                    {
                        //data = inspectIPepository.ListAll(d => d.IsSystemWorking == false);
                    }
                    int serialNumber = 1;
                    if (data.Count > 0)
                    {
                        //projects = data.Select(d => new SIWiseProject { Id = d.Id, }).ToList();
                        projects = data.Select(p => new DistrictWiseProjectModel
                        {
                            Id = p.Id,
                            SNO = serialNumber++,
                            ProjectId = (long)p.ProjectId,
                            ProjectName = projectList.Where(p => p.Id == ProjectId).FirstOrDefault().ProjectName,
                            InspectedBy = p.UpdatedBy,
                            InspectionDate = p.UpdatedOn
                        }).ToList();
                    }
                }
                else
                {
                    List<TblSSYInspectionInProgress> data = new();
                    if (DistrictId != 0)
                    {
                        data = ssyInspectIPepository.ListAll(d => d.DistrictId == DistrictId);
                    }
                    else
                    {
                        //data = inspectIPepository.ListAll(d => d.IsSystemWorking == false);
                    }
                    int serialNumber = 1;
                    if (data.Count > 0)
                    {
                        //projects = data.Select(d => new SIWiseProject { Id = d.Id, }).ToList();
                        projects = data.Select(p => new DistrictWiseProjectModel
                        {
                            Id = p.Id,
                            SNO = serialNumber++,
                            ProjectId = (long)p.ProjectId,
                            ProjectName = projectList.Where(p => p.Id == ProjectId).FirstOrDefault().ProjectName,
                            InspectedBy = p.UpdatedBy,
                            InspectionDate = p.UpdatedOn
                        }).ToList();
                    }
                }
            }
            else
            {

                //Bio Gas
                if (ProjectId == 5 || ProjectId == 24)
                {
                    List<TblBiogasAlreadyCompleted> data = new();
                    if (DistrictId != 0)
                    {
                        data = bioGasalreadyCompletedRepository.ListAll(d => d.DistrictId == DistrictId);
                    }
                    else
                    {
                        data = bioGasalreadyCompletedRepository.ListAll(d => d.IsSystemWorking == false);
                    }
                    int serialNumber = 1;
                    if (data.Count > 0)
                    {
                        //projects = data.Select(d => new SIWiseProject { Id = d.Id, }).ToList();
                        projects = data.Select(p => new DistrictWiseProjectModel
                        {
                            Id = p.Id,
                            SNO = serialNumber++,
                            ProjectId = (long)p.ProjectId,
                            ProjectName = projectList.Where(p => p.Id == ProjectId).FirstOrDefault().ProjectName,
                            InspectedBy = p.UpdatedBy,
                            InspectionDate = p.InspectionDate
                        }).ToList();

                    }
                }
                //JJM
                else if (ProjectId == 7)
                {
                    List<TblJJMalreadyCompleted> data = new();
                    if (DistrictId != 0)
                    {
                        data = JJMalreadyCompletedRepository.ListAll(d => d.DistrictId == DistrictId);
                    }
                    else
                    {
                        data = JJMalreadyCompletedRepository.ListAll(d => d.IsSystemWorking == false);
                    }
                    int serialNumber = 1;
                    if (data.Count > 0)
                    {
                        //projects = data.Select(d => new SIWiseProject { Id = d.Id, }).ToList();
                        projects = data.Select(p => new DistrictWiseProjectModel
                        {
                            Id = p.Id,
                            SNO = serialNumber++,
                            ProjectId = (long)p.ProjectId,
                            ProjectName = projectList.Where(p => p.Id == ProjectId).FirstOrDefault().ProjectName,
                            InspectedBy = p.UpdatedBy,
                            InspectionDate = p.InspectionDate
                        }).ToList();

                    }
                }
                //Other Than JJM
                else if (ProjectId == 8)
                {
                    List<TblOtherThanJJMalreadyCompleted> data = new();
                    if (DistrictId != 0)
                    {
                        data = OTJJMalreadyCompletedRepository.ListAll(d => d.DistrictId == DistrictId);
                    }
                    else
                    {
                        data = OTJJMalreadyCompletedRepository.ListAll(d => d.IsSystemWorking == false);
                    }
                    int serialNumber = 1;
                    if (data.Count > 0)
                    {
                        projects = data.Select(p => new DistrictWiseProjectModel
                        {
                            Id = p.Id,
                            SNO = serialNumber++,
                            ProjectId = (long)p.ProjectId,
                            ProjectName = projectList.Where(p => p.Id == ProjectId).FirstOrDefault().ProjectName,
                            InspectedBy = p.UpdatedBy,
                            InspectionDate = p.InspectionDate
                        }).ToList();
                    }
                }
                //Solar RO
                else if (ProjectId == 9)
                {
                    //Solar RO
                }
                //SSY 
                else if (ProjectId == 10)
                {
                    List<TblSSYalreadyCompleted> data = new();
                    if (DistrictId != 0)
                    {
                        data = SSYalreadyCompletedRepository.ListAll(d => d.DistrictId == DistrictId);
                    }
                    else
                    {
                        data = SSYalreadyCompletedRepository.ListAll(d => d.IsSystemWorking == false);
                    }
                    int serialNumber = 1;
                    if (data.Count > 0)
                    {
                        projects = data.Select(p => new DistrictWiseProjectModel
                        {
                            Id = p.Id,
                            SNO = serialNumber++,
                            ProjectId = (long)p.ProjectId,
                            ProjectName = projectList.Where(p => p.Id == ProjectId).FirstOrDefault().ProjectName,
                            InspectedBy = p.UpdatedBy,
                            InspectionDate = p.InspectionDate
                        }).ToList();
                    }
                }
                //Other Solar Pump
                else if (ProjectId == 11)
                {
                    //Other solar Pump
                }
                //CM Gaon Ganga Yojana
                else if (ProjectId == 12)
                {
                    //CM GGY
                    List<TblCMGaonGangaYojnaAlreadyCompleted> data = new();
                    if (DistrictId != 0)
                    {
                        data = CMalreadyCompletedRepository.ListAll(d => d.DistrictId == DistrictId);
                    }
                    else
                    {
                        data = CMalreadyCompletedRepository.ListAll(d => d.IsSystemWorking == false);
                    }
                    int serialNumber = 1;
                    if (data.Count > 0)
                    {
                        projects = data.Select(p => new DistrictWiseProjectModel
                        {
                            Id = p.Id,
                            SNO = serialNumber++,
                            ProjectId = (long)p.ProjectId,
                            ProjectName = projectList.Where(p => p.Id == ProjectId).FirstOrDefault().ProjectName,
                            InspectedBy = p.UpdatedBy,
                            InspectionDate = p.UpdatedOn
                        }).ToList();
                    }
                }
                //Community Irrigation
                else if (ProjectId == 13)
                {
                    //Community II
                    List<TblCommunityIrrigationAlreadyCompleted> data = new();
                    if (DistrictId != 0)
                    {
                        data = CIalreadyCompletedRepository.ListAll(d => d.DistrictId == DistrictId);
                    }
                    else
                    {
                        data = CIalreadyCompletedRepository.ListAll(d => d.IsSystemWorking == false);
                    }
                    int serialNumber = 1;
                    if (data.Count > 0)
                    {
                        projects = data.Select(p => new DistrictWiseProjectModel
                        {
                            Id = p.Id,
                            SNO = serialNumber++,
                            ProjectId = (long)p.ProjectId,
                            ProjectName = projectList.Where(p => p.Id == ProjectId).FirstOrDefault().ProjectName,
                            InspectedBy = p.UpdatedBy,
                            InspectionDate = p.UpdatedOn
                        }).ToList();
                    }
                }
                //RVE DDG Monitoring
                else if (ProjectId == 14)
                {
                    List<TblRVEDDGMonitoringAlreadyCompleted> data = new();
                    if (DistrictId != 0)
                    {
                        data = RVEDDGalreadyCompletedRepository.ListAll(d => d.DistrictId == DistrictId);
                    }
                    else
                    {
                        data = RVEDDGalreadyCompletedRepository.ListAll(d => d.IsSystemWorking == false);
                    }
                    int serialNumber = 1;
                    if (data.Count > 0)
                    {
                        projects = data.Select(p => new DistrictWiseProjectModel
                        {
                            Id = p.Id,
                            SNO = serialNumber++,
                            ProjectId = (long)p.ProjectId,
                            ProjectName = projectList.Where(p => p.Id == ProjectId).FirstOrDefault().ProjectName,
                            InspectedBy = p.UpdatedBy,
                            InspectionDate = p.InspectionDate
                        }).ToList();
                    }
                }
                //Other Than RVE DDG
                else if (ProjectId == 15)
                {
                    List<TblOtherThanRVEDDGMonitoringAlreadyCompleted> data = new();
                    if (DistrictId != 0)
                    {
                        data = OTRVEDDGalreadyCompletedRepository.ListAll(d => d.DistrictId == DistrictId);
                    }
                    else
                    {
                        data = OTRVEDDGalreadyCompletedRepository.ListAll(d => d.IsSystemWorking == false);
                    }
                    int serialNumber = 1;
                    if (data.Count > 0)
                    {
                        projects = data.Select(p => new DistrictWiseProjectModel
                        {
                            Id = p.Id,
                            SNO = serialNumber++,
                            ProjectId = (long)p.ProjectId,
                            ProjectName = projectList.Where(p => p.Id == ProjectId).FirstOrDefault().ProjectName,
                            InspectedBy = p.UpdatedBy,
                            InspectionDate = p.InspectionDate
                        }).ToList();
                    }
                }
                //On Grid Power Plant
                else if (ProjectId == 16)
                {
                    List<TblOnGridPowerPlantAlreadyCompleted> data = new();
                    if (DistrictId != 0)
                    {
                        data = OGPPalreadyCompletedRepository.ListAll(d => d.DistrictId == DistrictId);
                    }
                    else
                    {
                        data = OGPPalreadyCompletedRepository.ListAll(d => d.IsSystemWorking == false);
                    }
                    int serialNumber = 1;
                    if (data.Count > 0)
                    {
                        projects = data.Select(p => new DistrictWiseProjectModel
                        {
                            Id = p.Id,
                            SNO = serialNumber++,
                            ProjectId = (long)p.ProjectId,
                            ProjectName = projectList.Where(p => p.Id == ProjectId).FirstOrDefault().ProjectName,
                            InspectedBy = p.UpdatedBy,
                            InspectionDate = p.InspectionDate
                        }).ToList();
                    }
                }
                //High Mast
                else if (ProjectId == 17)
                {
                    List<TblHighMastAlreadyCompleted> data = new();
                    if (DistrictId != 0)
                    {
                        data = HMalreadyCompletedRepository.ListAll(d => d.DistrictId == DistrictId);
                    }
                    else
                    {
                        data = HMalreadyCompletedRepository.ListAll(d => d.IsSystemWorking == false);
                    }
                    int serialNumber = 1;
                    if (data.Count > 0)
                    {
                        projects = data.Select(p => new DistrictWiseProjectModel
                        {
                            Id = p.Id,
                            SNO = serialNumber++,
                            ProjectId = (long)p.ProjectId,
                            ProjectName = projectList.Where(p => p.Id == ProjectId).FirstOrDefault().ProjectName,
                            InspectedBy = p.UpdatedBy,
                            InspectionDate = p.InspectionDate
                        }).ToList();
                    }
                }
                //Solar Mini Mast
                else if (ProjectId == 18)
                {
                    List<TblMiniMastAlreadyCompleted> data = new();
                    if (DistrictId != 0)
                    {
                        data = MMalreadyCompletedRepository.ListAll(d => d.DistrictId == DistrictId);
                    }
                    else
                    {
                        data = MMalreadyCompletedRepository.ListAll(d => d.IsSystemWorking == false);
                    }
                    int serialNumber = 1;
                    if (data.Count > 0)
                    {
                        projects = data.Select(p => new DistrictWiseProjectModel
                        {
                            Id = p.Id,
                            SNO = serialNumber++,
                            ProjectId = (long)p.ProjectId,
                            ProjectName = projectList.Where(p => p.Id == ProjectId).FirstOrDefault().ProjectName,
                            InspectedBy = p.UpdatedBy,
                            InspectionDate = p.InspectionDate
                        }).ToList();
                    }
                }
                //Street Light
                else if (ProjectId == 19)
                {
                    //Street Light
                }

                else if (ProjectId == 20)
                {
                    //
                }

                else if (ProjectId == 21)
                {
                    List<TblSSYalreadyCompleted> data = new();
                    if (DistrictId != 0)
                    {
                        data = SSYalreadyCompletedRepository.ListAll(d => d.DistrictId == DistrictId);
                    }
                    else
                    {
                        data = SSYalreadyCompletedRepository.ListAll(d => d.IsSystemWorking == false);
                    }
                    int serialNumber = 1;
                    if (data.Count > 0)
                    {
                        projects = data.Select(p => new DistrictWiseProjectModel
                        {
                            Id = p.Id,
                            SNO = serialNumber++,
                            ProjectId = (long)p.ProjectId,
                            ProjectName = projectList.Where(p => p.Id == ProjectId).FirstOrDefault().ProjectName,
                            InspectedBy = p.UpdatedBy
                        }).ToList();
                    }
                }
                else if (ProjectId == 22)
                {
                    List<TblSSYalreadyCompleted> data = new();
                    if (DistrictId != 0)
                    {
                        data = SSYalreadyCompletedRepository.ListAll(d => d.DistrictId == DistrictId);
                    }
                    else
                    {
                        data = SSYalreadyCompletedRepository.ListAll(d => d.IsSystemWorking == false);
                    }
                    int serialNumber = 1;
                    if (data.Count > 0)
                    {
                        projects = data.Select(p => new DistrictWiseProjectModel
                        {
                            Id = p.Id,
                            SNO = serialNumber++,
                            ProjectId = (long)p.ProjectId,
                            ProjectName = projectList.Where(p => p.Id == ProjectId).FirstOrDefault().ProjectName,
                            InspectedBy = p.UpdatedBy
                        }).ToList();
                    }
                }
                else if (ProjectId == 23)
                {
                    List<TblSSYalreadyCompleted> data = new();
                    if (DistrictId != 0)
                    {
                        data = SSYalreadyCompletedRepository.ListAll(d => d.DistrictId == DistrictId);
                    }
                    else
                    {
                        data = SSYalreadyCompletedRepository.ListAll(d => d.IsSystemWorking == false);
                    }
                    int serialNumber = 1;
                    if (data.Count > 0)
                    {
                        projects = data.Select(p => new DistrictWiseProjectModel
                        {
                            Id = p.Id,
                            SNO = serialNumber++,
                            ProjectId = (long)p.ProjectId,
                            ProjectName = projectList.Where(p => p.Id == ProjectId).FirstOrDefault().ProjectName,
                            InspectedBy = p.UpdatedBy
                        }).ToList();
                    }
                }
            }

            return projects;
        }

        public List<DistrictBasedProjectCountModel> GetDistrictProjectCount(long UserId, long ProjectId, string ReportType)
        {
            List<DistrictBasedProjectCountModel> result = new List<DistrictBasedProjectCountModel>();
            List<TblDistrict> districts = new List<TblDistrict>();
            var user = userRepository.Get(UserId);
            if (user != null)
            {
                if (user.ZonalId == 0)
                {
                    districts = distRepository.ListAll();
                }
                else if (user.ZonalId == -1)
                {
                    districts = distRepository.ListAll(d => d.Id == user.DistrictId);
                }
                else
                {
                    var zonalList = userRepository.ListAll(d => d.MobileNumber == user.MobileNumber).Select(d => d.ZonalId).ToList();
                    var districtListbyZonalId = DLRepository.ListAll(d => zonalList.Contains(d.ZonalId)).Select(d => d.DistrictId).ToList();
                    districts = distRepository.ListAll(d => districtListbyZonalId.Contains(d.Id));
                }
                if (ReportType == "InProgress")
                {
                    if (ProjectId != 10)
                    {
                        var projectData = inspectIPepository.ListAll(d => d.ProjectId == ProjectId);

                        //result = districts.Select(p => new DistrictBasedProjectCountModel { Id = p.Id, AreaName = p.DistrictName, ProjectCount = projectData.Where(p => p.DistrictId == p.Id)?.Count() }).ToList();

                        // Group by DistrictId and count the projects in each district
                        var groupedProjects = projectData
                            .GroupBy(p => p.DistrictId)
                            .Select(g => new { DistrictId = g.Key, ProjectCount = g.Count() });

                        // Combine district info with project counts
                        result = districts.Select(d => new DistrictBasedProjectCountModel
                        {
                            Id = d.Id,
                            AreaName = d.DistrictName,
                            ProjectCount = groupedProjects.FirstOrDefault(g => g.DistrictId == d.Id)?.ProjectCount ?? 0
                        }).ToList();
                    }
                    else
                    {
                        var projectData = ssyInspectIPepository.ListAll();

                        //result = districts.Select(p => new DistrictBasedProjectCountModel { Id = p.Id, AreaName = p.DistrictName, ProjectCount = projectData.Where(p => p.DistrictId == p.Id)?.Count() }).ToList();

                        // Group by DistrictId and count the projects in each district
                        var groupedProjects = projectData
                            .GroupBy(p => p.DistrictId)
                            .Select(g => new { DistrictId = g.Key, ProjectCount = g.Count() });

                        // Combine district info with project counts
                        result = districts.Select(d => new DistrictBasedProjectCountModel
                        {
                            Id = d.Id,
                            AreaName = d.DistrictName,
                            ProjectCount = groupedProjects.FirstOrDefault(g => g.DistrictId == d.Id)?.ProjectCount ?? 0
                        }).ToList();
                    }
                }
                else
                {
                    //Bio Gas
                    if (ProjectId == 5)
                    {
                        var projectData = bioGasalreadyCompletedRepository.ListAll();

                        //result = districts.Select(p => new DistrictBasedProjectCountModel { Id = p.Id, AreaName = p.DistrictName, ProjectCount = projectData.Where(p => p.DistrictId == p.Id)?.Count() }).ToList();

                        // Group by DistrictId and count the projects in each district
                        var groupedProjects = projectData
                            .GroupBy(p => p.DistrictId)
                            .Select(g => new { DistrictId = g.Key, ProjectCount = g.Count() });

                        // Combine district info with project counts
                        result = districts.Select(d => new DistrictBasedProjectCountModel
                        {
                            Id = d.Id,
                            AreaName = d.DistrictName,
                            ProjectCount = groupedProjects.FirstOrDefault(g => g.DistrictId == d.Id)?.ProjectCount ?? 0
                        }).ToList();
                    }


                    else if (ProjectId == 7)
                    {
                        var projectData = JJMalreadyCompletedRepository.ListAll();

                        var groupedProjects = projectData
                            .GroupBy(p => p.DistrictId)
                            .Select(g => new { DistrictId = g.Key, ProjectCount = g.Count() });

                        result = districts.Select(d => new DistrictBasedProjectCountModel
                        {
                            Id = d.Id,
                            AreaName = d.DistrictName,
                            ProjectCount = groupedProjects.FirstOrDefault(g => g.DistrictId == d.Id)?.ProjectCount ?? 0
                        }).ToList();
                    }

                    //Other Than JJM
                    else if (ProjectId == 8)
                    {
                        var projectData = OTJJMalreadyCompletedRepository.ListAll();

                        var groupedProjects = projectData
                            .GroupBy(p => p.DistrictId)
                            .Select(g => new { DistrictId = g.Key, ProjectCount = g.Count() });

                        result = districts.Select(d => new DistrictBasedProjectCountModel
                        {
                            Id = d.Id,
                            AreaName = d.DistrictName,
                            ProjectCount = groupedProjects.FirstOrDefault(g => g.DistrictId == d.Id)?.ProjectCount ?? 0
                        }).ToList();

                    }

                    else if (ProjectId == 9)
                    {

                    }
                    //SSY
                    else if (ProjectId == 10)
                    {
                        var projectData = SSYalreadyCompletedRepository.ListAll();

                        var groupedProjects = projectData
                            .GroupBy(p => p.DistrictId)
                            .Select(g => new { DistrictId = g.Key, ProjectCount = g.Count() });

                        result = districts.Select(d => new DistrictBasedProjectCountModel
                        {
                            Id = d.Id,
                            AreaName = d.DistrictName,
                            ProjectCount = groupedProjects.FirstOrDefault(g => g.DistrictId == d.Id)?.ProjectCount ?? 0
                        }).ToList();

                    }

                    else if (ProjectId == 11)
                    {


                    }
                    //CM Gaon Ganga Yojana
                    else if (ProjectId == 12)
                    {
                        var projectData = CMalreadyCompletedRepository.ListAll();

                        var groupedProjects = projectData
                            .GroupBy(p => p.DistrictId)
                            .Select(g => new { DistrictId = g.Key, ProjectCount = g.Count() });

                        // Combine district info with project counts
                        result = districts.Select(d => new DistrictBasedProjectCountModel
                        {
                            Id = d.Id,
                            AreaName = d.DistrictName,
                            ProjectCount = groupedProjects.FirstOrDefault(g => g.DistrictId == d.Id)?.ProjectCount ?? 0
                        }).ToList();

                    }
                    //Community Irrigation
                    else if (ProjectId == 13)
                    {
                        var projectData = CIalreadyCompletedRepository.ListAll();

                        var groupedProjects = projectData
                            .GroupBy(p => p.DistrictId)
                            .Select(g => new { DistrictId = g.Key, ProjectCount = g.Count() });

                        result = districts.Select(d => new DistrictBasedProjectCountModel
                        {
                            Id = d.Id,
                            AreaName = d.DistrictName,
                            ProjectCount = groupedProjects.FirstOrDefault(g => g.DistrictId == d.Id)?.ProjectCount ?? 0
                        }).ToList();

                    }
                    //RVE-DDG
                    else if (ProjectId == 14)
                    {

                        var projectData = RVEDDGalreadyCompletedRepository.ListAll();

                        var groupedProjects = projectData
                            .GroupBy(p => p.DistrictId)
                            .Select(g => new { DistrictId = g.Key, ProjectCount = g.Count() });

                        result = districts.Select(d => new DistrictBasedProjectCountModel
                        {
                            Id = d.Id,
                            AreaName = d.DistrictName,
                            ProjectCount = groupedProjects.FirstOrDefault(g => g.DistrictId == d.Id)?.ProjectCount ?? 0
                        }).ToList();

                    }
                    //Other Than RVE-DDG
                    else if (ProjectId == 15)
                    {
                        var projectData = OTRVEDDGalreadyCompletedRepository.ListAll();

                        var groupedProjects = projectData
                            .GroupBy(p => p.DistrictId)
                            .Select(g => new { DistrictId = g.Key, ProjectCount = g.Count() });

                        result = districts.Select(d => new DistrictBasedProjectCountModel
                        {
                            Id = d.Id,
                            AreaName = d.DistrictName,
                            ProjectCount = groupedProjects.FirstOrDefault(g => g.DistrictId == d.Id)?.ProjectCount ?? 0
                        }).ToList();

                    }
                    //On Grid Power Plant
                    else if (ProjectId == 16)
                    {
                        var projectData = OGPPalreadyCompletedRepository.ListAll();

                        var groupedProjects = projectData
                            .GroupBy(p => p.DistrictId)
                            .Select(g => new { DistrictId = g.Key, ProjectCount = g.Count() });

                        // Combine district info with project counts
                        result = districts.Select(d => new DistrictBasedProjectCountModel
                        {
                            Id = d.Id,
                            AreaName = d.DistrictName,
                            ProjectCount = groupedProjects.FirstOrDefault(g => g.DistrictId == d.Id)?.ProjectCount ?? 0
                        }).ToList();

                    }
                    //High Mast
                    else if (ProjectId == 17)
                    {
                        var projectData = HMalreadyCompletedRepository.ListAll();

                        var groupedProjects = projectData
                            .GroupBy(p => p.DistrictId)
                            .Select(g => new { DistrictId = g.Key, ProjectCount = g.Count() });

                        // Combine district info with project counts
                        result = districts.Select(d => new DistrictBasedProjectCountModel
                        {
                            Id = d.Id,
                            AreaName = d.DistrictName,
                            ProjectCount = groupedProjects.FirstOrDefault(g => g.DistrictId == d.Id)?.ProjectCount ?? 0
                        }).ToList();

                    }
                    //Mini Mast
                    else if (ProjectId == 18)
                    {
                        var projectData = MMalreadyCompletedRepository.ListAll();

                        var groupedProjects = projectData
                            .GroupBy(p => p.DistrictId)
                            .Select(g => new { DistrictId = g.Key, ProjectCount = g.Count() });

                        // Combine district info with project counts
                        result = districts.Select(d => new DistrictBasedProjectCountModel
                        {
                            Id = d.Id,
                            AreaName = d.DistrictName,
                            ProjectCount = groupedProjects.FirstOrDefault(g => g.DistrictId == d.Id)?.ProjectCount ?? 0
                        }).ToList();

                    }

                    else if (ProjectId == 19)
                    {


                    }
                    else if (ProjectId == 20)
                    {

                    }
                    else if (ProjectId == 21)
                    {

                    }
                    else if (ProjectId == 22)
                    {

                    }
                    else if (ProjectId == 23)
                    {

                    }
                }

                return result;
            }
            else
            {
                return result;
            }
        }

        public List<DistrictBasedProjectCountModel> GetDateWiseDistrictProjectCount(long UserId, long ProjectId, DateTime startDate, DateTime endDate, string ReportType)
        {
            List<DistrictBasedProjectCountModel> result = new List<DistrictBasedProjectCountModel>();
            List<TblDistrict> districts = new List<TblDistrict>();
            var user = userRepository.Get(UserId);
            if (user != null)
            {
                if (user.ZonalId == 0)
                {
                    districts = distRepository.ListAll();
                }
                else if (user.ZonalId == -1)
                {
                    districts = distRepository.ListAll(d => d.Id == user.DistrictId);
                }
                else
                {
                    var zonalList = userRepository.ListAll(d => d.MobileNumber == user.MobileNumber).Select(d => d.ZonalId).ToList();
                    var districtListbyZonalId = DLRepository.ListAll(d => zonalList.Contains(d.ZonalId)).Select(d => d.DistrictId).ToList();
                    districts = distRepository.ListAll(d => districtListbyZonalId.Contains(d.Id));
                }
                if (ReportType == "InProgress")
                {

                    var projectData = inspectIPepository.ListAll(d => d.ProjectId == ProjectId && d.InspectedOn >= startDate && d.InspectedOn <= endDate);


                    // Group by DistrictId and count the projects in each district
                    var groupedProjects = projectData
                        .GroupBy(p => p.DistrictId)
                        .Select(g => new { DistrictId = g.Key, ProjectCount = g.Count() });

                    // Combine district info with project counts
                    result = districts.Select(d => new DistrictBasedProjectCountModel
                    {
                        Id = d.Id,
                        AreaName = d.DistrictName,
                        ProjectCount = groupedProjects.FirstOrDefault(g => g.DistrictId == d.Id)?.ProjectCount ?? 0
                    }).ToList();
                }
                else
                {

                    //Bio Gas
                    if (ProjectId == 5)
                    {
                        var projectData = bioGasalreadyCompletedRepository.ListAll()
                                    .Where(p => p.InspectionDate >= startDate && p.InspectionDate <= endDate).ToList();


                        //result = districts.Select(p => new DistrictBasedProjectCountModel { Id = p.Id, AreaName = p.DistrictName, ProjectCount = projectData.Where(p => p.DistrictId == p.Id)?.Count() }).ToList();

                        // Group by DistrictId and count the projects in each district
                        var groupedProjects = projectData
                            .GroupBy(p => p.DistrictId)
                            .Select(g => new { DistrictId = g.Key, ProjectCount = g.Count() });

                        // Combine district info with project counts
                        result = districts.Select(d => new DistrictBasedProjectCountModel
                        {
                            Id = d.Id,
                            AreaName = d.DistrictName,
                            ProjectCount = groupedProjects.FirstOrDefault(g => g.DistrictId == d.Id)?.ProjectCount ?? 0
                        }).ToList();
                    }
                    //JJM
                    else if (ProjectId == 7)
                    {
                        var projectData = JJMalreadyCompletedRepository.ListAll()
                                    .Where(p => p.InspectionDate >= startDate && p.InspectionDate <= endDate).ToList();

                        //result = districts.Select(p => new DistrictBasedProjectCountModel { Id = p.Id, AreaName = p.DistrictName, ProjectCount = projectData.Where(p => p.DistrictId == p.Id)?.Count() }).ToList();

                        // Group by DistrictId and count the projects in each district
                        var groupedProjects = projectData
                            .GroupBy(p => p.DistrictId)
                            .Select(g => new { DistrictId = g.Key, ProjectCount = g.Count() });

                        // Combine district info with project counts
                        result = districts.Select(d => new DistrictBasedProjectCountModel
                        {
                            Id = d.Id,
                            AreaName = d.DistrictName,
                            ProjectCount = groupedProjects.FirstOrDefault(g => g.DistrictId == d.Id)?.ProjectCount ?? 0
                        }).ToList();

                    }
                    //Other Than JJM
                    else if (ProjectId == 8)
                    {
                        var projectData = OTJJMalreadyCompletedRepository.ListAll()
                                    .Where(p => p.InspectionDate >= startDate && p.InspectionDate <= endDate).ToList();

                        //result = districts.Select(p => new DistrictBasedProjectCountModel { Id = p.Id, AreaName = p.DistrictName, ProjectCount = projectData.Where(p => p.DistrictId == p.Id)?.Count() }).ToList();

                        // Group by DistrictId and count the projects in each district
                        var groupedProjects = projectData
                            .GroupBy(p => p.DistrictId)
                            .Select(g => new { DistrictId = g.Key, ProjectCount = g.Count() });

                        // Combine district info with project counts
                        result = districts.Select(d => new DistrictBasedProjectCountModel
                        {
                            Id = d.Id,
                            AreaName = d.DistrictName,
                            ProjectCount = groupedProjects.FirstOrDefault(g => g.DistrictId == d.Id)?.ProjectCount ?? 0
                        }).ToList();

                    }

                    else if (ProjectId == 9)
                    {

                    }
                    //SSY
                    else if (ProjectId == 10)
                    {
                        var projectData = SSYalreadyCompletedRepository.ListAll()
                                        .Where(p => p.InspectionDate >= startDate && p.InspectionDate <= endDate).ToList();

                        //result = districts.Select(p => new DistrictBasedProjectCountModel { Id = p.Id, AreaName = p.DistrictName, ProjectCount = projectData.Where(p => p.DistrictId == p.Id)?.Count() }).ToList();

                        // Group by DistrictId and count the projects in each district
                        var groupedProjects = projectData
                            .GroupBy(p => p.DistrictId)
                            .Select(g => new { DistrictId = g.Key, ProjectCount = g.Count() });

                        // Combine district info with project counts
                        result = districts.Select(d => new DistrictBasedProjectCountModel
                        {
                            Id = d.Id,
                            AreaName = d.DistrictName,
                            ProjectCount = groupedProjects.FirstOrDefault(g => g.DistrictId == d.Id)?.ProjectCount ?? 0
                        }).ToList();

                    }

                    else if (ProjectId == 11)
                    {

                    }
                    //CM Gaon Ganga Yojana
                    else if (ProjectId == 12)
                    {
                        //CM Gaon Ganga Yojna
                        var projectData = CMalreadyCompletedRepository.ListAll()
                                            .Where(p => p.InspectionDate >= startDate && p.InspectionDate <= endDate).ToList();

                        //result = districts.Select(p => new DistrictBasedProjectCountModel { Id = p.Id, AreaName = p.DistrictName, ProjectCount = projectData.Where(p => p.DistrictId == p.Id)?.Count() }).ToList();

                        // Group by DistrictId and count the projects in each district
                        var groupedProjects = projectData
                            .GroupBy(p => p.DistrictId)
                            .Select(g => new { DistrictId = g.Key, ProjectCount = g.Count() });

                        // Combine district info with project counts
                        result = districts.Select(d => new DistrictBasedProjectCountModel
                        {
                            Id = d.Id,
                            AreaName = d.DistrictName,
                            ProjectCount = groupedProjects.FirstOrDefault(g => g.DistrictId == d.Id)?.ProjectCount ?? 0
                        }).ToList();

                    }
                    //Community Irrigation
                    else if (ProjectId == 13)
                    {
                        //Community Irrigation
                        var projectData = CIalreadyCompletedRepository.ListAll()
                                            .Where(p => p.InspectionDate >= startDate && p.InspectionDate <= endDate).ToList();

                        //result = districts.Select(p => new DistrictBasedProjectCountModel { Id = p.Id, AreaName = p.DistrictName, ProjectCount = projectData.Where(p => p.DistrictId == p.Id)?.Count() }).ToList();

                        // Group by DistrictId and count the projects in each district
                        var groupedProjects = projectData
                            .GroupBy(p => p.DistrictId)
                            .Select(g => new { DistrictId = g.Key, ProjectCount = g.Count() });

                        // Combine district info with project counts
                        result = districts.Select(d => new DistrictBasedProjectCountModel
                        {
                            Id = d.Id,
                            AreaName = d.DistrictName,
                            ProjectCount = groupedProjects.FirstOrDefault(g => g.DistrictId == d.Id)?.ProjectCount ?? 0
                        }).ToList();

                    }
                    //RVE-DDG
                    else if (ProjectId == 14)
                    {

                        var projectData = RVEDDGalreadyCompletedRepository.ListAll()
                                            .Where(p => p.InspectionDate >= startDate && p.InspectionDate <= endDate).ToList();

                        //result = districts.Select(p => new DistrictBasedProjectCountModel { Id = p.Id, AreaName = p.DistrictName, ProjectCount = projectData.Where(p => p.DistrictId == p.Id)?.Count() }).ToList();

                        // Group by DistrictId and count the projects in each district
                        var groupedProjects = projectData
                            .GroupBy(p => p.DistrictId)
                            .Select(g => new { DistrictId = g.Key, ProjectCount = g.Count() });

                        // Combine district info with project counts
                        result = districts.Select(d => new DistrictBasedProjectCountModel
                        {
                            Id = d.Id,
                            AreaName = d.DistrictName,
                            ProjectCount = groupedProjects.FirstOrDefault(g => g.DistrictId == d.Id)?.ProjectCount ?? 0
                        }).ToList();

                    }
                    //Other Than RVE-DDG
                    else if (ProjectId == 15)
                    {
                        var projectData = OTRVEDDGalreadyCompletedRepository.ListAll()
                                            .Where(p => p.InspectionDate >= startDate && p.InspectionDate <= endDate).ToList();

                        //result = districts.Select(p => new DistrictBasedProjectCountModel { Id = p.Id, AreaName = p.DistrictName, ProjectCount = projectData.Where(p => p.DistrictId == p.Id)?.Count() }).ToList();

                        // Group by DistrictId and count the projects in each district
                        var groupedProjects = projectData
                            .GroupBy(p => p.DistrictId)
                            .Select(g => new { DistrictId = g.Key, ProjectCount = g.Count() });

                        // Combine district info with project counts
                        result = districts.Select(d => new DistrictBasedProjectCountModel
                        {
                            Id = d.Id,
                            AreaName = d.DistrictName,
                            ProjectCount = groupedProjects.FirstOrDefault(g => g.DistrictId == d.Id)?.ProjectCount ?? 0
                        }).ToList();

                    }
                    //On Grid Power Plant
                    else if (ProjectId == 16)
                    {
                        var projectData = OGPPalreadyCompletedRepository.ListAll()
                                           .Where(p => p.InspectionDate >= startDate && p.InspectionDate <= endDate).ToList();

                        //result = districts.Select(p => new DistrictBasedProjectCountModel { Id = p.Id, AreaName = p.DistrictName, ProjectCount = projectData.Where(p => p.DistrictId == p.Id)?.Count() }).ToList();

                        // Group by DistrictId and count the projects in each district
                        var groupedProjects = projectData
                            .GroupBy(p => p.DistrictId)
                            .Select(g => new { DistrictId = g.Key, ProjectCount = g.Count() });

                        // Combine district info with project counts
                        result = districts.Select(d => new DistrictBasedProjectCountModel
                        {
                            Id = d.Id,
                            AreaName = d.DistrictName,
                            ProjectCount = groupedProjects.FirstOrDefault(g => g.DistrictId == d.Id)?.ProjectCount ?? 0
                        }).ToList();

                    }
                    //High Mast
                    else if (ProjectId == 17)
                    {
                        var projectData = HMalreadyCompletedRepository.ListAll()
                                            .Where(p => p.InspectionDate >= startDate && p.InspectionDate <= endDate).ToList();

                        //result = districts.Select(p => new DistrictBasedProjectCountModel { Id = p.Id, AreaName = p.DistrictName, ProjectCount = projectData.Where(p => p.DistrictId == p.Id)?.Count() }).ToList();

                        // Group by DistrictId and count the projects in each district
                        var groupedProjects = projectData
                            .GroupBy(p => p.DistrictId)
                            .Select(g => new { DistrictId = g.Key, ProjectCount = g.Count() });

                        // Combine district info with project counts
                        result = districts.Select(d => new DistrictBasedProjectCountModel
                        {
                            Id = d.Id,
                            AreaName = d.DistrictName,
                            ProjectCount = groupedProjects.FirstOrDefault(g => g.DistrictId == d.Id)?.ProjectCount ?? 0
                        }).ToList();

                    }
                    //Mini Mast
                    else if (ProjectId == 18)
                    {
                        var projectData = MMalreadyCompletedRepository.ListAll()
                                                .Where(p => p.InspectionDate >= startDate && p.InspectionDate <= endDate).ToList();

                        //result = districts.Select(p => new DistrictBasedProjectCountModel { Id = p.Id, AreaName = p.DistrictName, ProjectCount = projectData.Where(p => p.DistrictId == p.Id)?.Count() }).ToList();

                        // Group by DistrictId and count the projects in each district
                        var groupedProjects = projectData
                            .GroupBy(p => p.DistrictId)
                            .Select(g => new { DistrictId = g.Key, ProjectCount = g.Count() });

                        // Combine district info with project counts
                        result = districts.Select(d => new DistrictBasedProjectCountModel
                        {
                            Id = d.Id,
                            AreaName = d.DistrictName,
                            ProjectCount = groupedProjects.FirstOrDefault(g => g.DistrictId == d.Id)?.ProjectCount ?? 0
                        }).ToList();

                    }

                    else if (ProjectId == 19)
                    {


                    }
                    else if (ProjectId == 20)
                    {

                    }
                    else if (ProjectId == 21)
                    {

                    }
                    else if (ProjectId == 22)
                    {

                    }
                    else if (ProjectId == 23)
                    {

                    }

                }


                return result;
            }
            else
            {
                return result;
            }
        }

        public List<MonitoringDateWiseListModel> GetMonitoredProjectList(long UserId, long ProjectId, DateTime StartDate, DateTime EndDate, int filterStatus, string ReportType)
        {
            List<MonitoringDateWiseListModel> data = new();
            var UserDetail = userRepository.Get(UserId);
            var UserDetails = userRepository.ListAll();
            var ProjectDetails = projectRepository.ListAll();
            List<long> DistrictIds = new();
            if (UserDetail != null)
            {
                if (UserDetail.ZonalId == -1)
                {
                    DistrictIds.Add((long)UserDetail.DistrictId);
                }
                else if (UserDetail.ZonalId == 0)
                {
                    DistrictIds = distRepository.ListAll().Select(a => a.Id).ToList();
                }
                else
                {
                    var zonalList = userRepository.ListAll(d => d.Id == UserId).Select(d => d.ZonalId).ToList();
                    var districtListbyZonalId = DLRepository.ListAll(d => zonalList.Contains(d.ZonalId)).Select(d => d.DistrictId).ToList();
                    DistrictIds = distRepository.ListAll(d => districtListbyZonalId.Contains(d.Id)).Select(a => a.Id).ToList();
                }
                int sNo = 1;
                if (filterStatus == 1)
                {
                    if (ReportType == "InProgress")
                    {
                        if (ProjectId == 0)
                        {
                            var inspectionData = inspectIPepository
                                .ListAll(d => DistrictIds.Contains((long)d.DistrictId) && d.InspectedOn >= StartDate && d.InspectedOn <= EndDate)
                                .Select(d => new MonitoringDateWiseListModel
                                {
                                    Id = d.Id,
                                    SNo = sNo++,
                                    ProjectId = (long)d.ProjectId,
                                    ProjectFormId = d.Id,
                                    ProjectName = ProjectDetails.Where(a => a.Id == d.ProjectId).FirstOrDefault().ProjectName,
                                    SIName = "SI Not Exist",
                                    InspectedBy = d.UpdatedBy,
                                    InspectionDate = d.InspectedOn,
                                    WorkingStatus = d.IsComplete == true ? "Working" : "Not Working",
                                    DistrictName = distRepository.Get((long)d.DistrictId).DistrictName,
                                    BlockName = blockRepository.Get((long)d.BlockId).BlockName,
                                    VillageName = villageRepository.Get((long)d.VillageId).VillageName,
                                    SiteName = siteRepository.Get((long)d.SiteId)?.SiteName ?? "Site Not Exist",
                                    FaultRemark = d.Remarks,
                                    AssignedTo = d.InspectedBy == 0 ? "Not Assigned" : (UserDetails.Where(a => a.Id == d.InspectedBy).FirstOrDefault()?.UserName ?? "Not Assigned"),
                                    DayPassed = d.InspectedOn.HasValue ? (DateTime.Today - d.InspectedOn.Value).Days : 0,
                                })
                                .ToList();

                            var ssyInspectiondata = ssyInspectIPepository
                                 .ListAll(d => DistrictIds.Contains((long)d.DistrictId) && d.InspectedOn >= StartDate && d.InspectedOn <= EndDate)
                                 .Select(d => new MonitoringDateWiseListModel
                                 {
                                     Id = d.Id,
                                     SNo = sNo++,
                                     ProjectId = (long)d.ProjectId,
                                     ProjectFormId = d.Id,
                                     ProjectName = ProjectDetails.Where(a => a.Id == d.ProjectId).FirstOrDefault().ProjectName,
                                     SIName = "SI Not Exist",
                                     InspectedBy = d.UpdatedBy,
                                     InspectionDate = d.InspectedOn,
                                     WorkingStatus = d.IsComplete == true ? "Working" : "Not Working",
                                     DistrictName = distRepository.Get((long)d.DistrictId).DistrictName,
                                     BlockName = blockRepository.Get((long)d.BlockId).BlockName,
                                     VillageName = villageRepository.Get((long)d.VillageId).VillageName,
                                     SiteName = "Site Not Exist",
                                     //SiteName = siteRepository.Get((long)d.SiteId)?.SiteName ?? "Site Not Exist",
                                     FaultRemark = d.Remarks,
                                     AssignedTo = d.InspectedBy == 0 ? "Not Assigned" : (UserDetails.Where(a => a.Id == d.InspectedBy).FirstOrDefault()?.UserName ?? "Not Assigned"),
                                     DayPassed = d.InspectedOn.HasValue ? (DateTime.Today - d.InspectedOn.Value).Days : 0,
                                 })
                                 .ToList();

                            var combinedData = inspectionData.Concat(ssyInspectiondata).ToList();

                            // Adding Serial Number
                            int serialNumber = 1;
                            foreach (var item in combinedData)
                            {
                                item.SNo = serialNumber++;
                            }

                            data = combinedData;
                        }
                        else
                        {
                            if (ProjectId != 10)
                            {
                                data = inspectIPepository
                                .ListAll(d => DistrictIds.Contains((long)d.DistrictId) && d.ProjectId == ProjectId && d.InspectedOn >= StartDate && d.InspectedOn <= EndDate)
                                .Select(d => new MonitoringDateWiseListModel
                                {
                                    Id = d.Id,
                                    SNo = sNo++,
                                    ProjectId = (long)d.ProjectId,
                                    ProjectFormId = d.Id,
                                    ProjectName = ProjectDetails.Where(a => a.Id == d.ProjectId).FirstOrDefault().ProjectName,
                                    SIName = "SI Not Exist",
                                    InspectedBy = d.UpdatedBy,
                                    InspectionDate = d.InspectedOn,
                                    WorkingStatus = d.IsComplete == true ? "Working" : "Not Working",
                                    DistrictName = distRepository.Get((long)d.DistrictId).DistrictName,
                                    BlockName = blockRepository.Get((long)d.BlockId).BlockName,
                                    VillageName = villageRepository.Get((long)d.VillageId).VillageName,
                                    SiteName = siteRepository.Get((long)d.SiteId)?.SiteName ?? "Site Not Exist",
                                    FaultRemark = d.Remarks,
                                    AssignedTo = d.InspectedBy == 0 ? "Not Assigned" : (UserDetails.Where(a => a.Id == d.InspectedBy).FirstOrDefault()?.UserName ?? "Not Assigned"),
                                    DayPassed = d.InspectedOn.HasValue ? (DateTime.Today - d.InspectedOn.Value).Days : 0,
                                })
                                .ToList();
                            }
                            else
                            {
                                data = ssyInspectIPepository
                                .ListAll(d => DistrictIds.Contains((long)d.DistrictId) && d.InspectedOn >= StartDate && d.InspectedOn <= EndDate)
                                .Select(d => new MonitoringDateWiseListModel
                                {
                                    Id = d.Id,
                                    SNo = sNo++,
                                    ProjectId = (long)d.ProjectId,
                                    ProjectFormId = d.Id,
                                    ProjectName = ProjectDetails.Where(a => a.Id == d.ProjectId).FirstOrDefault().ProjectName,
                                    SIName = "SI Not Exist",
                                    InspectedBy = d.UpdatedBy,
                                    InspectionDate = d.InspectedOn,
                                    WorkingStatus = d.IsComplete == true ? "Working" : "Not Working",
                                    DistrictName = distRepository.Get((long)d.DistrictId).DistrictName,
                                    BlockName = blockRepository.Get((long)d.BlockId).BlockName,
                                    VillageName = villageRepository.Get((long)d.VillageId).VillageName,
                                    SiteName = "Site Not Exist",
                                    //SiteName = siteRepository.Get((long)d.SiteId)?.SiteName ?? "Site Not Exist",
                                    FaultRemark = d.Remarks,
                                    AssignedTo = d.InspectedBy == 0 ? "Not Assigned" : (UserDetails.Where(a => a.Id == d.InspectedBy).FirstOrDefault()?.UserName ?? "Not Assigned"),
                                    DayPassed = d.InspectedOn.HasValue ? (DateTime.Today - d.InspectedOn.Value).Days : 0,
                                })
                                .ToList();
                            }
                        }


                    }
                    else
                    {


                        if (ProjectId == 5 || ProjectId == 24)
                        {
                            data = bioGasalreadyCompletedRepository
                            .ListAll(d => DistrictIds.Contains((long)d.DistrictId) && d.InspectionDate >= StartDate && d.InspectionDate <= EndDate)
                            .Select(d => new MonitoringDateWiseListModel
                            {
                                Id = d.Id,
                                SNo = sNo++,
                                ProjectId = (long)d.ProjectId,
                                ProjectFormId = d.Id,
                                ProjectName = ProjectDetails.Where(a => a.Id == d.ProjectId).FirstOrDefault().ProjectName,
                                SIName = "SI Not Exist",
                                InspectedBy = d.UpdatedBy,
                                InspectionDate = d.InspectionDate,
                                WorkingStatus = d.IsSystemWorking == true ? "Working" : "Not Working",
                                DistrictName = distRepository.Get((long)d.DistrictId).DistrictName,
                                BlockName = blockRepository.Get((long)d.BlockId).BlockName,
                                VillageName = villageRepository.Get((long)d.VillageId).VillageName,
                                SiteName = siteRepository.Get((long)d.SiteId)?.SiteName ?? "Site Not Exist",
                                FaultRemark = d.Remarks,
                                AssignedTo = d.AssignedTo == 0 ? "Not Assigned" : (UserDetails.Where(a => a.Id == d.AssignedTo).FirstOrDefault()?.UserName ?? "Not Assigned"),
                                DayPassed = d.InspectionDate.HasValue ? (DateTime.Today - d.InspectionDate.Value).Days : 0,
                            })
                            .ToList();
                        }
                        //JJM
                        else if (ProjectId == 7)
                        {
                            data = JJMalreadyCompletedRepository
                            .ListAll(d => DistrictIds.Contains((long)d.DistrictId) && d.InspectionDate >= StartDate && d.InspectionDate <= EndDate)
                            .Select(d => new MonitoringDateWiseListModel
                            {
                                Id = d.Id,
                                SNo = sNo++,
                                ProjectId = (long)d.ProjectId,
                                ProjectFormId = d.Id,
                                ProjectName = ProjectDetails.Where(a => a.Id == d.ProjectId).FirstOrDefault().ProjectName,
                                SIName = d.SIName,
                                InspectedBy = d.UpdatedBy,
                                InspectionDate = d.InspectionDate,
                                WorkingStatus = d.IsSystemWorking == true ? "Working" : "Not Working",
                                DistrictName = distRepository.Get((long)d.DistrictId).DistrictName,
                                BlockName = blockRepository.Get((long)d.BlockId).BlockName,
                                VillageName = villageRepository.Get((long)d.VillageId).VillageName,
                                SiteName = siteRepository.Get((long)d.SiteId)?.SiteName ?? "Site Not Exist",
                                FaultRemark = d.TechnicalFaultRemark,
                                AssignedTo = d.AssignedTo == 0 ? "Not Assigned" : (UserDetails.Where(a => a.Id == d.AssignedTo).FirstOrDefault()?.UserName ?? "Not Assigned"),
                                DayPassed = d.InspectionDate.HasValue ? (DateTime.Today - d.InspectionDate.Value).Days : 0,
                            })
                            .ToList();
                        }
                        //Other Than JJM
                        else if (ProjectId == 8)
                        {
                            data = OTJJMalreadyCompletedRepository
                            .ListAll(d => DistrictIds.Contains((long)d.DistrictId) && d.InspectionDate >= StartDate && d.InspectionDate <= EndDate)
                            .Select(d => new MonitoringDateWiseListModel
                            {
                                Id = d.Id,
                                SNo = sNo++,
                                ProjectId = (long)d.ProjectId,
                                ProjectFormId = d.Id,
                                ProjectName = ProjectDetails.Where(a => a.Id == d.ProjectId).FirstOrDefault().ProjectName,
                                SIName = d.SIName,
                                InspectedBy = d.UpdatedBy,
                                InspectionDate = d.InspectionDate,
                                WorkingStatus = d.IsSystemWorking == true ? "Working" : "Not Working",
                                DistrictName = distRepository.Get((long)d.DistrictId).DistrictName,
                                BlockName = blockRepository.Get((long)d.BlockId).BlockName,
                                VillageName = villageRepository.Get((long)d.VillageId).VillageName,
                                SiteName = siteRepository.Get((long)d.SiteId)?.SiteName ?? "Site Not Exist",
                                FaultRemark = d.IsSystemWorkingRemark,
                                AssignedTo = d.AssignedTo == 0 ? "Not Assigned" : (UserDetails.Where(a => a.Id == d.AssignedTo).FirstOrDefault()?.UserName ?? "Not Assigned"),
                                DayPassed = d.InspectionDate.HasValue ? (DateTime.Today - d.InspectionDate.Value).Days : 0,
                            })
                            .ToList();
                        }
                        //Solar RO
                        else if (ProjectId == 9)
                        {

                        }
                        //SSY
                        else if (ProjectId == 10)
                        {
                            data = SSYalreadyCompletedRepository
                            .ListAll(d => DistrictIds.Contains((long)d.DistrictId) && d.InspectionDate >= StartDate && d.InspectionDate <= EndDate)
                            .Select(d => new MonitoringDateWiseListModel
                            {
                                Id = d.Id,
                                SNo = sNo++,
                                ProjectId = (long)d.ProjectId,
                                ProjectFormId = d.Id,
                                ProjectName = ProjectDetails.Where(a => a.Id == d.ProjectId).FirstOrDefault().ProjectName,
                                SIName = d.SIName,
                                InspectedBy = d.UpdatedBy,
                                InspectionDate = d.InspectionDate,
                                WorkingStatus = d.IsSystemWorking == true ? "Working" : "Not Working",
                                DistrictName = distRepository.Get((long)d.DistrictId).DistrictName,
                                BlockName = blockRepository.Get((long)d.BlockId).BlockName,
                                VillageName = villageRepository.Get((long)d.VillageId).VillageName,
                                SiteName = "Site Not Exist",
                                FaultRemark = d.IsSystemWorkingRemarks,
                                AssignedTo = d.AssignedTo == 0 ? "Not Assigned" : (UserDetails.Where(a => a.Id == d.AssignedTo).FirstOrDefault()?.UserName ?? "Not Assigned"),
                                DayPassed = d.InspectionDate.HasValue ? (DateTime.Today - d.InspectionDate.Value).Days : 0,
                            })
                            .ToList();
                        }
                        //
                        else if (ProjectId == 11)
                        {

                        }
                        //CM Gaon Ganga Yojna
                        else if (ProjectId == 12)
                        {
                            data = CMalreadyCompletedRepository
                            .ListAll(d => DistrictIds.Contains((long)d.DistrictId) && d.InspectionDate >= StartDate && d.InspectionDate <= EndDate)
                            .Select(d => new MonitoringDateWiseListModel
                            {
                                Id = d.Id,
                                SNo = sNo++,
                                ProjectId = (long)d.ProjectId,
                                ProjectFormId = d.Id,
                                ProjectName = ProjectDetails.Where(a => a.Id == d.ProjectId).FirstOrDefault().ProjectName,
                                SIName = "SI Not Exist",
                                InspectedBy = d.UpdatedBy,
                                InspectionDate = d.InspectionDate,
                                WorkingStatus = d.IsSystemWorking == true ? "Working" : "Not Working",
                                DistrictName = distRepository.Get((long)d.DistrictId).DistrictName,
                                BlockName = blockRepository.Get((long)d.BlockId).BlockName,
                                VillageName = villageRepository.Get((long)d.VillageId).VillageName,
                                SiteName = siteRepository.Get((long)d.SiteId)?.SiteName ?? "Site Not Exist",
                                FaultRemark = d.OtherRemark,
                                AssignedTo = d.UpdatedBy,
                                //AssignedTo = d.AssignedTo == 0 ? "Not Assigned" : (userRepository.Get((long)d.AssignedTo)?.UserName ?? "Not Assigned"),
                                DayPassed = d.CreatedOn.HasValue ? (DateTime.Today - d.CreatedOn.Value).Days : 0,
                            })
                            .ToList();
                        }
                        //Community Irrigation
                        else if (ProjectId == 13)
                        {
                            data = CIalreadyCompletedRepository
                            .ListAll(d => DistrictIds.Contains((long)d.DistrictId) && d.InspectionDate >= StartDate && d.InspectionDate <= EndDate)
                            .Select(d => new MonitoringDateWiseListModel
                            {
                                Id = d.Id,
                                SNo = sNo++,
                                ProjectId = (long)d.ProjectId,
                                ProjectFormId = d.Id,
                                ProjectName = ProjectDetails.Where(a => a.Id == d.ProjectId).FirstOrDefault().ProjectName,
                                SIName = "SI Not Exist",
                                InspectedBy = d.UpdatedBy,
                                InspectionDate = d.InspectionDate,
                                WorkingStatus = d.IsSystemWorking == true ? "Working" : "Not Working",
                                DistrictName = distRepository.Get((long)d.DistrictId).DistrictName,
                                BlockName = blockRepository.Get((long)d.BlockId).BlockName,
                                VillageName = villageRepository.Get((long)d.VillageId).VillageName,
                                SiteName = siteRepository.Get((long)d.SiteId)?.SiteName ?? "Site Not Exist",
                                FaultRemark = d.OtherRemark,
                                AssignedTo = d.UpdatedBy,
                                //AssignedTo = d.AssignedTo == 0 ? "Not Assigned" : (userRepository.Get((long)d.AssignedTo)?.UserName ?? "Not Assigned"),
                                DayPassed = d.CreatedOn.HasValue ? (DateTime.Today - d.CreatedOn.Value).Days : 0,
                            })
                            .ToList();
                        }
                        //RVE-DDG
                        else if (ProjectId == 14)
                        {
                            data = RVEDDGalreadyCompletedRepository
                            .ListAll(d => DistrictIds.Contains((long)d.DistrictId) && d.InspectionDate >= StartDate && d.InspectionDate <= EndDate)
                            .Select(d => new MonitoringDateWiseListModel
                            {
                                Id = d.Id,
                                SNo = sNo++,
                                ProjectId = (long)d.ProjectId,
                                ProjectFormId = d.Id,
                                ProjectName = ProjectDetails.Where(a => a.Id == d.ProjectId).FirstOrDefault().ProjectName,
                                SIName = d.SIName,
                                InspectedBy = d.UpdatedBy,
                                InspectionDate = d.InspectionDate,
                                WorkingStatus = d.IsSystemWorking == true ? "Working" : "Not Working",
                                DistrictName = distRepository.Get((long)d.DistrictId).DistrictName,
                                BlockName = blockRepository.Get((long)d.BlockId).BlockName,
                                VillageName = villageRepository.Get((long)d.VillageId).VillageName,
                                SiteName = siteRepository.Get((long)d.SiteId)?.SiteName ?? "Site Not Exist",
                                FaultRemark = d.IsSystemWorkingRemarks,
                                //AssignedTo = d.UpdatedBy,
                                AssignedTo = d.AssignedTo == 0 ? "Not Assigned" : (UserDetails.Where(a => a.Id == d.AssignedTo).FirstOrDefault()?.UserName ?? "Not Assigned"),
                                DayPassed = d.InspectionDate.HasValue ? (DateTime.Today - d.InspectionDate.Value).Days : 0,
                            })
                            .ToList();
                        }
                        //Other RVE-DDG
                        else if (ProjectId == 15)
                        {
                            data = OTRVEDDGalreadyCompletedRepository
                            .ListAll(d => DistrictIds.Contains((long)d.DistrictId) && d.InspectionDate >= StartDate && d.InspectionDate <= EndDate)
                            .Select(d => new MonitoringDateWiseListModel
                            {
                                Id = d.Id,
                                SNo = sNo++,
                                ProjectId = (long)d.ProjectId,
                                ProjectFormId = d.Id,
                                ProjectName = ProjectDetails.Where(a => a.Id == d.ProjectId).FirstOrDefault().ProjectName,
                                SIName = d.SIName,
                                InspectedBy = d.UpdatedBy,
                                InspectionDate = d.InspectionDate,
                                WorkingStatus = d.IsSystemWorking == true ? "Working" : "Not Working",
                                DistrictName = distRepository.Get((long)d.DistrictId).DistrictName,
                                BlockName = blockRepository.Get((long)d.BlockId).BlockName,
                                VillageName = villageRepository.Get((long)d.VillageId).VillageName,
                                SiteName = siteRepository.Get((long)d.SiteId)?.SiteName ?? "Site Not Exist",
                                FaultRemark = d.IsSystemWorkingRemarks,
                                //AssignedTo = d.UpdatedBy,
                                AssignedTo = d.AssignedTo == 0 ? "Not Assigned" : (UserDetails.Where(a => a.Id == d.AssignedTo).FirstOrDefault()?.UserName ?? "Not Assigned"),
                                DayPassed = d.InspectionDate.HasValue ? (DateTime.Today - d.InspectionDate.Value).Days : 0,
                            })
                            .ToList();
                        }
                        //On Grid Power Plant
                        else if (ProjectId == 16)
                        {
                            data = OGPPalreadyCompletedRepository
                            .ListAll(d => DistrictIds.Contains((long)d.DistrictId) && d.InspectionDate >= StartDate && d.InspectionDate <= EndDate)
                            .Select(d => new MonitoringDateWiseListModel
                            {
                                Id = d.Id,
                                SNo = sNo++,
                                ProjectId = (long)d.ProjectId,
                                ProjectFormId = d.Id,
                                ProjectName = ProjectDetails.Where(a => a.Id == d.ProjectId).FirstOrDefault().ProjectName,
                                SIName = d.SIName,
                                InspectedBy = d.UpdatedBy,
                                InspectionDate = d.InspectionDate,
                                WorkingStatus = d.IsSystemWorking == true ? "Working" : "Not Working",
                                DistrictName = distRepository.Get((long)d.DistrictId).DistrictName,
                                BlockName = blockRepository.Get((long)d.BlockId).BlockName,
                                VillageName = villageRepository.Get((long)d.VillageId).VillageName,
                                SiteName = siteRepository.Get((long)d.SiteId)?.SiteName ?? "Site Not Exist",
                                FaultRemark = d.IsSystemWorkingRemarks,
                                //AssignedTo = d.UpdatedBy,
                                AssignedTo = d.AssignedTo == 0 ? "Not Assigned" : (UserDetails.Where(a => a.Id == d.AssignedTo).FirstOrDefault()?.UserName ?? "Not Assigned"),
                                DayPassed = d.InspectionDate.HasValue ? (DateTime.Today - d.InspectionDate.Value).Days : 0,
                            })
                            .ToList();
                        }
                        //High Mast
                        else if (ProjectId == 17)
                        {
                            data = HMalreadyCompletedRepository
                            .ListAll(d => DistrictIds.Contains((long)d.DistrictId) && d.InspectionDate >= StartDate && d.InspectionDate <= EndDate)
                            .Select(d => new MonitoringDateWiseListModel
                            {
                                Id = d.Id,
                                SNo = sNo++,
                                ProjectId = (long)d.ProjectId,
                                ProjectFormId = d.Id,
                                ProjectName = ProjectDetails.Where(a => a.Id == d.ProjectId).FirstOrDefault().ProjectName,
                                SIName = d.SIName,
                                InspectedBy = d.UpdatedBy,
                                InspectionDate = d.InspectionDate,
                                WorkingStatus = d.IsSystemWorking == true ? "Working" : "Not Working",
                                DistrictName = distRepository.Get((long)d.DistrictId)?.DistrictName ?? "District Not Exist",
                                BlockName = blockRepository.Get((long)d.BlockId)?.BlockName ?? "Block Not Exist",
                                VillageName = villageRepository.Get((long)d.VillageId)?.VillageName ?? "Village Not Exist",
                                SiteName = siteRepository.Get((long)d.SiteId)?.SiteName ?? "Site Not Exist",
                                FaultRemark = "No Remark",
                                //AssignedTo = d.UpdatedBy,
                                AssignedTo = d.AssignedTo == 0 ? "Not Assigned" : (UserDetails.Where(a => a.Id == d.AssignedTo).FirstOrDefault()?.UserName ?? "Not Assigned"),
                                DayPassed = d.InspectionDate.HasValue ? (DateTime.Today - d.InspectionDate.Value).Days : 0,
                            })
                            .ToList();
                        }
                        //Mini Mast
                        else if (ProjectId == 18)
                        {
                            data = MMalreadyCompletedRepository
                            .ListAll(d => DistrictIds.Contains((long)d.DistrictId) && d.InspectionDate >= StartDate && d.InspectionDate <= EndDate)
                            .Select(d => new MonitoringDateWiseListModel
                            {
                                Id = d.Id,
                                SNo = sNo++,
                                ProjectId = (long)d.ProjectId,
                                ProjectFormId = d.Id,
                                ProjectName = ProjectDetails.Where(a => a.Id == d.ProjectId).FirstOrDefault().ProjectName,
                                SIName = d.SIName,
                                InspectedBy = d.UpdatedBy,
                                InspectionDate = d.InspectionDate,
                                WorkingStatus = d.IsSystemWorking == true ? "Working" : "Not Working",
                                DistrictName = distRepository.Get((long)d.DistrictId).DistrictName,
                                BlockName = blockRepository.Get((long)d.BlockId).BlockName,
                                VillageName = villageRepository.Get((long)d.VillageId).VillageName,
                                SiteName = siteRepository.Get((long)d.SiteId)?.SiteName ?? "Site Not Exist",
                                FaultRemark = "No Remark",
                                //AssignedTo = d.UpdatedBy,
                                AssignedTo = d.AssignedTo == 0 ? "Not Assigned" : (UserDetails.Where(a => a.Id == d.AssignedTo).FirstOrDefault()?.UserName ?? "Not Assigned"),
                                DayPassed = d.InspectionDate.HasValue ? (DateTime.Today - d.InspectionDate.Value).Days : 0,
                            })
                            .ToList();
                        }
                        else if (ProjectId == 19)
                        {

                        }
                        else if (ProjectId == 20)
                        {

                        }
                        else if (ProjectId == 21)
                        {

                        }
                        else if (ProjectId == 22)
                        {

                        }
                        else if (ProjectId == 23)
                        {

                        }



                        else if (ProjectId == 0)
                        {
                            var jjmData = JJMalreadyCompletedRepository
                                .ListAll(d => DistrictIds.Contains((long)d.DistrictId) && d.InspectionDate >= StartDate && d.InspectionDate <= EndDate)
                                .Select(d => new MonitoringDateWiseListModel
                                {
                                    Id = d.Id,
                                    SNo = 1,
                                    ProjectId = (long)d.ProjectId,
                                    ProjectFormId = d.Id,
                                    ProjectName = ProjectDetails.Where(a => a.Id == d.ProjectId).FirstOrDefault().ProjectName,
                                    SIName = d.SIName,
                                    InspectedBy = d.UpdatedBy,
                                    InspectionDate = d.InspectionDate,
                                    WorkingStatus = d.IsSystemWorking == true ? "Working" : "Not Working",
                                    DistrictName = distRepository.Get((long)d.DistrictId).DistrictName,
                                    BlockName = blockRepository.Get((long)d.BlockId).BlockName,
                                    VillageName = villageRepository.Get((long)d.VillageId).VillageName,
                                    SiteName = siteRepository.Get((long)d.SiteId)?.SiteName ?? "Site Not Exist",
                                    FaultRemark = d.TechnicalFaultRemark,
                                    AssignedTo = d.AssignedTo == 0 ? "Not Assigned" : (UserDetails.Where(a => a.Id == d.AssignedTo).FirstOrDefault()?.UserName ?? "Not Assigned"),
                                    DayPassed = d.InspectionDate.HasValue ? (DateTime.Today - d.InspectionDate.Value).Days : 0,
                                })
                                .ToList();

                            var otjjmData = OTJJMalreadyCompletedRepository
                                .ListAll(d => DistrictIds.Contains((long)d.DistrictId) && d.InspectionDate >= StartDate && d.InspectionDate <= EndDate)
                                .Select(d => new MonitoringDateWiseListModel
                                {
                                    Id = d.Id,
                                    SNo = 1,
                                    ProjectId = (long)d.ProjectId,
                                    ProjectFormId = d.Id,
                                    ProjectName = ProjectDetails.Where(a => a.Id == d.ProjectId).FirstOrDefault().ProjectName,
                                    SIName = d.SIName,
                                    InspectedBy = d.UpdatedBy,
                                    InspectionDate = d.InspectionDate,
                                    WorkingStatus = d.IsSystemWorking == true ? "Working" : "Not Working",
                                    DistrictName = distRepository.Get((long)d.DistrictId).DistrictName,
                                    BlockName = blockRepository.Get((long)d.BlockId).BlockName,
                                    VillageName = villageRepository.Get((long)d.VillageId).VillageName,
                                    SiteName = siteRepository.Get((long)d.SiteId)?.SiteName ?? "Site Not Exist",
                                    FaultRemark = d.IsSystemWorkingRemark,
                                    AssignedTo = d.AssignedTo == 0 ? "Not Assigned" : (UserDetails.Where(a => a.Id == d.AssignedTo).FirstOrDefault()?.UserName ?? "Not Assigned"),
                                    DayPassed = d.InspectionDate.HasValue ? (DateTime.Today - d.InspectionDate.Value).Days : 0,
                                })
                                .ToList();

                            var ssyData = SSYalreadyCompletedRepository
                                .ListAll(d => DistrictIds.Contains((long)d.DistrictId) && d.InspectionDate >= StartDate && d.InspectionDate <= EndDate)
                                .Select(d => new MonitoringDateWiseListModel
                                {
                                    Id = d.Id,
                                    SNo = 1,
                                    ProjectId = (long)d.ProjectId,
                                    ProjectFormId = d.Id,
                                    ProjectName = ProjectDetails.Where(a => a.Id == d.ProjectId).FirstOrDefault().ProjectName,
                                    SIName = d.SIName,
                                    InspectedBy = d.UpdatedBy,
                                    InspectionDate = d.InspectionDate,
                                    WorkingStatus = d.IsSystemWorking == true ? "Working" : "Not Working",
                                    DistrictName = distRepository.Get((long)d.DistrictId).DistrictName,
                                    BlockName = blockRepository.Get((long)d.BlockId).BlockName,
                                    VillageName = villageRepository.Get((long)d.VillageId).VillageName,
                                    SiteName = "Site Not Exist",
                                    FaultRemark = d.IsSystemWorkingRemarks,
                                    AssignedTo = d.AssignedTo == 0 ? "Not Assigned" : (UserDetails.Where(a => a.Id == d.AssignedTo).FirstOrDefault()?.UserName ?? "Not Assigned"),
                                    DayPassed = d.InspectionDate.HasValue ? (DateTime.Today - d.InspectionDate.Value).Days : 0,
                                })
                                .ToList();

                            var cmData = CMalreadyCompletedRepository
                                .ListAll(d => DistrictIds.Contains((long)d.DistrictId) && d.InspectionDate >= StartDate && d.InspectionDate <= EndDate)
                                .Select(d => new MonitoringDateWiseListModel
                                {
                                    Id = d.Id,
                                    SNo = 1,
                                    ProjectId = (long)d.ProjectId,
                                    ProjectFormId = d.Id,
                                    ProjectName = ProjectDetails.Where(a => a.Id == d.ProjectId).FirstOrDefault().ProjectName,
                                    SIName = "SI Not Exist",
                                    InspectedBy = d.UpdatedBy,
                                    InspectionDate = d.InspectionDate,
                                    WorkingStatus = d.IsSystemWorking == true ? "Working" : "Not Working",
                                    DistrictName = distRepository.Get((long)d.DistrictId).DistrictName,
                                    BlockName = blockRepository.Get((long)d.BlockId).BlockName,
                                    VillageName = villageRepository.Get((long)d.VillageId).VillageName,
                                    SiteName = siteRepository.Get((long)d.SiteId)?.SiteName ?? "Site Not Exist",
                                    FaultRemark = d.OtherRemark,
                                    AssignedTo = d.UpdatedBy,
                                    //AssignedTo = d.AssignedTo == 0 ? "Not Assigned" : (userRepository.Get((long)d.AssignedTo)?.UserName ?? "Not Assigned"),
                                    DayPassed = d.CreatedOn.HasValue ? (DateTime.Today - d.CreatedOn.Value).Days : 0,
                                })
                                .ToList();

                            var CIData = CIalreadyCompletedRepository
                                .ListAll(d => DistrictIds.Contains((long)d.DistrictId) && d.InspectionDate >= StartDate && d.InspectionDate <= EndDate)
                                .Select(d => new MonitoringDateWiseListModel
                                {
                                    Id = d.Id,
                                    SNo = 1,
                                    ProjectId = (long)d.ProjectId,
                                    ProjectFormId = d.Id,
                                    ProjectName = ProjectDetails.Where(a => a.Id == d.ProjectId).FirstOrDefault().ProjectName,
                                    SIName = "SI Not Exist",
                                    InspectedBy = d.UpdatedBy,
                                    InspectionDate = d.InspectionDate,
                                    WorkingStatus = d.IsSystemWorking == true ? "Working" : "Not Working",
                                    DistrictName = distRepository.Get((long)d.DistrictId).DistrictName,
                                    BlockName = blockRepository.Get((long)d.BlockId).BlockName,
                                    VillageName = villageRepository.Get((long)d.VillageId).VillageName,
                                    SiteName = siteRepository.Get((long)d.SiteId)?.SiteName ?? "Site Not Exist",
                                    FaultRemark = d.OtherRemark,
                                    AssignedTo = d.UpdatedBy,
                                    //AssignedTo = d.AssignedTo == 0 ? "Not Assigned" : (userRepository.Get((long)d.AssignedTo)?.UserName ?? "Not Assigned"),
                                    DayPassed = d.CreatedOn.HasValue ? (DateTime.Today - d.CreatedOn.Value).Days : 0,
                                })
                                .ToList();

                            var rveddgData = RVEDDGalreadyCompletedRepository
                                .ListAll(d => DistrictIds.Contains((long)d.DistrictId) && d.InspectionDate >= StartDate && d.InspectionDate <= EndDate)
                                .Select(d => new MonitoringDateWiseListModel
                                {
                                    Id = d.Id,
                                    SNo = 1,
                                    ProjectId = (long)d.ProjectId,
                                    ProjectFormId = d.Id,
                                    ProjectName = ProjectDetails.Where(a => a.Id == d.ProjectId).FirstOrDefault().ProjectName,
                                    SIName = d.SIName,
                                    InspectedBy = d.UpdatedBy,
                                    InspectionDate = d.InspectionDate,
                                    WorkingStatus = d.IsSystemWorking == true ? "Working" : "Not Working",
                                    DistrictName = distRepository.Get((long)d.DistrictId).DistrictName,
                                    BlockName = blockRepository.Get((long)d.BlockId).BlockName,
                                    VillageName = villageRepository.Get((long)d.VillageId).VillageName,
                                    SiteName = siteRepository.Get((long)d.SiteId)?.SiteName ?? "Site Not Exist",
                                    FaultRemark = d.IsSystemWorkingRemarks,
                                    //AssignedTo = d.UpdatedBy,
                                    AssignedTo = d.AssignedTo == 0 ? "Not Assigned" : (UserDetails.Where(a => a.Id == d.AssignedTo).FirstOrDefault()?.UserName ?? "Not Assigned"),
                                    DayPassed = d.InspectionDate.HasValue ? (DateTime.Today - d.InspectionDate.Value).Days : 0,
                                })
                                .ToList();

                            var OTrveddgData = OTRVEDDGalreadyCompletedRepository
                                .ListAll(d => DistrictIds.Contains((long)d.DistrictId) && d.InspectionDate >= StartDate && d.InspectionDate <= EndDate)
                                .Select(d => new MonitoringDateWiseListModel
                                {
                                    Id = d.Id,
                                    SNo = 1,
                                    ProjectId = (long)d.ProjectId,
                                    ProjectFormId = d.Id,
                                    ProjectName = ProjectDetails.Where(a => a.Id == d.ProjectId).FirstOrDefault().ProjectName,
                                    SIName = d.SIName,
                                    InspectedBy = d.UpdatedBy,
                                    InspectionDate = d.InspectionDate,
                                    WorkingStatus = d.IsSystemWorking == true ? "Working" : "Not Working",
                                    DistrictName = distRepository.Get((long)d.DistrictId).DistrictName,
                                    BlockName = blockRepository.Get((long)d.BlockId).BlockName,
                                    VillageName = villageRepository.Get((long)d.VillageId).VillageName,
                                    SiteName = siteRepository.Get((long)d.SiteId)?.SiteName ?? "Site Not Exist",
                                    FaultRemark = d.IsSystemWorkingRemarks,
                                    //AssignedTo = d.UpdatedBy,
                                    AssignedTo = d.AssignedTo == 0 ? "Not Assigned" : (UserDetails.Where(a => a.Id == d.AssignedTo).FirstOrDefault()?.UserName ?? "Not Assigned"),
                                    DayPassed = d.InspectionDate.HasValue ? (DateTime.Today - d.InspectionDate.Value).Days : 0,
                                })
                                .ToList();

                            var OnGridData = OGPPalreadyCompletedRepository
                                .ListAll(d => DistrictIds.Contains((long)d.DistrictId) && d.InspectionDate >= StartDate && d.InspectionDate <= EndDate)
                                .Select(d => new MonitoringDateWiseListModel
                                {
                                    Id = d.Id,
                                    SNo = 1,
                                    ProjectId = (long)d.ProjectId,
                                    ProjectFormId = d.Id,
                                    ProjectName = ProjectDetails.Where(a => a.Id == d.ProjectId).FirstOrDefault().ProjectName,
                                    SIName = d.SIName,
                                    InspectedBy = d.UpdatedBy,
                                    InspectionDate = d.InspectionDate,
                                    WorkingStatus = d.IsSystemWorking == true ? "Working" : "Not Working",
                                    DistrictName = distRepository.Get((long)d.DistrictId).DistrictName,
                                    BlockName = blockRepository.Get((long)d.BlockId).BlockName,
                                    VillageName = villageRepository.Get((long)d.VillageId).VillageName,
                                    SiteName = siteRepository.Get((long)d.SiteId)?.SiteName ?? "Site Not Exist",
                                    FaultRemark = d.IsSystemWorkingRemarks,
                                    //AssignedTo = d.UpdatedBy,
                                    AssignedTo = d.AssignedTo == 0 ? "Not Assigned" : (UserDetails.Where(a => a.Id == d.AssignedTo).FirstOrDefault()?.UserName ?? "Not Assigned"),
                                    DayPassed = d.InspectionDate.HasValue ? (DateTime.Today - d.InspectionDate.Value).Days : 0,
                                })
                                .ToList();

                            var hmData = HMalreadyCompletedRepository
                                .ListAll(d => DistrictIds.Contains((long)d.DistrictId) && d.InspectionDate >= StartDate && d.InspectionDate <= EndDate)
                                .Select(d => new MonitoringDateWiseListModel
                                {
                                    Id = d.Id,
                                    SNo = 1,
                                    ProjectId = (long)d.ProjectId,
                                    ProjectFormId = d.Id,
                                    ProjectName = ProjectDetails.Where(a => a.Id == d.ProjectId).FirstOrDefault().ProjectName,
                                    SIName = d.SIName,
                                    InspectedBy = d.UpdatedBy,
                                    InspectionDate = d.InspectionDate,
                                    WorkingStatus = d.IsSystemWorking == true ? "Working" : "Not Working",
                                    DistrictName = distRepository.Get((long)d.DistrictId)?.DistrictName ?? "District Not Exist",
                                    BlockName = blockRepository.Get((long)d.BlockId)?.BlockName ?? "Block Not Exist",
                                    VillageName = villageRepository.Get((long)d.VillageId)?.VillageName ?? "Village Not Exist",
                                    SiteName = siteRepository.Get((long)d.SiteId)?.SiteName ?? "Site Not Exist",
                                    FaultRemark = "No Remark",
                                    //AssignedTo = d.UpdatedBy,
                                    AssignedTo = d.AssignedTo == 0 ? "Not Assigned" : (UserDetails.Where(a => a.Id == d.AssignedTo).FirstOrDefault()?.UserName ?? "Not Assigned"),
                                    DayPassed = d.InspectionDate.HasValue ? (DateTime.Today - d.InspectionDate.Value).Days : 0,
                                })
                                .ToList();

                            var mmData = MMalreadyCompletedRepository
                                .ListAll(d => DistrictIds.Contains((long)d.DistrictId) && d.InspectionDate >= StartDate && d.InspectionDate <= EndDate)
                                .Select(d => new MonitoringDateWiseListModel
                                {
                                    Id = d.Id,
                                    SNo = 1,
                                    ProjectId = (long)d.ProjectId,
                                    ProjectFormId = d.Id,
                                    ProjectName = ProjectDetails.Where(a => a.Id == d.ProjectId).FirstOrDefault().ProjectName,
                                    SIName = d.SIName,
                                    InspectedBy = d.UpdatedBy,
                                    InspectionDate = d.InspectionDate,
                                    WorkingStatus = d.IsSystemWorking == true ? "Working" : "Not Working",
                                    DistrictName = distRepository.Get((long)d.DistrictId).DistrictName,
                                    BlockName = blockRepository.Get((long)d.BlockId).BlockName,
                                    VillageName = villageRepository.Get((long)d.VillageId).VillageName,
                                    SiteName = siteRepository.Get((long)d.SiteId)?.SiteName ?? "Site Not Exist",
                                    FaultRemark = "No Remark",
                                    //AssignedTo = d.UpdatedBy,
                                    AssignedTo = d.AssignedTo == 0 ? "Not Assigned" : (UserDetails.Where(a => a.Id == d.AssignedTo).FirstOrDefault()?.UserName ?? "Not Assigned"),
                                    DayPassed = d.InspectionDate.HasValue ? (DateTime.Today - d.InspectionDate.Value).Days : 0,
                                })
                                .ToList();

                            var bioGasData = bioGasalreadyCompletedRepository
                                .ListAll(d => DistrictIds.Contains((long)d.DistrictId) && d.InspectionDate >= StartDate && d.InspectionDate <= EndDate)
                                .Select(d => new MonitoringDateWiseListModel
                                {
                                    Id = d.Id,
                                    SNo = 1,
                                    ProjectId = (long)d.ProjectId,
                                    ProjectFormId = d.Id,
                                    ProjectName = ProjectDetails.Where(a => a.Id == d.ProjectId).FirstOrDefault().ProjectName,
                                    SIName = "SI Not Exist",
                                    InspectedBy = d.UpdatedBy,
                                    InspectionDate = d.InspectionDate,
                                    WorkingStatus = d.IsSystemWorking == true ? "Working" : "Not Working",
                                    DistrictName = distRepository.Get((long)d.DistrictId).DistrictName,
                                    BlockName = blockRepository.Get((long)d.BlockId).BlockName,
                                    VillageName = villageRepository.Get((long)d.VillageId).VillageName,
                                    SiteName = siteRepository.Get((long)d.SiteId)?.SiteName ?? "Site Not Exist",
                                    FaultRemark = d.Remarks,
                                    //AssignedTo = d.UpdatedBy,
                                    AssignedTo = d.AssignedTo == 0 ? "Not Assigned" : (UserDetails.Where(a => a.Id == d.AssignedTo).FirstOrDefault()?.UserName ?? "Not Assigned"),
                                    DayPassed = d.InspectionDate.HasValue ? (DateTime.Today - d.InspectionDate.Value).Days : 0,
                                })
                                .ToList();


                            var groupedProjects = jjmData
                                    .Concat(otjjmData)
                                    .Concat(ssyData)
                                    .Concat(cmData)
                                    .Concat(CIData)
                                    .Concat(rveddgData)
                                    .Concat(OTrveddgData)
                                    .Concat(OnGridData)
                                    .Concat(hmData)
                                    .Concat(mmData)
                                    .Concat(bioGasData)
                                    .ToList();

                            // Assign serial numbers
                            int serialNumber = 1;
                            foreach (var project in groupedProjects)
                            {
                                project.SNo = serialNumber++;
                            }

                            data = groupedProjects;

                        }
                    }

                }
                else
                {
                    if (ReportType == "InProgress")
                    {
                        if (ProjectId != 10)
                        {
                            data = inspectIPepository
                            .ListAll(d => DistrictIds.Contains((long)d.DistrictId) && d.ProjectId == ProjectId)
                            .Select(d => new MonitoringDateWiseListModel
                            {
                                Id = d.Id,
                                SNo = sNo++,
                                ProjectId = (long)d.ProjectId,
                                ProjectFormId = d.Id,
                                ProjectName = ProjectDetails.Where(a => a.Id == d.ProjectId).FirstOrDefault().ProjectName,
                                SIName = "SI Not Exist",
                                InspectedBy = d.UpdatedBy,
                                InspectionDate = d.InspectedOn,
                                WorkingStatus = d.IsComplete == true ? "Working" : "Not Working",
                                DistrictName = distRepository.Get((long)d.DistrictId).DistrictName,
                                BlockName = blockRepository.Get((long)d.BlockId).BlockName,
                                VillageName = villageRepository.Get((long)d.VillageId).VillageName,
                                SiteName = siteRepository.Get((long)d.SiteId)?.SiteName ?? "Site Not Exist",
                                FaultRemark = d.Remarks,
                                AssignedTo = d.InspectedBy == 0 ? "Not Assigned" : (UserDetails.Where(a => a.Id == d.InspectedBy).FirstOrDefault()?.UserName ?? "Not Assigned"),
                                DayPassed = d.InspectedOn.HasValue ? (DateTime.Today - d.InspectedOn.Value).Days : 0,
                            })
                            .ToList();
                        }
                        else
                        {
                            data = ssyInspectIPepository
                            .ListAll(d => DistrictIds.Contains((long)d.DistrictId))
                            .Select(d => new MonitoringDateWiseListModel
                            {
                                Id = d.Id,
                                SNo = sNo++,
                                ProjectId = (long)d.ProjectId,
                                ProjectFormId = d.Id,
                                ProjectName = ProjectDetails.Where(a => a.Id == d.ProjectId).FirstOrDefault().ProjectName,
                                SIName = "SI Not Exist",
                                InspectedBy = d.UpdatedBy,
                                InspectionDate = d.InspectedOn,
                                WorkingStatus = d.IsComplete == true ? "Working" : "Not Working",
                                DistrictName = distRepository.Get((long)d.DistrictId).DistrictName,
                                BlockName = blockRepository.Get((long)d.BlockId).BlockName,
                                VillageName = villageRepository.Get((long)d.VillageId).VillageName,
                                SiteName = "Site Not Exist",
                                //SiteName = siteRepository.Get((long)d.SiteId)?.SiteName ?? "Site Not Exist",
                                FaultRemark = d.Remarks,
                                AssignedTo = d.InspectedBy == 0 ? "Not Assigned" : (UserDetails.Where(a => a.Id == d.InspectedBy).FirstOrDefault()?.UserName ?? "Not Assigned"),
                                DayPassed = d.InspectedOn.HasValue ? (DateTime.Today - d.InspectedOn.Value).Days : 0,
                            })
                            .ToList();
                        }

                    }
                    else
                    {

                        if (ProjectId == 5 || ProjectId == 24)
                        {
                            data = bioGasalreadyCompletedRepository
                            .ListAll(d => DistrictIds.Contains((long)d.DistrictId))
                            .Select(d => new MonitoringDateWiseListModel
                            {
                                Id = d.Id,
                                SNo = sNo++,
                                ProjectId = (long)d.ProjectId,
                                ProjectFormId = d.Id,
                                ProjectName = ProjectDetails.Where(a => a.Id == d.ProjectId).FirstOrDefault().ProjectName,
                                SIName = "SI Not Exist",
                                InspectedBy = d.UpdatedBy,
                                InspectionDate = d.InspectionDate,
                                WorkingStatus = d.IsSystemWorking == true ? "Working" : "Not Working",
                                DistrictName = distRepository.Get((long)d.DistrictId).DistrictName,
                                BlockName = blockRepository.Get((long)d.BlockId).BlockName,
                                VillageName = villageRepository.Get((long)d.VillageId).VillageName,
                                SiteName = siteRepository.Get((long)d.SiteId)?.SiteName ?? "Site Not Exist",
                                FaultRemark = d.Remarks,
                                AssignedTo = d.AssignedTo == 0 ? "Not Assigned" : (UserDetails.Where(a => a.Id == d.AssignedTo).FirstOrDefault()?.UserName ?? "Not Assigned"),
                                DayPassed = d.InspectionDate.HasValue ? (DateTime.Today - d.InspectionDate.Value).Days : 0,
                            })
                            .ToList();
                        }
                        //JJM
                        else if (ProjectId == 7)
                        {
                            data = JJMalreadyCompletedRepository
                            .ListAll(d => DistrictIds.Contains((long)d.DistrictId))
                            .Select(d => new MonitoringDateWiseListModel
                            {
                                Id = d.Id,
                                SNo = sNo++,
                                ProjectId = (long)d.ProjectId,
                                ProjectFormId = d.Id,
                                ProjectName = ProjectDetails.Where(a => a.Id == d.ProjectId).FirstOrDefault().ProjectName,
                                SIName = d.SIName,
                                InspectedBy = d.UpdatedBy,
                                InspectionDate = d.InspectionDate,
                                WorkingStatus = d.IsSystemWorking == true ? "Working" : "Not Working",
                                DistrictName = distRepository.Get((long)d.DistrictId).DistrictName,
                                BlockName = blockRepository.Get((long)d.BlockId).BlockName,
                                VillageName = villageRepository.Get((long)d.VillageId).VillageName,
                                SiteName = siteRepository.Get((long)d.SiteId)?.SiteName ?? "Site Not Exist",
                                FaultRemark = d.TechnicalFaultRemark,
                                AssignedTo = d.AssignedTo == 0 ? "Not Assigned" : (UserDetails.Where(a => a.Id == d.AssignedTo).FirstOrDefault()?.UserName ?? "Not Assigned"),
                                DayPassed = d.InspectionDate.HasValue ? (DateTime.Today - d.InspectionDate.Value).Days : 0,
                            })
                            .ToList();
                        }
                        //Other Than JJM
                        else if (ProjectId == 8)
                        {
                            data = OTJJMalreadyCompletedRepository
                            .ListAll(d => DistrictIds.Contains((long)d.DistrictId))
                            .Select(d => new MonitoringDateWiseListModel
                            {
                                Id = d.Id,
                                SNo = sNo++,
                                ProjectId = (long)d.ProjectId,
                                ProjectFormId = d.Id,
                                ProjectName = ProjectDetails.Where(a => a.Id == d.ProjectId).FirstOrDefault().ProjectName,
                                SIName = d.SIName,
                                InspectedBy = d.UpdatedBy,
                                InspectionDate = d.InspectionDate,
                                WorkingStatus = d.IsSystemWorking == true ? "Working" : "Not Working",
                                DistrictName = distRepository.Get((long)d.DistrictId).DistrictName,
                                BlockName = blockRepository.Get((long)d.BlockId).BlockName,
                                VillageName = villageRepository.Get((long)d.VillageId).VillageName,
                                SiteName = siteRepository.Get((long)d.SiteId)?.SiteName ?? "Site Not Exist",
                                FaultRemark = d.IsSystemWorkingRemark,
                                AssignedTo = d.AssignedTo == 0 ? "Not Assigned" : (UserDetails.Where(a => a.Id == d.AssignedTo).FirstOrDefault()?.UserName ?? "Not Assigned"),
                                DayPassed = d.InspectionDate.HasValue ? (DateTime.Today - d.InspectionDate.Value).Days : 0,
                            })
                            .ToList();
                        }
                        //Solar RO
                        else if (ProjectId == 9)
                        {

                        }
                        //SSY
                        else if (ProjectId == 10)
                        {
                            data = SSYalreadyCompletedRepository
                            .ListAll(d => DistrictIds.Contains((long)d.DistrictId))
                            .Select(d => new MonitoringDateWiseListModel
                            {
                                Id = d.Id,
                                SNo = sNo++,
                                ProjectId = (long)d.ProjectId,
                                ProjectFormId = d.Id,
                                ProjectName = ProjectDetails.Where(a => a.Id == d.ProjectId).FirstOrDefault().ProjectName,
                                SIName = d.SIName,
                                InspectedBy = d.UpdatedBy,
                                InspectionDate = d.InspectionDate,
                                WorkingStatus = d.IsSystemWorking == true ? "Working" : "Not Working",
                                DistrictName = distRepository.Get((long)d.DistrictId).DistrictName,
                                BlockName = blockRepository.Get((long)d.BlockId).BlockName,
                                VillageName = villageRepository.Get((long)d.VillageId).VillageName,
                                SiteName = "Site Not Exist",
                                FaultRemark = d.IsSystemWorkingRemarks,
                                AssignedTo = d.AssignedTo == 0 ? "Not Assigned" : (UserDetails.Where(a => a.Id == d.AssignedTo).FirstOrDefault()?.UserName ?? "Not Assigned"),
                                DayPassed = d.InspectionDate.HasValue ? (DateTime.Today - d.InspectionDate.Value).Days : 0,
                            })
                            .ToList();
                        }
                        //
                        else if (ProjectId == 11)
                        {

                        }
                        //CM Gaon Ganga Yojna
                        else if (ProjectId == 12)
                        {
                            data = CMalreadyCompletedRepository
                            .ListAll(d => DistrictIds.Contains((long)d.DistrictId))
                            .Select(d => new MonitoringDateWiseListModel
                            {
                                Id = d.Id,
                                SNo = sNo++,
                                ProjectId = (long)d.ProjectId,
                                ProjectFormId = d.Id,
                                ProjectName = ProjectDetails.Where(a => a.Id == d.ProjectId).FirstOrDefault().ProjectName,
                                SIName = "SI Not Exist",
                                InspectedBy = d.UpdatedBy,
                                InspectionDate = d.InspectionDate,
                                WorkingStatus = d.IsSystemWorking == true ? "Working" : "Not Working",
                                DistrictName = distRepository.Get((long)d.DistrictId).DistrictName,
                                BlockName = blockRepository.Get((long)d.BlockId).BlockName,
                                VillageName = villageRepository.Get((long)d.VillageId).VillageName,
                                SiteName = siteRepository.Get((long)d.SiteId)?.SiteName ?? "Site Not Exist",
                                FaultRemark = d.OtherRemark,
                                AssignedTo = d.UpdatedBy,
                                //AssignedTo = d.AssignedTo == 0 ? "Not Assigned" : (userRepository.Get((long)d.AssignedTo)?.UserName ?? "Not Assigned"),
                                DayPassed = d.CreatedOn.HasValue ? (DateTime.Today - d.CreatedOn.Value).Days : 0,
                            })
                            .ToList();
                        }
                        //Community Irrigation
                        else if (ProjectId == 13)
                        {
                            data = CIalreadyCompletedRepository
                            .ListAll(d => DistrictIds.Contains((long)d.DistrictId))
                            .Select(d => new MonitoringDateWiseListModel
                            {
                                Id = d.Id,
                                SNo = sNo++,
                                ProjectId = (long)d.ProjectId,
                                ProjectFormId = d.Id,
                                ProjectName = ProjectDetails.Where(a => a.Id == d.ProjectId).FirstOrDefault().ProjectName,
                                SIName = "SI Not Exist",
                                InspectedBy = d.UpdatedBy,
                                InspectionDate = d.InspectionDate,
                                WorkingStatus = d.IsSystemWorking == true ? "Working" : "Not Working",
                                DistrictName = distRepository.Get((long)d.DistrictId).DistrictName,
                                BlockName = blockRepository.Get((long)d.BlockId).BlockName,
                                VillageName = villageRepository.Get((long)d.VillageId).VillageName,
                                SiteName = siteRepository.Get((long)d.SiteId)?.SiteName ?? "Site Not Exist",
                                FaultRemark = d.OtherRemark,
                                AssignedTo = d.UpdatedBy,
                                //AssignedTo = d.AssignedTo == 0 ? "Not Assigned" : (userRepository.Get((long)d.AssignedTo)?.UserName ?? "Not Assigned"),
                                DayPassed = d.CreatedOn.HasValue ? (DateTime.Today - d.CreatedOn.Value).Days : 0,
                            })
                            .ToList();
                        }
                        //RVE-DDG
                        else if (ProjectId == 14)
                        {
                            data = RVEDDGalreadyCompletedRepository
                            .ListAll(d => DistrictIds.Contains((long)d.DistrictId))
                            .Select(d => new MonitoringDateWiseListModel
                            {
                                Id = d.Id,
                                SNo = sNo++,
                                ProjectId = (long)d.ProjectId,
                                ProjectFormId = d.Id,
                                ProjectName = ProjectDetails.Where(a => a.Id == d.ProjectId).FirstOrDefault().ProjectName,
                                SIName = d.SIName,
                                InspectedBy = d.UpdatedBy,
                                InspectionDate = d.InspectionDate,
                                WorkingStatus = d.IsSystemWorking == true ? "Working" : "Not Working",
                                DistrictName = distRepository.Get((long)d.DistrictId).DistrictName,
                                BlockName = blockRepository.Get((long)d.BlockId).BlockName,
                                VillageName = villageRepository.Get((long)d.VillageId).VillageName,
                                SiteName = siteRepository.Get((long)d.SiteId)?.SiteName ?? "Site Not Exist",
                                FaultRemark = d.IsSystemWorkingRemarks,
                                //AssignedTo = d.UpdatedBy,
                                AssignedTo = d.AssignedTo == 0 ? "Not Assigned" : (UserDetails.Where(a => a.Id == d.AssignedTo).FirstOrDefault()?.UserName ?? "Not Assigned"),
                                DayPassed = d.InspectionDate.HasValue ? (DateTime.Today - d.InspectionDate.Value).Days : 0,
                            })
                            .ToList();
                        }
                        //Other RVE-DDG
                        else if (ProjectId == 15)
                        {
                            data = OTRVEDDGalreadyCompletedRepository
                            .ListAll(d => DistrictIds.Contains((long)d.DistrictId))
                            .Select(d => new MonitoringDateWiseListModel
                            {
                                Id = d.Id,
                                SNo = sNo++,
                                ProjectId = (long)d.ProjectId,
                                ProjectFormId = d.Id,
                                ProjectName = ProjectDetails.Where(a => a.Id == d.ProjectId).FirstOrDefault().ProjectName,
                                SIName = d.SIName,
                                InspectedBy = d.UpdatedBy,
                                InspectionDate = d.InspectionDate,
                                WorkingStatus = d.IsSystemWorking == true ? "Working" : "Not Working",
                                DistrictName = distRepository.Get((long)d.DistrictId).DistrictName,
                                BlockName = blockRepository.Get((long)d.BlockId).BlockName,
                                VillageName = villageRepository.Get((long)d.VillageId).VillageName,
                                SiteName = siteRepository.Get((long)d.SiteId)?.SiteName ?? "Site Not Exist",
                                FaultRemark = d.IsSystemWorkingRemarks,
                                //AssignedTo = d.UpdatedBy,
                                AssignedTo = d.AssignedTo == 0 ? "Not Assigned" : (UserDetails.Where(a => a.Id == d.AssignedTo).FirstOrDefault()?.UserName ?? "Not Assigned"),
                                DayPassed = d.InspectionDate.HasValue ? (DateTime.Today - d.InspectionDate.Value).Days : 0,
                            })
                            .ToList();
                        }
                        //On Grid Power Plant
                        else if (ProjectId == 16)
                        {
                            data = OGPPalreadyCompletedRepository
                            .ListAll(d => DistrictIds.Contains((long)d.DistrictId))
                            .Select(d => new MonitoringDateWiseListModel
                            {
                                Id = d.Id,
                                SNo = sNo++,
                                ProjectId = (long)d.ProjectId,
                                ProjectFormId = d.Id,
                                ProjectName = ProjectDetails.Where(a => a.Id == d.ProjectId).FirstOrDefault().ProjectName,
                                SIName = d.SIName,
                                InspectedBy = d.UpdatedBy,
                                InspectionDate = d.InspectionDate,
                                WorkingStatus = d.IsSystemWorking == true ? "Working" : "Not Working",
                                DistrictName = distRepository.Get((long)d.DistrictId).DistrictName,
                                BlockName = blockRepository.Get((long)d.BlockId).BlockName,
                                VillageName = villageRepository.Get((long)d.VillageId).VillageName,
                                SiteName = siteRepository.Get((long)d.SiteId)?.SiteName ?? "Site Not Exist",
                                FaultRemark = d.IsSystemWorkingRemarks,
                                //AssignedTo = d.UpdatedBy,
                                AssignedTo = d.AssignedTo == 0 ? "Not Assigned" : (UserDetails.Where(a => a.Id == d.AssignedTo).FirstOrDefault()?.UserName ?? "Not Assigned"),
                                DayPassed = d.InspectionDate.HasValue ? (DateTime.Today - d.InspectionDate.Value).Days : 0,
                            })
                            .ToList();
                        }
                        //High Mast
                        else if (ProjectId == 17)
                        {
                            data = HMalreadyCompletedRepository
                            .ListAll(d => DistrictIds.Contains((long)d.DistrictId))
                            .Select(d => new MonitoringDateWiseListModel
                            {
                                Id = d.Id,
                                SNo = sNo++,
                                ProjectId = (long)d.ProjectId,
                                ProjectFormId = d.Id,
                                ProjectName = ProjectDetails.Where(a => a.Id == d.ProjectId).FirstOrDefault().ProjectName,
                                SIName = d.SIName,
                                InspectedBy = d.UpdatedBy,
                                InspectionDate = d.InspectionDate,
                                WorkingStatus = d.IsSystemWorking == true ? "Working" : "Not Working",
                                DistrictName = distRepository.Get((long)d.DistrictId)?.DistrictName ?? "District Not Exist",
                                BlockName = blockRepository.Get((long)d.BlockId)?.BlockName ?? "Block Not Exist",
                                VillageName = villageRepository.Get((long)d.VillageId)?.VillageName ?? "Village Not Exist",
                                SiteName = siteRepository.Get((long)d.SiteId)?.SiteName ?? "Site Not Exist",
                                FaultRemark = "No Remark",
                                //AssignedTo = d.UpdatedBy,
                                AssignedTo = d.AssignedTo == 0 ? "Not Assigned" : (UserDetails.Where(a => a.Id == d.AssignedTo).FirstOrDefault()?.UserName ?? "Not Assigned"),
                                DayPassed = d.InspectionDate.HasValue ? (DateTime.Today - d.InspectionDate.Value).Days : 0,
                            })
                            .ToList();
                        }
                        //Mini Mast
                        else if (ProjectId == 18)
                        {
                            data = MMalreadyCompletedRepository
                            .ListAll(d => DistrictIds.Contains((long)d.DistrictId))
                            .Select(d => new MonitoringDateWiseListModel
                            {
                                Id = d.Id,
                                SNo = sNo++,
                                ProjectId = (long)d.ProjectId,
                                ProjectFormId = d.Id,
                                ProjectName = ProjectDetails.Where(a => a.Id == d.ProjectId).FirstOrDefault().ProjectName,
                                SIName = d.SIName,
                                InspectedBy = d.UpdatedBy,
                                InspectionDate = d.InspectionDate,
                                WorkingStatus = d.IsSystemWorking == true ? "Working" : "Not Working",
                                DistrictName = distRepository.Get((long)d.DistrictId).DistrictName,
                                BlockName = blockRepository.Get((long)d.BlockId).BlockName,
                                VillageName = villageRepository.Get((long)d.VillageId).VillageName,
                                SiteName = siteRepository.Get((long)d.SiteId)?.SiteName ?? "Site Not Exist",
                                FaultRemark = "No Remark",
                                //AssignedTo = d.UpdatedBy,
                                AssignedTo = d.AssignedTo == 0 ? "Not Assigned" : (UserDetails.Where(a => a.Id == d.AssignedTo).FirstOrDefault()?.UserName ?? "Not Assigned"),
                                DayPassed = d.InspectionDate.HasValue ? (DateTime.Today - d.InspectionDate.Value).Days : 0,
                            })
                            .ToList();
                        }
                        else if (ProjectId == 19)
                        {

                        }
                        else if (ProjectId == 20)
                        {

                        }
                        else if (ProjectId == 21)
                        {

                        }
                        else if (ProjectId == 22)
                        {

                        }
                        else if (ProjectId == 23)
                        {

                        }
                    }

                }
            }
            return data;
        }

        public List<MonitoringDateWiseListModel> GetDistrictWiseMonitoredProjectList(long UserId, long DistrictId, long ProjectId, DateTime StartDate, DateTime EndDate, int filterStatus, string ReportType)
        {
            List<MonitoringDateWiseListModel> data = new();
            var UserDetail = userRepository.Get(UserId);
            var UserDetails = userRepository.ListAll();
            var ProjectDetails = projectRepository.ListAll();
            List<long> DistrictIds = new();
            int sNo = 1;

            if (DistrictId != 0)
            {
                if (filterStatus == 1)
                {
                    if (ReportType == "InProgress")
                    {
                        if (ProjectId != 10)
                        {
                            data = inspectIPepository
                            .ListAll(d => d.DistrictId == DistrictId && d.ProjectId == ProjectId && d.InspectedOn >= StartDate && d.InspectedOn <= EndDate)
                            .Select(d => new MonitoringDateWiseListModel
                            {
                                Id = d.Id,
                                SNo = sNo++,
                                ProjectId = (long)d.ProjectId,
                                ProjectFormId = d.Id,
                                ProjectName = ProjectDetails.Where(a => a.Id == d.ProjectId).FirstOrDefault().ProjectName,
                                SIName = "SI Not Exist",
                                InspectedBy = d.UpdatedBy,
                                InspectionDate = d.InspectedOn,
                                WorkingStatus = d.IsComplete == true ? "Completed" : "Not Completed",
                                DistrictName = distRepository.Get((long)d.DistrictId).DistrictName,
                                BlockName = blockRepository.Get((long)d.BlockId).BlockName,
                                VillageName = villageRepository.Get((long)d.VillageId).VillageName,
                                SiteName = siteRepository.Get((long)d.SiteId)?.SiteName ?? "Site Not Exist",
                                FaultRemark = d.Remarks,
                                AssignedTo = d.InspectedBy == 0 ? "Not Assigned" : (UserDetails.Where(a => a.Id == d.InspectedBy).FirstOrDefault()?.UserName ?? "Not Assigned"),
                                DayPassed = d.InspectedOn.HasValue ? (DateTime.Today - d.InspectedOn.Value).Days : 0,
                            })
                            .ToList();
                        }
                        else
                        {
                            data = ssyInspectIPepository
                            .ListAll(d => d.DistrictId == DistrictId && d.InspectedOn >= StartDate && d.InspectedOn <= EndDate)
                            .Select(d => new MonitoringDateWiseListModel
                            {
                                Id = d.Id,
                                SNo = sNo++,
                                ProjectId = (long)d.ProjectId,
                                ProjectFormId = d.Id,
                                ProjectName = ProjectDetails.Where(a => a.Id == d.ProjectId).FirstOrDefault().ProjectName,
                                SIName = "SI Not Exist",
                                InspectedBy = d.UpdatedBy,
                                InspectionDate = d.InspectedOn,
                                WorkingStatus = d.IsComplete == true ? "Completed" : "Not Completed",
                                DistrictName = distRepository.Get((long)d.DistrictId).DistrictName,
                                BlockName = blockRepository.Get((long)d.BlockId).BlockName,
                                VillageName = villageRepository.Get((long)d.VillageId).VillageName,
                                SiteName = "Site Not Exist",
                                //SiteName = siteRepository.Get((long)d.SiteId)?.SiteName ?? "Site Not Exist",
                                FaultRemark = d.Remarks,
                                AssignedTo = d.InspectedBy == 0 ? "Not Assigned" : (UserDetails.Where(a => a.Id == d.InspectedBy).FirstOrDefault()?.UserName ?? "Not Assigned"),
                                DayPassed = d.InspectedOn.HasValue ? (DateTime.Today - d.InspectedOn.Value).Days : 0,
                            })
                            .ToList();
                        }

                    }
                    else
                    {
                        if (ProjectId == 5 || ProjectId == 24)
                        {
                            data = bioGasalreadyCompletedRepository
                            .ListAll(d => d.DistrictId == DistrictId && d.InspectionDate >= StartDate && d.InspectionDate <= EndDate)
                            .Select(d => new MonitoringDateWiseListModel
                            {
                                Id = d.Id,
                                SNo = sNo++,
                                ProjectId = (long)d.ProjectId,
                                ProjectFormId = d.Id,
                                ProjectName = ProjectDetails.Where(a => a.Id == d.ProjectId).FirstOrDefault().ProjectName,
                                SIName = "SI Not Exist",
                                InspectedBy = d.UpdatedBy,
                                InspectionDate = d.InspectionDate,
                                WorkingStatus = d.IsSystemWorking == true ? "Working" : "Not Working",
                                DistrictName = distRepository.Get((long)d.DistrictId).DistrictName,
                                BlockName = blockRepository.Get((long)d.BlockId).BlockName,
                                VillageName = villageRepository.Get((long)d.VillageId).VillageName,
                                SiteName = siteRepository.Get((long)d.SiteId)?.SiteName ?? "Site Not Exist",
                                FaultRemark = d.Remarks,
                                AssignedTo = d.AssignedTo == 0 ? "Not Assigned" : (UserDetails.Where(a => a.Id == d.AssignedTo).FirstOrDefault()?.UserName ?? "Not Assigned"),
                                DayPassed = d.InspectionDate.HasValue ? (DateTime.Today - d.InspectionDate.Value).Days : 0,
                            })
                            .ToList();
                        }
                        else
                        if (ProjectId == 7)
                        {
                            data = JJMalreadyCompletedRepository
                            .ListAll(d => d.DistrictId == DistrictId && d.InspectionDate >= StartDate && d.InspectionDate <= EndDate)
                            .Select(d => new MonitoringDateWiseListModel
                            {
                                Id = d.Id,
                                SNo = sNo++,
                                ProjectId = (long)d.ProjectId,
                                ProjectFormId = d.Id,
                                ProjectName = ProjectDetails.Where(a => a.Id == d.ProjectId).FirstOrDefault().ProjectName,
                                SIName = d.SIName,
                                InspectedBy = d.UpdatedBy,
                                InspectionDate = d.InspectionDate,
                                WorkingStatus = d.IsSystemWorking == true ? "Working" : "Not Working",
                                DistrictName = distRepository.Get((long)d.DistrictId).DistrictName,
                                BlockName = blockRepository.Get((long)d.BlockId).BlockName,
                                VillageName = villageRepository.Get((long)d.VillageId).VillageName,
                                SiteName = siteRepository.Get((long)d.SiteId)?.SiteName ?? "Site Not Exist",
                                FaultRemark = d.TechnicalFaultRemark,
                                AssignedTo = d.AssignedTo == 0 ? "Not Assigned" : (UserDetails.Where(a => a.Id == d.AssignedTo).FirstOrDefault()?.UserName ?? "Not Assigned"),
                                DayPassed = d.InspectionDate.HasValue ? (DateTime.Today - d.InspectionDate.Value).Days : 0,
                            })
                            .ToList();
                        }
                        else if (ProjectId == 8)
                        {
                            data = OTJJMalreadyCompletedRepository
                            .ListAll(d => d.DistrictId == DistrictId && d.InspectionDate >= StartDate && d.InspectionDate <= EndDate)
                            .Select(d => new MonitoringDateWiseListModel
                            {
                                Id = d.Id,
                                SNo = sNo++,
                                ProjectId = (long)d.ProjectId,
                                ProjectFormId = d.Id,
                                ProjectName = ProjectDetails.Where(a => a.Id == d.ProjectId).FirstOrDefault().ProjectName,
                                SIName = d.SIName,
                                InspectedBy = d.UpdatedBy,
                                InspectionDate = d.InspectionDate,
                                WorkingStatus = d.IsSystemWorking == true ? "Working" : "Not Working",
                                DistrictName = distRepository.Get((long)d.DistrictId).DistrictName,
                                BlockName = blockRepository.Get((long)d.BlockId).BlockName,
                                VillageName = villageRepository.Get((long)d.VillageId).VillageName,
                                SiteName = siteRepository.Get((long)d.SiteId)?.SiteName ?? "Site Not Exist",
                                FaultRemark = d.IsSystemWorkingRemark,
                                AssignedTo = d.AssignedTo == 0 ? "Not Assigned" : (UserDetails.Where(a => a.Id == d.AssignedTo).FirstOrDefault()?.UserName ?? "Not Assigned"),
                                DayPassed = d.InspectionDate.HasValue ? (DateTime.Today - d.InspectionDate.Value).Days : 0,
                            })
                            .ToList();
                        }
                        else if (ProjectId == 9)
                        {

                        }
                        else if (ProjectId == 10)
                        {
                            data = SSYalreadyCompletedRepository
                            .ListAll(d => d.DistrictId == DistrictId && d.InspectionDate >= StartDate && d.InspectionDate <= EndDate)
                            .Select(d => new MonitoringDateWiseListModel
                            {
                                Id = d.Id,
                                SNo = sNo++,
                                ProjectId = (long)d.ProjectId,
                                ProjectFormId = d.Id,
                                ProjectName = ProjectDetails.Where(a => a.Id == d.ProjectId).FirstOrDefault().ProjectName,
                                SIName = d.SIName,
                                InspectedBy = d.UpdatedBy,
                                InspectionDate = d.InspectionDate,
                                WorkingStatus = d.IsSystemWorking == true ? "Working" : "Not Working",
                                DistrictName = distRepository.Get((long)d.DistrictId).DistrictName,
                                BlockName = blockRepository.Get((long)d.BlockId).BlockName,
                                VillageName = villageRepository.Get((long)d.VillageId).VillageName,
                                SiteName = "Site Not Exist",
                                FaultRemark = d.IsSystemWorkingRemarks,
                                AssignedTo = d.AssignedTo == 0 ? "Not Assigned" : (UserDetails.Where(a => a.Id == d.AssignedTo).FirstOrDefault()?.UserName ?? "Not Assigned"),
                                DayPassed = d.InspectionDate.HasValue ? (DateTime.Today - d.InspectionDate.Value).Days : 0,
                            })
                            .ToList();
                        }
                        else if (ProjectId == 11)
                        {

                        }
                        else if (ProjectId == 12)
                        {
                            data = CMalreadyCompletedRepository
                            .ListAll(d => d.DistrictId == DistrictId && d.InspectionDate >= StartDate && d.InspectionDate <= EndDate)
                            .Select(d => new MonitoringDateWiseListModel
                            {
                                Id = d.Id,
                                SNo = sNo++,
                                ProjectId = (long)d.ProjectId,
                                ProjectFormId = d.Id,
                                ProjectName = ProjectDetails.Where(a => a.Id == d.ProjectId).FirstOrDefault().ProjectName,
                                SIName = "SI Not Exist",
                                InspectedBy = d.UpdatedBy,
                                InspectionDate = d.InspectionDate,
                                WorkingStatus = d.IsSystemWorking == true ? "Working" : "Not Working",
                                DistrictName = distRepository.Get((long)d.DistrictId).DistrictName,
                                BlockName = blockRepository.Get((long)d.BlockId).BlockName,
                                VillageName = villageRepository.Get((long)d.VillageId).VillageName,
                                SiteName = siteRepository.Get((long)d.SiteId)?.SiteName ?? "Site Not Exist",
                                FaultRemark = d.OtherRemark,
                                AssignedTo = d.UpdatedBy,
                                //AssignedTo = d.AssignedTo == 0 ? "Not Assigned" : (userRepository.Get((long)d.AssignedTo)?.UserName ?? "Not Assigned"),
                                DayPassed = d.CreatedOn.HasValue ? (DateTime.Today - d.CreatedOn.Value).Days : 0,
                            })
                            .ToList();
                        }
                        else if (ProjectId == 13)
                        {
                            data = CIalreadyCompletedRepository
                            .ListAll(d => d.DistrictId == DistrictId && d.InspectionDate >= StartDate && d.InspectionDate <= EndDate)
                            .Select(d => new MonitoringDateWiseListModel
                            {
                                Id = d.Id,
                                SNo = sNo++,
                                ProjectId = (long)d.ProjectId,
                                ProjectFormId = d.Id,
                                ProjectName = ProjectDetails.Where(a => a.Id == d.ProjectId).FirstOrDefault().ProjectName,
                                SIName = "SI Not Exist",
                                InspectedBy = d.UpdatedBy,
                                InspectionDate = d.InspectionDate,
                                WorkingStatus = d.IsSystemWorking == true ? "Working" : "Not Working",
                                DistrictName = distRepository.Get((long)d.DistrictId).DistrictName,
                                BlockName = blockRepository.Get((long)d.BlockId).BlockName,
                                VillageName = villageRepository.Get((long)d.VillageId).VillageName,
                                SiteName = siteRepository.Get((long)d.SiteId)?.SiteName ?? "Site Not Exist",
                                FaultRemark = d.OtherRemark,
                                AssignedTo = d.UpdatedBy,
                                //AssignedTo = d.AssignedTo == 0 ? "Not Assigned" : (userRepository.Get((long)d.AssignedTo)?.UserName ?? "Not Assigned"),
                                DayPassed = d.CreatedOn.HasValue ? (DateTime.Today - d.CreatedOn.Value).Days : 0,
                            })
                            .ToList();
                        }
                        else if (ProjectId == 14)
                        {
                            data = RVEDDGalreadyCompletedRepository
                            .ListAll(d => d.DistrictId == DistrictId && d.InspectionDate >= StartDate && d.InspectionDate <= EndDate)
                            .Select(d => new MonitoringDateWiseListModel
                            {
                                Id = d.Id,
                                SNo = sNo++,
                                ProjectId = (long)d.ProjectId,
                                ProjectFormId = d.Id,
                                ProjectName = ProjectDetails.Where(a => a.Id == d.ProjectId).FirstOrDefault().ProjectName,
                                SIName = d.SIName,
                                InspectedBy = d.UpdatedBy,
                                InspectionDate = d.InspectionDate,
                                WorkingStatus = d.IsSystemWorking == true ? "Working" : "Not Working",
                                DistrictName = distRepository.Get((long)d.DistrictId).DistrictName,
                                BlockName = blockRepository.Get((long)d.BlockId).BlockName,
                                VillageName = villageRepository.Get((long)d.VillageId).VillageName,
                                SiteName = siteRepository.Get((long)d.SiteId)?.SiteName ?? "Site Not Exist",
                                FaultRemark = d.IsSystemWorkingRemarks,
                                //AssignedTo = d.UpdatedBy,
                                AssignedTo = d.AssignedTo == 0 ? "Not Assigned" : (UserDetails.Where(a => a.Id == d.AssignedTo).FirstOrDefault()?.UserName ?? "Not Assigned"),
                                DayPassed = d.InspectionDate.HasValue ? (DateTime.Today - d.InspectionDate.Value).Days : 0,
                            })
                            .ToList();
                        }
                        else if (ProjectId == 15)
                        {
                            data = OTRVEDDGalreadyCompletedRepository
                            .ListAll(d => d.DistrictId == DistrictId && d.InspectionDate >= StartDate && d.InspectionDate <= EndDate)
                            .Select(d => new MonitoringDateWiseListModel
                            {
                                Id = d.Id,
                                SNo = sNo++,
                                ProjectId = (long)d.ProjectId,
                                ProjectFormId = d.Id,
                                ProjectName = ProjectDetails.Where(a => a.Id == d.ProjectId).FirstOrDefault().ProjectName,
                                SIName = d.SIName,
                                InspectedBy = d.UpdatedBy,
                                InspectionDate = d.InspectionDate,
                                WorkingStatus = d.IsSystemWorking == true ? "Working" : "Not Working",
                                DistrictName = distRepository.Get((long)d.DistrictId).DistrictName,
                                BlockName = blockRepository.Get((long)d.BlockId).BlockName,
                                VillageName = villageRepository.Get((long)d.VillageId).VillageName,
                                SiteName = siteRepository.Get((long)d.SiteId)?.SiteName ?? "Site Not Exist",
                                FaultRemark = d.IsSystemWorkingRemarks,
                                //AssignedTo = d.UpdatedBy,
                                AssignedTo = d.AssignedTo == 0 ? "Not Assigned" : (UserDetails.Where(a => a.Id == d.AssignedTo).FirstOrDefault()?.UserName ?? "Not Assigned"),
                                DayPassed = d.InspectionDate.HasValue ? (DateTime.Today - d.InspectionDate.Value).Days : 0,
                            })
                            .ToList();
                        }
                        else if (ProjectId == 16)
                        {
                            data = OGPPalreadyCompletedRepository
                            .ListAll(d => d.DistrictId == DistrictId && d.InspectionDate >= StartDate && d.InspectionDate <= EndDate)
                            .Select(d => new MonitoringDateWiseListModel
                            {
                                Id = d.Id,
                                SNo = sNo++,
                                ProjectId = (long)d.ProjectId,
                                ProjectFormId = d.Id,
                                ProjectName = ProjectDetails.Where(a => a.Id == d.ProjectId).FirstOrDefault().ProjectName,
                                SIName = d.SIName,
                                InspectedBy = d.UpdatedBy,
                                InspectionDate = d.InspectionDate,
                                WorkingStatus = d.IsSystemWorking == true ? "Working" : "Not Working",
                                DistrictName = distRepository.Get((long)d.DistrictId).DistrictName,
                                BlockName = blockRepository.Get((long)d.BlockId).BlockName,
                                VillageName = villageRepository.Get((long)d.VillageId).VillageName,
                                SiteName = siteRepository.Get((long)d.SiteId)?.SiteName ?? "Site Not Exist",
                                FaultRemark = d.IsSystemWorkingRemarks,
                                //AssignedTo = d.UpdatedBy,
                                AssignedTo = d.AssignedTo == 0 ? "Not Assigned" : (UserDetails.Where(a => a.Id == d.AssignedTo).FirstOrDefault()?.UserName ?? "Not Assigned"),
                                DayPassed = d.InspectionDate.HasValue ? (DateTime.Today - d.InspectionDate.Value).Days : 0,
                            })
                            .ToList();
                        }
                        else if (ProjectId == 17)
                        {
                            data = HMalreadyCompletedRepository
                            .ListAll(d => d.DistrictId == DistrictId && d.InspectionDate >= StartDate && d.InspectionDate <= EndDate)
                            .Select(d => new MonitoringDateWiseListModel
                            {
                                Id = d.Id,
                                SNo = sNo++,
                                ProjectId = (long)d.ProjectId,
                                ProjectFormId = d.Id,
                                ProjectName = ProjectDetails.Where(a => a.Id == d.ProjectId).FirstOrDefault().ProjectName,
                                SIName = d.SIName,
                                InspectedBy = d.UpdatedBy,
                                InspectionDate = d.InspectionDate,
                                WorkingStatus = d.IsSystemWorking == true ? "Working" : "Not Working",
                                DistrictName = distRepository.Get((long)d.DistrictId)?.DistrictName ?? "District Not Exist",
                                BlockName = blockRepository.Get((long)d.BlockId)?.BlockName ?? "Block Not Exist",
                                VillageName = villageRepository.Get((long)d.VillageId)?.VillageName ?? "Village Not Exist",
                                SiteName = siteRepository.Get((long)d.SiteId)?.SiteName ?? "Site Not Exist",
                                FaultRemark = "No Remark",
                                //AssignedTo = d.UpdatedBy,
                                AssignedTo = d.AssignedTo == 0 ? "Not Assigned" : (UserDetails.Where(a => a.Id == d.AssignedTo).FirstOrDefault()?.UserName ?? "Not Assigned"),
                                DayPassed = d.InspectionDate.HasValue ? (DateTime.Today - d.InspectionDate.Value).Days : 0,
                            })
                            .ToList();
                        }
                        else if (ProjectId == 18)
                        {
                            data = MMalreadyCompletedRepository
                            .ListAll(d => d.DistrictId == DistrictId && d.InspectionDate >= StartDate && d.InspectionDate <= EndDate)
                            .Select(d => new MonitoringDateWiseListModel
                            {
                                Id = d.Id,
                                SNo = sNo++,
                                ProjectId = (long)d.ProjectId,
                                ProjectFormId = d.Id,
                                ProjectName = ProjectDetails.Where(a => a.Id == d.ProjectId).FirstOrDefault().ProjectName,
                                SIName = d.SIName,
                                InspectedBy = d.UpdatedBy,
                                InspectionDate = d.InspectionDate,
                                WorkingStatus = d.IsSystemWorking == true ? "Working" : "Not Working",
                                DistrictName = distRepository.Get((long)d.DistrictId).DistrictName,
                                BlockName = blockRepository.Get((long)d.BlockId).BlockName,
                                VillageName = villageRepository.Get((long)d.VillageId).VillageName,
                                SiteName = siteRepository.Get((long)d.SiteId)?.SiteName ?? "Site Not Exist",
                                FaultRemark = "No Remark",
                                //AssignedTo = d.UpdatedBy,
                                AssignedTo = d.AssignedTo == 0 ? "Not Assigned" : (UserDetails.Where(a => a.Id == d.AssignedTo).FirstOrDefault()?.UserName ?? "Not Assigned"),
                                DayPassed = d.InspectionDate.HasValue ? (DateTime.Today - d.InspectionDate.Value).Days : 0,
                            })
                            .ToList();
                        }
                        else if (ProjectId == 19)
                        {

                        }
                        else if (ProjectId == 20)
                        {

                        }
                        else if (ProjectId == 21)
                        {

                        }
                        else if (ProjectId == 22)
                        {

                        }
                        else if (ProjectId == 23)
                        {

                        }
                    }
                }
                else
                {
                    if (ReportType == "InProgress")
                    {
                        if (ProjectId != 10)
                        {
                            data = inspectIPepository
                           .ListAll(d => d.DistrictId == DistrictId && d.ProjectId == ProjectId)
                           .Select(d => new MonitoringDateWiseListModel
                           {
                               Id = d.Id,
                               SNo = sNo++,
                               ProjectId = (long)d.ProjectId,
                               ProjectFormId = d.Id,
                               ProjectName = ProjectDetails.Where(a => a.Id == d.ProjectId).FirstOrDefault().ProjectName,
                               SIName = "SI Not Exist",
                               InspectedBy = d.UpdatedBy,
                               InspectionDate = d.InspectedOn,
                               WorkingStatus = d.IsComplete == true ? "Completed" : "Not Completed",
                               DistrictName = distRepository.Get((long)d.DistrictId).DistrictName,
                               BlockName = blockRepository.Get((long)d.BlockId).BlockName,
                               VillageName = villageRepository.Get((long)d.VillageId).VillageName,
                               SiteName = siteRepository.Get((long)d.SiteId)?.SiteName ?? "Site Not Exist",
                               FaultRemark = d.Remarks,
                               AssignedTo = d.InspectedBy == 0 ? "Not Assigned" : (UserDetails.Where(a => a.Id == d.InspectedBy).FirstOrDefault()?.UserName ?? "Not Assigned"),
                               DayPassed = d.InspectedOn.HasValue ? (DateTime.Today - d.InspectedOn.Value).Days : 0,
                           })
                           .ToList();
                        }
                        else
                        {
                            data = ssyInspectIPepository
                                .ListAll(d => d.DistrictId == DistrictId)
                                .Select(d => new MonitoringDateWiseListModel
                                {
                                    Id = d.Id,
                                    SNo = sNo++,
                                    ProjectId = (long)d.ProjectId,
                                    ProjectFormId = d.Id,
                                    ProjectName = ProjectDetails.Where(a => a.Id == d.ProjectId).FirstOrDefault().ProjectName,
                                    SIName = "SI Not Exist",
                                    InspectedBy = d.UpdatedBy,
                                    InspectionDate = d.InspectedOn,
                                    WorkingStatus = d.IsComplete == true ? "Completed" : "Not Completed",
                                    DistrictName = distRepository.Get((long)d.DistrictId).DistrictName,
                                    BlockName = blockRepository.Get((long)d.BlockId).BlockName,
                                    VillageName = villageRepository.Get((long)d.VillageId).VillageName,
                                    SiteName = "Site Not Exist",
                                    //SiteName = siteRepository.Get((long)d.SiteId)?.SiteName ?? "Site Not Exist",
                                    FaultRemark = d.Remarks,
                                    AssignedTo = d.InspectedBy == 0 ? "Not Assigned" : (UserDetails.Where(a => a.Id == d.InspectedBy).FirstOrDefault()?.UserName ?? "Not Assigned"),
                                    DayPassed = d.InspectedOn.HasValue ? (DateTime.Today - d.InspectedOn.Value).Days : 0,
                                })
                                .ToList();

                        }

                    }
                    else
                    {
                        if (ProjectId == 5 || ProjectId == 24)
                        {
                            data = bioGasalreadyCompletedRepository
                           .ListAll(d => d.DistrictId == DistrictId)
                           .Select(d => new MonitoringDateWiseListModel
                           {
                               Id = d.Id,
                               SNo = sNo++,
                               ProjectId = (long)d.ProjectId,
                               ProjectFormId = d.Id,
                               ProjectName = ProjectDetails.Where(a => a.Id == d.ProjectId).FirstOrDefault().ProjectName,
                               SIName = "SI Not Exist",
                               InspectedBy = d.UpdatedBy,
                               InspectionDate = d.InspectionDate,
                               WorkingStatus = d.IsSystemWorking == true ? "Working" : "Not Working",
                               DistrictName = distRepository.Get((long)d.DistrictId).DistrictName,
                               BlockName = blockRepository.Get((long)d.BlockId).BlockName,
                               VillageName = villageRepository.Get((long)d.VillageId).VillageName,
                               SiteName = siteRepository.Get((long)d.SiteId)?.SiteName ?? "Site Not Exist",
                               FaultRemark = d.Remarks,
                               AssignedTo = d.AssignedTo == 0 ? "Not Assigned" : (UserDetails.Where(a => a.Id == d.AssignedTo).FirstOrDefault()?.UserName ?? "Not Assigned"),
                               DayPassed = d.InspectionDate.HasValue ? (DateTime.Today - d.InspectionDate.Value).Days : 0,
                           })
                           .ToList();
                        }
                        else if (ProjectId == 7)
                        {
                            data = JJMalreadyCompletedRepository
                            .ListAll(d => d.DistrictId == DistrictId)
                            .Select(d => new MonitoringDateWiseListModel
                            {
                                Id = d.Id,
                                SNo = sNo++,
                                ProjectId = (long)d.ProjectId,
                                ProjectFormId = d.Id,
                                ProjectName = ProjectDetails.Where(a => a.Id == d.ProjectId).FirstOrDefault().ProjectName,
                                SIName = d.SIName,
                                InspectedBy = d.UpdatedBy,
                                InspectionDate = d.InspectionDate,
                                WorkingStatus = d.IsSystemWorking == true ? "Working" : "Not Working",
                                DistrictName = distRepository.Get((long)d.DistrictId).DistrictName,
                                BlockName = blockRepository.Get((long)d.BlockId).BlockName,
                                VillageName = villageRepository.Get((long)d.VillageId).VillageName,
                                SiteName = siteRepository.Get((long)d.SiteId)?.SiteName ?? "Site Not Exist",
                                FaultRemark = d.TechnicalFaultRemark,
                                AssignedTo = d.AssignedTo == 0 ? "Not Assigned" : (UserDetails.Where(a => a.Id == d.AssignedTo).FirstOrDefault()?.UserName ?? "Not Assigned"),
                                DayPassed = d.InspectionDate.HasValue ? (DateTime.Today - d.InspectionDate.Value).Days : 0,
                            })
                            .ToList();
                        }
                        else if (ProjectId == 8)
                        {
                            data = OTJJMalreadyCompletedRepository
                            .ListAll(d => d.DistrictId == DistrictId)
                            .Select(d => new MonitoringDateWiseListModel
                            {
                                Id = d.Id,
                                SNo = sNo++,
                                ProjectId = (long)d.ProjectId,
                                ProjectFormId = d.Id,
                                ProjectName = ProjectDetails.Where(a => a.Id == d.ProjectId).FirstOrDefault().ProjectName,
                                SIName = d.SIName,
                                InspectedBy = d.UpdatedBy,
                                InspectionDate = d.InspectionDate,
                                WorkingStatus = d.IsSystemWorking == true ? "Working" : "Not Working",
                                DistrictName = distRepository.Get((long)d.DistrictId).DistrictName,
                                BlockName = blockRepository.Get((long)d.BlockId).BlockName,
                                VillageName = villageRepository.Get((long)d.VillageId).VillageName,
                                SiteName = siteRepository.Get((long)d.SiteId)?.SiteName ?? "Site Not Exist",
                                FaultRemark = d.IsSystemWorkingRemark,
                                AssignedTo = d.AssignedTo == 0 ? "Not Assigned" : (UserDetails.Where(a => a.Id == d.AssignedTo).FirstOrDefault()?.UserName ?? "Not Assigned"),
                                DayPassed = d.InspectionDate.HasValue ? (DateTime.Today - d.InspectionDate.Value).Days : 0,
                            })
                            .ToList();
                        }
                        else if (ProjectId == 9)
                        {

                        }
                        else if (ProjectId == 10)
                        {
                            data = SSYalreadyCompletedRepository
                            .ListAll(d => d.DistrictId == DistrictId)
                            .Select(d => new MonitoringDateWiseListModel
                            {
                                Id = d.Id,
                                SNo = sNo++,
                                ProjectId = (long)d.ProjectId,
                                ProjectFormId = d.Id,
                                ProjectName = ProjectDetails.Where(a => a.Id == d.ProjectId).FirstOrDefault().ProjectName,
                                SIName = d.SIName,
                                InspectedBy = d.UpdatedBy,
                                InspectionDate = d.InspectionDate,
                                WorkingStatus = d.IsSystemWorking == true ? "Working" : "Not Working",
                                DistrictName = distRepository.Get((long)d.DistrictId).DistrictName,
                                BlockName = blockRepository.Get((long)d.BlockId).BlockName,
                                VillageName = villageRepository.Get((long)d.VillageId).VillageName,
                                SiteName = "Site Not Exist",
                                FaultRemark = d.IsSystemWorkingRemarks,
                                AssignedTo = d.AssignedTo == 0 ? "Not Assigned" : (UserDetails.Where(a => a.Id == d.AssignedTo).FirstOrDefault()?.UserName ?? "Not Assigned"),
                                DayPassed = d.InspectionDate.HasValue ? (DateTime.Today - d.InspectionDate.Value).Days : 0,
                            })
                            .ToList();
                        }
                        else if (ProjectId == 11)
                        {

                        }
                        else if (ProjectId == 12)
                        {
                            data = CMalreadyCompletedRepository
                            .ListAll(d => d.DistrictId == DistrictId)
                            .Select(d => new MonitoringDateWiseListModel
                            {
                                Id = d.Id,
                                SNo = sNo++,
                                ProjectId = (long)d.ProjectId,
                                ProjectFormId = d.Id,
                                ProjectName = ProjectDetails.Where(a => a.Id == d.ProjectId).FirstOrDefault().ProjectName,
                                SIName = "SI Not Exist",
                                InspectedBy = d.UpdatedBy,
                                InspectionDate = d.InspectionDate,
                                WorkingStatus = d.IsSystemWorking == true ? "Working" : "Not Working",
                                DistrictName = distRepository.Get((long)d.DistrictId).DistrictName,
                                BlockName = blockRepository.Get((long)d.BlockId).BlockName,
                                VillageName = villageRepository.Get((long)d.VillageId).VillageName,
                                SiteName = siteRepository.Get((long)d.SiteId)?.SiteName ?? "Site Not Exist",
                                FaultRemark = d.OtherRemark,
                                AssignedTo = d.UpdatedBy,
                                //AssignedTo = d.AssignedTo == 0 ? "Not Assigned" : (userRepository.Get((long)d.AssignedTo)?.UserName ?? "Not Assigned"),
                                DayPassed = d.CreatedOn.HasValue ? (DateTime.Today - d.CreatedOn.Value).Days : 0,
                            })
                            .ToList();
                        }
                        else if (ProjectId == 13)
                        {
                            data = CIalreadyCompletedRepository
                            .ListAll(d => d.DistrictId == DistrictId)
                            .Select(d => new MonitoringDateWiseListModel
                            {
                                Id = d.Id,
                                SNo = sNo++,
                                ProjectId = (long)d.ProjectId,
                                ProjectFormId = d.Id,
                                ProjectName = ProjectDetails.Where(a => a.Id == d.ProjectId).FirstOrDefault().ProjectName,
                                SIName = "SI Not Exist",
                                InspectedBy = d.UpdatedBy,
                                InspectionDate = d.InspectionDate,
                                WorkingStatus = d.IsSystemWorking == true ? "Working" : "Not Working",
                                DistrictName = distRepository.Get((long)d.DistrictId).DistrictName,
                                BlockName = blockRepository.Get((long)d.BlockId).BlockName,
                                VillageName = villageRepository.Get((long)d.VillageId).VillageName,
                                SiteName = siteRepository.Get((long)d.SiteId)?.SiteName ?? "Site Not Exist",
                                FaultRemark = d.OtherRemark,
                                AssignedTo = d.UpdatedBy,
                                //AssignedTo = d.AssignedTo == 0 ? "Not Assigned" : (userRepository.Get((long)d.AssignedTo)?.UserName ?? "Not Assigned"),
                                DayPassed = d.CreatedOn.HasValue ? (DateTime.Today - d.CreatedOn.Value).Days : 0,
                            })
                            .ToList();
                        }
                        else if (ProjectId == 14)
                        {
                            data = RVEDDGalreadyCompletedRepository
                            .ListAll(d => d.DistrictId == DistrictId)
                            .Select(d => new MonitoringDateWiseListModel
                            {
                                Id = d.Id,
                                SNo = sNo++,
                                ProjectId = (long)d.ProjectId,
                                ProjectFormId = d.Id,
                                ProjectName = ProjectDetails.Where(a => a.Id == d.ProjectId).FirstOrDefault().ProjectName,
                                SIName = d.SIName,
                                InspectedBy = d.UpdatedBy,
                                InspectionDate = d.InspectionDate,
                                WorkingStatus = d.IsSystemWorking == true ? "Working" : "Not Working",
                                DistrictName = distRepository.Get((long)d.DistrictId).DistrictName,
                                BlockName = blockRepository.Get((long)d.BlockId).BlockName,
                                VillageName = villageRepository.Get((long)d.VillageId).VillageName,
                                SiteName = siteRepository.Get((long)d.SiteId)?.SiteName ?? "Site Not Exist",
                                FaultRemark = d.IsSystemWorkingRemarks,
                                //AssignedTo = d.UpdatedBy,
                                AssignedTo = d.AssignedTo == 0 ? "Not Assigned" : (UserDetails.Where(a => a.Id == d.AssignedTo).FirstOrDefault()?.UserName ?? "Not Assigned"),
                                DayPassed = d.InspectionDate.HasValue ? (DateTime.Today - d.InspectionDate.Value).Days : 0,
                            })
                            .ToList();
                        }
                        else if (ProjectId == 15)
                        {
                            data = OTRVEDDGalreadyCompletedRepository
                            .ListAll(d => d.DistrictId == DistrictId)
                            .Select(d => new MonitoringDateWiseListModel
                            {
                                Id = d.Id,
                                SNo = sNo++,
                                ProjectId = (long)d.ProjectId,
                                ProjectFormId = d.Id,
                                ProjectName = ProjectDetails.Where(a => a.Id == d.ProjectId).FirstOrDefault().ProjectName,
                                SIName = d.SIName,
                                InspectedBy = d.UpdatedBy,
                                InspectionDate = d.InspectionDate,
                                WorkingStatus = d.IsSystemWorking == true ? "Working" : "Not Working",
                                DistrictName = distRepository.Get((long)d.DistrictId).DistrictName,
                                BlockName = blockRepository.Get((long)d.BlockId).BlockName,
                                VillageName = villageRepository.Get((long)d.VillageId).VillageName,
                                SiteName = siteRepository.Get((long)d.SiteId)?.SiteName ?? "Site Not Exist",
                                FaultRemark = d.IsSystemWorkingRemarks,
                                //AssignedTo = d.UpdatedBy,
                                AssignedTo = d.AssignedTo == 0 ? "Not Assigned" : (UserDetails.Where(a => a.Id == d.AssignedTo).FirstOrDefault()?.UserName ?? "Not Assigned"),
                                DayPassed = d.InspectionDate.HasValue ? (DateTime.Today - d.InspectionDate.Value).Days : 0,
                            })
                            .ToList();
                        }
                        else if (ProjectId == 16)
                        {
                            data = OGPPalreadyCompletedRepository
                            .ListAll(d => d.DistrictId == DistrictId)
                            .Select(d => new MonitoringDateWiseListModel
                            {
                                Id = d.Id,
                                SNo = sNo++,
                                ProjectId = (long)d.ProjectId,
                                ProjectFormId = d.Id,
                                ProjectName = ProjectDetails.Where(a => a.Id == d.ProjectId).FirstOrDefault().ProjectName,
                                SIName = d.SIName,
                                InspectedBy = d.UpdatedBy,
                                InspectionDate = d.InspectionDate,
                                WorkingStatus = d.IsSystemWorking == true ? "Working" : "Not Working",
                                DistrictName = distRepository.Get((long)d.DistrictId).DistrictName,
                                BlockName = blockRepository.Get((long)d.BlockId).BlockName,
                                VillageName = villageRepository.Get((long)d.VillageId).VillageName,
                                SiteName = siteRepository.Get((long)d.SiteId)?.SiteName ?? "Site Not Exist",
                                FaultRemark = d.IsSystemWorkingRemarks,
                                //AssignedTo = d.UpdatedBy,
                                AssignedTo = d.AssignedTo == 0 ? "Not Assigned" : (UserDetails.Where(a => a.Id == d.AssignedTo).FirstOrDefault()?.UserName ?? "Not Assigned"),
                                DayPassed = d.InspectionDate.HasValue ? (DateTime.Today - d.InspectionDate.Value).Days : 0,
                            })
                            .ToList();
                        }
                        else if (ProjectId == 17)
                        {
                            data = HMalreadyCompletedRepository
                            .ListAll(d => d.DistrictId == DistrictId)
                            .Select(d => new MonitoringDateWiseListModel
                            {
                                Id = d.Id,
                                SNo = sNo++,
                                ProjectId = (long)d.ProjectId,
                                ProjectFormId = d.Id,
                                ProjectName = ProjectDetails.Where(a => a.Id == d.ProjectId).FirstOrDefault().ProjectName,
                                SIName = d.SIName,
                                InspectedBy = d.UpdatedBy,
                                InspectionDate = d.InspectionDate,
                                WorkingStatus = d.IsSystemWorking == true ? "Working" : "Not Working",
                                DistrictName = distRepository.Get((long)d.DistrictId)?.DistrictName ?? "District Not Exist",
                                BlockName = blockRepository.Get((long)d.BlockId)?.BlockName ?? "Block Not Exist",
                                VillageName = villageRepository.Get((long)d.VillageId)?.VillageName ?? "Village Not Exist",
                                SiteName = siteRepository.Get((long)d.SiteId)?.SiteName ?? "Site Not Exist",
                                FaultRemark = "No Remark",
                                //AssignedTo = d.UpdatedBy,
                                AssignedTo = d.AssignedTo == 0 ? "Not Assigned" : (UserDetails.Where(a => a.Id == d.AssignedTo).FirstOrDefault()?.UserName ?? "Not Assigned"),
                                DayPassed = d.InspectionDate.HasValue ? (DateTime.Today - d.InspectionDate.Value).Days : 0,
                            })
                            .ToList();
                        }
                        else if (ProjectId == 18)
                        {
                            data = MMalreadyCompletedRepository
                            .ListAll(d => d.DistrictId == DistrictId)
                            .Select(d => new MonitoringDateWiseListModel
                            {
                                Id = d.Id,
                                SNo = sNo++,
                                ProjectId = (long)d.ProjectId,
                                ProjectFormId = d.Id,
                                ProjectName = ProjectDetails.Where(a => a.Id == d.ProjectId).FirstOrDefault().ProjectName,
                                SIName = d.SIName,
                                InspectedBy = d.UpdatedBy,
                                InspectionDate = d.InspectionDate,
                                WorkingStatus = d.IsSystemWorking == true ? "Working" : "Not Working",
                                DistrictName = distRepository.Get((long)d.DistrictId).DistrictName,
                                BlockName = blockRepository.Get((long)d.BlockId).BlockName,
                                VillageName = villageRepository.Get((long)d.VillageId).VillageName,
                                SiteName = siteRepository.Get((long)d.SiteId)?.SiteName ?? "Site Not Exist",
                                FaultRemark = "No Remark",
                                //AssignedTo = d.UpdatedBy,
                                AssignedTo = d.AssignedTo == 0 ? "Not Assigned" : (UserDetails.Where(a => a.Id == d.AssignedTo).FirstOrDefault()?.UserName ?? "Not Assigned"),
                                DayPassed = d.InspectionDate.HasValue ? (DateTime.Today - d.InspectionDate.Value).Days : 0,
                            })
                            .ToList();
                        }
                        else if (ProjectId == 19)
                        {

                        }
                        else if (ProjectId == 20)
                        {

                        }
                        else if (ProjectId == 21)
                        {

                        }
                        else if (ProjectId == 22)
                        {

                        }
                        else if (ProjectId == 23)
                        {

                        }
                    }
                }
            }
            else
            {

            }
            return data;
        }

        public List<UserActivityModel> GetUserActivity(long DistrictId, DateTime StartDate, DateTime EndDate)
        {
            List<UserActivityModel> data = new();
            UserActivityModel result = new();
            var HeadofficeUsers = userRepository.ListAll(a => a.ZonalId == 0 || a.ZonalId != -1);
            var UserList = userRepository.ListAll(d => d.DistrictId == DistrictId && d.ZonalId != 0 && d.ZonalId == -1);
            var JJMUsers = JJMalreadyCompletedRepository.ListAll(d => d.DistrictId == DistrictId && d.InspectionDate >= StartDate && d.InspectionDate <= EndDate).ToList();
            result.Id = 1;
            result.ActiveUserCount = JJMUsers.Where(a => !HeadofficeUsers.Any(x => x.Id == a.UserId)).Select(a => a.UserId).Distinct().Count();
            // result.NotActiveUserCount = UserList.Where(a => !JJMUsers.Any(b => b.UserId == a.Id) && !HeadofficeUsers.Any(x => x.Id == a.Id)).Count();
            var filteredUserList = UserList.Where(a => !JJMUsers.Any(b => b.UserId == a.Id) && !HeadofficeUsers.Any(x => x.Id == a.Id)).ToList();

            // Count users in filteredUserList
            result.NotActiveUserCount = filteredUserList.Count;
            result.ProjectName = "JJM ";
            result.DsitrictwiseUsercount = UserList.Count;
            data.Add(result);
            return data;
        }
        public List<TblSite> GetSiteByProject(long ProjectId)
        {
            List<TblSite> sites = new();
            List<long> SiteIds = new();
            if (ProjectId == 5 || ProjectId == 24)
            {
                SiteIds = bioGasalreadyCompletedRepository.ListAll().Select(a => (long)a.SiteId).ToList();
            }
            else if (ProjectId == 7)
            {
                SiteIds = JJMalreadyCompletedRepository.ListAll().Select(a => (long)a.SiteId).ToList();
            }
            else if (ProjectId == 8)
            {
                SiteIds = OTJJMalreadyCompletedRepository.ListAll().Select(a => (long)a.SiteId).ToList();
            }
            else if (ProjectId == 9)
            {
                //SiteIds = SolarRO.ListAll().Select(a => (long)a.SiteId).ToList();
            }
            else if (ProjectId == 10)
            {
                SiteIds = SSYalreadyCompletedRepository.ListAll().Select(a => (long)a.SiteId).ToList();

            }
            else if (ProjectId == 7)
            {

            }
            else if (ProjectId == 7)
            {

            }
            else if (ProjectId == 7)
            {

            }
            else if (ProjectId == 7)
            {

            }
            else if (ProjectId == 7)
            {

            }
            else if (ProjectId == 7)
            {

            }
            else if (ProjectId == 7)
            {

            }
            else if (ProjectId == 7)
            {

            }
            else if (ProjectId == 7)
            {

            }
            else if (ProjectId == 7)
            {

            }
            else if (ProjectId == 7)
            {

            }
            else if (ProjectId == 7)
            {

            }
            else if (ProjectId == 7)
            {

            }
            else if (ProjectId == 7)
            {

            }
            else if (ProjectId == 7)
            {

            }
            else if (ProjectId == 7)
            {

            }
            else if (ProjectId == 7)
            {

            }
            else if (ProjectId == 7)
            {

            }
            else if (ProjectId == 7)
            {

            }
            else if (ProjectId == 7)
            {

            }
            else if (ProjectId == 7)
            {

            }
            else if (ProjectId == 7)
            {

            }
            else if (ProjectId == 7)
            {

            }
            else if (ProjectId == 7)
            {

            }
            else if (ProjectId == 7)
            {

            }
            else if (ProjectId == 7)
            {

            }
            else if (ProjectId == 7)
            {

            }
            else if (ProjectId == 7)
            {

            }
            else if (ProjectId == 7)
            {

            }
            else if (ProjectId == 7)
            {

            }
            return sites;
        }
        //Admin
        public List<VwProjectWorkingCountModel> GetVwProjectDetailwithCount(long ParentId, long UserId)
        {
            List<VwProjectWorkingCountModel> data = new();

            var districtList = GetAdminPanelDistrictList(UserId);
            var districtIds = districtList.Select(dl => dl.Id).ToList();

            if (ParentId == 1)
            {
                var JJM = JJMalreadyCompletedRepository.ListAll(d => districtIds.Contains((long)d.DistrictId));
                VwProjectWorkingCountModel jjmDetail = new();

                jjmDetail.ProjectId = 7;//(long)JJM.FirstOrDefault().ProjectId;
                jjmDetail.Id = ParentId;
                jjmDetail.ProjectName = "JJM";//projectRepository.Get(p => p.Id == (long)JJM.FirstOrDefault().ProjectId).ProjectName;
                jjmDetail.WorkingProjectCount = JJM.Count(a => a.IsSystemWorking == true);
                jjmDetail.NonWorkingProjectCount = JJM.Count(a => a.IsSystemWorking == false);
                data.Add(jjmDetail);


                var OTJJM = OTJJMalreadyCompletedRepository.ListAll(d => districtIds.Contains((long)d.DistrictId));
                VwProjectWorkingCountModel otjjmDetail = new();

                otjjmDetail.ProjectId = 8;//(long)OTJJM.FirstOrDefault().ProjectId;
                otjjmDetail.Id = ParentId;
                otjjmDetail.ProjectName = "Other Than JJM";//projectRepository.Get(p => p.Id == (long)OTJJM.FirstOrDefault().ProjectId).ProjectName;
                otjjmDetail.WorkingProjectCount = OTJJM.Count(a => a.IsSystemWorking == true);
                otjjmDetail.NonWorkingProjectCount = OTJJM.Count(a => a.IsSystemWorking == false);
                data.Add(otjjmDetail);


                //var SRO = SROalreadyCompletedRepository.ListAll();
                VwProjectWorkingCountModel sroDetail = new();

                sroDetail.ProjectId = 9; //(long)SRO.FirstOrDefault().ProjectId;
                sroDetail.Id = 1;// ParentId;
                sroDetail.ProjectName = "Solar RO";//projectRepository.Get(p => p.Id == (long)SRO.FirstOrDefault().ProjectId).ProjectName;
                sroDetail.WorkingProjectCount = 0;//SRO.Count(a => a.IsSystemWorking == true);
                sroDetail.NonWorkingProjectCount = 0; //SRO.Count(a => a.IsSystemWorking == false);
                data.Add(sroDetail);
            }
            else if (ParentId == 2)
            {
                var SSY = SSYalreadyCompletedRepository.ListAll(d => districtIds.Contains((long)d.DistrictId));
                VwProjectWorkingCountModel SSYDetail = new();

                //SSYDetail.ProjectId = (long)SSY.FirstOrDefault().ProjectId;
                SSYDetail.ProjectId = 10;
                SSYDetail.Id = ParentId;
                //SSYDetail.ProjectName = projectRepository.Get(p => p.Id == (long)SSY.FirstOrDefault().ProjectId).ProjectName;
                SSYDetail.ProjectName = "SSY";//projectRepository.Get(p => p.Id == 10).ProjectName;
                SSYDetail.WorkingProjectCount = SSY.Count(a => a.IsSystemWorking == true);
                SSYDetail.NonWorkingProjectCount = SSY.Count(a => a.IsSystemWorking == false);
                data.Add(SSYDetail);


                //var OSP = OSPalreadyCompletedRepository.ListAll();
                VwProjectWorkingCountModel ospDetail = new();
                ospDetail.ProjectId = 11; //(long)OSP.FirstOrDefault().ProjectId;
                ospDetail.Id = 1;// ParentId;
                ospDetail.ProjectName = "Other Solar Pump";//projectRepository.Get(p => p.Id == (long)OSP.FirstOrDefault().ProjectId).ProjectName;
                ospDetail.WorkingProjectCount = 0;//OSP.Count(a => a.IsSystemWorking == true);
                ospDetail.NonWorkingProjectCount = 0; //OSP.Count(a => a.IsSystemWorking == false);
                data.Add(ospDetail);

                var CMGGY = CMalreadyCompletedRepository.ListAll(d => districtIds.Contains((long)d.DistrictId));
                VwProjectWorkingCountModel CMGGYDetail = new();

                CMGGYDetail.ProjectId = 12;//(long)CMGGY.FirstOrDefault().ProjectId;
                CMGGYDetail.Id = ParentId;
                CMGGYDetail.ProjectName = "CM Gaon Ganga Yojana";//projectRepository.Get(p => p.Id == (long)CMGGY.FirstOrDefault().ProjectId).ProjectName;
                CMGGYDetail.WorkingProjectCount = CMGGY.Count(a => a.IsSystemWorking == true);
                CMGGYDetail.NonWorkingProjectCount = CMGGY.Count(a => a.IsSystemWorking == false);
                data.Add(CMGGYDetail);


                var CI = CIalreadyCompletedRepository.ListAll(d => districtIds.Contains((long)d.DistrictId));
                VwProjectWorkingCountModel CIDetail = new();

                CIDetail.ProjectId = 13;//(long)CI.FirstOrDefault().ProjectId;
                CIDetail.Id = ParentId;
                CIDetail.ProjectName = "Community Irrigation";//projectRepository.Get(p => p.Id == (long)CI.FirstOrDefault().ProjectId).ProjectName;
                CIDetail.WorkingProjectCount = CI.Count(a => a.IsSystemWorking == true);
                CIDetail.NonWorkingProjectCount = CI.Count(a => a.IsSystemWorking == false);
                data.Add(CIDetail);


            }
            else if (ParentId == 3)
            {
                var RVEDDG = RVEDDGalreadyCompletedRepository.ListAll(d => districtIds.Contains((long)d.DistrictId));
                VwProjectWorkingCountModel RVEDDGDetail = new();

                RVEDDGDetail.ProjectId = 14;//(long)RVEDDG.FirstOrDefault().ProjectId;
                RVEDDGDetail.Id = ParentId;
                RVEDDGDetail.ProjectName = "RVE DDG Monitoring";//projectRepository.Get(p => p.Id == (long)RVEDDG.FirstOrDefault().ProjectId).ProjectName;
                RVEDDGDetail.WorkingProjectCount = RVEDDG.Count(a => a.IsSystemWorking == true);
                RVEDDGDetail.NonWorkingProjectCount = RVEDDG.Count(a => a.IsSystemWorking == false);
                data.Add(RVEDDGDetail);


                var OTRVEDDG = OTRVEDDGalreadyCompletedRepository.ListAll(d => districtIds.Contains((long)d.DistrictId));
                VwProjectWorkingCountModel OTRVEDDGDetail = new();

                OTRVEDDGDetail.ProjectId = 15;//(long)OTRVEDDG.FirstOrDefault().ProjectId;
                OTRVEDDGDetail.Id = ParentId;
                OTRVEDDGDetail.ProjectName = "RVE DDG - Off Grid";//projectRepository.Get(p => p.Id == (long)OTRVEDDG.FirstOrDefault().ProjectId).ProjectName;
                OTRVEDDGDetail.WorkingProjectCount = OTRVEDDG.Count(a => a.IsSystemWorking == true);
                OTRVEDDGDetail.NonWorkingProjectCount = OTRVEDDG.Count(a => a.IsSystemWorking == false);
                data.Add(OTRVEDDGDetail);


                var OGPP = OGPPalreadyCompletedRepository.ListAll(d => districtIds.Contains((long)d.DistrictId));
                VwProjectWorkingCountModel OGPPDetail = new();

                OGPPDetail.ProjectId = 16; //(long)OGPP.FirstOrDefault().ProjectId;
                OGPPDetail.Id = ParentId;
                OGPPDetail.ProjectName = "On Grid Power Plant";//projectRepository.Get(p => p.Id == (long)OGPP.FirstOrDefault().ProjectId).ProjectName;
                OGPPDetail.WorkingProjectCount = OGPP.Count(a => a.IsSystemWorking == true);
                OGPPDetail.NonWorkingProjectCount = OGPP.Count(a => a.IsSystemWorking == false);
                data.Add(OGPPDetail);

            }
            else if (ParentId == 4)
            {
                var HM = HMalreadyCompletedRepository.ListAll(d => districtIds.Contains((long)d.DistrictId));
                VwProjectWorkingCountModel HMDetail = new();

                HMDetail.ProjectId = 17;//(long)HM.FirstOrDefault().ProjectId;
                HMDetail.Id = ParentId;
                HMDetail.ProjectName = "High Mast";//projectRepository.Get(p => p.Id == (long)HM.FirstOrDefault().ProjectId).ProjectName;
                HMDetail.WorkingProjectCount = HM.Count(a => a.IsSystemWorking == true);
                HMDetail.NonWorkingProjectCount = HM.Count(a => a.IsSystemWorking == false);
                data.Add(HMDetail);

                var MM = MMalreadyCompletedRepository.ListAll(d => districtIds.Contains((long)d.DistrictId));
                VwProjectWorkingCountModel MMDetail = new();

                MMDetail.ProjectId = 18;//(long)MM.FirstOrDefault().ProjectId;
                MMDetail.Id = ParentId;
                MMDetail.ProjectName = "Mini Mast";//projectRepository.Get(p => p.Id == (long)MM.FirstOrDefault().ProjectId).ProjectName;
                MMDetail.WorkingProjectCount = MM.Count(a => a.IsSystemWorking == true);
                MMDetail.NonWorkingProjectCount = MM.Count(a => a.IsSystemWorking == false);
                data.Add(MMDetail);


                //var SL = SLalreadyCompletedRepository.ListAll();
                VwProjectWorkingCountModel SLDetail = new();

                SLDetail.ProjectId = 19;//(long)OSP.FirstOrDefault().ProjectId;
                SLDetail.Id = 1;// ParentId;
                SLDetail.ProjectName = "Street Light";//projectRepository.Get(p => p.Id == (long)SL.FirstOrDefault().ProjectId).ProjectName;
                SLDetail.WorkingProjectCount = 0;//SL.Count(a => a.IsSystemWorking == true);
                SLDetail.NonWorkingProjectCount = 0; //SL.Count(a => a.IsSystemWorking == false);
                data.Add(SLDetail);
            }
            else if (ParentId == 5)
            {
                var Biogas = bioGasalreadyCompletedRepository.ListAll(d => districtIds.Contains((long)d.DistrictId));
                VwProjectWorkingCountModel BiogasDetail = new();

                BiogasDetail.ProjectId = 5; //(long)Biogas.FirstOrDefault().ProjectId;
                BiogasDetail.Id = ParentId;
                BiogasDetail.ProjectName = "Bio Gas";//projectRepository.Get(p => p.Id == (long)Biogas.FirstOrDefault().ProjectId).ProjectName;
                BiogasDetail.WorkingProjectCount = Biogas.Count(a => a.IsSystemWorking == true);
                BiogasDetail.NonWorkingProjectCount = Biogas.Count(a => a.IsSystemWorking == false);
                data.Add(BiogasDetail);


            }
            else if (ParentId == 6)
            {
                //var CS = CSalreadyCompletedRepository.ListAll();
                //var CS = CSalreadyCompletedRepository.ListAll();
                VwProjectWorkingCountModel CSDetail = new();
                CSDetail.ProjectId = 21; //(long)CS.FirstOrDefault().ProjectId;
                CSDetail.Id = 1;// ParentId;
                CSDetail.ProjectName = "Cold Storage";//projectRepository.Get(p => p.Id == (long)CS.FirstOrDefault().ProjectId).ProjectName;
                CSDetail.WorkingProjectCount = 0;//CS.Count(a => a.IsSystemWorking == true);
                CSDetail.NonWorkingProjectCount = 0; //CS.Count(a => a.IsSystemWorking == false);
                data.Add(CSDetail);
            }
            return data;
        }

        public List<DistrictWiseAllProjectCountsModel> GetDistrictWiseAllProjectCount1(long UserId, DateTime StartDate, DateTime EndDate, int filterStatus)
        {
            List<DistrictWiseAllProjectCountsModel> result = new List<DistrictWiseAllProjectCountsModel>();
            List<TblDistrict> districts = new List<TblDistrict>();
            var user = userRepository.Get(UserId);

            if (user != null)
            {
                if (user.ZonalId == 0)
                {
                    districts = distRepository.ListAll();
                }
                else if (user.ZonalId == -1)
                {
                    districts = distRepository.ListAll(d => d.Id == user.DistrictId);
                }
                else
                {
                    var zonalList = userRepository.ListAll(d => d.MobileNumber == user.MobileNumber).Select(d => d.ZonalId).ToList();
                    var districtListbyZonalId = DLRepository.ListAll(d => zonalList.Contains(d.ZonalId)).Select(d => d.DistrictId).ToList();
                    districts = distRepository.ListAll(d => districtListbyZonalId.Contains(d.Id));
                }

                var bioGasProjects = bioGasalreadyCompletedRepository.ListAll();
                var jjmProjects = JJMalreadyCompletedRepository.ListAll();
                var otherThanJJMProjects = OTJJMalreadyCompletedRepository.ListAll();
                var ssyProjects = SSYalreadyCompletedRepository.ListAll();
                var cmYojnaProjects = CMalreadyCompletedRepository.ListAll();
                var communityIrrigationProjects = CIalreadyCompletedRepository.ListAll();
                var rveddgProjects = RVEDDGalreadyCompletedRepository.ListAll();
                var otherRVEDDGProjects = OTRVEDDGalreadyCompletedRepository.ListAll();
                var onGridProjects = OGPPalreadyCompletedRepository.ListAll();
                var highMastProjects = HMalreadyCompletedRepository.ListAll();
                var miniMastProjects = MMalreadyCompletedRepository.ListAll();

                if (filterStatus == 1)
                {
                    bioGasProjects = bioGasProjects.Where(p => p.InspectionDate >= StartDate && p.InspectionDate <= EndDate).ToList();
                    jjmProjects = jjmProjects.Where(p => p.InspectionDate >= StartDate && p.InspectionDate <= EndDate).ToList();
                    otherThanJJMProjects = otherThanJJMProjects.Where(p => p.InspectionDate >= StartDate && p.InspectionDate <= EndDate).ToList();
                    ssyProjects = ssyProjects.Where(p => p.InspectionDate >= StartDate && p.InspectionDate <= EndDate).ToList();
                    cmYojnaProjects = cmYojnaProjects.Where(p => p.InspectionDate >= StartDate && p.InspectionDate <= EndDate).ToList();
                    communityIrrigationProjects = communityIrrigationProjects.Where(p => p.InspectionDate >= StartDate && p.InspectionDate <= EndDate).ToList();
                    rveddgProjects = rveddgProjects.Where(p => p.InspectionDate >= StartDate && p.InspectionDate <= EndDate).ToList();
                    otherRVEDDGProjects = otherRVEDDGProjects.Where(p => p.InspectionDate >= StartDate && p.InspectionDate <= EndDate).ToList();
                    onGridProjects = onGridProjects.Where(p => p.InspectionDate >= StartDate && p.InspectionDate <= EndDate).ToList();
                    highMastProjects = highMastProjects.Where(p => p.InspectionDate >= StartDate && p.InspectionDate <= EndDate).ToList();
                    miniMastProjects = miniMastProjects.Where(p => p.InspectionDate >= StartDate && p.InspectionDate <= EndDate).ToList();
                }

                result = districts.Select(d => new DistrictWiseAllProjectCountsModel
                {
                    Id = d.Id,
                    AreaName = d.DistrictName,
                    BioGasProjectCount = bioGasProjects.Count(p => p.DistrictId == d.Id),
                    JJMProjectCount = jjmProjects.Count(p => p.DistrictId == d.Id),
                    OtherThanJJMProjectCount = otherThanJJMProjects.Count(p => p.DistrictId == d.Id),
                    SSYProjectCount = ssyProjects.Count(p => p.DistrictId == d.Id),
                    CMYojnaProjectCount = cmYojnaProjects.Count(p => p.DistrictId == d.Id),
                    CommunityIrrigationProjectCount = communityIrrigationProjects.Count(p => p.DistrictId == d.Id),
                    RVEDDProjectCount = rveddgProjects.Count(p => p.DistrictId == d.Id),
                    OtherRVEDDProjectCount = otherRVEDDGProjects.Count(p => p.DistrictId == d.Id),
                    OnGridProjectCount = onGridProjects.Count(p => p.DistrictId == d.Id),
                    HighMastProjectCount = highMastProjects.Count(p => p.DistrictId == d.Id),
                    MiniMastProjectCount = miniMastProjects.Count(p => p.DistrictId == d.Id),
                    TotalProjectCount = bioGasProjects.Count(p => p.DistrictId == d.Id) +
                                        jjmProjects.Count(p => p.DistrictId == d.Id) +
                                        otherThanJJMProjects.Count(p => p.DistrictId == d.Id) +
                                        ssyProjects.Count(p => p.DistrictId == d.Id) +
                                        cmYojnaProjects.Count(p => p.DistrictId == d.Id) +
                                        communityIrrigationProjects.Count(p => p.DistrictId == d.Id) +
                                        rveddgProjects.Count(p => p.DistrictId == d.Id) +
                                        otherRVEDDGProjects.Count(p => p.DistrictId == d.Id) +
                                        onGridProjects.Count(p => p.DistrictId == d.Id) +
                                        highMastProjects.Count(p => p.DistrictId == d.Id) +
                                        miniMastProjects.Count(p => p.DistrictId == d.Id)
                    // Add more counts as needed and sum them for total
                }).ToList();
            }

            return result;
        }

        public List<DistrictWiseAllProjectCountsModel> GetDistrictWiseAllProjectCount(long UserId, DateTime StartDate, DateTime EndDate, int filterStatus)
        {
            var result = new List<DistrictWiseAllProjectCountsModel>();
            var user = userRepository.Get(UserId);

            if (user == null)
                return result;

            List<TblDistrict> districts;

            // Determine the list of districts based on the user's ZonalId and DistrictId
            if (user.ZonalId == 0)
            {
                districts = distRepository.ListAll();
            }
            else if (user.ZonalId == -1)
            {
                districts = distRepository.ListAll(d => d.Id == user.DistrictId);
            }
            else
            {
                var zonalIds = userRepository.ListAll(d => d.MobileNumber == user.MobileNumber)
                                              .Select(d => d.ZonalId).ToList();
                var districtIds = DLRepository.ListAll(d => zonalIds.Contains(d.ZonalId))
                                              .Select(d => d.DistrictId).ToList();
                districts = distRepository.ListAll(d => districtIds.Contains(d.Id));
            }

            // If filterStatus is 1, filter by date range; otherwise, count all projects
            result = districts.Select(d => new DistrictWiseAllProjectCountsModel
            {
                Id = d.Id,
                AreaName = d.DistrictName,
                BioGasProjectCount = bioGasalreadyCompletedRepository.Count(p => p.DistrictId == d.Id && (filterStatus != 1 || (p.InspectionDate >= StartDate && p.InspectionDate <= EndDate))),
                JJMProjectCount = JJMalreadyCompletedRepository.Count(p => p.DistrictId == d.Id && (filterStatus != 1 || (p.InspectionDate >= StartDate && p.InspectionDate <= EndDate))),
                OtherThanJJMProjectCount = OTJJMalreadyCompletedRepository.Count(p => p.DistrictId == d.Id && (filterStatus != 1 || (p.InspectionDate >= StartDate && p.InspectionDate <= EndDate))),
                SSYProjectCount = SSYalreadyCompletedRepository.Count(p => p.DistrictId == d.Id && (filterStatus != 1 || (p.InspectionDate >= StartDate && p.InspectionDate <= EndDate))),
                CMYojnaProjectCount = CMalreadyCompletedRepository.Count(p => p.DistrictId == d.Id && (filterStatus != 1 || (p.InspectionDate >= StartDate && p.InspectionDate <= EndDate))),
                CommunityIrrigationProjectCount = CIalreadyCompletedRepository.Count(p => p.DistrictId == d.Id && (filterStatus != 1 || (p.InspectionDate >= StartDate && p.InspectionDate <= EndDate))),
                RVEDDProjectCount = RVEDDGalreadyCompletedRepository.Count(p => p.DistrictId == d.Id && (filterStatus != 1 || (p.InspectionDate >= StartDate && p.InspectionDate <= EndDate))),
                OtherRVEDDProjectCount = OTRVEDDGalreadyCompletedRepository.Count(p => p.DistrictId == d.Id && (filterStatus != 1 || (p.InspectionDate >= StartDate && p.InspectionDate <= EndDate))),
                OnGridProjectCount = OGPPalreadyCompletedRepository.Count(p => p.DistrictId == d.Id && (filterStatus != 1 || (p.InspectionDate >= StartDate && p.InspectionDate <= EndDate))),
                HighMastProjectCount = HMalreadyCompletedRepository.Count(p => p.DistrictId == d.Id && (filterStatus != 1 || (p.InspectionDate >= StartDate && p.InspectionDate <= EndDate))),
                MiniMastProjectCount = MMalreadyCompletedRepository.Count(p => p.DistrictId == d.Id && (filterStatus != 1 || (p.InspectionDate >= StartDate && p.InspectionDate <= EndDate))),
                TotalProjectCount = bioGasalreadyCompletedRepository.Count(p => p.DistrictId == d.Id && (filterStatus != 1 || (p.InspectionDate >= StartDate && p.InspectionDate <= EndDate))) +
                                    JJMalreadyCompletedRepository.Count(p => p.DistrictId == d.Id && (filterStatus != 1 || (p.InspectionDate >= StartDate && p.InspectionDate <= EndDate))) +
                                    OTJJMalreadyCompletedRepository.Count(p => p.DistrictId == d.Id && (filterStatus != 1 || (p.InspectionDate >= StartDate && p.InspectionDate <= EndDate))) +
                                    SSYalreadyCompletedRepository.Count(p => p.DistrictId == d.Id && (filterStatus != 1 || (p.InspectionDate >= StartDate && p.InspectionDate <= EndDate))) +
                                    CMalreadyCompletedRepository.Count(p => p.DistrictId == d.Id && (filterStatus != 1 || (p.InspectionDate >= StartDate && p.InspectionDate <= EndDate))) +
                                    CIalreadyCompletedRepository.Count(p => p.DistrictId == d.Id && (filterStatus != 1 || (p.InspectionDate >= StartDate && p.InspectionDate <= EndDate))) +
                                    RVEDDGalreadyCompletedRepository.Count(p => p.DistrictId == d.Id && (filterStatus != 1 || (p.InspectionDate >= StartDate && p.InspectionDate <= EndDate))) +
                                    OTRVEDDGalreadyCompletedRepository.Count(p => p.DistrictId == d.Id && (filterStatus != 1 || (p.InspectionDate >= StartDate && p.InspectionDate <= EndDate))) +
                                    OGPPalreadyCompletedRepository.Count(p => p.DistrictId == d.Id && (filterStatus != 1 || (p.InspectionDate >= StartDate && p.InspectionDate <= EndDate))) +
                                    HMalreadyCompletedRepository.Count(p => p.DistrictId == d.Id && (filterStatus != 1 || (p.InspectionDate >= StartDate && p.InspectionDate <= EndDate))) +
                                    MMalreadyCompletedRepository.Count(p => p.DistrictId == d.Id && (filterStatus != 1 || (p.InspectionDate >= StartDate && p.InspectionDate <= EndDate)))
            }).ToList();

            return result;
        }

        public List<DownloadProjectReportModel> DownloadProjectReport(long ProjectId, long DistrictId, DateTime StartDate, DateTime EndDate, long UserId)
        {
            var data = new List<DownloadProjectReportModel>();
            int SerialNumber = 1;
            var districtList = GetAdminPanelDistrictList(UserId);
            var districtIds = districtList.Select(dl => dl.Id).ToList();

            if (ProjectId == 0)
            {
                if (DistrictId == 0)
                {
                    var jjmData = JJMalreadyCompletedRepository
                                .ListAll(d => districtIds.Contains((long)d.DistrictId) && d.InspectionDate >= StartDate && d.InspectionDate <= EndDate)
                                .Select(d => new DownloadProjectReportModel
                                {
                                    Id = d.Id,
                                    SNo = SerialNumber++,
                                    ProjectName = "Jal Jivan Mission",
                                    DistrictName = distRepository.Get((long)d.DistrictId).DistrictName,
                                    BlockName = blockRepository.Get((long)d.BlockId).BlockName,
                                    VillageName = villageRepository.Get((long)d.VillageId).VillageName,
                                    SiteName = siteRepository.Get((long)d.SiteId)?.SiteName ?? "Site Not Exist",
                                    SIName = sIRepository.Get((long)d.SIId)?.SIName ?? "SI Not Exist",
                                    InspectionDoneBy = d.UpdatedBy,
                                    InspectionDate = d.InspectionDate,
                                    WorkingStatus = d.IsSystemWorking == true ? "Working" : "Not Working",
                                    FaultyRemark = d.TechnicalFaultRemark

                                })
                                .ToList();

                    var otjjmData = OTJJMalreadyCompletedRepository
                        .ListAll(d => districtIds.Contains((long)d.DistrictId) && d.InspectionDate >= StartDate && d.InspectionDate <= EndDate)
                        .Select(d => new DownloadProjectReportModel
                        {
                            Id = d.Id,
                            SNo = SerialNumber++,
                            ProjectName = "Other than Jal Jivan Mission",
                            DistrictName = distRepository.Get((long)d.DistrictId).DistrictName,
                            BlockName = blockRepository.Get((long)d.BlockId).BlockName,
                            VillageName = villageRepository.Get((long)d.VillageId).VillageName,
                            SiteName = siteRepository.Get((long)d.SiteId)?.SiteName ?? "Site Not Exist",
                            SIName = sIRepository.Get((long)d.SIId)?.SIName ?? "SI Not Exist",
                            InspectionDoneBy = d.UpdatedBy,
                            InspectionDate = d.InspectionDate,
                            WorkingStatus = d.IsSystemWorking == true ? "Working" : "Not Working",
                            FaultyRemark = d.IsSystemWorkingRemark
                        })
                        .ToList();

                    var ssyData = SSYalreadyCompletedRepository
                        .ListAll(d => districtIds.Contains((long)d.DistrictId) && d.InspectionDate >= StartDate && d.InspectionDate <= EndDate)
                        .Select(d => new DownloadProjectReportModel
                        {
                            Id = d.Id,
                            SNo = SerialNumber++,
                            ProjectName = "Saur Sujla Yojna",
                            DistrictName = distRepository.Get((long)d.DistrictId).DistrictName,
                            BlockName = blockRepository.Get((long)d.BlockId).BlockName,
                            VillageName = villageRepository.Get((long)d.VillageId).VillageName,
                            SiteName = siteRepository.Get((long)d.SiteId)?.SiteName ?? "Site Not Exist",
                            SIName = sIRepository.Get((long)d.SIId)?.SIName ?? "SI Not Exist",
                            InspectionDoneBy = d.UpdatedBy,
                            InspectionDate = d.InspectionDate,
                            WorkingStatus = d.IsSystemWorking == true ? "Working" : "Not Working",
                            FaultyRemark = d.IsSystemWorkingRemarks
                        })
                        .ToList();

                    var cmData = CMalreadyCompletedRepository
                        .ListAll(d => districtIds.Contains((long)d.DistrictId) && d.InspectionDate >= StartDate && d.InspectionDate <= EndDate)
                        .Select(d => new DownloadProjectReportModel
                        {
                            Id = d.Id,
                            SNo = SerialNumber++,
                            ProjectName = "CM Gaon Ganga Yojna",
                            DistrictName = distRepository.Get((long)d.DistrictId).DistrictName,
                            BlockName = blockRepository.Get((long)d.BlockId).BlockName,
                            VillageName = villageRepository.Get((long)d.VillageId).VillageName,
                            SiteName = siteRepository.Get((long)d.SiteId)?.SiteName ?? "Site Not Exist",
                            SIName = sIRepository.Get((long)d.SIId)?.SIName ?? "SI Not Exist",
                            InspectionDoneBy = d.UpdatedBy,
                            InspectionDate = d.InspectionDate,
                            WorkingStatus = d.IsSystemWorking == true ? "Working" : "Not Working",
                            FaultyRemark = d.FencingAndGateStatusRemark
                        })
                        .ToList();

                    var CIData = CIalreadyCompletedRepository
                        .ListAll(d => districtIds.Contains((long)d.DistrictId) && d.InspectionDate >= StartDate && d.InspectionDate <= EndDate)
                        .Select(d => new DownloadProjectReportModel
                        {
                            Id = d.Id,
                            SNo = SerialNumber++,
                            ProjectName = "Community Irrigation",
                            DistrictName = distRepository.Get((long)d.DistrictId).DistrictName,
                            BlockName = blockRepository.Get((long)d.BlockId).BlockName,
                            VillageName = villageRepository.Get((long)d.VillageId).VillageName,
                            SiteName = siteRepository.Get((long)d.SiteId)?.SiteName ?? "Site Not Exist",
                            SIName = sIRepository.Get((long)d.SIId)?.SIName ?? "SI Not Exist",
                            InspectionDoneBy = d.UpdatedBy,
                            InspectionDate = d.InspectionDate,
                            WorkingStatus = d.IsSystemWorking == true ? "Working" : "Not Working",
                            FaultyRemark = d.FencingAndGateStatusRemark
                        })
                        .ToList();

                    var rveddgData = RVEDDGalreadyCompletedRepository
                        .ListAll(d => districtIds.Contains((long)d.DistrictId) && d.InspectionDate >= StartDate && d.InspectionDate <= EndDate)
                        .Select(d => new DownloadProjectReportModel
                        {
                            Id = d.Id,
                            SNo = SerialNumber++,
                            ProjectName = "RVE-DDG Monitoring",
                            DistrictName = distRepository.Get((long)d.DistrictId).DistrictName,
                            BlockName = blockRepository.Get((long)d.BlockId).BlockName,
                            VillageName = villageRepository.Get((long)d.VillageId).VillageName,
                            SiteName = siteRepository.Get((long)d.SiteId)?.SiteName ?? "Site Not Exist",
                            SIName = sIRepository.Get((long)d.SIId)?.SIName ?? "SI Not Exist",
                            InspectionDoneBy = d.UpdatedBy,
                            InspectionDate = d.InspectionDate,
                            WorkingStatus = d.IsSystemWorking == true ? "Working" : "Not Working",
                            FaultyRemark = d.IsSystemWorkingRemarks
                        })
                        .ToList();

                    var OTrveddgData = OTRVEDDGalreadyCompletedRepository
                        .ListAll(d => districtIds.Contains((long)d.DistrictId) && d.InspectionDate >= StartDate && d.InspectionDate <= EndDate)
                        .Select(d => new DownloadProjectReportModel
                        {
                            Id = d.Id,
                            SNo = SerialNumber++,
                            ProjectName = "Other than RVE-DDG Monitoring",
                            DistrictName = distRepository.Get((long)d.DistrictId).DistrictName,
                            BlockName = blockRepository.Get((long)d.BlockId).BlockName,
                            VillageName = villageRepository.Get((long)d.VillageId).VillageName,
                            SiteName = siteRepository.Get((long)d.SiteId)?.SiteName ?? "Site Not Exist",
                            SIName = sIRepository.Get((long)d.SIId)?.SIName ?? "SI Not Exist",
                            InspectionDoneBy = d.UpdatedBy,
                            InspectionDate = d.InspectionDate,
                            WorkingStatus = d.IsSystemWorking == true ? "Working" : "Not Working",
                            FaultyRemark = d.IsSystemWorkingRemarks
                        })
                        .ToList();

                    var OnGridData = OGPPalreadyCompletedRepository
                        .ListAll(d => districtIds.Contains((long)d.DistrictId) && d.InspectionDate >= StartDate && d.InspectionDate <= EndDate)
                        .Select(d => new DownloadProjectReportModel
                        {
                            Id = d.Id,
                            SNo = SerialNumber++,
                            ProjectName = "On Grid Power Plant",
                            DistrictName = distRepository.Get((long)d.DistrictId).DistrictName,
                            BlockName = blockRepository.Get((long)d.BlockId).BlockName,
                            VillageName = villageRepository.Get((long)d.VillageId).VillageName,
                            SiteName = siteRepository.Get((long)d.SiteId)?.SiteName ?? "Site Not Exist",
                            SIName = sIRepository.Get((long)d.SIId)?.SIName ?? "SI Not Exist",
                            InspectionDoneBy = d.UpdatedBy,
                            InspectionDate = d.InspectionDate,
                            WorkingStatus = d.IsSystemWorking == true ? "Working" : "Not Working",
                            FaultyRemark = d.IsSystemWorkingRemarks
                        })
                        .ToList();

                    var hmData = HMalreadyCompletedRepository
                        .ListAll(d => districtIds.Contains((long)d.DistrictId) && d.InspectionDate >= StartDate && d.InspectionDate <= EndDate)
                        .Select(d => new DownloadProjectReportModel
                        {
                            Id = d.Id,
                            SNo = SerialNumber++,
                            ProjectName = "High Mast",
                            DistrictName = distRepository.Get((long)d.DistrictId).DistrictName,
                            BlockName = blockRepository.Get((long)d.BlockId).BlockName,
                            VillageName = villageRepository.Get((long)d.VillageId).VillageName,
                            SiteName = siteRepository.Get((long)d.SiteId)?.SiteName ?? "Site Not Exist",
                            SIName = sIRepository.Get((long)d.SIId)?.SIName ?? "SI Not Exist",
                            InspectionDoneBy = d.UpdatedBy,
                            InspectionDate = d.InspectionDate,
                            WorkingStatus = d.IsSystemWorking == true ? "Working" : "Not Working",
                            FaultyRemark = d.RopeWireStatus
                        })
                        .ToList();

                    var mmData = MMalreadyCompletedRepository
                        .ListAll(d => districtIds.Contains((long)d.DistrictId) && d.InspectionDate >= StartDate && d.InspectionDate <= EndDate)
                        .Select(d => new DownloadProjectReportModel
                        {
                            Id = d.Id,
                            SNo = SerialNumber++,
                            ProjectName = "Mini Mast",
                            DistrictName = distRepository.Get((long)d.DistrictId).DistrictName,
                            BlockName = blockRepository.Get((long)d.BlockId).BlockName,
                            VillageName = villageRepository.Get((long)d.VillageId).VillageName,
                            SiteName = siteRepository.Get((long)d.SiteId)?.SiteName ?? "Site Not Exist",
                            SIName = sIRepository.Get((long)d.SIId)?.SIName ?? "SI Not Exist",
                            InspectionDoneBy = d.UpdatedBy,
                            InspectionDate = d.InspectionDate,
                            WorkingStatus = d.IsSystemWorking == true ? "Working" : "Not Working",
                            FaultyRemark = d.Status
                        })
                        .ToList();

                    var bioGasData = bioGasalreadyCompletedRepository
                        .ListAll(d => districtIds.Contains((long)d.DistrictId) && d.InspectionDate >= StartDate && d.InspectionDate <= EndDate)
                        .Select(d => new DownloadProjectReportModel
                        {
                            Id = d.Id,
                            SNo = SerialNumber++,
                            ProjectName = "Biogas",
                            DistrictName = distRepository.Get((long)d.DistrictId).DistrictName,
                            BlockName = blockRepository.Get((long)d.BlockId).BlockName,
                            VillageName = villageRepository.Get((long)d.VillageId).VillageName,
                            SiteName = siteRepository.Get((long)d.SiteId)?.SiteName ?? "Site Not Exist",
                            SIName = sIRepository.Get((long)d.SIId)?.SIName ?? "SI Not Exist",
                            InspectionDoneBy = d.UpdatedBy,
                            InspectionDate = d.InspectionDate,
                            WorkingStatus = d.IsSystemWorking == true ? "Working" : "Not Working",
                            FaultyRemark = d.Remarks
                        })
                        .ToList();


                    var groupedProjects = jjmData
                            .Concat(otjjmData)
                            .Concat(ssyData)
                            .Concat(cmData)
                            .Concat(CIData)
                            .Concat(rveddgData)
                            .Concat(OTrveddgData)
                            .Concat(OnGridData)
                            .Concat(hmData)
                            .Concat(mmData)
                            .Concat(bioGasData)
                            .ToList();

                    data = groupedProjects;
                }
                else
                {
                    var jjmData = JJMalreadyCompletedRepository
                                .ListAll(d => d.DistrictId == DistrictId && d.InspectionDate >= StartDate && d.InspectionDate <= EndDate)
                                .Select(d => new DownloadProjectReportModel
                                {
                                    Id = d.Id,
                                    SNo = SerialNumber++,
                                    ProjectName = "Jal Jivan Mission",
                                    DistrictName = distRepository.Get((long)d.DistrictId).DistrictName,
                                    BlockName = blockRepository.Get((long)d.BlockId).BlockName,
                                    VillageName = villageRepository.Get((long)d.VillageId).VillageName,
                                    SiteName = siteRepository.Get((long)d.SiteId)?.SiteName ?? "Site Not Exist",
                                    SIName = sIRepository.Get((long)d.SIId)?.SIName ?? "SI Not Exist",
                                    InspectionDoneBy = d.UpdatedBy,
                                    InspectionDate = d.InspectionDate,
                                    WorkingStatus = d.IsSystemWorking == true ? "Working" : "Not Working",
                                    FaultyRemark = d.TechnicalFaultRemark

                                })
                                .ToList();

                    var otjjmData = OTJJMalreadyCompletedRepository
                        .ListAll(d => d.DistrictId == DistrictId && d.InspectionDate >= StartDate && d.InspectionDate <= EndDate)
                        .Select(d => new DownloadProjectReportModel
                        {
                            Id = d.Id,
                            SNo = SerialNumber++,
                            ProjectName = "Other than Jal Jivan Mission",
                            DistrictName = distRepository.Get((long)d.DistrictId).DistrictName,
                            BlockName = blockRepository.Get((long)d.BlockId).BlockName,
                            VillageName = villageRepository.Get((long)d.VillageId).VillageName,
                            SiteName = siteRepository.Get((long)d.SiteId)?.SiteName ?? "Site Not Exist",
                            SIName = sIRepository.Get((long)d.SIId)?.SIName ?? "SI Not Exist",
                            InspectionDoneBy = d.UpdatedBy,
                            InspectionDate = d.InspectionDate,
                            WorkingStatus = d.IsSystemWorking == true ? "Working" : "Not Working",
                            FaultyRemark = d.IsSystemWorkingRemark
                        })
                        .ToList();

                    var ssyData = SSYalreadyCompletedRepository
                        .ListAll(d => d.DistrictId == DistrictId && d.InspectionDate >= StartDate && d.InspectionDate <= EndDate)
                        .Select(d => new DownloadProjectReportModel
                        {
                            Id = d.Id,
                            SNo = SerialNumber++,
                            ProjectName = "Saur Sujla Yojna",
                            DistrictName = distRepository.Get((long)d.DistrictId).DistrictName,
                            BlockName = blockRepository.Get((long)d.BlockId).BlockName,
                            VillageName = villageRepository.Get((long)d.VillageId).VillageName,
                            SiteName = siteRepository.Get((long)d.SiteId)?.SiteName ?? "Site Not Exist",
                            SIName = sIRepository.Get((long)d.SIId)?.SIName ?? "SI Not Exist",
                            InspectionDoneBy = d.UpdatedBy,
                            InspectionDate = d.InspectionDate,
                            WorkingStatus = d.IsSystemWorking == true ? "Working" : "Not Working",
                            FaultyRemark = d.IsSystemWorkingRemarks
                        })
                        .ToList();

                    var cmData = CMalreadyCompletedRepository
                        .ListAll(d => d.DistrictId == DistrictId && d.InspectionDate >= StartDate && d.InspectionDate <= EndDate)
                        .Select(d => new DownloadProjectReportModel
                        {
                            Id = d.Id,
                            SNo = SerialNumber++,
                            ProjectName = "CM Gaon Ganga Yojna",
                            DistrictName = distRepository.Get((long)d.DistrictId).DistrictName,
                            BlockName = blockRepository.Get((long)d.BlockId).BlockName,
                            VillageName = villageRepository.Get((long)d.VillageId).VillageName,
                            SiteName = siteRepository.Get((long)d.SiteId)?.SiteName ?? "Site Not Exist",
                            SIName = sIRepository.Get((long)d.SIId)?.SIName ?? "SI Not Exist",
                            InspectionDoneBy = d.UpdatedBy,
                            InspectionDate = d.InspectionDate,
                            WorkingStatus = d.IsSystemWorking == true ? "Working" : "Not Working",
                            FaultyRemark = d.FencingAndGateStatusRemark
                        })
                        .ToList();

                    var CIData = CIalreadyCompletedRepository
                        .ListAll(d => d.DistrictId == DistrictId && d.InspectionDate >= StartDate && d.InspectionDate <= EndDate)
                        .Select(d => new DownloadProjectReportModel
                        {
                            Id = d.Id,
                            SNo = SerialNumber++,
                            ProjectName = "Community Irrigation",
                            DistrictName = distRepository.Get((long)d.DistrictId).DistrictName,
                            BlockName = blockRepository.Get((long)d.BlockId).BlockName,
                            VillageName = villageRepository.Get((long)d.VillageId).VillageName,
                            SiteName = siteRepository.Get((long)d.SiteId)?.SiteName ?? "Site Not Exist",
                            SIName = sIRepository.Get((long)d.SIId)?.SIName ?? "SI Not Exist",
                            InspectionDoneBy = d.UpdatedBy,
                            InspectionDate = d.InspectionDate,
                            WorkingStatus = d.IsSystemWorking == true ? "Working" : "Not Working",
                            FaultyRemark = d.FencingAndGateStatusRemark
                        })
                        .ToList();

                    var rveddgData = RVEDDGalreadyCompletedRepository
                        .ListAll(d => d.DistrictId == DistrictId && d.InspectionDate >= StartDate && d.InspectionDate <= EndDate)
                        .Select(d => new DownloadProjectReportModel
                        {
                            Id = d.Id,
                            SNo = SerialNumber++,
                            ProjectName = "RVE-DDG Monitoring",
                            DistrictName = distRepository.Get((long)d.DistrictId).DistrictName,
                            BlockName = blockRepository.Get((long)d.BlockId).BlockName,
                            VillageName = villageRepository.Get((long)d.VillageId).VillageName,
                            SiteName = siteRepository.Get((long)d.SiteId)?.SiteName ?? "Site Not Exist",
                            SIName = sIRepository.Get((long)d.SIId)?.SIName ?? "SI Not Exist",
                            InspectionDoneBy = d.UpdatedBy,
                            InspectionDate = d.InspectionDate,
                            WorkingStatus = d.IsSystemWorking == true ? "Working" : "Not Working",
                            FaultyRemark = d.IsSystemWorkingRemarks
                        })
                        .ToList();

                    var OTrveddgData = OTRVEDDGalreadyCompletedRepository
                        .ListAll(d => d.DistrictId == DistrictId && d.InspectionDate >= StartDate && d.InspectionDate <= EndDate)
                        .Select(d => new DownloadProjectReportModel
                        {
                            Id = d.Id,
                            SNo = SerialNumber++,
                            ProjectName = "Other than RVE-DDG Monitoring",
                            DistrictName = distRepository.Get((long)d.DistrictId).DistrictName,
                            BlockName = blockRepository.Get((long)d.BlockId).BlockName,
                            VillageName = villageRepository.Get((long)d.VillageId).VillageName,
                            SiteName = siteRepository.Get((long)d.SiteId)?.SiteName ?? "Site Not Exist",
                            SIName = sIRepository.Get((long)d.SIId)?.SIName ?? "SI Not Exist",
                            InspectionDoneBy = d.UpdatedBy,
                            InspectionDate = d.InspectionDate,
                            WorkingStatus = d.IsSystemWorking == true ? "Working" : "Not Working",
                            FaultyRemark = d.IsSystemWorkingRemarks
                        })
                        .ToList();

                    var OnGridData = OGPPalreadyCompletedRepository
                        .ListAll(d => d.DistrictId == DistrictId && d.InspectionDate >= StartDate && d.InspectionDate <= EndDate)
                        .Select(d => new DownloadProjectReportModel
                        {
                            Id = d.Id,
                            SNo = SerialNumber++,
                            ProjectName = "On Grid Power Plant",
                            DistrictName = distRepository.Get((long)d.DistrictId).DistrictName,
                            BlockName = blockRepository.Get((long)d.BlockId).BlockName,
                            VillageName = villageRepository.Get((long)d.VillageId).VillageName,
                            SiteName = siteRepository.Get((long)d.SiteId)?.SiteName ?? "Site Not Exist",
                            SIName = sIRepository.Get((long)d.SIId)?.SIName ?? "SI Not Exist",
                            InspectionDoneBy = d.UpdatedBy,
                            InspectionDate = d.InspectionDate,
                            WorkingStatus = d.IsSystemWorking == true ? "Working" : "Not Working",
                            FaultyRemark = d.IsSystemWorkingRemarks
                        })
                        .ToList();

                    var hmData = HMalreadyCompletedRepository
                        .ListAll(d => d.DistrictId == DistrictId && d.InspectionDate >= StartDate && d.InspectionDate <= EndDate)
                        .Select(d => new DownloadProjectReportModel
                        {
                            Id = d.Id,
                            SNo = SerialNumber++,
                            ProjectName = "High Mast",
                            DistrictName = distRepository.Get((long)d.DistrictId).DistrictName,
                            BlockName = blockRepository.Get((long)d.BlockId).BlockName,
                            VillageName = villageRepository.Get((long)d.VillageId).VillageName,
                            SiteName = siteRepository.Get((long)d.SiteId)?.SiteName ?? "Site Not Exist",
                            SIName = sIRepository.Get((long)d.SIId)?.SIName ?? "SI Not Exist",
                            InspectionDoneBy = d.UpdatedBy,
                            InspectionDate = d.InspectionDate,
                            WorkingStatus = d.IsSystemWorking == true ? "Working" : "Not Working",
                            FaultyRemark = d.RopeWireStatus
                        })
                        .ToList();

                    var mmData = MMalreadyCompletedRepository
                        .ListAll(d => d.DistrictId == DistrictId && d.InspectionDate >= StartDate && d.InspectionDate <= EndDate)
                        .Select(d => new DownloadProjectReportModel
                        {
                            Id = d.Id,
                            SNo = SerialNumber++,
                            ProjectName = "Mini Mast",
                            DistrictName = distRepository.Get((long)d.DistrictId).DistrictName,
                            BlockName = blockRepository.Get((long)d.BlockId).BlockName,
                            VillageName = villageRepository.Get((long)d.VillageId).VillageName,
                            SiteName = siteRepository.Get((long)d.SiteId)?.SiteName ?? "Site Not Exist",
                            SIName = sIRepository.Get((long)d.SIId)?.SIName ?? "SI Not Exist",
                            InspectionDoneBy = d.UpdatedBy,
                            InspectionDate = d.InspectionDate,
                            WorkingStatus = d.IsSystemWorking == true ? "Working" : "Not Working",
                            FaultyRemark = d.Status
                        })
                        .ToList();

                    var bioGasData = bioGasalreadyCompletedRepository
                        .ListAll(d => d.DistrictId == DistrictId && d.InspectionDate >= StartDate && d.InspectionDate <= EndDate)
                        .Select(d => new DownloadProjectReportModel
                        {
                            Id = d.Id,
                            SNo = SerialNumber++,
                            ProjectName = "Biogas",
                            DistrictName = distRepository.Get((long)d.DistrictId).DistrictName,
                            BlockName = blockRepository.Get((long)d.BlockId).BlockName,
                            VillageName = villageRepository.Get((long)d.VillageId).VillageName,
                            SiteName = siteRepository.Get((long)d.SiteId)?.SiteName ?? "Site Not Exist",
                            SIName = sIRepository.Get((long)d.SIId)?.SIName ?? "SI Not Exist",
                            InspectionDoneBy = d.UpdatedBy,
                            InspectionDate = d.InspectionDate,
                            WorkingStatus = d.IsSystemWorking == true ? "Working" : "Not Working",
                            FaultyRemark = d.Remarks
                        })
                        .ToList();


                    var groupedProjects = jjmData
                            .Concat(otjjmData)
                            .Concat(ssyData)
                            .Concat(cmData)
                            .Concat(CIData)
                            .Concat(rveddgData)
                            .Concat(OTrveddgData)
                            .Concat(OnGridData)
                            .Concat(hmData)
                            .Concat(mmData)
                            .Concat(bioGasData)
                            .ToList();


                    data = groupedProjects;
                }
            }
            else
            {
                if (DistrictId == 0)
                {
                    if (ProjectId == 5 || ProjectId == 24)
                    {
                        data = bioGasalreadyCompletedRepository.ListAll().Where(p => districtIds.Contains((long)p.DistrictId) && p.InspectionDate >= StartDate && p.InspectionDate <= EndDate)
                            .Select(d => new DownloadProjectReportModel
                            {
                                Id = d.Id,
                                SNo = SerialNumber++,
                                ProjectName = "Biogas",
                                DistrictName = distRepository.Get((long)d.DistrictId).DistrictName,
                                BlockName = blockRepository.Get((long)d.BlockId).BlockName,
                                VillageName = villageRepository.Get((long)d.VillageId).VillageName,
                                SiteName = siteRepository.Get((long)d.SiteId)?.SiteName ?? "Site Not Exist",
                                SIName = sIRepository.Get((long)d.SIId)?.SIName ?? "SI Not Exist",
                                InspectionDoneBy = d.UpdatedBy,
                                InspectionDate = d.InspectionDate,
                                WorkingStatus = d.IsSystemWorking == true ? "Working" : "Not Working",
                                FaultyRemark = d.Remarks

                            }).ToList();
                    }
                    else if (ProjectId == 7)
                    {
                        data = JJMalreadyCompletedRepository.ListAll().Where(p => districtIds.Contains((long)p.DistrictId) && p.InspectionDate >= StartDate && p.InspectionDate <= EndDate)
                            .Select(d => new DownloadProjectReportModel
                            {
                                Id = d.Id,
                                SNo = SerialNumber++,
                                ProjectName = "Jal Jivan Mission",
                                DistrictName = distRepository.Get((long)d.DistrictId).DistrictName,
                                BlockName = blockRepository.Get((long)d.BlockId).BlockName,
                                VillageName = villageRepository.Get((long)d.VillageId).VillageName,
                                SiteName = siteRepository.Get((long)d.SiteId)?.SiteName ?? "Site Not Exist",
                                SIName = sIRepository.Get((long)d.SIId)?.SIName ?? "SI Not Exist",
                                InspectionDoneBy = d.UpdatedBy,
                                InspectionDate = d.InspectionDate,
                                WorkingStatus = d.IsSystemWorking == true ? "Working" : "Not Working",
                                FaultyRemark = d.TechnicalFaultRemark

                            }).ToList();
                    }
                    else if (ProjectId == 8)
                    {
                        data = OTJJMalreadyCompletedRepository.ListAll().Where(p => districtIds.Contains((long)p.DistrictId) && p.InspectionDate >= StartDate && p.InspectionDate <= EndDate)
                            .Select(d => new DownloadProjectReportModel
                            {
                                Id = d.Id,
                                SNo = SerialNumber++,
                                ProjectName = "Other than Jal Jivan Mission",
                                DistrictName = distRepository.Get((long)d.DistrictId).DistrictName,
                                BlockName = blockRepository.Get((long)d.BlockId).BlockName,
                                VillageName = villageRepository.Get((long)d.VillageId).VillageName,
                                SiteName = siteRepository.Get((long)d.SiteId)?.SiteName ?? "Site Not Exist",
                                SIName = sIRepository.Get((long)d.SIId)?.SIName ?? "SI Not Exist",
                                InspectionDoneBy = d.UpdatedBy,
                                InspectionDate = d.InspectionDate,
                                WorkingStatus = d.IsSystemWorking == true ? "Working" : "Not Working",
                                FaultyRemark = d.IsSystemWorkingRemark

                            }).ToList();
                    }
                    else if (ProjectId == 9)
                    {

                    }
                    else if (ProjectId == 10)
                    {
                        data = SSYalreadyCompletedRepository.ListAll().Where(p => districtIds.Contains((long)p.DistrictId) && p.InspectionDate >= StartDate && p.InspectionDate <= EndDate)
                            .Select(d => new DownloadProjectReportModel
                            {
                                Id = d.Id,
                                SNo = SerialNumber++,
                                ProjectName = "Saur Sujla Yojna",
                                DistrictName = distRepository.Get((long)d.DistrictId).DistrictName,
                                BlockName = blockRepository.Get((long)d.BlockId).BlockName,
                                VillageName = villageRepository.Get((long)d.VillageId).VillageName,
                                SiteName = siteRepository.Get((long)d.SiteId)?.SiteName ?? "Site Not Exist",
                                SIName = sIRepository.Get((long)d.SIId)?.SIName ?? "SI Not Exist",
                                InspectionDoneBy = d.UpdatedBy,
                                InspectionDate = d.InspectionDate,
                                WorkingStatus = d.IsSystemWorking == true ? "Working" : "Not Working",
                                FaultyRemark = d.IsSystemWorkingRemarks

                            }).ToList();
                    }
                    else if (ProjectId == 11)
                    {

                    }
                    else if (ProjectId == 12)
                    {
                        data = CMalreadyCompletedRepository.ListAll().Where(p => districtIds.Contains((long)p.DistrictId) && p.InspectionDate >= StartDate && p.InspectionDate <= EndDate)
                            .Select(d => new DownloadProjectReportModel
                            {
                                Id = d.Id,
                                SNo = SerialNumber++,
                                ProjectName = "CM Gaon Ganga Yojna",
                                DistrictName = distRepository.Get((long)d.DistrictId).DistrictName,
                                BlockName = blockRepository.Get((long)d.BlockId).BlockName,
                                VillageName = villageRepository.Get((long)d.VillageId).VillageName,
                                SiteName = siteRepository.Get((long)d.SiteId)?.SiteName ?? "Site Not Exist",
                                SIName = sIRepository.Get((long)d.SIId)?.SIName ?? "SI Not Exist",
                                InspectionDoneBy = d.UpdatedBy,
                                InspectionDate = d.InspectionDate,
                                WorkingStatus = d.IsSystemWorking == true ? "Working" : "Not Working",
                                FaultyRemark = d.FencingAndGateStatusRemark

                            }).ToList();
                    }
                    else if (ProjectId == 13)
                    {
                        data = CIalreadyCompletedRepository.ListAll().Where(p => districtIds.Contains((long)p.DistrictId) && p.InspectionDate >= StartDate && p.InspectionDate <= EndDate)
                            .Select(d => new DownloadProjectReportModel
                            {
                                Id = d.Id,
                                SNo = SerialNumber++,
                                ProjectName = "Community Irrigation",
                                DistrictName = distRepository.Get((long)d.DistrictId).DistrictName,
                                BlockName = blockRepository.Get((long)d.BlockId).BlockName,
                                VillageName = villageRepository.Get((long)d.VillageId).VillageName,
                                SiteName = siteRepository.Get((long)d.SiteId)?.SiteName ?? "Site Not Exist",
                                SIName = sIRepository.Get((long)d.SIId)?.SIName ?? "SI Not Exist",
                                InspectionDoneBy = d.UpdatedBy,
                                InspectionDate = d.InspectionDate,
                                WorkingStatus = d.IsSystemWorking == true ? "Working" : "Not Working",
                                FaultyRemark = d.FencingAndGateStatusRemark

                            }).ToList();
                    }
                    else if (ProjectId == 14)
                    {
                        data = RVEDDGalreadyCompletedRepository.ListAll().Where(p => districtIds.Contains((long)p.DistrictId) && p.InspectionDate >= StartDate && p.InspectionDate <= EndDate)
                            .Select(d => new DownloadProjectReportModel
                            {
                                Id = d.Id,
                                SNo = SerialNumber++,
                                ProjectName = "RVE-DDG Monitoring",
                                DistrictName = distRepository.Get((long)d.DistrictId).DistrictName,
                                BlockName = blockRepository.Get((long)d.BlockId).BlockName,
                                VillageName = villageRepository.Get((long)d.VillageId).VillageName,
                                SiteName = siteRepository.Get((long)d.SiteId)?.SiteName ?? "Site Not Exist",
                                SIName = sIRepository.Get((long)d.SIId)?.SIName ?? "SI Not Exist",
                                InspectionDoneBy = d.UpdatedBy,
                                InspectionDate = d.InspectionDate,
                                WorkingStatus = d.IsSystemWorking == true ? "Working" : "Not Working",
                                FaultyRemark = d.IsSystemWorkingRemarks

                            }).ToList();
                    }
                    else if (ProjectId == 15)
                    {
                        data = OTRVEDDGalreadyCompletedRepository.ListAll().Where(p => districtIds.Contains((long)p.DistrictId) && p.InspectionDate >= StartDate && p.InspectionDate <= EndDate)
                            .Select(d => new DownloadProjectReportModel
                            {
                                Id = d.Id,
                                SNo = SerialNumber++,
                                ProjectName = "Other than RVE-DDG Monitoring",
                                DistrictName = distRepository.Get((long)d.DistrictId).DistrictName,
                                BlockName = blockRepository.Get((long)d.BlockId).BlockName,
                                VillageName = villageRepository.Get((long)d.VillageId).VillageName,
                                SiteName = siteRepository.Get((long)d.SiteId)?.SiteName ?? "Site Not Exist",
                                SIName = sIRepository.Get((long)d.SIId)?.SIName ?? "SI Not Exist",
                                InspectionDoneBy = d.UpdatedBy,
                                InspectionDate = d.InspectionDate,
                                WorkingStatus = d.IsSystemWorking == true ? "Working" : "Not Working",
                                FaultyRemark = d.IsSystemWorkingRemarks

                            }).ToList();
                    }
                    else if (ProjectId == 16)
                    {
                        data = OGPPalreadyCompletedRepository.ListAll().Where(p => districtIds.Contains((long)p.DistrictId) && p.InspectionDate >= StartDate && p.InspectionDate <= EndDate)
                            .Select(d => new DownloadProjectReportModel
                            {
                                Id = d.Id,
                                SNo = SerialNumber++,
                                ProjectName = "On Grid Power Plant",
                                DistrictName = distRepository.Get((long)d.DistrictId).DistrictName,
                                BlockName = blockRepository.Get((long)d.BlockId).BlockName,
                                VillageName = villageRepository.Get((long)d.VillageId).VillageName,
                                SiteName = siteRepository.Get((long)d.SiteId)?.SiteName ?? "Site Not Exist",
                                SIName = sIRepository.Get((long)d.SIId)?.SIName ?? "SI Not Exist",
                                InspectionDoneBy = d.UpdatedBy,
                                InspectionDate = d.InspectionDate,
                                WorkingStatus = d.IsSystemWorking == true ? "Working" : "Not Working",
                                FaultyRemark = d.IsSystemWorkingRemarks

                            }).ToList();
                    }
                    else if (ProjectId == 17)
                    {
                        data = HMalreadyCompletedRepository.ListAll().Where(p => districtIds.Contains((long)p.DistrictId) && p.InspectionDate >= StartDate && p.InspectionDate <= EndDate)
                            .Select(d => new DownloadProjectReportModel
                            {
                                Id = d.Id,
                                SNo = SerialNumber++,
                                ProjectName = "High Mast",
                                DistrictName = distRepository.Get((long)d.DistrictId).DistrictName,
                                BlockName = blockRepository.Get((long)d.BlockId).BlockName,
                                VillageName = villageRepository.Get((long)d.VillageId).VillageName,
                                SiteName = siteRepository.Get((long)d.SiteId)?.SiteName ?? "Site Not Exist",
                                SIName = sIRepository.Get((long)d.SIId)?.SIName ?? "SI Not Exist",
                                InspectionDoneBy = d.UpdatedBy,
                                InspectionDate = d.InspectionDate,
                                WorkingStatus = d.IsSystemWorking == true ? "Working" : "Not Working",
                                FaultyRemark = d.Status

                            }).ToList();
                    }
                    else if (ProjectId == 18)
                    {
                        data = MMalreadyCompletedRepository.ListAll().Where(p => districtIds.Contains((long)p.DistrictId) && p.InspectionDate >= StartDate && p.InspectionDate <= EndDate)
                            .Select(d => new DownloadProjectReportModel
                            {
                                Id = d.Id,
                                SNo = SerialNumber++,
                                ProjectName = "Mini Mast",
                                DistrictName = distRepository.Get((long)d.DistrictId).DistrictName,
                                BlockName = blockRepository.Get((long)d.BlockId).BlockName,
                                VillageName = villageRepository.Get((long)d.VillageId).VillageName,
                                SiteName = siteRepository.Get((long)d.SiteId)?.SiteName ?? "Site Not Exist",
                                SIName = sIRepository.Get((long)d.SIId)?.SIName ?? "SI Not Exist",
                                InspectionDoneBy = d.UpdatedBy,
                                InspectionDate = d.InspectionDate,
                                WorkingStatus = d.IsSystemWorking == true ? "Working" : "Not Working",
                                FaultyRemark = d.Status

                            }).ToList();
                    }

                    else if (ProjectId == 19)
                    {

                    }
                    else if (ProjectId == 20)
                    {

                    }
                    else if (ProjectId == 21)
                    {

                    }
                    else if (ProjectId == 22)
                    {

                    }
                    else if (ProjectId == 23)
                    {

                    }

                }
                else
                {
                    if (ProjectId == 5 && ProjectId == 24)
                    {
                        data = bioGasalreadyCompletedRepository.ListAll().Where(p => p.DistrictId == DistrictId && p.InspectionDate >= StartDate && p.InspectionDate <= EndDate)
                            .Select(d => new DownloadProjectReportModel
                            {
                                Id = d.Id,
                                SNo = SerialNumber++,
                                DistrictName = distRepository.Get((long)d.DistrictId).DistrictName,
                                BlockName = blockRepository.Get((long)d.BlockId).BlockName,
                                VillageName = villageRepository.Get((long)d.VillageId).VillageName,
                                SiteName = siteRepository.Get((long)d.SiteId)?.SiteName ?? "Site Not Exist",
                                SIName = sIRepository.Get((long)d.SIId)?.SIName ?? "SI Not Exist",
                                InspectionDoneBy = d.UpdatedBy,
                                InspectionDate = d.InspectionDate,
                                WorkingStatus = d.IsSystemWorking == true ? "Working" : "Not Working",
                                FaultyRemark = d.Remarks,
                                Image1 = d.UploadPhoto

                            }).ToList();
                    }
                    else if (ProjectId == 7)
                    {
                        data = JJMalreadyCompletedRepository.ListAll().Where(p => p.DistrictId == DistrictId && p.InspectionDate >= StartDate && p.InspectionDate <= EndDate)
                            .Select(d => new DownloadProjectReportModel
                            {
                                Id = d.Id,
                                SNo = SerialNumber++,
                                DistrictName = distRepository.Get((long)d.DistrictId).DistrictName,
                                BlockName = blockRepository.Get((long)d.BlockId).BlockName,
                                VillageName = villageRepository.Get((long)d.VillageId).VillageName,
                                SiteName = siteRepository.Get((long)d.SiteId)?.SiteName ?? "Site Not Exist",
                                SIName = sIRepository.Get((long)d.SIId)?.SIName ?? "SI Not Exist",
                                InspectionDoneBy = d.UpdatedBy,
                                InspectionDate = d.InspectionDate,
                                WorkingStatus = d.IsSystemWorking == true ? "Working" : "Not Working",
                                FaultyRemark = d.TechnicalFaultRemark,
                                Image1 = d.ImageWithFunctionality,
                                Image2 = d.ImageWithCompleteSystem,
                                Image3 = d.ImageMangpatra

                            }).ToList();
                    }
                    else if (ProjectId == 8)
                    {
                        data = OTJJMalreadyCompletedRepository.ListAll().Where(p => p.DistrictId == DistrictId && p.InspectionDate >= StartDate && p.InspectionDate <= EndDate)
                            .Select(d => new DownloadProjectReportModel
                            {
                                Id = d.Id,
                                SNo = SerialNumber++,
                                DistrictName = distRepository.Get((long)d.DistrictId).DistrictName,
                                BlockName = blockRepository.Get((long)d.BlockId).BlockName,
                                VillageName = villageRepository.Get((long)d.VillageId).VillageName,
                                SiteName = siteRepository.Get((long)d.SiteId)?.SiteName ?? "Site Not Exist",
                                SIName = sIRepository.Get((long)d.SIId)?.SIName ?? "SI Not Exist",
                                InspectionDoneBy = d.UpdatedBy,
                                InspectionDate = d.InspectionDate,
                                WorkingStatus = d.IsSystemWorking == true ? "Working" : "Not Working",
                                FaultyRemark = d.IsSystemWorkingRemark,
                                Image1 = d.ImageWithFunctionality

                            }).ToList();
                    }
                    else if (ProjectId == 9)
                    {

                    }
                    else if (ProjectId == 10)
                    {
                        data = SSYalreadyCompletedRepository.ListAll().Where(p => p.DistrictId == DistrictId && p.InspectionDate >= StartDate && p.InspectionDate <= EndDate)
                            .Select(d => new DownloadProjectReportModel
                            {
                                Id = d.Id,
                                SNo = SerialNumber++,
                                DistrictName = distRepository.Get((long)d.DistrictId).DistrictName,
                                BlockName = blockRepository.Get((long)d.BlockId).BlockName,
                                VillageName = villageRepository.Get((long)d.VillageId).VillageName,
                                SiteName = siteRepository.Get((long)d.SiteId)?.SiteName ?? "Site Not Exist",
                                SIName = sIRepository.Get((long)d.SIId)?.SIName ?? "SI Not Exist",
                                InspectionDoneBy = d.UpdatedBy,
                                InspectionDate = d.InspectionDate,
                                WorkingStatus = d.IsSystemWorking == true ? "Working" : "Not Working",
                                FaultyRemark = d.IsSystemWorkingRemarks,
                                Image1 = d.SystemWorkingImage

                            }).ToList();
                    }
                    else if (ProjectId == 11)
                    {

                    }
                    else if (ProjectId == 12)
                    {
                        data = CMalreadyCompletedRepository.ListAll().Where(p => p.DistrictId == DistrictId && p.InspectionDate >= StartDate && p.InspectionDate <= EndDate)
                            .Select(d => new DownloadProjectReportModel
                            {
                                Id = d.Id,
                                SNo = SerialNumber++,
                                DistrictName = distRepository.Get((long)d.DistrictId).DistrictName,
                                BlockName = blockRepository.Get((long)d.BlockId).BlockName,
                                VillageName = villageRepository.Get((long)d.VillageId).VillageName,
                                SiteName = siteRepository.Get((long)d.SiteId)?.SiteName ?? "Site Not Exist",
                                SIName = sIRepository.Get((long)d.SIId)?.SIName ?? "SI Not Exist",
                                InspectionDoneBy = d.UpdatedBy,
                                InspectionDate = d.InspectionDate,
                                WorkingStatus = d.IsSystemWorking == true ? "Working" : "Not Working",
                                FaultyRemark = d.FencingAndGateStatusRemark,
                                Image1 = d.FencingImage,
                                Image2 = d.ControlRoomImage,
                                Image3 = d.PipeOutletImage,
                                Image4 = d.SolarPanelImage,
                                Image5 = d.SolarPumpImage

                            }).ToList();
                    }
                    else if (ProjectId == 13)
                    {
                        data = CIalreadyCompletedRepository.ListAll().Where(p => p.DistrictId == DistrictId && p.InspectionDate >= StartDate && p.InspectionDate <= EndDate)
                            .Select(d => new DownloadProjectReportModel
                            {
                                Id = d.Id,
                                SNo = SerialNumber++,
                                DistrictName = distRepository.Get((long)d.DistrictId).DistrictName,
                                BlockName = blockRepository.Get((long)d.BlockId).BlockName,
                                VillageName = villageRepository.Get((long)d.VillageId).VillageName,
                                SiteName = siteRepository.Get((long)d.SiteId)?.SiteName ?? "Site Not Exist",
                                SIName = sIRepository.Get((long)d.SIId)?.SIName ?? "SI Not Exist",
                                InspectionDoneBy = d.UpdatedBy,
                                InspectionDate = d.InspectionDate,
                                WorkingStatus = d.IsSystemWorking == true ? "Working" : "Not Working",
                                FaultyRemark = d.FencingAndGateStatusRemark,
                                Image1 = d.FencingImage,
                                Image2 = d.ControlRoomImage,
                                Image3 = d.PipeOutletImage,
                                Image4 = d.SolarPanelImage,
                                Image5 = d.SolarPumpImage

                            }).ToList();
                    }
                    else if (ProjectId == 14)
                    {
                        data = RVEDDGalreadyCompletedRepository.ListAll().Where(p => p.DistrictId == DistrictId && p.InspectionDate >= StartDate && p.InspectionDate <= EndDate)
                            .Select(d => new DownloadProjectReportModel
                            {
                                Id = d.Id,
                                SNo = SerialNumber++,
                                DistrictName = distRepository.Get((long)d.DistrictId).DistrictName,
                                BlockName = blockRepository.Get((long)d.BlockId).BlockName,
                                VillageName = villageRepository.Get((long)d.VillageId).VillageName,
                                SiteName = siteRepository.Get((long)d.SiteId)?.SiteName ?? "Site Not Exist",
                                SIName = sIRepository.Get((long)d.SIId)?.SIName ?? "SI Not Exist",
                                InspectionDoneBy = d.UpdatedBy,
                                InspectionDate = d.InspectionDate,
                                WorkingStatus = d.IsSystemWorking == true ? "Working" : "Not Working",
                                FaultyRemark = d.IsSystemWorkingRemarks,
                                Image1 = d.ImageWithFunctionality,
                                Image2 = d.ImageWithMangpatra,
                                Image3 = d.ImageWithMeterReading,
                                Image4 = d.ImageWithPanelAndControlRoom,
                                Image5 = d.ImageWithPDN

                            }).ToList();
                    }
                    else if (ProjectId == 15)
                    {
                        data = OTRVEDDGalreadyCompletedRepository.ListAll().Where(p => p.DistrictId == DistrictId && p.InspectionDate >= StartDate && p.InspectionDate <= EndDate)
                            .Select(d => new DownloadProjectReportModel
                            {
                                Id = d.Id,
                                SNo = SerialNumber++,
                                DistrictName = distRepository.Get((long)d.DistrictId).DistrictName,
                                BlockName = blockRepository.Get((long)d.BlockId).BlockName,
                                VillageName = villageRepository.Get((long)d.VillageId).VillageName,
                                SiteName = siteRepository.Get((long)d.SiteId)?.SiteName ?? "Site Not Exist",
                                SIName = sIRepository.Get((long)d.SIId)?.SIName ?? "SI Not Exist",
                                InspectionDoneBy = d.UpdatedBy,
                                InspectionDate = d.InspectionDate,
                                WorkingStatus = d.IsSystemWorking == true ? "Working" : "Not Working",
                                FaultyRemark = d.IsSystemWorkingRemarks,
                                Image1 = d.SystemMaintanenceImage,
                                Image2 = d.SystemWorkingImage

                            }).ToList();
                    }
                    else if (ProjectId == 16)
                    {
                        data = OGPPalreadyCompletedRepository.ListAll().Where(p => p.DistrictId == DistrictId && p.InspectionDate >= StartDate && p.InspectionDate <= EndDate)
                            .Select(d => new DownloadProjectReportModel
                            {
                                Id = d.Id,
                                SNo = SerialNumber++,
                                DistrictName = distRepository.Get((long)d.DistrictId).DistrictName,
                                BlockName = blockRepository.Get((long)d.BlockId).BlockName,
                                VillageName = villageRepository.Get((long)d.VillageId).VillageName,
                                SiteName = siteRepository.Get((long)d.SiteId)?.SiteName ?? "Site Not Exist",
                                SIName = sIRepository.Get((long)d.SIId)?.SIName ?? "SI Not Exist",
                                InspectionDoneBy = d.UpdatedBy,
                                InspectionDate = d.InspectionDate,
                                WorkingStatus = d.IsSystemWorking == true ? "Working" : "Not Working",
                                FaultyRemark = d.IsSystemWorkingRemarks,
                                Image1 = d.SystemMaintanenceImage,
                                Image2 = d.SystemWorkingImage,

                            }).ToList();
                    }
                    else if (ProjectId == 17)
                    {
                        data = HMalreadyCompletedRepository.ListAll().Where(p => p.DistrictId == DistrictId && p.InspectionDate >= StartDate && p.InspectionDate <= EndDate)
                            .Select(d => new DownloadProjectReportModel
                            {
                                Id = d.Id,
                                SNo = SerialNumber++,
                                DistrictName = distRepository.Get((long)d.DistrictId).DistrictName,
                                BlockName = blockRepository.Get((long)d.BlockId).BlockName,
                                VillageName = villageRepository.Get((long)d.VillageId).VillageName,
                                SiteName = siteRepository.Get((long)d.SiteId)?.SiteName ?? "Site Not Exist",
                                SIName = sIRepository.Get((long)d.SIId)?.SIName ?? "SI Not Exist",
                                InspectionDoneBy = d.UpdatedBy,
                                InspectionDate = d.InspectionDate,
                                WorkingStatus = d.IsSystemWorking == true ? "Working" : "Not Working",
                                FaultyRemark = d.Status,
                                Image1 = d.ImageWithCompleteSystem,

                            }).ToList();
                    }
                    else if (ProjectId == 18)
                    {
                        data = MMalreadyCompletedRepository.ListAll().Where(p => p.DistrictId == DistrictId && p.InspectionDate >= StartDate && p.InspectionDate <= EndDate)
                            .Select(d => new DownloadProjectReportModel
                            {
                                Id = d.Id,
                                SNo = SerialNumber++,
                                DistrictName = distRepository.Get((long)d.DistrictId).DistrictName,
                                BlockName = blockRepository.Get((long)d.BlockId).BlockName,
                                VillageName = villageRepository.Get((long)d.VillageId).VillageName,
                                SiteName = siteRepository.Get((long)d.SiteId)?.SiteName ?? "Site Not Exist",
                                SIName = sIRepository.Get((long)d.SIId)?.SIName ?? "SI Not Exist",
                                InspectionDoneBy = d.UpdatedBy,
                                InspectionDate = d.InspectionDate,
                                WorkingStatus = d.IsSystemWorking == true ? "Working" : "Not Working",
                                FaultyRemark = d.Status,
                                Image1 = d.UploadImage

                            }).ToList();
                    }
                    else if (ProjectId == 19)
                    {

                    }
                    else if (ProjectId == 20)
                    {

                    }
                    else if (ProjectId == 21)
                    {

                    }
                    else if (ProjectId == 22)
                    {

                    }
                    else if (ProjectId == 23)
                    {

                    }
                    else if (ProjectId == 24)
                    {

                    }
                }
            }


            return data;
        }


        public List<ShowProjectReportModel> ShowProjectReportList(long ProjectId, long DistrictId, DateTime StartDate, DateTime EndDate, long UserId)
        {
            var data = new List<ShowProjectReportModel>();
            int SerialNumber = 1;
            var districtList = GetAdminPanelDistrictList(UserId);
            var districtIds = districtList.Select(dl => dl.Id).ToList();

            if (ProjectId == 0)
            {
                if (DistrictId == 0)
                {
                    var jjmData = JJMalreadyCompletedRepository
                                .ListAll(d => districtIds.Contains((long)d.DistrictId) && d.InspectionDate >= StartDate && d.InspectionDate <= EndDate)
                                .Select(d => new ShowProjectReportModel
                                {
                                    Id = d.Id,
                                    SNo = SerialNumber++,
                                    ProjectName = "Jal Jivan Mission",
                                    DistrictName = distRepository.Get((long)d.DistrictId).DistrictName,
                                    BlockName = blockRepository.Get((long)d.BlockId).BlockName,
                                    VillageName = villageRepository.Get((long)d.VillageId).VillageName,
                                    SiteName = siteRepository.Get((long)d.SiteId)?.SiteName ?? "Site Not Exist",
                                    SIName = sIRepository.Get((long)d.SIId)?.SIName ?? "SI Not Exist",
                                    InspectionDoneBy = d.UpdatedBy,
                                    InspectionDate = d.InspectionDate,
                                    WorkingStatus = d.IsSystemWorking == true ? "Working" : "Not Working",
                                    FaultyRemark = d.TechnicalFaultRemark

                                })
                                .ToList();

                    var otjjmData = OTJJMalreadyCompletedRepository
                        .ListAll(d => districtIds.Contains((long)d.DistrictId) && d.InspectionDate >= StartDate && d.InspectionDate <= EndDate)
                        .Select(d => new ShowProjectReportModel
                        {
                            Id = d.Id,
                            SNo = SerialNumber++,
                            ProjectName = "Other than Jal Jivan Mission",
                            DistrictName = distRepository.Get((long)d.DistrictId).DistrictName,
                            BlockName = blockRepository.Get((long)d.BlockId).BlockName,
                            VillageName = villageRepository.Get((long)d.VillageId).VillageName,
                            SiteName = siteRepository.Get((long)d.SiteId)?.SiteName ?? "Site Not Exist",
                            SIName = sIRepository.Get((long)d.SIId)?.SIName ?? "SI Not Exist",
                            InspectionDoneBy = d.UpdatedBy,
                            InspectionDate = d.InspectionDate,
                            WorkingStatus = d.IsSystemWorking == true ? "Working" : "Not Working",
                            FaultyRemark = d.IsSystemWorkingRemark
                        })
                        .ToList();

                    var ssyData = SSYalreadyCompletedRepository
                        .ListAll(d => districtIds.Contains((long)d.DistrictId) && d.InspectionDate >= StartDate && d.InspectionDate <= EndDate)
                        .Select(d => new ShowProjectReportModel
                        {
                            Id = d.Id,
                            SNo = SerialNumber++,
                            ProjectName = "Saur Sujla Yojna",
                            DistrictName = distRepository.Get((long)d.DistrictId).DistrictName,
                            BlockName = blockRepository.Get((long)d.BlockId).BlockName,
                            VillageName = villageRepository.Get((long)d.VillageId).VillageName,
                            SiteName = siteRepository.Get((long)d.SiteId)?.SiteName ?? "Site Not Exist",
                            SIName = sIRepository.Get((long)d.SIId)?.SIName ?? "SI Not Exist",
                            InspectionDoneBy = d.UpdatedBy,
                            InspectionDate = d.InspectionDate,
                            WorkingStatus = d.IsSystemWorking == true ? "Working" : "Not Working",
                            FaultyRemark = d.IsSystemWorkingRemarks
                        })
                        .ToList();

                    var cmData = CMalreadyCompletedRepository
                        .ListAll(d => districtIds.Contains((long)d.DistrictId) && d.InspectionDate >= StartDate && d.InspectionDate <= EndDate)
                        .Select(d => new ShowProjectReportModel
                        {
                            Id = d.Id,
                            SNo = SerialNumber++,
                            ProjectName = "CM Gaon Ganga Yojna",
                            DistrictName = distRepository.Get((long)d.DistrictId).DistrictName,
                            BlockName = blockRepository.Get((long)d.BlockId).BlockName,
                            VillageName = villageRepository.Get((long)d.VillageId).VillageName,
                            SiteName = siteRepository.Get((long)d.SiteId)?.SiteName ?? "Site Not Exist",
                            SIName = sIRepository.Get((long)d.SIId)?.SIName ?? "SI Not Exist",
                            InspectionDoneBy = d.UpdatedBy,
                            InspectionDate = d.InspectionDate,
                            WorkingStatus = d.IsSystemWorking == true ? "Working" : "Not Working",
                            FaultyRemark = d.FencingAndGateStatusRemark
                        })
                        .ToList();

                    var CIData = CIalreadyCompletedRepository
                        .ListAll(d => districtIds.Contains((long)d.DistrictId) && d.InspectionDate >= StartDate && d.InspectionDate <= EndDate)
                        .Select(d => new ShowProjectReportModel
                        {
                            Id = d.Id,
                            SNo = SerialNumber++,
                            ProjectName = "Community Irrigation",
                            DistrictName = distRepository.Get((long)d.DistrictId).DistrictName,
                            BlockName = blockRepository.Get((long)d.BlockId).BlockName,
                            VillageName = villageRepository.Get((long)d.VillageId).VillageName,
                            SiteName = siteRepository.Get((long)d.SiteId)?.SiteName ?? "Site Not Exist",
                            SIName = sIRepository.Get((long)d.SIId)?.SIName ?? "SI Not Exist",
                            InspectionDoneBy = d.UpdatedBy,
                            InspectionDate = d.InspectionDate,
                            WorkingStatus = d.IsSystemWorking == true ? "Working" : "Not Working",
                            FaultyRemark = d.FencingAndGateStatusRemark
                        })
                        .ToList();

                    var rveddgData = RVEDDGalreadyCompletedRepository
                        .ListAll(d => districtIds.Contains((long)d.DistrictId) && d.InspectionDate >= StartDate && d.InspectionDate <= EndDate)
                        .Select(d => new ShowProjectReportModel
                        {
                            Id = d.Id,
                            SNo = SerialNumber++,
                            ProjectName = "RVE-DDG Monitoring",
                            DistrictName = distRepository.Get((long)d.DistrictId).DistrictName,
                            BlockName = blockRepository.Get((long)d.BlockId).BlockName,
                            VillageName = villageRepository.Get((long)d.VillageId).VillageName,
                            SiteName = siteRepository.Get((long)d.SiteId)?.SiteName ?? "Site Not Exist",
                            SIName = sIRepository.Get((long)d.SIId)?.SIName ?? "SI Not Exist",
                            InspectionDoneBy = d.UpdatedBy,
                            InspectionDate = d.InspectionDate,
                            WorkingStatus = d.IsSystemWorking == true ? "Working" : "Not Working",
                            FaultyRemark = d.IsSystemWorkingRemarks
                        })
                        .ToList();

                    var OTrveddgData = OTRVEDDGalreadyCompletedRepository
                        .ListAll(d => districtIds.Contains((long)d.DistrictId) && d.InspectionDate >= StartDate && d.InspectionDate <= EndDate)
                        .Select(d => new ShowProjectReportModel
                        {
                            Id = d.Id,
                            SNo = SerialNumber++,
                            ProjectName = "Other than RVE-DDG Monitoring",
                            DistrictName = distRepository.Get((long)d.DistrictId).DistrictName,
                            BlockName = blockRepository.Get((long)d.BlockId).BlockName,
                            VillageName = villageRepository.Get((long)d.VillageId).VillageName,
                            SiteName = siteRepository.Get((long)d.SiteId)?.SiteName ?? "Site Not Exist",
                            SIName = sIRepository.Get((long)d.SIId)?.SIName ?? "SI Not Exist",
                            InspectionDoneBy = d.UpdatedBy,
                            InspectionDate = d.InspectionDate,
                            WorkingStatus = d.IsSystemWorking == true ? "Working" : "Not Working",
                            FaultyRemark = d.IsSystemWorkingRemarks
                        })
                        .ToList();

                    var OnGridData = OGPPalreadyCompletedRepository
                        .ListAll(d => districtIds.Contains((long)d.DistrictId) && d.InspectionDate >= StartDate && d.InspectionDate <= EndDate)
                        .Select(d => new ShowProjectReportModel
                        {
                            Id = d.Id,
                            SNo = SerialNumber++,
                            ProjectName = "On Grid Power Plant",
                            DistrictName = distRepository.Get((long)d.DistrictId).DistrictName,
                            BlockName = blockRepository.Get((long)d.BlockId).BlockName,
                            VillageName = villageRepository.Get((long)d.VillageId).VillageName,
                            SiteName = siteRepository.Get((long)d.SiteId)?.SiteName ?? "Site Not Exist",
                            SIName = sIRepository.Get((long)d.SIId)?.SIName ?? "SI Not Exist",
                            InspectionDoneBy = d.UpdatedBy,
                            InspectionDate = d.InspectionDate,
                            WorkingStatus = d.IsSystemWorking == true ? "Working" : "Not Working",
                            FaultyRemark = d.IsSystemWorkingRemarks
                        })
                        .ToList();

                    var hmData = HMalreadyCompletedRepository
                        .ListAll(d => districtIds.Contains((long)d.DistrictId) && d.InspectionDate >= StartDate && d.InspectionDate <= EndDate)
                        .Select(d => new ShowProjectReportModel
                        {
                            Id = d.Id,
                            SNo = SerialNumber++,
                            ProjectName = "High Mast",
                            DistrictName = distRepository.Get((long)d.DistrictId).DistrictName,
                            BlockName = blockRepository.Get((long)d.BlockId).BlockName,
                            VillageName = villageRepository.Get((long)d.VillageId).VillageName,
                            SiteName = siteRepository.Get((long)d.SiteId)?.SiteName ?? "Site Not Exist",
                            SIName = sIRepository.Get((long)d.SIId)?.SIName ?? "SI Not Exist",
                            InspectionDoneBy = d.UpdatedBy,
                            InspectionDate = d.InspectionDate,
                            WorkingStatus = d.IsSystemWorking == true ? "Working" : "Not Working",
                            FaultyRemark = d.RopeWireStatus
                        })
                        .ToList();

                    var mmData = MMalreadyCompletedRepository
                        .ListAll(d => districtIds.Contains((long)d.DistrictId) && d.InspectionDate >= StartDate && d.InspectionDate <= EndDate)
                        .Select(d => new ShowProjectReportModel
                        {
                            Id = d.Id,
                            SNo = SerialNumber++,
                            ProjectName = "Mini Mast",
                            DistrictName = distRepository.Get((long)d.DistrictId).DistrictName,
                            BlockName = blockRepository.Get((long)d.BlockId).BlockName,
                            VillageName = villageRepository.Get((long)d.VillageId).VillageName,
                            SiteName = siteRepository.Get((long)d.SiteId)?.SiteName ?? "Site Not Exist",
                            SIName = sIRepository.Get((long)d.SIId)?.SIName ?? "SI Not Exist",
                            InspectionDoneBy = d.UpdatedBy,
                            InspectionDate = d.InspectionDate,
                            WorkingStatus = d.IsSystemWorking == true ? "Working" : "Not Working",
                            FaultyRemark = d.Status
                        })
                        .ToList();

                    var bioGasData = bioGasalreadyCompletedRepository
                        .ListAll(d => districtIds.Contains((long)d.DistrictId) && d.InspectionDate >= StartDate && d.InspectionDate <= EndDate)
                        .Select(d => new ShowProjectReportModel
                        {
                            Id = d.Id,
                            SNo = SerialNumber++,
                            ProjectName = "Biogas",
                            DistrictName = distRepository.Get((long)d.DistrictId).DistrictName,
                            BlockName = blockRepository.Get((long)d.BlockId).BlockName,
                            VillageName = villageRepository.Get((long)d.VillageId).VillageName,
                            SiteName = siteRepository.Get((long)d.SiteId)?.SiteName ?? "Site Not Exist",
                            SIName = sIRepository.Get((long)d.SIId)?.SIName ?? "SI Not Exist",
                            InspectionDoneBy = d.UpdatedBy,
                            InspectionDate = d.InspectionDate,
                            WorkingStatus = d.IsSystemWorking == true ? "Working" : "Not Working",
                            FaultyRemark = d.Remarks
                        })
                        .ToList();


                    var groupedProjects = jjmData
                            .Concat(otjjmData)
                            .Concat(ssyData)
                            .Concat(cmData)
                            .Concat(CIData)
                            .Concat(rveddgData)
                            .Concat(OTrveddgData)
                            .Concat(OnGridData)
                            .Concat(hmData)
                            .Concat(mmData)
                            .Concat(bioGasData)
                            .ToList();



                    data = groupedProjects;
                }
                else
                {
                    var jjmData = JJMalreadyCompletedRepository
                                .ListAll(d => d.DistrictId == DistrictId && d.InspectionDate >= StartDate && d.InspectionDate <= EndDate)
                                .Select(d => new ShowProjectReportModel
                                {
                                    Id = d.Id,
                                    SNo = SerialNumber++,
                                    ProjectName = "Jal Jivan Mission",
                                    DistrictName = distRepository.Get((long)d.DistrictId).DistrictName,
                                    BlockName = blockRepository.Get((long)d.BlockId).BlockName,
                                    VillageName = villageRepository.Get((long)d.VillageId).VillageName,
                                    SiteName = siteRepository.Get((long)d.SiteId)?.SiteName ?? "Site Not Exist",
                                    SIName = sIRepository.Get((long)d.SIId)?.SIName ?? "SI Not Exist",
                                    InspectionDoneBy = d.UpdatedBy,
                                    InspectionDate = d.InspectionDate,
                                    WorkingStatus = d.IsSystemWorking == true ? "Working" : "Not Working",
                                    FaultyRemark = d.TechnicalFaultRemark

                                })
                                .ToList();

                    var otjjmData = OTJJMalreadyCompletedRepository
                        .ListAll(d => d.DistrictId == DistrictId && d.InspectionDate >= StartDate && d.InspectionDate <= EndDate)
                        .Select(d => new ShowProjectReportModel
                        {
                            Id = d.Id,
                            SNo = SerialNumber++,
                            ProjectName = "Other than Jal Jivan Mission",
                            DistrictName = distRepository.Get((long)d.DistrictId).DistrictName,
                            BlockName = blockRepository.Get((long)d.BlockId).BlockName,
                            VillageName = villageRepository.Get((long)d.VillageId).VillageName,
                            SiteName = siteRepository.Get((long)d.SiteId)?.SiteName ?? "Site Not Exist",
                            SIName = sIRepository.Get((long)d.SIId)?.SIName ?? "SI Not Exist",
                            InspectionDoneBy = d.UpdatedBy,
                            InspectionDate = d.InspectionDate,
                            WorkingStatus = d.IsSystemWorking == true ? "Working" : "Not Working",
                            FaultyRemark = d.IsSystemWorkingRemark
                        })
                        .ToList();

                    var ssyData = SSYalreadyCompletedRepository
                        .ListAll(d => d.DistrictId == DistrictId && d.InspectionDate >= StartDate && d.InspectionDate <= EndDate)
                        .Select(d => new ShowProjectReportModel
                        {
                            Id = d.Id,
                            SNo = SerialNumber++,
                            ProjectName = "Saur Sujla Yojna",
                            DistrictName = distRepository.Get((long)d.DistrictId).DistrictName,
                            BlockName = blockRepository.Get((long)d.BlockId).BlockName,
                            VillageName = villageRepository.Get((long)d.VillageId).VillageName,
                            SiteName = siteRepository.Get((long)d.SiteId)?.SiteName ?? "Site Not Exist",
                            SIName = sIRepository.Get((long)d.SIId)?.SIName ?? "SI Not Exist",
                            InspectionDoneBy = d.UpdatedBy,
                            InspectionDate = d.InspectionDate,
                            WorkingStatus = d.IsSystemWorking == true ? "Working" : "Not Working",
                            FaultyRemark = d.IsSystemWorkingRemarks
                        })
                        .ToList();

                    var cmData = CMalreadyCompletedRepository
                        .ListAll(d => d.DistrictId == DistrictId && d.InspectionDate >= StartDate && d.InspectionDate <= EndDate)
                        .Select(d => new ShowProjectReportModel
                        {
                            Id = d.Id,
                            SNo = SerialNumber++,
                            ProjectName = "CM Gaon Ganga Yojna",
                            DistrictName = distRepository.Get((long)d.DistrictId).DistrictName,
                            BlockName = blockRepository.Get((long)d.BlockId).BlockName,
                            VillageName = villageRepository.Get((long)d.VillageId).VillageName,
                            SiteName = siteRepository.Get((long)d.SiteId)?.SiteName ?? "Site Not Exist",
                            SIName = sIRepository.Get((long)d.SIId)?.SIName ?? "SI Not Exist",
                            InspectionDoneBy = d.UpdatedBy,
                            InspectionDate = d.InspectionDate,
                            WorkingStatus = d.IsSystemWorking == true ? "Working" : "Not Working",
                            FaultyRemark = d.FencingAndGateStatusRemark
                        })
                        .ToList();

                    var CIData = CIalreadyCompletedRepository
                        .ListAll(d => d.DistrictId == DistrictId && d.InspectionDate >= StartDate && d.InspectionDate <= EndDate)
                        .Select(d => new ShowProjectReportModel
                        {
                            Id = d.Id,
                            SNo = SerialNumber++,
                            ProjectName = "Community Irrigation",
                            DistrictName = distRepository.Get((long)d.DistrictId).DistrictName,
                            BlockName = blockRepository.Get((long)d.BlockId).BlockName,
                            VillageName = villageRepository.Get((long)d.VillageId).VillageName,
                            SiteName = siteRepository.Get((long)d.SiteId)?.SiteName ?? "Site Not Exist",
                            SIName = sIRepository.Get((long)d.SIId)?.SIName ?? "SI Not Exist",
                            InspectionDoneBy = d.UpdatedBy,
                            InspectionDate = d.InspectionDate,
                            WorkingStatus = d.IsSystemWorking == true ? "Working" : "Not Working",
                            FaultyRemark = d.FencingAndGateStatusRemark
                        })
                        .ToList();

                    var rveddgData = RVEDDGalreadyCompletedRepository
                        .ListAll(d => d.DistrictId == DistrictId && d.InspectionDate >= StartDate && d.InspectionDate <= EndDate)
                        .Select(d => new ShowProjectReportModel
                        {
                            Id = d.Id,
                            SNo = SerialNumber++,
                            ProjectName = "RVE-DDG Monitoring",
                            DistrictName = distRepository.Get((long)d.DistrictId).DistrictName,
                            BlockName = blockRepository.Get((long)d.BlockId).BlockName,
                            VillageName = villageRepository.Get((long)d.VillageId).VillageName,
                            SiteName = siteRepository.Get((long)d.SiteId)?.SiteName ?? "Site Not Exist",
                            SIName = sIRepository.Get((long)d.SIId)?.SIName ?? "SI Not Exist",
                            InspectionDoneBy = d.UpdatedBy,
                            InspectionDate = d.InspectionDate,
                            WorkingStatus = d.IsSystemWorking == true ? "Working" : "Not Working",
                            FaultyRemark = d.IsSystemWorkingRemarks
                        })
                        .ToList();

                    var OTrveddgData = OTRVEDDGalreadyCompletedRepository
                        .ListAll(d => d.DistrictId == DistrictId && d.InspectionDate >= StartDate && d.InspectionDate <= EndDate)
                        .Select(d => new ShowProjectReportModel
                        {
                            Id = d.Id,
                            SNo = SerialNumber++,
                            ProjectName = "Other than RVE-DDG Monitoring",
                            DistrictName = distRepository.Get((long)d.DistrictId).DistrictName,
                            BlockName = blockRepository.Get((long)d.BlockId).BlockName,
                            VillageName = villageRepository.Get((long)d.VillageId).VillageName,
                            SiteName = siteRepository.Get((long)d.SiteId)?.SiteName ?? "Site Not Exist",
                            SIName = sIRepository.Get((long)d.SIId)?.SIName ?? "SI Not Exist",
                            InspectionDoneBy = d.UpdatedBy,
                            InspectionDate = d.InspectionDate,
                            WorkingStatus = d.IsSystemWorking == true ? "Working" : "Not Working",
                            FaultyRemark = d.IsSystemWorkingRemarks
                        })
                        .ToList();

                    var OnGridData = OGPPalreadyCompletedRepository
                        .ListAll(d => d.DistrictId == DistrictId && d.InspectionDate >= StartDate && d.InspectionDate <= EndDate)
                        .Select(d => new ShowProjectReportModel
                        {
                            Id = d.Id,
                            SNo = SerialNumber++,
                            ProjectName = "On Grid Power Plant",
                            DistrictName = distRepository.Get((long)d.DistrictId).DistrictName,
                            BlockName = blockRepository.Get((long)d.BlockId).BlockName,
                            VillageName = villageRepository.Get((long)d.VillageId).VillageName,
                            SiteName = siteRepository.Get((long)d.SiteId)?.SiteName ?? "Site Not Exist",
                            SIName = sIRepository.Get((long)d.SIId)?.SIName ?? "SI Not Exist",
                            InspectionDoneBy = d.UpdatedBy,
                            InspectionDate = d.InspectionDate,
                            WorkingStatus = d.IsSystemWorking == true ? "Working" : "Not Working",
                            FaultyRemark = d.IsSystemWorkingRemarks
                        })
                        .ToList();

                    var hmData = HMalreadyCompletedRepository
                        .ListAll(d => d.DistrictId == DistrictId && d.InspectionDate >= StartDate && d.InspectionDate <= EndDate)
                        .Select(d => new ShowProjectReportModel
                        {
                            Id = d.Id,
                            SNo = SerialNumber++,
                            ProjectName = "High Mast",
                            DistrictName = distRepository.Get((long)d.DistrictId).DistrictName,
                            BlockName = blockRepository.Get((long)d.BlockId).BlockName,
                            VillageName = villageRepository.Get((long)d.VillageId).VillageName,
                            SiteName = siteRepository.Get((long)d.SiteId)?.SiteName ?? "Site Not Exist",
                            SIName = sIRepository.Get((long)d.SIId)?.SIName ?? "SI Not Exist",
                            InspectionDoneBy = d.UpdatedBy,
                            InspectionDate = d.InspectionDate,
                            WorkingStatus = d.IsSystemWorking == true ? "Working" : "Not Working",
                            FaultyRemark = d.RopeWireStatus
                        })
                        .ToList();

                    var mmData = MMalreadyCompletedRepository
                        .ListAll(d => d.DistrictId == DistrictId && d.InspectionDate >= StartDate && d.InspectionDate <= EndDate)
                        .Select(d => new ShowProjectReportModel
                        {
                            Id = d.Id,
                            SNo = SerialNumber++,
                            ProjectName = "Mini Mast",
                            DistrictName = distRepository.Get((long)d.DistrictId).DistrictName,
                            BlockName = blockRepository.Get((long)d.BlockId).BlockName,
                            VillageName = villageRepository.Get((long)d.VillageId).VillageName,
                            SiteName = siteRepository.Get((long)d.SiteId)?.SiteName ?? "Site Not Exist",
                            SIName = sIRepository.Get((long)d.SIId)?.SIName ?? "SI Not Exist",
                            InspectionDoneBy = d.UpdatedBy,
                            InspectionDate = d.InspectionDate,
                            WorkingStatus = d.IsSystemWorking == true ? "Working" : "Not Working",
                            FaultyRemark = d.Status
                        })
                        .ToList();

                    var bioGasData = bioGasalreadyCompletedRepository
                        .ListAll(d => d.DistrictId == DistrictId && d.InspectionDate >= StartDate && d.InspectionDate <= EndDate)
                        .Select(d => new ShowProjectReportModel
                        {
                            Id = d.Id,
                            SNo = SerialNumber++,
                            ProjectName = "Biogas",
                            DistrictName = distRepository.Get((long)d.DistrictId).DistrictName,
                            BlockName = blockRepository.Get((long)d.BlockId).BlockName,
                            VillageName = villageRepository.Get((long)d.VillageId).VillageName,
                            SiteName = siteRepository.Get((long)d.SiteId)?.SiteName ?? "Site Not Exist",
                            SIName = sIRepository.Get((long)d.SIId)?.SIName ?? "SI Not Exist",
                            InspectionDoneBy = d.UpdatedBy,
                            InspectionDate = d.InspectionDate,
                            WorkingStatus = d.IsSystemWorking == true ? "Working" : "Not Working",
                            FaultyRemark = d.Remarks
                        })
                        .ToList();


                    var groupedProjects = jjmData
                            .Concat(otjjmData)
                            .Concat(ssyData)
                            .Concat(cmData)
                            .Concat(CIData)
                            .Concat(rveddgData)
                            .Concat(OTrveddgData)
                            .Concat(OnGridData)
                            .Concat(hmData)
                            .Concat(mmData)
                            .Concat(bioGasData)
                            .ToList();


                    data = groupedProjects;
                }
            }
            else
            {
                if (DistrictId == 0)
                {
                    if (ProjectId == 5 || ProjectId == 24)
                    {
                        data = bioGasalreadyCompletedRepository.ListAll().Where(p => districtIds.Contains((long)p.DistrictId) && p.InspectionDate >= StartDate && p.InspectionDate <= EndDate)
                            .Select(d => new ShowProjectReportModel
                            {
                                Id = d.Id,
                                SNo = SerialNumber++,
                                ProjectName = "Biogas",
                                DistrictName = distRepository.Get((long)d.DistrictId).DistrictName,
                                BlockName = blockRepository.Get((long)d.BlockId).BlockName,
                                VillageName = villageRepository.Get((long)d.VillageId).VillageName,
                                SiteName = siteRepository.Get((long)d.SiteId)?.SiteName ?? "Site Not Exist",
                                SIName = sIRepository.Get((long)d.SIId)?.SIName ?? "SI Not Exist",
                                InspectionDoneBy = d.UpdatedBy,
                                InspectionDate = d.InspectionDate,
                                WorkingStatus = d.IsSystemWorking == true ? "Working" : "Not Working",
                                FaultyRemark = d.Remarks

                            }).ToList();
                    }
                    else if (ProjectId == 7)
                    {
                        data = JJMalreadyCompletedRepository.ListAll().Where(p => districtIds.Contains((long)p.DistrictId) && p.InspectionDate >= StartDate && p.InspectionDate <= EndDate)
                            .Select(d => new ShowProjectReportModel
                            {
                                Id = d.Id,
                                SNo = SerialNumber++,
                                ProjectName = "Jal Jivan Mission",
                                DistrictName = distRepository.Get((long)d.DistrictId).DistrictName,
                                BlockName = blockRepository.Get((long)d.BlockId).BlockName,
                                VillageName = villageRepository.Get((long)d.VillageId).VillageName,
                                SiteName = siteRepository.Get((long)d.SiteId)?.SiteName ?? "Site Not Exist",
                                SIName = sIRepository.Get((long)d.SIId)?.SIName ?? "SI Not Exist",
                                InspectionDoneBy = d.UpdatedBy,
                                InspectionDate = d.InspectionDate,
                                WorkingStatus = d.IsSystemWorking == true ? "Working" : "Not Working",
                                FaultyRemark = d.TechnicalFaultRemark

                            }).ToList();
                    }
                    else if (ProjectId == 8)
                    {
                        data = OTJJMalreadyCompletedRepository.ListAll().Where(p => districtIds.Contains((long)p.DistrictId) && p.InspectionDate >= StartDate && p.InspectionDate <= EndDate)
                            .Select(d => new ShowProjectReportModel
                            {
                                Id = d.Id,
                                SNo = SerialNumber++,
                                ProjectName = "Other than Jal Jivan Mission",
                                DistrictName = distRepository.Get((long)d.DistrictId).DistrictName,
                                BlockName = blockRepository.Get((long)d.BlockId).BlockName,
                                VillageName = villageRepository.Get((long)d.VillageId).VillageName,
                                SiteName = siteRepository.Get((long)d.SiteId)?.SiteName ?? "Site Not Exist",
                                SIName = sIRepository.Get((long)d.SIId)?.SIName ?? "SI Not Exist",
                                InspectionDoneBy = d.UpdatedBy,
                                InspectionDate = d.InspectionDate,
                                WorkingStatus = d.IsSystemWorking == true ? "Working" : "Not Working",
                                FaultyRemark = d.IsSystemWorkingRemark

                            }).ToList();
                    }
                    else if (ProjectId == 9)
                    {

                    }
                    else if (ProjectId == 10)
                    {
                        data = SSYalreadyCompletedRepository.ListAll().Where(p => districtIds.Contains((long)p.DistrictId) && p.InspectionDate >= StartDate && p.InspectionDate <= EndDate)
                            .Select(d => new ShowProjectReportModel
                            {
                                Id = d.Id,
                                SNo = SerialNumber++,
                                ProjectName = "Saur Sujla Yojna",
                                DistrictName = distRepository.Get((long)d.DistrictId).DistrictName,
                                BlockName = blockRepository.Get((long)d.BlockId).BlockName,
                                VillageName = villageRepository.Get((long)d.VillageId).VillageName,
                                SiteName = siteRepository.Get((long)d.SiteId)?.SiteName ?? "Site Not Exist",
                                SIName = sIRepository.Get((long)d.SIId)?.SIName ?? "SI Not Exist",
                                InspectionDoneBy = d.UpdatedBy,
                                InspectionDate = d.InspectionDate,
                                WorkingStatus = d.IsSystemWorking == true ? "Working" : "Not Working",
                                FaultyRemark = d.IsSystemWorkingRemarks

                            }).ToList();
                    }
                    else if (ProjectId == 11)
                    {

                    }
                    else if (ProjectId == 12)
                    {
                        data = CMalreadyCompletedRepository.ListAll().Where(p => districtIds.Contains((long)p.DistrictId) && p.InspectionDate >= StartDate && p.InspectionDate <= EndDate)
                            .Select(d => new ShowProjectReportModel
                            {
                                Id = d.Id,
                                SNo = SerialNumber++,
                                ProjectName = "CM Gaon Ganga Yojna",
                                DistrictName = distRepository.Get((long)d.DistrictId).DistrictName,
                                BlockName = blockRepository.Get((long)d.BlockId).BlockName,
                                VillageName = villageRepository.Get((long)d.VillageId).VillageName,
                                SiteName = siteRepository.Get((long)d.SiteId)?.SiteName ?? "Site Not Exist",
                                SIName = sIRepository.Get((long)d.SIId)?.SIName ?? "SI Not Exist",
                                InspectionDoneBy = d.UpdatedBy,
                                InspectionDate = d.InspectionDate,
                                WorkingStatus = d.IsSystemWorking == true ? "Working" : "Not Working",
                                FaultyRemark = d.FencingAndGateStatusRemark

                            }).ToList();
                    }
                    else if (ProjectId == 13)
                    {
                        data = CIalreadyCompletedRepository.ListAll().Where(p => districtIds.Contains((long)p.DistrictId) && p.InspectionDate >= StartDate && p.InspectionDate <= EndDate)
                            .Select(d => new ShowProjectReportModel
                            {
                                Id = d.Id,
                                SNo = SerialNumber++,
                                ProjectName = "Community Irrigation",
                                DistrictName = distRepository.Get((long)d.DistrictId).DistrictName,
                                BlockName = blockRepository.Get((long)d.BlockId).BlockName,
                                VillageName = villageRepository.Get((long)d.VillageId).VillageName,
                                SiteName = siteRepository.Get((long)d.SiteId)?.SiteName ?? "Site Not Exist",
                                SIName = sIRepository.Get((long)d.SIId)?.SIName ?? "SI Not Exist",
                                InspectionDoneBy = d.UpdatedBy,
                                InspectionDate = d.InspectionDate,
                                WorkingStatus = d.IsSystemWorking == true ? "Working" : "Not Working",
                                FaultyRemark = d.FencingAndGateStatusRemark

                            }).ToList();
                    }
                    else if (ProjectId == 14)
                    {
                        data = RVEDDGalreadyCompletedRepository.ListAll().Where(p => districtIds.Contains((long)p.DistrictId) && p.InspectionDate >= StartDate && p.InspectionDate <= EndDate)
                            .Select(d => new ShowProjectReportModel
                            {
                                Id = d.Id,
                                SNo = SerialNumber++,
                                ProjectName = "RVE-DDG Monitoring",
                                DistrictName = distRepository.Get((long)d.DistrictId).DistrictName,
                                BlockName = blockRepository.Get((long)d.BlockId).BlockName,
                                VillageName = villageRepository.Get((long)d.VillageId).VillageName,
                                SiteName = siteRepository.Get((long)d.SiteId)?.SiteName ?? "Site Not Exist",
                                SIName = sIRepository.Get((long)d.SIId)?.SIName ?? "SI Not Exist",
                                InspectionDoneBy = d.UpdatedBy,
                                InspectionDate = d.InspectionDate,
                                WorkingStatus = d.IsSystemWorking == true ? "Working" : "Not Working",
                                FaultyRemark = d.IsSystemWorkingRemarks

                            }).ToList();
                    }
                    else if (ProjectId == 15)
                    {
                        data = OTRVEDDGalreadyCompletedRepository.ListAll().Where(p => districtIds.Contains((long)p.DistrictId) && p.InspectionDate >= StartDate && p.InspectionDate <= EndDate)
                            .Select(d => new ShowProjectReportModel
                            {
                                Id = d.Id,
                                SNo = SerialNumber++,
                                ProjectName = "Other than RVE-DDG Monitoring",
                                DistrictName = distRepository.Get((long)d.DistrictId).DistrictName,
                                BlockName = blockRepository.Get((long)d.BlockId).BlockName,
                                VillageName = villageRepository.Get((long)d.VillageId).VillageName,
                                SiteName = siteRepository.Get((long)d.SiteId)?.SiteName ?? "Site Not Exist",
                                SIName = sIRepository.Get((long)d.SIId)?.SIName ?? "SI Not Exist",
                                InspectionDoneBy = d.UpdatedBy,
                                InspectionDate = d.InspectionDate,
                                WorkingStatus = d.IsSystemWorking == true ? "Working" : "Not Working",
                                FaultyRemark = d.IsSystemWorkingRemarks

                            }).ToList();
                    }
                    else if (ProjectId == 16)
                    {
                        data = OGPPalreadyCompletedRepository.ListAll().Where(p => districtIds.Contains((long)p.DistrictId) && p.InspectionDate >= StartDate && p.InspectionDate <= EndDate)
                            .Select(d => new ShowProjectReportModel
                            {
                                Id = d.Id,
                                SNo = SerialNumber++,
                                ProjectName = "On Grid Power Plant",
                                DistrictName = distRepository.Get((long)d.DistrictId).DistrictName,
                                BlockName = blockRepository.Get((long)d.BlockId).BlockName,
                                VillageName = villageRepository.Get((long)d.VillageId).VillageName,
                                SiteName = siteRepository.Get((long)d.SiteId)?.SiteName ?? "Site Not Exist",
                                SIName = sIRepository.Get((long)d.SIId)?.SIName ?? "SI Not Exist",
                                InspectionDoneBy = d.UpdatedBy,
                                InspectionDate = d.InspectionDate,
                                WorkingStatus = d.IsSystemWorking == true ? "Working" : "Not Working",
                                FaultyRemark = d.IsSystemWorkingRemarks

                            }).ToList();
                    }
                    else if (ProjectId == 17)
                    {
                        data = HMalreadyCompletedRepository.ListAll().Where(p => districtIds.Contains((long)p.DistrictId) && p.InspectionDate >= StartDate && p.InspectionDate <= EndDate)
                            .Select(d => new ShowProjectReportModel
                            {
                                Id = d.Id,
                                SNo = SerialNumber++,
                                ProjectName = "High Mast",
                                DistrictName = distRepository.Get((long)d.DistrictId).DistrictName,
                                BlockName = blockRepository.Get((long)d.BlockId).BlockName,
                                VillageName = villageRepository.Get((long)d.VillageId).VillageName,
                                SiteName = siteRepository.Get((long)d.SiteId)?.SiteName ?? "Site Not Exist",
                                SIName = sIRepository.Get((long)d.SIId)?.SIName ?? "SI Not Exist",
                                InspectionDoneBy = d.UpdatedBy,
                                InspectionDate = d.InspectionDate,
                                WorkingStatus = d.IsSystemWorking == true ? "Working" : "Not Working",
                                FaultyRemark = d.Status

                            }).ToList();
                    }
                    else if (ProjectId == 18)
                    {
                        data = MMalreadyCompletedRepository.ListAll().Where(p => districtIds.Contains((long)p.DistrictId) && p.InspectionDate >= StartDate && p.InspectionDate <= EndDate)
                            .Select(d => new ShowProjectReportModel
                            {
                                Id = d.Id,
                                SNo = SerialNumber++,
                                ProjectName = "Mini Mast",
                                DistrictName = distRepository.Get((long)d.DistrictId).DistrictName,
                                BlockName = blockRepository.Get((long)d.BlockId).BlockName,
                                VillageName = villageRepository.Get((long)d.VillageId).VillageName,
                                SiteName = siteRepository.Get((long)d.SiteId)?.SiteName ?? "Site Not Exist",
                                SIName = sIRepository.Get((long)d.SIId)?.SIName ?? "SI Not Exist",
                                InspectionDoneBy = d.UpdatedBy,
                                InspectionDate = d.InspectionDate,
                                WorkingStatus = d.IsSystemWorking == true ? "Working" : "Not Working",
                                FaultyRemark = d.Status

                            }).ToList();
                    }

                    else if (ProjectId == 19)
                    {

                    }
                    else if (ProjectId == 20)
                    {

                    }
                    else if (ProjectId == 21)
                    {

                    }
                    else if (ProjectId == 22)
                    {

                    }
                    else if (ProjectId == 23)
                    {

                    }
                }
                else
                {
                    if (ProjectId == 5 || ProjectId == 24)
                    {
                        data = bioGasalreadyCompletedRepository.ListAll().Where(p => p.DistrictId == DistrictId && p.InspectionDate >= StartDate && p.InspectionDate <= EndDate)
                            .Select(d => new ShowProjectReportModel
                            {
                                Id = d.Id,
                                SNo = SerialNumber++,
                                ProjectName = "Biogas",
                                DistrictName = distRepository.Get((long)d.DistrictId).DistrictName,
                                BlockName = blockRepository.Get((long)d.BlockId).BlockName,
                                VillageName = villageRepository.Get((long)d.VillageId).VillageName,
                                SiteName = siteRepository.Get((long)d.SiteId)?.SiteName ?? "Site Not Exist",
                                SIName = sIRepository.Get((long)d.SIId)?.SIName ?? "SI Not Exist",
                                InspectionDoneBy = d.UpdatedBy,
                                InspectionDate = d.InspectionDate,
                                WorkingStatus = d.IsSystemWorking == true ? "Working" : "Not Working",
                                FaultyRemark = d.Remarks

                            }).ToList();
                    }
                    else if (ProjectId == 7)
                    {
                        data = JJMalreadyCompletedRepository.ListAll().Where(p => p.DistrictId == DistrictId && p.InspectionDate >= StartDate && p.InspectionDate <= EndDate)
                            .Select(d => new ShowProjectReportModel
                            {
                                Id = d.Id,
                                SNo = SerialNumber++,
                                ProjectName = "Jal Jivan Mission",
                                DistrictName = distRepository.Get((long)d.DistrictId).DistrictName,
                                BlockName = blockRepository.Get((long)d.BlockId).BlockName,
                                VillageName = villageRepository.Get((long)d.VillageId).VillageName,
                                SiteName = siteRepository.Get((long)d.SiteId)?.SiteName ?? "Site Not Exist",
                                SIName = sIRepository.Get((long)d.SIId)?.SIName ?? "SI Not Exist",
                                InspectionDoneBy = d.UpdatedBy,
                                InspectionDate = d.InspectionDate,
                                WorkingStatus = d.IsSystemWorking == true ? "Working" : "Not Working",
                                FaultyRemark = d.TechnicalFaultRemark

                            }).ToList();
                    }
                    else if (ProjectId == 8)
                    {
                        data = OTJJMalreadyCompletedRepository.ListAll().Where(p => p.DistrictId == DistrictId && p.InspectionDate >= StartDate && p.InspectionDate <= EndDate)
                            .Select(d => new ShowProjectReportModel
                            {
                                Id = d.Id,
                                SNo = SerialNumber++,
                                ProjectName = "Other than Jal Jivan Mission",
                                DistrictName = distRepository.Get((long)d.DistrictId).DistrictName,
                                BlockName = blockRepository.Get((long)d.BlockId).BlockName,
                                VillageName = villageRepository.Get((long)d.VillageId).VillageName,
                                SiteName = siteRepository.Get((long)d.SiteId)?.SiteName ?? "Site Not Exist",
                                SIName = sIRepository.Get((long)d.SIId)?.SIName ?? "SI Not Exist",
                                InspectionDoneBy = d.UpdatedBy,
                                InspectionDate = d.InspectionDate,
                                WorkingStatus = d.IsSystemWorking == true ? "Working" : "Not Working",
                                FaultyRemark = d.IsSystemWorkingRemark

                            }).ToList();
                    }
                    else if (ProjectId == 9)
                    {

                    }
                    else if (ProjectId == 10)
                    {
                        data = SSYalreadyCompletedRepository.ListAll().Where(p => p.DistrictId == DistrictId && p.InspectionDate >= StartDate && p.InspectionDate <= EndDate)
                            .Select(d => new ShowProjectReportModel
                            {
                                Id = d.Id,
                                SNo = SerialNumber++,
                                ProjectName = "Saur Sujla Yojna",
                                DistrictName = distRepository.Get((long)d.DistrictId).DistrictName,
                                BlockName = blockRepository.Get((long)d.BlockId).BlockName,
                                VillageName = villageRepository.Get((long)d.VillageId).VillageName,
                                SiteName = siteRepository.Get((long)d.SiteId)?.SiteName ?? "Site Not Exist",
                                SIName = sIRepository.Get((long)d.SIId)?.SIName ?? "SI Not Exist",
                                InspectionDoneBy = d.UpdatedBy,
                                InspectionDate = d.InspectionDate,
                                WorkingStatus = d.IsSystemWorking == true ? "Working" : "Not Working",
                                FaultyRemark = d.IsSystemWorkingRemarks

                            }).ToList();
                    }
                    else if (ProjectId == 11)
                    {

                    }
                    else if (ProjectId == 12)
                    {
                        data = CMalreadyCompletedRepository.ListAll().Where(p => p.DistrictId == DistrictId && p.InspectionDate >= StartDate && p.InspectionDate <= EndDate)
                            .Select(d => new ShowProjectReportModel
                            {
                                Id = d.Id,
                                SNo = SerialNumber++,
                                ProjectName = "CM Gaon Ganga Yojna",
                                DistrictName = distRepository.Get((long)d.DistrictId).DistrictName,
                                BlockName = blockRepository.Get((long)d.BlockId).BlockName,
                                VillageName = villageRepository.Get((long)d.VillageId).VillageName,
                                SiteName = siteRepository.Get((long)d.SiteId)?.SiteName ?? "Site Not Exist",
                                SIName = sIRepository.Get((long)d.SIId)?.SIName ?? "SI Not Exist",
                                InspectionDoneBy = d.UpdatedBy,
                                InspectionDate = d.InspectionDate,
                                WorkingStatus = d.IsSystemWorking == true ? "Working" : "Not Working",
                                FaultyRemark = d.FencingAndGateStatusRemark

                            }).ToList();
                    }
                    else if (ProjectId == 13)
                    {
                        data = CIalreadyCompletedRepository.ListAll().Where(p => p.DistrictId == DistrictId && p.InspectionDate >= StartDate && p.InspectionDate <= EndDate)
                            .Select(d => new ShowProjectReportModel
                            {
                                Id = d.Id,
                                SNo = SerialNumber++,
                                ProjectName = "Community Irrigation",
                                DistrictName = distRepository.Get((long)d.DistrictId).DistrictName,
                                BlockName = blockRepository.Get((long)d.BlockId).BlockName,
                                VillageName = villageRepository.Get((long)d.VillageId).VillageName,
                                SiteName = siteRepository.Get((long)d.SiteId)?.SiteName ?? "Site Not Exist",
                                SIName = sIRepository.Get((long)d.SIId)?.SIName ?? "SI Not Exist",
                                InspectionDoneBy = d.UpdatedBy,
                                InspectionDate = d.InspectionDate,
                                WorkingStatus = d.IsSystemWorking == true ? "Working" : "Not Working",
                                FaultyRemark = d.FencingAndGateStatusRemark

                            }).ToList();
                    }
                    else if (ProjectId == 14)
                    {
                        data = RVEDDGalreadyCompletedRepository.ListAll().Where(p => p.DistrictId == DistrictId && p.InspectionDate >= StartDate && p.InspectionDate <= EndDate)
                            .Select(d => new ShowProjectReportModel
                            {
                                Id = d.Id,
                                SNo = SerialNumber++,
                                ProjectName = "RVE-DDG Monitoring",
                                DistrictName = distRepository.Get((long)d.DistrictId).DistrictName,
                                BlockName = blockRepository.Get((long)d.BlockId).BlockName,
                                VillageName = villageRepository.Get((long)d.VillageId).VillageName,
                                SiteName = siteRepository.Get((long)d.SiteId)?.SiteName ?? "Site Not Exist",
                                SIName = sIRepository.Get((long)d.SIId)?.SIName ?? "SI Not Exist",
                                InspectionDoneBy = d.UpdatedBy,
                                InspectionDate = d.InspectionDate,
                                WorkingStatus = d.IsSystemWorking == true ? "Working" : "Not Working",
                                FaultyRemark = d.IsSystemWorkingRemarks

                            }).ToList();
                    }
                    else if (ProjectId == 15)
                    {
                        data = OTRVEDDGalreadyCompletedRepository.ListAll().Where(p => p.DistrictId == DistrictId && p.InspectionDate >= StartDate && p.InspectionDate <= EndDate)
                            .Select(d => new ShowProjectReportModel
                            {
                                Id = d.Id,
                                SNo = SerialNumber++,
                                ProjectName = "Other than RVE-DDG Monitoring",
                                DistrictName = distRepository.Get((long)d.DistrictId).DistrictName,
                                BlockName = blockRepository.Get((long)d.BlockId).BlockName,
                                VillageName = villageRepository.Get((long)d.VillageId).VillageName,
                                SiteName = siteRepository.Get((long)d.SiteId)?.SiteName ?? "Site Not Exist",
                                SIName = sIRepository.Get((long)d.SIId)?.SIName ?? "SI Not Exist",
                                InspectionDoneBy = d.UpdatedBy,
                                InspectionDate = d.InspectionDate,
                                WorkingStatus = d.IsSystemWorking == true ? "Working" : "Not Working",
                                FaultyRemark = d.IsSystemWorkingRemarks

                            }).ToList();
                    }
                    else if (ProjectId == 16)
                    {
                        data = OGPPalreadyCompletedRepository.ListAll().Where(p => p.DistrictId == DistrictId && p.InspectionDate >= StartDate && p.InspectionDate <= EndDate)
                            .Select(d => new ShowProjectReportModel
                            {
                                Id = d.Id,
                                SNo = SerialNumber++,
                                ProjectName = "On Grid Power Plant",
                                DistrictName = distRepository.Get((long)d.DistrictId).DistrictName,
                                BlockName = blockRepository.Get((long)d.BlockId).BlockName,
                                VillageName = villageRepository.Get((long)d.VillageId).VillageName,
                                SiteName = siteRepository.Get((long)d.SiteId)?.SiteName ?? "Site Not Exist",
                                SIName = sIRepository.Get((long)d.SIId)?.SIName ?? "SI Not Exist",
                                InspectionDoneBy = d.UpdatedBy,
                                InspectionDate = d.InspectionDate,
                                WorkingStatus = d.IsSystemWorking == true ? "Working" : "Not Working",
                                FaultyRemark = d.IsSystemWorkingRemarks

                            }).ToList();
                    }
                    else if (ProjectId == 17)
                    {
                        data = HMalreadyCompletedRepository.ListAll().Where(p => p.DistrictId == DistrictId && p.InspectionDate >= StartDate && p.InspectionDate <= EndDate)
                            .Select(d => new ShowProjectReportModel
                            {
                                Id = d.Id,
                                SNo = SerialNumber++,
                                ProjectName = "High Mast",
                                DistrictName = distRepository.Get((long)d.DistrictId).DistrictName,
                                BlockName = blockRepository.Get((long)d.BlockId).BlockName,
                                VillageName = villageRepository.Get((long)d.VillageId).VillageName,
                                SiteName = siteRepository.Get((long)d.SiteId)?.SiteName ?? "Site Not Exist",
                                SIName = sIRepository.Get((long)d.SIId)?.SIName ?? "SI Not Exist",
                                InspectionDoneBy = d.UpdatedBy,
                                InspectionDate = d.InspectionDate,
                                WorkingStatus = d.IsSystemWorking == true ? "Working" : "Not Working",
                                FaultyRemark = d.Status

                            }).ToList();
                    }
                    else if (ProjectId == 18)
                    {
                        data = MMalreadyCompletedRepository.ListAll().Where(p => p.DistrictId == DistrictId && p.InspectionDate >= StartDate && p.InspectionDate <= EndDate)
                            .Select(d => new ShowProjectReportModel
                            {
                                Id = d.Id,
                                SNo = SerialNumber++,
                                ProjectName = "Mini Mast",
                                DistrictName = distRepository.Get((long)d.DistrictId).DistrictName,
                                BlockName = blockRepository.Get((long)d.BlockId).BlockName,
                                VillageName = villageRepository.Get((long)d.VillageId).VillageName,
                                SiteName = siteRepository.Get((long)d.SiteId)?.SiteName ?? "Site Not Exist",
                                SIName = sIRepository.Get((long)d.SIId)?.SIName ?? "SI Not Exist",
                                InspectionDoneBy = d.UpdatedBy,
                                InspectionDate = d.InspectionDate,
                                WorkingStatus = d.IsSystemWorking == true ? "Working" : "Not Working",
                                FaultyRemark = d.Status

                            }).ToList();
                    }

                    else if (ProjectId == 19)
                    {

                    }
                    else if (ProjectId == 20)
                    {

                    }
                    else if (ProjectId == 21)
                    {

                    }
                    else if (ProjectId == 22)
                    {

                    }
                    else if (ProjectId == 23)
                    {

                    }
                }
            }

            return data;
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

        public List<DistrictWiseAllProjectCountsAdminModel> GetDistrictWiseAllProjectCountAdmin(long UserId, DateTime StartDate, DateTime EndDate, int filterStatus, long WorkingStatus)
        {
            var result = new List<DistrictWiseAllProjectCountsAdminModel>();

            var districtList = GetAdminPanelDistrictList(UserId);

            // Initialize totals
            int bioGasProjectTotal = 0;
            int jjmProjectTotal = 0;
            int otherThanJJMProjectTotal = 0;
            int ssyProjectTotal = 0;
            int cmYojnaProjectTotal = 0;
            int communityIrrigationProjectTotal = 0;
            int rveddProjectTotal = 0;
            int otherRVEDDProjectTotal = 0;
            int onGridProjectTotal = 0;
            int highMastProjectTotal = 0;
            int miniMastProjectTotal = 0;
            int grandTotalProjectCount = 0;

            result = districtList.Select(d =>
            {
                var districtProjectCounts = new DistrictWiseAllProjectCountsAdminModel
                {
                    Id = d.Id,
                    AreaName = d.DistrictName,
                    BioGasProjectCount = bioGasalreadyCompletedRepository.Count(p => p.DistrictId == d.Id
                        && (filterStatus != 1 || (p.InspectionDate >= StartDate && p.InspectionDate <= EndDate))
                        && (WorkingStatus == -1 || (WorkingStatus == 1 ? p.IsSystemWorking.GetValueOrDefault() : !p.IsSystemWorking.GetValueOrDefault()))),


                    JJMProjectCount = JJMalreadyCompletedRepository.Count(p => p.DistrictId == d.Id
                        && (filterStatus != 1 || (p.InspectionDate >= StartDate && p.InspectionDate <= EndDate))
                        && (WorkingStatus == -1 || (WorkingStatus == 1 ? p.IsSystemWorking.GetValueOrDefault() : !p.IsSystemWorking.GetValueOrDefault()))),

                    OtherThanJJMProjectCount = OTJJMalreadyCompletedRepository.Count(p => p.DistrictId == d.Id
                        && (filterStatus != 1 || (p.InspectionDate >= StartDate && p.InspectionDate <= EndDate))
                        && (WorkingStatus == -1 || (WorkingStatus == 1 ? p.IsSystemWorking.GetValueOrDefault() : !p.IsSystemWorking.GetValueOrDefault()))),

                    SSYProjectCount = SSYalreadyCompletedRepository.Count(p => p.DistrictId == d.Id
                        && (filterStatus != 1 || (p.InspectionDate >= StartDate && p.InspectionDate <= EndDate))
                        && (WorkingStatus == -1 || (WorkingStatus == 1 ? p.IsSystemWorking.GetValueOrDefault() : !p.IsSystemWorking.GetValueOrDefault()))),

                    CMYojnaProjectCount = CMalreadyCompletedRepository.Count(p => p.DistrictId == d.Id
                        && (filterStatus != 1 || (p.InspectionDate >= StartDate && p.InspectionDate <= EndDate))
                        && (WorkingStatus == -1 || (WorkingStatus == 1 ? p.IsSystemWorking.GetValueOrDefault() : !p.IsSystemWorking.GetValueOrDefault()))),

                    CommunityIrrigationProjectCount = CIalreadyCompletedRepository.Count(p => p.DistrictId == d.Id
                        && (filterStatus != 1 || (p.InspectionDate >= StartDate && p.InspectionDate <= EndDate))
                        && (WorkingStatus == -1 || (WorkingStatus == 1 ? p.IsSystemWorking.GetValueOrDefault() : !p.IsSystemWorking.GetValueOrDefault()))),

                    RVEDDProjectCount = RVEDDGalreadyCompletedRepository.Count(p => p.DistrictId == d.Id
                        && (filterStatus != 1 || (p.InspectionDate >= StartDate && p.InspectionDate <= EndDate))
                        && (WorkingStatus == -1 || (WorkingStatus == 1 ? p.IsSystemWorking.GetValueOrDefault() : !p.IsSystemWorking.GetValueOrDefault()))),

                    OtherRVEDDProjectCount = OTRVEDDGalreadyCompletedRepository.Count(p => p.DistrictId == d.Id
                        && (filterStatus != 1 || (p.InspectionDate >= StartDate && p.InspectionDate <= EndDate))
                        && (WorkingStatus == -1 || (WorkingStatus == 1 ? p.IsSystemWorking.GetValueOrDefault() : !p.IsSystemWorking.GetValueOrDefault()))),

                    OnGridProjectCount = OGPPalreadyCompletedRepository.Count(p => p.DistrictId == d.Id
                        && (filterStatus != 1 || (p.InspectionDate >= StartDate && p.InspectionDate <= EndDate))
                        && (WorkingStatus == -1 || (WorkingStatus == 1 ? p.IsSystemWorking.GetValueOrDefault() : !p.IsSystemWorking.GetValueOrDefault()))),

                    HighMastProjectCount = HMalreadyCompletedRepository.Count(p => p.DistrictId == d.Id
                        && (filterStatus != 1 || (p.InspectionDate >= StartDate && p.InspectionDate <= EndDate))
                        && (WorkingStatus == -1 || (WorkingStatus == 1 ? p.IsSystemWorking.GetValueOrDefault() : !p.IsSystemWorking.GetValueOrDefault()))),

                    MiniMastProjectCount = MMalreadyCompletedRepository.Count(p => p.DistrictId == d.Id
                        && (filterStatus != 1 || (p.InspectionDate >= StartDate && p.InspectionDate <= EndDate))
                        && (WorkingStatus == -1 || (WorkingStatus == 1 ? p.IsSystemWorking.GetValueOrDefault() : !p.IsSystemWorking.GetValueOrDefault()))),

                    TotalProjectCount = 0 // Will calculate below
                };

                // Calculate total project count for the district
                districtProjectCounts.TotalProjectCount = districtProjectCounts.BioGasProjectCount +
                                                          districtProjectCounts.JJMProjectCount +
                                                          districtProjectCounts.OtherThanJJMProjectCount +
                                                          districtProjectCounts.SSYProjectCount +
                                                          districtProjectCounts.CMYojnaProjectCount +
                                                          districtProjectCounts.CommunityIrrigationProjectCount +
                                                          districtProjectCounts.RVEDDProjectCount +
                                                          districtProjectCounts.OtherRVEDDProjectCount +
                                                          districtProjectCounts.OnGridProjectCount +
                                                          districtProjectCounts.HighMastProjectCount +
                                                          districtProjectCounts.MiniMastProjectCount;

                // Update totals for all districts
                bioGasProjectTotal += districtProjectCounts.BioGasProjectCount;
                jjmProjectTotal += districtProjectCounts.JJMProjectCount;
                otherThanJJMProjectTotal += districtProjectCounts.OtherThanJJMProjectCount;
                ssyProjectTotal += districtProjectCounts.SSYProjectCount;
                cmYojnaProjectTotal += districtProjectCounts.CMYojnaProjectCount;
                communityIrrigationProjectTotal += districtProjectCounts.CommunityIrrigationProjectCount;
                rveddProjectTotal += districtProjectCounts.RVEDDProjectCount;
                otherRVEDDProjectTotal += districtProjectCounts.OtherRVEDDProjectCount;
                onGridProjectTotal += districtProjectCounts.OnGridProjectCount;
                highMastProjectTotal += districtProjectCounts.HighMastProjectCount;
                miniMastProjectTotal += districtProjectCounts.MiniMastProjectCount;

                return districtProjectCounts;
            }).ToList();

            // Calculate the grand total project count across all districts
            grandTotalProjectCount = bioGasProjectTotal + jjmProjectTotal + otherThanJJMProjectTotal + ssyProjectTotal +
                                     cmYojnaProjectTotal + communityIrrigationProjectTotal + rveddProjectTotal +
                                     otherRVEDDProjectTotal + onGridProjectTotal + highMastProjectTotal + miniMastProjectTotal;

            // Assign project-wise totals and grand total to each district
            foreach (var district in result)
            {
                district.BioGasProjectTotal = bioGasProjectTotal;
                district.JJMProjectTotal = jjmProjectTotal;
                district.OtherThanJJMProjectTotal = otherThanJJMProjectTotal;
                district.SSYProjectTotal = ssyProjectTotal;
                district.CMYojnaProjectTotal = cmYojnaProjectTotal;
                district.CommunityIrrigationProjectTotal = communityIrrigationProjectTotal;
                district.RVEDDProjectTotal = rveddProjectTotal;
                district.OtherRVEDDProjectTotal = otherRVEDDProjectTotal;
                district.OnGridProjectTotal = onGridProjectTotal;
                district.HighMastProjectTotal = highMastProjectTotal;
                district.MiniMastProjectTotal = miniMastProjectTotal;
                district.GrandTotalProjectCount = grandTotalProjectCount;
            }

            return result;
        }


        public List<ShowProjectReportModel> GetDistrictWiseAllProjectCountListAdmin(long ProjectId, long DistrictId, DateTime StartDate, DateTime EndDate, long UserId, int filterStatus, long WorkingStatus)
        {
            var data = new List<ShowProjectReportModel>();
            int SerialNumber = 1;
            var districtList = GetAdminPanelDistrictList(UserId);
            var districtIds = districtList.Select(dl => dl.Id).ToList();

            if (filterStatus == 0)
            {
                if (ProjectId == 5 || ProjectId == 24)
                {
                    data = bioGasalreadyCompletedRepository.ListAll().Where(p => p.DistrictId == DistrictId)
                        .Select(d => new ShowProjectReportModel
                        {
                            Id = d.Id,
                            SNo = SerialNumber++,
                            ProjectName = "Biogas",
                            DistrictName = distRepository.Get((long)d.DistrictId).DistrictName,
                            BlockName = blockRepository.Get((long)d.BlockId).BlockName,
                            VillageName = villageRepository.Get((long)d.VillageId).VillageName,
                            SiteName = siteRepository.Get((long)d.SiteId)?.SiteName ?? "Site Not Exist",
                            SIName = sIRepository.Get((long)d.SIId)?.SIName ?? "SI Not Exist",
                            InspectionDoneBy = d.UpdatedBy,
                            InspectionDate = d.InspectionDate,
                            WorkingStatus = d.IsSystemWorking == true ? "Working" : "Not Working",
                            FaultyRemark = d.Remarks

                        }).ToList();
                }
                else if (ProjectId == 7)
                {
                    data = JJMalreadyCompletedRepository.ListAll().Where(p => p.DistrictId == DistrictId)
                        .Select(d => new ShowProjectReportModel
                        {
                            Id = d.Id,
                            SNo = SerialNumber++,
                            ProjectName = "Jal Jivan Mission",
                            DistrictName = distRepository.Get((long)d.DistrictId).DistrictName,
                            BlockName = blockRepository.Get((long)d.BlockId).BlockName,
                            VillageName = villageRepository.Get((long)d.VillageId).VillageName,
                            SiteName = siteRepository.Get((long)d.SiteId)?.SiteName ?? "Site Not Exist",
                            SIName = sIRepository.Get((long)d.SIId)?.SIName ?? "SI Not Exist",
                            InspectionDoneBy = d.UpdatedBy,
                            InspectionDate = d.InspectionDate,
                            WorkingStatus = d.IsSystemWorking == true ? "Working" : "Not Working",
                            FaultyRemark = d.TechnicalFaultRemark

                        }).ToList();
                }
                else if (ProjectId == 8)
                {
                    data = OTJJMalreadyCompletedRepository.ListAll().Where(p => p.DistrictId == DistrictId)
                        .Select(d => new ShowProjectReportModel
                        {
                            Id = d.Id,
                            SNo = SerialNumber++,
                            ProjectName = "Other than Jal Jivan Mission",
                            DistrictName = distRepository.Get((long)d.DistrictId).DistrictName,
                            BlockName = blockRepository.Get((long)d.BlockId).BlockName,
                            VillageName = villageRepository.Get((long)d.VillageId).VillageName,
                            SiteName = siteRepository.Get((long)d.SiteId)?.SiteName ?? "Site Not Exist",
                            SIName = sIRepository.Get((long)d.SIId)?.SIName ?? "SI Not Exist",
                            InspectionDoneBy = d.UpdatedBy,
                            InspectionDate = d.InspectionDate,
                            WorkingStatus = d.IsSystemWorking == true ? "Working" : "Not Working",
                            FaultyRemark = d.IsSystemWorkingRemark

                        }).ToList();
                }
                else if (ProjectId == 9)
                {

                }
                else if (ProjectId == 10)
                {
                    data = SSYalreadyCompletedRepository.ListAll().Where(p => p.DistrictId == DistrictId)
                        .Select(d => new ShowProjectReportModel
                        {
                            Id = d.Id,
                            SNo = SerialNumber++,
                            ProjectName = "Saur Sujla Yojna",
                            DistrictName = distRepository.Get((long)d.DistrictId).DistrictName,
                            BlockName = blockRepository.Get((long)d.BlockId).BlockName,
                            VillageName = villageRepository.Get((long)d.VillageId).VillageName,
                            SiteName = siteRepository.Get((long)d.SiteId)?.SiteName ?? "Site Not Exist",
                            SIName = sIRepository.Get((long)d.SIId)?.SIName ?? "SI Not Exist",
                            InspectionDoneBy = d.UpdatedBy,
                            InspectionDate = d.InspectionDate,
                            WorkingStatus = d.IsSystemWorking == true ? "Working" : "Not Working",
                            FaultyRemark = d.IsSystemWorkingRemarks

                        }).ToList();
                }
                else if (ProjectId == 11)
                {

                }
                else if (ProjectId == 12)
                {
                    data = CMalreadyCompletedRepository.ListAll().Where(p => p.DistrictId == DistrictId)
                        .Select(d => new ShowProjectReportModel
                        {
                            Id = d.Id,
                            SNo = SerialNumber++,
                            ProjectName = "CM Gaon Ganga Yojna",
                            DistrictName = distRepository.Get((long)d.DistrictId).DistrictName,
                            BlockName = blockRepository.Get((long)d.BlockId).BlockName,
                            VillageName = villageRepository.Get((long)d.VillageId).VillageName,
                            SiteName = siteRepository.Get((long)d.SiteId)?.SiteName ?? "Site Not Exist",
                            SIName = sIRepository.Get((long)d.SIId)?.SIName ?? "SI Not Exist",
                            InspectionDoneBy = d.UpdatedBy,
                            InspectionDate = d.InspectionDate,
                            WorkingStatus = d.IsSystemWorking == true ? "Working" : "Not Working",
                            FaultyRemark = d.FencingAndGateStatusRemark

                        }).ToList();
                }
                else if (ProjectId == 13)
                {
                    data = CIalreadyCompletedRepository.ListAll().Where(p => p.DistrictId == DistrictId)
                        .Select(d => new ShowProjectReportModel
                        {
                            Id = d.Id,
                            SNo = SerialNumber++,
                            ProjectName = "Community Irrigation",
                            DistrictName = distRepository.Get((long)d.DistrictId).DistrictName,
                            BlockName = blockRepository.Get((long)d.BlockId).BlockName,
                            VillageName = villageRepository.Get((long)d.VillageId).VillageName,
                            SiteName = siteRepository.Get((long)d.SiteId)?.SiteName ?? "Site Not Exist",
                            SIName = sIRepository.Get((long)d.SIId)?.SIName ?? "SI Not Exist",
                            InspectionDoneBy = d.UpdatedBy,
                            InspectionDate = d.InspectionDate,
                            WorkingStatus = d.IsSystemWorking == true ? "Working" : "Not Working",
                            FaultyRemark = d.FencingAndGateStatusRemark

                        }).ToList();
                }
                else if (ProjectId == 14)
                {
                    data = RVEDDGalreadyCompletedRepository.ListAll().Where(p => p.DistrictId == DistrictId)
                        .Select(d => new ShowProjectReportModel
                        {
                            Id = d.Id,
                            SNo = SerialNumber++,
                            ProjectName = "RVE-DDG Monitoring",
                            DistrictName = distRepository.Get((long)d.DistrictId).DistrictName,
                            BlockName = blockRepository.Get((long)d.BlockId).BlockName,
                            VillageName = villageRepository.Get((long)d.VillageId).VillageName,
                            SiteName = siteRepository.Get((long)d.SiteId)?.SiteName ?? "Site Not Exist",
                            SIName = sIRepository.Get((long)d.SIId)?.SIName ?? "SI Not Exist",
                            InspectionDoneBy = d.UpdatedBy,
                            InspectionDate = d.InspectionDate,
                            WorkingStatus = d.IsSystemWorking == true ? "Working" : "Not Working",
                            FaultyRemark = d.IsSystemWorkingRemarks

                        }).ToList();
                }
                else if (ProjectId == 15)
                {
                    data = OTRVEDDGalreadyCompletedRepository.ListAll().Where(p => p.DistrictId == DistrictId)
                        .Select(d => new ShowProjectReportModel
                        {
                            Id = d.Id,
                            SNo = SerialNumber++,
                            ProjectName = "Other than RVE-DDG Monitoring",
                            DistrictName = distRepository.Get((long)d.DistrictId).DistrictName,
                            BlockName = blockRepository.Get((long)d.BlockId).BlockName,
                            VillageName = villageRepository.Get((long)d.VillageId).VillageName,
                            SiteName = siteRepository.Get((long)d.SiteId)?.SiteName ?? "Site Not Exist",
                            SIName = sIRepository.Get((long)d.SIId)?.SIName ?? "SI Not Exist",
                            InspectionDoneBy = d.UpdatedBy,
                            InspectionDate = d.InspectionDate,
                            WorkingStatus = d.IsSystemWorking == true ? "Working" : "Not Working",
                            FaultyRemark = d.IsSystemWorkingRemarks

                        }).ToList();
                }
                else if (ProjectId == 16)
                {
                    data = OGPPalreadyCompletedRepository.ListAll().Where(p => p.DistrictId == DistrictId)
                        .Select(d => new ShowProjectReportModel
                        {
                            Id = d.Id,
                            SNo = SerialNumber++,
                            ProjectName = "On Grid Power Plant",
                            DistrictName = distRepository.Get((long)d.DistrictId).DistrictName,
                            BlockName = blockRepository.Get((long)d.BlockId).BlockName,
                            VillageName = villageRepository.Get((long)d.VillageId).VillageName,
                            SiteName = siteRepository.Get((long)d.SiteId)?.SiteName ?? "Site Not Exist",
                            SIName = sIRepository.Get((long)d.SIId)?.SIName ?? "SI Not Exist",
                            InspectionDoneBy = d.UpdatedBy,
                            InspectionDate = d.InspectionDate,
                            WorkingStatus = d.IsSystemWorking == true ? "Working" : "Not Working",
                            FaultyRemark = d.IsSystemWorkingRemarks

                        }).ToList();
                }
                else if (ProjectId == 17)
                {
                    data = HMalreadyCompletedRepository.ListAll().Where(p => p.DistrictId == DistrictId)
                        .Select(d => new ShowProjectReportModel
                        {
                            Id = d.Id,
                            SNo = SerialNumber++,
                            ProjectName = "High Mast",
                            DistrictName = distRepository.Get((long)d.DistrictId).DistrictName,
                            BlockName = blockRepository.Get((long)d.BlockId).BlockName,
                            VillageName = villageRepository.Get((long)d.VillageId).VillageName,
                            SiteName = siteRepository.Get((long)d.SiteId)?.SiteName ?? "Site Not Exist",
                            SIName = sIRepository.Get((long)d.SIId)?.SIName ?? "SI Not Exist",
                            InspectionDoneBy = d.UpdatedBy,
                            InspectionDate = d.InspectionDate,
                            WorkingStatus = d.IsSystemWorking == true ? "Working" : "Not Working",
                            FaultyRemark = d.Status

                        }).ToList();
                }
                else if (ProjectId == 18)
                {
                    data = MMalreadyCompletedRepository.ListAll().Where(p => p.DistrictId == DistrictId)
                        .Select(d => new ShowProjectReportModel
                        {
                            Id = d.Id,
                            SNo = SerialNumber++,
                            ProjectName = "Mini Mast",
                            DistrictName = distRepository.Get((long)d.DistrictId).DistrictName,
                            BlockName = blockRepository.Get((long)d.BlockId).BlockName,
                            VillageName = villageRepository.Get((long)d.VillageId).VillageName,
                            SiteName = siteRepository.Get((long)d.SiteId)?.SiteName ?? "Site Not Exist",
                            SIName = sIRepository.Get((long)d.SIId)?.SIName ?? "SI Not Exist",
                            InspectionDoneBy = d.UpdatedBy,
                            InspectionDate = d.InspectionDate,
                            WorkingStatus = d.IsSystemWorking == true ? "Working" : "Not Working",
                            FaultyRemark = d.Status

                        }).ToList();
                }

                else if (ProjectId == 19)
                {

                }
                else if (ProjectId == 20)
                {

                }
                else if (ProjectId == 21)
                {

                }
                else if (ProjectId == 22)
                {

                }
                else if (ProjectId == 23)
                {

                }
            }
            else
            {
                if (ProjectId == 5 || ProjectId == 24)
                {
                    data = bioGasalreadyCompletedRepository.ListAll().Where(p => p.DistrictId == DistrictId && p.InspectionDate >= StartDate && p.InspectionDate <= EndDate)
                        .Select(d => new ShowProjectReportModel
                        {
                            Id = d.Id,
                            SNo = SerialNumber++,
                            ProjectName = "Biogas",
                            DistrictName = distRepository.Get((long)d.DistrictId).DistrictName,
                            BlockName = blockRepository.Get((long)d.BlockId).BlockName,
                            VillageName = villageRepository.Get((long)d.VillageId).VillageName,
                            SiteName = siteRepository.Get((long)d.SiteId)?.SiteName ?? "Site Not Exist",
                            SIName = sIRepository.Get((long)d.SIId)?.SIName ?? "SI Not Exist",
                            InspectionDoneBy = d.UpdatedBy,
                            InspectionDate = d.InspectionDate,
                            WorkingStatus = d.IsSystemWorking == true ? "Working" : "Not Working",
                            FaultyRemark = d.Remarks

                        }).ToList();
                }
                else if (ProjectId == 7)
                {
                    data = JJMalreadyCompletedRepository.ListAll().Where(p => p.DistrictId == DistrictId && p.InspectionDate >= StartDate && p.InspectionDate <= EndDate)
                        .Select(d => new ShowProjectReportModel
                        {
                            Id = d.Id,
                            SNo = SerialNumber++,
                            ProjectName = "Jal Jivan Mission",
                            DistrictName = distRepository.Get((long)d.DistrictId).DistrictName,
                            BlockName = blockRepository.Get((long)d.BlockId).BlockName,
                            VillageName = villageRepository.Get((long)d.VillageId).VillageName,
                            SiteName = siteRepository.Get((long)d.SiteId)?.SiteName ?? "Site Not Exist",
                            SIName = sIRepository.Get((long)d.SIId)?.SIName ?? "SI Not Exist",
                            InspectionDoneBy = d.UpdatedBy,
                            InspectionDate = d.InspectionDate,
                            WorkingStatus = d.IsSystemWorking == true ? "Working" : "Not Working",
                            FaultyRemark = d.TechnicalFaultRemark

                        }).ToList();
                }
                else if (ProjectId == 8)
                {
                    data = OTJJMalreadyCompletedRepository.ListAll().Where(p => p.DistrictId == DistrictId && p.InspectionDate >= StartDate && p.InspectionDate <= EndDate)
                        .Select(d => new ShowProjectReportModel
                        {
                            Id = d.Id,
                            SNo = SerialNumber++,
                            ProjectName = "Other than Jal Jivan Mission",
                            DistrictName = distRepository.Get((long)d.DistrictId).DistrictName,
                            BlockName = blockRepository.Get((long)d.BlockId).BlockName,
                            VillageName = villageRepository.Get((long)d.VillageId).VillageName,
                            SiteName = siteRepository.Get((long)d.SiteId)?.SiteName ?? "Site Not Exist",
                            SIName = sIRepository.Get((long)d.SIId)?.SIName ?? "SI Not Exist",
                            InspectionDoneBy = d.UpdatedBy,
                            InspectionDate = d.InspectionDate,
                            WorkingStatus = d.IsSystemWorking == true ? "Working" : "Not Working",
                            FaultyRemark = d.IsSystemWorkingRemark

                        }).ToList();
                }
                else if (ProjectId == 9)
                {

                }
                else if (ProjectId == 10)
                {
                    data = SSYalreadyCompletedRepository.ListAll().Where(p => p.DistrictId == DistrictId && p.InspectionDate >= StartDate && p.InspectionDate <= EndDate)
                        .Select(d => new ShowProjectReportModel
                        {
                            Id = d.Id,
                            SNo = SerialNumber++,
                            ProjectName = "Saur Sujla Yojna",
                            DistrictName = distRepository.Get((long)d.DistrictId).DistrictName,
                            BlockName = blockRepository.Get((long)d.BlockId).BlockName,
                            VillageName = villageRepository.Get((long)d.VillageId).VillageName,
                            SiteName = siteRepository.Get((long)d.SiteId)?.SiteName ?? "Site Not Exist",
                            SIName = sIRepository.Get((long)d.SIId)?.SIName ?? "SI Not Exist",
                            InspectionDoneBy = d.UpdatedBy,
                            InspectionDate = d.InspectionDate,
                            WorkingStatus = d.IsSystemWorking == true ? "Working" : "Not Working",
                            FaultyRemark = d.IsSystemWorkingRemarks

                        }).ToList();
                }
                else if (ProjectId == 11)
                {

                }
                else if (ProjectId == 12)
                {
                    data = CMalreadyCompletedRepository.ListAll().Where(p => p.DistrictId == DistrictId && p.InspectionDate >= StartDate && p.InspectionDate <= EndDate)
                        .Select(d => new ShowProjectReportModel
                        {
                            Id = d.Id,
                            SNo = SerialNumber++,
                            ProjectName = "CM Gaon Ganga Yojna",
                            DistrictName = distRepository.Get((long)d.DistrictId).DistrictName,
                            BlockName = blockRepository.Get((long)d.BlockId).BlockName,
                            VillageName = villageRepository.Get((long)d.VillageId).VillageName,
                            SiteName = siteRepository.Get((long)d.SiteId)?.SiteName ?? "Site Not Exist",
                            SIName = sIRepository.Get((long)d.SIId)?.SIName ?? "SI Not Exist",
                            InspectionDoneBy = d.UpdatedBy,
                            InspectionDate = d.InspectionDate,
                            WorkingStatus = d.IsSystemWorking == true ? "Working" : "Not Working",
                            FaultyRemark = d.FencingAndGateStatusRemark

                        }).ToList();
                }
                else if (ProjectId == 13)
                {
                    data = CIalreadyCompletedRepository.ListAll().Where(p => p.DistrictId == DistrictId && p.InspectionDate >= StartDate && p.InspectionDate <= EndDate)
                        .Select(d => new ShowProjectReportModel
                        {
                            Id = d.Id,
                            SNo = SerialNumber++,
                            ProjectName = "Community Irrigation",
                            DistrictName = distRepository.Get((long)d.DistrictId).DistrictName,
                            BlockName = blockRepository.Get((long)d.BlockId).BlockName,
                            VillageName = villageRepository.Get((long)d.VillageId).VillageName,
                            SiteName = siteRepository.Get((long)d.SiteId)?.SiteName ?? "Site Not Exist",
                            SIName = sIRepository.Get((long)d.SIId)?.SIName ?? "SI Not Exist",
                            InspectionDoneBy = d.UpdatedBy,
                            InspectionDate = d.InspectionDate,
                            WorkingStatus = d.IsSystemWorking == true ? "Working" : "Not Working",
                            FaultyRemark = d.FencingAndGateStatusRemark

                        }).ToList();
                }
                else if (ProjectId == 14)
                {
                    data = RVEDDGalreadyCompletedRepository.ListAll().Where(p => p.DistrictId == DistrictId && p.InspectionDate >= StartDate && p.InspectionDate <= EndDate)
                        .Select(d => new ShowProjectReportModel
                        {
                            Id = d.Id,
                            SNo = SerialNumber++,
                            ProjectName = "RVE-DDG Monitoring",
                            DistrictName = distRepository.Get((long)d.DistrictId).DistrictName,
                            BlockName = blockRepository.Get((long)d.BlockId).BlockName,
                            VillageName = villageRepository.Get((long)d.VillageId).VillageName,
                            SiteName = siteRepository.Get((long)d.SiteId)?.SiteName ?? "Site Not Exist",
                            SIName = sIRepository.Get((long)d.SIId)?.SIName ?? "SI Not Exist",
                            InspectionDoneBy = d.UpdatedBy,
                            InspectionDate = d.InspectionDate,
                            WorkingStatus = d.IsSystemWorking == true ? "Working" : "Not Working",
                            FaultyRemark = d.IsSystemWorkingRemarks

                        }).ToList();
                }
                else if (ProjectId == 15)
                {
                    data = OTRVEDDGalreadyCompletedRepository.ListAll().Where(p => p.DistrictId == DistrictId && p.InspectionDate >= StartDate && p.InspectionDate <= EndDate)
                        .Select(d => new ShowProjectReportModel
                        {
                            Id = d.Id,
                            SNo = SerialNumber++,
                            ProjectName = "Other than RVE-DDG Monitoring",
                            DistrictName = distRepository.Get((long)d.DistrictId).DistrictName,
                            BlockName = blockRepository.Get((long)d.BlockId).BlockName,
                            VillageName = villageRepository.Get((long)d.VillageId).VillageName,
                            SiteName = siteRepository.Get((long)d.SiteId)?.SiteName ?? "Site Not Exist",
                            SIName = sIRepository.Get((long)d.SIId)?.SIName ?? "SI Not Exist",
                            InspectionDoneBy = d.UpdatedBy,
                            InspectionDate = d.InspectionDate,
                            WorkingStatus = d.IsSystemWorking == true ? "Working" : "Not Working",
                            FaultyRemark = d.IsSystemWorkingRemarks

                        }).ToList();
                }
                else if (ProjectId == 16)
                {
                    data = OGPPalreadyCompletedRepository.ListAll().Where(p => p.DistrictId == DistrictId && p.InspectionDate >= StartDate && p.InspectionDate <= EndDate)
                        .Select(d => new ShowProjectReportModel
                        {
                            Id = d.Id,
                            SNo = SerialNumber++,
                            ProjectName = "On Grid Power Plant",
                            DistrictName = distRepository.Get((long)d.DistrictId).DistrictName,
                            BlockName = blockRepository.Get((long)d.BlockId).BlockName,
                            VillageName = villageRepository.Get((long)d.VillageId).VillageName,
                            SiteName = siteRepository.Get((long)d.SiteId)?.SiteName ?? "Site Not Exist",
                            SIName = sIRepository.Get((long)d.SIId)?.SIName ?? "SI Not Exist",
                            InspectionDoneBy = d.UpdatedBy,
                            InspectionDate = d.InspectionDate,
                            WorkingStatus = d.IsSystemWorking == true ? "Working" : "Not Working",
                            FaultyRemark = d.IsSystemWorkingRemarks

                        }).ToList();
                }
                else if (ProjectId == 17)
                {
                    data = HMalreadyCompletedRepository.ListAll().Where(p => p.DistrictId == DistrictId && p.InspectionDate >= StartDate && p.InspectionDate <= EndDate)
                        .Select(d => new ShowProjectReportModel
                        {
                            Id = d.Id,
                            SNo = SerialNumber++,
                            ProjectName = "High Mast",
                            DistrictName = distRepository.Get((long)d.DistrictId).DistrictName,
                            BlockName = blockRepository.Get((long)d.BlockId).BlockName,
                            VillageName = villageRepository.Get((long)d.VillageId).VillageName,
                            SiteName = siteRepository.Get((long)d.SiteId)?.SiteName ?? "Site Not Exist",
                            SIName = sIRepository.Get((long)d.SIId)?.SIName ?? "SI Not Exist",
                            InspectionDoneBy = d.UpdatedBy,
                            InspectionDate = d.InspectionDate,
                            WorkingStatus = d.IsSystemWorking == true ? "Working" : "Not Working",
                            FaultyRemark = d.Status

                        }).ToList();
                }
                else if (ProjectId == 18)
                {
                    data = MMalreadyCompletedRepository.ListAll().Where(p => p.DistrictId == DistrictId && p.InspectionDate >= StartDate && p.InspectionDate <= EndDate)
                        .Select(d => new ShowProjectReportModel
                        {
                            Id = d.Id,
                            SNo = SerialNumber++,
                            ProjectName = "Mini Mast",
                            DistrictName = distRepository.Get((long)d.DistrictId).DistrictName,
                            BlockName = blockRepository.Get((long)d.BlockId).BlockName,
                            VillageName = villageRepository.Get((long)d.VillageId).VillageName,
                            SiteName = siteRepository.Get((long)d.SiteId)?.SiteName ?? "Site Not Exist",
                            SIName = sIRepository.Get((long)d.SIId)?.SIName ?? "SI Not Exist",
                            InspectionDoneBy = d.UpdatedBy,
                            InspectionDate = d.InspectionDate,
                            WorkingStatus = d.IsSystemWorking == true ? "Working" : "Not Working",
                            FaultyRemark = d.Status

                        }).ToList();
                }

                else if (ProjectId == 19)
                {

                }
                else if (ProjectId == 20)
                {

                }
                else if (ProjectId == 21)
                {

                }
                else if (ProjectId == 22)
                {

                }
                else if (ProjectId == 23)
                {

                }
            }

            return data;
        }

        public static Dictionary<string, byte[]> CompressByteData(Dictionary<string, byte[]> byteData)
        {
            var compressedData = new Dictionary<string, byte[]>();

            foreach (var entry in byteData)
            {
                using (var inputStream = new MemoryStream(entry.Value))
                {
                    using (var image = new MagickImage(inputStream))
                    {
                        image.Quality = 40; // Set the desired compression level
                        using (var outputStream = new MemoryStream())
                        {
                            image.Write(outputStream);
                            compressedData[entry.Key] = outputStream.ToArray();
                        }
                    }
                }
            }
            return compressedData;
        }


        //public List<UserWiseAllProjectCountsAdminModel> GetUserWiseAllProjectCountAdmin(long LoggedInUser, long DistrictId, long BlockId, long UserId, DateTime StartDate, DateTime EndDate, long FilterStatus)
        //{

        //    var result = new List<UserWiseAllProjectCountsAdminModel>();

        //    var districtList = GetAdminPanelDistrictList(LoggedInUser);
        //    var districtIds = districtList.Select(dl => dl.Id).ToList();

        //    var userList = GetUserListByDistrictIds(districtIds, DistrictId, UserId);
        //    var userIds = userList.Select(ul => ul.Id).ToList();



        //    // Initialize totals
        //    int bioGasProjectTotal = 0;
        //    int jjmProjectTotal = 0;
        //    int otherThanJJMProjectTotal = 0;
        //    int ssyProjectTotal = 0;
        //    int cmYojnaProjectTotal = 0;
        //    int communityIrrigationProjectTotal = 0;
        //    int rveddProjectTotal = 0;
        //    int otherRVEDDProjectTotal = 0;
        //    int onGridProjectTotal = 0;
        //    int highMastProjectTotal = 0;
        //    int miniMastProjectTotal = 0;
        //    int grandTotalProjectCount = 0;

        //    if (userList != null)
        //    {
        //        var districts = distRepository.ListAll(a => userList.Select(d => d.DistrictId).ToList().Contains(a.Id)).Select(p => new { p.Id, p.DistrictName }).ToList();
        //        if (FilterStatus == 0)
        //        {
        //            if (UserId != 0)
        //            {
        //                foreach (var item in userList)
        //                {
        //                    var District = districts.Where(a => a.Id == item.DistrictId).FirstOrDefault();

        //                    UserWiseAllProjectCountsAdminModel userProjectCounts = new UserWiseAllProjectCountsAdminModel();

        //                    userProjectCounts.Id = item.Id;
        //                    userProjectCounts.UserName = item.UserName;
        //                    userProjectCounts.DistrictId = District.Id;
        //                    userProjectCounts.DistrictName = District.DistrictName;

        //                    // Get counts for each project type based on UserId
        //                    userProjectCounts.BioGasProjectCount = bioGasalreadyCompletedRepository.Count(p => p.UserId == item.Id && p.UserId == UserId);

        //                    userProjectCounts.JJMProjectCount = JJMalreadyCompletedRepository.Count(p => p.UserId == item.Id && p.UserId == UserId);
        //                    userProjectCounts.OtherThanJJMProjectCount = OTJJMalreadyCompletedRepository.Count(p => p.UserId == item.Id && p.UserId == UserId);
        //                    userProjectCounts.SSYProjectCount = SSYalreadyCompletedRepository.Count(p => p.UserId == item.Id && p.UserId == UserId);
        //                    userProjectCounts.CMYojnaProjectCount = CMalreadyCompletedRepository.Count(p => p.UserId == item.Id && p.UserId == UserId);
        //                    userProjectCounts.CommunityIrrigationProjectCount = CIalreadyCompletedRepository.Count(p => p.UserId == item.Id && p.UserId == UserId);
        //                    userProjectCounts.RVEDDProjectCount = RVEDDGalreadyCompletedRepository.Count(p => p.UserId == item.Id && p.UserId == UserId);
        //                    userProjectCounts.OtherRVEDDProjectCount = OTRVEDDGalreadyCompletedRepository.Count(p => p.UserId == item.Id && p.UserId == UserId);
        //                    userProjectCounts.OnGridProjectCount = OGPPalreadyCompletedRepository.Count(p => p.UserId == item.Id && p.UserId == UserId);
        //                    userProjectCounts.HighMastProjectCount = HMalreadyCompletedRepository.Count(p => p.UserId == item.Id && p.UserId == UserId);
        //                    userProjectCounts.MiniMastProjectCount = MMalreadyCompletedRepository.Count(p => p.UserId == item.Id && p.UserId == UserId);

        //                    userProjectCounts.TotalProjectCount = userProjectCounts.BioGasProjectCount +
        //                                                  userProjectCounts.JJMProjectCount +
        //                                                  userProjectCounts.OtherThanJJMProjectCount +
        //                                                  userProjectCounts.SSYProjectCount +
        //                                                  userProjectCounts.CMYojnaProjectCount +
        //                                                  userProjectCounts.CommunityIrrigationProjectCount +
        //                                                  userProjectCounts.RVEDDProjectCount +
        //                                                  userProjectCounts.OtherRVEDDProjectCount +
        //                                                  userProjectCounts.OnGridProjectCount +
        //                                                  userProjectCounts.HighMastProjectCount +
        //                                                  userProjectCounts.MiniMastProjectCount;

        //                    result.Add(userProjectCounts);
        //                }
        //            }
        //            else if (DistrictId != 0 && BlockId == 0)
        //            {
        //                foreach (var item in userList)
        //                {
        //                    var District = districts.Where(a => a.Id == item.DistrictId).FirstOrDefault();

        //                    UserWiseAllProjectCountsAdminModel userProjectCounts = new UserWiseAllProjectCountsAdminModel();

        //                    userProjectCounts.Id = item.Id;
        //                    userProjectCounts.UserName = item.UserName;
        //                    userProjectCounts.DistrictId = District.Id;
        //                    userProjectCounts.DistrictName = District.DistrictName;

        //                    // Get counts for each project type based on UserId
        //                    userProjectCounts.BioGasProjectCount = bioGasalreadyCompletedRepository.Count(p => p.UserId == item.Id && p.DistrictId == DistrictId);

        //                    userProjectCounts.JJMProjectCount = JJMalreadyCompletedRepository.Count(p => p.UserId == item.Id && p.DistrictId == DistrictId);
        //                    userProjectCounts.OtherThanJJMProjectCount = OTJJMalreadyCompletedRepository.Count(p => p.UserId == item.Id && p.DistrictId == DistrictId);
        //                    userProjectCounts.SSYProjectCount = SSYalreadyCompletedRepository.Count(p => p.UserId == item.Id && p.DistrictId == DistrictId);
        //                    userProjectCounts.CMYojnaProjectCount = CMalreadyCompletedRepository.Count(p => p.UserId == item.Id && p.DistrictId == DistrictId);
        //                    userProjectCounts.CommunityIrrigationProjectCount = CIalreadyCompletedRepository.Count(p => p.UserId == item.Id && p.DistrictId == DistrictId);
        //                    userProjectCounts.RVEDDProjectCount = RVEDDGalreadyCompletedRepository.Count(p => p.UserId == item.Id && p.DistrictId == DistrictId);
        //                    userProjectCounts.OtherRVEDDProjectCount = OTRVEDDGalreadyCompletedRepository.Count(p => p.UserId == item.Id && p.DistrictId == DistrictId);
        //                    userProjectCounts.OnGridProjectCount = OGPPalreadyCompletedRepository.Count(p => p.UserId == item.Id && p.DistrictId == DistrictId);
        //                    userProjectCounts.HighMastProjectCount = HMalreadyCompletedRepository.Count(p => p.UserId == item.Id && p.DistrictId == DistrictId);
        //                    userProjectCounts.MiniMastProjectCount = MMalreadyCompletedRepository.Count(p => p.UserId == item.Id && p.DistrictId == DistrictId);

        //                    userProjectCounts.TotalProjectCount = userProjectCounts.BioGasProjectCount +
        //                                                  userProjectCounts.JJMProjectCount +
        //                                                  userProjectCounts.OtherThanJJMProjectCount +
        //                                                  userProjectCounts.SSYProjectCount +
        //                                                  userProjectCounts.CMYojnaProjectCount +
        //                                                  userProjectCounts.CommunityIrrigationProjectCount +
        //                                                  userProjectCounts.RVEDDProjectCount +
        //                                                  userProjectCounts.OtherRVEDDProjectCount +
        //                                                  userProjectCounts.OnGridProjectCount +
        //                                                  userProjectCounts.HighMastProjectCount +
        //                                                  userProjectCounts.MiniMastProjectCount;

        //                    result.Add(userProjectCounts);
        //                }
        //            }
        //            else if (DistrictId != 0 && BlockId != 0)
        //            {
        //                foreach (var item in userList)
        //                {
        //                    var District = districts.Where(a => a.Id == item.DistrictId).FirstOrDefault();

        //                    UserWiseAllProjectCountsAdminModel userProjectCounts = new UserWiseAllProjectCountsAdminModel();

        //                    userProjectCounts.Id = item.Id;
        //                    userProjectCounts.UserName = item.UserName;
        //                    userProjectCounts.DistrictId = District.Id;
        //                    userProjectCounts.DistrictName = District.DistrictName;

        //                    // Get counts for each project type based on UserId
        //                    userProjectCounts.BioGasProjectCount = bioGasalreadyCompletedRepository.Count(p => p.UserId == item.Id && p.BlockId == BlockId);

        //                    userProjectCounts.JJMProjectCount = JJMalreadyCompletedRepository.Count(p => p.UserId == item.Id && p.BlockId == BlockId);
        //                    userProjectCounts.OtherThanJJMProjectCount = OTJJMalreadyCompletedRepository.Count(p => p.UserId == item.Id && p.BlockId == BlockId);
        //                    userProjectCounts.SSYProjectCount = SSYalreadyCompletedRepository.Count(p => p.UserId == item.Id && p.BlockId == BlockId);
        //                    userProjectCounts.CMYojnaProjectCount = CMalreadyCompletedRepository.Count(p => p.UserId == item.Id && p.BlockId == BlockId);
        //                    userProjectCounts.CommunityIrrigationProjectCount = CIalreadyCompletedRepository.Count(p => p.UserId == item.Id && p.BlockId == BlockId);
        //                    userProjectCounts.RVEDDProjectCount = RVEDDGalreadyCompletedRepository.Count(p => p.UserId == item.Id && p.BlockId == BlockId);
        //                    userProjectCounts.OtherRVEDDProjectCount = OTRVEDDGalreadyCompletedRepository.Count(p => p.UserId == item.Id && p.BlockId == BlockId);
        //                    userProjectCounts.OnGridProjectCount = OGPPalreadyCompletedRepository.Count(p => p.UserId == item.Id && p.BlockId == BlockId);
        //                    userProjectCounts.HighMastProjectCount = HMalreadyCompletedRepository.Count(p => p.UserId == item.Id && p.BlockId == BlockId);
        //                    userProjectCounts.MiniMastProjectCount = MMalreadyCompletedRepository.Count(p => p.UserId == item.Id && p.BlockId == BlockId);

        //                    userProjectCounts.TotalProjectCount = userProjectCounts.BioGasProjectCount +
        //                                                  userProjectCounts.JJMProjectCount +
        //                                                  userProjectCounts.OtherThanJJMProjectCount +
        //                                                  userProjectCounts.SSYProjectCount +
        //                                                  userProjectCounts.CMYojnaProjectCount +
        //                                                  userProjectCounts.CommunityIrrigationProjectCount +
        //                                                  userProjectCounts.RVEDDProjectCount +
        //                                                  userProjectCounts.OtherRVEDDProjectCount +
        //                                                  userProjectCounts.OnGridProjectCount +
        //                                                  userProjectCounts.HighMastProjectCount +
        //                                                  userProjectCounts.MiniMastProjectCount;

        //                    result.Add(userProjectCounts);
        //                }
        //            }

        //            else
        //            {
        //                foreach (var item in userList)
        //                {
        //                    var District = districts.Where(a => a.Id == item.DistrictId).FirstOrDefault();

        //                    UserWiseAllProjectCountsAdminModel userProjectCounts = new UserWiseAllProjectCountsAdminModel();

        //                    userProjectCounts.Id = item.Id;
        //                    userProjectCounts.UserName = item.UserName;
        //                    userProjectCounts.DistrictId = District.Id;
        //                    userProjectCounts.DistrictName = District.DistrictName;

        //                    // Get counts for each project type based on UserId
        //                    userProjectCounts.BioGasProjectCount = bioGasalreadyCompletedRepository.Count(p => p.UserId == item.Id);

        //                    userProjectCounts.JJMProjectCount = JJMalreadyCompletedRepository.Count(p => p.UserId == item.Id);
        //                    userProjectCounts.OtherThanJJMProjectCount = OTJJMalreadyCompletedRepository.Count(p => p.UserId == item.Id);
        //                    userProjectCounts.SSYProjectCount = SSYalreadyCompletedRepository.Count(p => p.UserId == item.Id);
        //                    userProjectCounts.CMYojnaProjectCount = CMalreadyCompletedRepository.Count(p => p.UserId == item.Id);
        //                    userProjectCounts.CommunityIrrigationProjectCount = CIalreadyCompletedRepository.Count(p => p.UserId == item.Id);
        //                    userProjectCounts.RVEDDProjectCount = RVEDDGalreadyCompletedRepository.Count(p => p.UserId == item.Id);
        //                    userProjectCounts.OtherRVEDDProjectCount = OTRVEDDGalreadyCompletedRepository.Count(p => p.UserId == item.Id);
        //                    userProjectCounts.OnGridProjectCount = OGPPalreadyCompletedRepository.Count(p => p.UserId == item.Id);
        //                    userProjectCounts.HighMastProjectCount = HMalreadyCompletedRepository.Count(p => p.UserId == item.Id);
        //                    userProjectCounts.MiniMastProjectCount = MMalreadyCompletedRepository.Count(p => p.UserId == item.Id);

        //                    userProjectCounts.TotalProjectCount = userProjectCounts.BioGasProjectCount +
        //                                                  userProjectCounts.JJMProjectCount +
        //                                                  userProjectCounts.OtherThanJJMProjectCount +
        //                                                  userProjectCounts.SSYProjectCount +
        //                                                  userProjectCounts.CMYojnaProjectCount +
        //                                                  userProjectCounts.CommunityIrrigationProjectCount +
        //                                                  userProjectCounts.RVEDDProjectCount +
        //                                                  userProjectCounts.OtherRVEDDProjectCount +
        //                                                  userProjectCounts.OnGridProjectCount +
        //                                                  userProjectCounts.HighMastProjectCount +
        //                                                  userProjectCounts.MiniMastProjectCount;

        //                    result.Add(userProjectCounts);
        //                }
        //            }
        //        }
        //        else
        //        {
        //            if (UserId != 0)
        //            {
        //                foreach (var item in userList)
        //                {
        //                    var District = districts.Where(a => a.Id == item.DistrictId).FirstOrDefault();

        //                    UserWiseAllProjectCountsAdminModel userProjectCounts = new UserWiseAllProjectCountsAdminModel();

        //                    userProjectCounts.Id = item.Id;
        //                    userProjectCounts.UserName = item.UserName;
        //                    userProjectCounts.DistrictId = District.Id;
        //                    userProjectCounts.DistrictName = District.DistrictName;

        //                    // Get counts for each project type based on UserId
        //                    userProjectCounts.BioGasProjectCount = bioGasalreadyCompletedRepository.Count(p => p.UserId == item.Id && p.UserId == UserId && p.InspectionDate >= StartDate && p.InspectionDate <= EndDate);

        //                    userProjectCounts.JJMProjectCount = JJMalreadyCompletedRepository.Count(p => p.UserId == item.Id && p.UserId == UserId && p.InspectionDate >= StartDate && p.InspectionDate <= EndDate);
        //                    userProjectCounts.OtherThanJJMProjectCount = OTJJMalreadyCompletedRepository.Count(p => p.UserId == item.Id && p.UserId == UserId && p.InspectionDate >= StartDate && p.InspectionDate <= EndDate);
        //                    userProjectCounts.SSYProjectCount = SSYalreadyCompletedRepository.Count(p => p.UserId == item.Id && p.UserId == UserId && p.InspectionDate >= StartDate && p.InspectionDate <= EndDate);
        //                    userProjectCounts.CMYojnaProjectCount = CMalreadyCompletedRepository.Count(p => p.UserId == item.Id && p.UserId == UserId && p.InspectionDate >= StartDate && p.InspectionDate <= EndDate);
        //                    userProjectCounts.CommunityIrrigationProjectCount = CIalreadyCompletedRepository.Count(p => p.UserId == item.Id && p.UserId == UserId && p.InspectionDate >= StartDate && p.InspectionDate <= EndDate);
        //                    userProjectCounts.RVEDDProjectCount = RVEDDGalreadyCompletedRepository.Count(p => p.UserId == item.Id && p.UserId == UserId && p.InspectionDate >= StartDate && p.InspectionDate <= EndDate);
        //                    userProjectCounts.OtherRVEDDProjectCount = OTRVEDDGalreadyCompletedRepository.Count(p => p.UserId == item.Id && p.UserId == UserId && p.InspectionDate >= StartDate && p.InspectionDate <= EndDate);
        //                    userProjectCounts.OnGridProjectCount = OGPPalreadyCompletedRepository.Count(p => p.UserId == item.Id && p.UserId == UserId && p.InspectionDate >= StartDate && p.InspectionDate <= EndDate);
        //                    userProjectCounts.HighMastProjectCount = HMalreadyCompletedRepository.Count(p => p.UserId == item.Id && p.UserId == UserId && p.InspectionDate >= StartDate && p.InspectionDate <= EndDate);
        //                    userProjectCounts.MiniMastProjectCount = MMalreadyCompletedRepository.Count(p => p.UserId == item.Id && p.UserId == UserId && p.InspectionDate >= StartDate && p.InspectionDate <= EndDate);

        //                    userProjectCounts.TotalProjectCount = userProjectCounts.BioGasProjectCount +
        //                                                  userProjectCounts.JJMProjectCount +
        //                                                  userProjectCounts.OtherThanJJMProjectCount +
        //                                                  userProjectCounts.SSYProjectCount +
        //                                                  userProjectCounts.CMYojnaProjectCount +
        //                                                  userProjectCounts.CommunityIrrigationProjectCount +
        //                                                  userProjectCounts.RVEDDProjectCount +
        //                                                  userProjectCounts.OtherRVEDDProjectCount +
        //                                                  userProjectCounts.OnGridProjectCount +
        //                                                  userProjectCounts.HighMastProjectCount +
        //                                                  userProjectCounts.MiniMastProjectCount;

        //                    result.Add(userProjectCounts);
        //                }
        //            }
        //            else if (DistrictId != 0 && BlockId == 0)
        //            {
        //                foreach (var item in userList)
        //                {
        //                    var District = districts.Where(a => a.Id == item.DistrictId).FirstOrDefault();

        //                    UserWiseAllProjectCountsAdminModel userProjectCounts = new UserWiseAllProjectCountsAdminModel();

        //                    userProjectCounts.Id = item.Id;
        //                    userProjectCounts.UserName = item.UserName;
        //                    userProjectCounts.DistrictId = District.Id;
        //                    userProjectCounts.DistrictName = District.DistrictName;

        //                    // Get counts for each project type based on UserId
        //                    userProjectCounts.BioGasProjectCount = bioGasalreadyCompletedRepository.Count(p => p.UserId == item.Id && p.DistrictId == DistrictId && p.InspectionDate >= StartDate && p.InspectionDate <= EndDate);

        //                    userProjectCounts.JJMProjectCount = JJMalreadyCompletedRepository.Count(p => p.UserId == item.Id && p.DistrictId == DistrictId && p.InspectionDate >= StartDate && p.InspectionDate <= EndDate);
        //                    userProjectCounts.OtherThanJJMProjectCount = OTJJMalreadyCompletedRepository.Count(p => p.UserId == item.Id && p.DistrictId == DistrictId && p.InspectionDate >= StartDate && p.InspectionDate <= EndDate);
        //                    userProjectCounts.SSYProjectCount = SSYalreadyCompletedRepository.Count(p => p.UserId == item.Id && p.DistrictId == DistrictId && p.InspectionDate >= StartDate && p.InspectionDate <= EndDate);
        //                    userProjectCounts.CMYojnaProjectCount = CMalreadyCompletedRepository.Count(p => p.UserId == item.Id && p.DistrictId == DistrictId && p.InspectionDate >= StartDate && p.InspectionDate <= EndDate);
        //                    userProjectCounts.CommunityIrrigationProjectCount = CIalreadyCompletedRepository.Count(p => p.UserId == item.Id && p.DistrictId == DistrictId && p.InspectionDate >= StartDate && p.InspectionDate <= EndDate);
        //                    userProjectCounts.RVEDDProjectCount = RVEDDGalreadyCompletedRepository.Count(p => p.UserId == item.Id && p.DistrictId == DistrictId && p.InspectionDate >= StartDate && p.InspectionDate <= EndDate);
        //                    userProjectCounts.OtherRVEDDProjectCount = OTRVEDDGalreadyCompletedRepository.Count(p => p.UserId == item.Id && p.DistrictId == DistrictId && p.InspectionDate >= StartDate && p.InspectionDate <= EndDate);
        //                    userProjectCounts.OnGridProjectCount = OGPPalreadyCompletedRepository.Count(p => p.UserId == item.Id && p.DistrictId == DistrictId && p.InspectionDate >= StartDate && p.InspectionDate <= EndDate);
        //                    userProjectCounts.HighMastProjectCount = HMalreadyCompletedRepository.Count(p => p.UserId == item.Id && p.DistrictId == DistrictId && p.InspectionDate >= StartDate && p.InspectionDate <= EndDate);
        //                    userProjectCounts.MiniMastProjectCount = MMalreadyCompletedRepository.Count(p => p.UserId == item.Id && p.DistrictId == DistrictId && p.InspectionDate >= StartDate && p.InspectionDate <= EndDate);

        //                    userProjectCounts.TotalProjectCount = userProjectCounts.BioGasProjectCount +
        //                                                  userProjectCounts.JJMProjectCount +
        //                                                  userProjectCounts.OtherThanJJMProjectCount +
        //                                                  userProjectCounts.SSYProjectCount +
        //                                                  userProjectCounts.CMYojnaProjectCount +
        //                                                  userProjectCounts.CommunityIrrigationProjectCount +
        //                                                  userProjectCounts.RVEDDProjectCount +
        //                                                  userProjectCounts.OtherRVEDDProjectCount +
        //                                                  userProjectCounts.OnGridProjectCount +
        //                                                  userProjectCounts.HighMastProjectCount +
        //                                                  userProjectCounts.MiniMastProjectCount;

        //                    result.Add(userProjectCounts);
        //                }
        //            }
        //            else if (DistrictId != 0 && BlockId != 0)
        //            {
        //                foreach (var item in userList)
        //                {
        //                    var District = districts.Where(a => a.Id == item.DistrictId).FirstOrDefault();

        //                    UserWiseAllProjectCountsAdminModel userProjectCounts = new UserWiseAllProjectCountsAdminModel();

        //                    userProjectCounts.Id = item.Id;
        //                    userProjectCounts.UserName = item.UserName;
        //                    userProjectCounts.DistrictId = District.Id;
        //                    userProjectCounts.DistrictName = District.DistrictName;

        //                    // Get counts for each project type based on UserId
        //                    userProjectCounts.BioGasProjectCount = bioGasalreadyCompletedRepository.Count(p => p.UserId == item.Id && p.BlockId == BlockId && p.InspectionDate >= StartDate && p.InspectionDate <= EndDate);

        //                    userProjectCounts.JJMProjectCount = JJMalreadyCompletedRepository.Count(p => p.UserId == item.Id && p.BlockId == BlockId && p.InspectionDate >= StartDate && p.InspectionDate <= EndDate);
        //                    userProjectCounts.OtherThanJJMProjectCount = OTJJMalreadyCompletedRepository.Count(p => p.UserId == item.Id && p.BlockId == BlockId && p.InspectionDate >= StartDate && p.InspectionDate <= EndDate);
        //                    userProjectCounts.SSYProjectCount = SSYalreadyCompletedRepository.Count(p => p.UserId == item.Id && p.BlockId == BlockId && p.InspectionDate >= StartDate && p.InspectionDate <= EndDate);
        //                    userProjectCounts.CMYojnaProjectCount = CMalreadyCompletedRepository.Count(p => p.UserId == item.Id && p.BlockId == BlockId && p.InspectionDate >= StartDate && p.InspectionDate <= EndDate);
        //                    userProjectCounts.CommunityIrrigationProjectCount = CIalreadyCompletedRepository.Count(p => p.UserId == item.Id && p.BlockId == BlockId && p.InspectionDate >= StartDate && p.InspectionDate <= EndDate);
        //                    userProjectCounts.RVEDDProjectCount = RVEDDGalreadyCompletedRepository.Count(p => p.UserId == item.Id && p.BlockId == BlockId && p.InspectionDate >= StartDate && p.InspectionDate <= EndDate);
        //                    userProjectCounts.OtherRVEDDProjectCount = OTRVEDDGalreadyCompletedRepository.Count(p => p.UserId == item.Id && p.BlockId == BlockId && p.InspectionDate >= StartDate && p.InspectionDate <= EndDate);
        //                    userProjectCounts.OnGridProjectCount = OGPPalreadyCompletedRepository.Count(p => p.UserId == item.Id && p.BlockId == BlockId && p.InspectionDate >= StartDate && p.InspectionDate <= EndDate);
        //                    userProjectCounts.HighMastProjectCount = HMalreadyCompletedRepository.Count(p => p.UserId == item.Id && p.BlockId == BlockId && p.InspectionDate >= StartDate && p.InspectionDate <= EndDate);
        //                    userProjectCounts.MiniMastProjectCount = MMalreadyCompletedRepository.Count(p => p.UserId == item.Id && p.BlockId == BlockId && p.InspectionDate >= StartDate && p.InspectionDate <= EndDate);

        //                    userProjectCounts.TotalProjectCount = userProjectCounts.BioGasProjectCount +
        //                                                  userProjectCounts.JJMProjectCount +
        //                                                  userProjectCounts.OtherThanJJMProjectCount +
        //                                                  userProjectCounts.SSYProjectCount +
        //                                                  userProjectCounts.CMYojnaProjectCount +
        //                                                  userProjectCounts.CommunityIrrigationProjectCount +
        //                                                  userProjectCounts.RVEDDProjectCount +
        //                                                  userProjectCounts.OtherRVEDDProjectCount +
        //                                                  userProjectCounts.OnGridProjectCount +
        //                                                  userProjectCounts.HighMastProjectCount +
        //                                                  userProjectCounts.MiniMastProjectCount;

        //                    result.Add(userProjectCounts);
        //                }
        //            }
        //            else
        //            {
        //                foreach (var item in userList)
        //                {
        //                    var District = districts.Where(a => a.Id == item.DistrictId).FirstOrDefault();

        //                    UserWiseAllProjectCountsAdminModel userProjectCounts = new UserWiseAllProjectCountsAdminModel();

        //                    userProjectCounts.Id = item.Id;
        //                    userProjectCounts.UserName = item.UserName;
        //                    userProjectCounts.DistrictId = District.Id;
        //                    userProjectCounts.DistrictName = District.DistrictName;

        //                    // Get counts for each project type based on UserId
        //                    userProjectCounts.BioGasProjectCount = bioGasalreadyCompletedRepository.Count(p => p.UserId == item.Id && p.InspectionDate >= StartDate && p.InspectionDate <= EndDate);

        //                    userProjectCounts.JJMProjectCount = JJMalreadyCompletedRepository.Count(p => p.UserId == item.Id && p.InspectionDate >= StartDate && p.InspectionDate <= EndDate);
        //                    userProjectCounts.OtherThanJJMProjectCount = OTJJMalreadyCompletedRepository.Count(p => p.UserId == item.Id && p.InspectionDate >= StartDate && p.InspectionDate <= EndDate);
        //                    userProjectCounts.SSYProjectCount = SSYalreadyCompletedRepository.Count(p => p.UserId == item.Id && p.InspectionDate >= StartDate && p.InspectionDate <= EndDate);
        //                    userProjectCounts.CMYojnaProjectCount = CMalreadyCompletedRepository.Count(p => p.UserId == item.Id && p.InspectionDate >= StartDate && p.InspectionDate <= EndDate);
        //                    userProjectCounts.CommunityIrrigationProjectCount = CIalreadyCompletedRepository.Count(p => p.UserId == item.Id && p.InspectionDate >= StartDate && p.InspectionDate <= EndDate);
        //                    userProjectCounts.RVEDDProjectCount = RVEDDGalreadyCompletedRepository.Count(p => p.UserId == item.Id && p.InspectionDate >= StartDate && p.InspectionDate <= EndDate);
        //                    userProjectCounts.OtherRVEDDProjectCount = OTRVEDDGalreadyCompletedRepository.Count(p => p.UserId == item.Id && p.InspectionDate >= StartDate && p.InspectionDate <= EndDate);
        //                    userProjectCounts.OnGridProjectCount = OGPPalreadyCompletedRepository.Count(p => p.UserId == item.Id && p.InspectionDate >= StartDate && p.InspectionDate <= EndDate);
        //                    userProjectCounts.HighMastProjectCount = HMalreadyCompletedRepository.Count(p => p.UserId == item.Id && p.InspectionDate >= StartDate && p.InspectionDate <= EndDate);
        //                    userProjectCounts.MiniMastProjectCount = MMalreadyCompletedRepository.Count(p => p.UserId == item.Id && p.InspectionDate >= StartDate && p.InspectionDate <= EndDate);

        //                    userProjectCounts.TotalProjectCount = userProjectCounts.BioGasProjectCount +
        //                                                  userProjectCounts.JJMProjectCount +
        //                                                  userProjectCounts.OtherThanJJMProjectCount +
        //                                                  userProjectCounts.SSYProjectCount +
        //                                                  userProjectCounts.CMYojnaProjectCount +
        //                                                  userProjectCounts.CommunityIrrigationProjectCount +
        //                                                  userProjectCounts.RVEDDProjectCount +
        //                                                  userProjectCounts.OtherRVEDDProjectCount +
        //                                                  userProjectCounts.OnGridProjectCount +
        //                                                  userProjectCounts.HighMastProjectCount +
        //                                                  userProjectCounts.MiniMastProjectCount;

        //                    result.Add(userProjectCounts);
        //                }
        //            }
        //        }



        //    }



        //    // Calculate the grand total project count across all users
        //    grandTotalProjectCount = bioGasProjectTotal + jjmProjectTotal + otherThanJJMProjectTotal + ssyProjectTotal +
        //                             cmYojnaProjectTotal + communityIrrigationProjectTotal + rveddProjectTotal +
        //                             otherRVEDDProjectTotal + onGridProjectTotal + highMastProjectTotal + miniMastProjectTotal;

        //    // Assign project-wise totals and grand total to each user
        //    foreach (var user in result)
        //    {
        //        //user.BioGasProjectTotal = bioGasProjectTotal;
        //        //user.JJMProjectTotal = jjmProjectTotal;
        //        //user.OtherThanJJMProjectTotal = otherThanJJMProjectTotal;
        //        //user.SSYProjectTotal = ssyProjectTotal;
        //        //user.CMYojnaProjectTotal = cmYojnaProjectTotal;
        //        //user.CommunityIrrigationProjectTotal = communityIrrigationProjectTotal;
        //        //user.RVEDDProjectTotal = rveddProjectTotal;
        //        //user.OtherRVEDDProjectTotal = otherRVEDDProjectTotal;
        //        //user.OnGridProjectTotal = onGridProjectTotal;
        //        //user.HighMastProjectTotal = highMastProjectTotal;
        //        //user.MiniMastProjectTotal = miniMastProjectTotal;
        //        //user.GrandTotalProjectCount = grandTotalProjectCount;
        //    }

        //    return result;
        //}


        public List<UserWiseAllProjectCountsAdminModel> GetUserWiseAllProjectCountAdmin(long LoggedInUser, long DistrictId, long BlockId, long UserId, DateTime StartDate, DateTime EndDate, long FilterStatus)
        {
            var result = new List<UserWiseAllProjectCountsAdminModel>();

            // ---------------- USERS ----------------
            var districtIds = GetAdminPanelDistrictList(LoggedInUser)
                .Select(x => x.Id)
                .ToList();

            var userList = GetUserListByDistrictIds(districtIds, DistrictId, UserId);
            if (!userList.Any())
                return result;

            var userIds = userList.Select(x => x.Id).ToList();

            var districts = distRepository
                .ListAll(d => userList.Select(u => u.DistrictId).Contains(d.Id))
                .ToDictionary(d => d.Id, d => d.DistrictName);

            bool useDateFilter = FilterStatus != 0;

            // ================= BIO GAS =================
            var bioGas = bioGasalreadyCompletedRepository
                .ListAll(p =>
                    userIds.Contains(p.UserId.Value) &&
                    (UserId == 0 || p.UserId == UserId) &&
                    (DistrictId == 0 || p.DistrictId == DistrictId) &&
                    (BlockId == 0 || p.BlockId == BlockId) &&
                    (!useDateFilter ||
                        (p.InspectionDate >= StartDate && p.InspectionDate <= EndDate)))
                .GroupBy(p => p.UserId)
                .ToDictionary(g => g.Key, g => g.Count());

            // ================= JJM =================
            var jjm = JJMalreadyCompletedRepository
                .ListAll(p =>
                    userIds.Contains(p.UserId.Value) &&
                    (UserId == 0 || p.UserId == UserId) &&
                    (DistrictId == 0 || p.DistrictId == DistrictId) &&
                    (BlockId == 0 || p.BlockId == BlockId) &&
                    (!useDateFilter ||
                        (p.InspectionDate >= StartDate && p.InspectionDate <= EndDate)))
                .GroupBy(p => p.UserId)
                .ToDictionary(g => g.Key, g => g.Count());

            // ================= OTHER THAN JJM =================
            var otjjm = OTJJMalreadyCompletedRepository
                .ListAll(p =>
                    userIds.Contains(p.UserId.Value) &&
                    (UserId == 0 || p.UserId == UserId) &&
                    (DistrictId == 0 || p.DistrictId == DistrictId) &&
                    (BlockId == 0 || p.BlockId == BlockId) &&
                    (!useDateFilter ||
                        (p.InspectionDate >= StartDate && p.InspectionDate <= EndDate)))
                .GroupBy(p => p.UserId)
                .ToDictionary(g => g.Key, g => g.Count());

            // ================= SSY =================
            var ssy = SSYalreadyCompletedRepository
                .ListAll(p =>
                    userIds.Contains(p.UserId.Value) &&
                    (UserId == 0 || p.UserId == UserId) &&
                    (DistrictId == 0 || p.DistrictId == DistrictId) &&
                    (BlockId == 0 || p.BlockId == BlockId) &&
                    (!useDateFilter ||
                        (p.InspectionDate >= StartDate && p.InspectionDate <= EndDate)))
                .GroupBy(p => p.UserId)
                .ToDictionary(g => g.Key, g => g.Count());

            // ================= CM YOJNA =================
            var cm = CMalreadyCompletedRepository
                .ListAll(p =>
                    userIds.Contains(p.UserId.Value) &&
                    (UserId == 0 || p.UserId == UserId) &&
                    (DistrictId == 0 || p.DistrictId == DistrictId) &&
                    (BlockId == 0 || p.BlockId == BlockId) &&
                    (!useDateFilter ||
                        (p.InspectionDate >= StartDate && p.InspectionDate <= EndDate)))
                .GroupBy(p => p.UserId)
                .ToDictionary(g => g.Key, g => g.Count());

            // ================= COMMUNITY IRRIGATION =================
            var ci = CIalreadyCompletedRepository
                .ListAll(p =>
                    userIds.Contains(p.UserId.Value) &&
                    (UserId == 0 || p.UserId == UserId) &&
                    (DistrictId == 0 || p.DistrictId == DistrictId) &&
                    (BlockId == 0 || p.BlockId == BlockId) &&
                    (!useDateFilter ||
                        (p.InspectionDate >= StartDate && p.InspectionDate <= EndDate)))
                .GroupBy(p => p.UserId)
                .ToDictionary(g => g.Key, g => g.Count());

            // ================= RVEDD =================
            var rvedd = RVEDDGalreadyCompletedRepository
                .ListAll(p =>
                    userIds.Contains(p.UserId.Value) &&
                    (UserId == 0 || p.UserId == UserId) &&
                    (DistrictId == 0 || p.DistrictId == DistrictId) &&
                    (BlockId == 0 || p.BlockId == BlockId) &&
                    (!useDateFilter ||
                        (p.InspectionDate >= StartDate && p.InspectionDate <= EndDate)))
                .GroupBy(p => p.UserId)
                .ToDictionary(g => g.Key, g => g.Count());

            // ================= OTHER RVEDD =================
            var otrvedd = OTRVEDDGalreadyCompletedRepository
                .ListAll(p =>
                    userIds.Contains(p.UserId.Value) &&
                    (UserId == 0 || p.UserId == UserId) &&
                    (DistrictId == 0 || p.DistrictId == DistrictId) &&
                    (BlockId == 0 || p.BlockId == BlockId) &&
                    (!useDateFilter ||
                        (p.InspectionDate >= StartDate && p.InspectionDate <= EndDate)))
                .GroupBy(p => p.UserId)
                .ToDictionary(g => g.Key, g => g.Count());

            // ================= ON GRID =================
            var onGrid = OGPPalreadyCompletedRepository
                .ListAll(p =>
                    userIds.Contains(p.UserId.Value) &&
                    (UserId == 0 || p.UserId == UserId) &&
                    (DistrictId == 0 || p.DistrictId == DistrictId) &&
                    (BlockId == 0 || p.BlockId == BlockId) &&
                    (!useDateFilter ||
                        (p.InspectionDate >= StartDate && p.InspectionDate <= EndDate)))
                .GroupBy(p => p.UserId)
                .ToDictionary(g => g.Key, g => g.Count());

            // ================= HIGH MAST =================
            var highMast = HMalreadyCompletedRepository
                .ListAll(p =>
                    userIds.Contains(p.UserId.Value) &&
                    (UserId == 0 || p.UserId == UserId) &&
                    (DistrictId == 0 || p.DistrictId == DistrictId) &&
                    (BlockId == 0 || p.BlockId == BlockId) &&
                    (!useDateFilter ||
                        (p.InspectionDate >= StartDate && p.InspectionDate <= EndDate)))
                .GroupBy(p => p.UserId)
                .ToDictionary(g => g.Key, g => g.Count());

            // ================= MINI MAST =================
            var miniMast = MMalreadyCompletedRepository
                .ListAll(p =>
                    userIds.Contains(p.UserId.Value) &&
                    (UserId == 0 || p.UserId == UserId) &&
                    (DistrictId == 0 || p.DistrictId == DistrictId) &&
                    (BlockId == 0 || p.BlockId == BlockId) &&
                    (!useDateFilter ||
                        (p.InspectionDate >= StartDate && p.InspectionDate <= EndDate)))
                .GroupBy(p => p.UserId)
                .ToDictionary(g => g.Key, g => g.Count());

            // ================= FINAL MERGE =================
            foreach (var user in userList)
            {
                var model = new UserWiseAllProjectCountsAdminModel
                {
                    Id = user.Id,
                    UserName = user.UserName,
                    DistrictId = user.DistrictId.Value,
                    DistrictName = districts[user.DistrictId.Value],

                    BioGasProjectCount = bioGas.TryGetValue(user.Id, out var a) ? a : 0,
                    JJMProjectCount = jjm.TryGetValue(user.Id, out var b) ? b : 0,
                    OtherThanJJMProjectCount = otjjm.TryGetValue(user.Id, out var c) ? c : 0,
                    SSYProjectCount = ssy.TryGetValue(user.Id, out var d) ? d : 0,
                    CMYojnaProjectCount = cm.TryGetValue(user.Id, out var e) ? e : 0,
                    CommunityIrrigationProjectCount = ci.TryGetValue(user.Id, out var f) ? f : 0,
                    RVEDDProjectCount = rvedd.TryGetValue(user.Id, out var g) ? g : 0,
                    OtherRVEDDProjectCount = otrvedd.TryGetValue(user.Id, out var h) ? h : 0,
                    OnGridProjectCount = onGrid.TryGetValue(user.Id, out var i) ? i : 0,
                    HighMastProjectCount = highMast.TryGetValue(user.Id, out var j) ? j : 0,
                    MiniMastProjectCount = miniMast.TryGetValue(user.Id, out var k) ? k : 0
                };

                model.TotalProjectCount =
                    model.BioGasProjectCount +
                    model.JJMProjectCount +
                    model.OtherThanJJMProjectCount +
                    model.SSYProjectCount +
                    model.CMYojnaProjectCount +
                    model.CommunityIrrigationProjectCount +
                    model.RVEDDProjectCount +
                    model.OtherRVEDDProjectCount +
                    model.OnGridProjectCount +
                    model.HighMastProjectCount +
                    model.MiniMastProjectCount;

                result.Add(model);
            }

            return result;
        }


        public List<TblUser> GetUserListByDistrictIds(List<long> districtIds, long DistrictId, long UserId)
        {
            List<TblUser> Users = new();
            if (UserId != 0)
            {
                Users = userRepository.ListAll(d => d.IsActive == true && d.Id == UserId);
            }
            else if (DistrictId != 0)
            {
                Users = userRepository.ListAll(d => d.IsActive == true && d.DistrictId == DistrictId);
            }
            else
            {
                Users = userRepository.ListAll(d => d.IsActive == true && districtIds.Contains((long)d.DistrictId));
            }

            return Users;
        }

        //public List<UserWiseProjectWiseListModel> GetUserWiseProjectWiseList(long UserId, long ProjectId, int filterStatus)
        //{

        //    var result = new List<UserWiseProjectWiseListModel>();
        //    int SerialNumber = 1;
        //    if (filterStatus == 0)
        //    {
        //        if (ProjectId == 0)
        //        {
        //            var jjmData = JJMalreadyCompletedRepository
        //                      .ListAll(d => d.UserId == UserId)
        //                      .Select(d => new UserWiseProjectWiseListModel
        //                      {
        //                          Id = d.Id,
        //                          SNo = SerialNumber++,
        //                          ProjectId = 5,
        //                          ProjectName = "Jal Jivan Mission",
        //                          DistrictName = distRepository.Get((long)d.DistrictId).DistrictName,
        //                          BlockName = blockRepository.Get((long)d.BlockId).BlockName,
        //                          VillageName = villageRepository.Get((long)d.VillageId).VillageName,
        //                          SiteName = siteRepository.Get((long)d.SiteId)?.SiteName ?? "Site Not Exist",
        //                          SIName = sIRepository.Get((long)d.SIId)?.SIName ?? "SI Not Exist",
        //                          InspectionDate = d.InspectionDate,
        //                          WorkingStatus = d.IsSystemWorking == true ? "Working" : "Not Working",
        //                          FaultRemark = d.IsSystemWorkingRemark,
        //                      })
        //                      .ToList();

        //            var otjjmData = OTJJMalreadyCompletedRepository
        //                .ListAll(d => d.UserId == UserId)
        //                .Select(d => new UserWiseProjectWiseListModel
        //                {
        //                    Id = d.Id,
        //                    SNo = SerialNumber++,
        //                    ProjectId = 5,
        //                    ProjectName = "Other Than JJM",
        //                    DistrictName = distRepository.Get((long)d.DistrictId).DistrictName,
        //                    BlockName = blockRepository.Get((long)d.BlockId).BlockName,
        //                    VillageName = villageRepository.Get((long)d.VillageId).VillageName,
        //                    SiteName = siteRepository.Get((long)d.SiteId)?.SiteName ?? "Site Not Exist",
        //                    SIName = sIRepository.Get((long)d.SIId)?.SIName ?? "SI Not Exist",
        //                    InspectionDate = d.InspectionDate,
        //                    WorkingStatus = d.IsSystemWorking == true ? "Working" : "Not Working",
        //                    FaultRemark = d.IsSystemWorkingRemark,
        //                })
        //                .ToList();

        //            var ssyData = SSYalreadyCompletedRepository
        //                .ListAll(d => d.UserId == UserId)
        //                .Select(d => new UserWiseProjectWiseListModel
        //                {
        //                    Id = d.Id,
        //                    SNo = SerialNumber++,
        //                    ProjectId = 5,
        //                    ProjectName = "Saur Sujala Yojana",
        //                    DistrictName = distRepository.Get((long)d.DistrictId).DistrictName,
        //                    BlockName = blockRepository.Get((long)d.BlockId).BlockName,
        //                    VillageName = villageRepository.Get((long)d.VillageId).VillageName,
        //                    SiteName = siteRepository.Get((long)d.SiteId)?.SiteName ?? "Site Not Exist",
        //                    SIName = sIRepository.Get((long)d.SIId)?.SIName ?? "SI Not Exist",
        //                    InspectionDate = d.InspectionDate,
        //                    WorkingStatus = d.IsSystemWorking == true ? "Working" : "Not Working",
        //                    FaultRemark = d.IsSystemWorkingRemarks,
        //                })
        //                .ToList();

        //            var cmData = CMalreadyCompletedRepository
        //                .ListAll(d => d.UserId == UserId)
        //                .Select(d => new UserWiseProjectWiseListModel
        //                {
        //                    Id = d.Id,
        //                    SNo = SerialNumber++,
        //                    ProjectId = 5,
        //                    ProjectName = "CM Gaon Ganga",
        //                    DistrictName = distRepository.Get((long)d.DistrictId).DistrictName,
        //                    BlockName = blockRepository.Get((long)d.BlockId).BlockName,
        //                    VillageName = villageRepository.Get((long)d.VillageId).VillageName,
        //                    SiteName = siteRepository.Get((long)d.SiteId)?.SiteName ?? "Site Not Exist",
        //                    SIName = sIRepository.Get((long)d.SIId)?.SIName ?? "SI Not Exist",
        //                    InspectionDate = d.InspectionDate,
        //                    WorkingStatus = d.IsSystemWorking == true ? "Working" : "Not Working",
        //                    FaultRemark = d.OtherRemark,
        //                })
        //                .ToList();

        //            var CIData = CIalreadyCompletedRepository
        //                .ListAll(d => d.UserId == UserId)
        //                .Select(d => new UserWiseProjectWiseListModel
        //                {
        //                    Id = d.Id,
        //                    SNo = SerialNumber++,
        //                    ProjectId = 5,
        //                    ProjectName = "Community Irrigation",
        //                    DistrictName = distRepository.Get((long)d.DistrictId).DistrictName,
        //                    BlockName = blockRepository.Get((long)d.BlockId).BlockName,
        //                    VillageName = villageRepository.Get((long)d.VillageId).VillageName,
        //                    SiteName = siteRepository.Get((long)d.SiteId)?.SiteName ?? "Site Not Exist",
        //                    SIName = sIRepository.Get((long)d.SIId)?.SIName ?? "SI Not Exist",
        //                    InspectionDate = d.InspectionDate,
        //                    WorkingStatus = d.IsSystemWorking == true ? "Working" : "Not Working",
        //                    FaultRemark = d.OtherRemark,
        //                })
        //                .ToList();

        //            var rveddgData = RVEDDGalreadyCompletedRepository
        //                .ListAll(d => d.UserId == UserId)
        //                .Select(d => new UserWiseProjectWiseListModel
        //                {
        //                    Id = d.Id,
        //                    SNo = SerialNumber++,
        //                    ProjectId = 5,
        //                    ProjectName = "RVE DDG Monitoring",
        //                    DistrictName = distRepository.Get((long)d.DistrictId).DistrictName,
        //                    BlockName = blockRepository.Get((long)d.BlockId).BlockName,
        //                    VillageName = villageRepository.Get((long)d.VillageId).VillageName,
        //                    SiteName = siteRepository.Get((long)d.SiteId)?.SiteName ?? "Site Not Exist",
        //                    SIName = sIRepository.Get((long)d.SIId)?.SIName ?? "SI Not Exist",
        //                    InspectionDate = d.InspectionDate,
        //                    WorkingStatus = d.IsSystemWorking == true ? "Working" : "Not Working",
        //                    FaultRemark = d.IsSystemWorkingRemarks,
        //                })
        //                .ToList();

        //            var OTrveddgData = OTRVEDDGalreadyCompletedRepository
        //                .ListAll(d => d.UserId == UserId)
        //                .Select(d => new UserWiseProjectWiseListModel
        //                {
        //                    Id = d.Id,
        //                    SNo = SerialNumber++,
        //                    ProjectId = 5,
        //                    ProjectName = "RVE DDG - Off Grid",
        //                    DistrictName = distRepository.Get((long)d.DistrictId).DistrictName,
        //                    BlockName = blockRepository.Get((long)d.BlockId).BlockName,
        //                    VillageName = villageRepository.Get((long)d.VillageId).VillageName,
        //                    SiteName = siteRepository.Get((long)d.SiteId)?.SiteName ?? "Site Not Exist",
        //                    SIName = sIRepository.Get((long)d.SIId)?.SIName ?? "SI Not Exist",
        //                    InspectionDate = d.InspectionDate,
        //                    WorkingStatus = d.IsSystemWorking == true ? "Working" : "Not Working",
        //                    FaultRemark = d.IsSystemWorkingRemarks,
        //                })
        //                .ToList();

        //            var OnGridData = OGPPalreadyCompletedRepository
        //                .ListAll(d => d.UserId == UserId)
        //                .Select(d => new UserWiseProjectWiseListModel
        //                {
        //                    Id = d.Id,
        //                    SNo = SerialNumber++,
        //                    ProjectId = 5,
        //                    ProjectName = "On Grid Power Plant",
        //                    DistrictName = distRepository.Get((long)d.DistrictId).DistrictName,
        //                    BlockName = blockRepository.Get((long)d.BlockId).BlockName,
        //                    VillageName = villageRepository.Get((long)d.VillageId).VillageName,
        //                    SiteName = siteRepository.Get((long)d.SiteId)?.SiteName ?? "Site Not Exist",
        //                    SIName = sIRepository.Get((long)d.SIId)?.SIName ?? "SI Not Exist",
        //                    InspectionDate = d.InspectionDate,
        //                    WorkingStatus = d.IsSystemWorking == true ? "Working" : "Not Working",
        //                    FaultRemark = d.IsSystemWorkingRemarks,
        //                })
        //                .ToList();

        //            var hmData = HMalreadyCompletedRepository
        //                .ListAll(d => d.UserId == UserId)
        //                .Select(d => new UserWiseProjectWiseListModel
        //                {
        //                    Id = d.Id,
        //                    SNo = SerialNumber++,
        //                    ProjectId = 5,
        //                    ProjectName = "High Mast",
        //                    DistrictName = distRepository.Get((long)d.DistrictId).DistrictName,
        //                    BlockName = blockRepository.Get((long)d.BlockId).BlockName,
        //                    VillageName = villageRepository.Get((long)d.VillageId).VillageName,
        //                    SiteName = siteRepository.Get((long)d.SiteId)?.SiteName ?? "Site Not Exist",
        //                    SIName = sIRepository.Get((long)d.SIId)?.SIName ?? "SI Not Exist",
        //                    InspectionDate = d.InspectionDate,
        //                    WorkingStatus = d.IsSystemWorking == true ? "Working" : "Not Working",
        //                    FaultRemark = d.IsSystemWorking == true ? "No Faulty Remark" : "System Not Working",
        //                })
        //                .ToList();

        //            var mmData = MMalreadyCompletedRepository
        //                .ListAll(d => d.UserId == UserId)
        //                .Select(d => new UserWiseProjectWiseListModel
        //                {
        //                    Id = d.Id,
        //                    SNo = SerialNumber++,
        //                    ProjectId = 5,
        //                    ProjectName = "Mini Mast",
        //                    DistrictName = distRepository.Get((long)d.DistrictId).DistrictName,
        //                    BlockName = blockRepository.Get((long)d.BlockId).BlockName,
        //                    VillageName = villageRepository.Get((long)d.VillageId).VillageName,
        //                    SiteName = siteRepository.Get((long)d.SiteId)?.SiteName ?? "Site Not Exist",
        //                    SIName = sIRepository.Get((long)d.SIId)?.SIName ?? "SI Not Exist",
        //                    InspectionDate = d.InspectionDate,
        //                    WorkingStatus = d.IsSystemWorking == true ? "Working" : "Not Working",
        //                    FaultRemark = d.IsSystemWorking == true ? "No Faulty Remark" : "System Not Working",
        //                })
        //                .ToList();

        //            var bioGasData = bioGasalreadyCompletedRepository
        //                .ListAll(d => d.UserId == UserId)
        //                .Select(d => new UserWiseProjectWiseListModel
        //                {
        //                    Id = d.Id,
        //                    SNo = SerialNumber++,
        //                    ProjectId = 5,
        //                    ProjectName = "Biogas",
        //                    DistrictName = distRepository.Get((long)d.DistrictId).DistrictName,
        //                    BlockName = blockRepository.Get((long)d.BlockId).BlockName,
        //                    VillageName = villageRepository.Get((long)d.VillageId).VillageName,
        //                    SiteName = siteRepository.Get((long)d.SiteId)?.SiteName ?? "Site Not Exist",
        //                    SIName = sIRepository.Get((long)d.SIId)?.SIName ?? "SI Not Exist",
        //                    InspectionDate = d.InspectionDate,
        //                    WorkingStatus = d.IsSystemWorking == true ? "Working" : "Not Working",
        //                    FaultRemark = d.Remarks,
        //                })
        //                .ToList();

        //            var groupedProjects = jjmData
        //                    .Concat(otjjmData)
        //                    .Concat(ssyData)
        //                    .Concat(cmData)
        //                    .Concat(CIData)
        //                    .Concat(rveddgData)
        //                    .Concat(OTrveddgData)
        //                    .Concat(OnGridData)
        //                    .Concat(hmData)
        //                    .Concat(mmData)
        //                    .Concat(bioGasData)
        //                    .ToList();

        //            // Assign serial numbers
        //            int serialNumber = 1;
        //            foreach (var project in groupedProjects)
        //            {
        //                project.SNo = serialNumber++;
        //            }

        //            result = groupedProjects;

        //        }
        //        else if (ProjectId == 5 || ProjectId == 23)
        //        {
        //            result = bioGasalreadyCompletedRepository.ListAll().Where(p => p.UserId == UserId)
        //                        .Select(d => new UserWiseProjectWiseListModel
        //                        {
        //                            Id = d.Id,
        //                            SNo = SerialNumber++,
        //                            ProjectId = 5,
        //                            ProjectName = "Biogas",
        //                            DistrictName = distRepository.Get((long)d.DistrictId).DistrictName,
        //                            BlockName = blockRepository.Get((long)d.BlockId).BlockName,
        //                            VillageName = villageRepository.Get((long)d.VillageId).VillageName,
        //                            SiteName = siteRepository.Get((long)d.SiteId)?.SiteName ?? "Site Not Exist",
        //                            SIName = sIRepository.Get((long)d.SIId)?.SIName ?? "SI Not Exist",
        //                            InspectionDate = d.InspectionDate,
        //                            WorkingStatus = d.IsSystemWorking == true ? "Working" : "Not Working",
        //                            FaultRemark = d.Remarks,

        //                        }).ToList();
        //        }
        //        else if (ProjectId == 7)
        //        {
        //            result = JJMalreadyCompletedRepository.ListAll().Where(p => p.UserId == UserId)
        //                        .Select(d => new UserWiseProjectWiseListModel
        //                        {
        //                            Id = d.Id,
        //                            SNo = SerialNumber++,
        //                            ProjectId = 7,
        //                            ProjectName = "Jal Jivan Mission",
        //                            DistrictName = distRepository.Get((long)d.DistrictId).DistrictName,
        //                            BlockName = blockRepository.Get((long)d.BlockId).BlockName,
        //                            VillageName = villageRepository.Get((long)d.VillageId).VillageName,
        //                            SiteName = siteRepository.Get((long)d.SiteId)?.SiteName ?? "Site Not Exist",
        //                            SIName = sIRepository.Get((long)d.SIId)?.SIName ?? "SI Not Exist",
        //                            InspectionDate = d.InspectionDate,
        //                            WorkingStatus = d.IsSystemWorking == true ? "Working" : "Not Working",
        //                            FaultRemark = d.IsSystemWorkingRemark,

        //                        }).ToList();
        //        }
        //        else if (ProjectId == 8)
        //        {
        //            result = OTJJMalreadyCompletedRepository.ListAll().Where(p => p.UserId == UserId)
        //                        .Select(d => new UserWiseProjectWiseListModel
        //                        {
        //                            Id = d.Id,
        //                            SNo = SerialNumber++,
        //                            ProjectId = 8,
        //                            ProjectName = "Other Than Jal Jivan Mission",
        //                            DistrictName = distRepository.Get((long)d.DistrictId).DistrictName,
        //                            BlockName = blockRepository.Get((long)d.BlockId).BlockName,
        //                            VillageName = villageRepository.Get((long)d.VillageId).VillageName,
        //                            SiteName = siteRepository.Get((long)d.SiteId)?.SiteName ?? "Site Not Exist",
        //                            SIName = sIRepository.Get((long)d.SIId)?.SIName ?? "SI Not Exist",
        //                            InspectionDate = d.InspectionDate,
        //                            WorkingStatus = d.IsSystemWorking == true ? "Working" : "Not Working",
        //                            FaultRemark = d.IsSystemWorkingRemark,

        //                        }).ToList();
        //        }
        //        else if (ProjectId == 9)
        //        {

        //        }
        //        else if (ProjectId == 10)
        //        {
        //            result = SSYalreadyCompletedRepository.ListAll().Where(p => p.UserId == UserId)
        //                        .Select(d => new UserWiseProjectWiseListModel
        //                        {
        //                            Id = d.Id,
        //                            SNo = SerialNumber++,
        //                            ProjectId = 10,
        //                            ProjectName = "Saur Sujla Yojna",
        //                            DistrictName = distRepository.Get((long)d.DistrictId).DistrictName,
        //                            BlockName = blockRepository.Get((long)d.BlockId).BlockName,
        //                            VillageName = villageRepository.Get((long)d.VillageId).VillageName,
        //                            SiteName = siteRepository.Get((long)d.SiteId)?.SiteName ?? "Site Not Exist",
        //                            SIName = sIRepository.Get((long)d.SIId)?.SIName ?? "SI Not Exist",
        //                            InspectionDate = d.InspectionDate,
        //                            WorkingStatus = d.IsSystemWorking == true ? "Working" : "Not Working",
        //                            FaultRemark = d.IsSystemWorkingRemarks,

        //                        }).ToList();
        //        }
        //        else if (ProjectId == 11)
        //        {

        //        }
        //        else if (ProjectId == 12)
        //        {
        //            result = CMalreadyCompletedRepository.ListAll().Where(p => p.UserId == UserId)
        //                        .Select(d => new UserWiseProjectWiseListModel
        //                        {
        //                            Id = d.Id,
        //                            SNo = SerialNumber++,
        //                            ProjectId = 12,
        //                            ProjectName = "CM Gaon Ganga Yojna",
        //                            DistrictName = distRepository.Get((long)d.DistrictId).DistrictName,
        //                            BlockName = blockRepository.Get((long)d.BlockId).BlockName,
        //                            VillageName = villageRepository.Get((long)d.VillageId).VillageName,
        //                            SiteName = siteRepository.Get((long)d.SiteId)?.SiteName ?? "Site Not Exist",
        //                            SIName = sIRepository.Get((long)d.SIId)?.SIName ?? "SI Not Exist",
        //                            InspectionDate = d.InspectionDate,
        //                            WorkingStatus = d.IsSystemWorking == true ? "Working" : "Not Working",
        //                            FaultRemark = d.OtherRemark,

        //                        }).ToList();
        //        }
        //        else if (ProjectId == 13)
        //        {
        //            result = CIalreadyCompletedRepository.ListAll().Where(p => p.UserId == UserId)
        //                        .Select(d => new UserWiseProjectWiseListModel
        //                        {
        //                            Id = d.Id,
        //                            SNo = SerialNumber++,
        //                            ProjectId = 13,
        //                            ProjectName = "Community Irrigation",
        //                            DistrictName = distRepository.Get((long)d.DistrictId).DistrictName,
        //                            BlockName = blockRepository.Get((long)d.BlockId).BlockName,
        //                            VillageName = villageRepository.Get((long)d.VillageId).VillageName,
        //                            SiteName = siteRepository.Get((long)d.SiteId)?.SiteName ?? "Site Not Exist",
        //                            SIName = sIRepository.Get((long)d.SIId)?.SIName ?? "SI Not Exist",
        //                            InspectionDate = d.InspectionDate,
        //                            WorkingStatus = d.IsSystemWorking == true ? "Working" : "Not Working",
        //                            FaultRemark = d.OtherRemark,

        //                        }).ToList();
        //        }
        //        else if (ProjectId == 14)
        //        {
        //            result = RVEDDGalreadyCompletedRepository.ListAll().Where(p => p.UserId == UserId)
        //                        .Select(d => new UserWiseProjectWiseListModel
        //                        {
        //                            Id = d.Id,
        //                            SNo = SerialNumber++,
        //                            ProjectId = 14,
        //                            ProjectName = "RVE-DDG Monitoring",
        //                            DistrictName = distRepository.Get((long)d.DistrictId).DistrictName,
        //                            BlockName = blockRepository.Get((long)d.BlockId).BlockName,
        //                            VillageName = villageRepository.Get((long)d.VillageId).VillageName,
        //                            SiteName = siteRepository.Get((long)d.SiteId)?.SiteName ?? "Site Not Exist",
        //                            SIName = sIRepository.Get((long)d.SIId)?.SIName ?? "SI Not Exist",
        //                            InspectionDate = d.InspectionDate,
        //                            WorkingStatus = d.IsSystemWorking == true ? "Working" : "Not Working",
        //                            FaultRemark = d.IsSystemWorkingRemarks,

        //                        }).ToList();
        //        }
        //        else if (ProjectId == 15)
        //        {
        //            result = OTRVEDDGalreadyCompletedRepository.ListAll().Where(p => p.UserId == UserId)
        //                        .Select(d => new UserWiseProjectWiseListModel
        //                        {
        //                            Id = d.Id,
        //                            SNo = SerialNumber++,
        //                            ProjectId = 15,
        //                            ProjectName = "Other than RVE-DDG Monitoring",
        //                            DistrictName = distRepository.Get((long)d.DistrictId).DistrictName,
        //                            BlockName = blockRepository.Get((long)d.BlockId).BlockName,
        //                            VillageName = villageRepository.Get((long)d.VillageId).VillageName,
        //                            SiteName = siteRepository.Get((long)d.SiteId)?.SiteName ?? "Site Not Exist",
        //                            SIName = sIRepository.Get((long)d.SIId)?.SIName ?? "SI Not Exist",
        //                            InspectionDate = d.InspectionDate,
        //                            WorkingStatus = d.IsSystemWorking == true ? "Working" : "Not Working",
        //                            FaultRemark = d.IsSystemWorkingRemarks,

        //                        }).ToList();
        //        }
        //        else if (ProjectId == 16)
        //        {
        //            result = OGPPalreadyCompletedRepository.ListAll().Where(p => p.UserId == UserId)
        //                        .Select(d => new UserWiseProjectWiseListModel
        //                        {
        //                            Id = d.Id,
        //                            SNo = SerialNumber++,
        //                            ProjectId = 16,
        //                            ProjectName = "On Grid Power Plant",
        //                            DistrictName = distRepository.Get((long)d.DistrictId).DistrictName,
        //                            BlockName = blockRepository.Get((long)d.BlockId).BlockName,
        //                            VillageName = villageRepository.Get((long)d.VillageId).VillageName,
        //                            SiteName = siteRepository.Get((long)d.SiteId)?.SiteName ?? "Site Not Exist",
        //                            SIName = sIRepository.Get((long)d.SIId)?.SIName ?? "SI Not Exist",
        //                            InspectionDate = d.InspectionDate,
        //                            WorkingStatus = d.IsSystemWorking == true ? "Working" : "Not Working",
        //                            FaultRemark = d.IsSystemWorkingRemarks,

        //                        }).ToList();
        //        }
        //        else if (ProjectId == 17)
        //        {
        //            result = HMalreadyCompletedRepository.ListAll().Where(p => p.UserId == UserId)
        //                        .Select(d => new UserWiseProjectWiseListModel
        //                        {
        //                            Id = d.Id,
        //                            SNo = SerialNumber++,
        //                            ProjectId = 17,
        //                            ProjectName = "High Mast",
        //                            DistrictName = distRepository.Get((long)d.DistrictId).DistrictName,
        //                            BlockName = blockRepository.Get((long)d.BlockId).BlockName,
        //                            VillageName = villageRepository.Get((long)d.VillageId).VillageName,
        //                            SiteName = siteRepository.Get((long)d.SiteId)?.SiteName ?? "Site Not Exist",
        //                            SIName = sIRepository.Get((long)d.SIId)?.SIName ?? "SI Not Exist",
        //                            InspectionDate = d.InspectionDate,
        //                            WorkingStatus = d.IsSystemWorking == true ? "Working" : "Not Working",
        //                            FaultRemark = d.Status,

        //                        }).ToList();
        //        }
        //        else if (ProjectId == 18)
        //        {
        //            result = MMalreadyCompletedRepository.ListAll().Where(p => p.UserId == UserId)
        //                        .Select(d => new UserWiseProjectWiseListModel
        //                        {
        //                            Id = d.Id,
        //                            SNo = SerialNumber++,
        //                            ProjectId = 18,
        //                            ProjectName = "Mini Mast",
        //                            DistrictName = distRepository.Get((long)d.DistrictId).DistrictName,
        //                            BlockName = blockRepository.Get((long)d.BlockId).BlockName,
        //                            VillageName = villageRepository.Get((long)d.VillageId).VillageName,
        //                            SiteName = siteRepository.Get((long)d.SiteId)?.SiteName ?? "Site Not Exist",
        //                            SIName = sIRepository.Get((long)d.SIId)?.SIName ?? "SI Not Exist",
        //                            InspectionDate = d.InspectionDate,
        //                            WorkingStatus = d.IsSystemWorking == true ? "Working" : "Not Working",
        //                            FaultRemark = d.Status

        //                        }).ToList();
        //        }
        //        else if (ProjectId == 19)
        //        {

        //        }
        //        else if (ProjectId == 20)
        //        {

        //        }
        //    }
        //    else
        //    {

        //    }

        //    return result;
        //}


        public List<UserWiseProjectWiseListModel> GetUserWiseProjectWiseList(long userId, long projectId, int filterStatus, DateTime? startDate, DateTime? endDate)
        {
            var result = new List<UserWiseProjectWiseListModel>();

            // ---------------- DATE FILTER ----------------
            bool DateInRange(DateTime date)
            {
                // ✅ Apply date filter ONLY when filterStatus == 1
                if (filterStatus != 1)
                    return true;

                if (startDate.HasValue && date.Date < startDate.Value.Date)
                    return false;

                if (endDate.HasValue && date.Date > endDate.Value.Date)
                    return false;

                return true;
            }

            // ---------------- COMMON MAPPER ----------------
            UserWiseProjectWiseListModel Map(long id, long pId, string pName, long? districtId, long? blockId, long? villageId, long? siteId, long? siId, DateTime inspectionDate, bool? isWorking, string faultRemark)
            {
                return new UserWiseProjectWiseListModel
                {
                    Id = id,
                    ProjectId = pId,
                    ProjectName = pName,
                    DistrictName = distRepository.Get(districtId ?? 0)?.DistrictName,
                    BlockName = blockRepository.Get(blockId ?? 0)?.BlockName,
                    VillageName = villageRepository.Get(villageId ?? 0)?.VillageName,
                    SiteName = siteRepository.Get(siteId ?? 0)?.SiteName ?? "Site Not Exist",
                    SIName = sIRepository.Get(siId ?? 0)?.SIName ?? "SI Not Exist",
                    InspectionDate = inspectionDate,
                    WorkingStatus = isWorking == true ? "Working" : "Not Working",
                    FaultRemark = faultRemark
                };
            }

            // ---------------- ADD PROJECT DATA ----------------
            void AddIfRequired<T>(IEnumerable<T> source, long pId, Func<T, DateTime> dateSelector, Func<T, UserWiseProjectWiseListModel> mapper)
            {
                if (projectId != 0 && projectId != pId)
                    return;

                result.AddRange(source.Where(x => DateInRange(dateSelector(x))).Select(mapper));
            }

            // ---------------- PROJECTS ----------------

            AddIfRequired(
                JJMalreadyCompletedRepository.ListAll(d => d.UserId == userId),
                7,
                d => d.InspectionDate.Value,
                d => Map(d.Id, 7, "Jal Jivan Mission",
                    d.DistrictId, d.BlockId, d.VillageId,
                    d.SiteId, d.SIId,
                    d.InspectionDate.Value,
                    d.IsSystemWorking,
                    d.IsSystemWorkingRemark)
            );

            AddIfRequired(
                OTJJMalreadyCompletedRepository.ListAll(d => d.UserId == userId),
                8,
                d => d.InspectionDate.Value,
                d => Map(d.Id, 8, "Other Than Jal Jivan Mission",
                    d.DistrictId, d.BlockId, d.VillageId,
                    d.SiteId, d.SIId,
                    d.InspectionDate.Value,
                    d.IsSystemWorking,
                    d.IsSystemWorkingRemark)
            );

            AddIfRequired(
                SSYalreadyCompletedRepository.ListAll(d => d.UserId == userId),
                10,
                d => d.InspectionDate.Value,
                d => Map(d.Id, 10, "Saur Sujala Yojana",
                    d.DistrictId, d.BlockId, d.VillageId,
                    d.SiteId, d.SIId,
                    d.InspectionDate.Value,
                    d.IsSystemWorking,
                    d.IsSystemWorkingRemarks)
            );

            AddIfRequired(
                CMalreadyCompletedRepository.ListAll(d => d.UserId == userId),
                12,
                d => d.InspectionDate.Value,
                d => Map(d.Id, 12, "CM Gaon Ganga Yojana",
                    d.DistrictId, d.BlockId, d.VillageId,
                    d.SiteId, d.SIId,
                    d.InspectionDate.Value,
                    d.IsSystemWorking,
                    d.OtherRemark)
            );

            AddIfRequired(
                CIalreadyCompletedRepository.ListAll(d => d.UserId == userId),
                13,
                d => d.InspectionDate.Value,
                d => Map(d.Id, 13, "Community Irrigation",
                    d.DistrictId, d.BlockId, d.VillageId,
                    d.SiteId, d.SIId,
                    d.InspectionDate.Value,
                    d.IsSystemWorking,
                    d.OtherRemark)
            );

            AddIfRequired(
                RVEDDGalreadyCompletedRepository.ListAll(d => d.UserId == userId),
                14,
                d => d.InspectionDate.Value,
                d => Map(d.Id, 14, "RVE-DDG Monitoring",
                    d.DistrictId, d.BlockId, d.VillageId,
                    d.SiteId, d.SIId,
                    d.InspectionDate.Value,
                    d.IsSystemWorking,
                    d.IsSystemWorkingRemarks)
            );

            AddIfRequired(
                OTRVEDDGalreadyCompletedRepository.ListAll(d => d.UserId == userId),
                15,
                d => d.InspectionDate.Value,
                d => Map(d.Id, 15, "Other than RVE-DDG Monitoring",
                    d.DistrictId, d.BlockId, d.VillageId,
                    d.SiteId, d.SIId,
                    d.InspectionDate.Value,
                    d.IsSystemWorking,
                    d.IsSystemWorkingRemarks)
            );

            AddIfRequired(
                OGPPalreadyCompletedRepository.ListAll(d => d.UserId == userId),
                16,
                d => d.InspectionDate.Value,
                d => Map(d.Id, 16, "On Grid Power Plant",
                    d.DistrictId, d.BlockId, d.VillageId,
                    d.SiteId, d.SIId,
                    d.InspectionDate.Value,
                    d.IsSystemWorking,
                    d.IsSystemWorkingRemarks)
            );

            AddIfRequired(
                HMalreadyCompletedRepository.ListAll(d => d.UserId == userId),
                17,
                d => d.InspectionDate.Value,
                d => Map(d.Id, 17, "High Mast",
                    d.DistrictId, d.BlockId, d.VillageId,
                    d.SiteId, d.SIId,
                    d.InspectionDate.Value,
                    d.IsSystemWorking,
                    d.IsSystemWorking == true ? "No Faulty Remark" : "System Not Working")
            );

            AddIfRequired(
                MMalreadyCompletedRepository.ListAll(d => d.UserId == userId),
                18,
                d => d.InspectionDate.Value,
                d => Map(d.Id, 18, "Mini Mast",
                    d.DistrictId, d.BlockId, d.VillageId,
                    d.SiteId, d.SIId,
                    d.InspectionDate.Value,
                    d.IsSystemWorking,
                    d.IsSystemWorking == true ? "No Faulty Remark" : "System Not Working")
            );

            AddIfRequired(
                bioGasalreadyCompletedRepository.ListAll(d => d.UserId == userId),
                5,
                d => d.InspectionDate.Value,
                d => Map(d.Id, 5, "Biogas",
                    d.DistrictId, d.BlockId, d.VillageId,
                    d.SiteId, d.SIId,
                    d.InspectionDate.Value,
                    d.IsSystemWorking,
                    d.Remarks)
            );

            // ---------------- SERIAL NUMBER ----------------
            int sno = 1;
            result.ForEach(x => x.SNo = sno++);

            return result;
        }


    }
}
