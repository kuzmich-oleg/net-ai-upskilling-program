using VetClinic.Domain.Models;

namespace VetClinic.Application.Interfaces.Repositories;

public interface IEmployeeWriteRepository
{
    Task<Guid> AddAsync(Employee employee, CancellationToken cancellationToken);

    /// <summary>Updates names, role, specialization and hourly rate. Status is left untouched.</summary>
    Task<bool> UpdateAsync(Employee employee, CancellationToken cancellationToken);

    Task<bool> UpdateStatusAsync(Guid id, EmployeeStatus status, CancellationToken cancellationToken);

    /// <summary>Soft-deletes the record.</summary>
    Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken);
}
