using Microsoft.EntityFrameworkCore;
using VetClinic.DataAccess.Repositories.Employees;
using VetClinic.Domain.Models;

namespace VetClinic.DataAccess.UnitTests.Repositories;

public sealed class EmployeeWriteRepositoryTests : IDisposable
{
    private readonly VetClinicDbContext _dbContext;
    private readonly EmployeeWriteRepository _repository;

    public EmployeeWriteRepositoryTests()
    {
        _dbContext = TestDbContextFactory.CreateInMemoryContext();
        _repository = new EmployeeWriteRepository(_dbContext);
    }

    public void Dispose() => _dbContext.Dispose();

    [Fact]
    public async Task UpdateAsync_ExistingEmployee_UpdatesDetailsButNotStatus()
    {
        // Arrange
        var id = await _repository.AddAsync(NewEmployee(), CancellationToken.None);
        var change = NewEmployee() with
        {
            Id = id,
            Role = EmployeeRole.Veterinarian,
            Specialization = Specialization.Dentist,
            HourlyRate = 40m,
            Status = EmployeeStatus.Archived
        };

        // Act
        var updated = await _repository.UpdateAsync(change, CancellationToken.None);

        // Assert
        var entity = await _dbContext.Employees.SingleAsync(x => x.Id == id);
        Assert.True(updated);
        Assert.Equal(Specialization.Dentist, entity.Specialization);
        Assert.Equal(40m, entity.HourlyRate);
        Assert.Equal(EmployeeStatus.Draft, entity.Status);
        Assert.NotNull(entity.LastModifiedAt);
    }

    [Fact]
    public async Task UpdateStatusAsync_ExistingEmployee_ChangesStatus()
    {
        var id = await _repository.AddAsync(NewEmployee(), CancellationToken.None);

        var updated = await _repository.UpdateStatusAsync(id, EmployeeStatus.Active, CancellationToken.None);

        Assert.True(updated);
        Assert.Equal(EmployeeStatus.Active, (await _dbContext.Employees.SingleAsync(x => x.Id == id)).Status);
    }

    [Fact]
    public async Task DeleteAsync_ExistingEmployee_SoftDeletesOnce()
    {
        var id = await _repository.AddAsync(NewEmployee(), CancellationToken.None);

        Assert.True(await _repository.DeleteAsync(id, CancellationToken.None));
        Assert.False(await _repository.DeleteAsync(id, CancellationToken.None));
        Assert.True((await _dbContext.Employees.SingleAsync(x => x.Id == id)).IsDeleted);
    }

    private static Employee NewEmployee()
        => new()
        {
            FirstName = "Jane",
            LastName = "Doe",
            Role = EmployeeRole.Assistant,
            HourlyRate = 15m,
            Status = EmployeeStatus.Draft
        };
}
