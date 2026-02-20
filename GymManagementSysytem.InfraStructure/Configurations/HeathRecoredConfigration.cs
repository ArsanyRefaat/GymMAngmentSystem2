using GymManagementSysytem.InfraStructure.Enities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GymManagementSysytem.InfraStructure.Configurations;

public class HeathRecoredConfigration : IEntityTypeConfiguration<HealthRecord>

{
    public void Configure(EntityTypeBuilder<HealthRecord> builder)
    {
        builder.HasOne(hr => hr.Member)
            .WithOne(m => m.HealthRecord)
            .HasForeignKey<HealthRecord>(hr => hr.Id)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
