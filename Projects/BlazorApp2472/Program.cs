using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Localization;
using Microsoft.EntityFrameworkCore;
using System.Globalization;
using BlazorApp2472.Components;
using BlazorApp2472.Components.Account;
using BlazorApp2472.Data;
using DbContexts;
using DbModels;
using DbProviders;
using UnitOfWorks;
using Modals;
using Logging;
using IdentityManagement;
using Navigation;
using Localization;

var builder = WebApplication.CreateBuilder(args);

var storageRoot = builder.Configuration["ExternalFileStorage:RootPath"]
    ?? Path.Combine("..", "..", "Files", builder.Environment.ApplicationName + "A");
var dataProtectionPath = Path.GetFullPath(
    Path.Combine(builder.Environment.ContentRootPath, storageRoot, "App_Data", "DataProtection-Keys"));
Directory.CreateDirectory(dataProtectionPath);
builder.Services.AddDataProtection()
    .PersistKeysToFileSystem(new DirectoryInfo(dataProtectionPath));

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

builder.Services.AddCascadingAuthenticationState();
builder.Services.AddScoped<IdentityUserAccessor>();
builder.Services.AddScoped<IdentityRedirectManager>();
builder.Services.AddScoped<AuthenticationStateProvider, IdentityRevalidatingAuthenticationStateProvider>();

builder.Services.AddAuthentication(options =>
    {
        options.DefaultScheme = IdentityConstants.ApplicationScheme;
        options.DefaultSignInScheme = IdentityConstants.ExternalScheme;
    })
    .AddIdentityCookies();

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection") ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");

builder.Services.AddScoped<IUnitOfWork>(_ => UnitOfWork.Create(connectionString));
builder.Services.AddScoped(typeof(IDbProvider<>), typeof(DbProvider<>));
builder.Services.AddTransient(typeof(IDbModel<>), typeof(DbModel<>));
builder.Services.AddScoped<ModalService>();
builder.Services.AddSingleton<FileStorage.ExternalFileStorageService>();

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(connectionString));

builder.Services.AddDbContextFactory<XDbContext>(options =>
    options.UseSqlServer(connectionString));

builder.Services.AddDatabaseDeveloperPageExceptionFilter();

builder.Services.AddIdentityCore<ApplicationUser>(options =>
    {
        options.SignIn.RequireConfirmedAccount = true;
        options.User.RequireUniqueEmail = true;
        options.Password.RequiredUniqueChars = 1;
        options.Password.RequiredLength = 6;
        options.Password.RequireDigit = true;
        options.Password.RequireLowercase = true;
        options.Password.RequireUppercase = true;
        options.Password.RequireNonAlphanumeric = true;
    })
    .AddRoles<IdentityRole>()
    .AddEntityFrameworkStores<ApplicationDbContext>()
    .AddSignInManager()
    .AddDefaultTokenProviders();

builder.Services.AddSingleton<IEmailSender<ApplicationUser>, IdentityNoOpEmailSender>();
builder.Services.AddSingleton<FileLogger>();
builder.Services.AddScoped<DbLogger>();
builder.Services.AddScoped<LogService>();
builder.Services.AddScoped<LogReader>();

builder.Services.AddScoped<UserAdministrationService>();
builder.Services.AddSingleton<NavMenuService>();
builder.Services.AddSingleton<UserAccessService>();
builder.Services.AddSingleton<IAuthorizationPolicyProvider, NavMenuAuthorizationPolicyProvider>();
builder.Services.AddSingleton<IAuthorizationHandler, NavMenuAuthorizationHandler>();
builder.Services.AddAuthorization();

builder.Services.AddLocalization();
builder.Services.AddSingleton<ResxLanguageCatalog>();
builder.Services.AddSingleton<LanguageFiles>();
var resxCultureCookieName = $"{builder.Environment.ApplicationName}.Culture";
builder.Services.AddSingleton(new ResxCultureCookieOptions(resxCultureCookieName));
builder.Services.AddScoped<JsonLocalizer>();
builder.Services.AddScoped<LanguageAdministrationService>();

builder.Services.Configure<RequestLocalizationOptions>(options =>
{
    var cultures = CultureInfo.GetCultures(CultureTypes.AllCultures).Where(culture => culture.Name.Length > 0).ToArray();
    options.DefaultRequestCulture = new("tr");
    options.SupportedCultures = cultures;
    options.SupportedUICultures = cultures;
    options.RequestCultureProviders =
    [
        new CookieRequestCultureProvider { CookieName = resxCultureCookieName },
        new AcceptLanguageHeaderRequestCultureProvider()
    ];
});

// API: yerel ders örneği; her yayın kendi controller uç noktalarını çağırır.
builder.Services.AddHttpClient("WarehouseApi", client => client.Timeout = TimeSpan.FromSeconds(60))
    .ConfigurePrimaryHttpMessageHandler(() => new HttpClientHandler { AllowAutoRedirect = false, UseCookies = false });
builder.Services.AddScoped<Authorization.OperationAuthorization>();
builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<ApiServices.ApiSessionState>();
builder.Services.AddScoped<ApiServices.ApiService>();
builder.Services.AddSingleton<ApiServices.StockItemApiDefinition>();
builder.Services.AddScoped<ApiServices.StockItemApiService>();
builder.Services.AddSingleton<ApiServices.ShelfApiDefinition>();
builder.Services.AddScoped<ApiServices.ShelfApiService>();
builder.Services.AddControllers();

// Dosya yükleme: ortak depolama, aktarım ve tabloya özel resim alanı eşleştirmesi
builder.Services.AddSingleton<FileStorage.FileUploadStore>();
builder.Services.AddScoped<FileStorage.UploadFileService>();
builder.Services.AddScoped<FileStorage.StockItemImageService>();

// Rapor: eğitim amaçlı Community lisansı ve PDF/CSV üretimi
QuestPDF.Settings.License = QuestPDF.Infrastructure.LicenseType.Community;
builder.Services.AddSingleton<Reports.ReportImageReader>();
builder.Services.AddSingleton<Reports.ReportRenderer>();
builder.Services.AddSingleton<Reports.StockItemReport>();
builder.Services.AddSingleton<Reports.ShelfReport>();

// Grafikler: ScottPlot servis kaydı
builder.Services.AddSingleton<Charts.ScottPlotChartService>();

var app = builder.Build();

// Keep the built-in roles in the local Identity database so account creation and
// permission checks do not depend on an external identity source.
await using (var identityScope = app.Services.CreateAsyncScope())
{
    var roleManager = identityScope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
    foreach (var roleName in new[] { Navigation.NavMenuService.SystemAdmin,
                 Navigation.NavMenuService.AdminRole, Navigation.NavMenuService.UserRole })
    {
        if (await roleManager.RoleExistsAsync(roleName)) continue;
        var result = await roleManager.CreateAsync(new IdentityRole(roleName));
        if (!result.Succeeded)
            throw new InvalidOperationException($"Could not create the built-in '{roleName}' role: " +
                string.Join(" ", result.Errors.Select(error => error.Description)));
    }
}

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseMigrationsEndPoint();
}
else
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

if (app.Configuration.GetValue("HttpsRedirection:Enabled", true))
    app.UseHttpsRedirection();

app.UseStaticFiles();
var storage = app.Services.GetRequiredService<FileStorage.ExternalFileStorageService>();
app.UseStaticFiles(new StaticFileOptions { FileProvider = storage.Provider, RequestPath = FileStorage.ExternalFileStorageService.RequestPath });

app.UseRequestLocalization();

app.UseAuthentication();
app.UseAuthorization();
app.UseAntiforgery();

app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

// Add additional endpoints required by the Identity /Account Razor components.
app.MapAdditionalIdentityEndpoints();
app.MapResxLanguageEndpoint();
app.MapJsonLanguageEndpoint();
app.MapControllers();

app.Run();
