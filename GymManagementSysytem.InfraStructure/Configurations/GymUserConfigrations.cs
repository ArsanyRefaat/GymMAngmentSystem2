using GymManagementSysytem.InfraStructure.Enities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GymManagementSysytem.InfraStructure.Configurations;

public class GymUserConfigrations<T> 
    :IEntityTypeConfiguration<T> where T : GymUser
{
    public virtual void Configure(EntityTypeBuilder<T> builder)
    {
        builder.UseTphMappingStrategy();
        
        builder.Property(g => g.Name)
            .HasColumnType(GymUserConstatnts.NameColumnType)
            .HasMaxLength(GymUserConstatnts.NameMaxLength);

        builder.Property(g=>g.Phone)
            .HasColumnType(GymUserConstatnts.PhoneColumnType)
            .HasMaxLength(GymUserConstatnts.PhoneMaxLength);

        builder.Property(g => g.Email)
            .HasColumnType(GymUserConstatnts.EmailColumnType)
            .HasMaxLength(GymUserConstatnts.EmailMaxLength);

        builder.HasIndex(g => g.Email).IsUnique();
        builder.HasIndex(g => g.Phone).IsUnique();

        builder.OwnsOne(g => g.Address, a =>
        {
            a.Property(ad => ad.Street)
                .HasColumnName("Street");
            a.Property(ad => ad.City)
            .HasColumnName("City");
            a.Property(ad => ad.BuildingNumber)
            .HasColumnName("BuildingNumber");

        });
    }
}
public static class GymUserConstatnts
{
    public const string NameColumnType = "Varchar";
    public const string EmailColumnType = "Varchar";
    public const string PhoneColumnType = "Varchar";


    public const int PhoneMaxLength = 11;
    public const int EmailMaxLength = 100;
    public const int NameMaxLength = 50;
}
