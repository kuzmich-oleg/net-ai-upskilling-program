using VetClinic.Application.Services.Employees.Models;

namespace VetClinic.WebAPI.Models.Employees;

public sealed record UpdateEmployeeRequest : EmployeeDetailsRequest
{
    public UpdateEmployeeCommand ToCommand(Guid id) => new(id, ToDetails());
}
