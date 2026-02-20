using GymManagementSysytem.InfraStructure.Context;
using GymManagementSysytem.InfraStructure.Enities;
using GymManagementSysytem.InfraStructure.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace GymManagementSysytem.InfraStructure.Repositories;

public class HealthRecordRepository : GenaricRepository<HealthRecord>, IHealthRecordRepository
{
    public HealthRecordRepository(GymDbContext Context) : base(Context)
    {
        
    }
}
