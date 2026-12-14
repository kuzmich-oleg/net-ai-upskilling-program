using Riok.Mapperly.Abstractions;
using VetClinic.Domain.Models;
using VetClinic.WebAPI.Models.Employees;

namespace VetClinic.WebAPI.Models.Mappers;

[Mapper]
public static partial class EmployeeResponseMapper
{
    [MapperIgnoreSource(nameof(Employee.CreatedAt))]
    [MapperIgnoreSource(nameof(Employee.LastModifiedAt))]
    public static partial EmployeeResponse ToResponse(Employee model);
}
