using GymManagementSysytem.InfraStructure.Context;
using GymManagementSysytem.InfraStructure.Enities;
using GymManagementSysytem.InfraStructure.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace GymManagementSysytem.InfraStructure.Repositories;

public class SessionRepository(GymDbContext Context) : 
    GenaricRepository<Session>(Context), ISessionReposatory
{
    public async Task<IEnumerable<Session>> GetAllSessionsWithDetails()
    {
        return await Context.sessions.AsNoTracking()
            .Include(s => s.Category)
            .Include(s => s.Trainer)
            .Include(s => s.MemberSessions)
            .ThenInclude(ms => ms.Member)
            .ToListAsync();
    }
    
}
