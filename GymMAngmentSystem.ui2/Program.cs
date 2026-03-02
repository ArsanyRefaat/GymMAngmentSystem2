using GymManagementSystem.Domain.Interfaces;
using GymManagementSystem.Domain.mappings;
using GymManagementSystem.Domain.Services;
using GymManagementSystem.Infrastructure.Entities;
using GymManagementSysytem.InfraStructure.Context;
using GymManagementSysytem.InfraStructure.Data;
using GymManagementSysytem.InfraStructure.Interfaces;
using GymManagementSysytem.InfraStructure.Repositories;
using GymManagementSysytem.InfraStructure.Services.UOW;
using GymManagementSysytem.InfraStructure.UOW;
using GymMangementSystem.Domain.Interfaces;
using GymMangementSystem.Domain.mapping;
using GymMangementSystem.Domain.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();

builder.Services.AddDbContext<GymDbContext>
    (options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("Db"))
);

// UserManager , SignInManager(UserManager), RoleManager

// UserManager => UserStore =>   Database 
// RoleManager => RoleStore => Database

// RestPassword => UserManager => Give me Token to Reset Password  
// Emai, Password , Token

builder.Services.AddIdentity<ApplicationUser, IdentityRole>(options =>
{
    // Password settings
    options.Password.RequireDigit = true;
    options.Password.RequireLowercase = true;
    options.Password.RequireUppercase = true;
    options.Password.RequireNonAlphanumeric = false;
    options.Password.RequiredLength = 6;

    // User settings
    options.User.RequireUniqueEmail = true;
})
.AddEntityFrameworkStores<GymDbContext>()
.AddDefaultTokenProviders();

builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath = "/Account/Login";
    options.AccessDeniedPath = "/Account/AccessDenied";
});

// Register AutoMapper - scans all Profile classes in the Domain assembly
builder.Services.AddAutoMapper(typeof(SessionProfile).Assembly);

//  builder.Services.AddScoped<service>()

builder.Services.AddScoped<AnalyticsService>();

builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();

builder.Services.AddScoped<IMembersServices, MemberServices>();
builder.Services.AddScoped<ITrainerService, TrainerService>();
builder.Services.AddScoped<IPlanServices, PlanServices>();
builder.Services.AddScoped<ISessionServices, SessionServices>();
builder.Services.AddScoped<ICategoryService, CategoryService>();
builder.Services.AddScoped<IAttachmentService, AttachmentService>();
builder.Services.AddScoped<IAccountService, AccountService>();


var app = builder.Build(); // services registred

app.UseStaticFiles();

app.UseRouting(); // choose the endpoint

app.UseAuthentication();

app.UseAuthorization();

using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<GymDbContext>();
    var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
    var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
    await Seeder.SeedAsync(dbContext: dbContext, roleManager: roleManager, userManager: userManager);
}

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Account}/{action=Login}/{id?}"
);

app.Run();
