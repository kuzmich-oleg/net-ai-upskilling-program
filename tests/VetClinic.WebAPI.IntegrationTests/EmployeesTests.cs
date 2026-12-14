using System.Net;
using VetClinic.Common;
using VetClinic.WebAPI.Models.Employees;

namespace VetClinic.WebAPI.IntegrationTests;

public sealed class EmployeesTests : IClassFixture<WebAppFixture>
{
    private readonly WebAppFixture _fixture;

    public EmployeesTests(WebAppFixture fixture)
    {
        _fixture = fixture;
    }

    [Fact]
    public async Task GetEmployees_SeededDatabase_ReturnsItems()
    {
        var response = await _fixture.Host.Scenario(scenario =>
        {
            scenario.Get.Url("/employees");
            scenario.StatusCodeShouldBe(HttpStatusCode.OK);
        });

        var page = response.ReadAsJson<PagedResult<EmployeeResponse>>();

        Assert.NotNull(page);
        Assert.NotEmpty(page.Items);
    }

    [Fact]
    public async Task CreateActivateAndDelete_ValidEmployee_CompletesLifecycle()
    {
        var created = await _fixture.Host.Scenario(scenario =>
        {
            scenario.Post.Json(new
            {
                firstName = "Jane",
                lastName = "Doe",
                role = "Veterinarian",
                specialization = "Surgeon",
                hourlyRate = 30.50m
            }).ToUrl("/employees");
            scenario.StatusCodeShouldBe(HttpStatusCode.Created);
        });
        var location = created.Context.Response.Headers.Location.ToString();
        var path = new Uri(location).AbsolutePath;

        await _fixture.Host.Scenario(scenario =>
        {
            scenario.Post.Url($"{path}/activate");
            scenario.StatusCodeShouldBe(HttpStatusCode.NoContent);
        });

        var fetched = await _fixture.Host.Scenario(scenario => scenario.Get.Url(path));
        var employee = fetched.ReadAsJson<EmployeeResponse>();

        Assert.NotNull(employee);
        Assert.Equal("Active", employee.Status);
        Assert.Equal(30.50m, employee.HourlyRate);

        await _fixture.Host.Scenario(scenario =>
        {
            scenario.Delete.Url(path);
            scenario.StatusCodeShouldBe(HttpStatusCode.NoContent);
        });

        await _fixture.Host.Scenario(scenario =>
        {
            scenario.Get.Url(path);
            scenario.StatusCodeShouldBe(HttpStatusCode.NotFound);
        });
    }

    [Theory]
    [InlineData("Veterinarian", null, "30")]
    [InlineData("Assistant", "Dentist", "30")]
    [InlineData("Assistant", null, "0")]
    [InlineData("Manager", null, "30")]
    [InlineData("1", null, "30")]
    public async Task CreateEmployee_InvalidInput_ReturnsStatus400(string role, string? specialization, string rate)
    {
        await _fixture.Host.Scenario(scenario =>
        {
            scenario.Post.Json(new
            {
                firstName = "Jane",
                lastName = "Doe",
                role,
                specialization,
                hourlyRate = decimal.Parse(rate)
            }).ToUrl("/employees");
            scenario.StatusCodeShouldBe(HttpStatusCode.BadRequest);
        });
    }
}
