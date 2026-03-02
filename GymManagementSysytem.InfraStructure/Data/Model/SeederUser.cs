using GymManagementSystem.Infrastructure.Entities;
using Microsoft.AspNetCore.Identity;

namespace GymManagementSystem.Infrastructure.Data;

public static class SeederUser
{
    public static async Task SeedAsync(UserManager<ApplicationUser> userManager)
    {
        // Seed Arsany user
        if (await userManager.FindByEmailAsync(SeedConstants.UserArsanyEmail) == null)
        {
            var Arsany = new ApplicationUser
            {
                FirstName = "Arsany",
                LastName = "Refaat",
                UserName = SeedConstants.UserNameArsany,
                Email = SeedConstants.UserArsanyEmail,
                PhoneNumber = SeedConstants.UserArsanyPhone,
                EmailConfirmed = true
            };

            IdentityResult? result = await userManager.CreateAsync(Arsany, SeedConstants.DefaultPassword);
            if (result.Succeeded)
            {
                await userManager.AddToRoleAsync(Arsany, SeedConstants.RoleSuperAdmin);
            }
        }

        // Seed abubakr user
        if (await userManager.FindByNameAsync(SeedConstants.UserNameAbubakr) == null)
        {
            var abubakr = new ApplicationUser
            {
                FirstName = "Abubakr",
                LastName = "User",
                UserName = SeedConstants.UserNameAbubakr,
                Email = SeedConstants.UserAbubakrEmail,
                PhoneNumber = SeedConstants.UserAbubakrPhone,
                EmailConfirmed = true
            };

            var result = await userManager.CreateAsync(abubakr, SeedConstants.DefaultPassword);
            if (result.Succeeded)
            {
                await userManager.AddToRoleAsync(abubakr, SeedConstants.RoleAdmin);
            }
        }
    }
}

