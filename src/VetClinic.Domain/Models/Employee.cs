namespace VetClinic.Domain.Models;

public sealed record Employee : DomainModelBase
{
    public required string FirstName { get; set; }

    public required string LastName { get; set; }

    public EmployeeRole Role { get; set; }

    /// <summary>Set for veterinarians only.</summary>
    public Specialization? Specialization { get; set; }

    public decimal HourlyRate { get; set; }

    public EmployeeStatus Status { get; set; }
}
