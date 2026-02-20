using GymManagementSysytem.InfraStructure.Enities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GymManagementSysytem.InfraStructure.Configurations;

public class MemberConfiguration :GymUserConfigrations<Member>, 
    IEntityTypeConfiguration<Member>
{
    public override void Configure(EntityTypeBuilder<Member> builder)
    {
        builder.Property(m => m.JoinDate)
            .HasDefaultValueSql("GETDATE()");
        builder.HasIndex(m => m.Name)
            .IsUnique();
        builder.HasIndex(m => m.Email)
            .IsUnique();
        base.Configure(builder);
    }
}

