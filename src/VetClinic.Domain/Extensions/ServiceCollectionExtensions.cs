using Microsoft.Extensions.DependencyInjection;
using VetClinic.Domain.Interfaces.Services;
using VetClinic.Domain.Services;

namespace VetClinic.Domain.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection RegisterDomain(this IServiceCollection services)
    {
        services.AddScoped<IEmployeesService, EmployeesService>();

        return services;
    }
}
