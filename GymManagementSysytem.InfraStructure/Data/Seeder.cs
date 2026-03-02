using GymManagementSysytem.InfraStructure.Context;

namespace GymManagementSysytem.InfraStructure.Data;

using GymManagementSystem.Infrastructure.Data;
using GymManagementSystem.Infrastructure.Entities;
using Microsoft.AspNetCore.Identity;


public static class Seeder
{
    public static async Task SeedAsync(
        GymDbContext dbContext,
        RoleManager<IdentityRole> roleManager,
        UserManager<ApplicationUser> userManager)
    {
        await SeederRole.SeedAsync(roleManager);

        await SeederUser.SeedAsync(userManager);

        await SeederCategory.SeedAsync(dbContext);

        await SeederPlan.SeedAsync(dbContext);
    }
}
