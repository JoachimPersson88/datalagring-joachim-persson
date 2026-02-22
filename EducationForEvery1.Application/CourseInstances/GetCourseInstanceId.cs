using EducationForEvery1.Application.Abstractions;
using Microsoft.EntityFrameworkCore;

namespace EducationForEvery1.Application.CourseInstances;

public sealed class GetCourseInstanceById
{
    private readonly IEducationDbContext _db;

    public GetCourseInstanceById(IEducationDbContext db)
    {
        _db = db;
    }

    public async Task<CourseInstanceDto?> HandleAsync(int id, CancellationToken ct = default)
    {
        return await _db.CourseInstances
            .Where(ci => ci.Id == id)
            .Select(ci => new CourseInstanceDto(
                ci.Id,
                ci.CourseId,
                ci.StartDate,
                ci.EndDate,
                ci.Location,
                ci.Capacity))
            .FirstOrDefaultAsync(ct);
    }
}