using VetClinic.Application.Services.Employees.Models;

namespace VetClinic.WebAPI.Models.Employees;

public sealed record CreateEmployeeRequest : EmployeeDetailsRequest
{
    public CreateEmployeeCommand ToCommand() => new(ToDetails());
}
