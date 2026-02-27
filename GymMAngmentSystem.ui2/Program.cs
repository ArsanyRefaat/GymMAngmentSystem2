using Microsoft.EntityFrameworkCore;
using GymManagementSysytem.InfraStructure.Context;
using GymManagementSysytem.InfraStructure.Interfaces;
using GymManagementSysytem.InfraStructure.Repositories;
using GymManagementSysytem.InfraStructure.Data;
using GymMangementSystem.Domain.mapping;
using GymMangementSystem.Domain.Services;
using GymMangementSystem.Domain.Interfaces;
using GymManagementSysytem.InfraStructure.UOW;
using GymManagementSysytem.InfraStructure.Services.UOW;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();

builder.Services.AddDbContext<GymDbContext>
    (Options => Options.UseSqlServer(
        builder.Configuration.GetConnectionString("Db")));

builder.Services.AddScoped(typeof(IGenaricRepositry<>), typeof(GenaricRepository<>));
builder.Services.AddAutoMapper(typeof(SessionProfile).Assembly);

builder.Services.AddScoped<ISessionServices, SessionServices>();
builder.Services.AddScoped<IMembersServices, MemberServices>();
builder.Services.AddScoped<IPlanServices, PlanServices>();
builder.Services.AddScoped<AnalyticsService>();

builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
var app = builder.Build();

app.UseStaticFiles();

app.UseRouting();

using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<GymDbContext>();
    await Seeder.SeedAsync(dbContext);
}

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}"
);


app.Run();
