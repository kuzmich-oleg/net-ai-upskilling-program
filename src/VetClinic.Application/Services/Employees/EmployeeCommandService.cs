using VetClinic.Application.Interfaces.Repositories;
using VetClinic.Application.Interfaces.Services.Commands;
using VetClinic.Application.Services.Employees.Models;
using VetClinic.Domain.Interfaces.Services;

namespace VetClinic.Application.Services.Employees;

internal sealed class EmployeeCommandService : IEmployeeCommandService
{
    private readonly IEmployeeReadRepository _readRepo;
    private readonly IEmployeeWriteRepository _writeRepo;
    private readonly IEmployeesService _employeesService;

    public EmployeeCommandService(
        IEmployeeReadRepository readRepo,
        IEmployeeWriteRepository writeRepo,
        IEmployeesService employeesService)
    {
        _readRepo = readRepo;
        _writeRepo = writeRepo;
        _employeesService = employeesService;
    }

    public async Task<Guid?> CreateAsync(CreateEmployeeCommand command, CancellationToken cancellationToken)
    {
        var employee = _employeesService.Create(command.Details);

        if (employee is null)
            return null;

        return await _writeRepo.AddAsync(employee, cancellationToken);
    }

    public async Task<UpdateEmployeeResult> UpdateAsync(
        UpdateEmployeeCommand command,
        CancellationToken cancellationToken)
    {
        var employee = await _readRepo.GetByIdAsync(command.Id, cancellationToken);

        if (employee is null)
            return UpdateEmployeeResult.NotFound;

        if (!_employeesService.Update(employee, command.Details))
            return UpdateEmployeeResult.Invalid;

        return await _writeRepo.UpdateAsync(employee, cancellationToken)
            ? UpdateEmployeeResult.Updated
            : UpdateEmployeeResult.NotFound;
    }

    public async Task<bool> ActivateAsync(Guid id, CancellationToken cancellationToken)
    {
        var employee = await _readRepo.GetByIdAsync(id, cancellationToken);

        if (employee is null || !_employeesService.Activate(employee))
            return false;

        return await _writeRepo.UpdateStatusAsync(id, employee.Status, cancellationToken);
    }

    public Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken)
        => _writeRepo.DeleteAsync(id, cancellationToken);
}
