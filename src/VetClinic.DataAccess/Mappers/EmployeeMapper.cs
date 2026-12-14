using Riok.Mapperly.Abstractions;
using VetClinic.DataAccess.Entities;
using VetClinic.Domain.Models;

namespace VetClinic.DataAccess.Mappers;

[Mapper]
internal static partial class EmployeeMapper
{
    [MapperIgnoreSource(nameof(EmployeeEntity.IsDeleted))]
    public static partial Employee FromEntity(EmployeeEntity entity);

    [MapperIgnoreTarget(nameof(EmployeeEntity.IsDeleted))]
    public static partial EmployeeEntity ToEntity(Employee model);
}
