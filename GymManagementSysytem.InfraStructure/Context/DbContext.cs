using GymManagementSysytem.InfraStructure.Enities;
using GymManagementSystem.Infrastructure.Entities;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace GymManagementSysytem.InfraStructure.Context;

public class GymDbContext : IdentityDbContext<ApplicationUser>
{
    public GymDbContext(DbContextOptions<GymDbContext> options) : base(options)
    {
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(GymDbContext).Assembly);

        base.OnModelCreating(modelBuilder);
    }

    public DbSet<Member> Members => Set<Member>();
    public DbSet<Trainer> Trainers => Set<Trainer>();
    public DbSet<PlanMember> Plans => Set<PlanMember>();
    public DbSet<Session> sessions => Set<Session>();
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<HealthRecord> HealthRecords => Set<HealthRecord>();
    public DbSet<MemberPlans> MemberPlans => Set<MemberPlans>();
    public DbSet<MemberSessions> MemberSessions => Set<MemberSessions>();
}