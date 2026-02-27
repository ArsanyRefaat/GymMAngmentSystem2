using GymManagementSysytem.InfraStructure.Enities;
using Microsoft.EntityFrameworkCore;
namespace GymManagementSysytem.InfraStructure.Context;

public class GymDbContext(DbContextOptions options) : DbContext(options)
{
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(GymDbContext).Assembly);

        base.OnModelCreating(modelBuilder);
    }
    public DbSet<Member> Members=>Set<Member>();
    public DbSet<Trainer> Trainers=>Set<Trainer>();
    public DbSet<PlanMember> Plans=>Set<PlanMember>();
    public DbSet<Session> sessions=>Set<Session>();
    public  DbSet<Category> Categories=>Set<Category>();

    public DbSet<HealthRecord> HealthRecords=> Set<HealthRecord>();

    public DbSet<MemberPlans> MemberPlans=> Set<MemberPlans>();
    public DbSet<MemberSessions> MemberSessions=> Set<MemberSessions>();
}
