namespace VetClinic.DataAccess.SeedData;

internal static class CommonSeedData
{
    internal static Guid Employee1Id => Guid.Parse("162c2be4-42d6-8c0f-badf-019dc8c7bc0e");

    internal static DateTimeOffset CreatedAt => new(2026, 1, 1, 10, 0, 0, TimeSpan.Zero);
}
