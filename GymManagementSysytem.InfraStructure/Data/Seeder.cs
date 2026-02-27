using GymManagementSysytem.InfraStructure.Context;

namespace GymManagementSysytem.InfraStructure.Data;

public class Seeder
{
    public static async Task SeedAsync(GymDbContext dbContext)
    {
        await SeederCategory.SeedAsync(dbContext);
        await SeederPlan.SeedAsync(dbContext);
    }
}
