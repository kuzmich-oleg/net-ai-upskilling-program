using Microsoft.EntityFrameworkCore;
using VetClinic.Application.Interfaces.Repositories;
using VetClinic.Common;
using VetClinic.Common.Extensions;
using VetClinic.DataAccess.Entities;
using VetClinic.DataAccess.Extensions;
using VetClinic.DataAccess.Mappers;
using VetClinic.Domain.Models;

namespace VetClinic.DataAccess.Repositories.Employees;

internal sealed class EmployeeReadRepository : IEmployeeReadRepository
{
    private readonly VetClinicDbContext _dbContext;

    private IQueryable<EmployeeEntity> ActiveEmployees
        => _dbContext.Employees.Where(x => !x.IsDeleted);

    public EmployeeReadRepository(VetClinicDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<Employee?> GetByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        var entity = await ActiveEmployees
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

        return entity.MapIfNotNull(EmployeeMapper.FromEntity);
    }

    public async Task<PagedResult<Employee>> GetEmployeesAsync(
        string? namePart,
        OffsetPage offsetPage,
        CancellationToken cancellationToken)
    {
        var query = ActiveEmployees.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(namePart))
            query = query.Where(x => x.FirstName.Contains(namePart) || x.LastName.Contains(namePart));

        var totalCount = await query.CountAsync(cancellationToken);

        var entities = await query
            .OrderBy(x => x.LastName)
            .ThenBy(x => x.FirstName)
            .ThenBy(x => x.Id)
            .ApplyPaging(offsetPage)
            .ToListAsync(cancellationToken);

        return new PagedResult<Employee>(totalCount, offsetPage, entities.MapToList(EmployeeMapper.FromEntity));
    }
}
