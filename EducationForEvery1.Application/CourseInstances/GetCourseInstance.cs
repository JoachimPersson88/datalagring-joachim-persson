using EducationForEvery1.Application.Abstractions;
using Microsoft.EntityFrameworkCore;

namespace EducationForEvery1.Application.CourseInstances;

public sealed class GetCourseInstances
{
    private readonly IEducationDbContext _db;

    public GetCourseInstances(IEducationDbContext db)
    {
        _db = db;
    }

    public async Task<List<CourseInstanceDto>> HandleAsync(CancellationToken ct = default)
    {
        return await _db.CourseInstances
            .Select(ci => new CourseInstanceDto(
                ci.Id,
                ci.CourseId,
                ci.StartDate,
                ci.EndDate,
                ci.Location,
                ci.Capacity))
            .ToListAsync(ct);
    }
}