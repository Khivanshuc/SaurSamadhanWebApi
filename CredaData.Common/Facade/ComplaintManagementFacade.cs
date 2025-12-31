using BSPL.Domain;
using BSPL.Facades;
using CredaData.Common.Model;
using DataModel;
using ElectionData.Client;
using System.Net;
using System.Reflection;

namespace CredaData.Common
{
    public class ComplaintManagementFacade : Facade<TblComplaintRegistration, ComplaintRegistrationModel>
    {
        private IReadOnlyRepository<TblComplaintRegistration> compRegRepository;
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

        private IReadOnlyRepository<TblCaste> casteRepository;
        private IReadOnlyRepository<TblPumpCapacity> pumpCapacityRepository;
        private IReadOnlyRepository<TblSolarPumpType> solarPumpTypeRepository;
        private IReadOnlyRepository<TblPumpChoice> pumpChoiceRepository;
        private IReadOnlyRepository<TblBankDetail> bankRepository;
        private IReadOnlyRepository<TblSSYPaymentsMaster> paymentMasterRepository;
        private IReadOnlyRepository<TblComplaintAction> compActionRepository;
        private IReadOnlyRepository<SystemIntegrator> siRepository;
        public ComplaintManagementFacade(
             IReadOnlyRepository<TblComplaintRegistration> compRegRepository,
            IReadOnlyRepository<TblInspectionInProgress> inspectIPepository,
            IReadOnlyRepository<TblSSYInspectionInProgress> ssyInspectIPepository,
            IReadOnlyRepository<TblBlock> blockRepository,
            IReadOnlyRepository<TblUser> userRepository,
            IReadOnlyRepository<TblDistrict> distRepository,
            IReadOnlyRepository<TblProject> projectRepository,
            IReadOnlyRepository<TblSite> siteRepository,
            IReadOnlyRepository<TblStage> stageRepository,
            IReadOnlyRepository<TblDistrictandZonal> dLRepository,
            IReadOnlyRepository<TblAdminPanelUser> adminPnlUserRepository,
            IReadOnlyRepository<TblVillage> villageRepository,
            IReadOnlyRepository<TblCaste> casteRepository,
            IReadOnlyRepository<TblPumpCapacity> pumpCapacityRepository,
            IReadOnlyRepository<TblSolarPumpType> solarPumpTypeRepository,
            IReadOnlyRepository<TblPumpChoice> pumpChoiceRepository,
            IReadOnlyRepository<TblBankDetail> bankRepository,
            IReadOnlyRepository<TblSSYPaymentsMaster> paymentMasterRepository,
            IReadOnlyRepository<TblComplaintAction> compActionRepository,
            IReadOnlyRepository<SystemIntegrator> siRepository
            ) : base(compRegRepository)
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
            this.compRegRepository = compRegRepository;

            this.casteRepository = casteRepository;
            this.pumpCapacityRepository = pumpCapacityRepository;
            this.solarPumpTypeRepository = solarPumpTypeRepository;
            this.pumpChoiceRepository = pumpChoiceRepository;
            this.bankRepository = bankRepository;
            this.paymentMasterRepository = paymentMasterRepository;
            this.compActionRepository = compActionRepository;
            this.siRepository = siRepository;

        }

        public List<ComplaintListModel> ComplaintList(long DistrictId, long BlockId, long SIId, long UserId, long WorkingStatus)
        {
            List<TblComplaintRegistration> complaintList = new();
            List<TblComplaintAction> actionList = new();

            var SIName = "SI Not Assigned";
            string AssignedDate = "Date Not Assigned";
            string ExpectedDate = "Expected Date Not Assigned";

            long SerialNo = 1;
            var districtList = GetAdminPanelDistrictList(UserId);
            var districtIds = districtList.Select(dl => dl.Id).ToList();


            complaintList = GetFilteredComplaintList(DistrictId, BlockId, SIId, WorkingStatus, districtIds);
            actionList = compActionRepository.ListAll();


            List<ComplaintListModel> List = new List<ComplaintListModel>();

            if (List != null)
            {
                var districts = distRepository.ListAll(a => complaintList.Select(d => d.DistrictId).ToList().Contains(a.Id)).Select(p => new { p.Id, p.DistrictName }).ToList();
                var blocks = blockRepository.ListAll(a => complaintList.Select(d => d.BlockId).ToList().Contains(a.Id)).Select(p => new { p.Id, p.BlockName }).ToList();
                var villages = villageRepository.ListAll(a => complaintList.Select(d => d.VillageId).ToList().Contains(a.Id)).Select(p => new { p.Id, p.VillageName }).ToList();
                var sites = siteRepository.ListAll(a => complaintList.Select(d => d.SiteId).ToList().Contains(a.Id)).Select(p => new { p.Id, p.SiteName }).ToList();
                var siList = siRepository.ListAll();

                foreach (var item in complaintList)
                {
                    var DistrictName = districts.Where(a => a.Id == item.DistrictId).FirstOrDefault()?.DistrictName;
                    var BlockName = blocks.Where(a => a.Id == item.BlockId).FirstOrDefault()?.BlockName;
                    var VillageName = villages.Where(a => a.Id == item.VillageId).FirstOrDefault()?.VillageName;
                    var SiteName = sites.Where(a => a.Id == item.SiteId).FirstOrDefault()?.SiteName;
                    ComplaintListModel data = new ComplaintListModel();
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
                    if (VillageName != null)
                    {
                        data.VillageName = VillageName;
                    }
                    if (SiteName != null)
                    {
                        data.SiteName = SiteName;
                    }

                    var action = actionList.FirstOrDefault(a => a.ComplaintId == item.Id);

                    if (action != null && action.SystemIntegratorId != null)
                    {
                        var systemIntegrator = siList.FirstOrDefault(si => si.Id == action.SystemIntegratorId);

                        if (systemIntegrator != null)
                        {
                            data.SIName = systemIntegrator.SIName;
                        }
                    }
                    else
                    {
                        data.SIName = "Not Assigned";
                    }
                    data.ComplaintStatus = (bool)item.ComplaintStatus ? "Resolved" : "Pending";
                    data.ComplaintDate = item.ComplaintDate;

                    List.Add(data);
                }
            }

            return List;

        }

        public VwRegisteredComplaintModel GetRegisteredComplaintById(long Id)
        {
            VwRegisteredComplaintModel data = new();
            var SIName = "SI Not Assigned";
            long SIId = 0;
            string AssignedDate = "Date Not Assigned";
            string ExpectedDate = "Expected Date Not Assigned";
            var RegisteredComplaint = compRegRepository.Get(Id);
            var actionData = compActionRepository.ListAll(d => d.ComplaintId == Id);
            var userName = adminPnlUserRepository.ListAll(d => d.Id == RegisteredComplaint.UserId).FirstOrDefault().UserName;

            if (actionData.Count != 0)
            {
                var SIData = siRepository.ListAll(d => d.Id == actionData[0].SystemIntegratorId).FirstOrDefault();
                SIName = SIData.SIName;
                SIId = SIData.Id;

                DateTime assignedDateValue = actionData[0].AssignedDatetoSI.Value;

                AssignedDate = assignedDateValue.ToString("dd-MM-yyyy");

                DateTime expectedDate = assignedDateValue.AddDays((long)actionData[0].ExpectedTimeLimit);
                ExpectedDate = expectedDate.ToString("dd-MM-yyyy");

            }
            if (RegisteredComplaint == null)
            {
                return data;
            }
            var site = siteRepository.Get((long)RegisteredComplaint.SiteId);
            var dist = distRepository.Get((long)RegisteredComplaint.DistrictId);
            var block = blockRepository.Get((long)RegisteredComplaint.BlockId);
            var village = villageRepository.Get((long)RegisteredComplaint.VillageId);

            data.Id = RegisteredComplaint.Id;
            data.ComplaintNumber = RegisteredComplaint.ComplaintNumber;
            if (dist != null)
            {
                data.DistrictId = dist.Id;
                data.DistrictName = dist.DistrictName;
            }
            if (block != null)
            {
                data.BlockId = block.Id;
                data.BlockName = block.BlockName;
            }
            if (village != null)
            {
                data.VillageId = village.Id;
                data.VillageName = village.VillageName;
            }
            if (site != null)
            {
                data.SiteId = site.Id;
                data.SiteName = site.SiteName;
            }
            if (SIName != null)
            {
                data.SIId = SIId;
                data.SIName = SIName;
            }
            data.UserName = userName;
            data.ComplaintStatus = (bool)RegisteredComplaint.ComplaintStatus ? "Resolved" : "Pending";
            data.ComplaintDate = RegisteredComplaint.ComplaintDate;
            data.AssignedDate = AssignedDate;
            data.ExpectedDate = ExpectedDate;
            data.Remarks = RegisteredComplaint.ComplaintRemark;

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


        private List<TblComplaintRegistration> GetFilteredComplaintList(long DistrictId, long BlockId, long SIId, long WorkingStatus, List<long> districtIds)
        {
            List<TblComplaintRegistration> complaintList = new();


            //if (WorkingStatus == 0 && DistrictId == 0 && SIId == 0 && BlockId == 0)
            //{
            //    complaintList = compRegRepository.ListAll(d => d.ComplaintStatus == false && districtIds.Contains((long)d.DistrictId));
            //}
            //else if (WorkingStatus == 1 && DistrictId == 0 && SIId == 0 && BlockId == 0)
            //{
            //    complaintList = compRegRepository.ListAll(d => d.ComplaintStatus == true && districtIds.Contains((long)d.DistrictId));
            //}


            //else if (DistrictId != 0 && BlockId == 0 && WorkingStatus == -1)//when you select District and all Blocks
            //{
            //    complaintList = compRegRepository.ListAll(d => d.DistrictId == DistrictId);
            //}
            //else if (BlockId != 0 && WorkingStatus == -1)//when you select District and Block
            //{
            //    complaintList = compRegRepository.ListAll(b => b.BlockId == BlockId);
            //}

            //else if (DistrictId != 0 && BlockId == 0 && WorkingStatus == 0)//when you select District and all Blocks
            //{
            //    complaintList = compRegRepository.ListAll(d => d.DistrictId == DistrictId && d.ComplaintStatus == false);
            //}
            //else if (DistrictId != 0 && BlockId == 0 && WorkingStatus == 1)//when you select District and all Blocks
            //{
            //    complaintList = compRegRepository.ListAll(d => d.DistrictId == DistrictId && d.ComplaintStatus == true);
            //}
            //else if (BlockId != 0 && WorkingStatus == 0)//when you select District and Block
            //{
            //    complaintList = compRegRepository.ListAll(b => b.BlockId == BlockId && b.ComplaintStatus == false);
            //}
            //else if (BlockId != 0 && WorkingStatus == 1)//when you select District and Block
            //{
            //    complaintList = compRegRepository.ListAll(b => b.BlockId == BlockId && b.ComplaintStatus == true);
            //}
            //else
            //{
                complaintList = compRegRepository.ListAll(d => districtIds.Contains((long)d.DistrictId));
            //}

            return complaintList;
        }


        public List<ComplaintListModel> EscalatedComplaintList(long DistrictId, long BlockId, long SIId, long UserId, long WorkingStatus)
        {
            List<TblComplaintRegistration> complaintList = new();
            List<TblComplaintAction> actionList = new();

            // get Those complaintList where EscalatedTo is equal to userId 
            // get those complaints from the ComplaintRegistrationTable where EscalatedTo ComplaintId is equal to RegistrationComplaint Id where IsResolved is equal to zero
            // return those all Complaint List 




            var SIName = "SI Not Assigned";
            string AssignedDate = "Date Not Assigned";
            string ExpectedDate = "Expected Date Not Assigned";

            long SerialNo = 1;
            var districtList = GetAdminPanelDistrictList(UserId);
            var districtIds = districtList.Select(dl => dl.Id).ToList();


            complaintList = GetFilteredComplaintList(DistrictId, BlockId, SIId, WorkingStatus, districtIds);
            actionList = compActionRepository.ListAll();


            List<ComplaintListModel> List = new List<ComplaintListModel>();

            if (List != null)
            {
                var districts = distRepository.ListAll(a => complaintList.Select(d => d.DistrictId).ToList().Contains(a.Id)).Select(p => new { p.Id, p.DistrictName }).ToList();
                var blocks = blockRepository.ListAll(a => complaintList.Select(d => d.BlockId).ToList().Contains(a.Id)).Select(p => new { p.Id, p.BlockName }).ToList();
                var villages = villageRepository.ListAll(a => complaintList.Select(d => d.VillageId).ToList().Contains(a.Id)).Select(p => new { p.Id, p.VillageName }).ToList();
                var sites = siteRepository.ListAll(a => complaintList.Select(d => d.SiteId).ToList().Contains(a.Id)).Select(p => new { p.Id, p.SiteName }).ToList();
                var siList = siRepository.ListAll();

                foreach (var item in complaintList)
                {
                    var DistrictName = districts.Where(a => a.Id == item.DistrictId).FirstOrDefault()?.DistrictName;
                    var BlockName = blocks.Where(a => a.Id == item.BlockId).FirstOrDefault()?.BlockName;
                    var VillageName = villages.Where(a => a.Id == item.VillageId).FirstOrDefault()?.VillageName;
                    var SiteName = sites.Where(a => a.Id == item.SiteId).FirstOrDefault()?.SiteName;
                    ComplaintListModel data = new ComplaintListModel();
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
                    if (VillageName != null)
                    {
                        data.VillageName = VillageName;
                    }
                    if (SiteName != null)
                    {
                        data.SiteName = SiteName;
                    }

                    var action = actionList.FirstOrDefault(a => a.ComplaintId == item.Id);

                    if (action != null && action.SystemIntegratorId != null)
                    {
                        var systemIntegrator = siList.FirstOrDefault(si => si.Id == action.SystemIntegratorId);

                        if (systemIntegrator != null)
                        {
                            data.SIName = systemIntegrator.SIName;
                        }
                    }
                    else
                    {
                        data.SIName = "Not Assigned";
                    }
                    data.ComplaintStatus = (bool)item.ComplaintStatus ? "Resolved" : "Pending";
                    data.ComplaintDate = item.ComplaintDate;

                    List.Add(data);
                }
            }

            return List;

        }

        public List<ComplaintListNotificationModel> ComplaintListNotification(long LoggedInUser)
        {
            List<TblComplaintRegistration> complaintList = new();


            long SerialNo = 1;
            var districtList = GetAdminPanelDistrictList(LoggedInUser);
            var districtIds = districtList.Select(dl => dl.Id).ToList();


            complaintList = compRegRepository.ListAll(d => d.ComplaintStatus == false
                                && districtIds.Contains((long)d.DistrictId)
                                && d.ComplaintDate.HasValue
                                && d.ComplaintDate.Value.Date == DateTime.Today.Date);



            List<ComplaintListNotificationModel> List = new List<ComplaintListNotificationModel>();

            if (complaintList.Count != 0)
            {
                var districts = distRepository.ListAll(a => complaintList.Select(d => d.DistrictId).ToList().Contains(a.Id)).Select(p => new { p.Id, p.DistrictName }).ToList();
                var blocks = blockRepository.ListAll(a => complaintList.Select(d => d.BlockId).ToList().Contains(a.Id)).Select(p => new { p.Id, p.BlockName }).ToList();


                foreach (var item in complaintList)
                {
                    var DistrictName = districts.Where(a => a.Id == item.DistrictId).FirstOrDefault()?.DistrictName;
                    var BlockName = blocks.Where(a => a.Id == item.BlockId).FirstOrDefault()?.BlockName;

                    ComplaintListNotificationModel data = new ComplaintListNotificationModel();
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

                    data.ComplaintRemark = item.ComplaintRemark;
                    data.ComplaintDate = item.ComplaintDate;

                    List.Add(data);
                }
            }

            return List;

        }



    }
}
