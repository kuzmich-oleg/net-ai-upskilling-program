using Microsoft.Extensions.DependencyInjection;
using VetClinic.Application.Interfaces.Services.Commands;
using VetClinic.Application.Interfaces.Services.Queries;
using VetClinic.Application.Services.Employees;

namespace VetClinic.Application.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection RegisterApplication(this IServiceCollection services)
    {
        services.AddScoped<IEmployeeQueryService, EmployeeQueryService>();
        services.AddScoped<IEmployeeCommandService, EmployeeCommandService>();

        return services;
    }
}
