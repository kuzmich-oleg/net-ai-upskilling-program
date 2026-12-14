using VetClinic.Domain.Models;
using VetClinic.Domain.Services;

namespace VetClinic.Domain.UnitTests.Services;

public sealed class EmployeesServiceTests
{
    private readonly EmployeesService _service = new();

    private static EmployeeDetails Details(
        EmployeeRole role = EmployeeRole.Veterinarian,
        Specialization? specialization = Specialization.Surgeon,
        decimal hourlyRate = 30.50m,
        string firstName = "Jane")
        => new(firstName, "Doe", role, specialization, hourlyRate);

    [Fact]
    public void Create_ValidDetails_ReturnsDraftEmployee()
    {
        var employee = _service.Create(Details(firstName: " Jane "));

        Assert.NotNull(employee);
        Assert.NotEqual(Guid.Empty, employee.Id);
        Assert.Equal("Jane", employee.FirstName);
        Assert.Equal(Specialization.Surgeon, employee.Specialization);
        Assert.Equal(EmployeeStatus.Draft, employee.Status);
    }

    [Theory]
    [InlineData(EmployeeRole.Veterinarian, null, 10)]
    [InlineData(EmployeeRole.Receptionist, Specialization.Dentist, 10)]
    [InlineData(EmployeeRole.Veterinarian, (Specialization)99, 10)]
    [InlineData((EmployeeRole)0, null, 10)]
    [InlineData(EmployeeRole.Assistant, null, 0)]
    [InlineData(EmployeeRole.Assistant, null, -1)]
    [InlineData(EmployeeRole.Assistant, null, 10.005)]
    public void Create_RuleViolation_ReturnsNull(EmployeeRole role, Specialization? specialization, double rate)
    {
        var employee = _service.Create(Details(role, specialization, (decimal)rate));

        Assert.Null(employee);
    }

    [Fact]
    public void Create_BlankName_ReturnsNull()
    {
        Assert.Null(_service.Create(Details(firstName: "  ")));
    }

    [Fact]
    public void Update_RuleViolation_LeavesEmployeeUnchanged()
    {
        var employee = _service.Create(Details())!;
        var original = employee with { };

        var updated = _service.Update(employee, Details(EmployeeRole.Administrator, Specialization.Surgeon, 99));

        Assert.False(updated);
        Assert.Equal(original, employee);
    }

    [Fact]
    public void Activate_DraftEmployee_ActivatesOnlyOnce()
    {
        var employee = _service.Create(Details())!;

        Assert.True(_service.Activate(employee));
        Assert.Equal(EmployeeStatus.Active, employee.Status);
        Assert.False(_service.Activate(employee));
    }
}
