using VetClinic.Common;
using VetClinic.DataAccess.Entities.Abstractions;

namespace VetClinic.DataAccess.Extensions;

internal static class IQueryableExtensions
{
    /// <summary>Apply after an OrderBy, otherwise page content is not stable.</summary>
    public static IQueryable<T> ApplyPaging<T>(this IQueryable<T> query, OffsetPage offsetPage)
        where T : DbEntityBase
        => query
            .Skip((offsetPage.PageNumber - 1) * offsetPage.PageSize)
            .Take(offsetPage.PageSize);
}
