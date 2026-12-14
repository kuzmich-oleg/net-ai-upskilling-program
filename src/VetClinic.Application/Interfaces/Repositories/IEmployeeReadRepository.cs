using VetClinic.Common;
using VetClinic.Domain.Models;

namespace VetClinic.Application.Interfaces.Repositories;

public interface IEmployeeReadRepository
{
    Task<Employee?> GetByIdAsync(Guid id, CancellationToken cancellationToken);

    Task<PagedResult<Employee>> GetEmployeesAsync(
        string? namePart,
        OffsetPage offsetPage,
        CancellationToken cancellationToken);
}
