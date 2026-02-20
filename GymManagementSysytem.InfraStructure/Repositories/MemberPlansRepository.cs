using GymManagementSysytem.InfraStructure.Context;
using GymManagementSysytem.InfraStructure.Enities;
using GymManagementSysytem.InfraStructure.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace GymManagementSysytem.InfraStructure.Repositories;

public class MemberPlansRepository : GenaricRepository<MemberPlans>, IMemberPlansRepository
{
    public MemberPlansRepository(GymDbContext Context) : base(Context)
    {
        
    }
}
