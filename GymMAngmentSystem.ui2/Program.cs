using Microsoft.EntityFrameworkCore;
using GymManagementSysytem.InfraStructure.Context;
using GymManagementSysytem.InfraStructure.Interfaces;
using GymManagementSysytem.InfraStructure.Repositories;
using GymManagementSysytem.InfraStructure.UOW;
using GymManagementSysytem.InfraStructure.Services.UOW;

var builder = WebApplication.CreateBuilder(args);


builder.Services.AddDbContext<GymDbContext>
    (Options=>Options.UseSqlServer(
        builder.Configuration.GetConnectionString("Db")));
builder.Services.AddScoped(typeof(IGenaricRepositry<>),typeof(GenaricRepository<>));
var app = builder.Build();

builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();

app.Run();
