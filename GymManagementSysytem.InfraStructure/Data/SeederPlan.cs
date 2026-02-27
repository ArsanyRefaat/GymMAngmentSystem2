using GymManagementSysytem.InfraStructure.Context;
using GymManagementSysytem.InfraStructure.Data.Model;
using GymManagementSysytem.InfraStructure.Enities;
using Microsoft.EntityFrameworkCore;
using System.Reflection;
using System.Text.Json;
namespace GymManagementSysytem.InfraStructure.Data;

public static class SeederPlan
{
    public static async Task SeedAsync(GymDbContext dbContext)
    {
        if (await dbContext.Plans.AnyAsync())
            return;
        var assembly=Assembly.GetExecutingAssembly();

        var ResourceName= "GymManagementSysytem.InfraStructure.Data.GymPlan.json";

        using var Stream=assembly.GetManifestResourceStream(ResourceName);
        if (Stream is null)
            return;

        var reader=new StreamReader(Stream);

        var data=await reader.ReadToEndAsync();

        var seedPlans = JsonSerializer.Deserialize<List<PlanSeedModel>>(data, new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        });
        

        if(seedPlans is null|| !seedPlans.Any())
            return;
        var plans = seedPlans.Select(p => new PlanMember
        {
            Name = p.Name,
            Description = p.Description,
            Price = p.Price,
            DurationInDays = p.DurationInDays,
        });

        await dbContext.Plans.AddRangeAsync(plans);
        await dbContext.SaveChangesAsync();
    }
}
