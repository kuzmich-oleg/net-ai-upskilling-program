using VetClinic.Common.Configurations;

namespace VetClinic.DataAccess.Configurations;

public sealed class DatabaseConfiguration : IConfig
{
    public static string SectionName => "Database";

    public bool ApplyMigrations { get; init; }
}
