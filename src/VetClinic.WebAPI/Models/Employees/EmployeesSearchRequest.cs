using System.ComponentModel.DataAnnotations;
using VetClinic.Application.Services.Employees.Models;
using VetClinic.Common;

namespace VetClinic.WebAPI.Models.Employees;

public sealed record EmployeesSearchRequest
{
    private const int MaxPageSize = 100;

    [StringLength(255)]
    public string? NamePart { get; init; }

    // The upper bound keeps the row offset within int range.
    [Range(1, int.MaxValue / MaxPageSize)]
    public int PageNumber { get; init; } = 1;

    [Range(1, MaxPageSize)]
    public int PageSize { get; init; } = 10;

    public EmployeesQueryParams ToQueryParams()
        => new()
        {
            NamePart = NamePart,
            OffsetPage = new OffsetPage(PageNumber, PageSize)
        };
}
