using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.EntityFrameworkCore;
using MonitoringList.Services;
using NLog;
using NLog.Web;
using SMSv1.Areas.Identity.Data;
using SMSv1.Integration;
using SMSv1.Integration.Imp;
using SMSv1.Repositories;
using SMSv1.Services;
using SMSv1.Services.Imp;
using RoleConstant = SMSv1.Constant.RoleConstant;

// Early init of NLog to allow startup and exception logging, before host is built
var logger = NLog.LogManager.Setup().LoadConfigurationFromAppSettings().GetCurrentClassLogger();
logger.Debug("init main");

try
{

    var builder = WebApplication.CreateBuilder(args);

    // NLog: Setup NLog for Dependency injection
    builder.Logging.ClearProviders();
    builder.Host.UseNLog();


    var connectionString = builder.Configuration.GetConnectionString("ApplicationDbContextConnection") ?? throw new InvalidOperationException("Connection string 'ApplicationDbContextConnection' not found.");

    builder.Services.AddDbContext<ApplicationDbContext>(options =>
        options.UseMySql(connectionString, new MySqlServerVersion(new Version(8, 0, 11))));

    builder.Services.AddDefaultIdentity<ApplicationUser>(options => options.SignIn.RequireConfirmedAccount = true)
        .AddRoles<IdentityRole>()
        .AddEntityFrameworkStores<ApplicationDbContext>();

    // Force Identity's security stamp to be validated every minute.
    builder.Services.Configure<SecurityStampValidatorOptions>(o =>
                       o.ValidationInterval = TimeSpan.FromMinutes(0));

    // Add services to the container.
    builder.Services.AddControllersWithViews();

    var URL = builder.Configuration.GetValue<string>("API:URL");

    // Add services to the container.
    builder.Services.AddControllersWithViews();
    builder.Services.AddHttpClient("SMSAPI", client => { client.BaseAddress = new Uri(URL); });

    builder.Services.AddScoped<IEmailSender, EmailSender>();
    builder.Services.AddScoped<IAPIHandlingService, APIHandlingService>();
    builder.Services.AddScoped<ITempDataAccessor, TempDataAccessor>();
    builder.Services.AddScoped<LoginRepository>();
    builder.Services.AddScoped<UserRepository>();
    builder.Services.AddScoped<SystemSettingRepository>();

    builder.Services.AddScoped<ITransactionService, TransactionService>();
    builder.Services.AddScoped<IIntegrationAPI, IntegrationAPI>();
    builder.Services.AddScoped<IAPIHandlingServiceV2, APIHandlingServiceV2>();
    builder.Services.AddScoped<IBranchService, BranchService>();
    builder.Services.AddScoped<IStockService, StockService>();
    builder.Services.AddScoped<IMemberService, MemberService>();
    builder.Services.AddScoped<IStockCatService, StockCatService>();
    builder.Services.AddScoped<IStockTypeService, StockTypeService>();
    builder.Services.AddScoped<IStaffService, StaffService>();
    builder.Services.AddScoped<IHomeService, HomeService>();
    builder.Services.AddScoped<ICampaignService, CampaignService>();
    builder.Services.AddScoped<IStockTransferAccessService, StockTransferAccessService>();
    builder.Services.AddScoped<IStockTransferService, StockTransferService>();
    builder.Services.AddScoped<ISystemLookupService, SystemLookupService>();
    builder.Services.AddScoped<ICheckerService, CheckerService>();
    builder.Services.AddScoped<IInstallmentPlanService, InstallmentPlanService>();

    #region Authorization

    AddAuthorizationPolicies(builder.Services);

    #endregion

    var app = builder.Build();

    // Configure the HTTP request pipeline.
    if (!app.Environment.IsDevelopment())
    {
        app.UseExceptionHandler("/Home/Error");
    }

    app.UseDeveloperExceptionPage();
    app.UseStaticFiles();

    app.UseRouting();

    app.UseAuthentication();

    app.UseAuthorization();

    //app.Use((context, next) =>
    //{
    //    if (context.Request.Path != "/Home/Error")
    //    {
    //        context.Request.Scheme = "https";
    //        context.Response.Redirect("/Home/Error");
    //    }

    //    return next();
    //});

    app.MapControllerRoute(
        name: "default",
        pattern: "{controller=Home}/{action=Index}/{id?}");

    app.MapRazorPages();

    app.Run();
}
catch (Exception exception)
{
    // NLog: catch setup errors
    logger.Error(exception, "Stopped program because of exception");
    throw;
}
finally
{
    // Ensure to flush and stop internal timers/threads before application-exit (Avoid segmentation fault on Linux)
    NLog.LogManager.Shutdown();
}


void AddAuthorizationPolicies(IServiceCollection services)
{
    services.AddAuthorization(options =>
    {
        options.AddPolicy(RoleConstant.Developer, policy => policy.RequireRole(RoleConstant.Developer));
        options.AddPolicy(RoleConstant.Admin, policy => policy.RequireRole(RoleConstant.Admin));
        options.AddPolicy(RoleConstant.Office, policy => policy.RequireRole(RoleConstant.Office));
        options.AddPolicy(RoleConstant.Outlet, policy => policy.RequireRole(RoleConstant.Outlet));
    });
}