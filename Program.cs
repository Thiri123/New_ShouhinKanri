using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using New_ShouhinKanri.Data;
using New_ShouhinKanri.DL;
using New_ShouhinKanri.Models.Admin;
using New_ShouhinKanri.Services.Admin;
using Microsoft.AspNetCore.Authentication.Cookies;
using New_ShouhinKanri.Models;
using New_ShouhinKanri.Services;
using New_ShouhinKanri.Services.Auth;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews(options =>
    {
        // Form Access: every action checks that the user has the form (Filters/FormAccessFilter.cs)
        options.Filters.Add<New_ShouhinKanri.Filters.FormAccessFilter>();
    })

    // Admin feature folder: Admin/Views/{controller}/{action}.cshtml
    // ({1} = controller name, {0} = action name)
    .AddRazorOptions(options => options.ViewLocationFormats.Add("/Admin/Views/{1}/{0}.cshtml"))

    // Japanese / English: translations in Resources/SharedResource.*.resx
    .AddViewLocalization()
    // [Required(ErrorMessage = "...")], [Display(Name = "...")] are looked up in the same files
    .AddDataAnnotationsLocalization(options =>
        options.DataAnnotationLocalizerProvider = (type, factory) => factory.Create(typeof(New_ShouhinKanri.SharedResource)));
builder.Services.AddLocalization(options => options.ResourcesPath = "Resources");
// Database Connection
builder.Services.AddDbContext<ShouhinKanriDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection")
    )
);
// User Management DL
builder.Services.AddScoped<IUserEntryRepository, UserManagement_DL>();
builder.Services.AddScoped<IItemImportRepository, ItemImport_DL>();

// User Management Service
builder.Services.AddScoped<IUserManagementService, UserManagementService>();
builder.Services.AddScoped<ICatalogCheckService, CatalogCheckService>();


// Form List (M_Program) DL + Service
builder.Services.AddScoped<IFormListRepository, FormList_DL>();
builder.Services.AddScoped<IFormListService, FormListService>();

// Form Access (UserAccessProgram) DL + Service
builder.Services.AddScoped<IFormAccessRepository, FormAccess_DL>();
builder.Services.AddScoped<IFormAccessService, FormAccessService>();

// Form Access check (menu + every request): Services/Auth/FormAccessChecker.cs
builder.Services.AddMemoryCache();
builder.Services.AddSingleton<FormAccessCacheReset>();
builder.Services.AddScoped<IFormAccessChecker, FormAccessChecker>();

// Dashboard (T_Import history) DL + Service
builder.Services.AddScoped<IDashboardRepository, Dashboard_DL>();
builder.Services.AddScoped<New_ShouhinKanri.Services.Dashboard.IDashboardService, New_ShouhinKanri.Services.Dashboard.DashboardService>();

// Master Data Management (M_CommonBrand, M_Season, M_Supplier_C/T, M_Year, M_Maker)
builder.Services.AddScoped<IMasterRepository, Master_DL>();
builder.Services.AddScoped<New_ShouhinKanri.Services.Master.IMasterService, New_ShouhinKanri.Services.Master.MasterService>();

// Password Hasher
builder.Services.AddScoped<IPasswordHasher<UserEntryViewModel>, PasswordHasher<UserEntryViewModel>>();
// Password Service
builder.Services.AddScoped<IPasswordService, PasswordService>();

// Authentication
builder.Services
    .AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Auth/Login";
        options.AccessDeniedPath = "/Auth/AccessDenied";
        options.Cookie.HttpOnly = true;
        options.Cookie.SecurePolicy = CookieSecurePolicy.SameAsRequest;
        options.ExpireTimeSpan = TimeSpan.FromHours(8);
        options.SlidingExpiration = true;

        // API calls from JavaScript (/api/...): answer 401/403 instead of sending the login page HTML
        options.Events.OnRedirectToLogin = context =>
        {
            if (context.Request.Path.StartsWithSegments("/api"))
                context.Response.StatusCode = StatusCodes.Status401Unauthorized;
            else
                context.Response.Redirect(context.RedirectUri);
            return Task.CompletedTask;
        };
        options.Events.OnRedirectToAccessDenied = context =>
        {
            if (context.Request.Path.StartsWithSegments("/api"))
                context.Response.StatusCode = StatusCodes.Status403Forbidden;
            else
                context.Response.Redirect(context.RedirectUri);
            return Task.CompletedTask;
        };
    });

// Every page and API needs login by default.
// Open pages are marked [AllowAnonymous] (Login, AccessDenied, Error).
// Admin pages also need the admin role: [Authorize(Roles = UserRoles.AdminRole)]
builder.Services.AddAuthorization(options =>
{
    options.FallbackPolicy = new Microsoft.AspNetCore.Authorization.AuthorizationPolicyBuilder()
        .RequireAuthenticatedUser()
        .Build();
});
builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});
var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Dashboard/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

// Language: Japanese by default. The top-bar switch writes the ".AspNetCore.Culture"
// cookie (see site.js); only that cookie changes the language, not the browser setting.
var localization = new Microsoft.AspNetCore.Builder.RequestLocalizationOptions()
    .SetDefaultCulture("ja")
    .AddSupportedCultures("ja", "en")
    .AddSupportedUICultures("ja", "en");
localization.RequestCultureProviders = new List<Microsoft.AspNetCore.Localization.IRequestCultureProvider>
{
    new Microsoft.AspNetCore.Localization.CookieRequestCultureProvider()
};
app.UseRequestLocalization(localization);

app.UseRouting();
app.UseSession();
app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Auth}/{action=Login}/{id?}");

app.Run();
