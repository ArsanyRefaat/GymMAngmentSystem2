using GymManagementSysytem.InfraStructure.Context;
using GymManagementSysytem.InfraStructure.Enities;
using GymManagementSysytem.InfraStructure.Interfaces;
using GymManagementSysytem.InfraStructure.Repositories;
using GymManagementSysytem.InfraStructure.UOW;

namespace GymManagementSysytem.InfraStructure.Services.UOW;
public class UnitOfWork : IUnitOfWork
{
    readonly GymDbContext _Context;

    public UnitOfWork(GymDbContext Context)
    {
        _Context = Context;

        Members = new GenaricRepository<Member>(Context);
        Trainers = new GenaricRepository<Trainer>(Context);
        Sessions = new GenaricRepository<Session>(Context);
        HealthRecords = new GenaricRepository<HealthRecord>(Context);
        Plans = new GenaricRepository<Plan>(Context);
    }

    public IGenaricRepositry<Member> Members { get; }

    public IGenaricRepositry<Trainer> Trainers { get; }

    public IGenaricRepositry<Session> Sessions { get; }         

    public IGenaricRepositry<HealthRecord> HealthRecords { get; }

    public IGenaricRepositry<Plan> Plans { get; }

    public Task<int> SaveChangesAsync()
    {
        return _Context.SaveChangesAsync();
    }


    public void Dispose()
    {
        _Context.Dispose();
    }
}

