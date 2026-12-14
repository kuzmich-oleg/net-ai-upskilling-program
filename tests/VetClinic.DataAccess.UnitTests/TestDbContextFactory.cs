using Microsoft.EntityFrameworkCore;

namespace VetClinic.DataAccess.UnitTests;

internal static class TestDbContextFactory
{
    public static VetClinicDbContext CreateInMemoryContext()
    {
        var options = new DbContextOptionsBuilder<VetClinicDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        return new VetClinicDbContext(options);
    }
}
