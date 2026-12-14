using VetClinic.DataAccess.Entities;
using VetClinic.Domain.Models;

namespace VetClinic.DataAccess.SeedData;

internal static class EmployeesSeedData
{
    public static EmployeeEntity[] Default =>
    [
        new()
        {
            Id = CommonSeedData.Employee1Id,
            FirstName = "Sample",
            LastName = "Veterinarian",
            Role = EmployeeRole.Veterinarian,
            Specialization = Specialization.Therapist,
            HourlyRate = 25.00m,
            Status = EmployeeStatus.Active,
            CreatedAt = CommonSeedData.CreatedAt
        }
    ];
}
