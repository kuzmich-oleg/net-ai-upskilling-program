namespace VetClinic.Domain.Models;

/// <summary>The editable part of an employee.</summary>
public sealed record EmployeeDetails(
    string FirstName,
    string LastName,
    EmployeeRole Role,
    Specialization? Specialization,
    decimal HourlyRate);
