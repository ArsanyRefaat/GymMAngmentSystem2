using GymManagementSysytem.InfraStructure.Context;
using GymManagementSysytem.InfraStructure.Enities;
using GymManagementSysytem.InfraStructure.Interfaces;

namespace GymManagementSysytem.InfraStructure.Repositories;

public class SessionReposatory :GenaricRepository<Session>,ISessionReposatory
{
    public SessionReposatory(GymDbContext Context) : base(Context)
    {

    }
}
