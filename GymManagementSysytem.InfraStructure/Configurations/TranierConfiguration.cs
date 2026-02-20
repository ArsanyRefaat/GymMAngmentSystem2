using GymManagementSysytem.InfraStructure.Enities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;


namespace GymManagementSysytem.InfraStructure.Configurations;

public class TrainerConfiguration:GymUserConfigrations<Trainer>, 
    IEntityTypeConfiguration<Trainer>
{
    public override void Configure(EntityTypeBuilder<Trainer> builder)
    {
        builder.Property(m => m.HireDate)
            .HasDefaultValueSql("GETDATE()");
        builder.HasIndex(m => m.Name)
            .IsUnique();
        builder.HasIndex(m => m.Email)
            .IsUnique();
        base.Configure(builder);
    }
}
