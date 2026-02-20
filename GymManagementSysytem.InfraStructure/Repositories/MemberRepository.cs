using GymManagementSysytem.InfraStructure.Context;
using GymManagementSysytem.InfraStructure.Enities;
using GymManagementSysytem.InfraStructure.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace GymManagementSysytem.InfraStructure.Repositories;

public class MemberRepository :GenaricRepository<Member>,IMemberRepositary
{
    public MemberRepository(GymDbContext Context) : base(Context)
    {
        
    }
}
