using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.EntityFrameworkCore.Migrations;

namespace VetClinic.DataAccess;

public class VetClinicDbContextFactory : IDesignTimeDbContextFactory<VetClinicDbContext>
{
    private const string ConnectionVariable = "DB_CONNECTION_STRING";

    private const string FallbackConnection =
        "Server=localhost;Database=VetClinic;Trusted_Connection=True;TrustServerCertificate=true;";

    public VetClinicDbContext CreateDbContext(string[] args)
    {
        var connectionString = Environment.GetEnvironmentVariable(ConnectionVariable) ?? FallbackConnection;

        var optionsBuilder = new DbContextOptionsBuilder<VetClinicDbContext>();

        optionsBuilder.UseSqlServer(
            connectionString,
            options => options
                .MigrationsHistoryTable(HistoryRepository.DefaultTableName, DbConstants.SchemaName)
                .EnableRetryOnFailure());

        return new VetClinicDbContext(optionsBuilder.Options);
    }
}
