using GymManagementSysytem.InfraStructure.Context;
using GymManagementSysytem.InfraStructure.Enities;
using GymManagementSysytem.InfraStructure.Interfaces;
using GymManagementSysytem.InfraStructure.Repositories;
using GymManagementSysytem.InfraStructure.UOW;
using Microsoft.EntityFrameworkCore;




namespace GymManagementSysytem.InfraStructure.Services.UOW;
public class UnitOfWork : IUnitOfWork
{
    readonly GymDbContext _Context;

    public UnitOfWork(GymDbContext Context)
    {
        _Context = Context;

        Members = new GenaricRepository<Member>(Context);
        Trainers = new GenaricRepository<Trainer>(Context);
        Sessions = new SessionRepository(Context);
        HealthRecords = new GenaricRepository<HealthRecord>(Context);
        Plans = new GenaricRepository<PlanMember>(Context);
        Categories = new GenaricRepository<Category>(Context);
        MemberPlans = new GenaricRepository<MemberPlans>(Context);  


    }

    public IGenaricRepositry<Member> Members { get; }

    public IGenaricRepositry<Trainer> Trainers { get; }

    public ISessionReposatory Sessions { get; }

    public IGenaricRepositry<HealthRecord> HealthRecords { get; }

    public IGenaricRepositry<PlanMember> Plans { get; }

    public IGenaricRepositry<Category> Categories { get; }


    public IGenaricRepositry<MemberPlans> MemberPlans { get; }
    public void Dispose()
    {
        _Context.Dispose();
    }
    public Task<int> SaveChangesAsync()
    {
        return _Context.SaveChangesAsync();
    }


}

