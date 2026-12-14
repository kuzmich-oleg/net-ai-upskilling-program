using System.ComponentModel.DataAnnotations;
using VetClinic.Domain.Models;

namespace VetClinic.WebAPI.Models.Employees;

public abstract record EmployeeDetailsRequest
{
    [Required]
    [StringLength(255)]
    public required string FirstName { get; init; }

    [Required]
    [StringLength(255)]
    public required string LastName { get; init; }

    [Required]
    [EnumDataType(typeof(EmployeeRole))]
    public EmployeeRole? Role { get; init; }

    [EnumDataType(typeof(Specialization))]
    public Specialization? Specialization { get; init; }

    [Required]
    [Range(typeof(decimal), "0.01", "1000000", ParseLimitsInInvariantCulture = true)]
    public decimal? HourlyRate { get; init; }

    // Model validation guarantees Role and HourlyRate before an action runs.
    protected EmployeeDetails ToDetails()
        => new(FirstName, LastName, Role!.Value, Specialization, HourlyRate!.Value);
}
