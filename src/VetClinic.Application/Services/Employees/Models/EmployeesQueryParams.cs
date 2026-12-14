using VetClinic.Common;

namespace VetClinic.Application.Services.Employees.Models;

public sealed class EmployeesQueryParams
{
    public string? NamePart { get; init; }

    public required OffsetPage OffsetPage { get; init; }
}
