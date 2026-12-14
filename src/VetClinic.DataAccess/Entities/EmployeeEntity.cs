using VetClinic.DataAccess.Entities.Abstractions;
using VetClinic.Domain.Models;

namespace VetClinic.DataAccess.Entities;

internal sealed class EmployeeEntity : AuditableEntityBase
{
    public required string FirstName { get; set; }

    public required string LastName { get; set; }

    public EmployeeRole Role { get; set; }

    public Specialization? Specialization { get; set; }

    public decimal HourlyRate { get; set; }

    public EmployeeStatus Status { get; set; }
}
