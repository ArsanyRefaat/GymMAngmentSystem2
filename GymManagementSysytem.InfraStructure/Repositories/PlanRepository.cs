using GymManagementSysytem.InfraStructure.Context;
using GymManagementSysytem.InfraStructure.Enities;
using GymManagementSysytem.InfraStructure.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace GymManagementSysytem.InfraStructure.Repositories;

public class PlanRepository : GenaricRepository<PlanMember>, IPlanRepository
{
    public PlanRepository(GymDbContext Context) : base(Context)
    {
        
    }
}
