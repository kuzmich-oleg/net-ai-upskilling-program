using VetClinic.Domain.Interfaces.Services;
using VetClinic.Domain.Models;

namespace VetClinic.Domain.Services;

internal sealed class EmployeesService : IEmployeesService
{
    public Employee? Create(EmployeeDetails details)
    {
        if (!IsValid(details))
            return null;

        var employee = new Employee
        {
            Id = Guid.NewGuid(),
            FirstName = details.FirstName,
            LastName = details.LastName,
            Status = EmployeeStatus.Draft
        };

        Apply(employee, details);

        return employee;
    }

    public bool Update(Employee employee, EmployeeDetails details)
    {
        if (!IsValid(details))
            return false;

        Apply(employee, details);

        return true;
    }

    public bool Activate(Employee employee)
    {
        if (employee.Status != EmployeeStatus.Draft)
            return false;

        employee.Status = EmployeeStatus.Active;

        return true;
    }

    private static bool IsValid(EmployeeDetails details)
        => !string.IsNullOrWhiteSpace(details.FirstName)
            && !string.IsNullOrWhiteSpace(details.LastName)
            && Enum.IsDefined(details.Role)
            && HasValidSpecialization(details)
            && details.HourlyRate > 0
            && decimal.Round(details.HourlyRate, 2) == details.HourlyRate;

    private static bool HasValidSpecialization(EmployeeDetails details)
        => details.Role == EmployeeRole.Veterinarian
            ? details.Specialization is { } specialization && Enum.IsDefined(specialization)
            : details.Specialization is null;

    private static void Apply(Employee employee, EmployeeDetails details)
    {
        employee.FirstName = details.FirstName.Trim();
        employee.LastName = details.LastName.Trim();
        employee.Role = details.Role;
        employee.Specialization = details.Specialization;
        employee.HourlyRate = details.HourlyRate;
    }
}
