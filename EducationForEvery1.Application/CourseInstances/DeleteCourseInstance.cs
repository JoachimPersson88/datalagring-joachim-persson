using EducationForEvery1.Application.Abstractions;

namespace EducationForEvery1.Application.CourseInstances;

public sealed class DeleteCourseInstance
{
    private readonly IEducationDbContext _db;

    public DeleteCourseInstance(IEducationDbContext db)
    {
        _db = db;
    }

    public async Task<bool> HandleAsync(int id, CancellationToken ct = default)
    {
        var entity = await _db.CourseInstances.FindAsync([id], ct);
        if (entity is null) return false;

        _db.CourseInstances.Remove(entity);
        await _db.SaveChangesAsync(ct);
        return true;
    }
}