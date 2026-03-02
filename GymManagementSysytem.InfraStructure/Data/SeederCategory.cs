using GymManagementSysytem.InfraStructure.Context;
using GymManagementSysytem.InfraStructure.Data.Model;
using GymManagementSysytem.InfraStructure.Enities;
using Microsoft.EntityFrameworkCore;
using System.Reflection;
using System.Text.Json;

namespace GymManagementSysytem.InfraStructure.Data;

public static class SeederCategory
{
    public static async Task SeedAsync(GymDbContext dbContext)
    {
        if (await dbContext.Categories.AnyAsync())
            return;
        var assembly = Assembly.GetExecutingAssembly();

        var ResourceName = "GymManagementSysytem.InfraStructure.Data.GymCategories.json";

        using var Stream = assembly.GetManifestResourceStream(ResourceName);
        if (Stream is null)
            return;

        var reader = new StreamReader(Stream);

        var data = await reader.ReadToEndAsync();

        var seedCategorise = JsonSerializer.Deserialize<List<CategorySeedModel>>
            (data, new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        });


        if (seedCategorise is null || !seedCategorise.Any())
            return;
        var categoriess = seedCategorise.Select(p => new Category
        {
            Name= p.CategoryName
        });

        await dbContext.Categories.AddRangeAsync(categoriess);
        await dbContext.SaveChangesAsync();
    }
}
