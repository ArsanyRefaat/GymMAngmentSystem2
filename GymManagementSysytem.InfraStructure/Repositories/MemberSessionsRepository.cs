using GymManagementSysytem.InfraStructure.Context;
using GymManagementSysytem.InfraStructure.Enities;
using GymManagementSysytem.InfraStructure.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace GymManagementSysytem.InfraStructure.Repositories;

public class MemberSessionsRepository : GenaricRepository<MemberSessions>, IMemberSessionsRepository
{
    public MemberSessionsRepository(GymDbContext Context) : base(Context)
    {
        
    }
}
