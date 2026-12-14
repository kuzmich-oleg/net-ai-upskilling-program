using Microsoft.AspNetCore.Mvc;
using VetClinic.Application.Interfaces.Services.Commands;
using VetClinic.Application.Interfaces.Services.Queries;
using VetClinic.Application.Services.Employees.Models;
using VetClinic.Common;
using VetClinic.Common.Extensions;
using VetClinic.WebAPI.Models.Employees;
using VetClinic.WebAPI.Models.Mappers;

namespace VetClinic.WebAPI.Controllers;

[Route("employees")]
[ApiController]
public sealed class EmployeesController : ControllerBase
{
    private const string GetByIdRoute = "GetEmployeeById";

    private const string RuleViolationMessage =
        "Specialization is required for veterinarians and must be empty for other roles. "
        + "Hourly rate must be positive with at most two decimal places.";

    private readonly IEmployeeQueryService _queryService;
    private readonly IEmployeeCommandService _commandService;

    public EmployeesController(
        IEmployeeQueryService queryService,
        IEmployeeCommandService commandService)
    {
        _queryService = queryService;
        _commandService = commandService;
    }

    [HttpGet]
    [ProducesResponseType<PagedResult<EmployeeResponse>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetEmployeesAsync(
        [FromQuery] EmployeesSearchRequest request,
        CancellationToken cancellationToken)
    {
        var result = await _queryService.GetEmployeesAsync(request.ToQueryParams(), cancellationToken);

        var items = result.Items.MapToArray(EmployeeResponseMapper.ToResponse);

        return Ok(new PagedResult<EmployeeResponse>(result.TotalCount, result.OffsetPage, items));
    }

    [HttpGet("{id:guid}", Name = GetByIdRoute)]
    [ProducesResponseType<EmployeeResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        var employee = await _queryService.GetByIdAsync(id, cancellationToken);

        return employee is null
            ? NotFound()
            : Ok(EmployeeResponseMapper.ToResponse(employee));
    }

    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> CreateAsync(
        [FromBody] CreateEmployeeRequest request,
        CancellationToken cancellationToken)
    {
        var id = await _commandService.CreateAsync(request.ToCommand(), cancellationToken);

        return id is null
            ? Problem(detail: RuleViolationMessage, statusCode: StatusCodes.Status400BadRequest)
            : CreatedAtRoute(GetByIdRoute, new { id }, new { id });
    }

    [HttpPut("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> UpdateAsync(
        Guid id,
        [FromBody] UpdateEmployeeRequest request,
        CancellationToken cancellationToken)
    {
        var result = await _commandService.UpdateAsync(request.ToCommand(id), cancellationToken);

        return result switch
        {
            UpdateEmployeeResult.Updated => NoContent(),
            UpdateEmployeeResult.NotFound => NotFound(),
            UpdateEmployeeResult.Invalid =>
                Problem(detail: RuleViolationMessage, statusCode: StatusCodes.Status400BadRequest),
            _ => throw new InvalidOperationException($"Unexpected update result: {result}.")
        };
    }

    [HttpPost("{id:guid}/activate")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> ActivateAsync(Guid id, CancellationToken cancellationToken)
    {
        var activated = await _commandService.ActivateAsync(id, cancellationToken);

        return activated ? NoContent() : BadRequest();
    }

    [HttpDelete("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DeleteAsync(Guid id, CancellationToken cancellationToken)
    {
        var deleted = await _commandService.DeleteAsync(id, cancellationToken);

        return deleted ? NoContent() : NotFound();
    }
}
