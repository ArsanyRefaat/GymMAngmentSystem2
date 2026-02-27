using GymManagementSysytem.InfraStructure.Enities;

namespace GymManagementSysytem.InfraStructure.Interfaces;

public interface ISessionReposatory:IGenaricRepositry<Session>
{
    Task<IEnumerable<Session>> GetAllSessionsWithDetails();
    
}
