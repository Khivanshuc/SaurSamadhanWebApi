using BSPL.Domain;
using BSPL.Facades;
using CredaData.Common.Model;
using DataModel;
using LinqToDB.Common;
using System.Linq;


namespace CredaData.Common
{
    public class GrievanceFacade : Facade<TblGrievance, GrievanceModel>
    {
        private readonly IReadOnlyRepository<TblGrievance> repository;
        private readonly IRepository<TblGrievance> wRepository;
        private readonly IReadOnlyRepository<TblUser> userRepository;
        private readonly IReadOnlyRepository<TblDistrict> distRepository;
        private readonly IReadOnlyRepository<TblBlock> blockRepository;
        private readonly IReadOnlyRepository<TblVillage> villageRepository;
        private readonly IReadOnlyRepository<TblProject> projectRepository;
        private readonly IReadOnlyRepository<SystemIntegrator> sIRepository;
        private readonly IReadOnlyRepository<TblSite> siteRepository;
        private readonly IReadOnlyRepository<TblDistrictandZonal> DLRepository;
        private readonly IReadOnlyRepository<TblAdminPanelUser> adminPnlUserRepository;
        private readonly IReadOnlyRepository<TblGrievanceForwarding> forwardingGrievanceRepository;

        public GrievanceFacade(IReadOnlyRepository<TblGrievance> repository,
            IRepository<TblGrievance> wRepository,
        IReadOnlyRepository<TblUser> userRepository,
            IReadOnlyRepository<TblDistrict> distRepository,
            IReadOnlyRepository<TblBlock> blockRepository,
            IReadOnlyRepository<TblProject> projectRepository,
            IReadOnlyRepository<TblVillage> villageRepository,
            IReadOnlyRepository<SystemIntegrator> sIRepository,
            IReadOnlyRepository<TblSite> siteRepository,
            IReadOnlyRepository<TblDistrictandZonal> dLRepository,
            IReadOnlyRepository<TblAdminPanelUser> adminPnlUserRepository,
            IReadOnlyRepository<TblGrievanceForwarding> forwardingGrievanceRepository) : base(repository)
        {
            this.repository = repository;
            this.wRepository = wRepository;
            this.userRepository = userRepository;
            this.distRepository = distRepository;
            this.blockRepository = blockRepository;
            this.projectRepository = projectRepository;
            this.villageRepository = villageRepository;
            this.villageRepository = villageRepository;
            this.sIRepository = sIRepository;
            this.siteRepository = siteRepository;
            DLRepository = dLRepository;
            this.adminPnlUserRepository = adminPnlUserRepository;
            this.forwardingGrievanceRepository = forwardingGrievanceRepository;
        }
        public List<VwGrievanceListModel> listModels(long DistrictId, long BlockId)
        {
            List<TblGrievance> grievances = new List<TblGrievance>();
            if (DistrictId != 0 && BlockId == 0)
            {
                grievances = repository.ListAll(d => d.DistrictId == DistrictId);
            }
            else if (BlockId != 0)
            {
                grievances = repository.ListAll(d => d.BlockId == BlockId);
            }
            else
            {
                grievances = repository.ListAll();
            }
            List<VwGrievanceListModel> Glist = new();
            foreach (var grievance in grievances)
            {
                var district = distRepository.Get(grievance.DistrictId ?? -1);
                var block = blockRepository.Get(grievance.BlockId ?? -1);
                var project = projectRepository.Get(grievance.ProjectId ?? -1);
                var user = userRepository.Get(grievance.AssignedTo ?? -1);

                var model = new VwGrievanceListModel
                {
                    Id = grievance.Id,
                    DistrictName = district?.DistrictName ?? "Unknown District",
                    BlockName = block?.BlockName ?? "Unknown Block",
                    ProjectName = project?.ProjectName ?? "Unknown Project",
                    AssignTo = user?.UserName ?? "Unassigned",
                    FaultRemark = grievance.FaultRemark,
                    GrievanceStatus = grievance.GrievanceStatus,
                    IsActive = grievance.IsActive
                };

                Glist.Add(model);
            }

            return Glist;
        }

        public List<VwGrievanceListModel> GetGrievanceList(long DistrictId, long BlockId, long VillageId, long SIId, long UserId, long WorkingStatus, long filterStatus, DateTime startDate, DateTime endDate)
        {
            // Get the list of districts based on the user
            var districtList = GetAdminPanelDistrictList(UserId);
            var districtIds = districtList.Select(dl => dl.Id).ToList();

            // Fetch the filtered grievances
            var grievances = FilterGrievances(DistrictId, BlockId, VillageId, WorkingStatus, districtIds, filterStatus, startDate, endDate, SIId);

            // Convert grievances to the model list
            List<VwGrievanceListModel> Glist = new();
            foreach (var grievance in grievances)
            {
                var district = distRepository.Get(grievance.DistrictId ?? -1);
                var block = blockRepository.Get(grievance.BlockId ?? -1);
                var project = projectRepository.Get(grievance.ProjectId ?? -1);
                var user = userRepository.Get(grievance.AssignedTo ?? -1);

                string GrievanceStatus = "";
                if (grievance.IsForwardedToHO == true && grievance.IsRejectedByHO == false && grievance.IsRevertedByHO == false && grievance.GrievanceStatus != "Closed")
                {
                    GrievanceStatus = "Forwarded to Head Office";
                }
                else if (grievance.IsForwardedToHO == true && grievance.IsRejectedByHO == true && grievance.IsRevertedByHO == false && grievance.GrievanceStatus != "Closed")
                {
                    GrievanceStatus = "Rejected By Head Office";
                }
                else if (grievance.IsForwardedToHO == true && grievance.IsRejectedByHO == false && grievance.IsRevertedByHO == true && grievance.GrievanceStatus != "Closed")
                {
                    GrievanceStatus = "Reverted By Head Office";
                }
                else if (grievance.IsForwardedToZO == true && grievance.IsRejectedByZO == false && grievance.IsRevertedByZO == false && grievance.GrievanceStatus != "Closed")
                {
                    GrievanceStatus = "Forwarded to Zonal Office";
                }
                else if (grievance.IsForwardedToZO == true && grievance.IsRejectedByZO == true && grievance.IsRevertedByZO == false && grievance.GrievanceStatus != "Closed")
                {
                    GrievanceStatus = "Rejected By Zonal Office";
                }
                else if (grievance.IsForwardedToZO == true && grievance.IsRejectedByZO == false && grievance.IsRevertedByZO == true && grievance.GrievanceStatus != "Closed")
                {
                    GrievanceStatus = "Reverted By Zonal Office";
                }
                else
                {
                    GrievanceStatus = grievance.GrievanceStatus;
                }

                var model = new VwGrievanceListModel
                {
                    Id = grievance.Id,
                    DistrictName = district?.DistrictName ?? "Unknown District",
                    BlockName = block?.BlockName ?? "Unknown Block",
                    ProjectName = project?.ProjectName ?? "Unknown Project",
                    AssignTo = user?.UserName ?? "Unassigned",
                    FaultRemark = grievance.FaultRemark,
                    GrievanceStatus = GrievanceStatus,
                    IsActive = grievance.IsActive,
                    EntryType = grievance.IsManualGrievance == true ? "Call Center" : "Saur Samadhan"
                };

                Glist.Add(model);
            }
            return Glist.OrderByDescending(x => x.Id).ToList();
        }

        private List<TblGrievance> FilterGrievances(long DistrictId, long BlockId, long VillageId, long WorkingStatus, List<long> districtIds, long filterStatus, DateTime startDate, DateTime endDate,long SIId)
        {

            string GrievanceStatus = WorkingStatus switch
            {
                1 => "Open",
                2 => "InProgress",
                3 => "Verified",
                4 => "Closed",
                _ => string.Empty
            };

            // Apply filters
            if (filterStatus == 1)
            {
                return repository.ListAll(d =>
                    (SIId == 0 || d.SIId == SIId) &&
                    (
                        (DistrictId == 0 && districtIds.Contains((long)d.DistrictId)) ||
                        (DistrictId != 0 && d.DistrictId == DistrictId)
                    ) &&
                    (BlockId == 0 || d.BlockId == BlockId) &&
                    (VillageId == 0 || d.VillageId == VillageId) &&
                    (string.IsNullOrEmpty(GrievanceStatus) || d.GrievanceStatus == GrievanceStatus) &&
                    (d.CreatedOn.Value.Date >= startDate.Date && d.CreatedOn.Value.Date <= endDate.Date) &&
                    d.IsDeleted == false
                );
            }
            else
            {
                return repository.ListAll(d =>
                    (SIId == 0 || d.SIId == SIId) &&
                    (
                        (DistrictId == 0 && districtIds.Contains((long)d.DistrictId)) ||
                        (DistrictId != 0 && d.DistrictId == DistrictId)
                    ) &&
                    (DistrictId == 0 || d.DistrictId == DistrictId) &&
                    (BlockId == 0 || d.BlockId == BlockId) &&
                    (VillageId == 0 || d.VillageId == VillageId) &&
                    (string.IsNullOrEmpty(GrievanceStatus) || d.GrievanceStatus == GrievanceStatus) &&
                    d.IsDeleted == false
                );

            }

            return new List<TblGrievance>();
        }

        public List<GrievanceGlanceCountModel> GetGrievanceGlanceCount()
        {
            List<TblGrievance> grievances = repository.ListAll(d => d.IsDeleted == false);

            var groupedGrievances = grievances.GroupBy(g => g.DistrictId);

            List<GrievanceGlanceCountModel> Glist = new();

            int serialNo = 1;

            foreach (var group in groupedGrievances)
            {
                int totalGrievances = group.Count();

                int resolvedGrievances = group.Count(g => g.GrievanceStatus == "Closed");

                int pendingLessThan30 = group.Count(g => g.GrievanceStatus != "Closed" && g.CreatedOn.HasValue && (DateTime.Now - g.CreatedOn.Value).Days < 30);

                int pendingMoreThan30 = group.Count(g => g.GrievanceStatus != "Closed" && g.CreatedOn.HasValue && (DateTime.Now - g.CreatedOn.Value).Days >= 30);

                int totalPending = pendingLessThan30 + pendingMoreThan30;
                //int PendingDOLessThan30 = group.Count(g => g.GrievanceStatus != "Closed" && g.CreatedOn.HasValue && (DateTime.Now - g.CreatedOn.Value).Days < 30 && g.IsForwarded == false);
                //int PendingHOLessThan30 = group.Count(g => g.GrievanceStatus != "Closed" && g.CreatedOn.HasValue && (DateTime.Now - g.CreatedOn.Value).Days < 30 && g.IsForwarded == false);
                //int PendingDOMoreThan30 = group.Count(g => g.GrievanceStatus != "Closed" && g.CreatedOn.HasValue && (DateTime.Now - g.CreatedOn.Value).Days > 30 && g.IsForwarded == false);
                //int PendingHOMoreThan30 = group.Count(g => g.GrievanceStatus != "Closed" && g.CreatedOn.HasValue && (DateTime.Now - g.CreatedOn.Value).Days > 30 && g.IsForwarded == false);

                int PendingDOLessThan30 = group.Count(g =>
                    g.GrievanceStatus != "Closed" &&
                    g.CreatedOn.HasValue &&
                    (DateTime.Now - g.CreatedOn.Value).Days <= 30 &&
                    (
                        g.IsForwardedToZO == false ||
                        (g.IsForwardedToZO == true && (g.IsRevertedByZO == true || g.IsRejectedByZO == true)) ||
                        (g.IsForwardedToHO == true && (g.IsRevertedByHO == true || g.IsRejectedByHO == true))
                    )
                );


                int PendingZOLessThan30 = group.Count(g =>
                    g.GrievanceStatus != "Closed" &&
                    g.CreatedOn.HasValue &&
                    (DateTime.Now - g.CreatedOn.Value).Days <= 30 &&
                    g.IsForwardedToZO == true &&
                    g.IsRevertedByZO == false &&
                    g.IsRejectedByZO == false &&
                    g.IsForwardedToHO == false &&
                    g.IsRejectedByHO == false &&
                    g.IsRevertedByHO == false
                );


                int PendingHOLessThan30 = group.Count(g =>
                    g.GrievanceStatus != "Closed" &&
                    g.CreatedOn.HasValue &&
                    (DateTime.Now - g.CreatedOn.Value).Days <= 30 &&
                    !(g.IsForwardedToHO == false || (g.IsForwardedToHO == true && (g.IsRevertedByHO == true || g.IsRejectedByHO == true))) // Means it's at HO Level
                );

                int PendingZOMoreThan30 = group.Count(g =>
                    g.GrievanceStatus != "Closed" &&
                    g.CreatedOn.HasValue &&
                    (DateTime.Now - g.CreatedOn.Value).Days > 30 &&
                    g.IsForwardedToZO == true &&
                    g.IsRevertedByZO == false &&
                    g.IsRejectedByZO == false &&
                    g.IsForwardedToHO == false &&
                    g.IsRejectedByHO == false &&
                    g.IsRevertedByHO == false
                );

                int PendingDOMoreThan30 = group.Count(g =>
                    g.GrievanceStatus != "Closed" &&
                    g.CreatedOn.HasValue &&
                    (DateTime.Now - g.CreatedOn.Value).Days > 30 &&
                    (
                        g.IsForwardedToZO == false ||
                        (g.IsForwardedToZO == true && (g.IsRevertedByZO == true || g.IsRejectedByZO == true)) ||
                        (g.IsForwardedToHO == true && (g.IsRevertedByHO == true || g.IsRejectedByHO == true))
                    )
                );

                int PendingHOMoreThan30 = group.Count(g =>
                    g.GrievanceStatus != "Closed" &&
                    g.CreatedOn.HasValue &&
                    (DateTime.Now - g.CreatedOn.Value).Days > 30 &&
                    !(g.IsForwardedToHO == false || (g.IsForwardedToHO == true && (g.IsRevertedByHO == true || g.IsRejectedByHO == true))) // Means it's at HO Level
                );

                var districtId = group.Key ?? -1;

                var district = distRepository.Get(districtId);

                Glist.Add(new GrievanceGlanceCountModel
                {
                    SerialNo = serialNo++,
                    DistrictId = districtId,
                    DistrictName = district?.DistrictName ?? "Unknown", // Handle potential null district
                    TotalGrievances = totalGrievances,
                    ResolvedGrievances = resolvedGrievances,
                    PendingLessThan30Days = pendingLessThan30,
                    PendingMoreThan30Days = pendingMoreThan30,
                    PendingDOLessThan30Days = PendingDOLessThan30,
                    PendingZOLessThan30Days = PendingZOLessThan30,
                    PendingHOLessThan30Days = PendingHOLessThan30,
                    PendingDOMoreThan30Days = PendingDOMoreThan30,
                    PendingZOMoreThan30Days = PendingZOMoreThan30,
                    PendingHOMoreThan30Days = PendingHOMoreThan30,
                    TotalPendingGrievances = totalPending
                });
            }

            return Glist;
        }

        public List<AreaBasedGrievanceCountModel> GetGrievanceGlanceByDistrict(long DistrictId)
        {
            // Filter grievances by DistrictId
            var grievances = repository.ListAll().Where(g => g.DistrictId == DistrictId && g.IsDeleted == false).ToList();

            // Calculate required counts
            int totalGrievances = grievances.Count;
            int resolvedGrievances = grievances.Count(g => g.GrievanceStatus == "Closed");
            int pendingLessThan30 = grievances.Count(g => g.GrievanceStatus != "Closed" && g.CreatedOn.HasValue && (DateTime.Now - g.CreatedOn.Value).Days < 30);
            int pendingMoreThan30 = grievances.Count(g => g.GrievanceStatus != "Closed" && g.CreatedOn.HasValue && (DateTime.Now - g.CreatedOn.Value).Days >= 30);
            int totalPending = pendingLessThan30 + pendingMoreThan30;

            // Create a list of Attribute-Count pairs
            var result = new List<AreaBasedGrievanceCountModel>
            {
                new AreaBasedGrievanceCountModel {Id=1,AreaName = "कुल प्राप्त शिकायत ", GrievanceCount = totalGrievances },
                new AreaBasedGrievanceCountModel {Id=2,AreaName = "निराकृत शिकायत ", GrievanceCount = resolvedGrievances },
                new AreaBasedGrievanceCountModel {Id=3,AreaName = "30 दिन से कम अवधि की शिकायतें ", GrievanceCount = pendingLessThan30 },
                new AreaBasedGrievanceCountModel {Id=4,AreaName = "30 दिन से अधिक अवधि की शिकायतें ", GrievanceCount = pendingMoreThan30 },
                new AreaBasedGrievanceCountModel {Id=5,AreaName = "कुल लंबित शिकायत ", GrievanceCount = totalPending }
            };

            return result;
        }


        public List<GrievanceGlanceListModel> GetDistrictWiseGlanceList(long DistrictId, long TotalComplaint, long ResolvedComplaint,
            long ComplaintLess30Days, long PendingDOLessThan30Days, long PendingZOLessThan30Days, long PendingHOLessThan30Days,
            long ComplaintMore30Days, long PendingDOMoreThan30Days, long PendingZOMoreThan30Days, long PendingHOMoreThan30Days, long TotalPendingComplaint)
        {
            List<TblGrievance> grievances = new();
            string SiteName = "";
            var dateThreshold = DateTime.Now.AddDays(-30);
            if (DistrictId != 0 && TotalComplaint != 0)
            {
                grievances = repository.ListAll(d => d.DistrictId == DistrictId && d.IsDeleted==false).ToList();
            }
            else if (DistrictId != 0 && ResolvedComplaint != 0)
            {
                grievances = repository.ListAll(d => d.DistrictId == DistrictId && d.GrievanceStatus == "Closed" && d.IsDeleted == false).ToList();
            }
            else if (DistrictId != 0 && ComplaintLess30Days != 0)
            {
                grievances = repository.ListAll(d => d.DistrictId == DistrictId && d.CreatedOn >= dateThreshold && d.GrievanceStatus != "Closed" && d.IsDeleted == false).ToList();
            }
            else if (DistrictId != 0 && PendingDOLessThan30Days != 0)
            {
                grievances = repository.ListAll(d =>
                    d.DistrictId == DistrictId &&
                    d.CreatedOn >= dateThreshold &&
                    d.IsDeleted == false &&
                    d.GrievanceStatus != "Closed" &&
                    (
                        !d.IsForwardedToZO.Value ||
                        (d.IsForwardedToZO.Value && (d.IsRevertedByZO.Value || d.IsRejectedByZO.Value)) ||
                        (d.IsForwardedToHO.Value && (d.IsRevertedByHO.Value || d.IsRejectedByHO.Value))
                    )
                ).ToList();
            }
            else if (DistrictId != 0 && PendingZOLessThan30Days != 0)
            {
                grievances = repository.ListAll(d =>
                    d.DistrictId == DistrictId &&
                    d.CreatedOn >= dateThreshold &&
                    d.IsDeleted == false &&
                    d.GrievanceStatus != "Closed" &&
                    (
                        // Complaint is in ZO's plate:
                        d.IsForwardedToZO.Value == true &&
                        d.IsRejectedByZO.Value == false &&
                        d.IsRevertedByZO.Value == false &&
                        d.IsForwardedToHO.Value == false
                    )
                ).ToList();
            }

            else if (DistrictId != 0 && PendingHOLessThan30Days != 0)
            {
                grievances = repository.ListAll(d =>
                    d.DistrictId == DistrictId &&
                    d.CreatedOn >= dateThreshold &&
                    d.IsDeleted == false &&
                    d.GrievanceStatus != "Closed" &&
                    (d.IsForwardedToHO ?? false) &&
                    !(d.IsRevertedByHO ?? false) &&
                    !(d.IsRejectedByHO ?? false))
                    .ToList();

            }
            else if (DistrictId != 0 && ComplaintMore30Days != 0)
            {
                grievances = repository.ListAll(d => d.DistrictId == DistrictId && d.CreatedOn <= dateThreshold && d.GrievanceStatus != "Closed" && d.IsDeleted == false).ToList();
            }
            else if (DistrictId != 0 && PendingDOMoreThan30Days != 0)
            {
                grievances = repository.ListAll(d =>
                    d.DistrictId == DistrictId &&
                    d.CreatedOn < dateThreshold &&
                    d.IsDeleted == false &&
                    d.GrievanceStatus != "Closed" &&
                    (
                        !d.IsForwardedToZO.Value ||
                        (d.IsForwardedToZO.Value && (d.IsRevertedByZO.Value || d.IsRejectedByZO.Value)) ||
                        (d.IsForwardedToHO.Value && (d.IsRevertedByHO.Value || d.IsRejectedByHO.Value))
                    )
                ).ToList();
            }
            else if (DistrictId != 0 && PendingZOMoreThan30Days != 0)
            {
                grievances = repository.ListAll(d =>
                    d.DistrictId == DistrictId &&
                    d.CreatedOn < dateThreshold &&
                    d.IsDeleted == false &&
                    d.GrievanceStatus != "Closed" &&
                    (
                        // Complaint is in ZO's plate:
                        d.IsForwardedToZO.Value == true &&
                        d.IsRejectedByZO.Value == false &&
                        d.IsRevertedByZO.Value == false &&
                        d.IsForwardedToHO.Value == false
                    )
                ).ToList();

            }
            else if (DistrictId != 0 && PendingHOMoreThan30Days != 0)
            {
                grievances = repository.ListAll(d =>
                    d.DistrictId == DistrictId &&
                    d.IsDeleted == false &&
                    d.CreatedOn < dateThreshold &&
                    d.GrievanceStatus != "Closed" &&
                    (d.IsForwardedToHO ?? false) &&
                    !(d.IsRevertedByHO ?? false) &&
                    !(d.IsRejectedByHO ?? false))
                    .ToList();

            }
            else if (DistrictId != 0 && TotalPendingComplaint != 0)
            {
                grievances = repository.ListAll(d => d.DistrictId == DistrictId && d.GrievanceStatus != "Closed" && d.IsDeleted == false).ToList();
            }
            else
            {
                grievances = repository.ListAll(d=>d.IsDeleted == false).ToList();
            }

            List<GrievanceGlanceListModel> Glist = new();

            int serialNo = 1;
            if (grievances.Count > 0)
            {
                foreach (var item in grievances)
                {
                    var district = distRepository.Get(item.DistrictId ?? -1);
                    var block = blockRepository.Get(item.BlockId ?? -1);
                    var village = villageRepository.Get(item.VillageId ?? -1);
                    if (item.SiteId == 0)
                    {
                        SiteName = item.SSYSite;
                    }
                    else
                    {
                        var site = siteRepository.Get(item.SiteId ?? -1);
                        SiteName = site.SiteName;
                    }

                    var project = projectRepository.Get(item.ProjectId ?? -1);
                    Glist.Add(new GrievanceGlanceListModel
                    {
                        SerialNo = serialNo++,
                        Id = item.Id,
                        DistrictName = district?.DistrictName ?? "Unknown",
                        BlockName = block?.BlockName ?? "Unknown",
                        VillageName = village?.VillageName ?? "Unknown",
                        SiteName = SiteName ?? "Unknown",
                        ProjectName = project?.ProjectName ?? "Unknown",
                        MobileNumber = (string)item.MobileNumber,
                        FaultyRemark = item.FaultRemark,

                    });
                }
            }

            return Glist;
        }

        public List<GrievanceGlanceListModel> GetDistrictWiseGlanceListMobile(long DistrictId, long TotalComplaint, long ResolvedComplaint,
            long ComplaintLess30Days, long ComplaintMore30Days, long TotalPendingComplaint)
        {
            List<TblGrievance> grievances = new();
            string SiteName = "";
            var dateThreshold = DateTime.Now.AddDays(-30);
            if (DistrictId != 0 && TotalComplaint != 0)
            {
                grievances = repository.ListAll(d => d.DistrictId == DistrictId && d.IsDeleted==false).ToList();
            }
            else if (DistrictId != 0 && ResolvedComplaint != 0)
            {
                grievances = repository.ListAll(d => d.DistrictId == DistrictId && d.GrievanceStatus == "Closed" && d.IsDeleted == false).ToList();
            }
            else if (DistrictId != 0 && ComplaintLess30Days != 0)
            {
                grievances = repository.ListAll(d => d.DistrictId == DistrictId && d.CreatedOn >= dateThreshold && d.GrievanceStatus != "Closed" && d.IsDeleted == false).ToList();
            }

            else if (DistrictId != 0 && ComplaintMore30Days != 0)
            {
                grievances = repository.ListAll(d => d.DistrictId == DistrictId && d.CreatedOn <= dateThreshold && d.GrievanceStatus != "Closed" && d.IsDeleted == false).ToList();
            }
            else if (DistrictId != 0 && TotalPendingComplaint != 0)
            {
                grievances = repository.ListAll(d => d.DistrictId == DistrictId && d.GrievanceStatus != "Closed" && d.IsDeleted == false).ToList();
            }
            else
            {
                grievances = repository.ListAll(d => d.IsDeleted == false).ToList();
            }

            List<GrievanceGlanceListModel> Glist = new();

            int serialNo = 1;
            if (grievances.Count > 0)
            {
                foreach (var item in grievances)
                {
                    var district = distRepository.Get(item.DistrictId ?? -1);
                    var block = blockRepository.Get(item.BlockId ?? -1);
                    var village = villageRepository.Get(item.VillageId ?? -1);
                    if (item.SiteId == 0)
                    {
                        SiteName = item.SSYSite;
                    }
                    else
                    {
                        var site = siteRepository.Get(item.SiteId ?? -1);
                        SiteName = site.SiteName;
                    }

                    var project = projectRepository.Get(item.ProjectId ?? -1);
                    Glist.Add(new GrievanceGlanceListModel
                    {
                        SerialNo = serialNo++,
                        Id = item.Id,
                        DistrictName = district?.DistrictName ?? "Unknown",
                        BlockName = block?.BlockName ?? "Unknown",
                        VillageName = village?.VillageName ?? "Unknown",
                        SiteName = SiteName ?? "Unknown",
                        ProjectName = project?.ProjectName ?? "Unknown",
                        MobileNumber = (string)item.MobileNumber,
                        FaultyRemark = item.FaultRemark,

                    });
                }
            }

            return Glist;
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

        public VwGrievanceModel GrievanceDetailByid(long Id)
        {
            var Grievances = repository.Get(Id);

            if (Grievances == null)
            {
                return new VwGrievanceModel();
            }

            if (Grievances != null)
            {
                // Define the base directory inside the "ImageFolder"
                string baseDirectory = Path.Combine("ImageFolder", "GrievanceImages");

                // Load the images from the respective subfolders and populate the grievance object
                LoadByteColumnsFromSubfolders(Grievances, baseDirectory);
            }

            VwGrievanceModel model = new VwGrievanceModel();
            var village = villageRepository.Get(Grievances.VillageId ?? -1);
            var district = distRepository.Get(Grievances.DistrictId ?? -1);
            var block = blockRepository.Get(Grievances.BlockId ?? -1);
            var project = projectRepository.Get(Grievances.ProjectId ?? -1);
            var user = userRepository.Get(Grievances.AssignedTo ?? -1);
            var SI = sIRepository.Get(Grievances.SIId ?? -1);
            var site = siteRepository.Get(Grievances.SiteId ?? -1);

            model.Id = Grievances.Id;
            model.DistrictId = (long)Grievances.DistrictId;
            model.BlockId = (long)Grievances.BlockId;
            model.VillageId = (long)Grievances.VillageId;
            model.SiteId = (long)Grievances.SiteId;
            model.DistrictName = district?.DistrictName ?? "Unknown District";
            model.BlockName = block?.BlockName ?? "Unknown Block";
            model.VillageName = village?.VillageName ?? "Unknown Village";
            model.Region = Grievances.Region;
            model.Area = Grievances.Area;
            if (Grievances.SiteId == 0)
            {
                model.SiteName = Grievances.SSYSite;
            }
            else
            {
                model.SiteName = site?.SiteName ?? "Unknown Site";
            }
            model.ProjectName = project?.ProjectName ?? "Unknown Project";
            model.FaultRemark = Grievances.FaultRemark;
            model.FaultImage = Grievances.FaultImage;
            model.FaultImageGeoTag = Grievances.FaultImageGeoTag;
            model.FaultImageType = Grievances.FaultImageType;
            model.MobileNumber = Grievances.MobileNumber;
            model.CreatedOn = Grievances.CreatedOn?.ToString("dd/MM/yyyy");
            model.GrievanceStatus = Grievances.GrievanceStatus;
            model.Severity = Grievances.Severity;
            model.SIName = SI?.SIName ?? "Unknown SI";
            model.AssignTo = user?.UserName ?? "Unknown User";
            model.AdminComment = Grievances.AdminComment;
            model.OpenDate = Grievances.OpenDate?.ToString("dd/MM/yyyy");
            model.MobilePhoto = Grievances.MobilePhoto;
            model.MobilePhotoGeoTag = Grievances.MobilePhotoGeoTag;
            model.MobilePhotoType = Grievances.MobilePhotoType;
            model.VerifyComment = Grievances.VerifyComment;
            model.VerifyDate = Grievances.VerifyDate?.ToString("dd/MM/yyyy");
            model.CertificatePhoto = Grievances.CertificatePhoto;
            model.CloseDate = Grievances.CloseDate?.ToString("dd/MM/yyyy");
            model.IsActive = Grievances.IsActive;
            model.ImageBeforeRectification = Grievances.ImageBeforeRectification;

            model.FaultImageBase64 = model.FaultImage != null ? Convert.ToBase64String(model.FaultImage) : null;
            model.MobilePhotoBase64 = model.MobilePhoto != null ? Convert.ToBase64String(model.MobilePhoto) : null;

            model.CertificatePhotoBase64 = model.CertificatePhoto != null ? Convert.ToBase64String(model.CertificatePhoto) : null;
            model.ImageBeforeRectificationBase64 = model.ImageBeforeRectification != null ? Convert.ToBase64String(model.ImageBeforeRectification) : null;
            model.ComplaintVerificationDate = Grievances.ComplaintVerificationDate?.ToString("dd/MM/yyyy");
            model.FaultImage = null;
            model.MobilePhoto = null;
            model.CertificatePhoto = null;
            model.ImageBeforeRectification = null;

            model.IsSystemWorking = Grievances.IsSystemWorking.HasValue && Grievances.IsSystemWorking.Value ? "कार्यशील" : "अकार्यशील";
            model.NotWorkingStatus = Grievances.NotWorkingStatus;
            model.DaysForResolve = (long)Grievances.DaysForResolve;
            model.IsClosedByDO = (bool)Grievances.IsClosedByDO;
            model.DORemark = Grievances.DORemark;
            model.IsClosedByZO = (bool)Grievances.IsClosedByZO;
            model.ZORemark = Grievances.ZORemark;
            model.IsClosedByHO = (bool)Grievances.IsClosedByHO;
            model.HORemark = Grievances.HORemark;
            model.IsAssign = (bool)Grievances.IsAssign;
            model.ApplicantName = Grievances.ApplicantName;
            model.SIWorkingStatus = Grievances.SiWorkingStatus.HasValue && Grievances.SiWorkingStatus.Value ? "कार्य पूर्ण हो चूका है" : "कार्य जारी है";
            model.RemarkDuringInspection = Grievances.RemarkDuringInspection;
            model.IsForwardedToHO = (bool)Grievances.IsForwardedToHO;
            model.IsRejectedByHO = (bool)Grievances.IsRejectedByHO;
            model.IsRevertedByHO = (bool)Grievances.IsRevertedByHO;
            model.IsAcceptedByHO = (bool)Grievances.IsAcceptedByHO;
            model.IsForwardedToZO = (bool)Grievances.IsForwardedToZO;
            model.IsRejectedByZO = (bool)Grievances.IsRejectedByZO;
            model.IsRevertedByZO = (bool)Grievances.IsRevertedByZO;
            model.IsAcceptedByZO = (bool)Grievances.IsAcceptedByZO;
            model.DIClosingDate = Grievances.DIClosingDate?.ToString("dd/MM/yyyy");
            model.ZOClosingDate = Grievances.ZOClosingDate?.ToString("dd/MM/yyyy");
            model.HOClosingDate = Grievances.HOClosingDate?.ToString("dd/MM/yyyy");

            return model;
        }

        public VwGrievanceMobileModel GrievanceDetailByIdMobile(long Id)
        {
            var Grievances = repository.Get(Id);

            if (Grievances != null)
            {
                // Define the base directory inside the "ImageFolder"
                string baseDirectory = Path.Combine("ImageFolder", "GrievanceImages");

                // Load the images from the respective subfolders and populate the grievance object
                LoadByteColumnsFromSubfolders(Grievances, baseDirectory);
            }

            VwGrievanceMobileModel model = new VwGrievanceMobileModel();
            var village = villageRepository.Get(Grievances.VillageId ?? -1);
            var district = distRepository.Get(Grievances.DistrictId ?? -1);
            var block = blockRepository.Get(Grievances.BlockId ?? -1);
            var project = projectRepository.Get(Grievances.ProjectId ?? -1);
            var user = userRepository.Get(Grievances.AssignedTo ?? -1);
            var SI = sIRepository.Get(Grievances.SIId ?? -1);
            var site = siteRepository.Get(Grievances.SiteId ?? -1);

            model.Id = Grievances.Id;
            model.DistrictId = (long)Grievances.DistrictId;
            model.BlockId = (long)Grievances.BlockId;
            model.DistrictName = district?.DistrictName ?? "Unknown District";
            model.BlockName = block?.BlockName ?? "Unknown Block";
            model.VillageName = village?.VillageName ?? "Unknown Village";
            model.Region = Grievances.Region;
            model.Area = Grievances.Area;
            if (Grievances.SiteId == 0)
            {
                model.SiteName = Grievances.SSYSite;
            }
            else
            {
                model.SiteName = site?.SiteName ?? "Unknown Site";
            }
            model.ProjectName = project?.ProjectName ?? "Unknown Project";
            model.FaultRemark = Grievances.FaultRemark;
            model.FaultImage = Grievances.FaultImage;
            model.FaultImageGeoTag = Grievances.FaultImageGeoTag;
            model.MobileNumber = Grievances.MobileNumber;
            model.CreatedOn = Grievances.CreatedOn;
            model.GrievanceStatus = Grievances.GrievanceStatus;
            model.Severity = Grievances.Severity;
            model.SIName = SI?.SIName ?? "Unknown SI";
            model.AssignTo = user?.UserName ?? "Unknown User";
            model.AdminComment = Grievances.AdminComment;
            model.OpenDate = Grievances.OpenDate;
            model.MobilePhoto = Grievances.MobilePhoto;
            model.MobilePhotoGeoTag = Grievances.MobilePhotoGeoTag;
            model.VerifyComment = Grievances.VerifyComment;
            model.VerifyDate = Grievances.VerifyDate;
            model.CertificatePhoto = Grievances.CertificatePhoto;
            model.CloseDate = Grievances.CloseDate;
            model.IsActive = Grievances.IsActive;
            model.IsSystemWorking = Grievances.IsSystemWorking.HasValue && Grievances.IsSystemWorking.Value ? "कार्यशील" : "अकार्यशील";
            model.NotWorkingStatus = Grievances.NotWorkingStatus;
            model.DaysForResolve = (long)Grievances.DaysForResolve;
            model.IsClosedByDO = (bool)Grievances.IsClosedByDO;
            model.DORemark = Grievances.DORemark;
            model.IsClosedByZO = (bool)Grievances.IsClosedByZO;
            model.ZORemark = Grievances.ZORemark;
            model.IsClosedByHO = (bool)Grievances.IsClosedByHO;
            model.HORemark = Grievances.HORemark;
            model.IsAssign = (bool)Grievances.IsAssign;
            model.ApplicantName = Grievances.ApplicantName;
            model.SIWorkingStatus = Grievances.SiWorkingStatus.HasValue && Grievances.SiWorkingStatus.Value ? "कार्य पूर्ण हो चूका है" : "कार्य जारी है";
            model.RemarkDuringInspection = Grievances.RemarkDuringInspection;

            return model;
        }
        public List<VwVillageWiseGrievanceModel> SiteWiseGrivence(long SiteId, long BlockId, string StatusName)
        {
            List<VwVillageWiseGrievanceModel> res = new();
            if (StatusName != null && StatusName.ToLower() == "total")
            {
                if (SiteId > 0)
                {
                    var grievanceData = repository.ListAll().Where(g => g.SiteId == SiteId && g.IsDeleted==false);
                    res = grievanceData.Select(d => new VwVillageWiseGrievanceModel { Id = d.Id, FaultRemark = d.FaultRemark }).ToList();
                }
                else
                {
                    var grievanceData = repository.ListAll(g => g.BlockId == BlockId && g.IsDeleted == false);
                    res = grievanceData.Select(d => new VwVillageWiseGrievanceModel { Id = d.Id, FaultRemark = d.FaultRemark }).ToList();
                }
            }
            else
            {
                if (SiteId > 0)
                {
                    var grievanceData = repository.ListAll().Where(g => g.SiteId == SiteId && g.IsDeleted == false && g.GrievanceStatus.ToLower() == StatusName.ToLower());
                    res = grievanceData.Select(d => new VwVillageWiseGrievanceModel { Id = d.Id, FaultRemark = d.FaultRemark }).ToList();
                }
                else
                {
                    var grievanceData = repository.ListAll(g => g.BlockId == BlockId && g.IsDeleted == false && g.GrievanceStatus.ToLower() == StatusName.ToLower());
                    res = grievanceData.Select(d => new VwVillageWiseGrievanceModel { Id = d.Id, FaultRemark = d.FaultRemark }).ToList();
                }
            }
            return res;
        }
        public List<VwTrackingGrievanceModel> TrackingGrievance1(long UserId)
        {
            List<VwTrackingGrievanceModel> res = new();
            var grievanceData = repository.ListAll(g => g.AssignedTo == UserId && g.GrievanceStatus == "inprogress");
            //var grievanceData = repository.ListAll(g => g.AssignedTo == UserId  && g.IsAssign == true);
            res = grievanceData.Select(d => new VwTrackingGrievanceModel { Id = d.Id, FaultRemark = d.FaultRemark }).ToList();
            return res;
        }

        public List<VwTrackingGrievanceModel> TrackingGrievance(long UserId)
        {
            List<VwTrackingGrievanceModel> res = new();

            // Fetch grievances assigned to the user and in "inprogress" status
            var grievanceData = repository.ListAll(g => g.AssignedTo == UserId && g.IsDeleted==false && g.GrievanceStatus == "InProgress");

            // Apply filtering
            res = grievanceData
                .Where(d =>
                    d.IsAssign == true && (
                        (d.IsForwardedToZO == true && (d.IsRejectedByZO == true || d.IsRevertedByZO == true)) ||
                        (d.IsForwardedToHO == true && (d.IsRejectedByHO == true || d.IsRevertedByHO == true)) ||
                        (d.IsForwardedToZO == false && d.IsRejectedByZO == false && d.IsRevertedByZO == false &&
                        d.IsForwardedToHO == false && d.IsRejectedByHO == false && d.IsRevertedByHO == false)
                    )
                )
                .Select(d => new VwTrackingGrievanceModel
                {
                    Id = d.Id,
                    FaultRemark = d.FaultRemark
                })
                .ToList();

            return res;
        }



        public GrievanceCountModel GetGrievanceCount(long UserId)
        {
            List<TblGrievance> grievanceData = new List<TblGrievance>();

            if (UserId == 0)
            {
                // If UserId is 0, fetch all grievances
                grievanceData = repository.ListAll();
            }
            else
            {
                // Fetch user details
                var user = userRepository.Get(UserId);

                if (user != null)
                {
                    if (user.ZonalId == 0)
                    {
                        grievanceData = repository.ListAll();
                    }
                    else if (user.ZonalId == -1)
                    {
                        grievanceData = repository.ListAll(d => d.DistrictId == user.DistrictId);
                    }
                    else
                    {
                        var zonalList = userRepository
                            .ListAll(d => d.MobileNumber == user.MobileNumber)
                            .Select(d => d.ZonalId)
                            .ToList();

                        var districtListbyZonalId = DLRepository
                            .ListAll(d => zonalList.Contains(d.ZonalId))
                            .Select(d => d.DistrictId)
                            .ToList();

                        grievanceData = repository.ListAll(d => districtListbyZonalId.Contains(d.DistrictId));
                    }
                }
            }

            // Prepare result model
            GrievanceCountModel result = new();

            var activeGrievances = grievanceData.Where(g => g.IsDeleted == false).ToList();

            result.TotalGrievanceCount = activeGrievances.Count;
            result.OpenGrievanceCount = activeGrievances.Count(g =>
                g.GrievanceStatus != null &&
                g.GrievanceStatus.Equals("Open", StringComparison.OrdinalIgnoreCase));

            result.InProgressGrievanceCount = activeGrievances.Count(g =>
                g.GrievanceStatus != null &&
                g.GrievanceStatus.Equals("InProgress", StringComparison.OrdinalIgnoreCase));

            result.VerifiedGrievanceCount = activeGrievances.Count(g =>
                g.GrievanceStatus != null &&
                g.GrievanceStatus.Equals("Verified", StringComparison.OrdinalIgnoreCase));

            result.ClosedGrievanceCount = activeGrievances.Count(g =>
                g.GrievanceStatus != null &&
                g.GrievanceStatus.Equals("Closed", StringComparison.OrdinalIgnoreCase));

            return result;
        }


        public GrievanceCountModel GetGrievanceCount(long UserId, DateTime startDate, DateTime endDate)
        {
            List<TblGrievance> grievanceData = new List<TblGrievance>();
            var user = userRepository.Get(UserId);
            if (user != null)
            {
                if (user.ZonalId == 0)
                {
                    grievanceData = repository.ListAll();
                }
                else if (user.ZonalId == -1)
                {
                    grievanceData = repository.ListAll(d => d.DistrictId == user.DistrictId);
                }
                else
                {
                    var zonalList = userRepository.ListAll(d => d.MobileNumber == user.MobileNumber).Select(d => d.ZonalId).ToList();
                    var districtListbyZonalId = DLRepository.ListAll(d => zonalList.Contains(d.ZonalId)).Select(d => d.DistrictId).ToList();
                    grievanceData = repository.ListAll(d => districtListbyZonalId.Contains(d.DistrictId));
                }

                // Filter the grievance data based on the date range
                grievanceData = grievanceData.Where(g => g.CreatedOn >= startDate && g.CreatedOn <= endDate).ToList();

                GrievanceCountModel result = new();
                result.TotalGrievanceCount = grievanceData.Count();
                result.OpenGrievanceCount = grievanceData.Where(g => g.GrievanceStatus.Equals("Open")).Count();
                result.InProgressGrievanceCount = grievanceData.Where(g => g.GrievanceStatus.Equals("InProgress")).Count();
                result.VerifiedGrievanceCount = grievanceData.Where(g => g.GrievanceStatus.Equals("Verified")).Count();
                result.ClosedGrievanceCount = grievanceData.Where(g => g.GrievanceStatus.Equals("Closed")).Count();
                return result;
            }
            else
            {
                GrievanceCountModel result = new();
                return result;
            }
        }
        public List<AreaBasedGrievanceCountModel> GetDistrictGrievance(string Status, long UserId)
        {
            List<AreaBasedGrievanceCountModel> result = new List<AreaBasedGrievanceCountModel>();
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
                //var grievanceData = repository.ListAll();
                var grievanceData = repository.ListAll(g => g.IsDeleted == false);

                if (Status.ToLower() == "total")
                {
                    result = districts.Select(d => new AreaBasedGrievanceCountModel { Id = d.Id, AreaName = d.DistrictName, GrievanceCount = grievanceData.Where(g => g.DistrictId == d.Id)?.Count() }).ToList();
                }
                else
                {
                    result = districts.Select(d => new AreaBasedGrievanceCountModel
                    {
                        Id = d.Id,
                        AreaName = d.DistrictName,
                        GrievanceCount = grievanceData
                        .Where(g => g.DistrictId == d.Id &&
                                    g.GrievanceStatus != null &&
                                    g.GrievanceStatus.Equals(Status, StringComparison.OrdinalIgnoreCase))
                        .Count()
                                    }).ToList();

                }
                return result;
            }
            else
            {
                return result;
            }
        }

        public List<GrievanceDateWiseListModel> GetDateWiseGrievanceList(long UserId, DateTime startDate, DateTime endDate)
        {
            List<GrievanceDateWiseListModel> grievanceData = new List<GrievanceDateWiseListModel>();
            var user = userRepository.Get(UserId);
            if (user != null)
            {
                List<TblGrievance> res = new List<TblGrievance>();
                if (user.ZonalId == 0)
                {
                    res = repository.ListAll(d => d.IsDeleted == false);
                }
                else if (user.ZonalId == -1)
                {
                    res = repository.ListAll(d => d.DistrictId == user.DistrictId && d.IsDeleted==false);
                }
                else
                {
                    var zonalList = userRepository.ListAll(d => d.MobileNumber == user.MobileNumber).Select(d => d.ZonalId).ToList();
                    var districtListbyZonalId = DLRepository.ListAll(d => zonalList.Contains(d.ZonalId)).Select(d => d.DistrictId).ToList();
                    res = repository.ListAll(d => districtListbyZonalId.Contains(d.DistrictId) && d.IsDeleted == false);
                }

                //var filteredData = res.Where(g => g.CreatedOn >= startDate && g.CreatedOn <= endDate).ToList();
                var filteredData = res
                        .Where(g => g.CreatedOn.HasValue &&
                                    g.CreatedOn.Value.Date >= startDate.Date &&
                                    g.CreatedOn.Value.Date <= endDate.Date)
                        .ToList();


                if (filteredData.Count > 0)
                {
                    string SiteName = "";
                    var Districts = distRepository.ListAll(a => res.Select(a => a.DistrictId).ToList().Contains(a.Id));
                    var Villages = villageRepository.ListAll(a => res.Select(a => a.VillageId).ToList().Contains(a.Id));
                    var Sites = siteRepository.ListAll(a => res.Select(a => a.SiteId).ToList().Contains(a.Id));
                    var Blocks = blockRepository.ListAll(a => res.Select(a => a.BlockId).ToList().Contains(a.Id));
                    var ProjectIds = res.Select(a => a.ProjectId).ToList();
                    var Projects = projectRepository.ListAll(a => ProjectIds.Contains(a.Id));
                    var assignedToIds = res.Select(a => a.AssignedTo).Distinct().ToList();


                    var usernames = userRepository.ListAll(a => assignedToIds.Contains(a.Id)).ToList();
                    int SerialNo = 1;
                    foreach (var item in filteredData)
                    {
                        int daysPassed = 1;
                        if (item.CreatedOn.HasValue)
                        {
                            daysPassed = (DateTime.Today - item.CreatedOn.Value).Days;
                        }
                        GrievanceDateWiseListModel data = new();
                        data.Id = item.Id;
                        data.SNo = SerialNo++;
                        data.DistrictName = Districts.Where(a => a.Id == item.DistrictId).FirstOrDefault().DistrictName;
                        data.ComplaintDate = (DateTime)item.CreatedOn;
                        data.ProjectName = Projects.Where(a => a.Id == item.ProjectId).FirstOrDefault().ProjectName;
                        data.VillageName = Villages.Where(v => v.Id == item.VillageId).FirstOrDefault().VillageName;
                        if (item.SiteId == 0)
                        {
                            data.SiteName = item.SSYSite;
                        }
                        else
                        {
                            data.SiteName = Sites.Where(v => v.Id == item.SiteId).FirstOrDefault().SiteName;
                        }

                        data.MobileNumber = item.MobileNumber;
                        data.GrievanceStatus = item.GrievanceStatus;
                        data.ApplicantNameandPlace = item.Area;
                        data.FaultRemark = item.FaultRemark;
                        data.BlockName = Blocks.Where(v => v.Id == item.BlockId).FirstOrDefault().BlockName;
                        data.AssignedTo = item.AssignedTo == 0 ? "Not Assigned" : (usernames.FirstOrDefault(a => a.Id == item.AssignedTo)?.UserName ?? "Not Assigned");

                        data.DayPassed = daysPassed;
                        grievanceData.Add(data);
                    }
                }
            }
            return grievanceData;
        }


        public static void SaveByteColumnsToSubfolders(Dictionary<string, byte[]> byteData, string baseDirectory, long grievanceId)
        {
            foreach (var item in byteData)
            {
                string fileExtension = (item.Key == "CertificatePhoto" || item.Key == "SIUploadPDF"
                    || item.Key == "DIForwardingDocument" || item.Key == "HORejectedDocument"
                    || item.Key == "HOReversionDocument" || item.Key == "ZORejectionDocument"
                    || item.Key == "ZOReversionDocument" || item.Key == "ZOForwardingDocument") ? ".pdf" : ".jpg";

                string subfolderPath = Path.Combine(baseDirectory, item.Key); // Define the subfolder path
                if (!Directory.Exists(subfolderPath))
                {
                    Directory.CreateDirectory(subfolderPath); // Ensure the directory exists
                }

                // Define the full file path with the correct extension
                string filePath = Path.Combine(subfolderPath, grievanceId + fileExtension);

                // Save the file
                File.WriteAllBytes(filePath, item.Value);
            }
        }

        // Method to save image to the respective subfolder with grievance ID as the file name
        public static void SaveImageIfExists(string subFolder, byte[] imageData, long grievanceId)
        {
            if (imageData != null && imageData.Length > 0)
            {
                string imagePath = Path.Combine(subFolder, grievanceId + ".jpg");

                // Save the image to the subfolder
                File.WriteAllBytes(imagePath, imageData);
            }
        }

        // Method to clear all byte[] properties dynamically
        public static void ClearByteProperties(TblGrievance grievance)
        {
            var byteProperties = typeof(TblGrievance).GetProperties()
                .Where(prop => prop.PropertyType == typeof(byte[]));

            foreach (var prop in byteProperties)
            {
                prop.SetValue(grievance, null);
            }
        }

        public static void ClearBytePropertiesGrievanceForwarding(TblGrievanceForwarding grievance)
        {
            var byteProperties = typeof(TblGrievanceForwarding).GetProperties()
                .Where(prop => prop.PropertyType == typeof(byte[]));

            foreach (var prop in byteProperties)
            {
                prop.SetValue(grievance, null);
            }
        }

        // Method to extract and store byte[] data temporarily
        public static Dictionary<string, byte[]> ExtractByteData(TblGrievance grievance)
        {
            var byteData = new Dictionary<string, byte[]>();

            var byteProperties = typeof(TblGrievance).GetProperties()
                .Where(prop => prop.PropertyType == typeof(byte[]));

            foreach (var prop in byteProperties)
            {
                var data = (byte[])prop.GetValue(grievance);
                if (data != null && data.Length > 0)
                {
                    byteData.Add(prop.Name, data);
                }
            }

            return byteData;
        }

        public static Dictionary<string, byte[]> ExtractByteDataGrievanceForwarding(TblGrievanceForwarding grievance)
        {
            var byteData = new Dictionary<string, byte[]>();

            var byteProperties = typeof(TblGrievanceForwarding).GetProperties()
                .Where(prop => prop.PropertyType == typeof(byte[]));

            foreach (var prop in byteProperties)
            {
                var data = (byte[])prop.GetValue(grievance);
                if (data != null && data.Length > 0)
                {
                    byteData.Add(prop.Name, data);
                }
            }

            return byteData;
        }

        // Method to load byte[] data from respective subfolders and populate the grievance object
        public static void LoadByteColumnsFromSubfolders(TblGrievance grievance, string baseDirectory)
        {
            var byteProperties = typeof(TblGrievance).GetProperties()
                .Where(prop => prop.PropertyType == typeof(byte[]));

            foreach (var prop in byteProperties)
            {
                try
                {
                    // Define subfolder path
                    string subfolderPath = Path.Combine(baseDirectory, prop.Name);

                    // Try loading .jpg or .pdf based on availability
                    string jpgPath = Path.Combine(subfolderPath, grievance.Id + ".jpg");
                    string pdfPath = Path.Combine(subfolderPath, grievance.Id + ".pdf");

                    if (File.Exists(jpgPath))
                    {
                        prop.SetValue(grievance, File.ReadAllBytes(jpgPath));
                    }
                    else if (File.Exists(pdfPath))
                    {
                        prop.SetValue(grievance, File.ReadAllBytes(pdfPath));
                    }
                    else
                    {
                        Console.WriteLine($"No file found for {prop.Name} in {subfolderPath}");
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error loading {prop.Name}: {ex.Message}");
                }
            }
        }

        public static void LoadForwardedGrievanceByteColumnsFromSubfolders(TblGrievanceForwarding grievance, string baseDirectory)
        {
            var byteProperties = typeof(TblGrievanceForwarding).GetProperties()
                .Where(prop => prop.PropertyType == typeof(byte[]));

            foreach (var prop in byteProperties)
            {
                try
                {
                    // Define subfolder path
                    string subfolderPath = Path.Combine(baseDirectory, prop.Name);

                    // Try loading .jpg or .pdf based on availability
                    string jpgPath = Path.Combine(subfolderPath, grievance.Id + ".jpg");
                    string pdfPath = Path.Combine(subfolderPath, grievance.Id + ".pdf");

                    if (File.Exists(jpgPath))
                    {
                        prop.SetValue(grievance, File.ReadAllBytes(jpgPath));
                    }
                    else if (File.Exists(pdfPath))
                    {
                        prop.SetValue(grievance, File.ReadAllBytes(pdfPath));
                    }
                    else
                    {
                        Console.WriteLine($"No file found for {prop.Name} in {subfolderPath}");
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error loading {prop.Name}: {ex.Message}");
                }
            }
        }


        public List<GrievanceListNotificationModel> GrievanceListNotification(long LoggedInUser)
        {
            List<TblGrievance> grievanceList = new();

            long SerialNo = 1;
            var districtList = GetAdminPanelDistrictList(LoggedInUser);
            var districtIds = districtList.Select(dl => dl.Id).ToList();

            grievanceList = repository.ListAll(d => d.GrievanceStatus == "Open"
                                && districtIds.Contains((long)d.DistrictId)
                                && d.CreatedOn.HasValue
                                && d.CreatedOn.Value.Date == DateTime.Today.Date);

            List<GrievanceListNotificationModel> List = new List<GrievanceListNotificationModel>();

            if (grievanceList.Count != 0)
            {
                var districts = distRepository.ListAll(a => grievanceList.Select(d => d.DistrictId).ToList().Contains(a.Id)).Select(p => new { p.Id, p.DistrictName }).ToList();
                var blocks = blockRepository.ListAll(a => grievanceList.Select(d => d.BlockId).ToList().Contains(a.Id)).Select(p => new { p.Id, p.BlockName }).ToList();


                foreach (var item in grievanceList)
                {
                    var DistrictName = districts.Where(a => a.Id == item.DistrictId).FirstOrDefault()?.DistrictName;
                    var BlockName = blocks.Where(a => a.Id == item.BlockId).FirstOrDefault()?.BlockName;

                    GrievanceListNotificationModel data = new GrievanceListNotificationModel();
                    data.SerialNo = SerialNo++;
                    data.Id = item.Id;
                    if (DistrictName != null)
                    {
                        data.DistrictName = DistrictName;
                    }
                    if (BlockName != null)
                    {
                        data.BlockName = BlockName;
                    }

                    data.ComplaintRemark = item.FaultRemark;
                    data.ComplaintDate = item.CreatedOn;

                    List.Add(data);
                }
            }

            return List;

        }

        public List<DownloadGrievanceListModel> DownloadGrievanceList(long DistrictId, long BlockId, long VillageId, long SIId, long UserId, long WorkingStatus, long filterStatus, DateTime startDate, DateTime endDate)
        {
            List<TblGrievance> grievances = new List<TblGrievance>();
            string SiteName = "";
            var districtList = GetAdminPanelDistrictList(UserId);
            var districtIds = districtList.Select(dl => dl.Id).ToList();

            grievances = FilterGrievances(DistrictId, BlockId, VillageId, WorkingStatus, districtIds, filterStatus, startDate, endDate, SIId);

            List<DownloadGrievanceListModel> Glist = new();
            foreach (var grievance in grievances)
            {
                var district = distRepository.Get(grievance.DistrictId ?? -1);
                var block = blockRepository.Get(grievance.BlockId ?? -1);
                var village = villageRepository.Get(grievance.VillageId ?? -1);
                var site = siteRepository.Get(grievance.SiteId ?? -1);
                var SystemIntegrator = sIRepository.Get(grievance.SIId ?? -1);
                var User = userRepository.Get(grievance.AssignedTo ?? -1);
                var forwardGrievance = forwardingGrievanceRepository.Get(x => x.GrievanceId == grievance.Id);
                var statusCode = forwardGrievance?.ForwardedGrievanceStatus;

                var forwardGrievanceStatus = statusCode switch
                {
                    "1" => "Forwarded to Head Office",
                    "2" => "Accepted By Head Office",
                    "3" => "Rejected By Head Office",
                    "4" => "Reverted By Head Office",
                    "5" => "Forwarded To Zonal Office",
                    "6" => "Accepted By Zonal Office",
                    "7" => "Reverted By Zonal Office",
                    "8" => "Rejected By Zonal Office",
                    "9" => "Forwarded By Zonal Office",
                    "10" => "Closed",
                    null => "Grievance is not forwarded Yet",
                    _ => "Unknown Status"
                };

                if (grievance.SiteId == 0)
                {
                    SiteName = grievance.SSYSite;
                }
                else
                {
                    SiteName = site.SiteName;
                }

                var project = projectRepository.Get(grievance.ProjectId ?? -1);
                var user = userRepository.Get(grievance.AssignedTo ?? -1);

                var model = new DownloadGrievanceListModel
                {
                    Id = grievance.Id,
                    Region = grievance?.Region,
                    DistrictName = district?.DistrictName ?? "Unknown District",
                    BlockName = block?.BlockName ?? "Unknown Block",
                    VillageName = village?.VillageName ?? "Unknown Village",
                    SiteName = SiteName ?? "Unknown Site",
                    ProjectName = project?.ProjectName ?? "Unknown Project",
                    UserName = User?.UserName ?? "Unknown User",
                    SIName = SystemIntegrator?.SIName ?? "Not Assigned to SI",
                    BeneficiaryName = grievance?.ApplicantName ?? "Unknown Name",
                    ComplaintPlace = grievance?.Area ?? "Unknown Area",
                    ComplaintDate = grievance?.CreatedOn?.ToString("dd/MM/yyyy") ?? "Unknown Date",
                    AssignTo = user?.UserName ?? "Not Assigned",
                    ComplaintDescription = grievance?.FaultRemark ?? "Not Present",
                    GrievanceStatus = grievance?.GrievanceStatus ?? "Not Present",
                    AdminComment = grievance?.AdminComment ?? "Not Present",
                    ApplicantMobNo = grievance?.MobileNumber ?? "Not Present",
                    FaultImageGeoTag = grievance?.FaultImageGeoTag ?? "Not Present",
                    IsActive = grievance?.IsActive ?? true,
                    RemarkDuringInspection = grievance?.RemarkDuringInspection ?? "Not Present",
                    VerifyComment = grievance?.VerifyComment ?? "Not Present",
                    OpenDate = grievance?.OpenDate?.ToString("dd/MM/yyyy") ?? "Not Verified Yet",
                    CloseDate = grievance?.CloseDate?.ToString("dd/MM/yyyy") ?? "Not Closed Yet",
                    CommissioningDate = site?.CommissioningDate?.ToString("dd/MM/yyyy") ?? "Not Present",
                    Severity = grievance?.Severity ?? "Not Present",
                    VerifyDate = grievance?.VerifyDate?.ToString("dd/MM/yyyy") ?? "Not Verified",
                    ComplaintMedium = grievance.IsManualGrievance == true ? "Call Center" : "Saur Samadhan",
                    GrievanceForwardStatus = forwardGrievanceStatus
                };

                Glist.Add(model);
            }
            return Glist;
        }
        public List<GrievanceAnalyticsDataModel> GrievanceAnalyticsData()
        {
            // Fetch all grievances and districts
            List<TblGrievance> grievanceList = repository.ListAll();
            List<TblDistrict> districtList = distRepository.ListAll();

            // Group grievances by DistrictId
            var grievanceSummaryData = grievanceList
                .GroupBy(g => g.DistrictId)
                .Select(g => new
                {
                    DistrictId = (long)g.Key,
                    TotalGrievances = g.Count(),
                    Pending = g.Count(x => x.GrievanceStatus.ToLower() != "closed"),
                    Resolved = g.Count(x => x.GrievanceStatus.ToLower() == "closed")
                })
                .ToList();

            // Join grouped data with district list to get DistrictName
            var result = (from g in grievanceSummaryData
                          join d in districtList on g.DistrictId equals d.Id
                          select new GrievanceAnalyticsDataModel
                          {
                              Id = g.DistrictId,
                              DistrictId = g.DistrictId,
                              DistrictName = d.DistrictName,
                              TotalGrievances = g.TotalGrievances,
                              Pending = g.Pending,
                              Resolved = g.Resolved
                          })
                          .ToList();
            return result;
        }

        public List<SIAssignedGrievanceListMobileModel> SIAssignedGrievanceListMobile(long SIId)
        {
            List<SIAssignedGrievanceListMobileModel> data = new();

            var items = repository.ListAll(a => a.SIId == SIId && a.SiIsAssign == true && a.ComplaintVerificationDate != null && a.RejectionStatus == 0);
            //var items = repository.ListAll(a=> a.SIId == SIId );

            foreach (var item in items)
            {
                string SiteName = "";
                var district = distRepository.Get(item.DistrictId ?? -1);
                if (item.SiteId == 0)
                {
                    SiteName = item.SSYSite;
                }
                else
                {
                    var site = siteRepository.Get(item.SiteId ?? -1);
                    SiteName = site.SiteName;
                }

                var model = new SIAssignedGrievanceListMobileModel
                {
                    Id = item.Id,
                    DistrictName = district?.DistrictName ?? "Unknown District",
                    SiteName = SiteName ?? "Unknown Site",
                };

                data.Add(model);
            }

            return data;
        }

        public List<ForwardedGrievanceListModel> GetForwardedGrievanceList(long UserId, long SiId, long DistId, long Status)
        {
            List<ForwardedGrievanceListModel> data = new();

            // Retrieve allowed districts for the user
            var districtList = GetAdminPanelDistrictList(UserId);
            var districtIds = districtList.Select(dl => dl.Id).ToList();

            // Fetch grievances that are forwarded
            var forwardedGrievance = forwardingGrievanceRepository.ListAll();
            //var grievances = repository.ListAll(a => a.IsForwardedToZO == true);
            var grievances = repository.ListAll(a =>
                                a.IsForwardedToZO == true &&
                                (SiId == 0 || a.SIId == SiId) &&       
                                (DistId == 0 || a.DistrictId == DistId)
                            );


            // Fetch related entities based on grievances
            var districts = distRepository.ListAll(a => grievances.Select(g => g.DistrictId).ToList().Contains(a.Id));
            var villages = villageRepository.ListAll(a => grievances.Select(g => g.VillageId).ToList().Contains(a.Id));
            var sites = siteRepository.ListAll(a => grievances.Select(g => g.SiteId).ToList().Contains(a.Id));
            var blocks = blockRepository.ListAll(a => grievances.Select(g => g.BlockId).ToList().Contains(a.Id));

            // Perform the query with name mappings
            var result = from fg in forwardedGrievance
                         join g in grievances on fg.GrievanceId equals g.Id
                         join d in districts on g.DistrictId equals d.Id into districtGroup
                         from dg in districtGroup.DefaultIfEmpty()
                         join b in blocks on g.BlockId equals b.Id into blockGroup
                         from bg in blockGroup.DefaultIfEmpty()
                         join v in villages on g.VillageId equals v.Id into villageGroup
                         from vg in villageGroup.DefaultIfEmpty()
                         join s in sites on g.SiteId equals s.Id into siteGroup
                         from sg in siteGroup.DefaultIfEmpty()
                         where districtIds.Contains((long)g.DistrictId)
                            && (Status == 0 || fg.ForwardedGrievanceStatus == Status.ToString()) // ✅ compare against numeric filter
                         select new ForwardedGrievanceListModel
                         {
                             Id = fg.Id,
                             GrievanceId = fg.GrievanceId,
                             DIForwardingRemark = fg.DIForwardingComment,
                             DIForwardingDate = fg.DIForwardingDate ?? DateTime.MinValue,
                             DistrictName = dg?.DistrictName ?? "Unknown", // Map district name
                             BlockName = bg?.BlockName ?? "Unknown",    // Map block name
                             VillageName = vg?.VillageName ?? "Unknown", // Map village name
                             SiteName = sg?.SiteName ?? "Unknown",    // Map site name
                             ForwardedGrievanceStatus = fg.ForwardedGrievanceStatus switch
                             {
                                 "1" => "Forwarded to Head Office",
                                 "2" => "Accepted By Head Office",
                                 "3" => "Rejected By Head Office",
                                 "4" => "Reverted By Head Office",
                                 "5" => "Forwarded To Zonal Office",
                                 "6" => "Accepted By Zonal Office",
                                 "7" => "Reverted By Zonal Office",
                                 "8" => "Rejected By Zonal Office",
                                 "9" => "Forwarded By Zonal Office",
                                 "10" => "Closed",
                                 _ => "Unknown Status"
                             },
                         };

            data = result.ToList();
            return data;
        }

        public ForwardedGrievanceDetailModel GetForwardedGrievanceDetail(long grievanceId)
        {
            var grievance = repository.Get(grievanceId);
            var forwardedGrievance = forwardingGrievanceRepository.ListAll(a => a.GrievanceId == grievanceId).FirstOrDefault();

            if (grievance == null)
            {
                return null;
            }
            string baseDirectory = Path.Combine("ImageFolder", "GrievanceImages");

            LoadByteColumnsFromSubfolders(grievance, baseDirectory);

            if (forwardedGrievance != null)
            {
                LoadForwardedGrievanceByteColumnsFromSubfolders(forwardedGrievance, baseDirectory);
            }

            var model = new ForwardedGrievanceDetailModel
            {
                Id = forwardedGrievance.Id,
                GrievanceId = forwardedGrievance.GrievanceId,
                DistrictId = grievance.DistrictId ?? 0,
                BlockId = grievance.BlockId ?? 0,
                VillageId = grievance.VillageId ?? 0,
                SiteId = grievance.SiteId ?? 0,
                DistrictName = distRepository.Get(grievance.DistrictId ?? -1)?.DistrictName ?? "Unknown District",
                BlockName = blockRepository.Get(grievance.BlockId ?? -1)?.BlockName ?? "Unknown Block",
                VillageName = villageRepository.Get(grievance.VillageId ?? -1)?.VillageName ?? "Unknown Village",
                Region = grievance.Region,
                Area = grievance.Area,
                SiteName = grievance.SiteId == 0 ? grievance.SSYSite : siteRepository.Get(grievance.SiteId ?? -1)?.SiteName ?? "Unknown Site",
                ProjectName = projectRepository.Get(grievance.ProjectId ?? -1)?.ProjectName ?? "Unknown Project",
                FaultRemark = grievance.FaultRemark,
                FaultImage = grievance.FaultImage,
                FaultImageGeoTag = grievance.FaultImageGeoTag,
                FaultImageBase64 = grievance.FaultImage != null ? Convert.ToBase64String(grievance.FaultImage) : null,
                ImageBeforeRectification = grievance.ImageBeforeRectification,
                ImageBeforeRectificationBase64 = grievance.ImageBeforeRectification != null ? Convert.ToBase64String(grievance.ImageBeforeRectification) : null,
                ApplicantMobileNumber = grievance.MobileNumber,
                ComplaintDate = grievance.CreatedOn,
                GrievanceStatus = grievance.GrievanceStatus,
                Severity = grievance.Severity,
                SIName = sIRepository.Get(grievance.SIId ?? -1)?.SIName ?? "Unknown SI",
                AssignTo = userRepository.Get(grievance.AssignedTo ?? -1)?.UserName ?? "Unknown User",
                AdminComment = grievance.AdminComment,
                OpenDate = grievance.OpenDate,
                IsActive = grievance.IsActive ?? false,
                IsAssign = grievance.IsAssign ?? false,
                ApplicantName = grievance.ApplicantName,

                IsForwardedByDI = (bool)forwardedGrievance.IsForwardedByDO,
                DIForwardingRemark = forwardedGrievance?.DIForwardingComment,
                DIForwardingDate = forwardedGrievance?.DIForwardingDate.ToString(),
                DIForwardingDocument = forwardedGrievance.DIForwardingDocument,
                DIForwardingDocumentBase64 = forwardedGrievance.DIForwardingDocument != null ? Convert.ToBase64String(forwardedGrievance.DIForwardingDocument) : null,

                HOAcceptanceComment = forwardedGrievance.HOAcceptanceComment,
                HOAcceptanceDate = forwardedGrievance.HOAcceptanceDate?.ToString("dd/MM/yyyy"),

                HORejectionComment = forwardedGrievance.HORejectionComment,
                HORejectionDate = forwardedGrievance.HORejectionDate.ToString(),
                HORejectedDocument = forwardedGrievance.HORejectedDocument,
                HORejectedDocumentBase64 = forwardedGrievance.HORejectedDocument != null ? Convert.ToBase64String(forwardedGrievance.HORejectedDocument) : null,

                HOReversionComment = forwardedGrievance.HOReversionComment,
                HOReversionDate = forwardedGrievance.HOReversionDate.ToString(),
                HOReversionDocument = forwardedGrievance.HOReversionDocument,
                HOReversionDocumentBase64 = forwardedGrievance.HOReversionDocument != null ? Convert.ToBase64String(forwardedGrievance.HOReversionDocument) : null,

                IsAcceptedByHO = (bool)forwardedGrievance.IsAcceptedByHO,
                IsRejectedByHO = (bool)forwardedGrievance.IsRejectedByHO,
                IsRevertedByHO = (bool)forwardedGrievance.IsRevertedByHO,
                IsAcceptedByDI = (bool)forwardedGrievance.IsAcceptedByDI,

                IsAcceptedByZO = (bool)forwardedGrievance.IsAcceptedByZO,
                ZOAcceptanceComment = forwardedGrievance.ZOAcceptanceComment,
                ZOAcceptanceDate = forwardedGrievance.ZOAcceptanceDate.ToString(),

                IsRejectedByZO = (bool)forwardedGrievance.IsRejectedByZO,
                ZORejectionComment = forwardedGrievance.ZORejectionComment,
                ZORejectionDate = forwardedGrievance.ZORejectionDate.ToString(),
                ZORejectionDocument = forwardedGrievance.ZORejectionDocument,
                ZORejectionDocumentBase64 = forwardedGrievance.ZORejectionDocument != null ? Convert.ToBase64String(forwardedGrievance.ZORejectionDocument) : null,

                IsRevertedByZO = (bool)forwardedGrievance.IsRevertedByZO,
                ZOReversionComment = forwardedGrievance.ZOReversionComment,
                ZOReversionDate = forwardedGrievance.ZOReversionDate.ToString(),
                ZOReversionDocument = forwardedGrievance.ZORejectionDocument,
                ZOReversionDocumentBase64 = forwardedGrievance.ZOReversionDocument != null ? Convert.ToBase64String(forwardedGrievance.ZOReversionDocument) : null,

                IsForwardedByZO = (bool)forwardedGrievance.IsForwardedByZO,
                ZOForwardingComment = forwardedGrievance.ZOForwardingComment,
                ZOForwardingDate = forwardedGrievance.ZOForwardingDate.ToString(),
                ZOForwardingDocument = forwardedGrievance.ZOForwardingDocument,
                ZOForwardingDocumentBase64 = forwardedGrievance.ZOForwardingDocument != null ? Convert.ToBase64String(forwardedGrievance.ZOForwardingDocument) : null,
            };

            return model;
        }

        public ExistingGrievanceModel CheckGrievanceExist(long DistrictId, long BlockId, long VillageId, long SiteId, long ProjectId,
            string MobileNumber, string ssySite)
        {
            // Fetch all grievances and districts
            List<TblGrievance> grievanceList = repository.ListAll();
            ExistingGrievanceModel result = new();

            if (ProjectId == 10)
            {
                var filteredList = grievanceList
                        .Where(g => g.DistrictId == DistrictId &&
                            g.BlockId == BlockId &&
                            g.VillageId == VillageId &&
                            g.SiteId == SiteId &&
                            g.ProjectId == ProjectId &&
                            g.MobileNumber == MobileNumber &&
                            g.GrievanceStatus != "Closed")
                            .ToList();

                foreach (var g in filteredList)
                {
                    double similarity = GetSimilarityPercentage(g.SSYSite, ssySite);
                    Console.WriteLine($"Checking {g.SSYSite} vs {ssySite}: Similarity = {similarity}%");
                }

                var grievance = filteredList.FirstOrDefault(g => GetSimilarityPercentage(g.SSYSite, ssySite) >= 80);

            }
            else
            {
                var grievance = grievanceList
            .FirstOrDefault(g => g.DistrictId == DistrictId &&
                                 g.BlockId == BlockId &&
                                 g.VillageId == VillageId &&
                                 g.SiteId == SiteId &&
                                 g.ProjectId == ProjectId &&
                                 g.MobileNumber == MobileNumber &&
                                 g.GrievanceStatus != "Closed");

                // If grievance exists, populate the result
                if (grievance != null)
                {
                    result.Id = grievance.Id;
                    result.DistrictId = grievance.DistrictId ?? 0; // Handle potential null values
                    result.GrievanceStatus = grievance.GrievanceStatus;
                }
            }
            return result;
        }

        public static double GetSimilarityPercentage(string source, string target)
        {
            if (string.IsNullOrEmpty(source) || string.IsNullOrEmpty(target))
                return 0;

            int distance = ComputeLevenshteinDistance(source, target);
            int maxLength = Math.Max(source.Length, target.Length);

            return (1.0 - (double)distance / maxLength) * 100; // Convert to percentage
        }

        private static int ComputeLevenshteinDistance(string source, string target)
        {
            int[,] matrix = new int[source.Length + 1, target.Length + 1];

            for (int i = 0; i <= source.Length; i++)
                matrix[i, 0] = i;

            for (int j = 0; j <= target.Length; j++)
                matrix[0, j] = j;

            for (int i = 1; i <= source.Length; i++)
            {
                for (int j = 1; j <= target.Length; j++)
                {
                    int cost = (source[i - 1] == target[j - 1]) ? 0 : 1;
                    matrix[i, j] = Math.Min(
                        Math.Min(matrix[i - 1, j] + 1, matrix[i, j - 1] + 1),
                        matrix[i - 1, j - 1] + cost);
                }
            }

            return matrix[source.Length, target.Length];
        }

        public bool StepBackGrievance(long GrievanceId, string GrievanceStatus)
        {
            var grievance = repository.Get(GrievanceId);
            if (grievance == null)
            {
                return false; // If grievance does not exist, return false
            }

            if (GrievanceStatus == "InProgress")
            {
                // Delete image from MobilePhoto folder
                DeleteGrievanceImage(GrievanceId);

                grievance.IsAssign = true;
                grievance.CloseDate = null;
                grievance.MobilePhotoGeoTag = null;
                grievance.IsClosedByDO = false;
                grievance.DIClosingDate = null;
                grievance.DORemark = null;
                grievance.VerifyDate = null;
                grievance.VerifyComment = null;
                grievance.RemarkDuringInspection = null;
                grievance.IsActive = true;
                grievance.GrievanceStatus = GrievanceStatus;

                var data = wRepository.Update(grievance);
            }
            else
            {
                grievance.IsAssign = false;
                grievance.CloseDate = null;
                grievance.IsClosedByDO = false;
                grievance.DIClosingDate = null;
                grievance.DORemark = null;
                grievance.VerifyComment = null;
                grievance.GrievanceStatus = GrievanceStatus;
                grievance.IsActive = true;

                var data = wRepository.Update(grievance);
            }
            return true;
        }
        private void DeleteGrievanceImage(long GrievanceId)
        {
            // Define the full path to the MobilePhoto and CertificatePhoto directories
            string imageBaseDirectory = Path.Combine("ImageFolder", "GrievanceImages", "MobilePhoto");
            string certificateBaseDirectory = Path.Combine("ImageFolder", "GrievanceImages", "CertificatePhoto");

            // Construct the full file path for the grievance image and certificate
            string imagePath = Path.Combine(imageBaseDirectory, $"{GrievanceId}.jpg"); // Assuming JPG format
            string certificatePath = Path.Combine(certificateBaseDirectory, $"{GrievanceId}.pdf"); // Assuming PDF format

            // Try deleting the grievance image
            if (File.Exists(imagePath))
            {
                try
                {
                    File.Delete(imagePath);
                    Console.WriteLine($"Image {GrievanceId}.jpg deleted successfully from MobilePhoto.");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error deleting image {GrievanceId}.jpg: {ex.Message}");
                }
            }
            else
            {
                Console.WriteLine($"Image {GrievanceId}.jpg not found in MobilePhoto.");
            }

            // Try deleting the certificate file
            if (File.Exists(certificatePath))
            {
                try
                {
                    File.Delete(certificatePath);
                    Console.WriteLine($"Certificate {GrievanceId}.pdf deleted successfully from CertificatePhoto.");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error deleting certificate {GrievanceId}.pdf: {ex.Message}");
                }
            }
            else
            {
                Console.WriteLine($"Certificate {GrievanceId}.pdf not found in CertificatePhoto.");
            }
        }

        public long DeleteGrievance(long GrievanceId)
        {
            var selectedGrievance = repository.Get(GrievanceId);

            if (selectedGrievance == null)
                return 0;

            selectedGrievance.IsDeleted = true;
            try
            {
                var updatedGrievance = wRepository.Update(selectedGrievance);
                return updatedGrievance != null ? GrievanceId : 0;
            }
            catch
            {
                return 0;
            }
        }
    }
}
