using Microsoft.EntityFrameworkCore;
using VetClinic.Application.Interfaces.Repositories;
using VetClinic.DataAccess.Entities;
using VetClinic.DataAccess.Mappers;
using VetClinic.Domain.Models;

namespace VetClinic.DataAccess.Repositories.Employees;

internal sealed class EmployeeWriteRepository : IEmployeeWriteRepository
{
    private readonly VetClinicDbContext _dbContext;

    public EmployeeWriteRepository(VetClinicDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<Guid> AddAsync(Employee employee, CancellationToken cancellationToken)
    {
        var entity = EmployeeMapper.ToEntity(employee);

        entity.Id = Guid.NewGuid();

        _dbContext.Employees.Add(entity);

        await _dbContext.SaveChangesAsync(cancellationToken);

        return entity.Id;
    }

    public async Task<bool> UpdateAsync(Employee employee, CancellationToken cancellationToken)
    {
        var entity = await FindActiveAsync(employee.Id, cancellationToken);

        if (entity is null)
            return false;

        entity.FirstName = employee.FirstName;
        entity.LastName = employee.LastName;
        entity.Role = employee.Role;
        entity.Specialization = employee.Specialization;
        entity.HourlyRate = employee.HourlyRate;

        await _dbContext.SaveChangesAsync(cancellationToken);

        return true;
    }

    public async Task<bool> UpdateStatusAsync(Guid id, EmployeeStatus status, CancellationToken cancellationToken)
    {
        var entity = await FindActiveAsync(id, cancellationToken);

        if (entity is null)
            return false;

        entity.Status = status;

        await _dbContext.SaveChangesAsync(cancellationToken);

        return true;
    }

    public async Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken)
    {
        var entity = await FindActiveAsync(id, cancellationToken);

        if (entity is null)
            return false;

        entity.IsDeleted = true;

        await _dbContext.SaveChangesAsync(cancellationToken);

        return true;
    }

    private Task<EmployeeEntity?> FindActiveAsync(Guid id, CancellationToken cancellationToken)
        => _dbContext.Employees
            .Where(x => !x.IsDeleted)
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
}
