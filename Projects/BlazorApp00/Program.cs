using BlazorApp00.Components;
using BlazorApp00.Components.Account;
using BlazorApp00.Data;
using DbContexts;
using DbModels;
using DbProviders;
using Logging;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Modals;
using UnitOfWorks;
using IdentityManagement;
using Navigation;
using Microsoft.AspNetCore.Authorization;
using Localization;
using System.Globalization;
using Microsoft.AspNetCore.Localization;

var builder = WebApplication.CreateBuilder(args);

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
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(connectionString));

// Yönerge 01: XDbContext
builder.Services.AddDbContextFactory<XDbContext>(options =>
    options.UseSqlServer(connectionString));

builder.Services.AddDatabaseDeveloperPageExceptionFilter();

builder.Services.AddIdentityCore<ApplicationUser>(options =>
    {
        options.SignIn.RequireConfirmedAccount = true;
        options.User.RequireUniqueEmail = true;
    })
    .AddRoles<IdentityRole>()
    .AddEntityFrameworkStores<ApplicationDbContext>()
    .AddSignInManager()
    .AddDefaultTokenProviders();
builder.Services.AddSingleton<IEmailSender<ApplicationUser>, IdentityNoOpEmailSender>();

// Yönerge 03: UnitOfWork - DbProvider - DbModel
builder.Services.AddScoped<IUnitOfWork>(_ => UnitOfWork.Create(connectionString));
builder.Services.AddScoped(typeof(IDbProvider<>), typeof(DbProvider<>));
builder.Services.AddTransient(typeof(IDbModel<>), typeof(DbModel<>));

// Yönerge 05: Modal
builder.Services.AddScoped<ModalService>();

// Yönerge 06: Statik dosyalar ve kalıcı uygulama verileri
builder.Services.AddSingleton<FileStorage.ExternalFileStorageService>();

// Yönerge 07: Loglama
builder.Services.AddSingleton<FileLogger>();
builder.Services.AddScoped<DbLogger>();
builder.Services.AddScoped<LogService>();
builder.Services.AddScoped<LogReader>();
builder.Services.AddScoped<UserAdministrationService>();
builder.Services.AddAuthorization();
builder.Services.AddSingleton<NavMenuService>();
builder.Services.AddSingleton<UserAccessService>();
builder.Services.AddSingleton<IAuthorizationPolicyProvider, NavMenuAuthorizationPolicyProvider>();
builder.Services.AddSingleton<IAuthorizationHandler, NavMenuAuthorizationHandler>();

// 10-1: RESX
builder.Services.AddLocalization();
builder.Services.AddSingleton<ResxLanguageCatalog>();

// 10-2: JSON
builder.Services.AddSingleton<LanguageFiles>();
builder.Services.AddSingleton<JsonLocalizer>();
builder.Services.AddScoped<LanguageAdministrationService>();

// Ortak kültür yapılandırması (tek kez)
builder.Services.Configure<RequestLocalizationOptions>(options =>
{
    var cultures = CultureInfo.GetCultures(CultureTypes.AllCultures).Where(culture => culture.Name.Length > 0).ToArray();
    options.DefaultRequestCulture = new("tr");
    options.SupportedCultures = cultures;
    options.SupportedUICultures = cultures;
    options.RequestCultureProviders = [new CookieRequestCultureProvider(), new AcceptLanguageHeaderRequestCultureProvider()];
});

var app = builder.Build();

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

app.UseHttpsRedirection();

app.UseStaticFiles();

// Yönerge 06: Statik yayın (/uploads)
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

app.Run();