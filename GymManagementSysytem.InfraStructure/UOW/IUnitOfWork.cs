using GymManagementSysytem.InfraStructure.Enities;
using GymManagementSysytem.InfraStructure.Interfaces;


namespace GymManagementSysytem.InfraStructure.UOW;
public interface IUnitOfWork:IDisposable
{
    IGenaricRepositry<Member> Members { get; }
    IGenaricRepositry<Trainer> Trainers { get; }
    ISessionReposatory Sessions { get; }
    IGenaricRepositry<HealthRecord> HealthRecords { get; }
    IGenaricRepositry<PlanMember> Plans { get; }
    IGenaricRepositry<MemberPlans> MemberPlans { get; }
    IGenaricRepositry<Category> Categories { get; }
    Task<int> SaveChangesAsync();
}
