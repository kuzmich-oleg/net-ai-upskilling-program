namespace VetClinic.WebAPI.Models.Employees;

public sealed record EmployeeResponse
{
    public Guid Id { get; set; }

    public required string FirstName { get; set; }

    public required string LastName { get; set; }

    public required string Role { get; set; }

    public string? Specialization { get; set; }

    public decimal HourlyRate { get; set; }

    public required string Status { get; set; }
}
