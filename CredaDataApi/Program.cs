using BSPL.Domain;
using BSPL.Facades;
using CredaData.Common;
using CredaData.Common.Model;
using DataModel;
using LinqToDB;
using LinqToDB.AspNet;
using LinqToDB.AspNet.Logging;
using LinqToDB.Data;
using Microsoft.AspNetCore.Mvc;
using CredaDataApi.Utils;
using static System.Reflection.Metadata.BlobBuilder;
using CredaData.Common.Facade;
using Microsoft.AspNetCore.Http;
using ElectionData.Client;
using Azure;
using static LinqToDB.Common.Configuration;

namespace CredaDataApi
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();

            var connectionString = builder.Configuration.GetConnectionString("DefaultConnection") ?? string.Empty;
            builder.Services.AddLinqToDBContext<DataConnection, CREDADB>((provider, options) => options.UseSqlServer(connectionString).UseDefaultLogging(provider));

            AddScopes(builder);

            // Register MtalkzSmsService with configured HttpClient
            builder.Services.AddHttpClient<MtalkzSmsService>((provider, client) =>
            {
                var config = provider.GetRequiredService<IConfiguration>();
                client.BaseAddress = new Uri(config["SmsApi:BaseUrl"]);
                client.DefaultRequestHeaders.Add("apikey", config["SmsApi:ApiKey"]);
            });

            var app = builder.Build();

            // when host in IIS, it default assume in production and swagger not open
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            getApis(app, builder.Configuration);
            app.MapGet("/", () => "Hello!!!");
            app.Run();
        }

        private static void AddScopes(WebApplicationBuilder builder)
        {
            builder.Services.AddScoped<GrievanceWAService>();

            builder.Services.AddScoped<IReadOnlyRepository<TblUser>, ReadOnlyRepository<TblUser>>();
            builder.Services.AddScoped<IRepository<TblUser>, Repository<TblUser>>();

            builder.Services.AddScoped<IReadOnlyRepository<TblRole>, ReadOnlyRepository<TblRole>>();
            builder.Services.AddScoped<IRepository<TblRole>, Repository<TblRole>>();

            builder.Services.AddScoped<IReadOnlyRepository<TblDistrict>, ReadOnlyRepository<TblDistrict>>();
            builder.Services.AddScoped<IRepository<TblDistrict>, Repository<TblDistrict>>();

            builder.Services.AddScoped<IReadOnlyRepository<TblBlock>, ReadOnlyRepository<TblBlock>>();
            builder.Services.AddScoped<IRepository<TblBlock>, Repository<TblBlock>>();

            builder.Services.AddScoped<IReadOnlyRepository<TblProject>, ReadOnlyRepository<TblProject>>();
            builder.Services.AddScoped<IRepository<TblProject>, Repository<TblProject>>();

            builder.Services.AddScoped<IReadOnlyRepository<TblVillage>, ReadOnlyRepository<TblVillage>>();
            builder.Services.AddScoped<IRepository<TblVillage>, Repository<TblVillage>>();

            builder.Services.AddScoped<IReadOnlyRepository<TblSite>, ReadOnlyRepository<TblSite>>();
            builder.Services.AddScoped<IRepository<TblSite>, Repository<TblSite>>();

            builder.Services.AddScoped<IReadOnlyRepository<TblSiteProject>, ReadOnlyRepository<TblSiteProject>>();
            builder.Services.AddScoped<IRepository<TblSiteProject>, Repository<TblSiteProject>>();

            builder.Services.AddScoped<IReadOnlyRepository<TblStage>, ReadOnlyRepository<TblStage>>();
            builder.Services.AddScoped<IRepository<TblStage>, Repository<TblStage>>();

            builder.Services.AddScoped<IReadOnlyRepository<TblGrievance>, ReadOnlyRepository<TblGrievance>>();
            builder.Services.AddScoped<IRepository<TblGrievance>, Repository<TblGrievance>>();

            builder.Services.AddScoped<IReadOnlyRepository<TblInspectionInProgress>, ReadOnlyRepository<TblInspectionInProgress>>();
            builder.Services.AddScoped<IRepository<TblInspectionInProgress>, Repository<TblInspectionInProgress>>();

            builder.Services.AddScoped<IReadOnlyRepository<TblOfficeLevel>, ReadOnlyRepository<TblOfficeLevel>>();
            builder.Services.AddScoped<IRepository<TblOfficeLevel>, Repository<TblOfficeLevel>>();

            builder.Services.AddScoped<IReadOnlyRepository<TblRoleOfficeMapping>, ReadOnlyRepository<TblRoleOfficeMapping>>();
            builder.Services.AddScoped<IRepository<TblRoleOfficeMapping>, Repository<TblRoleOfficeMapping>>();

            builder.Services.AddScoped<IReadOnlyRepository<TblSSYalreadyCompleted>, ReadOnlyRepository<TblSSYalreadyCompleted>>();
            builder.Services.AddScoped<IRepository<TblSSYalreadyCompleted>, Repository<TblSSYalreadyCompleted>>();

            builder.Services.AddScoped<IReadOnlyRepository<TblBiogasAlreadyCompleted>, ReadOnlyRepository<TblBiogasAlreadyCompleted>>();
            builder.Services.AddScoped<IRepository<TblBiogasAlreadyCompleted>, Repository<TblBiogasAlreadyCompleted>>();

            builder.Services.AddScoped<IReadOnlyRepository<TblHighMastAlreadyCompleted>, ReadOnlyRepository<TblHighMastAlreadyCompleted>>();
            builder.Services.AddScoped<IRepository<TblHighMastAlreadyCompleted>, Repository<TblHighMastAlreadyCompleted>>();

            builder.Services.AddScoped<IReadOnlyRepository<TblJJMalreadyCompleted>, ReadOnlyRepository<TblJJMalreadyCompleted>>();
            builder.Services.AddScoped<IRepository<TblJJMalreadyCompleted>, Repository<TblJJMalreadyCompleted>>();

            builder.Services.AddScoped<IReadOnlyRepository<TblOtherThanJJMalreadyCompleted>, ReadOnlyRepository<TblOtherThanJJMalreadyCompleted>>();
            builder.Services.AddScoped<IRepository<TblOtherThanJJMalreadyCompleted>, Repository<TblOtherThanJJMalreadyCompleted>>();

            builder.Services.AddScoped<IReadOnlyRepository<TblRVEDDGMonitoringAlreadyCompleted>, ReadOnlyRepository<TblRVEDDGMonitoringAlreadyCompleted>>();
            builder.Services.AddScoped<IRepository<TblRVEDDGMonitoringAlreadyCompleted>, Repository<TblRVEDDGMonitoringAlreadyCompleted>>();

            builder.Services.AddScoped<IReadOnlyRepository<TblOtherThanRVEDDGMonitoringAlreadyCompleted>, ReadOnlyRepository<TblOtherThanRVEDDGMonitoringAlreadyCompleted>>();
            builder.Services.AddScoped<IRepository<TblOtherThanRVEDDGMonitoringAlreadyCompleted>, Repository<TblOtherThanRVEDDGMonitoringAlreadyCompleted>>();


            builder.Services.AddScoped<IReadOnlyRepository<SystemIntegrator>, ReadOnlyRepository<SystemIntegrator>>();
            builder.Services.AddScoped<IRepository<SystemIntegrator>, Repository<SystemIntegrator>>();


            builder.Services.AddScoped<IRepository<TblUser>, Repository<TblUser>>();
            builder.Services.AddScoped<IFacade<TblUser, UserModel>, Facade<TblUser, UserModel>>();
            //builder.Services.AddScoped<IRepository<TblUser>, Repository<TblUser>>();
            builder.Services.AddScoped<UserFacade, UserFacade>();

            builder.Services.AddScoped<IReadOnlyRepository<TblMiniMastAlreadyCompleted>, ReadOnlyRepository<TblMiniMastAlreadyCompleted>>();
            builder.Services.AddScoped<IRepository<TblMiniMastAlreadyCompleted>, Repository<TblMiniMastAlreadyCompleted>>();

            builder.Services.AddScoped<IReadOnlyRepository<TblMiniMastAlreadyCompleted>, ReadOnlyRepository<TblMiniMastAlreadyCompleted>>();
            builder.Services.AddScoped<IRepository<TblMiniMastAlreadyCompleted>, Repository<TblMiniMastAlreadyCompleted>>();

            builder.Services.AddScoped<IReadOnlyRepository<TblMiniMastAlreadyCompleted>, ReadOnlyRepository<TblMiniMastAlreadyCompleted>>();
            builder.Services.AddScoped<IRepository<TblMiniMastAlreadyCompleted>, Repository<TblMiniMastAlreadyCompleted>>();

            builder.Services.AddScoped<IReadOnlyRepository<TblSSYInspectionInProgress>, ReadOnlyRepository<TblSSYInspectionInProgress>>();
            builder.Services.AddScoped<IRepository<TblSSYInspectionInProgress>, Repository<TblSSYInspectionInProgress>>();

            builder.Services.AddScoped<IFacade<TblGrievance, GrievanceModel>, Facade<TblGrievance, GrievanceModel>>();
            builder.Services.AddScoped<GrievanceFacade, GrievanceFacade>();
            builder.Services.AddScoped<DistrictFacade, DistrictFacade>();
            builder.Services.AddScoped<BlockFacade, BlockFacade>();
            builder.Services.AddScoped<SiteFacade, SiteFacade>();
            builder.Services.AddScoped<InspectionIPFacade, InspectionIPFacade>();
            builder.Services.AddScoped<JJMAlreadyCompletedFacade, JJMAlreadyCompletedFacade>();
            builder.Services.AddScoped<OTJJMAlreadyCompletedFacade, OTJJMAlreadyCompletedFacade>();
            builder.Services.AddScoped<SSYAlreadyCompletedFacade, SSYAlreadyCompletedFacade>();
            builder.Services.AddScoped<RVEDDGAlreadyCompletedFacade, RVEDDGAlreadyCompletedFacade>();
            builder.Services.AddScoped<OTRVEDDGAlreadyCompletedFacade, OTRVEDDGAlreadyCompletedFacade>();
            builder.Services.AddScoped<HighMastAlreadyCompletedFacade, HighMastAlreadyCompletedFacade>();
            builder.Services.AddScoped<MiniMastAlreadyCompletedFacade, MiniMastAlreadyCompletedFacade>();
            builder.Services.AddScoped<BiogasAlreadyCompletedFacade, BiogasAlreadyCompletedFacade>();
            builder.Services.AddScoped<UsersFacade, UsersFacade>();
            builder.Services.AddScoped<SiteFacade, SiteFacade>();
            builder.Services.AddScoped<ProjectFacade, ProjectFacade>();
            builder.Services.AddScoped<VillageFacade, VillageFacade>();
            builder.Services.AddScoped<SSYInspectionIPFacade, SSYInspectionIPFacade>();
            builder.Services.AddScoped<SSYRegistrationFormFacade, SSYRegistrationFormFacade>();
            builder.Services.AddScoped<ComplaintManagementFacade, ComplaintManagementFacade>();
            builder.Services.AddScoped<SIUserFacade, SIUserFacade>();

            builder.Services.AddScoped<IReadOnlyRepository<TblDistrictandZonal>, ReadOnlyRepository<TblDistrictandZonal>>();
            builder.Services.AddScoped<IRepository<TblDistrictandZonal>, Repository<TblDistrictandZonal>>();

            builder.Services.AddScoped<IReadOnlyRepository<TblZonal>, ReadOnlyRepository<TblZonal>>();
            builder.Services.AddScoped<IRepository<TblZonal>, Repository<TblZonal>>();

            builder.Services.AddScoped<IReadOnlyRepository<TblOnGridPowerPlantAlreadyCompleted>, ReadOnlyRepository<TblOnGridPowerPlantAlreadyCompleted>>();
            builder.Services.AddScoped<IRepository<TblOnGridPowerPlantAlreadyCompleted>, Repository<TblOnGridPowerPlantAlreadyCompleted>>();


            builder.Services.AddScoped<IReadOnlyRepository<TblCommunityIrrigationAlreadyCompleted>, ReadOnlyRepository<TblCommunityIrrigationAlreadyCompleted>>();
            builder.Services.AddScoped<IRepository<TblCommunityIrrigationAlreadyCompleted>, Repository<TblCommunityIrrigationAlreadyCompleted>>();

            builder.Services.AddScoped<IReadOnlyRepository<TblCMGaonGangaYojnaAlreadyCompleted>, ReadOnlyRepository<TblCMGaonGangaYojnaAlreadyCompleted>>();
            builder.Services.AddScoped<IRepository<TblCMGaonGangaYojnaAlreadyCompleted>, Repository<TblCMGaonGangaYojnaAlreadyCompleted>>();

            builder.Services.AddScoped<CommunityIrrigationAlreadyCompletedFacade, CommunityIrrigationAlreadyCompletedFacade>();
            builder.Services.AddScoped<CMGaonGangaYojnaAlreadyCompletedFacade, CMGaonGangaYojnaAlreadyCompletedFacade>();
            builder.Services.AddScoped<OnGridPowerPlantAlreadyCompletedFacade, OnGridPowerPlantAlreadyCompletedFacade>();

            builder.Services.AddScoped<IReadOnlyRepository<TblAdminPanelUser>, ReadOnlyRepository<TblAdminPanelUser>>();
            builder.Services.AddScoped<IRepository<TblAdminPanelUser>, Repository<TblAdminPanelUser>>();
            builder.Services.AddScoped<AdminPanelUserFacade, AdminPanelUserFacade>();

            builder.Services.AddScoped<IReadOnlyRepository<TblSSYRegistration>, ReadOnlyRepository<TblSSYRegistration>>();
            builder.Services.AddScoped<IRepository<TblSSYRegistration>, Repository<TblSSYRegistration>>();

            builder.Services.AddScoped<IReadOnlyRepository<TblBankDetail>, ReadOnlyRepository<TblBankDetail>>();
            builder.Services.AddScoped<IRepository<TblBankDetail>, Repository<TblBankDetail>>();

            builder.Services.AddScoped<IReadOnlyRepository<TblSSYPaymentsMaster>, ReadOnlyRepository<TblSSYPaymentsMaster>>();
            builder.Services.AddScoped<IRepository<TblSSYPaymentsMaster>, Repository<TblSSYPaymentsMaster>>();

            builder.Services.AddScoped<IReadOnlyRepository<TblCaste>, ReadOnlyRepository<TblCaste>>();
            builder.Services.AddScoped<IRepository<TblCaste>, Repository<TblCaste>>();

            builder.Services.AddScoped<IReadOnlyRepository<TblPumpCapacity>, ReadOnlyRepository<TblPumpCapacity>>();
            builder.Services.AddScoped<IRepository<TblPumpCapacity>, Repository<TblPumpCapacity>>();

            builder.Services.AddScoped<IReadOnlyRepository<TblSolarPumpType>, ReadOnlyRepository<TblSolarPumpType>>();
            builder.Services.AddScoped<IRepository<TblSolarPumpType>, Repository<TblSolarPumpType>>();

            builder.Services.AddScoped<IReadOnlyRepository<TblPumpChoice>, ReadOnlyRepository<TblPumpChoice>>();
            builder.Services.AddScoped<IRepository<TblPumpChoice>, Repository<TblPumpChoice>>();

            builder.Services.AddScoped<IReadOnlyRepository<TblComplaintRegistration>, ReadOnlyRepository<TblComplaintRegistration>>();
            builder.Services.AddScoped<IRepository<TblComplaintRegistration>, Repository<TblComplaintRegistration>>();

            builder.Services.AddScoped<IReadOnlyRepository<TblComplaintAudit>, ReadOnlyRepository<TblComplaintAudit>>();
            builder.Services.AddScoped<IRepository<TblComplaintAudit>, Repository<TblComplaintAudit>>();

            builder.Services.AddScoped<IReadOnlyRepository<TblComplaintStatusHistory>, ReadOnlyRepository<TblComplaintStatusHistory>>();
            builder.Services.AddScoped<IRepository<TblComplaintStatusHistory>, Repository<TblComplaintStatusHistory>>();

            builder.Services.AddScoped<IReadOnlyRepository<TblComplaintAction>, ReadOnlyRepository<TblComplaintAction>>();
            builder.Services.AddScoped<IRepository<TblComplaintAction>, Repository<TblComplaintAction>>();

            builder.Services.AddScoped<IReadOnlyRepository<TblEscalateComplaint>, ReadOnlyRepository<TblEscalateComplaint>>();
            builder.Services.AddScoped<IRepository<TblEscalateComplaint>, Repository<TblEscalateComplaint>>();

            builder.Services.AddScoped<IReadOnlyRepository<TblSIUser>, ReadOnlyRepository<TblSIUser>>();
            builder.Services.AddScoped<IRepository<TblSIUser>, Repository<TblSIUser>>();

            builder.Services.AddScoped<IReadOnlyRepository<TblGrievanceForwarding>, ReadOnlyRepository<TblGrievanceForwarding>>();
            builder.Services.AddScoped<IRepository<TblGrievanceForwarding>, Repository<TblGrievanceForwarding>>();

            builder.Services.AddScoped<IReadOnlyRepository<TblGrievanceRevertionLog>, ReadOnlyRepository<TblGrievanceRevertionLog>>();
            builder.Services.AddScoped<IRepository<TblGrievanceRevertionLog>, Repository<TblGrievanceRevertionLog>>();

            builder.Services.AddScoped<IReadOnlyRepository<TblDeleteGrievanceLog>, ReadOnlyRepository<TblDeleteGrievanceLog>>();
            builder.Services.AddScoped<IRepository<TblDeleteGrievanceLog>, Repository<TblDeleteGrievanceLog>>();

        }

        private static void getApis(WebApplication app, IConfiguration configuration)
        {
            var otp = app.MapGroup("api/otp");
            otp.MapPost("/", (UserFacade facade, OtpRequestModel otpRequest, MtalkzSmsService smsService) =>
            {
                var res = facade.GetOtp(otpRequest);
                //GrievanceWAService obj = new(configuration);
                //obj.sendLoginOtp(res.Data.MobileNumber, res.Data.OtpValue);
                var otpStatus = smsService.SendLoginOtp(res.Data.MobileNumber, res.Data.OtpValue);
                return res;
            });

            var offline = app.MapGroup("api/sms");
            offline.MapPost("/", (UserFacade facade, OfflinePassModel model, MtalkzSmsService smsService) =>
            {
                //GrievanceWAService obj = new(configuration);
                //return obj.sendOfflinePassSMS(model);
                smsService.sendOfflinePassSMSAsync(model);

            });
            var offlinetest = app.MapGroup("api/sms1");
            offlinetest.MapGet("/", (UserFacade facade) =>
            {
                GrievanceWAService obj = new(configuration);

                //GrievanceWAService.sendOpenSMS("9135717859", "5");
                //obj.sendCloseSMS("9135717859", "5");
                //obj.sendAssignSMS("9135717859", "5");
                return facade.sendOfflinePassSMS();
            });
            var userLogin = app.MapGroup("api/login");
            userLogin.MapPost("/", (UserFacade facade, MobileLoginModel loginModel) =>
            {
                return facade.Activate(loginModel);
            });

            /*----------UserMappings---------------------------------------------------------------------*/
            var UserMap = app.MapGroup("api/user");
            UserMap.MapGet("/", (IReadOnlyRepository<TblUser> repository, [FromQuery(Name = "$filter")] string filter) =>
            {
                return string.IsNullOrWhiteSpace(filter) ? repository.ListAll() : repository.ListAll(ExpressionEx.ODataFiletrToLinqExpression<TblUser>(filter));
            });
            UserMap.MapGet("/count", (IReadOnlyRepository<TblUser> repository, [FromQuery(Name = "$filter")] string filter) =>
            {
                return string.IsNullOrWhiteSpace(filter) ? repository.ListAll().Count() : repository.ListAll(ExpressionEx.ODataFiletrToLinqExpression<TblUser>(filter)).Count();
            });
            UserMap.MapGet("/{id}", (IReadOnlyRepository<TblUser> repository, long id) =>
            {
                return repository.Get(id);
            });
            UserMap.MapPost("/", (IRepository<TblUser> repository, TblUser user) =>
            {
                return repository.Insert(user);
            });
            UserMap.MapPut("/", (IRepository<TblUser> repository, TblUser user) =>
            {
                return repository.Update(user);
            });
            UserMap.MapPatch("/", (IRepository<TblUser> repository, TblUser user) =>
            {
                return repository.Update(user);
            });
            UserMap.MapDelete("/{id}", (IRepository<TblUser> repository, long id) =>
            {
                repository.Delete(id);
                return id;
            });
            UserMap.MapGet("/List", (UsersFacade facade, [FromQuery] string UserName, [FromQuery] long DistrictId, [FromQuery] long UserId) =>
            {
                var userList = facade.ListofUsers(UserName, DistrictId, UserId);
                return userList;
            });
            UserMap.MapGet("/mobile={mobile}", (IRepository<TblUser> repository, string mobile) =>
            {
                return repository.ListAll(a => a.MobileNumber == mobile);
            });
            UserMap.MapGet("/UserListByZonal", (UsersFacade facade, [FromQuery] long UserId) =>
            {
                var userList = facade.GetUserListByZonal(UserId);
                return userList;
            });
            UserMap.MapGet("/UserProfile", (UsersFacade facade, [FromQuery] long UserId) =>
            {
                var userList = facade.GetUserProfile(UserId);
                return userList;
            });

            /*----------Admin Panel UserMappings---------------------------------------------------------------------*/
            var AdminPanelUserMap = app.MapGroup("api/AdminPaneluser");
            AdminPanelUserMap.MapGet("/", (IReadOnlyRepository<TblAdminPanelUser> repository, [FromQuery(Name = "$filter")] string filter) =>
            {
                var a = string.IsNullOrWhiteSpace(filter) ? repository.ListAll() : repository.ListAll(ExpressionEx.ODataFiletrToLinqExpression<TblAdminPanelUser>(filter));
                return a;
            });
            AdminPanelUserMap.MapGet("/count", (IReadOnlyRepository<TblAdminPanelUser> repository, [FromQuery(Name = "$filter")] string filter) =>
            {
                return string.IsNullOrWhiteSpace(filter) ? repository.ListAll().Count() : repository.ListAll(ExpressionEx.ODataFiletrToLinqExpression<TblAdminPanelUser>(filter)).Count();
            });
            AdminPanelUserMap.MapGet("/{id}", (IReadOnlyRepository<TblAdminPanelUser> repository, long id) =>
            {
                return repository.Get(id);
            });
            AdminPanelUserMap.MapPost("/", (IRepository<TblAdminPanelUser> repository, TblAdminPanelUser user) =>
            {
                return repository.Insert(user);
            });
            AdminPanelUserMap.MapPut("/", (IRepository<TblAdminPanelUser> repository, TblAdminPanelUser user) =>
            {
                return repository.Update(user);
            });
            AdminPanelUserMap.MapPatch("/", (IRepository<TblAdminPanelUser> repository, TblAdminPanelUser user) =>
            {
                return repository.Update(user);
            });
            AdminPanelUserMap.MapDelete("/{id}", (IRepository<TblAdminPanelUser> repository, long id) =>
            {
                repository.Delete(id);
                return id;
            });
            AdminPanelUserMap.MapGet("/admin/{Id}", (AdminPanelUserFacade facade, long Id) =>
            {
                var res = facade.AdminPanelUserDetail(Id);
                return res;
            });
            AdminPanelUserMap.MapGet("/admin/ListAll", (AdminPanelUserFacade facade) =>
            {
                var res = facade.AdminPanelUserList();
                return res;
            });


            /*----------RoleMappings---------------------------------------------------------------------*/
            var RoleMap = app.MapGroup("api/role");
            RoleMap.MapGet("/", (IReadOnlyRepository<TblRole> repository, [FromQuery(Name = "$filter")] string filter) =>
            {
                return string.IsNullOrWhiteSpace(filter) ? repository.ListAll() : repository.ListAll(ExpressionEx.ODataFiletrToLinqExpression<TblRole>(filter));
            });
            RoleMap.MapGet("/{id}", (IReadOnlyRepository<TblRole> repository, long id) =>
            {
                return repository.Get(id);
            });
            /*----------DistrictMappings---------------------------------------------------------------------*/
            var TblDistrict = app.MapGroup("api/district");
            TblDistrict.MapGet("/", (IReadOnlyRepository<TblDistrict> repository, [FromQuery(Name = "$filter")] string filter) =>
            {
                return string.IsNullOrWhiteSpace(filter) ? repository.ListAll().OrderBy(a => a.DistrictName) : repository.ListAll(ExpressionEx.ODataFiletrToLinqExpression<TblDistrict>(filter)).OrderBy(a => a.DistrictName);
            });
            TblDistrict.MapGet("/ListAll", (DistrictFacade facade, [FromQuery] long UserId) =>
            {
                return facade.ListAll(UserId);
            });
            TblDistrict.MapGet("/count", (IReadOnlyRepository<TblDistrict> repository, [FromQuery(Name = "$filter")] string filter) =>
            {
                return string.IsNullOrWhiteSpace(filter) ? repository.ListAll().Count() : repository.ListAll(ExpressionEx.ODataFiletrToLinqExpression<TblDistrict>(filter)).Count();
            });
            TblDistrict.MapGet("/{id}", (IReadOnlyRepository<TblDistrict> repository, long id) =>
            {
                return repository.Get(id);
            });
            TblDistrict.MapPost("/", (IRepository<TblDistrict> repository, TblDistrict district) =>
            {
                return repository.Insert(district);
            });
            TblDistrict.MapGet("/grievance", (IReadOnlyRepository<TblDistrict> repository, IReadOnlyRepository<TblGrievance> grievanceRepo, [FromQuery(Name = "$filter")] string filter) =>
            {
                //var grievanceData = grievanceRepo.ListAll();
                var grievanceData = grievanceRepo.ListAll(g => g.IsDeleted == false);
                var districts = repository.ListAll();
                List<AreaBasedGrievanceCountModel> result = new List<AreaBasedGrievanceCountModel>();
                if (filter.ToLower() == "total")
                {
                    result = districts.Select(d => new AreaBasedGrievanceCountModel { Id = d.Id, AreaName = d.DistrictName, GrievanceCount = grievanceData.Where(g => g.DistrictId == d.Id && g.IsDeleted == false)?.Count() }).ToList();
                }
                else
                {
                    //result = districts.Select(d => new AreaBasedGrievanceCountModel { Id = d.Id, AreaName = d.DistrictName, GrievanceCount = grievanceData.Where(g => g.DistrictId == d.Id && g.GrievanceStatus.Equals(filter))?.Count() }).ToList();
                    result = districts.Select(d => new AreaBasedGrievanceCountModel
                    {
                        Id = d.Id,
                        AreaName = d.DistrictName,
                        GrievanceCount = grievanceData.Where(g => g.DistrictId == d.Id && g.GrievanceStatus != null && g.GrievanceStatus.Equals(filter, StringComparison.OrdinalIgnoreCase)).Count()
                    }).ToList();

                }
                return result;
            });
            TblDistrict.MapGet("/DistrictGrievance", (GrievanceFacade facade, [FromQuery] string Status, [FromQuery] long UserId) =>
            {
                return facade.GetDistrictGrievance(Status, UserId);
            });

            TblDistrict.MapGet("/AdminPanelDistrictList", (DistrictFacade facade, [FromQuery] long UserId) =>
            {
                return facade.AdminPanelDistrictList(UserId);
            });
            /*----------BlockMappings---------------------------------------------------------------------*/
            var BlockMap = app.MapGroup("api/block");
            BlockMap.MapGet("/", (IReadOnlyRepository<TblBlock> repository, [FromQuery(Name = "$filter")] string filter) =>
            {
                return string.IsNullOrWhiteSpace(filter) ? repository.ListAll().OrderBy(a => a.BlockName) : repository.ListAll(ExpressionEx.ODataFiletrToLinqExpression<TblBlock>(filter)).OrderBy(a => a.BlockName);
            });
            BlockMap.MapGet("/count", (IReadOnlyRepository<TblBlock> repository, [FromQuery(Name = "$filter")] string filter) =>
            {
                return string.IsNullOrWhiteSpace(filter) ? repository.ListAll().Count() : repository.ListAll(ExpressionEx.ODataFiletrToLinqExpression<TblBlock>(filter)).Count();
            });
            BlockMap.MapPost("/", (IRepository<TblBlock> repository, TblBlock block) =>
            {
                return repository.Insert(block);
            });
            BlockMap.MapGet("/{id}", (IReadOnlyRepository<TblBlock> repository, long id) =>
            {
                return repository.Get(id);
            });
            BlockMap.MapGet("/grievance", (BlockFacade facade, [FromQuery] long DistrictId, [FromQuery] string StatusName) =>
            {
                var res = facade.BlockWiseGrivence(DistrictId, StatusName);
                return res;
            });
            BlockMap.MapGet("/ListAll", (BlockFacade facade, [FromQuery] long UserId) =>
            {
                return facade.ListAll(UserId);
            });
            /*----------ProjectMappings---------------------------------------------------------------------*/
            var ProjectMap = app.MapGroup("api/project");

            ProjectMap.MapGet("/", (IReadOnlyRepository<TblProject> repository, [FromQuery(Name = "$filter")] string filter) =>
            {
                return string.IsNullOrWhiteSpace(filter) ? repository.ListAll() : repository.ListAll(ExpressionEx.ODataFiletrToLinqExpression<TblProject>(filter));
            });
            ProjectMap.MapPost("/", (IRepository<TblProject> repository, TblProject project) =>
            {
                return repository.Insert(project);
            });
            ProjectMap.MapGet("/{id}", (IReadOnlyRepository<TblProject> repository, long id) =>
            {
                return repository.Get(id);
            });
            ProjectMap.MapGet("/SIProjectList", (ProjectFacade facade, [FromQuery] long DistrictId, [FromQuery] long ProjectId) =>
            {
                var projects = facade.workingProjectList(DistrictId, ProjectId);
                return projects;
            });
            ProjectMap.MapGet("/SIWiseProjectList", (ProjectFacade facade, [FromQuery] long DistrictId, [FromQuery] long ProjectId, [FromQuery] long SIId, [FromQuery] bool IsSystemWorking) =>
            {
                var projects = facade.SIWiseProjectList(DistrictId, ProjectId, SIId, IsSystemWorking);
                return projects;
            });
            ProjectMap.MapGet("/DistrictWiseFilteredProjectList", (ProjectFacade facade, [FromQuery] long DistrictId, [FromQuery] long ProjectId, [FromQuery] DateTime startDate, [FromQuery] DateTime endDate, [FromQuery] string ReportType) =>
            {
                var projects = facade.DistrictWiseFilteredProjectList(DistrictId, ProjectId, startDate, endDate, ReportType);
                return projects;
            });
            ProjectMap.MapGet("/DistrictWiseProjectList", (ProjectFacade facade, [FromQuery] long DistrictId, [FromQuery] long ProjectId, [FromQuery] string ReportType) =>
            {
                var projects = facade.DistrictWiseProjectList(DistrictId, ProjectId, ReportType);
                return projects;
            });
            ProjectMap.MapGet("/DistrictBasedProjectCount", (ProjectFacade facade, [FromQuery] long UserId, [FromQuery] long ProjectId, [FromQuery] string ReportType) =>
            {
                var projects = facade.GetDistrictProjectCount(UserId, ProjectId, ReportType);
                return projects;
            });
            ProjectMap.MapGet("/DistrictBasedAllProjectCount", (ProjectFacade facade, [FromQuery] long UserId, [FromQuery] DateTime startDate, [FromQuery] DateTime endDate, [FromQuery] int filterStatus) =>
            {
                var projects = facade.GetDistrictWiseAllProjectCount(UserId, startDate, endDate, filterStatus);
                return projects;
            });
            ProjectMap.MapGet("/DateWiseDistrictBasedProjectCount", (ProjectFacade facade, [FromQuery] long UserId, [FromQuery] long ProjectId, [FromQuery] DateTime startDate, [FromQuery] DateTime endDate, [FromQuery] string ReportType) =>
            {
                var projects = facade.GetDateWiseDistrictProjectCount(UserId, ProjectId, startDate, endDate, ReportType);
                return projects;
            });
            //Admin
            ProjectMap.MapGet("/DistrictBasedAllProjectCountAdmin", (ProjectFacade facade, [FromQuery] long UserId, [FromQuery] DateTime startDate, [FromQuery] DateTime endDate, [FromQuery] int filterStatus, [FromQuery] long WorkingStatus) =>
            {
                var projects = facade.GetDistrictWiseAllProjectCountAdmin(UserId, startDate, endDate, filterStatus, WorkingStatus);
                return projects;
            });

            ProjectMap.MapGet("/DistrictBasedAllProjectCountListAdmin", (ProjectFacade facade, [FromQuery] long ProjectId, [FromQuery] long DistrictId, [FromQuery] long UserId, [FromQuery] DateTime startDate, [FromQuery] DateTime endDate, [FromQuery] int filterStatus, [FromQuery] long WorkingStatus) =>
            {
                var projects = facade.GetDistrictWiseAllProjectCountListAdmin(ProjectId, DistrictId, startDate, endDate, UserId, filterStatus, WorkingStatus);
                return projects;
            });

            ProjectMap.MapGet("/DateWiseMonitoredProjectList", (ProjectFacade facade, [FromQuery] long UserId, [FromQuery] long ProjectId, [FromQuery] DateTime startDate, [FromQuery] DateTime endDate, [FromQuery] int filterStatus, [FromQuery] string ReportType) =>
            {
                var projects = facade.GetMonitoredProjectList(UserId, ProjectId, startDate, endDate, filterStatus, ReportType);
                return projects;
            });

            ProjectMap.MapGet("/DistrictWiseMonitoredProjectList", (ProjectFacade facade, [FromQuery] long UserId, long DistrictId, [FromQuery] long ProjectId, [FromQuery] DateTime startDate, [FromQuery] DateTime endDate, [FromQuery] int filterStatus, [FromQuery] string ReportType) =>
            {
                var projects = facade.GetDistrictWiseMonitoredProjectList(UserId, DistrictId, ProjectId, startDate, endDate, filterStatus, ReportType);
                return projects;
            });
            ProjectMap.MapGet("/UserActivityCount", (ProjectFacade facade, [FromQuery] long DistrictId, [FromQuery] DateTime startDate, [FromQuery] DateTime endDate) =>
            {
                var projects = facade.GetUserActivity(DistrictId, startDate, endDate);
                return projects;
            });
            //Admin
            ProjectMap.MapGet("/ProjectDetailwithCount", (ProjectFacade facade, [FromQuery] long ParentId, [FromQuery] long UserId) =>
            {
                var projects = facade.GetVwProjectDetailwithCount(ParentId, UserId);

                return projects;
            });

            ProjectMap.MapGet("/ShowProjectReport", (ProjectFacade facade, [FromQuery] long ProjectId, [FromQuery] long DistrictId, [FromQuery] DateTime StartDate, [FromQuery] DateTime EndDate, [FromQuery] long UserId) =>
            {
                var projects = facade.ShowProjectReportList(ProjectId, DistrictId, StartDate, EndDate, UserId);
                return projects;
            });

            ProjectMap.MapGet("/DownloadProjectReport", (ProjectFacade facade, [FromQuery] long ProjectId, [FromQuery] long DistrictId, [FromQuery] DateTime StartDate, [FromQuery] DateTime EndDate, [FromQuery] long UserId) =>
            {
                var projects = facade.DownloadProjectReport(ProjectId, DistrictId, StartDate, EndDate, UserId);
                return projects;
            });

            ProjectMap.MapGet("/UserListWithProjectCount", (ProjectFacade facade, [FromQuery] long LoggedInUser, [FromQuery] long DistrictId, [FromQuery] long BlockId, [FromQuery] long UserId, [FromQuery] DateTime StartDate, [FromQuery] DateTime EndDate, long FilterStatus) =>
            {
                var projects = facade.GetUserWiseAllProjectCountAdmin(LoggedInUser, DistrictId, BlockId, UserId, StartDate, EndDate, FilterStatus);
                return projects;
            });
            ProjectMap.MapGet("/UserWiseProjectWiseList", (ProjectFacade facade, [FromQuery] long UserId, [FromQuery] long ProjectId, [FromQuery] int filterStatus, [FromQuery] DateTime StartDate, [FromQuery] DateTime EndDate) =>
            {
                var projects = facade.GetUserWiseProjectWiseList(UserId, ProjectId, filterStatus, StartDate, EndDate);
                return projects;
            });
            /*----------VillageMappings---------------------------------------------------------------------*/

            var VillageMap = app.MapGroup("api/village");
            VillageMap.MapGet("/", (IReadOnlyRepository<TblVillage> repository, [FromQuery(Name = "$filter")] string filter) =>
            {
                return string.IsNullOrWhiteSpace(filter) ? repository.ListAll().OrderBy(a => a.VillageName) : repository.ListAll(ExpressionEx.ODataFiletrToLinqExpression<TblVillage>(filter)).OrderBy(a => a.VillageName);
            });
            VillageMap.MapGet("/count", (IReadOnlyRepository<TblVillage> repository, [FromQuery(Name = "$filter")] string filter) =>
            {
                return string.IsNullOrWhiteSpace(filter) ? repository.ListAll().Count() : repository.ListAll(ExpressionEx.ODataFiletrToLinqExpression<TblVillage>(filter)).Count();
            });
            VillageMap.MapPost("/", (IRepository<TblVillage> repository, TblVillage village) =>
            {
                return repository.Insert(village);
            });
            VillageMap.MapGet("/{id}", (IReadOnlyRepository<TblVillage> repository, long id) =>
            {
                return repository.Get(id);
            });
            VillageMap.MapGet("/ListAll", (VillageFacade facade, [FromQuery] long UserId) =>
            {
                return facade.ListAll(UserId);
            });
            /*----------SiteMappings---------------------------------------------------------------------*/
            var SiteMap = app.MapGroup("api/site");
            SiteMap.MapGet("/", (IReadOnlyRepository<TblSite> repository, [FromQuery(Name = "$filter")] string filter) =>
            {
                return string.IsNullOrWhiteSpace(filter) ? repository.ListAll().OrderBy(a => a.SiteName) : repository.ListAll(ExpressionEx.ODataFiletrToLinqExpression<TblSite>(filter)).OrderBy(a => a.SiteName);
            });
            SiteMap.MapPost("/", (IRepository<TblSite> repository, TblSite site) =>
            {
                return repository.Insert(site);
            });
            SiteMap.MapGet("/{id}", (IReadOnlyRepository<TblSite> repository, long id) =>
            {
                return repository.Get(id);
            });
            SiteMap.MapGet("/List", (SiteFacade facade, [FromQuery] long DistrictId, [FromQuery] long BlockId, [FromQuery] long VillageId) =>
            {
                var grievance = facade.ListofSites(DistrictId, BlockId, VillageId);
                return grievance;
            });
            SiteMap.MapGet("/ListAll", (SiteFacade facade, [FromQuery] long UserId) =>
            {
                return facade.ListAll(UserId);
            });
            SiteMap.MapGet("/ProjectId/{ProjectId}", (ProjectFacade facade, long ProjectId) =>
            {
                return facade.GetSiteByProject(ProjectId);
            });
            SiteMap.MapGet("/VillageSites", (SiteFacade facade, [FromQuery] long VillageId) =>
            {
                var res = facade.VillageSiteList(VillageId);
                return res;
            });

            /*----------SiteProjectMappings---------------------------------------------------------------------*/
            var SiteProjectMap = app.MapGroup("api/siteproject");
            SiteProjectMap.MapGet("/", (IReadOnlyRepository<TblSiteProject> repository, [FromQuery(Name = "$filter")] string filter) =>
            {
                return string.IsNullOrWhiteSpace(filter) ? repository.ListAll() : repository.ListAll(ExpressionEx.ODataFiletrToLinqExpression<TblSiteProject>(filter));
            });
            SiteProjectMap.MapGet("/count", (IReadOnlyRepository<TblSiteProject> repository, [FromQuery(Name = "$filter")] string filter) =>
            {
                return string.IsNullOrWhiteSpace(filter) ? repository.ListAll().Count() : repository.ListAll(ExpressionEx.ODataFiletrToLinqExpression<TblSiteProject>(filter)).Count();
            });
            SiteProjectMap.MapPost("/", (IRepository<TblSiteProject> repository, TblSiteProject site) =>
            {
                return repository.Insert(site);
            });
            SiteProjectMap.MapGet("/{id}", (IReadOnlyRepository<TblSiteProject> repository, long id) =>
            {
                return repository.Get(id);
            });
            /*----------StageMappings---------------------------------------------------------------------*/
            var StageMap = app.MapGroup("api/stage");
            StageMap.MapGet("/", (IReadOnlyRepository<TblStage> repository, [FromQuery(Name = "$filter")] string filter) =>
            {
                return string.IsNullOrWhiteSpace(filter) ? repository.ListAll() : repository.ListAll(ExpressionEx.ODataFiletrToLinqExpression<TblStage>(filter));
            });
            StageMap.MapPost("/", (IRepository<TblStage> repository, TblStage stage) =>
            {
                return repository.Insert(stage);
            });
            StageMap.MapGet("/{id}", (IReadOnlyRepository<TblStage> repository, long id) =>
            {
                return repository.Get(id);
            });
            /*----------GrievanceMappings---------------------------------------------------------------------*/
            var GrievanceMap = app.MapGroup("api/grievance");
            GrievanceMap.MapGet("/count", (IReadOnlyRepository<TblGrievance> repository, [FromQuery(Name = "$filter")] string filter) =>
            {
                var grievanceData = repository.ListAll();
                GrievanceCountModel result = new();
                result.TotalGrievanceCount = grievanceData.Count();
                result.OpenGrievanceCount = grievanceData.Where(g => g.GrievanceStatus.Equals("Open")).Count();
                result.InProgressGrievanceCount = grievanceData.Where(g => g.GrievanceStatus.Equals("InProgress")).Count();
                result.VerifiedGrievanceCount = grievanceData.Where(g => g.GrievanceStatus.Equals("Verified")).Count();
                result.ClosedGrievanceCount = grievanceData.Where(g => g.GrievanceStatus.Equals("Closed")).Count();
                return result;

                //var grievanceData = repository.ListAll();
                //var activeGrievances = grievanceData.Where(g => g.IsDeleted == false);
                //GrievanceCountModel result = new();
                //result.TotalGrievanceCount = activeGrievances.Count();
                //result.OpenGrievanceCount = activeGrievances.Count(g => g.GrievanceStatus == "Open");
                //result.InProgressGrievanceCount = activeGrievances.Count(g => g.GrievanceStatus == "InProgress");
                //result.VerifiedGrievanceCount = activeGrievances.Count(g => g.GrievanceStatus == "Verified");
                //result.ClosedGrievanceCount = activeGrievances.Count(g => g.GrievanceStatus == "Closed");
                //return result;
            });
            GrievanceMap.MapGet("/GrievanceCount", (GrievanceFacade facade, [FromQuery] long UserId) =>
            {
                return facade.GetGrievanceCount(UserId);
            });
            GrievanceMap.MapGet("/GrievanceGlanceCount", (GrievanceFacade facade, [FromQuery] long UserId, [FromQuery] DateTime startDate, [FromQuery] DateTime endDate) =>
            {
                return facade.GetGrievanceCount(UserId, startDate, endDate);
            });
            GrievanceMap.MapGet("/GrievanceDatewiseList", (GrievanceFacade facade, [FromQuery] long UserId, [FromQuery] DateTime startDate, [FromQuery] DateTime endDate) =>
            {
                return facade.GetDateWiseGrievanceList(UserId, startDate, endDate);
            });
            GrievanceMap.MapGet("/List", (GrievanceFacade facade, [FromQuery] long DistrictId, [FromQuery] long BlockId) =>
            {
                var Glist = facade.listModels(DistrictId, BlockId);
                return Glist;
            });
            GrievanceMap.MapGet("/Id/{id}", (GrievanceFacade facade, long id) =>
            {
                var grievance = facade.GrievanceDetailByid(id);

                return grievance;
            });
            GrievanceMap.MapGet("Mobile/Id/{id}", (GrievanceFacade facade, long id) =>
            {
                var grievance = facade.GrievanceDetailByIdMobile(id);

                return grievance;
            });
            GrievanceMap.MapGet("/site", (GrievanceFacade facade, [FromQuery] long SiteId, [FromQuery] long BlockId, [FromQuery] string StatusName) =>
            {
                var res = facade.SiteWiseGrivence(SiteId, BlockId, StatusName);
                return res;
            });
            GrievanceMap.MapGet("/Track", (GrievanceFacade facade, [FromQuery] long UserId) =>
            {
                var res = facade.TrackingGrievance(UserId);
                return res;
            });
            GrievanceMap.MapGet("/", (IReadOnlyRepository<TblGrievance> repository, [FromQuery(Name = "$filter")] string filter) =>
            {
                return string.IsNullOrWhiteSpace(filter) ? repository.ListAll() : repository.ListAll(ExpressionEx.ODataFiletrToLinqExpression<TblGrievance>(filter));
            });
            GrievanceMap.MapPost("/", (IRepository<TblGrievance> repository, IRepository<TblUser> user,IRepository<TblSite> site, IRepository<TblDistrict> district, IRepository <TblProject> project, TblGrievance grievance, GrievanceWAService waService, MtalkzSmsService smsService) =>
            {
                // Temporarily store the byte[] data
                var byteData = GrievanceFacade.ExtractByteData(grievance);

                // Compress each byte[] image data before saving it to the database or disk
                var compressedByteData = ProjectFacade.CompressByteData(byteData);

                // Clear all byte[] properties before saving to the database
                GrievanceFacade.ClearByteProperties(grievance);

                // Insert the modified grievance object (without byte[] properties) into the database
                TblGrievance var = repository.Insert(grievance);

                // Define the base directory inside the "ImageFolder"
                string baseDirectory = Path.Combine("ImageFolder", "GrievanceImages");

                // Ensure the base directory exists
                if (!Directory.Exists(baseDirectory))
                {
                    Directory.CreateDirectory(baseDirectory);
                }

                // Save the temporarily stored byte[] data to subfolders
                GrievanceFacade.SaveByteColumnsToSubfolders(compressedByteData, baseDirectory, var.Id);

                //Call SMS Service
                //waService.sendOpenSMS(var.MobileNumber.ToString(), var.Id.ToString());  //for Whatsp Service
                smsService.sendOpenSMS(var.MobileNumber.ToString(), var.Id.ToString());


                var diMobileNumber = user.Get(d => d.IsDistrictIncharge == grievance.DistrictId).MobileNumber;

                var siteName = "";

                if (grievance.SiteId == 0)
                {
                    siteName = grievance.SSYSite;
                }
                else
                {
                    siteName = site.Get(d => d.Id == grievance.SiteId).SiteName;
                }
                var districtName = district.Get(d => d.Id == grievance.DistrictId).DistrictName;
                var projectName = project.Get(d => d.Id == grievance.ProjectId).ProjectName;

                if (diMobileNumber != null)
                {
                    //waService.sendGrievanceSMSToDI(mobileNumber, var.Id.ToString()); // for send wtsp to District Incharge
                    smsService.sendGrievanceSMSToDI(var.Id.ToString(),diMobileNumber, districtName,siteName,projectName,grievance);
                }
                return var;
            });
            GrievanceMap.MapGet("/{id}", (IReadOnlyRepository<TblGrievance> repository, long id) =>
            {
                //return repository.Get(id);

                // Get the grievance data from the repository (database)
                //var grievance = repository.Get(id);
                var grievance = repository.Get(g => g.Id == id && g.IsDeleted == false);


                if (grievance != null)
                {
                    // Define the base directory inside the "ImageFolder"
                    string baseDirectory = Path.Combine("ImageFolder", "GrievanceImages");

                    // Load the images from the respective subfolders and populate the grievance object
                    GrievanceFacade.LoadByteColumnsFromSubfolders(grievance, baseDirectory);
                }

                return grievance;
            });
            GrievanceMap.MapPatch("/", (IRepository<TblGrievance> repository, IRepository<TblGrievanceForwarding> fgRepository, TblGrievance grievance,MtalkzSmsService smsService, IRepository<TblSite> site, IRepository<TblDistrict> district, IRepository<TblProject> project) =>
            {
                var res = repository.Get(grievance.Id);
                var siteName = "";

                if (res.SiteId == 0)
                {
                    siteName = res.SSYSite;
                }
                else
                {
                    siteName = site.Get(d => d.Id == res.SiteId).SiteName;
                }

                var districtName = district.Get(d => d.Id == res.DistrictId).DistrictName;
                var projectName = project.Get(d => d.Id == res.ProjectId).ProjectName;

                //grievance.FaultImage = null;

                // Extract MobilePhoto and CertificatePhoto from the updated grievance
                var byteData = GrievanceFacade.ExtractByteData(grievance);
                // Compress the image data
                //var compressedByteData = ProjectFacade.CompressByteData(byteData);
                // Clear all byte[] properties in the grievance object
                GrievanceFacade.ClearByteProperties(grievance);
                // Update the grievance record in the database
                TblGrievance response = repository.Update(grievance);

                if (response.IsForwardedToZO == true && response.IsClosedByDO == true)
                {
                    var forwardGrievance = fgRepository.Get( g => g.GrievanceId == grievance.Id);
                    forwardGrievance.ForwardedGrievanceStatus = "10";
                    fgRepository.Update(forwardGrievance);
                }


                // Define the base directory
                string baseDirectory = Path.Combine("ImageFolder", "GrievanceImages");
                GrievanceFacade.SaveByteColumnsToSubfolders(byteData, baseDirectory, response.Id);

                if (res.OpenDate == null)
                {
                    //GrievanceWAService obj = new(configuration);
                    //GrievanceSMSService.sendAssignSMS(grievance.AssignedToNumber, grievance.Id.ToString());
                    //obj.sendAssignSMS(response.AssignedToNumber, response.Id.ToString());
                    smsService.SendAssignedMsgToTechnician(response.AssignedToNumber, response.ApplicantName, response.MobileNumber, response.FaultRemark, siteName, districtName, projectName, response.Id.ToString());
                }

                return response;
            });
            GrievanceMap.MapPost("/SendGrievanceOTP", (IRepository<TblGrievance> repository, OtpRequestModel otpRequest, MtalkzSmsService smsService) =>
            {
                //GrievanceWAService obj = new(configuration);
                //return obj.sendGrievanceOTPSMS(otpRequest);
                //return obj.sendGrievanceOTPSMS(otpRequest.MobileNumber, otpRequest.OtpValue);

                smsService.sendGrievanceOTPSMS(otpRequest.MobileNumber, otpRequest.OtpValue);
                //return GrievanceWAService.sendGrievanceOTPSMS(otpRequest);
            });

            GrievanceMap.MapGet("/SendUpdateGrievanceOTP", (IRepository<TblGrievance> repository, IRepository<TblSIUser> SIUserRepository, [FromQuery] long GrievanceId, MtalkzSmsService smsService, IRepository<TblSite> site, IRepository<TblDistrict> district, IRepository<TblProject> project, IRepository<SystemIntegrator> systemIntegrator, IRepository<TblUser> user) =>
            {
                var response = repository.Get(GrievanceId);

                var siteName = "";

                if (response.SiteId == 0)
                {
                    siteName = response.SSYSite;
                }
                else
                {
                    siteName = site.Get(d => d.Id == response.SiteId).SiteName;
                }
                var districtName = district.Get(d => d.Id == response.DistrictId).DistrictName;
                var projectName = project.Get(d => d.Id == response.ProjectId).ProjectName;
                var siName = systemIntegrator.Get(d => d.Id == response.SIId).SIName;
                var technicianName = user.Get(d => d.Id == response.AssignedTo).UserName;
                var diMobileNumber = user.Get(d => d.IsDistrictIncharge == response.DistrictId).MobileNumber;


                if (response != null)
                {
                    if (response.IsAssign == true && response.GrievanceStatus == "InProgress" && response.SIClosedDate == null && response.SITimeWorkingStatus == false && response.ComplaintVerificationDate != null && response.SiIsAssign == true)
                    {
                        GrievanceWAService obj = new(configuration);
                        var SIUsers = SIUserRepository.ListAll().Where(a => a.SIId == response.SIId).ToList();

                        if (SIUsers.Any())
                        {
                            foreach (var SI in SIUsers)
                            {
                                smsService.SendAssignedMsgToSI(SI.MobileNumber, response.ApplicantName, response.MobileNumber, response.FaultRemark, siteName, districtName, projectName, response.Id.ToString());
                            }
                        }
                    }
                    else if (response.IsAssign == true && response.GrievanceStatus == "InProgress" && response.SIClosedDate != null && response.SITimeWorkingStatus == true && response.SITimeSystemWorkingStatus == "पूर्णतः कार्यशील")
                    {
                        //GrievanceWAService obj = new(configuration);
                        //obj.SendSICompleteMsgToTechnician(response.AssignedToNumber, response.Id.ToString());

                        //here we will send message to the Technician that SI has completed their work and also send the message to the District Incharge
                        smsService.SendSICompleteMsgToTechnician(response.AssignedToNumber, response.Id.ToString(), siName);
                        smsService.SendSICompleteMsgToDI(diMobileNumber, response.Id.ToString(), siName);

                    }
                    else if (response.IsAssign == false && response.GrievanceStatus == "Verified" && response.VerifyDate != null && response.SIClosedDate != null && response.SITimeWorkingStatus == true && response.CloseDate == null)
                    {
                        //Here send the Message to the District Incharge that Technician has verified the Grievance that is after completing by the SYstem Integrator
                        smsService.SendVerifiedMsgToDI(response.Id.ToString(), diMobileNumber, siName, technicianName);

                    }
                    else if (response.OpenDate != null && response.VerifyDate != null && response.CloseDate != null && response.GrievanceStatus == "Closed" && response.RejectionStatus == 1)
                    {
                        GrievanceWAService obj = new(configuration);
                        obj.sendRejectSMS(response.MobileNumber, response.Id.ToString(), response.VerifyComment);
                    }
                    else if (response.OpenDate != null && response.VerifyDate != null && response.CloseDate != null && response.GrievanceStatus == "Closed")
                    {
                        //GrievanceWAService obj = new(configuration);
                        //obj.sendCloseSMS(response.MobileNumber, response.Id.ToString());
                        smsService.sendCloseSMS(response.MobileNumber, response.Id.ToString());
                    }
                    else if (response.OpenDate != null && response.ComplaintVerificationDate != null && response.VerifyDate == null && response.CloseDate == null && response.GrievanceStatus == "InProgress" && response.RejectionStatus == 0)
                    {
                        GrievanceWAService obj = new(configuration);
                        //obj.sendRejectSMS(response.MobileNumber, response.Id.ToString(), response.VerifyComment);

                        //Here we will send the Assign Message to System Integrator
                    }
                    else if (response.IsAssign == true && response.GrievanceStatus == "InProgress" && response.SIClosedDate == null)
                    {
                        //GrievanceWAService obj = new(configuration);
                        //obj.sendAssignSMS(response.AssignedToNumber, response.Id.ToString());
                        //smsService.SendAssignedMsgToTechnician(response.AssignedToNumber, response.ApplicantName, response.MobileNumber, response.FaultRemark, siteName, districtName, projectName, response.Id.ToString());
                    }
                }
            });

            GrievanceMap.MapGet("/NotClosedGrievance", (GrievanceFacade facade, [FromQuery] long SiteId, [FromQuery] long BlockId, [FromQuery] string StatusName) =>
            {
                var res = facade.SiteWiseGrivence(SiteId, BlockId, StatusName);
                return res;
            });
            GrievanceMap.MapGet("/SIAssignedGrievance", (GrievanceFacade facade, [FromQuery] long SIId) =>
            {
                var res = facade.SIAssignedGrievanceListMobile(SIId);
                return res;
            });
            GrievanceMap.MapGet("/CheckGrievanceExist", (GrievanceFacade facade, [FromQuery] long DistrictId, [FromQuery] long BlockId, [FromQuery] long VillageId, [FromQuery] long SiteId,
                [FromQuery] long ProjectId, [FromQuery] string MobileNumber, [FromQuery] string ssySite) =>
            {
                var grievance = facade.CheckGrievanceExist(DistrictId, BlockId, VillageId, SiteId, ProjectId, MobileNumber, ssySite);

                return grievance;
            });
            //---------Admin------
            GrievanceMap.MapGet("/admin/GetGrievanceList", (GrievanceFacade facade, [FromQuery] long DistrictId, [FromQuery] long BlockId, [FromQuery] long VillageId,
                [FromQuery] long SIId, [FromQuery] long UserId, [FromQuery] long WorkingStatus, [FromQuery] long filterStatus, [FromQuery] DateTime StartDate, [FromQuery] DateTime EndDate) =>
            {
                var Glist = facade.GetGrievanceList(DistrictId, BlockId, VillageId, SIId, UserId, WorkingStatus, filterStatus, StartDate, EndDate);
                return Glist;
            });
            GrievanceMap.MapGet("/admin/GetGrievanceGlanceCount", (GrievanceFacade facade) =>
            {
                var Glist = facade.GetGrievanceGlanceCount();
                return Glist;
            });
            GrievanceMap.MapGet("/admin/GetGrievanceGlanceByDistrict", (GrievanceFacade facade, [FromQuery] long DistrictId) =>
            {
                var Glist = facade.GetGrievanceGlanceByDistrict(DistrictId);
                return Glist;
            });
            GrievanceMap.MapGet("/admin/GetGrievanceGlanceListAdmin", (GrievanceFacade facade, [FromQuery] long DistrictId, [FromQuery] long TotalComplaint, [FromQuery] long ResolvedComplaint,
                [FromQuery] long ComplaintLess30Days, [FromQuery] long PendingDOLessThan30Days, [FromQuery] long PendingZOLessThan30Days, [FromQuery] long PendingHOLessThan30Days,
                [FromQuery] long ComplaintMore30Days, [FromQuery] long PendingDOMoreThan30Days, [FromQuery] long PendingZOMoreThan30Days, [FromQuery] long PendingHOMoreThan30Days,
                [FromQuery] long TotalPendingComplaint) =>
            {
                var Glist = facade.GetDistrictWiseGlanceList(DistrictId, TotalComplaint, ResolvedComplaint,
                    ComplaintLess30Days, PendingDOLessThan30Days, PendingZOLessThan30Days, PendingHOLessThan30Days,
                    ComplaintMore30Days, PendingDOMoreThan30Days, PendingZOMoreThan30Days, PendingHOMoreThan30Days,
                    TotalPendingComplaint);
                return Glist;
            });
            GrievanceMap.MapGet("/admin/GetGrievanceGlanceList", (GrievanceFacade facade, [FromQuery] long DistrictId, [FromQuery] long TotalComplaint, [FromQuery] long ResolvedComplaint,
                [FromQuery] long ComplaintLess30Days, [FromQuery] long ComplaintMore30Days, [FromQuery] long TotalPendingComplaint) =>
            {
                var Glist = facade.GetDistrictWiseGlanceListMobile(DistrictId, TotalComplaint, ResolvedComplaint, ComplaintLess30Days, ComplaintMore30Days, TotalPendingComplaint);
                return Glist;
            });

            GrievanceMap.MapGet("/admin/GrievanceListNotification", (GrievanceFacade facade, [FromQuery] long UserId) =>
            {
                var Glist = facade.GrievanceListNotification(UserId);
                return Glist;
            });

            GrievanceMap.MapGet("/admin/GrievanceAnalytics", (GrievanceFacade facade) =>
            {
                var Glist = facade.GrievanceAnalyticsData();
                return Glist;
            });
            GrievanceMap.MapGet("/admin/DownloadGrievanceList", (GrievanceFacade facade, [FromQuery] long DistrictId, [FromQuery] long BlockId, [FromQuery] long VillageId, [FromQuery] long SIId,
                [FromQuery] long UserId, [FromQuery] long WorkingStatus, [FromQuery] long filterStatus, [FromQuery] DateTime StartDate, [FromQuery] DateTime EndDate) =>
            {
                var res = facade.DownloadGrievanceList(DistrictId, BlockId, VillageId, SIId, UserId, WorkingStatus, filterStatus, StartDate, EndDate);
                return res;
            });
            GrievanceMap.MapGet("/admin/StepBackGrievance", (GrievanceFacade facade, [FromQuery] long GrievanceId, [FromQuery] string GrievanceStatus) =>
            {
                var res = facade.StepBackGrievance(GrievanceId, GrievanceStatus);
                return res;
            });

            GrievanceMap.MapGet("/admin/DeleteGrievance", (GrievanceFacade facade, [FromQuery] long GrievanceId) =>
            {
                var res = facade.DeleteGrievance(GrievanceId);
                return res;
            });


            /*----------InspectionInProgressMappings---------------------------------------------------------------------*/
            var InspectionInProgressMap = app.MapGroup("api/inspectioninprogress");
            InspectionInProgressMap.MapGet("/", (IReadOnlyRepository<TblInspectionInProgress> repository, [FromQuery(Name = "$filter")] string filter) =>
            {
                return string.IsNullOrWhiteSpace(filter) ? repository.ListAll() : repository.ListAll(ExpressionEx.ODataFiletrToLinqExpression<TblInspectionInProgress>(filter));
            });
            InspectionInProgressMap.MapGet("/count", (IReadOnlyRepository<TblInspectionInProgress> repository, [FromQuery(Name = "$filter")] string filter) =>
            {
                return string.IsNullOrWhiteSpace(filter) ? repository.ListAll().Count() : repository.ListAll(ExpressionEx.ODataFiletrToLinqExpression<TblInspectionInProgress>(filter)).Count();
            });
            InspectionInProgressMap.MapPost("/", (IRepository<TblInspectionInProgress> repository, TblInspectionInProgress stage) =>
            {
                //return repository.Insert(stage);

                // Temporarily store the byte[] data
                var byteData = InspectionIPFacade.ExtractByteData(stage);

                // Compress each byte[] image data before saving it to the database or disk
                var compressedByteData = ProjectFacade.CompressByteData(byteData);

                // Clear all byte[] properties before saving to the database
                InspectionIPFacade.ClearByteProperties(stage);

                // Insert the modified stage object (without byte[] properties) into the database
                TblInspectionInProgress result = repository.Insert(stage);

                // Define the base directory inside the "ImageFolder"
                string baseDirectory = Path.Combine("ImageFolder", "InspectionInProgressImages");

                // Ensure the base directory exists
                if (!Directory.Exists(baseDirectory))
                {
                    Directory.CreateDirectory(baseDirectory);
                }

                // Save the temporarily stored byte[] data to subfolders
                InspectionIPFacade.SaveByteColumnsToSubfolders(compressedByteData, baseDirectory, result.Id);

                return result;
            });
            InspectionInProgressMap.MapGet("/{id}", (IReadOnlyRepository<TblInspectionInProgress> repository, long id) =>
            {
                //return repository.Get(id);

                // Retrieve the stage object from the repository
                var stage = repository.Get(id);

                if (stage != null)
                {
                    // Define the base directory inside the "ImageFolder"
                    string baseDirectory = Path.Combine("ImageFolder", "InspectionInProgressImages");

                    // Load the byte[] data from subfolders back into the object
                    InspectionIPFacade.LoadByteDataFromSubfolders(stage, baseDirectory, id);
                }

                return stage;
            });
            InspectionInProgressMap.MapGet("/List", (InspectionIPFacade facade, [FromQuery(Name = "$filter")] string filter) =>
            {
                var Glist = facade.listModels();
                return Glist;
            });
            InspectionInProgressMap.MapGet("/Id/{id}", (InspectionIPFacade facade, long id) =>
            {
                var Inspection = facade.InspectionDetailById(id);

                return Inspection;
            });
            InspectionInProgressMap.MapGet("/ProjectCount", (InspectionIPFacade facade, [FromQuery] long UserId, [FromQuery] long ProjectId) =>
            {
                var Inspection = facade.GetProjectCount(UserId, ProjectId);
                return Inspection;
            });
            //---------------Admin Panel-----------
            InspectionInProgressMap.MapGet("/admin/ProjectList", (InspectionIPFacade facade, [FromQuery] long DistrictId, [FromQuery] long BlockId, [FromQuery] long VillageId, [FromQuery] long SIId, [FromQuery] long UserId, [FromQuery] long WorkingStatus) =>
            {
                var res = facade.InProgressList(DistrictId, BlockId, VillageId, SIId, UserId, WorkingStatus);
                return res;
            });
            InspectionInProgressMap.MapGet("/admin/IPDownloadProjectList", (InspectionIPFacade facade, [FromQuery] long DistrictId, [FromQuery] long BlockId, [FromQuery] long VillageId, [FromQuery] long SIId, [FromQuery] long UserId, [FromQuery] long WorkingStatus) =>
            {
                var res = facade.IPDownloadProjectList(DistrictId, BlockId, VillageId, SIId, UserId, WorkingStatus);
                return res;
            });

            /*----------OfficeLevelMappings---------------------------------------------------------------------*/
            var OfficeLevelMap = app.MapGroup("api/officelevel");
            OfficeLevelMap.MapGet("/", (IReadOnlyRepository<TblOfficeLevel> repository, [FromQuery(Name = "$filter")] string filter) =>
            {
                return string.IsNullOrWhiteSpace(filter) ? repository.ListAll() : repository.ListAll(ExpressionEx.ODataFiletrToLinqExpression<TblOfficeLevel>(filter));
            });
            OfficeLevelMap.MapPost("/", (IRepository<TblOfficeLevel> repository, TblOfficeLevel stage) =>
            {
                return repository.Insert(stage);
            });
            OfficeLevelMap.MapGet("/{id}", (IReadOnlyRepository<TblOfficeLevel> repository, long id) =>
            {
                return repository.Get(id);
            });
            /*----------RoleOfficeMappings---------------------------------------------------------------------*/
            var RoleOfficeMap = app.MapGroup("api/roleofficemapping");
            RoleOfficeMap.MapGet("/", (IReadOnlyRepository<TblRoleOfficeMapping> repository, [FromQuery(Name = "$filter")] string filter) =>
            {
                return string.IsNullOrWhiteSpace(filter) ? repository.ListAll() : repository.ListAll(ExpressionEx.ODataFiletrToLinqExpression<TblRoleOfficeMapping>(filter));
            });
            RoleOfficeMap.MapPost("/", (IRepository<TblRoleOfficeMapping> repository, TblRoleOfficeMapping stage) =>
            {
                return repository.Insert(stage);
            });
            RoleOfficeMap.MapGet("/{id}", (IReadOnlyRepository<TblRoleOfficeMapping> repository, long id) =>
            {
                return repository.Get(id);
            });
            /*----------SSYalreadyCompletedMappings---------------------------------------------------------------------*/
            var SSYMap = app.MapGroup("api/ssyalreadycompleted");
            SSYMap.MapGet("/", (IReadOnlyRepository<TblSSYalreadyCompleted> repository, [FromQuery(Name = "$filter")] string filter) =>
            {
                return string.IsNullOrWhiteSpace(filter) ? repository.ListAll() : repository.ListAll(ExpressionEx.ODataFiletrToLinqExpression<TblSSYalreadyCompleted>(filter));
            });
            SSYMap.MapGet("/count", (IReadOnlyRepository<TblSSYalreadyCompleted> repository, [FromQuery(Name = "$filter")] string filter) =>
            {
                return string.IsNullOrWhiteSpace(filter) ? repository.ListAll().Count() : repository.ListAll(ExpressionEx.ODataFiletrToLinqExpression<TblSSYalreadyCompleted>(filter)).Count();
            });
            SSYMap.MapPost("/", (IRepository<TblSSYalreadyCompleted> repository, TblSSYalreadyCompleted stage) =>
            {
                //return repository.Insert(stage);

                // Temporarily store the byte[] data
                var byteData = SSYAlreadyCompletedFacade.ExtractByteData(stage);

                // Compress each byte[] image data before saving it to the database or disk
                var compressedByteData = ProjectFacade.CompressByteData(byteData);

                // Clear all byte[] properties before saving to the database
                SSYAlreadyCompletedFacade.ClearByteProperties(stage);

                // Insert the modified stage object (without byte[] properties) into the database
                TblSSYalreadyCompleted result = repository.Insert(stage);

                // Define the base directory inside the "ImageFolder"
                string baseDirectory = Path.Combine("ImageFolder", "SSYImages");

                // Ensure the base directory exists
                if (!Directory.Exists(baseDirectory))
                {
                    Directory.CreateDirectory(baseDirectory);
                }

                // Save the temporarily stored byte[] data to subfolders
                SSYAlreadyCompletedFacade.SaveByteColumnsToSubfolders(compressedByteData, baseDirectory, result.Id);

                return result;
            });
            SSYMap.MapGet("/{id}", (IReadOnlyRepository<TblSSYalreadyCompleted> repository, long id) =>
            {
                //return repository.Get(id);

                // Retrieve the stage object from the repository
                var stage = repository.Get(id);

                if (stage != null)
                {
                    // Define the base directory inside the "ImageFolder"
                    string baseDirectory = Path.Combine("ImageFolder", "SSYImages");

                    // Load the byte[] data from subfolders back into the object
                    SSYAlreadyCompletedFacade.LoadByteDataFromSubfolders(stage, baseDirectory, id);
                }

                return stage;
            });
            SSYMap.MapGet("/List", (SSYAlreadyCompletedFacade facade, [FromQuery] long DistrictId, [FromQuery] long BlockId) =>
            {
                var grievance = facade.ListofProjects(DistrictId, BlockId);
                return grievance;
            });
            SSYMap.MapGet("/ProjectCount", (SSYAlreadyCompletedFacade facade, [FromQuery] long UserId) =>
            {
                return facade.ListAll(UserId);
            });
            SSYMap.MapGet("/ProjectList", (SSYAlreadyCompletedFacade facade, [FromQuery] long DistrictId, [FromQuery] long BlockId, long UserId) =>
            {
                var grievance = facade.ListofProjects(DistrictId, BlockId, UserId);
                return grievance;
            });
            SSYMap.MapGet("/FaultProjects", (SSYAlreadyCompletedFacade facade, [FromQuery] long RegId, [FromQuery] long PhaseId, string VillageName, DateTime InspectionDate) =>
            {
                return facade.GetFaultProjects(RegId, PhaseId, VillageName, InspectionDate);
            });
            SSYMap.MapGet("/FaultProjects/{RegId}", (SSYAlreadyCompletedFacade facade, long RegId) =>
            {
                return facade.GetFaultProjects(RegId);
            });
            //------------Admin-------------------
            SSYMap.MapGet("/admin/ProjectList", (SSYAlreadyCompletedFacade facade, [FromQuery] long DistrictId, [FromQuery] long BlockId, [FromQuery] long VillageId, [FromQuery] long SIId, [FromQuery] long UserId, [FromQuery] long WorkingStatus) =>
            {
                var res = facade.SSYACList(DistrictId, BlockId, VillageId, SIId, UserId, WorkingStatus);
                return res;
            });
            SSYMap.MapGet("/admin/{Id}", (SSYAlreadyCompletedFacade facade, long Id) =>
            {
                var res = facade.GetSSYProject(Id);
                return res;
            });
            SSYMap.MapGet("/admin/SSYDownloadProjectList", (SSYAlreadyCompletedFacade facade, [FromQuery] long DistrictId, [FromQuery] long BlockId, [FromQuery] long VillageId, [FromQuery] long SIId, [FromQuery] long UserId, [FromQuery] long WorkingStatus) =>
            {
                var res = facade.SSYDownloadProjectList(DistrictId, BlockId, VillageId, SIId, UserId, WorkingStatus);
                return res;
            });
            /*----------BiogasAlreadyCompletedMappings---------------------------------------------------------------------*/

            var BiogasMap = app.MapGroup("api/biogasalreadycompleted");
            BiogasMap.MapGet("/", (IReadOnlyRepository<TblBiogasAlreadyCompleted> repository, [FromQuery(Name = "$filter")] string filter) =>
            {
                return string.IsNullOrWhiteSpace(filter) ? repository.ListAll() : repository.ListAll(ExpressionEx.ODataFiletrToLinqExpression<TblBiogasAlreadyCompleted>(filter));
            });
            BiogasMap.MapGet("/count", (IReadOnlyRepository<TblBiogasAlreadyCompleted> repository, [FromQuery(Name = "$filter")] string filter) =>
            {
                return string.IsNullOrWhiteSpace(filter) ? repository.ListAll().Count() : repository.ListAll(ExpressionEx.ODataFiletrToLinqExpression<TblBiogasAlreadyCompleted>(filter)).Count();
            });
            BiogasMap.MapPost("/", (IRepository<TblBiogasAlreadyCompleted> repository, TblBiogasAlreadyCompleted stage) =>
            {
                //return repository.Insert(stage);

                // Temporarily store the byte[] data
                var byteData = BiogasAlreadyCompletedFacade.ExtractByteData(stage);

                // Compress each byte[] image data before saving it to the database or disk
                var compressedByteData = ProjectFacade.CompressByteData(byteData);

                // Clear all byte[] properties before saving to the database
                BiogasAlreadyCompletedFacade.ClearByteProperties(stage);

                // Insert the modified stage object (without byte[] properties) into the database
                TblBiogasAlreadyCompleted result = repository.Insert(stage);

                // Define the base directory inside the "ImageFolder"
                string baseDirectory = Path.Combine("ImageFolder", "BiogasImages");

                // Ensure the base directory exists
                if (!Directory.Exists(baseDirectory))
                {
                    Directory.CreateDirectory(baseDirectory);
                }

                // Save the temporarily stored byte[] data to subfolders
                BiogasAlreadyCompletedFacade.SaveByteColumnsToSubfolders(compressedByteData, baseDirectory, result.Id);

                return result;
            });
            BiogasMap.MapGet("/{id}", (IReadOnlyRepository<TblBiogasAlreadyCompleted> repository, long id) =>
            {
                //return repository.Get(id);

                // Retrieve the stage object from the repository
                var stage = repository.Get(id);

                if (stage != null)
                {
                    // Define the base directory inside the "ImageFolder"
                    string baseDirectory = Path.Combine("ImageFolder", "BiogasImages");

                    // Load the byte[] data from subfolders back into the object
                    BiogasAlreadyCompletedFacade.LoadByteDataFromSubfolders(stage, baseDirectory, id);
                }

                return stage;
            });
            BiogasMap.MapGet("/List", (BiogasAlreadyCompletedFacade facade, [FromQuery] long DistrictId, [FromQuery] long BlockId) =>
            {
                var grievance = facade.ListofProjects(DistrictId, BlockId);
                return grievance;
            });
            BiogasMap.MapGet("/ProjectCount", (BiogasAlreadyCompletedFacade facade, [FromQuery] long UserId) =>
            {
                return facade.ListAll(UserId);
            });
            BiogasMap.MapGet("/ProjectList", (BiogasAlreadyCompletedFacade facade, [FromQuery] long DistrictId, [FromQuery] long BlockId, long UserId) =>
            {
                var grievance = facade.ListofProjects(DistrictId, BlockId, UserId);
                return grievance;
            });
            //------------Admin-------------------
            BiogasMap.MapGet("/admin/ProjectList", (BiogasAlreadyCompletedFacade facade, [FromQuery] long DistrictId, [FromQuery] long BlockId, [FromQuery] long VillageId, [FromQuery] long SIId, [FromQuery] long UserId, [FromQuery] long WorkingStatus) =>
            {
                var res = facade.BiogasACList(DistrictId, BlockId, VillageId, SIId, UserId, WorkingStatus);
                return res;
            });
            BiogasMap.MapGet("/admin/{Id}", (BiogasAlreadyCompletedFacade facade, long Id) =>
            {
                var res = facade.GetBiogasProject(Id);
                return res;
            });
            BiogasMap.MapGet("/admin/BioGasDownloadProjectList", (BiogasAlreadyCompletedFacade facade, [FromQuery] long DistrictId, [FromQuery] long BlockId, [FromQuery] long VillageId, [FromQuery] long SIId, [FromQuery] long UserId, [FromQuery] long WorkingStatus) =>
            {
                var res = facade.BioGasDownloadProjectList(DistrictId, BlockId, VillageId, SIId, UserId, WorkingStatus);
                return res;
            });
            /*----------HighMastMappings---------------------------------------------------------------------*/
            var HighMastMap = app.MapGroup("api/highmastalreadycompleted");
            HighMastMap.MapGet("/", (IReadOnlyRepository<TblHighMastAlreadyCompleted> repository, [FromQuery(Name = "$filter")] string filter) =>
            {
                return string.IsNullOrWhiteSpace(filter) ? repository.ListAll() : repository.ListAll(ExpressionEx.ODataFiletrToLinqExpression<TblHighMastAlreadyCompleted>(filter));
            });
            HighMastMap.MapGet("/count", (IReadOnlyRepository<TblHighMastAlreadyCompleted> repository, [FromQuery(Name = "$filter")] string filter) =>
            {
                return string.IsNullOrWhiteSpace(filter) ? repository.ListAll().Count() : repository.ListAll(ExpressionEx.ODataFiletrToLinqExpression<TblHighMastAlreadyCompleted>(filter)).Count();
            });
            HighMastMap.MapPost("/", (IRepository<TblHighMastAlreadyCompleted> repository, TblHighMastAlreadyCompleted stage) =>
            {
                //return repository.Insert(stage);

                // Temporarily store the byte[] data
                var byteData = HighMastAlreadyCompletedFacade.ExtractByteData(stage);

                // Compress each byte[] image data before saving it to the database or disk
                var compressedByteData = ProjectFacade.CompressByteData(byteData);

                // Clear all byte[] properties before saving to the database
                HighMastAlreadyCompletedFacade.ClearByteProperties(stage);

                // Insert the modified stage object (without byte[] properties) into the database
                TblHighMastAlreadyCompleted result = repository.Insert(stage);

                // Define the base directory inside the "ImageFolder"
                string baseDirectory = Path.Combine("ImageFolder", "HighMastImages");

                // Ensure the base directory exists
                if (!Directory.Exists(baseDirectory))
                {
                    Directory.CreateDirectory(baseDirectory);
                }

                // Save the temporarily stored byte[] data to subfolders
                HighMastAlreadyCompletedFacade.SaveByteColumnsToSubfolders(compressedByteData, baseDirectory, result.Id);

                return result;
            });
            HighMastMap.MapGet("/{id}", (IReadOnlyRepository<TblHighMastAlreadyCompleted> repository, long id) =>
            {
                //return repository.Get(id);

                // Retrieve the stage object from the repository
                var stage = repository.Get(id);

                if (stage != null)
                {
                    // Define the base directory inside the "ImageFolder"
                    string baseDirectory = Path.Combine("ImageFolder", "HighMastImages");

                    // Load the byte[] data from subfolders back into the object
                    HighMastAlreadyCompletedFacade.LoadByteDataFromSubfolders(stage, baseDirectory, id);
                }

                return stage;
            });
            HighMastMap.MapGet("/List", (HighMastAlreadyCompletedFacade facade, [FromQuery] long DistrictId, [FromQuery] long BlockId) =>
            {
                var grievance = facade.ListofProjects(DistrictId, BlockId);
                return grievance;
            });
            HighMastMap.MapGet("/ProjectCount", (HighMastAlreadyCompletedFacade facade, [FromQuery] long UserId) =>
            {
                return facade.ListAll(UserId);
            });
            HighMastMap.MapGet("/ProjectList", (HighMastAlreadyCompletedFacade facade, [FromQuery] long DistrictId, [FromQuery] long BlockId, long UserId) =>
            {
                var grievance = facade.ListofProjects(DistrictId, BlockId, UserId);
                return grievance;
            });
            //------------Admin-------------------
            HighMastMap.MapGet("/admin/ProjectList", (HighMastAlreadyCompletedFacade facade, [FromQuery] long DistrictId, [FromQuery] long BlockId, [FromQuery] long VillageId, [FromQuery] long SIId, [FromQuery] long UserId, [FromQuery] long WorkingStatus) =>
            {
                var res = facade.HighMastACList(DistrictId, BlockId, VillageId, SIId, UserId, WorkingStatus);
                return res;
            });
            HighMastMap.MapGet("/admin/{Id}", (HighMastAlreadyCompletedFacade facade, long Id) =>
            {
                var res = facade.GetHighMastProject(Id);
                return res;
            });
            HighMastMap.MapGet("/admin/HMDownloadProjectList", (HighMastAlreadyCompletedFacade facade, [FromQuery] long DistrictId, [FromQuery] long BlockId, [FromQuery] long VillageId, [FromQuery] long SIId, [FromQuery] long UserId, [FromQuery] long WorkingStatus) =>
            {
                var res = facade.HMDownloadProjectList(DistrictId, BlockId, VillageId, SIId, UserId, WorkingStatus);
                return res;
            });
            /*----------JJMMappings---------------------------------------------------------------------*/
            var JJMMap = app.MapGroup("api/jjmalreadycompleted");
            JJMMap.MapGet("/", (IReadOnlyRepository<TblJJMalreadyCompleted> repository, [FromQuery(Name = "$filter")] string filter) =>
            {
                return string.IsNullOrWhiteSpace(filter) ? repository.ListAll() : repository.ListAll(ExpressionEx.ODataFiletrToLinqExpression<TblJJMalreadyCompleted>(filter));
            });
            JJMMap.MapGet("/count", (IReadOnlyRepository<TblJJMalreadyCompleted> repository, [FromQuery(Name = "$filter")] string filter) =>
            {
                return string.IsNullOrWhiteSpace(filter) ? repository.ListAll().Count() : repository.ListAll(ExpressionEx.ODataFiletrToLinqExpression<TblJJMalreadyCompleted>(filter)).Count();
            });
            JJMMap.MapPost("/", (IRepository<TblJJMalreadyCompleted> repository, TblJJMalreadyCompleted stage) =>
            {
                // Temporarily store the byte[] data
                var byteData = JJMAlreadyCompletedFacade.ExtractByteData(stage);

                // Compress each byte[] image data before saving it to the database or disk
                var compressedByteData = ProjectFacade.CompressByteData(byteData);

                // Clear all byte[] properties before saving to the database
                JJMAlreadyCompletedFacade.ClearByteProperties(stage);

                // Insert the modified stage object (without byte[] properties) into the database
                var result = repository.Insert(stage);

                // Define the base directory inside the "ImageFolder"
                string baseDirectory = Path.Combine("ImageFolder", "JJMImages");

                // Ensure the base directory exists
                if (!Directory.Exists(baseDirectory))
                {
                    Directory.CreateDirectory(baseDirectory);
                }

                // Save the temporarily stored byte[] data to subfolders
                JJMAlreadyCompletedFacade.SaveByteColumnsToSubfolders(compressedByteData, baseDirectory, result.Id);

                return result;
            });
            JJMMap.MapGet("/{id}", (IReadOnlyRepository<TblJJMalreadyCompleted> repository, long id) =>
            {
                // Retrieve the non-byte data from the database
                var stage = repository.Get(id);

                if (stage != null)
                {
                    // Define the base directory inside the "ImageFolder"
                    string baseDirectory = Path.Combine("ImageFolder", "JJMImages");

                    // Load the byte data from the respective subfolders and populate the model
                    JJMAlreadyCompletedFacade.LoadByteDataFromSubfolders(stage, baseDirectory);
                }

                return stage;
            });
            JJMMap.MapGet("/List", (JJMAlreadyCompletedFacade facade, [FromQuery] long DistrictId, [FromQuery] long BlockId) =>
            {
                var res = facade.ListofProjects(DistrictId, BlockId);
                return res;
            });
            JJMMap.MapGet("/ProjectCount", (JJMAlreadyCompletedFacade facade, [FromQuery] long UserId) =>
            {
                return facade.ListAll(UserId);
            });
            JJMMap.MapGet("/ProjectList", (JJMAlreadyCompletedFacade facade, [FromQuery] long DistrictId, [FromQuery] long BlockId, long UserId) =>
            {
                var res = facade.ListofProjects(DistrictId, BlockId, UserId);
                return res;
            });
            //------------Admin-------------------
            JJMMap.MapGet("/admin/ProjectList", (JJMAlreadyCompletedFacade facade, [FromQuery] long DistrictId, [FromQuery] long BlockId, [FromQuery] long VillageId, [FromQuery] long SIId, [FromQuery] long UserId, [FromQuery] long WorkingStatus) =>
            {
                var res = facade.JJMACList(DistrictId, BlockId, VillageId, SIId, UserId, WorkingStatus);
                return res;
            });
            JJMMap.MapGet("/admin/{Id}", (JJMAlreadyCompletedFacade facade, long Id) =>
            {
                // Retrieve the non-byte data from the database
                var data = facade.GetJJMProject(Id);

                return data;

            });
            JJMMap.MapGet("/admin/JJMDownloadProjectList", (JJMAlreadyCompletedFacade facade, [FromQuery] long DistrictId, [FromQuery] long BlockId, [FromQuery] long VillageId, [FromQuery] long SIId, [FromQuery] long UserId, [FromQuery] long WorkingStatus) =>
            {
                var res = facade.JJMDownloadProjectList(DistrictId, BlockId, VillageId, SIId, UserId, WorkingStatus);
                return res;
            });

            JJMMap.MapGet("/admin/CompressImage", (JJMAlreadyCompletedFacade facade, [FromQuery] long DistrictId) =>
            {
                try
                {
                    // Call the method to compress images
                    JJMAlreadyCompletedFacade.CompressImagesInSubfolders();

                    // Return a success response
                    return Results.Ok("Images compressed successfully.");
                }
                catch (Exception ex)
                {
                    return Results.Ok("Not Executed.");
                }
            });

            /*----------OtherThanJJMMappings---------------------------------------------------------------------*/
            var OtherThanJJMMap = app.MapGroup("api/otherthanjjmalreadycompleted");
            OtherThanJJMMap.MapGet("/count", (IReadOnlyRepository<TblOtherThanJJMalreadyCompleted> repository, [FromQuery(Name = "$filter")] string filter) =>
            {
                return string.IsNullOrWhiteSpace(filter) ? repository.ListAll().Count() : repository.ListAll(ExpressionEx.ODataFiletrToLinqExpression<TblOtherThanJJMalreadyCompleted>(filter)).Count();
            });
            OtherThanJJMMap.MapGet("/", (IReadOnlyRepository<TblOtherThanJJMalreadyCompleted> repository, [FromQuery(Name = "$filter")] string filter) =>
            {
                return string.IsNullOrWhiteSpace(filter) ? repository.ListAll() : repository.ListAll(ExpressionEx.ODataFiletrToLinqExpression<TblOtherThanJJMalreadyCompleted>(filter));
            });
            OtherThanJJMMap.MapPost("/", (IRepository<TblOtherThanJJMalreadyCompleted> repository, TblOtherThanJJMalreadyCompleted stage) =>
            {
                //return repository.Insert(stage);

                // Temporarily store the byte[] data
                var byteData = OTJJMAlreadyCompletedFacade.ExtractByteData(stage);

                // Compress each byte[] image data before saving it to the database or disk
                var compressedByteData = ProjectFacade.CompressByteData(byteData);

                // Clear all byte[] properties before saving to the database
                OTJJMAlreadyCompletedFacade.ClearByteProperties(stage);

                // Insert the modified stage object (without byte[] properties) into the database
                var result = repository.Insert(stage);

                // Define the base directory inside the "ImageFolder"
                string baseDirectory = Path.Combine("ImageFolder", "OtherThanJJMImages");

                // Ensure the base directory exists
                if (!Directory.Exists(baseDirectory))
                {
                    Directory.CreateDirectory(baseDirectory);
                }

                // Save the temporarily stored byte[] data to subfolders
                OTJJMAlreadyCompletedFacade.SaveByteColumnsToSubfolders(compressedByteData, baseDirectory, result.Id);

                return result;
            });
            OtherThanJJMMap.MapGet("/{id}", (IReadOnlyRepository<TblOtherThanJJMalreadyCompleted> repository, long id) =>
            {
                //return repository.Get(id);

                // Retrieve the object from the database
                var stage = repository.Get(id);

                if (stage == null)
                {
                    return Results.NotFound();
                }

                // Define the base directory inside the "ImageFolder"
                string baseDirectory = Path.Combine("ImageFolder", "OtherThanJJMImages");

                // Load the byte[] data from the respective subfolders
                OTJJMAlreadyCompletedFacade.LoadByteDataFromSubfolders(stage, baseDirectory, id);

                return Results.Ok(stage);
            });
            OtherThanJJMMap.MapGet("/List", (OTJJMAlreadyCompletedFacade facade, [FromQuery] long DistrictId, [FromQuery] long BlockId) =>
            {
                var grievance = facade.ListofProjects(DistrictId, BlockId);
                return grievance;
            });
            OtherThanJJMMap.MapGet("/ProjectCount", (OTJJMAlreadyCompletedFacade facade, [FromQuery] long UserId) =>
            {
                return facade.ListAll(UserId);
            });
            OtherThanJJMMap.MapGet("/ProjectList", (OTJJMAlreadyCompletedFacade facade, [FromQuery] long DistrictId, [FromQuery] long BlockId, long UserId) =>
            {
                var grievance = facade.ListofProjects(DistrictId, BlockId, UserId);
                return grievance;
            });
            //------------Admin-------------------
            OtherThanJJMMap.MapGet("/admin/ProjectList", (OTJJMAlreadyCompletedFacade facade, [FromQuery] long DistrictId, [FromQuery] long BlockId, [FromQuery] long VillageId, [FromQuery] long SIId, [FromQuery] long UserId, [FromQuery] long WorkingStatus) =>
            {
                var res = facade.OTJJMACList(DistrictId, BlockId, VillageId, SIId, UserId, WorkingStatus);
                return res;
            });
            OtherThanJJMMap.MapGet("/admin/{Id}", (OTJJMAlreadyCompletedFacade facade, long Id) =>
            {
                // Retrieve the non-byte data from the database
                var data = facade.GetOTJJMProject(Id);

                return data;

            });

            OtherThanJJMMap.MapGet("/admin/OTJJMDownloadProjectList", (OTJJMAlreadyCompletedFacade facade, [FromQuery] long DistrictId, [FromQuery] long BlockId, [FromQuery] long VillageId, [FromQuery] long SIId, [FromQuery] long UserId, [FromQuery] long WorkingStatus) =>
            {
                var res = facade.OTJJMDownloadProjectList(DistrictId, BlockId, VillageId, SIId, UserId, WorkingStatus);
                return res;
            });
            /*----------RVEDDGMonitoringMappings---------------------------------------------------------------------*/

            var RVEDDGMonitoringMap = app.MapGroup("api/RVEDDGmonitoringalreadycompleted");
            RVEDDGMonitoringMap.MapGet("/count", (IReadOnlyRepository<TblRVEDDGMonitoringAlreadyCompleted> repository, [FromQuery(Name = "$filter")] string filter) =>
            {
                return string.IsNullOrWhiteSpace(filter) ? repository.ListAll().Count() : repository.ListAll(ExpressionEx.ODataFiletrToLinqExpression<TblRVEDDGMonitoringAlreadyCompleted>(filter)).Count();
            });
            RVEDDGMonitoringMap.MapGet("/", (IReadOnlyRepository<TblRVEDDGMonitoringAlreadyCompleted> repository, [FromQuery(Name = "$filter")] string filter) =>
            {
                return string.IsNullOrWhiteSpace(filter) ? repository.ListAll() : repository.ListAll(ExpressionEx.ODataFiletrToLinqExpression<TblRVEDDGMonitoringAlreadyCompleted>(filter));
            });
            RVEDDGMonitoringMap.MapPost("/", (IRepository<TblRVEDDGMonitoringAlreadyCompleted> repository, TblRVEDDGMonitoringAlreadyCompleted stage) =>
            {
                //return repository.Insert(stage);

                // Temporarily store the byte[] data
                var byteData = RVEDDGAlreadyCompletedFacade.ExtractByteData(stage);

                // Compress each byte[] image data before saving it to the database or disk
                var compressedByteData = ProjectFacade.CompressByteData(byteData);

                // Clear all byte[] properties before saving to the database
                RVEDDGAlreadyCompletedFacade.ClearByteProperties(stage);

                // Insert the modified stage object (without byte[] properties) into the database
                TblRVEDDGMonitoringAlreadyCompleted result = repository.Insert(stage);

                // Define the base directory inside the "ImageFolder"
                string baseDirectory = Path.Combine("ImageFolder", "RVEDDGMonitoringImages");

                // Ensure the base directory exists
                if (!Directory.Exists(baseDirectory))
                {
                    Directory.CreateDirectory(baseDirectory);
                }

                // Save the temporarily stored byte[] data to subfolders
                RVEDDGAlreadyCompletedFacade.SaveByteColumnsToSubfolders(compressedByteData, baseDirectory, result.Id);

                return result;
            });
            RVEDDGMonitoringMap.MapGet("/{id}", (IReadOnlyRepository<TblRVEDDGMonitoringAlreadyCompleted> repository, long id) =>
            {
                //return repository.Get(id);

                var stage = repository.Get(id);

                if (stage != null)
                {
                    // Define the base directory inside the "ImageFolder"
                    string baseDirectory = Path.Combine("ImageFolder", "RVEDDGMonitoringImages");

                    // Load the byte[] data from subfolders back into the object
                    RVEDDGAlreadyCompletedFacade.LoadByteDataFromSubfolders(stage, baseDirectory, id);
                }

                return stage;
            });
            RVEDDGMonitoringMap.MapGet("/List", (RVEDDGAlreadyCompletedFacade facade, [FromQuery] long DistrictId, [FromQuery] long BlockId) =>
            {
                var grievance = facade.ListofProjects(DistrictId, BlockId);
                return grievance;
            });
            RVEDDGMonitoringMap.MapGet("/ProjectCount", (RVEDDGAlreadyCompletedFacade facade, [FromQuery] long UserId) =>
            {
                return facade.ListAll(UserId);
            });
            RVEDDGMonitoringMap.MapGet("/ProjectList", (RVEDDGAlreadyCompletedFacade facade, [FromQuery] long DistrictId, [FromQuery] long BlockId, long UserId) =>
            {
                var grievance = facade.ListofProjects(DistrictId, BlockId, UserId);
                return grievance;
            });
            //------------Admin-------------------
            RVEDDGMonitoringMap.MapGet("/admin/ProjectList", (RVEDDGAlreadyCompletedFacade facade, [FromQuery] long DistrictId, [FromQuery] long BlockId, [FromQuery] long VillageId, [FromQuery] long SIId, [FromQuery] long UserId, [FromQuery] long WorkingStatus) =>
            {
                var res = facade.RVEDDGACList(DistrictId, BlockId, VillageId, SIId, UserId, WorkingStatus);
                return res;
            });
            RVEDDGMonitoringMap.MapGet("/admin/{Id}", (RVEDDGAlreadyCompletedFacade facade, long Id) =>
            {
                var res = facade.GetRVEDDGProject(Id);
                return res;
            });
            RVEDDGMonitoringMap.MapGet("/admin/RVEDDGDownloadProjectList", (RVEDDGAlreadyCompletedFacade facade, [FromQuery] long DistrictId, [FromQuery] long BlockId, [FromQuery] long VillageId, [FromQuery] long SIId, [FromQuery] long UserId, [FromQuery] long WorkingStatus) =>
            {
                var res = facade.RVEDDGDownloadProjectList(DistrictId, BlockId, VillageId, SIId, UserId, WorkingStatus);
                return res;
            });
            /*----------OtherThanRVEDDGMonitoringMappings---------------------------------------------------------------------*/
            var OtherThanRVEDDGMonitoringMap = app.MapGroup("api/OtherThanRVEDDGMonitoringAlreadyCompleted");
            OtherThanRVEDDGMonitoringMap.MapGet("/count", (IReadOnlyRepository<TblOtherThanRVEDDGMonitoringAlreadyCompleted> repository, [FromQuery(Name = "$filter")] string filter) =>
            {
                return string.IsNullOrWhiteSpace(filter) ? repository.ListAll().Count() : repository.ListAll(ExpressionEx.ODataFiletrToLinqExpression<TblOtherThanRVEDDGMonitoringAlreadyCompleted>(filter)).Count();
            });
            OtherThanRVEDDGMonitoringMap.MapGet("/", (IReadOnlyRepository<TblOtherThanRVEDDGMonitoringAlreadyCompleted> repository, [FromQuery(Name = "$filter")] string filter) =>
            {
                return string.IsNullOrWhiteSpace(filter) ? repository.ListAll() : repository.ListAll(ExpressionEx.ODataFiletrToLinqExpression<TblOtherThanRVEDDGMonitoringAlreadyCompleted>(filter));
            });
            OtherThanRVEDDGMonitoringMap.MapPost("/", (IRepository<TblOtherThanRVEDDGMonitoringAlreadyCompleted> repository, TblOtherThanRVEDDGMonitoringAlreadyCompleted stage) =>
            {
                //return repository.Insert(stage);

                // Temporarily store the byte[] data
                var byteData = OTRVEDDGAlreadyCompletedFacade.ExtractByteData(stage);

                // Compress each byte[] image data before saving it to the database or disk
                var compressedByteData = ProjectFacade.CompressByteData(byteData);

                // Clear all byte[] properties before saving to the database
                OTRVEDDGAlreadyCompletedFacade.ClearByteProperties(stage);

                // Insert the modified stage object (without byte[] properties) into the database
                TblOtherThanRVEDDGMonitoringAlreadyCompleted result = repository.Insert(stage);

                // Define the base directory inside the "ImageFolder"
                string baseDirectory = Path.Combine("ImageFolder", "OtherThanRVEDDGMonitoringImages");

                // Ensure the base directory exists
                if (!Directory.Exists(baseDirectory))
                {
                    Directory.CreateDirectory(baseDirectory);
                }

                // Save the temporarily stored byte[] data to subfolders
                OTRVEDDGAlreadyCompletedFacade.SaveByteColumnsToSubfolders(compressedByteData, baseDirectory, result.Id);

                return result;
            });
            OtherThanRVEDDGMonitoringMap.MapGet("/{id}", (IReadOnlyRepository<TblOtherThanRVEDDGMonitoringAlreadyCompleted> repository, long id) =>
            {
                //return repository.Get(id);

                var stage = repository.Get(id);

                if (stage != null)
                {
                    // Define the base directory inside the "ImageFolder"
                    string baseDirectory = Path.Combine("ImageFolder", "OtherThanRVEDDGMonitoringImages");

                    // Load the byte[] data from subfolders back into the object
                    OTRVEDDGAlreadyCompletedFacade.LoadByteDataFromSubfolders(stage, baseDirectory, id);
                }

                return stage;
            });
            OtherThanRVEDDGMonitoringMap.MapGet("/List", (OTRVEDDGAlreadyCompletedFacade facade, [FromQuery] long DistrictId, [FromQuery] long BlockId) =>
            {
                var grievance = facade.ListofProjects(DistrictId, BlockId);
                return grievance;
            });
            OtherThanRVEDDGMonitoringMap.MapGet("/ProjectCount", (OTRVEDDGAlreadyCompletedFacade facade, [FromQuery] long UserId) =>
            {
                return facade.ListAll(UserId);
            });
            OtherThanRVEDDGMonitoringMap.MapGet("/ProjectList", (OTRVEDDGAlreadyCompletedFacade facade, [FromQuery] long DistrictId, [FromQuery] long BlockId, long UserId) =>
            {
                var grievance = facade.ListofProjects(DistrictId, BlockId, UserId);
                return grievance;
            });
            //------------Admin-------------------
            OtherThanRVEDDGMonitoringMap.MapGet("/admin/ProjectList", (OTRVEDDGAlreadyCompletedFacade facade, [FromQuery] long DistrictId, [FromQuery] long BlockId, [FromQuery] long VillageId, [FromQuery] long SIId, [FromQuery] long UserId, [FromQuery] long WorkingStatus) =>
            {
                var res = facade.OTRVEDDGACList(DistrictId, BlockId, VillageId, SIId, UserId, WorkingStatus);
                return res;
            });
            OtherThanRVEDDGMonitoringMap.MapGet("/admin/{Id}", (OTRVEDDGAlreadyCompletedFacade facade, long Id) =>
            {
                var res = facade.GetOTRVEDDGProject(Id);
                return res;
            });
            OtherThanRVEDDGMonitoringMap.MapGet("/admin/OTRVEDDGDownloadProjectList", (OTRVEDDGAlreadyCompletedFacade facade, [FromQuery] long DistrictId, [FromQuery] long BlockId, [FromQuery] long VillageId, [FromQuery] long SIId, [FromQuery] long UserId, [FromQuery] long WorkingStatus) =>
            {
                var res = facade.OTRVEDDGDownloadProjectList(DistrictId, BlockId, VillageId, SIId, UserId, WorkingStatus);
                return res;
            });
            /*----------OtherThanRVEDDGMonitoringMappings---------------------------------------------------------------------*/
            var SystemIntegratorMap = app.MapGroup("api/SystemIntegrator");
            SystemIntegratorMap.MapGet("/count", (IReadOnlyRepository<SystemIntegrator> repository, [FromQuery(Name = "$filter")] string filter) =>
            {
                return string.IsNullOrWhiteSpace(filter) ? repository.ListAll().Count() : repository.ListAll(ExpressionEx.ODataFiletrToLinqExpression<SystemIntegrator>(filter)).Count();
            });
            SystemIntegratorMap.MapGet("/", (IReadOnlyRepository<SystemIntegrator> repository, [FromQuery(Name = "$filter")] string filter) =>
            {
                return string.IsNullOrWhiteSpace(filter) ? repository.ListAll().OrderBy(a => a.SIName) : repository.ListAll(ExpressionEx.ODataFiletrToLinqExpression<SystemIntegrator>(filter)).OrderBy(a => a.SIName);
            });

            SystemIntegratorMap.MapPost("/", (IRepository<SystemIntegrator> repository, SystemIntegrator stage) =>
            {
                return repository.Insert(stage);
            });
            SystemIntegratorMap.MapGet("/{id}", (IReadOnlyRepository<SystemIntegrator> repository, long id) =>
            {
                return repository.Get(id);
            });
            /*----------MiniMastMappings---------------------------------------------------------------------*/
            var MiniMastMap = app.MapGroup("api/MiniMastAlreadyCompleted");
            MiniMastMap.MapGet("/count", (IReadOnlyRepository<TblMiniMastAlreadyCompleted> repository, [FromQuery(Name = "$filter")] string filter) =>
            {
                return string.IsNullOrWhiteSpace(filter) ? repository.ListAll().Count() : repository.ListAll(ExpressionEx.ODataFiletrToLinqExpression<TblMiniMastAlreadyCompleted>(filter)).Count();
            });
            MiniMastMap.MapGet("/", (IReadOnlyRepository<TblMiniMastAlreadyCompleted> repository, [FromQuery(Name = "$filter")] string filter) =>
            {
                return string.IsNullOrWhiteSpace(filter) ? repository.ListAll() : repository.ListAll(ExpressionEx.ODataFiletrToLinqExpression<TblMiniMastAlreadyCompleted>(filter));
            });
            MiniMastMap.MapPost("/", (IRepository<TblMiniMastAlreadyCompleted> repository, TblMiniMastAlreadyCompleted stage) =>
            {
                //return repository.Insert(stage);

                // Temporarily store the byte[] data
                var byteData = MiniMastAlreadyCompletedFacade.ExtractByteData(stage);

                // Compress each byte[] image data before saving it to the database or disk
                var compressedByteData = ProjectFacade.CompressByteData(byteData);

                // Clear all byte[] properties before saving to the database
                MiniMastAlreadyCompletedFacade.ClearByteProperties(stage);

                // Insert the modified stage object (without byte[] properties) into the database
                TblMiniMastAlreadyCompleted result = repository.Insert(stage);

                // Define the base directory inside the "ImageFolder"
                string baseDirectory = Path.Combine("ImageFolder", "MiniMastImages");

                // Ensure the base directory exists
                if (!Directory.Exists(baseDirectory))
                {
                    Directory.CreateDirectory(baseDirectory);
                }

                // Save the temporarily stored byte[] data to subfolders
                MiniMastAlreadyCompletedFacade.SaveByteColumnsToSubfolders(compressedByteData, baseDirectory, result.Id);

                return result;
            });
            MiniMastMap.MapGet("/{id}", (IReadOnlyRepository<TblMiniMastAlreadyCompleted> repository, long id) =>
            {
                //return repository.Get(id);  

                // Retrieve the stage object from the repository
                var stage = repository.Get(id);

                if (stage != null)
                {
                    // Define the base directory inside the "ImageFolder"
                    string baseDirectory = Path.Combine("ImageFolder", "MiniMastImages");

                    // Load the byte[] data from subfolders back into the object
                    MiniMastAlreadyCompletedFacade.LoadByteDataFromSubfolders(stage, baseDirectory, id);
                }

                return stage;
            });
            MiniMastMap.MapGet("/List", (MiniMastAlreadyCompletedFacade facade, [FromQuery] long DistrictId, [FromQuery] long BlockId) =>
            {
                var grievance = facade.ListofProjects(DistrictId, BlockId);
                return grievance;
            });
            MiniMastMap.MapGet("/ProjectCount", (MiniMastAlreadyCompletedFacade facade, [FromQuery] long UserId) =>
            {
                return facade.ListAll(UserId);
            });
            MiniMastMap.MapGet("/ProjectList", (MiniMastAlreadyCompletedFacade facade, [FromQuery] long DistrictId, [FromQuery] long BlockId, long UserId) =>
            {
                var grievance = facade.ListofProjects(DistrictId, BlockId, UserId);
                return grievance;
            });
            //------------Admin-------------------
            MiniMastMap.MapGet("/admin/ProjectList", (MiniMastAlreadyCompletedFacade facade, [FromQuery] long DistrictId, [FromQuery] long BlockId, [FromQuery] long VillageId, [FromQuery] long SIId, [FromQuery] long UserId, [FromQuery] long WorkingStatus) =>
            {
                var res = facade.MMACList(DistrictId, BlockId, VillageId, SIId, UserId, WorkingStatus);
                return res;
            });
            MiniMastMap.MapGet("/admin/{Id}", (MiniMastAlreadyCompletedFacade facade, long Id) =>
            {
                var res = facade.GetMMProject(Id);
                return res;
            });
            MiniMastMap.MapGet("/admin/MMDownloadProjectList", (MiniMastAlreadyCompletedFacade facade, [FromQuery] long DistrictId, [FromQuery] long BlockId, [FromQuery] long VillageId, [FromQuery] long SIId, [FromQuery] long UserId, [FromQuery] long WorkingStatus) =>
            {
                var res = facade.MMDownloadProjectList(DistrictId, BlockId, VillageId, SIId, UserId, WorkingStatus);
                return res;
            });
            /*----------SSYInspectionInProgressMappings---------------------------------------------------------------------*/
            var SSYInspectionInProgressMap = app.MapGroup("api/SSYInspectionInProgress");
            SSYInspectionInProgressMap.MapGet("/count", (IReadOnlyRepository<TblSSYInspectionInProgress> repository, [FromQuery(Name = "$filter")] string filter) =>
            {
                return string.IsNullOrWhiteSpace(filter) ? repository.ListAll().Count() : repository.ListAll(ExpressionEx.ODataFiletrToLinqExpression<TblSSYInspectionInProgress>(filter)).Count();
            });
            SSYInspectionInProgressMap.MapGet("/", (IReadOnlyRepository<TblSSYInspectionInProgress> repository, [FromQuery(Name = "$filter")] string filter) =>
            {
                return string.IsNullOrWhiteSpace(filter) ? repository.ListAll() : repository.ListAll(ExpressionEx.ODataFiletrToLinqExpression<TblSSYInspectionInProgress>(filter));
            });
            SSYInspectionInProgressMap.MapPost("/", (IRepository<TblSSYInspectionInProgress> repository, TblSSYInspectionInProgress stage) =>
            {
                //return repository.Insert(stage);

                // Temporarily store the byte[] data
                var byteData = SSYInspectionIPFacade.ExtractByteData(stage);

                // Compress each byte[] image data before saving it to the database or disk
                var compressedByteData = ProjectFacade.CompressByteData(byteData);

                // Clear all byte[] properties before saving to the database
                SSYInspectionIPFacade.ClearByteProperties(stage);

                // Insert the modified stage object (without byte[] properties) into the database
                TblSSYInspectionInProgress result = repository.Insert(stage);

                // Define the base directory inside the "ImageFolder"
                string baseDirectory = Path.Combine("ImageFolder", "SSYInProgressImages");

                // Ensure the base directory exists
                if (!Directory.Exists(baseDirectory))
                {
                    Directory.CreateDirectory(baseDirectory);
                }

                // Save the temporarily stored byte[] data to subfolders
                SSYInspectionIPFacade.SaveByteColumnsToSubfolders(compressedByteData, baseDirectory, result.Id);

                return result;
            });
            SSYInspectionInProgressMap.MapGet("/{id}", (IReadOnlyRepository<TblSSYInspectionInProgress> repository, long id) =>
            {
                //return repository.Get(id);

                // Retrieve the stage object from the repository
                var stage = repository.Get(id);

                if (stage != null)
                {
                    // Define the base directory inside the "ImageFolder"
                    string baseDirectory = Path.Combine("ImageFolder", "SSYInProgressImages");

                    // Load the byte[] data from subfolders back into the object
                    SSYInspectionIPFacade.LoadByteDataFromSubfolders(stage, baseDirectory, id);
                }

                return stage;
            });

            //---------------Admin Panel-----------
            SSYInspectionInProgressMap.MapGet("/admin/ProjectList", (SSYInspectionIPFacade facade, [FromQuery] long DistrictId, [FromQuery] long BlockId, [FromQuery] long VillageId, [FromQuery] long SIId, [FromQuery] long UserId, [FromQuery] long WorkingStatus) =>
            {
                var res = facade.SSYInProgressList(DistrictId, BlockId, VillageId, SIId, UserId, WorkingStatus);
                return res;
            });
            SSYInspectionInProgressMap.MapGet("/admin/SSYInProgressDownloadProjectList", (SSYInspectionIPFacade facade, [FromQuery] long DistrictId, [FromQuery] long BlockId, [FromQuery] long VillageId, [FromQuery] long SIId, [FromQuery] long UserId, [FromQuery] long WorkingStatus) =>
            {
                var res = facade.SSYInProgressDownloadProjectList(DistrictId, BlockId, VillageId, SIId, UserId, WorkingStatus);
                return res;
            });

            /*----------CommunityIrrigationMappings---------------------------------------------------------------------*/

            var CommunityIrrigationMap = app.MapGroup("api/CommunityIrrigationAlreadyCompleted");
            CommunityIrrigationMap.MapGet("/count", (IReadOnlyRepository<TblCommunityIrrigationAlreadyCompleted> repository, [FromQuery(Name = "$filter")] string filter) =>
            {
                return string.IsNullOrWhiteSpace(filter) ? repository.ListAll().Count() : repository.ListAll(ExpressionEx.ODataFiletrToLinqExpression<TblCommunityIrrigationAlreadyCompleted>(filter)).Count();
            });
            CommunityIrrigationMap.MapGet("/", (IReadOnlyRepository<TblCommunityIrrigationAlreadyCompleted> repository, [FromQuery(Name = "$filter")] string filter) =>
            {
                return string.IsNullOrWhiteSpace(filter) ? repository.ListAll() : repository.ListAll(ExpressionEx.ODataFiletrToLinqExpression<TblCommunityIrrigationAlreadyCompleted>(filter));
            });
            CommunityIrrigationMap.MapPost("/", (IRepository<TblCommunityIrrigationAlreadyCompleted> repository, TblCommunityIrrigationAlreadyCompleted stage) =>
            {
                //return repository.Insert(stage);

                // Temporarily store the byte[] data
                var byteData = CommunityIrrigationAlreadyCompletedFacade.ExtractByteData(stage);

                // Compress each byte[] image data before saving it to the database or disk
                var compressedByteData = ProjectFacade.CompressByteData(byteData);

                // Clear all byte[] properties before saving to the database
                CommunityIrrigationAlreadyCompletedFacade.ClearByteProperties(stage);

                // Insert the modified stage object (without byte[] properties) into the database
                TblCommunityIrrigationAlreadyCompleted result = repository.Insert(stage);

                // Define the base directory inside the "ImageFolder"
                string baseDirectory = Path.Combine("ImageFolder", "CommunityIrrigationImages");

                // Ensure the base directory exists
                if (!Directory.Exists(baseDirectory))
                {
                    Directory.CreateDirectory(baseDirectory);
                }

                // Save the temporarily stored byte[] data to subfolders
                CommunityIrrigationAlreadyCompletedFacade.SaveByteColumnsToSubfolders(compressedByteData, baseDirectory, result.Id);

                return result;
            });
            CommunityIrrigationMap.MapGet("/{id}", (IReadOnlyRepository<TblCommunityIrrigationAlreadyCompleted> repository, long id) =>
            {
                //return repository.Get(id);

                // Retrieve the stage object from the repository
                var stage = repository.Get(id);

                if (stage != null)
                {
                    // Define the base directory inside the "ImageFolder"
                    string baseDirectory = Path.Combine("ImageFolder", "CommunityIrrigationImages");

                    // Load the byte[] data from subfolders back into the object
                    CommunityIrrigationAlreadyCompletedFacade.LoadByteDataFromSubfolders(stage, baseDirectory, id);
                }

                return stage;
            });
            CommunityIrrigationMap.MapGet("/ProjectCount", (CommunityIrrigationAlreadyCompletedFacade facade, [FromQuery] long UserId) =>
            {
                return facade.ListAll(UserId);
            });
            CommunityIrrigationMap.MapGet("/ProjectList", (CommunityIrrigationAlreadyCompletedFacade facade, [FromQuery] long DistrictId, [FromQuery] long BlockId, long UserId) =>
            {
                var grievance = facade.ListofProjects(DistrictId, BlockId, UserId);
                return grievance;
            });
            //------------Admin-------------------
            CommunityIrrigationMap.MapGet("/admin/ProjectList", (CommunityIrrigationAlreadyCompletedFacade facade, [FromQuery] long DistrictId, [FromQuery] long BlockId, [FromQuery] long VillageId, [FromQuery] long SIId, [FromQuery] long UserId, [FromQuery] long WorkingStatus) =>
            {
                var res = facade.CIACList(DistrictId, BlockId, VillageId, SIId, UserId, WorkingStatus);
                return res;
            });
            CommunityIrrigationMap.MapGet("/admin/{Id}", (CommunityIrrigationAlreadyCompletedFacade facade, long Id) =>
            {
                var res = facade.GetCIProject(Id);
                return res;
            });
            CommunityIrrigationMap.MapGet("/admin/CIDownloadProjectList", (CommunityIrrigationAlreadyCompletedFacade facade, [FromQuery] long DistrictId, [FromQuery] long BlockId, [FromQuery] long VillageId, [FromQuery] long SIId, [FromQuery] long UserId, [FromQuery] long WorkingStatus) =>
            {
                var res = facade.CIDownloadProjectList(DistrictId, BlockId, VillageId, SIId, UserId, WorkingStatus);
                return res;
            });
            /*----------CMGaonGangaYojnaMappings---------------------------------------------------------------------*/
            var CMGaonGangaYojnaMap = app.MapGroup("api/CMGaonGangaYojnaAlreadyCompleted");
            CMGaonGangaYojnaMap.MapGet("/count", (IReadOnlyRepository<TblCMGaonGangaYojnaAlreadyCompleted> repository, [FromQuery(Name = "$filter")] string filter) =>
            {
                return string.IsNullOrWhiteSpace(filter) ? repository.ListAll().Count() : repository.ListAll(ExpressionEx.ODataFiletrToLinqExpression<TblCMGaonGangaYojnaAlreadyCompleted>(filter)).Count();
            });
            CMGaonGangaYojnaMap.MapGet("/", (IReadOnlyRepository<TblCMGaonGangaYojnaAlreadyCompleted> repository, [FromQuery(Name = "$filter")] string filter) =>
            {
                return string.IsNullOrWhiteSpace(filter) ? repository.ListAll() : repository.ListAll(ExpressionEx.ODataFiletrToLinqExpression<TblCMGaonGangaYojnaAlreadyCompleted>(filter));
            });
            CMGaonGangaYojnaMap.MapPost("/", (IRepository<TblCMGaonGangaYojnaAlreadyCompleted> repository, TblCMGaonGangaYojnaAlreadyCompleted stage) =>
            {
                //return repository.Insert(stage);

                // Temporarily store the byte[] data
                var byteData = CMGaonGangaYojnaAlreadyCompletedFacade.ExtractByteData(stage);

                // Compress each byte[] image data before saving it to the database or disk
                var compressedByteData = ProjectFacade.CompressByteData(byteData);

                // Clear all byte[] properties before saving to the database
                CMGaonGangaYojnaAlreadyCompletedFacade.ClearByteProperties(stage);

                // Insert the modified stage object (without byte[] properties) into the database
                TblCMGaonGangaYojnaAlreadyCompleted result = repository.Insert(stage);

                // Define the base directory inside the "ImageFolder"
                string baseDirectory = Path.Combine("ImageFolder", "CMGaonGangaYojnaImages");

                // Ensure the base directory exists
                if (!Directory.Exists(baseDirectory))
                {
                    Directory.CreateDirectory(baseDirectory);
                }

                // Save the temporarily stored byte[] data to subfolders
                CMGaonGangaYojnaAlreadyCompletedFacade.SaveByteColumnsToSubfolders(compressedByteData, baseDirectory, result.Id);

                return result;
            });
            CMGaonGangaYojnaMap.MapGet("/{id}", (IReadOnlyRepository<TblCMGaonGangaYojnaAlreadyCompleted> repository, long id) =>
            {
                //return repository.Get(id);

                // Retrieve the stage object from the repository
                var stage = repository.Get(id);

                if (stage != null)
                {
                    // Define the base directory inside the "ImageFolder"
                    string baseDirectory = Path.Combine("ImageFolder", "CMGaonGangaYojnaImages");

                    // Load the byte[] data from subfolders back into the object
                    CMGaonGangaYojnaAlreadyCompletedFacade.LoadByteDataFromSubfolders(stage, baseDirectory, id);
                }

                return stage;
            });
            CMGaonGangaYojnaMap.MapGet("/ProjectCount", (CMGaonGangaYojnaAlreadyCompletedFacade facade, [FromQuery] long UserId) =>
            {
                return facade.ListAll(UserId);
            });
            CMGaonGangaYojnaMap.MapGet("/ProjectList", (CMGaonGangaYojnaAlreadyCompletedFacade facade, [FromQuery] long DistrictId, [FromQuery] long BlockId, long UserId) =>
            {
                var grievance = facade.ListofProjects(DistrictId, BlockId, UserId);
                return grievance;
            });

            //------------Admin-------------------
            CMGaonGangaYojnaMap.MapGet("/admin/ProjectList", (CMGaonGangaYojnaAlreadyCompletedFacade facade, [FromQuery] long DistrictId, [FromQuery] long BlockId, [FromQuery] long VillageId, [FromQuery] long SIId, [FromQuery] long UserId, [FromQuery] long WorkingStatus) =>
            {
                var res = facade.CMGGYACList(DistrictId, BlockId, VillageId, SIId, UserId, WorkingStatus);
                return res;
            });
            CMGaonGangaYojnaMap.MapGet("/admin/{Id}", (CMGaonGangaYojnaAlreadyCompletedFacade facade, long Id) =>
            {
                var res = facade.GetCMGGYProject(Id);
                return res;
            });
            CMGaonGangaYojnaMap.MapGet("/admin/CMGGYDownloadProjectList", (CMGaonGangaYojnaAlreadyCompletedFacade facade, [FromQuery] long DistrictId, [FromQuery] long BlockId, [FromQuery] long VillageId, [FromQuery] long SIId, [FromQuery] long UserId, [FromQuery] long WorkingStatus) =>
            {
                var res = facade.CMGGYDownloadProjectList(DistrictId, BlockId, VillageId, SIId, UserId, WorkingStatus);
                return res;
            });
            /*----------ZonalMappings---------------------------------------------------------------------*/
            var TblZonal = app.MapGroup("api/zonal");
            TblZonal.MapGet("/", (IReadOnlyRepository<TblZonal> repository, [FromQuery(Name = "$filter")] string filter) =>
            {
                return string.IsNullOrWhiteSpace(filter) ? repository.ListAll() : repository.ListAll(ExpressionEx.ODataFiletrToLinqExpression<TblZonal>(filter));
            });
            /*----------DistrictandZonalMappings---------------------------------------------------------------------*/
            var DistrictandZonalMap = app.MapGroup("api/districtzonal");
            DistrictandZonalMap.MapGet("/", (IReadOnlyRepository<TblDistrictandZonal> repository, [FromQuery(Name = "$filter")] string filter) =>
            {
                return string.IsNullOrWhiteSpace(filter) ? repository.ListAll() : repository.ListAll(ExpressionEx.ODataFiletrToLinqExpression<TblDistrictandZonal>(filter));
            });
            /*----------OnGridPowerPlantMappings---------------------------------------------------------------------*/
            var OnGridPowerPlantMap = app.MapGroup("api/OnGridPowerPlantAlreadyCompleted");
            OnGridPowerPlantMap.MapGet("/count", (IReadOnlyRepository<TblOnGridPowerPlantAlreadyCompleted> repository, [FromQuery(Name = "$filter")] string filter) =>
            {
                return string.IsNullOrWhiteSpace(filter) ? repository.ListAll().Count() : repository.ListAll(ExpressionEx.ODataFiletrToLinqExpression<TblOnGridPowerPlantAlreadyCompleted>(filter)).Count();
            });
            OnGridPowerPlantMap.MapGet("/", (IReadOnlyRepository<TblOnGridPowerPlantAlreadyCompleted> repository, [FromQuery(Name = "$filter")] string filter) =>
            {
                return string.IsNullOrWhiteSpace(filter) ? repository.ListAll() : repository.ListAll(ExpressionEx.ODataFiletrToLinqExpression<TblOnGridPowerPlantAlreadyCompleted>(filter));
            });
            OnGridPowerPlantMap.MapPost("/", (IRepository<TblOnGridPowerPlantAlreadyCompleted> repository, TblOnGridPowerPlantAlreadyCompleted data) =>
            {
                //return repository.Insert(data);

                // Temporarily store the byte[] data
                var byteData = OnGridPowerPlantAlreadyCompletedFacade.ExtractByteData(data);

                // Compress each byte[] image data before saving it to the database or disk
                var compressedByteData = ProjectFacade.CompressByteData(byteData);

                // Clear all byte[] properties before saving to the database
                OnGridPowerPlantAlreadyCompletedFacade.ClearByteProperties(data);

                // Insert the modified powerPlant object (without byte[] properties) into the database
                TblOnGridPowerPlantAlreadyCompleted result = repository.Insert(data);

                // Define the base directory inside the "ImageFolder"
                string baseDirectory = Path.Combine("ImageFolder", "OnGridPowerPlantImages");

                // Ensure the base directory exists
                if (!Directory.Exists(baseDirectory))
                {
                    Directory.CreateDirectory(baseDirectory);
                }

                // Save the temporarily stored byte[] data to subfolders
                OnGridPowerPlantAlreadyCompletedFacade.SaveByteColumnsToSubfolders(compressedByteData, baseDirectory, result.Id);

                return result;
            });
            OnGridPowerPlantMap.MapGet("/ProjectCount", (OnGridPowerPlantAlreadyCompletedFacade facade, [FromQuery] long UserId) =>
            {
                return facade.ListAll(UserId);
            });
            OnGridPowerPlantMap.MapGet("/{id}", (IReadOnlyRepository<TblOnGridPowerPlantAlreadyCompleted> repository, long id) =>
            {
                //return repository.Get(id);

                // Retrieve the object from the repository
                TblOnGridPowerPlantAlreadyCompleted powerPlant = repository.Get(id);

                if (powerPlant != null)
                {
                    // Define the base directory inside the "ImageFolder"
                    string baseDirectory = Path.Combine("ImageFolder", "OnGridPowerPlantImages");

                    // Load the byte[] data from the subfolders
                    OnGridPowerPlantAlreadyCompletedFacade.LoadByteDataFromSubfolders(powerPlant, baseDirectory, id);
                }

                return powerPlant;
            });
            //------------Admin-------------------
            OnGridPowerPlantMap.MapGet("/admin/ProjectList", (OnGridPowerPlantAlreadyCompletedFacade facade, [FromQuery] long DistrictId, [FromQuery] long BlockId, [FromQuery] long VillageId, [FromQuery] long SIId, [FromQuery] long UserId, [FromQuery] long WorkingStatus) =>
            {
                var res = facade.OGPPACList(DistrictId, BlockId, VillageId, SIId, UserId, WorkingStatus);
                return res;
            });
            OnGridPowerPlantMap.MapGet("/admin/{Id}", (OnGridPowerPlantAlreadyCompletedFacade facade, long Id) =>
            {
                var res = facade.GetOGPPProject(Id);
                return res;
            });
            OnGridPowerPlantMap.MapGet("/admin/OGPPDownloadProjectList", (OnGridPowerPlantAlreadyCompletedFacade facade, [FromQuery] long DistrictId, [FromQuery] long BlockId, [FromQuery] long VillageId, [FromQuery] long SIId, [FromQuery] long UserId, [FromQuery] long WorkingStatus) =>
            {
                var res = facade.OGPPDownloadProjectList(DistrictId, BlockId, VillageId, SIId, UserId, WorkingStatus);
                return res;
            });
            /*----------SSYRegistration---------------------------------------------------------------------*/
            var SSYRegistrationMap = app.MapGroup("api/SSYRegistrationForm");

            SSYRegistrationMap.MapGet("/count", ([FromServices] IReadOnlyRepository<TblSSYRegistration> repository, [FromQuery(Name = "$filter")] string filter) =>
            {
                return string.IsNullOrWhiteSpace(filter)
                    ? repository.ListAll().Count()
                    : repository.ListAll(ExpressionEx.ODataFiletrToLinqExpression<TblSSYRegistration>(filter)).Count();
            });

            SSYRegistrationMap.MapGet("/", ([FromServices] IReadOnlyRepository<TblSSYRegistration> repository, [FromQuery(Name = "$filter")] string filter) =>
            {
                return string.IsNullOrWhiteSpace(filter)
                    ? repository.ListAll()
                    : repository.ListAll(ExpressionEx.ODataFiletrToLinqExpression<TblSSYRegistration>(filter));
            });

            SSYRegistrationMap.MapPost("/", ([FromServices] IRepository<TblSSYRegistration> repository, TblSSYRegistration data) =>
            {
                return repository.Insert(data);
            });

            SSYRegistrationMap.MapGet("/{id}", ([FromServices] IReadOnlyRepository<TblSSYRegistration> repository, long id) =>
            {
                return repository.Get(id);
            });
            SSYRegistrationMap.MapGet("/getSSYRegLastData", (SSYRegistrationFormFacade facade) =>
            {
                var res = facade.GetLastData();
                return res;
            });

            SSYRegistrationMap.MapGet("/admin/ssyRegDetail", (SSYRegistrationFormFacade facade, [FromQuery] long AdharNo, [FromQuery] long MobileNo) =>
            {
                var res = facade.GetProjectList(AdharNo, MobileNo);
                return res;
            });

            /*----------Bank Detail---------------------------------------------------------------------*/
            var BankDetailMap = app.MapGroup("api/bankDetail");

            BankDetailMap.MapGet("/count", ([FromServices] IReadOnlyRepository<TblBankDetail> repository, [FromQuery(Name = "$filter")] string filter) =>
            {
                return string.IsNullOrWhiteSpace(filter)
                    ? repository.ListAll().Count()
                    : repository.ListAll(ExpressionEx.ODataFiletrToLinqExpression<TblBankDetail>(filter)).Count();
            });

            BankDetailMap.MapGet("/", ([FromServices] IReadOnlyRepository<TblBankDetail> repository, [FromQuery(Name = "$filter")] string filter) =>
            {
                return string.IsNullOrWhiteSpace(filter)
                    ? repository.ListAll()
                    : repository.ListAll(ExpressionEx.ODataFiletrToLinqExpression<TblBankDetail>(filter));
            });

            BankDetailMap.MapPost("/", ([FromServices] IRepository<TblBankDetail> repository, TblBankDetail data) =>
            {
                return repository.Insert(data);
            });

            BankDetailMap.MapGet("/{id}", ([FromServices] IReadOnlyRepository<TblBankDetail> repository, long id) =>
            {
                return repository.Get(id);
            });


            /*----------SSY Payment Master---------------------------------------------------------------------*/
            var SSYPaymentMasterMap = app.MapGroup("api/ssyPaymentMaster");

            SSYPaymentMasterMap.MapGet("/count", ([FromServices] IReadOnlyRepository<TblSSYPaymentsMaster> repository, [FromQuery(Name = "$filter")] string filter) =>
            {
                return string.IsNullOrWhiteSpace(filter)
                    ? repository.ListAll().Count()
                    : repository.ListAll(ExpressionEx.ODataFiletrToLinqExpression<TblSSYPaymentsMaster>(filter)).Count();
            });

            SSYPaymentMasterMap.MapGet("/", ([FromServices] IReadOnlyRepository<TblSSYPaymentsMaster> repository, [FromQuery(Name = "$filter")] string filter) =>
            {
                return string.IsNullOrWhiteSpace(filter)
                    ? repository.ListAll()
                    : repository.ListAll(ExpressionEx.ODataFiletrToLinqExpression<TblSSYPaymentsMaster>(filter));
            });

            SSYPaymentMasterMap.MapPost("/", ([FromServices] IRepository<TblSSYPaymentsMaster> repository, TblSSYPaymentsMaster data) =>
            {
                return repository.Insert(data);
            });

            SSYPaymentMasterMap.MapGet("/{id}", ([FromServices] IReadOnlyRepository<TblSSYPaymentsMaster> repository, long id) =>
            {
                return repository.Get(id);
            });

            /*----------Complaint Register---------------------------------------------------------------------*/
            var ComplaintRegisterMap = app.MapGroup("api/complaintRegister");

            ComplaintRegisterMap.MapGet("/count", ([FromServices] IReadOnlyRepository<TblComplaintRegistration> repository, [FromQuery(Name = "$filter")] string filter) =>
            {
                return string.IsNullOrWhiteSpace(filter)
                    ? repository.ListAll().Count()
                    : repository.ListAll(ExpressionEx.ODataFiletrToLinqExpression<TblComplaintRegistration>(filter)).Count();
            });

            ComplaintRegisterMap.MapGet("/", ([FromServices] IReadOnlyRepository<TblComplaintRegistration> repository, [FromQuery(Name = "$filter")] string filter) =>
            {
                return string.IsNullOrWhiteSpace(filter)
                    ? repository.ListAll()
                    : repository.ListAll(ExpressionEx.ODataFiletrToLinqExpression<TblComplaintRegistration>(filter));
            });

            ComplaintRegisterMap.MapPost("/", ([FromServices] IRepository<TblComplaintRegistration> repository, TblComplaintRegistration data) =>
            {
                var insertedData = repository.Insert(data);
                return insertedData;
            });

            ComplaintRegisterMap.MapGet("/{id}", ([FromServices] IReadOnlyRepository<TblComplaintRegistration> repository, long id) =>
            {
                return repository.Get(id);
            });

            ComplaintRegisterMap.MapGet("/admin/complaintList", (ComplaintManagementFacade facade, [FromQuery] long DistrictId, [FromQuery] long BlockId, [FromQuery] long SIId, [FromQuery] long UserId, [FromQuery] long WorkingStatus) =>
            {
                var res = facade.ComplaintList(DistrictId, BlockId, SIId, UserId, WorkingStatus);
                return res;
            });
            ComplaintRegisterMap.MapGet("/admin/{Id}", (ComplaintManagementFacade facade, long Id) =>
            {
                var res = facade.GetRegisteredComplaintById(Id);
                return res;
            });
            ComplaintRegisterMap.MapGet("/admin/complaintListNotification", (ComplaintManagementFacade facade, long UserId) =>
            {
                var res = facade.ComplaintListNotification(UserId);
                return res;
            });

            /*----------Complaint Audit---------------------------------------------------------------------*/
            var ComplaintAuditMap = app.MapGroup("api/complaintAudit");

            ComplaintAuditMap.MapGet("/count", ([FromServices] IReadOnlyRepository<TblComplaintAudit> repository, [FromQuery(Name = "$filter")] string filter) =>
            {
                return string.IsNullOrWhiteSpace(filter)
                    ? repository.ListAll().Count()
                    : repository.ListAll(ExpressionEx.ODataFiletrToLinqExpression<TblComplaintAudit>(filter)).Count();
            });

            ComplaintAuditMap.MapGet("/", ([FromServices] IReadOnlyRepository<TblComplaintAudit> repository, [FromQuery(Name = "$filter")] string filter) =>
            {
                return string.IsNullOrWhiteSpace(filter)
                    ? repository.ListAll()
                    : repository.ListAll(ExpressionEx.ODataFiletrToLinqExpression<TblComplaintAudit>(filter));
            });

            ComplaintAuditMap.MapPost("/", ([FromServices] IRepository<TblComplaintAudit> repository, TblComplaintAudit data) =>
            {
                var insertedData = repository.Insert(data);
                return insertedData;
            });

            ComplaintAuditMap.MapGet("/{id}", ([FromServices] IReadOnlyRepository<TblComplaintAudit> repository, long id) =>
            {
                return repository.Get(id);
            });

            /*----------Complaint Status History---------------------------------------------------------------------*/
            var ComplaintStatusHistoryMap = app.MapGroup("api/complaintStatusHistory");

            ComplaintStatusHistoryMap.MapGet("/count", ([FromServices] IReadOnlyRepository<TblComplaintStatusHistory> repository, [FromQuery(Name = "$filter")] string filter) =>
            {
                return string.IsNullOrWhiteSpace(filter)
                    ? repository.ListAll().Count()
                    : repository.ListAll(ExpressionEx.ODataFiletrToLinqExpression<TblComplaintStatusHistory>(filter)).Count();
            });

            ComplaintStatusHistoryMap.MapGet("/", ([FromServices] IReadOnlyRepository<TblComplaintStatusHistory> repository, [FromQuery(Name = "$filter")] string filter) =>
            {
                return string.IsNullOrWhiteSpace(filter)
                    ? repository.ListAll()
                    : repository.ListAll(ExpressionEx.ODataFiletrToLinqExpression<TblComplaintStatusHistory>(filter));
            });

            ComplaintStatusHistoryMap.MapPost("/", ([FromServices] IRepository<TblComplaintStatusHistory> repository, TblComplaintStatusHistory data) =>
            {
                var insertedData = repository.Insert(data);
                return insertedData;
            });

            ComplaintStatusHistoryMap.MapGet("/{id}", ([FromServices] IReadOnlyRepository<TblComplaintStatusHistory> repository, long id) =>
            {
                return repository.Get(id);
            });

            /*----------Complaint Action---------------------------------------------------------------------*/
            var ComplaintActionMap = app.MapGroup("api/complaintAction");

            ComplaintActionMap.MapGet("/count", ([FromServices] IReadOnlyRepository<TblComplaintAction> repository, [FromQuery(Name = "$filter")] string filter) =>
            {
                return string.IsNullOrWhiteSpace(filter)
                    ? repository.ListAll().Count()
                    : repository.ListAll(ExpressionEx.ODataFiletrToLinqExpression<TblComplaintAction>(filter)).Count();
            });

            ComplaintActionMap.MapGet("/", ([FromServices] IReadOnlyRepository<TblComplaintAction> repository, [FromQuery(Name = "$filter")] string filter) =>
            {
                return string.IsNullOrWhiteSpace(filter)
                    ? repository.ListAll()
                    : repository.ListAll(ExpressionEx.ODataFiletrToLinqExpression<TblComplaintAction>(filter));
            });

            ComplaintActionMap.MapPost("/", ([FromServices] IRepository<TblComplaintAction> repository, TblComplaintAction data) =>
            {
                var insertedData = repository.Insert(data);
                return insertedData;
            });

            ComplaintActionMap.MapGet("/{id}", ([FromServices] IReadOnlyRepository<TblComplaintAction> repository, long id) =>
            {
                return repository.Get(id);
            });

            /*----------Complaint Escalation---------------------------------------------------------------------*/
            var ComplaintEscalationMap = app.MapGroup("api/complaintEscalation");

            ComplaintEscalationMap.MapGet("/count", ([FromServices] IReadOnlyRepository<TblEscalateComplaint> repository, [FromQuery(Name = "$filter")] string filter) =>
            {
                return string.IsNullOrWhiteSpace(filter)
                    ? repository.ListAll().Count()
                    : repository.ListAll(ExpressionEx.ODataFiletrToLinqExpression<TblEscalateComplaint>(filter)).Count();
            });

            ComplaintEscalationMap.MapGet("/", ([FromServices] IReadOnlyRepository<TblEscalateComplaint> repository, [FromQuery(Name = "$filter")] string filter) =>
            {
                return string.IsNullOrWhiteSpace(filter)
                    ? repository.ListAll()
                    : repository.ListAll(ExpressionEx.ODataFiletrToLinqExpression<TblEscalateComplaint>(filter));
            });

            ComplaintEscalationMap.MapPost("/", ([FromServices] IRepository<TblEscalateComplaint> repository, TblEscalateComplaint data) =>
            {
                var insertedData = repository.Insert(data);
                return insertedData;
            });

            ComplaintEscalationMap.MapGet("/{id}", ([FromServices] IReadOnlyRepository<TblEscalateComplaint> repository, long id) =>
            {
                return repository.Get(id);
            });

            /*----------System Integrator User---------------------------------------------------------------------*/
            var SIUserMap = app.MapGroup("api/SIUser");

            SIUserMap.MapGet("/count", ([FromServices] IReadOnlyRepository<TblSIUser> repository, [FromQuery(Name = "$filter")] string filter) =>
            {
                return string.IsNullOrWhiteSpace(filter)
                    ? repository.ListAll().Count()
                    : repository.ListAll(ExpressionEx.ODataFiletrToLinqExpression<TblSIUser>(filter)).Count();
            });

            SIUserMap.MapGet("/", ([FromServices] IReadOnlyRepository<TblSIUser> repository, [FromQuery(Name = "$filter")] string filter) =>
            {
                return string.IsNullOrWhiteSpace(filter)
                    ? repository.ListAll()
                    : repository.ListAll(ExpressionEx.ODataFiletrToLinqExpression<TblSIUser>(filter));
            });

            SIUserMap.MapPost("/", ([FromServices] IRepository<TblSIUser> repository, TblSIUser data) =>
            {
                var insertedData = repository.Insert(data);
                return insertedData;
            });

            SIUserMap.MapGet("/{id}", ([FromServices] IReadOnlyRepository<TblSIUser> repository, long id) =>
            {
                return repository.Get(id);
            });
            SIUserMap.MapPost("/SendSILoginOTP", (SIUserFacade facade, SILoginOTPModel otpRequest, MtalkzSmsService smsService) =>
            {
                var res = facade.GetOtp(otpRequest);
                //GrievanceWAService obj = new(configuration);
                //obj.sendSILoginOtp(res.Data.MobileNumber, res.Data.OtpValue);
                var otpStatus = smsService.SendLoginOtp(res.Data.MobileNumber, res.Data.OtpValue);
                return res;
            });
            SIUserMap.MapGet("/UserProfile", (SIUserFacade facade, [FromQuery] long UserId) =>
            {
                var userDetail = facade.GetUserProfile(UserId);
                return userDetail;
            });


            /*----------Grievance Forwarding---------------------------------------------------------------------*/
            var GrievanceForwardingMap = app.MapGroup("api/GrievanceForwarding");

            GrievanceForwardingMap.MapGet("/count", ([FromServices] IReadOnlyRepository<TblGrievanceForwarding> repository, [FromQuery(Name = "$filter")] string filter) =>
            {
                return string.IsNullOrWhiteSpace(filter)
                    ? repository.ListAll().Count()
                    : repository.ListAll(ExpressionEx.ODataFiletrToLinqExpression<TblGrievanceForwarding>(filter)).Count();
            });

            GrievanceForwardingMap.MapGet("/", ([FromServices] IReadOnlyRepository<TblGrievanceForwarding> repository, [FromQuery(Name = "$filter")] string filter) =>
            {
                return string.IsNullOrWhiteSpace(filter)
                    ? repository.ListAll()
                    : repository.ListAll(ExpressionEx.ODataFiletrToLinqExpression<TblGrievanceForwarding>(filter));
            });

            GrievanceForwardingMap.MapPost("/", ([FromServices] IRepository<TblGrievanceForwarding> repository, TblGrievanceForwarding data) =>
            {
                // Temporarily store the byte[] data
                var byteData = GrievanceFacade.ExtractByteDataGrievanceForwarding(data);

                // Compress each byte[] image data before saving it to the database or disk
                //var compressedByteData = ProjectFacade.CompressByteData(byteData);

                // Clear all byte[] properties before saving to the database
                GrievanceFacade.ClearBytePropertiesGrievanceForwarding(data);

                // Insert the modified powerPlant object (without byte[] properties) into the database
                TblGrievanceForwarding result = repository.Insert(data);

                // Define the base directory inside the "ImageFolder"
                string baseDirectory = Path.Combine("ImageFolder", "GrievanceImages");

                // Ensure the base directory exists
                if (!Directory.Exists(baseDirectory))
                {
                    Directory.CreateDirectory(baseDirectory);
                }

                // Save the temporarily stored byte[] data to subfolders
                GrievanceFacade.SaveByteColumnsToSubfolders(byteData, baseDirectory, result.Id);

                return result;
            });

            GrievanceForwardingMap.MapGet("/{id}", ([FromServices] IReadOnlyRepository<TblGrievanceForwarding> repository, long id) =>
            {
                return repository.Get(id);
            });
            GrievanceForwardingMap.MapPatch("/", (IRepository<TblGrievanceForwarding> repository, TblGrievanceForwarding data) =>
            {
                var byteData = GrievanceFacade.ExtractByteDataGrievanceForwarding(data);
                GrievanceFacade.ClearBytePropertiesGrievanceForwarding(data);
                TblGrievanceForwarding result = repository.Update(data);

                string baseDirectory = Path.Combine("ImageFolder", "GrievanceImages");

                if (!Directory.Exists(baseDirectory))
                {
                    Directory.CreateDirectory(baseDirectory);
                }
                GrievanceFacade.SaveByteColumnsToSubfolders(byteData, baseDirectory, result.Id);
                return result;
            });

            GrievanceForwardingMap.MapGet("/admin/GetForwardedGrievanceList", (GrievanceFacade facade, [FromQuery] long UserId, [FromQuery] long SiId, [FromQuery] long DistId, [FromQuery] long Status) =>
            {
                var Glist = facade.GetForwardedGrievanceList(UserId, SiId, DistId, Status);
                return Glist;
            });
            GrievanceForwardingMap.MapGet("/admin/GetForwardedGrievanceDetail", (GrievanceFacade facade, [FromQuery] long GrievanceId) =>
            {
                var Glist = facade.GetForwardedGrievanceDetail(GrievanceId);
                return Glist;
            });
            //**************************************Grievance Revertion Log****************************************************
            var GrievanceRevertionMap = app.MapGroup("api/grievanceRevertion");

            GrievanceRevertionMap.MapGet("/count", ([FromServices] IReadOnlyRepository<TblGrievanceRevertionLog> repository, [FromQuery(Name = "$filter")] string filter) =>
            {
                return string.IsNullOrWhiteSpace(filter)
                    ? repository.ListAll().Count()
                    : repository.ListAll(ExpressionEx.ODataFiletrToLinqExpression<TblGrievanceRevertionLog>(filter)).Count();
            });

            GrievanceRevertionMap.MapGet("/", ([FromServices] IReadOnlyRepository<TblGrievanceRevertionLog> repository, [FromQuery(Name = "$filter")] string filter) =>
            {
                return string.IsNullOrWhiteSpace(filter)
                    ? repository.ListAll()
                    : repository.ListAll(ExpressionEx.ODataFiletrToLinqExpression<TblGrievanceRevertionLog>(filter));
            });

            GrievanceRevertionMap.MapPost("/", ([FromServices] IRepository<TblGrievanceRevertionLog> repository, TblGrievanceRevertionLog data) =>
            {
                TblGrievanceRevertionLog result = repository.Insert(data);

                return result;
            });

            GrievanceRevertionMap.MapGet("/{id}", ([FromServices] IReadOnlyRepository<TblGrievanceRevertionLog> repository, long id) =>
            {
                return repository.Get(id);
            });
            GrievanceRevertionMap.MapPatch("/", (IRepository<TblGrievanceRevertionLog> repository, TblGrievanceRevertionLog data) =>
            {
                TblGrievanceRevertionLog result = repository.Update(data);

                return result;
            });
            GrievanceRevertionMap.MapDelete("/{id}", (IRepository<TblGrievanceRevertionLog> repository, long id) =>
            {
                repository.Delete(id);
                return id;
            });

            //**************************************Grievance Deletion Log****************************************************
            var GrievanceDeleteMap = app.MapGroup("api/grievanceDeleteLog");

            GrievanceDeleteMap.MapGet("/count", ([FromServices] IReadOnlyRepository<TblDeleteGrievanceLog> repository, [FromQuery(Name = "$filter")] string filter) =>
            {
                return string.IsNullOrWhiteSpace(filter)
                    ? repository.ListAll().Count()
                    : repository.ListAll(ExpressionEx.ODataFiletrToLinqExpression<TblDeleteGrievanceLog>(filter)).Count();
            });

            GrievanceDeleteMap.MapGet("/", ([FromServices] IReadOnlyRepository<TblDeleteGrievanceLog> repository, [FromQuery(Name = "$filter")] string filter) =>
            {
                return string.IsNullOrWhiteSpace(filter)
                    ? repository.ListAll()
                    : repository.ListAll(ExpressionEx.ODataFiletrToLinqExpression<TblDeleteGrievanceLog>(filter));
            });

            GrievanceDeleteMap.MapPost("/", ([FromServices] IRepository<TblDeleteGrievanceLog> repository, TblDeleteGrievanceLog data) =>
            {
                TblDeleteGrievanceLog result = repository.Insert(data);

                return result;
            });

            GrievanceDeleteMap.MapGet("/{id}", ([FromServices] IReadOnlyRepository<TblDeleteGrievanceLog> repository, long id) =>
            {
                return repository.Get(id);
            });
            GrievanceDeleteMap.MapPatch("/", (IRepository<TblDeleteGrievanceLog> repository, TblDeleteGrievanceLog data) =>
            {
                TblDeleteGrievanceLog result = repository.Update(data);

                return result;
            });
            GrievanceDeleteMap.MapDelete("/{id}", (IRepository<TblDeleteGrievanceLog> repository, long id) =>
            {
                repository.Delete(id);
                return id;
            });

        }
    }
}

