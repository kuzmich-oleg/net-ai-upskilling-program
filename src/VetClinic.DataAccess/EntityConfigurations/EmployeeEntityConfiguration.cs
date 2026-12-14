using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using VetClinic.DataAccess.Entities;
using VetClinic.DataAccess.SeedData;

namespace VetClinic.DataAccess.EntityConfigurations;

internal sealed class EmployeeEntityConfiguration : IEntityTypeConfiguration<EmployeeEntity>
{
    public void Configure(EntityTypeBuilder<EmployeeEntity> builder)
    {
        builder.ToTable("Employees");

        builder.HasKey(x => x.Id);

        builder
            .Property(x => x.FirstName)
            .IsRequired()
            .HasMaxLength(DbConstants.ShortTextMaxLength);

        builder
            .Property(x => x.LastName)
            .IsRequired()
            .HasMaxLength(DbConstants.ShortTextMaxLength);

        builder
            .Property(x => x.HourlyRate)
            .HasPrecision(18, 2);

        // Not unique: two employees may share a name.
        builder
            .HasIndex(x => new { x.LastName, x.FirstName })
            .HasFilter("[IsDeleted] = 0");

        builder.HasData(EmployeesSeedData.Default);
    }
}
