using VetClinic.Domain.Models;

namespace VetClinic.Application.Services.Employees.Models;

public sealed record UpdateEmployeeCommand(Guid Id, EmployeeDetails Details);
