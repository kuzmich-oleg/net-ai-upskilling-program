using VetClinic.Domain.Models;

namespace VetClinic.Domain.Interfaces.Services;

public interface IEmployeesService
{
    /// <summary>Returns null when the details break a business rule.</summary>
    Employee? Create(EmployeeDetails details);

    /// <summary>Returns false and leaves the employee unchanged when the details break a business rule.</summary>
    bool Update(Employee employee, EmployeeDetails details);

    bool Activate(Employee employee);
}
