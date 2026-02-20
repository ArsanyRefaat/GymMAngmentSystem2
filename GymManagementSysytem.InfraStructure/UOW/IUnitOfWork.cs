using GymManagementSysytem.InfraStructure.Enities;
using GymManagementSysytem.InfraStructure.Interfaces;

namespace GymManagementSysytem.InfraStructure.UOW;
public interface IUnitOfWork:IDisposable
{
    IGenaricRepositry<Member> Members { get; }
    IGenaricRepositry<Trainer> Trainers { get; }
    IGenaricRepositry<Session> Sessions { get; }
    IGenaricRepositry<HealthRecord> HealthRecords { get; }
    IGenaricRepositry<Plan> Plans { get; }
    Task<int> SaveChangesAsync();
}
