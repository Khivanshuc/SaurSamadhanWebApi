using BSPL.Domain;
using BSPL.Facades;
using CredaData.Common.Model;
using DataModel;
using ElectionData.Client;
using System.Net;
using System.Reflection;

namespace CredaData.Common
{
    public class SSYRegistrationFormFacade : Facade<TblSSYRegistration, SSYRegistrationFormModel>
    {
        private IReadOnlyRepository<TblSSYRegistration> ssyRegRepository;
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
        public SSYRegistrationFormFacade(
             IReadOnlyRepository<TblSSYRegistration> ssyRegRepository,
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
            IReadOnlyRepository<TblSSYPaymentsMaster> paymentMasterRepository
            ) : base(ssyRegRepository)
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
            this.ssyRegRepository = ssyRegRepository;
            
            this.casteRepository = casteRepository;
            this.pumpCapacityRepository = pumpCapacityRepository;
            this.solarPumpTypeRepository = solarPumpTypeRepository;
            this.pumpChoiceRepository = pumpChoiceRepository;
            this.bankRepository = bankRepository;
            this.paymentMasterRepository = paymentMasterRepository;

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

        public static Dictionary<string, byte[]> ExtractByteData(TblSSYInspectionInProgress stage)
        {
            var byteData = new Dictionary<string, byte[]>();
            var byteProperties = typeof(TblSSYInspectionInProgress).GetProperties()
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


        public static void ClearByteProperties(TblSSYInspectionInProgress stage)
        {
            var byteProperties = typeof(TblSSYInspectionInProgress).GetProperties()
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

        public static void LoadByteDataFromSubfolders(TblSSYInspectionInProgress stage, string baseDirectory, long stageId)
        {
            var byteProperties = typeof(TblSSYInspectionInProgress).GetProperties()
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


        public List<VwSSYRegistrationFormModel> GetProjectList(long AdharNo, long MobileNo)
        {
            // Initialize list for storing filtered data.
            List<TblSSYRegistration> SSYRegList = new();
            List<TblCaste> casteList = new();
            List<TblPumpCapacity> pumpCapacityList = new();
            List<TblSolarPumpType> pumpTypeList = new();
            List<TblPumpChoice> pumpChoiceList = new();
            List<TblBankDetail> bankDetailList = new();
            List<TblSSYPaymentsMaster> paymentsMasterList = new();

            // Get the list of SSY Registrations filtered by the user's districts.
            SSYRegList = ssyRegRepository.ListAll(d => d.AadharNumber == AdharNo.ToString() && d.ApplicantMobileNum == MobileNo.ToString());

            // If the list is empty or null, return an empty list of SSYRegistrationFormModel.
            if (SSYRegList == null || SSYRegList.Count == 0)
            {
                return new List<VwSSYRegistrationFormModel>();
            }

            // Assuming there is only one entry in SSYRegList.
            var ssyReg = SSYRegList.FirstOrDefault();

            // Fetch the DistrictName and BlockName based on the DistrictId and BlockId from the ssyReg.
            var district = distRepository.ListAll(a => a.Id == ssyReg.DistrictId).Select(p => new { p.Id, p.DistrictName }).FirstOrDefault();
            var block = blockRepository.ListAll(a => a.Id == ssyReg.BlockId).Select(p => new { p.Id, p.BlockName }).FirstOrDefault();
            var caste = casteRepository.ListAll(a => a.Id == ssyReg.CasteId).Select(p => new { p.Id, p.CasteName }).FirstOrDefault();
            var pumpCapacity = pumpCapacityRepository.ListAll(a => a.Id == ssyReg.PumpCapacityId).Select(p => new { p.Id, p.PumpCapacity }).FirstOrDefault();
            var pumpType = solarPumpTypeRepository.ListAll(a => a.Id == ssyReg.SolarPumpTypeId).Select(p => new { p.Id, p.SolarPumpType }).FirstOrDefault();
            var pumpChoice = pumpChoiceRepository.ListAll(a => a.Id == ssyReg.PumpChoiceId).Select(p => new { p.Id, p.PumpChoice }).FirstOrDefault();
            var bankDetail = bankRepository.ListAll(a => a.RegistrationId == ssyReg.Id).Select(p => new { p.Id, p.ProjectId, p.BankName, p.AccountNumber, p.IFSCCode, p.DDReceiptNumber, p.DDBankName, p.Date }).FirstOrDefault();
            var paymentMasterDetail = paymentMasterRepository.ListAll(
                a => a.CasteId == ssyReg.CasteId &&
                     a.PumpCapacityId == ssyReg.PumpCapacityId &&
                     a.SolarPumpId == ssyReg.SolarPumpTypeId &&
                     a.PumpChoiceId == ssyReg.PumpChoiceId).FirstOrDefault();

            // Convert SSYRegList to the desired list of SSYRegistrationFormModel.
            List<VwSSYRegistrationFormModel> RegList = SSYRegList.Select(ssy => new VwSSYRegistrationFormModel
            {
                
                ApplicantName = ssy.ApplicantName ?? string.Empty,
                ProjectName = "Saur Sujla Yojna",
                Gender = ssy.Gender ?? string.Empty,
                FatherName = ssy.FatherName ?? string.Empty,
                ApplicantAddress = ssy.ApplicantAddress ?? string.Empty,
                VidhansabhaRegion = ssy.VidhansabhaRegion ?? string.Empty,
                DistrictName = district?.DistrictName ?? string.Empty,
                BlockName = block?.BlockName ?? string.Empty,
                ApplicantMobileNum = ssy.ApplicantMobileNum ?? string.Empty,
                AadharNumber = ssy.AadharNumber ?? string.Empty,
                VoterIdNumber = ssy.VoterIdNumber ?? string.Empty,
                InstallationSite = ssy.InstallationSite ?? string.Empty,
                ElectricConnectionSerialNumber = ssy.ElectricConnectionSerialNumber ?? string.Empty,
                KhasraNumber = ssy.KhasraNumber ?? string.Empty,
                TotalArea = ssy.TotalArea ?? string.Empty,
                WaterSource = ssy.WaterSource ?? string.Empty,
                Caste = caste?.CasteName ?? string.Empty,
                PumpCapacity = pumpCapacity?.PumpCapacity ?? string.Empty,
                SolarPumpType = pumpType?.SolarPumpType ?? string.Empty,
                PumpChoice = pumpChoice?.PumpChoice ?? string.Empty,

                SystemCost = paymentMasterDetail?.SystemCost ?? string.Empty,
                AmountWithGST = paymentMasterDetail?.AmountWithGST ?? string.Empty,
                StateGrant = paymentMasterDetail?.StateGrant ?? string.Empty,
                CentralGrant = paymentMasterDetail?.CentralGrant ?? string.Empty,
                ApplicationCostToBePaidByUser = paymentMasterDetail?.ApplicantCostToBePaidByUser ?? string.Empty,
                ApplicationCost = paymentMasterDetail?.ApplicationCost ?? string.Empty,

                BankName = bankDetail?.BankName ?? string.Empty,
                AccountNumber = bankDetail?.AccountNumber ?? string.Empty,
                IFSCCode = bankDetail?.IFSCCode ?? string.Empty,
                DD_Number = bankDetail?.DDReceiptNumber ?? string.Empty,
                DD_BankName = bankDetail?.DDBankName ?? string.Empty,
                DD_Date = bankDetail?.Date?.ToString("dd-MM-yyyy") ?? string.Empty,

                CreatedBy = ssy.CreatedBy ?? string.Empty,
                CreatedOn = ssy.CreatedOn ?? DateTime.MinValue,
                UpdatedBy = ssy.UpdatedBy ?? string.Empty,
                UpdatedOn = ssy.UpdatedOn ?? DateTime.MinValue
            }).ToList();

            // Return the processed list.
            return RegList;
        }


        public List<SSYRegistrationFormModel> GetLastData()
        {
            // Get the list of SSY Registrations.
            var SSYRegList = ssyRegRepository.ListAll();

            // If the list is empty or null, return an empty list of SSYRegistrationFormModel.
            if (SSYRegList == null || SSYRegList.Count == 0)
            {
                return new List<SSYRegistrationFormModel>();
            }

            // Get the latest record by sorting based on CreatedOn or UpdatedOn field.
            var latestRegistration = SSYRegList.OrderByDescending(ssy => ssy.Id).FirstOrDefault();

            // Return empty if there are no records.
            if (latestRegistration == null)
            {
                return new List<SSYRegistrationFormModel>();
            }

            // Get the corresponding district and block details for the latest registration.
            var district = distRepository.ListAll(d => d.Id == latestRegistration.DistrictId).FirstOrDefault();
            var block = blockRepository.ListAll(b => b.Id == latestRegistration.BlockId).FirstOrDefault();

            // Convert the latest registration to SSYRegistrationFormModel.
            List<SSYRegistrationFormModel> RegList = new()
    {
        new SSYRegistrationFormModel
        {
            Id = latestRegistration.Id,
            ApplicantName = latestRegistration.ApplicantName,
            FatherName = latestRegistration.FatherName,
            DistrictId = latestRegistration.DistrictId,
            BlockId = latestRegistration.BlockId,
            ApplicantMobileNum = latestRegistration.ApplicantMobileNum,
            AadharNumber = latestRegistration.AadharNumber,
            VoterIdNumber = latestRegistration.VoterIdNumber,
            InstallationSite = latestRegistration.InstallationSite,
            TotalArea = latestRegistration.TotalArea,
            WaterSource = latestRegistration.WaterSource,
            CreatedBy = latestRegistration.CreatedBy,
            CreatedOn = latestRegistration.CreatedOn,
            UpdatedBy = latestRegistration.UpdatedBy,
            UpdatedOn = latestRegistration.UpdatedOn,
            CasteId = latestRegistration.CasteId,
            PumpCapacityId = latestRegistration.PumpCapacityId,
            SolarPumpTypeId = latestRegistration.SolarPumpTypeId,
            PumpChoiceId = latestRegistration.PumpChoiceId,
            
        }
    };

            // Return the list containing the latest record.
            return RegList;
        }


    }
}
