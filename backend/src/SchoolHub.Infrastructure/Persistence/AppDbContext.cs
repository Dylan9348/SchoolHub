using Microsoft.EntityFrameworkCore;
using SchoolHub.Domain.Common;
using SchoolHub.Domain.Entities;

namespace SchoolHub.Infrastructure.Persistence;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<SchoolHubUser> Users => Set<SchoolHubUser>();
    public DbSet<RefreshToken> RefreshTokens => Set<RefreshToken>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(AssemblyReference.Assembly);
    }

    public override Task<int> SaveChangesAsync(CancellationToken ct = default)
    {
        foreach (var entry in ChangeTracker.Entries<BaseEntity>())
        {
            if (entry.State is EntityState.Modified or EntityState.Added)
                entry.Entity.Update();
        }

        return base.SaveChangesAsync(ct);
    }
}
