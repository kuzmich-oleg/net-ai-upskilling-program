using Microsoft.AspNetCore.Mvc;
using Moq;
using VetClinic.Application.Interfaces.Services.Commands;
using VetClinic.Application.Interfaces.Services.Queries;
using VetClinic.Application.Services.Employees.Models;
using VetClinic.Domain.Models;
using VetClinic.WebAPI.Controllers;
using VetClinic.WebAPI.Models.Employees;

namespace VetClinic.WebAPI.UnitTests.Controllers;

public sealed class EmployeesControllerTests
{
    private readonly Mock<IEmployeeQueryService> _queryServiceMock = new();
    private readonly Mock<IEmployeeCommandService> _commandServiceMock = new();
    private readonly EmployeesController _controller;

    public EmployeesControllerTests()
    {
        _controller = new EmployeesController(_queryServiceMock.Object, _commandServiceMock.Object);
    }

    [Fact]
    public async Task GetByIdAsync_NullServiceResponse_ReturnsStatus404()
    {
        // Arrange
        var id = Guid.NewGuid();

        _queryServiceMock
            .Setup(x => x.GetByIdAsync(id, It.IsAny<CancellationToken>()))
            .ReturnsAsync((Employee?)null);

        // Act
        var result = await _controller.GetByIdAsync(id, CancellationToken.None);

        // Assert
        Assert.IsType<NotFoundResult>(result);
    }

    [Fact]
    public async Task GetByIdAsync_EntityExists_ReturnsResponse()
    {
        // Arrange
        var model = new Employee
        {
            Id = Guid.NewGuid(),
            FirstName = "Jane",
            LastName = "Doe",
            Role = EmployeeRole.Veterinarian,
            Specialization = Specialization.Surgeon,
            HourlyRate = 30m,
            Status = EmployeeStatus.Active
        };

        _queryServiceMock
            .Setup(x => x.GetByIdAsync(model.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(model);

        // Act
        var result = await _controller.GetByIdAsync(model.Id, CancellationToken.None);

        // Assert
        var response = Assert.IsType<EmployeeResponse>(Assert.IsType<OkObjectResult>(result).Value);
        Assert.Equal("Veterinarian", response.Role);
        Assert.Equal("Surgeon", response.Specialization);
        Assert.Equal(model.HourlyRate, response.HourlyRate);
    }

    [Fact]
    public async Task CreateAsync_RuleViolation_ReturnsStatus400()
    {
        var request = new CreateEmployeeRequest
        {
            FirstName = "Jane",
            LastName = "Doe",
            Role = EmployeeRole.Veterinarian,
            HourlyRate = 30m
        };

        var result = await _controller.CreateAsync(request, CancellationToken.None);

        Assert.Equal(400, Assert.IsType<ObjectResult>(result).StatusCode);
    }

    [Theory]
    [InlineData(UpdateEmployeeResult.Updated, 204)]
    [InlineData(UpdateEmployeeResult.NotFound, 404)]
    [InlineData(UpdateEmployeeResult.Invalid, 400)]
    public async Task UpdateAsync_ServiceResult_ReturnsMatchingStatus(UpdateEmployeeResult outcome, int status)
    {
        var request = new UpdateEmployeeRequest
        {
            FirstName = "Jane",
            LastName = "Doe",
            Role = EmployeeRole.Assistant,
            HourlyRate = 15m
        };

        _commandServiceMock
            .Setup(x => x.UpdateAsync(It.IsAny<UpdateEmployeeCommand>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(outcome);

        var result = await _controller.UpdateAsync(Guid.NewGuid(), request, CancellationToken.None);

        var actual = result switch
        {
            ObjectResult objectResult => objectResult.StatusCode,
            StatusCodeResult statusResult => statusResult.StatusCode,
            _ => null
        };
        Assert.Equal(status, actual);
    }
}
