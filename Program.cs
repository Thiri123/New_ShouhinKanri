using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using New_ShouhinKanri.Data;
using New_ShouhinKanri.DL;
using New_ShouhinKanri.Models.Admin;
using New_ShouhinKanri.Services.Admin;
var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews()
    // Admin feature folder: Admin/Views/{controller}/{action}.cshtml
    // ({1} = controller name, {0} = action name)
    .AddRazorOptions(options => options.ViewLocationFormats.Add("/Admin/Views/{1}/{0}.cshtml"));

// Database connection
builder.Services.AddDbContext<ShouhinKanriDbContext>(options =>
options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));
// User Management DL
builder.Services.AddScoped<IUserEntryRepository, UserManagement_DL>();
builder.Services.AddScoped<IItemImportRepository, ItemImport_DL>();

// User Management Service
builder.Services.AddScoped<IUserManagementService, UserManagementService>();
builder.Services.AddScoped<ICatalogCheckService, CatalogCheckService>();


// Password Hasher
builder.Services.AddScoped<IPasswordHasher<UserEntryViewModel>,PasswordHasher<UserEntryViewModel>>();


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

app.UseRouting();

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Dashboard}/{action=Index}/{id?}");

app.Run();
