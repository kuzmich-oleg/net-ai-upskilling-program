using VetClinic.Common;
using VetClinic.DataAccess.Entities;
using VetClinic.DataAccess.Repositories.Employees;

namespace VetClinic.DataAccess.UnitTests.Repositories;

public sealed class EmployeeReadRepositoryTests : IDisposable
{
    private readonly VetClinicDbContext _dbContext;
    private readonly EmployeeReadRepository _repository;

    public EmployeeReadRepositoryTests()
    {
        _dbContext = TestDbContextFactory.CreateInMemoryContext();
        _repository = new EmployeeReadRepository(_dbContext);
    }

    public void Dispose() => _dbContext.Dispose();

    [Fact]
    public async Task GetByIdAsync_EntityDoesNotExist_ReturnsNull()
    {
        // Act
        var result = await _repository.GetByIdAsync(Guid.NewGuid(), CancellationToken.None);

        // Assert
        Assert.Null(result);
    }

    [Fact]
    public async Task GetByIdAsync_EntityIsSoftDeleted_ReturnsNull()
    {
        // Arrange
        var entity = await AddAsync("Jane", "Doe", isDeleted: true);

        // Act
        var result = await _repository.GetByIdAsync(entity.Id, CancellationToken.None);

        // Assert
        Assert.Null(result);
    }

    [Fact]
    public async Task GetEmployeesAsync_NamePart_MatchesEitherNameAndPages()
    {
        // Arrange
        await AddAsync("Ann", "Zed");
        await AddAsync("Bob", "Annis");
        await AddAsync("Carl", "Young");
        await AddAsync("Ann", "Deleted", isDeleted: true);

        // Act
        var page = await _repository.GetEmployeesAsync("Ann", new OffsetPage(2, 1), CancellationToken.None);

        // Assert
        Assert.Equal(2, page.TotalCount);
        Assert.Equal(2, page.TotalPages);
        Assert.Equal("Zed", Assert.Single(page.Items).LastName);
    }

    private async Task<EmployeeEntity> AddAsync(string firstName, string lastName, bool isDeleted = false)
    {
        var entity = new EmployeeEntity
        {
            Id = Guid.NewGuid(),
            FirstName = firstName,
            LastName = lastName,
            IsDeleted = isDeleted
        };

        _dbContext.Employees.Add(entity);
        await _dbContext.SaveChangesAsync();

        return entity;
    }
}
