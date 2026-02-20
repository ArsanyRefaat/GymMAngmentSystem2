using GymManagementSysytem.InfraStructure.Context;
using GymManagementSysytem.InfraStructure.Enities;
using GymManagementSysytem.InfraStructure.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace GymManagementSysytem.InfraStructure.Repositories;

public class CategoryRepository : GenaricRepository<Category>, ICategoryRepository
{
    public CategoryRepository(GymDbContext Context) : base(Context)
    {
        
    }
}
