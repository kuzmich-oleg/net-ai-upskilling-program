using Microsoft.EntityFrameworkCore;
using VetClinic.DataAccess.Entities;
using VetClinic.DataAccess.Entities.Abstractions;

namespace VetClinic.DataAccess;

public class VetClinicDbContext(DbContextOptions<VetClinicDbContext> options)
    : DbContext(options)
{
    internal virtual DbSet<EmployeeEntity> Employees => Set<EmployeeEntity>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder
            .HasDefaultSchema(DbConstants.SchemaName)
            .ApplyConfigurationsFromAssembly(typeof(VetClinicDbContext).Assembly);
    }

    public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        ApplyAuditInfo();
        return base.SaveChangesAsync(cancellationToken);
    }

    public override int SaveChanges()
    {
        ApplyAuditInfo();
        return base.SaveChanges();
    }

    private void ApplyAuditInfo()
    {
        var now = DateTimeOffset.UtcNow;

        foreach (var change in ChangeTracker.Entries())
        {
            if (change.Entity is not IAuditableEntity auditableEntity)
                continue;

            if (change.State == EntityState.Added)
                auditableEntity.CreatedAt = now;

            if (change.State == EntityState.Modified)
                auditableEntity.LastModifiedAt = now;
        }
    }
}
