using VetClinic.Application.Services.Employees.Models;

namespace VetClinic.Application.Interfaces.Services.Commands;

public interface IEmployeeCommandService
{
    /// <summary>Returns null when the command breaks a business rule.</summary>
    Task<Guid?> CreateAsync(CreateEmployeeCommand command, CancellationToken cancellationToken);

    Task<UpdateEmployeeResult> UpdateAsync(UpdateEmployeeCommand command, CancellationToken cancellationToken);

    Task<bool> ActivateAsync(Guid id, CancellationToken cancellationToken);

    Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken);
}
