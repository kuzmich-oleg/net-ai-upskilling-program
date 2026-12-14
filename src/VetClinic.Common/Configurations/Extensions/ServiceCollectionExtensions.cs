using Microsoft.Extensions.DependencyInjection;

namespace VetClinic.Common.Configurations.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection RegisterConfiguration<TConfig>(this IServiceCollection services)
        where TConfig : class, IConfig
    {
        services
            .AddOptions<TConfig>()
            .BindConfiguration(TConfig.SectionName)
            .ValidateDataAnnotations()
            .ValidateOnStart();

        return services;
    }
}
