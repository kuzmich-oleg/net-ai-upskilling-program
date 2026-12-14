using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using VetClinic.Application.Interfaces.Repositories;
using VetClinic.Common.Configurations.Extensions;
using VetClinic.DataAccess.Configurations;
using VetClinic.DataAccess.Repositories.Employees;

namespace VetClinic.DataAccess.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection RegisterDataAccess(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.RegisterConfiguration<DatabaseConfiguration>();
        services.RegisterDbContext(configuration);
        services.AddRepositories();

        return services;
    }

    public static void RunDbInitializer(this IServiceProvider serviceProvider)
    {
        using var scope = serviceProvider.CreateScope();

        var config = scope.ServiceProvider.GetRequiredService<IOptions<DatabaseConfiguration>>().Value;

        if (!config.ApplyMigrations)
            return;

        scope.ServiceProvider.GetRequiredService<VetClinicDbContext>().Database.Migrate();
    }

    private static void RegisterDbContext(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString(DbConstants.ConnectionStringName);

        ArgumentException.ThrowIfNullOrWhiteSpace(connectionString);

        services.AddDbContext<VetClinicDbContext>(builder => builder
                .UseSqlServer(
                    connectionString,
                    options => options
                        .MigrationsHistoryTable(HistoryRepository.DefaultTableName, DbConstants.SchemaName)
                        .EnableRetryOnFailure())
#if DEBUG
                .EnableDetailedErrors()
#endif
        );
    }

    private static void AddRepositories(this IServiceCollection services)
    {
        services.AddScoped<IEmployeeReadRepository, EmployeeReadRepository>();
        services.AddScoped<IEmployeeWriteRepository, EmployeeWriteRepository>();
    }
}
