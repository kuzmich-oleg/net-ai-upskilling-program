using Moq;
using VetClinic.Application.Interfaces.Repositories;
using VetClinic.Application.Services.Employees;
using VetClinic.Application.Services.Employees.Models;
using VetClinic.Domain.Interfaces.Services;
using VetClinic.Domain.Models;

namespace VetClinic.Application.UnitTests.Services;

public sealed class EmployeeCommandServiceTests
{
    private static readonly EmployeeDetails Details =
        new("Jane", "Doe", EmployeeRole.Assistant, null, 15m);

    private readonly Mock<IEmployeeReadRepository> _readRepoMock = new();
    private readonly Mock<IEmployeeWriteRepository> _writeRepoMock = new();
    private readonly Mock<IEmployeesService> _domainServiceMock = new();
    private readonly EmployeeCommandService _service;

    public EmployeeCommandServiceTests()
    {
        _service = new EmployeeCommandService(
            _readRepoMock.Object,
            _writeRepoMock.Object,
            _domainServiceMock.Object);
    }

    [Fact]
    public async Task CreateAsync_RuleViolation_ReturnsNullWithoutSaving()
    {
        var id = await _service.CreateAsync(new CreateEmployeeCommand(Details), CancellationToken.None);

        Assert.Null(id);
        _writeRepoMock.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task UpdateAsync_EmployeeDoesNotExist_ReturnsNotFound()
    {
        var command = new UpdateEmployeeCommand(Guid.NewGuid(), Details);

        var result = await _service.UpdateAsync(command, CancellationToken.None);

        Assert.Equal(UpdateEmployeeResult.NotFound, result);
        _writeRepoMock.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task UpdateAsync_RuleViolation_ReturnsInvalidWithoutSaving()
    {
        var employee = SetupExistingEmployee();

        var result = await _service.UpdateAsync(
            new UpdateEmployeeCommand(employee.Id, Details),
            CancellationToken.None);

        Assert.Equal(UpdateEmployeeResult.Invalid, result);
        _writeRepoMock.VerifyNoOtherCalls();
    }

    [Theory]
    [InlineData(true, UpdateEmployeeResult.Updated)]
    [InlineData(false, UpdateEmployeeResult.NotFound)]
    public async Task UpdateAsync_ValidDetails_ReturnsRepositoryOutcome(bool saved, UpdateEmployeeResult expected)
    {
        var employee = SetupExistingEmployee();
        _domainServiceMock.Setup(x => x.Update(employee, Details)).Returns(true);
        _writeRepoMock
            .Setup(x => x.UpdateAsync(employee, It.IsAny<CancellationToken>()))
            .ReturnsAsync(saved);

        var result = await _service.UpdateAsync(
            new UpdateEmployeeCommand(employee.Id, Details),
            CancellationToken.None);

        Assert.Equal(expected, result);
    }

    [Fact]
    public async Task ActivateAsync_NotAllowed_ReturnsFalseWithoutSaving()
    {
        var employee = SetupExistingEmployee();

        var activated = await _service.ActivateAsync(employee.Id, CancellationToken.None);

        Assert.False(activated);
        _writeRepoMock.VerifyNoOtherCalls();
    }

    private Employee SetupExistingEmployee()
    {
        var employee = new Employee { Id = Guid.NewGuid(), FirstName = "John", LastName = "Smith" };

        _readRepoMock
            .Setup(x => x.GetByIdAsync(employee.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(employee);

        return employee;
    }
}
