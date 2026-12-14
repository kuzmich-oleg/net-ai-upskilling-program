using VetClinic.Application.Interfaces.Repositories;
using VetClinic.Application.Interfaces.Services.Queries;
using VetClinic.Application.Services.Employees.Models;
using VetClinic.Common;
using VetClinic.Domain.Models;

namespace VetClinic.Application.Services.Employees;

internal sealed class EmployeeQueryService : IEmployeeQueryService
{
    private readonly IEmployeeReadRepository _readRepo;

    public EmployeeQueryService(IEmployeeReadRepository readRepo)
    {
        _readRepo = readRepo;
    }

    public Task<Employee?> GetByIdAsync(Guid id, CancellationToken cancellationToken)
        => _readRepo.GetByIdAsync(id, cancellationToken);

    public Task<PagedResult<Employee>> GetEmployeesAsync(
        EmployeesQueryParams queryParams,
        CancellationToken cancellationToken)
        => _readRepo.GetEmployeesAsync(queryParams.NamePart, queryParams.OffsetPage, cancellationToken);
}
