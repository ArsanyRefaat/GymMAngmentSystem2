using GymManagementSysytem.InfraStructure.Context;
using GymManagementSysytem.InfraStructure.Enities;
using GymManagementSysytem.InfraStructure.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace GymManagementSysytem.InfraStructure.Repositories;

public class TrainerRepository:GenaricRepository<Trainer>, ITraineerRepositry
{
    public TrainerRepository(GymDbContext Context):
        base(Context)
    {
        
    }
}

