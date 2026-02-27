using GymManagementSysytem.InfraStructure.Enities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GymManagementSysytem.InfraStructure.Configurations;

public class PlanConfiguration : IEntityTypeConfiguration<PlanMember>
{
    public void Configure(EntityTypeBuilder<PlanMember> builder)
    {
        builder.Property(p => p.Name)
            .IsRequired()
            .HasColumnType(PlanConstants.NameColumnType)
            .HasMaxLength(PlanConstants.NameMaxLength);

        builder.Property(p => p.Description)
            .HasMaxLength(PlanConstants.DescriptionMaxLength);

        builder.Property(p => p.Price)
            .HasPrecision(10, 2);

        builder.ToTable(t => t.HasCheckConstraint(
            "CK_Plan_Price_NonNegative", 
            "[Price] >= 0"));
        builder.ToTable(t => t.HasCheckConstraint(
            "CK_Plan_DurationInDays_Between1To365", 
            "[DurationInDays] BETWEEN 1 AND 365"));

        builder.HasIndex(p => p.Name)
            .IsUnique();
    }

}
public static class PlanConstants
{
    public const string NameColumnType = "Varchar";
    public const string EmailColumnType = "Varchar";
    
    public const int DescriptionMaxLength = 200;
    public const int NameMaxLength = 50;
}

