using Microsoft.AspNetCore.Identity;

namespace GymManagementSystem.Infrastructure.Data;

public static class SeederRole
{
    public static async Task SeedAsync(RoleManager<IdentityRole> roleManager)
    {
        var roles = new[]
        {
            new IdentityRole { Name = SeedConstants.RoleSuperAdmin },
            new IdentityRole { Name = SeedConstants.RoleAdmin }
        };

        foreach (var role in roles)
        {
            if (!await roleManager.RoleExistsAsync(role.Name!))
            {
                await roleManager.CreateAsync(role);
            }
        }
    }
}

