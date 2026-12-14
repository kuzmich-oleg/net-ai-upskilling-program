using VetClinic.Application.Services.Employees.Models;
using VetClinic.Common;
using VetClinic.Domain.Models;

namespace VetClinic.Application.Interfaces.Services.Queries;

public interface IEmployeeQueryService
{
    Task<Employee?> GetByIdAsync(Guid id, CancellationToken cancellationToken);

    Task<PagedResult<Employee>> GetEmployeesAsync(
        EmployeesQueryParams queryParams,
        CancellationToken cancellationToken);
}
